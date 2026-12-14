using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Utilities;
using System.Threading;
using ApplicationInterface;
namespace App_1Phase
{
    public partial class frmReadMeterRTC : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;

        public frmReadMeterRTC()
        {
            InitializeComponent();
        }

        private void frmMeterRTC_Load(object sender, EventArgs e)
        {
            
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void btnReadRTC_Click(object sender, EventArgs e)
        {
            try
            {
                 
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                TextBox[] txtboxobject = new TextBox[] { };
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.MeterRTCDataStracture.MeterRTCOBIS, txtboxobject, "0", 1M, DLMSDataStracture.MeterRTCDataStracture.MeterRTCClassID, DLMSDataStracture.MeterRTCDataStracture.MeterRTCValueAttribute))
                {
                    return;
                }
                DisplayMeterRTC(GlobalObjects.objSerialComm.ReceiveBuffer);
                objLI.DisplayStatusMsg("Configuration Read Successfully !", false);
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                
            }
        }

        private void DisplayMeterRTC(byte[] receivedData)
        {
            int year = 0;// receivedData[21];
            year = (year | (int)receivedData[20]) << 8;
            year = (year | (int)receivedData[21]);

            int month = receivedData[22];
            int date = receivedData[23];
            int dayofWeek = receivedData[24];
            int hour = receivedData[25];
            int minute = receivedData[26];
            int second = receivedData[27];

            dGVReadRTC.Rows.Add();
            dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colSNo"].Value = dGVReadRTC.RowCount;
            dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colRTC"].Value = date.ToString("d2") + "/" + month.ToString("d2") + "/" + year.ToString("d2") + " " + hour.ToString("d2") + ":" + minute.ToString("d2") + ":" + second.ToString("d2") + "    " + GetWeekDayByValue(dayofWeek);
           
            byte[] obis = DLMSDataStracture.MeterRTCDataStracture.MeterRTCOBIS;            
            dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colOBIS"].Value = string.Join(".", obis.Select(b => b.ToString("X2")));
            dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colAttr"].Value = Convert.ToString(DLMSDataStracture.MeterRTCDataStracture.MeterRTCValueAttribute);
            dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colclassid"].Value = Convert.ToString (DLMSDataStracture.MeterRTCDataStracture.MeterRTCClassID);

        }


        private string GetWeekDayByValue(int dayofWeek)
        {
            string CalculatedweekDay = string.Empty;
            switch (dayofWeek)
            {                
                case 1:
                    CalculatedweekDay = "MON";
                    break;
                case 2:
                    CalculatedweekDay = "TUE";
                    break;
                case 3:
                    CalculatedweekDay = "WED";
                    break;
                case 4:
                    CalculatedweekDay = "THU";
                    break;
                case 5:
                    CalculatedweekDay = "FRI";
                    break;
                case 6:
                    CalculatedweekDay = "SAT";
                    break;
                case 7:
                    CalculatedweekDay = "SUN";
                    break;
 
            }
            return CalculatedweekDay;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
         
       
    }
}
