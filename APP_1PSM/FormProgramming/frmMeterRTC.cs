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
    public partial class frmMeterRTC : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        AppSettings objappSettings = new AppSettings();
        bool IsReadAborted = true;
        public frmMeterRTC()
        {
            InitializeComponent();
        }

        private void frmMeterRTC_Load(object sender, EventArgs e)
        {
          //cmbReadFrequency.SelectedIndex = 0;
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

     

        private void DisplayMeterRTC(byte[] receivedData)
        {
            DateTime systemRTC = DateTime.Now.AddSeconds(-1);
            int year = 0;// receivedData[21];
            year = (year | (int)receivedData[20]) << 8;
            year = (year | (int)receivedData[21]);

            int month = receivedData[22];
            int date = receivedData[23];
            int dayofWeek = receivedData[24];
            int hour = receivedData[25];
            int minute = receivedData[26];
            int second = receivedData[27];

            DateTime MeterRTC = new DateTime(year, month, date, hour, minute, second);
            //TimeSpan get_diff = systemRTC - MeterRTC;
            
            dGVReadRTC.Rows.Add();

            dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colSNo"].Value = dGVReadRTC.RowCount;

            dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colRTC"].Value = date.ToString("d2") + "/" + month.ToString("d2") + "/" + year.ToString("d2") + " " + hour.ToString("d2") + ":" + minute.ToString("d2") + ":" + second.ToString("d2") + "    " + GetWeekDayByValue(dayofWeek);//
            
            dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["Colsystemrtc"].Value = systemRTC.Day.ToString("d2") + "/" + systemRTC.Month.ToString("d2") + "/" + systemRTC.Year.ToString("d2") + " " + systemRTC.Hour.ToString("d2") + ":" + systemRTC.Minute.ToString("d2") + ":" + systemRTC.Second.ToString("d2") + "    " + systemRTC.ToString("ddd").ToUpperInvariant();  //date.ToString("d2") + "/" + month.ToString("d2") + "/" + year.ToString("d2") + " " + hour.ToString("d2") + ":" + minute.ToString("d2") + ":" + second.ToString("d2") + "    " + GetWeekDayByValue(dayofWeek);
            TimeSpan get_diff = MeterRTC - systemRTC;
            bool minus = get_diff < TimeSpan.Zero;
            if(minus==false)
                dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colDiff"].Value = get_diff.Days.ToString("d1") + "." + get_diff.Hours.ToString("d2") + ":" + get_diff.Minutes.ToString("d2") + ":" + get_diff.Seconds.ToString("d2");// get_diff.ToString();
            else
                dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colDiff"].Value = "- " + get_diff.Days.ToString("d1").Replace("-","") + "." + get_diff.Hours.ToString("d2").Replace("-", "") + ":" + get_diff.Minutes.ToString("d2").Replace("-", "") + ":" + get_diff.Seconds.ToString("d2").Replace("-", "");// get_diff.ToString();
                                                                                                                                                                                                                                            //dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colDiff"].Value = get_diff.Days.ToString("d1") + "." + get_diff.Hours.ToString("d2") + ":" + get_diff.Minutes.ToString("d2")+ ":" + get_diff.Seconds.ToString("d2");// get_diff.ToString();

            dGVReadRTC.CurrentCell = dGVReadRTC[0, dGVReadRTC.RowCount - 1];
            dGVReadRTC.CurrentCell = dGVReadRTC[0, dGVReadRTC.RowCount - 1];
            Application.DoEvents();
            Application.DoEvents();
            Application.DoEvents();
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

      
        private List<byte> GetRTCBytes()
        {

            List<byte> RTCbyte = new List<byte>();
            DateTime setdatetime = System.DateTime.Now;
            if (cmbReadFrequency.SelectedIndex <= 0) setdatetime = dtpicMeterRTC.Value;
            RTCbyte.Add(Convert.ToByte((setdatetime.Year & 0xFF00) >> 8));
            RTCbyte.Add(Convert.ToByte(setdatetime.Year & 0x00FF));

            RTCbyte.Add(Convert.ToByte(setdatetime.Month));
            RTCbyte.Add(Convert.ToByte(setdatetime.Day));

            RTC_ISFormat rtc = GenericRTC.ClockWRITEBytes(objappSettings.GetMeterMode(), setdatetime.Year, setdatetime.Month, setdatetime.Day, setdatetime.Hour, setdatetime.Minute);
            RTCbyte.Add(rtc.dayofweek);
            RTCbyte.Add(Convert.ToByte(setdatetime.Hour));
            RTCbyte.Add(Convert.ToByte(setdatetime.Minute));
            RTCbyte.Add(Convert.ToByte(setdatetime.Second));

            RTCbyte.Add(0xFF);
            RTCbyte.Add(0x80);
            RTCbyte.Add(0x00);
           //RTCbyte.Add(0xFF);
           RTCbyte.Add(rtc.clockstatus);
            return RTCbyte;
        }

        private void rdAutoRTC_CheckedChanged(object sender, EventArgs e)
        {
            if (cmbReadFrequency.SelectedIndex > 0) dtpicMeterRTC.Enabled = false;
            else dtpicMeterRTC.Enabled = true;
        }

        private void rdManualRTC_CheckedChanged(object sender, EventArgs e)
        {
            if (cmbReadFrequency.SelectedIndex > 0) dtpicMeterRTC.Enabled = false;
            else dtpicMeterRTC.Enabled = true;
        }

       

        private void lblRead_Click(object sender, EventArgs e)
        {
              
            try
            {
                ControlState(false);
                grpRTC.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                TextBox[] txtboxobject = new TextBox[] { };
                Application.DoEvents();
                IsReadAborted=false;
                if (!objLI.ConnectToMeter()) return;
                do
                {
                   
                    this.Cursor = Cursors.WaitCursor;
                    txtClassid.Text =Convert.ToString( DLMSDataStracture.MeterRTCDataStracture.MeterRTCClassID);
                    byte[] obis = DLMSDataStracture.MeterRTCDataStracture.MeterRTCOBIS;

                    txtOBIS.Text = string.Join(".", obis.Select(b => b.ToString("X2")));

                    txtattribute.Text = Convert.ToString(DLMSDataStracture.MeterRTCDataStracture.MeterRTCValueAttribute);
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.MeterRTCDataStracture.MeterRTCOBIS, txtboxobject, "0", 1M, DLMSDataStracture.MeterRTCDataStracture.MeterRTCClassID, DLMSDataStracture.MeterRTCDataStracture.MeterRTCValueAttribute))
                    {
                        return;
                    }
                    
                    DisplayMeterRTC(GlobalObjects.objSerialComm.ReceiveBuffer);
                    if (cmbReadFrequency.SelectedIndex > 0)
                    {
                        Thread.Sleep(200);
                        Application.DoEvents();
                        Thread.Sleep(200);
                        Application.DoEvents();
                        Thread.Sleep(200);
                        Application.DoEvents();
                        Thread.Sleep(200);
                        Application.DoEvents();
                        Thread.Sleep(200);
                        Application.DoEvents();
                    }
                    Application.DoEvents();
                    Application.DoEvents();
                    if (cmbReadFrequency.SelectedIndex <= 0) break;
                } while (!IsReadAborted);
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
                grpRTC.Enabled = true;
                ControlState(true);
            }
        
        }

        private void lblWrite_Click(object sender, EventArgs e)
        {

            try
            {
                IsReadAborted = false;
                grpRTC.Enabled = false;
                ControlState(false);
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                Application.DoEvents();
                DateTime systemRTC = DateTime.Now.AddSeconds(-1);
                if (cmbReadFrequency.SelectedIndex == 0 || cmbReadFrequency.SelectedIndex == -1)
                {
                    if (dGVReadRTC.Columns.Contains("ColDiff"))
                    {
                        dGVReadRTC.Columns.Remove("ColDiff");
                    }
                    this.Cursor = Cursors.WaitCursor;
                    timerUpdateRTC.Enabled = false;
                   
                    if (!objLI.ConnectToMeter()) return;
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.MeterRTCDataStracture.MeterRTCValueAttribute, DLMSDataStracture.MeterRTCDataStracture.MeterRTCOBIS, DLMSDataStracture.MeterRTCDataStracture.MeterRTCClassID, DLMSDataStracture.MeterRTCDataStracture.MeterRTCDataType, DLMSDataStracture.MeterRTCDataStracture.MeterRTCDataLength, GetRTCBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;

                    dGVReadRTC.Rows.Add();
                    dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colSNo"].Value = dGVReadRTC.RowCount;
                    dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colRTC"].Value = systemRTC.Day.ToString("d2") + "/" + systemRTC.Month.ToString("d2") + "/" + systemRTC.Year.ToString("d2") + " " + systemRTC.Hour.ToString("d2") + ":" + systemRTC.Minute.ToString("d2") + ":" + systemRTC.Second.ToString("d2") + "    " + systemRTC.ToString("ddd").ToUpperInvariant();  //date.ToString("d2") + "/" + month.ToString("d2") + "/" + year.ToString("d2") + " " + hour.ToString("d2") + ":" + minute.ToString("d2") + ":" + second.ToString("d2") + "    " + GetWeekDayByValue(dayofWeek);
                    
                    dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["Colsystemrtc"].Value = systemRTC.Day.ToString("d2") + "/" + systemRTC.Month.ToString("d2") + "/" + systemRTC.Year.ToString("d2") + " " + systemRTC.Hour.ToString("d2") + ":" + systemRTC.Minute.ToString("d2") + ":" + systemRTC.Second.ToString("d2") + "    " + systemRTC.ToString("ddd").ToUpperInvariant();  //date.ToString("d2") + "/" + month.ToString("d2") + "/" + year.ToString("d2") + " " + hour.ToString("d2") + ":" + minute.ToString("d2") + ":" + second.ToString("d2") + "    " + GetWeekDayByValue(dayofWeek);

                    dGVReadRTC.CurrentCell = dGVReadRTC[0, dGVReadRTC.RowCount - 1];
                    dGVReadRTC.CurrentCell = dGVReadRTC[0, dGVReadRTC.RowCount - 1];
                    Application.DoEvents();
                    Application.DoEvents();
                    Application.DoEvents();
                    Application.DoEvents();
                    objLI.DisplayStatusMsg("Configuration Writting Successfully !", false);
                }
                else
                {
                    do
                    {

                        this.Cursor = Cursors.WaitCursor;
                        timerUpdateRTC.Enabled = false;

                        if (!objLI.ConnectToMeter()) return;
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.MeterRTCDataStracture.MeterRTCValueAttribute, DLMSDataStracture.MeterRTCDataStracture.MeterRTCOBIS, DLMSDataStracture.MeterRTCDataStracture.MeterRTCClassID, DLMSDataStracture.MeterRTCDataStracture.MeterRTCDataType, DLMSDataStracture.MeterRTCDataStracture.MeterRTCDataLength, GetRTCBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;

                        //if (dGVReadRTC.Columns.Contains("Colsystemrtc"))
                        //{
                        //    dGVReadRTC.Columns.Remove("Colsystemrtc");
                        //}
                        if (dGVReadRTC.Columns.Contains("ColDiff"))
                        {
                            dGVReadRTC.Columns.Remove("ColDiff");
                        }
                        dGVReadRTC.Rows.Add();
                        dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colSNo"].Value = dGVReadRTC.RowCount;



                        dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colRTC"].Value = systemRTC.Day.ToString("d2") + "/" + systemRTC.Month.ToString("d2") + "/" + systemRTC.Year.ToString("d2") + " " + systemRTC.Hour.ToString("d2") + ":" + systemRTC.Minute.ToString("d2") + ":" + systemRTC.Second.ToString("d2") + "    " + systemRTC.ToString("ddd").ToUpperInvariant();  //date.ToString("d2") + "/" + month.ToString("d2") + "/" + year.ToString("d2") + " " + hour.ToString("d2") + ":" + minute.ToString("d2") + ":" + second.ToString("d2") + "    " + GetWeekDayByValue(dayofWeek);

                        dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["Colsystemrtc"].Value = systemRTC.Day.ToString("d2") + "/" + systemRTC.Month.ToString("d2") + "/" + systemRTC.Year.ToString("d2") + " " + systemRTC.Hour.ToString("d2") + ":" + systemRTC.Minute.ToString("d2") + ":" + systemRTC.Second.ToString("d2") + "    " + systemRTC.ToString("ddd").ToUpperInvariant();  //date.ToString("d2") + "/" + month.ToString("d2") + "/" + year.ToString("d2") + " " + hour.ToString("d2") + ":" + minute.ToString("d2") + ":" + second.ToString("d2") + "    " + GetWeekDayByValue(dayofWeek);

                        dGVReadRTC.CurrentCell = dGVReadRTC[0, dGVReadRTC.RowCount - 1];
                        dGVReadRTC.CurrentCell = dGVReadRTC[0, dGVReadRTC.RowCount - 1];
                        Application.DoEvents();
                        Application.DoEvents();
                        Application.DoEvents();

                        Application.DoEvents();

                        //*************************************************************************


                        objLI.DisplayStatusMsg("Configuration Writting Successfully !", false);
                    } while (!IsReadAborted);
                }
                
            }

            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpRTC.Enabled = true;
                ControlState(true);
            }
        
        }

        private void lblExport_Click(object sender, EventArgs e)
        {
            try
            {
                ts_ActionControl.Enabled = false;
                if (dGVReadRTC.RowCount > 1)
                {
                    ServiceClass.ServiceInstance.ExportDataGridViewToExcel(dGVReadRTC, 1, 1, true, "RTC");
                    return;
                }
                else
                {
                    MessageBox.Show("No data to export.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            finally
            {
                ts_ActionControl.Enabled = true;
            }

           
        
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbReadFrequency_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbReadFrequency.SelectedIndex > 0) lblStop.Enabled = true;
            else lblStop.Enabled = false; 
        }

        private void lblStop_Click(object sender, EventArgs e)
        {
            IsReadAborted = true;
            Application.DoEvents();
            Application.DoEvents();
        }

        private void lblClear_Click(object sender, EventArgs e)
        {
            dGVReadRTC.Rows.Clear();

        }

        private void ControlState(bool status)
        {
            cmbReadFrequency.Enabled = status;
            lblRead.Enabled = status;
            lblWrite.Enabled = status;
            lblExport.Enabled = status;
            lblClear.Enabled = status;
            lblClose.Enabled = status;
        }

        private void lblClassid_Click(object sender, EventArgs e)
        {

        }

        private void cmbReadFrequency_Click(object sender, EventArgs e)
        {

        }
    }
}
