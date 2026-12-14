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
namespace APP_3Phase
{
    public partial class frmMfgData : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        public frmMfgData()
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
            //cmbnomvoltage.SelectedIndex = 0;
            cmbImax.SelectedIndex = 2; cmbMin.SelectedIndex = 0; 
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
                //if (chkRefVoltage.Checked)
                //{
                //    if (!objLI.ReadByteFromMeter(DLMSDataStracture.ReferenceVoltageDataStracture.ReferenceVoltageOBIS, txtboxobject, "0", 1M, DLMSDataStracture.ReferenceVoltageDataStracture.RefVoltageClassID, DLMSDataStracture.ReferenceVoltageDataStracture.ReadRefVoltageValueAttribute)) return;
                //    DisplayRefVoltage(GlobalObjects.objSerialComm.ReceiveBuffer);
                //}
                if (chkCurrentRating.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingOBIS, txtboxobject, "0", 1M, DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingClassID, DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingValueAttribute)) return;
                    DisplayCurrentRating(GlobalObjects.objSerialComm.ReceiveBuffer);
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
                //if (chkRefVoltage.Checked)
                //{
                //    if (!objLI.WriteDataToMeter(DLMSDataStracture.ReferenceVoltageDataStracture.ReadRefVoltageValueAttribute, DLMSDataStracture.ReferenceVoltageDataStracture.ReferenceVoltageOBIS, DLMSDataStracture.ReferenceVoltageDataStracture.RefVoltageClassID, DLMSDataStracture.ReferenceVoltageDataStracture.ReferenceVoltageDataType, DLMSDataStracture.ReferenceVoltageDataStracture.ReferenceVoltageDataLength, RefVoltageByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                // }
                if (chkCurrentRating.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingValueAttribute, DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingOBIS, DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingClassID, DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingDataType, DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingDataLength_3Phase, GetCurrentRatingByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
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
        //public List<byte> RefVoltageByte()
        //{
        //    List<byte> RefVolbyte = new List<byte>();
        //    RefVolbyte.Add(byte.Parse(cmbnomvoltage.Text));
        //    return RefVolbyte;
        //}
        public List<byte> GetCurrentRatingByte()
        {
            string minval = Convert.ToInt32(cmbMin.Text.Trim()).ToString();//.PadLeft(3, '0');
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
            while (IRatingbyte.Count < DLMSDataStracture.CurrentRatingDataStracture.CurrentRatingDataLength_3Phase) IRatingbyte.Add(0x20);
            return IRatingbyte;            
        }

        //private void DisplayRefVoltage(byte[] receivedData)
        //{
        //    if (receivedData[20] == 0xF0)
        //        cmbnomvoltage.SelectedIndex = 1;
        //    else if (receivedData[20] == 0xE6)
        //        cmbnomvoltage.SelectedIndex = 0;
        //    else
        //    {

        //        MessageBox.Show("Invalid Value", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
        //    }
        //}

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
                    cmbMin.Text = Convert.ToInt16(ratingValue[0]).ToString("0");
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
       
        private List<byte> GetManufactureYearBytes()
        {
            int LockoutTime = Convert.ToInt32(cmbManufactureYear.Text);
            List<byte> LockoutTimebyte = new List<byte>();
            LockoutTimebyte.Add(Convert.ToByte((LockoutTime & 0xFF00) >> 8));
            LockoutTimebyte.Add(Convert.ToByte(LockoutTime & 0x00FF));
            return LockoutTimebyte;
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
            catch (Exception)
            {
                 
            }
        }
 

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
