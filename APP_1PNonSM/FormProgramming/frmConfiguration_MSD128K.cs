using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Globalization;
using System.Collections;
using System.IO;
using System.Text.RegularExpressions;
using Utilities;
using ApplicationInterface;
namespace APP_E150MicroStar
{

    public partial class frmConfiguration_MSD128K : Form
    {

        Label[] lstEventList;
        CheckBox[] lstEventLog;
        CheckBox[] lstAlarm;
        public enum TAMPERCONFIGBIT
        {
            Earth_Tamper_Eanble = 0,
            Reverse_Tamper_Eanble = 1,
            Magnet_Tamper_Eanble = 2,
            Single_wire_Tamper_Eanble = 3,
            Neutral_Disturb_Tamper_Eanble = 4,
            Over_Voltage_Eanble = 5,
            Low_Voltage_Eanble = 6,
            Over_Current_Eanble = 7,
            Power_fail_Log_Eanble = 8,
            Over_Load_Eanble = 9,
            Cover_Open_Log_Eanble = 10,
            Coms_Card_Removal = 11,
            Relay_Disconnect_log_Eanble = 12,           
            Relay_Malfunction_Eanble = 13,
            ESD_Event_Eanble = 14,
            Reserved_1 = 15,
            Reserved_2 = 16,
            Reserved_3 = 17,
            Reserved_4 = 18,
            Reserved_5 = 19,
            Reserved_6 = 20,
            Reserved_7 = 21,
            Reserved_8 = 22,
            Reserved_9 = 23,
            Reserved_10 = 24,
            Reserved_11 = 25,
            Reserved_12 = 26,
            Reserved_13 = 27,
            Reserved_14 = 28,
            Reserved_15 = 29,
            Reserved_16 = 30,
            Reserved_17 = 31          


        }
        public enum LSOBJECTBIT
        {
            Date_Time = 0,
            Average_Voltage = 1,
            Block_KWh_import_forwarded = 2,
            Block_KVAh_import_forwarded = 3,
            Block_KWh_export = 4,
            Block_KVAh_export = 5,
            Average_Current = 6,
            Temperature=7,

            Average_Neutral_Current = 8,
            Reactive_Lead_Energy_Export = 9,
            Reactive_Lag_Energy_Export = 10,
            Reactive_Lead_Energy_Import = 11,
            Reactive_Lag_Energy_Import = 12
        }

        private string[] strtamperdetails = new string[] { "Earth Tamper", "Reverse Tamper", "Magnet Tamper", "Single wire Tamper", "Neutral Disturb Tamper", "Over Voltage", "Low Voltage", "Over Current", "Power fail Log", "Over Load", "Cover Open Log", "Coms Card Removal", "Relay Connect-Disconnect Log", "Relay Malfunction", "ESD Event" };

        #region Constant Variables

        public static int DefaultTamperPersistanceTime = 60;
        public static decimal DefaultTOUPriceSlab = 10.50M;

        #endregion

        TextBox[] txtobjtampPersistance;
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        bool IsAbort = false;
        string pfdata = string.Empty;        
        byte[] HDLCCommand = new byte[200];
        //byte HDLCIndex = 0;
        string data = string.Empty;
        string opencfgFilePath = "";
        public frmConfiguration_MSD128K(string openFilePath)
        {
            InitializeComponent();

            //----------------------Tamper SRPF------------------------
            lstEventList = new Label[] { lblEventList1, lblEventList2, lblEventList3, lblEventList4, lblEventList5, lblEventList6, lblEventList7, lblEventList8, lblEventList9, lblEventList10, lblEventList11, lblEventList12, lblEventList13, lblEventList14, lblEventList15 };
            lstEventLog = new CheckBox[] { chkEventLog1, chkEventLog2, chkEventLog3, chkEventLog4, chkEventLog5, chkEventLog6, chkEventLog7, chkEventLog8, chkEventLog9, chkEventLog10, chkEventLog11, chkEventLog12, chkEventLog13, chkEventLog14, chkEventLog15};
            lstAlarm = new CheckBox[] { chkAlarm1, chkAlarm2, chkAlarm3, chkAlarm4, chkAlarm5, chkAlarm6, chkAlarm7, chkAlarm8, chkAlarm9, chkAlarm10, chkAlarm11, chkAlarm12, chkAlarm13, chkAlarm14, chkAlarm15 };
            int paraCnt = 0;
            while (paraCnt < strtamperdetails.Length)
            {
                lstEventList[paraCnt].Text = strtamperdetails[paraCnt++];

                if (paraCnt - 1 == 7 || paraCnt - 1 == 9 || paraCnt - 1 == 11 || paraCnt - 1 == 12 || paraCnt - 1 == 13 || paraCnt - 1 == 14)
                {
                    lstEventList[paraCnt - 1].Enabled = false;
                    lstEventLog[paraCnt - 1].Enabled = false;
                }                
            }
            chkAllAlarm.Enabled = false;
            //----------------------------------------------------------

            #region Objects

             //ALI
             //txtobjtampPersistance = new TextBox[] { txtPersistanceEarthO, txtPersistanceRevO, txtPersistanceVoltageDistO, txtPersistanceMagnetO, txtPersistanceSingleWireO, txtPersistancePoweroffO };
             txtobjtampPersistance = new TextBox[] { txtPersistanceEarthO, txtPersistanceEarthR, txtPersistanceRevO, txtPersistanceRevR, txtPersistanceVoltageDistO, txtPersistanceVoltageDistR, txtPersistanceMagnetO, txtPersistanceMagnetR, txtPersistanceSingleWireO, txtPersistanceSingleWireR, txtPersistancePoweroffO, txtPersistancePoweroffR };
            #endregion

            opencfgFilePath = openFilePath;
        }            

        private void frmConfiguration_Load(object sender, EventArgs e)
        {    
        
            ResetsConfigurations(false);
            ToolTip tptimedurationmultifact = new ToolTip();
            tptimedurationmultifact.SetToolTip(chktimedurationmultifact, "Display Parameter Timeout in normal mode will be 2 times the programmed value");
            if (opencfgFilePath == "") opencfgFilePath = Application.StartupPath + @"\128E150.cfg";
            if (opencfgFilePath == "NEW") ResetsConfigurations(false);
            else
            {
                if (!DisplayFillConfigData(opencfgFilePath)) return;
            }
            
        }
        
