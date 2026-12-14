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
    public partial class frmCurrentRating : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        public frmCurrentRating()
        {
            InitializeComponent();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void frmCurrentRating_Load(object sender, EventArgs e)
        {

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

                if (!objLI.ReadByteFromMeter(DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingOBIS, txtboxobject, "0", 1M, DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingClassID, DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingValueAttribute)) return;
                DisplayCurrentRating(GlobalObjects.objSerialComm.ReceiveBuffer);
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
                if (!objLI.WriteDataToMeter(DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingValueAttribute, DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingOBIS, DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingClassID, DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingDataType, DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingDataLength, GetCurrentRatingByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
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
            string minval = cmbMin.Text.PadLeft(3, '0');
            string maxval = cmbImax.Text.PadLeft(3, '0');
            char[] ratingValueMin = minval.ToCharArray();
            char[] ratingValueMax = maxval.ToCharArray();
            List<byte> IRatingbyte = new List<byte>();
            int datalen = 0;
            while (datalen < ratingValueMin.Length) IRatingbyte.Add(Convert.ToByte(ratingValueMin[datalen++]));
            IRatingbyte.Add(0x2D);
            datalen = 0;
            while (datalen < ratingValueMax.Length) IRatingbyte.Add(Convert.ToByte(ratingValueMax[datalen++]));
            while (IRatingbyte.Count < 7) IRatingbyte.Add(0x00);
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
                string[] ratingValue = rating.Split('-');

                cmbMin.Text =Convert.ToInt16(ratingValue[0]).ToString("00");
                cmbImax.Text = Convert.ToInt16(ratingValue[1]).ToString("");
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
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void grpmfgyears_Enter(object sender, EventArgs e)
        {

        }
    }
}
