using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Utilities;
using System.Collections;
using ApplicationInterface;
namespace APP_3Phase
{
    public partial class frmConfiguration : Form
    {
        
        enum BILLCYCLE
        {
            EVERYMONTH = 0,
            ODDMONTH = 1,
            EVENMONTH=2,
        };

        #region Tamper Event Log Decleration

        public enum LSOBJECTBIT
        {
            LS_R_Ph_CURR_INDEX = 0,
            LS_Y_Ph_CURR_INDEX= 1,
            LS_B_Ph_CURR_INDEX= 2,
            LS_R_Ph_VOLT_INDEX= 3,
            LS_Y_Ph_VOLT_INDEX= 4,
            LS_B_Ph_VOLT_INDEX= 5,
            LS_BLOCK_KWH_INDEX= 6,
            LS_BLOCK_EX_KWH_INDEX= 7,
            LS_BLOCK_KVARH_Q1_INDEX= 8,
            LS_BLOCK_KVARH_Q2_INDEX= 9,
            LS_BLOCK_KVARH_Q3_INDEX= 10,
            LS_BLOCK_KVARH_Q4_INDEX= 11,
            LS_BLOCK_KVAH_INDEX= 12,
            LS_BLOCK_EX_KVAH_INDEX= 13,
            LS_BLOCK_RPH_KWH_INDEX= 14,
            LS_BLOCK_YPH_KWH_INDEX= 15,
            LS_BLOCK_BPH_KWH_INDEX= 16,
            LS_AVG_FREQUENCY_INDEX= 17,
            LS_TAMPER_FLAG= 18,
            LS_TOTAL_CURR_INDEX= 19,
            LS_AVG_NEU_CURR_INDEX= 20,
            LS_THDV_RPH_PEAK_INDEX= 21,
            LS_THDV_YPH_PEAK_INDEX= 22,
            LS_THDV_BPH_PEAK_INDEX= 23,
            LS_THDI_RPH_PEAK_INDEX= 24,
            LS_THDI_YPH_PEAK_INDEX= 25,
            LS_THDI_BPH_PEAK_INDEX= 26,
            LS_AVG_TEMPERATURE_INDEX= 27,
            LS_AVG_3PH_VOLT_INDEX= 28,
            LS_AVG_RPH_PF_INDEX= 29,
            LS_AVG_YPH_PF_INDEX= 30,
            LS_AVG_BPH_PF_INDEX= 31,
            LS_AVG_TOTAL_PF_INDEX= 32,

        }

        public enum EVENTLOGBIT
        {
            Phase_Miss = 0,
            Volt_Unbalance = 1,
            Over_Voltage = 2,
            Low_Voltage = 3,
            CT_Reverse = 4,
            CT_Open = 5,
            CT_Bypass = 6,
            Over_Current = 7,
            Current_Unbalance = 8,
            PowerOnOFF = 9,
            Magnet = 10,
            ND = 11,
            Low_PF = 12,
            OverLoad = 13,
            HighNeutralCurr = 14,
            Comms_Remove = 15,
            C_Open = 16,
            TempratureRise = 17,
            DIDO = 18,
            Connect_DisConn = 19,
            AbnormalFrequency = 20,
            RelayMF = 21,
            Bad_RTC = 22,
            Invalid_Phase_Association = 23,
            
        }

        public enum LOADCONTROLBIT
        {
           // BIT 7: Over Current BIT 12: Low PF     BIT 13: OverLoad
            Over_Current = 7,
            Low_PF = 12,
            OverLoad = 13,
        }

        public enum ESWFBIT
        {
            R_Phase_Voltage_missing_Occurrence_Restoration = 0,
            Y_Phase_Voltage_missing_Occurrence_Restoration = 1,
            B_Phase_Voltage_missing_Occurrence_Restoration = 2,
            Over_Voltage_Occurrence_Restoration = 3,
            Low_Voltage_Occurrence_Restoration = 4,
            Voltage_unbalance_Occurrence_Restoration = 5,
            Current_Reverse_Occurrence_Restoration_and_R_Phase_Current_reverse_Occurrence_Restoration  = 6,
            Y_Phase_Current_reverse_Occurrence_Restoration  = 7,
            B_Phase_Current_reverse_Occurrence_Restoration  = 8,
            Current_unbalance_Occurrence_Restoration  = 9,
            Current_bypass_Occurrence_Restoration  = 10,
            Over_Current_Occurrence_Restoration  = 11,
            Very_Low_PF_Occurrence_Restoration  = 12,
            //Reserved_for_future_use = 13_50,
            Earth_Loading_Occurrence_Restoration  = 51,
            //Reserved_for_future_use = 52-80,
            Magnet_Tamper_Occurrence_Restoration = 81,
            Neutral_Disturbance_Occurrence_Restoration =82,
            Meter_Cover_Open =83,
            Relay_Disconnected_Relay_Connected =84,
            Last_Gasp_Occurance =85,
            First_Breath_Restoration = 86,
            Increment_in_billing_Counter_Manual_MRI_reset = 87,
            Invalid_Phase_Association = 108,
            //Reserved_for_future_use  = 88-111,
            Current_Mis_match_Occurrence_Restoration = 112,
            High_Neutral_current_Occurrence_Restoration= 113,
            Digital_Output_Operation= 114,
            Digital_Input_1_Set_Reset= 115,
            Digital_Input_2_Set_Reset= 116,
            Digital_Input_3_Set_Reset= 117,
            Digital_Input_4_Set_Reset= 118,
            Digital_Input_5_Set_Reset= 119,
            Temperature_Rise_Occurrence_Restoration= 120,
            Over_Load_Occurrence_Restoration= 121,
            Abnormal_frequency_Tamper_Occurance_Restoration= 122,
            Single_Wire_Occurrence_Restoration= 123,
            Plug_in_Communication_module_removal_Occurrence_Restoration= 124,
            R_Phase_Current_Open_Occurrence_Restoration= 125,
            Y_Phase_Current_Open_Occurrence_Restoration= 126,
            B_Phase_Current_Open_Occurrence_Restoration= 127,
        }

        #endregion

        TextBox[] texobjLoadControl;
        Control[] mycontrol;
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        int objint;       
        ListBox lstAll;
        ListBox lstSelected;
        Label lblselecteditems;
        string xmlParaListTable = "";
        bool IsAbort = false;
        string opencfgFilePath = "";
        UInt32 LoadLimitMax = 71999999;//7200000
        public frmConfiguration(string openFilePath)
        {
            InitializeComponent();
            opencfgFilePath = openFilePath;
            lblLoadLimit.Text = "* Valid Range (0-" + LoadLimitMax.ToString() + ")";
        }