        private void lblRead_Click(object sender, EventArgs e)
        {

            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                IsAbort = false;
                if (!IsAnyOptionSelected())
                {
                    MessageBox.Show("Select Atleast One Option from Configuration options To Read!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                if (ChkBillingDateTimenCycle.Checked)
                {
                    if (!chkBillingDatetime.Checked && !chkBillingCycle.Checked)
                    {

                        MessageBox.Show("Please Select Billing Date & time OR  Billing Cycle To Read!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                        return;

                    }
                }

                ResetStatusScreen();
                ControlsStatus(false);               
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (ChkBillingDateTimenCycle.Checked) { if (!IsValidatedBillDateandCycle(false)) return; }
                if (chkDispAutoScroll.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading AutoScroll Display Parameters...", false);
                    Application.DoEvents();
                    if (ReadAutoScrollDisplayParameters()) { pbAtoScrollYes.Visible = true; }
                    else { PBScrollNo.Visible = true; }
                }
                if (chkDispPushButton.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading Push Button Display Parameters...", false);
                    Application.DoEvents();
                    if (ReadPushButtonDisplayParameters()) { PBPushYes.Visible = true; }
                    else { PBPushNo.Visible = true; }
                }
                if (chkdispbatmode.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading Battery Mode Display Parameters...", false);
                    Application.DoEvents();
                    if (ReadBatteryModeDisplayParameters()) { PBbatYes.Visible = true; }
                    else { PBbatNo.Visible = true; }
                }
                if (chkdispConfig.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading Display Configuration...", false);
                    Application.DoEvents();
                    if (ReadDisplatConfig()) { PBDispCfgYes.Visible = true; }
                    else { PBDispCfgNo.Visible = true; }
                }
                if (chkDispTamperConfig.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading Tamper Configuration...", false);
                    Application.DoEvents();
                    if (ReadTamperConfig()) { PBtampcfgYes.Visible = true; }
                    else { PBTampCfgNo.Visible = true; }
                }
                 
                if (chkIP.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading Demand IP...", false);
                    Application.DoEvents();
                    if (ReadIntegrationPeriod()) 
                    {
                        PBIPYes.Visible = true; 
                    }
                    else { PBIPNO.Visible = true; }
                }

                if (chkSIP.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading Survey IP...", false);
                    Application.DoEvents();
                    if (ReadSurveyIntegrationPeriod())
                            PBSIPYes.Visible = true;
                    else { PBSIPNO.Visible = true; }
                }


                if (ChkBillingDateTimenCycle.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading Billing Date and Time ...", false);
                    Application.DoEvents();
                    if (ReadBillingDatetimeandCycle()) { PbBillingdateTimeYes.Visible = true; }
                    else { PBBillingDateTimeNO.Visible = true; }
                }
                
                if (chkResolution.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading Resolution...", false);
                    Application.DoEvents();
                    if (ReadResolution()) { PBResolutionYes.Visible = true; }
                    else { PBResolutionNO.Visible = true; }
                }
                if (chklsobj.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading LS Capture Object Parameters ...", false);
                    Application.DoEvents();
                    if (ReadLSCaptureobject()) { PBlsYes.Visible = true; }
                    else { PBlsNo.Visible = true; }
                }
                
                objLI.DisplayStatusMsg("Configuration Command Executed !", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                ControlsStatus(true);
                IsAbort = false;
            }

        }

        private void lblWrite_Click(object sender, EventArgs e)
        {

            try
            {
                IsAbort = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                if (!IsValidConfigurations()) return;
                ResetStatusScreen();
                ControlsStatus(false);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;

                if (chkDispAutoScroll.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writing AutoScroll Display Parameters...", false);
                    Application.DoEvents();
                    if (WriteAutoScrollDisplayParameters()) { pbAtoScrollYes.Visible = true; }
                    else { PBScrollNo.Visible = true;  }
                }
                if (chkDispPushButton.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writting Push Button Display Parameters...", false);
                    Application.DoEvents();
                    if (WritePushButtonDisplayParameters()) { PBPushYes.Visible = true; }
                    else { PBPushNo.Visible = true; }
                }
                if (chkdispbatmode.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writting Battery Mode Display Parameters...", false);
                    Application.DoEvents();
                    if (WriteBatteryModeDisplayParameters()) { PBbatYes.Visible = true; }
                    else { PBbatNo.Visible = true; }
                }
                if (chkdispConfig.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writting Display Configuration...", false);
                    Application.DoEvents();
                    if (WriteDisplatConfig()) { PBDispCfgYes.Visible = true; }
                    else { PBDispCfgNo.Visible = true; }
                }
                if (chkDispTamperConfig.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writting Tamper Configuration...", false);
                    Application.DoEvents();
                    if (WriteTamperConfig()) { PBtampcfgYes.Visible = true; }
                    else { PBTampCfgNo.Visible = true; }
                }
                 
                if (chkIP.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writting Demand IP...", false);
                    Application.DoEvents();
                    if (WriteIntegrationPeriod())
                    {
                        
                        PBIPYes.Visible = true; 
                        
                    }
                    else { PBIPNO.Visible = true; }
                }

                if (chkSIP.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writting Survey IP...", false);
                    Application.DoEvents();
                    if (WriteSurveyPeriod())
                    {
                       PBSIPYes.Visible = true;
                    }
                    else { PBSIPNO.Visible = true; }
                }


                if (ChkBillingDateTimenCycle.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writting Billing Date and Time ...", false);
                    Application.DoEvents();
                    if (WriteBillingDatetimeandCycle()) { PbBillingdateTimeYes.Visible = true; }
                    else { PBBillingDateTimeNO.Visible = true; }
                }
                
                if (chkResolution.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writting Resolution...", false);
                    Application.DoEvents();
                    if (WriteResolution()) { PBResolutionYes.Visible = true; }
                    else { PBResolutionNO.Visible = true; }
                }
                if (chklsobj.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writing LS Captured Objects...", false);
                    Application.DoEvents();
                    if (WriteLSCaptureobject()) { PBlsYes.Visible = true; }
                    else { PBlsNo.Visible = true; }
                }
                 

                objLI.DisplayStatusMsg("Configuration Command Executed !", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                ControlsStatus(true);
                IsAbort = false;
            }

        }

        private void lblAbort_Click(object sender, EventArgs e)
        {
            Application.DoEvents();
            IsAbort = true;
            Application.DoEvents();
        }

        private void lblReset_Click(object sender, EventArgs e)
        {
            AppSettings objappSettings = new AppSettings();
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            chkSelectALLConfigOption.Checked = true; chkSelectALLConfigOption.Checked = false;
            ResetsConfigurations(true);
            string path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ObjectFile_DefaultConfig_E150DLMS;
            if (!DisplayFillConfigData(path)) return;
            objLI.DisplayStatusMsg("Configuration Reset Successfully !", false);

            //ALI            
            txtPersistancePoweroffR.Text = "1";

            //Reset
            txtOVOPersistence.Text = "60";
            txtOVOParam1.Text = "230";
            txtLVOPersistence.Text = "60";
            txtLVOParam1.Text = "120";
            txtOverLoadBytesPersistance.Text = "60";
            txtpower.Text = "5";
            txtOCOPersistence.Text = "60";
            txtOCOParam1.Text = "60";

        }

        private void lblNew_Click(object sender, EventArgs e)
        {
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            ResetsConfigurations(false);
            objLI.DisplayStatusMsg("Configuration Refresh Successfully !", false);
           
            //ALI
            txtPersistancePoweroffR.Text = "1";

            txtPersistanceSingleWireO.Text="";
            txtPersistanceVoltageDistO.Text = "";

            //New
            txtOVOPersistence.Text = "60";
            txtOVOParam1.Text = "230";
            txtLVOPersistence.Text = "60";
            txtLVOParam1.Text = "120";
            txtOverLoadBytesPersistance.Text = "60";
            txtpower.Text = "5";
            txtOCOPersistence.Text = "60";
            txtOCOParam1.Text = "60";
           
        }

        private void lblSave_Click(object sender, EventArgs e)
        {
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                String strFileName;
                SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
                SaveFileDialog1.Filter = "CFG Files (*.cfg)|*.cfg|All Files (*.*)|*.*";
                SaveFileDialog1.FileName = "E150DLMS128_" + System.DateTime.Now.ToString("ddMMHHmmss");
                DialogResult result = SaveFileDialog1.ShowDialog();
                if (result != DialogResult.OK) return;
                strFileName = SaveFileDialog1.FileName;
                FileStream file1 = new FileStream(strFileName, FileMode.Create);
                StreamWriter wr1 = new StreamWriter(file1);
              
                string GetCommandValue = GetConfigurationCommandValue(false);
                string[] getTotalCommand = GetCommandValue.Split('\n');
                string dataValue = "<Info>," + "NV Map Code = 128E150DLMS-" + (getTotalCommand.Length).ToString("00") + ",</Info>";
                wr1.Write(dataValue + GetCommandValue);                 
                wr1.Close();
                file1.Close();
                objLI.DisplayStatusMsg("File Saved Successfully !", false);
             }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Save Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblOpen_Click(object sender, EventArgs e)
        {
            try
            {               
                openFileDialog1.Filter = "Configuration Files (*.cfg)|*.CFG";
                openFileDialog1.Title = "Please Select Configuration File";
                openFileDialog1.FileName = "";
                string fileName = "";              
                if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                fileName = openFileDialog1.FileName;
                chkSelectALLConfigOption.Checked = false;
                chkSelectALLConfigOption_CheckedChanged(this, e);
                if (!DisplayFillConfigData(fileName)) return;
               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool DisplayFillConfigData(string srcFileName)
        {
            try
            {
                

               
                chkSelectALLConfigOption.Checked = false;
                string strFileData = DLMSDataStracture.ReadUserFileData(srcFileName);
                if (strFileData != null && strFileData != "")
                {
                    string[] dataPacket = strFileData.Split(',');
                    if (dataPacket.Length <= 0)
                    {
                        MessageBox.Show("Invalid/ Blank File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                    if (dataPacket[1].IndexOf("E150DLMS") < 0)
                    {
                        MessageBox.Show("Invalid File Selected !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                    int paraCount = 2;
                    ResetsConfigurations(false);
                    while (paraCount < dataPacket.Length - 1)
                    {
                        int paraIDX = GetParaIndex(dataPacket[paraCount++].ToString());
                        if (paraIDX < 0) { paraCount++; continue; }

                        if (!DisplayConfigurationData(dataPacket[paraCount++].ToString(), paraIDX))
                        {
                            MessageBox.Show("Unable To Display File Configuration !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return false;
                        }

                    }
                    objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                    objLI.DisplayStatusMsg("Configuration File open Successfully !", false);
                    
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Display Error!" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private int GetParaIndex(string inpPra)
        {            
            try
            {
                if (inpPra.IndexOf("<AutoScroll>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.AutoScroll;
                else if (inpPra.IndexOf("<PushButton>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.PushButton;
                else if (inpPra.IndexOf("<BatteryMode>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.BatteryMode;
                else if (inpPra.IndexOf("<DisplayConfig>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.DisplayConfig;
                else if (inpPra.IndexOf("<TamperConfig>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.TamperConfig;
                else if (inpPra.IndexOf("<TamperPersistance>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.TamperPersistance;
                else if (inpPra.IndexOf("<DemandIP>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.DemandIP;
                else if (inpPra.IndexOf("<SurveyIP>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.SURVEYIP;
                else if (inpPra.IndexOf("<BillingDateTime>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.BillingDateTime;
                else if (inpPra.IndexOf("<BillingCycle>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.BillingCycle;
                else if (inpPra.IndexOf("<LoadControl>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.LoadControl;
                else if (inpPra.IndexOf("<TOUPriceSlab>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.TOUPriceSlab;
                else if (inpPra.IndexOf("<Resolution>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.Resolution;
                else if (inpPra.IndexOf("<LSCaptureobject>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.LSCaptureobject;
                else if (inpPra.IndexOf("<OverVoltage>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.TamperThresholdOverVoltage;
                else if (inpPra.IndexOf("<LowVoltage>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.TamperThresholdLowVoltage;
                else if (inpPra.IndexOf("<OverLoad>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.TamperThresholdOverLoad;
                else if (inpPra.IndexOf("<OverCurrent>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.TamperThresholdOverCurrent;
                else if (inpPra.IndexOf("<EventAlarm>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.EventLog;
                else return -1;
            }
            catch (Exception)
            {
                return -1;
            }
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }             

        private bool DisplayParaValidation()
        {
            //-------------------------------Display Parameters-----------------------------------
            
            if (chkDispAutoScroll.Checked)
            {
                if (lstDisplatAutoSelected.Items.Count <= 0)
                {
                    MessageBox.Show("Select Atleast One Auto Scroll Parameter To Write!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                if (lstDisplatAutoSelected.Items.Count > 64)
                {
                    MessageBox.Show("Maximum 64 Auto Scroll Parameter Can Be Write!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
            }
            if (chkDispPushButton.Checked)
            {
                if (lstDisplayPushSelected.Items.Count <= 0)
                {
                    MessageBox.Show("Select Atleast One Push Button Parameter To Write!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                if (lstDisplayPushSelected.Items.Count > 64)
                {
                    MessageBox.Show("Maximum 64 Push Button Parameter Can Be Write!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
            }
            return true;
            //---------------------------------------------------------------------------------------------------------------------------------------
        }
      
        private void ResetStatusScreen()
        {
            pbAtoScrollYes.Visible = false; 
            PBScrollNo.Visible = false;
            PBPushYes.Visible = false;
            PBPushNo.Visible = false;
            PBDispCfgYes.Visible = false;
            PBDispCfgNo.Visible = false;
            PBtampcfgYes.Visible = false;
            PBTampCfgNo.Visible = false;
           
            PBIPYes.Visible = false;
            PBIPNO.Visible = false;
            PBSIPYes.Visible = false;
            PBSIPNO.Visible = false;
            PbBillingdateTimeYes.Visible = false;
            PBBillingDateTimeNO.Visible = false;            
            PBResolutionYes.Visible = false;
            PBResolutionNO.Visible = false;

            PBbatNo.Visible = false;
            PBbatYes.Visible = false;

            PBlsNo.Visible = false;
            PBlsYes.Visible = false;
           
        }

        private bool DLMSSignON()
        {
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return false;
                this.Cursor = Cursors.WaitCursor;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void DisplayDatainControl(byte[] receivedData, TextBox[] txtboxobject, string displayFormat, decimal emf)
        {
            try
            {
                int startDataindx = 18;
                string[] TamperpersistanceTime = new string[8];

                if (receivedData[startDataindx++] == 0x02) //srtact
                {
                    int stractcount = 0;
                    int lengthodstruct = receivedData[startDataindx++];//length of stract
                    while (stractcount < lengthodstruct)
                    {
                        if (receivedData[startDataindx] == 18)//unsigned 2 byte
                        {
                            startDataindx++;
                            TamperpersistanceTime[0] = receivedData[startDataindx++].ToString("X").PadLeft(2, '0');
                            TamperpersistanceTime[1] = receivedData[startDataindx++].ToString("X").PadLeft(2,'0');
                            txtboxobject[stractcount].Text = (Convert.ToInt32((TamperpersistanceTime[0] + TamperpersistanceTime[1]), 16) / emf).ToString(displayFormat);
                           
                            
                        }
                        else if (receivedData[startDataindx] == 17)//unsigned long 1 byte
                        {
                            startDataindx++;
                            TamperpersistanceTime[0] = receivedData[startDataindx++].ToString("X");
                            txtboxobject[stractcount].Text = (Convert.ToInt32((TamperpersistanceTime[0]), 16) / emf).ToString(displayFormat);

                        }
                        stractcount++;
                    }

                }


            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }


        }

        private void TextValueDataFormatCheck(TextBox objtextbox, double maxvalue, double defaltvalue, bool isPrice)
        {
            double objdec;
            try
            {
                if (objtextbox.Text.Trim().Length <= 0) objtextbox.Text = defaltvalue.ToString();
                if (double.TryParse(objtextbox.Text.Trim(), out objdec))
                {
                    double tempratedecimal = Convert.ToDouble(objtextbox.Text.Trim());
                    if (tempratedecimal > maxvalue)
                    {
                        MessageBox.Show("Value Should <=" + maxvalue, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        objtextbox.Focus();
                        return;
                    }
                    if (isPrice) objtextbox.Text = tempratedecimal.ToString("0.00");
                    else objtextbox.Text = tempratedecimal.ToString();
                }
                else
                {
                    MessageBox.Show("Enter only Numeric Value <=654.99", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    objtextbox.Focus();
                    return;
                }

            }
            catch (Exception)
            {
            }
        }

        private bool TextValueLimitCheck(TextBox objtextbox, decimal maxvalue, decimal minvalue)
        {
           
            try
            {
                   decimal tempratedecimal = Convert.ToDecimal(objtextbox.Text.Trim());
                    if (tempratedecimal > maxvalue)
                    {
                        objLI.DisplayStatusMsg("Tamper Threshold Value Should <=" + maxvalue, true);
                        //MessageBox.Show("Value Should <=" + maxvalue, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        objtextbox.Focus();
                        return false;
                    }
                    if (tempratedecimal < minvalue)
                    {
                        objLI.DisplayStatusMsg("Tamper Threshold Value Should >=" + minvalue, true);
                        //MessageBox.Show("Value Should >=" + minvalue, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        objtextbox.Focus();
                        return false;
                    }
                    return true;
                 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
        }

        private bool IsAnyOptionSelected()
        {
            bool hasSelected=false;
            Control.ControlCollection objselectedOption = this.grpConfigOptions.Controls;
            foreach (Control C in objselectedOption) 
            {
                try
                {
                    if (((CheckBox)C).Checked) hasSelected = true;
                }
                catch(Exception)
                {
                }
            }
            return hasSelected;
        }

        private void ControlsStatus(bool IsEnabled)
        {
            lblRead.Enabled = IsEnabled;
            lblWrite.Enabled = IsEnabled;
            lblReset.Enabled = IsEnabled;
            lblClose.Enabled = IsEnabled;
            lblNew.Enabled = IsEnabled;
            lblOpen.Enabled = IsEnabled;
            lblSave.Enabled = IsEnabled;
            tabConfigurations.Enabled = IsEnabled;
            grpConfigOptions.Enabled = IsEnabled;
            chkSelectALLConfigOption.Enabled = IsEnabled;

        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void chkSelectALLConfigOption_CheckedChanged(object sender, EventArgs e)
        {
            Control.ControlCollection objselectedOption = this.grpConfigOptions.Controls;
            foreach (Control C in objselectedOption)
            {
                try
                {
                    ((CheckBox)C).Checked = chkSelectALLConfigOption.Checked;
                }
                catch (Exception)
                {
                }
            }
            
        }     

        private void ResetsConfigurations(bool IsReset)
        {
            try
            {
                chkSelectALLConfigOption.Checked = false;
                ResetStatusScreen();
                FillDisplayParametersList();
                ResetDisplayConfiguration();
                cmbPFSelection.SelectedIndex = 0;  //Tamper Config Reset
                cmbRefVoltage.SelectedIndex = 0;   //Tamper Config Reset
                cmbBoxIntegrationPeriod.SelectedIndex = 0;
                cmbsip.SelectedIndex = 0;
                cmbBoxBillingPeriod.SelectedIndex = 0;
                rd_everyMonth.Checked = true;
                 
                cmbReadoutDemandResolution.SelectedIndex = 0;
                cmbEnergyRegResolution.SelectedIndex = 0;

                chktimedurationmultifact.Checked = false;
                chknoofbillingmonth.Checked = false;
                //rdLEDConfig1.Checked = true;
                //rdLEDConfig1.Checked = true;

                chkHRMode.Checked = true;
                chkReverseMode.Checked = true;
                chkScrollLockMode.Checked = true;

                cmbLDSMLimit.SelectedIndex = 0;
                cmbLDSMEnableDisable.SelectedIndex = 0;
                comboBox_SWTDialTestDuration.SelectedIndex = 0;
                comboBox_SWTNoOfTests.SelectedIndex = 0;
                comboBox_SWTDialTestDuration.SelectedIndex = 0;
                comboBox_SWTNoOfTests.SelectedIndex = 0;

                cmbReverseModeEnableTime.Enabled = true;
                cmb_HREnabled.Enabled=true;
                cmbReverseModeEnableTime.Text="5";
                cmb_HREnabled.Text = "10";
                //----------------------Display LED Config--------------------------
                ResetLEDConfig();
                //rdLEDConfig1.Checked = false;
                //rdLEDConfig1.Checked = true;
                 //-------------------------Tamper Configuration----------------------
                Control.ControlCollection objgrpTamperscfg = this.grpTamperscfg.Controls;
                foreach (Control C in objgrpTamperscfg)
                {
                    try
                    {
                         ((CheckBox)C).Checked = false;                          
                         
                    }
                    catch (Exception)
                    {
                    }
                }
                    //-------------------------Tamper Persistance Timing Default Value----------------------
                    Control.ControlCollection objTampperis = this.tablpTamperPersistance.Controls;
                    foreach (Control C in objTampperis)
                    {
                        try
                        {
                            if (((TextBox)C).Name.IndexOf("txt") >= 0)
                            {
                                if (IsReset) ((TextBox)C).Text = DefaultTamperPersistanceTime.ToString();
                                else ((TextBox)C).Text = "";
                            }
                        }
                        catch (Exception)
                        {
                        }
                    }
                    txtPersistanceSingleWireO.Text = "1";
                    txtPersistanceVoltageDistO.Text = "1";                    

                    //-------------------------Tamper Threshold Deault Value----------------------

                    if (IsReset) { txtOVOPersistence.Text = "300"; txtLVOPersistence.Text = "300"; txtOverLoadBytesPersistance.Text = "300"; txtOCOPersistence.Text = "300"; txtOVOParam1.Text = "300"; txtLVOParam1.Text = "120"; txtpower.Text = "5"; txtOCOParam1.Text = "66"; }
                    else { txtOVOPersistence.Text = ""; txtLVOPersistence.Text = ""; txtOverLoadBytesPersistance.Text = ""; txtOCOPersistence.Text = ""; txtOVOParam1.Text = ""; txtLVOParam1.Text = ""; txtpower.Text = ""; txtOCOParam1.Text = ""; }
                    
                     
                //---------------------------------------Tamper SRPF-------------------------
                    chkAllEventLog.Checked = false;
                    chkAllAlarm.Checked = false;
                    ResetEventLog();
                    ResetAlarmLog();
                //------------------------------------------------------------------------
                    int Count = 0;
                    cmbCaseTamperTimeout.Items.Clear();
                    while (Count <= 15) cmbCaseTamperTimeout.Items.Add(Count++);
                    chkCaseTamperTimeout.Checked = false; cmbCaseTamperTimeout.Enabled = false;
                    cmbCaseTamperTimeout.SelectedIndex = 0;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reseting Failed !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region DisplayParametersActions

        private bool ReadAutoScrollDisplayParameters()
        {
            
            try
            { 
                if (chkDispAutoScroll.Checked) lstDisplatAutoSelected.Items.Clear();
                tabConfigurations.Enabled = false;               
                TextBox[] lstboxobject = new TextBox[] { };
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> displayPara = objdispara.GetDisplayParameterList_MicroStarDLMS128();
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayOBIS, lstboxobject, "0", 1M, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayClassID, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayValueAttribute)) { return false; }
                DisplayPushnAutoScrollParameters(GlobalObjects.objSerialComm.ReceiveBuffer, lstDisplatAutoSelected, displayPara);
                lblDisplayParaTotalSelected.Text = "Total Selected:" + "\n          " + lstDisplatAutoSelected.Items.Count.ToString();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            
        }
        private bool ReadBatteryModeDisplayParameters()
        {

            try
            {
                if (chkdispbatmode.Checked) lstbatmode_selected.Items.Clear();
                tabConfigurations.Enabled = false;
                TextBox[] lstboxobject = new TextBox[] { };
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> displayPara = objdispara.GetDisplayParameterList_MicroStarDLMS128();
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.BatterymodeDisplayDataStructure.BatterymodeDisplayOBIS, lstboxobject, "0", 1M, DLMSDataStracture.BatterymodeDisplayDataStructure.BatterymodeDisplayClassID, DLMSDataStracture.BatterymodeDisplayDataStructure.BatterymodeDisplayValueAttribute)) { return false; }
                DisplayPushnAutoScrollParameters(GlobalObjects.objSerialComm.ReceiveBuffer, lstbatmode_selected, displayPara);
                lstbatmode_totsel.Text = "Total Selected:" + "\n          " + lstbatmode_selected.Items.Count.ToString();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        private bool ReadPushButtonDisplayParameters()
        {

            try
            {
                if (chkDispPushButton.Checked) lstDisplayPushSelected.Items.Clear();           
                TextBox[] lstboxobject = new TextBox[] { };
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> displayPara = objdispara.GetDisplayParameterList_MicroStarDLMS128();
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayOBIS, lstboxobject, "0", 1M, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayClassID, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayValueAttribute, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) { return false; }
                DisplayPushnAutoScrollParameters(GlobalObjects.objSerialComm.ReceiveBuffer, lstDisplayPushSelected, displayPara);                 
                lblDispPushTotal.Text = "Total Selected:" + "\n          " + lstDisplayPushSelected.Items.Count.ToString();                 
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        private bool WriteAutoScrollDisplayParameters()
        {
            try
            {
                if (!objLI.WriteDataToMeter(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayValueAttribute, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayOBIS, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayClassID, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayDataType, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayDataLength_1PNONAMI, GetDisplayParaByte(lstDisplatAutoSelected), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        private bool WriteBatteryModeDisplayParameters()
        {
            try
            {
                if (!objLI.WriteDataToMeter(DLMSDataStracture.BatterymodeDisplayDataStructure.BatterymodeDisplayValueAttribute, DLMSDataStracture.BatterymodeDisplayDataStructure.BatterymodeDisplayOBIS, DLMSDataStracture.BatterymodeDisplayDataStructure.BatterymodeDisplayClassID, DLMSDataStracture.BatterymodeDisplayDataStructure.BatterymodeDisplayDataType, DLMSDataStracture.BatterymodeDisplayDataStructure.BatterymodeDisplayDataLength, GetDisplayParaByte(lstbatmode_selected), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }


        private bool WritePushButtonDisplayParameters()
        {
            try
            {
                if (chkDispPushButton.Checked) if (!objLI.WriteDataToMeter(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayValueAttribute, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayOBIS, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayClassID, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayDataType, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayDataLength_1PNONAMI, GetDisplayParaByte(lstDisplayPushSelected), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }


        private void FillDisplayParametersList()
        {
            lstDisplayAutoAll.Items.Clear();
            lstDisplayPushAll.Items.Clear();
            lstDisplatAutoSelected.Items.Clear();
            lstDisplayPushSelected.Items.Clear();
            lstbatmode.Items.Clear();
            lstbatmode_selected.Items.Clear();
            DisplayParameterList objdispara = new DisplayParameterList();
            Dictionary<string, int> displayPara = objdispara.GetDisplayParameterList_MicroStarDLMS128();
            string[] ParameterValue = displayPara.Keys.ToArray();
            int ItemIndex = 0;
            while (ItemIndex < ParameterValue.Length)
            {
                lstDisplayAutoAll.Items.Add(ParameterValue[ItemIndex]);
                lstbatmode.Items.Add(ParameterValue[ItemIndex]);
                lstDisplayPushAll.Items.Add(ParameterValue[ItemIndex++]);
            }
        }
      

        private void btnDispAutoMove_Click(object sender, EventArgs e)
        {
          
            if (lstDisplayAutoAll.SelectedItems.Count + lstDisplatAutoSelected.Items.Count > 64)
            {
                MessageBox.Show("Maximum Selection Limit is Only 64 Parameter!!" + "\n" + "Your Current Selection is: " + (lstDisplayAutoAll.SelectedItems.Count + lstDisplatAutoSelected.Items.Count).ToString() + " Parameters \n", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
  
            }
            else
            {
                MoveItem(lstDisplayAutoAll, lstDisplatAutoSelected);
                lblDisplayParaTotalSelected.Text = "Total Selected:" + "\n          " + lstDisplatAutoSelected.Items.Count.ToString();
            }
           
        }

        private void btnDispAutoMoveAll_Click(object sender, EventArgs e)
        {

            if (lstDisplayAutoAll.Items.Count > 64)
            {
                MessageBox.Show("Maximum Selection Limit is Only 64 Parameter!!" + "\n" + "Your Current Selection is: " + (lstDisplayAutoAll.Items.Count + lstDisplatAutoSelected.Items.Count).ToString() + " Parameters \n", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
  
            }
            else
            {
                MoveItem(lstDisplayAutoAll, lstDisplatAutoSelected);
                lblDisplayParaTotalSelected.Text = "Total Selected:" + "\n          " + lstDisplatAutoSelected.Items.Count.ToString();
            }
        }

        private void btnDispAutoRemove_Click(object sender, EventArgs e)
        {
            RemoveItem(lstDisplayAutoAll, lstDisplatAutoSelected);
            lblDisplayParaTotalSelected.Text = "Total Selected:" + "\n          " + lstDisplatAutoSelected.Items.Count.ToString();
        }

        private void btnDispAutoRemoveAll_Click(object sender, EventArgs e)
        {
            lstDisplatAutoSelected.Items.Clear();
            lblDisplayParaTotalSelected.Text = "Total Selected:" + "\n          " + lstDisplatAutoSelected.Items.Count.ToString();
        }

        private void btnDispAutoMoveUP_Click(object sender, EventArgs e)
        {
            MoveLstItemsUp(lstDisplatAutoSelected);
        }

        private void btnDispAutoMoveDown_Click(object sender, EventArgs e)
        {
            MoveLstItemsDown(lstDisplatAutoSelected);
        }
        private void btnbatmode_moveup_Click(object sender, EventArgs e)
        {
            MoveLstItemsUp(lstbatmode_selected);
        }

        private void btnbatmode_movedown_Click(object sender, EventArgs e)
        {
            MoveLstItemsDown(lstbatmode_selected);
        }

        private void MoveAll(ListBox lstDisplatAutoAll, ListBox lstSelect)
        {

            lstSelect.Items.Clear();
            lstSelect.Items.AddRange(lstDisplatAutoAll.Items);

        }

        private void MoveItem(ListBox lstTotal, ListBox lstSelect)
        {
            int lstAllIdx = lstTotal.SelectedIndex + 1;
            int SelectedIdx = lstSelect.SelectedIndex;
            if (lstTotal.SelectedItems.Count < 0) { lstTotal.SelectedIndex = 0; return; }
            foreach (object item in lstTotal.SelectedItems)
            {
                if (lstSelect.SelectedIndex >= 0) lstSelect.Items.Insert(++SelectedIdx, item);
                else lstSelect.Items.Add(item);
            }
            lstTotal.SelectedIndex = -1;
            lstSelect.SelectedIndex = -1;
            if (lstSelect.Items.Count >= SelectedIdx) lstSelect.SelectedIndex = SelectedIdx;
            if (lstAllIdx < lstTotal.Items.Count) lstTotal.SelectedIndex = lstAllIdx;
            lstTotal.Focus();
        }

        private void RemoveItem(ListBox lstTotal, ListBox lstSelect)
        {
            int lstselectedIdx = lstSelect.SelectedIndex;
            if (lstSelect.SelectedItems.Count == 0 && lstSelect.Items.Count > 0) { lstSelect.SelectedIndex = 0; return; }
            while (lstSelect.SelectedIndices.Count > 0)
            {
                lstSelect.Items.RemoveAt(lstSelect.SelectedIndex);
            }
            if (lstSelect.Items.Count > lstselectedIdx) lstSelect.SelectedIndex = lstselectedIdx;
            else if (lstSelect.Items.Count >= 1) lstSelect.SelectedIndex = lstSelect.Items.Count - 1;
            lstSelect.Focus();
        }

        private void MoveLstItemsUp(ListBox lstselected)
        {
            try
            {
                if (lstselected.SelectedItems.Count > 0)
                {
                    object selected = lstselected.SelectedItem;
                    int indx = lstselected.Items.IndexOf(selected);
                    int totl = lstselected.Items.Count;

                    if (indx == 0) return;                    
                    else
                    {
                        lstselected.Items.Remove(selected);
                        lstselected.Items.Insert(indx - 1, selected);
                        lstselected.SetSelected(indx - 1, true);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable To Move Item", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void MoveLstItemsDown(ListBox lstselected)
        {
            try
            {
                if (lstselected.SelectedItems.Count > 0)
                {
                    object selected = lstselected.SelectedItem;
                    int indx = lstselected.Items.IndexOf(selected);
                    int totl = lstselected.Items.Count;

                    if (indx == totl - 1) return;
                    
                    else
                    {
                        lstselected.Items.Remove(selected);
                        lstselected.Items.Insert(indx + 1, selected);
                        lstselected.SetSelected(indx + 1, true);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable To Move Item", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void btnDispPushMove_Click(object sender, EventArgs e)
        {

            if (lstDisplayPushAll.SelectedItems.Count + lstDisplayPushSelected.Items.Count > 64)
            {
                MessageBox.Show("Maximum Selection Limit is Only 64 Parameter!!" + "\n" + "Your Current Selection is: " + (lstDisplayPushAll.SelectedItems.Count + lstDisplayPushSelected.Items.Count).ToString() + " Parameters \n" , "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                
            }
            else
            {
                MoveItem(lstDisplayPushAll, lstDisplayPushSelected);
                lblDispPushTotal.Text = "Total Selected:" + "\n          " + lstDisplayPushSelected.Items.Count.ToString();
            }
        }

        private void btnDispPushMoveAll_Click(object sender, EventArgs e)
        {

            if (lstDisplayPushAll.Items.Count > 64)
            {
                MessageBox.Show("Maximum Selection Limit is Only 64 Parameter!!" + "\n" + "Your Current Selection is: " + (lstDisplayPushAll.SelectedItems.Count + lstDisplayPushSelected.Items.Count).ToString() + " Parameters \n", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MoveItem(lstDisplayPushAll, lstDisplayPushSelected);
                lblDispPushTotal.Text = "Total Selected:" + "\n          " + lstDisplayPushSelected.Items.Count.ToString();
            }

        }

        private void btnDispPushRemove_Click(object sender, EventArgs e)
        {
            RemoveItem(lstDisplayPushAll, lstDisplayPushSelected);
            lblDispPushTotal.Text = "Total Selected:" + "\n          " + lstDisplayPushSelected.Items.Count.ToString();
        }

        private void btnDispPushRemoveAll_Click(object sender, EventArgs e)
        {
            lstDisplayPushSelected.Items.Clear();
            lblDispPushTotal.Text = "Total Selected:" + "\n          " + lstDisplayPushSelected.Items.Count.ToString();
        }

        private void btnDispPushMoveUP_Click(object sender, EventArgs e)
        {
            MoveLstItemsUp(lstDisplayPushSelected);
        }

        private void btnDispPushMoveDown_Click(object sender, EventArgs e)
        {
            MoveLstItemsDown(lstDisplayPushSelected);
        }

        private List<byte> GetDisplayParaByte(ListBox lstSelectedParameters)
        {

            DisplayParameterList objdispara = new DisplayParameterList();
            Dictionary<string, int> displayPara = objdispara.GetDisplayParameterList_MicroStarDLMS128();
            List<byte> Parabyte = new List<byte>();
            int paraIDX = 0;
            while (paraIDX < lstSelectedParameters.Items.Count)
            {

                if (displayPara.ContainsKey(lstSelectedParameters.Items[paraIDX].ToString()))
                {
                    int keyval = displayPara[lstSelectedParameters.Items[paraIDX].ToString()];
                    string paraCode = string.Format("{0:x}", keyval);
                    while (paraCode.Length < 2) paraCode = "0" + paraCode;
                    Parabyte.Add(Convert.ToByte(paraCode, 16));
                }
                paraIDX++;

            }
            while (Parabyte.Count < 64) Parabyte.Add(0x00);
            return Parabyte;
        }

        private void DisplayPushnAutoScrollParameters(byte[] receivedData, ListBox lstboxobject, Dictionary<string, int> displayPara)
        {
            try
            {
                int startDataindx = 18;
                if (receivedData[startDataindx++] == 0x09) //srtact
                {
                    int stractcount = 0;
                    int lengthodstruct = receivedData[startDataindx++];//length of stract
                    while (stractcount < lengthodstruct)
                    {
                        if (receivedData[startDataindx] > 0)
                        {
                            string ParametersList = receivedData[startDataindx++].ToString("X");
                            int paraCode = Convert.ToInt32(ParametersList, 16);
                            if (displayPara.ContainsValue(paraCode))
                            {
                                string[] keysByValue = displayPara.Where(x => x.Value == paraCode).Select(pair => pair.Key).ToArray();
                                if (keysByValue.Length > 0) lstboxobject.Items.Add(keysByValue[0]);
                            }
                        }
                        stractcount++;
                    }
                }

            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }


        }

       
        #endregion

        private void ResetLEDConfig()
        {
            //lblLConfig1.Enabled = false;
            //lblLConfig2.Enabled = false;
            //lblLConfig3.Enabled = false;

            //lblCConfig1.Enabled = false;
            //lblCConfig2.Enabled = false;
            //lblCConfig3.Enabled = false;

            //lblRConfig1.Enabled = false;
            //lblRConfig2.Enabled = false;
            //lblRConfig3.Enabled = false;
            
        }
        
        #region DisplayConfigurationActions

        private bool ReadDisplatConfig()
        {
            try
            {                
              
                TextBox[] lstboxobject = new TextBox[] { };
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> displayPara = objdispara.GetDisplayParameterList_MicroStarDLMS128();
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationOBIS, lstboxobject, "0", 1M, DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationClassID, DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationValueAttribute)) { return false; }
                DisplayDisplayConfig(GlobalObjects.objSerialComm.ReceiveBuffer);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            
        }

        private bool 
            WriteDisplatConfig()
        {
            try
            {
                 
                if (!objLI.WriteDataToMeter(DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationValueAttribute, DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationOBIS, DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationClassID, DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationDataType, DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationDataLength_NONAMI, GetDisplayConfigByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        private void DisplayDisplayConfig(byte[] receivedData)
        {
            try
            {
                int startDataindx = 18;
                string[] configByte = new string[32];
                if (receivedData[startDataindx++] == 0x09) //srtact
                {
                    int stractcount = 0;
                    int lengthodstruct = receivedData[startDataindx++];//length of stract
                    while (stractcount < lengthodstruct)
                    {
                        configByte[stractcount] = receivedData[startDataindx++].ToString("X");
                        stractcount++;
                    }
                    //------------------------Display Byte 1------------------------------------------
                    string Byte1 = Convert.ToString(Convert.ToInt32(configByte[0], 16), 2);
                    Byte1 = Byte1.PadLeft(8, '0');
                    if (Byte1.Substring(0, 1) == "1") chkESDicon.Checked = true;
                    else chkESDicon.Checked = false;
                    if (Byte1.Substring(1, 1) == "1") chkDispCaseicon.Checked = true;
                    else chkDispCaseicon.Checked = false;
                    if (Byte1.Substring(2, 1) == "1") chkDispNDicon.Checked = true;
                    else chkDispNDicon.Checked = false;
                    if (Byte1.Substring(3, 1) == "1") chkDispSWicon.Checked = true;
                    else chkDispSWicon.Checked = false;
                    if (Byte1.Substring(4, 1) == "1") chkDispMagtIcon.Checked = true;
                    else chkDispMagtIcon.Checked = false;
                    if (Byte1.Substring(5, 1) == "1") chkDispReverceIcon.Checked = true;
                    else chkDispReverceIcon.Checked = false;
                    if (Byte1.Substring(6, 1) == "1") chkDispEarthicon.Checked = true;
                    else chkDispEarthicon.Checked = false;
                    if (Byte1.Substring(7, 1) == "1") chkDispClockError.Checked = true;
                    else chkDispClockError.Checked = false;
                    //------------------------Display Byte 2-----------------------------------------
                    string Byte2 = Convert.ToString(Convert.ToInt32(configByte[1], 16), 2);
                    Byte2 = Byte2.PadLeft(8, '0');
                                 //----Bit 0th is reserved--------
                    if (Byte2.Substring(2, 1) == "1") chkSHOWphIcon.Checked = true;
                    else chkSHOWphIcon.Checked = false;
                    if (Byte2.Substring(3, 1) == "0") chkReverseMode.Checked = true;
                    else chkReverseMode.Checked = false;
                    if (Byte2.Substring(4, 1) == "0") chkScrollLockMode.Checked = true;
                    else chkScrollLockMode.Checked = false;
                    if (Byte2.Substring(5, 1) == "0") chkHRMode.Checked = true;
                    else chkHRMode.Checked = false;
                    if (Byte2.Substring(6, 1) == "1") chkShowRelayMalfunctionIcon.Checked = true;
                    else chkShowRelayMalfunctionIcon.Checked = false;
                    if (Byte2.Substring(7, 1) == "1") chkShowCOMMSRemoveIcon.Checked = true;
                    else chkShowCOMMSRemoveIcon.Checked = false;               
                   
                   
                    //------------------------Display Byte 3------------------------------------------
                    string Byte3 = Convert.ToString(Convert.ToInt32(configByte[2], 16), 2);
                    Byte3 = Byte3.PadLeft(8, '0');
                    if (Byte3.Substring(5, 1) == "1") cmbPFDecPts.SelectedIndex = 1;
                    else cmbPFDecPts.SelectedIndex = 0;
                    if (Byte3.Substring(6, 1) == "1") cmbDemandDecPts.SelectedIndex = 1;
                    else cmbDemandDecPts.SelectedIndex = 0;
                    if (Byte3.Substring(7, 1) == "1") chkDispEnergyLeadZero.Checked = true;
                    else chkDispEnergyLeadZero.Checked = false;
                    if (Byte3.Substring(0, 1) == "1") radioButton4.Checked = true;
                    else radioButton5.Checked = true;
                    // Add logic for case tamper

                    string hexValforCasetimeout = Convert.ToString(Convert.ToInt32(Byte3.Substring(1, 4), 2), 16);
                    int decValueforCaseTimeout = Convert.ToInt32(hexValforCasetimeout, 16);
                    if (decValueforCaseTimeout > 0) { chkCaseTamperTimeout.Checked = true; cmbCaseTamperTimeout.Text = decValueforCaseTimeout.ToString(); }
                    else { chkCaseTamperTimeout.Checked = false; }


                    //------------------------Display Byte 4------------------------------------------
                    txtPushButtonTimeOut.Text = Convert.ToInt32(configByte[3], 16).ToString();

                    //------------------------Display Byte 5------------------------------------------
                    string Byte5 = Convert.ToString(Convert.ToInt32(configByte[4], 16), 2);
                    Byte5 = Byte5.PadLeft(8, '0');
                    cmbScrollNoofBillingMonth.Text = Convert.ToInt32(Byte5.Substring(0, 4), 2).ToString();
                    cmbPushNoofBillingMonth.Text = Convert.ToInt32(Byte5.Substring(4, 4), 2).ToString();

                    //------------------------Display Byte 6------------------------------------------
                    string Byte6 = Convert.ToString(Convert.ToInt32(configByte[5], 16), 2);
                    Byte6 = Byte6.PadLeft(8, '0');
                    if (Byte6.Substring(0, 1) == "0") chkPushBillingKWDispWithDateTime.Checked = true;
                    else chkPushBillingKWDispWithDateTime.Checked = false;
                    cmbPushDisplayDigit.Text = Convert.ToInt32(Byte6.Substring(1, 3), 2).ToString();
                    cmbPushDisplayDecimal.Text = Convert.ToInt32(Byte6.Substring(6, 2), 2).ToString();
                 

                    if (Byte6.Substring(5, 1) == "1") chknoofbillingmonth.Checked = true;
                    else
                        chknoofbillingmonth.Checked = false;

                    if (Byte6.Substring(4, 1) == "1") chktimedurationmultifact.Checked = true;
                    else
                        chktimedurationmultifact.Checked = false;


                    //------------------------Display Byte 7------------------------------------------
                    txtlScrollTimeKWh.Text = Convert.ToInt32(configByte[6], 16).ToString();
                    //------------------------Display Byte 8------------------------------------------
                    txtScrollTimeOthers.Text = Convert.ToInt32(configByte[7], 16).ToString();
                    //------------------------Display Byte 9------------------------------------------
                    string Byte9 = Convert.ToString(Convert.ToInt32(configByte[8], 16), 2);
                    Byte9 = Byte9.PadLeft(8, '0');
                    if (Byte9.Substring(0, 1) == "0") chkScrollKWDisplay.Checked = true;
                    else chkScrollKWDisplay.Checked = false;
                    cmbScrollDispDigits.Text = Convert.ToInt32(Byte9.Substring(1, 3), 2).ToString();
                    cmbScrollDispDecimal.Text = Convert.ToInt32(Byte9.Substring(4, 4), 2).ToString();
                    //------------------------Display Byte 10-----------------------------------------
                    int dispToggel = Convert.ToInt32(configByte[9], 16);
                    if (dispToggel == 1) chkToggleDisplayCasewithEnergy.Checked = true;
                    else chkToggleDisplayCasewithEnergy.Checked = false;
                    //------------------------Display Byte 11------------------------------------------
                    txtBattPowerUp.Text = Convert.ToInt32(configByte[10], 16).ToString();
                    //------------------------Display Byte 12------------------------------------------
                    string Byte11 = Convert.ToString(Convert.ToInt32(configByte[11], 16), 2);
                    Byte11 = Byte11.PadLeft(8, '0');
                    if (Byte11.Substring(7, 1) == "1") chkTODMDonDispConfig.Checked = true;
                    else chkTODMDonDispConfig.Checked = false;
                    //------------------------Display Byte 13------------------------------------------
                    string Byte12 = Convert.ToString(Convert.ToInt32(configByte[12], 16),2);
                    Byte12 = Byte12.PadLeft(8, '0');

                    string reverseTime = Byte12.Substring(0, 4);
                    int reverseTimeVal = (Convert.ToInt32(reverseTime, 2));
                    cmbReverseModeEnableTime.Text  = reverseTimeVal.ToString();

                    string HRTime = Byte12.Substring(4, 4);
                    int HRTimeVal = (Convert.ToInt32(HRTime, 2));
                    cmb_HREnabled.Text = HRTimeVal.ToString();
                    //------------------------Display Byte 13------------------------------------------
                    //cmb_HRTimeout.Text = Convert.ToInt32(configByte[13], 16).ToString();
                    cmb_HRTimeout.Text = (Convert.ToInt32(configByte[13], 16) & 0x0000001F).ToString();
                    cmbScrollLockTimeout.Text = ((Convert.ToInt32(configByte[13], 16) >> 5)+3).ToString();
                    //------------------------Display Byte 14------------------------------------------
                    string Byte14 = Convert.ToString(Convert.ToInt32(configByte[14], 16), 2);
                    //**********************1 Bit used from LDSM from next byte structure***************
                    string Byte15 = Convert.ToString(Convert.ToInt32(configByte[15], 16), 2);
                    Byte15 = Byte15.PadLeft(8, '0');   
                    //**********************************************************************************
                    Byte14 = Byte14.PadLeft(8, '0');
                    int testmodecount = (Convert.ToInt32(Byte15.Substring(2, 1) + Byte14.Substring(0, 4), 2));
                    int testmodeduration = (Convert.ToInt32(Byte14.Substring(4, 4), 2));
                    comboBox_SWTNoOfTests.SelectedIndex = testmodecount;
                    comboBox_SWTDialTestDuration.SelectedIndex = testmodeduration;
                    //------------------------Display Byte 15------------------------------------------
                    Byte15 = Convert.ToString(Convert.ToInt32(configByte[15], 16), 2);
                    Byte15 = Byte15.PadLeft(8, '0');                   

                    string ldsmLimitbits = Byte15.Substring(3, 3);
                    int ldsmLimitVal = (Convert.ToInt32(ldsmLimitbits, 2));
                    cmbLDSMLimit.Text = ldsmLimitVal.ToString();

                    if (Byte15.Substring(6, 1) == "1") cmbLDSMEnableDisable.SelectedIndex = 1;
                    else cmbLDSMEnableDisable.SelectedIndex = 0;
                    //-----------8th Reserved---------
                }

            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }


        }

        private bool IsValidDisplayParaMeters()
        {
            if (txtBattPowerUp.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Eneter Meter Power Up on Battery Time!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtBattPowerUp.Focus();
                return false;
            }
            if (Convert.ToInt16(txtBattPowerUp.Text.Trim()) <= 0 || Convert.ToInt16(txtBattPowerUp.Text.Trim()) > 120)
            {
                MessageBox.Show("Please Eneter Meter Power Up on Battery Time Value between 1-120 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtBattPowerUp.Focus();
                return false;
            }
            if (txtPushButtonTimeOut.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Eneter Push Button Time Out!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtPushButtonTimeOut.Focus();
                return false;
            }
            if (Convert.ToInt16(txtPushButtonTimeOut.Text.Trim()) <= 1 || Convert.ToInt16(txtPushButtonTimeOut.Text.Trim()) > 240)
            {
                MessageBox.Show("Please Eneter Push Button Time Out Value between 2-240 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtPushButtonTimeOut.Focus();
                return false;
            }
            if (cmbPushNoofBillingMonth.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select No of Bill in Push Button !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                cmbPushNoofBillingMonth.Focus();
                return false;
            }
            if (cmbPushDisplayDigit.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select No Display Digit in Push Button !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                cmbPushDisplayDigit.Focus();
                return false;
            }
            if (cmbPushDisplayDecimal.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select No Display Decimal Places in Push Button !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                cmbPushDisplayDecimal.Focus();
                return false;
            }
            if (cmbScrollNoofBillingMonth.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select No of Bill in Auto Scroll !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                cmbScrollNoofBillingMonth.Focus();
                return false;
            }
            if (txtlScrollTimeKWh.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Eneter Auto Scroll Time Time Duration for kWh!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtlScrollTimeKWh.Focus();
                return false;
            }
            if (Convert.ToInt16(txtlScrollTimeKWh.Text.Trim()) <= 0 || Convert.ToInt16(txtlScrollTimeKWh.Text.Trim()) > 30)
            {
                MessageBox.Show("Please Eneter Auto Scroll Time Time Duration for kWh Value between 1-30 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtlScrollTimeKWh.Focus();
                return false;
            }
            if (txtScrollTimeOthers.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter Auto Scroll Time Duration for Others!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtScrollTimeOthers.Focus();
                return false;
            }
            if (Convert.ToInt16(txtScrollTimeOthers.Text.Trim()) <= 0 || Convert.ToInt16(txtScrollTimeOthers.Text.Trim()) > 30)
            {
                MessageBox.Show("Please Enter Auto Scroll Time Duration for Others Value between 1-30 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtScrollTimeOthers.Focus();
                return false;
            }
            if (cmbScrollDispDigits.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select No Display Digit in Auto Scroll !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                cmbScrollDispDigits.Focus();
                return false;
            }
            if (cmbScrollDispDecimal.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select No Display Decimal Places in Auto Scroll !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                cmbScrollDispDecimal.Focus();
                return false;
            }
            if (cmb_HREnabled.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select HR Mode Enabled Time !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                cmb_HREnabled.Focus();
                return false;
            }
            if (cmb_HRTimeout.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select HR Mode Enabled Time Out !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                cmb_HRTimeout.Focus();
                return false;
            }
            if (cmbScrollLockTimeout.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select Scroll Lock Time Out !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                cmbScrollLockTimeout.Focus();
                return false;
            }
            if (cmbPFDecPts.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select PF Decimal Point on Display !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                cmbPFDecPts.Focus();
                return false;
            }

            if (cmbDemandDecPts.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select Demand Decimal Point on Display !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                cmbDemandDecPts.Focus();
                return false;
            }
            if (cmbLDSMLimit.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select Valid LDSM Limit !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                cmbLDSMLimit.Focus();
                return false;
            }
            if (cmbReverseModeEnableTime.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select Reverse Mode Enabled Time Out  !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                cmbReverseModeEnableTime.Focus();
                return false;
            }
            
            return true;

        }

        private bool IsValidConfigurations()
        {         
          
            if (!IsAnyOptionSelected())
            {
                MessageBox.Show("Select Atleast One Option from Configuration options To Read!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();
                return false;
            }
            if (chkDispAutoScroll.Checked || chkDispPushButton.Checked) { if (!DisplayParaValidation()) return false; }
            if (chkdispConfig.Checked) { if (!IsValidDisplayParaMeters()) return false; }
            if (chkDispTamperConfig.Checked) 
            { 
                if (!IsValidTamperConfig()) return false;
                if (!IsValidTamperPersistanceTime())
                {
                    objLI.DisplayStatusMsg("Please Enter Valid Tamper Persistance Timing !", true);
                    MessageBox.Show("Please Enter Valid Tamper Persistance Timing !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;

                }
                if (!IsValidTamperThreshold())
                {
                    MessageBox.Show("Please Enter Valid Tamper Threshold Value !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                } 
            
            }
           
            if (chkIP.Checked && cmbBoxIntegrationPeriod.SelectedIndex < 0)             
            { 
                objLI.DisplayStatusMsg("Please Select Valid Integration Period !", true);
                MessageBox.Show("Please Select Valid Integration Period !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();                
                return false;
            }
            if (chkSIP.Checked && cmbsip.SelectedIndex < 0)
            {
                objLI.DisplayStatusMsg("Please Select Valid Survey Integration Period !", true);
                MessageBox.Show("Please Select Valid Survey Integration Period !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();
                return false;
            } 

            if (ChkBillingDateTimenCycle.Checked) 
            {
                
                if (!IsValidatedBillDateandCycle(true)) return false; 
            }
 
            if (chkResolution.Checked && !IsValidResolution())
            {
                objLI.DisplayStatusMsg("Please Select Valid Resolution Value !", true);
                MessageBox.Show("Please Select Valid Resolution Value !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();
                return false;
            }  
           
            return true;
        }        
      
        private List<byte> GetDisplayConfigByte()
        {


            List<byte> DisplayConfigbyte = new List<byte>();

            bool[] bitArray = new bool[8];
            byte[] btemp = new byte[2];
            //--------------------------Byte 1---------------------------------
            string Byte1;
            if (chkESDicon.Checked) Byte1 = "1";//For ESD Tamper
            else Byte1 = "0";
            if (chkDispCaseicon.Checked) Byte1 += "1";
            else Byte1 += "0";
            if (chkDispNDicon.Checked) Byte1 += "1";
            else Byte1 += "0";
            if (chkDispSWicon.Checked) Byte1 += "1";
            else Byte1 += "0";
            if (chkDispMagtIcon.Checked) Byte1 += "1";
            else Byte1 += "0";
            if (chkDispReverceIcon.Checked) Byte1 += "1";
            else Byte1 += "0";
            if (chkDispEarthicon.Checked) Byte1 += "1";
            else Byte1 += "0";
            if (chkDispClockError.Checked) Byte1 += "1";
            else Byte1 += "0";
            Byte1 = (Convert.ToInt32(Byte1, 2)).ToString("X");
            DisplayConfigbyte.Add(Convert.ToByte(Byte1, 16));
            

            //--------------------------Byte 2---------------------------------

            string Byte2 = "0";//7th Bit NA
            //if (rdLEDConfig1.Checked) 
            Byte2 += "0"; // Reserved Bits
            //else if (rdLEDConfig2.Checked) Byte2 += "01"; 
            //else if (rdLEDConfig3.Checked) Byte2 += "10"; 
            if (chkSHOWphIcon.Checked) Byte2 += "1";
            else Byte2 += "0";
            if (chkReverseMode.Checked) Byte2 += "0";
            else   Byte2 += "1";
            if (chkScrollLockMode.Checked) Byte2 += "0";
            else Byte2 += "1";
            if (chkHRMode.Checked) Byte2 += "0";
            else Byte2 += "1";
            if (chkShowRelayMalfunctionIcon.Checked) Byte2 += "1";
            else Byte2 += "0";
            if (chkShowCOMMSRemoveIcon.Checked) Byte2 += "1";
            else Byte2 += "0";
            Byte2 = (Convert.ToInt32(Byte2, 2)).ToString("X");  
            DisplayConfigbyte.Add(Convert.ToByte(Byte2, 16));

            //-----------------------Display PF, Demand and Energy Lead '0' ---------------------------


          

            string Byte3 = "";//7-3 Bit's NA
           
            if (cmbPFDecPts.SelectedIndex == 1) Byte3 += "1";
            else Byte3 += "0";
            if (cmbDemandDecPts.SelectedIndex == 1) Byte3 += "1";
            else Byte3 += "0";
            if (chkDispEnergyLeadZero.Checked) Byte3 += "1";
            else Byte3 += "0";
           

            // Add Case tamper time out logic here 

            if (!chkCaseTamperTimeout.Checked) Byte3 = "0000" + Byte3;
            else
            {
                string caseTimeout =  Convert.ToString(Convert.ToInt32(cmbCaseTamperTimeout.Text, 10), 2).PadLeft(4, '0'); //---Reserve 
                Byte3 = caseTimeout + Byte3;
            }
            if (radioButton4.Checked) Byte3 = "1"+Byte3;
            else if (radioButton5.Checked) Byte3 = "0"+Byte3; // for battery mode enable/disable

            Byte3 = (Convert.ToInt32(Byte3, 2)).ToString("X");
            DisplayConfigbyte.Add(Convert.ToByte(Byte3, 16));
            //-----------------------Push Time Out Duration ---------------------------

            string Byte4 = txtPushButtonTimeOut.Text.Trim();
            if (Byte4.Length <= 0) Byte4 = "0";
            Byte4 = (Convert.ToInt32(Byte4).ToString("X"));
            DisplayConfigbyte.Add(Convert.ToByte(Byte4, 16));

            //-----------------------Bill Period ---------------------------


            string Byte51 = cmbScrollNoofBillingMonth.Text.Trim();//Bit 4,5,6,7
            Byte51 = Convert.ToString(Convert.ToInt32(Byte51), 2);
            while (Byte51.Length < 4) Byte51 = "0" + Byte51;
            string Byte52 = cmbPushNoofBillingMonth.Text.Trim(); //Bit 0,1,2,3
            Byte52 = Convert.ToString(Convert.ToInt32(Byte52), 2);
            while (Byte52.Length < 4) Byte52 = "0" + Byte52;
            string Byte5 = (Convert.ToInt32((Byte51 + Byte52), 2)).ToString("X");
            DisplayConfigbyte.Add(Convert.ToByte(Byte5, 16));
            //-----------------------Bill Display ---------------------------

            Array.Clear(bitArray, 0, 8);
            bitArray[7] = !chkPushBillingKWDispWithDateTime.Checked;
            bitArray[6] = false;
            bitArray[5] = false;
            bitArray[4] = false;
            bitArray[3] = false;
            bitArray[2] = false;
            bitArray[1] = false;
            bitArray[0] = false;

            byte bval = byte.Parse(cmbPushDisplayDigit.Text.Trim());
            BitArray bitarray = new BitArray(new byte[]{bval});
            bitArray[6] = bitarray[2];
            bitArray[5] = bitarray[1];
            bitArray[4] = bitarray[0];
           
            bitArray[3] = chktimedurationmultifact.Checked;
            bitArray[2] = chknoofbillingmonth.Checked;
            bval = byte.Parse(cmbPushDisplayDecimal.Text.Trim());
            bitarray = new BitArray(new byte[] { bval });
            bitArray[1] = bitarray[1];
            bitArray[0] = bitarray[0];
            bitarray = new BitArray(bitArray);
            byte[] bytes = new byte[1];
            bitarray.CopyTo(bytes, 0);

            DisplayConfigbyte.Add(bytes[0]);


            //-----------------------Auto Scroll Display ---------------------------
            string Byte7 = txtlScrollTimeKWh.Text.Trim();
            if (Byte7.Length <= 0) Byte7 = "0";
            Byte7 = (Convert.ToInt32(Byte7).ToString("X"));
            DisplayConfigbyte.Add(Convert.ToByte(Byte7, 16));
            string Byte8 = txtScrollTimeOthers.Text.Trim();
            if (Byte8.Length <= 0) Byte8 = "0";
            Byte8 = (Convert.ToInt32(Byte8).ToString("X"));
            DisplayConfigbyte.Add(Convert.ToByte(Byte8, 16));
            //-----------------------AutoScroll Display ---------------------------
            string Byte91 = "";
            if (chkScrollKWDisplay.Checked) Byte91 = "0"; //bit 7
            else Byte91 = "1";
            string Byte92 = cmbScrollDispDigits.Text.Trim();//bits 4,5,6
            Byte92 = Convert.ToString(Convert.ToInt32(Byte92), 2);
            while (Byte92.Length < 3) Byte92 = "0" + Byte92;
            string Byte93 = cmbScrollDispDecimal.Text.Trim(); //bits 0 and 1, 2,3
            Byte93 = Convert.ToString(Convert.ToInt32(Byte93), 2);
            while (Byte93.Length < 4) Byte93 = "0" + Byte93;
            string Byte9 = (Convert.ToInt32((Byte91 + Byte92 + Byte93), 2)).ToString("X");
            DisplayConfigbyte.Add(Convert.ToByte(Byte9, 16));
            //-----------------------Toggle Case Icon ---------------------------
            string Byte10 = "";
            if (chkToggleDisplayCasewithEnergy.Checked) Byte10 = "1";
            else Byte10 = "0";
            Byte10 = (Convert.ToInt32(Byte10).ToString("X"));
            DisplayConfigbyte.Add(Convert.ToByte(Byte10, 16));
            //-----------------------Battery Power Up time ---------------------------
            string Byte11 = txtBattPowerUp.Text.Trim();
            if (Byte11.Length <= 0) Byte11 = "0";
            Byte11 = (Convert.ToInt32(Byte11).ToString("X"));
            DisplayConfigbyte.Add(Convert.ToByte(Byte11, 16));
            //-----------------------TOD MD Display ---------------------------
            string Byte12 = "0000000";  //bits 0-7 N/A
            if (chkTODMDonDispConfig.Checked) Byte12 += "1";
            else Byte12 += "0";
            Byte12 = (Convert.ToInt32((Byte12), 2)).ToString("X");
            DisplayConfigbyte.Add(Convert.ToByte(Byte12, 16));
            //-----------------------HighResolution ---------------------------
            string Byte13 = "";
            string Byte131 = cmb_HREnabled.Text.Trim();
            Byte131 = Convert.ToString(Convert.ToInt32(Byte131), 2);
            Byte131 = Byte131.PadLeft(4, '0');

            string Byte132 = cmbReverseModeEnableTime.Text.Trim();
            Byte132 = Convert.ToString(Convert.ToInt32(Byte132), 2);
            Byte132 = Byte132.PadLeft(4, '0');

            Byte13 = Byte132 + Byte131;

            Byte13 = (Convert.ToInt32((Byte13), 2)).ToString("X");
            DisplayConfigbyte.Add(Convert.ToByte(Byte13, 16));

            //ALI
            int iScrollLock = (Convert.ToInt32( cmbScrollLockTimeout.Text.Trim())-3);
            int iHR = Convert.ToInt32( cmb_HRTimeout.Text.Trim());
            int iCombineOfScrollAndHR = (iScrollLock << 5) | (iHR & 0x0000001F);

            string Byte14 = iCombineOfScrollAndHR.ToString();
            //string Byte14 = cmb_HRTimeout.Text.Trim();
            Byte14 = (Convert.ToInt32(Byte14).ToString("X"));
            DisplayConfigbyte.Add(Convert.ToByte(Byte14, 16));

            //-----------------------LDSM-SWT 15 --------------------------- 
           
            //string Byte15 = (Convert.ToInt32("0", 2).ToString("X"));//Reserved
            //DisplayConfigbyte.Add(Convert.ToByte(Byte15, 16));
            string Byte151 = Convert.ToString(comboBox_SWTNoOfTests.SelectedIndex, 2);
            //Byte151 = Byte151.PadLeft(4, '0');
            Byte151 = Byte151.PadLeft(5, '0'); //---Changed for Pulse Mode
            string Byte152 = Convert.ToString(comboBox_SWTDialTestDuration.SelectedIndex, 2);
            Byte152 = Byte152.PadLeft(4, '0');
            string Byte15 = Byte151.Substring(1) + Byte152;
            Byte15 = (Convert.ToInt32((Byte15), 2)).ToString("X");
            DisplayConfigbyte.Add(Convert.ToByte(Byte15, 16));        
            //-----------------------LDSM 16 ---------------------------
            string Byte16 = ""; 
            string Byte161 = "00"; // 2 bit reserved 
            Byte161 += Byte151.Substring(0, 1); //---1 Bit used for SWTNoOfTests
            string Byte162 = cmbLDSMLimit.Text.Trim();

            Byte162 = Convert.ToString(Convert.ToInt32(Byte162), 2);
            Byte162 = Byte162.PadLeft(3, '0');

            if (cmbLDSMEnableDisable.SelectedIndex == 1) Byte162 = Byte162 +'1';
            else Byte162 = Byte162 + '0';
            Byte162 = Byte162 + '0'; // Reserved
            Byte16 = Byte161 + Byte162;
            Byte16 = (Convert.ToInt32((Byte16), 2)).ToString("X");
            DisplayConfigbyte.Add(Convert.ToByte(Byte16, 16));           
            return DisplayConfigbyte;
        }

        private void txtBattPowerUp_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtPushButtonTimeOut_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtlScrollTimeKWh_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtScrollTimeOthers_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        } 

        private void ResetDisplayConfiguration()
        {
            chkDispCaseicon.Checked = false;
            chkDispNDicon.Checked = false;
            chkDispSWicon.Checked = false;
            chkDispMagtIcon.Checked = false;
            chkDispReverceIcon.Checked = false;
            chkDispEarthicon.Checked = false;
            chkDispClockError.Checked = false;
            cmbPFDecPts.SelectedIndex = 0;
            cmbDemandDecPts.SelectedIndex = 0;
            chkDispEnergyLeadZero.Checked = false;
            txtPushButtonTimeOut.Text = "";
            cmbScrollNoofBillingMonth.SelectedIndex = 0;
            cmbPushNoofBillingMonth.SelectedIndex = 0;
            chkPushBillingKWDispWithDateTime.Checked = false;
            cmbPushDisplayDigit.SelectedIndex = 0;
            cmbPushDisplayDecimal.SelectedIndex = 0;
            txtlScrollTimeKWh.Text = "";
            txtScrollTimeOthers.Text = "";
            chkScrollKWDisplay.Checked = false;
            cmbScrollDispDigits.SelectedIndex = 0;
            cmbScrollDispDecimal.SelectedIndex = 0;
            chkToggleDisplayCasewithEnergy.Checked = false;
            txtBattPowerUp.Text = "";
            chkTODMDonDispConfig.Checked = false;
            cmb_HREnabled.SelectedIndex = 0;
            cmb_HRTimeout.SelectedIndex = 0;
            cmbScrollLockTimeout.SelectedIndex = 0;
        }

        #endregion

        #region TamperConfiguration

        private bool IsValidTamperConfig()
        {
            if (cmbPFSelection.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select Defraud PF Value!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                cmbPFSelection.Focus();
                return false;
            }

            if (cmbRefVoltage.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select Defraud Voltage Value!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                cmbRefVoltage.Focus();
                return false;
            }
            return true;
        }

        private bool  WriteTamperConfig()
        {
           

            try
            {
                objLI.DisplayStatusMsg("Writting Others Tamper Configuration...", false);
                if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationValueAttribute, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationOBIS, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationClassID, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationDataType, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationDataLength_NONAMI, GetTamperConfigByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                objLI.DisplayStatusMsg("Writting Tamper Persistance Timing...", false);
                if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceValueAttribute, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceOBIS, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceClassID, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceDataType, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceDataLength_E150DLMS, GetTamperPersistanceTimeByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                //if (chkOVOccurance.Checked)
                //{
                objLI.DisplayStatusMsg("Writting Tamper Threshold - Over Voltage Occurence...", false);
                if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageValueAttribute, DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageOBIS, DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageClassID, DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageDataType, DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageDataLength, GetTamperThresholdOverVoltageBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                //}
                //if (chkLVOccurence.Checked)
                //{
                objLI.DisplayStatusMsg("Writting Tamper Threshold - Low Voltage Occurence...", false);
                if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageValueAttribute, DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageOBIS, DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageClassID, DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageDataType, DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageDataLength, GetTamperThresholdLowVoltageBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                //}
                if (chkEventLog8.Checked)  
                {
                objLI.DisplayStatusMsg("Writting Tamper Threshold - Over Load Configutation...", false);
                if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadValueAttribute, DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadOBIS, DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadClassID, DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadDataType, DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadDataLength, GetTamperThresholdOverLoadBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                }
                if (chkEventLog10.Checked) 
                {
                objLI.DisplayStatusMsg("Writting Tamper Threshold - Over Current Occurence...", false);
                if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentValueAttribute, DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentOBIS, DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentClassID, DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentDataType, DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentDataLength, GetTamperThresholdOverCurrentBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                }
                objLI.DisplayStatusMsg("Writting Events Log/ Alarm...", false);
                List<byte> tampConfigByte = GetTamperSRPFByte();
                if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationValueAttribute, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationOBIS_Alarm, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationClassID, DLMSDataStracture.OctetString_Type, (byte)tampConfigByte.Count, tampConfigByte, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                
                 return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
           
        }

        private bool  ReadTamperConfig()
        {
            try
            {               
              
                TextBox[] lstboxobject = new TextBox[] { };
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> displayPara = objdispara.GetDisplayParameterList_MicroStarDLMS128();
                objLI.DisplayStatusMsg("Reading Others Tamper Configuration...", false);
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationOBIS, lstboxobject, "0", 1M, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationClassID, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationValueAttribute)) { return false; }
                DisplayTamperConfig(GlobalObjects.objSerialComm.ReceiveBuffer, lstDisplayPushSelected);
                objLI.DisplayStatusMsg("Reading Tamper Persistance Timing...", false);
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceOBIS, txtobjtampPersistance, "0", 1M, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceClassID, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceValueAttribute)) { return false; }
                DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, txtobjtampPersistance, "0", 1M);
                //txtPersistancePoweroffR.Text = "NA"; //ALI
                TextBox[] texboxobject = new TextBox[] { };
                
                objLI.DisplayStatusMsg("Reading Tamper Threshold - Over Voltage Occurence...", false);
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageClassID, DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageValueAttribute)) return false;
                DisplayTamperThresholdOverVoltage(GlobalObjects.objSerialComm.ReceiveBuffer);
                
                objLI.DisplayStatusMsg("Reading Tamper Threshold - Low Voltage Occurence...", false);
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageClassID, DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageValueAttribute)) return false;
                DisplayTamperThresholdLowVoltage(GlobalObjects.objSerialComm.ReceiveBuffer);

                
                objLI.DisplayStatusMsg("Reading Tamper Threshold - Over Load Configutation...", false);
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadClassID, DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadValueAttribute)) return false;
                DisplayTamperThresholdOverLoad(GlobalObjects.objSerialComm.ReceiveBuffer);
                
                objLI.DisplayStatusMsg("Reading Tamper Threshold - Over Current Occurence...", false);
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentClassID, DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentValueAttribute)) return false;
                DisplayTamperThresholdOverCurrent(GlobalObjects.objSerialComm.ReceiveBuffer);
                /* commented by ravi
                txtOVOPersistence.Text = "60";
                txtOVOParam1.Text = "230";
                txtLVOPersistence.Text = "60";
                txtLVOParam1.Text = "120";
                txtOverLoadBytesPersistance.Text = "60";
                txtpower.Text = "5";
                txtOCOPersistence.Text = "60";
                txtOCOParam1.Text = "60";*/
                
                objLI.DisplayStatusMsg("Reading Events Log/ Alarm...", false);
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationOBIS_Alarm, texboxobject, "0", 1M, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationClassID, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationValueAttribute)) { return false; }
                DisplayEventLogAlarm(GlobalObjects.objSerialComm.ReceiveBuffer);
                return true;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            
        }

        private List<byte> GetTamperConfigByte()
        {

           
            List<byte> TamperConfigbyte = new List<byte>();

            string Byte1 = "0";//7th Bit NA
            // Add bit for Single wire 
            if (chkChargeMagneticTamp.Checked) Byte1 += "1";
            else Byte1 += "0";
            //if (chkChargeReverseTamp.Checked) Byte1 += "1";
              Byte1 += "0";
            //if (chkChargeEarthTamp.Checked) Byte1 += "1";
             Byte1 += "0";
            Byte1 += "0";//N/A--Unused Bit 3rd
            //if (chkChargeMagneticTampLatch.Checked) Byte1 += "1";
             Byte1 += "0";
            //if (chkChargeReverseTampLatch.Checked) Byte1 += "1";
            Byte1 += "0";
            //if (chkChargeEarthTampLatch.Checked) Byte1 += "1";
              Byte1 += "0";

            Byte1 = (Convert.ToInt32(Byte1, 2)).ToString("X");
            TamperConfigbyte.Add(Convert.ToByte(Byte1, 16));
            //--------------------------Byte 2---------------------------------
            string Byte2 = "";
            
            if (chkACPItampDetection.Checked) Byte2 += "1";
            else Byte2 += "0";
            if (chkDCPItampDetection.Checked) Byte2 += "1";
            else Byte2 += "0";
            if (chkLowMainstampDetection.Checked) Byte2 += "1";
            else 
            Byte2 += "0";
            if (chkTimerSwitchtampDetection.Checked) Byte2 += "1";
            else Byte2 += "0";
            if (chkVarResistancetampDetection.Checked) Byte2 += "1";
            else Byte2 += "0";
            if (rdbq1.Checked) Byte2 += "1";
            else if(rdbstdmethod.Checked)Byte2 += "0";
            
            Byte2 = Byte2 + "0";//Bit 1 and 2 is Unused

            if (chkswtamperrefvolt.Checked) Byte2 += "1";
            else Byte2 += "0";

            Byte2 = (Convert.ToInt32(Byte2, 2)).ToString("X");
            TamperConfigbyte.Add(Convert.ToByte(Byte2, 16));
            //-----------------------Byte 3 ---------------------------
            string Byte3 = "000000";         
            if (cmbRefVoltage.SelectedIndex == 1) Byte3 += "1";
            else Byte3 += "0";
            if (cmbPFSelection.SelectedIndex == 1) Byte3 += "1";
            else Byte3 += "0";           
            Byte3 = (Convert.ToInt32(Byte3, 2)).ToString("X");
            TamperConfigbyte.Add(Convert.ToByte(Byte3, 16));


            return TamperConfigbyte;
        }

        private void DisplayTamperConfig(byte[] receivedData, ListBox lstboxobject)
        {

            try
            {
                int startDataindx = 18;
                string[] configByte = new string[32];
                if (receivedData[startDataindx++] == 0x09) //srtact
                {
                    int stractcount = 0;
                    int lengthodstruct = receivedData[startDataindx++];//length of stract
                    while (stractcount < lengthodstruct)
                    {
                        configByte[stractcount] = receivedData[startDataindx++].ToString("X");
                        stractcount++;
                    }
                    //------------------------Display Byte 1------------------------------------------
                    string Byte1 = Convert.ToString(Convert.ToInt32(configByte[0], 16), 2);
                    while (Byte1.Length < 8) Byte1 = "0" + Byte1;

                    if (Byte1.Substring(1, 1) == "1") chkChargeMagneticTamp.Checked = true;
                    else chkChargeMagneticTamp.Checked = false;
                    

                    //------------------------Display Byte 2-----------------------------------------

                    string Byte2 = Convert.ToString(Convert.ToInt32(configByte[1], 16), 2);
                    while (Byte2.Length < 8) Byte2 = "0" + Byte2;
                    if (Byte2.Substring(0, 1) == "1") chkACPItampDetection.Checked = true;
                    else chkACPItampDetection.Checked = false;
                    if (Byte2.Substring(1, 1) == "1") chkDCPItampDetection.Checked = true;
                    else chkDCPItampDetection.Checked = false;
                    if (Byte2.Substring(2, 1) == "1") chkLowMainstampDetection.Checked = true;
                    else chkLowMainstampDetection.Checked = false;

                    if (Byte2.Substring(3, 1) == "1") chkTimerSwitchtampDetection.Checked = true;
                    else chkTimerSwitchtampDetection.Checked = false;

                    if (Byte2.Substring(4, 1) == "1") chkVarResistancetampDetection.Checked = true;
                    else chkVarResistancetampDetection.Checked = false;
                    
                    if (Byte2.Substring(5, 1) == "1") rdbq1.Checked = true;
                    else if (Byte2.Substring(5, 1) == "0") rdbstdmethod.Checked = true;

                    if (Byte2.Substring(7, 1) == "1") chkswtamperrefvolt.Checked = true;
                    else chkswtamperrefvolt.Checked = false;
                    //------------------------Display Byte 3------------------------------------------
                    string Byte3 = Convert.ToString(Convert.ToInt32(configByte[2], 16), 2);
                    while (Byte3.Length < 8) Byte3 = "0" + Byte3;
                    if (Byte3.Substring(7, 1) == "1") cmbPFSelection.SelectedIndex = 1;
                    else cmbPFSelection.SelectedIndex = 0;
                    if (Byte3.Substring(6, 1) == "1") cmbRefVoltage.SelectedIndex = 1;
                    else cmbRefVoltage.SelectedIndex = 0;
                     
                }

            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }


        }

        private List<byte> GetTamperSRPFByte()
        {
            UInt16 uintret = 0x00;
            BitArray myarra = new BitArray(64);

            myarra[(int)TAMPERCONFIGBIT.Earth_Tamper_Eanble] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Reverse_Tamper_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Magnet_Tamper_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Single_wire_Tamper_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Neutral_Disturb_Tamper_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Over_Voltage_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Low_Voltage_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Over_Current_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Power_fail_Log_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Over_Load_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Cover_Open_Log_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Coms_Card_Removal] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Relay_Disconnect_log_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;           
            myarra[(int)TAMPERCONFIGBIT.Relay_Malfunction_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.ESD_Event_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Reserved_1] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_2] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_3] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_4] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_5] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_6] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_7] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_8] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_9] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_10] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_11] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_12] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_13] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_14] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_15] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_16] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_17] = (bool)false;
          

            uintret = 0;
            int priority = 32;
            myarra[priority + (int)TAMPERCONFIGBIT.Earth_Tamper_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Reverse_Tamper_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Magnet_Tamper_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Single_wire_Tamper_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Neutral_Disturb_Tamper_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Over_Voltage_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Low_Voltage_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Over_Current_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Power_fail_Log_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Over_Load_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Cover_Open_Log_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Coms_Card_Removal] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Relay_Disconnect_log_Eanble] = (bool)lstAlarm[uintret++].Checked;             
            myarra[priority + (int)TAMPERCONFIGBIT.Relay_Malfunction_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.ESD_Event_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_1] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_2] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_3] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_4] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_5] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_6] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_7] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_8] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_9] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_10] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_11] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_12] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_13] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_14] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_15] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_16] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_17] = (bool)false;
            

            byte[] ret = new byte[myarra.Length / 8];
            myarra.CopyTo(ret, 0);
            return (ret.ToList());
        }

        private void DisplayEventLogAlarm(byte[] ReceiveBuffer)
        {

            int myindex = 0;
            byte tamperbyte1 = ReceiveBuffer[20];
            byte tamperbyte2 = ReceiveBuffer[21];
            byte tamperbyte3 = ReceiveBuffer[22];
            byte tamperbyte4 = ReceiveBuffer[23];
            byte tamperbyte5 = ReceiveBuffer[24];
            byte tamperbyte6 = ReceiveBuffer[25];
            byte tamperbyte7 = ReceiveBuffer[26];
            byte tamperbyte8 = ReceiveBuffer[27];

            BitArray myarra = new BitArray(BitConverter.GetBytes(tamperbyte1).ToArray());

            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Earth_Tamper_Eanble];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Reverse_Tamper_Eanble];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Magnet_Tamper_Eanble];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Single_wire_Tamper_Eanble];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Neutral_Disturb_Tamper_Eanble];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Over_Voltage_Eanble];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Low_Voltage_Eanble];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Over_Current_Eanble];

            myarra = new BitArray(BitConverter.GetBytes(tamperbyte2).ToArray());
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Power_fail_Log_Eanble - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Over_Load_Eanble - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Cover_Open_Log_Eanble - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Coms_Card_Removal - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Relay_Disconnect_log_Eanble - 8];            
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Relay_Malfunction_Eanble - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.ESD_Event_Eanble - 8];

            //-------------------------Reserved----------------------------

            myarra = new BitArray(BitConverter.GetBytes(tamperbyte3).ToArray());
            myindex = 0;
            myarra = new BitArray(BitConverter.GetBytes(tamperbyte4).ToArray());
            myindex = 0;

            //-------------------------Prority------------------------------
            myarra = new BitArray(BitConverter.GetBytes(tamperbyte5).ToArray());
            myindex = 0;

            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Earth_Tamper_Eanble];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Reverse_Tamper_Eanble];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Magnet_Tamper_Eanble];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Single_wire_Tamper_Eanble];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Neutral_Disturb_Tamper_Eanble];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Over_Voltage_Eanble];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Low_Voltage_Eanble];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Over_Current_Eanble];

            myarra = new BitArray(BitConverter.GetBytes(tamperbyte6).ToArray());
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Power_fail_Log_Eanble - 8];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Over_Load_Eanble - 8];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Cover_Open_Log_Eanble - 8];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Coms_Card_Removal - 8];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Relay_Disconnect_log_Eanble - 8];            
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Relay_Malfunction_Eanble - 8];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.ESD_Event_Eanble - 8];

            //ALI
            int paraCnt = 0;
            while (paraCnt < strtamperdetails.Length)
            {
                paraCnt++;
                if (  paraCnt - 1 == 7 || paraCnt - 1 == 9 || paraCnt - 1 == 11 || paraCnt - 1 == 12 || paraCnt - 1 == 13 || paraCnt - 1 == 14)
                {
                    if (lstEventLog[paraCnt - 1].Checked)
                    {
                        MessageBox.Show("Unexpected event log bit is received.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    }                    
                }
            }  
        }

        #endregion

        #region TamperPersistanceTime

        private bool ReadTamperPersistanceTime()
        {

            try
            {

                //TextBox[] txtobjtampPersistance = new TextBox[] { txtPersistanceEarth, txtPersistanceRev, txtPersistanceOverCurrent, txtPersistanceVoltageDist, txtPersistanceOverVoltage, txtPersistanceLowVoltage, txtPersistanceMagnet, txtPersistanceSingleWire, txtPersistancePoweroff };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceOBIS, txtobjtampPersistance, "0", 1M, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceClassID, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceValueAttribute)) { return false; }
                DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, txtobjtampPersistance, "0", 1M);
                return true;                 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
           
        }
 
        
        private bool  WriteTamperPersistanceTime()
        {
            try
            {
                //byte[] TamperPersistanceOBIS = new byte[] { 0x00, 0x00, 0x60, 0x01, 0x83, 0xFF };
                if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceValueAttribute, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceOBIS, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceClassID, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceDataType, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceDataLength_E150DLMS, GetTamperPersistanceTimeByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                else return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
          
        }

        private List<byte> GetTamperPersistanceTimeByte()
        {
            List<byte> pricebyte = new List<byte>();
            string PerEarth, PerRev, PerOverCurrent,  PerVoltageDistrb, PerOverVoltage, PerLowVoltage, PerMagnet, PerSingleWire, PerPoweroff ;
            string PerEarthR, PerRevR, PerOverCurrentR, PerVoltageDistrbR, PerOverVoltageR, PerLowVoltageR, PerMagnetR, PerSingleWireR, PerPoweroffR;
            PerEarth = PerRev = PerOverCurrent =  PerVoltageDistrb = PerOverVoltage = PerLowVoltage = PerMagnet = PerSingleWire = PerPoweroff= "0" ;
            PerEarthR = PerRevR = PerOverCurrentR = PerVoltageDistrbR = PerOverVoltageR = PerLowVoltageR = PerMagnetR = PerSingleWireR = PerPoweroffR = "0";

            if (txtPersistanceEarthO.Text.Trim().Length > 0) PerEarth = string.Format("{0:x}", Convert.ToInt32(txtPersistanceEarthO.Text.Trim()));
            if (txtPersistanceRevO.Text.Trim().Length > 0) PerRev = string.Format("{0:x}", Convert.ToInt32(txtPersistanceRevO.Text.Trim()));
            if (txtPersistanceVoltageDistO.Text.Trim().Length > 0) PerVoltageDistrb = string.Format("{0:x}", Convert.ToInt32(txtPersistanceVoltageDistO.Text.Trim()));// * 60);
            if (txtPersistanceMagnetO.Text.Trim().Length > 0) PerMagnet = string.Format("{0:x}", Convert.ToInt32(txtPersistanceMagnetO.Text.Trim()));
            if (txtPersistanceSingleWireO.Text.Trim().Length > 0) PerSingleWire = string.Format("{0:x}", Convert.ToInt32(txtPersistanceSingleWireO.Text.Trim()));// * 60);
            if (txtPersistancePoweroffO.Text.Trim().Length > 0) PerPoweroff = string.Format("{0:x}", Convert.ToInt32(txtPersistancePoweroffO.Text.Trim()));

            //ALI
            if (txtPersistanceEarthR.Text.Trim().Length > 0) PerEarthR = string.Format("{0:x}", Convert.ToInt32(txtPersistanceEarthR.Text.Trim()));
            if (txtPersistanceRevR.Text.Trim().Length > 0) PerRevR = string.Format("{0:x}", Convert.ToInt32(txtPersistanceRevR.Text.Trim()));
            if (txtPersistanceVoltageDistR.Text.Trim().Length > 0) PerVoltageDistrbR = string.Format("{0:x}", Convert.ToInt32(txtPersistanceVoltageDistR.Text.Trim()));// * 60);
            if (txtPersistanceMagnetR.Text.Trim().Length > 0) PerMagnetR = string.Format("{0:x}", Convert.ToInt32(txtPersistanceMagnetR.Text.Trim()));
            if (txtPersistanceSingleWireR.Text.Trim().Length > 0) PerSingleWireR = string.Format("{0:x}", Convert.ToInt32(txtPersistanceSingleWireR.Text.Trim()));// * 60);
            if (txtPersistancePoweroffR.Text.Trim().Length > 0) PerPoweroffR = string.Format("{0:x}", Convert.ToInt32(txtPersistancePoweroffR.Text.Trim()));

            PerEarth =  PerEarth.PadLeft(2,'0');
            PerRev = PerRev.PadLeft(2, '0');
            PerVoltageDistrb = PerVoltageDistrb.PadLeft(2, '0');
            PerMagnet = PerMagnet.PadLeft(2, '0');
            PerSingleWire = PerSingleWire.PadLeft(2, '0');
            PerPoweroff = PerPoweroff.PadLeft(2, '0');

            //ALI
            PerEarthR = PerEarthR.PadLeft(2, '0');
            PerRevR = PerRevR.PadLeft(2, '0');
            PerVoltageDistrbR = PerVoltageDistrbR.PadLeft(2, '0');
            PerMagnetR = PerMagnetR.PadLeft(2, '0');
            PerSingleWireR = PerSingleWireR.PadLeft(2, '0');
            PerPoweroffR = PerPoweroffR.PadLeft(2, '0'); //"01"; 

            pricebyte.Add(0x11);
            pricebyte.Add(Convert.ToByte(PerEarth.Substring(0, 2), 16));
            pricebyte.Add(0x11);
            pricebyte.Add(Convert.ToByte(PerEarthR.Substring(0, 2), 16));

            pricebyte.Add(0x11);
            pricebyte.Add(Convert.ToByte(PerRev.Substring(0, 2), 16));
            pricebyte.Add(0x11);
            pricebyte.Add(Convert.ToByte(PerRevR.Substring(0, 2), 16));   
         
            pricebyte.Add(0x11);
            pricebyte.Add(Convert.ToByte(PerVoltageDistrb.Substring(0, 2), 16));
            pricebyte.Add(0x11);
            pricebyte.Add(Convert.ToByte(PerVoltageDistrbR.Substring(0, 2), 16));

            pricebyte.Add(0x11);
            pricebyte.Add(Convert.ToByte(PerMagnet.Substring(0, 2), 16));
            pricebyte.Add(0x11);
            pricebyte.Add(Convert.ToByte(PerMagnetR.Substring(0, 2), 16));

            pricebyte.Add(0x11);
            pricebyte.Add(Convert.ToByte(PerSingleWire.Substring(0, 2), 16));
            pricebyte.Add(0x11);
            pricebyte.Add(Convert.ToByte(PerSingleWireR.Substring(0, 2), 16));

            pricebyte.Add(0x11);
            pricebyte.Add(Convert.ToByte(PerPoweroff.Substring(0, 2), 16));
            pricebyte.Add(0x11);
            pricebyte.Add(Convert.ToByte(PerPoweroffR.Substring(0, 2), 16));
            return pricebyte;
        }

 /// <summary>
 /// ///////////Need to add ALI
 /// </summary>
 /// <returns></returns>

        private bool CheckTamperPersistanceTime()
        {
            if (!IsValidTamperPersistanceTime())
            {
                objLI.DisplayStatusMsg("Please Eneter Valid Tamper Persistance Timing !", true);
                MessageBox.Show("Please Eneter Valid Tamper Persistance Timing !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();
                return false;

            }
            else
            {
                return true;
            }
        }

        private bool IsValidTamperPersistanceTime()
        {
            int objint;
            if(!int.TryParse(txtPersistanceEarthO.Text, out objint))return false;
            if (!int.TryParse(txtPersistanceRevO.Text, out objint)) return false;
            if (!int.TryParse(txtPersistanceVoltageDistO.Text, out objint)) txtPersistanceVoltageDistO.Text = "2";// return false;             
            if (!int.TryParse(txtPersistanceMagnetO.Text, out objint)) return false;
            if (!int.TryParse(txtPersistanceSingleWireO.Text, out objint)) return false;
            if (!int.TryParse(txtPersistancePoweroffO.Text, out objint)) return false;

            //ALI
            if (!int.TryParse(txtPersistanceEarthR.Text, out objint)) return false;
            if (!int.TryParse(txtPersistanceRevR.Text, out objint)) return false;
            if (!int.TryParse(txtPersistanceVoltageDistR.Text, out objint)) txtPersistanceVoltageDistR.Text = "2";// return false;             
            if (!int.TryParse(txtPersistanceMagnetR.Text, out objint)) return false;
            if (!int.TryParse(txtPersistanceSingleWireR.Text, out objint)) return false;
            //if (!int.TryParse(txtPersistancePoweroffR.Text, out objint)) return false;
           
            if (!TextValueLimitCheck(txtPersistanceEarthO, 35, 1)) return false;
            if (!TextValueLimitCheck(txtPersistanceRevO, 35, 1)) return false;
            if (!TextValueLimitCheck(txtPersistanceVoltageDistO, 35, 1)) return false;
            if (!TextValueLimitCheck(txtPersistanceMagnetO, 35, 0)) return false;
            if (!TextValueLimitCheck(txtPersistanceSingleWireO, 35, 1)) return false;
            if (!TextValueLimitCheck(txtPersistancePoweroffO, 35, 0)) return false;

            //ALI
            if (!TextValueLimitCheck(txtPersistanceEarthR, 35, 1)) return false;
            if (!TextValueLimitCheck(txtPersistanceRevR, 35, 1)) return false;
            if (!TextValueLimitCheck(txtPersistanceVoltageDistR, 35, 1)) return false;
            if (!TextValueLimitCheck(txtPersistanceMagnetR, 35, 0)) return false;
            if (!TextValueLimitCheck(txtPersistanceSingleWireR, 35, 1)) return false;
           // if (!TextValueLimitCheck(txtPersistancePoweroffR, 35, 1)) return false;

            return true;
        }
        #endregion     

        #region DemanItegrationPeriod


       private bool IsValidIP()
        {
            if (cmbBoxIntegrationPeriod.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select Integration Period!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                return false;
            }

            if (cmbsip.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select Integration Period!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                return false;
            }
            return true;
        }

        private bool WriteIntegrationPeriod()
        { 
            try
            {  
               // byte[] DIPOBIS = new byte[] { 0x01, 0x00, 0x00, 0x08, 0x00, 0xFF };
                if (!objLI.WriteDataToMeter(DLMSDataStracture.DemandIPDataStracture.DemandIPValueAttribute, DLMSDataStracture.DemandIPDataStracture.DemandIPOBIS, DLMSDataStracture.DemandIPDataStracture.DemandIPClassID, DLMSDataStracture.DemandIPDataStracture.DemandIPDataType, DLMSDataStracture.DemandIPDataStracture.DemandIPDataLength, GetIPBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                else return true;                
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }            
        }

        private bool WriteSurveyPeriod()
        {
            try
            {
                // byte[] DIPOBIS = new byte[] { 0x01, 0x00, 0x00, 0x08, 0x00, 0xFF };
                if (!objLI.WriteDataToMeter(DLMSDataStracture.DemandIPDataStracture.DemandIPValueAttribute, DLMSDataStracture.DemandIPDataStracture.SurveyIPOBIS, DLMSDataStracture.DemandIPDataStracture.DemandIPClassID, DLMSDataStracture.DemandIPDataStracture.DemandIPDataType, DLMSDataStracture.DemandIPDataStracture.DemandIPDataLength, GetSurveyIPBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                else return true;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<byte> GetSurveyIPBytes()
        {
            int integrationPeriod = Convert.ToInt32(cmbsip.Text);
            List<byte> IPbyte = new List<byte>();
            IPbyte.Add(Convert.ToByte((integrationPeriod & 0xFF00) >> 8));
            IPbyte.Add(Convert.ToByte(integrationPeriod & 0x00FF));
            return IPbyte;
        }

        private List<byte> GetIPBytes()
        {
            int integrationPeriod = Convert.ToInt32(cmbBoxIntegrationPeriod.Text);
            List<byte> IPbyte = new List<byte>();           
            IPbyte.Add(Convert.ToByte((integrationPeriod & 0xFF00) >> 8));
            IPbyte.Add(Convert.ToByte(integrationPeriod & 0x00FF));
            return IPbyte;
        }

        private bool ReadIntegrationPeriod()
        {
            try
            {                           
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.DemandIPDataStracture.DemandIPOBIS, txtboxobject, "0", 1M, DLMSDataStracture.DemandIPDataStracture.DemandIPClassID, DLMSDataStracture.DemandIPDataStracture.DemandIPValueAttribute)) return false;
                DisplayIntegrationPeriod(GlobalObjects.objSerialComm.ReceiveBuffer);              
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }           
        }

        private bool ReadSurveyIntegrationPeriod()
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.DemandIPDataStracture.SurveyIPOBIS, txtboxobject, "0", 1M, DLMSDataStracture.DemandIPDataStracture.DemandIPClassID, DLMSDataStracture.DemandIPDataStracture.DemandIPValueAttribute)) return false;
                DisplaySurveyPeriod(GlobalObjects.objSerialComm.ReceiveBuffer);
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void DisplaySurveyPeriod(byte[] receivedData)
        {

            int compValue = 0;

            compValue = (compValue | (int)receivedData[19]) << 8;
            compValue = (compValue | (int)receivedData[20]);

            cmbsip.Text = Convert.ToString(compValue);

        }

        private void DisplayIntegrationPeriod(byte[] receivedData)
        {

            int compValue = 0;

            compValue = (compValue | (int)receivedData[19]) << 8;
            compValue = (compValue | (int)receivedData[20]);

            cmbBoxIntegrationPeriod.Text = Convert.ToString(compValue);

        }
        
        #endregion

        #region BillingDateandTime

        private bool WriteBillingDatetimeandCycle()
        {                    
                       

            try
            {
                if (chkBillingDatetime.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.BillingDateTimeDataStracture.BillingDateTimeValueAttribute, DLMSDataStracture.BillingDateTimeDataStracture.BillingDateTimeOBIS, DLMSDataStracture.BillingDateTimeDataStracture.BillingDateTimeClassID, DLMSDataStracture.BillingDateTimeDataStracture.BillingDateTimeDataType, DLMSDataStracture.BillingDateTimeDataStracture.BillingDateTimeDataLength, GetBillingDateTimeBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                }
                if (chkBillingCycle.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.BillingCycleDataStracture.BillingCycleValueAttribute, DLMSDataStracture.BillingCycleDataStracture.BillingCycleOBIS, DLMSDataStracture.BillingCycleDataStracture.BillingCycleClassID, DLMSDataStracture.BillingCycleDataStracture.BillingCycleDataType, DLMSDataStracture.BillingCycleDataStracture.BillingCycleDataLength, GetBillingCycleBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                }  
                                 
                return true;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }              
             
        }

       
        private List<byte> GetBillingDateTimeBytes()
        {
            byte hour, date, minute;
            if (cmbBoxBillingPeriod.SelectedIndex == 1)
            {
                hour = Convert.ToByte(cmbBoxBillingHour.Text);
                date = Convert.ToByte(cmbBoxBillingDate.Text);
                minute = Convert.ToByte(cmbBoxBillingMinute.Text);
            }
            else
            {
                hour = 0xFF;
                date = 0xFE;
                minute = 0xFF;
            }
            List<byte> BDTbyte = new List<byte>();
            BDTbyte.Add(0x01);
            BDTbyte.Add(0x01);
            BDTbyte.Add(0x02);
            BDTbyte.Add(0x02);
            BDTbyte.Add(0x09);
            BDTbyte.Add(0x04);
            BDTbyte.Add(hour);
            BDTbyte.Add(minute);
            BDTbyte.Add(0xFF);
            BDTbyte.Add(0xFF);
            BDTbyte.Add(0x09);
            BDTbyte.Add(0x05);
            BDTbyte.Add(0xFF);
            BDTbyte.Add(0xFF);
            BDTbyte.Add(0xFF);
            BDTbyte.Add(date);
            BDTbyte.Add(0xFF);
            return BDTbyte;
        }

        private List<byte> GetBillingCycleBytes()
        {
            byte BillCycleValue = 0x00;
            if (rd_EvenMonth.Checked) BillCycleValue = 0x00;
            else if (rd_oddMonth.Checked) BillCycleValue = 0x01;
            else if (rd_everyMonth.Checked) BillCycleValue = 0x02;
            List<byte> BDTbyte = new List<byte>();
            BDTbyte.Add(BillCycleValue);            
            return BDTbyte;
        }

        private bool IsValidatedBillDateandCycle(bool isWrite)
        {

            if (!chkBillingDatetime.Checked && !chkBillingCycle.Checked)
            {

                MessageBox.Show("Please Select Billing Date & time OR  Billing Cycle To Write!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                return false;

            }
            if (cmbBoxBillingPeriod.SelectedIndex < 0)
            {
                
                    MessageBox.Show("Please Select A Billing Period!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    return false;
                
            }
            if (grpBillCycle.Enabled)
            {
                if (rd_EvenMonth.Checked || rd_oddMonth.Checked || rd_everyMonth.Checked) { /*do nothing*/ }
                else
                {
                    
                        MessageBox.Show("Please Select A Billing Cycle!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                        return false;
                     
                }
            }
            return true;
        }
        
        private void cmbBoxBillingPeriod_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbBoxBillingPeriod.SelectedIndex == 1)
            {
                for (int i = 1; i <= 28; i++)
                {
                    cmbBoxBillingDate.Items.Add(i);
                }

                for (int i = 0; i <= 23; i++)
                {
                    cmbBoxBillingHour.Items.Add(i);
                }

                for (int i = 0; i <= 59; i++)
                {
                    cmbBoxBillingMinute.Items.Add(i);
                }
                cmbBoxBillingHour.SelectedIndex = 0;
                cmbBoxBillingMinute.SelectedIndex = 0;
                cmbBoxBillingDate.SelectedIndex = 0;

                cmbBoxBillingHour.Enabled = true;
                cmbBoxBillingMinute.Enabled = true;
                cmbBoxBillingDate.Enabled = true;
            }
            else
            {
                cmbBoxBillingHour.Items.Clear();
                cmbBoxBillingMinute.Items.Clear();
                cmbBoxBillingDate.Items.Clear();

                cmbBoxBillingHour.Enabled = false;
                cmbBoxBillingMinute.Enabled = false;
                cmbBoxBillingDate.Enabled = false;
                Application.DoEvents();
            }
        }

        private bool ReadBillingDatetimeandCycle()
        {
            try
            {                   
                TextBox[] txtboxobject = new TextBox[] { };

                if (chkBillingDatetime.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.BillingDateTimeDataStracture.BillingDateTimeOBIS, txtboxobject, "0", 1M, DLMSDataStracture.BillingDateTimeDataStracture.BillingDateTimeClassID, DLMSDataStracture.BillingDateTimeDataStracture.BillingDateTimeValueAttribute)) return false;
                    DisplayBillingDatetime(GlobalObjects.objSerialComm.ReceiveBuffer);
                }
                if (chkBillingCycle.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.BillingCycleDataStracture.BillingCycleOBIS, txtboxobject, "0", 1M, DLMSDataStracture.BillingCycleDataStracture.BillingCycleClassID, DLMSDataStracture.BillingCycleDataStracture.BillingCycleValueAttribute)) return false;
                    DisplayBillingCycle(GlobalObjects.objSerialComm.ReceiveBuffer);
                }
                 
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }    

           
        }
 
        private void DisplayBillingDatetime(byte[] receivedData)
        {
            //24 25 year

            //32 month
            //33 day

            //24 hour
            //25 minute

            if (receivedData[0x21] == 0xFE && receivedData[0x18] == 0xFF && receivedData[0x19] == 0xFF)
            {
                cmbBoxBillingPeriod.SelectedIndex = 0;
                cmbBoxBillingDate.Text = "";
                cmbBoxBillingHour.Text = "";
                cmbBoxBillingMinute.Text = "";

                cmbBoxBillingDate.Enabled = false;
                cmbBoxBillingHour.Enabled = false;
                cmbBoxBillingMinute.Enabled = false;
            }
            else
            {
                cmbBoxBillingPeriod.SelectedIndex = 1;
                cmbBoxBillingDate.Text = receivedData[0x21].ToString();
                cmbBoxBillingHour.Text = receivedData[0x18].ToString();
                cmbBoxBillingMinute.Text = receivedData[0x19].ToString();

                cmbBoxBillingDate.Enabled = true;
                cmbBoxBillingHour.Enabled = true;
                cmbBoxBillingMinute.Enabled = true;
            }
        }

        private void DisplayBillingCycle(byte[] receivedData)
        {
            //24 25 year


            //32 month
            //33 day

            //24 hour
            //25 minute

            if (receivedData[0x12] == 0x11)
            {
                int bCycle = receivedData[0x13];
                if (bCycle == 0) rd_EvenMonth.Checked = true;
                else if (bCycle == 1) rd_oddMonth.Checked = true;
                else if (bCycle == 2) rd_everyMonth.Checked = true;
            }
        }
 

        #endregion       

        #region Resolution

        private bool  WriteResolution()
        {
            try
            {
                //byte[] ResolutionOBIS = new byte[] { 0x00, 0x00, 0x60, 0x01, 0x84, 0xFF };
                if (!objLI.WriteDataToMeter(DLMSDataStracture.ResolutionDataStracture.ResolutionValueAttribute, DLMSDataStracture.ResolutionDataStracture.ResolutionOBIS, DLMSDataStracture.ResolutionDataStracture.ResolutionClassID, DLMSDataStracture.ResolutionDataStracture.ResolutionDataType, DLMSDataStracture.ResolutionDataStracture.ResolutionDataLength, GetResolutionByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }         
 
        }

        

        private List<byte> GetResolutionByte()
        {
            string MeterIDSpacebit = "0", EnergyDecimalbit = "01", EnergyDigitsbit = "111", MDResolutionbit = "01";
           MeterIDSpacebit = "0";
         

            if (cmbReadoutDemandResolution.SelectedIndex == 0) MDResolutionbit = "01";
            else if (cmbReadoutDemandResolution.SelectedIndex == 1) MDResolutionbit = "10";

            if (cmbEnergyRegResolution.SelectedIndex == 0) { EnergyDecimalbit = "01"; EnergyDigitsbit = "110"; }
            else if (cmbEnergyRegResolution.SelectedIndex == 1) { EnergyDecimalbit = "01"; EnergyDigitsbit = "111"; }
            else if (cmbEnergyRegResolution.SelectedIndex == 2) { EnergyDecimalbit = "01"; EnergyDigitsbit = "000"; }
            else if (cmbEnergyRegResolution.SelectedIndex == 3) { EnergyDecimalbit = "10"; EnergyDigitsbit = "110"; }
            else if (cmbEnergyRegResolution.SelectedIndex == 4) { EnergyDecimalbit = "10"; EnergyDigitsbit = "111"; }
            else if (cmbEnergyRegResolution.SelectedIndex == 5) { EnergyDecimalbit = "10"; EnergyDigitsbit = "000"; }


            string rsolutionbitString = MeterIDSpacebit + MDResolutionbit + EnergyDecimalbit + EnergyDigitsbit;

            byte aresolutionByte = Convert.ToByte(rsolutionbitString, 2);

            List<byte> ResolutionByte = new List<byte>();
            ResolutionByte.Add(aresolutionByte);
            return ResolutionByte;

            
        }

        private bool  ReadResolution()
        {
            try
            {
               
                TextBox[] texboxobject = new TextBox[] {  };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.ResolutionDataStracture.ResolutionOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.ResolutionDataStracture.ResolutionClassID, DLMSDataStracture.ResolutionDataStracture.ResolutionValueAttribute)) return false;
                DisplayResolution(GlobalObjects.objSerialComm.ReceiveBuffer);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            
        }
     
        
        private void DisplayResolution(byte[] receivedData)
        {
            try
            {
                byte resolutionbyte = receivedData[19];
                string getresolutionBitStrin = Convert.ToString(resolutionbyte, 2);
                getresolutionBitStrin = getresolutionBitStrin.PadLeft(8, '0');                
                

                if (getresolutionBitStrin.Substring(1, 2) == "01") cmbReadoutDemandResolution.SelectedIndex = 0;
                else if (getresolutionBitStrin.Substring(1, 2) == "10") cmbReadoutDemandResolution.SelectedIndex = 1;

                if (getresolutionBitStrin.Substring(3, 5) == "01110") cmbEnergyRegResolution.SelectedIndex = 0;
                else if (getresolutionBitStrin.Substring(3, 5) == "01111") cmbEnergyRegResolution.SelectedIndex = 1;
                else if (getresolutionBitStrin.Substring(3, 5) == "01000") cmbEnergyRegResolution.SelectedIndex = 2;
                else if (getresolutionBitStrin.Substring(3, 5) == "10110") cmbEnergyRegResolution.SelectedIndex = 3;
                else if (getresolutionBitStrin.Substring(3, 5) == "10111") cmbEnergyRegResolution.SelectedIndex = 4;
                else if (getresolutionBitStrin.Substring(3, 5) == "10000") cmbEnergyRegResolution.SelectedIndex = 5;
                

            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }

        }

        private bool IsValidResolution()
        {
            
            if (cmbReadoutDemandResolution.SelectedIndex < 0) return false;
            if (cmbEnergyRegResolution.SelectedIndex < 0) return false;             
            return true;
        }

        #endregion 
        #region LSCaptureObjects
        private bool ReadLSCaptureobject()
        {
            try
            {
                chkLSobjectAll.Checked = false;
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectOBIS_Falcon2, txtboxobject, "0", 1M, DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectClassID, DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectValueAttribute)) return false;
                DisplayLSCaptureobject(GlobalObjects.objSerialComm.ReceiveBuffer);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        private void DisplayLSCaptureobject(byte[] ReceiveBuffer)
        {
            int dataindexByte = 18;
            if (ReceiveBuffer[dataindexByte] != 0x04) return;
            int recBytelen = ReceiveBuffer[dataindexByte + 1];
            if (ReceiveBuffer[dataindexByte + 1] == 0x81) { recBytelen = ReceiveBuffer[dataindexByte + 2]; dataindexByte += 3; }
            else dataindexByte += 2;
            byte[] lsobjectData = new byte[recBytelen / 8];
            Array.Copy(ReceiveBuffer, dataindexByte, lsobjectData, 0, lsobjectData.Length);
            List<byte> convertedByteList = DLMSDataStracture.ReverseBitsofByteList(lsobjectData);
            BitArray myarra = new BitArray(convertedByteList.ToArray());
            dataindexByte = 0;
            if (myarra[(int)LSOBJECTBIT.Date_Time]) { chkdt.Checked = true; }
            if (myarra[(int)LSOBJECTBIT.Average_Voltage]) { chkvolt.Checked = true; }
            else { chkvolt.Checked = false; }
            if (myarra[(int)LSOBJECTBIT.Block_KWh_import_forwarded]) { chkkwhimp.Checked = true; }
            else { chkkwhimp.Checked = false; }
            if (myarra[(int)LSOBJECTBIT.Block_KVAh_import_forwarded]) { chkkvahimp.Checked = true; }
            else { chkkvahimp.Checked = false; }
            if (myarra[(int)LSOBJECTBIT.Block_KWh_export]) { chkkwhexp.Checked = true; }
            else { chkkwhexp.Checked = false; }
            if (myarra[(int)LSOBJECTBIT.Block_KVAh_export]) { chkkvahexp.Checked = true; }
            else { chkkvahexp.Checked = false; }
            if (myarra[(int)LSOBJECTBIT.Average_Current]) { chkcurr.Checked = true; }
            else { chkcurr.Checked = false; }
            if (myarra[(int)LSOBJECTBIT.Temperature]) { chktemp.Checked = true; }
            else { chktemp.Checked = false; }
            if (myarra[(int)LSOBJECTBIT.Average_Neutral_Current]) { chkAvgNeutralCurrent.Checked = true; }
            else { chkAvgNeutralCurrent.Checked = false; }
            if (myarra[(int)LSOBJECTBIT.Reactive_Lead_Energy_Export]) { chkRecLeadEnergyExport.Checked = true; }
            else { chkRecLeadEnergyExport.Checked = false; }
            if (myarra[(int)LSOBJECTBIT.Reactive_Lag_Energy_Export]) { chkRecLagEnergyExport.Checked = true; }
            else { chkRecLagEnergyExport.Checked = false; }
            if (myarra[(int)LSOBJECTBIT.Reactive_Lead_Energy_Import]) { chkRecLeadEnergyImport.Checked = true; }
            else { chkRecLeadEnergyImport.Checked = false; }
            if (myarra[(int)LSOBJECTBIT.Reactive_Lag_Energy_Import]) { chkRecLagEnergyImport.Checked = true; }
            else { chkRecLagEnergyImport.Checked = false; }
            //lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.Date_Time]);
            //lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.Average_Voltage]);
            //lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.Block_KWh_import_forwarded]);
            //lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.Block_KVAh_import_forwarded]);
            //lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.Block_KWh_export]);
            //lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.Block_KVAh_export]);
            //lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.Average_Current]);

        }
        private bool WriteLSCaptureobject()
        {
            try
            {

                if (!objLI.WriteDataToMeter(DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectValueAttribute, DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectOBIS_Falcon2, DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectClassID, DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectDataType_Falcon2, DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectDataLength_Falcon2, GetLSCaptureobjectBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        private List<byte> GetLSCaptureobjectBytes()
        {
            UInt16 uintret = 0x00;
            BitArray myarra = new BitArray(40);
            int priority = 0;
            //Byte1
            myarra[priority + (int)LSOBJECTBIT.Date_Time] = ISCheckBoxItemChecked(uintret++, chkdt);
            myarra[priority + (int)LSOBJECTBIT.Average_Voltage] = ISCheckBoxItemChecked(uintret++, chkvolt);
            myarra[priority + (int)LSOBJECTBIT.Block_KWh_import_forwarded] = ISCheckBoxItemChecked(uintret++, chkkwhimp);
            myarra[priority + (int)LSOBJECTBIT.Block_KVAh_import_forwarded] = ISCheckBoxItemChecked(uintret++, chkkvahimp);
            myarra[priority + (int)LSOBJECTBIT.Block_KWh_export] = ISCheckBoxItemChecked(uintret++, chkkwhexp);
            myarra[priority + (int)LSOBJECTBIT.Block_KVAh_export] = ISCheckBoxItemChecked(uintret++, chkkvahexp);
            myarra[priority + (int)LSOBJECTBIT.Average_Current] = ISCheckBoxItemChecked(uintret++, chkcurr);
            myarra[priority + (int)LSOBJECTBIT.Temperature] = ISCheckBoxItemChecked(uintret++, chktemp);
            //Byte2
            myarra[priority + (int)LSOBJECTBIT.Average_Neutral_Current] = ISCheckBoxItemChecked(uintret++, chkAvgNeutralCurrent);
            myarra[priority + (int)LSOBJECTBIT.Reactive_Lead_Energy_Export] = ISCheckBoxItemChecked(uintret++, chkRecLeadEnergyExport);
            myarra[priority + (int)LSOBJECTBIT.Reactive_Lag_Energy_Export] = ISCheckBoxItemChecked(uintret++, chkRecLagEnergyExport);
            myarra[priority + (int)LSOBJECTBIT.Reactive_Lead_Energy_Import] = ISCheckBoxItemChecked(uintret++, chkRecLeadEnergyImport);
            myarra[priority + (int)LSOBJECTBIT.Reactive_Lag_Energy_Import] = ISCheckBoxItemChecked(uintret++, chkRecLagEnergyImport);
            
            byte[] ret = new byte[myarra.Length / 8];
            myarra.CopyTo(ret, 0);
            List<byte> convertedByteList = DLMSDataStracture.ReverseBitsofByteList(ret);
            return (convertedByteList);

        }
        private bool ISCheckBoxItemChecked(int itemIndex, CheckBox lstbox)
        {
            if (lstbox.Checked) return true;
            else return false;
        }



        #endregion
        #region SaveConfigurationFile

        private string GetConfigurationCommandValue(bool isAutoSaved)
        {

            List<string> configParaList = new List<string>();
            //string CmdAutoScrollDisplay,CmdPushButtonDisplay ,CmdDisplayConfigData , CmdTamperConfigData , CmdTamperPersistanceData ,CmdDemandIPData ,CmdSurveyIPData, CmdBillingDateTimeData, CmdBillingCycleData,CmdResolutionData,CmdTamperThresholdOverVoltageData ,CmdTamperThresholdLowVoltageData,CmdTamperThresholdOverLoadData, CmdTamperThresholdOverCurrentData , CmdEventLogandAlarmData;
            //CmdAutoScrollDisplay = CmdPushButtonDisplay = CmdDisplayConfigData =  CmdTamperConfigData =  CmdTamperPersistanceData = CmdDemandIPData = CmdSurveyIPData=  CmdBillingDateTimeData=  CmdBillingCycleData= CmdResolutionData= CmdTamperThresholdOverVoltageData = CmdTamperThresholdLowVoltageData= CmdTamperThresholdOverLoadData=  CmdTamperThresholdOverCurrentData =  CmdEventLogandAlarmData ="";

            if (isAutoSaved || chkDispAutoScroll.Checked) configParaList.Add("<AutoScroll>," + GetAutoScrollCommandValue() + ",</AutoScroll>");
            if (isAutoSaved || chkDispPushButton.Checked) configParaList.Add("<PushButton>," + GetPushButtonCommandValue() + ",</PushButton>");
            if (isAutoSaved || chkdispbatmode.Checked) configParaList.Add("<BatteryMode>," + GetBatteryModeCommandValue() + ",</BatteryMode>");
            if (isAutoSaved || chkdispConfig.Checked) configParaList.Add("<DisplayConfig>," + GetDisplayConfigurationCommandValue() + ",</DisplayConfig>");
            if (isAutoSaved || chkDispTamperConfig.Checked)
            {
                configParaList.Add("<TamperConfig>," + GetTamperConfigurationCommandValue() + ",</TamperConfig>");
                configParaList.Add("<TamperPersistance>," + GetTamperPersistanceCommandValue() + ",</TamperPersistance>");
                configParaList.Add("<OverVoltage>," + GetTamperThresholdOverVoltageValue() + ",</OverVoltage>");
                configParaList.Add("<LowVoltage>," +  GetTamperThresholdLowVoltageValue() + ",</LowVoltage>");
                configParaList.Add("<OverLoad>," + GetTamperThresholdOverLoadValue() + ",</OverLoad>");
                configParaList.Add("<OverCurrent>," +  GetTamperThresholdOverCurrentValue() + ",</OverCurrent>");
                configParaList.Add("<EventAlarm>," + GetEventLogAlarmValue() + ",</EventAlarm>");
            }
            if (isAutoSaved || chkIP.Checked) configParaList.Add("<DemandIP>," + GetDemandIPCommandValue() + ",</DemandIP>");
            if (isAutoSaved || chkSIP.Checked) configParaList.Add("<SurveyIP>," + GetSurveyIPCommandValue() + ",</SurveyIP>");
            if (isAutoSaved || chkBillingDatetime.Checked) configParaList.Add("<BillingDateTime>," + GetBillingDateTimeCommandValue() + ",</BillingDateTime>");
            if (isAutoSaved || chkBillingCycle.Checked) configParaList.Add("<BillingCycle>," + GetBillingCycleCommandValue() + ",</BillingCycle>");
            if (isAutoSaved || chkResolution.Checked) configParaList.Add("<Resolution>," + GetResolutionCommandValue() + ",</Resolution>");
            if (isAutoSaved || chklsobj.Checked) configParaList.Add("<LSCaptureobject>," + GetLSObjectCommandValue() + ",</LSCaptureobject>");

            string confihtrationData = string.Empty;
            foreach (string item in configParaList)
            {
                confihtrationData += "\n" + item;
            }
            return confihtrationData + "\n" + "</END>"; ;
            //return ("\n" + "<AutoScroll>," + CmdAutoScrollDisplay + ",</AutoScroll>"
            //        + "\n" + "<PushButton>," + CmdPushButtonDisplay + ",</PushButton>"
            //        + "\n" + "<DisplayConfig>," + CmdDisplayConfigData + ",</DisplayConfig>"
            //        + "\n" + "<TamperConfig>," + CmdTamperConfigData + ",</TamperConfig>"
            //        + "\n" + "<TamperPersistance>," + CmdTamperPersistanceData + ",</TamperPersistance>"
            //        + "\n" + "<DemandIP>," + CmdDemandIPData + ",</DemandIP>"
            //        + "\n" + "<SurveyIP>," + CmdSurveyIPData + ",</SurveyIP>"
            //        + "\n" + "<BillingDateTime>," + CmdBillingDateTimeData + ",</BillingDateTime>"
            //        + "\n" + "<BillingCycle>," + CmdBillingCycleData + ",</BillingCycle>"                  
            //        + "\n" + "<Resolution>," + CmdResolutionData + ",</Resolution>"
            //        + "\n" + "<OverVoltage>," + CmdTamperThresholdOverVoltageData + ",</OverVoltage>"
            //        + "\n" + "<LowVoltage>," + CmdTamperThresholdLowVoltageData + ",</LowVoltage>"
            //        + "\n" + "<OverLoad>," + CmdTamperThresholdOverLoadData + ",</OverLoad>"
            //        + "\n" + "<OverCurrent>," + CmdTamperThresholdOverCurrentData + ",</OverCurrent>"
            //        + "\n" + "<EventAlarm>," + CmdEventLogandAlarmData + ",</EventAlarm>"
            //        + "\n" + "</END>"
            //      );
        }

        private string GetAutoScrollCommandValue()
        {
            string CmdAutoScrollDisplay = string.Empty;
            List<byte> AutoScrollDisplay = GetDisplayParaByte(lstDisplatAutoSelected);
            int byteCnt = 0;
            while (byteCnt < AutoScrollDisplay.Count)
            {
                CmdAutoScrollDisplay += AutoScrollDisplay[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }

            return DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayDataLength_1PNONAMI)
                + CmdAutoScrollDisplay;

        }

        private string GetPushButtonCommandValue()
        {
            string CmdPushButtonDisplay = string.Empty;
            List<byte> PushButtonDisplay = GetDisplayParaByte(lstDisplayPushSelected);
            int byteCnt = 0;
            while (byteCnt < PushButtonDisplay.Count)
            {
                CmdPushButtonDisplay += PushButtonDisplay[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayDataLength_1PNONAMI)
                + CmdPushButtonDisplay;
        }

        private string GetBatteryModeCommandValue()
        {
            string CmdBatteryModeDisplay = string.Empty;
            List<byte> BatteryModeDisplay = GetDisplayParaByte(lstbatmode_selected);
            int byteCnt = 0;
            while (byteCnt < BatteryModeDisplay.Count)
            {
                CmdBatteryModeDisplay += BatteryModeDisplay[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.BatterymodeDisplayDataStructure.BatterymodeDisplayClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.BatterymodeDisplayDataStructure.BatterymodeDisplayOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.BatterymodeDisplayDataStructure.BatterymodeDisplayValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.BatterymodeDisplayDataStructure.BatterymodeDisplayDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.BatterymodeDisplayDataStructure.BatterymodeDisplayDataLength)
                + CmdBatteryModeDisplay;
        }


        private string GetDisplayConfigurationCommandValue()
        {
            string CmdDisplayConfigData = string.Empty;
            List<byte> DisplayConfigData = GetDisplayConfigByte();
            int byteCnt = 0;
            while (byteCnt < DisplayConfigData.Count)
            {
                CmdDisplayConfigData += DisplayConfigData[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationDataLength_NONAMI)
                + CmdDisplayConfigData);
        }

        private string GetTamperConfigurationCommandValue()
        {
            string CmdTamperConfigData = string.Empty;
            List<byte> TamperConfigData = GetTamperConfigByte();
            int byteCnt = 0;
            while (byteCnt < TamperConfigData.Count)
            {
                CmdTamperConfigData += TamperConfigData[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationDataLength_NONAMI)
                + CmdTamperConfigData);
        }

        private string GetTamperPersistanceCommandValue()
        {
            string CmdTamperPersistanceData = string.Empty;
            List<byte> TamperPersistanceData = GetTamperPersistanceTimeByte();
            int byteCnt = 0;
            while (byteCnt < TamperPersistanceData.Count)
            {
                CmdTamperPersistanceData += TamperPersistanceData[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceDataLength_E150DLMS)
                + CmdTamperPersistanceData);
        }

        private string GetEventLogAlarmValue()
        {
            string CmdEventLogAlarmData = string.Empty;
            List<byte> EventLogAlarmData = GetTamperSRPFByte();
            int byteCnt = 0;
            while (byteCnt < EventLogAlarmData.Count)
            {
                CmdEventLogAlarmData += EventLogAlarmData[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationOBIS_Alarm)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationDataType)
                + DLMSDataStracture.GetHexStringPatternByte((byte)EventLogAlarmData.Count)
                + CmdEventLogAlarmData);
        }

        private string GetDemandIPCommandValue()
        {
            string CmdDemandIPData = string.Empty;
            List<byte> DemandIPData = GetIPBytes();
            int byteCnt = 0;
            while (byteCnt < DemandIPData.Count)
            {
                CmdDemandIPData += DemandIPData[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPDataStracture.DemandIPClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPDataStracture.DemandIPOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPDataStracture.DemandIPValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPDataStracture.DemandIPDataType)
                //+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPDataStracture.DemandIPDataLength)//As Long unsigned No Len Required
                + CmdDemandIPData);
        }

        private string GetSurveyIPCommandValue()
        {
            string CmdDemandIPData = string.Empty;
            List<byte> DemandIPData = GetSurveyIPBytes();
            int byteCnt = 0;
            while (byteCnt < DemandIPData.Count)
            {
                CmdDemandIPData += DemandIPData[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPDataStracture.DemandIPClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPDataStracture.SurveyIPOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPDataStracture.DemandIPValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPDataStracture.DemandIPDataType)
                //+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPDataStracture.DemandIPDataLength)//As Long unsigned No Len Required
                + CmdDemandIPData);
        }

        private string GetBillingDateTimeCommandValue()
        {
            string CmdBillingDateTimeData = string.Empty;
            List<byte> BillingDateTimeData = GetBillingDateTimeBytes();
            int byteCnt = 0;
            while (byteCnt < BillingDateTimeData.Count)
            {
                CmdBillingDateTimeData += BillingDateTimeData[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.BillingDateTimeDataStracture.BillingDateTimeClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.BillingDateTimeDataStracture.BillingDateTimeOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.BillingDateTimeDataStracture.BillingDateTimeValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                //+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.BillingDateTimeDataStracture.BillingDateTimeDataType)Data Type and Length Not Required
                //+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPDataStracture.DemandIPDataLength) 

                + CmdBillingDateTimeData);
        }
        
        private string GetBillingCycleCommandValue()
        {
            string CmdBillingCycleData = string.Empty;
            List<byte> BillingCycleData = GetBillingCycleBytes();
            int byteCnt = 0;
            while (byteCnt < BillingCycleData.Count)
            {
                CmdBillingCycleData += BillingCycleData[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.BillingCycleDataStracture.BillingCycleClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.BillingCycleDataStracture.BillingCycleOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.BillingCycleDataStracture.BillingCycleValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.BillingCycleDataStracture.BillingCycleDataType)
                //+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.BillingCycleDataStracture.BillingCycleDataLength)//As Long unsigned No Length Required
                + CmdBillingCycleData);
        } 
       
        private string GetResolutionCommandValue()
        {
            string CmdResolutionData = string.Empty;
            List<byte> ResolutionData = GetResolutionByte();
            int byteCnt = 0;
            while (byteCnt < ResolutionData.Count)
            {
                CmdResolutionData += ResolutionData[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ResolutionDataStracture.ResolutionClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ResolutionDataStracture.ResolutionOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ResolutionDataStracture.ResolutionValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ResolutionDataStracture.ResolutionDataType)
                //+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ResolutionDataStracture.ResolutionDataLength)// As Long unsigned No Length Required
                + CmdResolutionData);
        }
        private string GetLSObjectCommandValue()
        {
            string CmdLSObjectData = string.Empty;
            List<byte> LSObjectData = GetLSCaptureobjectBytes();
            int byteCnt = 0;
            while (byteCnt < LSObjectData.Count)
            {
                CmdLSObjectData += LSObjectData[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectOBIS_Falcon2)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectDataType_Falcon2)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectDataLength_Falcon2)//As Long unsigned No Length Required
                + CmdLSObjectData);
        }

        private string GetTamperThresholdOverVoltageValue()
        {
            string CmdTamperThresholdOverVoltageData = string.Empty;
            List<byte> TamperThresholdOverVoltageData = GetTamperThresholdOverVoltageBytes();
            int byteCnt = 0;
            while (byteCnt < TamperThresholdOverVoltageData.Count)
            {
                CmdTamperThresholdOverVoltageData += TamperThresholdOverVoltageData[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageDataLength)
                + CmdTamperThresholdOverVoltageData);
        }

        private string GetTamperThresholdLowVoltageValue()
        {
            string CmdTamperThresholdLowVoltageData = string.Empty;
            List<byte> TamperThresholdLowVoltageData = GetTamperThresholdLowVoltageBytes();
            int byteCnt = 0;
            while (byteCnt < TamperThresholdLowVoltageData.Count)
            {
                CmdTamperThresholdLowVoltageData += TamperThresholdLowVoltageData[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageDataLength)
                + CmdTamperThresholdLowVoltageData);
        }

        private string GetTamperThresholdOverLoadValue()
        {
            string CmdTamperThresholdOverLoadData = string.Empty;
            List<byte> TamperThresholdOverLoadData = GetTamperThresholdOverLoadBytes();
            int byteCnt = 0;
            while (byteCnt < TamperThresholdOverLoadData.Count)
            {
                CmdTamperThresholdOverLoadData += TamperThresholdOverLoadData[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadDataLength)
                + CmdTamperThresholdOverLoadData);
        }

        private string GetTamperThresholdOverCurrentValue()
        {
            string CmdTamperThresholdOverCurrentData = string.Empty;
            List<byte> TamperThresholdOverCurrentData = GetTamperThresholdOverCurrentBytes();
            int byteCnt = 0;
            while (byteCnt < TamperThresholdOverCurrentData.Count)
            {
                CmdTamperThresholdOverCurrentData += TamperThresholdOverCurrentData[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentDataLength)
                + CmdTamperThresholdOverCurrentData);
        }
       

        #endregion

        #region DisplayConfigurationData

        private bool DisplayConfigurationData(string ConfigData, int paraType)
        {
            try
            {               
                List<byte> paradata = new List<byte>();
                paradata = DLMSDataStracture.GetByteFromHexStringPattern(ConfigData).ToList();
                int prefixByte = 0;
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> displayPara = objdispara.GetDisplayParameterList_MicroStarDLMS128();
                while (prefixByte++ < 9) paradata.Insert(0, 0x00);
                switch (paraType)
                {
                    case (int)DLMSDataStracture.DisplayConfigStruct.AutoScroll:
                        DisplayPushnAutoScrollParameters(paradata.ToArray(), lstDisplatAutoSelected, displayPara);
                        chkDispAutoScroll.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.PushButton:
                        DisplayPushnAutoScrollParameters(paradata.ToArray(), lstDisplayPushSelected, displayPara);
                        chkDispPushButton.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.BatteryMode:
                        DisplayPushnAutoScrollParameters(paradata.ToArray(), lstbatmode_selected, displayPara);
                        chkdispbatmode.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.DisplayConfig:
                        DisplayDisplayConfig(paradata.ToArray());
                        chkHRMode.Checked = true;                       
                        chkShowRelayMalfunctionIcon.Checked = false;
                        chkShowCOMMSRemoveIcon.Checked = false;
                        chkdispConfig.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.TamperConfig:
                        DisplayTamperConfig(paradata.ToArray(), null);
                        chkDispTamperConfig.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.TamperPersistance:
                        DisplayDatainControl(paradata.ToArray(), txtobjtampPersistance, "0", 1M);
                        chkDispTamperConfig.Checked = true;
                        //ALI
                        //if (int.TryParse(txtPersistanceSingleWireO.Text, out objint)) txtPersistanceSingleWireO.Text = (Convert.ToInt32(txtPersistanceSingleWireO.Text) / 60).ToString();
                        //if (int.TryParse(txtPersistanceVoltageDistO.Text, out objint)) txtPersistanceVoltageDistO.Text = (Convert.ToInt32(txtPersistanceVoltageDistO.Text) / 60).ToString();
                        //txtPersistancePoweroffR.Text = "NA"; //ALI
                        //txtPersistancePoweroffR.Text = "1";
                        //Load

                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.DemandIP:
                        DisplayIntegrationPeriod(paradata.ToArray());
                        chkIP.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.SURVEYIP:
                        DisplaySurveyPeriod(paradata.ToArray());
                        chkSIP.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.BillingDateTime:
                        DisplayBillingDatetime(paradata.ToArray());
                        ChkBillingDateTimenCycle.Checked = true;
                        chkBillingDatetime.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.BillingCycle:
                        DisplayBillingCycle(paradata.ToArray());
                        ChkBillingDateTimenCycle.Checked = true;
                        chkBillingCycle.Checked = true;
                        break;                   
                    case (int)DLMSDataStracture.DisplayConfigStruct.Resolution:
                        DisplayResolution(paradata.ToArray());
                        chkResolution.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.LSCaptureobject:
                        DisplayLSCaptureobject(paradata.ToArray());
                        chklsobj.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.TamperThresholdOverVoltage:
                        DisplayTamperThresholdOverVoltage(paradata.ToArray());
                        chkDispTamperConfig.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.TamperThresholdLowVoltage:
                        DisplayTamperThresholdLowVoltage(paradata.ToArray());
                        chkDispTamperConfig.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.TamperThresholdOverLoad:
                        DisplayTamperThresholdOverLoad(paradata.ToArray());
                        chkDispTamperConfig.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.TamperThresholdOverCurrent:
                        DisplayTamperThresholdOverCurrent(paradata.ToArray());
                        chkDispTamperConfig.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.EventLog:
                        DisplayEventLogAlarm(paradata.ToArray());
                        chkDispTamperConfig.Checked = true;
                        break;

                }
                return true;
            }
            catch (Exception)
            {
                return false;

            }
        }

        private void chkHRMode_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHRMode.Checked) cmb_HREnabled.Enabled = true;
            else { cmb_HREnabled.Enabled = false; cmb_HREnabled.Text = "10"; }
        }

        private void chkReverseMode_CheckedChanged(object sender, EventArgs e)
        {
            if (chkReverseMode.Checked) cmbReverseModeEnableTime.Enabled = true;
            else { cmbReverseModeEnableTime.Enabled = false; cmbReverseModeEnableTime.Text = "5"; }
        }

       
        #endregion

        #region TamperThreshold

        private bool ReadTamperThreshold()
        {
            try
            {

                TextBox[] texboxobject = new TextBox[] { };
                //if (chkOVOccurance.Checked)
                //{
                    objLI.DisplayStatusMsg("Reading Tamper Threshold - Over Voltage Occurence...", false);
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageClassID, DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageValueAttribute)) return false;
                    DisplayTamperThresholdOverVoltage(GlobalObjects.objSerialComm.ReceiveBuffer);
                //}
                //if (chkLVOccurence.Checked)
                //{
                    objLI.DisplayStatusMsg("Reading Tamper Threshold - Low Voltage Occurence...", false);
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageClassID, DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageValueAttribute)) return false;
                    DisplayTamperThresholdLowVoltage(GlobalObjects.objSerialComm.ReceiveBuffer);
               
               //}
               // if (chkOLConfig.Checked)
               // {
                    objLI.DisplayStatusMsg("Reading Tamper Threshold - Over Load Configutation...", false);
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadClassID, DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadValueAttribute)) return false;
                    DisplayTamperThresholdOverLoad(GlobalObjects.objSerialComm.ReceiveBuffer);
                //}
                //if (chkOCOccurence.Checked)
                //{
                    objLI.DisplayStatusMsg("Reading Tamper Threshold - Over Current Occurence...", false);
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentClassID, DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentValueAttribute)) return false;
                    DisplayTamperThresholdOverCurrent(GlobalObjects.objSerialComm.ReceiveBuffer);
                //}
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool WriteTamperThreshold()
        {
            try
            {
                //if (chkOVOccurance.Checked)
                //{
                    objLI.DisplayStatusMsg("Writting Tamper Threshold - Over Voltage Occurence...", false);
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageValueAttribute, DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageOBIS, DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageClassID, DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageDataType, DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageDataLength, GetTamperThresholdOverVoltageBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                //}
                //if (chkLVOccurence.Checked)
                //{
                    objLI.DisplayStatusMsg("Writting Tamper Threshold - Low Voltage Occurence...", false);
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageValueAttribute, DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageOBIS, DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageClassID, DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageDataType, DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageDataLength, GetTamperThresholdLowVoltageBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                //}
                //if (chkOLConfig.Checked)  
                //{
                    objLI.DisplayStatusMsg("Writting Tamper Threshold - Over Load Configutation...", false);
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadValueAttribute, DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadOBIS, DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadClassID, DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadDataType, DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadDataLength, GetTamperThresholdOverLoadBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                //}
                //if (chkOCOccurence.Checked) 
                //{
                    objLI.DisplayStatusMsg("Writting Tamper Threshold - Over Current Occurence...", false);
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentValueAttribute, DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentOBIS, DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentClassID, DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentDataType, DLMSDataStracture.TamperThresholdOverCurrentDataStracture.TamperThresholdOverCurrentDataLength, GetTamperThresholdOverCurrentBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                //}
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        private void DisplayTamperThresholdOverVoltage(byte[] receivedData)
        {
            int nIndex = 18;
            nIndex++;
            nIndex++;          
            txtOVOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
            nIndex += 2;            
            nIndex += 2;
            txtOVOParam1.Text = ((((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]) / 100M).ToString("0.00");
            
        }

        private void DisplayTamperThresholdLowVoltage(byte[] receivedData)
        {
            int nIndex = 18;
            nIndex++;
            nIndex++;
            txtLVOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
            nIndex += 2;
            nIndex += 2;
            txtLVOParam1.Text = ((((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]) / 100M).ToString("0.00");

        }

        private void DisplayTamperThresholdOverLoad(byte[] receivedData)
        {
            int nIndex = 18;
            nIndex++;
            nIndex++;
            txtOverLoadBytesPersistance.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
            nIndex += 2;
            nIndex += 2;
            txtpower.Text = ((((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1])/100M).ToString("0.00");

        }

        private void DisplayTamperThresholdOverCurrent(byte[] receivedData)
        {
            int nIndex = 18;
            nIndex++;
            nIndex++;
            txtOCOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
            nIndex += 2;
            nIndex += 2;
            txtOCOParam1.Text = ((((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]) / 100M).ToString("0.00");

        }

        private List<byte> GetTamperThresholdOverVoltageBytes()
        {

            List<byte> TamperThresholdBytes = new List<byte>();            
            int temp1 = 0;
            //TamperThresholdBytes.Add(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageDataType);
            //TamperThresholdBytes.Add(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageDataLength);         

            temp1 = Int32.TryParse(txtOVOPersistence.Text, out temp1) ? temp1 : 0;

            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                //   Persistance TIME
            TamperThresholdBytes.Add(0x00); // reserved
            TamperThresholdBytes.Add(0x00);// reserved
            ///   
          
            double dtemp;
            dtemp = double.TryParse(txtOVOParam1.Text, out dtemp) ? dtemp : 0;
            temp1 = (int)(dtemp * 100);
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                //   Voltage Thresold             
            return TamperThresholdBytes;
        }

        private List<byte> GetTamperThresholdLowVoltageBytes()
        {

            List<byte> TamperThresholdLVBytes = new List<byte>();
            int temp1 = 0;
            //TamperThresholdBytes.Add(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageDataType);
            //TamperThresholdBytes.Add(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageDataLength);         

            temp1 = Int32.TryParse(txtLVOPersistence.Text, out temp1) ? temp1 : 0;

            TamperThresholdLVBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdLVBytes.Add(Convert.ToByte(temp1 & 0x00FF));                //   Persistance TIME
            TamperThresholdLVBytes.Add(0x00); // reserved
            TamperThresholdLVBytes.Add(0x00);// reserved
            ///   
          

            double dtemp;
            dtemp = double.TryParse(txtLVOParam1.Text, out dtemp) ? dtemp : 0;
            temp1 = (int)(dtemp * 100);
            TamperThresholdLVBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdLVBytes.Add(Convert.ToByte(temp1 & 0x00FF));                //   Kva           
            return TamperThresholdLVBytes;
        }

        private List<byte> GetTamperThresholdOverLoadBytes()
        {

            List<byte> TamperThresholdOverLoadBytes = new List<byte>();
            int temp1 = 0;
            //TamperThresholdBytes.Add(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageDataType);
            //TamperThresholdBytes.Add(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageDataLength);         

            temp1 = Int32.TryParse(txtOverLoadBytesPersistance.Text, out temp1) ? temp1 : 0;

            TamperThresholdOverLoadBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdOverLoadBytes.Add(Convert.ToByte(temp1 & 0x00FF));                //   Persistance TIME
            TamperThresholdOverLoadBytes.Add(0x00); // reserved
            TamperThresholdOverLoadBytes.Add(0x00);// reserved
            ///   
            double dtemp;
            dtemp = double.TryParse(txtpower.Text, out dtemp) ? dtemp : 0;
            temp1 = (int)(dtemp * 100);
            TamperThresholdOverLoadBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdOverLoadBytes.Add(Convert.ToByte(temp1 & 0x00FF));                //   Kva           
            return TamperThresholdOverLoadBytes;
        }

        private List<byte> GetTamperThresholdOverCurrentBytes()
        {

            List<byte> TamperThresholdOverCurrentBytes = new List<byte>();
            int temp1 = 0;
            //TamperThresholdBytes.Add(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageDataType);
            //TamperThresholdBytes.Add(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageDataLength);         

            temp1 = Int32.TryParse(txtOCOPersistence.Text, out temp1) ? temp1 : 0;

            TamperThresholdOverCurrentBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdOverCurrentBytes.Add(Convert.ToByte(temp1 & 0x00FF));                //   Persistance TIME
            TamperThresholdOverCurrentBytes.Add(0x00); // reserved
            TamperThresholdOverCurrentBytes.Add(0x00);// reserved
            ///   
            double dtemp;
            dtemp = double.TryParse(txtOCOParam1.Text, out dtemp) ? dtemp : 0;
            temp1 = (int)(dtemp * 100);
            TamperThresholdOverCurrentBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdOverCurrentBytes.Add(Convert.ToByte(temp1 & 0x00FF));                //   Current           
            return TamperThresholdOverCurrentBytes;
        }

        private void DisplayTamperThreshold(byte[] receivedData)
        {
            try
            {
                byte resolutionbyte = receivedData[19];
                string getresolutionBitStrin = Convert.ToString(resolutionbyte, 2);
                getresolutionBitStrin = getresolutionBitStrin.PadLeft(8, '0');
                

                if (getresolutionBitStrin.Substring(1, 2) == "01") cmbReadoutDemandResolution.SelectedIndex = 0;
                else if (getresolutionBitStrin.Substring(1, 2) == "10") cmbReadoutDemandResolution.SelectedIndex = 1;

                if (getresolutionBitStrin.Substring(3, 5) == "01110") cmbEnergyRegResolution.SelectedIndex = 0;
                else if (getresolutionBitStrin.Substring(3, 5) == "01111") cmbEnergyRegResolution.SelectedIndex = 1;
                else if (getresolutionBitStrin.Substring(3, 5) == "10110") cmbEnergyRegResolution.SelectedIndex = 2;
                else if (getresolutionBitStrin.Substring(3, 5) == "10111") cmbEnergyRegResolution.SelectedIndex = 3;


            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }

        }

        private bool IsValidTamperThreshold()
        {
              
            decimal objDec;
            //if (chkOVOccurance.Checked)
            //{
                if (!decimal.TryParse(txtOVOPersistence.Text, out objDec)) return false;
                if (!decimal.TryParse(txtLVOPersistence.Text, out objDec)) return false;
            //}
            //if (chkLVOccurence.Checked)
            //{
                if (!decimal.TryParse(txtOverLoadBytesPersistance.Text, out objDec)) return false;
                if (!decimal.TryParse(txtOCOPersistence.Text, out objDec)) return false;
            //}
            //if (chkOLConfig.Checked)
            //{
                if (!decimal.TryParse(txtOVOParam1.Text, out objDec)) return false;
                if (!decimal.TryParse(txtLVOParam1.Text, out objDec)) return false;
            //}
            //if (chkOCOccurence.Checked)
            //{
                if (!decimal.TryParse(txtpower.Text, out objDec)) return false;
                if (!decimal.TryParse(txtOCOParam1.Text, out objDec)) return false;
            //}
            if (!TextValueLimitCheck(txtOVOPersistence, 3600, 60)) return false;
            if (!TextValueLimitCheck(txtLVOPersistence, 3600, 60)) return false;
            if (chkEventLog8.Checked)
            {
                if (!TextValueLimitCheck(txtOverLoadBytesPersistance, 3600, 60)) return false;
            }
            if (chkEventLog10.Checked)
            {
                if (!TextValueLimitCheck(txtOCOPersistence, 3600, 60)) return false;
            }

            
            if (!TextValueLimitCheck(txtOVOParam1, 350, 230)) return false;
            if (!TextValueLimitCheck(txtLVOParam1, 190, 120)) return false;
            if (chkEventLog8.Checked)
            {
                if (!TextValueLimitCheck(txtpower, 25, 2)) return false;
            }
            if (chkEventLog10.Checked)
            {
                if (!TextValueLimitCheck(txtOCOParam1, 100, 15)) return false;
            }
           
            return true;
        }

        private void txtOVOPersistence_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtOVOPersistence, 3600, 60, false);
        }

        private void txtLVOPersistence_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtLVOPersistence, 3600, 60, false);
        }

        private void txtOverLoadBytesPersistance_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtOverLoadBytesPersistance, 3600, 60, false);
        }

        private void txtOCOPersistence_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtOCOPersistence, 3600, 60, false);
        }

        private void txtOVOParam1_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtOVOParam1, 350, 300, true);
        }

        private void txtLVOParam1_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtLVOParam1, 190, 120, true);
        }

        private void txtpower_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtpower, 25, 2, true);
        }

        private void txtOCOParam1_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtOCOParam1, 100, 30, true);
        }

        private void txtOVOPersistence_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtOVOParam1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtLVOPersistence_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtLVOParam1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtOverLoadBytesPersistance_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtOCOPersistence_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtpower_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtOCOParam1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        #endregion

        #region EventLogand Alarm

        private void chkAllAlarm_CheckedChanged(object sender, EventArgs e)
        {
            ResetAlarmLog();
        }

        private void chkAllEventLog_CheckedChanged(object sender, EventArgs e)
        {
            ResetEventLog();
        }
        private void ResetEventLog()
        {
            int getitemIDX = 0;
            while (getitemIDX < lstEventLog.Length)
            {
                lstEventLog[getitemIDX++].Checked = chkAllEventLog.Checked;

                if (getitemIDX - 1 == 7 || getitemIDX - 1 == 9 || getitemIDX - 1 == 11 || getitemIDX - 1 == 12 || getitemIDX - 1 == 13 || getitemIDX - 1 == 14)
                {
                    lstEventLog[getitemIDX - 1].Checked = false;
                }
            }
        }
        private void ResetAlarmLog()
        {
            int getitemIDX = 0;
            while (getitemIDX < lstAlarm.Length)
            {
                lstAlarm[getitemIDX].Enabled = chkAllAlarm.Checked;
                lstAlarm[getitemIDX++].Checked = chkAllAlarm.Checked;
            }
        }
        private void SetCheckStatus(CheckBox chkSelectedBox)
        {
            int getitemIDX = 0;
            while (getitemIDX < lstAlarm.Length)
            {
                if (chkSelectedBox == lstAlarm[getitemIDX])
                {
                    if (chkSelectedBox.Checked) lstEventLog[getitemIDX].Checked = true;
                    break;
                }
                getitemIDX++;
            }
        }
        private void SetCheckStatusEnabled(CheckBox chkSelectedBox)
        {
            int getitemIDX = 0;
            while (getitemIDX < lstAlarm.Length)
            {
                if (chkSelectedBox == lstEventLog[getitemIDX])
                {
                    if (chkSelectedBox.Checked) { lstAlarm[getitemIDX].Enabled = false; } // true; }
                    else { lstAlarm[getitemIDX].Enabled = false; lstAlarm[getitemIDX].Checked = false; }
                    break;
                }
                getitemIDX++;
            }
        }

        private void chkAlarm1_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm1);
        }

        private void chkAlarm2_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm2);
        }

        private void chkAlarm3_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm3);
        }

        private void chkAlarm4_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm4);
        }

        private void chkAlarm5_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm5);
        }

        private void chkAlarm6_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm6);
        }

        private void chkAlarm7_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm7);
        }

        private void chkAlarm8_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm8);
        }

        private void chkAlarm9_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm9);
        }

        private void chkAlarm10_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm10);
        }

