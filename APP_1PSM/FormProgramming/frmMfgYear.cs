using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Utilities;
using System.Threading;
using ApplicationInterface;
namespace App_1Phase
{
    public partial class frmMfgYear : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        public frmMfgYear()
        {
            InitializeComponent();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void frmMfgYear_Load(object sender, EventArgs e)
        {
            for (int yrcnt = 2010; yrcnt <= 2050; yrcnt++) cmbManufactureYear.Items.Add(yrcnt.ToString());
            cmbManufactureYear.Text = String.Format("{0:yyyy}", DateTime.Now);
            cmbImax.SelectedIndex = 2;
            cmbMin.SelectedIndex = 0;
            cmbManufactureMonth.SelectedIndex = DateTime.Now.Month -1;
        }
        private void btnReadRTC_Click(object sender, EventArgs e)
        {
            try
            {
                grpmfgyears.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                TextBox[] txtboxobject = new TextBox[] { };
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;

                if (chkMfgYear.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearOBIS, txtboxobject, "0", 1M, DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearClassID, DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearValueAttribute)) return;
                    DisplayManufactureYear(GlobalObjects.objSerialComm.ReceiveBuffer);
                }
                if (chkCurrentRating.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingOBIS, txtboxobject, "0", 1M, DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingClassID, DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingValueAttribute)) return;
                    DisplayCurrentRating(GlobalObjects.objSerialComm.ReceiveBuffer);
                }
                if (chkMfgMonth.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.ManufactureMonthDataStracture.ManufactureMonthOBIS, txtboxobject, "0", 1M, DLMSDataStracture.ManufactureMonthDataStracture.ManufactureMonthClassID, DLMSDataStracture.ManufactureMonthDataStracture.ManufactureMonthValueAttribute)) return;
                    DisplayManufactureMonth(GlobalObjects.objSerialComm.ReceiveBuffer);
                }
                objLI.DisplayStatusMsg("Reading Successfully !", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpmfgyears.Enabled = true;
            }
        }
        private void btnWriteRTC_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsValidCurrentRating())
                {
                    MessageBox.Show("Please Enter Valid Current Rating in Format Like 05-30A !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                grpmfgyears.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (chkMfgYear.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearValueAttribute, DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearOBIS, DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearClassID, DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearDataType, DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearDataLength, GetManufactureYearBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                if (chkCurrentRating.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingValueAttribute, DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingOBIS, DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingClassID, DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingDataType, DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingDataLength, GetCurrentRatingByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                if (chkMfgMonth.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.ManufactureMonthDataStracture.ManufactureMonthValueAttribute, DLMSDataStracture.ManufactureMonthDataStracture.ManufactureMonthOBIS, DLMSDataStracture.ManufactureMonthDataStracture.ManufactureMonthClassID, DLMSDataStracture.ManufactureMonthDataStracture.ManufactureMonthDataType, DLMSDataStracture.ManufactureMonthDataStracture.ManufactureMonthDataLength, GetManufactureMonthBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                objLI.DisplayStatusMsg("Writting Successfully !", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpmfgyears.Enabled = true;
            }
        }
        private List<byte> GetCurrentRatingByte()
        {
            string minval =Convert.ToInt32(cmbMin.Text.Trim()).ToString();//.PadLeft(3, '0');
            string maxval = Convert.ToInt32(cmbImax.Text.Trim()).ToString();//.PadLeft(3, '0');
            char[] ratingValueMin = minval.ToCharArray();
            char[] ratingValueMax = maxval.ToCharArray();
            List<byte> IRatingbyte = new List<byte>();
            int datalen = 0;
            while (datalen < ratingValueMin.Length) IRatingbyte.Add(Convert.ToByte(ratingValueMin[datalen++]));
            IRatingbyte.Add(0x2D);
            datalen = 0;
            while (datalen < ratingValueMax.Length) IRatingbyte.Add(Convert.ToByte(ratingValueMax[datalen++]));
            IRatingbyte.Add(0x20);//---Space
            IRatingbyte.Add(0x41);//---Unit A
            while (IRatingbyte.Count < DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingDataLength) IRatingbyte.Add(0x20);
            return IRatingbyte;
        }
        private void DisplayCurrentRating(byte[] receivedData)
        {
            try
            {
                int startDataindx = 18;
                string MeterIDReadbuff = "";
                string rating = string.Empty;
                string Imax = string.Empty;
                if (receivedData[startDataindx++] == 0x0A) //srtact
                {
                    int stractcount = 0;
                    int lengthodstruct = receivedData[startDataindx++];//length of stract
                    while (stractcount < lengthodstruct)
                    {
                        MeterIDReadbuff = receivedData[startDataindx++].ToString("X");
                        if (MeterIDReadbuff != "0") rating = rating + ((char)(Convert.ToInt32((MeterIDReadbuff), 16)));
                        stractcount++;
                    }
                }
                if (rating.IndexOf('-') >= 0)
                {
                    string[] ratingValue = rating.Split('-');

                    cmbMin.Text = Convert.ToInt16(ratingValue[0]).ToString("00");
                    string[] ratingValuemax = ratingValue[1].Split(' ');
                    cmbImax.Text = Convert.ToInt16(ratingValuemax[0]).ToString("");
                }
                else { cmbImax.SelectedIndex = -1; cmbMin.SelectedIndex = -1; };
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }
        }

        private bool IsValidCurrentRating()
        {
            if (cmbMin.SelectedIndex < 0) return false;
            if (cmbImax.SelectedIndex < 0) return false;
            if (Convert.ToInt16(cmbMin.Text) >= Convert.ToInt16(cmbImax.Text)) return false;

            return true;
        }
        private List<byte> GetManufactureYearBytes()
        {
            int LockoutTime = Convert.ToInt32(cmbManufactureYear.Text);
            List<byte> LockoutTimebyte = new List<byte>();
            LockoutTimebyte.Add(Convert.ToByte((LockoutTime & 0xFF00) >> 8));
            LockoutTimebyte.Add(Convert.ToByte(LockoutTime & 0x00FF));
            return LockoutTimebyte;
        }
        private List<byte> GetManufactureMonthBytes()
        {
            int month = cmbManufactureMonth.SelectedIndex + 1;
            List<byte> monthByte = new List<byte>();
            monthByte.Add(Convert.ToByte(month));
            return monthByte;
        }
        private void DisplayManufactureYear(byte[] receivedData)
        {
            try
            {
                int compValue = 0;
                compValue = (compValue | (int)receivedData[19]) << 8;
                compValue = (compValue | (int)receivedData[20]);
                cmbManufactureYear.Text = Convert.ToString(compValue);
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbManufactureYear.SelectedIndex = -1;
            }
        }

        private void DisplayManufactureMonth(byte[] receivedData)
        {
            try
            {
                int compValue = 0;
                compValue = (int)receivedData[19];
                cmbManufactureMonth.SelectedIndex = compValue - 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbManufactureYear.SelectedIndex = -1;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
