using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml.XPath;
using Utilities;
using ApplicationInterface;
namespace App_1Phase
{
    public partial class frmTamperDataReadout : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        AppSettings objappSettings = new AppSettings();
        byte[] HDLCCommand = new byte[200];     
        string data = string.Empty;
        DataGridView[] dgvTamperGrid;
        int tamperReadflg = 0;
      
        public frmTamperDataReadout()
        {
            InitializeComponent();
            if (objappSettings.GetMeterMode() != 0)
            {
                tabControlTamper.TabPages.Remove(tabPageCompartment7);
                dgvTamperGrid = new DataGridView[] { dgvTamperCompartment1, dgvTamperCompartment2, dgvTamperCompartment3, dgvTamperCompartment4, dgvTamperCompartment5, dgvTamperCompartment6 };
            }
            else dgvTamperGrid = new DataGridView[] { dgvTamperCompartment1, dgvTamperCompartment2, dgvTamperCompartment3, dgvTamperCompartment4, dgvTamperCompartment5, dgvTamperCompartment6, dgvTamperCompartment7, dgvTamperCompartment8 };
            
        }

        private void TamperProfile_Load(object sender, EventArgs e)
        {
            for (int i = 1; i <= 100; i++)
            {
                cmbBoxLast.Items.Add(i.ToString());
                cmbBoxFrom.Items.Add(i.ToString());
                cmbBoxTo.Items.Add(i.ToString());
            }
            cmbBoxLast.SelectedIndex = 0;
            cmbBoxFrom.SelectedIndex = 0;
            cmbBoxTo.SelectedIndex = 0;
            FillObject();
            EnableControl();
            
        }

