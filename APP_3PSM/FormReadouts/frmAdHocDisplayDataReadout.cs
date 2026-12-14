using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using Utilities;
using System.Xml.Linq;
using System.Xml.XPath;
using SerialCommunication;
using ApplicationInterface;
namespace APP_3Phase
{
    public partial class frmAdHocDisplayDataReadout : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        AppSettings objappSettings = new AppSettings();
        SerialComm objserial = new SerialComm();
        LayerInterface objLI = new LayerInterface();
       
        string pfdata = string.Empty;
        byte[] HDLCCommand = new byte[200];
        string data = string.Empty;
        bool bUnsignFlag = false;

        public frmAdHocDisplayDataReadout()
        {
            InitializeComponent();
           
        }

        private void GeneralRead_Load(object sender, EventArgs e)
        {
            cmbDisplaySelection.SelectedIndex = 0;
            chkSelectAll.Checked = false;
            FillObject();
            chkSelectAll.Checked = true;
        }

        private void lblCaptureobject_Click(object sender, EventArgs e)
        {
            try
            {
                ts_ActionControl.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.ReadoutDataStracture.InstantReadoutOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor,null)) return;
                if (!FillObjectInGrid(GlobalObjects.objCOSEMLIB.BlockBuffer)) { objLI.DisplayStatusMsg("Data Display Error!", true); return; }
                objLI.DisplayStatusMsg("Reading Completed !", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                ts_ActionControl.Enabled = true;
            }
        }

        private void lblReadData_Click(object sender, EventArgs e)
        {
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                ts_ActionControl.Enabled = false;
                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                 
                    if (!ReadByOBIS()) return;
                
                objLI.DisplayStatusMsg("Reading Completed !", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                ts_ActionControl.Enabled = true;
            }
        }
        private bool ReadByOBIS()
        {
            try 
            {
                TextBox[] texboxobject = new TextBox[] { };
                ClearData();
                int iIndex = 0;
                while (iIndex < dgvGeneralProfile.Rows.Count)
                {
                    if ( dgvGeneralProfile.Rows[iIndex].Cells[6].Value == null || (bool)dgvGeneralProfile.Rows[iIndex].Cells[6].Value != true) { iIndex++; continue; }

                    string ClassID = dgvGeneralProfile.Rows[iIndex].Cells[1].Value.ToString() ;
                    byte ObjectclassID = Convert.ToByte(ClassID);
                    string att = dgvGeneralProfile.Rows[iIndex].Cells[3].Value.ToString();
                    byte atributeID = Convert.ToByte(att);
                    string ObjectObisCode = dgvGeneralProfile.Rows[iIndex].Cells[2].Value.ToString();
                    string[] ObisCodeClass = ObjectObisCode.Split('.');
                    byte[] MeterIDOBIS = new byte[] { (byte)Convert.ToInt16(ObisCodeClass[0]), (byte)Convert.ToInt16(ObisCodeClass[1]), (byte)Convert.ToInt16(ObisCodeClass[2]), (byte)Convert.ToInt16(ObisCodeClass[3]), (byte)Convert.ToInt16(ObisCodeClass[4]), (byte)Convert.ToInt16(ObisCodeClass[5]) };
                    if (!objLI.ReadByteFromMeter(MeterIDOBIS, texboxobject, "0", 1M, ObjectclassID, atributeID))
                    {
                        if (objLI.getWriteResponseCode != (int)LayerInterface.ProgrammingCode.AccessDenied) return false;
                        dgvGeneralProfile[5, iIndex].Value = "Access Denied";
                    }
                    else
                    {
                        if (!FillDataInGridObjectWise(GlobalObjects.objSerialComm.ReceiveBuffer, iIndex)) { objLI.DisplayStatusMsg("Data Display Error!", true); return false; }
                        ApplyInstanatScalarUnitObjectWise(iIndex);
                     }
                    dgvGeneralProfile.CurrentCell = dgvGeneralProfile[5, iIndex];
                    Application.DoEvents();
                    Application.DoEvents();
                    Application.DoEvents();

                    iIndex++;
                    Thread.Sleep(100);
                    Application.DoEvents();
                    Application.DoEvents();
                    Application.DoEvents();
                   
                }
                return true;
             }
            catch (Exception)
            {
                return false;
            }
            
        }
        private void ClearData()
        {
            int rcnt = 0;
            while (rcnt < dgvGeneralProfile.RowCount)
            {
                dgvGeneralProfile.Rows[rcnt++].Cells["colValue"].Value = null;
            }
        }
        private void lblExport_Click(object sender, EventArgs e)
        {
            if (dgvGeneralProfile.RowCount > 1)
            {
                ServiceClass.ServiceInstance.ExportDataGridViewToExcel(dgvGeneralProfile, 2, 3, true, "Instantaneous Data Readout_C");
                return;
            }
            else
            {
                MessageBox.Show("No data to export.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {

            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private bool FillObjectInGrid(byte[] Blockdata)
        {
            try
            {
            string data = string.Empty;
            int capture_object_definition;
            int attribute_index;
            int i = 0;
            int nRowIndex = 0;
            int nClassID = 0;
            int nByteIndex = 0;

            dgvGeneralProfile.RowCount = 0;
            dgvGeneralProfile.DataSource = null;
             
            nByteIndex++;       // Array 01
            capture_object_definition = Blockdata[nByteIndex];           
            for (i = 0; i < capture_object_definition; i++)
            {
                dgvGeneralProfile.Rows.Add();

                nByteIndex++;       // Structure 02
                nByteIndex++;       // Structure of 04

                nByteIndex++;       // Long unsigned
                nByteIndex++;       // Class ID
                nByteIndex++;       // Class ID
                nClassID = Blockdata[nByteIndex++];
                
                nByteIndex++;       // Octet String 09
                nByteIndex++;       // length 06
                data = Blockdata[nByteIndex++].ToString();
                data = data + "." + Blockdata[nByteIndex++].ToString();
                data = data + "." + Blockdata[nByteIndex++].ToString();
                data = data + "." + Blockdata[nByteIndex++].ToString();
                data = data + "." + Blockdata[nByteIndex++].ToString();
                data = data + "." + Blockdata[nByteIndex++].ToString();

                nByteIndex++;       // integer
                attribute_index = Blockdata[nByteIndex++];        // attribute index


                nByteIndex++;       // long unsigned
                nByteIndex++;       // data index
                //nByteIndex++;       //data index

                dgvGeneralProfile.Rows[nRowIndex].Cells["colSNo"].Value = i + 1;
                dgvGeneralProfile.Rows[nRowIndex].Cells["colClass"].Value = nClassID;
                dgvGeneralProfile.Rows[nRowIndex].Cells["colObis"].Value = data;
                
                dgvGeneralProfile.Rows[nRowIndex].Cells["colAttribute"].Value = attribute_index;

                data = ServiceClass.ServiceInstance.ConvertObisCode(data, 10);
                dgvGeneralProfile.Rows[nRowIndex].Cells["colParameter"].Value = ServiceClass.ServiceInstance.GetObisNameFromObisCode(nClassID, data, attribute_index);

                nRowIndex++;
            }
            return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool FillDataInGrid(byte[] Blockdata)
        {
            try
            {
                string data = string.Empty;
                int capture_object_definition;
                string[] datavalue = new string[2];
                //int attribute_index;
                int i = 0;
                int nRowIndex = 0;
                //int nClassID = 0;
                int nByteIndex = 0;
                nByteIndex++;       // Array 01
                nByteIndex++;       // Array 01
                nByteIndex++;       // Structure 02
                capture_object_definition = Blockdata[nByteIndex];
                nByteIndex++;       // Structure 02
                i = 0;
                while (i < capture_object_definition)
                {
                    datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, false);
                    if (datavalue == null) { i++; continue; }
                    data = datavalue[0];
                    nByteIndex = Convert.ToInt32(datavalue[1]);
                    //if (dgvGeneralProfile.Rows[nRowIndex].Cells[2].Value.ToString() == "0.0.94.91.8.255")
                    //{
                    //    string strtemp = data;
                    //    long itotalmin = long.Parse(strtemp);
                    //    long ihr = (long)(itotalmin / 60.0);
                    //    long imin = (long)(itotalmin % 60.0);
                    //    data = ihr.ToString("00") + ":" + imin.ToString("00");

                    //}
                    dgvGeneralProfile.Rows[nRowIndex].Cells["colValue"].Value = data;
                    nRowIndex++;
                    i++;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }            
        }

        private bool FillDataInGridObjectWise(byte[] Blockdata, int rIDX)
        {
            try
            {
                string data = string.Empty;
                int capture_object_definition;
                string[] datavalue = new string[2];                 
                int nByteIndex = 0;
                nByteIndex++;       // Array 01
                nByteIndex++;       // Array 01
                nByteIndex++;       // Structure 02
                capture_object_definition = Blockdata[nByteIndex];
                nByteIndex=18;       // Structure 02
               
                 
                    datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, false);
                    if (datavalue == null) return true;
                    data = datavalue[0];
                    nByteIndex = Convert.ToInt32(datavalue[1]);
                    //if (dgvGeneralProfile.Rows[rIDX].Cells[2].Value.ToString() == "0.0.94.91.8.255")
                    //{
                    //    string strtemp = data;
                    //    long itotalmin = long.Parse(strtemp);
                    //    long ihr = (long)(itotalmin / 60.0);
                    //    long imin = (long)(itotalmin % 60.0);
                    //    data = ihr.ToString("00") + ":" + imin.ToString("00");

                    //}
                     dgvGeneralProfile.Rows[rIDX].Cells["colValue"].Value = data;  
                    
                

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool ApplyInstanatScalarUnitObjectWise(int ridx)
        {

            try
            {
                
                string[] resultArr = new string[2];
                string path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ScalarFile_Instant;
                if (System.IO.File.Exists(path) == false)
                {
                    MessageBox.Show("Please First Read Scaler Profile.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
                    int i = ridx;
                    if (dgvGeneralProfile.Rows[i].Cells["colAttribute"].Value.ToString() == "5") return true;                  
                    resultArr = ServiceClass.ServiceInstance.GetScaleAndUnitsFromXMLFile(dgvGeneralProfile.Rows[i].Cells["colClass"].Value.ToString(), dgvGeneralProfile.Rows[i].Cells["colObis"].Value.ToString(), dgvGeneralProfile.Rows[i].Cells["colAttribute"].Value.ToString(), path);
                    //if (resultArr[0].Length >= 10) return true; 

                    dgvGeneralProfile.Rows[i].Cells["colValue"].Value = ServiceClass.ServiceInstance.AllignData(dgvGeneralProfile.Rows[i].Cells["colValue"].Value.ToString(), Convert.ToInt32(resultArr[0]));
                    dgvGeneralProfile.Rows[i].Cells["colValue"].Value += " " + resultArr[1];
                 
                return true;
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message + "\n\n" + "Applying Scalar & Unit Error !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
        }       
    
        private string FormatDate(byte[] buffer)
        {
            if (buffer[0] != 0xFF)
            {
                int nYear = 0;

                nYear = (nYear | (int)buffer[0]) << 8;
                nYear = (nYear | (int)buffer[1]);
                string year = nYear.ToString();

                string month = buffer[2].ToString("d2");
                string day = buffer[3].ToString("d2");
                string time = "";
                if (buffer[7] == 0xFF)
                    time = buffer[5].ToString("d2") + ":" + buffer[6].ToString("d2");// +":" + buffer[7].ToString("d2");
                else
                    time = buffer[5].ToString("d2") + ":" + buffer[6].ToString("d2") + ":" + buffer[7].ToString("d2");

                string date = day + "/" + month + "/" + year + " " + time;
                return date;
            }
            else
                return "00/00/0000 00:00:00";
            

        }
      
        private string FormatData(byte[] buffer)
        {
            StringBuilder sb = new StringBuilder();
            bool bSignFlag = false;
            Int64 tempVal = 0;

            for (int i = 0; i < buffer.Length; i++)
            {

                if (buffer[0] > 127)
                {
                    ///added by Gopal for CT ratio Bug
                    if (buffer.Length > 1)
                    ///added by Gopal for CT ratio Bug
                    {
                        if (bUnsignFlag == true)
                        {
                            bSignFlag = false;
                        }
                        else
                            bSignFlag = true;

                    }
                }
                sb.Append(buffer[i].ToString("X2"));
            }

            if (bSignFlag == true)
            {
                if (buffer.Length == 4)
                {
                    tempVal = Convert.ToInt64("FFFFFFFF", 16) - (Convert.ToInt64(sb.ToString(), 16) - 1);
                    return "-" + tempVal.ToString();
                }
                else
                {
                    tempVal = Convert.ToInt32("FFFF", 16) - (Convert.ToInt64(sb.ToString(), 16) - 1);
                    return "-" + tempVal.ToString();
                }

            }
            else
            {
                return Convert.ToInt64(sb.ToString(), 16).ToString();
            }
        }

        private bool ApplyInstanatScalarUnit()
        {
            
            try
            {
                if (dgvGeneralProfile.RowCount == 0 || dgvGeneralProfile.Rows[1].Cells["colValue"].Value == null)
                {
                    MessageBox.Show("No data Available.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }                
                string[] resultArr = new string[2];              
                string path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ScalarFile_Instant;
                if (System.IO.File.Exists(path) == false)
                {
                    MessageBox.Show("Please First Read Scaler Profile.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }           
                for (int i = 0; i < dgvGeneralProfile.RowCount; i++)
                {
                    if (dgvGeneralProfile.Rows[i].Cells["colAttribute"].Value.ToString() == "5")
                    {
                        continue;
                    }
                    resultArr = ServiceClass.ServiceInstance.GetScaleAndUnitsFromXMLFile(dgvGeneralProfile.Rows[i].Cells["colClass"].Value.ToString(), dgvGeneralProfile.Rows[i].Cells["colObis"].Value.ToString(), dgvGeneralProfile.Rows[i].Cells["colAttribute"].Value.ToString(), path);
                   // if (resultArr[0].Length >= 10) continue;
                    
                    dgvGeneralProfile.Rows[i].Cells["colValue"].Value = ServiceClass.ServiceInstance.AllignData(dgvGeneralProfile.Rows[i].Cells["colValue"].Value.ToString(), Convert.ToInt32(resultArr[0]));
                    dgvGeneralProfile.Rows[i].Cells["colValue"].Value += " " + resultArr[1];                     
                }
                return true;
            }
            catch (Exception Ex)
            {
                 MessageBox.Show(Ex.Message + "\n\n" + "Applying Scalar & Unit Error !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
        }       
        
        private void FillObject()
        {
            dgvGeneralProfile.RowCount = 0;
            dgvGeneralProfile.DataSource = null;
            try
            {
               
                string[] resultArr = new string[4];
                string path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ObjectFile_AdHocDisplayAutoScroll;
                if (cmbDisplaySelection.SelectedIndex == 1) path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ObjectFile_AdHocDisplayPushButton; 
                if (!System.IO.File.Exists(path))
                {
                    MessageBox.Show("Object File Not Found !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }
                DataSet dataSet = new DataSet();
                dataSet.ReadXml(path);

                if (dataSet != null && dataSet.Tables[0]!=null)
                {

                    for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
                    {
                        dgvGeneralProfile.Rows.Add();
                        dgvGeneralProfile.Rows[i].Cells[0].Value = i + 1;
                        dgvGeneralProfile.Rows[i].Cells[1].Value = dataSet.Tables[0].Rows[i][0].ToString();
                        dgvGeneralProfile.Rows[i].Cells[2].Value = dataSet.Tables[0].Rows[i][1].ToString();
                        dgvGeneralProfile.Rows[i].Cells[3].Value = dataSet.Tables[0].Rows[i][2].ToString();
                        dgvGeneralProfile.Rows[i].Cells[4].Value = dataSet.Tables[0].Rows[i][3].ToString();                    
                   }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void dgvGeneralProfile_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           int rIDX = dgvGeneralProfile.CurrentRow.Index;
           if (rIDX >= 0)
           {

                 if(dgvGeneralProfile.CurrentCell.ValueType == typeof(bool) )
                 {
                     if (dgvGeneralProfile.CurrentCell.Value != null) dgvGeneralProfile.CurrentCell.Value = !(bool)dgvGeneralProfile.CurrentCell.Value;
                     else dgvGeneralProfile.CurrentCell.Value = true;
                 }
           }
        }

        private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            int rIDX = 0;
            while (rIDX < dgvGeneralProfile.Rows.Count)
            {
                dgvGeneralProfile.Rows[rIDX++].Cells[6].Value = chkSelectAll.Checked; 
            }
        }

        private void cmbDisplaySelection_SelectedIndexChanged(object sender, EventArgs e)
        {
            chkSelectAll.Checked = false;
            FillObject();
            chkSelectAll.Checked = true;
        }

       

       
        
//-------------------------------------------End Functions---------------------------------------------------
                                        
    }
}
