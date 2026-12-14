/*==================================
 * Work File      : frmStartStopMode.cs
 * Date Started   : 15/10/2010
 * Date Completed : 09/11/2010
 * Project        : MMP Software
 * Copyright      : Landis + Gyr
 * Revision       : 1.0
 * Author         : BalGovind
 * Last Modified  :  
 * Discription    : For Mater Start Stop Mode Accuracy Check Useing Local Communication
 ===================================*/
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using ApplicationInterface;
using SerialCommunication;
namespace APP_1PhaseNonDLMS
{
    public partial class frmAccuracyCheck : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        IECSerialComm objIECSerial = new IECSerialComm();
        IECLayerInterface objIECLI = new IECLayerInterface();
        IECCommonMethods objiecCmmmethod = new IECCommonMethods();
        DateTime startDatetime;
        string startEnergy = string.Empty;
        string stopEnergy = string.Empty;
        public frmAccuracyCheck()
        {
            InitializeComponent();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void frmStartStopMode_Load(object sender, EventArgs e)
        {
            stslblmsg.Text = "";
            int cntduration = 0;
            while (cntduration++ < 60) cmb_Duration.Items.Add(cntduration.ToString());
            cmb_Duration.SelectedIndex = 4;
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            if (btn_Start.Text == "Stop")
            {
             int msgres=Convert.ToInt16(MessageBox.Show("Test Is Running, Do You Want To Close the Start-Stop Window", "DLMS-PT", MessageBoxButtons.YesNo, MessageBoxIcon.Warning));
             if (msgres != 6) return;
            }
            this.Close();
        }

        private void btn_Start_Click(object sender, EventArgs e)
        {
            if (btn_Start.Text == "Stop")
            {
                btn_Start.ForeColor = Color.Black;
                btn_Start.Text = "Start";
               

            }
            else
            {
                txt_ReactiveE.Text = string.Empty;
                txt_ActiveE.Text = string.Empty;
                txt_ApparentE.Text = string.Empty;

                IR_kWh.Text = string.Empty;
                IR_kVAh.Text = string.Empty;
                IR_kVArh.Text = string.Empty;


                FR_kWh.Text = string.Empty;
                FR_KVAh.Text = string.Empty;
                FR_kVArh.Text = string.Empty;

                btn_Start.Text = "Stop";
                btn_Start.ForeColor = Color.Red;
                lbl_Duration.Text = "Duration (hh:mm:ss) 00:00:00";
                
            }
            CommandExecute();
        }

        private void timerCount_Tick(object sender, EventArgs e)
        {
            TimeSpan dtDuration = DateTime.Now - startDatetime;
            if (((dtDuration.Seconds) + (dtDuration.Minutes * 60) + (dtDuration.Hours * 3600))+3 == Convert.ToInt32(cmb_Duration.Text) * 60)  btn_Start_Click(this,e);
            dtDuration = DateTime.Now - startDatetime;
            lbl_Duration.Text = "Duration (hh:mm:ss) " + dtDuration.Hours.ToString("00") + ":" + dtDuration.Minutes.ToString("00") + ":" + dtDuration.Seconds.ToString("00");
        }
        /// <summary>
        /// Readout Command Execute here
        /// </summary>
        private void CommandExecute()
        {
            bool flg_isOk = false;
            
            btn_Cancel.Enabled = false;
            if (btn_Start.Text == "Start") btn_Start.Enabled = false;          
            stslblmsg.Text = "";
            try
            {
                this.Cursor = Cursors.WaitCursor;
                string tempread = ReadAccuracyCheckData();
                if(tempread.Length < 21)return;
                if (btn_Start.Text == "Stop") { startEnergy = objiecCmmmethod.GetMattachedRecords(tempread); }
                else stopEnergy = objiecCmmmethod.GetMattachedRecords(tempread);
                DisplayDetails();                               
                                     
                                   
                 
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString());
            }
            finally
            {
                this.Cursor = Cursors.Default;                
                btn_Start.Enabled = true;
                btn_Cancel.Enabled = true;
                if (flg_isOk)
                {
                    btn_Start.Text = "Start";                 
                    btn_Start.ForeColor = Color.Black;
                    timerCount.Enabled = false;
                }
                 
                
            }
        }

