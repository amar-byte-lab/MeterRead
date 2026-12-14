using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Utilities;
using System.Xml.XPath;
using SerialCommunication;
using ApplicationInterface;
namespace APP_3Phase
{
    public partial class frmBillingDataReadout : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        SerialComm objserial = new SerialComm();
        LayerInterface objLI = new LayerInterface();
        AppSettings objappSettings = new AppSettings();
        byte[] HDLCCommand = new byte[200];      
        string data = string.Empty;        
        public frmBillingDataReadout()
        {
            InitializeComponent();
        }        
 
        private void BillingProfileReadout_Load(object sender, EventArgs e)
        {
            cmbBoxLastFrom.SelectedIndex = 0;
            cmbBoxFrom.SelectedIndex = 0;
            cmbBoxTo.SelectedIndex = 0;
            FillObject();
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblExport_Click(object sender, EventArgs e)
        {
            if (dgvBillingProfile.RowCount > 1)
            {
                ServiceClass.ServiceInstance.ExportDataGridViewToExcel(dgvBillingProfile, 2, 3, true, "Billing Data Readout");
                return;
            }
            else
            {
                MessageBox.Show("No data to export.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblCaptureobject_Click(object sender, EventArgs e)
        {
            dgvBillingProfile.RowCount = 0;
            dgvBillingProfile.ColumnCount = 5;
            dgvBillingProfile.DataSource = null;
            ts_ActionControl.Enabled = false;
            grpcontrol.Enabled = false;
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);

                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.ReadoutDataStracture.BillingReadoutOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) return;
                if (!FillObjectInGrid(GlobalObjects.objCOSEMLIB.BlockBuffer)) { objLI.DisplayStatusMsg("Data Display Error!", true); return; }
                objLI.DisplayStatusMsg("Reading Object Completed !", false);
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
                grpcontrol.Enabled = true;
            }
        }

        private void lblReadData_Click(object sender, EventArgs e)
        {
             if (rdBtnReadBetween.Checked)
                {
                    if (cmbBoxFrom.SelectedIndex > cmbBoxTo.SelectedIndex)
                    {
                        MessageBox.Show("From Profile Should <= To Profile", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                 }
            try
            {
                ts_ActionControl.Enabled = false;
                grpcontrol.Enabled = false;
                byte Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Entry_descriptor; 
                byte RangeValue1 = 1;
                byte RangeValue2 = 1;
                dgvBillingProfile.ColumnCount = 5;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();
                if (rdBtnReadComplete.Checked) Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Null_descriptor;
                else if (rdBtnReadLast.Checked) { RangeValue2 = Convert.ToByte(cmbBoxLastFrom.SelectedIndex + 1); }
                else if (rdBtnReadBetween.Checked)
                {                   
                    RangeValue1 = Convert.ToByte(cmbBoxFrom.SelectedIndex + 1); RangeValue2 = Convert.ToByte(cmbBoxTo.SelectedIndex + 1);
                }
                else { MessageBox.Show("Please Select At least one option to Read!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                if (!objLI.ConnectToMeter()) return;
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.ReadoutDataStracture.BillingReadoutOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data, Access_Selector , objLI.GetByteByEntry_ValueType(RangeValue1, RangeValue2))) return;
                objLI.DisplayStatusMsg("Uploading Data Please Wait...", false);
                if (!FillDataInGrid(GlobalObjects.objCOSEMLIB.BlockBuffer)) { objLI.DisplayStatusMsg("Data Display Error!", true); return; }
                if (!ApplyBillingScalarUnit()) return;  
                getLoadfactor();
                objLI.DisplayStatusMsg("Reading Data Completed !", false);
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
                grpcontrol.Enabled = true;
            }

        }       
        
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {

            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
           
        private bool ValidateForm()
        {
            if (rdBtnReadLast.Checked == true)
            {
                if (cmbBoxLastFrom.SelectedIndex < 0)
                {
                    return false;
                }
            }
            else if (rdBtnReadBetween.Checked == true)
            {
                if (cmbBoxFrom.SelectedIndex < 0 || cmbBoxTo.SelectedIndex < 0)
                {
                    return false;
                }
            }
            
            return true;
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

                //Byte shift for TI DLMS Stack
                capture_object_definition = Blockdata[nByteIndex];
                if (Blockdata[nByteIndex] == 0x82)
                {
                    capture_object_definition = ((byte)(Blockdata[nByteIndex + 1] & 0x1F) * 0x100 + (byte)(Blockdata[nByteIndex + 2]));
                    nByteIndex += 2;
                }
                else if (Blockdata[nByteIndex] == 0x81)
                {
                    capture_object_definition = ((byte)(Blockdata[nByteIndex + 1])); nByteIndex += 1;
                }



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


                    dgvBillingProfile.Rows.Add();

                    dgvBillingProfile.Rows[nRowIndex].Cells[0].Value = dgvBillingProfile.RowCount;
                    dgvBillingProfile.Rows[nRowIndex].Cells[1].Value = nClassID;
                    dgvBillingProfile.Rows[nRowIndex].Cells[2].Value = data;
                    dgvBillingProfile.Rows[nRowIndex].Cells[3].Value = attribute_index;

                    data = ServiceClass.ServiceInstance.ConvertObisCode(data, 10);
                    dgvBillingProfile.Rows[nRowIndex].Cells[4].Value = ServiceClass.ServiceInstance.GetObisNameFromObisCode(nClassID, data, attribute_index);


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
            string[] datavalue = new string[2];
            int capture_object_definition,no_of_months;
            //int attribute_index;
            int i = 0;
            int nRowIndex = 0;
            //int nClassID = 0;
            int nByteIndex = 0;
            

            nByteIndex++;       // Array 01
            no_of_months = Blockdata[nByteIndex];
            nByteIndex++;       // Array 01

            int monthstart = cmbBoxFrom.SelectedIndex;
            if (monthstart < 0) monthstart = 0;         
            for (int k = 1; k <= no_of_months; k++)
            {

           
                dgvBillingProfile.ColumnCount = dgvBillingProfile.ColumnCount + 1;
                if (rdBtnReadComplete.Checked == true)
                {
                    if (k == 1)
                    {
                        dgvBillingProfile.Columns[dgvBillingProfile.ColumnCount - 1].HeaderText = "Oldest History";// +k.ToString();
                    }
                    else
                    {
                        int j = k - 1;
                        dgvBillingProfile.Columns[dgvBillingProfile.ColumnCount - 1].HeaderText = "History " + j.ToString();
                    }
                }
                else
                {
                    if (monthstart + k == 1) dgvBillingProfile.Columns[dgvBillingProfile.ColumnCount - 1].HeaderText = "Oldest History";
                    else dgvBillingProfile.Columns[dgvBillingProfile.ColumnCount - 1].HeaderText = "History " + (monthstart + (k - 1)).ToString();
                }

                nByteIndex++;       // Structure 02
                //Byte shift for TI DLMS Stack
                capture_object_definition = Blockdata[nByteIndex];
                if (Blockdata[nByteIndex] == 0x82)
                {
                    capture_object_definition = ((byte)(Blockdata[nByteIndex + 1] & 0x1F) * 0x100 + (byte)(Blockdata[nByteIndex + 2]));
                    nByteIndex += 2;
                }
                else if (Blockdata[nByteIndex] == 0x81)
                {
                    capture_object_definition = ((byte)(Blockdata[nByteIndex + 1])); nByteIndex += 1;
                }
                nByteIndex++;       // Structure 02
                i = 0;
                nRowIndex = 0;
                while (i < capture_object_definition)
                {
                    

                    datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, false);
                    if (datavalue == null) { i++; continue; }
                    data = datavalue[0];
                    nByteIndex = Convert.ToInt32(datavalue[1]);

                    if (dgvBillingProfile.Rows[nRowIndex].Cells[2].Value.ToString() == "0.0.94.91.8.255" || dgvBillingProfile.Rows[nRowIndex].Cells[2].Value.ToString() == "0.0.96.1.200.255" )
                    {
                        string strtemp = data;
                        long itotalmin = long.Parse(strtemp);
                        long ihr = (long)(itotalmin / 60.0);
                        long imin = (long)(itotalmin % 60.0);
                        data = ihr.ToString("00") + ":" + imin.ToString("00");
                        
                    }
                    dgvBillingProfile.Rows[nRowIndex].Cells[k+4].Value = data;
                    nRowIndex++;
                    i++;

                }
            }

               
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private string FormatTime(byte[] buffer)
        {
                string time = "";
                time = buffer[0].ToString("d2") + ":" + buffer[1].ToString("d2");// +":" + buffer[2].ToString("d2") + ":" + buffer[3].ToString("d2");
                return time;  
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

            for (int i = 0; i < buffer.Length; i++)
            {
                sb.Append(buffer[i].ToString("X2"));
            }
            return Convert.ToInt64(sb.ToString(), 16).ToString();

        }

        private void rdBtnReadComplete_Click(object sender, EventArgs e)
        {
            cmbBoxLastFrom.Enabled = false;
            cmbBoxFrom.Enabled = false;
            cmbBoxTo.Enabled = false;
        }

        private void rdBtnReadLast_Click(object sender, EventArgs e)
        {
            cmbBoxLastFrom.Enabled = true;
            cmbBoxFrom.Enabled = false;
            cmbBoxTo.Enabled = false;
        }

        private void rdBtnReadBetween_Click(object sender, EventArgs e)
        {
            cmbBoxLastFrom.Enabled = false;
            cmbBoxFrom.Enabled = true;
            cmbBoxTo.Enabled = true;
        }

        private bool ApplyBillingScalarUnit()
        {
            try
            {
                if (dgvBillingProfile.ColumnCount <= 5) return false;                
                string[] resultArr = new string[2];

               if (System.IO.File.Exists(objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ScalarFile_Billing) == false)
                {
                    MessageBox.Show("Please First Read Scaler Profile.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
                 

                for (int i = 0; i < dgvBillingProfile.RowCount; i++)
                {
                    if (dgvBillingProfile.Rows[i].Cells[3].Value.ToString() == "5") continue;//"colAttribute"
                    resultArr = ServiceClass.ServiceInstance.GetScaleAndUnitsFromXMLFile(dgvBillingProfile.Rows[i].Cells[1].Value.ToString(), dgvBillingProfile.Rows[i].Cells[2].Value.ToString(), dgvBillingProfile.Rows[i].Cells[3].Value.ToString(), objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ScalarFile_Billing);
                    
                    for (int j = 5; j < dgvBillingProfile.ColumnCount; j++)
                    {
                        dgvBillingProfile.Rows[i].Cells[j].Value = ServiceClass.ServiceInstance.AllignData(dgvBillingProfile.Rows[i].Cells[j].Value.ToString(), Convert.ToInt32(resultArr[0]));
                        dgvBillingProfile.Rows[i].Cells[j].Value += " " + resultArr[1];
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Applying Scalar & Unit Error !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
        }            
        
        private void FillObject()
        {
            dgvBillingProfile.RowCount = 0;
            dgvBillingProfile.DataSource = null;
            try
            {

                string[] resultArr = new string[4];

                if (!System.IO.File.Exists(objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ObjectFile_Billing))
                {
                    MessageBox.Show("Object File Not Found !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }

                DataSet dataSet = new DataSet();
                dataSet.ReadXml(objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ObjectFile_Billing);

                if (dataSet != null && dataSet.Tables[0] != null)
                {

                    for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
                    {
                        dgvBillingProfile.Rows.Add();
                        dgvBillingProfile.Rows[i].Cells[0].Value = i + 1;
                        dgvBillingProfile.Rows[i].Cells[1].Value = dataSet.Tables[0].Rows[i][0].ToString();
                        dgvBillingProfile.Rows[i].Cells[2].Value = dataSet.Tables[0].Rows[i][1].ToString();
                        dgvBillingProfile.Rows[i].Cells[3].Value = dataSet.Tables[0].Rows[i][2].ToString();
                        dgvBillingProfile.Rows[i].Cells[4].Value = dataSet.Tables[0].Rows[i][3].ToString();
                    }
                }
            }
            catch (Exception)
            {
                
            }
        }

        ///////////// Load Factor

        private void getLoadfactor()
        {
            try
            {
            List<string> listloadfactor = new List<string>();
            const string KWH_OBIS = "1.0.1.8.0.255";
            const string MD_OBIS = "1.0.1.6.0.255";
            const string PON_OBIS = "0.0.94.91.8.255";

            for (int i = 5; i < dgvBillingProfile.ColumnCount; i++)
            {
                string mycolname = dgvBillingProfile.Columns[i].Name;
                int rowval = getrowindexbyobis(KWH_OBIS, 2);     // kWH
                string kwh = dgvBillingProfile.Rows[rowval].Cells[i].Value.ToString().Replace("kWh", "");
                decimal deckwh = decimal.Parse(kwh);
                rowval = getrowindexbyobis(MD_OBIS, 2);
                string md = dgvBillingProfile.Rows[rowval].Cells[i].Value.ToString().Replace("kW", "");
                decimal decmd = decimal.Parse(md);
                rowval = getrowindexbyobis(PON_OBIS, 2);
                string pon = dgvBillingProfile.Rows[rowval].Cells[i].Value.ToString().Replace("min", "");
                string [] strarr = pon.Split(':');
                if(strarr.Count() < 2) return;
                int ihr = int.Parse(strarr[0]);
                int imin = int.Parse(strarr[1]);

                decimal decmin = (decimal)((60 * ihr + imin) / 60.0);
                // PON must be in Hour
                // converted min to hours
                
                decimal loadfactor = 0;

                if (dgvBillingProfile.ColumnCount > 6 && i == 5)
                {
                    rowval = getrowindexbyobis(KWH_OBIS, 2);     // kWH
                    string kwh1 = dgvBillingProfile.Rows[rowval].Cells[i + 1].Value.ToString().Replace("kWh", "");
                    decimal deckwh1 = decimal.Parse(kwh1);
                    deckwh = deckwh - deckwh1;
                }

                if (decmin == (decimal)0.0 || decmd == (decimal)0.0) loadfactor = 0;
                else
                    loadfactor = Math.Round((deckwh / (decmin * decmd)), 2);

                listloadfactor.Add(loadfactor.ToString());
            }

            displayloadfactor(listloadfactor);
            }
            catch (Exception)
            {

            }
        }

        private void displayloadfactor(List<string> listloadfactor)
        {
            try
            {
                if (dgvBillingProfile.Rows[dgvBillingProfile.Rows.Count - 1].Cells[5].Value.ToString() != "Calculated Load Factor")
                {
                    dgvBillingProfile.Rows.Add();
                    dgvBillingProfile.Rows[dgvBillingProfile.Rows.Count - 1].Cells[0].Value = dgvBillingProfile.RowCount;
                    dgvBillingProfile.Rows[dgvBillingProfile.Rows.Count - 1].Cells[1].Value = "--";
                    dgvBillingProfile.Rows[dgvBillingProfile.Rows.Count - 1].Cells[2].Value = "--";
                    dgvBillingProfile.Rows[dgvBillingProfile.Rows.Count - 1].Cells[3].Value = "--";
                    dgvBillingProfile.Rows[dgvBillingProfile.Rows.Count - 1].Cells[4].Value = "Calculated Load Factor";
                }

                for (int i = 0; i < listloadfactor.Count; i++)
                {
                    dgvBillingProfile.Rows[dgvBillingProfile.Rows.Count - 1].Cells[i + 5].Value = listloadfactor[i];
                }

            }
            catch (System.Exception)
            {
            	
            }
            
        }

        private int getrowindexbyobis(string myobis, int colnumber)
        {
            int rowIndex = -1;
            foreach (DataGridViewRow row in dgvBillingProfile.Rows)
            {
                if (row.Cells[colnumber].Value.ToString().Equals(myobis))
                {
                    rowIndex = row.Index;
                    break;
                }
            }
            return rowIndex;
        }


 
    }
}