        private void ProgrammingMeterParams_Load(object sender, EventArgs e)
        {

            mycontrol = new Control[] { cmboverload, cmbovercurrent, cmbLowPFLoadControl, txttimeintervalbwRetry, txtMaxRetryinaCycle, txtthresoldRetryForNextConnect, txtmaxRetryCycleCount, txtRelayReconnectiontime };
            texobjLoadControl = new TextBox[] { txttimeintervalbwRetry, txtmaxRetryCycleCount, txtthresoldRetryForNextConnect, txtMaxRetryinaCycle };
            Application.DoEvents();
            for (int i = 1; i <= 28; i++) cmbBoxBillingDate.Items.Add(i);
            for (int i = 0; i <= 23; i++) cmbBoxBillingHour.Items.Add(i);
            for (int i = 0; i <= 59; i++) cmbBoxBillingMinute.Items.Add(i);
            LoadDisplayParameters();
            chkBoxAutoScrollTime.Checked = false;
            //for (int yrcnt = 2010; yrcnt <= 2050; yrcnt++) cmbManufactureYear.Items.Add(yrcnt.ToString());
            //cmbManufactureYear.SelectedIndex = 3;
            tabControlDisplayParams.SelectedIndex = 0;
            lstAll = lstDisplayPushAll;
            lstSelected = lstDisplayPushSelected;
            lblselecteditems = lblPushParaTotalSelected;
                
            //-------------Load File----------------------------
            chkSelectALLConfigOption.Checked = false;
            ResetConfiguration();
            if (opencfgFilePath == "") opencfgFilePath = Application.StartupPath + @"\E450.cfh";
            if (opencfgFilePath == "NEW") NewConfiguration();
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
                    MessageBox.Show("Select Atleast One Option from Configuration options To Execute!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                if (TVEConfigurations.Nodes["NodeTamperThreshold"].Checked)
                {
                    
                    if (!IsAnyTamperThresholdOptionSelected())
                    {
                        this.tabConfigurations.SelectedTab = tabTamperThreshold;
                        MessageBox.Show("Select Atleast One Option from Tamper Threshold Option Configuration To Execute!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }
                    

                }
                 
                
                if (!IsValidReadConfiguration()) return;
                if (TVEConfigurations.Nodes["NodeIntegrationPeriod"].Checked) { if (!IsValidIPSelection()) return; }
                if (TVEConfigurations.Nodes["NodePortConfigurations"].Checked) { if (!IsValidatedRS485()) return; }
                
                if (TVEConfigurations.Nodes["NodeESWFConfiguration"].Checked) CheckUncheckListESWFAllItems(false);
                if (TVEConfigurations.Nodes["NodeEventLog"].Checked) CheckUncheckListEventLogAllItems(false);
                if (TVEConfigurations.Nodes["NodeLSCaptureObject"].Checked) CheckUncheckListLSObjectAllItems(false);
                ResetStatusScreen();
                ControlsStatus(false);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
              
                for (int nodeCount = 0; nodeCount < TVEConfigurations.Nodes.Count; nodeCount++)
                {
                    if (TVEConfigurations.Nodes[nodeCount].Checked)
                    {
                        string nodeDescription = TVEConfigurations.Nodes[nodeCount].Name;
                        switch (nodeDescription)
                        {
                            case "NodeHDLCTimeOut":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading HDLC Time Out ...", false);
                                Application.DoEvents();
                                if (ReadHDLCTIMEOUT()) { HDLCTimeoutYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { HDLCTimeoutYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                             case "NodekVAhSelection":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading kVAh Selection...", false);
                                Application.DoEvents();
                                if (ReadKVAHSelection()) { kVAhSelectionYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { kVAhSelectionYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                             case "NodeResolution":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Resolution Configuration...", false);
                                Application.DoEvents();
                                if (ReadResolution()) { ResolutionYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { ResolutionYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeBillingDateTime":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Billing Date and Time ...", false);
                                Application.DoEvents();
                                if (ReadBillingDatetimeandCycle()) { BillingDateTimeYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { BillingDateTimeYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeMDResetLockoutTime":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading MD Reset Lockout time ...", false);
                                Application.DoEvents();
                                if (ReadMDResetLockoutTime()) { MDRestLockOutYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { MDRestLockOutYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                           case "NodeLSCapturePeriod":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading LS Capture Period ...", false);
                                Application.DoEvents();
                                if (ReadLSCapturePeriod()) { LSCapturePeriodYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { LSCapturePeriodYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                           case "NodeLSCaptureObject":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading LS Capture Object ...", false);
                                Application.DoEvents();
                                if (ReadLSCaptureobject()) { LSCaptureobjecYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { LSCaptureobjecYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                           case "NodeIntegrationPeriod":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Demand IP...", false);
                                Application.DoEvents();
                                if (ReadIntegrationPeriod()) { IPYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { IPYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                           case "NodeDisplayPushButton":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Push Button Display Parameters...", false);
                                Application.DoEvents();
                                if (ReadPushButtonDisplayParameters()) { DispPushButtonYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { DispPushButtonYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeDisplayAutoScroll":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading AutoScroll Display Parameters...", false);
                                Application.DoEvents();
                                if (ReadAutoScrollDisplayParameters()) { DispAutoScrollYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { DispAutoScrollYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                        case "NodeDisplayHR":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading High Resolution Display Parameters...", false);
                                Application.DoEvents();
                                if (ReadDispllayHR()) { dispHRYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { dispHRYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                        case "NodeDisplayTimeouts":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Display Timeout Configuration...", false);
                                Application.DoEvents();
                                if (ReadDisplayTimeout()) { DisplayTimeoutYES.Image = APP_3Phase.Properties.Resources.Tick_View; DisplayTimeoutYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { DisplayTimeoutYES.Image = APP_3Phase.Properties.Resources.Cancel_View; DisplayTimeoutYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                        case "NodeTamperCompartment":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Tamper Compartment Configuration ...", false);
                                Application.DoEvents();
                                if (ReadTamperCompartment()) TampercompartmentYES.Image = APP_3Phase.Properties.Resources.Tick_View;
                                else TampercompartmentYES.Image = APP_3Phase.Properties.Resources.Cancel_View;    
                                break;
                        case "NodeTamperThreshold":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Tamper Threshold Configuration ...", false);
                                Application.DoEvents();
                                if (ReadIndividualTamperThreshold()) { TamperThresholdYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { TamperThresholdYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                        case "NodeBillingsonLCD":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading No. of Billing On LCD Configuration...", false);
                                Application.DoEvents();
                                if (ReadBillingonLCD()) { NoofBillingOnLCDYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { NoofBillingOnLCDYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                        case "NodeManufacturingYears":
                                //if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                //objLI.DisplayStatusMsg("Reading Manufacture Year ...", false);
                                //Application.DoEvents();
                                //if (ReadManufactureYear()) { ManufactureYearYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                //else { ManufactureYearYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                        case "NodeLoadControl":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Load Control...", false);
                                Application.DoEvents();
                                if (ReadLoadControl()) { PBLoadControlYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBLoadControlYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                       case "NodeEventLog":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Event/Alarm Log Control...", false);
                                Application.DoEvents();
                                if (ReadEventLog()) { PBEventLogYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBEventLogYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                        case "NodeARM":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading ARM Button Status...", false);
                                Application.DoEvents();
                                if (ReadARM()) { PBARMYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBARMYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                        case "NodePortConfigurations":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading RS485 Device Address...", false);
                                Application.DoEvents();
                                if (ReadPortConfiguration()) { PBRS485YES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBRS485YES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                        case "NodeMeteringMode":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Metering mode Configuration...", false);
                                Application.DoEvents();
                                if (ReadMeteringModeConfiguration()) { PBMeteringModeYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBMeteringModeYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                        case "NodeESWFConfiguration":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading ESWF Configuration...", false);
                                Application.DoEvents();
                                if (ReadESWFConfiguration()) { PBESWFYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBESWFYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                        case "NodeLoadLimit":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Load Limit Value kW Configuration...", false);
                                Application.DoEvents();
                                if (ReadLoadLimitConfiguration()) { PBLoadLimitYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBLoadLimitYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                       case "NodePaymentMode":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Payment Mode Configuration...", false);
                                Application.DoEvents();
                                if (ReadPaymentModeConfiguration()) { PBPaymentMode.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBPaymentMode.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                        case "NodeDisConnectOnMagnet":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Discinnect on Magnet...", false);
                                Application.DoEvents();
                                if (ReadDisconnectonMagnet()) { PBDisconnectonMagnetYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBDisconnectonMagnetYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                        case "NodeMultiplyingFactor":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Multiplying Factor...", false);
                                Application.DoEvents();
                                if (ReadMultiplyingFactor()) { PBMF.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBMF.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                        case "NodeFactoryConfig":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Factory Configurability Parameters...", false);
                                Application.DoEvents();
                                if (ReadFactoryConfigurability()) { PBFactoryConfigurability.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                                else { PBFactoryConfigurability.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                                break;

                        case "NodeFSLock":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading FS Mode Lock/Unlock...", false);
                                Application.DoEvents();
                                if (ReadFSLockUnlock()) { PBFSLock.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBFSLock.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;

                                
                        }
                    }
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
            IsAbort = false;
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            objLI.DisplayStatusMsg("", false);
            ResetStatusScreen();
            if (!IsValidConfigurations()) return;
            if (TVEConfigurations.Nodes["NodePortConfigurations"].Checked) { if (!IsValidatedRS485()) return; }
            if (TVEConfigurations.Nodes["NodeTamperCompartment"].Checked) { if (!IsValidTamperCompartment()) return; }

            ControlsStatus(false);
            Application.DoEvents();

            try
            {
                
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;

                for (int nodeCount = 0; nodeCount < TVEConfigurations.Nodes.Count; nodeCount++)
                {
                    if (TVEConfigurations.Nodes[nodeCount].Checked)
                    {
                        string nodeDescription = TVEConfigurations.Nodes[nodeCount].Name;
                        switch (nodeDescription)
                        {
                            case "NodeHDLCTimeOut":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing HDLC TimeOut...", false);
                                Application.DoEvents();
                                if (WriteHDLCTIMEOUT()) { HDLCTimeoutYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { HDLCTimeoutYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodekVAhSelection":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing kVAH Selection Parameters...", false);
                                Application.DoEvents();
                                if (WriteKVAHSelection()) { kVAhSelectionYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { kVAhSelectionYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeResolution":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing Resolution Configuration...", false);
                                Application.DoEvents();
                                if (WriteResolution()) { ResolutionYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { ResolutionYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeBillingDateTime":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing Billing Date & Time...", false);
                                Application.DoEvents();
                                if (WriteBillingDatetimeandCycle()) { BillingDateTimeYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { BillingDateTimeYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeMDResetLockoutTime":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing MD Reset Lockout time...", false);
                                Application.DoEvents();
                                if (WriteMDResetLockoutTime()) { MDRestLockOutYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { MDRestLockOutYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeLSCapturePeriod":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing LS Capture Period...", false);
                                Application.DoEvents();
                                if (WriteLSCapturePeriod()) { LSCapturePeriodYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { LSCapturePeriodYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeLSCaptureObject":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing LS Capture Object...", false);
                                Application.DoEvents();
                                if (WriteLSCaptureobject()) { LSCaptureobjecYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { LSCaptureobjecYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeIntegrationPeriod":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing Demand IP ...", false);
                                Application.DoEvents();
                                if (WriteIntegrationPeriod()) { IPYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { IPYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeDisplayPushButton":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing Push Button Display Parameters...", false);
                                Application.DoEvents();
                                if (WritePushButtonDisplayParameters()) { DispPushButtonYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { DispPushButtonYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeDisplayAutoScroll":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing AutoScroll Display Parameters...", false);
                                Application.DoEvents();
                                if (WriteAutoScrollDisplayParameters()) { DispAutoScrollYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { DispAutoScrollYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeDisplayHR":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing HR Display Parameters...", false);
                                Application.DoEvents();
                                if (WriteHRDisplayParameters()) { dispHRYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { dispHRYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeDisplayTimeouts":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing Display Timeout Configuration...", false);
                                Application.DoEvents();
                                if (WriteDisplayTimeout()) { DisplayTimeoutYES.Image = APP_3Phase.Properties.Resources.Tick_View;  }
                                else { DisplayTimeoutYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeTamperCompartment":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting Tamper Compartment Configuration...", false);
                                Application.DoEvents();
                                if (WriteTamperCompartment()) { TampercompartmentYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { TampercompartmentYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeTamperThreshold":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting Tamper Threshold Configuration...", false);
                                Application.DoEvents();
                                if (WriteIndividualTamperThreshold()) { TamperThresholdYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { TamperThresholdYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeBillingsonLCD":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting No. of Billing On LCD Configuration...", false);
                                Application.DoEvents();
                                if (WriteBillingonLCD()) { NoofBillingOnLCDYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { NoofBillingOnLCDYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeManufacturingYears":
                                //if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                //objLI.DisplayStatusMsg("Writing Manufacture Year Configuration...", false);
                                //Application.DoEvents();
                                //if (WriteManufactureYear()) { ManufactureYearYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                //else { ManufactureYearYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeLoadControl":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("writing Load Control...", false);
                                Application.DoEvents();
                                if (WriteLoadControl()) { PBLoadControlYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBLoadControlYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeEventLog":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("writing Event/Alarm Log...", false);
                                Application.DoEvents();
                                if (WriteEventLog()) { PBEventLogYes.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBEventLogYes.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeARM":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting ARM Button Status...", false);
                                Application.DoEvents();
                                if (WriteARM()) { PBARMYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBARMYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodePortConfigurations":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting Port Configurations...", false);
                                Application.DoEvents();
                                if (WritePortConfigurations()) { PBRS485YES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBRS485YES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeMeteringMode":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting Metering mode Configuration...", false);
                                Application.DoEvents();
                                if (WriteMeteringModeConfiguration()) { PBMeteringModeYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBMeteringModeYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeESWFConfiguration":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting ESWF Configuration...", false);
                                Application.DoEvents();
                                if (WriteESWFConfiguration()) { PBESWFYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBESWFYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeLoadLimit":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting Load Limit Value kW Configuration...", false);
                                Application.DoEvents();
                                if (WriteLoadLimitConfiguration()) { PBLoadLimitYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBLoadLimitYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodePaymentMode":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting Payment Mode Configuration...", false);
                                Application.DoEvents();
                                if (WritePaymentModeConfiguration()) { PBPaymentMode.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBPaymentMode.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeDisConnectOnMagnet":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting Discinnect on Magnet...", false);
                                Application.DoEvents();
                                if (WriteDisconnectonMagnet()) { PBDisconnectonMagnetYES.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBDisconnectonMagnetYES.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeMultiplyingFactor":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting Multiplying Factor...", false);
                                Application.DoEvents();
                                if (WriteMultiplyingFactor()) { PBMF.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBMF.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeFactoryConfig":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting Factory Configurability Parameters...", false);
                                Application.DoEvents();
                                if (WriteFactoryConfigurability()) { PBFactoryConfigurability.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                                else { PBFactoryConfigurability.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                                break;

                            case "NodeFSLock":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting FS Mode Locking...", false);
                                Application.DoEvents();
                                if (WriteFSModeLock()) { PBFSLock.Image = APP_3Phase.Properties.Resources.Tick_View; }
                                else { PBFSLock.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                                break;
                        }
                    }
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

        private void lblSave_Click(object sender, EventArgs e)
        {

            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                if (!IsValidConfigurations()) return;
                if (!IsAnyOptionSelected())
                {
                    MessageBox.Show("Select Atleast One Option from Configuration options To Execute!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return;
                }               
                String strFileName;
                SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
                SaveFileDialog1.Filter = "CFG Files (*.cfh)|*.cfh|All Files (*.*)|*.*";
                SaveFileDialog1.FileName = "SM310_" + System.DateTime.Now.ToString("ddMMHHmmss");
                DialogResult result = SaveFileDialog1.ShowDialog();

                if (result != DialogResult.OK) return;
                strFileName = SaveFileDialog1.FileName;

                FileStream file1 = new FileStream(strFileName, FileMode.Create);
                StreamWriter wr1 = new StreamWriter(file1);

                string GetCommandValue = GetConfigurationCommandValue(false);
                string[] getTotalCommand = GetCommandValue.Split('\n');
                string dataValue = "<Info>," + "NV Map Code = E450-" + (getTotalCommand.Length).ToString("00") + ",</Info>";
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

        private void lblReset_Click(object sender, EventArgs e)
        {
            AppSettings objappSettings = new AppSettings();
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            chkSelectALLConfigOption.Checked = false;
            ResetStatusScreen();
            ResetConfiguration();
            string path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ObjectFile_DefaultConfig;
            if (!DisplayFillConfigData(path)) return;
            objLI.DisplayStatusMsg("Configuration Reset Successfully !", false);
        }

        private void lblNew_Click(object sender, EventArgs e)
        {
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            NewConfiguration();
            objLI.DisplayStatusMsg("Configuration Refresh Successfully !", false);
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ResetStatusScreen()
        {             
                HDLCTimeoutYes.Image = null; 
                kVAhSelectionYes.Image = null;                 
                               
                ResolutionYes.Image = null;                 
                BillingDateTimeYes.Image = null;                
                MDRestLockOutYes.Image = null;                 
                LSCapturePeriodYes.Image = null;                 
                LSCaptureobjecYes.Image = null;                 
                IPYes.Image = null;
                DispPushButtonYes.Image = null;                
                DispAutoScrollYES.Image = null;                
                dispHRYES.Image = null;
                DisplayTimeoutYES.Image = null; 
                TampercompartmentYES.Image = null;                 
                TamperThresholdYES.Image = null;
                NoofBillingOnLCDYES.Image = null; 
                //ManufactureYearYES.Image = null;
                PBLoadControlYes.Image = null;
                DisplayTimeoutYES.Image = null;            
                PBEventLogYes.Image = null;
                PBARMYES.Image = null;
                PBRS485YES.Image = null;
                PBDisconnectonMagnetYES.Image = null;
                PBFactoryConfigurability.Image = null;
                PBMeteringModeYES.Image = null;
                PBESWFYES.Image = null;
                PBLoadControlYes.Image = null;
                PBLoadLimitYES.Image = null;
                PBPaymentMode.Image = null;
                PBMF.Image = null;
                PBFSLock.Image = null;
                PBPCPortType.Image = null;
                PBPCDeviceAddress.Image = null;
                PBPCRJPortLock.Image = null;
                PBPCOticalPortLock.Image = null;
        }      

        private void chkSelectALLConfigOption_CheckedChanged(object sender, EventArgs e)
        {
            foreach (TreeNode node in TVEConfigurations.Nodes)
            {
                node.Checked = chkSelectALLConfigOption.Checked;
            }
         }
        
        private void ResetConfiguration()
        {
            try
            {
                //--------------------HDLC Frame time Out-------------------
                txtInterFrameTimeout.Text = "500";
                txtInactivityTimeout.Text = "70";
                //-------------------------------kVAh Selection-------------
                chkKVAhStandard.Checked = true;
                //--------------------CT/PT Ratio--------------------------
                 
                //-------------------Resolution-------------------------
                rdBtnSixdigits.Checked = true;
                rdBtnMDResTwoDecimalPlace.Checked = true;
                rdBtnHighResolutionEnable.Checked = true;
                //-------------------------Billing Date & Time---------
                cmbBoxBillingDate.SelectedIndex = 0;
                cmbBoxBillingHour.SelectedIndex = 0;
                cmbBoxBillingMinute.SelectedIndex = 0;
                 
                //-------------------------MD Lockout Time---------------
                txtLockoutTime.Text = "9600";
                //-----------------------LS Capture Period--------------
                cmbLSCapturePeriod.SelectedIndex = 0;
                //----------------------LS object Capture & Period--------------
                LoadDisplayParameters();
                
                //---------------------------Integration Period--------------------------------
                chkBlockIP.Checked = false;
                cmbIntegrationPeriod.SelectedIndex = 0;
                chkDemandMethod.Checked = false;
                cmbIntegrationPeriodMain.SelectedIndex = 0;
                cmbIntegrationPeriodSub.SelectedIndex = 0;
                //------------------------Display Parameters----------------------------------
                //--N/A
                tabControlDisplayParams.SelectedIndex = 0;
                DisplayParamsTabSelection();
                lstSelected.Items.Clear();
                lblselecteditems.Text="";
                tabControlDisplayParams.SelectedIndex = 1;
                DisplayParamsTabSelection();
                lstSelected.Items.Clear();
                lblselecteditems.Text = "";
                tabControlDisplayParams.SelectedIndex = 2;
                DisplayParamsTabSelection();
                lstSelected.Items.Clear();
                lblselecteditems.Text = "";
                //-----------------------Display Timeout---------------------------------------
                txtScrollTime.Text = "1";
                txtBoxPushTimeout.Text = "1";
                txtBoxBattDisplTime.Text = "60";
                chkBoxAutoScrollTime.Checked = true;
                txtBoxAutoScrollTime.Text = "1";
                txtkwhtimeout.Text = "1";
                              
              //-------------------------Tamper Compartment--------------------------
                txtBoxCompartment1.Text = "100";
                txtBoxCompartment2.Text = "100";
                txtBoxCompartment3.Text = "100";
                txtBoxCompartment4.Text = "100";
                txtBoxCompartment5.Text = "100";
                txtBoxCompartment6.Text = "5";
                txtBoxCompartment8.Text = "50";
                txtBoxCompartment9.Text = "100";
                rdConnectDisconnectCompartment.Checked = true;
                txtBoxCompartment7.Text = "100";

                //------------------------Tamper Threshold----------------------
                ResetMagnetThreshould();//Load Controls default value

                //----------------------------No of billing on LCD--------------
                txtNumberofbillinginAutoScroll.Text = "12";
                txtNumberofbillinginPushMode.Text = "12";
                //---------------------------Mfg Years----------------------------
                //cmbManufactureYear.Text = String.Format("{0:yyyy}", DateTime.Now);

               
                ResetLoadControlParam();
                DisplayTimeoutYES.Image = null;                
                cmbARMButton.SelectedIndex = 1;
                txtRS485DeviceAddress.Text = StaticConstantsCommon.RS485DeviceAddressDefault.ToString();
                cmbDisconnectonMagnet.SelectedIndex = 1;
                cmbmetertype.SelectedIndex = 0;
                cmbRJPortConfig.SelectedIndex = 0;
                cmbopticalPortConfig.SelectedIndex = 0;
               
                chkmeterPorttype.Checked = false;
                chkRJPortConfig.Checked = false;
                chkopticalPortConfig.Checked = false;
                chkmeterPorttype.Checked = false;
                chkrs485address.Checked = false;

                chkCTRation.Checked = false;
                chkPTRatio.Checked = false;
                cmbMeteringMode.SelectedIndex = 0x00;

                txtLoadLimitValue.Text = "4000000";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NewConfiguration()
        {
            try
            {
                //--------------------HDLC Frame time Out-------------------
                txtInterFrameTimeout.Text = "";
                txtInactivityTimeout.Text = "";
                //-------------------------------kVAh Selection-------------
                chkKVAhStandard.Checked = true;
                //--------------------CT/PT Ratio--------------------------
                 
                //-------------------Resolution-------------------------
                rdBtnSixdigits.Checked = true;
                rdBtnMDResTwoDecimalPlace.Checked = true;
                rdBtnHighResolutionEnable.Checked = true;
                //-------------------------Billing Date & Time---------
               
                cmbBoxBillingDate.SelectedIndex = 0;
                cmbBoxBillingHour.SelectedIndex = 0;
                cmbBoxBillingMinute.SelectedIndex = 0;
                //-------------------------MD Lockout Time---------------
                txtLockoutTime.Text = "";
                //----------------------LS object Capture--------------
                LoadDisplayParameters();
                //---------------------------Integration Period--------------------------------
                chkBlockIP.Checked = true;
                cmbIntegrationPeriod.SelectedIndex = 0;
                chkDemandMethod.Checked = true;
                cmbIntegrationPeriodMain.SelectedIndex = 0;
                cmbIntegrationPeriodSub.SelectedIndex = 0;
                //------------------------Display Parameters----------------------------------
                tabControlDisplayParams.SelectedIndex = 0;
                DisplayParamsTabSelection();
                lstSelected.Items.Clear();
                lblselecteditems.Text = "";
                tabControlDisplayParams.SelectedIndex = 1;
                DisplayParamsTabSelection();
                lstSelected.Items.Clear();
                lblselecteditems.Text = "";
                tabControlDisplayParams.SelectedIndex = 2;
                DisplayParamsTabSelection();
                lstSelected.Items.Clear();
                lblselecteditems.Text = "";
                //-----------------------Display Timeout---------------------------------------
                txtScrollTime.Text = "";
                txtBoxPushTimeout.Text = "";
                txtBoxBattDisplTime.Text = "";
                chkBoxAutoScrollTime.Checked = false;
                txtBoxAutoScrollTime.Text = "";
                txtkwhtimeout.Text = "1";
               //-------------------------Tamper Compartment--------------------------
                txtBoxCompartment1.Text = "";
                txtBoxCompartment2.Text = "";
                txtBoxCompartment3.Text = "";
                txtBoxCompartment4.Text = "";
                txtBoxCompartment5.Text = "";
                txtBoxCompartment6.Text = "";
                txtBoxCompartment8.Text = "";
                txtBoxCompartment9.Text = "";
                txtBoxCompartment7.Text = "";

                //------------------------Tamper Threshold----------------------
                ClearMagnetThreshould();

                //----------------------------No of billing on LCD--------------
                txtNumberofbillinginAutoScroll.Text = "";
                txtNumberofbillinginPushMode.Text = "";
                //---------------------------Mfg Years----------------------------
                //cmbManufactureYear.Text = String.Format("{0:yyyy}", DateTime.Now);
                //-------------------TOU Price Slab-------------
                txtRS485DeviceAddress.Text = "";

                chkrs485address.Checked = true;
                chkmeterPorttype.Checked = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsValidReadConfiguration()
        {
             
            if (TVEConfigurations.Nodes["NodeBillingDateTime"].Checked) 
            { 
                if (!IsValidatedBillDateandCycle(false)) return false; 
            }
            if (TVEConfigurations.Nodes["NodeFactoryConfig"].Checked)
            {
                if (!IsValidFactoryComatebelityFile()) return false;
            }
            if (TVEConfigurations.Nodes["NodeMultiplyingFactor"].Checked)
            {
                if (!chkCTRation.Checked && !chkPTRatio.Checked)
                {
                    MessageBox.Show("Select Atleast One Option from Multiplying Factor (CT or PT Ratio) To Execute!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    tabConfigurations.SelectedTab = tabPageMF;
                    return false;
                }
            }
            return true;
        }

        private bool IsValidConfigurations()
        {
            if (!IsAnyOptionSelected())
            {
                MessageBox.Show("Select At least One Option from Configuration options To Execute!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();
                return false;
            }
            if (TVEConfigurations.Nodes["NodeTamperThreshold"].Checked)
            {

                if (!IsAnyTamperThresholdOptionSelected())
                {
                    this.tabConfigurations.SelectedTab = tabTamperThreshold;
                    MessageBox.Show("Select Atleast One Option from Tamper Threshold Option Configuration To Execute!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
            }
            
            if (TVEConfigurations.Nodes["NodeHDLCTimeOut"].Checked)
            {
                if (!IsValidHDLCTIMEOUT())
                {
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabHDLCTimeout"];
                    objLI.DisplayStatusMsg("Please Eneter Valid HDLC Time out !", true);
                    MessageBox.Show("Please Enter Valid HDLC Time out !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }
            }

            if (TVEConfigurations.Nodes["NodeMultiplyingFactor"].Checked)
            {
                if (!chkCTRation.Checked && !chkPTRatio.Checked)
                {
                    MessageBox.Show("Select Atleast One Option from Multiplying Factor (CT or PT Ratio) To Execute!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    tabConfigurations.SelectedTab = tabPageMF;
                    return false;
                }
            }

            if (TVEConfigurations.Nodes["NodeResolution"].Checked)
            {
                if (!IsValidResolution())
                {
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabResolution"];
                    objLI.DisplayStatusMsg("Please Select Energy, Demand and High Resolution Configuration !", true);
                    MessageBox.Show("Please Select Energy, Demand and High Resolution Configuration !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }

            }
            if (TVEConfigurations.Nodes["NodeBillingDateTime"].Checked)
            {
                if (!IsValidatedBillDateandCycle(true))
                {
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabBillingDateTime"];
                    return false;
                }

            }
            if (TVEConfigurations.Nodes["NodeMDResetLockoutTime"].Checked)
            {
                if (!IsValidMDResetLockoutTime())
                {
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabMDResetLockOutTime"];
                    objLI.DisplayStatusMsg("Please Enter Valid MD Reset Lockout Time between 0-9600 !", true);
                    MessageBox.Show("Please Enter Valid MD Reset Lockout Time between 0-9600 !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }

            }
            
            if (TVEConfigurations.Nodes["NodeLSCapturePeriod"].Checked)
            {
                if (!IsValidLSCapturePeriod())
                {
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabLSCapturePeriod"];
                    objLI.DisplayStatusMsg("Please Select Valid  LS Capture Period !", true);
                    MessageBox.Show("Please Select Valid  LS Capture Period !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }

            }

            if (TVEConfigurations.Nodes["NodeLSCaptureObject"].Checked)
            {
                if (!IsValidLSCaptureobject())
                {
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabLSCalptureObject"];
                    objLI.DisplayStatusMsg("Please Select Atleast one option From LS Capture object !", true);
                    MessageBox.Show("Please Select Atleast one option From LS Capture object !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }

            }
            if (TVEConfigurations.Nodes["NodeIntegrationPeriod"].Checked)
            {
                if (!IsValidIP())
                {
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabIntegrationPeriod"];
                    return false;
                }
            }
            if (!IsvalidDisplayParameters()) return false;

            if (TVEConfigurations.Nodes["NodeDisplayTimeouts"].Checked)
            {
                if (!IsValidDisplayTimeout())
                {
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabHDLCTimeout"];
                    objLI.DisplayStatusMsg("Please Enter Valid Display Timeouts in Given Range!", true);
                    MessageBox.Show("Please Enter Valid Display Timeouts in Given Range!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }

            }

            if (TVEConfigurations.Nodes["NodeTamperCompartment"].Checked)
            {
                if (rdConnectDisconnectCompartment.Checked && rdDIDO.Checked)
                {
                    MessageBox.Show("Please Select Compartment-8 OR Compartment-9, Both can't be selected at the same time !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }
                if (!IsValidTamperCompartment())
                {
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabTamperCompartment"];
                    objLI.DisplayStatusMsg("Please Enter Valid Tamper Compartment Configuration !", true);
                    if (rdConnectDisconnectCompartment.Checked) MessageBox.Show("Please Enter Valid Tamper Compartment Configuration !" + "\n\n" + "1- Valid Range For All Compartment Except Compartment-6 should be >=0 and <=650." + "\n" + "2- For Compartment-6 Valid Value Should be between 0-5.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    else MessageBox.Show("Please Enter Valid Tamper Compartment Configuration !" + "\n\n" + "1- Valid Range For All Compartment Except Compartment-6 should be >=0 and <=650." + "\n" + "2- For Compartment-6 Valid Value Should be between 0-5.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }

            }

            if (TVEConfigurations.Nodes["NodeTamperThreshold"].Checked)
            {
                if (!IsValidTamperThreshold())
                {
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabTamperThreshold"];
                    return false;
                }

            }
            
            if (TVEConfigurations.Nodes["NodeBillingsonLCD"].Checked)
            {
                if (!IsValidBillingonLCD())
                {
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabnoofBillingonLCD"];
                    objLI.DisplayStatusMsg("Please Enter Valid No. of Billing on LCD Value!", true);
                    MessageBox.Show("Please Enter Valid No. of Billing on LCD Value!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }
            }  
            //if (TVEConfigurations.Nodes["NodeManufacturingYears"].Checked)
            //{
            //    if (!IsValidManufactureYear())
            //    {
            //        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabMfgYear"];
            //        objLI.DisplayStatusMsg("Please Select Valid Manufacture Year From List!", true);
            //        MessageBox.Show("Please Select Valid Manufacture Year From List!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            //        Application.DoEvents();
            //        return false;
            //    }

            //}
            
            
            
            if (TVEConfigurations.Nodes["NodeLoadControl"].Checked)
            {              
                if (!IsValidLoadControl())
                {
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabLoadControl"];
                    objLI.DisplayStatusMsg("Please Enter Valid Load Controls Value!", true);
                    MessageBox.Show("Please Enter Valid Load Controls Value!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }
            }
            if (TVEConfigurations.Nodes["NodeEventLog"].Checked)
            {
                if (lstChkEventLog.CheckedItems.Count <= 0)
                {
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabEventLog"];
                    objLI.DisplayStatusMsg("Please Select Atleast one option From Event Log !", true);
                    MessageBox.Show("Please Select Atleast one option From Event Log !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }
            }
            if (TVEConfigurations.Nodes["NodeARM"].Checked && !IsValidARMB())
            {
                this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tbARM"];
                objLI.DisplayStatusMsg("Please Select Valid ARM Button Status !", true);
                MessageBox.Show("Please Select Valid ARM Button Status !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();
                return false;
            }
            if (TVEConfigurations.Nodes["NodePortConfigurations"].Checked && !IsValidRS485DeviceAddress())
            {
                this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabRS485DeviceAddress"];
                return false;
            }

            if (TVEConfigurations.Nodes["NodePaymentMode"].Checked && cmbMeteringMode.SelectedIndex < 0)
            {
                this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabPageMeteringMode"];
                objLI.DisplayStatusMsg("Please Select Valid Metering Mode!", true);
                MessageBox.Show("Please Select Valid Metering Mode!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();
                return false;
            }
            if (TVEConfigurations.Nodes["NodeESWFConfiguration"].Checked)
            {
                if (lstChkESWF.CheckedItems.Count <= 0)
                {
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabPageESWF"];
                    objLI.DisplayStatusMsg("Please Select Atleast one option From ESWF Configuration !", true);
                    MessageBox.Show("Please Select Atleast one option From ESWF Configuration !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }
            }
            if (TVEConfigurations.Nodes["NodeLoadlimit"].Checked && !IsValidLoadLimitValuekW())
            {
                this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabPageLoadLimit"];
                objLI.DisplayStatusMsg("Please Select Valid Load Limit Value <= " + LoadLimitMax.ToString() , true);
                MessageBox.Show("Please Select Valid Load Limit Value <= " + LoadLimitMax.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();
                return false;
            }
            if (TVEConfigurations.Nodes["NodePaymentMode"].Checked && cmbPaymentMode.SelectedIndex < 0)
            {
                this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabPagePaymentMode"];
                objLI.DisplayStatusMsg("Please Select Valid Payment Mode!", true);
                MessageBox.Show("Please Select Valid Payment Mode!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();
                return false;
            }
            
           
            if (TVEConfigurations.Nodes["NodeDisConnectOnMagnet"].Checked && !IsValidDisconnectonMagnet())
            {
                this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tpDisconnectonMagnet"];
                objLI.DisplayStatusMsg("Please Select Valid Dis-Connect on Magnet Status !", true);
                MessageBox.Show("Please Select Valid Dis-Connect on Magnet Status !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();
                return false;
            }
            if (TVEConfigurations.Nodes["NodeMultiplyingFactor"].Checked && !IsValidMultiplyingFactor())
            {
                this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabPageMF"];
                objLI.DisplayStatusMsg("Please Select Valid Multiplying Factor (CT/PT Ratio) !", true);
                MessageBox.Show("Please Select Valid Multiplying Factor (CT/PT Ratio) !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();
                return false;
            }
            if (TVEConfigurations.Nodes["NodeFactoryConfig"].Checked)
            {
                if (!IsValidFactoryComatebelityFile())
                {
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabPageFactoryCongifurabelity"];
                    return false;
                }

            }
            //if (TVEConfigurations.Nodes["NodeFSLock"].Checked)
            //{
            //    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabPageFSLock"];
            //    objLI.DisplayStatusMsg("Please Select Valid FS Mode Lock Unlock !", true);
            //    MessageBox.Show("Please Select Valid FS Mode Lock Unlock !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            //    Application.DoEvents();
            //    return false;
            //}

            return true;
        }

        private bool IsAnyOptionSelected()
        {
            bool hasSelected = false;
            for (int nodeCount = 0; nodeCount < TVEConfigurations.Nodes.Count; nodeCount++)
            {
                if (TVEConfigurations.Nodes[nodeCount].Checked) hasSelected = true;

             }
           
            return hasSelected;
        }

        private bool IsAnyTamperThresholdOptionSelected()
        {
          
            bool hasSelected = false;
            for (int nodeCount = 0; nodeCount < TVTamperThreshold.Nodes.Count; nodeCount++)
            {
                if (TVTamperThreshold.Nodes[nodeCount].Checked) hasSelected = true;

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

        private bool DisplayFillConfigData(string srcFileName)
        {
            try
            {
                chkSelectALLConfigOption.Checked = true;
                chkSelectALLConfigOption.Checked = false;
                string strFileData = DLMSDataStracture.ReadUserFileData(srcFileName);
                string[] dataPacket = strFileData.Split(',');
                if (dataPacket.Length <= 1)
                {
                    MessageBox.Show("Invalid/ Blank File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                if (dataPacket[1].IndexOf("E450") < 0)
                {
                    MessageBox.Show("Invalid File Selected !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                int paraCount = 2;
                ResetConfiguration();
                while (paraCount < dataPacket.Length - 1)
                {
                    
                    int paraIDX = GetParaIndex(dataPacket[paraCount++].ToString());
                                       
                    if (paraIDX < 0)
                    {
                        MessageBox.Show("Invalid File Selected!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }

                    
                    if (!DisplayConfigurationData(dataPacket[paraCount++].ToString(), paraIDX))
                    {
                        MessageBox.Show("Unable To Display File Configuration !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }

                }
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("Configuration File open Successfully !", false);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Display Error!" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private int GetParaIndex(string inpPra)
        {
            try
            {


                if (inpPra.IndexOf("<InterFrameTimeout>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.INTERFRAMETIMEOUT;
                else if (inpPra.IndexOf("<InActivityTimeout>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.INACTIVITYTIMEOUT;
                else if (inpPra.IndexOf("<kVAhSelection>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.KVAHSELECTION;
                else if (inpPra.IndexOf("<RefVoltage>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.REFVOLT;
                else if (inpPra.IndexOf("<Resolution>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.RESOLUTION;
                else if (inpPra.IndexOf("<BillingDateTime>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.BILLINGDATETIME;
                else if (inpPra.IndexOf("<BillingCycle>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.BILLINGCYCLE;
                else if (inpPra.IndexOf("<MDResetLockoutTime>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.MDRESETLOCKOUTTIME;
                else if (inpPra.IndexOf("<SurveyIP>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.LSCAPTUREPERIOD;
                else if (inpPra.IndexOf("<LSCaptureobject>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.LSCAPTUREOBJECT;
                else if (inpPra.IndexOf("<DemandIP>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.INTEGRATIONPERIOD;
                else if (inpPra.IndexOf("<DemandMethod>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.DEMANDMETHOD;
                else if (inpPra.IndexOf("<PushButton>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.DISPPUSH;
                else if (inpPra.IndexOf("<AutoScroll>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.DISPSCROLL;
                else if (inpPra.IndexOf("<DispHR>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.DISPHR;
                else if (inpPra.IndexOf("<DispTimeout>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.DISPTIMEOUT;
                else if (inpPra.IndexOf("<TamperComp>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.TAMPCOMPARTEMENT;
                else if (inpPra.IndexOf("<TamperCompConfig>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.TAMPERCOMPCONG;
                else if (inpPra.IndexOf("<TamperThreshold>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.TAMPTHRESHOULD;
                else if (inpPra.IndexOf("<BillingonLCD>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.NOOFBILLONLCD;
                else if (inpPra.IndexOf("<MfgYear>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.MFGYEAR;
                else if (inpPra.IndexOf("<LoadControl>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.LOADCONTROL;
                else if (inpPra.IndexOf("<TOUSlab>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.TOUSLAB;
                else if (inpPra.IndexOf("<EventLog>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.EVENTLOG;
                else if (inpPra.IndexOf("<ARMBUTTON>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.ARMBUTTON;
                else if (inpPra.IndexOf("<MeterPortType>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.MeterType;
                else if (inpPra.IndexOf("<RS485DeviceAddress>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.RS485DeviceAddress;
                else if (inpPra.IndexOf("<RJPORTLOCKS>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.RJPortConfiguration;
                else if (inpPra.IndexOf("<OPTICALPORTLOCKS>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.OpticalPortConfiguration;
                else if (inpPra.IndexOf("<MeteringMode>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.METERINGMODE;
                else if (inpPra.IndexOf("<ESWFConfig>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.ESWFCONFIG;
                else if (inpPra.IndexOf("<LoadLimitValuekW>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.LOADLIMITVALUEKW;
                else if (inpPra.IndexOf("<PaymentMode>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.PAYMENTMODE;
                else if (inpPra.IndexOf("<DisConnectonMagnet>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.DisConnectOnMagnet;
                else if (inpPra.IndexOf("<CTRatio>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.CTRation;
                else if (inpPra.IndexOf("<PTRatio>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.PTRatio;
                else if (inpPra.IndexOf("<FactoryConfigurabelity>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.FactoryConfigurabelity;
                // Tamper Threshold New Implementation
                else if (inpPra.IndexOf("<NodeMissingPotentioalPersistence>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRMissingPotentioalPersistence;
                else if (inpPra.IndexOf("<NodeMissingPotentioalThreshold>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRMissingPotentioalThreshold;
                else if (inpPra.IndexOf("<NodeVoltageUnbalancePersistence>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRVoltageUnbalancePersistence;
                else if (inpPra.IndexOf("<NodeVoltageUnbalanceThreshold>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRVoltageUnbalanceThreshold;
                else if (inpPra.IndexOf("<NodeOverVoltagePersistence>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THROverVoltagePersistence;
                else if (inpPra.IndexOf("<NodeOverVoltageThreshold>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THROverVoltageThreshold;
                else if (inpPra.IndexOf("<NodeLowVoltagePersistence>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRLowVoltagePersistence;
                else if (inpPra.IndexOf("<NodeLowVoltageThreshold>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRLowVoltageThreshold;
                else if (inpPra.IndexOf("<NodeCurrentReversalPersistence>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRCurrentReversalPersistence;
                else if (inpPra.IndexOf("<NodeCurrentReversalThreshold>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRCurrentReversalThreshold;
                else if (inpPra.IndexOf("<NodeCTOpenPersistence>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRCTOpenPersistence;
                else if (inpPra.IndexOf("<NodeCTOpenThreshold>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRCTOpenThreshold;
                else if (inpPra.IndexOf("<NodeCTByPassPersistence>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRCTByPassPersistence;
                else if (inpPra.IndexOf("<NodeCTByPassThreshold>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRCTByPassThreshold;
                else if (inpPra.IndexOf("<NodeOverCurrentPersistence>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THROverCurrentPersistence;
                else if (inpPra.IndexOf("<NodeOverCurrentThreshold>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THROverCurrentThreshold;
                else if (inpPra.IndexOf("<NodeCurrentUnbalancePersistence>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRCurrentUnbalancePersistence;
                else if (inpPra.IndexOf("<NodeCurrentUnbalanceThreshold>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRCurrentUnbalanceThreshold;
                else if (inpPra.IndexOf("<NodePowerOnOff>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRPowerONoffPersistence;
                else if (inpPra.IndexOf("<NodeMagneticInfluence>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRMangeneticInfluence;
                else if (inpPra.IndexOf("<NodeNeutralDisturbance>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRNEUTRALDISTURBANCE;
                else if (inpPra.IndexOf("<NodeVeryLowPFPersistence>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRVeryLowPFPersistence;
                else if (inpPra.IndexOf("<NodeVeryLowPFThreshold>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRVeryLowPFThreshold;
                else if (inpPra.IndexOf("<NodeOverLoad>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THROverLoad;
                else if (inpPra.IndexOf("<NodeHighNeutralCurrentPersistence>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRHighNeutralCurrentPersistence;
                else if (inpPra.IndexOf("<NodeHighNeutralCurrentThreshold>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRHighNeutralCurrentThreshold;
                else if (inpPra.IndexOf("<NodeTemperatureRisePersistence>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRTemperatureRisePersistence;
                else if (inpPra.IndexOf("<NodeTemperatureRiseThreshold>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRTemperatureRiseThreshold;
                else if (inpPra.IndexOf("<NodeInvalidPhaseAssociation>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRInvalidPhaseAssociation;
                else if (inpPra.IndexOf("<FSModeLock>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.FSModeLock;
                else return -1;
            }
            catch (Exception)
            {
                return -1;
            }
        }

        #region HDLC_TIME_OUT

        #region DisplayConfigurationData

        private bool DisplayConfigurationData(string ConfigData, int paraType)
        {
            try
            {
                List<byte> paradata = new List<byte>();
                string str = ConfigData;
                paradata = DLMSDataStracture.GetByteFromHexStringPattern(ConfigData).ToList();
                int prefixByte = 0;
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> displayPara = objdispara.GetDisplayParameterList();
                int valdataStart = 9;
                while (prefixByte++ < valdataStart) paradata.Insert(0, 0x00);
                switch (paraType)
                {
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.INTERFRAMETIMEOUT:
                        DisplayInterFrameTimeOut(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeHDLCTimeOut"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.INACTIVITYTIMEOUT:
                        DisplayInActivityTimeOut(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeHDLCTimeOut"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.KVAHSELECTION:
                        DisplayKVAHSelection(paradata.ToArray());
                        TVEConfigurations.Nodes["NodekVAhSelection"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.RESOLUTION:
                        DisplayResolution(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeResolution"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.BILLINGDATETIME:
                         DisplayBillingDatetime(paradata.ToArray());
                         TVEConfigurations.Nodes["NodeBillingDateTime"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.MDRESETLOCKOUTTIME:
                        DisplayLockoutTime(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeMDResetLockoutTime"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.LSCAPTUREOBJECT:
                        DisplayLSCaptureobject(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeLSCaptureObject"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.LSCAPTUREPERIOD:
                         DisplayLSCapturePeriod(paradata.ToArray());
                         TVEConfigurations.Nodes["NodeLSCapturePeriod"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.INTEGRATIONPERIOD:
                        DisplayIntegrationPeriod(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeIntegrationPeriod"].Checked = true;
                        chkBlockIP.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.DEMANDMETHOD:
                        DisplayDemandMethod(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeIntegrationPeriod"].Checked = true;
                        chkDemandMethod.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.DISPPUSH:
                        tabControlDisplayParams.SelectedIndex = 0;
                        DisplayParamsTabSelection();                        
                        FillDisplayParameters(paradata.ToArray(),19);
                        TVEConfigurations.Nodes["NodeDisplayPushButton"].Checked = true;
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabDisplayParams"];
                        this.tabControlDisplayParams.SelectedTab = tabControlDisplayParams.TabPages["tabPagePushButton"];
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.DISPSCROLL:
                        tabControlDisplayParams.SelectedIndex = 1;
                        DisplayParamsTabSelection();
                        FillDisplayParameters(paradata.ToArray(), 19);
                        TVEConfigurations.Nodes["NodeDisplayAutoScroll"].Checked = true;
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabDisplayParams"];
                        this.tabControlDisplayParams.SelectedTab = tabControlDisplayParams.TabPages["tabPageScrollButton"];
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.DISPHR:
                        tabControlDisplayParams.SelectedIndex = 2;
                        DisplayParamsTabSelection();
                        FillDisplayParameters(paradata.ToArray(), 19);
                        TVEConfigurations.Nodes["NodeDisplayHR"].Checked = true;
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabDisplayParams"];
                        this.tabControlDisplayParams.SelectedTab = tabControlDisplayParams.TabPages["tabPageHighResolution"];
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.DISPTIMEOUT:
                        DisplayDisplayTimeout(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeDisplayTimeouts"].Checked = true;
                        break;
                     case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.TAMPCOMPARTEMENT:
                        DisplayTamperCompartment(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeTamperCompartment"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.NOOFBILLONLCD:
                        DisplayBillingonLCD(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeBillingsonLCD"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.MFGYEAR://---------Removed from configuration
                        //DisplayManufactureYear(paradata.ToArray());
                        //TVEConfigurations.Nodes["NodeManufacturingYears"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.LOADCONTROL:
                        DisplayLoadControl(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeLoadControl"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.EVENTLOG:
                        DisplayEventLog(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeEventLog"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRMissingPotentioalPersistence:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.MISSINGPOTPERSISTENCE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeMissingPotentioalPersistence"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRMissingPotentioalThreshold:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.MISSINGPOTENTIAL);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeMissingPotentioalThreshold"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRVoltageUnbalancePersistence:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.VOLTUNBALANCEPERSISTENCE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeVoltageUnbalancePersistence"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRVoltageUnbalanceThreshold:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.VOLTAGEUNB);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeVoltageUnbalanceThreshold"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THROverVoltagePersistence:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.OVERVOLTPERSISTENCE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeOverVoltagePersistence"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THROverVoltageThreshold:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.OVERVOLTAGE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeOverVoltageThreshold"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRLowVoltagePersistence:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.LOWVOLTPERSISTENCE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeLowVoltagePersistence"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRLowVoltageThreshold:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.LOWVOLTAGE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeLowVoltageThreshold"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRCurrentReversalPersistence:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.CURRENTREVERSALPERSISTENCE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeCurrentReversalPersistence"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRCurrentReversalThreshold:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.CURRENTREVERSAL);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeCurrentReversalThreshold"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRCTOpenPersistence:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.CTOPENPERSISTENCE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeCTOpenPersistence"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRCTOpenThreshold:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.CTOPEN);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeCTOpenThreshold"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRCTByPassPersistence:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.CTBYPASSPERSISTENCE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeCTByPassPersistence"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRCTByPassThreshold:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.CTBYPASS);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeCTByPassThreshold"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THROverCurrentPersistence:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.OVERCURRENTPERSISTENCE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeOverCurrentPersistence"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THROverCurrentThreshold:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.OVERCURRENT);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeOverCurrentThreshold"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRCurrentUnbalancePersistence:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.CURRENTUNBALPERSISTENCE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeCurrentUnbalancePersistence"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRCurrentUnbalanceThreshold:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.CURRENTUNBALANCE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeCurrentUnbalanceThreshold"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRPowerONoffPersistence:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.POWERONOFF);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodePowerOnOff"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRMangeneticInfluence:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.MAGNETICINFLUENCE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeMagneticInfluence"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRNEUTRALDISTURBANCE:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.NEUTRALDISTURBANCE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeNeutralDisturbance"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRVeryLowPFPersistence:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.VERYLOWPFPERSISTENCE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeVeryLowPFPersistence"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRVeryLowPFThreshold:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.VERYLOWPF);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeVeryLowPFThreshold"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THROverLoad:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.OVERLOAD);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeOverLoad"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRHighNeutralCurrentPersistence:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.HIGHNEUTRALPERSISTENCE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeHighNeutralCurrentPersistence"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRHighNeutralCurrentThreshold:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.HIGHNEUTRALCURRENT);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeHighNeutralCurrentThreshold"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRTemperatureRisePersistence:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.TEMPRISEPERSISTENCE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeTemperatureRisePersistence"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRTemperatureRiseThreshold:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.TEMPRATURERISE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeTemperatureRiseThreshold"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.THRInvalidPhaseAssociation:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD.INVALIDPHASEASSOCIATION);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeInvalidPhaseAssociation"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.ARMBUTTON:
                        DisplayARMB(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeARM"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.MeterType:
                        DisplayMeterTypeDetail(paradata.ToArray());
                        chkmeterPorttype.Checked = true;
                        TVEConfigurations.Nodes["NodePortConfigurations"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.RS485DeviceAddress:
                        DisplayRS485DeviceAddress(paradata.ToArray());
                        chkrs485address.Checked = true;
                        TVEConfigurations.Nodes["NodePortConfigurations"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.RJPortConfiguration:
                        DisplayPortConfigRJ(paradata.ToArray());
                        chkRJPortConfig.Checked = true;
                        TVEConfigurations.Nodes["NodePortConfigurations"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.OpticalPortConfiguration:
                        DisplayPortConfigOptical(paradata.ToArray());
                        chkopticalPortConfig.Checked = true;
                        TVEConfigurations.Nodes["NodePortConfigurations"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.METERINGMODE:
                        DisplayMeteringMode(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeMeteringMode"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.ESWFCONFIG:
                        DisplayESWFConfiguration(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeESWFConfiguration"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.LOADLIMITVALUEKW:
                        DisplayLoadLimitConfiguration(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeLoadLimit"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.PAYMENTMODE:
                        DisplayPaymentModeConfiguration(paradata.ToArray());
                        TVEConfigurations.Nodes["NodePaymentMode"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.DisConnectOnMagnet:
                        DisplayDisconnectonMagnet(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeDisConnectOnMagnet"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.CTRation:
                        DisplayCTRatio(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeMultiplyingFactor"].Checked = true;
                        chkCTRation.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.PTRatio:
                        DisplayPTRatio(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeMultiplyingFactor"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.FSModeLock:
                        DisplayFSModeLocking(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeFSLock"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.FactoryConfigurabelity:
                        Application.DoEvents();
                        string tempfilePath = txtFactoryConfigPath.Text.Trim();
                        if (opencfgFilePath == Application.StartupPath + @"\E250.cfh" || tempfilePath == "") { TVEConfigurations.Nodes["NodeFactoryConfig"].Checked = true; break; }
                        if (!File.Exists(tempfilePath))
                        {
                            MessageBox.Show("Please Select A Valid Factory Configurability File Path !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                        ClsFactoryConfigurabelity objfc = new ClsFactoryConfigurabelity();
                        string displayRes = objfc.DisplayIntoExcelFileForFactoryConfigurability(tempfilePath, paradata.ToArray());
                        if (displayRes != "")
                        {
                            MessageBox.Show("Unable To Update Factory Configurability File, Display Error !" + "\n" + displayRes, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                        TVEConfigurations.Nodes["NodeFactoryConfig"].Checked = true;
                        break;   
                }
                return true;
            }
            catch (Exception)
            {
                return false;

            }
        }

        #endregion
        private void txtInterFrameTimeout_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtInactivityTimeout_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private bool IsValidHDLCTIMEOUT()
        {

            int objint;
            if (!int.TryParse(txtInterFrameTimeout.Text, out objint)) return false;
            if (!int.TryParse(txtInactivityTimeout.Text, out objint)) return false;

            int InterFrameTimeout = Convert.ToInt32(txtInterFrameTimeout.Text);
            int InactivityTimeout = Convert.ToInt32(txtInactivityTimeout.Text);

            if (InterFrameTimeout < 500 || InterFrameTimeout > 700) return false;
            if (InactivityTimeout < 60 || InactivityTimeout > 500) return false;           
            return true;

        }

        private bool WriteHDLCTIMEOUT()
        {
            try
            {

                if (!objLI.WriteDataToMeter(DLMSDataStracture.HDLCTIMEOUTDataStracture.InterFrameTIMEOUTValueAttribute, DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTOBIS, DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTClassID, DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTDataType, DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTDataLength, GetInterFrameTimeoutBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                if (!objLI.WriteDataToMeter(DLMSDataStracture.HDLCTIMEOUTDataStracture.InActivityTIMEOUTValueAttribute, DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTOBIS, DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTClassID, DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTDataType, DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTDataLength, GetInActivityTimeoutBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<byte> GetInterFrameTimeoutBytes()
        {
            int objint;
            int integrationPeriod = 0;
            if(int.TryParse(txtInterFrameTimeout.Text,out objint))integrationPeriod = Convert.ToInt32(txtInterFrameTimeout.Text);             
            List<byte> IPbyte = new List<byte>();
            IPbyte.Add(Convert.ToByte((integrationPeriod & 0xFF00) >> 8));
            IPbyte.Add(Convert.ToByte(integrationPeriod & 0x00FF));
            return IPbyte;
        }
        private List<byte> GetInActivityTimeoutBytes()
        {
            int objint;
            int integrationPeriod = 0;
            if (int.TryParse(txtInactivityTimeout.Text, out objint)) integrationPeriod = Convert.ToInt32(txtInactivityTimeout.Text);           
            List<byte> IPbyte = new List<byte>();
            IPbyte.Add(Convert.ToByte((integrationPeriod & 0xFF00) >> 8));
            IPbyte.Add(Convert.ToByte(integrationPeriod & 0x00FF));
            return IPbyte;
        }

        private bool ReadHDLCTIMEOUT()
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTOBIS, txtboxobject, "0", 1M, DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTClassID, DLMSDataStracture.HDLCTIMEOUTDataStracture.InterFrameTIMEOUTValueAttribute)) return false;
                DisplayInterFrameTimeOut(GlobalObjects.objSerialComm.ReceiveBuffer);
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTOBIS, txtboxobject, "0", 1M, DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTClassID, DLMSDataStracture.HDLCTIMEOUTDataStracture.InActivityTIMEOUTValueAttribute)) return false;
                DisplayInActivityTimeOut(GlobalObjects.objSerialComm.ReceiveBuffer);
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void DisplayInterFrameTimeOut(byte[] receivedData)
        {

            int compValue = 0;

            compValue = (compValue | (int)receivedData[19]) << 8;
            compValue = (compValue | (int)receivedData[20]);

            txtInterFrameTimeout.Text = Convert.ToString(compValue);

        }
        private void DisplayInActivityTimeOut(byte[] receivedData)
        {

            int compValue = 0;

            compValue = (compValue | (int)receivedData[19]) << 8;
            compValue = (compValue | (int)receivedData[20]);

            txtInactivityTimeout.Text = Convert.ToString(compValue);

        }


        #endregion

        #region KVAHSelection


        private bool IsValidKVAHSelection()
        {
            if (!rdKVAhQ1.Checked || !chkKVAhStandard.Checked) return false;
            return true;

        }

        private bool WriteKVAHSelection()
        {
            try
            {
                if (!objLI.WriteDataToMeter(DLMSDataStracture.KVAHSelectionDataStracture.KVAHSelectionValueAttribute, DLMSDataStracture.KVAHSelectionDataStracture.KVAHSelectionOBIS, DLMSDataStracture.KVAHSelectionDataStracture.KVAHSelectionClassID, DLMSDataStracture.KVAHSelectionDataStracture.KVAHSelectionDataType, DLMSDataStracture.KVAHSelectionDataStracture.KVAHSelectionDataLength, GetKVAHSelectionBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<byte> GetKVAHSelectionBytes()
        {
            int KVAHSelectionBytes = 0;
            List<byte> IPbyte = new List<byte>();
            if (chkKVAhStandard.Checked) KVAHSelectionBytes = 1;
            IPbyte.Add(Convert.ToByte(KVAHSelectionBytes));
            return IPbyte;
        }


        private bool ReadKVAHSelection()
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.KVAHSelectionDataStracture.KVAHSelectionOBIS, txtboxobject, "0", 1M, DLMSDataStracture.KVAHSelectionDataStracture.KVAHSelectionClassID, DLMSDataStracture.KVAHSelectionDataStracture.KVAHSelectionValueAttribute)) return false;
                DisplayKVAHSelection(GlobalObjects.objSerialComm.ReceiveBuffer);
                
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void DisplayKVAHSelection(byte[] receivedData)
        {
            int compValue = 0; 
            compValue = (compValue | (int)receivedData[19]);
            if (compValue == 1) chkKVAhStandard.Checked = true;
            else rdKVAhQ1.Checked = true;            

        }
        

        #endregion

                   

        #region Resolution

        private bool ReadResolution()
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.ResolutionDataStracture.ResolutionOBIS, txtboxobject, "0", 1M, DLMSDataStracture.ResolutionDataStracture.ResolutionClassID, DLMSDataStracture.ResolutionDataStracture.ResolutionValueAttribute)) return false;
                DisplayResolution(GlobalObjects.objSerialComm.ReceiveBuffer);                
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool WriteResolution()
        {
            try
            {
                if (!objLI.WriteDataToMeter(DLMSDataStracture.ResolutionDataStracture.ResolutionValueAttribute, DLMSDataStracture.ResolutionDataStracture.ResolutionOBIS, DLMSDataStracture.ResolutionDataStracture.ResolutionClassID, DLMSDataStracture.ResolutionDataStracture.ResolutionDataType_3Phase, DLMSDataStracture.ResolutionDataStracture.ResolutionDataLength_3Phase, GetResolutionBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                 
                return true;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<byte> GetResolutionBytes()
        {
            
            List<byte> resolutionbyte = new List<byte>();

            if (rdBtnEightdigits.Checked) resolutionbyte.Add(0x00);
            else if (rdBtnSevendigits.Checked) resolutionbyte.Add(0x01);
            else if (rdBtnSixdigits.Checked) resolutionbyte.Add(0x02);
            else resolutionbyte.Add(0x03);

            if (rdBtnMDResOneDecimalPlace.Checked) resolutionbyte.Add(0x01);
            else if (rdBtnMDResTwoDecimalPlace.Checked) resolutionbyte.Add(0x02);
            else resolutionbyte.Add(0x03);

            if (rdBtnHighResolutionEnable.Checked) resolutionbyte.Add(0x01);
            else resolutionbyte.Add(0x00);

            return resolutionbyte;
        }

        private void DisplayResolution(byte[] receivedData)
        {
            
                if (receivedData[20] == 0x00)rdBtnEightdigits.Checked = true;
                else if (receivedData[20] == 0x01)rdBtnSevendigits.Checked = true;
                else if (receivedData[20] == 0x02) rdBtnSixdigits.Checked = true;
                
                 
                if (receivedData[21] == 0x01) rdBtnMDResOneDecimalPlace.Checked = true;
                else if (receivedData[21] == 0x02)rdBtnMDResTwoDecimalPlace.Checked = true;
                else rdBtnMDResThreeDecimalPlace.Checked = true;                

                if (receivedData[22] == 0x00)rdBtnHighResolutionDisable.Checked = true;
                else rdBtnHighResolutionEnable.Checked = true;
           
        }
        private bool IsValidResolution()
        {
            if (!rdBtnEightdigits.Checked && !rdBtnSevendigits.Checked && !rdBtnSixdigits.Checked) return false;
            if (!rdBtnMDResOneDecimalPlace.Checked && !rdBtnMDResTwoDecimalPlace.Checked && !rdBtnMDResThreeDecimalPlace.Checked ) return false;
            if (!rdBtnHighResolutionDisable.Checked && !rdBtnHighResolutionEnable.Checked) return false;
            
            return true;
        }

        #endregion

        #region BillingDateandTime

         
        private bool ReadBillingDatetimeandCycle()
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.BillingDateTimeDataStracture.BillingDateTimeOBIS, txtboxobject, "0", 1M, DLMSDataStracture.BillingDateTimeDataStracture.BillingDateTimeClassID, DLMSDataStracture.BillingDateTimeDataStracture.BillingDateTimeValueAttribute)) return false;
                    DisplayBillingDatetime(GlobalObjects.objSerialComm.ReceiveBuffer);
                
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


        }

        private bool WriteBillingDatetimeandCycle()
        {


            try
            {

                
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.BillingDateTimeDataStracture.BillingDateTimeValueAttribute, DLMSDataStracture.BillingDateTimeDataStracture.BillingDateTimeOBIS, DLMSDataStracture.BillingDateTimeDataStracture.BillingDateTimeClassID, DLMSDataStracture.BillingDateTimeDataStracture.BillingDateTimeDataType, DLMSDataStracture.BillingDateTimeDataStracture.BillingDateTimeDataLength, GetBillingDateTimeBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                 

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
             
                hour = Convert.ToByte(cmbBoxBillingHour.Text);
                date = Convert.ToByte(cmbBoxBillingDate.Text);
                minute = Convert.ToByte(cmbBoxBillingMinute.Text);
            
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

        private bool IsValidatedBillDateandCycle(bool isWrite)
        {
            

            if (cmbBoxBillingDate.SelectedIndex < 0)
            {
                
                    MessageBox.Show("Please Select A valid Billing Date!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    return false;
                
            }
            if (cmbBoxBillingHour.SelectedIndex < 0)
            {

                MessageBox.Show("Please Select A valid Billing Hrs!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                return false;

            }
            if (cmbBoxBillingMinute.SelectedIndex < 0)
            {

                MessageBox.Show("Please Select A valid Billing Min!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                return false;

            }
             
            return true;
        }
        
        private void DisplayBillingDatetime(byte[] receivedData)
        {
             
                cmbBoxBillingDate.Text = receivedData[0x21].ToString();
                cmbBoxBillingHour.Text = receivedData[0x18].ToString();
                cmbBoxBillingMinute.Text = receivedData[0x19].ToString();

                cmbBoxBillingDate.Enabled = true;
                cmbBoxBillingHour.Enabled = true;
                cmbBoxBillingMinute.Enabled = true;
            
        }

       

         

        #endregion

        #region MDResetLockoutTime


        private bool ReadMDResetLockoutTime()
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.MDResetLockoutDataStracture.MDResetLockoutOBIS, txtboxobject, "0", 1M, DLMSDataStracture.MDResetLockoutDataStracture.MDResetLockoutClassID, DLMSDataStracture.MDResetLockoutDataStracture.MDResetLockoutValueAttribute)) return false;
                  DisplayLockoutTime(GlobalObjects.objSerialComm.ReceiveBuffer);
                
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool WriteMDResetLockoutTime()
        {
            try
            {

                if (!objLI.WriteDataToMeter(DLMSDataStracture.MDResetLockoutDataStracture.MDResetLockoutValueAttribute, DLMSDataStracture.MDResetLockoutDataStracture.MDResetLockoutOBIS, DLMSDataStracture.MDResetLockoutDataStracture.MDResetLockoutClassID, DLMSDataStracture.MDResetLockoutDataStracture.MDResetLockoutDataType, DLMSDataStracture.MDResetLockoutDataStracture.MDResetLockoutDataLength, GetLockoutTimeBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                     return true;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<byte> GetLockoutTimeBytes()
        {
            int LockoutTime = Convert.ToInt32(txtLockoutTime.Text);
            List<byte> LockoutTimebyte = new List<byte>();
            LockoutTimebyte.Add(Convert.ToByte((LockoutTime & 0xFF00) >> 8));
            LockoutTimebyte.Add(Convert.ToByte(LockoutTime & 0x00FF));
            return LockoutTimebyte;
        }

       

        private void DisplayLockoutTime(byte[] receivedData)
        {
            int compValue = 0;
            compValue = (compValue | (int)receivedData[19]) << 8;
            compValue = (compValue | (int)receivedData[20]);
            txtLockoutTime.Text = Convert.ToString(compValue);
        }
        
        private bool IsValidMDResetLockoutTime()
        {            
                int objint;
                if (!int.TryParse(txtLockoutTime.Text, out objint)) return false;
                int LockoutTime = Convert.ToInt32(txtLockoutTime.Text);
                if (LockoutTime < 0 || LockoutTime > 9600) return false;
                // if (LockoutTime % 15 !=0) return false; //------Removed, as per BUG ID 447432, Required value is any in range of 0-9600
            
            return true;
        }
        private void txtLockoutTime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }
         
        #endregion

        #region LSCapturePeriod


        private bool ReadLSCapturePeriod()
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.LSCapturePeriodDataStracture.LSCapturePeriodOBIS, txtboxobject, "0", 1M, DLMSDataStracture.LSCapturePeriodDataStracture.LSCapturePeriodClassID, DLMSDataStracture.LSCapturePeriodDataStracture.LSCapturePeriodValueAttribute)) return false;
                DisplayLSCapturePeriod(GlobalObjects.objSerialComm.ReceiveBuffer);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool WriteLSCapturePeriod()
        {
            try
            {

                if (!objLI.WriteDataToMeter(DLMSDataStracture.LSCapturePeriodDataStracture.LSCapturePeriodValueAttribute, DLMSDataStracture.LSCapturePeriodDataStracture.LSCapturePeriodOBIS, DLMSDataStracture.LSCapturePeriodDataStracture.LSCapturePeriodClassID, DLMSDataStracture.LSCapturePeriodDataStracture.LSCapturePeriodDataType, DLMSDataStracture.LSCapturePeriodDataStracture.LSCapturePeriodDataLength, GetLSCapturePeriodBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<byte> GetLSCapturePeriodBytes()
        {
            int LockoutTime = Convert.ToInt32(cmbLSCapturePeriod.Text);
            List<byte> LockoutTimebyte = new List<byte>();
            LockoutTimebyte.Add(Convert.ToByte((LockoutTime & 0xFF00) >> 8));
            LockoutTimebyte.Add(Convert.ToByte(LockoutTime & 0x00FF));
            return LockoutTimebyte;
        }



        private void DisplayLSCapturePeriod(byte[] receivedData)
        {
            int compValue = 0;
            compValue = (compValue | (int)receivedData[19]) << 8;
            compValue = (compValue | (int)receivedData[20]);
            cmbLSCapturePeriod.Text = Convert.ToString(compValue);
        }

        private bool IsValidLSCapturePeriod()
        {
            if (cmbLSCapturePeriod.SelectedIndex < 0) return false;
            return true;
        }


        #endregion

        #region LSCaptureobject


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

            myarra[priority + (int)LSOBJECTBIT.LS_R_Ph_CURR_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_Y_Ph_CURR_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_B_Ph_CURR_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_R_Ph_VOLT_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_Y_Ph_VOLT_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_B_Ph_VOLT_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_BLOCK_KWH_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_BLOCK_EX_KWH_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_BLOCK_KVARH_Q1_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_BLOCK_KVARH_Q2_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_BLOCK_KVARH_Q3_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_BLOCK_KVARH_Q4_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_BLOCK_KVAH_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_BLOCK_EX_KVAH_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_BLOCK_RPH_KWH_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_BLOCK_YPH_KWH_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_BLOCK_BPH_KWH_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_AVG_FREQUENCY_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_TAMPER_FLAG] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_TOTAL_CURR_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_AVG_NEU_CURR_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_THDV_RPH_PEAK_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_THDV_YPH_PEAK_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_THDV_BPH_PEAK_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_THDI_RPH_PEAK_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_THDI_YPH_PEAK_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_THDI_BPH_PEAK_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_AVG_TEMPERATURE_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_AVG_3PH_VOLT_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_AVG_RPH_PF_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_AVG_YPH_PF_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_AVG_BPH_PF_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.LS_AVG_TOTAL_PF_INDEX] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);

            byte[] ret = new byte[myarra.Length / 8];
            myarra.CopyTo(ret, 0);
            List<byte> convertedByteList = DLMSDataStracture.ReverseBitsofByteList(ret);
            return (convertedByteList);
            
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


            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_R_Ph_CURR_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_Y_Ph_CURR_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_B_Ph_CURR_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_R_Ph_VOLT_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_Y_Ph_VOLT_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_B_Ph_VOLT_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_BLOCK_KWH_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_BLOCK_EX_KWH_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_BLOCK_KVARH_Q1_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_BLOCK_KVARH_Q2_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_BLOCK_KVARH_Q3_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_BLOCK_KVARH_Q4_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_BLOCK_KVAH_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_BLOCK_EX_KVAH_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_BLOCK_RPH_KWH_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_BLOCK_YPH_KWH_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_BLOCK_BPH_KWH_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_AVG_FREQUENCY_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_TAMPER_FLAG]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_TOTAL_CURR_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_AVG_NEU_CURR_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_THDV_RPH_PEAK_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_THDV_YPH_PEAK_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_THDV_BPH_PEAK_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_THDI_RPH_PEAK_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_THDI_YPH_PEAK_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_THDI_BPH_PEAK_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_AVG_TEMPERATURE_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_AVG_3PH_VOLT_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_AVG_RPH_PF_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_AVG_YPH_PF_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_AVG_BPH_PF_INDEX]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.LS_AVG_TOTAL_PF_INDEX]);
            
            //int dataindexByte=18;
            //if (receivedData[dataindexByte] != 0x04) return;
            
            //byte[] lsobjectData = new byte[receivedData[dataindexByte+1]];
            //Array.Copy(receivedData, 20, lsobjectData, 0, lsobjectData.Length);
            // BitArray bits = new BitArray(lsobjectData);
            //dataindexByte =0;
            //while (dataindexByte < LSCaptureobjecList.Length)
            //{
            //    LSCaptureobjecList[dataindexByte].Checked = bits[dataindexByte];
            //    dataindexByte++;
            //}
        }

        private bool IsValidLSCaptureobject()
        {
            //Control.ControlCollection objselectedOption = this.grpLSCaptureobject.Controls;
            //bool isSelected = false;
            if (lstChkLSObject.CheckedItems.Count <= 0) return false;
            else return true;
            //foreach (Control C in objselectedOption)
            //{
            //    try
            //    {
            //        if (((CheckBox)C).Checked) isSelected = true;
            //    }
            //    catch (Exception)
            //    {
            //    }
            //}
            //if (isSelected) return true;
            //else return false;
        }
        void CheckUncheckListLSObjectAllItems(bool chkStatus)
        {
            for (int listitemindex = 0; listitemindex < lstChkLSObject.Items.Count; listitemindex++)
            {
                lstChkLSObject.SetItemChecked(listitemindex, chkStatus);
            }
        }
        private void chkLSobjectAll_CheckedChanged(object sender, EventArgs e)
        {
         
            if (chkLSobjectAll.Checked) CheckUncheckListLSObjectAllItems(true);
            else CheckUncheckListLSObjectAllItems(false);
         
        }

        #endregion
        private bool ReadLoadControl()
        {
            try
            {
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.LoadControlDataStracture.LoadControlOBIS, texobjLoadControl, "0", 1M, DLMSDataStracture.LoadControlDataStracture.LoadControlClassID, DLMSDataStracture.LoadControlDataStracture.LoadControlValueAttribute)) return false;
                DisplayLoadControl(GlobalObjects.objSerialComm.ReceiveBuffer);
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }


        #region DemanItegrationPeriod


        private bool IsValidIP()
        {
            if (!chkBlockIP.Checked && !chkDemandMethod.Checked)
            {
                MessageBox.Show("Please Select Atleast one Integration Period!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            if (chkBlockIP.Checked && cmbIntegrationPeriod.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select Valid Integration Period!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            if (chkDemandMethod.Checked && cmbIntegrationPeriodMain.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select Valid Demand Type!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            if (chkDemandMethod.Checked && cmbIntegrationPeriodSub.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select Valid Sub Demand IP!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            return true;
        }
        private bool ReadIntegrationPeriod()
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                if (chkBlockIP.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.DemandIPDataStracture.DemandIPOBIS, txtboxobject, "0", 1M, DLMSDataStracture.DemandIPDataStracture.DemandIPClassID, DLMSDataStracture.DemandIPDataStracture.DemandIPValueAttribute)) return false;
                    DisplayIntegrationPeriod(GlobalObjects.objSerialComm.ReceiveBuffer);           
                }
                if (chkDemandMethod.Checked)
                {

                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingOBIS_Falcon2, txtboxobject, "0", 1M, DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingClassID, DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingValueAttribute)) return false;
                    DisplayDemandMethod(GlobalObjects.objSerialComm.ReceiveBuffer);           
                }

                  
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool WriteIntegrationPeriod()
        {
            try
            {
                if (chkBlockIP.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.DemandIPDataStracture.DemandIPValueAttribute, DLMSDataStracture.DemandIPDataStracture.DemandIPOBIS, DLMSDataStracture.DemandIPDataStracture.DemandIPClassID, DLMSDataStracture.DemandIPDataStracture.DemandIPDataType, DLMSDataStracture.DemandIPDataStracture.DemandIPDataLength, GetIPBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;

                }
                if (chkDemandMethod.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingValueAttribute, DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingOBIS_Falcon2, DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingClassID, DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingDataType_DemandMethod, DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingDataLength_DemandMethod, GetDemandMethodBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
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

        private bool IsValidIPSelection()
        {

            if (!chkBlockIP.Checked && !chkDemandMethod.Checked)
            {
                MessageBox.Show("Please Select Atleast one Integration Period!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }

            return true;
        }

        private List<byte> GetIPBytes()
        {
            int integrationPeriod = Convert.ToInt32(cmbIntegrationPeriod.Text);
            List<byte> IPbyte = new List<byte>();
            IPbyte.Add(Convert.ToByte((integrationPeriod & 0xFF00) >> 8));
            IPbyte.Add(Convert.ToByte(integrationPeriod & 0x00FF));
            return IPbyte;
        }

        private List<byte> GetDemandMethodBytes()
        {
            List<byte> IPbyte = new List<byte>();
            IPbyte.Add(0x11);
            IPbyte.Add(Convert.ToByte((cmbIntegrationPeriodMain.SelectedIndex)));
            IPbyte.Add(0x11);
            IPbyte.Add(Convert.ToByte((cmbIntegrationPeriodSub.Text)));
            return IPbyte;
        }
               
        private void DisplayIntegrationPeriod(byte[] receivedData)
        {
            try
            {
                int compValue = 0;
                compValue = (compValue | (int)receivedData[19]) << 8;
                compValue = (compValue | (int)receivedData[20]);
                cmbIntegrationPeriod.Text = Convert.ToString(compValue);
            }
            catch(Exception)
            {
                cmbIntegrationPeriod.SelectedIndex = -1;
            }

        }

        private void DisplayDemandMethod(byte[] receivedData)
        {
            cmbIntegrationPeriodMain.SelectedIndex = -1;
            cmbIntegrationPeriodSub.SelectedIndex = -1;
            int compValueS = (int)receivedData[19] >> 4;
            if (receivedData[18] == 0x02)
            {
                if (receivedData[21] <= 1) cmbIntegrationPeriodMain.SelectedIndex = receivedData[21];
                if (receivedData[23] == 0) cmbIntegrationPeriodSub.SelectedIndex = 0;
                else if (receivedData[23] == 5) cmbIntegrationPeriodSub.SelectedIndex = 1;
                else { /*Default Display*/ }
            }
            
             
        }

        private void chkBlockIP_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBlockIP.Checked) { groupDemandWithBlock.Enabled = true; }
            else { groupDemandWithBlock.Enabled = false; }
        }

        private void chkDemandMethod_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDemandMethod.Checked) { groupDemandWithSliding.Enabled = true; }
            else { groupDemandWithSliding.Enabled = false; }
        }
 
        private void chkIPSelection_CheckedChanged(object sender, EventArgs e)
        {
            // if (chkIPSelection.Checked) { chkBlockIP.Checked = true; }
            if (TVEConfigurations.Nodes["NodeIntegrationPeriod"].Checked) this.tabConfigurations.SelectedTab = tabIntegrationPeriod;
        }


        #endregion       
       
        #region DisplayParameters

        private bool ReadPushButtonDisplayParameters()
        {

            try
            {
                tabControlDisplayParams.SelectedIndex = 0;
                DisplayParamsTabSelection();
                lstSelected.Items.Clear();
                TextBox[] lstboxobject = new TextBox[] { };
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> displayPara = objdispara.GetDisplayParameterList();
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayOBIS_Falcon2, lstboxobject, "0", 1M, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayClassID, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayValueAttribute, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) { return false; }
                FillDisplayParameters(GlobalObjects.objCOSEMLIB.BlockBuffer, 1);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        private bool ReadAutoScrollDisplayParameters()
        {

            try
            {
                tabControlDisplayParams.SelectedIndex = 1;
                DisplayParamsTabSelection();
                lstSelected.Items.Clear();            
                tabConfigurations.Enabled = false;
                TextBox[] lstboxobject = new TextBox[] { };
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> displayPara = objdispara.GetDisplayParameterList();
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayOBIS_Falcon2, lstboxobject, "0", 1M, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayClassID, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayValueAttribute, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) { return false; }
                FillDisplayParameters(GlobalObjects.objCOSEMLIB.BlockBuffer, 1);
              
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }
       
        private bool ReadDispllayHR()
        {
            //---in 3Phase HR Display Parameters OBIS is Same as 1Phase Display Configuration
            try
            {
                tabControlDisplayParams.SelectedIndex = 2;
                DisplayParamsTabSelection();
                lstSelected.Items.Clear();
                TextBox[] lstboxobject = new TextBox[] { };
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> displayPara = objdispara.GetDisplayParameterList();
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.DisplayHRDataStracture.DisplayHROBIS_Falcon2, lstboxobject, "0", 1M, DLMSDataStracture.DisplayHRDataStracture.DisplayHRClassID, DLMSDataStracture.DisplayHRDataStracture.DisplayHRValueAttribute, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) { return false; }
                FillDisplayParameters(GlobalObjects.objCOSEMLIB.BlockBuffer,1);// (GlobalObjects.objSerialComm.ReceiveBuffer);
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
                tabControlDisplayParams.SelectedIndex = 0;
                DisplayParamsTabSelection();
                List<byte> displayParams = GetDisplayParametersByte();
               // displayParams.Insert(0, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayDataType);
               // if (!objLI.WriteBlockDataToMeter(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayValueAttribute, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayOBIS, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayClassID, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayDataType, displayParams.Count, displayParams, DLMSDataStracture.DataStractureRequest.SetRequest_Block)) return false;

                if (!objLI.WriteDataToMeter(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayValueAttribute, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayOBIS_Falcon2, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayClassID, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayDataType, (byte)displayParams.Count, displayParams, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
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
                tabControlDisplayParams.SelectedIndex = 1;
                DisplayParamsTabSelection();
                List<byte> displayParams = GetDisplayParametersByte();
               // displayParams.Insert(0, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayDataType);
               // if (!objLI.WriteBlockDataToMeter(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayValueAttribute, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayOBIS, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayClassID, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayDataType, displayParams.Count, displayParams, DLMSDataStracture.DataStractureRequest.SetRequest_Block)) return false;

                if (!objLI.WriteDataToMeter(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayValueAttribute, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayOBIS_Falcon2, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayClassID, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayDataType, (byte)displayParams.Count, displayParams, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
       
        private bool WriteHRDisplayParameters()
        {
            try
            {
                tabControlDisplayParams.SelectedIndex = 2;
                DisplayParamsTabSelection();
                List<byte> displayParams = GetDisplayParametersByte();
                if (!objLI.WriteDataToMeter(DLMSDataStracture.DisplayHRDataStracture.DisplayHRValueAttribute, DLMSDataStracture.DisplayHRDataStracture.DisplayHROBIS_Falcon2, DLMSDataStracture.DisplayHRDataStracture.DisplayHRClassID, DLMSDataStracture.DisplayHRDataStracture.DisplayHRDataType, (byte)displayParams.Count, displayParams, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void FillDisplayParameters(byte[] receivedData,int index)
        {
            lstSelected.Items.Clear();
            string path = AppDomain.CurrentDomain.BaseDirectory + @"\Configuration\" + StaticConstants_3Phase.File_DisplayParameters;
            if (!File.Exists(path))
            {
                MessageBox.Show("Display Parameter File Not Found!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
             
            int nParamCount = receivedData[index++];
            byte nDispParam = 0;
            int itemIDX = 0;
            while (itemIDX  < nParamCount )
            {                 
                nDispParam = receivedData[itemIDX + index];
                string resultArr = ServiceClass.ServiceInstance.GetDisplayParametersValue(xmlParaListTable, "ID", nDispParam.ToString(), "Description", path);
                if (resultArr.Length > 100) { itemIDX++; continue; }
                lstSelected.Items.Add(resultArr);
                Application.DoEvents();
                itemIDX++;
            }
            lblselecteditems.Text = "Total Selected:" + "\n          " + lstSelected.Items.Count.ToString();
        }

        private List<byte> GetDisplayParametersByte()
        {
           
            List<byte> displayParams = new List<byte>();
            string path = AppDomain.CurrentDomain.BaseDirectory + @"\Configuration\" + StaticConstants_3Phase.File_DisplayParameters;
            if (!File.Exists(path))
            {
                MessageBox.Show("Display Parameter File Not Found!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return null;
            }           
            //displayParams.Add((byte)lstSelected.Items.Count);
            for (int itemIDX = 0; itemIDX < lstSelected.Items.Count; itemIDX++)
            {
                string resultArr = ServiceClass.ServiceInstance.GetDisplayParametersValue(xmlParaListTable, "Description", lstSelected.Items[itemIDX].ToString(), "ID", path);
                if (resultArr.Length > 3) continue;
                if (int.TryParse(resultArr, out objint)) displayParams.Add((byte)Convert.ToInt16(resultArr));               
                
            }        
            return displayParams;            
        }

        bool IsvalidDisplayParameters()
        {
            if (TVEConfigurations.Nodes["NodeDisplayPushButton"].Checked)
            {
                
                if (lstDisplayPushSelected.Items.Count <= 0)
                {
                    MessageBox.Show("Select Atleast one Parameter From The Push Display List.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabDisplayParams"];
                    this.tabControlDisplayParams.SelectedTab = tabControlDisplayParams.TabPages["tabPagePushButton"];
                    return false;
                }
            }
            if (TVEConfigurations.Nodes["NodeDisplayAutoScroll"].Checked)
            {
                if (lstDisplatAutoSelected.Items.Count <= 0)
                {
                    MessageBox.Show("Select Atleast one Parameter From The Auto Scroll Display List.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabDisplayParams"];
                    this.tabControlDisplayParams.SelectedTab = tabControlDisplayParams.TabPages["tabPageScrollButton"];
                    return false;
                }
            }

            if (TVEConfigurations.Nodes["NodeDisplayHR"].Checked)
            {
                if (lstDisplatHRSelected.Items.Count <= 0)
                {
                    MessageBox.Show("Select Atleast one Parameter From The High Resolution Display List.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabDisplayParams"];
                    this.tabControlDisplayParams.SelectedTab = tabControlDisplayParams.TabPages["tabPageHighResolution"];
                    return false;
                }
            }

            return true;
        }

        private void LoadDisplayParameters()
        {

            DataSet ds = null;
            XmlDataDocument xmlDatadoc = null;
            try
            {

                xmlDatadoc = new XmlDataDocument();
                string fPath = AppDomain.CurrentDomain.BaseDirectory + @"\Configuration\" + StaticConstants_3Phase.File_DisplayParameters;
                if (!File.Exists(fPath)) return;
                xmlDatadoc.DataSet.ReadXml(fPath);
                ds = new DataSet();
                ds = xmlDatadoc.DataSet;
                lstDisplayPushAll.Items.Clear();
                lstDisplayAutoAll.Items.Clear();
                lstDisplayHRAll.Items.Clear();

                int ItemIndex = 0;
                while (ItemIndex < ds.Tables["DisplayParams"].Rows.Count)
                {
                    lstDisplayPushAll.Items.Add(ds.Tables["DisplayParams"].Rows[ItemIndex++][2].ToString());
                }
                ItemIndex = 0;
                while (ItemIndex < ds.Tables["DisplayParams1"].Rows.Count)
                {
                    lstDisplayAutoAll.Items.Add(ds.Tables["DisplayParams1"].Rows[ItemIndex++][2].ToString());
                }
                ItemIndex = 0;
                while (ItemIndex < ds.Tables["HighResolution"].Rows.Count)
                {
                    lstDisplayHRAll.Items.Add(ds.Tables["HighResolution"].Rows[ItemIndex++][2].ToString());
                }

            }
            catch (Exception ex)
            {
                //exception catched...show a message
                MessageBox.Show(ex.Message);
            }
            finally
            {
                //dispose and free memory occupied by objects
                ds.Dispose();
            }
        }

        private void btnDispMove_Click(object sender, EventArgs e)
        {
            MoveItem(lstAll, lstSelected);
            lblselecteditems.Text = "Total Selected:" + "\n          " + lstSelected.Items.Count.ToString();
        }

        private void btnDispMoveAll_Click(object sender, EventArgs e)
        {
            MoveAll(lstAll, lstSelected);
            lblselecteditems.Text = "Total Selected:" + "\n          " + lstSelected.Items.Count.ToString();
        }

        private void btnDispRemove_Click(object sender, EventArgs e)
        {
            RemoveItem(lstAll, lstSelected);
            lblselecteditems.Text = "Total Selected:" + "\n          " + lstSelected.Items.Count.ToString();
        }

        private void btnDispRemoveAll_Click(object sender, EventArgs e)
        {
            lstSelected.Items.Clear();
            lblselecteditems.Text = "Total Selected:" + "\n          " + lstSelected.Items.Count.ToString();
        }

        private void btnDispMoveUP_Click(object sender, EventArgs e)
        {
            MoveLstItemsUp(lstSelected);
        }

        private void btnDispMoveDown_Click(object sender, EventArgs e)
        {
            MoveLstItemsDown(lstSelected);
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
                if (ISItemAlreadySelected(item.ToString())) continue;
                if (lstSelect.SelectedIndex >= 0) lstSelect.Items.Insert(++SelectedIdx, item);
                else lstSelect.Items.Add(item);
            }
            lstTotal.SelectedIndex = -1;
            lstSelect.SelectedIndex = -1;
            if (lstSelect.Items.Count >= SelectedIdx) lstSelect.SelectedIndex = SelectedIdx;
            if (lstAllIdx < lstTotal.Items.Count) lstTotal.SelectedIndex = lstAllIdx;
            lstTotal.Focus();
        }

        private bool ISItemAlreadySelected(string selecteditem)
        {
            int index = lstSelected.FindString(selecteditem, -1);
            if (index >= 0) return true;
            else return false;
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
                else
                {
                    MessageBox.Show("Please Select an Item To Move ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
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
                else
                {
                    MessageBox.Show("Please Select an Item To Move ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable To Move Item", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void tabControlDisplayParams_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayParamsTabSelection();
        }

        private void DisplayParamsTabSelection()
        {
            if (tabControlDisplayParams.SelectedIndex == 0)
            {
                lstAll = lstDisplayPushAll;
                lstSelected = lstDisplayPushSelected;
                lblselecteditems = lblPushParaTotalSelected;
                xmlParaListTable = "DisplayParams";
            }
            if (tabControlDisplayParams.SelectedIndex == 1)
            {
                lstAll = lstDisplayAutoAll;
                lstSelected = lstDisplatAutoSelected;
                lblselecteditems = lblAutoParaTotalSelected;
                xmlParaListTable = "DisplayParams1";
            }
            if (tabControlDisplayParams.SelectedIndex == 2)
            {
                lstAll = lstDisplayHRAll;
                lstSelected = lstDisplatHRSelected;
                lblselecteditems = lblHRParaTotalSelected;
                xmlParaListTable = "HighResolution";
            }
        }       

        #endregion

        #region DisplayTimeout


        private bool ReadDisplayTimeout()
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.DisplayTimeoutDataStracture.DisplayTimeoutOBIS, txtboxobject, "0", 1M, DLMSDataStracture.DisplayTimeoutDataStracture.DisplayTimeoutClassID, DLMSDataStracture.DisplayTimeoutDataStracture.DisplayTimeoutValueAttribute)) return false;
                    DisplayDisplayTimeout(GlobalObjects.objSerialComm.ReceiveBuffer);
                
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
            

        private bool WriteDisplayTimeout()
        {
            try
            {
                if (!objLI.WriteDataToMeter(DLMSDataStracture.DisplayTimeoutDataStracture.DisplayTimeoutValueAttribute, DLMSDataStracture.DisplayTimeoutDataStracture.DisplayTimeoutOBIS, DLMSDataStracture.DisplayTimeoutDataStracture.DisplayTimeoutClassID, DLMSDataStracture.DisplayTimeoutDataStracture.DisplayTimeoutDataType, DLMSDataStracture.DisplayTimeoutDataStracture.DisplayTimeoutDataLength, GetDisplayTimeoutBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;

                return true;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

       
        private List<byte> GetDisplayTimeoutBytes()
        {
           

            List<byte> Disptimeoutbytes = new List<byte>();
            int autoScrollModeSelected = 0;                       
            int pushTimeout = Convert.ToInt32(txtBoxPushTimeout.Text);
            int  scrollTime =  Convert.ToInt32(txtScrollTime.Text);                      
            int  battdisptime =  Convert.ToInt32(txtBoxBattDisplTime.Text);
            int kwhdisptimeout = Convert.ToInt32(txtkwhtimeout.Text);

            if (chkBoxAutoScrollTime.Checked) autoScrollModeSelected = Convert.ToInt32(txtBoxAutoScrollTime.Text);
            Disptimeoutbytes.Add(0x12);

            Disptimeoutbytes.Add(Convert.ToByte((scrollTime & 0xFF00) >> 8));
            Disptimeoutbytes.Add(Convert.ToByte(scrollTime & 0x00FF));

            Disptimeoutbytes.Add(0x12);
            
            Disptimeoutbytes.Add(Convert.ToByte((pushTimeout & 0xFF00) >> 8));
            Disptimeoutbytes.Add(Convert.ToByte(pushTimeout & 0x00FF));

            Disptimeoutbytes.Add(0x0F);
            if (chkBoxAutoScrollTime.Checked) Disptimeoutbytes.Add(Convert.ToByte(0x1));
            else Disptimeoutbytes.Add(Convert.ToByte(0x00));

            Disptimeoutbytes.Add(0x12);
            Disptimeoutbytes.Add(Convert.ToByte((autoScrollModeSelected & 0xFF00) >> 8));
            Disptimeoutbytes.Add(Convert.ToByte(autoScrollModeSelected & 0x00FF));

            Disptimeoutbytes.Add(0x12);
            battdisptime = 60; //---Default hardcoded as not used in Falcon 2
            Disptimeoutbytes.Add(Convert.ToByte((battdisptime & 0xFF00) >> 8));
            Disptimeoutbytes.Add(Convert.ToByte(battdisptime & 0x00FF));

            Disptimeoutbytes.Add(0x12);
            Disptimeoutbytes.Add(Convert.ToByte((kwhdisptimeout & 0xFF00) >> 8));
            Disptimeoutbytes.Add(Convert.ToByte(kwhdisptimeout & 0x00FF));

            return Disptimeoutbytes;
        }
             
        private void DisplayDisplayTimeout(byte[] receivedData)
        {
            
            int scrollTime = 0;
            int pushTimeout = 0;
            int autoScrollTime = 0;
            int battdisptime = 0;
            int khwtimeout = 0;
            
            scrollTime = Convert.ToInt32((receivedData[0x15] << 8) | (receivedData[0x16]));

            pushTimeout = Convert.ToInt32((receivedData[0x18] << 8) | (receivedData[0x19]));

            if (receivedData[0x1B] == 0)
            {
                chkBoxAutoScrollTime.Checked = false;
                txtBoxAutoScrollTime.Enabled = false;
            }
            else
            {
                chkBoxAutoScrollTime.Checked = true;
                txtBoxAutoScrollTime.Enabled = true;
            }

            autoScrollTime = Convert.ToInt32(((receivedData[0x1D]) << 8) | (receivedData[0x1E]));

            battdisptime = Convert.ToInt32(((receivedData[0x20]) << 8) | (receivedData[0x21]));

            khwtimeout = Convert.ToInt32(((receivedData[0x23]) << 8) | (receivedData[0x24]));

            txtScrollTime.Text = scrollTime.ToString();
            txtBoxPushTimeout.Text = pushTimeout.ToString();
            txtBoxBattDisplTime.Text = battdisptime.ToString();
             
            txtkwhtimeout.Text = khwtimeout.ToString();
            if (autoScrollTime != 0)
            {
                txtBoxAutoScrollTime.Text = autoScrollTime.ToString();
            }
       

        }


        private bool IsValidDisplayTimeout()
        {
           
                int objint;
                int AutoScrollTime = 0;
                if (!int.TryParse(txtScrollTime.Text, out objint)) { txtScrollTime.Focus(); return false; }
                int ScrollTime = Convert.ToInt32(txtScrollTime.Text);
                if (ScrollTime < 1 || ScrollTime > 300) { txtScrollTime.Focus(); return false; }

                if (chkBoxAutoScrollTime.Checked)
                {
                    if (!int.TryParse(txtBoxAutoScrollTime.Text, out objint)) { txtBoxAutoScrollTime.Focus(); return false; }
                    AutoScrollTime = Convert.ToInt32(txtBoxAutoScrollTime.Text);
                    if (AutoScrollTime < 1 || AutoScrollTime > 600) { txtBoxAutoScrollTime.Focus(); return false; }
                }

                if (!int.TryParse(txtBoxPushTimeout.Text, out objint)) { txtBoxPushTimeout.Focus(); return false; }
                int PushTimeout = Convert.ToInt32(txtBoxPushTimeout.Text);
                if (PushTimeout < 1 || PushTimeout > 900) { txtBoxPushTimeout.Focus(); return false; }

               // if (!int.TryParse(txtBoxBattDisplTime.Text, out objint)) { txtBoxBattDisplTime.Focus(); return false; }
               // int BattDisplTime = Convert.ToInt32(txtBoxBattDisplTime.Text);
               // if (BattDisplTime < 3 || BattDisplTime > 600) { txtBoxBattDisplTime.Focus(); return false; }

                if (txtkwhtimeout.Text.Trim().Length <= 0) txtkwhtimeout.Text = txtScrollTime.Text;//----IF  kwh time out value blank then send same value of  "Scroll Time" to  "kwh time out"
                if (!int.TryParse(txtkwhtimeout.Text, out objint)) { txtkwhtimeout.Focus(); return false; }
                int kwhdisplyTime = Convert.ToInt32(txtkwhtimeout.Text);
                if (kwhdisplyTime < 1 || kwhdisplyTime > 300) { txtkwhtimeout.Focus(); return false; }
               
            return true;
        }

        private void txtBoxScrollTime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtBoxPushTimeout_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtBoxAutoScrollTime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtBoxBattDisplTime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void chkBoxAutoScrollTime_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBoxAutoScrollTime.Checked) txtBoxAutoScrollTime.Enabled = true;
            else txtBoxAutoScrollTime.Enabled = false;
        }
        #endregion
 
        #region BillingonLCD


        private bool ReadBillingonLCD()
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.BillingonLCDDataStracture.BillingonLCDOBIS, txtboxobject, "0", 1M, DLMSDataStracture.BillingonLCDDataStracture.BillingonLCDClassID, DLMSDataStracture.BillingonLCDDataStracture.BillingonLCDValueAttribute)) return false;
                DisplayBillingonLCD(GlobalObjects.objSerialComm.ReceiveBuffer);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool WriteBillingonLCD()
        {
            try
            {
                if (!objLI.WriteDataToMeter(DLMSDataStracture.BillingonLCDDataStracture.BillingonLCDValueAttribute, DLMSDataStracture.BillingonLCDDataStracture.BillingonLCDOBIS, DLMSDataStracture.BillingonLCDDataStracture.BillingonLCDClassID, DLMSDataStracture.BillingonLCDDataStracture.BillingonLCDDataType, DLMSDataStracture.BillingonLCDDataStracture.BillingonLCDDataLength, GetBillingonLCDBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;

                return true;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<byte> GetBillingonLCDBytes()
        {
            List<byte> BillingonLCDBytes = new List<byte>();
            BillingonLCDBytes.Add(Convert.ToByte(txtNumberofbillinginAutoScroll.Text.Trim()));
            BillingonLCDBytes.Add(Convert.ToByte(txtNumberofbillinginPushMode.Text.Trim()));
            return BillingonLCDBytes;
        }

        private void DisplayBillingonLCD(byte[] receivedData)
        {

            if (receivedData[20] != 0x00) txtNumberofbillinginAutoScroll.Text = Convert.ToString(receivedData[20]);
            else return;
             
            if (receivedData[21] != 0x00)txtNumberofbillinginPushMode.Text = Convert.ToString(receivedData[21]);
            else return;          


        }

        private bool IsValidBillingonLCD()
        {
            int objint;            
            if (!int.TryParse(txtNumberofbillinginAutoScroll.Text, out objint)) return false;
            if (!int.TryParse(txtNumberofbillinginPushMode.Text, out objint)) return false;
            
            int NumberofbillinginAutoScroll = Convert.ToInt32(txtNumberofbillinginAutoScroll.Text);
            int NumberofbillinginPushMode = Convert.ToInt32(txtNumberofbillinginPushMode.Text);
          
            if (NumberofbillinginAutoScroll < 1 || NumberofbillinginAutoScroll > 12) return false;
            if (NumberofbillinginPushMode < 1 || NumberofbillinginPushMode > 12) return false;
           
            return true;
        }
        private void txtNumberofbillinginAutoScroll_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtNumberofbillinginPushMode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }


        #endregion

        #region ManufactureYear


        private bool ReadManufactureYear()
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearOBIS, txtboxobject, "0", 1M, DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearClassID, DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearValueAttribute)) return false;
                DisplayManufactureYear(GlobalObjects.objSerialComm.ReceiveBuffer);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool WriteManufactureYear()
        {
            try
            {

                if (!objLI.WriteDataToMeter(DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearValueAttribute, DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearOBIS, DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearClassID, DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearDataType, DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearDataLength, GetManufactureYearBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<byte> GetManufactureYearBytes()
        {
           // int LockoutTime = Convert.ToInt32(cmbManufactureYear.Text);
            List<byte> LockoutTimebyte = new List<byte>();
            //LockoutTimebyte.Add(Convert.ToByte((LockoutTime & 0xFF00) >> 8));
            //LockoutTimebyte.Add(Convert.ToByte(LockoutTime & 0x00FF));
            return LockoutTimebyte;
        }



        private void DisplayManufactureYear(byte[] receivedData)
        {
            //int compValue = 0;
            //compValue = (compValue | (int)receivedData[19]) << 8;
            //compValue = (compValue | (int)receivedData[20]);
            //cmbManufactureYear.Text = Convert.ToString(compValue);
        }

        private bool IsValidManufactureYear()
        {
            //if (cmbManufactureYear.SelectedIndex < 0) return false;
            return true;
        }


        #endregion

        #region TamperCompartment

        private bool ReadTamperCompartment()
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperCompartmentDataStracture.TamperCompartmentOBIS, txtboxobject, "0", 1M, DLMSDataStracture.TamperCompartmentDataStracture.TamperCompartmentClassID, DLMSDataStracture.TamperCompartmentDataStracture.TamperCompartmentValueAttribute)) return false;
                DisplayTamperCompartment(GlobalObjects.objSerialComm.ReceiveBuffer);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool WriteTamperCompartment()
        {
            try
            {
                if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperCompartmentDataStracture.TamperCompartmentValueAttribute, DLMSDataStracture.TamperCompartmentDataStracture.TamperCompartmentOBIS, DLMSDataStracture.TamperCompartmentDataStracture.TamperCompartmentClassID, DLMSDataStracture.TamperCompartmentDataStracture.TamperCompartmentDataType, DLMSDataStracture.TamperCompartmentDataStracture.TamperCompartmentDataLength, GetTamperCompartmentBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<byte> GetTamperCompartmentBytes()
        {
            int objint;
            List<byte> TamperCompartmentBytes = new List<byte>();

            if (int.TryParse(txtBoxCompartment1.Text, out objint))
            {
                TamperCompartmentBytes.Add(Convert.ToByte((Convert.ToInt32(txtBoxCompartment1.Text) & 0xFF00) >> 8));
                TamperCompartmentBytes.Add(Convert.ToByte((Convert.ToInt32(txtBoxCompartment1.Text) & 0x00FF)));
            }
            else { TamperCompartmentBytes.Add(0x00); TamperCompartmentBytes.Add(0x00); }

            if (int.TryParse(txtBoxCompartment2.Text, out objint))
            {
                TamperCompartmentBytes.Add(Convert.ToByte(((Convert.ToInt32(txtBoxCompartment2.Text) & 0xFF00) >> 8)));
                TamperCompartmentBytes.Add(Convert.ToByte((Convert.ToInt32(txtBoxCompartment2.Text) & 0x00FF)));
            }
            else { TamperCompartmentBytes.Add(0x00); TamperCompartmentBytes.Add(0x00); }


            if (int.TryParse(txtBoxCompartment3.Text, out objint))
            {
                TamperCompartmentBytes.Add(Convert.ToByte(((Convert.ToInt32(txtBoxCompartment3.Text) & 0xFF00) >> 8)));
                TamperCompartmentBytes.Add(Convert.ToByte((Convert.ToInt32(txtBoxCompartment3.Text) & 0x00FF)));
            }
            else { TamperCompartmentBytes.Add(0x00); TamperCompartmentBytes.Add(0x00); }

            if (int.TryParse(txtBoxCompartment4.Text, out objint))
            {
                TamperCompartmentBytes.Add(Convert.ToByte(((Convert.ToInt32(txtBoxCompartment4.Text) & 0xFF00) >> 8)));
                TamperCompartmentBytes.Add(Convert.ToByte((Convert.ToInt32(txtBoxCompartment4.Text) & 0x00FF)));
            }
            else { TamperCompartmentBytes.Add(0x00); TamperCompartmentBytes.Add(0x00); }

            if (int.TryParse(txtBoxCompartment5.Text, out objint))
            {
                TamperCompartmentBytes.Add(Convert.ToByte(((Convert.ToInt32(txtBoxCompartment5.Text) & 0xFF00) >> 8)));
                TamperCompartmentBytes.Add(Convert.ToByte((Convert.ToInt32(txtBoxCompartment5.Text) & 0x00FF)));
            }
            else { TamperCompartmentBytes.Add(0x00); TamperCompartmentBytes.Add(0x00); }

            if (int.TryParse(txtBoxCompartment6.Text, out objint))
            {
                TamperCompartmentBytes.Add(Convert.ToByte(((Convert.ToInt32(txtBoxCompartment6.Text) & 0xFF00) >> 8)));
                TamperCompartmentBytes.Add(Convert.ToByte((Convert.ToInt32(txtBoxCompartment6.Text) & 0x00FF)));
            }
            else { TamperCompartmentBytes.Add(0x00); TamperCompartmentBytes.Add(0x00); }

            if (int.TryParse(txtBoxCompartment7.Text, out objint))
            {
                TamperCompartmentBytes.Add(Convert.ToByte(((Convert.ToInt32(txtBoxCompartment7.Text) & 0xFF00) >> 8)));
                TamperCompartmentBytes.Add(Convert.ToByte((Convert.ToInt32(txtBoxCompartment7.Text) & 0x00FF)));
            }
            else { TamperCompartmentBytes.Add(0x00); TamperCompartmentBytes.Add(0x00); }

            if (rdConnectDisconnectCompartment.Checked && int.TryParse(txtBoxCompartment8.Text, out objint))
            {
                TamperCompartmentBytes.Add(Convert.ToByte(((Convert.ToInt32(txtBoxCompartment8.Text) & 0xFF00) >> 8)));
                TamperCompartmentBytes.Add(Convert.ToByte((Convert.ToInt32(txtBoxCompartment8.Text) & 0x00FF)));
            }
            else
            {
                TamperCompartmentBytes.Add(0x00);
                TamperCompartmentBytes.Add(0x00);
            }
            if (rdDIDO.Checked && int.TryParse(txtBoxCompartment9.Text, out objint))
            {
                TamperCompartmentBytes.Add(Convert.ToByte(((Convert.ToInt32(txtBoxCompartment9.Text) & 0xFF00) >> 8)));
                TamperCompartmentBytes.Add(Convert.ToByte((Convert.ToInt32(txtBoxCompartment9.Text) & 0x00FF)));
            }
            else
            {
                TamperCompartmentBytes.Add(0x00);
                TamperCompartmentBytes.Add(0x00);
            }
            return TamperCompartmentBytes;
        }

        private void DisplayTamperCompartment(byte[] receivedData)
        {
            
            int compValue = 0;

            compValue = (compValue | (int)receivedData[0x14]) << 8;
            compValue = (compValue | (int)receivedData[0x15]);
            if (compValue >= 0) txtBoxCompartment1.Text = compValue.ToString();
            else txtBoxCompartment1.Text = "";

            compValue = 0;
            compValue = (compValue | (int)receivedData[0x16]) << 8;
            compValue = (compValue | (int)receivedData[0x17]);
            if (compValue >= 0) txtBoxCompartment2.Text = compValue.ToString();
            else txtBoxCompartment2.Text = "";

            compValue = 0;
            compValue = (compValue | (int)receivedData[0x18]) << 8;
            compValue = (compValue | (int)receivedData[0x19]);
            if (compValue >= 0) txtBoxCompartment3.Text = compValue.ToString();
            else txtBoxCompartment3.Text = "";

            compValue = 0;
            compValue = (compValue | (int)receivedData[0x1A]) << 8;
            compValue = (compValue | (int)receivedData[0x1B]);
            if (compValue >= 0) txtBoxCompartment4.Text = compValue.ToString();
            else txtBoxCompartment4.Text = "";

            compValue = 0;
            compValue = (compValue | (int)receivedData[0x1C]) << 8;
            compValue = (compValue | (int)receivedData[0x1D]);
            if (compValue >= 0) txtBoxCompartment5.Text = compValue.ToString();
            else txtBoxCompartment5.Text = "";

            compValue = 0;
            compValue = (compValue | (int)receivedData[0x1E]) << 8;
            compValue = (compValue | (int)receivedData[0x1F]);
            if (compValue >= 0) txtBoxCompartment6.Text = compValue.ToString();
            else txtBoxCompartment6.Text = "";

            compValue = 0;
            compValue = (compValue | (int)receivedData[0x20]) << 8;
            compValue = (compValue | (int)receivedData[0x21]);
            if (compValue >= 0) txtBoxCompartment7.Text = compValue.ToString();
            else txtBoxCompartment7.Text = "";

            if (receivedData[19] == 18) //---Len of Compartment Byte
            {
                compValue = 0;
                compValue = (compValue | (int)receivedData[0x22]) << 8;
                compValue = (compValue | (int)receivedData[0x23]);
                if (compValue > 0){rdConnectDisconnectCompartment.Checked = true; txtBoxCompartment8.Text = compValue.ToString();}
                else {txtBoxCompartment8.Text = ""; rdConnectDisconnectCompartment.Checked = false;}
            }
            else rdConnectDisconnectCompartment.Checked = false;

            if (receivedData[19] == 18) //---Len of Compartment Byte
            {
                compValue = 0;
                compValue = (compValue | (int)receivedData[0x24]) << 8;
                compValue = (compValue | (int)receivedData[0x25]);
                if (compValue > 0) { rdDIDO.Checked = true; txtBoxCompartment9.Text = compValue.ToString(); }
                else { txtBoxCompartment9.Text = ""; rdDIDO.Checked = false; }
            }
            else rdDIDO.Checked = false;
           
        }

        private bool IsValidTamperCompartment()
        {

            int maxcount = 650; 

            if (!int.TryParse(txtBoxCompartment1.Text, out objint))return false;
            if (!int.TryParse(txtBoxCompartment2.Text, out objint))return false;
            if (!int.TryParse(txtBoxCompartment3.Text, out objint))return false;
            if (!int.TryParse(txtBoxCompartment4.Text, out objint))return false;
            if (!int.TryParse(txtBoxCompartment5.Text, out objint))return false;
            if (!int.TryParse(txtBoxCompartment6.Text, out objint))return false;
            if (!int.TryParse(txtBoxCompartment7.Text, out objint)) return false;
                      


            int compartmentVal1 =  Convert.ToInt16(txtBoxCompartment1.Text);
            int compartmentVal2 =  Convert.ToInt16(txtBoxCompartment2.Text);
            int compartmentVal3 =  Convert.ToInt16(txtBoxCompartment3.Text);
            int compartmentVal4 =  Convert.ToInt16(txtBoxCompartment4.Text);
            int compartmentVal5 =  Convert.ToInt16(txtBoxCompartment5.Text);
            int compartmentVal6 =  Convert.ToInt16(txtBoxCompartment6.Text);
            int compartmentVal7 = Convert.ToInt16(txtBoxCompartment7.Text);
            int compartmentVal8 = 0;
            int compartmentVal9 = 0;
            if (rdConnectDisconnectCompartment.Checked)
            {
                if (!int.TryParse(txtBoxCompartment8.Text, out objint)) return false;
                compartmentVal8 = Convert.ToInt16(txtBoxCompartment8.Text);
               // maxcount = 594;  
                //if(compartmentVal8 < 0 || compartmentVal8 > maxcount )return false;
            }
            if (rdDIDO.Checked)
            {
                if (!int.TryParse(txtBoxCompartment9.Text, out objint)) return false;
                compartmentVal9 = Convert.ToInt16(txtBoxCompartment9.Text);
               // maxcount = 594;
               // if (compartmentVal9 < 0 || compartmentVal9 > maxcount) return false;
            }


            int nonRolloverTamperCount = 5;
           
            if ((compartmentVal1 < 0 || compartmentVal1 > maxcount) || (compartmentVal2 < 0 || compartmentVal2 > maxcount) || (compartmentVal3 < 0 || compartmentVal3 > maxcount) || (compartmentVal4 < 0 || compartmentVal4 > maxcount) || (compartmentVal5 < 0 || compartmentVal5 > maxcount) || (compartmentVal7 < 0 || compartmentVal7 > maxcount) || (compartmentVal8 < 0 || compartmentVal8 > maxcount) || (compartmentVal9 < 0 || compartmentVal9 > maxcount)) return false;
            if (compartmentVal6 < 0 || compartmentVal6 > nonRolloverTamperCount) return false;
            //if (rdConnectDisconnectCompartment.Checked)
            //{
            if ((compartmentVal1 + compartmentVal2 + compartmentVal3 + compartmentVal4 + compartmentVal5 + compartmentVal7 + compartmentVal8 + compartmentVal9) != maxcount) return false;
            //}
            //else if (rdDIDO.Checked)
            //{
               // if ((compartmentVal1 + compartmentVal2 + compartmentVal3 + compartmentVal4 + compartmentVal5 + compartmentVal6 + compartmentVal7 + compartmentVal9) != 655) return false;
           // }
            
            return true;

        }

        
        private void txtBoxCompartment1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtBoxCompartment2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtBoxCompartment3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtBoxCompartment4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtBoxCompartment5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtBoxCompartment6_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtBoxCompartment7_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtBoxCompartment8_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }
        

        #endregion

        #region TamperThreshold

        private bool ReadIndividualTamperThreshold()
        {
                for (int nodeCount = 0; nodeCount < TVTamperThreshold.Nodes.Count; nodeCount++)
                {
                    if (!TVTamperThreshold.Nodes[nodeCount].Checked) continue;
                    if (!ReadTamperThresholdbyobis(DLMSDataStracture.TamperThresholdDataStracture.ThresholdOBIS[nodeCount], nodeCount)) return false;
                }
            return true;
    
        }


        private bool ReadTamperThresholdbyobis(byte[] obis, int icount)
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(obis, txtboxobject, "0", 1M, DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdClassID, DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdValueAttribute)) return false;
                DisplayTamperThreshold(GlobalObjects.objSerialComm.ReceiveBuffer, icount);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        
       
        
        private bool WriteIndividualTamperThreshold()
        {
                for (int nodeCount = 0; nodeCount < TVTamperThreshold.Nodes.Count; nodeCount++)
                {
                    byte thresholdDataType= DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdDataType;
                    if (!TVTamperThreshold.Nodes[nodeCount].Checked) continue;
                    if (TVTamperThreshold.Nodes[nodeCount].Name == "NodePowerOnOff") thresholdDataType = 0x12;
                    List<byte> databytes = GetIndividualTamperThresholdBytes(nodeCount);
                    if(databytes == null) continue;
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdValueAttribute, DLMSDataStracture.TamperThresholdDataStracture.ThresholdOBIS[nodeCount], DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdClassID, thresholdDataType, (byte)DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdDataLength[nodeCount], databytes, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                }
            return true;
        }


        

        private List<byte> GetIndividualTamperThresholdBytes(int iparamtype)
        {

            List<byte> TamperThresholdBytes = new List<byte>();
            byte temp = 0;
            int temp1 = 0;
            switch (iparamtype)
            {
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.MISSINGPOTPERSISTENCE:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtMPOPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtMPRPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.MISSINGPOTENTIAL:
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtMPOParam1.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtMPOParam2.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtMPRParam1.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtMPRParam2.Text, out temp) ? temp : (byte)0);
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.VOLTUNBALANCEPERSISTENCE:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtVUOPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                //   OCCURRENCE TIME

                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtVURPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                  ///   RESTORATION TIME
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.VOLTAGEUNB:
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtVUOParam1.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(Convert.ToByte(cmbVUOParam3.SelectedIndex));
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtVUOParam2.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtVUOParam3.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtVURParam1.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(Convert.ToByte(cmbVURParam3.SelectedIndex));
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtVURParam2.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtVURParam3.Text, out temp) ? temp : (byte)0);

                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.OVERVOLTPERSISTENCE:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtOVOPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtOVRPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                 //   OCCURRENCE TIME
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.OVERVOLTAGE:
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtOVOParam1.Text, out temp) ? temp : (byte)0);                 //   RESTORATION TIME
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtOVRParam1.Text, out temp) ? temp : (byte)0);
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.LOWVOLTPERSISTENCE:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtLVOPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtLVRPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                 //   OCCURRENCE TIME
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.LOWVOLTAGE:
                    TamperThresholdBytes.Add(0x11); 
                    TamperThresholdBytes.Add(byte.TryParse(txtLVOParam1.Text, out temp) ? temp : (byte)0);                 ///   RESTORATION TIME
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtLVRParam1.Text, out temp) ? temp : (byte)0);
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.CURRENTREVERSALPERSISTENCE:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtCTROPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtCTRRPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME

                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.CURRENTREVERSAL:
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtCTROParam1.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add((byte)((int)(Convert.ToDecimal(txtCTROParam2.Text) * 10)));
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtCTRRParam1.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add((byte)((int)(Convert.ToDecimal(txtCTRRParam2.Text) * 10)));
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.CTOPENPERSISTENCE:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtCTOOPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtCTORPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

                    break;

                case (int)DLMSDataStracture.TAMPERTHRESHOLD.CTOPEN:
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtCTOOParam1.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtCTOOParam2.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtCTORParam1.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtCTORParam2.Text, out temp) ? temp : (byte)0);
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.CTBYPASSPERSISTENCE:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtCTBOPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtCTBRPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                 //   OCCURRENCE TIME
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.CTBYPASS:

                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtCTBOParam1.Text, out temp) ? temp : (byte)0);                 
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtCTBOParam2.Text, out temp) ? temp : (byte)0); 
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtCTBRParam1.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtCTBRParam2.Text, out temp) ? temp : (byte)0);
                    
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.OVERCURRENTPERSISTENCE:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtOCOPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtOCRPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                 //   OCCURRENCE TIME
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.OVERCURRENT:

                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtOCOParam1.Text, out temp) ? temp : (byte)0);                 //   RESTORATION TIME
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtOCRParam1.Text, out temp) ? temp : (byte)0);
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.CURRENTUNBALPERSISTENCE:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtCUOPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtCURPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME

                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.CURRENTUNBALANCE:

                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtCUOParam1.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add((byte)cmbCUOParam3.SelectedIndex);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtCUOParam2.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtCURParam1.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add((byte)cmbCURParam3.SelectedIndex);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtCURParam2.Text, out temp) ? temp : (byte)0);
                 
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.POWERONOFF:
                    //TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtPFOPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                //   OCCURRENCE TIME
                 
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.MAGNETICINFLUENCE:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtMIOPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                //   OCCURRENCE TIME

                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtMIRPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME
                    break;

                case (int)DLMSDataStracture.TAMPERTHRESHOLD.NEUTRALDISTURBANCE:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtNDOPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtNDRPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME

                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.VERYLOWPFPERSISTENCE:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtVLPFOPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtVLPFRPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.VERYLOWPF:

                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add((byte)((int)(Convert.ToDecimal(txtVLPFOParam1.Text) * 10)));
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtVLPFOParam2.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtVLPFOParam3.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add((byte)((int)(Convert.ToDecimal(txtVLPFRParam1.Text) * 10)));
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtVLPFRParam2.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtVLPFRParam3.Text, out temp) ? temp : (byte)0);
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.OVERLOAD:
                    TamperThresholdBytes.Add(0x12);                
                    temp1 = Int32.TryParse(txtoloccptime.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtolresptime.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));
                  
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.HIGHNEUTRALPERSISTENCE:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtHNeutralCurrentPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtHNeutralCurrentRestorationPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                 //   OCCURRENCE TIME
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));
                    break;

                case (int)DLMSDataStracture.TAMPERTHRESHOLD.HIGHNEUTRALCURRENT:

                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtHNCOparam.Text, out temp) ? temp : (byte)0);  //   RESTORATION TIME
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtHNCRparam.Text, out temp) ? temp : (byte)0);

                    break;
               
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.TEMPRISEPERSISTENCE:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtTempROCCPersistance.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtTempRRestorePersistance.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                 //   OCCURRENCE TIME
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));
                    break;
   
               
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.TEMPRATURERISE:
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtTempROccParam1.Text, out temp) ? temp : (byte)0);  //   RESTORATION TIME
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtTempRRestoreParam1.Text, out temp) ? temp : (byte)0);
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.INVALIDPHASEASSOCIATION:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtInvalidPhaseAssociationOCC.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtInvalidPhaseAssociationRES.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

                    break;
           };
            
            return TamperThresholdBytes;          
           
        }

        private void DisplayTamperThreshold(byte[] receivedData, int iparamindex)
        {

            int startDataindx = 18;
            string[] datavalue =new string[2];// DLMSDataStracture.DLMSDataFormator(receivedData, startDataindx, true);
            int nRowIndex = 0;
            int recordCount = receivedData[startDataindx];
            if (recordCount == 0x02) { recordCount = receivedData[startDataindx + 1]; startDataindx += 2; }
            else recordCount = 1;
            List<string> dataVal = new List<string>();
            while (nRowIndex < recordCount)
            {
                datavalue = DLMSDataStracture.DLMSDataFormator(receivedData, startDataindx, false);
                if (datavalue == null) { nRowIndex++; continue; }
                dataVal.Add(datavalue[0]);
                startDataindx = Convert.ToInt32(datavalue[1]);
                nRowIndex++;
                 
            }
            
            switch(iparamindex)
            {
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.MISSINGPOTPERSISTENCE:
                    if (dataVal.Count > 0) txtMPOPersistence.Text = dataVal[0];
                    if (dataVal.Count > 1) txtMPRPersistence.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.MISSINGPOTENTIAL:
                    if (dataVal.Count > 0) txtMPOParam1.Text = dataVal[0];
                    if (dataVal.Count > 1) txtMPOParam2.Text = dataVal[1];
                    if (dataVal.Count > 2) txtMPRParam1.Text = dataVal[2];
                    if (dataVal.Count > 3) txtMPRParam2.Text = dataVal[3];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.VOLTUNBALANCEPERSISTENCE:
                    if (dataVal.Count > 0) txtVUOPersistence.Text = dataVal[0];
                    if (dataVal.Count > 1) txtVURPersistence.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.VOLTAGEUNB:
                    if (dataVal.Count > 0) txtVUOParam1.Text = dataVal[0];
                    if (dataVal.Count > 1) cmbVUOParam3.SelectedIndex = Convert.ToInt16(dataVal[1]);
                    if (dataVal.Count > 2) txtVUOParam2.Text = dataVal[2];
                    if (dataVal.Count > 3) txtVUOParam3.Text = dataVal[3];
                    if (dataVal.Count > 4) txtVURParam1.Text = dataVal[4];
                    if (dataVal.Count > 5) cmbVURParam3.SelectedIndex = Convert.ToInt16(dataVal[5]);
                    if (dataVal.Count > 6) txtVURParam2.Text = dataVal[6];
                    if (dataVal.Count > 7) txtVURParam3.Text = dataVal[7];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.OVERVOLTPERSISTENCE:
                    if (dataVal.Count > 0) txtOVOPersistence.Text = dataVal[0];
                    if (dataVal.Count > 1) txtOVRPersistence.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.OVERVOLTAGE:
                    if (dataVal.Count > 0) txtOVOParam1.Text = dataVal[0];
                    if (dataVal.Count > 1) txtOVRParam1.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.LOWVOLTPERSISTENCE:
                    if (dataVal.Count > 0) txtLVOPersistence.Text = dataVal[0];
                    if (dataVal.Count > 1) txtLVRPersistence.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.LOWVOLTAGE:
                    if (dataVal.Count > 0) txtLVOParam1.Text = dataVal[0];
                    if (dataVal.Count > 1) txtLVRParam1.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.CURRENTREVERSALPERSISTENCE:
                    if (dataVal.Count > 0) txtCTROPersistence.Text = dataVal[0];
                    if (dataVal.Count > 1) txtCTRRPersistence.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.CURRENTREVERSAL:
                    if (dataVal.Count > 0) txtCTROParam1.Text = dataVal[0];
                    if (dataVal.Count > 1) txtCTROParam2.Text = (Convert.ToDecimal(dataVal[1]) / 10).ToString("0.0");
                    if (dataVal.Count > 2) txtCTRRParam1.Text = dataVal[2];
                    if (dataVal.Count > 3) txtCTRRParam2.Text = (Convert.ToDecimal(dataVal[3]) / 10).ToString("0.0");
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.CTOPENPERSISTENCE:
                    if (dataVal.Count > 0) txtCTOOPersistence.Text = dataVal[0];
                    if (dataVal.Count > 1) txtCTORPersistence.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.CTOPEN:
                    if (dataVal.Count > 0) txtCTOOParam1.Text = dataVal[0];
                    if (dataVal.Count > 1) txtCTOOParam2.Text = dataVal[1];
                    if (dataVal.Count > 2) txtCTORParam1.Text = dataVal[2];
                    if (dataVal.Count > 3) txtCTORParam2.Text = dataVal[3];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.CTBYPASSPERSISTENCE:
                    if (dataVal.Count > 0) txtCTBOPersistence.Text = dataVal[0];
                    if (dataVal.Count > 1) txtCTBRPersistence.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.CTBYPASS:
                    if (dataVal.Count > 0) txtCTBOParam1.Text = dataVal[0];
                    if (dataVal.Count > 1) txtCTBOParam2.Text = dataVal[1];
                    if (dataVal.Count > 2) txtCTBRParam1.Text = dataVal[2];
                    if (dataVal.Count > 3) txtCTBRParam2.Text = dataVal[3];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.OVERCURRENTPERSISTENCE:
                    if (dataVal.Count > 0) txtOCOPersistence.Text = dataVal[0];
                    if (dataVal.Count > 1) txtOCRPersistence.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.OVERCURRENT:
                    if (dataVal.Count > 0) txtOCOParam1.Text = dataVal[0];
                    if (dataVal.Count > 1) txtOCRParam1.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.CURRENTUNBALPERSISTENCE:
                    if (dataVal.Count > 0) txtCUOPersistence.Text = dataVal[0];
                    if (dataVal.Count > 1) txtCURPersistence.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.CURRENTUNBALANCE:
                    if (dataVal.Count > 0) txtCUOParam1.Text = dataVal[0];
                    if (dataVal.Count > 1) cmbCUOParam3.SelectedIndex = Convert.ToInt16(dataVal[1]);
                    if (dataVal.Count > 2) txtCUOParam2.Text = dataVal[2];
                    if (dataVal.Count > 3) txtCURParam1.Text = dataVal[3];
                    if (dataVal.Count > 4) cmbCURParam3.SelectedIndex = Convert.ToInt16(dataVal[4]);
                    if (dataVal.Count > 5) txtCURParam2.Text = dataVal[5];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.POWERONOFF:
                    if (dataVal.Count > 0) txtPFOPersistence.Text = dataVal[0];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.MAGNETICINFLUENCE:
                    if (dataVal.Count > 0) txtMIOPersistence.Text = dataVal[0];
                    if (dataVal.Count > 1) txtMIRPersistence.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.NEUTRALDISTURBANCE:
                    if (dataVal.Count > 0) txtNDOPersistence.Text = dataVal[0];
                    if (dataVal.Count > 1) txtNDRPersistence.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.VERYLOWPFPERSISTENCE:
                    if (dataVal.Count > 0) txtVLPFOPersistence.Text = dataVal[0];
                    if (dataVal.Count > 1) txtVLPFRPersistence.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.VERYLOWPF:
                    if (dataVal.Count > 0) txtVLPFOParam1.Text = (Convert.ToDecimal(dataVal[0]) / 10).ToString("0.0");
                    if (dataVal.Count > 1) txtVLPFOParam2.Text = dataVal[1];
                    if (dataVal.Count > 2) txtVLPFOParam3.Text = dataVal[2];
                    if (dataVal.Count > 3) txtVLPFRParam1.Text = (Convert.ToDecimal(dataVal[3]) / 10).ToString("0.0");
                    if (dataVal.Count > 4) txtVLPFRParam2.Text = dataVal[4];
                    if (dataVal.Count > 5) txtVLPFRParam3.Text = dataVal[5];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.OVERLOAD:
                    if (dataVal.Count > 0) txtoloccptime.Text = dataVal[0];
                    if (dataVal.Count > 1) txtolresptime.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.HIGHNEUTRALPERSISTENCE:
                    if (dataVal.Count > 0) txtHNeutralCurrentPersistence.Text = dataVal[0];
                    if (dataVal.Count > 1) txtHNeutralCurrentRestorationPersistence.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.HIGHNEUTRALCURRENT:
                    if (dataVal.Count > 0) txtHNCOparam.Text = dataVal[0];
                    if (dataVal.Count > 1) txtHNCRparam.Text = dataVal[1];
                   break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.TEMPRISEPERSISTENCE:
                    if (dataVal.Count > 0) txtTempROCCPersistance.Text = dataVal[0];
                    if (dataVal.Count > 1) txtTempRRestorePersistance.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.TEMPRATURERISE:
                    if (dataVal.Count > 0) txtTempROccParam1.Text = dataVal[0];
                    if (dataVal.Count > 1) txtTempRRestoreParam1.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD.INVALIDPHASEASSOCIATION:
                    if (dataVal.Count > 0) txtInvalidPhaseAssociationOCC.Text = dataVal[0];
                    if (dataVal.Count > 1) txtInvalidPhaseAssociationRES.Text = dataVal[1];
                    break;
           };
          
        }

        private bool IsValidTamperThreshold()
        {            
            string filePath = AppDomain.CurrentDomain.BaseDirectory + @"Configuration\" + "E450_TamperThresholdValidation.xml";
             
                    if (!File.Exists(filePath)) return false;
                    float minValue = 0, maxValue = 0;

                    #region Missing Potentioal
                    if (TVTamperThreshold.Nodes["NodeMissingPotentioalPersistence"].Checked)
                    {
                        //txtMPOPersistence.Text 
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/MissingPotential/Occurence/Param[@key=""1""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtMPOPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Missing potential persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtMPOPersistence.Focus();
                            return false;
                        }
                        //txtMPRPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/MissingPotential/Restoration/Param[@key=""4""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtMPRPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Missing potential persistence timevalue Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtMPRPersistence.Focus();
                            return false;
                        }
                    }
                    if (TVTamperThreshold.Nodes["NodeMissingPotentioalThreshold"].Checked)
                    {
                        //txtMPOParam1
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/MissingPotential/Occurence/Param[@key=""2""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtMPOParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Missing potential V < value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtMPOParam1.Focus();
                            return false;
                        }
                        //txtMPOParam2
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/MissingPotential/Occurence/Param[@key=""3""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtMPOParam2.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Missing potential V < value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtMPOParam2.Focus();
                            return false;
                        }

                        //txtMPRParam1
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/MissingPotential/Restoration/Param[@key=""5""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtMPRParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Missing potential V > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtMPRParam1.Focus();
                            return false;
                        }
                        //txtMPRParam2
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/MissingPotential/Restoration/Param[@key=""6""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtMPRParam2.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Missing potential V > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtMPRParam2.Focus();
                            return false;
                        }
                    }
                    #endregion

                    #region Voltage Unvalance
                    if (TVTamperThreshold.Nodes["NodeVoltageUnbalancePersistence"].Checked)
                    {
                        //txtVUOPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VoltageUnbalance/Occurence/Param[@key=""7""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtVUOPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Voltage unbalance persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtVUOPersistence.Focus();
                            return false;
                        }
                        //txtVURPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VoltageUnbalance/Restoration/Param[@key=""11""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtVURPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Voltage unbalance persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtVURPersistence.Focus();
                            return false;
                        }
                    }
                    if (TVTamperThreshold.Nodes["NodeVoltageUnbalanceThreshold"].Checked)
                    {
                        //txtVUOParam1
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VoltageUnbalance/Occurence/Param[@key=""8""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtVUOParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Voltage unbalance Vmax-Vmi > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtVUOParam1.Focus();
                            return false;
                        }
                        //txtVUOParam2
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VoltageUnbalance/Occurence/Param[@key=""9""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtVUOParam2.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Voltage unbalance All Voltages > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtVUOParam2.Focus();
                            return false;
                        }
                        //txtVUOParam3
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VoltageUnbalance/Occurence/Param[@key=""10""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtVUOParam3.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Voltage unbalance All Voltages > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtVUOParam3.Focus();
                            return false;
                        }
                        //txtVURParam1
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VoltageUnbalance/Restoration/Param[@key=""12""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtVURParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Voltage unbalance All Voltages > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtVURParam1.Focus();
                            return false;
                        }
                        //txtVURParam2
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VoltageUnbalance/Restoration/Param[@key=""13""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtVURParam2.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Voltage unbalance All Voltages > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtVURParam2.Focus();
                            return false;
                        }
                        //txtVURParam3
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VoltageUnbalance/Restoration/Param[@key=""14""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtVURParam3.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Voltage unbalance All Voltages > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtVURParam3.Focus();
                            return false;
                        }
                    }

                    #endregion

                    #region Over Voltage
                    if (TVTamperThreshold.Nodes["NodeOverVoltagePersistence"].Checked)
                    {
                        //txtOVOPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverVoltage/Occurence/Param[@key=""15""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtOVOPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Over voltage persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtOVOPersistence.Focus();
                            return false;
                        }
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverVoltage/Restoration/Param[@key=""17""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtOVRPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Over voltage persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtOVRPersistence.Focus();
                            return false;
                        }
                    }
                    if (TVTamperThreshold.Nodes["NodeOverVoltageThreshold"].Checked)
                    {
                        //txtOVOParam1
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverVoltage/Occurence/Param[@key=""16""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtOVOParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Over voltage Vx > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtOVOParam1.Focus();
                            return false;
                        }
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverVoltage/Restoration/Param[@key=""18""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtOVRParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Over voltage Vx < value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtOVRParam1.Focus();
                            return false;
                        }
                    }


                    #endregion

                    #region Low Voltage
                    if (TVTamperThreshold.Nodes["NodeLowVoltagePersistence"].Checked)
                    {
                        //txtLVOPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/LowVoltage/Occurence/Param[@key=""19""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtLVOPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Low voltage persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtLVOPersistence.Focus();
                            return false;
                        }

                        //txtLVRPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/LowVoltage/Restoration/Param[@key=""21""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtLVRPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Low voltage persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtLVRPersistence.Focus();
                            return false;
                        }
                    }
                    if (TVTamperThreshold.Nodes["NodeLowVoltageThreshold"].Checked)
                    {
                        //txtLVOParam1
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/LowVoltage/Occurence/Param[@key=""20""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtLVOParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Low voltage Vx > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtLVOParam1.Focus();
                            return false;
                        }
                        //txtLVRParam1
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/LowVoltage/Restoration/Param[@key=""22""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtLVRParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Low voltage Vx > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtLVRParam1.Focus();
                            return false;
                        }
                    }
                    #endregion

                    #region Current Reversal
                    
                    if (TVTamperThreshold.Nodes["NodeCurrentReversalPersistence"].Checked)
                    {
                        //txtCTROPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTReverse/Occurence/Param[@key=""23""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCTROPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("CT reverse persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCTROPersistence.Focus();
                            return false;
                        }
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTReverse/Restoration/Param[@key=""26""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCTRRPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("CT reverse persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCTRRPersistence.Focus();
                            return false;
                        }
                    }
                    if (TVTamperThreshold.Nodes["NodeCurrentReversalThreshold"].Checked)
                    {

                        //txtCTROParam1
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTReverse/Occurence/Param[@key=""24""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCTROParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("CT reverse Ix > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCTROParam1.Focus();
                            return false;
                        }
                         
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTReverse/Occurence/Param[@key=""25""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCTROParam2.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("CT reverse Ix > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCTROParam2.Focus();
                            return false;
                        }
                        //txtCTRRParam1
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTReverse/Restoration/Param[@key=""27""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCTRRParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("CT reverse Ix > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCTRRParam1.Focus();
                            return false;
                        }
                        //txtCTRRParam2
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTReverse/Restoration/Param[@key=""28""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCTRRParam2.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("CT reverse Ix > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCTRRParam2.Focus();
                            return false;
                        }
                    }
                    #endregion

                    #region CT Open
                      if (TVTamperThreshold.Nodes["NodeCTOpenPersistence"].Checked)
                    {
                        //txtCTOOPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTOpen/Occurence/Param[@key=""29""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCTOOPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("CT open persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCTOOPersistence.Focus();
                            return false;
                        }
                        //txtCTORPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTOpen/Restoration/Param[@key=""32""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCTORPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("CT open persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCTORPersistence.Focus();
                            return false;
                        }
                    }
                    if (TVTamperThreshold.Nodes["NodeCTOpenThreshold"].Checked)
                    {
                        //txtCTOOParam1
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTOpen/Occurence/Param[@key=""30""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCTOOParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("CT open Ix < value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCTOOParam1.Focus();
                            return false;
                        }
                        //txtCTOOParam2
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTOpen/Occurence/Param[@key=""31""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCTOOParam2.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("CT open Ix < value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCTOOParam2.Focus();
                            return false;
                        }
                       
                        //txtCTORParam2

                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTOpen/Restoration/Param[@key=""33""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCTORParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("CT open Ix > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCTORParam1.Focus();
                            return false;
                        }
                        //txtCTORParam1
                        // 
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTOpen/Restoration/Param[@key=""34""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCTORParam2.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("CT open Ix > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCTORParam2.Focus();
                            return false;
                        }
                    }
                    #endregion

                    #region CT ByPAss
                      if (TVTamperThreshold.Nodes["NodeCTByPassPersistence"].Checked)
                    {
                        //txtCTBOPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTBypass/Occurence/Param[@key=""35""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCTBOPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("CT bypass persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCTBOPersistence.Focus();
                            return false;
                        }
                        //txtCTBRPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTBypass/Restoration/Param[@key=""38""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCTBRPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("CT bypass persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCTBRPersistence.Focus();
                            return false;
                        }
                    }
                    if (TVTamperThreshold.Nodes["NodeCTByPassThreshold"].Checked)
                    {
                        //txtCTBOParam1
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTBypass/Occurence/Param[@key=""36""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCTBOParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("CT bypass Ibypass > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCTBOParam1.Focus();
                            return false;
                        }
                        //txtCTBOParam2
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTBypass/Occurence/Param[@key=""37""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCTBOParam2.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("CT bypass Ibypass > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCTBOParam2.Focus();
                            return false;
                        }
                      
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTBypass/Restoration/Param[@key=""39""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCTBRParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("CT bypass Ibypass < value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCTBRParam1.Focus();
                            return false;
                        }
                        //txtCTBRParam2
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTBypass/Restoration/Param[@key=""40""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCTBRParam2.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("CT bypass Imin > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCTBRParam2.Focus();
                            return false;
                        }
                    }
                    #endregion

                    #region OverCurrent
                     if (TVTamperThreshold.Nodes["NodeOverCurrentPersistence"].Checked)
                    {
                        //txtOCOPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverCurrent/Occurence/Param[@key=""41""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtOCOPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Over Current persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtOCOPersistence.Focus();
                            return false;
                        }
                        //txtOCRPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverCurrent/Restoration/Param[@key=""43""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtOCRPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Over Current persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtOCRPersistence.Focus();
                            return false;
                        }
                    }
                    if (TVTamperThreshold.Nodes["NodeOverCurrentThreshold"].Checked)
                    {
                        //txtOCOParam1
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverCurrent/Occurence/Param[@key=""42""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtOCOParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Over Current Ix > has value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtOCOParam1.Focus();
                            return false;
                        }
                       
                        //txtOCRParam1
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverCurrent/Restoration/Param[@key=""44""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtOCRParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Over Current Ix < has value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtOCRParam1.Focus();
                            return false;
                        }

                    }

                    #endregion

                    #region CurrentUnBalance
                    
                    if (TVTamperThreshold.Nodes["NodeCurrentUnbalancePersistence"].Checked)
                    {
                        //txtCUOPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CurrentUnbalance/Occurence/Param[@key=""45""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCUOPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Current unbalance persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCUOPersistence.Focus();
                            return false;
                        }
                        //txtCURPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CurrentUnbalance/Restoration/Param[@key=""48""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCURPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Current unbalance persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCURPersistence.Focus();
                            return false;
                        }
                    }
                    if (TVTamperThreshold.Nodes["NodeCurrentUnbalanceThreshold"].Checked)
                    {
                        //txtCUOParam1
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CurrentUnbalance/Occurence/Param[@key=""46""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCUOParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Current unbalance Imax - Imin > value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCUOParam1.Focus();
                            return false;
                        }
                        //txtCUOParam2
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CurrentUnbalance/Occurence/Param[@key=""47""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCUOParam2.Text, minValue, maxValue) == false)//Deep
                        {
                            MessageBox.Show("Current unbalance value Must be between " + minValue.ToString() + " and " + maxValue.ToString());
                            txtCUOParam2.Focus();
                            return false;
                        }
                       
                       // txtCURParam1
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CurrentUnbalance/Restoration/Param[@key=""49""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCURParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Current unbalance Imax - Imin < value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCURParam1.Focus();
                            return false;
                        }
                        //txtCURParam2
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CurrentUnbalance/Restoration/Param[@key=""50""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtCURParam2.Text, minValue, maxValue) == false)//Deep
                        {
                            MessageBox.Show("Current unbalance value Must be between " + minValue.ToString() + " and " + maxValue.ToString());
                            txtCURParam2.Focus();
                            return false;
                        }
                    }
                    #endregion

                    #region Power ON-OFF
                    if (TVTamperThreshold.Nodes["NodePowerOnOff"].Checked)
                    {
                        //txtPFOPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/PowerFailure/Occurence/Param[@key=""51""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtPFOPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Power failure persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtPFOPersistence.Focus();
                            return false;
                        }
                    }
                    #endregion

                    #region Mangenetic Influence
                    if (TVTamperThreshold.Nodes["NodeMagneticInfluence"].Checked)
                    {
                        //txtMIOPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/MagneticInfluence/Occurence/Param[@key=""53""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtMIOPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Magnetic influence persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtMIOPersistence.Focus();
                            return false;
                        }
                        //txtMIRPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/MagneticInfluence/Restoration/Param[@key=""54""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtMIRPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Magnetic influence persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtMIRPersistence.Focus();
                            return false;
                        }

                    }
                     #endregion

                    #region Neutral Disturbance
                    if (TVTamperThreshold.Nodes["NodeNeutralDisturbance"].Checked)
                    {
                        //txtNDOPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/NeutralDisturbance/Occurence/Param[@key=""55""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtNDOPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Neutral disturbance persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtNDOPersistence.Focus();
                            return false;
                        }
                        //txtNDRPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/NeutralDisturbance/Restoration/Param[@key=""56""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtNDRPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Neutral disturbance persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtNDRPersistence.Focus();
                            return false;
                        }
                    }
                    #endregion

                    #region Very Low PF
                        if (TVTamperThreshold.Nodes["NodeVeryLowPFPersistence"].Checked)
                    {
                        //txtVLPFOPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VeryLowPF/Occurence/Param[@key=""57""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtVLPFOPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Very low PF persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtVLPFOPersistence.Focus();
                            return false;
                        }
                        //txtVLPFRPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VeryLowPF/Restoration/Param[@key=""61""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtVLPFRPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Very low PF persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtVLPFRPersistence.Focus();
                            return false;
                        }
                    }
                    if (TVTamperThreshold.Nodes["NodeVeryLowPFThreshold"].Checked)
                    {

                        //txtVLPFOParam1
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VeryLowPF/Occurence/Param[@key=""58""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtVLPFOParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Very low PF : value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtVLPFOParam1.Focus();
                            return false;
                        }
                        //txtVLPFOParam2
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VeryLowPF/Occurence/Param[@key=""59""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtVLPFOParam2.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Very low PF : value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtVLPFOParam2.Focus();
                            return false;
                        }
                        //txtVLPFOParam3
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VeryLowPF/Occurence/Param[@key=""60""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtVLPFOParam3.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Very low PF : value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtVLPFOParam3.Focus();
                            return false;
                        }
                      
                        //txtVLPFRParam1
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VeryLowPF/Restoration/Param[@key=""62""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtVLPFRParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Very low PF : value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtVLPFRParam1.Focus();
                            return false;
                        }
                        //txtVLPFRParam2
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VeryLowPF/Restoration/Param[@key=""63""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtVLPFRParam2.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Very low PF : value value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtVLPFRParam2.Focus();
                            return false;
                        }
                        //txtVLPFRParam3
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VeryLowPF/Restoration/Param[@key=""64""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtVLPFRParam3.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Very low PF : value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtVLPFRParam3.Focus();
                            return false;
                        }

                    }
                     #endregion

                    #region Over Load
                    
                    if (TVTamperThreshold.Nodes["NodeOverLoad"].Checked)
                    {

                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/Overvoltage/Occurence/Param[@key=""65""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtoloccptime.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Overload occurrence persistence time has invalid value, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtoloccptime.Focus();
                            return false;
                        }
                     
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/Overvoltage/Restoration/Param[@key=""66""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtolresptime.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Overload restoration time has invalid value, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtolresptime.Focus();
                            return false;
                        }

                    }
                    #endregion

                    #region High Neutral Current
                    
                    if (TVTamperThreshold.Nodes["NodeHighNeutralCurrentPersistence"].Checked)
                    {
                        //txtHNeutralCurrentPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/HighNeutralCurrent/Occurence/Param[@key=""67""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtHNeutralCurrentPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("High Neutral Current persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtHNeutralCurrentPersistence.Focus();
                            return false;
                        }
                        //txtHNeutralCurrentRestorationPersistence
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/HighNeutralCurrent/Restoration/Param[@key=""69""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtHNeutralCurrentRestorationPersistence.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("High Neutral Current persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtHNeutralCurrentRestorationPersistence.Focus();
                            return false;
                        }
                    }
                    if (TVTamperThreshold.Nodes["NodeHighNeutralCurrentThreshold"].Checked)
                    {

                        //txtHNCOparam
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/HighNeutralCurrent/Occurence/Param[@key=""68""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtHNCOparam.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("High Neutral Current value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtHNCOparam.Focus();
                            return false;
                        }

                        //txtHNCRparam
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/HighNeutralCurrent/Restoration/Param[@key=""70""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtHNCRparam.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("High Neutral Current value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtHNCRparam.Focus();
                            return false;
                        }

                    }

                    #endregion

                    #region Temperature Rise
                    
                    if (TVTamperThreshold.Nodes["NodeTemperatureRisePersistence"].Checked)
                    {
                        //txtTempROCCPersistance
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/TempratureRise/Occurence/Param[@key=""71""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtTempROCCPersistance.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Temperature Rise persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtTempROCCPersistance.Focus();
                            return false;
                        }
                        //txtTempRRestorePersistance
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/TempratureRise/Restoration/Param[@key=""73""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtTempRRestorePersistance.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Temperature Rise persistence time value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtTempRRestorePersistance.Focus();
                            return false;
                        }
                    }
                    if (TVTamperThreshold.Nodes["NodeTemperatureRiseThreshold"].Checked)
                    {

                        //txtTempROccParam1
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/TempratureRise/Occurence/Param[@key=""72""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtTempROccParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Temperature Rise value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtTempROccParam1.Focus();
                            return false;
                        }

                        //txtTempRRestoreParam1
                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/TempratureRise/Restoration/Param[@key=""74""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtTempRRestoreParam1.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Temperature Rise value Must be between " + minValue.ToString() + " and " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtTempRRestoreParam1.Focus();
                            return false;
                        }

                    }

                    #endregion


                    #region Invalid Phase Association

                    if (TVTamperThreshold.Nodes["NodeInvalidPhaseAssociation"].Checked)
                    {

                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/InvalidPhaseAssociation/Occurence/Param[@key=""75""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtInvalidPhaseAssociationOCC.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Invalid Phase Association occurrence persistence time has invalid value, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtInvalidPhaseAssociationOCC.Focus();
                            return false;
                        }

                        ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/InvalidPhaseAssociation/Restoration/Param[@key=""76""]", out minValue, out maxValue, filePath);
                        if (ValueInBetween(txtInvalidPhaseAssociationRES.Text, minValue, maxValue) == false)
                        {
                            MessageBox.Show("Invalid Phase Association restoration time has invalid value, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtInvalidPhaseAssociationRES.Focus();
                            return false;
                        }

                    }
                    #endregion
                    return true;

        }

        private bool ValueInBetween(string checkValue, Single minValue, Single maxValue)
        {
            Single temp = 0;

            if (Single.TryParse(checkValue, out temp) == false)
            {
                return false;
            }

            if (temp >= minValue && temp <= maxValue)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void txtMPOPersistence_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtMPOParam1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtOVRPersistence_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtOVRParam1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtVUOPersistence_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtVUOParam1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtVUOParam2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtMPRPersistence_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtMPRParam1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtLVOPersistence_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtLVOParam1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtVURPersistence_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtVURParam1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtVURParam2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtOVOPersistence_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtOVOParam1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtLVRPersistence_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtLVRParam1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }


        #endregion

       #region Event And Alarm Log

        private bool ReadEventLog()
        {
            try
            {
                TextBox[] texboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationOBIS_EventLogFalcon2, texboxobject, "0", 1M, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationClassID, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationValueAttribute)) { return false; }
                DisplayEventLog(GlobalObjects.objSerialComm.ReceiveBuffer);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool WriteEventLog()
        {
            try
            {
                
                    List<byte> tampConfigByte = GetEventLogByte();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationValueAttribute, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationOBIS_EventLogFalcon2, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationClassID, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationDataType_EventLog, (byte)(tampConfigByte.Count*8), tampConfigByte, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                 
                
                return true;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<byte> GetEventLogByte()
        {
            UInt16 uintret = 0x00;
            BitArray myarra = new BitArray(32);
            int priority = 0;

            myarra[priority + (int)EVENTLOGBIT.Phase_Miss] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Volt_Unbalance] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Over_Voltage] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Low_Voltage] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.CT_Reverse] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.CT_Open] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.CT_Bypass] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Over_Current] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Current_Unbalance] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.PowerOnOFF] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Magnet] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.ND] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Low_PF] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.OverLoad] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.HighNeutralCurr] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Comms_Remove] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.C_Open] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.TempratureRise] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.DIDO] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Connect_DisConn] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.AbnormalFrequency] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.RelayMF] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Bad_RTC] = ISListCheckBoxItemChecked(uintret++,lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Invalid_Phase_Association] = ISListCheckBoxItemChecked(uintret++, lstChkEventLog);
           
            byte[] ret = new byte[myarra.Length / 8];
            myarra.CopyTo(ret, 0);
            List<byte> convertedByteList = DLMSDataStracture.ReverseBitsofByteList(ret);
            return (convertedByteList);

           
        }

        private void DisplayEventLog(byte[] ReceiveBuffer)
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


            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Phase_Miss]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Volt_Unbalance]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Over_Voltage]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Low_Voltage]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.CT_Reverse]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.CT_Open]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.CT_Bypass]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Over_Current]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Current_Unbalance]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.PowerOnOFF]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Magnet]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.ND]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Low_PF]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.OverLoad]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.HighNeutralCurr]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Comms_Remove]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.C_Open]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.TempratureRise]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.DIDO]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Connect_DisConn]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.AbnormalFrequency]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.RelayMF]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Bad_RTC]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Invalid_Phase_Association]);         

        }

        private void chkALLEventLog_CheckedChanged(object sender, EventArgs e)
        {
            if (chkALLEventLog.Checked) CheckUncheckListEventLogAllItems(true);
            else CheckUncheckListEventLogAllItems(false);
        }

        void CheckUncheckListEventLogAllItems(bool chkStatus)
        {
            for (int listitemindex = 0; listitemindex < lstChkEventLog.Items.Count; listitemindex++)
            {
                lstChkEventLog.SetItemChecked(listitemindex, chkStatus);
            }
        }

        #endregion

        #region  ARMButton

        private bool WriteARM()
        {
            try
            {
                if (!objLI.WriteDataToMeter(DLMSDataStracture.ARMButtonDataStracture.ARMButtonValueAttribute, DLMSDataStracture.ARMButtonDataStracture.ARMButtonOBIS, DLMSDataStracture.ARMButtonDataStracture.ARMButtonClassID, DLMSDataStracture.ARMButtonDataStracture.ARMButtonDataType, DLMSDataStracture.ARMButtonDataStracture.ARMButtonDataLength, GetARMByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        private List<byte> GetARMByte()
        {

            byte aresolutionByte = Convert.ToByte(cmbARMButton.SelectedIndex);
            List<byte> ResolutionByte = new List<byte>();
            ResolutionByte.Add(aresolutionByte);
            return ResolutionByte;


        }

        private bool ReadARM()
        {
            try
            {

                TextBox[] texboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.ARMButtonDataStracture.ARMButtonOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.ARMButtonDataStracture.ARMButtonClassID, DLMSDataStracture.ARMButtonDataStracture.ARMButtonValueAttribute)) return false;
                DisplayARMB(GlobalObjects.objSerialComm.ReceiveBuffer);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


        }

        private void DisplayARMB(byte[] receivedData)
        {
            try
            {
                byte resolutionbyte = receivedData[19];
                cmbARMButton.SelectedIndex = resolutionbyte;
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }

        }

        private bool IsValidARMB()
        {
            if (cmbARMButton.SelectedIndex < 0) return false;
            return true;
        }

        #endregion      

        #region  RS485DeviceAddress

        private bool WritePortConfigurations()
        {
            bool isallCommandPass = true;
            try
            {
                if (chkmeterPorttype.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.MeterTypeDataStructure.MeterTypeValueAttribute, DLMSDataStracture.MeterTypeDataStructure.MeterTypeOBIS_Falcon2, DLMSDataStracture.MeterTypeDataStructure.MeterTypeClassID, DLMSDataStracture.MeterTypeDataStructure.MeterTypeDataType, DLMSDataStracture.MeterTypeDataStructure.MeterTypeDataLength, GetMeterTypeByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { isallCommandPass = false; PBPCPortType.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                    else PBPCPortType.Image = APP_3Phase.Properties.Resources.Tick_View;
                }

                if(chkrs485address.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressValueAttribute, DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressOBIS, DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressClassID, DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressDataType, DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressDataLength, GetRS485DeviceAddressByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)){ isallCommandPass = false; PBPCDeviceAddress.Image = APP_3Phase.Properties.Resources.Cancel_View;}
                    else PBPCDeviceAddress.Image = APP_3Phase.Properties.Resources.Tick_View;
                }
                if (chkRJPortConfig.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationValueAttribute, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationRJOBIS, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationClassID, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationDataType, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationDataLength, GetPortConfigRJByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)){ isallCommandPass = false; PBPCRJPortLock.Image = APP_3Phase.Properties.Resources.Cancel_View;}
                    else PBPCRJPortLock.Image = APP_3Phase.Properties.Resources.Tick_View;
                }
                if (chkopticalPortConfig.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationValueAttribute, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationOPTICALOBIS, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationClassID, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationDataType, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationDataLength, GetPortConfigOpticalByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { isallCommandPass = false; PBPCOticalPortLock.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                    else PBPCOticalPortLock.Image = APP_3Phase.Properties.Resources.Tick_View;
                }
                return isallCommandPass;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        private bool ReadPortConfiguration()
        {
            bool isallCommandPass = true;
            try
            {
                TextBox[] texboxobject = new TextBox[] { };
                if (chkmeterPorttype.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.MeterTypeDataStructure.MeterTypeOBIS_Falcon2, texboxobject, "0.00", 100M, DLMSDataStracture.MeterTypeDataStructure.MeterTypeClassID, DLMSDataStracture.MeterTypeDataStructure.MeterTypeValueAttribute)) { isallCommandPass = false; PBPCPortType.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                    else
                    {
                        if (DisplayMeterTypeDetail(GlobalObjects.objSerialComm.ReceiveBuffer)) PBPCPortType.Image = APP_3Phase.Properties.Resources.Tick_View;
                        else PBPCPortType.Image = APP_3Phase.Properties.Resources.Cancel_View;
                    }
                }
                if (chkrs485address.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressClassID, DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressValueAttribute)) { isallCommandPass = false; PBPCDeviceAddress.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                    else
                    {
                        if (DisplayRS485DeviceAddress(GlobalObjects.objSerialComm.ReceiveBuffer)) PBPCDeviceAddress.Image = APP_3Phase.Properties.Resources.Tick_View;
                        else PBPCDeviceAddress.Image = APP_3Phase.Properties.Resources.Cancel_View;

                    }
                }
                if (chkRJPortConfig.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationRJOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationClassID, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationValueAttribute)) { isallCommandPass = false; PBPCRJPortLock.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                    else
                    {
                        if (DisplayPortConfigRJ(GlobalObjects.objSerialComm.ReceiveBuffer)) PBPCRJPortLock.Image = APP_3Phase.Properties.Resources.Tick_View;
                        else PBPCRJPortLock.Image = APP_3Phase.Properties.Resources.Cancel_View;
                    }
                }
                if (chkopticalPortConfig.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationOPTICALOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationClassID, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationValueAttribute)) { isallCommandPass = false; PBPCOticalPortLock.Image = APP_3Phase.Properties.Resources.Cancel_View; }
                    else
                    {
                        if (DisplayPortConfigOptical(GlobalObjects.objSerialComm.ReceiveBuffer)) PBPCOticalPortLock.Image = APP_3Phase.Properties.Resources.Tick_View;
                        else PBPCOticalPortLock.Image = APP_3Phase.Properties.Resources.Cancel_View;
                    }
                }
                return isallCommandPass;
            }
            catch (Exception ex)
            {
                return false;
            }


        }

        private List<byte> GetRS485DeviceAddressByte()
        {

            int objint;
            int RS485DeviceAddress = 0;
            if (int.TryParse(txtRS485DeviceAddress.Text, out objint)) RS485DeviceAddress = Convert.ToInt32(txtRS485DeviceAddress.Text);
            List<byte> RS485DeviceAddressbyte = new List<byte>();
            RS485DeviceAddressbyte.Add(Convert.ToByte((RS485DeviceAddress & 0xFF00) >> 8));
            RS485DeviceAddressbyte.Add(Convert.ToByte(RS485DeviceAddress & 0x00FF));
            return RS485DeviceAddressbyte;

        }

        private void chkPortConfigSelectALL_CheckedChanged(object sender, EventArgs e)
        {
            chkmeterPorttype.Checked = chkPortConfigSelectALL.Checked;
            chkrs485address.Checked = chkPortConfigSelectALL.Checked;
            chkRJPortConfig.Checked = chkPortConfigSelectALL.Checked;
            chkopticalPortConfig.Checked = chkPortConfigSelectALL.Checked;

        }

        private bool DisplayRS485DeviceAddress(byte[] receivedData)
        {
            try
            {
                int compValue = 0;
                compValue = (compValue | (int)receivedData[19]) << 8;
                compValue = (compValue | (int)receivedData[20]);
                txtRS485DeviceAddress.Text = Convert.ToString(compValue);
                return true;
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                return false;

            }

        }

        private bool DisplayPortConfigRJ(byte[] receivedData)
        {
            try
            {
                if ((int)receivedData[19] <= 1) cmbRJPortConfig.SelectedIndex = (int)receivedData[19];
                else return false;

                return true;
            }
            catch (Exception)
            {
                objLI.DisplayStatusMsg("", false);
                return false;
            }

        }

        private bool DisplayPortConfigOptical(byte[] receivedData)
        {
            try
            {
                if ((int)receivedData[19] <= 1) cmbopticalPortConfig.SelectedIndex = (int)receivedData[19];
                else return false;

                return true;
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                return false;
            }

        }

        private bool IsValidRS485DeviceAddress()
        {
            if (!ValueInBetween(txtRS485DeviceAddress.Text.Trim(), StaticConstantsCommon.RS485DeviceAddressMin, StaticConstantsCommon.RS485DeviceAddressMax))
            {
                objLI.DisplayStatusMsg("Please Enter Valid RS485 Device Address !", true);
                MessageBox.Show("Please Enter Valid RS485 Device Address !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();
                this.tabConfigurations.SelectedTab = tabRS485DeviceAddress;
                txtRS485DeviceAddress.Focus();
                return false;
            }
            else return true;
        }

        private bool WriteMeterTypeConfig()
        {
            try
            {
                if (!objLI.WriteDataToMeter(DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressValueAttribute, DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressOBIS, DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressClassID, DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressDataType, DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressDataLength, GetRS485DeviceAddressByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        private List<byte> GetMeterTypeByte()
        {
            int meterType = 0;
            meterType = cmbmetertype.SelectedIndex;
            List<byte> meterTypebyte = new List<byte>();
            meterTypebyte.Add((byte)meterType);
            return meterTypebyte;

        }

        private List<byte> GetPortConfigRJByte()
        {
            List<byte> RJPortConfigBytes = new List<byte>();
            RJPortConfigBytes.Add((byte)cmbRJPortConfig.SelectedIndex);
            return RJPortConfigBytes;

        }

        private List<byte> GetPortConfigOpticalByte()
        {
            List<byte> opticalPortConfigBytes = new List<byte>();
            opticalPortConfigBytes.Add((byte)cmbopticalPortConfig.SelectedIndex);
            return opticalPortConfigBytes;

        }
       

        private bool DisplayMeterTypeDetail(byte[] receivedData)
        {
            try
            {
                int compValue = 0;
                compValue =  (int)receivedData[19];
                if (compValue < 0 || compValue > 1)
                {
                    objLI.DisplayStatusMsg("Invalid Meter Type !", true);
                    return false;
                }
                cmbmetertype.SelectedIndex = compValue;
                return true;
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;

            }

        }

     

        private bool IsValidatedRS485()
        {

            if (!chkmeterPorttype.Checked && !chkrs485address.Checked && !chkRJPortConfig.Checked && !chkopticalPortConfig.Checked)
            {
                this.tabConfigurations.SelectedTab = tabRS485DeviceAddress;
                MessageBox.Show("Please Select any one option from Port configurations !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                return false;

            }

            return true;
        }
        #endregion      

        #region  DisconnectonMagnet

        private bool WriteDisconnectonMagnet()
        {
            try
            {
                if (!objLI.WriteDataToMeter(DLMSDataStracture.DisconnectonMagnetDataStracture.DisconnectonMagnetValueAttribute, DLMSDataStracture.DisconnectonMagnetDataStracture.DisconnectonMagnetOBIS, DLMSDataStracture.DisconnectonMagnetDataStracture.DisconnectonMagnetClassID, DLMSDataStracture.DisconnectonMagnetDataStracture.DisconnectonMagnetDataType, DLMSDataStracture.DisconnectonMagnetDataStracture.DisconnectonMagnetDataLength, GetDisconnectonMagnetByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

         private bool WriteFSModeLock()
        {
           
            try
            {
                if (!objLI.WriteDataToMeter(DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingValueAttribute, DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingOBIS, DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingClassID, DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingDataType, DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingDataLength, GetFSModeLockByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }


       
        private List<byte> GetDisconnectonMagnetByte()
        {

            byte dissmgtByte = Convert.ToByte(cmbDisconnectonMagnet.SelectedIndex);
            List<byte> disonMgtByte = new List<byte>();
            disonMgtByte.Add(dissmgtByte);
            return disonMgtByte;

        }

        private List<byte> GetFSModeLockByte()
        {
            List<byte> FSLockConfigbyte = new List<byte>();
            string Byte0 = "";//start 1 bit
            if (ChkFSMode.Checked) Byte0 = "1" + Byte0;
            else Byte0 = "0" + Byte0;
            if (ChkRTCLock.Checked) Byte0 = "1" + Byte0;
            else Byte0 = "0" + Byte0;
            Byte0 = (Convert.ToInt32(Byte0, 2)).ToString("X");
            FSLockConfigbyte.Add(Convert.ToByte(Byte0, 16));
            return FSLockConfigbyte;

        }


        private bool ReadDisconnectonMagnet()
        {
            try
            {

                TextBox[] texboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.DisconnectonMagnetDataStracture.DisconnectonMagnetOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.DisconnectonMagnetDataStracture.DisconnectonMagnetClassID, DLMSDataStracture.DisconnectonMagnetDataStracture.DisconnectonMagnetValueAttribute)) return false;
                DisplayDisconnectonMagnet(GlobalObjects.objSerialComm.ReceiveBuffer);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool ReadFSLockUnlock()
        {
            try
            {
                TextBox[] texboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingOBIS, texboxobject, "0", 1M, DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingClassID, DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingValueAttribute)) return false;
                DisplayFSModeLocking(GlobalObjects.objSerialComm.ReceiveBuffer);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void DisplayDisconnectonMagnet(byte[] receivedData)
        {
            try
            {
                byte resolutionbyte = receivedData[19];
                cmbDisconnectonMagnet.SelectedIndex = resolutionbyte;
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }
        }

        private void DisplayFSModeLocking(byte[] receivedData)
        {
            string[] configByte = new string[2];
            configByte[0] = receivedData[19].ToString("X");
            string Byte0 = Convert.ToString(Convert.ToInt32(configByte[0], 16), 2);
            Byte0 = Byte0.PadLeft(8, '0');
            if (Byte0.Substring(7, 1) == "1") ChkFSMode.Checked = true;
            else ChkFSMode.Checked = false;
            if (Byte0.Substring(6, 1) == "1") ChkRTCLock.Checked = true;
            else ChkRTCLock.Checked = false;
                 
        }

        



        private bool IsValidDisconnectonMagnet()
        {
            if (cmbDisconnectonMagnet.SelectedIndex < 0) return false;
            return true;
        }
       
        #endregion      

        #region  MeteringModeConfiguration

        private bool WriteMeteringModeConfiguration()
        {
            try
            {
                if (!objLI.WriteDataToMeter(DLMSDataStracture.MeteringModeDataStracture.MeteringModeValueAttribute, DLMSDataStracture.MeteringModeDataStracture.MeteringModeOBIS, DLMSDataStracture.MeteringModeDataStracture.MeteringModeClassID, DLMSDataStracture.MeteringModeDataStracture.MeteringModeDataType, DLMSDataStracture.MeteringModeDataStracture.MeteringModeDataLength, GetMeteringModeByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        public List<byte> GetMeteringModeByte()
        {
            List<byte> MeterMode = new List<byte>();
            MeterMode.Add((byte)cmbMeteringMode.SelectedIndex);
            return MeterMode;
        }

        private bool ReadMeteringModeConfiguration()
        {
            try
            {

                TextBox[] texboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.MeteringModeDataStracture.MeteringModeOBIS, texboxobject, "0", 1M, DLMSDataStracture.MeteringModeDataStracture.MeteringModeClassID, DLMSDataStracture.MeteringModeDataStracture.MeteringModeValueAttribute)) return false;
                 DisplayMeteringMode(GlobalObjects.objSerialComm.ReceiveBuffer);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void DisplayMeteringMode(byte[] receivedData)
        {
            try
            {
                int objintval;
                int startDataindx = 18;
                string[] datavalue = DLMSDataStracture.DLMSDataFormator(receivedData, startDataindx, true);
                if (datavalue.Length > 0)
                {
                    if (int.TryParse(datavalue[0], out objintval))
                    {
                        if (objintval < cmbMeteringMode.Items.Count) cmbMeteringMode.SelectedIndex = objintval;
                    }
                }
                 
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }
        }

        private bool IsValidMeteringModeConfiguration()
        {
            if (cmbMeteringMode.SelectedIndex < 0) return false;
            return true;
        }

        #endregion      

        #region  ESWFConfiguration

        private bool WriteESWFConfiguration()
        {
            try
            {
                if (!objLI.WriteDataToMeter(DLMSDataStracture.ESWFDataStracture.ESWFValueAttribute, DLMSDataStracture.ESWFDataStracture.ESWFOBIS, DLMSDataStracture.ESWFDataStracture.ESWFClassID, DLMSDataStracture.ESWFDataStracture.ESWFDataType, DLMSDataStracture.ESWFDataStracture.ESWFDataLength, GetESWFConfigurationByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        private bool ReadESWFConfiguration()
        {
            try
            {

                TextBox[] texboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.ESWFDataStracture.ESWFOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.ESWFDataStracture.ESWFClassID, DLMSDataStracture.ESWFDataStracture.ESWFValueAttribute)) return false;
                DisplayESWFConfiguration(GlobalObjects.objSerialComm.ReceiveBuffer);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<byte> GetESWFConfigurationByte()
        {
            UInt16 uintret = 0x00;
            BitArray myarra = new BitArray(128);
            int priority = 0;

            myarra[priority + (int)ESWFBIT.R_Phase_Voltage_missing_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Y_Phase_Voltage_missing_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.B_Phase_Voltage_missing_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Over_Voltage_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Low_Voltage_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Voltage_unbalance_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Current_Reverse_Occurrence_Restoration_and_R_Phase_Current_reverse_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Y_Phase_Current_reverse_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.B_Phase_Current_reverse_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Current_unbalance_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Current_bypass_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Over_Current_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Very_Low_PF_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Earth_Loading_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Magnet_Tamper_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Neutral_Disturbance_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Meter_Cover_Open] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Relay_Disconnected_Relay_Connected] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Last_Gasp_Occurance] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.First_Breath_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Increment_in_billing_Counter_Manual_MRI_reset] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Invalid_Phase_Association] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Current_Mis_match_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.High_Neutral_current_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Digital_Output_Operation] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Digital_Input_1_Set_Reset] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Digital_Input_2_Set_Reset] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Digital_Input_3_Set_Reset] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Digital_Input_4_Set_Reset] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Digital_Input_5_Set_Reset] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Temperature_Rise_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Over_Load_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Abnormal_frequency_Tamper_Occurance_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Single_Wire_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Plug_in_Communication_module_removal_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.R_Phase_Current_Open_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.Y_Phase_Current_Open_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
            myarra[priority + (int)ESWFBIT.B_Phase_Current_Open_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++,lstChkESWF);
        
            byte[] ret = new byte[myarra.Length / 8];
            myarra.CopyTo(ret, 0);
            List<byte> convertedByteList = DLMSDataStracture.ReverseBitsofByteList(ret);
            return (convertedByteList);
        }

        private void DisplayESWFConfiguration(byte[] ReceiveBuffer)
            {

            int dataindexByte = 18;
            if (ReceiveBuffer[dataindexByte] != 0x04) return;
            int recBytelen = ReceiveBuffer[dataindexByte + 1];
            if (ReceiveBuffer[dataindexByte + 1] == 0x81) { recBytelen = ReceiveBuffer[dataindexByte + 2]; dataindexByte += 3; }
            else dataindexByte += 2;
            byte[] lsobjectData = new byte[recBytelen/8];
            Array.Copy(ReceiveBuffer, dataindexByte, lsobjectData, 0, lsobjectData.Length);
            List<byte> convertedByteList = DLMSDataStracture.ReverseBitsofByteList(lsobjectData);
            BitArray myarra = new BitArray(convertedByteList.ToArray());

                dataindexByte = 0;
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.R_Phase_Voltage_missing_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Y_Phase_Voltage_missing_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.B_Phase_Voltage_missing_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Over_Voltage_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Low_Voltage_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Voltage_unbalance_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Current_Reverse_Occurrence_Restoration_and_R_Phase_Current_reverse_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Y_Phase_Current_reverse_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.B_Phase_Current_reverse_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Current_unbalance_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Current_bypass_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Over_Current_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Very_Low_PF_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Earth_Loading_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Magnet_Tamper_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Neutral_Disturbance_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Meter_Cover_Open]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Relay_Disconnected_Relay_Connected]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Last_Gasp_Occurance]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.First_Breath_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Increment_in_billing_Counter_Manual_MRI_reset]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Invalid_Phase_Association]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Current_Mis_match_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.High_Neutral_current_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Digital_Output_Operation]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Digital_Input_1_Set_Reset]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Digital_Input_2_Set_Reset]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Digital_Input_3_Set_Reset]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Digital_Input_4_Set_Reset]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Digital_Input_5_Set_Reset]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Temperature_Rise_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Over_Load_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Abnormal_frequency_Tamper_Occurance_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Single_Wire_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Plug_in_Communication_module_removal_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.R_Phase_Current_Open_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.Y_Phase_Current_Open_Occurrence_Restoration]);
                lstChkESWF.SetItemChecked(dataindexByte++, myarra[(int)ESWFBIT.B_Phase_Current_Open_Occurrence_Restoration]);

            
            }

        private bool ISListCheckBoxItemChecked(int itemIndex, CheckedListBox lstbox)
        {
                if (lstbox.GetItemCheckState(itemIndex) == CheckState.Checked) return true;
            else return false;
        }

        void CheckUncheckListESWFAllItems(bool chkStatus)
        {
            for (int listitemindex = 0; listitemindex < lstChkESWF.Items.Count; listitemindex++)
            {
                lstChkESWF.SetItemChecked(listitemindex, chkStatus);
            }
        }

        private bool IsValidESWFConfiguration()
        {
            if (cmbDisconnectonMagnet.SelectedIndex < 0) return false;
            return true;
        }

        private void chkESWFALL_CheckedChanged(object sender, EventArgs e)
        {
            if (chkESWFALL.Checked) CheckUncheckListESWFAllItems(true);
            else CheckUncheckListESWFAllItems(false);
        }


        #endregion      

        #region  LoadLimitConfiguration

        private bool WriteLoadLimitConfiguration()
        {
            try
            {
                if (!objLI.WriteDataToMeter(DLMSDataStracture.LoadlimitKWDataStracture.LoadlimitKWValueAttribute_threshold_normal, DLMSDataStracture.LoadlimitKWDataStracture.LoadlimitKWOBIS, DLMSDataStracture.LoadlimitKWDataStracture.LoadlimitKWClassID, DLMSDataStracture.LoadlimitKWDataStracture.LoadlimitKWDataType_threshold_normal, DLMSDataStracture.LoadlimitKWDataStracture.LoadlimitKWDataLength, GetLoadLimitConfigurationByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        private bool ReadLoadLimitConfiguration()
        {
            try
            {

                TextBox[] texboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.LoadlimitKWDataStracture.LoadlimitKWOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.LoadlimitKWDataStracture.LoadlimitKWClassID, DLMSDataStracture.LoadlimitKWDataStracture.LoadlimitKWValueAttribute_threshold_normal)) return false;
                DisplayLoadLimitConfiguration(GlobalObjects.objSerialComm.ReceiveBuffer);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<byte> GetLoadLimitConfigurationByte()
        {

            long loadlimit = Convert.ToInt64(txtLoadLimitValue.Text);
            List<byte> LoadLimitValue = new List<byte>();
            LoadLimitValue.Add(Convert.ToByte((loadlimit & 0xFF000000) >> 24));
            LoadLimitValue.Add(Convert.ToByte((loadlimit & 0xFF0000) >> 16));
            LoadLimitValue.Add(Convert.ToByte((loadlimit & 0xFF00) >> 8));
            LoadLimitValue.Add(Convert.ToByte(loadlimit & 0x00FF));
            return LoadLimitValue;

        }

        private void DisplayLoadLimitConfiguration(byte[] ReceiveBuffer)
        {
            long objlong;
            string[] datavalue = DLMSDataStracture.DLMSDataFormator(ReceiveBuffer, 18, true);
            if (datavalue.Length > 0)
            {
                if (long.TryParse(datavalue[0], out objlong)) { txtLoadLimitValue.Text = (Convert.ToInt64(datavalue[0])).ToString("0"); txtLoadLimitValue.BackColor = Color.White; }
                else { txtLoadLimitValue.Text = datavalue[0]; txtLoadLimitValue.BackColor = Color.Red; }
                
            }


        }

        private bool IsValidLoadLimitValuekW()
        {
            int objlong;

            if (int.TryParse(txtLoadLimitValue.Text.Trim(), out objlong))
            {
                if (Convert.ToInt32(txtLoadLimitValue.Text.Trim()) <= LoadLimitMax /* 7200000*/) return true;
                else return false;
            }
            else return false;
        }

        #endregion      

        #region  PaymentModeConfiguration

        private bool WritePaymentModeConfiguration()
        {
            try
            {
                if (!objLI.WriteDataToMeter(DLMSDataStracture.PaymentOpertationDataStracture.PaymentValueAttribute, DLMSDataStracture.PaymentOpertationDataStracture.PaymentModeOBIS, DLMSDataStracture.PaymentOpertationDataStracture.PaymentClassID, DLMSDataStracture.PaymentOpertationDataStracture.PaymentModeDataType, DLMSDataStracture.PaymentOpertationDataStracture.PaymentModeDataLength, GetPaymentModeConfigurationByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        private bool ReadPaymentModeConfiguration()
        {
            try
            {

                TextBox[] texboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.PaymentOpertationDataStracture.PaymentModeOBIS, texboxobject, "0", 1M, DLMSDataStracture.PaymentOpertationDataStracture.PaymentClassID, DLMSDataStracture.PaymentOpertationDataStracture.PaymentValueAttribute)) return false;
                DisplayPaymentModeConfiguration(GlobalObjects.objSerialComm.ReceiveBuffer);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<byte> GetPaymentModeConfigurationByte()
        {
            List<byte> paymentModebyte = new List<byte>();
            paymentModebyte.Add((byte)cmbPaymentMode.SelectedIndex);
            return paymentModebyte;

        }

        private void DisplayPaymentModeConfiguration(byte[] ReceiveBuffer)
        {
            if (ReceiveBuffer[19] <= 1) cmbPaymentMode.SelectedIndex = ReceiveBuffer[19];
            else cmbPaymentMode.SelectedIndex = -1;

        }

        

        #endregion      

        #region Multiplying Factor


        private bool ReadMultiplyingFactor()
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                if (chkCTRation.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CTRatioDataStracture.CTRatioOBIS, txtboxobject, "0", 1M, DLMSDataStracture.CTRatioDataStracture.CTRatioClassID, DLMSDataStracture.CTRatioDataStracture.CTRatioValueAttribute)) return false;
                    DisplayCTRatio(GlobalObjects.objSerialComm.ReceiveBuffer);
                }
                if (chkPTRatio.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.PTRatioDataStracture.PTRatioOBIS, txtboxobject, "0", 1M, DLMSDataStracture.PTRatioDataStracture.PTRatioClassID, DLMSDataStracture.PTRatioDataStracture.PTRatioValueAttribute)) return false;
                    DisplayPTRatio(GlobalObjects.objSerialComm.ReceiveBuffer);
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool WriteMultiplyingFactor()
        {
            try
            {
                if (chkCTRation.Checked)
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CTRatioDataStracture.CTRatioValueAttribute, DLMSDataStracture.CTRatioDataStracture.CTRatioOBIS, DLMSDataStracture.CTRatioDataStracture.CTRatioClassID, DLMSDataStracture.CTRatioDataStracture.CTRatioDataType, DLMSDataStracture.CTRatioDataStracture.CTRatioDataLength, GetCTRatioBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                if (chkPTRatio.Checked)
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.PTRatioDataStracture.PTRatioValueAttribute, DLMSDataStracture.PTRatioDataStracture.PTRatioOBIS, DLMSDataStracture.PTRatioDataStracture.PTRatioClassID, DLMSDataStracture.PTRatioDataStracture.PTRatioDataType, DLMSDataStracture.PTRatioDataStracture.PTRatioDataLength, GetPTRatioBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<byte> GetCTRatioBytes()
        {
            int CTRatio = Convert.ToInt32(txtCTRatio.Text);
            List<byte> CTRatiobyte = new List<byte>();
            CTRatiobyte.Add(Convert.ToByte((CTRatio & 0xFF00) >> 8));
            CTRatiobyte.Add(Convert.ToByte(CTRatio & 0x00FF));
            return CTRatiobyte;
        }

        private List<byte> GetPTRatioBytes()
        {
            int PTRatio = Convert.ToInt32(txtPTRatio.Text);
            List<byte> PTRatiobyte = new List<byte>();
            PTRatiobyte.Add(Convert.ToByte((PTRatio & 0xFF00) >> 8));
            PTRatiobyte.Add(Convert.ToByte(PTRatio & 0x00FF));
            return PTRatiobyte;
        }

        private void DisplayCTRatio(byte[] receivedData)
        {
            string[] dataValue = DLMSDataStracture.DLMSDataFormator(receivedData, 18, false);
            if (dataValue != null) txtCTRatio.Text = dataValue[0];
        }

        private void DisplayPTRatio(byte[] receivedData)
        {
            string[] dataValue = DLMSDataStracture.DLMSDataFormator(receivedData, 18, false);
            if (dataValue != null) txtPTRatio.Text = dataValue[0];
        }
      


        private bool IsValidMultiplyingFactor()
        {
            int objint;
            if (chkCTRation.Checked)
            {
                if (!int.TryParse(txtCTRatio.Text, out objint)) return false;
                int CTRatio = Convert.ToInt32(txtCTRatio.Text);
                if (CTRatio < 1 || CTRatio > 320) return false;
            }
            if (chkPTRatio.Checked)
            {
                if (!int.TryParse(txtPTRatio.Text, out objint)) return false;
                int PTRatio = Convert.ToInt32(txtPTRatio.Text);
                if (PTRatio < 1 || PTRatio > 300) return false; //---To support Sapphire HTCT
            }
            return true;
        }

        private void chkPTRatio_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPTRatio.Checked) grpPTRatio.Enabled = true;
            else grpPTRatio.Enabled = false;
        }

        private void chkCTRation_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCTRation.Checked) grpCTRatio.Enabled = true;
            else grpCTRatio.Enabled = false;
        }
        #endregion

        #region ResetsScreen

        private void ResetMagnetThreshould()
        {

               txtVUOPersistence.Text = "300";

                txtVURPersistence.Text = "300";

              //  txtVUOParam1.Text = "20";

               // cmbVUOParam3.SelectedIndex = 0x01;

                txtVUOParam1.Text = "30"; //--Default
                cmbVUOParam3.SelectedIndex = 0x01;//--Default
                txtVUOParam2.Text = "60";//--Default
                txtVUOParam3.Text = "0";//--Default

                txtVURParam1.Text = "30";//--Default
                cmbVURParam3.SelectedIndex = 0x01;//--Default
                txtVURParam2.Text = "60";//--Default
                txtVURParam3.Text = "0";//--Default
            
            
                txtOVOPersistence.Text = "300";

                txtOVRPersistence.Text = "300";

                txtOVOParam1.Text = "110";//--Default

                txtOVRParam1.Text = "110";//--Default
            
                txtLVOPersistence.Text = "300";

                txtLVRPersistence.Text = "300";

                txtLVOParam1.Text = "60";//--Default

                txtLVRParam1.Text = "60";//--Default

                txtCTBOPersistence.Text = "300";

                txtCTBRPersistence.Text = "300";

                txtCTBOParam1.Text = "20";
                txtCTBOParam2.Text = "10";

                txtCTBRParam1.Text = "20";
                txtCTBRParam2.Text = "10";

                //txtCTBRParam2.Text = "20";

                txtCTOOPersistence.Text = "300";

                txtCTORPersistence.Text = "300";

                txtCTOOParam1.Text = "1";//--Default

                txtCTORParam1.Text = "1";//--Default

                txtCTOOParam2.Text = "20";//--Default
                txtCTORParam2.Text = "20";//--Default

                txtVLPFOPersistence.Text = "300";

                txtVLPFRPersistence.Text = "300";

                txtVLPFOParam1.Text = "0.3";//--Default
                txtVLPFOParam2.Text = "30";//--Default
                txtVLPFOParam3.Text = "1";//--Default

                txtVLPFRParam1.Text = "0.3";//--Default
                txtVLPFRParam2.Text = "30";//--Default
                txtVLPFRParam3.Text = "1";//--Default

                txtPFOPersistence.Text = "5";//--Default

                txtCUOPersistence.Text = "300";

                txtCURPersistence.Text = "300";

                txtCUOParam1.Text = "30";//--Default
                txtCUOParam2.Text = "10";//--Default
                cmbCUOParam3.SelectedIndex = 0x01;//--Default

                txtCURParam1.Text = "20";//--Default
                txtCURParam2.Text = "10";//--Default
                cmbCURParam3.SelectedIndex = 0x01;//--Default


                txtOCOPersistence.Text = "300";

                txtOCRPersistence.Text = "300";

                txtOCOParam1.Text = "120";//--Default

                txtOCRParam1.Text = "108";//--Default



                txtCTROPersistence.Text = "300";

                txtCTRRPersistence.Text = "300";

                txtCTROParam1.Text = "10";//--Default
                txtCTROParam2.Text = "0.3";//--Default

                txtCTRRParam1.Text = "10";//--Default
                txtCTRRParam2.Text = "0.3";//--Default

                txtMIOPersistence.Text = "300";

                txtMIRPersistence.Text = "300";

                txtNDOPersistence.Text = "300";

                txtNDRPersistence.Text = "300";


                txtMPOPersistence.Text = "300";

                txtMPRPersistence.Text = "300";

                txtMPOParam1.Text = "30";//--Default
                txtMPOParam2.Text = "0";//--Default

                txtMPRParam1.Text = "45";//--Default
                txtMPRParam2.Text = "0";//--Default

                              txtoloccptime.Text = "300";

                txtolresptime.Text = "300";

                txtHNeutralCurrentPersistence.Text = "300";
                txtHNCOparam.Text = "120";
                txtHNeutralCurrentRestorationPersistence.Text="300";
                txtHNCRparam.Text = "100";
                 
                txtTempROCCPersistance.Text = "300";
                txtTempROccParam1.Text = "70";
                txtTempRRestorePersistance.Text = "300";
                txtTempRRestoreParam1.Text = "70";
        }

        private void ClearMagnetThreshould()
        {

            txtVUOPersistence.Text = "";

            txtVURPersistence.Text = "";

           // txtVUOParam1.Text = "";

           // cmbVUOParam3.SelectedIndex = 0x01;

            txtVUOParam1.Text = "";

           // txtVURParam1.Text = "";

           // cmbVURParam3.SelectedIndex = 0x01;

            txtVURParam1.Text = "";



            txtPFOPersistence.Text = "";



            txtOVOPersistence.Text = "";

            txtOVRPersistence.Text = "";

            txtOVOParam1.Text = "";

            txtOVRParam1.Text = "";



            txtLVOPersistence.Text = "";

            txtLVRPersistence.Text = "";

            txtLVOParam1.Text = "";

            txtLVRParam1.Text = "";



            txtCTBOPersistence.Text = "";

            txtCTBRPersistence.Text = "";
            txtCTBOParam1.Text = "";//-Default

            txtCTBOParam2.Text = "";//-Default

            txtCTBRParam1.Text = "";//-Default

            txtCTBRParam2.Text = "";//-Default



            txtCTOOPersistence.Text = "";

            txtCTORPersistence.Text = "";

           // txtCTOOParam1.Text = "";

           // txtCTORParam1.Text = "";

            //txtCTOOParam2.Text = "1";
            //txtCTORParam2.Text = "1";

            txtVLPFOPersistence.Text = "";

            txtVLPFRPersistence.Text = "";

            txtVLPFOParam1.Text = "";

            txtVLPFRParam1.Text = "";


            txtCUOPersistence.Text = "";

            txtCURPersistence.Text = "";

            txtCUOParam1.Text = "";

           //cmbCUOParam3.SelectedIndex = 0x01;

            txtCURParam1.Text = "";

          //  cmbCURParam3.SelectedIndex = 0x01;


            txtOCOPersistence.Text = "";

            txtOCRPersistence.Text = "";

            txtOCOParam1.Text = "";

            txtOCRParam1.Text = "";



            txtCTROPersistence.Text = "";

            txtCTRRPersistence.Text = "";

            txtCTROParam1.Text = "";

            txtCTRRParam1.Text = "";

            txtMIOPersistence.Text = "";

            txtMIRPersistence.Text = "";

            txtNDOPersistence.Text = "";

            txtNDRPersistence.Text = "";


            txtMPOPersistence.Text = "";

            txtMPRPersistence.Text = "";

            txtMPOParam1.Text = "";

            txtMPRParam1.Text = "";

          
        }

        #endregion    
         
        #region SaveConfigurationFile

        private string GetConfigurationCommandValue(bool isAutoSaved)
        {
            string CmdInterFrameTimeout = "", CmdInActivityTimeoutt = "", CmdkVAhSelection = "", CmdRefVoltage = "", CmdResolutionData = "", CmdBillingDateTimeData = "", CmdBillingCycleData = "", CmdMDResetLockoutTime = "", CmdLSCapturePeriod = "", CmdLSCaptureobject = "", CmdIntegrationPeriod = "", CmdDemandMethod = "", CmdDispPushButton = "", CmdDispAutoScroll = "", CmdDispHR = "", CmdDispTimeout = "", CmdLCDBacklight = "", CmdTamperComp = "", CmdTamperThreshold = "", CmdBillingonLCD = "", CmdMfgYear = "", cmdloadcontrol = "", cmdTOUPriceSlab = "", cmdEventLog = "", cmdAlarmLog = "", cmdARM = "", cmdRS485 = "", cmdPortConfigRJ = "", cmdPortConfigOptical = "", cmdDisconnonMgt = "", cmdmetertype = "", cmdTamperConfig = "", cmdFactoryConfigurabelity = "", cmdDMeteringMode = "", cmdESWF = "", cmdDLoadLimitValue = "", cmdDPaymentModeValue = "", cmdCTRatio = "", cmdPTRatio = "", cmdFSLock = "";

            if (isAutoSaved || TVEConfigurations.Nodes["NodeHDLCTimeOut"].Checked)
            {
               
                CmdInterFrameTimeout = "\n" + "<InterFrameTimeout>," + GetInterFrameTimeoutCommandValue() + ",</InterFrameTimeout>";
                CmdInActivityTimeoutt = "\n" + "<InActivityTimeout>," + GetInActivityTimeoutCommandValue() + ",</InActivityTimeout>";
            }
            if (isAutoSaved || TVEConfigurations.Nodes["NodekVAhSelection"].Checked) CmdkVAhSelection = "\n" + "<kVAhSelection>," + GetkVAhSelectionCommandValue() + ",</kVAhSelection>";
            if (isAutoSaved || TVEConfigurations.Nodes["NodeResolution"].Checked) CmdResolutionData = "\n" + "<Resolution>," + GetResolutionDataCommandValue() + ",</Resolution>";
            if (isAutoSaved || TVEConfigurations.Nodes["NodeBillingDateTime"].Checked) CmdBillingDateTimeData = "\n" + "<BillingDateTime>," + GetBillingDateTimeCommandValue() + ",</BillingDateTime>";
            if (isAutoSaved || TVEConfigurations.Nodes["NodeMDResetLockoutTime"].Checked) CmdMDResetLockoutTime = "\n" + "<MDResetLockoutTime>," + GetMDResetLockoutTimeCommandValue() + ",</MDResetLockoutTime>";
            if (isAutoSaved || TVEConfigurations.Nodes["NodeLSCapturePeriod"].Checked) CmdLSCapturePeriod = "\n" + "<SurveyIP>," + GetLSCapturePerioCommandValue() + ",</SurveyIP>";
            if (isAutoSaved || TVEConfigurations.Nodes["NodeLSCaptureObject"].Checked) CmdLSCaptureobject = "\n" + "<LSCaptureobject>," + GetLSCaptureobjectCommandValue() + ",</LSCaptureobject>";
            if (isAutoSaved || TVEConfigurations.Nodes["NodeIntegrationPeriod"].Checked)
            {
                if (isAutoSaved || chkBlockIP.Checked) CmdIntegrationPeriod = "\n" + "<DemandIP>," + GetIntegrationPeriodCommandValue() + ",</DemandIP>";
                if (isAutoSaved || chkDemandMethod.Checked) CmdDemandMethod = "\n" + "<DemandMethod>," + GetDemandMethodCommandValue() + ",</DemandMethod>";
            }
                if (isAutoSaved || TVEConfigurations.Nodes["NodeDisplayPushButton"].Checked) CmdDispPushButton = "\n" + "<PushButton>," + GetDispPushButtonCommandValue() + ",</PushButton>";
            if (isAutoSaved || TVEConfigurations.Nodes["NodeDisplayAutoScroll"].Checked) CmdDispAutoScroll = "\n" + "<AutoScroll>," + GetDispAutoScrollCommandValue() + ",</AutoScroll>";
            if (isAutoSaved || TVEConfigurations.Nodes["NodeDisplayHR"].Checked) CmdDispHR = "\n" + "<DispHR>," + GetDispHRCommandValue() + ",</DispHR>";
            if (isAutoSaved || TVEConfigurations.Nodes["NodeDisplayTimeouts"].Checked) { CmdDispTimeout = "\n" + "<DispTimeout>," + GetDispTimeoutCommandValue() + ",</DispTimeout>"; }

            if (isAutoSaved || TVEConfigurations.Nodes["NodeTamperCompartment"].Checked) CmdTamperComp = "\n" + "<TamperComp>," + GetTamperCompCommandValue() + ",</TamperComp>";
            if (isAutoSaved || TVEConfigurations.Nodes["NodeTamperThreshold"].Checked)
            {
                for (int nodeCount = 0; nodeCount < TVTamperThreshold.Nodes.Count; nodeCount++)
                {
                    if (!TVTamperThreshold.Nodes[nodeCount].Checked) continue;
                    CmdTamperThreshold += "\n" + "<" + TVTamperThreshold.Nodes[nodeCount].Name + ">," + GetTamperThresholdCommandValue(nodeCount) + ",</" + TVTamperThreshold.Nodes[nodeCount].Name + ">";
                }
            }
            if (isAutoSaved || TVEConfigurations.Nodes["NodeBillingsonLCD"].Checked) CmdBillingonLCD = "\n" + "<BillingonLCD>," + GetBillingonLCDCommandValue() + ",</BillingonLCD>";
           // if (isAutoSaved || TVEConfigurations.Nodes["NodeManufacturingYears"].Checked) CmdMfgYear = "\n" + "<MfgYear>," + GetMfgYearCommandValue() + ",</MfgYear>";//--------Removed from save as not required in csv,PMP will write & Verify manufacturing date at serialization as discussed by Production Apr 2021
            if (isAutoSaved || TVEConfigurations.Nodes["NodeLoadControl"].Checked) cmdloadcontrol = "\n" + "<LoadControl>," + GetLoadControlCommandValue() + ",</LoadControl>";
            if (isAutoSaved || TVEConfigurations.Nodes["NodeEventLog"].Checked) cmdEventLog = "\n" + "<EventLog>," + GetEventLogCommandValue() + ",</EventLog>";
            if (isAutoSaved || TVEConfigurations.Nodes["NodeARM"].Checked) cmdARM = "\n" + "<ARMBUTTON>," + GetARMCommandValue() + ",</ARMBUTTON>";
            if (isAutoSaved || TVEConfigurations.Nodes["NodePortConfigurations"].Checked)
            {
                if (isAutoSaved || chkmeterPorttype.Checked)
                    cmdmetertype = "\n" + "<MeterPortType>," + GetMeterTypeCommandValue() + ",</MeterPortType>";
                if (isAutoSaved || chkrs485address.Checked)
                    cmdRS485 = "\n" + "<RS485DeviceAddress>," + GetRS485CommandValue() + ",</RS485DeviceAddress>";
                if (isAutoSaved || chkRJPortConfig.Checked)
                    cmdPortConfigRJ = "\n" + "<RJPORTLOCKS>," + GetRJPortCommandValue() + ",</RJPORTLOCKS>";
                if (isAutoSaved || chkopticalPortConfig.Checked)
                    cmdPortConfigOptical = "\n" + "<OPTICALPORTLOCKS>," + GetOpticalPortCommandValue() + ",</OPTICALPORTLOCKS>";
                
            }
            if (isAutoSaved || TVEConfigurations.Nodes["NodeMeteringMode"].Checked) cmdDMeteringMode = "\n" + "<MeteringMode>," + GetMeteringModeCommandValue() + ",</MeteringMode>";
            if (isAutoSaved || TVEConfigurations.Nodes["NodeESWFConfiguration"].Checked) cmdESWF = "\n" + "<ESWFConfig>," + GetESWFCommandValue() + ",</ESWFConfig>";
            if (isAutoSaved || TVEConfigurations.Nodes["NodeLoadlimit"].Checked) cmdDLoadLimitValue = "\n" + "<LoadLimitValuekW>," + GetLoadLimitCommandValue() + ",</LoadLimitValuekW>";
            if (isAutoSaved || TVEConfigurations.Nodes["NodePaymentMode"].Checked) cmdDPaymentModeValue = "\n" + "<PaymentMode>," + GetPaymentModeCommandValue() + ",</PaymentMode>";
            if (isAutoSaved || TVEConfigurations.Nodes["NodeDisConnectOnMagnet"].Checked) cmdDisconnonMgt = "\n" + "<DisConnectonMagnet>," + GetDisconnectonMagnetCommandValue() + ",</DisConnectonMagnet>";
            if (isAutoSaved || TVEConfigurations.Nodes["NodeMultiplyingFactor"].Checked)
            {
                if (chkCTRation.Checked) cmdCTRatio = "\n" + "<CTRatio>," + GetCTRationCommandValue() + ",</CTRatio>";
                if (chkPTRatio.Checked) cmdPTRatio = "\n" + "<PTRatio>," + GetPTRatioCommandValue() + ",</PTRatio>";
            }
            if (TVEConfigurations.Nodes["NodeFactoryConfig"].Checked)
            {
                if (File.Exists(txtFactoryConfigPath.Text.Trim())) cmdFactoryConfigurabelity = "\n" + "<FactoryConfigurabelity>," + GetFactoryConfigurabelityCommandValue() + ",</FactoryConfigurabelity>";
            }

            if (isAutoSaved || TVEConfigurations.Nodes["NodeFSLock"].Checked) cmdFSLock = "\n" + "<FSModeLock>," + GetFSLockValue() + ",</FSModeLock>";

            string CommandValue = CmdInterFrameTimeout + CmdInActivityTimeoutt + CmdkVAhSelection + CmdRefVoltage + CmdResolutionData + CmdBillingDateTimeData + CmdBillingCycleData + cmdDPaymentModeValue + cmdDMeteringMode + CmdMDResetLockoutTime + CmdLSCapturePeriod + CmdLSCaptureobject + CmdIntegrationPeriod + CmdDemandMethod + CmdDispPushButton + CmdDispAutoScroll + CmdDispHR + CmdDispTimeout + CmdLCDBacklight + cmdTamperConfig + CmdTamperThreshold + CmdTamperComp + CmdBillingonLCD + CmdMfgYear + cmdloadcontrol + cmdTOUPriceSlab + cmdEventLog + cmdAlarmLog + cmdARM + cmdmetertype + cmdRS485 + cmdPortConfigRJ + cmdPortConfigOptical + cmdESWF + cmdDLoadLimitValue + cmdDisconnonMgt + cmdCTRatio + cmdPTRatio + cmdFactoryConfigurabelity + cmdFSLock + "\n" + "</END>";

            return CommandValue;
        }

        private string GetInterFrameTimeoutCommandValue()
        {
            string CmdInterFrameTimeout = string.Empty;
            List<byte> InterFrameTimeoutBytesList = GetInterFrameTimeoutBytes();

            int byteCnt = 0;
            while (byteCnt < InterFrameTimeoutBytesList.Count)
            {
                CmdInterFrameTimeout += InterFrameTimeoutBytesList[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }

            return DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTClassID)
               + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTOBIS)
               + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.HDLCTIMEOUTDataStracture.InterFrameTIMEOUTValueAttribute)
               + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
               + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTDataType)
               //+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTDataLength)// Length Not Required as numeric data type
                + CmdInterFrameTimeout;

        }

        private string GetInActivityTimeoutCommandValue()
        {
            string CmdInActivityTimeout = string.Empty;
            List<byte> InActivityTimeouttBytesList = GetInActivityTimeoutBytes();
           
            int byteCnt = 0;
            while (byteCnt < InActivityTimeouttBytesList.Count)
            {
                CmdInActivityTimeout += InActivityTimeouttBytesList[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }

            return DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.HDLCTIMEOUTDataStracture.InActivityTIMEOUTValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTDataType)
                //+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTDataLength)// Length Not Required as numeric data type
                + CmdInActivityTimeout;

        }

        private string GetkVAhSelectionCommandValue()
        {
            string CmdKVAHSelection = string.Empty;
            List<byte> KVAHSelectionList = GetKVAHSelectionBytes();
            int byteCnt = 0;
            while (byteCnt < KVAHSelectionList.Count)
            {
                CmdKVAHSelection += KVAHSelectionList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.KVAHSelectionDataStracture.KVAHSelectionClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.KVAHSelectionDataStracture.KVAHSelectionOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.KVAHSelectionDataStracture.KVAHSelectionValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.KVAHSelectionDataStracture.KVAHSelectionDataType)
               /* + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.KVAHSelectionDataStracture.KVAHSelectionDataLength)*/
                + CmdKVAHSelection;
        }

        
        private string GetResolutionDataCommandValue()
        {
            string CmdResolutionData = string.Empty;
            List<byte> ResolutionList = GetResolutionBytes();
            int byteCnt = 0;
            while (byteCnt < ResolutionList.Count)
            {
                CmdResolutionData += ResolutionList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ResolutionDataStracture.ResolutionClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ResolutionDataStracture.ResolutionOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ResolutionDataStracture.ResolutionValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ResolutionDataStracture.ResolutionDataType_3Phase)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ResolutionDataStracture.ResolutionDataLength_3Phase)
                + CmdResolutionData);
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

 

        private string GetMDResetLockoutTimeCommandValue()
        {
            string CmdLockoutTimeBytesData = string.Empty;
            List<byte> LockoutTimeBytesList = GetLockoutTimeBytes();
            int byteCnt = 0;
            while (byteCnt < LockoutTimeBytesList.Count)
            {
                CmdLockoutTimeBytesData += LockoutTimeBytesList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MDResetLockoutDataStracture.MDResetLockoutClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MDResetLockoutDataStracture.MDResetLockoutOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MDResetLockoutDataStracture.MDResetLockoutValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MDResetLockoutDataStracture.MDResetLockoutDataType)
               // + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MDResetLockoutDataStracture.MDResetLockoutDataLength)// Length Not Required as numeric data type
                + CmdLockoutTimeBytesData);
        }

        private string GetLSCapturePerioCommandValue()
        {
            string CmdLSCapturePeriodData = string.Empty;
            List<byte> LSCapturePeriodList = GetLSCapturePeriodBytes();
            int byteCnt = 0;
            while (byteCnt < LSCapturePeriodList.Count)
            {
                CmdLSCapturePeriodData += LSCapturePeriodList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LSCapturePeriodDataStracture.LSCapturePeriodClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LSCapturePeriodDataStracture.LSCapturePeriodOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LSCapturePeriodDataStracture.LSCapturePeriodValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LSCapturePeriodDataStracture.LSCapturePeriodDataType)
                //+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LSCapturePeriodDataStracture.LSCapturePeriodDataLength)//As Long unsigned No Len Required
                + CmdLSCapturePeriodData);
        }

        private string GetLSCaptureobjectCommandValue()
        {
            string CmdLSCaptureobjectData = string.Empty;
            List<byte> LSCaptureobjectList = GetLSCaptureobjectBytes();
            int byteCnt = 0;
            while (byteCnt < LSCaptureobjectList.Count)
            {
                CmdLSCaptureobjectData += LSCaptureobjectList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectOBIS_Falcon2)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectDataType_Falcon2)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectDataLength_Falcon2)
                + CmdLSCaptureobjectData);
        }

        private string GetIntegrationPeriodCommandValue()
        {
            string CmdIPData = string.Empty;
            List<byte> IPList =new List<byte>();
            IPList = GetIPBytes();
            int byteCnt = 0;
            while (byteCnt < IPList.Count)
            {
                CmdIPData += IPList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPDataStracture.DemandIPClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPDataStracture.DemandIPOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPDataStracture.DemandIPValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPDataStracture.DemandIPDataType)
                //+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPDataStracture.DemandIPDataLength)// Length Not Required as numeric data type
                + CmdIPData);
        }
        private string GetDemandMethodCommandValue()
        {
            string CmddemandMethodData = string.Empty;
            List<byte> DemandMethodList = new List<byte>();
            byte[] btempobis = DLMSDataStracture.DemandIPDataStracture.DemandIPOBIS;


            DemandMethodList = GetDemandMethodBytes();
            int byteCnt = 0;
            while (byteCnt < DemandMethodList.Count)
            {
                CmddemandMethodData += DemandMethodList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingOBIS_Falcon2)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPDataStracture.DemandIPValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingDataType_DemandMethod)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingDataLength_DemandMethod)
                + CmddemandMethodData);
        }    
        private string GetDispPushButtonCommandValue()
        {
            string CmdPushButtonDisplay = string.Empty;
            tabControlDisplayParams.SelectedIndex = 0;
            List<byte> PushButtonDisplay = GetDisplayParametersByte();
            int byteCnt = 0;
            while (byteCnt < PushButtonDisplay.Count)
            {
                CmdPushButtonDisplay += PushButtonDisplay[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayOBIS_Falcon2)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayDataType)
                + DLMSDataStracture.GetHexStringPatternByte((byte)PushButtonDisplay.Count)
                + CmdPushButtonDisplay;
        }

        private string GetDispAutoScrollCommandValue()
        {
            string CmdAutoScrollDisplay = string.Empty;
            tabControlDisplayParams.SelectedIndex = 1;
            List<byte> DispAutoScrollList = GetDisplayParametersByte();
            int byteCnt = 0;
            while (byteCnt < DispAutoScrollList.Count)
            {
                CmdAutoScrollDisplay += DispAutoScrollList[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }

            return DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayOBIS_Falcon2)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayDataType)
                + DLMSDataStracture.GetHexStringPatternByte((byte)DispAutoScrollList.Count)
                + CmdAutoScrollDisplay;

        }

        private string GetDispHRCommandValue()
        {
            string CmdHRDisplay = string.Empty;
            tabControlDisplayParams.SelectedIndex = 2;
            List<byte> DispHRList = GetDisplayParametersByte();
            int byteCnt = 0;
            while (byteCnt < DispHRList.Count)
            {
                CmdHRDisplay += DispHRList[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }

            return DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayHRDataStracture.DisplayHRClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayHRDataStracture.DisplayHROBIS_Falcon2)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayHRDataStracture.DisplayHRValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayHRDataStracture.DisplayHRDataType)
                + DLMSDataStracture.GetHexStringPatternByte((byte)DispHRList.Count)
                + CmdHRDisplay;

        }

        private string GetDispTimeoutCommandValue()
        {
            string CmdDisplayTimeoutData = string.Empty;
            List<byte> DisplayTimeoutList = GetDisplayTimeoutBytes();
            int byteCnt = 0;
            while (byteCnt < DisplayTimeoutList.Count)
            {
                CmdDisplayTimeoutData += DisplayTimeoutList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayTimeoutDataStracture.DisplayTimeoutClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayTimeoutDataStracture.DisplayTimeoutOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayTimeoutDataStracture.DisplayTimeoutValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayTimeoutDataStracture.DisplayTimeoutDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayTimeoutDataStracture.DisplayTimeoutDataLength)
                + CmdDisplayTimeoutData);
        }
              
       
        private string GetTamperCompCommandValue()
        {
            string CmdTamperCompartmentData = string.Empty;
            List<byte> TamperCompartmentList = GetTamperCompartmentBytes();
            int byteCnt = 0;
            while (byteCnt < TamperCompartmentList.Count)
            {
                CmdTamperCompartmentData += TamperCompartmentList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperCompartmentDataStracture.TamperCompartmentClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperCompartmentDataStracture.TamperCompartmentOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperCompartmentDataStracture.TamperCompartmentValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperCompartmentDataStracture.TamperCompartmentDataType)
                + DLMSDataStracture.GetHexStringPatternByte((byte)TamperCompartmentList.Count)/*DLMSDataStracture.TamperCompartmentDataStracture.TamperCompartmentDataLength)*/
                + CmdTamperCompartmentData);
        }

         
        private string GetTamperThresholdCommandValue(int nodeCount)
        {
            //for (int nodeCount = 0; nodeCount < TVTamperThreshold.Nodes.Count; nodeCount++)
            //{
                byte thresholdDataType = DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdDataType;
                if (TVTamperThreshold.Nodes[nodeCount].Name == "NodePowerOnOff") thresholdDataType = 0x12;
                //List<byte> databytes = GetIndividualTamperThresholdBytes(nodeCount);
                //if (databytes == null) continue;
            //}

            string CmdTamperThresholData = string.Empty;
            List<byte> TamperThresholList = GetIndividualTamperThresholdBytes(nodeCount);
            int byteCnt = 0;
            while (byteCnt < TamperThresholList.Count)
            {
                CmdTamperThresholData += TamperThresholList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            if (TVTamperThreshold.Nodes[nodeCount].Name == "NodePowerOnOff")
            {
                return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdClassID)
                    + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdDataStracture.ThresholdOBIS[nodeCount])
                    + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdValueAttribute)
                    + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                    + DLMSDataStracture.GetHexStringPatternByte(thresholdDataType) // Numeric DataType 
                    //+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdDataLength[nodeCount])
                    + CmdTamperThresholData);
            }
            else
            {
                return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdClassID)
                   + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdDataStracture.ThresholdOBIS[nodeCount])
                   + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdValueAttribute)
                   + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                   + DLMSDataStracture.GetHexStringPatternByte(thresholdDataType)
                   + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdDataLength[nodeCount])
                   + CmdTamperThresholData);
            }
        }
        private string GetTamperThresholdCommandValueGeneric()
        {
            string CmdTamperThresholData = string.Empty;
            List<byte> TamperThresholList = null;// GetTamperThresholdBytes();
            int byteCnt = 0;
            while (byteCnt < TamperThresholList.Count)
            {
                CmdTamperThresholData += TamperThresholList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdDataLength)
                + CmdTamperThresholData);
        }

        private string GetBillingonLCDCommandValue()
        {
            string CmdBillingonLCDData = string.Empty;
            List<byte> BillingonLCDList = GetBillingonLCDBytes();
            int byteCnt = 0;
            while (byteCnt < BillingonLCDList.Count)
            {
                CmdBillingonLCDData += BillingonLCDList[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.BillingonLCDDataStracture.BillingonLCDClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.BillingonLCDDataStracture.BillingonLCDOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.BillingonLCDDataStracture.BillingonLCDValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.BillingonLCDDataStracture.BillingonLCDDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.BillingonLCDDataStracture.BillingonLCDDataLength)
                + CmdBillingonLCDData);
        }

        private string GetMfgYearCommandValue()
        {
            string CmdManufactureYearData = string.Empty;
            List<byte> ManufactureYearList = GetManufactureYearBytes();
            int byteCnt = 0;
            while (byteCnt < ManufactureYearList.Count)
            {
                CmdManufactureYearData += ManufactureYearList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearDataType)
                //+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ManufactureYearDataStracture.ManufactureYearDataLength)//As Long unsigned No Len Required
                + CmdManufactureYearData);
        }

       

        private string GetEventLogCommandValue()
        {
            string CmdEventLogData = string.Empty;
            List<byte> EventLogList = GetEventLogByte();
            int byteCnt = 0;
            while (byteCnt < EventLogList.Count)
            {
                CmdEventLogData += EventLogList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationOBIS_EventLogFalcon2)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationDataType_EventLog)
                + DLMSDataStracture.GetHexStringPatternByte((byte)(EventLogList.Count * 8))
                + CmdEventLogData);
        }

        private string GetARMCommandValue()
        {
            string CmdARMData = string.Empty;
            List<byte> ARMList = GetARMByte();
            int byteCnt = 0;
            while (byteCnt < ARMList.Count)
            {
                CmdARMData += ARMList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ARMButtonDataStracture.ARMButtonClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ARMButtonDataStracture.ARMButtonOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ARMButtonDataStracture.ARMButtonValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ARMButtonDataStracture.ARMButtonDataType)
               /* + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ARMButtonDataStracture.ARMButtonDataLength)*/
                + CmdARMData);
        }
        private string GetDisconnectonMagnetCommandValue()
        {
            string CmddisconmgtData = string.Empty;
            List<byte> DisCononMgtList = GetDisconnectonMagnetByte();
            int byteCnt = 0;
            while (byteCnt < DisCononMgtList.Count)
            {
                CmddisconmgtData += DisCononMgtList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisconnectonMagnetDataStracture.DisconnectonMagnetClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisconnectonMagnetDataStracture.DisconnectonMagnetOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisconnectonMagnetDataStracture.DisconnectonMagnetValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisconnectonMagnetDataStracture.DisconnectonMagnetDataType)
                /*+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisconnectonMagnetDataStracture.DisconnectonMagnetDataType)*/
                + CmddisconmgtData);
        }

        private string GetFSLockValue()
        {
            string CmdFSData = string.Empty;
            List<byte> FSData = GetFSModeLockByte();
            int byteCnt = 0;
            while (byteCnt < FSData.Count)
            {
                CmdFSData += FSData[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingDataType)

                + CmdFSData);
        }


        private string GetMeteringModeCommandValue()
        {
            string CmdmeteringModeData = string.Empty;
            List<byte> meteringModeList = GetMeteringModeByte();
            int byteCnt = 0;
            while (byteCnt < meteringModeList.Count)
            {
                CmdmeteringModeData += meteringModeList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MeteringModeDataStracture.MeteringModeClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MeteringModeDataStracture.MeteringModeOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MeteringModeDataStracture.MeteringModeValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MeteringModeDataStracture.MeteringModeDataType)
                /*+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MeteringModeDataStracture.MeteringModeDataLength)*/
                + CmdmeteringModeData);
        }

        private string GetCTRationCommandValue()
        {
            string CmdCTData = string.Empty;
            List<byte> CTratioList = GetCTRatioBytes();
            int byteCnt = 0;
            while (byteCnt < CTratioList.Count)
            {
                CmdCTData += CTratioList[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.CTRatioDataStracture.CTRatioClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.CTRatioDataStracture.CTRatioOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.CTRatioDataStracture.CTRatioValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.CTRatioDataStracture.CTRatioDataType)
                //+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.CTRatioDataStracture.CTRatioDataLength)//As Long unsigned No Len Required
                + CmdCTData);
        }

        private string GetPTRatioCommandValue()
        {
            string CmdPTratioData = string.Empty;
            List<byte> PTRatioList = GetPTRatioBytes();
            int byteCnt = 0;
            while (byteCnt < PTRatioList.Count)
            {
                CmdPTratioData += PTRatioList[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PTRatioDataStracture.PTRatioClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PTRatioDataStracture.PTRatioOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PTRatioDataStracture.PTRatioValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PTRatioDataStracture.PTRatioDataType)
                //+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PTRatioDataStracture.PTRatioDataType)//As Long unsigned No Len Required
                + CmdPTratioData);
        }

        private string GetESWFCommandValue()
        {
            string CmddisconmgtData = string.Empty;
            List<byte> DisCononMgtList = GetESWFConfigurationByte();
            int byteCnt = 0;
            while (byteCnt < DisCononMgtList.Count)
            {
                CmddisconmgtData += DisCononMgtList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ESWFDataStracture.ESWFClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ESWFDataStracture.ESWFOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ESWFDataStracture.ESWFValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ESWFDataStracture.ESWFDataType)
                + DLMSDataStracture.GetHexStringPatternByte((byte)0x81)/*---For Length  >=80 Needs to add 81 is prefix*/
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ESWFDataStracture.ESWFDataLength)
                + CmddisconmgtData);
        }

        private string GetLoadLimitCommandValue()
        {
            string CmdloadLimit = string.Empty;
            List<byte> LoadLimitList = GetLoadLimitConfigurationByte();
            int byteCnt = 0;
            while (byteCnt < LoadLimitList.Count)
            {
                CmdloadLimit += LoadLimitList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LoadlimitKWDataStracture.LoadlimitKWClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LoadlimitKWDataStracture.LoadlimitKWOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LoadlimitKWDataStracture.LoadlimitKWValueAttribute_threshold_normal)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LoadlimitKWDataStracture.LoadlimitKWDataType_threshold_normal)
                /*+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisconnectonMagnetDataStracture.DisconnectonMagnetDataType)*/
                + CmdloadLimit);
        }

        private string GetPaymentModeCommandValue()
        {
            string CmdPaymentMode = string.Empty;
            List<byte> PaymentModeList = GetPaymentModeConfigurationByte();
            int byteCnt = 0;
            while (byteCnt < PaymentModeList.Count)
            {
                CmdPaymentMode += PaymentModeList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PaymentOpertationDataStracture.PaymentClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PaymentOpertationDataStracture.PaymentModeOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PaymentOpertationDataStracture.PaymentValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PaymentOpertationDataStracture.PaymentModeDataType)
                /*+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PaymentOpertationDataStracture.PaymentModeDataLength)*/
                + CmdPaymentMode);
        }

        private string GetRS485CommandValue()
        {
            string Cmdrs485Data = string.Empty;
            List<byte> RS485List = GetRS485DeviceAddressByte();
            int byteCnt = 0;
            while (byteCnt < RS485List.Count)
            {
                Cmdrs485Data += RS485List[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressDataType)
                /*+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressDataLength)*/
                + Cmdrs485Data);
        }
        private string GetRJPortCommandValue()
        {
            string CmdRJData = string.Empty;
            List<byte> RJList = GetPortConfigRJByte();
            int byteCnt = 0;
            while (byteCnt < RJList.Count)
            {
                CmdRJData += RJList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationRJOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationDataType)
                /*+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationDataLength)*/
                + CmdRJData);
        }
        private string GetOpticalPortCommandValue()
        {
            string CmdopticalData = string.Empty;
            List<byte> opticalList = GetPortConfigOpticalByte();
            int byteCnt = 0;
            while (byteCnt < opticalList.Count)
            {
                CmdopticalData += opticalList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationOPTICALOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationDataType)
                /*+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationDataLength)*/
                + CmdopticalData);
        }
        private string GetMeterTypeCommandValue()
        {
            string CmdrsmeterTypeData = string.Empty;
            List<byte> MeterTypeList = GetMeterTypeByte();
            int byteCnt = 0;
            while (byteCnt < MeterTypeList.Count)
            {
                CmdrsmeterTypeData += MeterTypeList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MeterTypeDataStructure.MeterTypeClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MeterTypeDataStructure.MeterTypeOBIS_Falcon2)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MeterTypeDataStructure.MeterTypeValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MeterTypeDataStructure.MeterTypeDataType)
                /*+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MeterTypeDataStructure.MeterTypeDataLength)*/
                + CmdrsmeterTypeData);
        }

        private string GetFactoryConfigurabelityCommandValue()
        {
            ClsFactoryConfigurabelity objfc = new ClsFactoryConfigurabelity();
            ClsFactoryConfigurabelity.FactoryConfigurability objstrctfFacong = objfc.WriteFactoryConfigurabilityMainNSub(txtFactoryConfigPath.Text.Trim());
            if (objstrctfFacong.g_iFactoryConfigurabilityError != "")
            {
                MessageBox.Show("Factory Configurability File Error !" + "\n" + objstrctfFacong.g_iFactoryConfigurabilityError, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "";
            }

            string CmdfcData = string.Empty;

            int byteCnt = 0;
            while (byteCnt < objstrctfFacong.g_strFactoryConfigurability.Count)
            {
                CmdfcData += objstrctfFacong.g_strFactoryConfigurability[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(objstrctfFacong.g_iFactoryConfigurabilityClassID)
                + DLMSDataStracture.GetHexStringPatternByte(objstrctfFacong.g_iFactoryConfigurabilityOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(objstrctfFacong.g_iFactoryConfigurabilityAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(objstrctfFacong.g_iFactoryConfigurabilityDataType)
                + DLMSDataStracture.GetHexStringPatternByte(objstrctfFacong.g_iFactoryConfigurabilityDataLength)
                + CmdfcData);
        }
        
        #endregion

        #region Factory Configurabelity

        private void btnFConfigBrowse_Click(object sender, EventArgs e)
        {
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            try
            {
                ControlsStatus(false);
                OpenFileDialog openFile = new OpenFileDialog();
                openFile.Multiselect = false;
                openFile.DefaultExt = ".xlsx"; // Default file extension
                openFile.Filter = "Excel documents (.xlsx)|*.xlsx|Excel 2003 documents (.xls)|*.xls"; // Filter files by       extension            
                this.Cursor = Cursors.WaitCursor;
                DialogResult result = openFile.ShowDialog();
                if (result == DialogResult.OK)
                {
                    if (MessageBox.Show("Do you want to upload selected file ?", "PowerTool", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
                    txtFactoryConfigPath.Text = openFile.FileName;
                }
                if (!IsValidFactoryComatebelityFile()) return;
                this.Cursor = Cursors.Default;
                objLI.DisplayStatusMsg("Factory Configurability File Imported !", false);
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                objLI.DisplayStatusMsg("Unable To Import Factory Configurability File !", true);
                MessageBox.Show("Unable To Import Factory Configurability File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            finally
            {
                this.Cursor = Cursors.Default;
                ControlsStatus(true);
            }
        }

        private bool WriteFactoryConfigurability()
        {
            try
            {
                ClsFactoryConfigurabelity objfc = new ClsFactoryConfigurabelity();
                ClsFactoryConfigurabelity.FactoryConfigurability objstrctfFacong = objfc.WriteFactoryConfigurabilityMainNSub(txtFactoryConfigPath.Text.Trim());
                if (objstrctfFacong.g_iFactoryConfigurabilityError != "")
                {
                    MessageBox.Show("Factory Configurability File Error !" + "\n" + objstrctfFacong.g_iFactoryConfigurabilityError, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                if (!objLI.WriteDataToMeter(objstrctfFacong.g_iFactoryConfigurabilityAttribute, objstrctfFacong.g_iFactoryConfigurabilityOBIS, objstrctfFacong.g_iFactoryConfigurabilityClassID, DLMSDataStracture.FactoryConfigurabelityDataStracture.FactoryConfigurabelityDataType, objstrctfFacong.g_iFactoryConfigurabilityDataLength, objstrctfFacong.g_strFactoryConfigurability, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;

                return true;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool ReadFactoryConfigurability()
        {
            try
            {
                ClsFactoryConfigurabelity objfc = new ClsFactoryConfigurabelity();
                ClsFactoryConfigurabelity.FactoryConfigurability objstrctfFacong = objfc.WriteFactoryConfigurabilityMainNSub(txtFactoryConfigPath.Text.Trim());
                if (objstrctfFacong.g_iFactoryConfigurabilityError != "")
                {
                    MessageBox.Show("Factory Configurability File Error !" + "\n" + objstrctfFacong.g_iFactoryConfigurabilityError, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(objstrctfFacong.g_iFactoryConfigurabilityOBIS, txtboxobject, "0", 1M, objstrctfFacong.g_iFactoryConfigurabilityClassID, objstrctfFacong.g_iFactoryConfigurabilityAttribute)) return false;
                objLI.DisplayStatusMsg("Updating Factory Configurability File...", false);
                Application.DoEvents();
                string displayRes = objfc.DisplayIntoExcelFileForFactoryConfigurability(txtFactoryConfigPath.Text, GlobalObjects.objSerialComm.ReceiveBuffer);
                if (displayRes != "")
                {
                    MessageBox.Show("Unable To Update Factory Configurability File, Display Error !" + "\n" + displayRes, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private bool IsValidFactoryComatebelityFile()
        {
            try
            {
                if (!File.Exists(txtFactoryConfigPath.Text.Trim()))
                {
                    MessageBox.Show("Please Select A Valid Factory Configurability File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                objLI.DisplayStatusMsg("Verifying Factory Configurability File...", false);
                ClsFactoryConfigurabelity objfc = new ClsFactoryConfigurabelity();
                ClsFactoryConfigurabelity.FactoryConfigurability objstrctfFacong = objfc.WriteFactoryConfigurabilityMainNSub(txtFactoryConfigPath.Text.Trim());
                if (objstrctfFacong.g_iFactoryConfigurabilityError != "")
                {
                    objLI.DisplayStatusMsg("Invalid Factory Configurability File Selected !", true);
                    MessageBox.Show("Factory Configurability File Error/ Invalid File Selected !" + "\n" + objstrctfFacong.g_iFactoryConfigurabilityError, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("Invalid Factory Configurability File Selected !", true);
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void btnGenerateFCSampleFile_Click(object sender, EventArgs e)
        {
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            try
            {
                if (MessageBox.Show("Do you want to generate Factory Configurability Sample File ?", "PowerTool", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
                string filePath = AppDomain.CurrentDomain.BaseDirectory + @"\Configuration\" + StaticConstants_3Phase.File_Factory_Configurable_MMP_Sheet_Sample_E450;

                SaveFileDialog saveFile = new SaveFileDialog();

                saveFile.DefaultExt = ".xlsx"; // Default file extension
                saveFile.FileName = "Factory_Configurable_MMP_Sheet_E450_Sample.xlsx";
                //saveFile.FileName.re
                saveFile.Filter = "Excel documents (.xlsx)|*.xlsx|Excel 2003 documents (.xls)|*.xls"; // Filter files by       extension            
                this.Cursor = Cursors.WaitCursor;
                DialogResult result = saveFile.ShowDialog();
                if (result == DialogResult.OK)
                {
                    File.Copy(filePath, saveFile.FileName);
                }
                this.Cursor = Cursors.Default;
                MessageBox.Show("Factory Configurability Sample File Generated !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                objLI.DisplayStatusMsg("Factory Configurability Sample File Generated !", false);
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                objLI.DisplayStatusMsg("Unable To Generate Factory Configurability Sample File !", true);
                MessageBox.Show("Unable To Generate Factory Configurability Sample File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }


        #endregion

        private void frmConfiguration_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                string strFileName = AppDomain.CurrentDomain.BaseDirectory + "E450.cfh";
                FileStream file1 = new FileStream(strFileName, FileMode.Create);
                StreamWriter wr1 = new StreamWriter(file1);
                string GetCommandValue = GetConfigurationCommandValue(true);
                string[] getTotalCommand = GetCommandValue.Split('\n');
                string dataValue = "<Info>," + "NV Map Code = E450-" + (getTotalCommand.Length).ToString("00") + ",</Info>";
                wr1.Write(dataValue + GetCommandValue);
                wr1.Close();
                file1.Close();
                if (TVEConfigurations.Nodes["NodeFactoryConfig"].Checked)
                {
                    ClsFactoryConfigurabelity objfc = new ClsFactoryConfigurabelity();
                    objfc.RemoveExcellInstances();
                }

            }
            catch (Exception)
            {
                //MessageBox.Show("Unable To Save Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblOpen_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialog1.Filter = "Configuration Files (*.cfh)|*.CFH";
                openFileDialog1.Title = "Please Select Configuration File";
                openFileDialog1.FileName = "";
                string fileName = "";
                if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                fileName = openFileDialog1.FileName;
                if (!DisplayFillConfigData(fileName)) return;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblAbort_Click(object sender, EventArgs e)
        {
            Application.DoEvents();
            IsAbort = true;
            Application.DoEvents();
        }


        #region Factory Configurabelity

        private void DisplayLoadControl(byte[] receivedData)
        {
            try
            {
                int startDataindx = 18;
                string[] TamperpersistanceTime = new string[8];

                if (receivedData[startDataindx++] == 0x02) //struct
                {
                    int stractcount = 0;
                     
                    int lengthodstruct = receivedData[startDataindx++];//length of stract
                    while (stractcount < mycontrol.Length)
                    {
                        if (receivedData[startDataindx] == 0x11)//unsigned 1 byte
                        {
                            startDataindx++;
                            if (mycontrol[stractcount].GetType() == typeof(System.Windows.Forms.ComboBox))
                            {
                                ComboBox cb = (ComboBox)mycontrol[stractcount];
                                cb.SelectedIndex = receivedData[startDataindx++];
                            }
                            else
                            {
                                TextBox txtbx = (TextBox)mycontrol[stractcount];
                                txtbx.Text = receivedData[startDataindx++].ToString();
                            }
                        }
                        else if (receivedData[startDataindx] == 0x04)//unsigned 2 byte
                        {
                            startDataindx++;
                           // int dataindexByte = 18;

                            int recBytelen = receivedData[startDataindx];
                            startDataindx += 1;
                            byte[] lCByteData = new byte[recBytelen / 8];
                            Array.Copy(receivedData, startDataindx, lCByteData, 0, lCByteData.Length);
                            List<byte> convertedByteList = DLMSDataStracture.ReverseBitsofByteList(lCByteData);
                            BitArray myarra = new BitArray(convertedByteList.ToArray());
                           // dataindexByte = 0;
                            startDataindx += lCByteData.Length;

                            cmbovercurrent.SelectedIndex = Convert.ToInt32(myarra[(int)LOADCONTROLBIT.Over_Current]);
                            cmbLowPFLoadControl.SelectedIndex = Convert.ToInt32(myarra[(int)LOADCONTROLBIT.Low_PF]);
                            cmboverload.SelectedIndex = Convert.ToInt32(myarra[(int)LOADCONTROLBIT.OverLoad]);
                            stractcount+=2;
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

        private bool  WriteLoadControl()
        {
            try
            {
                if (!objLI.WriteDataToMeter(DLMSDataStracture.LoadControlDataStracture.LoadControlValueAttribute, DLMSDataStracture.LoadControlDataStracture.LoadControlOBIS, DLMSDataStracture.LoadControlDataStracture.LoadControlClassID, DLMSDataStracture.LoadControlDataStracture.LoadControlDataType, DLMSDataStracture.LoadControlDataStracture.LoadControlDataLength, GetLoadControlByteByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
           
        }
        /// <summary>
        /// Byte 1st & 2nd Bit Configuration of new configuration with data type 0x12
        /// 0000000000000111
        /// 1st bit Over load linking (1) /delinking (0)                     
        /// 2nd bit Over current linking (1)/delinking (0)                 
        /// 3rd bit Low PF  linking (1) /delinking (0)
        /// </summary>
        /// <returns></returns>
        private List<byte> GetLoadControlByteByte()
        {
            List<byte> LCbyte = new List<byte>();
           
            BitArray myarra = new BitArray(32);
            int priority = 0;
            myarra[priority + (int)LOADCONTROLBIT.Over_Current] = (cmbovercurrent.SelectedIndex != 0);
            myarra[priority + (int)LOADCONTROLBIT.Low_PF] = (cmbLowPFLoadControl.SelectedIndex != 0);
            myarra[priority + (int)LOADCONTROLBIT.OverLoad] = (cmboverload.SelectedIndex != 0);
            byte[] ret = new byte[myarra.Length / 8];
            myarra.CopyTo(ret, 0);
            List<byte> convertedByteList = DLMSDataStracture.ReverseBitsofByteList(ret);
            //return (ret.ToList());
            LCbyte.Add(0x04);//--Bit String
            LCbyte.Add(0x20);//--32 Bit String len
            LCbyte.Add(convertedByteList[0]);
            LCbyte.Add(convertedByteList[1]);
            LCbyte.Add(convertedByteList[2]);
            LCbyte.Add(convertedByteList[3]);
             
            //--------------Struct 2nd onward-----------------------
            LCbyte.Add(0x11);
            LCbyte.Add(Convert.ToByte(txttimeintervalbwRetry.Text));
            LCbyte.Add(0x11);
            LCbyte.Add(Convert.ToByte(txtMaxRetryinaCycle.Text));           
            LCbyte.Add(0x11);
            LCbyte.Add(Convert.ToByte(txtthresoldRetryForNextConnect.Text));
            LCbyte.Add(0x11);
            LCbyte.Add(Convert.ToByte(txtmaxRetryCycleCount.Text));
            LCbyte.Add(0x11);
            LCbyte.Add(Convert.ToByte(txtRelayReconnectiontime.Text));

            return LCbyte;
        }

        private bool IsValidLoadControl()
        {
            int objint;
            if (!int.TryParse(txttimeintervalbwRetry.Text, out objint)) return false;
            if (!int.TryParse(txtthresoldRetryForNextConnect.Text, out objint)) return false;
            if (!int.TryParse(txtMaxRetryinaCycle.Text, out objint)) return false;
            if (!int.TryParse(txtmaxRetryCycleCount.Text, out objint)) return false;
            if (!int.TryParse(txtRelayReconnectiontime.Text, out objint)) return false;
            int MaxLockoutTime = Convert.ToInt32(txtMaxRetryinaCycle.Text);
            if (MaxLockoutTime <= 0 || MaxLockoutTime > 10) return false;
            int maxRetryCycleCount = Convert.ToInt32(txtmaxRetryCycleCount.Text);
            if (maxRetryCycleCount < 0 || maxRetryCycleCount > 20) return false;
            int maxinterval = Convert.ToInt32(txttimeintervalbwRetry.Text);
            if (maxinterval <= 0 || maxinterval > 10) return false;
            int threshholdretry = Convert.ToInt32(txtthresoldRetryForNextConnect.Text);
            if (threshholdretry < 15 || threshholdretry > 60) return false;
            int relayreconnectTimethreshold = Convert.ToInt32(txtRelayReconnectiontime.Text);
            if (relayreconnectTimethreshold < 10 || relayreconnectTimethreshold > 20) return false;
            return true;

        }

        private string GetLoadControlCommandValue()
        {
            string CmdLoadControlData = string.Empty;
            List<byte> LoadControlData = GetLoadControlByteByte();
            int byteCnt = 0;
            while (byteCnt < LoadControlData.Count)
            {
                CmdLoadControlData += LoadControlData[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LoadControlDataStracture.LoadControlClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LoadControlDataStracture.LoadControlOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LoadControlDataStracture.LoadControlValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LoadControlDataStracture.LoadControlDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LoadControlDataStracture.LoadControlDataLength)
                + CmdLoadControlData);
        }

        private void ResetLoadControlParam()
        {
            cmboverload.SelectedIndex=0;
            cmbovercurrent.SelectedIndex=0;
            cmbLowPFLoadControl.SelectedIndex = 0;
            txttimeintervalbwRetry.Text = "3";
            txtthresoldRetryForNextConnect.Text = "20";
            txtMaxRetryinaCycle.Text = "2";
            txtmaxRetryCycleCount.Text="3";
            txtRelayReconnectiontime.Text = "10";
        }

        #endregion

        private void txtoloccptime_KeyPress(object sender, KeyPressEventArgs e)
        {
            
            if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar == '\b')
            {
                e.Handled = false;
            }
            else
                e.Handled = true;
        }

        private void txtoloccsl_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar == '\b' || e.KeyChar == '.')
            {
                e.Handled = false;
            }
            else
                e.Handled = true;
        }

        private void txtolocct_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar == '\b')
            {
                e.Handled = false;
            }
            else
                e.Handled = true;
        }

        private void txtolresptime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar == '\b')
            {
                e.Handled = false;
            }
            else
                e.Handled = true;
        }

        private void txtolrest_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar == '\b')
            {
                e.Handled = false;
            }
            else
                e.Handled = true;
        }

        private void txtoloccsl_TextChanged(object sender, EventArgs e)
        {
            //txtolressl.Text = txtoloccsl.Text;
        }        

        private void chkDispPushButton_CheckedChanged(object sender, EventArgs e)
        {
           
            if (TVEConfigurations.Nodes["NodeDisplayPushButton"].Checked)
            {
                this.tabConfigurations.SelectedTab = tabDisplayParams;
                this.tabControlDisplayParams.SelectedTab = tabPagePushButton;
            }
        }

        private void chkDispAutoScroll_CheckedChanged(object sender, EventArgs e)
        {
            if (TVEConfigurations.Nodes["NodeDisplayAutoScroll"].Checked)
            {
                this.tabConfigurations.SelectedTab = tabDisplayParams;
                this.tabControlDisplayParams.SelectedTab = tabPageScrollButton;
            }
        }

      
        private void chkTampercompartmentSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (TVEConfigurations.Nodes["NodeTamperCompartment"].Checked) this.tabConfigurations.SelectedTab = tabTamperCompartment;
        }

        private void chkTamperThresholdSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (TVEConfigurations.Nodes["NodeTamperThreshold"].Checked) this.tabConfigurations.SelectedTab = tabTamperThreshold;
        }

        private void chkNoofBillingOnLCDSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (TVEConfigurations.Nodes["NodeBillingsonLCD"].Checked) this.tabConfigurations.SelectedTab = tabnoofBillingonLCD;
        }

        private void chkManufactureYearSelection_CheckedChanged(object sender, EventArgs e)
        {
            //if (TVEConfigurations.Nodes["NodeManufacturingYears"].Checked) this.tabConfigurations.SelectedTab = tabMfgYear;
        }

        private void CHKLoadControl_CheckedChanged(object sender, EventArgs e)
        {
            if (TVEConfigurations.Nodes["NodeLoadControl"].Checked) this.tabConfigurations.SelectedTab = tabLoadControl;
        }
         
        private void chkEventLogSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (TVEConfigurations.Nodes["NodeEventLog"].Checked) this.tabConfigurations.SelectedTab = tabEventLog;
        }        

        private void txtkwhtimeout_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }        
         
        private void txtRS485DeviceAddress_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }
        
        private void chkFactoryConfigSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (TVEConfigurations.Nodes["NodeFactoryConfig"].Checked) this.tabConfigurations.SelectedTab = tabPageFactoryCongifurabelity;
        }

        private void chkSelectAllTamperThreshold_CheckedChanged(object sender, EventArgs e)
        {
            foreach (TreeNode node in TVTamperThreshold.Nodes)
            {
                node.Checked = chkSelectAllTamperThreshold.Checked;
            }
            
        }

        private void TVEConfigurations_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string selectedNodeName=TVEConfigurations.SelectedNode.Name;
           
            switch (selectedNodeName)
            {
                case "NodeHDLCTimeOut":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabHDLCTimeout"];
                        break;
                 case "NodekVAhSelection":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabKvah"];
                        break;
                  case "NodeReferenceVoltage":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabRefVoltage"];
                        break;
                  case "NodeResolution":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabResolution"];
                        break;
                  case "NodeBillingDateTime":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabBillingDateTime"];
                        break;
                    case "NodeMDResetLockoutTime":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabMDResetLockOutTime"];
                        break;
                    case "NodeLSCapturePeriod":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabLSCapturePeriod"];
                        break;
                    case "NodeLSCaptureObject":
                         this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabLSCalptureObject"];
                        break;
                    case "NodeIntegrationPeriod":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabIntegrationPeriod"];
                        break;
                    case "NodeDisplayPushButton":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabDisplayParams"];
                        this.tabControlDisplayParams.SelectedTab = tabControlDisplayParams.TabPages["tabPagePushButton"];
                        break;
                    case "NodeDisplayAutoScroll":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabDisplayParams"];
                        this.tabControlDisplayParams.SelectedTab = tabControlDisplayParams.TabPages["tabPageScrollButton"];
                        break;
                    case "NodeDisplayHR":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabDisplayParams"];
                        this.tabControlDisplayParams.SelectedTab = tabControlDisplayParams.TabPages["tabPageHighResolution"];
                        break;
                    case "NodeDisplayTimeouts":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabDispTimeout"];
                        break;
                    case "NodeTamperCompartment":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabTamperCompartment"];
                        break;
                    case "NodeTamperThreshold":
                         this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabTamperThreshold"];
                        break;
                    case "NodeBillingsonLCD":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabnoofBillingonLCD"];
                        break;
                    case "NodeManufacturingYears":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabMfgYear"];
                        break;
                    case "NodeLoadControl":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabLoadControl"];
                        break;
                    case "NodeTOUPriceSlab":
                         this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabTOUPriceSlab"];
                        break;
                    case "NodeEventLog":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabEventLog"];
                        break;
                    case "NodeARM":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tbARM"];
                        break;
                    case "NodePortConfigurations":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabRS485DeviceAddress"];
                        break;
                    case "NodeMeteringMode":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabPageMeteringMode"];
                        break;
                    case "NodeESWFConfiguration":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabPageESWF"];
                        break;
                    case "NodeLoadLimit":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabPageLoadLimit"];
                        break;
                    case "NodePaymentMode":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabPagePaymentMode"];
                        break;
                    case "NodeDisConnectOnMagnet":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tpDisconnectonMagnet"];
                        break;
                    case "NodeMultiplyingFactor":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabPageMF"];
                        break;
                    case "NodeFactoryConfig":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabPageFactoryCongifurabelity"];
                        break;

                    case "NodeFSLock":
                        this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabPageFSLock"];
                        break;
                   
                }
        }

        private void TVTamperThreshold_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string selectedNodeName = TVTamperThreshold.SelectedNode.Name;
            switch (selectedNodeName)
            {
                case "NodeMissingPotentioalPersistence":
                case "NodeMissingPotentioalThreshold":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabMissingPotential"];
                    break;
                case "NodeVoltageUnbalancePersistence":
                case "NodeVoltageUnbalanceThreshold":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabVoltageUnb"];
                    break;
                case "NodeOverVoltagePersistence":
                case "NodeOverVoltageThreshold":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabovthreshold"];
                    break;
                case "NodeLowVoltagePersistence":
                case "NodeLowVoltageThreshold":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tablvthreshold"];
                    break;
                case "NodeCurrentReversalPersistence":
                case "NodeCurrentReversalThreshold":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabCurrentReversal"];
                    break;
                case "NodeCTOpenPersistence":
                case "NodeCTOpenThreshold":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabCTOpen"];
                    break;
                case "NodeCTByPassPersistence":
                case "NodeCTByPassThreshold":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabCTShort"];
                    break;
                case "NodeOverCurrentPersistence":
                case "NodeOverCurrentThreshold":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabOverCurrent"];
                    break;
                case "NodeCurrentUnbalancePersistence":
                case "NodeCurrentUnbalanceThreshold":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabCurrentImb"];
                    break;
                case "NodePowerOnOff":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabPowerOnOff"];
                    break;
                case "NodeMagneticInfluence":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabMagneticInfluence"];
                    break;
                case "NodeNeutralDisturbance":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabND"];
                    break;
                case "NodeVeryLowPFPersistence":
                case "NodeVeryLowPFThreshold":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabVLPF"];
                    break;
                case "NodeOverLoad":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabOLThreshold"];
                    break;
                case "NodeHighNeutralCurrentPersistence":
                case "NodeHighNeutralCurrentThreshold":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabHighNCurrent"];
                    break;
                case "NodeTemperatureRisePersistence":
                case "NodeTemperatureRiseThreshold":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabTemprise"];
                    break;
                case "NodeInvalidPhaseAssociation":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabInvalidPhaseAssociation"];
                    break;

            }
        }

        private void rdConnectDisconnectCompartment_CheckedChanged(object sender, EventArgs e)
        {
            if (rdConnectDisconnectCompartment.Checked) { txtBoxCompartment8.Enabled = true; txtBoxCompartment8.Text = "50"; }
            else { txtBoxCompartment8.Enabled = false; txtBoxCompartment8.Text = ""; }
        }

        private void rdDIDO_CheckedChanged(object sender, EventArgs e)
        {
            if (rdDIDO.Checked) { txtBoxCompartment9.Enabled = true; txtBoxCompartment9.Text = "50"; }
            else { txtBoxCompartment9.Enabled = false; txtBoxCompartment9.Text = "";  }
        }
        
    }
}