        private void chkAlarm11_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm11);
        }

        private void chkAlarm12_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm12);
        }

        private void chkAlarm13_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm13);
        }

        private void chkAlarm14_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm14);
        }
        private void chkAlarm15_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm15);
        }

        

        private void chkEventLog1_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog1);
        }

        private void chkEventLog2_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog2);
        }

        private void chkEventLog3_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog3);
        }

        private void chkEventLog4_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog4);
        }

        private void chkEventLog5_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog5);
        }

        private void chkEventLog6_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog6);
        }

        private void chkEventLog7_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog7);
        }

        private void chkEventLog8_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog8);
        }

        private void chkEventLog9_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog9);
        }

        private void chkEventLog10_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog10);
        }

        private void chkEventLog11_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog11);
        }

        private void chkEventLog12_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog12);
        }

        private void chkEventLog13_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog13);
        }

        private void chkEventLog14_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog14);
        }
        private void chkEventLog15_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog15);
        }

     
        

        #endregion

        private void frmConfiguration_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {                 
                string strFileName = AppDomain.CurrentDomain.BaseDirectory  + "128E150.cfg";               
                FileStream file1 = new FileStream(strFileName, FileMode.Create);
                StreamWriter wr1 = new StreamWriter(file1);
                string GetCommandValue = GetConfigurationCommandValue(true);
                string[] getTotalCommand = GetCommandValue.Split('\n');
                string dataValue = "<Info>," + "NV Map Code = 128E150DLMS-" + (getTotalCommand.Length).ToString("00") + ",</Info>";
                wr1.Write(dataValue + GetCommandValue);              
                wr1.Close();
                file1.Close();
                
            }
            catch (Exception)
            {

                //MessageBox.Show("Unable To Save Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        private void chkDispAutoScroll_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDispAutoScroll.Checked) this.tabConfigurations.SelectedTab = tabDisParaAutoScroll;
           
        }

        private void chkDispPushButton_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDispPushButton.Checked) this.tabConfigurations.SelectedTab = tabDisParaPushButton;
        }
        private void chkdispbatmode_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdispbatmode.Checked)
            {
                this.tabConfigurations.SelectedTab = dispbatmodtab;
                chkdispConfig.Checked = true;
                chkdispConfig.Enabled = false;
            }
            else if(!chkdispbatmode.Checked)
            {
                chkdispConfig.Enabled = true;
                chkdispConfig.Checked = false;
            
            }
        }

        private void chkdispConfig_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdispConfig.Checked) this.tabConfigurations.SelectedTab = tabdispConfig;
        }

        private void chkDispTamperConfig_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDispTamperConfig.Checked) this.tabConfigurations.SelectedTab = tabTamperConfig;
        }

        private void chkIP_CheckedChanged(object sender, EventArgs e)
        {
            if (chkIP.Checked) this.tabConfigurations.SelectedTab = tabIP;
        }

        private void chkSIP_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSIP.Checked) this.tabConfigurations.SelectedTab = tabSurveysip;
        }

        private void ChkBillingDateTimenCycle_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkBillingDateTimenCycle.Checked) this.tabConfigurations.SelectedTab = tabBillingDateTime;
            else { chkBillingCycle.Checked = false; chkBillingDatetime.Checked = false; }
        }        

        private void chkResolution_CheckedChanged(object sender, EventArgs e)
        {
            if (chkResolution.Checked) this.tabConfigurations.SelectedTab = tabResolution;
        }

        private void chklsobj_CheckedChanged(object sender, EventArgs e)
        {
            if (chklsobj.Checked) this.tabConfigurations.SelectedTab = tablsobject;
        }

       
 
        private void txtPersistanceEarthO_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtPersistanceMagnetO_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtPersistanceRevO_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtPersistancePoweroffO_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtPersistanceSingleWireO_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtPersistanceVoltageDistO_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtPersistanceEarthR_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtPersistanceMagnetR_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtPersistanceRevR_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtPersistancePoweroffR_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtPersistanceSingleWireR_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtPersistanceVoltageDistR_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtPersistanceEarthO_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtPersistanceEarthO, 35, 1, false);
            CheckTamperPersistanceTime();
        }

        private void txtPersistanceMagnetO_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtPersistanceMagnetO, 35, 0, false);
            CheckTamperPersistanceTime();
        }

        private void txtPersistanceRevO_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtPersistanceRevO, 35, 1, false);
            CheckTamperPersistanceTime();
        }

        private void txtPersistancePoweroffO_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtPersistancePoweroffO, 35, 0, false);
            CheckTamperPersistanceTime();
        }

        private void txtPersistanceSingleWireO_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtPersistanceSingleWireO, 35, 1, false);
            CheckTamperPersistanceTime();
        }

        private void txtPersistanceVoltageDistO_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtPersistanceVoltageDistO, 35, 1, false);
            CheckTamperPersistanceTime();
        }

        private void txtPersistanceEarthR_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtPersistanceEarthR, 35, 1, false);
            CheckTamperPersistanceTime();
        }

        private void txtPersistanceMagnetR_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtPersistanceMagnetR, 35, 0, false);
            CheckTamperPersistanceTime();
        }

        private void txtPersistanceRevR_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtPersistanceRevR, 35, 1, false);
            CheckTamperPersistanceTime();
        }

        private void txtPersistancePoweroffR_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtPersistancePoweroffR, 35, 0, false);
            CheckTamperPersistanceTime();
        }

        private void txtPersistanceSingleWireR_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtPersistanceSingleWireR, 35, 1, false);
            CheckTamperPersistanceTime();
        }

        private void txtPersistanceVoltageDistR_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtPersistanceVoltageDistR, 35, 1, false);
            CheckTamperPersistanceTime();
        }

        private void chkCaseTamperTimeout_CheckedChanged(object sender, EventArgs e)
        {
            cmbCaseTamperTimeout.Enabled = chkCaseTamperTimeout.Checked;
        }

        private void chkScrollLockMode_CheckedChanged(object sender, EventArgs e)
        {
            if (chkScrollLockMode.Checked) cmbScrollLockTimeout.Enabled = true;
            else { cmbScrollLockTimeout.Enabled = false; cmbScrollLockTimeout.Text = "3"; }
        }

        private void btnbatmode_move_Click(object sender, EventArgs e)
        {
            if (lstbatmode.SelectedItems.Count + lstbatmode_selected.Items.Count > 64)
            {
                MessageBox.Show("Maximum Selection Limit is Only 64 Parameter!!" + "\n" + "Your Current Selection is: " + (lstbatmode.SelectedItems.Count + lstbatmode_selected.Items.Count).ToString() + " Parameters \n", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            else
            {
                MoveItem(lstbatmode, lstbatmode_selected);
                lstbatmode_totsel.Text = "Total Selected:" + "\n          " + lstbatmode_selected.Items.Count.ToString();
            }

        }

        private void btnbatmode_moveall_Click(object sender, EventArgs e)
        {
            if (lstbatmode.Items.Count > 64)
            {
                MessageBox.Show("Maximum Selection Limit is Only 64 Parameter!!" + "\n" + "Your Current Selection is: " + (lstbatmode.SelectedItems.Count + lstbatmode_selected.Items.Count).ToString() + " Parameters \n", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }           
            else 
            {
                MoveAll(lstbatmode, lstbatmode_selected);
                lstbatmode_totsel.Text = "Total Selected:" + "\n          " + lstbatmode_selected.Items.Count.ToString();
  
            }

        }


           

        private void btnbatmode_remove_Click(object sender, EventArgs e)
        {
            RemoveItem(lstbatmode, lstbatmode_selected);
            lstbatmode_totsel.Text = "Total Selected:" + "\n          " + lstbatmode_selected.Items.Count.ToString();
        }

        private void btnbatmode_removeall_Click(object sender, EventArgs e)
        {
            lstbatmode_selected.Items.Clear();
            lstbatmode_totsel.Text = "Total Selected:" + "\n          " + lstbatmode_selected.Items.Count.ToString();
        }

        private void ASAutoScroll_CheckedChanged(object sender, EventArgs e)
        {
            lstbatmode_selected.Items.Clear();
            if (ASAutoScroll.Checked == true)
            {
                MoveAll(lstDisplatAutoSelected, lstbatmode_selected);
                lstbatmode_totsel.Text = "Total Selected:" + "\n          " + lstbatmode_selected.Items.Count.ToString();
            }

        }

        private void ASPushButton_CheckedChanged(object sender, EventArgs e)
        {
            lstbatmode_selected.Items.Clear();
            if (ASPushButton.Checked == true)
            {
                MoveAll(lstDisplayPushSelected, lstbatmode_selected);
                lstbatmode_totsel.Text = "Total Selected:" + "\n          " + lstbatmode_selected.Items.Count.ToString();
            }

        }

        private void chkall_CheckedChanged(object sender, EventArgs e)
        {
            Control.ControlCollection[] objselectedOption = {this.grpLSall.Controls, this.grpLSALLByte2.Controls};
            string[] netControls =  new string[] { "chkkwhexp", "chkkvahexp", "chkRecLeadEnergyExport", "chkRecLagEnergyExport", "chkRecLeadEnergyImport", "chkRecLagEnergyImport"};
            foreach (Control.ControlCollection collection in objselectedOption)
            {
                foreach (Control C in collection)
                {
                    try
                    {
                        if (C.Name.Equals("chkdt") || (!chkLSObjectNet.Checked && netControls.Any(s => C.Name.Equals(s))))
                        {
                        }
                        else
                        {
                            ((CheckBox)C).Checked = chkLSobjectAll.Checked;
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }
        }
       // void CheckUncheckListLSObjectAllItems(bool chkStatus)
       // {
       //     for (int listitemindex = 0; listitemindex < lstChkLSObject.Items.Count; listitemindex++)
       //     {
       //         lstChkLSObject.SetItemChecked(listitemindex, chkStatus);
       //     }
       // }

        private void lstChkLSObject_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.CurrentValue == CheckState.Indeterminate)
            {
                e.NewValue = e.CurrentValue;
            } 
        }

        private void PBlsYes_Click(object sender, EventArgs e)
        {

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            
            if (radioButton5.Checked)
            {
                groupBox37.Enabled = false;
  
            }
            if (radioButton4.Checked)
            {
                groupBox37.Enabled = true;
               
            }
        }

        private void chkLSObjectNet_CheckedChanged(object sender, EventArgs e)
        {
            chkkwhexp.Enabled = chkLSObjectNet.Checked;
            chkkvahexp.Enabled = chkLSObjectNet.Checked;
            chkRecLeadEnergyExport.Enabled = chkLSObjectNet.Checked;
            chkRecLagEnergyExport.Enabled = chkLSObjectNet.Checked;
            chkRecLeadEnergyImport.Enabled = chkLSObjectNet.Checked;
            chkRecLagEnergyImport.Enabled = chkLSObjectNet.Checked;
            if (!chkLSObjectNet.Checked)
            {
                chkkwhexp.Checked = false;
                chkkvahexp.Checked = false;
                chkRecLeadEnergyExport.Checked = false;
                chkRecLagEnergyExport.Checked = false;
                chkRecLeadEnergyImport.Checked = false;
                chkRecLagEnergyImport.Checked = false;
            }
        }

      
       

      

       

       
        

       
     

     

      

       

       
    }
}