        private void EnableControl()
        {
            if (rdBtnReadLast.Checked) { cmbBoxLast.Enabled = true; cmbBoxFrom.Enabled = false; cmbBoxTo.Enabled = false; dtPickerFrom.Enabled = false; dtPickerTo.Enabled = false; }
            else if (rdBtnReadBetween.Checked) { cmbBoxLast.Enabled = false; cmbBoxFrom.Enabled = true; cmbBoxTo.Enabled = true; dtPickerFrom.Enabled = false; dtPickerTo.Enabled = false; }
            else if (rdBtnReadBwByEntry.Checked) { cmbBoxLast.Enabled = false; cmbBoxFrom.Enabled = false; cmbBoxTo.Enabled = false; dtPickerFrom.Enabled = true; dtPickerTo.Enabled = true; }
            else { cmbBoxLast.Enabled = false; cmbBoxFrom.Enabled = false; cmbBoxTo.Enabled = false; dtPickerFrom.Enabled = false; dtPickerTo.Enabled = false; }
        }
        private void lblReadData_Click(object sender, EventArgs e)
        {
            if (rdBtnReadBetween.Checked)
            {
                if (cmbBoxFrom.SelectedIndex > cmbBoxTo.SelectedIndex) { MessageBox.Show("From Profile Should <= To Profile !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            }
            else if (rdBtnReadBwByEntry.Checked)
            {
                if ((dtPickerTo.Value - dtPickerFrom.Value).TotalDays <= 0) { MessageBox.Show("From Profile Should <= To Profile !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            }
            try
            {
                 
                byte Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Entry_descriptor;
                byte RangeValue1 = 1;
                byte RangeValue2 = 1;
                if (!ValidateForm()) return;
                dgvTamperGrid[tamperReadflg].RowCount = 3;                 
                ts_ActionControl.Enabled = false;
                tabControlTamper.Enabled = false;
                grpControls.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();
                if (rdBtnReadComplete.Checked) Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Null_descriptor;
                else if (rdBtnReadLast.Checked) { RangeValue2 = Convert.ToByte(cmbBoxLast.Text);}
                else if (rdBtnReadBetween.Checked) { RangeValue1 = Convert.ToByte(cmbBoxFrom.Text); RangeValue2 = Convert.ToByte(cmbBoxTo.Text); }
                else if (rdBtnReadBwByEntry.Checked) { Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Range_descriptor; }
                else { MessageBox.Show("Please Select Atleast one option to Read!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                if (!objLI.ConnectToMeter()) return;
                if (rdBtnReadBwByEntry.Checked)
                {
                    if (!objLI.ReadBlockFromMeter(GetSelectedScalarObjectOBIS(tamperReadflg), lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data, Access_Selector, objLI.GetByteByEntry_DateType(dtPickerFrom.Value, dtPickerTo.Value))) return;
                }
                else
                {
                    if (!objLI.ReadBlockFromMeter(GetSelectedScalarObjectOBIS(tamperReadflg), lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data, Access_Selector, objLI.GetByteByEntry_ValueType(RangeValue1, RangeValue2))) return;
                
                }
                objLI.DisplayStatusMsg("Uploading Data Please Wait...", false);
                if(!FillDataInGrid(GlobalObjects.objCOSEMLIB.BlockBuffer, dgvTamperGrid[tamperReadflg])){ objLI.DisplayStatusMsg("Data Display Error!", true); return; }
                if (!ApplyScalarUnit(dgvTamperGrid[tamperReadflg])) return;
                if (!ApplyTamperEventCodeParameterName()) return;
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
                tabControlTamper.Enabled = true;
            }
 
        }

        private void lblCaptureobject_Click(object sender, EventArgs e)
        {
            try
            {
                dgvTamperGrid[tamperReadflg].RowCount = 0;
                dgvTamperGrid[tamperReadflg].ColumnCount = 0;
                dgvTamperGrid[tamperReadflg].DataSource = null;
                ts_ActionControl.Enabled = false;
                grpControls.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                if (!objLI.ReadBlockFromMeter(GetSelectedScalarObjectOBIS(tamperReadflg), lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) return;
                if (!FillObjectInGrid(GlobalObjects.objCOSEMLIB.BlockBuffer, dgvTamperGrid[tamperReadflg])) { objLI.DisplayStatusMsg("Data Display Error!", true); return; }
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

        private void lblExport_Click(object sender, EventArgs e)
        {
        
             try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("Exporting Data Please Wait...", false);
                this.Cursor = Cursors.WaitCursor;
                System.Data.DataSet EXCELLDS = new DataSet();
                System.Data.DataTable dt = new System.Data.DataTable();
                if (dgvTamperCompartment1.RowCount > 3)
                {
                    dt = ServiceClass.ServiceInstance.GetGridDataTable("Tamper_Voltage", dgvTamperCompartment1);
                    if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                }
                if (dgvTamperCompartment2.RowCount > 3)
                {
                    dt = ServiceClass.ServiceInstance.GetGridDataTable("Tamper_Current", dgvTamperCompartment2);
                    if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                }
                if (dgvTamperCompartment3.RowCount > 3)
                {
                    dt = ServiceClass.ServiceInstance.GetGridDataTable("Tamper_Power", dgvTamperCompartment3);
                    if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                }
                if (dgvTamperCompartment4.RowCount > 3)
                {
                    dt = ServiceClass.ServiceInstance.GetGridDataTable("Tamper_Transaction", dgvTamperCompartment4);
                    if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                }
                if (dgvTamperCompartment5.RowCount > 3)
                {
                    dt = ServiceClass.ServiceInstance.GetGridDataTable("Tamper_Others", dgvTamperCompartment5);
                    if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                }
                if (dgvTamperCompartment6.RowCount > 3)
                {
                    dt = ServiceClass.ServiceInstance.GetGridDataTable("Tamper_NonRollOver", dgvTamperCompartment6);
                    if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                }
                if (dgvTamperCompartment7.RowCount > 3)
                {
                    dt = ServiceClass.ServiceInstance.GetGridDataTable("Tamper_Disconnect", dgvTamperCompartment7);
                    if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                }
                if (dgvTamperCompartment7.RowCount > 3)
                {
                    dt = ServiceClass.ServiceInstance.GetGridDataTable("Tamper_UtilitySpecific", dgvTamperCompartment8);
                    if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                }
                if (EXCELLDS.Tables.Count <= 0) { objLI.DisplayStatusMsg("No Data To Export !", true); return; }
                {
                    ServiceClass.ServiceInstance.ExportDataSetToExcell(EXCELLDS);
                    objLI.DisplayStatusMsg("Data Exported !", false);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable To Export Data !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                objLI.DisplayStatusMsg("Unable To Export Data !", false);
                return;
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {

            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        public static byte[] GetSelectedScalarObjectOBIS(int tamperReadflg)
        {
            byte[] selectedOBIS = new byte[6];
            switch (tamperReadflg)
            {
                case 0:
                    selectedOBIS = DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment1;
                    break;
                case 1:
                    selectedOBIS = DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment2;
                    break;
                case 2:
                    selectedOBIS = DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment3;
                    break;
                case 3:
                    selectedOBIS = DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment4;
                    break;
                case 4:
                    selectedOBIS = DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment5;
                    break;
                case 5:
                    selectedOBIS = DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment6;
                    break;
                case 6:
                    selectedOBIS = DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment7;
                    break;
                case 7:
                    selectedOBIS = DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment12_UtilitySpecefic;
                    break;
                case 8:
                    selectedOBIS = DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment9;
                    break;
                
            }
            return selectedOBIS;
        }

        private bool ValidateForm()
        {
            if (rdBtnReadBetween.Checked == true)
            {
                if (Convert.ToByte(cmbBoxFrom.Text) > Convert.ToByte(cmbBoxTo.Text))
                {
                    MessageBox.Show("The From value can not be greater than To value.", "PowerTool", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                    return false;
                }
            }
            return true;
        }

        private bool FillObjectInGrid(byte[] Blockdata, DataGridView dgvTamper)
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

                dgvTamper.Columns.Add("colSNo", "S.No");

                dgvTamper.Rows.Add(3);
                dgvTamper.Rows[1].Frozen = true;
                dgvTamper.Rows[2].Frozen = true;
               

                dgvTamper.Rows[nRowIndex].Cells["colSNo"].Value = "Class ID";
                dgvTamper.Rows[nRowIndex + 1].Cells["colSNo"].Value = "OBIS Code";
                dgvTamper.Rows[nRowIndex + 2].Cells["colSNo"].Value = "Attribute";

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
                    dgvTamper.Columns.Add("col" + tempStr, tempStr);

                    dgvTamper.Rows[nRowIndex].Cells[dgvTamper.ColumnCount - 1].Value = nClassID;
                    dgvTamper.Rows[nRowIndex + 1].Cells[dgvTamper.ColumnCount - 1].Value = data;
                    dgvTamper.Rows[nRowIndex + 2].Cells[dgvTamper.ColumnCount - 1].Value = attribute_index;

                    //nRowIndex++;
                }

                dgvTamper.Rows[0].DefaultCellStyle.BackColor = Color.FromArgb(185, 214, 13);
                dgvTamper.Rows[1].DefaultCellStyle.BackColor = Color.FromArgb(185, 214, 13);
                dgvTamper.Rows[2].DefaultCellStyle.BackColor = Color.FromArgb(185, 214, 13);
                if (dgvTamper.Columns.Count > 0)
                    for (int j = 0; j < dgvTamper.Columns.Count; j++)
                    {
                        dgvTamper.Columns[j].SortMode = DataGridViewColumnSortMode.NotSortable;
                       
                    }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
             
        }

        private void FillObject()
        {
            try
            {
                int totalgvCount = 0;
                while (totalgvCount < dgvTamperGrid.Length)
                {
                    dgvTamperGrid[totalgvCount].RowCount = 0;
                    dgvTamperGrid[totalgvCount].DataSource = null;

                    dgvTamperGrid[totalgvCount].Columns.Add("colSNo", "S.No");
                    dgvTamperGrid[totalgvCount].Rows.Add(3);
                    dgvTamperGrid[totalgvCount].Rows[1].Frozen = true;
                    dgvTamperGrid[totalgvCount].Rows[2].Frozen = true;
                    dgvTamperGrid[totalgvCount].Rows[0].Cells["colSNo"].Value = "Class ID";
                    dgvTamperGrid[totalgvCount].Rows[1].Cells["colSNo"].Value = "OBIS Code";
                    dgvTamperGrid[totalgvCount].Rows[2].Cells["colSNo"].Value = "Attribute";
                    totalgvCount++;                   
                }        
                string[] resultArr = new string[4];
                string path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ObjectFile_Tamper;
                if (!System.IO.File.Exists(path))
                {
                    MessageBox.Show("Object File Not Found !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }
                DataSet dataSet = new DataSet();
                dataSet.ReadXml(path);
                totalgvCount = 0;
                if (dataSet != null && dataSet.Tables[0] != null)
                {       
                    while (totalgvCount < dgvTamperGrid.Length)
                    {
                       for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
                      {
                        dgvTamperGrid[totalgvCount].Columns.Add("col" + i.ToString(), dataSet.Tables[0].Rows[i][3].ToString());
                        dgvTamperGrid[totalgvCount].Rows[0].Cells[i+1].Value = dataSet.Tables[0].Rows[i][0].ToString();
                        dgvTamperGrid[totalgvCount].Rows[1].Cells[i+1].Value = dataSet.Tables[0].Rows[i][1].ToString();
                        dgvTamperGrid[totalgvCount].Rows[2].Cells[i+1].Value = dataSet.Tables[0].Rows[i][2].ToString();
                        
                                               
                      }
                       if (dgvTamperGrid[totalgvCount].Columns.Count > 0)
                       {
                           for (int j = 0; j < dgvTamperGrid[totalgvCount].Columns.Count; j++)
                               dgvTamperGrid[totalgvCount].Columns[j].SortMode = DataGridViewColumnSortMode.NotSortable;
                       }

                       for (int i = 0; i < dgvTamperGrid[totalgvCount].Rows.Count; i++)
                         {

                             dgvTamperGrid[totalgvCount].Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(185, 214, 13);

                         }
                         totalgvCount++;
                   }
                    
                }

               
            }
            catch (Exception)
            {
                MessageBox.Show("Unable To Fill Object!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }            

        private bool FillDataInGrid(byte[] Blockdata, DataGridView dgvTamper)
        {
            try
            {
                string data = string.Empty;
                int capture_object_definition, no_of_records;
                string[] datavalue = new string[2];
                //int attribute_index;
                int i = 0;
                int serialNo = 1;
                int nRowIndex = 0;
                if (rdBtnReadBetween.Checked) serialNo = Convert.ToInt16(cmbBoxFrom.Text.Trim());
                //int nClassID = 0;
                int nByteIndex = 0;
                nByteIndex++;       // Array 01
                no_of_records = Utilities.DLMSDataStracture.GetRecordsCount(Blockdata, ref nByteIndex);

                if (no_of_records <= 0) return false;

                for (int k = 1; k <= no_of_records; k++)
                {

                    dgvTamper.Rows.Add();
                    dgvTamper.Rows[nRowIndex + 3].Cells[0].Value = serialNo++;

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
                        dgvTamper.Rows[nRowIndex + 3].Cells[i + 1].Value = data;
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

        private void rdBtnReadComplete_Click(object sender, EventArgs e)
        {
            cmbBoxLast.Enabled = false;
            cmbBoxFrom.Enabled = false;
            cmbBoxTo.Enabled = false;
        }

        private void rdBtnReadLast_Click(object sender, EventArgs e)
        {
            cmbBoxLast.Enabled = true;
            cmbBoxFrom.Enabled = false;
            cmbBoxTo.Enabled = false;
        }

        private void rdBtnReadBetween_Click(object sender, EventArgs e)
        {
            cmbBoxLast.Enabled = false;
            cmbBoxFrom.Enabled = true;
            cmbBoxTo.Enabled = true;
        }

        private bool ApplyTamperEventCodeParameterName()
        {
            try
            {
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<int, string> EventCodeList = objdispara.GetTamperCodeParameterList();
                DataGridView dgvTamper = dgvTamperGrid[tamperReadflg];
                if (dgvTamper.RowCount < 4)
                {
                    MessageBox.Show("Please click Read Data and then try.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }               
                for (int j = 3; j < dgvTamper.RowCount; j++)
                {
                    if (EventCodeList.ContainsKey(Convert.ToInt16(dgvTamper.Rows[j].Cells[2].Value)))
                    {
                        string pataname = EventCodeList[Convert.ToInt16(dgvTamper.Rows[j].Cells[2].Value)]; 
                        dgvTamper.Rows[j].Cells[2].Value = dgvTamper.Rows[j].Cells[2].Value + " - " + pataname;
                    }
                }
                                   
                return true;
            }
            catch (Exception)
            {
                MessageBox.Show("Applying Event Code Parameter Name Error !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
        }

        private bool ApplyScalarUnit(DataGridView dv)
        {
            try
            {
                if (dv.RowCount <= 3)
                {
                    MessageBox.Show("No data Available.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                string[] resultArr = new string[2];
                string path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ScalarFile_Tamper;
                if (tamperReadflg == 7) path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ScalarFile_UtilitySpeceficEvent;
                if (System.IO.File.Exists(path) == false)
                {
                    MessageBox.Show("Please First Read Scaler Profile.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
                for (int colCnt = 1; colCnt < dv.ColumnCount; colCnt++)
                {
                    resultArr = ServiceClass.ServiceInstance.GetScaleAndUnitsFromXMLFile(dv.Rows[0].Cells[colCnt].Value.ToString(), dv.Rows[1].Cells[colCnt].Value.ToString(), dv.Rows[2].Cells[colCnt].Value.ToString(), path);

                        for (int rowCnt = 3; rowCnt < dv.RowCount; rowCnt++)
                        {
                        {
                            dv.Rows[rowCnt].Cells[colCnt].Value = ServiceClass.ServiceInstance.AllignData(dv.Rows[rowCnt].Cells[colCnt].Value.ToString(), Convert.ToInt32(resultArr[0]));
                            dv.Rows[rowCnt].Cells[colCnt].Value += " " + resultArr[1];
                        }
                    }
                }
                return true;
            }
            catch (Exception)
            {
                MessageBox.Show("Applying Scalar & Unit Error !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
        }
        private bool ApplyTamperScalarUnit()
        {
            try
            {

                DataGridView dgvTamper = dgvTamperGrid[tamperReadflg];
                if (dgvTamper.RowCount < 4)
                {
                    MessageBox.Show("Please click Read Data and then try.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                int i = 1;

                string path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ScalarFile_Tamper;// @"\E350_TempTamperScalarProfile.xml";

                if (System.IO.File.Exists(path) == false)
                {
                    MessageBox.Show("Please First Read Scaler Profile.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }



                XPathNavigator nav;
                XPathDocument docNav;

                docNav = new XPathDocument(@path);
                nav = docNav.CreateNavigator();
                nav.MoveToRoot();
                nav.MoveToFirstChild();
                nav.MoveToFirstChild();


                do
                {
                    //Find the first element.
                    if (nav.NodeType == XPathNodeType.Element)
                    {
                        if (nav.Name == "DLMS")
                        {
                            //Determine whether children exist.
                            if (nav.HasChildren == true)
                            {
                                //Move to the first child.
                                nav.MoveToFirstChild();

                                //Loop through all of the children.
                                do
                                {
                                    //Check for EVENT attributes.
                                    if (nav.Name == "Scale")
                                    {

                                        for (int j = 3; j < dgvTamper.RowCount; j++)
                                        {

                                            dgvTamper.Rows[j].Cells[i].Value = ServiceClass.ServiceInstance.AllignData(dgvTamper.Rows[j].Cells[i].Value.ToString(), Convert.ToInt32(nav.Value));
                                        }

                                    }
                                    else if (nav.Name == "Unit")
                                    {

                                        for (int j = 3; j < dgvTamper.RowCount; j++)
                                        {
                                            dgvTamper.Rows[j].Cells[i].Value += " " + nav.Value;
                                        }

                                    }

                                } while (nav.MoveToNext());
                                i++;
                            }
                        }
                    }
                    nav.MoveToParent();
                } while (nav.MoveToNext());

                return true;
            }
            catch (Exception)
            {
                MessageBox.Show("Applying Scalar & Unit Error !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
        }      

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        } 

        private void tabPageCompartment1_Enter(object sender, EventArgs e)
        {
            tamperReadflg=tabControlTamper.SelectedIndex;
            
        }

        private void tabPageCompartment2_Enter(object sender, EventArgs e)
        {
            tamperReadflg = tabControlTamper.SelectedIndex;

        }

        private void tabPageCompartment3_Enter(object sender, EventArgs e)
        {
            tamperReadflg = tabControlTamper.SelectedIndex;

        }

        private void tabPageCompartment4_Enter(object sender, EventArgs e)
        {
            tamperReadflg = tabControlTamper.SelectedIndex;

        }

        private void tabPageCompartment5_Enter(object sender, EventArgs e)
        {
            tamperReadflg = tabControlTamper.SelectedIndex;

        }

        private void tabPageCompartment6_Enter(object sender, EventArgs e)
        {
            tamperReadflg = tabControlTamper.SelectedIndex;

        }

        private void tabPageCompartment7_Enter(object sender, EventArgs e)
        {
            tamperReadflg = tabControlTamper.SelectedIndex;

        }

        private void tabPageCompartment8_Enter(object sender, EventArgs e)
        {
            tamperReadflg = tabControlTamper.SelectedIndex;

        }

        private void tabPageCompartment9_Enter(object sender, EventArgs e)
        {
            tamperReadflg = tabControlTamper.SelectedIndex;

        }

        private void rdBtnReadComplete_CheckedChanged(object sender, EventArgs e)
        {
            EnableControl();
        }

        private void rdBtnReadLast_CheckedChanged(object sender, EventArgs e)
        {
            EnableControl();
        }

        private void rdBtnReadBetween_CheckedChanged(object sender, EventArgs e)
        {
            EnableControl();
        }

      
 

    }
}
