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
using System.Collections;
using ApplicationInterface;
using SerialCommunication;
namespace APP_1PhaseNonDLMS
{
    public partial class frmMeterRTCForcing : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        IECSerialComm objIECSerial = new IECSerialComm();
        IECLayerInterface objIECLI = new IECLayerInterface();
        IECCommonMethods objiecCmmmethod = new IECCommonMethods();
              
        bool flgStop = false;
        int WaitCounter = 0;
        public frmMeterRTCForcing()
        {
            InitializeComponent();
        }

        
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }


        private string GetSystemRtc()
        {
            string[] DayOfWeek = new string[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
            int weekdayindex = 0;
            string sysrtc = string.Empty;
            string strrtc = string.Empty;
            DateTime DTPdatetime = dtpicMeterRTC.Value;
             
            /*Second*/
            strrtc = DTPdatetime.Second.ToString("00");// DateTime.Now.Second.ToString("00");
            sysrtc += ((Convert.ToInt16(strrtc.Substring(0, 1)) + 30).ToString()) + ((Convert.ToInt16(strrtc.Substring(1, 1)) + 30).ToString());
            /*Minut*/
            strrtc = DTPdatetime.Minute.ToString("00");
            sysrtc += ((Convert.ToInt16(strrtc.Substring(0, 1)) + 30).ToString()) + ((Convert.ToInt16(strrtc.Substring(1, 1)) + 30).ToString());
            /*Hour*/
            strrtc = DTPdatetime.Hour.ToString("00");
            sysrtc += ((Convert.ToInt16(strrtc.Substring(0, 1)) + 30).ToString()) + ((Convert.ToInt16(strrtc.Substring(1, 1)) + 30).ToString());
            /*Day*/
            strrtc = DTPdatetime.Day.ToString("00");
            sysrtc += ((Convert.ToInt16(strrtc.Substring(0, 1)) + 30).ToString()) + ((Convert.ToInt16(strrtc.Substring(1, 1)) + 30).ToString());
            /*Month*/
            strrtc = DTPdatetime.Month.ToString("00");
            sysrtc += ((Convert.ToInt16(strrtc.Substring(0, 1)) + 30).ToString()) + ((Convert.ToInt16(strrtc.Substring(1, 1)) + 30).ToString());
            /*Year*/
            strrtc = DTPdatetime.Year.ToString("00");
            if (strrtc.Length >= 4) strrtc = strrtc.Substring(2, 2);
            sysrtc += ((Convert.ToInt16(strrtc.Substring(0, 1)) + 30).ToString()) + ((Convert.ToInt16(strrtc.Substring(1, 1)) + 30).ToString());
            ///*Week Day*/
            string WeekDay = DTPdatetime.DayOfWeek.ToString();
            while (DayOfWeek[weekdayindex] != WeekDay) { weekdayindex++; }
            sysrtc += "30" + ((weekdayindex + 30).ToString());
            return sysrtc;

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
                int waitcountLimit = 10;
                if (!int.TryParse(txtWaitTimeLimit.Text, out objint))
                {
                    MessageBox.Show("Please Enter Valid Wait Time in Seconds only !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtWaitTimeLimit.Focus();
                    return;
                }
                waitcountLimit = Convert.ToInt16(txtWaitTimeLimit.Text.Trim());
                timerUpdateRTC.Enabled = true;
                grpIP.Enabled = false;
                btnStop.Enabled = true;
                btnStart.Enabled = false;
                btnClose.Enabled = false;
                objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
                objIECLI.DisplayStatusMsg("", false);
                Application.DoEvents();
                Application.DoEvents();
                List<string> getCommandByte = new List<string>();
                string[] configurationWriteList;
                string Writeresponse = "";
                while (!flgStop)
                {
                    this.Cursor = Cursors.WaitCursor;
                    if (WaitCounter >= waitcountLimit)
                    {
                        timerUpdateRTC.Enabled = false;
                        if (!SetDTPickerValue()) break;

                        this.Cursor = Cursors.WaitCursor;
                        if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return ;
                        getCommandByte = objiecCmmmethod.GetCommandList(GetSystemRtc(), false);
                        configurationWriteList = new string[] { "MeterRTC_WCommand" };
                        Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                        if (Writeresponse.IndexOf("Error") >= 0)
                        {
                            MessageBox.Show("Meter Response :" + Writeresponse, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            objIECLI.DisplayStatusMsg("Invalid Meter Response !", true);
                            return;
                        }
                        dGVReadRTC.Rows.Add();
                        dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colSNo"].Value = dGVReadRTC.RowCount;
                        dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colRTC"].Value = dtpicMeterRTC.Value.Day.ToString("d2") + "/" + dtpicMeterRTC.Value.Month.ToString("d2") + "/" + dtpicMeterRTC.Value.Year.ToString("d2") + " " + dtpicMeterRTC.Value.Hour.ToString("d2") + ":" + dtpicMeterRTC.Value.Minute.ToString("d2") + ":" + dtpicMeterRTC.Value.Second.ToString("d2") + "    " + dtpicMeterRTC.Value.DayOfWeek.ToString().Substring(0,3);
                        Application.DoEvents(); 
                        WaitCounter = 0;
                        timerUpdateRTC.Enabled = true;
                        objIECLI.IECAssociationDisconnect();
                    }
                    objIECLI.DisplayStatusMsg("Wait Time : " + (waitcountLimit - WaitCounter).ToString() + " Sec.", false);
                    Application.DoEvents();
                     
                }
                objIECLI.DisplayStatusMsg("Configuration Writting Successfully !", false);

            }
            catch (Exception ex)
            {
                objIECLI.IECAssociationDisconnect();
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            finally
            {
                flgStop = false;
                
                this.Cursor = Cursors.Default;
                grpIP.Enabled = true;
                btnStop.Enabled = false;
                btnClose.Enabled = true;
                btnStart.Enabled = true;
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

       
    }
}
