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
    partial class frmLoadSurveyDataReadout : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        AppSettings objappSettings = new AppSettings();
        byte[] HDLCCommand = new byte[200];       
        string data = string.Empty;
        string[] TamperStarausPara = new string[] { "reserved", "ESD", "OV", "LV", "OC", "OL", "REV","ETH", "PFT", "MGT", "NDT", "SWT", "COT", "CCR", "RLYM", "RLY", };
        DataTable lsdatatable = new DataTable();
        public frmLoadSurveyDataReadout()
        {
            InitializeComponent();
          
        }

        private void frmLoadSurvey_Load(object sender, EventArgs e)
        {
            FillObject();
            dtPickerFrom.Value = dtPickerTo.Value = DateTime.Now;
        }

        private void lblCaptureobject_Click(object sender, EventArgs e)
        {
            try
            {
                dgvLSProfile.DataSource = null;
                dgvLSProfile.DataBindings.Clear(); 
                dgvLSProfile.RowCount = 0;
                dgvLSProfile.ColumnCount = 0;
                
                ts_ActionControl.Enabled = false;
                grpControl.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.ReadoutDataStracture.LoadSurveyReadoutOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) return;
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
                grpControl.Enabled = true;
            }
        }

        private void lblReadData_Click(object sender, EventArgs e)
        {
            if (rdBtnReadBetween.Checked)
            {
                if ((dtPickerTo.Value - dtPickerFrom.Value).TotalDays < 0) { MessageBox.Show("From Profile Should < To Profile", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            }
            try
            {
                lblCaptureobject_Click(this,e);                
                byte Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Entry_descriptor;      
                dgvLSProfile.RowCount = 3;
                ts_ActionControl.Enabled = false;
                grpControl.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();
                if (rdBtnReadComplete.Checked) Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Null_descriptor;
                if (!objLI.ConnectToMeter()) return;
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.ReadoutDataStracture.LoadSurveyReadoutOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data, Access_Selector, objLI.GetByteByEntry_DateType(dtPickerFrom.Value, dtPickerTo.Value))) return;
                objLI.DisplayStatusMsg("Uploading Data Please Wait...", false);
                if (!FillDataInGrid(GlobalObjects.objCOSEMLIB.BlockBuffer)) { objLI.DisplayStatusMsg("Data Display Error!", true); return; }
                if(!ApplyLoadSurveyScalarUnit())return;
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
                grpControl.Enabled = true;
            }
        }

        private void lblExport_Click(object sender, EventArgs e)
        {
            if (dgvLSProfile.RowCount > 1)
            {
                ServiceClass.ServiceInstance.ExportDataGridViewToExcel(dgvLSProfile, 2, 3, true, "Load Survey");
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
            args = new UpdateEventArgs(e.msg,e.isError);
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

            nByteIndex++;       // Array 01
            capture_object_definition = Blockdata[nByteIndex];
            lsdatatable.Rows.Clear();
            lsdatatable.Columns.Clear();
            dgvLSProfile.Columns.Add("colSNo", "S.No");
            dgvLSProfile.Rows.Add(3);
            dgvLSProfile.Rows[1].Frozen = true;
            dgvLSProfile.Rows[2].Frozen = true;
 
            dgvLSProfile.Rows[nRowIndex].Cells["colSNo"].Value = "Class ID";
            dgvLSProfile.Rows[nRowIndex + 1].Cells["colSNo"].Value = "OBIS Code";
            dgvLSProfile.Rows[nRowIndex + 2].Cells["colSNo"].Value = "Attribute";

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
                dgvLSProfile.Columns.Add("col" + tempStr, tempStr);

                dgvLSProfile.Rows[nRowIndex].Cells[dgvLSProfile.ColumnCount - 1].Value = nClassID;
                dgvLSProfile.Rows[nRowIndex + 1].Cells[dgvLSProfile.ColumnCount - 1].Value = data;
                dgvLSProfile.Rows[nRowIndex + 2].Cells[dgvLSProfile.ColumnCount - 1].Value = attribute_index;                
            }
              lsdatatable = FillMyTable(dgvLSProfile);

            return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
             
        }
        public static DataTable FillMyTable(DataGridView dgv)
        {
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            dt.TableName = "MyTable";
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                dt.Columns.Add(col.HeaderText);
            }
            foreach (DataGridViewRow gridRow in dgv.Rows)
            {
                if (gridRow.IsNewRow)
                    continue;
                DataRow dtRow = dt.NewRow();
                for (int i1 = 0; i1 < dgv.Columns.Count; i1++)
                    dtRow[i1] = (gridRow.Cells[i1].Value == null ? DBNull.Value : gridRow.Cells[i1].Value);
                dt.Rows.Add(dtRow);
            }
            return dt;

        }

        private bool FillDataInGrid(byte[] Blockdata)
        {
            try
            {
                string data = string.Empty;
                int capture_object_definition, no_of_records;            
                int i = 0;
                string[] datavalue = new string[2];
                int nRowIndex = 0;           
                int nByteIndex = 0;
                nRowIndex = 0;      
                no_of_records = 0;
               
                no_of_records = Utilities.DLMSDataStracture.GetRecordsCount(Blockdata, ref nByteIndex);
                      
                if (no_of_records <= 0) return false;
               
                for (int k = 1; k <= no_of_records; k++)
                {
                    lsdatatable.Rows.Add();
                    lsdatatable.Rows[nRowIndex + 3][0] = nRowIndex + 1;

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
                        //lsdatatable.Rows[nRowIndex + 3][i + 1] = data;
                        if (lsdatatable.Rows[1][i + 1].ToString() == "0.0.96.9.129.255" && data == "-258") lsdatatable.Rows[nRowIndex + 3][i + 1] = "--";
                        else lsdatatable.Rows[nRowIndex + 3][i + 1] = data;
                        //if (i == 5)
                        //{
                        //    string tampFlgStatus = Convert.ToString(Convert.ToInt32(data), 2);//"11021"
                        //    tampFlgStatus = tampFlgStatus.PadLeft(16, '0');
                        //    char[] bitstatus = tampFlgStatus.ToCharArray();
                        //    int tapstatCnt = 0;
                        //    string tapStatus = "";
                        //    while (tapstatCnt < tampFlgStatus.Length)
                        //    {
                        //        if (bitstatus[tapstatCnt] == '1') tapStatus += TamperStarausPara[tapstatCnt] + "/ ";
                        //        tapstatCnt++;
                        //    }


                        //    if (tapStatus.Length > 2) lsdatatable.Rows[nRowIndex + 3][i + 1] = tapStatus.Substring(0, tapStatus.LastIndexOf("/"));
                        //    else lsdatatable.Rows[nRowIndex + 3][i + 1] = "No Tamper";

                        //}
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

        private bool ApplyLoadSurveyScalarUnit()
        {
            try
            {
                if (lsdatatable.Rows.Count < 4) return false;
                
                int i = 0;
                string[] resultArr = new string[2];
                string path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ScalarFile_LoadSurvey;
                if (!System.IO.File.Exists(path))
                {
                    MessageBox.Show("Please First Read Scaler Profile.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
                for (int j = 1; j < dgvLSProfile.ColumnCount; j++)
                {
                    if (lsdatatable.Rows[i + 1][j].ToString() == "0.0.96.1.152.255") continue;
                    if (lsdatatable.Columns[j].ToString().Contains("Tamper")) continue;
                    resultArr = ServiceClass.ServiceInstance.GetScaleAndUnitsFromXMLFile(lsdatatable.Rows[i][j].ToString(), lsdatatable.Rows[i + 1][j].ToString(), lsdatatable.Rows[i + 2][j].ToString(), path);
                   
                    for (int k = 3; k < lsdatatable.Rows.Count; k++)
                    {
                        if (lsdatatable.Rows[k][j].ToString() != "--")
                        {
                            lsdatatable.Rows[k][j] = ServiceClass.ServiceInstance.AllignData(lsdatatable.Rows[k][j].ToString(), Convert.ToInt32(resultArr[0]));
                            lsdatatable.Rows[k][j] += " " + resultArr[1];
                        }
                    }
                }
                dgvLSProfile.Columns.Clear();
                dgvLSProfile.DataSource = lsdatatable;
                return true;
                 
            }
            catch (Exception)
            {
                dgvLSProfile.Columns.Clear();
                dgvLSProfile.DataSource = lsdatatable;
                MessageBox.Show("Applying Scalar & Unit Error !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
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
                 
                    dgvLSProfile.RowCount = 0;
                    dgvLSProfile.DataSource = null;

                    dgvLSProfile.Columns.Add("colSNo", "S.No");
                    dgvLSProfile.Rows.Add(3);
                    dgvLSProfile.Rows[1].Frozen = true;
                    dgvLSProfile.Rows[2].Frozen = true;
                    dgvLSProfile.Rows[0].Cells["colSNo"].Value = "Class ID";
                    dgvLSProfile.Rows[1].Cells["colSNo"].Value = "OBIS Code";
                    dgvLSProfile.Rows[2].Cells["colSNo"].Value = "Attribute";
                    
                 
                string[] resultArr = new string[4];
                string path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ObjectFile_LoadSurvey;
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
                            dgvLSProfile.Columns.Add("col" + i.ToString(), dataSet.Tables[0].Rows[i][3].ToString());

                            dgvLSProfile.Rows[0].Cells[i + 1].Value = dataSet.Tables[0].Rows[i][0].ToString();
                            dgvLSProfile.Rows[1].Cells[i + 1].Value = dataSet.Tables[0].Rows[i][1].ToString();
                            dgvLSProfile.Rows[2].Cells[i + 1].Value = dataSet.Tables[0].Rows[i][2].ToString();

                        }                        
                }
              //  for (int rcnt = 0; rcnt < dgvLSProfile.Rows.Count; rcnt++) dgvLSProfile.Rows[rcnt].DefaultCellStyle.BackColor = Color.FromArgb(185, 214, 13);
                
            }
            catch (Exception)
            {
                MessageBox.Show("Unable To Fill Object!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        
 
    }
}