        private string ReadAccuracyCheckData()
        {
            

            objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();
            string readresponse = "";
            try
            {
                
                this.Cursor = Cursors.WaitCursor;
                if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return "";
                if (btn_Start.Text == "Stop")
                {
                    startDatetime = DateTime.Now;
                    timerCount.Enabled = true;
                }
                else timerCount.Enabled = false;
                readresponse = objIECLI.ReadDataBuffer("AccuracyCheck_RCommand");
                if (readresponse.IndexOf("Error") >= 0)
                {
                    MessageBox.Show("Meter Response :" + readresponse, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    objIECLI.DisplayStatusMsg("Invalid Meter Response !", true);
                    return "";
                }
                Application.DoEvents();
                return readresponse;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "";
            }
            finally
            {
                objIECLI.IECAssociationDisconnect();
                this.Cursor = Cursors.Default;
                
            }


        }

        private bool DisplayDetails()
        {
            try
            {
                 int charCount = 0;
                 if (btn_Start.Text == "Stop")
                 {

                     string start_Active = objIECSerial.HexToDecimalConversion(startEnergy.Substring(charCount, 8));
                     IR_kWh.Text = (Convert.ToDecimal(start_Active) / 1000).ToString("000000.000");
                     charCount += 10;
                     string start_Apprent = objIECSerial.HexToDecimalConversion(startEnergy.Substring(charCount, 8));
                     IR_kVAh.Text = (Convert.ToDecimal(start_Apprent) / 1000).ToString("000000.000");
                     charCount += 10;
                     string start_Reactive = objIECSerial.HexToDecimalConversion(startEnergy.Substring(charCount, 8));
                     IR_kVArh.Text = (Convert.ToDecimal(start_Reactive) / 1000).ToString("000000.000");
                 }
                 else if (btn_Start.Text == "Start")
                 {
                     string startPoweroffCnt = objIECSerial.HexToDecimalConversion(startEnergy.Substring(32, 2));
                     string stopPoweroffCnt = objIECSerial.HexToDecimalConversion(stopEnergy.Substring(32, 2));
                     if (stopEnergy != "" && startPoweroffCnt != stopPoweroffCnt) MessageBox.Show("Meter off During Accuracy Check ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);


                     string stop_Active = objIECSerial.HexToDecimalConversion(stopEnergy.Substring(charCount, 8));
                     FR_kWh.Text = (Convert.ToDecimal(stop_Active) / 1000).ToString("000000.000");
                     charCount += 10;
                     string stop_Apprent = objIECSerial.HexToDecimalConversion(stopEnergy.Substring(charCount, 8));
                     FR_KVAh.Text = (Convert.ToDecimal(stop_Apprent) / 1000).ToString("000000.000");
                     charCount += 10;
                     string stop_Reative = objIECSerial.HexToDecimalConversion(stopEnergy.Substring(charCount, 8));
                     FR_kVArh.Text = (Convert.ToDecimal(stop_Reative) / 1000).ToString("000000.000");

                     txt_ActiveE.Text = (Convert.ToDecimal(FR_kWh.Text) - Convert.ToDecimal(IR_kWh.Text)).ToString("000000.000");
                     txt_ApparentE.Text = (Convert.ToDecimal(FR_KVAh.Text) - Convert.ToDecimal(IR_kVAh.Text)).ToString("000000.000");
                     txt_ReactiveE.Text = (Convert.ToDecimal(FR_kVArh.Text) - Convert.ToDecimal(IR_kVArh.Text)).ToString("000000.000");
                 }
                 
                return true;
            }
            catch (Exception)
            {
                MessageBox.Show("Data Display Error!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                return false;
            }

        }
         
    }
}
