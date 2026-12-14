using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Text;
using System.Xml.XPath;
using Utilities;
using System.Data;
using ApplicationInterface;
namespace App_1Phase
{
    public partial class frmLoadSwitchProfileDataReadout : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        AppSettings objappSettings = new AppSettings();
        LayerInterface objLI = new LayerInterface();
        byte[] HDLCCommand = new byte[200];       
        string data = string.Empty;

        public frmLoadSwitchProfileDataReadout()
        {
            InitializeComponent();
          
        }
               
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {

            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void lblCaptureobject_Click(object sender, EventArgs e)
        {
            try
            {
                dgvLoadSwitchProfile.RowCount = 0;
                dgvLoadSwitchProfile.ColumnCount = 0;
                dgvLoadSwitchProfile.DataSource = null;
                ts_ActionControl.Enabled = false;
                grpControls.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.ReadoutDataStracture.LoadSwitchReadoutOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) return;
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
                grpControls.Enabled = true;
            }

           
        }

        private void lblReadData_Click(object sender, EventArgs e)
        {
            byte Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Entry_descriptor;
            long RangeValue1 = 1;
            long RangeValue2 = 1;
            if (dgvLoadSwitchProfile.RowCount <= 0)
            {
                MessageBox.Show("No object Found, Please Capture object First!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            dgvLoadSwitchProfile.RowCount = 3;
            if (!ValidateForm()) return;
            
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            TextBox[] lstboxobject = new TextBox[] { };
            Application.DoEvents();
            if (chkLoadSwitchComplete.Checked) Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Null_descriptor;
            else if (chkLoadSwitchLast.Checked) { RangeValue2 = Convert.ToInt32(cmbLoadSwitchLast.Text); }
            else if (chkLoadSwitchByEntry.Checked)
            {
                RangeValue1 = Convert.ToInt32(cmbLoadSwitchFrom.Text); RangeValue2 = Convert.ToInt32(cmbLoadSwitchTo.Text);
            }
            else if (chkLoadSwitchByRange.Checked)
            {
                Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Range_descriptor;
            }
            else { MessageBox.Show("Please Select Atleast one option to Read!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            try
            {
                grpControls.Enabled = false;
                ts_ActionControl.Enabled = false;
                if (!objLI.ConnectToMeter()) return;
                if (chkLoadSwitchByRange.Checked)
                {
                    if (!objLI.ReadBlockFromMeter(DLMSDataStracture.ReadoutDataStracture.LoadSwitchReadoutOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data, Access_Selector, objLI.GetByteByEntry_DateType(dtPickerFrom.Value, dtPickerTo.Value))) return;
                }
                else
                {
                    if (!objLI.ReadBlockFromMeter(DLMSDataStracture.ReadoutDataStracture.LoadSwitchReadoutOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data, Access_Selector, objLI.GetByteByEntry_ValueType(RangeValue1, RangeValue2))) return;

                }
                objLI.DisplayStatusMsg("Uploading Data Please Wait...", false);
                if (!FillDataInGrid(GlobalObjects.objCOSEMLIB.BlockBuffer)) { objLI.DisplayStatusMsg("Data Display Error!", true); return; }
                if (!ApplyuScalarUnit()) return;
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
                grpControls.Enabled = true;
            }      
        }

        private bool ValidateForm()
        {
            int objint;
            if (chkLoadSwitchByEntry.Checked == true)
            {
                if (!int.TryParse(cmbLoadSwitchFrom.Text, out objint))
                {
                    MessageBox.Show("Invalid From Entry Selected !", "PowerTool", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                    return false;
                }
                if (!int.TryParse(cmbLoadSwitchTo.Text, out objint))
                {
                    MessageBox.Show("Invalid To Entry Selected !", "PowerTool", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                    return false;
                }
                if (Convert.ToInt32(cmbLoadSwitchFrom.Text) > Convert.ToInt32(cmbLoadSwitchTo.Text))
                {
                    MessageBox.Show("From Profile Should < To Profile", "PowerTool", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                    return false;
                }
            }

            if (chkLoadSwitchLast.Checked == true)
            {
                if (!int.TryParse(cmbLoadSwitchLast.Text, out objint))
                {
                    MessageBox.Show("Invalid Last Entry Selected !", "PowerTool", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                    return false;
                }
                
            }
            else if (chkLoadSwitchByRange.Checked)
            {
                if ((dtPickerTo.Value - dtPickerFrom.Value).TotalDays <= 0)
                {
                    MessageBox.Show("From Profile Should < To Profile", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                
            }
            return true;
        }

        private void lblExport_Click(object sender, EventArgs e)
        {
            if (dgvLoadSwitchProfile.RowCount > 1)
            {
                ServiceClass.ServiceInstance.ExportDataGridViewToExcel(dgvLoadSwitchProfile, 2, 3, true, "Daily Survey");
                return;
            }
            else
            {
                MessageBox.Show("No data to export.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

            nByteIndex++;       // Array 01
            capture_object_definition = Blockdata[nByteIndex];

            dgvLoadSwitchProfile.Columns.Add("colSNo", "S.No");
            dgvLoadSwitchProfile.Rows.Add(3);
            dgvLoadSwitchProfile.Rows[1].Frozen = true;
            dgvLoadSwitchProfile.Rows[2].Frozen = true;
            
            //dgvLSProfile.Columns.Add("col", "OBIS Code");
            //dgvLSProfile.Columns.Add("col3", "Attribute");
            //dgvLSProfile.Columns.Add("col4", "Parameter Name");

            //dgvLSProfile.Columns[0].Frozen = true;
            dgvLoadSwitchProfile.Rows[nRowIndex].Cells["colSNo"].Value = "Class ID";
            dgvLoadSwitchProfile.Rows[nRowIndex + 1].Cells["colSNo"].Value = "OBIS Code";
            dgvLoadSwitchProfile.Rows[nRowIndex + 2].Cells["colSNo"].Value = "Attribute";

            for (i = 0; i < capture_object_definition; i++)
            {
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

                string tempStr = ServiceClass.ServiceInstance.GetObisNameFromObisCode(nClassID, ServiceClass.ServiceInstance.ConvertObisCode(data, 10), attribute_index);
                dgvLoadSwitchProfile.Columns.Add("col" + tempStr, tempStr);

                dgvLoadSwitchProfile.Rows[nRowIndex].Cells[dgvLoadSwitchProfile.ColumnCount - 1].Value = nClassID;
                dgvLoadSwitchProfile.Rows[nRowIndex + 1].Cells[dgvLoadSwitchProfile.ColumnCount - 1].Value = data;
                dgvLoadSwitchProfile.Rows[nRowIndex + 2].Cells[dgvLoadSwitchProfile.ColumnCount - 1].Value = attribute_index;

                

                //nRowIndex++;
            }
             
            if (dgvLoadSwitchProfile.Columns.Count > 0)
                for (int j = 0; j < dgvLoadSwitchProfile.Columns.Count; j++)
                    dgvLoadSwitchProfile.Columns[j].SortMode = DataGridViewColumnSortMode.NotSortable;

            for (int rcnt = 0; rcnt < dgvLoadSwitchProfile.Rows.Count; rcnt++) dgvLoadSwitchProfile.Rows[rcnt].DefaultCellStyle.BackColor = Color.FromArgb(185, 214, 13);
           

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
            int capture_object_definition, no_of_records;
            string[] datavalue = new string[2];
            int i = 0;
            int nRowIndex = 0;            
            int nByteIndex = 0;            
            int Temp = 0;
            nByteIndex++;       // Array 01          
            nRowIndex = 0;          
            no_of_records = 0;
            if ((Blockdata[nByteIndex] & 0x80) == 0x80)
            {
                Temp = Blockdata[nByteIndex] & 0x0F;
                nByteIndex++;       // variable length encoding data type
                for (int ind = 0; ind < Temp; ind++)
                {
                    no_of_records = no_of_records << 8;
                    no_of_records = no_of_records | (int)Blockdata[nByteIndex];
                    nByteIndex++;
                }              
            }
            else
            {
                no_of_records = (int)Blockdata[nByteIndex];
                nByteIndex++;
            }               

                for (int k = 1; k <= no_of_records; k++)
                {                     
                    dgvLoadSwitchProfile.Rows.Add();
                    dgvLoadSwitchProfile.Rows[nRowIndex + 3].Cells[0].Value = nRowIndex + 1;                  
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
                        if (dgvLoadSwitchProfile.Rows[1].Cells[i + 1].Value.ToString() == "0.0.96.50.4.255") //---Reason for Disconnection
                        {
                            if(data == "1")data = "Remote Connect";
                            else if(data == "2")data = "Remote disconnect";
                            else if(data == "3")data = "Local connect";
                            else if(data == "4")data = "Local disconnect";
                            else if (data == "5") data = "Manual connect";
                            dgvLoadSwitchProfile.Rows[nRowIndex + 3].Cells[i + 1].Value = data;
                        }
                        else dgvLoadSwitchProfile.Rows[nRowIndex + 3].Cells[i + 1].Value = data; 
                        i++;
                    }                    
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
               
        private string FormatData(byte[] buffer)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < buffer.Length; i++)
            {
                sb.Append(buffer[i].ToString("X2"));
            }
            return Convert.ToInt64(sb.ToString(), 16).ToString();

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

        private bool ApplyuScalarUnit()
        {
            try
            {
                if (dgvLoadSwitchProfile.RowCount < 4)
                {
                     MessageBox.Show("Please click Read Data and then try.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                int i = 0;
                string[] resultArr = new string[2];

                
                string path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ScalarFile_LoadSwitch;
             

                
                if (System.IO.File.Exists(path) == false)
                {
                    MessageBox.Show("Please First Read Scaler Profile.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
                


                for (int j = 1; j < dgvLoadSwitchProfile.ColumnCount; j++)
                {
                    resultArr = ServiceClass.ServiceInstance.GetScaleAndUnitsFromXMLFile(dgvLoadSwitchProfile.Rows[i].Cells[j].Value.ToString(), dgvLoadSwitchProfile.Rows[i + 1].Cells[j].Value.ToString(), dgvLoadSwitchProfile.Rows[i + 2].Cells[j].Value.ToString(), path);

                    
                    if (j == dgvLoadSwitchProfile.ColumnCount)
                    {
                        break;
                    }

                    for (int k = 3; k < dgvLoadSwitchProfile.RowCount; k++)
                    {
                        dgvLoadSwitchProfile.Rows[k].Cells[j].Value = ServiceClass.ServiceInstance.AllignData(dgvLoadSwitchProfile.Rows[k].Cells[j].Value.ToString(), Convert.ToInt32(resultArr[0]));
                        dgvLoadSwitchProfile.Rows[k].Cells[j].Value += " " + resultArr[1];
                    }
                }
                return true;
                 
            }
            catch (Exception )
            {
                MessageBox.Show("Applying Scalar & Unit Error !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
        }
        private void EnableControl()
        {
            if (chkLoadSwitchLast.Checked) { cmbLoadSwitchLast.Enabled = true; cmbLoadSwitchFrom.Enabled = false; cmbLoadSwitchTo.Enabled = false; }
            else if (chkLoadSwitchByEntry.Checked) { cmbLoadSwitchLast.Enabled = false; cmbLoadSwitchFrom.Enabled = true; cmbLoadSwitchTo.Enabled = true; }
            else { cmbLoadSwitchLast.Enabled = false; cmbLoadSwitchFrom.Enabled = false; cmbLoadSwitchTo.Enabled = false; }
        }
        private void frmLoadSurvey_Load(object sender, EventArgs e)
        {
            //-----------------Load Switch Profile readouts-------------
            for (int i = 1; i <= 100; i++)
            {
                cmbLoadSwitchLast.Items.Add(i.ToString());
                cmbLoadSwitchFrom.Items.Add(i.ToString());
                cmbLoadSwitchTo.Items.Add(i.ToString());
            }
            cmbLoadSwitchLast.SelectedIndex = 0;
            cmbLoadSwitchFrom.SelectedIndex = 0;
            cmbLoadSwitchTo.SelectedIndex = 0;
            chkLoadSwitchComplete.Checked = true;
            //-------------------------------------------
            FillObject(); 
        }
               
        private void rdBtnReadComplete_Click(object sender, EventArgs e)
        {
            dtPickerFrom.Enabled = false;
            dtPickerTo.Enabled = false;
        }

        private void rdBtnReadBetween_Click(object sender, EventArgs e)
        {
            dtPickerFrom.Enabled = true;
            dtPickerTo.Enabled = true;
        }
 
        private void FillObject()
        {
            try
            {

                dgvLoadSwitchProfile.RowCount = 0;
                dgvLoadSwitchProfile.DataSource = null;

                dgvLoadSwitchProfile.Columns.Add("colSNo", "S.No");
                dgvLoadSwitchProfile.Rows.Add(3);
                dgvLoadSwitchProfile.Rows[1].Frozen = true;
                dgvLoadSwitchProfile.Rows[2].Frozen = true;
                dgvLoadSwitchProfile.Rows[0].Cells["colSNo"].Value = "Class ID";
                dgvLoadSwitchProfile.Rows[1].Cells["colSNo"].Value = "OBIS Code";
                dgvLoadSwitchProfile.Rows[2].Cells["colSNo"].Value = "Attribute";


                string[] resultArr = new string[4];
                string path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ObjectFile_LoadSwitchProfile;
                if (!System.IO.File.Exists(path))
                {
                    MessageBox.Show("Object File Not Found !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }
                DataSet dataSet = new DataSet();
                dataSet.ReadXml(path);

                if (dataSet != null && dataSet.Tables[0] != null)
                {

                    for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
                    {
                        dgvLoadSwitchProfile.Columns.Add("col" + i.ToString(), dataSet.Tables[0].Rows[i][3].ToString());
                        dgvLoadSwitchProfile.Rows[0].Cells[i + 1].Value = dataSet.Tables[0].Rows[i][0].ToString();
                        dgvLoadSwitchProfile.Rows[1].Cells[i + 1].Value = dataSet.Tables[0].Rows[i][1].ToString();
                        dgvLoadSwitchProfile.Rows[2].Cells[i + 1].Value = dataSet.Tables[0].Rows[i][2].ToString();

                    }

                }

                for (int rcnt = 0; rcnt < dgvLoadSwitchProfile.Rows.Count; rcnt++) dgvLoadSwitchProfile.Rows[rcnt].DefaultCellStyle.BackColor = Color.FromArgb(185, 214, 13);
            }
            catch (Exception)
            {
                MessageBox.Show("Unable To Fill Object!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void rdBtnReadComplete_CheckedChanged(object sender, EventArgs e)
        {
            EnableControl();
        }

        private void rdBtnReadLast_CheckedChanged(object sender, EventArgs e)
        {
            EnableControl();
        }

        private void rdBtnReadByEntry_CheckedChanged(object sender, EventArgs e)
        {
            EnableControl();
        }

        private void rdBtnReadByRange_CheckedChanged(object sender, EventArgs e)
        {
            EnableControl();
        }

       
       
    }
}
