using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Text.RegularExpressions;
using Utilities;
using System.Threading;
using ApplicationInterface;
namespace App_1Phase
{
    public partial class frmWriteCSV : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        AppSettings objappsett = new AppSettings();
        bool isAborted = false;
        int displayProgrammingVariant = 0;
        public frmWriteCSV()
        {
            InitializeComponent();
        }

        private void btnWrite_Click(object sender, EventArgs e)
        {
            try
            {

                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                if (!File.Exists(txtcfhFile.Text.Trim()))
                {
                    MessageBox.Show("Invalid File Selected, File Not Exist!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string selectMeterFile = string.Empty;
                isAborted = false;
                switch (objappsett.GetMeterMode())
                {
                    case 0://-----1P Smart Meter
                    case 1://-----1P DLMS
                    case 2://-----3P Smart Meter
                    case 3://-----3P PUMA Meter
                    case 4://-----3P Sapphire Meter
                    case 5://-----3P Ruby Meter
                    case 7://-----3P Sapphire S2 Meter
                        //--------------Write DLMS Meter Commands------------
                        btnAbort.Enabled = true;
                        Application.DoEvents();
                        Application.DoEvents();
                        if (!CreateDLMSCommand(txtcfhFile.Text.Trim())) return;
                        objLI.DisplayStatusMsg("Writing CSV File Commands Executed !", false);
                        break;
                    case 6://-----1P Non-DLMS Meter
                        //----------Write NON-DLMS Meter Commands------------
                        btnAbort.Enabled = true;
                        Application.DoEvents();
                        Application.DoEvents();
                        CreateNonDLMSCommand(txtcfhFile.Text.Trim());
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAbort.Enabled = false;
            }
        }

        private void btnBrowseCFH_Click(object sender, EventArgs e)
        {             
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                openFileDialog1.Filter = "Configuration Files (*.csv)|*.CSV";
                openFileDialog1.Title = "Select Configuration File";
                openFileDialog1.FileName = "";
                string fileName = "";
                if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                fileName = openFileDialog1.FileName;
                if (!File.Exists(fileName))
                {
                    MessageBox.Show("Invalid File Selected, File Not Exist!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                txtcfhFile.Text = fileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        bool CreateDLMSCommand(string Filehpath)
        {
            bool isConnected = false;
            string logmsg = "";
            try
            {
                grpwritecsv.Enabled = false;
                btnWrite.Enabled = false;
                btnClose.Enabled = false;
                this.Cursor = Cursors.WaitCursor;
                if (File.Exists(Filehpath))
                {
                    FileStream fs = new System.IO.FileStream(Filehpath, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Read);
                    StreamReader sr = new System.IO.StreamReader(fs);
                    string line = "";
                    line = sr.ReadLine();
                    if (!IsValidMeterAsperSelectedFile(line)) { objLI.DisplayStatusMsg("Invalid File Selected, Please Select Valid Selected Meter *.CSV file !", true); return false; }
                    if (!objLI.ConnectToMeter()) return false;
                    isConnected = true;

                    displayProgrammingVariant = objLI.GetDisplayProgrammingVariant();//Non Sapphire variant
                    //------------------Read Meter FW Version  & Compare if Found in File------------------

                    if (line.ToUpperInvariant().Contains("FWVERSION"))
                    {
                        string[] FWvVal = line.Split('\x3A');
                        string[] fileFWversion = FWvVal[1].Split('\x2C');
                        if (fileFWversion != null && fileFWversion.Length > 1)
                        {
                            if (!objLI.MeterInfoValue.Contains(fileFWversion[0]))
                            {
                                objLI.DisplayStatusMsg("Firmware Version Mis-Match with Selected CSV File", true);
                                return false;
                            }
                        }
                    }
                    //---------------------------CSV Writting Start----------------------------------------------
                    string[] colVal;
                    
                    while (!sr.EndOfStream)
                    {
                        line = sr.ReadLine();
                        if (line.ToUpperInvariant().Contains("INFO")) continue;
                        colVal = line.Split('\x2C');
                        if (colVal.Length >= 2)
                        {
                            objLI.DisplayStatusMsg("Writing CSV File ... " + colVal[0], false);
                            Application.DoEvents();
                            if (!WriteDLMSCommand(colVal[1])) { objLI.DisplayStatusMsg("Writing CSV Fail : " + colVal[0], true); logmsg = logmsg + ", " + colVal[0]; }
                            Thread.Sleep(300);
                            
                        }
                        else continue;
                        if (isAborted) 
                        {
                            MessageBox.Show("Execution Aborted !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                    }
                    sr.Close();
                }
                if (logmsg.Length > 0)
                {
                    MessageBox.Show("Following Command Write Failed !" + "\n" + logmsg, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                if (isConnected) objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpwritecsv.Enabled = true;
                btnWrite.Enabled = true;
                btnClose.Enabled = true;
            }
        }

        bool WriteDLMSCommand(string FileData)
        {
            int defcmdtimeout = GlobalObjects.objSerialComm.CommandTimeout;
            AppSettings objappSettings = new AppSettings();
            bool rval = false;
            try
            {
                byte objectaDataLength = 0x00;
                List<byte> paradata = DLMSDataStracture.GetByteFromHexStringPattern(FileData).ToList();
                byte objectClassID = paradata[0];
                byte[] objectOBIS = new byte[6];
                List<byte> objectConfigData = new List<byte>();
                Array.Copy(paradata.ToArray(), 1, objectOBIS, 0, 6);
                byte objectattribute = paradata[7];
                byte objectDataType = paradata[9];
                if (objectDataType == 0x09 || objectDataType == 0x0A)
                {
                    objectaDataLength = paradata[10];//------For bit String Data length will be at 10th position & data start from 11th Position
                    byte[] tempobjectConfigData = new byte[objectaDataLength];
                    Array.Copy(paradata.ToArray(), 11, tempobjectConfigData, 0, objectaDataLength);
                    objectConfigData = tempobjectConfigData.ToList();
                }
                else
                {
                    int DataLength = paradata.Count - 10; //------For Non String Data Start from 10th Position just after datatype
                    byte[] tempobjectConfigData = new byte[DataLength];
                    if ((Enumerable.SequenceEqual(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS, objectOBIS) || Enumerable.SequenceEqual(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdOBIS, objectOBIS) || Enumerable.SequenceEqual(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfiguration_SpecialDaysOBIS, objectOBIS)) && (DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureActivationDate != objectattribute))
                    {
                        tempobjectConfigData = new byte[DataLength - 1];
                        Array.Copy(paradata.ToArray(), 11, tempobjectConfigData, 0, DataLength - 1);
                    }
                    else Array.Copy(paradata.ToArray(), 10, tempobjectConfigData, 0, DataLength);
                    objectConfigData = tempobjectConfigData.ToList();

                }
                List<string> CongigReadoutList = new List<string>();
                List<byte> selectedAccessByteList = new List<byte>();

                byte accessSelector = DLMSDataStracture.DataStractureAccessSelector.Null_descriptor;
                if (selectedAccessByteList.Count > 0) accessSelector = DLMSDataStracture.DataStractureAccessSelector.Range_descriptor;
                if ((Enumerable.SequenceEqual(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS, objectOBIS)
                    || Enumerable.SequenceEqual(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdOBIS, objectOBIS)
                    || Enumerable.SequenceEqual(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfiguration_SpecialDaysOBIS, objectOBIS))
                    && (DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureActivationDate != objectattribute))
                {
                    if (Enumerable.SequenceEqual(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdOBIS, objectOBIS) && objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2)
                    {
                        if (objLI.WriteDataToMeter(objectattribute, objectOBIS, objectClassID, objectDataType, (byte)objectConfigData.Count, objectConfigData, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) rval = true;
                    }
                    else
                    {
                        if (objLI.WriteBlockDataToMeter(objectattribute, objectOBIS, objectClassID, objectDataType, objectConfigData.Count, objectConfigData, DLMSDataStracture.DataStractureRequest.SetRequest_Block)) rval = true;
                        else if (objLI.WriteDataToMeter(objectattribute, objectOBIS, objectClassID, objectDataType, (byte)objectConfigData.Count, objectConfigData, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) rval = true;//---Incase of failure try with Non-Block Write
                    }
                }
                else if ((Enumerable.SequenceEqual(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayOBIS, objectOBIS)
                    || Enumerable.SequenceEqual(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayOBIS, objectOBIS)
                    || Enumerable.SequenceEqual(DLMSDataStracture.DisplayHRDataStracture.DisplayHROBIS, objectOBIS))
                    && displayProgrammingVariant != (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.OneByte)
                {
                    if (objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2)
                    {
                        int length = objectConfigData.Count;
                        objectConfigData.Insert(0, objectDataType);
                        objectConfigData.Insert(1, (byte)length);
                    }
                    if (objLI.WriteBlockDataToMeter(objectattribute, objectOBIS, objectClassID, objectDataType, objectConfigData.Count, objectConfigData, DLMSDataStracture.DataStractureRequest.SetRequest_Block)) rval = true;
                    //else if (objLI.WriteDataToMeter(objectattribute, objectOBIS, objectClassID, objectDataType, (byte)objectConfigData.Count, objectConfigData, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) rval = true;//---Incase of failure try with Non-Block Write
                }
                else
                {
                    if ((Enumerable.SequenceEqual(DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectOBIS_Falcon2, objectOBIS) || Enumerable.SequenceEqual(DLMSDataStracture.LSCapturePeriodDataStracture.LSCapturePeriodOBIS, objectOBIS) || Enumerable.SequenceEqual(DLMSDataStracture.TamperCompartmentDataStracture.TamperCompartmentOBIS, objectOBIS)))
                        GlobalObjects.objSerialComm.CommandTimeout = 30000;
                    if (objLI.WriteDataToMeter(objectattribute, objectOBIS, objectClassID, objectDataType, objectaDataLength, objectConfigData, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) rval = true;
                }

                return rval;
            }
            catch (Exception ex)
            {
                return rval;
            }
            finally
            {
                GlobalObjects.objSerialComm.CommandTimeout = defcmdtimeout;
            }
        }

        bool CreateNonDLMSCommand(string Filehpath)
        {
            bool isConnected = false;
            try
            {
                this.Cursor = Cursors.WaitCursor;
                if (File.Exists(Filehpath))
                {
                    FileStream fs = new System.IO.FileStream(Filehpath, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Read);
                    StreamReader sr = new System.IO.StreamReader(fs);
                    string line = "";
                    line = sr.ReadLine();
                    if (!IsValidMeterAsperSelectedFile(line)) { objLI.DisplayStatusMsg("Invalid File Selected, Please Select Valid Selected Meter *.CSV file !", true); return false; }
                   // if (!objLI.ConnectToMeter()) return false;
                    isConnected = true;
                    //---------------------------CSV Writting Start----------------------------------------------
                    string[] colVal;
                    while (!sr.EndOfStream)
                    {
                        line = sr.ReadLine();
                        if (line.ToUpperInvariant().Contains("INFO")) continue;
                        colVal = line.Split('\x2C');
                        if (colVal.Length >= 2)
                        {
                            objLI.DisplayStatusMsg("Writing CSV File ... " + colVal[2], false);
                            Application.DoEvents();
                            if (!WriteNonDLMSCommand(colVal[0], colVal[1])) { objLI.DisplayStatusMsg("Writing CSV Fail : " + colVal[0], true); return false; }
                        }
                        else continue;

                        if (isAborted)
                        {
                            MessageBox.Show("Execution Aborted !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                    }
                    sr.Close();
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                if (isConnected) objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
            }
        }

        bool WriteNonDLMSCommand(string commandAddress, string FileData)
        {
            bool rval = false;
            try
            {

                byte objectaDataLength = 0x00;
                List<byte> paradata = DLMSDataStracture.GetByteFromHexStringPattern(FileData).ToList();
                byte objectClassID = paradata[0];
                byte[] objectOBIS = new byte[6];
                List<byte> objectConfigData = new List<byte>();
                Array.Copy(paradata.ToArray(), 1, objectOBIS, 0, 6);
                byte objectattribute = paradata[7];
                byte objectDataType = paradata[9];
                if (objectDataType == 0x09 || objectDataType == 0x0A)
                {
                    objectaDataLength = paradata[10];//------For bit String Data length will be at 10th position & data start from 11th Position
                    byte[] tempobjectConfigData = new byte[objectaDataLength];
                    Array.Copy(paradata.ToArray(), 11, tempobjectConfigData, 0, objectaDataLength);
                    objectConfigData = tempobjectConfigData.ToList();
                }
                else
                {
                    int DataLength = paradata.Count - 10; //------For Non String Data Start from 10th Position just after datatype
                    byte[] tempobjectConfigData = new byte[DataLength];
                    if ((Enumerable.SequenceEqual(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS, objectOBIS) || Enumerable.SequenceEqual(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfiguration_SpecialDaysOBIS, objectOBIS)) && (DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureActivationDate != objectattribute))
                    {
                        tempobjectConfigData = new byte[DataLength - 1];
                        Array.Copy(paradata.ToArray(), 11, tempobjectConfigData, 0, DataLength - 1);
                    }
                    else Array.Copy(paradata.ToArray(), 10, tempobjectConfigData, 0, DataLength);
                    objectConfigData = tempobjectConfigData.ToList();

                }
                List<string> CongigReadoutList = new List<string>();
                List<byte> selectedAccessByteList = new List<byte>();

                byte accessSelector = DLMSDataStracture.DataStractureAccessSelector.Null_descriptor;
                if (selectedAccessByteList.Count > 0) accessSelector = DLMSDataStracture.DataStractureAccessSelector.Range_descriptor;
                if ((Enumerable.SequenceEqual(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS, objectOBIS) || Enumerable.SequenceEqual(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfiguration_SpecialDaysOBIS, objectOBIS)) && (DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureActivationDate != objectattribute))
                {
                    if (objLI.WriteBlockDataToMeter(objectattribute, objectOBIS, objectClassID, objectDataType, objectConfigData.Count, objectConfigData, DLMSDataStracture.DataStractureRequest.SetRequest_Block)) rval = true;
                }
                else
                {
                    if (objLI.WriteDataToMeter(objectattribute, objectOBIS, objectClassID, objectDataType, objectaDataLength, objectConfigData, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) rval = true;
                }

                return rval;
            }
            catch (Exception ex)
            {
                return rval;
            }
        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private bool IsValidMeterAsperSelectedFile(string fileContent)
        {
            bool isValidFile=false;
            switch (objappsett.GetMeterMode())
            {
                case 0://-----1P Smart Meter
                    if (fileContent.ToUpperInvariant().Contains("E350")) isValidFile = true;
                    break;
                case 1://-----1P DLMS
                    if (fileContent.ToUpperInvariant().Contains("E150DLMS")) isValidFile = true;
                    break;
                case 2://-----3P Smart Meter
                    if (fileContent.ToUpperInvariant().Contains("E450")) isValidFile = true;
                    break;
                case 3://-----3P PUMA Meter
                case 4://-----3P Sapphire Meter
                case 5://-----3P Ruby Meter
                    if (fileContent.ToUpperInvariant().Contains("E250")) isValidFile = true;
                    break;
                case 7://-----3P Sapphire2 Meter
                    if (fileContent.ToUpperInvariant().Contains("E250S2")) isValidFile = true;
                    break;
                case 6://-----1P Non-DLMS Meter
                    if (fileContent.ToUpperInvariant().Contains("E150-IEC")) isValidFile = true;
                    break;
            }
            return isValidFile;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAbort_Click(object sender, EventArgs e)
        {
            isAborted = true;
            Application.DoEvents();
            Application.DoEvents();
            Application.DoEvents();
            btnAbort.Enabled = false;
        }
    }
}
