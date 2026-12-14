using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ApplicationInterface;
using Utilities;

namespace MSE150.FormInitialisation
{
    public partial class frmFirmwarelog : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        public frmFirmwarelog()
        {
            InitializeComponent();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private bool FillDataInGrid(byte[] Blockdata)
        {
            try
            {
                string data = string.Empty;
                string[] datavalue = new string[2];
               
                if (Blockdata[18] == 0x02)
                {
                    string[] FormatedDatalist = new string[Blockdata[19]];
                    int paracount = 0;
                    int dataindex = 20;
                    while (paracount < FormatedDatalist.Length)
                    {
                        datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, dataindex, true);
                        if (datavalue == null) { }
                        else FormatedDatalist[paracount] = datavalue[0];
                        paracount++;
                        dataindex = Convert.ToInt16(datavalue[1]);

                    }


                    if (paracount > 0)
                    {
                        dgvMeterInfo.Rows[0].Cells[2].Value = FormatedDatalist[0].Substring(6);
                        dgvMeterInfo.Rows[1].Cells[2].Value = FormatedDatalist[0].Substring(0, 6).Replace("-", "");
                    }
                    if (paracount > 2)
                    {
                        FormatedDatalist[1] += FormatedDatalist[2];
                        dgvMeterInfo.Rows[2].Cells[2].Value = (Convert.ToInt64(FormatedDatalist[1]) / 10000M).ToString("0.0000");
                    }
                    if (paracount > 4)
                    {
                        FormatedDatalist[3] += FormatedDatalist[4];
                        dgvMeterInfo.Rows[3].Cells[2].Value = (Convert.ToInt64(FormatedDatalist[3]) / 10000M).ToString("0.0000");
                    }
                    if (paracount > 5)
                    {

                        dgvMeterInfo.Rows[4].Cells[2].Value = (Convert.ToInt64(FormatedDatalist[5])).ToString("0");
                    }
                }
                else if (Blockdata[18] == 0x0A)
                {
                    datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, 18, true);
                    if (datavalue == null) { }
                    else data = datavalue[0];
                    dgvMeterInfo.Rows[0].Cells[2].Value = data;
                    //dgvMeterInfo.Rows[1].Cells[2].Value = data.Substring(0, 6).Replace("-", "");
                }
                else
                {
                    MessageBox.Show("Invalid Data !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }
      
        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                btnClose.Enabled = false;
                btnRead.Enabled = false;
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.FirmwareUpgradeLogDataStracture.FirmwareUpgradeLogOBIS, txtboxobject, "0", 100M, DLMSDataStracture.FirmwareUpgradeLogDataStracture.FirmwareUpgradeLogClassID, DLMSDataStracture.FirmwareUpgradeLogDataStracture.FirmwareUpgradeLogAttribute)) { return; }
                if (FillDataInGrid(GlobalObjects.objSerialComm.ReceiveBuffer))
                    objLI.DisplayStatusMsg("Reading Successfull!", false);
                this.Cursor = Cursors.Arrow;
              

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnClose.Enabled = true;
                btnRead.Enabled = true;
            }
        }

        private void frmFirmwarelog_Load(object sender, EventArgs e)
        {
            int nRowIndex = 0;
            dgvMeterInfo.Rows.Add();
            dgvMeterInfo.Rows[nRowIndex].Cells[0].Value = (nRowIndex + 1).ToString();
            dgvMeterInfo.Rows[nRowIndex].Cells[1].Value = "Firmware Log";
            dgvMeterInfo.Rows[nRowIndex].Cells[2].Value = "";
           
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
