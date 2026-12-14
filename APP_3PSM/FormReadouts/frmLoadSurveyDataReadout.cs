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
using System.Collections;
using ApplicationInterface;
namespace APP_3Phase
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
        private bool istamperconfig = false;
        int TamperStatusdataPosition=-1;
        DataTable lsdatatable = new DataTable();
        DisplayParameterList objDip = new DisplayParameterList();
        Dictionary<string, string> tampaerstatus = new Dictionary<string, string>();

        string[] tampernamelist;

        public frmLoadSurveyDataReadout()
        {
            InitializeComponent();

        }

        private void frmLoadSurvey_Load(object sender, EventArgs e)
        {
            FillObject();
            dtPickerFrom.Value = dtPickerTo.Value = DateTime.Now;
            if (objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
            {
                tampernamelist = objDip.tampernamelist3PhaseNonSmart;
                tampaerstatus = objDip.FillEventStatusNonSmartMeter();

            }
            else
            {
                tampernamelist = objDip.tampernamelist3PhaseSmartMeter;
                tampaerstatus = objDip.FillEventStatusSmartMeter();
            }
         
            updatelablstamperdetails();

        }

     

        private void lblCaptureobject_Click(object sender, EventArgs e)
        {
            try
            {
                istamperconfig = false;
                dgvLSProfile.DataSource = null;
                dgvLSProfile.DataBindings.Clear();
                TamperStatusdataPosition = -1;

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
            
                int flgSelectection = 0;
                if (rdBtnReadBetween.Checked) flgSelectection = 1;

                if (flgSelectection == 0)
                { }
                else if (flgSelectection == 1)
                {

                    if ((dtPickerTo.Value - dtPickerFrom.Value).TotalDays <= 0)
                    {
                        MessageBox.Show("From Profile Should <= To Profile", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                }
                else { MessageBox.Show("Please Select Atleast one option to Read!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                lblCaptureobject_Click(sender, e);              
                 if (dgvLSProfile.Rows.Count == 0)
                {
                    MessageBox.Show("Please click  Capture Object and then try.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                byte Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Entry_descriptor;               
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();
                if (flgSelectection == 0) Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Null_descriptor;
            try
            {
                ts_ActionControl.Enabled = false;
                grpControl.Enabled = false;
                if (!objLI.ConnectToMeter()) return;
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.ReadoutDataStracture.LoadSurveyReadoutOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data, Access_Selector, objLI.GetByteByEntry_DateType(dtPickerFrom.Value, dtPickerTo.Value))) return;
                objLI.DisplayStatusMsg("Uploading Data Please Wait...", false);
                if (!FillDataInGrid(GlobalObjects.objCOSEMLIB.BlockBuffer)) { objLI.DisplayStatusMsg("Data Display Error!", true); return; }
                if (!ApplyLoadSurveyScalarUnit()) return;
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
                ServiceClass.ServiceInstance.ExportDataGridViewToExcel(dgvLSProfile, 2, 3, true, "LoadSurvey");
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
                string tamperstatus_ClassID = string.Empty;
                string tamperstatus_OBIS = string.Empty;
                string tamperstatus_Attribute = string.Empty;
                string tamperstatus_Label = string.Empty;

                nByteIndex++;       // Array 01
                
                capture_object_definition = Blockdata[nByteIndex];
                lsdatatable.Rows.Clear();
                lsdatatable.Columns.Clear();
               // lsdatatable.Columns.Add("S.No");

                dgvLSProfile.Columns.Add("colSNo", "S.No");
                //lsdatatable.Rows.Add(3);
                dgvLSProfile.Rows.Add(3);
                dgvLSProfile.Rows[1].Frozen = true;
                dgvLSProfile.Rows[2].Frozen = true;

                //lsdatatable.Rows[nRowIndex]["S.No"] = "Class ID";
                //lsdatatable.Rows[nRowIndex]["S.No"] = "OBIS Code";
                //lsdatatable.Rows[nRowIndex]["S.No"] = "Attribute";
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

                    if (tempStr.ToUpper() == "Tamper status flag".ToUpper()) 
                    {
                        TamperStatusdataPosition = i;
                        istamperconfig = true; /*dgvLSProfile.Columns.Add("Tamper status flag", "Tamper status flag");*/
                        tamperstatus_Label = tempStr;
                        tamperstatus_ClassID = nClassID.ToString();
                        tamperstatus_OBIS = data;
                        tamperstatus_Attribute = attribute_index.ToString();
                    }
                    else
                    {
                        dgvLSProfile.Columns.Add("col" + tempStr, tempStr);
                        dgvLSProfile.Rows[nRowIndex].Cells[dgvLSProfile.ColumnCount - 1].Value = nClassID;
                        dgvLSProfile.Rows[nRowIndex + 1].Cells[dgvLSProfile.ColumnCount - 1].Value = data;
                        dgvLSProfile.Rows[nRowIndex + 2].Cells[dgvLSProfile.ColumnCount - 1].Value = attribute_index;

                    }                    

                }
                if (istamperconfig)
                {
                    
                    dgvLSProfile.Columns.Add("col" + tamperstatus_Label, tamperstatus_Label);
                    dgvLSProfile.Rows[nRowIndex].Cells[dgvLSProfile.ColumnCount - 1].Value = tamperstatus_ClassID;
                    dgvLSProfile.Rows[nRowIndex + 1].Cells[dgvLSProfile.ColumnCount - 1].Value = tamperstatus_OBIS;
                    dgvLSProfile.Rows[nRowIndex + 2].Cells[dgvLSProfile.ColumnCount - 1].Value = tamperstatus_Attribute;
                }
                 lsdatatable = fillmytable();







               
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        private DataTable fillmytable()
        {
             DataSet ds = new DataSet();
             DataTable dt = new DataTable();
             dt.TableName = "MyTable";
             foreach (DataGridViewColumn col in dgvLSProfile.Columns)
             {
                 dt.Columns.Add(col.HeaderText);
             }
             foreach (DataGridViewRow gridRow in dgvLSProfile.Rows)
            {
                if (gridRow.IsNewRow)
                    continue;
                DataRow dtRow = dt.NewRow();
                for (int i1 = 0; i1 < dgvLSProfile.Columns.Count; i1++)
                    dtRow[i1] = (gridRow.Cells[i1].Value == null ? DBNull.Value : gridRow.Cells[i1].Value);
                dt.Rows.Add(dtRow);
            }
             return dt;

        }

        private bool FillDataInGrid(byte[] Blockdata)
        {
            try
            {
               
                string[] datavalue = new string[2];
                string data = string.Empty;
                int capture_object_definition, no_of_records;
                int i = 0;
                int nRowIndex = 0;
                int nByteIndex = 0;
                nRowIndex = 0;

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
                    int itamperrow = 0;

                    while (i < capture_object_definition)
                    {
                        datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, false);
                        if (datavalue == null) { i++; continue; }
                        data = datavalue[0];
                        nByteIndex = Convert.ToInt32(datavalue[1]);

                        if (i == TamperStatusdataPosition && dgvLSProfile.Columns[dgvLSProfile.ColumnCount - 1].HeaderText.Contains("Tamper"))
                        { 
                            itamperrow = 1;
                            int intValue = int.Parse(data);
                            
                            byte[] intBytes = BitConverter.GetBytes(intValue);

                            BitArray b = new BitArray(intBytes);

                            string strtamperstatus = "";

                            int icnt = 31;

                            for (icnt = tampaerstatus.Count; icnt > 0; icnt--)
                            {
                                if (b[tampaerstatus.Count - icnt]) strtamperstatus += tampaerstatus.Values.ElementAt(tampaerstatus.Count - icnt);
                                if (tampaerstatus.Values.ElementAt(tampaerstatus.Count - icnt).Contains("RLYC") && b[tampaerstatus.Count - icnt] == true)
                                    strtamperstatus =  strtamperstatus.Replace("RLYC","RLYD");
                                else if (tampaerstatus.Values.ElementAt(tampaerstatus.Count - icnt).Contains("RLYC") && b[tampaerstatus.Count - icnt] == false)
                                {
                                    if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH) strtamperstatus += "RLYC/";
                                }
                            }

                            lsdatatable.Rows[nRowIndex + 3][dgvLSProfile.ColumnCount - 1] = strtamperstatus;
                        }
                        else
                        {
                            lsdatatable.Rows[nRowIndex + 3][i + 1 - itamperrow] = data;
                           

                        }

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
                if(lsdatatable.Rows.Count < 4) return false;
                //if (dgvLSProfile.RowCount < 4) return false;

                int i = 0;
                string[] resultArr = new string[2];
                string path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ScalarFile_LoadSurvey;
                if (!System.IO.File.Exists(path))
                {
                    MessageBox.Show("Please First Read Scaler Profile.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
                for (int j = 1; j < dgvLSProfile.ColumnCount; j++)
                {
                    //if (lsdatatable.Rows[i + 1].Cells[j].Value.ToString() == "0.0.96.1.152.255") continue;
                    if (lsdatatable.Rows[i + 1][j].ToString() == "0.0.96.1.152.255") continue;
                    //if (dgvLSProfile.Columns[j].HeaderText.Contains("Tamper")) continue;
                    if (lsdatatable.Columns[j].ToString().Contains("Tamper")) continue;
//                    resultArr = ServiceClass.ServiceInstance.GetScaleAndUnitsFromXMLFile(dgvLSProfile.Rows[i].Cells[j].Value.ToString(), dgvLSProfile.Rows[i + 1].Cells[j].Value.ToString(), dgvLSProfile.Rows[i + 2].Cells[j].Value.ToString(), path);
                    resultArr = ServiceClass.ServiceInstance.GetScaleAndUnitsFromXMLFile(lsdatatable.Rows[i][j].ToString(), lsdatatable.Rows[i + 1][j].ToString(), lsdatatable.Rows[i + 2][j].ToString(), path);

                    for (int k = 3; k < lsdatatable.Rows.Count; k++)
                    {
                        lsdatatable.Rows[k][j] = ServiceClass.ServiceInstance.AllignData(lsdatatable.Rows[k][j].ToString(), Convert.ToInt32(resultArr[0]));
                        lsdatatable.Rows[k][j] += " " + resultArr[1];
                    }
                }

                dgvLSProfile.Columns.Clear();
                dgvLSProfile.DataSource = lsdatatable;

                //if (dgvLSProfile.Columns.Count > 0)
                //    for (int j = 0; j < dgvLSProfile.Columns.Count; j++)
                //        dgvLSProfile.Columns[j].SortMode = DataGridViewColumnSortMode.NotSortable;

                //if (istamper)
                //    dgvLSProfile.Columns[2].DisplayIndex = dgvLSProfile.ColumnCount - 1;

                return true;

            }
            catch (Exception)
            {
                dgvLSProfile.Columns.Clear();
                dgvLSProfile.DataSource = lsdatatable;

                //if (dgvLSProfile.Columns.Count > 0)
                //    for (int j = 0; j < dgvLSProfile.Columns.Count; j++)
                //        dgvLSProfile.Columns[j].SortMode = DataGridViewColumnSortMode.NotSortable;

                //if (istamper)
                //    dgvLSProfile.Columns[2].DisplayIndex = dgvLSProfile.ColumnCount - 1;

                MessageBox.Show("Applying Scalar & Unit Error !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                objLI.DisplayStatusMsg("Applying Scalar & Unit Error !", true);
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

                //dgvLSProfile.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

                string[] resultArr = new string[4];
                string path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ObjectFile_LoadSurvey;
                if (!System.IO.File.Exists(path))
                {
                    MessageBox.Show("Object File Not Found !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }
                DataSet dataSet = new DataSet();
                dataSet.ReadXml(path);
                int colStart = 0;
                if (dataSet != null && dataSet.Tables[0] != null)
                {
                    int flgTamperStatus = -1;
                    int cellcnt = 0;
                    for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
                    {
                        if (dataSet.Tables[0].Rows[i][3].ToString().ToUpper() == "Tamper Status Flag".ToUpper()) flgTamperStatus = i;
                        else
                        {
                            dgvLSProfile.Columns.Add("col" + cellcnt.ToString(), dataSet.Tables[0].Rows[i][3].ToString());
                            dgvLSProfile.Rows[0].Cells[cellcnt + 1].Value = dataSet.Tables[0].Rows[i][0].ToString();
                            dgvLSProfile.Rows[1].Cells[cellcnt + 1].Value = dataSet.Tables[0].Rows[i][1].ToString();
                            dgvLSProfile.Rows[2].Cells[cellcnt + 1].Value = dataSet.Tables[0].Rows[i][2].ToString();
                            colStart++;
                            cellcnt++;
                        }

                    }
                    if (flgTamperStatus >= 0)
                    {
                        dgvLSProfile.Columns.Add("col" + flgTamperStatus.ToString(), dataSet.Tables[0].Rows[flgTamperStatus][3].ToString());
                        dgvLSProfile.Rows[0].Cells[flgTamperStatus + 1].Value = dataSet.Tables[0].Rows[flgTamperStatus][0].ToString();
                        dgvLSProfile.Rows[1].Cells[flgTamperStatus + 1].Value = dataSet.Tables[0].Rows[flgTamperStatus][1].ToString();
                        dgvLSProfile.Rows[2].Cells[flgTamperStatus + 1].Value = dataSet.Tables[0].Rows[flgTamperStatus][2].ToString();
                    }

                }

                //-------------------------------Tamper Status Colun Added-------------------------------------------




                for (int i = colStart; i < dgvLSProfile.ColumnCount - 1; i++)
                {
                    dgvLSProfile.Rows[0].Cells[i + 1].Value = dgvLSProfile.Rows[0].Cells[colStart].Value;
                    dgvLSProfile.Rows[1].Cells[i + 1].Value = dgvLSProfile.Rows[1].Cells[colStart].Value;
                    dgvLSProfile.Rows[2].Cells[i + 1].Value = dgvLSProfile.Rows[2].Cells[colStart].Value;
                }

               // for (int rcnt = 0; rcnt < dgvLSProfile.Rows.Count; rcnt++) dgvLSProfile.Rows[rcnt].DefaultCellStyle.BackColor = Color.FromArgb(185, 214, 13);

            }
            catch (Exception)
            {
                MessageBox.Show("Unable To Fill Object!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }

        private void updatelablstamperdetails()
        {
            for (int i = 1; i <= tampaerstatus.Count; i++)
            {
                Label lb = (Label)panel1.Controls["lbval" + i.ToString()];
                lb.Text = tampaerstatus.Values.ElementAt(i - 1).Replace("/", ":");

                lb = (Label)panel1.Controls["lbkey" + i.ToString()];
                lb.Text = tampaerstatus.Keys.ElementAt(i - 1);
            }

        }

        private void dgvLSProfile_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

    }
}
