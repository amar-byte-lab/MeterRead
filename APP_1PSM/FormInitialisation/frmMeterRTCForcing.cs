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
    public partial class frmMeterRTCForcing : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        AppSettings objappSettings = new AppSettings();
        bool flgStop = false;
        int WaitCounter = 0;
        //byte dayofWeek = 0xFF;
        public frmMeterRTCForcing() //Passing parameters to this constractor removed as not required and maged by generic class
        {
            InitializeComponent();
            //dayofWeek = getdayofWeek;
        }

        
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        } 
        private List<byte> GetRTCBytes()
        {           
            List<byte> RTCbyte = new List<byte>();
            DateTime  setdatetime = dtpicMeterRTC.Value;
            RTCbyte.Add(Convert.ToByte((setdatetime.Year & 0xFF00) >> 8));
            RTCbyte.Add(Convert.ToByte(setdatetime.Year & 0x00FF));

            RTCbyte.Add(Convert.ToByte(setdatetime.Month));
            RTCbyte.Add(Convert.ToByte(setdatetime.Day));
            RTC_ISFormat rtc = GenericRTC.ClockWRITEBytes(objappSettings.GetMeterMode(), setdatetime.Year, setdatetime.Month, setdatetime.Day, setdatetime.Hour, setdatetime.Minute);
            RTCbyte.Add(rtc.dayofweek);
            //if (dayofWeek == 0xFF) RTCbyte.Add(0xff);//----For 3Phase DLMS Smart & Non Smart Meters
            //else if (setdatetime.DayOfWeek == DayOfWeek.Sunday) RTCbyte.Add(0x07); //----VIM DLMS & 1P Smart Meter
            //else RTCbyte.Add(Convert.ToByte(setdatetime.DayOfWeek));               //----VIM DLMS & 1P Smart Meter
            RTCbyte.Add(Convert.ToByte(setdatetime.Hour));
            RTCbyte.Add(Convert.ToByte(setdatetime.Minute));
            RTCbyte.Add(Convert.ToByte(setdatetime.Second));

            RTCbyte.Add(0xFF);
            RTCbyte.Add(0x80);
            RTCbyte.Add(0x00);
            //if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH || objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH || objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2) RTCbyte.Add(0xFF);
            //else 
            RTCbyte.Add(rtc.clockstatus);
            return RTCbyte;
        }
        private bool SetDTPickerValue()
        {
            DateTime setdatetime = dtpicMeterRTC.Value;
            int min = setdatetime.Minute;
            
            if(rd15Min.Checked) min = 15;
            else if (rd30Min.Checked) min = 30;
            else if (rd60Min.Checked) min = 60;
            else if (rd1Day.Checked)min = 24 * 60;
            else
            {
                MessageBox.Show("Please Select Atleast one option !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            setdatetime=setdatetime.AddMinutes(min);            
            dtpicMeterRTC.Value = setdatetime;
            return true;
        }

        private void frmMeterRTCForcing_Load(object sender, EventArgs e)
        {
            rd30Min.Checked = true;
            btnStop.Enabled = false;
            timerUpdateRTC.Enabled = false;
            flgStop = false;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
           
            try
            {
                int objint;
                int referenceoperationCounts;
                int waitcountLimit = 10;
                if (!int.TryParse(txtWaitTimeLimit.Text, out objint))
                {
                    MessageBox.Show("Please Enter Valid Wait Time in Seconds only !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtWaitTimeLimit.Focus();
                    return;
                }
                if (!int.TryParse(txtOperationCounts.Text, out referenceoperationCounts))
                {
                    MessageBox.Show("Please Enter Valid operation Counts ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtOperationCounts.Focus();
                    return;
                }
               
                waitcountLimit = Convert.ToInt16(txtWaitTimeLimit.Text.Trim());
                timerUpdateRTC.Enabled = true;
                grpIP.Enabled = false;
                btnStop.Enabled = true;
                btnStart.Enabled = false;
                btnClear.Enabled = false;
                btnClose.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                int runningoperationCounts = 0;
                while (!flgStop)
                {
                    this.Cursor = Cursors.WaitCursor;
                    if (WaitCounter >= waitcountLimit)
                    {
                        if (runningoperationCounts++ >= referenceoperationCounts) break;
                        timerUpdateRTC.Enabled = false;
                        if (!SetDTPickerValue()) break;
                         
                       // if (!objLI.ConnectToMeter()) return; 
                        List<byte> rtcgetBytes =GetRTCBytes();
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.MeterRTCDataStracture.MeterRTCValueAttribute, DLMSDataStracture.MeterRTCDataStracture.MeterRTCOBIS, DLMSDataStracture.MeterRTCDataStracture.MeterRTCClassID, DLMSDataStracture.MeterRTCDataStracture.MeterRTCDataType, DLMSDataStracture.MeterRTCDataStracture.MeterRTCDataLength, rtcgetBytes, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;

                        dGVReadRTC.Rows.Add();
                        dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colSNo"].Value = dGVReadRTC.RowCount;
                        dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colRTC"].Value = dtpicMeterRTC.Value.Day.ToString("d2") + "/" + dtpicMeterRTC.Value.Month.ToString("d2") + "/" + dtpicMeterRTC.Value.Year.ToString("d2") + " " + dtpicMeterRTC.Value.Hour.ToString("d2") + ":" + dtpicMeterRTC.Value.Minute.ToString("d2") + ":" + dtpicMeterRTC.Value.Second.ToString("d2") + "    " + GetWeekDayByValue(rtcgetBytes[4]);
                        Application.DoEvents(); 
                        WaitCounter = 0;
                        timerUpdateRTC.Enabled = true;
                    }
                    objLI.DisplayStatusMsg("Wait Time : " + (waitcountLimit - WaitCounter).ToString() + " Sec. [Write Counts :" + runningoperationCounts.ToString() + "/" + referenceoperationCounts.ToString() + "]", false);
                    Application.DoEvents();
                     
                }
                objLI.DisplayStatusMsg("Task Completed. [Write Counts :" + (runningoperationCounts-1).ToString() + "/" + referenceoperationCounts.ToString() + "]", false);

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            finally
            {
                flgStop = false;
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpIP.Enabled = true;
                btnStop.Enabled = false;
                btnClose.Enabled = true;
                btnStart.Enabled = true;
                btnClear.Enabled = true;
            }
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

        private void timerUpdateRTC_Tick(object sender, EventArgs e)
        {
           // dtpicMeterRTC.Value = dtpicMeterRTC.Value.AddSeconds(1);
            WaitCounter++;
        }

        private void rd15Min_CheckedChanged(object sender, EventArgs e)
        {
            flgStop = false;
            
        }

        private void rd30Min_CheckedChanged(object sender, EventArgs e)
        {
            flgStop = false;
            
        }

        private void rd60Min_CheckedChanged(object sender, EventArgs e)
        {
            flgStop = false;
            
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            flgStop = true;
            btnStop.Enabled = false;
            btnClear.Enabled = true;
            Application.DoEvents();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtWaitTimeLimit_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dGVReadRTC.Rows.Clear();
        }

       
    }
}
