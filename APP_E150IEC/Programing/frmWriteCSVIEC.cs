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
using SerialCommunication;
namespace APP_1PhaseNonDLMS
{
    public partial class frmWriteCSV : Form
    {
       
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        AppSettings objappsett = new AppSettings();

        IECLayerInterface objIECLI = new IECLayerInterface();
        LayerInterface objLI = new LayerInterface();
        IECCommonMethods objiecCmmmethod = new IECCommonMethods();
        IECSerialComm objscom = new IECSerialComm();
        IECMeterReadoutData objreadoutdata = new IECMeterReadoutData();

        public frmWriteCSV()
        {
            InitializeComponent();
        }

        private void btnWrite_Click(object sender, EventArgs e)
        {
            try
            {
                objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                objIECLI.DisplayStatusMsg("", false);
                if (!File.Exists(txtcfhFile.Text.Trim()))
                {
                    MessageBox.Show("Invalid File Selected, File Not Exist!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string selectMeterFile=string.Empty;
                switch (objappsett.GetMeterMode())
                {
                    case 0://-----1P Smart Meter
                    case 1://-----1P DLMS
                    case 2://-----3P Smart Meter
                    case 3://-----3P PUMA Meter
                    case 4://-----3P Sapphire Meter
                    case 5://-----3P Ruby Meter
                        //--------------Write DLMS Meter Commands Not Supported in This module as seperate Form available for DLMS Meters-----------
                        
                        break;
                    case 6://-----1P Non-DLMS Meter
                        //----------Write NON-DLMS Meter Commands------------
                        if (!CreateNonDLMSCommand(txtcfhFile.Text.Trim())) return;
                        objIECLI.DisplayStatusMsg("Writing CSV File Successful !", false);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBrowseCFH_Click(object sender, EventArgs e)
        {             
            try
            {

                objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                objIECLI.DisplayStatusMsg("", false);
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

      
        bool CreateNonDLMSCommand(string Filehpath)
        {
            bool isConnected = false;
            try
            {
                grpwritecsv.Enabled = false;
                this.Cursor = Cursors.WaitCursor;
                if (File.Exists(Filehpath))
                {
                    FileStream fs = new System.IO.FileStream(Filehpath, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Read);
                    StreamReader sr = new System.IO.StreamReader(fs);
                    string line = "";
                    line = sr.ReadLine();
                    if (!IsValidMeterAsperSelectedFile(line)) { objIECLI.DisplayStatusMsg("Invalid File Selected, Please Select Valid Selected Meter *.CSV file !", true); return false; }
                    if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return false;
                    isConnected = true;
                    //------------------Read Meter FW Version  & Compare if Found in File------------------

                    if (line.ToUpperInvariant().Contains("FWVERSION"))
                    {
                        string[] FWvVal = line.Split('\x3A');
                        string[] fileFWversion = FWvVal[1].Split('\x2C');
                        if (fileFWversion != null && fileFWversion.Length > 1)
                        {
                            if (!objIECLI.MeterSignonResponse.Contains(fileFWversion[0]))
                            {
                                objIECLI.DisplayStatusMsg("Firmware Version Mis-Match with Selected CSV File", true);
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
                        if (line.ToUpperInvariant().Contains("SOFTWARE LOCK")) return true;
                        colVal = line.Split('\x2C');
                        if (colVal.Length >= 2)
                        {
                            objIECLI.DisplayStatusMsg("Writing CSV File ... " + colVal[2], false);
                            Application.DoEvents();
                            if (!WriteNonDLMSCommand(colVal[0], colVal[1], colVal[2])) { objIECLI.DisplayStatusMsg("Writing CSV Fail : " + colVal[2], true); return false; }
                        }
                        else continue;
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
                if (isConnected) objIECLI.IECAssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpwritecsv.Enabled = true;
            }
        }

        bool WriteNonDLMSCommand(string commandAddress, string FileData, string headerval)
        {
            bool rval = false;
            try
            {
                string commandHederBytes = "01.57.31.02."; //---W1
                if (headerval.ToUpperInvariant().Contains("TOU") || headerval.ToUpperInvariant().Contains("YEAR TABLE")) commandHederBytes = "01.57.34.02.";//--W4
                string AddressBytes = "";
                if (commandAddress.Length > 2) AddressBytes = commandAddress.Substring(2);
                List<string> getCommandByte = objiecCmmmethod.GetCommandList(AddressBytes + "(" + FileData + ")", true);
                
                List<string> tempCommandByte = getCommandByte;
                string commandTermination = ".03";//----ETX 0x03 
                if (headerval.ToUpperInvariant().Contains("TOU") || headerval.ToUpperInvariant().Contains("YEAR TABLE"))
                {
                    if (headerval.ToUpperInvariant().Contains("RATE6") || headerval.ToUpperInvariant().Contains("RATE10") || headerval.ToUpperInvariant().Contains("TABLE 4")) commandTermination = ".03";//----ETX 0x03 
                    else commandTermination = ".04"; //----EOT 0x04 
                }
                getCommandByte[0] = commandHederBytes + getCommandByte[0] + commandTermination + ".00"; //--Default BCC 0x00
                

                string Writeresponse = objIECLI.WriteIECBuffer( getCommandByte);
                if (Writeresponse.ToUpperInvariant().Contains("\x06")) rval = true;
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
    }
}
