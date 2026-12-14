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
namespace APP_3Phase_NonSmartMeter
{
    public partial class frmConfiguration3PNonSmart : Form
    {        
        enum BILLCYCLE
        {
            EVERYMONTH = 0,
            ODDMONTH = 1,
            EVENMONTH=2,
        };        

        #region Tamper Event Log Decleration

        Label[] lstEventList;
        CheckBox[] lstEventLog;
        

        public enum TAMPERCONFIGBIT
        {
            PHASE_MISSING = 0,
            OVER_VOLTAGE = 1,
            LOW_VOLTAGE = 2,
            VOLTAGE_UNBALANCE = 3,
            CT_REVERSE = 4,
            CT_OPEN = 5,
            CURRENT_UNBALANCE = 6,
            CT_BYPASS = 7,
            OVER_CURRENT = 8,
            MAGNET = 9,
            ND = 10,
            LOW_PF = 11,
            COVER_OPEN = 12,
            RELAY_MALFUNCTION = 13,
            COMMS_REMOVAL = 14,
            CONNECT_DISCONNECT = 15,
            OVERLOAD = 16,
            SelfDiagnostics = 17,
            PowerFailure = 18,
        }

        private string[] strtamperdetails = new string[]{
                                                         "Phase Missing",
                                                "Over Voltage",
                                                "Low Voltage",
                                                "Voltage Unbalance",
                                                "CT Reverse",
                                                "CT Open",
                                                "Current Unbalance",
                                                "CT ByPass",
                                                "Over Current",
                                                "Magnet",
                                                "ND",
                                                "Low PF",
                                                "Cover Open",
                                                "Reserved",
                                                "Reserved",
                                                "Reserved",
                                                "Reserved",
                                                "Reserved",       
                                                "Power Failure",
                                                "Reserved",
                                            };
        #endregion
                
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        AppSettings objappSettings = new AppSettings();
        UpdateEventArgs args = null;
        int objint;       
        ListBox lstAll;
        ListBox lstSelected;
        Label lblselecteditems;
        string xmlParaListTable = "";
        bool IsAbort = false;
        string opencfgFilePath = "";
        int displayProgrammingVariant = 0;
        //int SapphireMeterVariant = -1;
        string[] thresholdname = new string[] { "chkovervoltage", "chklowvoltage", "chkoverload", "chkverylowpf", "chkmissingpot", "chkneutraldis", "chkmagneticinf", "chkcurrentreversal", "chkcurrentimb", "chkovercurrent", "chkctopen", "chkctbypass", "chkvoltageunb", "chkpoweronoff" };
        string[] tamperthresholdtagname = new string[] { "OverVoltage>", "LowVoltage>", "OverLoad>", "VeryLowPF>", "MissingPotential>", "NeutralDisturbance>", "MagneticInfluence>", "CurrentReversal>", "CurrentImbalance>", "OverCurrent>", "CTOpen>", "CTShort>", "VoltageUnb>", "PowerOnOff>" };
               
        //public frmConfiguration3PNonSmart(string openFilePath)
        //{
        //    InitializeComponent();
        //    opencfgFilePath = openFilePath;
        //}

        public frmConfiguration3PNonSmart(string openFilePath)
        {
            InitializeComponent();
            opencfgFilePath = openFilePath;
            //this.SapphireMeterVariant = ConfigmeterVariants;
            lblTwoByteVariant.Visible = !(displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.OneByte);
        }

        private void ProgrammingMeterParams_Load(object sender, EventArgs e)
        {            
            LoadDisplayParameters();
            //--------------------------Event/Alarm Log -----------------------------------------------
            lstEventList = new Label[] { lblEventList1, lblEventList2, lblEventList3, lblEventList4, lblEventList5, lblEventList6, lblEventList7, lblEventList8, lblEventList9, lblEventList10, lblEventList11, lblEventList12, lblEventList13, lblEventList14, lblEventList15, lblEventList16, lblEventList17, lblEventList18, lblEventList19, lblEventList20 };
            lstEventLog = new CheckBox[] { chkEventLog1, chkEventLog2, chkEventLog3, chkEventLog4, chkEventLog5, chkEventLog6, chkEventLog7, chkEventLog8, chkEventLog9, chkEventLog10, chkEventLog11, chkEventLog12, chkEventLog13, chkEventLog14, chkEventLog15, chkEventLog16, chkEventLog17, chkEventLog18, chkEventLog19, chkEventLog20 };
            int paraCnt = 0;
            while (paraCnt < strtamperdetails.Length)
            {
                lstEventList[paraCnt].Text = strtamperdetails[paraCnt];
                if (strtamperdetails[paraCnt].ToUpperInvariant().Contains("RESERVED")) lstEventLog[paraCnt].Enabled = false;
                paraCnt++;

            }
            //-----------------------End Event log----------------------------------------------------
            chkBoxAutoScrollTime.Checked = false;
            for (int yrcnt = 2010; yrcnt <= 2050; yrcnt++) cmbManufactureYear.Items.Add(yrcnt.ToString());
            cmbManufactureYear.SelectedIndex = 3;
            tabControlDisplayParams.SelectedIndex = 0;
            lstAll = lstDisplayPushAll;
            lstSelected = lstDisplayPushSelected;
            lblselecteditems = lblPushParaTotalSelected;
                
            //-------------Load File----------------------------
            ResetConfiguration();
            //---------------------Select Meter Variants and Configuration-----------------
            string currentfileName = @"\E250.cfh";
            string defaultFileName = Utilities.StaticConstants_3Phase.ObjectFile_DefaultConfig_E250;
            //if (SapphireMeterVariant < 0 && (MessageBox.Show("Do You want To open Sapphire S2 Configurations ?", "Powertool", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)) SapphireMeterVariant = (int)ApplicationInterface.LayerInterface.SAPPHIREVARIANTS.SAPPHIRE_S2;
            
            //if (SapphireMeterVariant == (int)ApplicationInterface.LayerInterface.SAPPHIREVARIANTS.SAPPHIRE_S2 || (MessageBox.Show("Do You want To open Sapphire S2 Configurations ?", "Powertool", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes))
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2)
            {
                displayProgrammingVariant = (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.TwoByte;
                lblTwoByteVariant.Visible = true;
               // SapphireMeterVariant = (int)ApplicationInterface.LayerInterface.SAPPHIREVARIANTS.SAPPHIRE_S2;
                currentfileName = @"\E250S2.cfh";
                defaultFileName = Utilities.StaticConstants_3Phase.ObjectFile_DefaultConfig_E250S2; 
            }
           // else SapphireMeterVariant = (int)ApplicationInterface.LayerInterface.SAPPHIREVARIANTS.SAPPHIRE_BASE;
            
            //-----------------------------------------------------------------------------------
            if (opencfgFilePath == "")
            {
                if (File.Exists(Application.StartupPath + currentfileName)) opencfgFilePath = Application.StartupPath + currentfileName;
                else opencfgFilePath = objappSettings.GetScaleXMLPath() + defaultFileName;
            }
            chkManufactureYearSelection.Enabled = false;
            if (opencfgFilePath == "NEW") NewConfiguration();
            else if (!DisplayFillConfigData(opencfgFilePath)){/* return;*/}
            //--------------------Manufacturing year not ndded in Configuration---------------------
           
            
        }              

        private void lblRead_Click(object sender, EventArgs e)
        {
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                IsAbort = false;

                #region SelectionVerified
                if (!IsAnyOptionSelected())
                {
                    MessageBox.Show("Select Atleast One Option from Configuration options To Execute!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                if (chkTamperThresholdTPDDLSelection.Checked)
                {
                    if (!IsAnyTamperThresholdOptionSelected())
                    {
                        this.tabConfigurations.SelectedTab = tabTamperThreshold;
                        tabControlThreshold.SelectedTab = tabTamperThresholdTPDDL;
                        MessageBox.Show("Select Atleast One Option from TPDDL Specefic Tamper Threshold Option Type  To Execute!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }
                }
                if (chkCTPTSelection.Checked)
                {
                    if (!chkCTRation.Checked && !chkPTRatio.Checked)
                    {
                        MessageBox.Show("Select Atleast One Option from CT/PT Selection To Execute!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        tabControlThreshold.SelectedTab = tabPageCTPT;
                        return;
                    }
                }
                #endregion
                
                if (!IsValidReadConfiguration()) return;
                
                ResetStatusScreen();
                ControlsStatus(false);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                displayProgrammingVariant = objLI.GetDisplayProgrammingVariant();
                lblTwoByteVariant.Visible = !(displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.OneByte);

                this.Cursor = Cursors.WaitCursor;
              
                if (chkHDLCTimeout.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading HDLC Time Out ...", false);
                    Application.DoEvents();
                    if (ReadHDLCTIMEOUT()) { HDLCTimeoutYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { HDLCTimeoutYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkKVAhSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading kVAh Selection...", false);
                    Application.DoEvents();
                    if (ReadKVAHSelection()) { kVAhSelectionYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { kVAhSelectionYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                 
                if (chkResolutionSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading Resolution Configuration...", false);
                    Application.DoEvents();
                    if (ReadResolution()) { ResolutionYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View;  }
                    else {  ResolutionYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View;  }
                }
                if (ChkBillingDateTimeCycleSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading Billing Date and Time ...", false);
                    Application.DoEvents();
                    if (ReadBillingDatetimeandCycle()) {  BillingDateTimeYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { BillingDateTimeYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkMDRestLockOutSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading MD Reset Lockout time ...", false);
                    Application.DoEvents();
                    if (ReadMDResetLockoutTime()) { MDRestLockOutYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View;  }
                    else { MDRestLockOutYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View;  }
                }

                if (chkLSCapturePeriodSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading LS Capture Period ...", false);
                    Application.DoEvents();
                    if (ReadLSCapturePeriod()) {LSCapturePeriodYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View;  }
                    else {  LSCapturePeriodYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View;  }
                }

                if (chkLSCaptureobjectSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading LS Capture Object ...", false);
                    Application.DoEvents();
                    if (ReadLSCaptureobject()) { LSCaptureobjecYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View;  }
                    else {   LSCaptureobjecYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View;  }
                }
                if (chkIPSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading Demand IP...", false);
                    Application.DoEvents();
                    if (ReadIntegrationPeriod()) {   IPYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else {  IPYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkDispPushButton.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading Push Button Display Parameters...", false);
                    Application.DoEvents();
                    if (ReadPushButtonDisplayParameters()) { DispPushButtonYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else {   DispPushButtonYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View;  }
                }
                if (chkDispAutoScroll.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading AutoScroll Display Parameters...", false);
                    Application.DoEvents();
                    if (ReadAutoScrollDisplayParameters()) {  DispAutoScrollYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View;  }
                    else { DispAutoScrollYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }                
                if (chkdispHR.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading High Resolution Display Parameters...", false);
                    Application.DoEvents();
                    if (ReadDispllayHR()) { dispHRYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View;  }
                    else { dispHRYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkDisplayTimeoutSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading Display Timeout Configuration...", false);
                    Application.DoEvents();
                    if (ReadDisplayTimeout()) { DisplayTimeoutYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; DispToutYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { DisplayTimeoutYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; DispToutYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }                
                if (chkTampercompartmentSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading Tamper Compartment Configuration ...", false);
                    Application.DoEvents();
                    if (ReadTamperCompartment()) TampercompartmentYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View;
                    else TampercompartmentYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View;    
                    
                }
                if (chkTamperThresholdSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading Tamper Threshold Configuration ...", false);
                    Application.DoEvents();
                    if (ReadTamperThreshold()) { TamperThresholdYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { TamperThresholdYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                     
                }
                 
                if (chkNoofBillingOnLCDSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading No. of Billing On LCD Configuration...", false);
                    Application.DoEvents();
                    if (ReadBillingonLCD()) { NoofBillingOnLCDYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { NoofBillingOnLCDYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkManufactureYearSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading Manufacture Year ...", false);
                    Application.DoEvents();
                    if (ReadManufactureYear()) {   ManufactureYearYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View;  }
                    else { ManufactureYearYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (CHKlcdBacklightSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading LCD Backlight...", false);
                    Application.DoEvents();
                    if (ReadLCDBacklight()) { PBLCBacklight.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { PBLCBacklight.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkCTPTSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading CT/PT Ratio...", false);
                    Application.DoEvents();
                    if (ReadCTPT()) { PBCTPT.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { PBCTPT.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkEventLogSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading Event Log Control...", false);
                    Application.DoEvents();
                    if (ReadEventLog()) { PBEventLogYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { PBEventLogYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkRS485Selection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading RS485 Device Address...", false);
                    Application.DoEvents();
                    if (ReadRS485Detail()) { PBRS485Configuration.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { PBRS485Configuration.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkAutoBillingSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading Auto Billing Enable/Disable...", false);
                    Application.DoEvents();
                    if (ReadAutoBilling()) { PBAutoBilling.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { PBAutoBilling.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                
                if (chkRS232LockUnlockSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading RS-232 Lock/Unlock...", false);
                    Application.DoEvents();
                    if (ReadRS232LockUnlock()) { PBRS232.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { PBRS232.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkTamperThresholdTPDDLSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading TPDDL Specefic Tamper Threshold Configuration ...", false);
                    Application.DoEvents();
                    if (ReadTamperThreshold_TPDDL()) { PBTamperThresholdTPDDL.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { PBTamperThresholdTPDDL.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }

                }
                if (chkFactoryConfigSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Reading Factory Configurability Parameters...", false);
                    Application.DoEvents();
                    if (ReadFactoryConfigurability()) { PBFactoryConfigurability.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { PBFactoryConfigurability.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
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
            if (chkRS485Selection.Checked) { if (!IsValidatedRS485()) return; }
            ControlsStatus(false);
            Application.DoEvents();

            try
            {
                
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                displayProgrammingVariant = objLI.GetDisplayProgrammingVariant();
                lblTwoByteVariant.Visible = !(displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.OneByte);

                if (chkHDLCTimeout.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writing AutoScroll Display Parameters...", false);
                    Application.DoEvents();
                    if (WriteHDLCTIMEOUT())  { HDLCTimeoutYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { HDLCTimeoutYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkKVAhSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writing kVAH Selection Parameters...", false);
                    Application.DoEvents();
                    if (WriteKVAHSelection()) { kVAhSelectionYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { kVAhSelectionYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                 
                if (chkResolutionSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writing Resolution Configuration...", false);
                    Application.DoEvents();
                    if (WriteResolution()) { ResolutionYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { ResolutionYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (ChkBillingDateTimeCycleSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writing Billing Date & Time /Cycle...", false);
                    Application.DoEvents();
                    if (WriteBillingDatetimeandCycle()) { BillingDateTimeYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { BillingDateTimeYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkMDRestLockOutSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writing MD Reset Lockout time...", false);
                    Application.DoEvents();
                    if (WriteMDResetLockoutTime()) { MDRestLockOutYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { MDRestLockOutYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkLSCapturePeriodSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writing LS Capture Period...", false);
                    Application.DoEvents();
                    if (WriteLSCapturePeriod()) { LSCapturePeriodYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { LSCapturePeriodYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkLSCaptureobjectSelection.Checked)
                {
                    
                        if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                        objLI.DisplayStatusMsg("Writing LS Capture Object...", false);
                        Application.DoEvents();
                        if (WriteLSCaptureobject()) { LSCaptureobjecYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                        else { LSCaptureobjecYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                    
                }
                if (chkIPSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writing Demand IP ...", false);
                    Application.DoEvents();
                    if (WriteIntegrationPeriod()) { IPYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { IPYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }               
                if (chkDispPushButton.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writing Push Button Display Parameters...", false);
                    Application.DoEvents();
                    if (WritePushButtonDisplayParameters()) { DispPushButtonYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { DispPushButtonYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkDispAutoScroll.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writing AutoScroll Display Parameters...", false);
                    Application.DoEvents();
                    if (WriteAutoScrollDisplayParameters()) { DispAutoScrollYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { DispAutoScrollYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkdispHR.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writing HR Display Parameters...", false);
                    Application.DoEvents();
                    if (WriteHRDisplayParameters()) { dispHRYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { dispHRYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkDisplayTimeoutSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writing Display Timeout Configuration...", false);
                    Application.DoEvents();
                    if (WriteDisplayTimeout()) { DisplayTimeoutYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; DispToutYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { DisplayTimeoutYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; DispToutYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                 }
                
                if (chkTampercompartmentSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writting Tamper Compartment Configuration...", false);
                    Application.DoEvents();
                    if (WriteTamperCompartment()) { TampercompartmentYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { TampercompartmentYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkTamperThresholdSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writting Tamper Threshold Configuration...", false);
                    Application.DoEvents();
                     
                        if (WriteTamperThreshold()) { TamperThresholdYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                        else { TamperThresholdYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                     
                }
                if (chkNoofBillingOnLCDSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writting No. of Billing On LCD Configuration...", false);
                    Application.DoEvents();
                    if (WriteBillingonLCD()) { NoofBillingOnLCDYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { NoofBillingOnLCDYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkManufactureYearSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writing Manufacture Year Configuration...", false);
                    Application.DoEvents();
                    if (WriteManufactureYear()) { ManufactureYearYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { ManufactureYearYES.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (CHKlcdBacklightSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("writing LCD Backlight...", false);
                    Application.DoEvents();
                    if (WriteLCDBacklight()) { PBLCBacklight.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { PBLCBacklight.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                    
                }
                if (chkCTPTSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("writing CT/PT Ratio...", false);
                    Application.DoEvents();
                    if (WriteCTPT()) { PBCTPT.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { PBCTPT.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }

                }
                if (chkEventLogSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("writing Event Log...", false);
                    Application.DoEvents();
                    if (WriteEventLog()) { PBEventLogYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { PBEventLogYes.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkRS485Selection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writting RS485 Device Address...", false);
                    Application.DoEvents();
                    if (WriteRS485DeviceAddress()) { PBRS485Configuration.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { PBRS485Configuration.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkAutoBillingSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("writing Auto Billing Enable/Disable...", false);
                    Application.DoEvents();
                    if (WriteAutoBilling()) { PBAutoBilling.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { PBAutoBilling.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkRS232LockUnlockSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writting RS-232 Lock/Unlock...", false);
                    Application.DoEvents();
                    if (WriteRS232LockUnlock()) { PBRS232.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { PBRS232.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                if (chkTamperThresholdTPDDLSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writting TPDDL Specefic Tamper Threshold Config...", false);
                    Application.DoEvents();
                    if (WriteTamperThreshold_TPDDL()) { PBTamperThresholdTPDDL.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { PBTamperThresholdTPDDL.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
                }
                 if (chkFactoryConfigSelection.Checked)
                {
                    if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                    objLI.DisplayStatusMsg("Writting Factory Configurability Parameters...", false);
                    Application.DoEvents();
                    if (WriteFactoryConfigurability()) { PBFactoryConfigurability.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; }
                    else { PBFactoryConfigurability.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; }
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
                if (chkRS485Selection.Checked) { if (!IsValidatedRS485()) return; }

                //DialogResult dialogResult = MessageBox.Show("Configuration file has Display Parameters 2 Byte variant?", "Powertool", MessageBoxButtons.YesNoCancel);
                //if (dialogResult == DialogResult.Yes)
                //{
                //    displayProgrammingVariant = (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.TwoByte;
                //    lblTwoByteVariant.Visible = true;
                //}
                //else if (dialogResult == DialogResult.Cancel)
                //{
                //    return;
                //}
                //else
                //{
                //    displayProgrammingVariant = (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.OneByte;
                //    lblTwoByteVariant.Visible = false;
                //}

                String strFileName;
                SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
                SaveFileDialog1.Filter = "CFG Files (*.cfh)|*.cfh|All Files (*.*)|*.*";
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE) SaveFileDialog1.FileName = "SAPPHIRE_" + System.DateTime.Now.ToString("ddMMHHmmss");
                else if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.DLMS_3PH) SaveFileDialog1.FileName = "PUMA_" + System.DateTime.Now.ToString("ddMMHHmmss");
                else if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.DLMS_3PH_RUBY) SaveFileDialog1.FileName = "RUBY_" + System.DateTime.Now.ToString("ddMMHHmmss");
                else SaveFileDialog1.FileName = "3Phase_" + System.DateTime.Now.ToString("ddMMHHmmss");
                DialogResult result = SaveFileDialog1.ShowDialog();

                if (result != DialogResult.OK) return;

                strFileName = SaveFileDialog1.FileName;

                FileStream file1 = new FileStream(strFileName, FileMode.Create);
                StreamWriter wr1 = new StreamWriter(file1);

                string GetCommandValue = GetConfigurationCommandValue(false);
                string[] getTotalCommand = GetCommandValue.Split('\n');
                string dataValue = "<Info>," + "NV Map Code = E250-" + (getTotalCommand.Length).ToString("00") + ",</Info>";
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2) dataValue = "<Info>," + "NV Map Code = E250S2-" + (getTotalCommand.Length).ToString("00") + ",</Info>";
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
            chkSelectALLConfigOption.Checked = true; chkSelectALLConfigOption.Checked = false;
            ResetConfiguration();
            string path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ObjectFile_DefaultConfig_E250;
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2) path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ObjectFile_DefaultConfig_E250S2;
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

        private void frmConfiguration_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                string strFileName = AppDomain.CurrentDomain.BaseDirectory + "E250.cfh";
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2) strFileName = AppDomain.CurrentDomain.BaseDirectory + "E250S2.cfh";
                FileStream file1 = new FileStream(strFileName, FileMode.Create);
                StreamWriter wr1 = new StreamWriter(file1);
                string GetCommandValue = GetConfigurationCommandValue(true);
                string[] getTotalCommand = GetCommandValue.Split('\n');
                string dataValue = "<Info>," + "NV Map Code = E250-" + (getTotalCommand.Length).ToString("00") + ",</Info>";
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2) dataValue = "<Info>," + "NV Map Code = E250S2-" + (getTotalCommand.Length).ToString("00") + ",</Info>";
                wr1.Write(dataValue + GetCommandValue);
                wr1.Close();
                file1.Close();
                if (chkFactoryConfigSelection.Checked)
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
                opencfgFilePath = fileName;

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
                ManufactureYearYES.Image = null;
                PBLCBacklight.Image = null;
                DispToutYes.Image = null;
                PBEventLogYes.Image = null;
                PBCTPT.Image = null;

                PBAutoBilling.Image = null;
                PBRS232.Image = null;
                PBTamperThresholdTPDDL.Image = null;
                PBFactoryConfigurability.Image = null;

                PBOverLoad.Image = null;
                PBOverVoltage.Image = null;
                PBLowVoltage.Image = null;
                PBVeryLowPF.Image = null;
                PBRS485Configuration.Image = null;
                        
        }      

        private void chkSelectALLConfigOption_CheckedChanged(object sender, EventArgs e)
        {
            Control.ControlCollection objselectedOption = this.tlpoptionList.Controls;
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
            chkRS485Selection.Checked = false;
            chkAutoBillingSelection.Checked = false;
            chkRS232LockUnlockSelection.Checked = false;
            chkTamperThresholdTPDDLSelection.Checked = false;
            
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
                cmbBoxBillingPeriod.SelectedIndex = 0;          
                rd_everyMonth.Checked = true;
                //-------------------------MD Lockout Time---------------
                txtLockoutTime.Text = "9600";
                //-----------------------LS Capture Period--------------
                cmbLSCapturePeriod.SelectedIndex = 0;
                //----------------------LS object Capture & Period--------------
                LoadDisplayParameters();
                Control.ControlCollection objselectedOption = this.grpLSCaptureobject.Controls;

                int itemp = 0;
                foreach (Control C in objselectedOption)
                {
                    try
                    {
                        ((CheckBox)C).Checked = true;
                        itemp++;
                        if(itemp >= 14)break;
                    }
                    catch (Exception)
                    {
                    }
                }
                Control.ControlCollection objselectedNetOption = this.grpNetMetering.Controls;
                foreach (Control C in objselectedNetOption)
                {
                    try
                    {
                        ((CheckBox)C).Checked = false;
                       
                    }
                    catch (Exception)
                    {
                    }
                }
                //---------------------------Integration Period--------------------------------
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2) { chkBlockDemand.Checked = true; chkSlidingDemand.Enabled = false; }
                else chkSlidingDemand.Enabled = true;
                cmbIntegrationPeriod.SelectedIndex = 0;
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
                
                chkBoxAutoScrollTime.Checked = true;
                txtBoxAutoScrollTime.Text = "1";


                //-------------------Rest Event/Alarm Log--------------
                chkAllEventLog.Checked = true;
                chkAllEventLog.Checked = false;
              //-------------------------Tamper Compartment--------------------------
                txtBoxCompartment1.Text = "100";
                txtBoxCompartment2.Text = "100";
                txtBoxCompartment3.Text = "100";
                txtBoxCompartment4.Text = "100";
                txtBoxCompartment5.Text = "100";
                txtBoxCompartment6.Text = "1";


                txtCTRatio.Text = "1";
                //------------------------Tamper Threshold----------------------
                ResetMagnetThreshould();

                ResetTamperThreshold_TPDDL();

                //----------------------------No of billing on LCD--------------
                txtNumberofbillinginAutoScroll.Text = "12";
                txtNumberofbillinginPushMode.Text = "12";
                //---------------------------Mfg Years----------------------------
                cmbManufactureYear.Text = String.Format("{0:yyyy}", DateTime.Now);

                DispToutYes.Image = null;
                txtRS485DeviceAddress.Text = StaticConstantsCommon.RS485DeviceAddressDefault.ToString();
                chkmetertpeRS485.Checked = false;
                chkrs485address.Checked = false;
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
                cmbBoxBillingPeriod.SelectedIndex = 0;
                //chkBillDate.Checked = true;
                //chkBillCycle.Checked = true;
                rd_everyMonth.Checked = true;
                //-------------------------MD Lockout Time---------------
                txtLockoutTime.Text = "";
                //-----------------------LS Capture object & Period--------------
                cmbLSCapturePeriod.SelectedIndex = 0;
                Control.ControlCollection objselectedOption = this.grpLSCaptureobject.Controls;
                foreach (Control C in objselectedOption)
                {
                    try
                    {
                        ((CheckBox)C).Checked = false;
                    }
                    catch (Exception)
                    {
                    }
                }
                //----------------------LS object Capture--------------
                LoadDisplayParameters();
                //---------------------------Integration Period--------------------------------
               
                cmbIntegrationPeriod.SelectedIndex = 0;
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
              
                chkBoxAutoScrollTime.Checked = false;
                txtBoxAutoScrollTime.Text = "";
                
               //-------------------------Tamper Compartment--------------------------
                txtBoxCompartment1.Text = "";
                txtBoxCompartment2.Text = "";
                txtBoxCompartment3.Text = "";
                txtBoxCompartment4.Text = "";
                txtBoxCompartment5.Text = "";
                txtBoxCompartment6.Text = "";


                txtCTRatio.Text = "";

                //------------------------Tamper Threshold----------------------
                ClearMagnetThreshould();
                ClearTamperThreshold_TPDDL();
                //----------------------------No of billing on LCD--------------
                txtNumberofbillinginAutoScroll.Text = "";
                txtNumberofbillinginPushMode.Text = "";
                //---------------------------Mfg Years----------------------------
                cmbManufactureYear.Text = String.Format("{0:yyyy}", DateTime.Now);
                //-------------------TOU Price Slab-------------
                txtRateRs1.Text = "";
                txtRateRs2.Text = "";
                txtRateRs3.Text = "";
                txtRateRs4.Text = "";
                txtRateRs5.Text = "";
                txtRateRs6.Text = "";
                txtRateRs7.Text = "";
                txtRateRs8.Text = "";

                txtRS485DeviceAddress.Text = "";
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsValidReadConfiguration()
        {
             
            if (ChkBillingDateTimeCycleSelection.Checked) 
            { 
                if (!IsValidatedBillDateandCycle(false)) return false; 
            }
            if (chkFactoryConfigSelection.Checked)
            {
                if (!IsValidFactoryComatebelityFile()) return false;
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
            if (chkTamperThresholdTPDDLSelection.Checked)
            {
                if (!IsAnyTamperThresholdOptionSelected())
                {
                    this.tabConfigurations.SelectedTab = tabTamperThreshold;
                    tabControlThreshold.SelectedTab = tabTamperThresholdTPDDL;
                    MessageBox.Show("Select Atleast One Option from TPDDL Specefic Tamper Threshold Option Type  To Execute!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
            }
            if (chkHDLCTimeout.Checked)
            {
                if (!IsValidHDLCTIMEOUT())
                {
                    objLI.DisplayStatusMsg("Please Eneter Valid HDLC Time out !", true);
                    MessageBox.Show("Please Enter Valid HDLC Time out !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }
            }           
            if (chkResolutionSelection.Checked)
            {
                if (!IsValidResolution())
                {
                    objLI.DisplayStatusMsg("Please Select Energy, Demand and High Resolution Configuration !", true);
                    MessageBox.Show("Please Select Energy, Demand and High Resolution Configuration !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }

            }
            if (chkMDRestLockOutSelection.Checked)
            {
                if (!IsValidMDResetLockoutTime())
                {
                    objLI.DisplayStatusMsg("Please Enter Valid MD Reset Lockout Time in Range of 0-9600 !", true);
                    MessageBox.Show("Please Enter Valid MD Reset Lockout Time in Range of 0-9600 !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }

            }
            
            if (chkLSCapturePeriodSelection.Checked)
            {
                if (!IsValidLSCapturePeriod())
                {
                    objLI.DisplayStatusMsg("Please Select Valid  LS Capture Period !", true);
                    MessageBox.Show("Please Select Valid  LS Capture Period !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }

            }

            if (chkLSCaptureobjectSelection.Checked)
            {
                if (!IsValidLSCaptureobject())
                {
                    objLI.DisplayStatusMsg("Please Select Atleast one option From LS Capture object !", true);
                    MessageBox.Show("Please Select Atleast one option From LS Capture object !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }

            }
            if (chkIPSelection.Checked)
            {
                if (!IsValidIP()) return false;
                
            }
            if (!IsvalidDisplayParameters()) return false;
            if (chkDisplayTimeoutSelection.Checked)
            {
                if (!IsValidDisplayTimeout())
                {
                    objLI.DisplayStatusMsg("Please Enter Valid Display Timeouts in Given Range!", true);
                    MessageBox.Show("Please Enter Valid Display Timeouts in Given Range!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }

            }
            
            if (chkNoofBillingOnLCDSelection.Checked)
            {
                if (!IsValidBillingonLCD())
                {
                    objLI.DisplayStatusMsg("Please Enter Valid No. of Billing on LCD Value!", true);
                    MessageBox.Show("Please Enter Valid No. of Billing on LCD Value!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }
            }  
            if (chkManufactureYearSelection.Checked)
            {
                if (!IsValidManufactureYear())
                {
                    objLI.DisplayStatusMsg("Please Select Valid Manufacture Year From List!", true);
                    MessageBox.Show("Please Select Valid Manufacture Year From List!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }

            }
            if (chkTampercompartmentSelection.Checked)
            {
                if (!IsValidTamperCompartment())
                {
                    objLI.DisplayStatusMsg("Please Enter Valid Tamper Compartment Configuration !", true);
                    MessageBox.Show("Please Enter Valid Tamper Compartment Configuration !" + "\n\n" + "1- Valid Range For All Compartment Except Compartment-6 should be >=1 and <=496." + "\n" + "2- For Compartment-6 Valid Value Should be 1." + "\n" + "3- Total Value For All Compartment Should be 501.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }

            }
             if (chkTamperThresholdSelection.Checked)
            {
                if (!IsValidTamperThreshold()) return false;
                
            }
             if (ChkBillingDateTimeCycleSelection.Checked)
            {
                if (!IsValidatedBillDateandCycle(true))  return false;
               
            }
            if(CHKlcdBacklightSelection.Checked)
            {
                if (!IsValidLCDBacklight())
                {
                    objLI.DisplayStatusMsg("Please Select Valid LCD Backlight Configuration !", true);
                    MessageBox.Show("Please Select Valid LCD Backlight Configuration !","PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }
            }
            if (chkCTPTSelection.Checked)
            {
                if (!chkCTRation.Checked && !chkPTRatio.Checked)
                {
                    MessageBox.Show("Select Atleast One Option from CT/PT Selection To Execute!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                if (!IsValidCTPT())
                {
                    objLI.DisplayStatusMsg("Please Provide Valid CT/PT Ratio !", true);
                    MessageBox.Show("Please Provide Valid CT/PT Ratio !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }
            }
            if (chkAutoBillingSelection.Checked)
            {
                if (!IsValidAutoBilling())
                {
                    objLI.DisplayStatusMsg("Please Select Valid Auto Billing Enable/ Disable Configuration !", true);
                    MessageBox.Show("Please Select Valid Auto Billing Enable/ Disable Configuration !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }
            }
            if (chkRS232LockUnlockSelection.Checked)
            {
                if (!IsValidRS232LockUnlock())
                {
                    objLI.DisplayStatusMsg("Please Select Valid RS-232 Lock/ Unlock Configuration !", true);
                    MessageBox.Show("Please Select Valid RS-232 Lock/ Unlock Configuration !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }
            }
             if (chkTamperThresholdTPDDLSelection.Checked)
            {
                if (!IsValidTamperThreshold_TPDDL()) return false;
                
            }
             if (chkRS485Selection.Checked && !IsValidRS485DeviceAddress()) return false;

             if (chkFactoryConfigSelection.Checked)
            {
                if (!IsValidFactoryComatebelityFile()) return false;
                
            }
            
            
            return true;
        }

        private bool IsAnyOptionSelected()
        {
            bool hasSelected = false;
            Control.ControlCollection objselectedOption = this.tlpoptionList.Controls;
            foreach (Control C in objselectedOption)
            {
                try
                {
                    if (((CheckBox)C).Checked) hasSelected = true;
                }
                catch (Exception)
                {
                }
            }
            return hasSelected;
        }

        private bool IsAnyTamperThresholdOptionSelected()
        {
            bool hasSelected = false;
            Control.ControlCollection objselectedOption = this.tlpTPDDLTamperThreshold.Controls;
            foreach (Control C in objselectedOption)
            {
                try
                {
                    if (((CheckBox)C).Checked) hasSelected = true;
                }
                catch (Exception)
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

        private bool DisplayFillConfigData(string srcFileName)
        {
            try
            {
                lblSapphireVariantsSelection.Text = "";
                this.Text = "Configuration : Sapphire";
                displayProgrammingVariant = (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.TwoByte;
                string strFileData = DLMSDataStracture.ReadUserFileData(srcFileName);
                if (strFileData.Contains("E250S2")) { this.Text = "Configuration : Sapphire-S2"; lblSapphireVariantsSelection.Text = "Only Persistence Time Supported."; }
            

                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE)
                {
                    DialogResult dialogResult = MessageBox.Show("Configuration file has Display Parameters 2 Byte variant?", "MeterRead", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                    if (dialogResult == DialogResult.Yes)displayProgrammingVariant = (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.TwoByte;
                    else if (dialogResult == DialogResult.No)displayProgrammingVariant = (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.OneByte;
                    else return false;
                }
                if (displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.TwoByte) lblTwoByteVariant.Visible = true;
                else lblTwoByteVariant.Visible = false;

                chkSelectALLConfigOption.Checked = true;
                chkSelectALLConfigOption.Checked = false;
              
                string[] dataPacket = strFileData.Split(',');
                if (dataPacket.Length <= 1)
                {
                    MessageBox.Show("Invalid/ Blank File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                if (dataPacket[1].IndexOf("E250") < 0)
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
                else if (inpPra.IndexOf("<DemandIPSliding>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.INTEGRATIONPERIODSliding;
                else if (inpPra.IndexOf("<DispPushButton>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.DISPPUSH;
                else if (inpPra.IndexOf("<DispAutoScroll>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.DISPSCROLL;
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
                else if (inpPra.IndexOf("<AlarmLog>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.ALARMLOG;
                else if (inpPra.IndexOf("<DispCOpen>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.COPENSTATUS;
                // Tamper Threshold New Implementation
                else if (inpPra.IndexOf("<OverVoltage>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.OVERVOLTAGE;
                else if (inpPra.IndexOf("<LowVoltage>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.LOWVOLTAGE;
                else if (inpPra.IndexOf("<OverLoad>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.OVERLOAD;
                else if (inpPra.IndexOf("<VeryLowPF>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.VERYLOWPF;
                else if (inpPra.IndexOf("<MissingPotential>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.MISSINGPOTENTIAL;
                else if (inpPra.IndexOf("<NeutralDisturbance>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.NEUTRALDISTURBANCE;
                else if (inpPra.IndexOf("<MagneticInfluence>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.MAGNETICINFLUENCE;
                else if (inpPra.IndexOf("<CurrentReversal>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.CURRENTREVERSAL;
                else if (inpPra.IndexOf("<CurrentImbalance>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.CURRENTIMBALANCE;
                else if (inpPra.IndexOf("<OverCurrent>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.OVERCURRENT;
                else if (inpPra.IndexOf("<CTOpen>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.CTOPEN;
                else if (inpPra.IndexOf("<CTShort>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.CTSHORT;
                else if (inpPra.IndexOf("<VoltageUnb>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.VOLTAGEUNB;
                else if (inpPra.IndexOf("<PowerOnOff>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.POWERONOFF;
                else if (inpPra.IndexOf("<ARMBUTTON>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.ARMBUTTON;
                else if (inpPra.IndexOf("<RS485DeviceAddress>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.RS485DeviceAddress;
                else if (inpPra.IndexOf("<MeterType>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.MeterType;
                else if (inpPra.IndexOf("<DisConnectonMagnet>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.DisConnectOnMagnet;
                else if (inpPra.IndexOf("<TamperCompConfig>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.TAMPERCOMPCONG;
                else if (inpPra.IndexOf("<LCDBacklight>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.LCDBacklight;
                else if (inpPra.IndexOf("<CTRatio>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.CTRation;
                else if (inpPra.IndexOf("<PTRatio>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.PTRatio;
                else if (inpPra.IndexOf("<AutoBilling>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.AutoBilling;
                else if (inpPra.IndexOf("<RS232>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.RS232;
                else if (inpPra.IndexOf("<FactoryConfigurabelity>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct_3Ph.FactoryConfigurabelity;
                else return -1;
            }
            catch (Exception)
            {
                return -1;
            }
        }
              

        #region DisplayConfigurationData

        private bool DisplayConfigurationData(string ConfigData, int paraType)
        {
            try
            {
                List<byte> paradata = new List<byte>();
                if (paraType == (int)DLMSDataStracture.DisplayConfigStruct_3Ph.TAMPTHRESHOULD) { ConfigData = ConfigData.Substring(22);  }
                bool isSelectedNet = false;
                string str = ConfigData;
               
                paradata = DLMSDataStracture.GetByteFromHexStringPattern(ConfigData).ToList();
               
                int prefixByte = 0;
                DisplayParameterList objdispara = new DisplayParameterList();
               
                Dictionary<string, int> displayPara = objdispara.GetDisplayParameterList();
                if (paraType != (int)DLMSDataStracture.DisplayConfigStruct_3Ph.TAMPTHRESHOULD)
                while (prefixByte++ < 9) paradata.Insert(0, 0x00);

                switch (paraType)
                {
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.INTERFRAMETIMEOUT:
                        DisplayInterFrameTimeOut(paradata.ToArray());
                        chkHDLCTimeout.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.INACTIVITYTIMEOUT:
                        DisplayInActivityTimeOut(paradata.ToArray());
                        chkHDLCTimeout.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.KVAHSELECTION:
                        DisplayKVAHSelection(paradata.ToArray());
                        chkKVAhSelection.Checked = true;
                        break;                   
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.RESOLUTION:
                        DisplayResolution(paradata.ToArray());
                        chkResolutionSelection.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.BILLINGDATETIME:
                         DisplayBillingDatetime(paradata.ToArray());                        
                         ChkBillingDateTimeCycleSelection.Checked = true;
                        break;                    
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.MDRESETLOCKOUTTIME:
                        DisplayLockoutTime(paradata.ToArray());
                        chkMDRestLockOutSelection.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.LSCAPTUREOBJECT:
                        DisplayLSCaptureobject(paradata.ToArray());
                        chkLSCaptureobjectSelection.Checked = true;
                             #region TestForNetMeteringOptionSelected
                                    Control.ControlCollection objNetselectedOption = this.grpNetMetering.Controls;
                                    foreach (Control C in objNetselectedOption)
                                    {
                                        try{if (((CheckBox)C).Checked) isSelectedNet = true;}
                                        catch (Exception) { }
                                    }
                                #endregion
                        chkNetMetering.Checked = isSelectedNet;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.LSCAPTUREPERIOD:
                         DisplayLSCapturePeriod(paradata.ToArray());
                         chkLSCapturePeriodSelection.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.INTEGRATIONPERIOD:
                        DisplayIntegrationPeriod(paradata.ToArray());
                        chkSlidingDemand.Checked = false;
                        chkIPSelection.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.INTEGRATIONPERIODSliding:
                        DisplayIntegrationPeriodSliding(paradata.ToArray());                       
                        chkIPSelection.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.DISPPUSH:
                        tabControlDisplayParams.SelectedIndex = 0;
                        DisplayParamsTabSelection();                        
                        //FillDisplayParameters(paradata.ToArray(),19);
                        if (displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.OneByte)
                        {
                            FillDisplayParameters(paradata.ToArray(), 19);
                        }
                        else if (displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.TwoByte)
                        {
                            FillDisplayParametersTwoByteVariant(paradata.ToArray(), 19);
                        }
                        chkDispPushButton.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.DISPSCROLL:
                        tabControlDisplayParams.SelectedIndex = 1;
                        DisplayParamsTabSelection();
                        //FillDisplayParameters(paradata.ToArray(), 19);
                        if (displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.OneByte)
                        {
                            FillDisplayParameters(paradata.ToArray(), 19);
                        }
                        else if (displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.TwoByte)
                        {
                            FillDisplayParametersTwoByteVariant(paradata.ToArray(), 19);
                        }
                        chkDispAutoScroll.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.DISPHR:
                        tabControlDisplayParams.SelectedIndex = 2;
                        DisplayParamsTabSelection();
                        //FillDisplayParameters(paradata.ToArray(), 19);
                        if (displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.OneByte)
                        {
                            FillDisplayParameters(paradata.ToArray(), 19);
                        }
                        else if (displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.TwoByte)
                        {
                            FillDisplayParametersTwoByteVariant(paradata.ToArray(), 19);
                        }
                        chkdispHR.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.DISPTIMEOUT:
                        DisplayDisplayTimeout(paradata.ToArray());
                        chkDisplayTimeoutSelection.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.TAMPCOMPARTEMENT:
                        DisplayTamperCompartment(paradata.ToArray());                        
                        chkTampercompartmentSelection.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.TAMPTHRESHOULD:
                        FillTamperThreshold(paradata.ToArray());
                        chkTamperThresholdSelection.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.NOOFBILLONLCD:
                        DisplayBillingonLCD(paradata.ToArray());
                        chkNoofBillingOnLCDSelection.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.MFGYEAR:
                        DisplayManufactureYear(paradata.ToArray());
                        chkManufactureYearSelection.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.LCDBacklight:
                        DisplayLCDBacklight(paradata.ToArray());
                        CHKlcdBacklightSelection.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.CTRation:
                        DisplayCTRatio(paradata.ToArray());
                        chkCTPTSelection.Checked = true;
                        chkCTRation.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.PTRatio:
                        DisplayPTRatio(paradata.ToArray());
                        chkCTPTSelection.Checked = true;
                        chkPTRatio.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.EVENTLOG:
                        DisplayEventLog(paradata.ToArray());
                        chkEventLogSelection.Checked = true;                        
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.AutoBilling:
                        DisplayAutoBilling(paradata.ToArray());
                        chkAutoBillingSelection.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.RS232:
                        DisplayRS232LockUnlock(paradata.ToArray());
                        chkRS232LockUnlockSelection.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.OVERVOLTAGE:
                        FillTamperThreshold(paradata.ToArray());
                        chkTamperThresholdSelection.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.LOWVOLTAGE:
                        FillTamperThreshold(paradata.ToArray());
                        chkTamperThresholdSelection.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.OVERLOAD:
                        FillTamperThreshold(paradata.ToArray());
                        chkTamperThresholdSelection.Checked = true;
                        break;                   
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.VERYLOWPF:
                        FillTamperThreshold(paradata.ToArray());
                        chkTamperThresholdSelection.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.RS485DeviceAddress:
                        DisplayRS485DeviceAddress(paradata.ToArray());
                        if(txtRS485DeviceAddress.Text.Trim()=="0") chkrs485address.Checked = false;//-New Check Updated
                        chkRS485Selection.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.MeterType:
                        DisplayMeterTypeDetail(paradata.ToArray());
                        chkmetertpeRS485.Checked = true;
                        chkRS485Selection.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct_3Ph.FactoryConfigurabelity:
                        Application.DoEvents();          
                        string tempfilePath = txtFactoryConfigPath.Text.Trim();
                        if (opencfgFilePath == Application.StartupPath + @"\E250.cfh" || tempfilePath == "") { chkFactoryConfigSelection.Checked = true; break; }
                        if (!File.Exists(tempfilePath))
                        {
                            MessageBox.Show("Please Select A Valid Factory Configurability File Path !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                        ClsFactoryConfigurabelity objfc = new ClsFactoryConfigurabelity();
                        objfc.FCSRevisionNumber =Convert.ToInt16(txtFCSRevisionNo.Text);
                        string displayRes = objfc.DisplayIntoExcelFileForFactoryConfigurability(tempfilePath, paradata.ToArray());
                        if (displayRes != "")
                        {
                            MessageBox.Show("Unable To Update Factory Configurability File, Display Error !" + "\n" + displayRes, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                        chkFactoryConfigSelection.Checked = true;
                        break;                    
                     
                }
                return true;
            }
            catch (Exception)
            {
                return false;

            }
        }

        private void ShowThresholdGenericField(bool isGeneric)
        {
            //txtoloccsl.Visible = isGeneric;
            //lblSanctionLoadOccinPercentage.Visible = isGeneric;
            //txtolressl.Visible = isGeneric;
            //lblSanctionLoadResinPercentage.Visible = isGeneric;
            //lblOverLoadMsg.Visible = isGeneric;
        }

        #endregion

        #region HDLC_TIME_OUT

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

            if (InterFrameTimeout < 200 || InterFrameTimeout > 500) return false;
            if (InactivityTimeout < 70 || InactivityTimeout > 120) return false;           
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
            if (receivedData[18] == 0x09) compValue = (compValue | (int)receivedData[20]);
            else compValue = (compValue | (int)receivedData[19]); //---For Old Sapphire Support as data type is 0x11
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
            
            List<byte> CTRatiobyte = new List<byte>();

            if (rdBtnEightdigits.Checked) CTRatiobyte.Add(0x00);
            else if (rdBtnSevendigits.Checked) CTRatiobyte.Add(0x01);
            else if (rdBtnSixdigits.Checked) CTRatiobyte.Add(0x02);
            else CTRatiobyte.Add(0x03);
 
            if (rdBtnMDResOneDecimalPlace.Checked) CTRatiobyte.Add(0x01);
            else if (rdBtnMDResTwoDecimalPlace.Checked) CTRatiobyte.Add(0x02);
            else CTRatiobyte.Add(0x03);

            if(rdBtnHighResolutionEnable.Checked) CTRatiobyte.Add(0x01);
            else CTRatiobyte.Add(0x00);
             
            return CTRatiobyte;
        }

        private void DisplayResolution(byte[] receivedData)
        {
            
                if (receivedData[20] == 0x00)rdBtnEightdigits.Checked = true;
                else if (receivedData[20] == 0x01)rdBtnSevendigits.Checked = true;
                else if (receivedData[20] == 0x02) rdBtnSixdigits.Checked = true;
                else rdBtnFivedigits.Checked = true;
                 
                if (receivedData[21] == 0x01) rdBtnMDResOneDecimalPlace.Checked = true;
                else if (receivedData[21] == 0x02)rdBtnMDResTwoDecimalPlace.Checked = true;
                else rdBtnMDResThreeDecimalPlace.Checked = true;                

                if (receivedData[22] == 0x00)rdBtnHighResolutionDisable.Checked = true;
                else rdBtnHighResolutionEnable.Checked = true;
           
        }
        private bool IsValidResolution()
        {
            if (!rdBtnEightdigits.Checked && !rdBtnSevendigits.Checked && !rdBtnSixdigits.Checked && !rdBtnFivedigits.Checked) return false;
            if (!rdBtnMDResOneDecimalPlace.Checked && !rdBtnMDResTwoDecimalPlace.Checked && !rdBtnMDResThreeDecimalPlace.Checked ) return false;
            if (!rdBtnHighResolutionDisable.Checked && !rdBtnHighResolutionEnable.Checked) return false;
            
            return true;
        }

        #endregion

        #region BillingDateandTime

        private bool IsValidatedBillingDateCycle()
        {

            //if (!chkBillDate.Checked && !chkBillCycle.Checked)
            //{
            //    this.tabConfigurations.SelectedTab = tabBillingDateTime;
            //    MessageBox.Show("Please Select any one option from Billing Date-Time and Cycle configuration !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
            //    return false;

            //}

            return true;
        }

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
            byte hour = 0xFF, date = 0xFE, minute = 0xFF, bBillingPeriod=0xFF;
            if (cmbBoxBillingPeriod.SelectedIndex == 1)
            {
                hour = Convert.ToByte(cmbBoxBillingHour.Text);
                date = Convert.ToByte(cmbBoxBillingDate.Text);
                minute = Convert.ToByte(cmbBoxBillingMinute.Text);
            }             
            if (rd_EvenMonth.Checked) bBillingPeriod = 0x00;  //-----------Bytes as per 3Phase DLMS & Sapphire
            else if (rd_oddMonth.Checked) bBillingPeriod = 0x01;
            else if (rd_everyMonth.Checked) bBillingPeriod = 0x02;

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
            BDTbyte.Add(bBillingPeriod);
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
            
            if (cmbBoxBillingPeriod.SelectedIndex < 0)
            {                 
                MessageBox.Show("Please Select A Valid Billing Period!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                return false;
                 
            }
            if (grpBillCycle.Enabled)
            {
                if (rd_EvenMonth.Checked || rd_oddMonth.Checked || rd_everyMonth.Checked || rdBillingPeriodBaseFunctionEnable.Checked) { /*do nothing*/ }
                else
                {                    
                    MessageBox.Show("Please Select A Valid Billing Cycle!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    return false;
                     
                }
            }
            return true;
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
                     //-----------Bytes as per 3Phase DLMS & Sapphire
            
                    if (receivedData[27] == 0x00) rd_EvenMonth.Checked = true;
                    else if (receivedData[27] == 0x01) rd_oddMonth.Checked = true;
                    else if (receivedData[27] == 0x02) rd_everyMonth.Checked = true;
                    else rdBillingPeriodBaseFunctionEnable.Checked = true;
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
                if (bCycle == (byte)BILLCYCLE.EVERYMONTH) rd_everyMonth.Checked = true;
                else if (bCycle == (byte)BILLCYCLE.ODDMONTH) rd_oddMonth.Checked = true;
                else if (bCycle == (byte)BILLCYCLE.EVENMONTH) rd_EvenMonth.Checked = true;
            }
        }

        private void cmbBoxBillingPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBoxBillingPeriod.SelectedIndex == 0) grpBillingDate.Enabled = false;
            else grpBillingDate.Enabled = true;
        }

        private void ChkBillingDateTimenCycle_CheckedChanged(object sender, EventArgs e)
        {
            //if (ChkBillingDateTimeCycleSelection.Checked) cmbBoxBillingPeriod.SelectedIndex = 0;
            //if (ChkBillingDateTimeCycleSelection.Checked)
            //{
            //    chkBillDate.Checked = true;
            //    chkBillCycle.Checked = true;
            //}
            if (ChkBillingDateTimeCycleSelection.Checked) this.tabConfigurations.SelectedTab = tabBillingDateTime;
        }

        private void cmbBoxBillingPeriod_SelectedValueChanged_1(object sender, EventArgs e)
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
                rdBillingPeriodBaseFunctionEnable.Checked = true;
                Application.DoEvents();
            }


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
                //if (LockoutTime % 15 !=0) return false;//--Removed for Sapphire as check are already in FW communicated by fw team
            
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
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectOBIS, txtboxobject, "0", 1M, DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectClassID, DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectValueAttribute)) return false;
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
                List<byte> LSCaptureobjectBytes = GetLSCaptureobjectBytes();
                if (LSCaptureobjectBytes == null || LSCaptureobjectBytes.Count <= 0) return false;
                if (chkNetMetering.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectValueAttribute, DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectOBIS, DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectClassID, DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectDataType_NetMetering, DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectDataLength, LSCaptureobjectBytes, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                }
                else
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectValueAttribute, DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectOBIS, DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectClassID, DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectDataType, DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectDataLength, LSCaptureobjectBytes, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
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

        private List<byte> GetLSCaptureobjectBytes()
        {
            int MaxParaSelectable = 14;
            int LSFirstByte = 0;
            int LSSecondByte = 0;
            int LSThirdByte = 0;
            int LSFourthByte = 0;     
            int icnt = 0;
           // if (chkBoxTamperStatus.Checked) { LSFirstByte = LSFirstByte | Convert.ToInt32(Math.Pow(2, 0)); icnt++; }
           //------------------------------Byte 1---------------------------------------------------------------------------
            if (chkBoxCurrentR.Checked) { LSFirstByte = LSFirstByte | Convert.ToInt32(Math.Pow(2, 0)); icnt++; }
            if (chkBoxCurrentY.Checked) { LSFirstByte = LSFirstByte | Convert.ToInt32(Math.Pow(2, 1)); icnt++; }
            if (chkBoxCurrentB.Checked) { LSFirstByte = LSFirstByte | Convert.ToInt32(Math.Pow(2, 2)); icnt++; }
            if (chkBoxVoltageR.Checked) { LSFirstByte = LSFirstByte | Convert.ToInt32(Math.Pow(2, 3)); icnt++; }
            if (chkBoxVoltageY.Checked) { LSFirstByte = LSFirstByte | Convert.ToInt32(Math.Pow(2, 4)); icnt++; }
            if (chkBoxVoltageB.Checked) { LSFirstByte = LSFirstByte | Convert.ToInt32(Math.Pow(2, 5)); icnt++; }
            if (chkBoxEnergykWh.Checked) { LSFirstByte = LSFirstByte | Convert.ToInt32(Math.Pow(2, 6)); icnt++; }
            if (chkBoxEnergykvarhLag.Checked) { LSFirstByte = LSFirstByte | Convert.ToInt32(Math.Pow(2, 7)); icnt++; }
            //------------------------------Byte 2---------------------------------------------------------------------------
            if (chkBoxEnergykvarhLead.Checked) { LSSecondByte = LSSecondByte | Convert.ToInt32(Math.Pow(2, 0)); icnt++; }
            if (chkBoxEnergykVAh.Checked) { LSSecondByte = LSSecondByte | Convert.ToInt32(Math.Pow(2, 1)); icnt++; }
            if (chkBoxFrequency.Checked) { LSSecondByte = LSSecondByte | Convert.ToInt32(Math.Pow(2, 2)); icnt++; }
            if (chkBoxTamperStatus.Checked) { LSSecondByte = LSSecondByte | Convert.ToInt32(Math.Pow(2, 3)); icnt++; }
            //=============================Net Metering Parameters===============================
            if (chkNetMetering.Checked)
            {
                if (chkBlockActiveEnergyR.Checked) { LSSecondByte = LSSecondByte | Convert.ToInt32(Math.Pow(2, 4)); icnt++; }
                if (chkBlockActiveEnergyY.Checked) { LSSecondByte = LSSecondByte | Convert.ToInt32(Math.Pow(2, 5)); icnt++; }
                if (chkBlockActiveEnergyB.Checked) { LSSecondByte = LSSecondByte | Convert.ToInt32(Math.Pow(2, 6)); icnt++; }
                if (chkBlockActiveEnergyImport.Checked) { LSSecondByte = LSSecondByte | Convert.ToInt32(Math.Pow(2, 7)); icnt++; }

                //------------------------------Byte 3---------------------------------------------------------------------------
                if (chkBlockActiveEnergyExport.Checked) { LSThirdByte = LSThirdByte | Convert.ToInt32(Math.Pow(2, 0)); icnt++; }
                if (chkBlockAApprentEnergyImport.Checked) { LSThirdByte = LSThirdByte | Convert.ToInt32(Math.Pow(2, 1)); icnt++; }
                if (chkBlockApparentEnergyExport.Checked) { LSThirdByte = LSThirdByte | Convert.ToInt32(Math.Pow(2, 2)); icnt++; }
                if (chkBlockReactiveEnergyQ1.Checked) { LSThirdByte = LSThirdByte | Convert.ToInt32(Math.Pow(2, 3)); icnt++; }
                if (chkBlockReactivEnergyQ2.Checked) { LSThirdByte = LSThirdByte | Convert.ToInt32(Math.Pow(2, 4)); icnt++; }
                if (chkBlockReactivEnergyQ3.Checked) { LSThirdByte = LSThirdByte | Convert.ToInt32(Math.Pow(2, 5)); icnt++; }
                if (chkBlockReactivEnergyQ4.Checked) { LSThirdByte = LSThirdByte | Convert.ToInt32(Math.Pow(2, 6)); icnt++; }
                if (chkFundamentalActiveABS.Checked) { LSThirdByte = LSThirdByte | Convert.ToInt32(Math.Pow(2, 7)); icnt++; }
                //------------------------------Byte 4---------------------------------------------------------------------------
                if (chkBlockReactiveEnergyQ12.Checked) { LSFourthByte = LSFourthByte | Convert.ToInt32(Math.Pow(2, 0)); icnt++; }
                if (chkBlockReactivEnergyQ34.Checked) { LSFourthByte = LSFourthByte | Convert.ToInt32(Math.Pow(2, 1)); icnt++; }
                if (chkBlockReactivEnergyQ14.Checked) { LSFourthByte = LSFourthByte | Convert.ToInt32(Math.Pow(2, 2)); icnt++; }
                if (chkBlockReactivEnergyQ23.Checked) { LSFourthByte = LSFourthByte | Convert.ToInt32(Math.Pow(2, 3)); icnt++; }
            }
            List<byte> LSCaptureobjectBytes = new List<byte>();            
            if (chkNetMetering.Checked)
            {
                MaxParaSelectable = 16;
                LSCaptureobjectBytes.Add(Convert.ToByte(LSFourthByte));
                LSCaptureobjectBytes.Add(Convert.ToByte(LSThirdByte));
                LSCaptureobjectBytes.Add(Convert.ToByte(LSSecondByte));
                LSCaptureobjectBytes.Add(Convert.ToByte(LSFirstByte));
            }
            else
            {
                LSCaptureobjectBytes.Add(Convert.ToByte(LSSecondByte));
                LSCaptureobjectBytes.Add(Convert.ToByte(LSFirstByte));
            }


            if (icnt > MaxParaSelectable) { MessageBox.Show("Only " +  MaxParaSelectable.ToString() + " Parameters can be selected", this.Name, MessageBoxButtons.OK, MessageBoxIcon.Stop); return null; }
            return LSCaptureobjectBytes;
        }

        private void DisplayLSCaptureobject(byte[] receivedData)
        {
            byte byteFirest = 0;
            byte byteSecond = 0;
            byte byteThird = 0;
            byte byteFourth = 0;

            if (receivedData[0x12] == 0x06)
            {
                chkNetMetering.Checked = true;
                byteFirest = receivedData[0x16];
                byteSecond = receivedData[0x15];
                byteThird = receivedData[0x14];
                byteFourth = receivedData[0x13];
            }
            else
            {
                byteFirest = receivedData[0x14];
                byteSecond = receivedData[0x13];
            }

            //BitArray bits = new BitArray(new byte[] { receivedData[0x14] });
            BitArray bits = new BitArray(new byte[] { byteFirest });  
            chkBoxCurrentR.Checked = bits[0];
            chkBoxCurrentY.Checked = bits[1];
            chkBoxCurrentB.Checked = bits[2];
            chkBoxVoltageR.Checked = bits[3];
            chkBoxVoltageY.Checked = bits[4];
            chkBoxVoltageB.Checked = bits[5];
            chkBoxEnergykWh.Checked = bits[6];
            chkBoxEnergykvarhLag.Checked = bits[7];

            //bits = new BitArray(new byte[] { receivedData[0x13] });
            bits = new BitArray(new byte[] { byteSecond });
            chkBoxEnergykvarhLead.Checked = bits[0];
            chkBoxEnergykVAh.Checked = bits[1];
            chkBoxFrequency.Checked = bits[2];
            chkBoxTamperStatus.Checked = bits[3];

            //========================Net Meterong Object ========================
                chkBlockActiveEnergyR.Checked = bits[4];
                chkBlockActiveEnergyY.Checked = bits[5];
                chkBlockActiveEnergyB.Checked = bits[6];
                chkBlockActiveEnergyImport.Checked = bits[7];

               
                //------------------------------Byte 3-------------------------------
                bits = new BitArray(new byte[] { byteThird });
                chkBlockActiveEnergyExport.Checked = bits[0];
                chkBlockAApprentEnergyImport.Checked = bits[1];
                chkBlockApparentEnergyExport.Checked = bits[2];
                chkBlockReactiveEnergyQ1.Checked = bits[3];
                chkBlockReactivEnergyQ2.Checked = bits[4];
                chkBlockReactivEnergyQ3.Checked = bits[5];
                chkBlockReactivEnergyQ4.Checked = bits[6];
                chkFundamentalActiveABS.Checked= bits[7];
                //------------------------------Byte 4--------------------------------
                bits = new BitArray(new byte[] { byteFourth });
                chkBlockReactiveEnergyQ12.Checked = bits[0];
                chkBlockReactivEnergyQ34.Checked = bits[1];
                chkBlockReactivEnergyQ14.Checked = bits[2];
                chkBlockReactivEnergyQ23.Checked = bits[3];

             


            
        }
 
        private bool IsValidLSCaptureobject()
        {
            Control.ControlCollection objselectedOption = this.grpLSCaptureobject.Controls;
            bool isSelected = false;
            bool isSelectedNet = false;
            foreach (Control C in objselectedOption)
            {
                try
                {
                    if (((CheckBox)C).Checked) isSelected = true;
                }
                catch (Exception)
                {
                }
            }

            if (chkNetMetering.Checked)
            {
                Control.ControlCollection objNetselectedOption = this.grpNetMetering.Controls;
                foreach (Control C in objNetselectedOption)
                {
                    try
                    {
                        if (((CheckBox)C).Checked) isSelectedNet = true;
                    }
                    catch (Exception)
                    {
                    }
                }
            }
            if (isSelected || isSelectedNet) return true;
            else return false;
        }

        private void chkLSobjectAll_CheckedChanged(object sender, EventArgs e)
        {
            Control.ControlCollection objselectedOption = this.grpLSCaptureobject.Controls;
            foreach (Control C in objselectedOption)
            {
                try
                {
                    ((CheckBox)C).Checked = chkLSobjectAll.Checked;
                }
                catch (Exception)
                {
                }
            }

            if (chkNetMetering.Checked)
            {
                Control.ControlCollection objNetselectedOption = this.grpNetMetering.Controls;
                foreach (Control C in objNetselectedOption)
                {
                    try
                    {
                        ((CheckBox)C).Checked = chkLSobjectAll.Checked;
                    }
                    catch (Exception)
                    {
                    }
                }
            }
        }

        #endregion
      
        #region DemanItegrationPeriod


        private bool IsValidIP()
        {
            //if (!rdBlockDemand.Checked && !rdSlidingDemand.Checked)
            //{
            //    MessageBox.Show("Please Select Atleast one Integration Period!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
            //    return false;
            //}
            //if (rdBlockDemand.Checked && cmbIntegrationPeriod.SelectedIndex < 0)
            //{
            //    MessageBox.Show("Please Select Valid Integration Period!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
            //    return false;
            //}
            //if (chkSlidingDemand.Checked && cmbIntegrationPeriodMain.SelectedIndex < 0)
            //{
            //    MessageBox.Show("Please Select Valid Integration Period!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
            //    return false;
            //}
            if (chkSlidingDemand.Checked && cmbIntegrationPeriodSub.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select Valid Integration Period!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                return false;
            }
            return true;
        }
        private bool ReadIntegrationPeriod()
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.DemandIPDataStracture.DemandIPOBIS, txtboxobject, "0", 1M, DLMSDataStracture.DemandIPDataStracture.DemandIPClassID, DLMSDataStracture.DemandIPDataStracture.DemandIPValueAttribute)) return false;
                DisplayIntegrationPeriod(GlobalObjects.objSerialComm.ReceiveBuffer);
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingOBIS, txtboxobject, "0", 1M, DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingClassID, DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingValueAttribute)) return false;
                    DisplayIntegrationPeriodSliding(GlobalObjects.objSerialComm.ReceiveBuffer);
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
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.DemandIPDataStracture.DemandIPValueAttribute, DLMSDataStracture.DemandIPDataStracture.DemandIPOBIS, DLMSDataStracture.DemandIPDataStracture.DemandIPClassID, DLMSDataStracture.DemandIPDataStracture.DemandIPDataType, DLMSDataStracture.DemandIPDataStracture.DemandIPDataLength, GetIPBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                    return true;
                }
                if (chkBlockDemand.Checked)
                {
                    //-------------If Block Demand Selected the 1st fire Sliding Demand Command Then Block Demand Command-----------------------
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingValueAttribute, DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingOBIS, DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingClassID, DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingDataType, DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingDataLength, GetIPSlidingBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.DemandIPDataStracture.DemandIPValueAttribute, DLMSDataStracture.DemandIPDataStracture.DemandIPOBIS, DLMSDataStracture.DemandIPDataStracture.DemandIPClassID, DLMSDataStracture.DemandIPDataStracture.DemandIPDataType, DLMSDataStracture.DemandIPDataStracture.DemandIPDataLength, GetIPBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                }
                else
                {
                    //-------------If Sliding Demand Selected the 1st fire Block Demand Command Then Sliding Demand Command-----------------------
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.DemandIPDataStracture.DemandIPValueAttribute, DLMSDataStracture.DemandIPDataStracture.DemandIPOBIS, DLMSDataStracture.DemandIPDataStracture.DemandIPClassID, DLMSDataStracture.DemandIPDataStracture.DemandIPDataType, DLMSDataStracture.DemandIPDataStracture.DemandIPDataLength, GetIPBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingValueAttribute, DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingOBIS, DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingClassID, DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingDataType, DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingDataLength, GetIPSlidingBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                    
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

        private List<byte> GetIPBytes()
        {
            int integrationPeriod = Convert.ToInt32(cmbIntegrationPeriod.Text);
            List<byte> IPbyte = new List<byte>();
            IPbyte.Add(Convert.ToByte((integrationPeriod & 0xFF00) >> 8));
            IPbyte.Add(Convert.ToByte(integrationPeriod & 0x00FF));
            return IPbyte;
        }
        private List<byte> GetIPSlidingBytes()
        {
            int integrationPeriod = Convert.ToInt32(cmbIntegrationPeriod.Text);
            int integrationPeriodS = Convert.ToInt32(cmbIntegrationPeriodSub.Text);
            List<byte> IPbyte = new List<byte>();
            IPbyte.Add(Convert.ToByte((integrationPeriod & 0xFF00) >> 8));
            if (!chkSlidingDemand.Checked) integrationPeriodS = 0;
            else
            {
                if (integrationPeriodS == 5) integrationPeriodS = 1;
                else if (integrationPeriodS == 10) integrationPeriodS = 2;
                else if (integrationPeriodS == 20) integrationPeriodS = 3;
            }

            byte temp1 = Convert.ToByte(integrationPeriodS * 16);
            byte temp2 = IPbyte[IPbyte.Count-1];
            IPbyte[IPbyte.Count - 1] = (byte)(temp1 + temp2);        
            IPbyte.Add(Convert.ToByte(integrationPeriod & 0x00FF));

            return IPbyte;
        }

        private void DisplayIntegrationPeriod(byte[] receivedData)
        {
            int compValue = 0;
            int compValueS = (int)receivedData[19] >> 4;
                compValue = (compValue | (int)receivedData[19]) << 8;
                compValue = (compValue | (int)receivedData[20]);
                cmbIntegrationPeriod.Text = Convert.ToString(compValue);
               
            
        }

        private void DisplayIntegrationPeriodSliding(byte[] receivedData)
        {
            int compValue = 0;
            int compValueS = (int)receivedData[19] >> 4;
            chkSlidingDemand.Checked = true;             
            compValue = ((compValue | (int)receivedData[19]) << 8) & 0x0FFF;
            compValue = (compValue | (int)receivedData[20]);

            cmbIntegrationPeriodSub.Items.Clear();
            ResetSlidingIP();
            if (compValueS == 1) cmbIntegrationPeriodSub.Text = "5";
            else if (compValueS == 2) cmbIntegrationPeriodSub.Text = "10";
            else if (compValueS == 3) cmbIntegrationPeriodSub.Text = "20";
            else { chkSlidingDemand.Checked = false; chkBlockDemand.Checked = true; }
            EnableIP();
        }

        private void chkBlockDemand_CheckedChanged(object sender, EventArgs e)
        {
            EnableIP();
        }

        private void chkSlidingDemand_CheckedChanged(object sender, EventArgs e)
        {
            EnableIP();
        }


        private void EnableIP()
        {
            if (chkSlidingDemand.Checked) { groupDemandWithSliding.Enabled = true; }
            else groupDemandWithSliding.Enabled = false;
        }        
        private void ResetSlidingIP()
        {
            cmbIntegrationPeriodSub.Items.Clear();
            if (cmbIntegrationPeriod.Text == "900") { cmbIntegrationPeriodSub.Items.Add("5"); }
            else if (cmbIntegrationPeriod.Text == "1800") { cmbIntegrationPeriodSub.Items.Add("5"); cmbIntegrationPeriodSub.Items.Add("10"); }
            else if (cmbIntegrationPeriod.Text == "3600") cmbIntegrationPeriodSub.Items.Add("20");
            if (cmbIntegrationPeriodSub.Items.Count >= 1) cmbIntegrationPeriodSub.SelectedIndex = 0;
        }
        private void chkIPSelection_CheckedChanged(object sender, EventArgs e)
        {
           // if (chkIPSelection.Checked) { rdBlockDemand.Checked = true; }
            if (chkIPSelection.Checked) this.tabConfigurations.SelectedTab = tabIntegrationPeriod;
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
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayOBIS, lstboxobject, "0", 1M, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayClassID, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayValueAttribute, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) { return false; }
                //FillDisplayParameters(GlobalObjects.objCOSEMLIB.BlockBuffer, 1);
                if (displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.OneByte)
                {
                    FillDisplayParameters(GlobalObjects.objCOSEMLIB.BlockBuffer, 1);
                }
                else
                {
                    FillDisplayParametersTwoByteVariant(GlobalObjects.objCOSEMLIB.BlockBuffer, 1);
                }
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
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayOBIS, lstboxobject, "0", 1M, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayClassID, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayValueAttribute, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) { return false; }
                //FillDisplayParameters(GlobalObjects.objCOSEMLIB.BlockBuffer, 1);
                if (displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.OneByte)
                {
                    FillDisplayParameters(GlobalObjects.objCOSEMLIB.BlockBuffer, 1);
                }
                else
                {
                    FillDisplayParametersTwoByteVariant(GlobalObjects.objCOSEMLIB.BlockBuffer, 1);
                }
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
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.DisplayHRDataStracture.DisplayHROBIS, lstboxobject, "0", 1M, DLMSDataStracture.DisplayHRDataStracture.DisplayHRClassID, DLMSDataStracture.DisplayHRDataStracture.DisplayHRValueAttribute, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) { return false; }
                //FillDisplayParameters(GlobalObjects.objCOSEMLIB.BlockBuffer,1);// (GlobalObjects.objSerialComm.ReceiveBuffer);
                if (displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.OneByte)
                {
                    FillDisplayParameters(GlobalObjects.objCOSEMLIB.BlockBuffer, 1);
                }
                else
                {
                    FillDisplayParametersTwoByteVariant(GlobalObjects.objCOSEMLIB.BlockBuffer, 1);
                }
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
                //List<byte> displayParams = GetDisplayParametersByte();
               // displayParams.Insert(0, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayDataType);
               // if (!objLI.WriteBlockDataToMeter(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayValueAttribute, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayOBIS, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayClassID, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayDataType, displayParams.Count, displayParams, DLMSDataStracture.DataStractureRequest.SetRequest_Block)) return false;
                //if (!objLI.WriteDataToMeter(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayValueAttribute, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayOBIS, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayClassID, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayDataType, (byte)displayParams.Count, displayParams, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;

                if (displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.OneByte)
                {
                    List<byte> displayParams = GetDisplayParametersByte();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayValueAttribute, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayOBIS, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayClassID, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayDataType, (byte)displayParams.Count, displayParams, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                }
                else
                {
                    List<byte> displayParams = GetDisplayParametersTwoByteVariant();
                    //int length = displayParams.Count;
                    //displayParams.Insert(0, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayDataType);
                    //displayParams.Insert(1, (byte)length);
                    if (!objLI.WriteBlockDataToMeter(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayValueAttribute, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayOBIS, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayClassID, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayDataType, displayParams.Count, displayParams, DLMSDataStracture.DataStractureRequest.SetRequest_Block)) return false;
                }
                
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
                //List<byte> displayParams = GetDisplayParametersByte();
               // displayParams.Insert(0, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayDataType);
               // if (!objLI.WriteBlockDataToMeter(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayValueAttribute, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayOBIS, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayClassID, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayDataType, displayParams.Count, displayParams, DLMSDataStracture.DataStractureRequest.SetRequest_Block)) return false;

               //if (!objLI.WriteDataToMeter(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayValueAttribute, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayOBIS, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayClassID, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayDataType, (byte)displayParams.Count, displayParams, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;

                if (displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.OneByte)
                {
                    List<byte> displayParams = GetDisplayParametersByte();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayValueAttribute, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayOBIS, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayClassID, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayDataType, (byte)displayParams.Count, displayParams, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                }
                else
                {
                    List<byte> displayParams = GetDisplayParametersTwoByteVariant();
                    //int length = displayParams.Count;
                    //displayParams.Insert(0, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayDataType);
                    //displayParams.Insert(1, (byte)length);
                    if (!objLI.WriteBlockDataToMeter(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayValueAttribute, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayOBIS, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayClassID, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayDataType, displayParams.Count, displayParams, DLMSDataStracture.DataStractureRequest.SetRequest_Block)) return false;
                }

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
                //List<byte> displayParams = GetDisplayParametersByte();
                //if (!objLI.WriteDataToMeter(DLMSDataStracture.DisplayHRDataStracture.DisplayHRValueAttribute, DLMSDataStracture.DisplayHRDataStracture.DisplayHROBIS, DLMSDataStracture.DisplayHRDataStracture.DisplayHRClassID, DLMSDataStracture.DisplayHRDataStracture.DisplayHRDataType, (byte)displayParams.Count, displayParams, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;

                if (displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.OneByte)
                {
                    List<byte> displayParams = GetDisplayParametersByte();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.DisplayHRDataStracture.DisplayHRValueAttribute, DLMSDataStracture.DisplayHRDataStracture.DisplayHROBIS, DLMSDataStracture.DisplayHRDataStracture.DisplayHRClassID, DLMSDataStracture.DisplayHRDataStracture.DisplayHRDataType, (byte)displayParams.Count, displayParams, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                }
                else
                {
                    List<byte> displayParams = GetDisplayParametersTwoByteVariant();
                    //int length = displayParams.Count;
                    //displayParams.Insert(0, DLMSDataStracture.DisplayHRDataStracture.DisplayHRDataType);
                    //displayParams.Insert(1, (byte)length);
                    if (!objLI.WriteBlockDataToMeter(DLMSDataStracture.DisplayHRDataStracture.DisplayHRValueAttribute, DLMSDataStracture.DisplayHRDataStracture.DisplayHROBIS, DLMSDataStracture.DisplayHRDataStracture.DisplayHRClassID, DLMSDataStracture.DisplayHRDataStracture.DisplayHRDataType, displayParams.Count, displayParams, DLMSDataStracture.DataStractureRequest.SetRequest_Block)) return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void FillDisplayParameters(byte[] receivedData, int index)
        {
            lstSelected.Items.Clear();
            string path = AppDomain.CurrentDomain.BaseDirectory + @"\Configuration\" + StaticConstants_3Phase.File_DisplayParameters_E250;
            if (!File.Exists(path))
            {
                MessageBox.Show("Display Parameter File Not Found!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }

            int nParamCount = receivedData[index++];
            byte nDispParam = 0;
            int itemIDX = 0;
            while (itemIDX < nParamCount)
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

        private void FillDisplayParametersTwoByteVariant(byte[] receivedData, int index)
        {
            lstSelected.Items.Clear();
            string path = AppDomain.CurrentDomain.BaseDirectory + @"\Configuration\" + StaticConstants_3Phase.File_DisplayParameters_E250;
            if (!File.Exists(path))
            {
                MessageBox.Show("Display Parameter File Not Found!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
             
            int nParamCount = receivedData[index++]/2;
                
            int itemIDX = 0, byteHi = 0, byteLo = 0, intDispParam = 0;
            while (itemIDX  < nParamCount )
            {                 
                byteHi = receivedData[itemIDX*2 + index];
                byteLo = receivedData[itemIDX*2 + index + 1];
                intDispParam = (byteHi << 8) | byteLo;
                string resultArr = ServiceClass.ServiceInstance.GetDisplayParametersValue(xmlParaListTable, "ID", intDispParam.ToString(), "Description", path);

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
            string path = AppDomain.CurrentDomain.BaseDirectory + @"\Configuration\" + StaticConstants_3Phase.File_DisplayParameters_E250;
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

        private List<byte> GetDisplayParametersTwoByteVariant()
        {
            List<byte> displayParams = new List<byte>();
            string path = AppDomain.CurrentDomain.BaseDirectory + @"\Configuration\" + StaticConstants_3Phase.File_DisplayParameters_E250;
            if (!File.Exists(path))
            {
                MessageBox.Show("Display Parameter File Not Found!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return null;
            }
            displayParams.Add(0x09);
            displayParams.Add((byte)(lstSelected.Items.Count*2));
            for (int itemIDX = 0; itemIDX < lstSelected.Items.Count; itemIDX++)
            {
                string resultArr = ServiceClass.ServiceInstance.GetDisplayParametersValue(xmlParaListTable, "Description", lstSelected.Items[itemIDX].ToString(), "ID", path);
                if (resultArr.Length > 3) continue;

                if (int.TryParse(resultArr, out objint))
                {
                    if (objint > 0xFFFF || objint < 0)
                    {
                        continue;
                    }
                    else
                    {
                        var byteLo = (byte)(objint & 0xFF);
                        var byteHi = (byte)((objint >> 8) & 0xFF);
                        displayParams.Add(byteHi);
                        displayParams.Add(byteLo);
                    }
                }
                
            }
            return displayParams;
        }

        bool IsvalidDisplayParameters()
        {
            if (chkDispPushButton.Checked)
            {
                
                if (lstDisplayPushSelected.Items.Count <= 0)
                {
                    MessageBox.Show("Select Atleast one Parameter From The Push Display List.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                    return false;
                }
            }
            if (chkDispAutoScroll.Checked)
            {
                if (lstDisplatAutoSelected.Items.Count <= 0)
                {
                    MessageBox.Show("Select Atleast one Parameter From The Auto Scroll Display List.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                    return false;
                }
            }

            if (chkdispHR.Checked)
            {
                if (lstDisplatHRSelected.Items.Count <= 0)
                {
                    MessageBox.Show("Select Atleast one Parameter From The High Resolution Display List.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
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
                string pushDisplayColName = "DisplayParams", scrollDisplayColname = "DisplayParams1";
                xmlDatadoc = new XmlDataDocument();
                string fPath = AppDomain.CurrentDomain.BaseDirectory + @"\Configuration\" + StaticConstants_3Phase.File_DisplayParameters_E250;
                if (!File.Exists(fPath)) return;
                xmlDatadoc.DataSet.ReadXml(fPath);
                ds = new DataSet();
                ds = xmlDatadoc.DataSet;
                lstDisplayPushAll.Items.Clear();
                lstDisplayAutoAll.Items.Clear();
                lstDisplayHRAll.Items.Clear();

                if (!ds.Tables.Contains("DisplayParams"))
                {
                    pushDisplayColName = "PushDisplayParams";
                    scrollDisplayColname = "ScrollDisplayParams";
                }

                int ItemIndex = 0;
                while (ItemIndex < ds.Tables[pushDisplayColName].Rows.Count)
                {
                    lstDisplayPushAll.Items.Add(ds.Tables[pushDisplayColName].Rows[ItemIndex++][2].ToString());
                }
                ItemIndex = 0;
                while (ItemIndex < ds.Tables[scrollDisplayColname].Rows.Count)
                {
                    lstDisplayAutoAll.Items.Add(ds.Tables[scrollDisplayColname].Rows[ItemIndex++][2].ToString());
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
                //if (ISItemAlreadySelected(item.ToString())) continue;//---Commeneted to allow multiple parameters as per FW team requierments on 15/03/2016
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
                if (!objLI.WriteDataToMeter(DLMSDataStracture.DisplayTimeoutDataStracture.DisplayTimeoutValueAttribute, DLMSDataStracture.DisplayTimeoutDataStracture.DisplayTimeoutOBIS, DLMSDataStracture.DisplayTimeoutDataStracture.DisplayTimeoutClassID, DLMSDataStracture.DisplayTimeoutDataStracture.DisplayTimeoutDataType, DLMSDataStracture.DisplayTimeoutDataStracture.DisplayTimeoutDataLength_3PhaseNonSmart, GetDisplayTimeoutBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;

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

           
            return Disptimeoutbytes;
        }

        private List<byte> GetDisplayCOpenBytes()
        {
            List<byte> DisplayCOpenbytes = new List<byte>();

            //DisplayCOpenbytes.Add()

            return DisplayCOpenbytes;
        }

        private void DisplayDisplayTimeout(byte[] receivedData)
        {
            
            int scrollTime = 0;
            int pushTimeout = 0;
            int autoScrollTime = 0;
           
            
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
          
            txtScrollTime.Text = scrollTime.ToString();
            txtBoxPushTimeout.Text = pushTimeout.ToString();
           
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
            int LockoutTime = Convert.ToInt32(cmbManufactureYear.Text);
            List<byte> LockoutTimebyte = new List<byte>();
            LockoutTimebyte.Add(Convert.ToByte((LockoutTime & 0xFF00) >> 8));
            LockoutTimebyte.Add(Convert.ToByte(LockoutTime & 0x00FF));
            return LockoutTimebyte;
        }



        private void DisplayManufactureYear(byte[] receivedData)
        {
            int compValue = 0;
            compValue = (compValue | (int)receivedData[19]) << 8;
            compValue = (compValue | (int)receivedData[20]);
            cmbManufactureYear.Text = Convert.ToString(compValue);
        }

        private bool IsValidManufactureYear()
        {
            if (cmbManufactureYear.SelectedIndex < 0) return false;
            return true;
        }


        #endregion

        #region Event And Alarm Log

        private bool ReadEventLog()
        {
            try
            {
                TextBox[] texboxobject = new TextBox[] { };
                 
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationOBIS_Event, texboxobject, "0", 1M, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationClassID, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationValueAttribute)) { return false; }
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
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationValueAttribute, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationOBIS_Event, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationClassID, DLMSDataStracture.OctetString_Type, (byte)tampConfigByte.Count, tampConfigByte, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                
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
            BitArray myarra = new BitArray(24);


            myarra[(int)TAMPERCONFIGBIT.PHASE_MISSING] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.OVER_VOLTAGE] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.LOW_VOLTAGE] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.VOLTAGE_UNBALANCE] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.CT_REVERSE] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.CT_OPEN] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.CURRENT_UNBALANCE] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.CT_BYPASS] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.OVER_CURRENT] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.MAGNET] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.ND] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.LOW_PF] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.COVER_OPEN] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.RELAY_MALFUNCTION] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.COMMS_REMOVAL] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.CONNECT_DISCONNECT] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.OVERLOAD] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.SelfDiagnostics] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.PowerFailure] = (bool)lstEventLog[uintret++].Checked;

            byte[] ret = new byte[myarra.Length / 8];
            myarra.CopyTo(ret, 0);
            return (ret.ToList());
        }

       

        private void DisplayEventLog(byte[] ReceiveBuffer)
        {

            int myindex = 0;
            byte tamperbyte1 = ReceiveBuffer[20];
            byte tamperbyte2 = ReceiveBuffer[21];
            byte tamperbyte3 = ReceiveBuffer[22];

            BitArray myarra = new BitArray(BitConverter.GetBytes(tamperbyte1).ToArray());

            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.PHASE_MISSING];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.OVER_VOLTAGE];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.LOW_VOLTAGE];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.VOLTAGE_UNBALANCE];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.CT_REVERSE];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.CT_OPEN];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.CURRENT_UNBALANCE];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.CT_BYPASS];

            myarra = new BitArray(BitConverter.GetBytes(tamperbyte2).ToArray());
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.OVER_CURRENT - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.MAGNET - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.ND - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.LOW_PF - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.COVER_OPEN - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.RELAY_MALFUNCTION - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.COMMS_REMOVAL - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.CONNECT_DISCONNECT - 8];

            myarra = new BitArray(BitConverter.GetBytes(tamperbyte3).ToArray());
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.OVERLOAD - 16];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.SelfDiagnostics - 16];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.PowerFailure - 16];




        }

      

        private void chkAllEventLog_CheckedChanged(object sender, EventArgs e)
        {
            int getitemIDX = 0;
            while (getitemIDX < lstEventLog.Length)
            {
                if (!strtamperdetails[getitemIDX].ToUpperInvariant().Contains("RESERVED")) lstEventLog[getitemIDX].Checked = chkAllEventLog.Checked;
                getitemIDX++;
            }
        }
  
        #endregion

        #region LCDBacklight


        private bool ReadLCDBacklight()
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.LCDBacklightDataStracture.LCDBacklightOBIS, txtboxobject, "0", 1M, DLMSDataStracture.LCDBacklightDataStracture.LCDBacklightClassID, DLMSDataStracture.LCDBacklightDataStracture.LCDBacklightValueAttribute)) return false;
                DisplayLCDBacklight(GlobalObjects.objSerialComm.ReceiveBuffer);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool WriteLCDBacklight()
        {
            try
            {

                if (!objLI.WriteDataToMeter(DLMSDataStracture.LCDBacklightDataStracture.LCDBacklightValueAttribute, DLMSDataStracture.LCDBacklightDataStracture.LCDBacklightOBIS, DLMSDataStracture.LCDBacklightDataStracture.LCDBacklightClassID, DLMSDataStracture.LCDBacklightDataStracture.LCDBacklightDataType, DLMSDataStracture.LCDBacklightDataStracture.LCDBacklightDataLength, GetLCDBacklightBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<byte> GetLCDBacklightBytes()
        {
            byte firstByte = 0;
            byte secondByte = 0;

            if (rdLCDbacklightPushON.Checked) firstByte = 0x24;
            else if (rdLCDbacklightContinousON.Checked) firstByte = 0x55;

            if (rdLCDbacklightEnable.Checked) secondByte = 0x00;
            else if (rdLCDbacklightDisable.Checked) secondByte = 0x01;

 
            List<byte> lcdBacklightBytes = new List<byte>();
            lcdBacklightBytes.Add(0x11);
            lcdBacklightBytes.Add(firstByte);
            lcdBacklightBytes.Add(0x11);
            lcdBacklightBytes.Add(secondByte);

            return lcdBacklightBytes;
        }



        private void DisplayLCDBacklight(byte[] receivedData)
        {
            if (receivedData[21] == 0x24) rdLCDbacklightPushON.Checked = true; //backlight on
            else if (receivedData[21] == 0x55) rdLCDbacklightContinousON.Checked = true;

            if (receivedData[23] == 0x00) rdLCDbacklightEnable.Checked = true;//LCD Backlight on Battery Supply 
            else rdLCDbacklightDisable.Checked = true;            
        }

        private bool IsValidLCDBacklight()
        {
            //---------For Both Configuration if Both should not un-Tick------------------------
            if (!rdLCDbacklightPushON.Checked && !rdLCDbacklightContinousON.Checked) return false;
            if (!rdLCDbacklightEnable.Checked && !rdLCDbacklightDisable.Checked) return false;
            return true;
        }

        #endregion

        #region CTPTRatio


        private bool ReadCTPT()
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

        private bool WriteCTPT()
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
            //int compValue = 0;
            //compValue = (compValue | (int)receivedData[19]) << 8;
            //compValue = (compValue | (int)receivedData[20]);
            //txtCTRatio.Text = Convert.ToString(compValue);

            string[] dataValue = DLMSDataStracture.DLMSDataFormator(receivedData, 18, false);
            if (dataValue != null) txtCTRatio.Text = dataValue[0];
        }

        private void DisplayPTRatio(byte[] receivedData)
        {
            //int compValue = 0;
           string[] dataValue = DLMSDataStracture.DLMSDataFormator(receivedData, 18, false);
           if (dataValue != null)  txtPTRatio.Text =dataValue[0];
            //compValue = (compValue | (int)receivedData[19]) << 8;
            //compValue = (compValue | (int)receivedData[20]);
           // txtPTRatio.Text = Convert.ToString(compValue);
        }
         
        private bool IsValidCTPT()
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
                //if (PTRatio < 1 || PTRatio > 100) return false;
                if (PTRatio < 1 || PTRatio > 300) return false; //---To support Sapphire HTCT
            }
            return true;
        }

        #endregion

        #region AutoBilling

        private bool ReadAutoBilling()
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.AutoBillingEnableDisableDataStracture.AutoBillingEnableDisableOBIS, txtboxobject, "0", 1M, DLMSDataStracture.AutoBillingEnableDisableDataStracture.AutoBillingEnableDisableClassID, DLMSDataStracture.AutoBillingEnableDisableDataStracture.AutoBillingEnableDisableValueAttribute)) return false;
                DisplayAutoBilling(GlobalObjects.objSerialComm.ReceiveBuffer);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool WriteAutoBilling()
        {
            try
            {

                if (!objLI.WriteDataToMeter(DLMSDataStracture.AutoBillingEnableDisableDataStracture.AutoBillingEnableDisableValueAttribute, DLMSDataStracture.AutoBillingEnableDisableDataStracture.AutoBillingEnableDisableOBIS, DLMSDataStracture.AutoBillingEnableDisableDataStracture.AutoBillingEnableDisableClassID, DLMSDataStracture.AutoBillingEnableDisableDataStracture.AutoBillingEnableDisableDataType, DLMSDataStracture.AutoBillingEnableDisableDataStracture.AutoBillingEnableDisableDataLength, GetAutoBillingBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<byte> GetAutoBillingBytes()
        {
            byte AutoBillingEnableDisable;
            if (rdAutoBillingEnable.Checked) AutoBillingEnableDisable = 0x01;
            else AutoBillingEnableDisable = 0x00;

            List<byte> autoBillingbyte = new List<byte>();           
            autoBillingbyte.Add(AutoBillingEnableDisable);
            return autoBillingbyte;          
            
        }
        
        private void DisplayAutoBilling(byte[] receivedData)
        {
            if (receivedData[19] == 0x01) rdAutoBillingEnable.Checked = true; 
            else rdAutoBillingdisable.Checked = true;
        }

        private bool IsValidAutoBilling()
        {
            if (!rdAutoBillingEnable.Checked && !rdAutoBillingdisable.Checked) return false;  
            return true;
        }


        #endregion

        #region RS232LockUnlock


        private bool ReadRS232LockUnlock()
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.RS232LockUnlockDataStracture.RS232LockUnlockOBIS, txtboxobject, "0", 1M, DLMSDataStracture.RS232LockUnlockDataStracture.RS232LockUnlockClassID, DLMSDataStracture.RS232LockUnlockDataStracture.RS232LockUnlockValueAttribute)) return false;
                DisplayRS232LockUnlock(GlobalObjects.objSerialComm.ReceiveBuffer);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool WriteRS232LockUnlock()
        {
            try
            {

                if (!objLI.WriteDataToMeter(DLMSDataStracture.RS232LockUnlockDataStracture.RS232LockUnlockValueAttribute, DLMSDataStracture.RS232LockUnlockDataStracture.RS232LockUnlockOBIS, DLMSDataStracture.RS232LockUnlockDataStracture.RS232LockUnlockClassID, DLMSDataStracture.RS232LockUnlockDataStracture.RS232LockUnlockDataType, DLMSDataStracture.RS232LockUnlockDataStracture.RS232LockUnlockDataLength, GetRS232LockUnlockBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<byte> GetRS232LockUnlockBytes()
        {
            byte rs232LockUnlock;
            if (rdRS232Lock.Checked) rs232LockUnlock = 0x01;
            else rs232LockUnlock = 0x00;

            List<byte> rs232lockunlockbyte = new List<byte>();
            rs232lockunlockbyte.Add(rs232LockUnlock);
            return rs232lockunlockbyte;   
      }

        private void DisplayRS232LockUnlock(byte[] receivedData)
        {
            if (receivedData[19] == 0x01) rdRS232Lock.Checked = true;
            else rdRS232unLock.Checked = true;
        }

        private bool IsValidRS232LockUnlock()
        {
            if (!rdRS232Lock.Checked && !rdRS232unLock.Checked) return false;
            return true;
        }


        #endregion

        #region TamperThreshold_TPDDLSpecefic


        private bool ReadTamperThreshold_TPDDL()
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                if (chkoverload.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadOBIS, txtboxobject, "0", 1M, DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadClassID, DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadValueAttribute)) { PBOverLoad.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; return false; }
                    DisplayOverLoadThresholdValue(GlobalObjects.objSerialComm.ReceiveBuffer);
                    PBOverLoad.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; 
                }
                if (chkovervoltage.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageOBIS, txtboxobject, "0", 1M, DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageClassID, DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageValueAttribute)) { PBOverVoltage.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; return false; }
                    DisplayOverVoltageThresholdValue(GlobalObjects.objSerialComm.ReceiveBuffer);
                    PBOverVoltage.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; 
                }
                if (chklowvoltage.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageOBIS, txtboxobject, "0", 1M, DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageClassID, DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageValueAttribute)) { PBLowVoltage.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; return false; }
                    DisplayLowVoltageThresholdValue(GlobalObjects.objSerialComm.ReceiveBuffer);
                    PBLowVoltage.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; 
                }               
                if (chkverylowpf.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperThresholdVeryLowPFDataStracture.TamperThresholdVeryLowPFOBIS, txtboxobject, "0", 1M, DLMSDataStracture.TamperThresholdVeryLowPFDataStracture.TamperThresholdVeryLowPFClassID, DLMSDataStracture.TamperThresholdVeryLowPFDataStracture.TamperThresholdVeryLowPFValueAttribute)) { PBVeryLowPF.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; return false; }
                    DisplayVeryLowPFThresholdValue(GlobalObjects.objSerialComm.ReceiveBuffer);
                    PBVeryLowPF.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View; 
                }
               

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool WriteTamperThreshold_TPDDL()
        {
            try
            {
                if (chkoverload.Checked) 
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadValueAttribute, DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadOBIS, DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadClassID, DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadDataType, DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadDataLength_3PhaseDLMS_TPDDL, GetTamperThresholdBytes_TPDDL_OverLoad(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { PBOverLoad.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; return false; }
                    PBOverLoad.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View;
                }
                if (chkovervoltage.Checked) 
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageValueAttribute, DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageOBIS, DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageClassID, DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageDataType, DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageDataLength, GetTamperThresholdBytes_TPDDL_OverVoltage(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { PBOverVoltage.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; return false; }
                    PBOverVoltage.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View;
                }
                if (chklowvoltage.Checked) 
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageValueAttribute, DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageOBIS, DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageClassID, DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageDataType, DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageDataLength, GetTamperThresholdBytes_TPDDL_LowVoltage(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { PBLowVoltage.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; return false; }
                    PBLowVoltage.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View;
                }
                if (chkverylowpf.Checked) 
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperThresholdVeryLowPFDataStracture.TamperThresholdVeryLowPFValueAttribute, DLMSDataStracture.TamperThresholdVeryLowPFDataStracture.TamperThresholdVeryLowPFOBIS, DLMSDataStracture.TamperThresholdVeryLowPFDataStracture.TamperThresholdVeryLowPFClassID, DLMSDataStracture.TamperThresholdVeryLowPFDataStracture.TamperThresholdVeryLowPFDataType, DLMSDataStracture.TamperThresholdVeryLowPFDataStracture.TamperThresholdVeryLowPFDataLength, GetTamperThresholdBytes_TPDDL_VeryLowPF(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { PBVeryLowPF.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Cancel_View; return false; }
                    PBVeryLowPF.Image = APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View;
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

        private List<byte> GetTamperThresholdBytes_TPDDL_OverLoad()
        {
            int temp1 = 0;
            List<byte> overLoadbyte = new List<byte>();
            string strOverLoadThresholdValueOP = txtOverLoadThresholdValueOP.Text.Replace(".", "");
            string strOverLoadThresholdValueRP = txtOverLoadThresholdValueRP.Text.Replace(".", "");
            string strOverLoadThresholdValueOV = txtOverLoadThresholdValueOV.Text.Replace(".", "");
            string strOverLoadThresholdValueRV = txtOverLoadThresholdValueRV.Text.Replace(".", "");

            temp1 = Int32.TryParse(strOverLoadThresholdValueOP, out temp1) ? temp1 : 0;
            overLoadbyte.Add(Convert.ToByte(temp1 >> 8));
            overLoadbyte.Add(Convert.ToByte(temp1 & 0x00FF));                //   OCCURRENCE TIME

            temp1 = Int32.TryParse(strOverLoadThresholdValueRP, out temp1) ? temp1 : 0;
            overLoadbyte.Add(Convert.ToByte(temp1 >> 8));
            overLoadbyte.Add(Convert.ToByte(temp1 & 0x00FF));                  ///   RESTORATION TIME
            ///   
            temp1 = Int32.TryParse(strOverLoadThresholdValueOV, out temp1) ? temp1 : 0;
            overLoadbyte.Add(Convert.ToByte(temp1 >> 24));
            overLoadbyte.Add(Convert.ToByte(temp1 >> 16));
            overLoadbyte.Add(Convert.ToByte(temp1 >> 8));
            overLoadbyte.Add(Convert.ToByte(temp1 & 0x00FF));                  ///   Occurance V

            temp1 = Int32.TryParse(strOverLoadThresholdValueRV, out temp1) ? temp1 : 0;
            overLoadbyte.Add(Convert.ToByte(temp1 >> 24));
            overLoadbyte.Add(Convert.ToByte(temp1 >> 16));
            overLoadbyte.Add(Convert.ToByte(temp1 >> 8));
            overLoadbyte.Add(Convert.ToByte(temp1 & 0x00FF));                  ///   Restorance V

            return overLoadbyte;
        }

        private List<byte> GetTamperThresholdBytes_TPDDL_OverVoltage()
        {
            int temp1 = 0;
            List<byte> overVoltagebyte = new List<byte>();
            temp1 = Int32.TryParse(txtOverVoltageThresholdValueOP.Text, out temp1) ? temp1 : 0;
            overVoltagebyte.Add(Convert.ToByte(temp1 >> 8));
            overVoltagebyte.Add(Convert.ToByte(temp1 & 0x00FF));               //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtOverVoltageThresholdValueRP.Text, out temp1) ? temp1 : 0;
            overVoltagebyte.Add(Convert.ToByte(temp1 >> 8));
            overVoltagebyte.Add(Convert.ToByte(temp1 & 0x00FF));                  ///   RESTORATION TIME
            ///   
            temp1 = Int32.TryParse(txtOverVoltageThresholdValueOV.Text, out temp1) ? temp1 : 0;
            overVoltagebyte.Add(Convert.ToByte(temp1 & 0x00FF));                  ///   Occurance V

            temp1 = Int32.TryParse(txtOverVoltageThresholdValueRV.Text, out temp1) ? temp1 : 0;
            overVoltagebyte.Add(Convert.ToByte(temp1 & 0x00FF));                  ///   Restorance V

            return overVoltagebyte;
        }

        private List<byte> GetTamperThresholdBytes_TPDDL_LowVoltage()
        {
            int temp1 = 0;
            List<byte> lowVoltagebyte = new List<byte>();

            temp1 = Int32.TryParse(txtLowVoltageThresholdValueOP.Text, out temp1) ? temp1 : 0;
            lowVoltagebyte.Add(Convert.ToByte(temp1 >> 8));
            lowVoltagebyte.Add(Convert.ToByte(temp1 & 0x00FF));                //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtLowVoltageThresholdValueRP.Text, out temp1) ? temp1 : 0;
            lowVoltagebyte.Add(Convert.ToByte(temp1 >> 8));
            lowVoltagebyte.Add(Convert.ToByte(temp1 & 0x00FF));                  ///   RESTORATION TIME
            ///   
            temp1 = Int32.TryParse(txtLowVoltageThresholdValueOV.Text, out temp1) ? temp1 : 0;
            lowVoltagebyte.Add(Convert.ToByte(temp1 & 0x00FF));                  ///   Occurance V

            temp1 = Int32.TryParse(txtLowVoltageThresholdValueRV.Text, out temp1) ? temp1 : 0;
            lowVoltagebyte.Add(Convert.ToByte(temp1 & 0x00FF));                 ///   Restorance V

            return lowVoltagebyte;
        }    

        private List<byte> GetTamperThresholdBytes_TPDDL_VeryLowPF()
        {
            int temp1 = 0;
            List<byte> verylowPFbyte = new List<byte>();

            temp1 = Int32.TryParse(txtVeryLowPFThresholdValueOP.Text, out temp1) ? temp1 : 0;
            verylowPFbyte.Add(Convert.ToByte(temp1 >> 8));
            verylowPFbyte.Add(Convert.ToByte(temp1 & 0x00FF));                //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtVeryLowPFThresholdValueRP.Text, out temp1) ? temp1 : 0;
            verylowPFbyte.Add(Convert.ToByte(temp1 >> 8));
            verylowPFbyte.Add(Convert.ToByte(temp1 & 0x00FF));                  ///   RESTORATION TIME

            temp1 = (byte)((int)(Convert.ToDouble(txtVeryLowPFThresholdValueOV.Text) * 10));
            verylowPFbyte.Add(Convert.ToByte(temp1 & 0x00FF));                  ///   Occurance V

            temp1 = (byte)((int)(Convert.ToDouble(txtVeryLowPFThresholdValueRV.Text) * 10));
            verylowPFbyte.Add(Convert.ToByte(temp1 & 0x00FF));                  ///   Restorance V

            return verylowPFbyte;
        }

        public void DisplayOverLoadThresholdValue(byte[] receivedData)
        {
            int compValue = 0;
            int arg_iIndex=18;
            //0x14
            compValue = (compValue | (int)receivedData[arg_iIndex++]) << 8;
            compValue = (compValue | (int)receivedData[arg_iIndex++]);

            if (compValue > 0)
            {
                txtOverLoadThresholdValueOP.Text = compValue.ToString();
            }
            else
            {
                txtOverLoadThresholdValueOP.Text = "";
            }

            compValue = 0;
            compValue = (compValue | (int)receivedData[arg_iIndex++]) << 8;
            compValue = (compValue | (int)receivedData[arg_iIndex++]);

            if (compValue > 0)
            {
                txtOverLoadThresholdValueRP.Text = compValue.ToString();
            }
            else
            {
                txtOverLoadThresholdValueRP.Text = "";
            }

            compValue = 0;
            compValue = (compValue | (int)receivedData[arg_iIndex++]) << 24;
            compValue = (compValue | (int)receivedData[arg_iIndex++]) << 16;
            compValue = (compValue | (int)receivedData[arg_iIndex++]) << 8;
            compValue = (compValue | (int)receivedData[arg_iIndex++]);

            double dcompValue = Convert.ToDouble(compValue) / 10;

            if (dcompValue > 0)
            {
                txtOverLoadThresholdValueOV.Text = dcompValue.ToString();
            }
            else
            {
                txtOverLoadThresholdValueOV.Text = "";
            }

            compValue = 0;
            compValue = (compValue | (int)receivedData[arg_iIndex++]) << 24;
            compValue = (compValue | (int)receivedData[arg_iIndex++]) << 16;
            compValue = (compValue | (int)receivedData[arg_iIndex++]) << 8;
            compValue = (compValue | (int)receivedData[arg_iIndex++]);

            dcompValue = Convert.ToDouble(compValue) / 10;

            if (dcompValue > 0)
            {
                txtOverLoadThresholdValueRV.Text = dcompValue.ToString();
            }
            else
            {
                txtOverLoadThresholdValueRV.Text = "";
            }
        }

        private void DisplayOverVoltageThresholdValue(byte[] receivedData)
        {
            int compValue = 0;

            compValue = (compValue | (int)receivedData[0x14]) << 8;
            compValue = (compValue | (int)receivedData[0x15]);

            if (compValue > 0)
            {
                txtOverVoltageThresholdValueOP.Text = compValue.ToString();
            }
            else
            {
                txtOverVoltageThresholdValueOP.Text = "";
            }

            compValue = 0;
            compValue = (compValue | (int)receivedData[0x16]) << 8;
            compValue = (compValue | (int)receivedData[0x17]);

            if (compValue > 0)
            {
                txtOverVoltageThresholdValueRP.Text = compValue.ToString();
            }
            else
            {
                txtOverVoltageThresholdValueRP.Text = "";
            }

            compValue = 0;
            compValue = (compValue | (int)receivedData[0x18]);

            if (compValue > 0)
            {
                txtOverVoltageThresholdValueOV.Text = compValue.ToString();
            }
            else
            {
                txtOverVoltageThresholdValueOV.Text = "";
            }

            compValue = 0;
            compValue = (compValue | (int)receivedData[0x19]);

            if (compValue > 0)
            {
                txtOverVoltageThresholdValueRV.Text = compValue.ToString();
            }
            else
            {
                txtOverVoltageThresholdValueRV.Text = "";
            }
        }

        private void DisplayLowVoltageThresholdValue(byte[] receivedData)
        {
            int compValue = 0;

            compValue = (compValue | (int)receivedData[0x14]) << 8;
            compValue = (compValue | (int)receivedData[0x15]);

            if (compValue > 0)
            {
                txtLowVoltageThresholdValueOP.Text = compValue.ToString();
            }
            else
            {
                txtLowVoltageThresholdValueOP.Text = "";
            }

            compValue = 0;
            compValue = (compValue | (int)receivedData[0x16]) << 8;
            compValue = (compValue | (int)receivedData[0x17]);

            if (compValue > 0)
            {
                txtLowVoltageThresholdValueRP.Text = compValue.ToString();
            }
            else
            {
                txtLowVoltageThresholdValueRP.Text = "";
            }

            compValue = 0;
            compValue = (compValue | (int)receivedData[0x18]);

            if (compValue > 0)
            {
                txtLowVoltageThresholdValueOV.Text = compValue.ToString();
            }
            else
            {
                txtLowVoltageThresholdValueOV.Text = "";
            }

            compValue = 0;
            compValue = (compValue | (int)receivedData[0x19]);

            if (compValue > 0)
            {
                txtLowVoltageThresholdValueRV.Text = compValue.ToString();
            }
            else
            {
                txtLowVoltageThresholdValueRV.Text = "";
            }
        }

        private void DisplayVeryLowPFThresholdValue(byte[] receivedData)
        {
            int compValue = 0;

            compValue = (compValue | (int)receivedData[0x14]) << 8;
            compValue = (compValue | (int)receivedData[0x15]);

            if (compValue > 0)
            {
                txtVeryLowPFThresholdValueOP.Text = compValue.ToString();
            }
            else
            {
                txtVeryLowPFThresholdValueOP.Text = "";
            }

            compValue = 0;
            compValue = (compValue | (int)receivedData[0x16]) << 8;
            compValue = (compValue | (int)receivedData[0x17]);

            if (compValue > 0)
            {
                txtVeryLowPFThresholdValueRP.Text = compValue.ToString();
            }
            else
            {
                txtVeryLowPFThresholdValueRP.Text = "";
            }

            compValue = 0;
            compValue = (compValue | (int)receivedData[0x18]);
            double dcompValue = Convert.ToDouble(compValue) / 10;

            if (dcompValue > 0)
            {
                txtVeryLowPFThresholdValueOV.Text = dcompValue.ToString();
            }
            else
            {
                txtVeryLowPFThresholdValueOV.Text = "";
            }

            compValue = 0;
            compValue = (compValue | (int)receivedData[0x19]);
            dcompValue = Convert.ToDouble(compValue) / 10;

            if (dcompValue > 0)
            {
                txtVeryLowPFThresholdValueRV.Text = dcompValue.ToString();
            }
            else
            {
                txtVeryLowPFThresholdValueRV.Text = "";
            }
        }


        private bool IsValidTamperThreshold_TPDDL()
        {
            string filePath = AppDomain.CurrentDomain.BaseDirectory + @"\Configuration\" + StaticConstants_3Phase.File_TamperThresholdValidation_TPDDL_E250;
            float minValue = 0, maxValue = 0;
            if (chkoverload.Checked)
            {
                //Over Load
                //txtOVOPersistence
                ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverLoad/Occurence/Param[@key=""58""]", out minValue, out maxValue, filePath);
                if (ValueInBetween(txtOverLoadThresholdValueOP.Text, minValue, maxValue) == false)
                {
                    MessageBox.Show("Invalid Over Load persistence time, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtOVOPersistence.Focus();
                    return false;
                }
                //txtOVOParam1
                ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverLoad/Occurence/Param[@key=""59""]", out minValue, out maxValue, filePath);
                if (ValueInBetween(txtOverLoadThresholdValueOV.Text, minValue, maxValue) == false)
                {
                    MessageBox.Show("Invalid Over Load Vx, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtOVOParam1.Focus();
                    return false;
                }
                //txtOVRPersistence
                ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverLoad/Restoration/Param[@key=""60""]", out minValue, out maxValue, filePath);
                if (ValueInBetween(txtOverLoadThresholdValueRP.Text, minValue, maxValue) == false)
                {
                    MessageBox.Show("Invalid Over Load persistence time, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtOVRPersistence.Focus();
                    return false;
                }
                //txtOVRParam1
                ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverLoad/Restoration/Param[@key=""61""]", out minValue, out maxValue, filePath);
                if (ValueInBetween(txtOverLoadThresholdValueRV.Text, minValue, maxValue) == false)
                {
                    MessageBox.Show("Invalid Over Load Vx, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtOVRParam1.Focus();
                    return false;
                }
            }
            if (chkovervoltage.Checked)
            {

                //Over voltage
                //txtOVOPersistence
                ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverVoltage/Occurence/Param[@key=""5""]", out minValue, out maxValue, filePath);
                if (ValueInBetween(txtOverVoltageThresholdValueOP.Text, minValue, maxValue) == false)
                {
                    MessageBox.Show("Invalid Over voltage persistence time, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtOVOPersistence.Focus();
                    return false;
                }
                //txtOVOParam1
                ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverVoltage/Occurence/Param[@key=""6""]", out minValue, out maxValue, filePath);
                if (ValueInBetween(txtOverVoltageThresholdValueOV.Text, minValue, maxValue) == false)
                {
                    MessageBox.Show("Invalid Over voltage Vx, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtOVOParam1.Focus();
                    return false;
                }
                //txtOVRPersistence
                ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverVoltage/Restoration/Param[@key=""7""]", out minValue, out maxValue, filePath);
                if (ValueInBetween(txtOverVoltageThresholdValueRP.Text, minValue, maxValue) == false)
                {
                    MessageBox.Show("Invalid Over voltage persistence time, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error); 
                    txtOVRPersistence.Focus();
                    return false;
                }
                //txtOVRParam1
                ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverVoltage/Restoration/Param[@key=""8""]", out minValue, out maxValue, filePath);
                if (ValueInBetween(txtOverVoltageThresholdValueRV.Text, minValue, maxValue) == false)
                {
                    MessageBox.Show("Invalid Over voltage Vx, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtOVRParam1.Focus();
                    return false;
                }
            }
            if (chklowvoltage.Checked)
            {

                //Low voltage
                //txtLVOPersistence
                ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/LowVoltage/Occurence/Param[@key=""9""]", out minValue, out maxValue, filePath);
                if (ValueInBetween(txtLowVoltageThresholdValueOP.Text, minValue, maxValue) == false)
                {
                    MessageBox.Show("Invalid Low voltage persistence time, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtLVOPersistence.Focus();
                    return false;
                }
                //txtLVOParam1
                ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/LowVoltage/Occurence/Param[@key=""10""]", out minValue, out maxValue, filePath);
                if (ValueInBetween(txtLowVoltageThresholdValueOV.Text, minValue, maxValue) == false)
                {
                    MessageBox.Show("Invalid Low voltage Vx, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtLVOParam1.Focus();
                    return false;
                }
                //txtLVRPersistence
                ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/LowVoltage/Restoration/Param[@key=""11""]", out minValue, out maxValue, filePath);
                if (ValueInBetween(txtLowVoltageThresholdValueRP.Text, minValue, maxValue) == false)
                {
                    MessageBox.Show("Invalid Low voltage persistence time, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtLVRPersistence.Focus();
                    return false;
                }
                //txtLVRParam1
                ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/LowVoltage/Restoration/Param[@key=""12""]", out minValue, out maxValue, filePath);
                if (ValueInBetween(txtLowVoltageThresholdValueRV.Text, minValue, maxValue) == false)
                {
                    MessageBox.Show("Invalid Low voltage Vx, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtLVRParam1.Focus();
                    return false;
                }
            }
            if (chkverylowpf.Checked)
            {

                //Very low PF
                //txtVLPFOPersistence
                ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VeryLowPF/Occurence/Param[@key=""49""]", out minValue, out maxValue, filePath);
                if (ValueInBetween(txtVeryLowPFThresholdValueOP.Text, minValue, maxValue) == false)
                {
                    MessageBox.Show("Invalid Very low PF persistence time, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtVLPFOPersistence.Focus();
                    return false;
                }
                //txtVLPFOParam1
                ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VeryLowPF/Occurence/Param[@key=""50""]", out minValue, out maxValue, filePath);
                if (ValueInBetween(txtVeryLowPFThresholdValueOV.Text, minValue, maxValue / 10) == false)
                {
                    MessageBox.Show("Invalid Very low PF value, It Should Be  >= " + minValue.ToString() + " & <= " + (maxValue/10).ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    txtVLPFOParam1.Focus();
                    return false;
                }
                //txtVLPFRPersistence
                ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VeryLowPF/Restoration/Param[@key=""51""]", out minValue, out maxValue, filePath);
                if (ValueInBetween(txtVeryLowPFThresholdValueRP.Text, minValue, maxValue) == false)
                {
                    MessageBox.Show("Invalid Very low PF persistence time, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtVLPFRPersistence.Focus();
                    return false;
                }
                //txtVLPFRParam1
                ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VeryLowPF/Restoration/Param[@key=""52""]", out minValue, out maxValue, filePath);
                if (ValueInBetween(txtVeryLowPFThresholdValueRV.Text, minValue, maxValue / 10) == false)
                {
                    MessageBox.Show("Invalid Very low PF value, It Should Be  >= " + minValue.ToString() + " & <= " + (maxValue/10).ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtVLPFRParam1.Focus();
                    return false;
                }
            }
            
            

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
               
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperCompartmentDataStracture.TamperCompartmentValueAttribute, DLMSDataStracture.TamperCompartmentDataStracture.TamperCompartmentOBIS, DLMSDataStracture.TamperCompartmentDataStracture.TamperCompartmentClassID, DLMSDataStracture.TamperCompartmentDataStracture.TamperCompartmentDataType, DLMSDataStracture.TamperCompartmentDataStracture.TamperCompartmentDataLength_3PhaseDLMS, GetTamperCompartmentBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                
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
           
            List<byte> TamperCompartmentBytes = new List<byte>();         

            TamperCompartmentBytes.Add(Convert.ToByte((Convert.ToInt32(txtBoxCompartment1.Text) & 0xFF00) >> 8));
            TamperCompartmentBytes.Add(Convert.ToByte((Convert.ToInt32(txtBoxCompartment1.Text) & 0x00FF)));

            TamperCompartmentBytes.Add(Convert.ToByte(((Convert.ToInt32(txtBoxCompartment2.Text) & 0xFF00) >> 8)));
            TamperCompartmentBytes.Add(Convert.ToByte((Convert.ToInt32(txtBoxCompartment2.Text) & 0x00FF)));

            TamperCompartmentBytes.Add(Convert.ToByte(((Convert.ToInt32(txtBoxCompartment3.Text) & 0xFF00) >> 8)));
            TamperCompartmentBytes.Add(Convert.ToByte((Convert.ToInt32(txtBoxCompartment3.Text) & 0x00FF)));

            TamperCompartmentBytes.Add(Convert.ToByte(((Convert.ToInt32(txtBoxCompartment4.Text) & 0xFF00) >> 8)));
            TamperCompartmentBytes.Add(Convert.ToByte((Convert.ToInt32(txtBoxCompartment4.Text) & 0x00FF)));

            TamperCompartmentBytes.Add(Convert.ToByte(((Convert.ToInt32(txtBoxCompartment5.Text) & 0xFF00) >> 8)));
            TamperCompartmentBytes.Add(Convert.ToByte((Convert.ToInt32(txtBoxCompartment5.Text) & 0x00FF)));

            TamperCompartmentBytes.Add(Convert.ToByte(((Convert.ToInt32(txtBoxCompartment6.Text) & 0xFF00) >> 8)));
            TamperCompartmentBytes.Add(Convert.ToByte((Convert.ToInt32(txtBoxCompartment6.Text) & 0x00FF)));

            
            return TamperCompartmentBytes;
        }



        private void DisplayTamperCompartment(byte[] receivedData)
        {
            
            int compValue = 0;

            compValue = (compValue | (int)receivedData[0x14]) << 8;
            compValue = (compValue | (int)receivedData[0x15]);
            if (compValue > 0) txtBoxCompartment1.Text = compValue.ToString();
            else txtBoxCompartment1.Text = "";

            compValue = 0;
            compValue = (compValue | (int)receivedData[0x16]) << 8;
            compValue = (compValue | (int)receivedData[0x17]);
            if (compValue > 0) txtBoxCompartment2.Text = compValue.ToString();
            else txtBoxCompartment2.Text = "";

            compValue = 0;
            compValue = (compValue | (int)receivedData[0x18]) << 8;
            compValue = (compValue | (int)receivedData[0x19]);
            if (compValue > 0) txtBoxCompartment3.Text = compValue.ToString();
            else txtBoxCompartment3.Text = "";

            compValue = 0;
            compValue = (compValue | (int)receivedData[0x1A]) << 8;
            compValue = (compValue | (int)receivedData[0x1B]);
            if (compValue > 0) txtBoxCompartment4.Text = compValue.ToString();
            else txtBoxCompartment4.Text = "";

            compValue = 0;
            compValue = (compValue | (int)receivedData[0x1C]) << 8;
            compValue = (compValue | (int)receivedData[0x1D]);
            if (compValue > 0) txtBoxCompartment5.Text = compValue.ToString();
            else txtBoxCompartment5.Text = "";

            compValue = 0;
            compValue = (compValue | (int)receivedData[0x1E]) << 8;
            compValue = (compValue | (int)receivedData[0x1F]);
            if (compValue > 0) txtBoxCompartment6.Text = compValue.ToString();
            else txtBoxCompartment6.Text = "";
 
           
        }

       

        private List<byte> GetByteTamperConfigData()
        {
            
            bool bcompartment3 = false;
            bool bcompartment4 = false;
            bool bcompartment6 = false;
            bool bcompartment7 = false;

           bool[] barr =  { false, false, bcompartment3, bcompartment4, false, bcompartment6, bcompartment7, false};

            BitArray barr1 = new BitArray(barr);

            byte[] Bytes = new byte[1];
            barr1.CopyTo(Bytes, 0);


            return Bytes.ToList();
           
        }

        private bool IsValidTamperCompartment()
        {
            
            const int maxcount = 496; // 496
            const int totalcount = 501; // 496
            if (!int.TryParse(txtBoxCompartment1.Text, out objint))return false;
            if (!int.TryParse(txtBoxCompartment2.Text, out objint))return false;
            if (!int.TryParse(txtBoxCompartment3.Text, out objint))return false;
            if (!int.TryParse(txtBoxCompartment4.Text, out objint))return false;
            if (!int.TryParse(txtBoxCompartment5.Text, out objint))return false;
            if (!int.TryParse(txtBoxCompartment6.Text, out objint))return false;
          
            int compartmentVal1 =  Convert.ToInt16(txtBoxCompartment1.Text);
            int compartmentVal2 =  Convert.ToInt16(txtBoxCompartment2.Text);
            int compartmentVal3 =  Convert.ToInt16(txtBoxCompartment3.Text);
            int compartmentVal4 =  Convert.ToInt16(txtBoxCompartment4.Text);
            int compartmentVal5 =  Convert.ToInt16(txtBoxCompartment5.Text);
            int compartmentVal6 =  Convert.ToInt16(txtBoxCompartment6.Text);
            
            if ((compartmentVal1 < 1 || compartmentVal1 > maxcount) || (compartmentVal2 < 1 || compartmentVal2 > maxcount) || (compartmentVal3 < 1 || compartmentVal3 > maxcount) || (compartmentVal4 < 1 || compartmentVal4 > maxcount) || (compartmentVal5 < 1 || compartmentVal5 > maxcount)) return false;
            if (compartmentVal6 != 1) return false;
            if ((compartmentVal1 + compartmentVal2 + compartmentVal3 + compartmentVal4 + compartmentVal5 + compartmentVal6) != totalcount) return false;
            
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

        #region TamperThresholdGeneric


        private bool ReadTamperThreshold()
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdOBIS, txtboxobject, "0", 1M, DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdClassID, DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdValueAttribute,DLMSDataStracture.DataStractureAccessSelector.Null_descriptor,null)) return false;
                FillTamperThreshold(GlobalObjects.objCOSEMLIB.BlockBuffer);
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
                List<byte> thresholdlist = GetTamperThresholdBytes();

                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2)
                {
                    //thresholdlist.RemoveAt(0);
                    //thresholdlist.RemoveAt(0);
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdValueAttribute, DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdOBIS, DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdClassID, DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdDataType_3PNONDLMS, (byte)thresholdlist.Count, thresholdlist, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                }
                else
                {
                    if (!objLI.WriteBlockDataToMeter(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdValueAttribute, DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdOBIS, DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdClassID, DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdDataType_3PNONDLMS, (byte)thresholdlist.Count, thresholdlist, DLMSDataStracture.DataStractureRequest.SetRequest_Block)) return false;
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
         /// <Sapphire Byte Structure>
         ///    Event Name 	                         Event Code 	 Data structure & Value
         ///   Voltage Unbalance       	                0B      	    012C012C14013C14013C
         ///   Power Failure threshold 	                33   	        0100
         ///   Missing Potential       	                0C      	    0
         ///   Over Voltage            	                0D 	            012C012C6565 
         ///   Low Voltage 	                            0E 	            012C012C3232
         ///   CT Bypass 	                            15 	            012C012C14141414
         ///   CT Open 	                                16 	            012C012C1414
         ///   Over Current 	                        17 	            012C012CF0A0
         ///   Very Low PF 	                            18 	            012C012C0303
         ///   2PN Tamper 	                            19 	            012C012C
         ///   Invalid Phase Association 	            1F 	            012C012C
         ///   Invalid Voltage 	                        20 	            012C012C
         ///   Current Unbalance 	                    21 	            012C012C14011401
         ///   Current Reversal 	                    22 	            012C012C1414
         ///   Magnetic Influence  	                    29 	            00140014
         ///   Neutral Disturbance 	                    2A 	            012C012C
         ///   Missing potential 	                    0C 	            012C012C2828
         ///   Overload 	                            25 	            012C012C03206E64
         ///   Current unbalance Neutral Current(In) 	21	            00

       /// </summary>
       /// <returns></returns>

        private List<byte> GetTamperThresholdBytes()
        {
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2) return GetTamperThresholdBytes_SapphireS2();
             
            List<byte> TamperThresholdBytes = new List<byte>();
            byte temp = 0;
            int temp1 = 0;

            TamperThresholdBytes.Add(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdDataType_3PNONDLMS);
            TamperThresholdBytes.Add(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdDataType_3PNONDLMS);
          
            //------------------New Start 11 (0x0B)-------------------------
            #region 3Phase MMP Code            
            TamperThresholdBytes.Add(0x0B);
            temp1 = Int32.TryParse(txtVUOPersistence.Text, out temp1) ? temp1 : 0;

            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtVURPersistence.Text, out temp1) ? temp1 : 0;

            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                  ///   RESTORATION TIME
            ///   
            TamperThresholdBytes.Add(byte.TryParse(txtVUOParam1.Text, out temp) ? temp : (byte)0);
            TamperThresholdBytes.Add(Convert.ToByte(cmbVUOParam3.SelectedIndex));
            TamperThresholdBytes.Add(byte.TryParse(txtVUOParam2.Text, out temp) ? temp : (byte)0);
            TamperThresholdBytes.Add(byte.TryParse(txtVURParam1.Text, out temp) ? temp : (byte)0);
            TamperThresholdBytes.Add(Convert.ToByte(cmbVURParam3.SelectedIndex));
            TamperThresholdBytes.Add(byte.TryParse(txtVURParam2.Text, out temp) ? temp : (byte)0);

            //  *** Power ON/Off ID(51)0x33 ******************

            TamperThresholdBytes.Add(0x33);
            TamperThresholdBytes.Add(byte.TryParse(txtPFOPersistence.Text, out temp) ? temp : (byte)0);
            TamperThresholdBytes.Add(0);                 //  Reserve Byte
            //  ***Voltage miss tamper- Current(I) ID(12)0x0C SAME AS  Missing potential detection ID(12) 0x0C*********
            TamperThresholdBytes.Add(0x0C);
            TamperThresholdBytes.Add(byte.TryParse(txtMPOParam1Current.Text, out temp) ? temp : (byte)0);
           
           
            //  *** Over Voltage ID(13) 0x0D****************
            TamperThresholdBytes.Add(0x0D);
            temp1 = Int32.TryParse(txtOVOPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            temp1 = Int32.TryParse(txtOVRPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                 //   OCCURRENCE TIME
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            TamperThresholdBytes.Add(byte.TryParse(txtOVOParam1.Text, out temp) ? temp : (byte)0);                 //   RESTORATION TIME
            TamperThresholdBytes.Add(byte.TryParse(txtOVRParam1.Text, out temp) ? temp : (byte)0);

            //  *** Low Voltage ID(14)  0x0E**************************
            TamperThresholdBytes.Add(0x0E);
            temp1 = Int32.TryParse(txtLVOPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            temp1 = Int32.TryParse(txtLVRPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                 //   OCCURRENCE TIME
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            TamperThresholdBytes.Add(byte.TryParse(txtLVOParam1.Text, out temp) ? temp : (byte)0);                 ///   RESTORATION TIME
            TamperThresholdBytes.Add(byte.TryParse(txtLVRParam1.Text, out temp) ? temp : (byte)0);


            //  ***  CT Bypass Occurence ID(21)  0x15 *********
            TamperThresholdBytes.Add(0x15);
            temp1 = Int32.TryParse(txtCTBOPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            temp1 = Int32.TryParse(txtCTBRPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                 //   OCCURRENCE TIME
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            TamperThresholdBytes.Add(byte.TryParse(txtCTBOParam1.Text, out temp) ? temp : (byte)0);                 //   RESTORATION TIME
            TamperThresholdBytes.Add(byte.TryParse(txtCTBOParam2.Text, out temp) ? temp : (byte)0);
            TamperThresholdBytes.Add(byte.TryParse(txtCTBRParam1.Text, out temp) ? temp : (byte)0);
            TamperThresholdBytes.Add(byte.TryParse(txtCTBRParam2.Text, out temp) ? temp : (byte)0);


            //  *** C.T. Open ID(22) 0x16*****************
            TamperThresholdBytes.Add(0x16);
            temp1 = Int32.TryParse(txtCTOOPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            temp1 = Int32.TryParse(txtCTORPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                 //   OCCURRENCE TIME
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            TamperThresholdBytes.Add(byte.TryParse(txtCTOOParam1.Text, out temp) ? temp : (byte)0);                 //   RESTORATION TIME
            TamperThresholdBytes.Add(byte.TryParse(txtCTORParam1.Text, out temp) ? temp : (byte)0);
                        

            //  *** Over Current ID(23) 0x17****************
            TamperThresholdBytes.Add(0x17);
            temp1 = Int32.TryParse(txtOCOPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            temp1 = Int32.TryParse(txtOCRPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                 //   OCCURRENCE TIME
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            TamperThresholdBytes.Add(byte.TryParse(txtOCOParam1.Text, out temp) ? temp : (byte)0);                 //   RESTORATION TIME
            TamperThresholdBytes.Add(byte.TryParse(txtOCRParam1.Text, out temp) ? temp : (byte)0);
           

            //  ***    Very Low Power Factor ID(24) 0x18 **********
            TamperThresholdBytes.Add(0x18);
            temp1 = Int32.TryParse(txtVLPFOPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtVLPFRPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME

            TamperThresholdBytes.Add((byte)((int)(Convert.ToDouble(txtVLPFOParam1.Text) * 10)));
            TamperThresholdBytes.Add((byte)((int)(Convert.ToDouble(txtVLPFRParam1.Text) * 10)));

            
            //*** ****************2PN  ID(0x19)************************************
            TamperThresholdBytes.Add(0x19);
            temp1 = Int32.TryParse(txt2PNPersistanceOCC.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txt2PNPersistanceRES.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME
            
            //*** ****************Invalid Phase Association  ID(0x1E)************************************

            TamperThresholdBytes.Add(0x1F);
            temp1 = Int32.TryParse(txtInvalidPhaseAssPersistanceOCC.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtInvalidPhaseAssPersistanceRES.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME
         
            //*** ****************Invalid Voltage  ID(0x20)************************************

            TamperThresholdBytes.Add(0x20);
            temp1 = Int32.TryParse(txtInvalidVoltagePersistanceOCC.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtInvalidVoltagePersistanceRES.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME
            //  *** Current Unbalanc ID(33)0x21*******************
            TamperThresholdBytes.Add(0x21);
            temp1 = Int32.TryParse(txtCUOPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtCURPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME

            TamperThresholdBytes.Add(byte.TryParse(txtCUOParam1.Text, out temp) ? temp : (byte)0);
            TamperThresholdBytes.Add(Convert.ToByte(cmbCUOParam3.SelectedIndex));
            TamperThresholdBytes.Add(byte.TryParse(txtCURParam1.Text, out temp) ? temp : (byte)0);
            TamperThresholdBytes.Add(Convert.ToByte(cmbCURParam3.SelectedIndex));

            //  *** Current Reversal ID(34)0x22 ***********
            TamperThresholdBytes.Add(0x22);
            temp1 = Int32.TryParse(txtCTROPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtCTRRPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME

            TamperThresholdBytes.Add(byte.TryParse(txtCTROParam1.Text, out temp) ? temp : (byte)0);
            TamperThresholdBytes.Add(byte.TryParse(txtCTRRParam1.Text, out temp) ? temp : (byte)0);
            //  *** Magnetic Influence ID(41)0x29**************
            TamperThresholdBytes.Add(0x29);
            temp1 = Int32.TryParse(txtMIOPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtMIRPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME

            //  *** Neutral Disturbance ID(42)0x2A  *************
            TamperThresholdBytes.Add(0x2A);
            temp1 = Int32.TryParse(txtNDOPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtNDRPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME

            //*** Missing potential detection ID(12) 0x0C******

            TamperThresholdBytes.Add(0xC);
            temp1 = Int32.TryParse(txtMPOPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtMPRPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME

            TamperThresholdBytes.Add(byte.TryParse(txtMPOParam1.Text, out temp) ? temp : (byte)0);
            TamperThresholdBytes.Add(byte.TryParse(txtMPRParam1.Text, out temp) ? temp : (byte)0);                 //   RESTORATION TIME

            
            //  *** *************Overload Occurrence  ID(37) 0x25 *******************

            TamperThresholdBytes.Add(0x25);
            temp1 = Int32.TryParse(txtoloccptime.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            temp1 = Int32.TryParse(txtolresptime.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            double dtemp = double.TryParse(txtoloccsl.Text, out dtemp) ? dtemp : 0;
            temp1 = (int)(dtemp * 100);

            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            dtemp = double.TryParse(txtolocct.Text, out dtemp) ? dtemp : 0;
            temp1 = (int)(dtemp * 10);

            temp1 = Int32.TryParse(txtolocct.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1));

            dtemp = double.TryParse(txtolrest.Text, out dtemp) ? dtemp : 0;
            temp1 = (int)(dtemp * 10);

            temp1 = Int32.TryParse(txtolrest.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1));

            //  ***Current unbalance tamper- Neutral Current(In) ID(33)0x21 SAME AS Current Imbalance ID(33)0x21********
            TamperThresholdBytes.Add(0x21);
            TamperThresholdBytes.Add(byte.TryParse(txtCUOParam2NueCurrent.Text, out temp) ? temp : (byte)0);

            #endregion

           
            string dogCsv = "";
            int ww=0;;
            while (ww < TamperThresholdBytes.Count)
            {
                string t=TamperThresholdBytes[ww++].ToString("X");
                t=t.PadLeft(2,'0');
                dogCsv += " " + t;
            }
             
            TamperThresholdBytes[1] = (byte)(TamperThresholdBytes.Count - 2);
            return TamperThresholdBytes;
        }

        /// <Sapphire S2 Byte Structure>
        ///    Event Name 	                         Event Code 	 Data structure & Value
        ///   Voltage Unbalance       	                0B      	    012C012C
        ///   Power Failure threshold 	                33   	        0100
        ///   Over Voltage            	                0D 	            012C012C  
        ///   Low Voltage 	                            0E 	            012C012C 
        ///   CT Bypass 	                            15 	            012C012C 
        ///   CT Open 	                                16 	            012C012C 
        ///   Over Current 	                        17 	            012C012C 
        ///   Very Low PF 	                            18 	            012C012C 
        ///   2PN Tamper 	                            19 	            012C012C
        ///   Invalid Phase Association 	            1F 	            012C012C
        ///   Invalid Voltage 	                        20 	            012C012C
        ///   Current Unbalance 	                    21 	            012C012C 
        ///   Current Reversal 	                    22 	            012C012C 
        ///   Magnetic Influence  	                    29 	            00140014
        ///   Neutral Disturbance 	                    2A 	            012C012C
        ///   Missing potential 	                    0C 	            012C012C 
        ///   Overload & Sanction Over Load KVA	    25 	            012C011401F4
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private List<byte> GetTamperThresholdBytes_SapphireS2()
        {

            List<byte> TamperThresholdBytes = new List<byte>();
            byte temp = 0;
            int temp1 = 0;

            //TamperThresholdBytes.Add(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdDataType_3PNONDLMS);
            //TamperThresholdBytes.Add(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdDataType_3PNONDLMS);

            //------------------New Start 11 (0x0B)-------------------------
            #region 3Phase MMP Code
            TamperThresholdBytes.Add(0x0B);
            temp1 = Int32.TryParse(txtVUOPersistence.Text, out temp1) ? temp1 : 0;

            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtVURPersistence.Text, out temp1) ? temp1 : 0;

            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                  ///   RESTORATION TIME
           

            //  *** Power ON/Off ID(51)0x33 ******************

            TamperThresholdBytes.Add(0x33);
            TamperThresholdBytes.Add(byte.TryParse(txtPFOPersistence.Text, out temp) ? temp : (byte)0);
            TamperThresholdBytes.Add(0);                 //  Reserve Byte
            
            //  *** Over Voltage ID(13) 0x0D****************
            TamperThresholdBytes.Add(0x0D);
            temp1 = Int32.TryParse(txtOVOPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            temp1 = Int32.TryParse(txtOVRPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                 //   OCCURRENCE TIME
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

           
            //  *** Low Voltage ID(14)  0x0E**************************
            TamperThresholdBytes.Add(0x0E);
            temp1 = Int32.TryParse(txtLVOPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            temp1 = Int32.TryParse(txtLVRPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                 //   OCCURRENCE TIME
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            //  ***  CT Bypass Occurence ID(21)  0x15 *********
            TamperThresholdBytes.Add(0x15);
            temp1 = Int32.TryParse(txtCTBOPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            temp1 = Int32.TryParse(txtCTBRPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                 //   OCCURRENCE TIME
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            //  *** C.T. Open ID(22) 0x16*****************
            TamperThresholdBytes.Add(0x16);
            temp1 = Int32.TryParse(txtCTOOPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            temp1 = Int32.TryParse(txtCTORPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                 //   OCCURRENCE TIME
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            
            //  *** Over Current ID(23) 0x17****************
            TamperThresholdBytes.Add(0x17);
            temp1 = Int32.TryParse(txtOCOPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            temp1 = Int32.TryParse(txtOCRPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                 //   OCCURRENCE TIME
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            //  ***    Very Low Power Factor ID(24) 0x18 **********
            TamperThresholdBytes.Add(0x18);
            temp1 = Int32.TryParse(txtVLPFOPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtVLPFRPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME

            //*** ****************2PN  ID(0x19)************************************
            TamperThresholdBytes.Add(0x19);
            temp1 = Int32.TryParse(txt2PNPersistanceOCC.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txt2PNPersistanceRES.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME

            //*** ****************Invalid Phase Association  ID(0x1E)************************************

            TamperThresholdBytes.Add(0x1F);
            temp1 = Int32.TryParse(txtInvalidPhaseAssPersistanceOCC.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtInvalidPhaseAssPersistanceRES.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME

            //*** ****************Invalid Voltage  ID(0x20)************************************

            TamperThresholdBytes.Add(0x20);
            temp1 = Int32.TryParse(txtInvalidVoltagePersistanceOCC.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtInvalidVoltagePersistanceRES.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME
            //  *** Current Unbalanc ID(33)0x21*******************
            TamperThresholdBytes.Add(0x21);
            temp1 = Int32.TryParse(txtCUOPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtCURPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME


            //  *** Current Reversal ID(34)0x22 ***********
            TamperThresholdBytes.Add(0x22);
            temp1 = Int32.TryParse(txtCTROPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtCTRRPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME

            //  *** Magnetic Influence ID(41)0x29**************
            TamperThresholdBytes.Add(0x29);
            temp1 = Int32.TryParse(txtMIOPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtMIRPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME

            //  *** Neutral Disturbance ID(42)0x2A  *************
            TamperThresholdBytes.Add(0x2A);
            temp1 = Int32.TryParse(txtNDOPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtNDRPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME

            //*** Missing potential detection ID(12) 0x0C******

            TamperThresholdBytes.Add(0xC);
            temp1 = Int32.TryParse(txtMPOPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

            temp1 = Int32.TryParse(txtMPRPersistence.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME


            //  *** *************Overload Occurrence  ID(37) 0x25 *******************

            TamperThresholdBytes.Add(0x25);
            temp1 = Int32.TryParse(txtoloccptime.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            temp1 = Int32.TryParse(txtolresptime.Text, out temp1) ? temp1 : 0;
            TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            //------------------Sanction Over Load KVA------------------
            //double dtemp = double.TryParse(txtoloccsl.Text, out dtemp) ? dtemp : 0;
            //temp1 = (int)(dtemp * 100);

            //TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
            //TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

            #endregion


            string dogCsv = "";
            int ww = 0; ;
            while (ww < TamperThresholdBytes.Count)
            {
                string t = TamperThresholdBytes[ww++].ToString("X");
                t = t.PadLeft(2, '0');
                dogCsv += " " + t;
            }

           // TamperThresholdBytes[1] = (byte)(TamperThresholdBytes.Count - 2);
            return TamperThresholdBytes;
        }

        private void txtMPOParam1Current_TextChanged(object sender, EventArgs e)
        {
            txtMPRParam1Current.Text = txtMPOParam1Current.Text;
        }

        private void FillTamperThreshold(byte[] receivedData)
        {
            try
            {
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2) { FillTamperThreshold_SapphireS2(receivedData); return; }
                
                int nIndex = 0x00;
                nIndex++; //Type of string
                int dataLength = receivedData[nIndex];
                nIndex++;  //Len of String

                nIndex += 1;
                txtVUOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtVURPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtVUOParam1.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;
                cmbVUOParam3.SelectedIndex = receivedData[nIndex];
                nIndex += 1;
                txtVUOParam2.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;
                txtVURParam1.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;
                cmbVURParam3.SelectedIndex = receivedData[nIndex];
                nIndex += 1;
                txtVURParam2.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;

                nIndex += 1;
                txtPFOPersistence.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1; //-----Reserve
                nIndex += 2;
                txtMPOParam1Current.Text = ((int)receivedData[nIndex]).ToString();
                txtMPRParam1Current.Text = ((int)receivedData[nIndex]).ToString(); // Same Occurance value only for display
                nIndex += 1;

                nIndex += 1;
                txtOVOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtOVRPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtOVOParam1.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;
                txtOVRParam1.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;

                nIndex += 1;
                txtLVOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtLVRPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtLVOParam1.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;
                txtLVRParam1.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;

                nIndex += 1;
                txtCTBOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtCTBRPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtCTBOParam1.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;
                txtCTBOParam2.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;
                txtCTBRParam1.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;
                txtCTBRParam2.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;

                nIndex += 1;
                txtCTOOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtCTORPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtCTOOParam1.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;
                txtCTORParam1.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;

              
                //nIndex += 7;


                nIndex += 1;
                txtOCOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtOCRPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtOCOParam1.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;
                txtOCRParam1.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;
                


                nIndex += 1;
                txtVLPFOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtVLPFRPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtVLPFOParam1.Text = (((double)receivedData[nIndex]) / 10).ToString();
                nIndex += 1;
                txtVLPFRParam1.Text = (((double)receivedData[nIndex]) / 10).ToString();
                nIndex += 1;

                //---------------------------
                nIndex += 1; //ID 0x19
                txt2PNPersistanceOCC.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txt2PNPersistanceRES.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;

                nIndex += 1; //ID 0x1F
                txtInvalidPhaseAssPersistanceOCC.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtInvalidPhaseAssPersistanceRES.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;

                nIndex += 1; //ID 0x20
                txtInvalidVoltagePersistanceOCC.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtInvalidVoltagePersistanceRES.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                //nIndex += 5;

                //nIndex += 5;

                //nIndex += 5;

                nIndex += 1;
                txtCUOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtCURPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtCUOParam1.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;
                cmbCUOParam3.SelectedIndex = receivedData[nIndex];
                nIndex += 1;
                txtCURParam1.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;
                cmbCURParam3.SelectedIndex = receivedData[nIndex];
                nIndex += 1;


                nIndex += 1;
                txtCTROPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtCTRRPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtCTROParam1.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;
                txtCTRRParam1.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;

                nIndex += 1;
                txtMIOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtMIRPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;

                nIndex += 1;
                txtNDOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtNDRPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;


                nIndex += 1;
                txtMPOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtMPRPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtMPOParam1.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;
                txtMPRParam1.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1;

                if (dataLength > nIndex) //-----For LTCT New implementation
                {
                   


                    nIndex += 1;// Overload Tamper ID 0x25

                    // Over load occurance time 
                    int itemp = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]);
                    txtoloccptime.Text = (itemp).ToString();

                    nIndex += 2;

                    // Over load restoration time
                    itemp = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]);
                    txtolresptime.Text = (itemp).ToString();

                    nIndex += 2;

                    // Sansaction load in KVA

                    itemp = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]);
                    txtoloccsl.Text = ((double)(itemp / 100.0)).ToString("0.00");
                    //txtolressl.Text = txtoloccsl.Text;

                    nIndex += 2;

                    // x% of SL for detection
                    itemp = ((int)receivedData[nIndex]);
                    txtolocct.Text = (itemp).ToString();

                    nIndex += 1;

                    // y% of SL for restoreation
                    itemp = ((int)receivedData[nIndex]);
                    txtolrest.Text = (itemp).ToString();

                    nIndex += 2;

                    if (receivedData.Length > nIndex) txtCUOParam2NueCurrent.Text = ((int)receivedData[nIndex]).ToString(); // Only Occurance value
                }


            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void FillTamperThreshold_SapphireS2(byte[] receivedData)
        {
            try
            {
                //string data = "09550b3c003c003305000d3c003c000e3c003c00153c003c00163c003c00173c003c00183c003c0019000000001f3c003c00203c000000213c003c00223c003c00293c003c002a3c003c000c3c003c0025000000000000e8677e";
                //int strintIndex=0;
                //for (int i = 0; i < data.Length-8; i++)
                //{
                //    receivedData[i] = (byte)Convert.ToInt32(data.Substring(strintIndex, 2),16);
                //    strintIndex += 2;
                //}
                int nIndex = 0x00;
                if (receivedData[nIndex] == 0x09)
                {
                    nIndex++; //Type of string
                    int dataLength = receivedData[nIndex];
                    nIndex++;  //Len of String
                }

                nIndex += 1;
                txtVUOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtVURPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                //txtVUOParam1.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;
                //cmbVUOParam3.SelectedIndex = receivedData[nIndex];
                //nIndex += 1;
                //txtVUOParam2.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;
                //txtVURParam1.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;
                //cmbVURParam3.SelectedIndex = receivedData[nIndex];
                //nIndex += 1;
                //txtVURParam2.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;

                nIndex += 1;
                txtPFOPersistence.Text = ((int)receivedData[nIndex]).ToString();
                nIndex += 1; //-----Reserve
                //nIndex += 2;
                //txtMPOParam1Current.Text = ((int)receivedData[nIndex]).ToString();
                ////txtMPRParam1Current.Text = ((int)receivedData[nIndex]).ToString(); // Same Occurance value only for display
                nIndex += 1;

                nIndex += 1;
                txtOVOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtOVRPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                //txtOVOParam1.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;
                //txtOVRParam1.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;

                nIndex += 1;
                txtLVOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtLVRPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                //txtLVOParam1.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;
                //txtLVRParam1.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;

                nIndex += 1;
                txtCTBOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtCTBRPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                //txtCTBOParam1.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;
                //txtCTBOParam2.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;
                //txtCTBRParam1.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;
                //txtCTBRParam2.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;

                nIndex += 1;
                txtCTOOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtCTORPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                //txtCTOOParam1.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;
                //txtCTORParam1.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;


                //nIndex += 7;


                nIndex += 1;
                txtOCOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtOCRPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                //txtOCOParam1.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;
                //txtOCRParam1.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;



                nIndex += 1;
                txtVLPFOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtVLPFRPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                //txtVLPFOParam1.Text = (((double)receivedData[nIndex]) / 10).ToString();
                //nIndex += 1;
                //txtVLPFRParam1.Text = (((double)receivedData[nIndex]) / 10).ToString();
                //nIndex += 1;

                //---------------------------
                nIndex += 1; //ID 0x19
                txt2PNPersistanceOCC.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txt2PNPersistanceRES.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;

                nIndex += 1; //ID 0x1F
                txtInvalidPhaseAssPersistanceOCC.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtInvalidPhaseAssPersistanceRES.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;

                nIndex += 1; //ID 0x20
                txtInvalidVoltagePersistanceOCC.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtInvalidVoltagePersistanceRES.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                //nIndex += 5;

                //nIndex += 5;

                //nIndex += 5;

                nIndex += 1;
                txtCUOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtCURPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                //txtCUOParam1.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;
                //cmbCUOParam3.SelectedIndex = receivedData[nIndex];
                //nIndex += 1;
                //txtCURParam1.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;
                //cmbCURParam3.SelectedIndex = receivedData[nIndex];
                //nIndex += 1;


                nIndex += 1;
                txtCTROPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtCTRRPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                //txtCTROParam1.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;
                //txtCTRRParam1.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;

                nIndex += 1;
                txtMIOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtMIRPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;

                nIndex += 1;
                txtNDOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtNDRPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;


                nIndex += 1;
                txtMPOPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                txtMPRPersistence.Text = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]).ToString();
                nIndex += 2;
                //txtMPOParam1.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;
                //txtMPRParam1.Text = ((int)receivedData[nIndex]).ToString();
                //nIndex += 1;

                //if (dataLength > nIndex) //-----For LTCT New implementation
                //{



                    nIndex += 1;// Overload Tamper ID 0x25

                    // Over load occurance time 
                    int itemp = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]);
                    txtoloccptime.Text = (itemp).ToString();

                    nIndex += 2;

                    // Over load restoration time
                    itemp = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]);
                    txtolresptime.Text = (itemp).ToString();

                    nIndex += 2;

                    // Sansaction Over load in KVA

                    //itemp = (((int)receivedData[nIndex] << 8) | (int)receivedData[nIndex + 1]);
                    //txtoloccsl.Text = ((double)(itemp / 100.0)).ToString("0.00");
                    //txtolressl.Text = txtoloccsl.Text;

                    //nIndex += 2;

                    //// x% of SL for detection
                    //itemp = ((int)receivedData[nIndex]);
                    //txtolocct.Text = (itemp).ToString();

                    //nIndex += 1;

                    //// y% of SL for restoreation
                    //itemp = ((int)receivedData[nIndex]);
                    //txtolrest.Text = (itemp).ToString();

                    //nIndex += 2;

                    //if (receivedData.Length > nIndex) txtCUOParam2NueCurrent.Text = ((int)receivedData[nIndex]).ToString(); // Only Occurance value
                //}


            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
                
        private bool IsValidTamperThreshold()
        {
                    string filePath =  AppDomain.CurrentDomain.BaseDirectory + @"\Configuration\" + StaticConstants_3Phase.File_TamperThresholdValidation_E250;
                    float minValue = 0, maxValue = 0;
                    if (!File.Exists(filePath)) return false;
                    //txtMPOPersistence.Text 
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/MissingPotential/Occurence/Param[@key=""1""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtMPOPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Missing potential persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtMPOPersistence.Focus();
                        return false;
                    }

                    //txtMPOParam1
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/MissingPotential/Occurence/Param[@key=""2""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtMPOParam1.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Missing potential V < , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtMPOParam1.Focus();
                        return false;
                    }

                    //txtMPRPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/MissingPotential/Restoration/Param[@key=""3""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtMPRPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Missing potential persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtMPRPersistence.Focus();
                        return false;
                    }
                    //txtMPOParam1Current
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VoltagemissTamperCurrent/Occurence/Param[@key=""70""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtMPOParam1Current.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Missing potential Current Value , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtMPOParam1Current.Focus();
                        return false;
                    }

                    //txtMPRParam1
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/MissingPotential/Restoration/Param[@key=""4""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtMPRParam1.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Missing potential V > , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtMPRParam1.Focus();
                        return false;
                    }


                    //txtOVOPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverVoltage/Occurence/Param[@key=""5""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtOVOPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Over voltage persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtOVOPersistence.Focus();
                        return false;
                    }
                    //txtOVOParam1
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverVoltage/Occurence/Param[@key=""6""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtOVOParam1.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Over voltage Vx > , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtOVOParam1.Focus();
                        return false;
                    }
                    //txtOVRPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverVoltage/Restoration/Param[@key=""7""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtOVRPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Over voltage persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtOVRPersistence.Focus();
                        return false;
                    }
                    //txtOVRParam1
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverVoltage/Restoration/Param[@key=""8""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtOVRParam1.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Over voltage Vx < , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtOVRParam1.Focus();
                        return false;
                    }


                    //txtLVOPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/LowVoltage/Occurence/Param[@key=""9""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtLVOPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Low voltage persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtLVOPersistence.Focus();
                        return false;
                    }
                    //txtLVOParam1
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/LowVoltage/Occurence/Param[@key=""10""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtLVOParam1.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Low voltage Vx < , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtLVOParam1.Focus();
                        return false;
                    }
                    //txtLVRPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/LowVoltage/Restoration/Param[@key=""11""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtLVRPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Low voltage persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtLVRPersistence.Focus();
                        return false;
                    }
                    //txtLVRParam1
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/LowVoltage/Restoration/Param[@key=""12""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtLVRParam1.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Low voltage Vx > , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtLVRParam1.Focus();
                        return false;
                    }


                    //txtVUOPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VoltageUnbalance/Occurence/Param[@key=""13""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtVUOPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Voltage unbalance persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtVUOPersistence.Focus();
                        return false;
                    }
                    //txtVUOParam1
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VoltageUnbalance/Occurence/Param[@key=""14""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtVUOParam1.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Voltage unbalance Vmax - Vmin > , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtVUOParam1.Focus();
                        return false;
                    }
                    //txtVUOParam2
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VoltageUnbalance/Occurence/Param[@key=""15""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtVUOParam2.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Voltage unbalance All Voltages > has , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtVUOParam2.Focus();
                        return false;
                    }
                    //txtVURPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VoltageUnbalance/Restoration/Param[@key=""16""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtVURPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Voltage unbalance persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtVURPersistence.Focus();
                        return false;
                    }
                    //txtVURParam1
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VoltageUnbalance/Restoration/Param[@key=""17""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtVURParam1.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Voltage unbalance Vmax - Vmin , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtVURParam1.Focus();
                        return false;
                    }
                    //txtVURParam2
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VoltageUnbalance/Restoration/Param[@key=""18""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtVURParam2.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Voltage unbalance All Voltages , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtVURParam2.Focus();
                        return false;
                    }


                    //txtCTROPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTReverse/Occurence/Param[@key=""19""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCTROPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid CT reverse persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCTROPersistence.Focus();
                        return false;
                    }
                    //txtCTROParam1
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTReverse/Occurence/Param[@key=""20""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCTROParam1.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid CT reverse Ix , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCTROParam1.Focus();
                        return false;
                    }
                    //txtCTROParam2
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTReverse/Occurence/Param[@key=""21""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCTROParam2.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid CT reverse PFx , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCTROParam2.Focus();
                        return false;
                    }
                    //txtCTRRPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTReverse/Restoration/Param[@key=""22""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCTRRPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("CT reverse persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCTRRPersistence.Focus();
                        return false;
                    }
                    //txtCTRRParam1
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTReverse/Restoration/Param[@key=""23""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCTRRParam1.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("CT reverse Ix > has , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCTRRParam1.Focus();
                        return false;
                    }
                    //txtCTRRParam2
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTReverse/Restoration/Param[@key=""24""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCTRRParam2.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("CT reverse PFx > has , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCTRRParam2.Focus();
                        return false;
                    }


                    //txtCTOOPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTOpen/Occurence/Param[@key=""25""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCTOOPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("CT open persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCTOOPersistence.Focus();
                        return false;
                    }
                    //txtCTOOParam1
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTOpen/Occurence/Param[@key=""27""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCTOOParam1.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("CT open Ibypass > has value , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCTOOParam1.Focus();
                        return false;
                    }
                    //txtCTOOParam2
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTOpen/Occurence/Param[@key=""26""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCTOOParam2.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("CT open Ix < has , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCTOOParam2.Focus();
                        return false;
                    }


                    //txtCTORPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTOpen/Restoration/Param[@key=""28""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCTORPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("CT open persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCTORPersistence.Focus();
                        return false;
                    }
                    //txtCTORParam2

                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTOpen/Restoration/Param[@key=""29""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCTORParam2.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("CT open Ix > has , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCTORParam2.Focus();
                        return false;
                    }
                    //txtCTORParam1
                    // 
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTOpen/Restoration/Param[@key=""30""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCTORParam1.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("CT open Ibypass < has , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCTORParam1.Focus();
                        return false;
                    }


                    //txtCUOPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CurrentUnbalance/Occurence/Param[@key=""31""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCUOPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Current unbalance persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCUOPersistence.Focus();
                        return false;
                    }
                    //txtCUOParam1
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CurrentUnbalance/Occurence/Param[@key=""32""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCUOParam1.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Current unbalance , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCUOParam1.Focus();
                        return false;
                    }
                    //txtCUOParam2
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CurrentUnbalance/Occurence/Param[@key=""33""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCUOParam2.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Current unbalance Ix > has , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCUOParam2.Focus();
                        return false;
                    }
                    //txtCUOParam2NueCurrent
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CurrentunbalancetamperNeutralCurrent/Occurence/Param[@key=""71""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCUOParam2NueCurrent.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Current unbalance In < has , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCUOParam2NueCurrent.Focus();
                        return false;
                    }
                    //txtCURPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CurrentUnbalance/Restoration/Param[@key=""34""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCURPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Current unbalance persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCURPersistence.Focus();
                        return false;
                    }
                    //txtCURParam1
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CurrentUnbalance/Restoration/Param[@key=""35""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCURParam1.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Current unbalance , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCURParam1.Focus();
                        return false;
                    }
                    //txtCURParam2
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CurrentUnbalance/Restoration/Param[@key=""36""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCURParam2.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Current unbalance , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCURParam2.Focus();
                        return false;
                    }


                    //txtCTBOPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTBypass/Occurence/Param[@key=""37""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCTBOPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("CT bypass persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCTBOPersistence.Focus();
                        return false;
                    }
                    //txtCTBOParam1
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTBypass/Occurence/Param[@key=""38""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCTBOParam1.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("CT bypass Ibypass > has value , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCTBOParam1.Focus();
                        return false;
                    }
                    //txtCTBOParam2
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTBypass/Occurence/Param[@key=""39""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCTBOParam2.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("CT bypass Imin > has value , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCTBOParam2.Focus();
                        return false;
                    }
                    //txtCTBRPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTBypass/Restoration/Param[@key=""40""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCTBRPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("CT bypass persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCTBRPersistence.Focus();
                        return false;
                    }
                    //txtCTBRParam1
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTBypass/Restoration/Param[@key=""41""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCTBRParam1.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("CT bypass Ibypass , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCTBRParam1.Focus();
                        return false;
                    }
                    //txtCTBRParam2
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/CTBypass/Restoration/Param[@key=""42""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtCTBRParam2.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("CT bypass Imin > has , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCTBRParam2.Focus();
                        return false;
                    }

                    ///changed by Gopal for Over Current
                    //txtOCOPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverCurrent/Occurence/Param[@key=""54""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtOCOPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Over Current persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtOCOPersistence.Focus();
                        return false;
                    }
                    //txtOCOParam1
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverCurrent/Occurence/Param[@key=""55""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtOCOParam1.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Over Current Ix > has , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtOCOParam1.Focus();
                        return false;
                    }
                    //txtOCRPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverCurrent/Restoration/Param[@key=""56""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtOCRPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Over Current persistence time has , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtOCRPersistence.Focus();
                        return false;
                    }
                    //txtOCRParam1
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverCurrent/Restoration/Param[@key=""57""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtOCRParam1.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Over Current Ix < has value , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtOCRParam1.Focus();
                        return false;
                    }

                    if (Convert.ToByte(txtOCOParam1.Text) < Convert.ToByte(txtOCRParam1.Text))
                    {
                        MessageBox.Show("Over Current Occurence threshold , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtOCOParam1.Focus();
                        return false;
                    }

                    
                    //txtPFOPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/PowerFailure/Occurence/Param[@key=""43""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtPFOPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Power failure persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtPFOPersistence.Focus();
                        return false;
                    }



                    //txtMIOPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/MagneticInfluence/Occurence/Param[@key=""45""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtMIOPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Magnetic influence persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtMIOPersistence.Focus();
                        return false;
                    }
                    //txtMIRPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/MagneticInfluence/Restoration/Param[@key=""46""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtMIRPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Magnetic influence persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtMIRPersistence.Focus();
                        return false;
                    }


                    //txtNDOPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/NeutralDisturbance/Occurence/Param[@key=""47""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtNDOPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Neutral disturbance persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtNDOPersistence.Focus();
                        return false;
                    }
                    //txtNDRPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/NeutralDisturbance/Restoration/Param[@key=""48""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtNDRPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Neutral disturbance persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtNDRPersistence.Focus();
                        return false;
                    }


                    //txtVLPFOPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VeryLowPF/Occurence/Param[@key=""49""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtVLPFOPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Very low PF persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtVLPFOPersistence.Focus();
                        return false;
                    }
                    //txtVLPFOParam1
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VeryLowPF/Occurence/Param[@key=""50""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtVLPFOParam1.Text, minValue, maxValue/10) == false)
                    {
                        MessageBox.Show("Very low PF : , It Should Be  >= " + minValue.ToString() + " & <= " + (maxValue/10).ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtVLPFOParam1.Focus();
                        return false;
                    }
                    //txtVLPFRPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VeryLowPF/Restoration/Param[@key=""51""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtVLPFRPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Very low PF persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtVLPFRPersistence.Focus();
                        return false;
                    }
                    //txtVLPFRParam1
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/VeryLowPF/Restoration/Param[@key=""52""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtVLPFRParam1.Text, minValue, maxValue / 10) == false)
                    {
                        MessageBox.Show("Very low PF , It Should Be  >= " + minValue.ToString() + " & <= " + (maxValue/10).ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtVLPFRParam1.Focus();
                        return false;
                    }

                    //txtMCOOPersistence
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/MeterCoverOpening/Occurence/Param[@key=""53""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtMCOOPersistence.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Meter cover opening persistence time , It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtMCOOPersistence.Focus();
                        return false;
                    }

                    //---------------------------------------------Over load-----------------------------------------------------------------
                    //// Overload Occ and restoration
                    //txtoloccsl
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverLoad/Occurence/Param[@key=""59""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtoloccsl.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Sanction load has invalid value, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtoloccsl.Focus();
                        return false;
                    }
                    //txtoloccptime
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverLoad/Occurence/Param[@key=""58""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtoloccptime.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Overload occurrence persistence time has invalid value, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtoloccptime.Focus();
                        return false;
                    }



                    //txtolocct
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverLoad/Occurence/Param[@key=""60""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtolocct.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Overload occurrence threshold has invalid value, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtolocct.Focus();
                        return false;
                    }


                    //txtolresptime 
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverLoad/Restoration/Param[@key=""61""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtolresptime.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Overload restoration time has invalid value, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtolresptime.Focus();
                        return false;
                    }


                    //txtolressl
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/OverLoad/Restoration/Param[@key=""63""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtolrest.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Overload restoration threshold has invalid value, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtolrest.Focus();
                        return false;
                    }


                    double olocct = double.Parse(txtolocct.Text);
                    double olrest = double.Parse(txtolrest.Text);

                    if (olocct <= olrest)
                    {
                        MessageBox.Show("Over Load Restoration Threshold should be less than Over Load Occurence Threshold !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        txtolocct.Focus();
                        return false;
                    }
                    //---------------------------2NP ----------------------------------------------------------
                    //txtoloccsl
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/PNTamper/Occurence/Param[@key=""64""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txt2PNPersistanceOCC.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("2PN Tamper occurrence persistence time has invalid value, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txt2PNPersistanceOCC.Focus();
                        return false;
                    }
                    //txtoloccptime
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/PNTamper/Restoration/Param[@key=""65""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txt2PNPersistanceRES.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("2PN Tamper Restoration persistence time has invalid value, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txt2PNPersistanceRES.Focus();
                        return false;
                    }
                    //---------------------------Invalid Phase Association ----------------------------------------------------------
                    //txtoloccsl
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/InvalidPhaseAssociation/Occurence/Param[@key=""66""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtInvalidPhaseAssPersistanceOCC.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Phase Association occurrence persistence time has invalid value, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtInvalidPhaseAssPersistanceOCC.Focus();
                        return false;
                    }
                    //txtoloccptime
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/InvalidPhaseAssociation/Restoration/Param[@key=""67""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtInvalidPhaseAssPersistanceRES.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Phase Association Restoration persistence time has invalid value, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtInvalidPhaseAssPersistanceRES.Focus();
                        return false;
                    }
                    //---------------------------Invalid Voltage ----------------------------------------------------------
                    //txtoloccsl
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/InvalidVoltage/Occurence/Param[@key=""68""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtInvalidVoltagePersistanceOCC.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Voltage occurrence persistence time has invalid value, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtInvalidVoltagePersistanceOCC.Focus();
                        return false;
                    }
                    //txtoloccptime
                    ServiceClass.ServiceInstance.GetTamperThresholdMinMaxParameters(@"TamperThreshold/InvalidVoltage/Restoration/Param[@key=""69""]", out minValue, out maxValue, filePath);
                    if (ValueInBetween(txtInvalidVoltagePersistanceRES.Text, minValue, maxValue) == false)
                    {
                        MessageBox.Show("Invalid Voltage Restoration persistence time has invalid value, It Should Be  >= " + minValue.ToString() + " & <= " + maxValue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtInvalidVoltagePersistanceRES.Focus();
                        return false;
                    }
               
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

        #endregion

        #region  RS485DeviceAddress

        private bool WriteRS485DeviceAddress()
        {
            try
            {
                if (chkmetertpeRS485.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.MeterTypeDataStructure.MeterTypeValueAttribute, DLMSDataStracture.MeterTypeDataStructure.MeterTypeOBIS, DLMSDataStracture.MeterTypeDataStructure.MeterTypeClassID, DLMSDataStracture.MeterTypeDataStructure.MeterTypeDataType, DLMSDataStracture.MeterTypeDataStructure.MeterTypeDataLength, GetMeterTypeByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                }

                if (chkrs485address.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressValueAttribute, DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressOBIS, DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressClassID, DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressDataType, DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressDataLength, GetRS485DeviceAddressByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                }
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private bool ReadRS485DeviceAddress()
        {
            try
            {
                TextBox[] texboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressClassID, DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressValueAttribute)) return false;
                DisplayRS485DeviceAddress(GlobalObjects.objSerialComm.ReceiveBuffer);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


        }

        private void DisplayRS485DeviceAddress(byte[] receivedData)
        {
            try
            {
                int compValue = 0;
                compValue = (compValue | (int)receivedData[19]) << 8;
                compValue = (compValue | (int)receivedData[20]);
                txtRS485DeviceAddress.Text = Convert.ToString(compValue);
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }

        }

        private bool IsValidRS485DeviceAddress()
        {
            
            if (chkmetertpeRS485.Checked)
            {
                if (cmbmetertypeRS485.SelectedIndex < 0) 
                {
                    objLI.DisplayStatusMsg("Please Select Valid RS-485/ RS-232 Meter Type !", true);
                    MessageBox.Show("Please Select Valid RS-485/ RS-232 Meter Type !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    this.tabConfigurations.SelectedTab = tabPageRS485;
                    cmbmetertypeRS485.Focus();
                    return false;
                }
                
            }
            if (chkrs485address.Checked)
            {
                if (!ValueInBetween(txtRS485DeviceAddress.Text.Trim(), StaticConstantsCommon.RS485DeviceAddressMin, StaticConstantsCommon.RS485DeviceAddressMax))
                {
                    objLI.DisplayStatusMsg("Please Enter Valid RS485 Device Address !", true);
                    MessageBox.Show("Please Enter Valid RS485 Device Address !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    this.tabConfigurations.SelectedTab = tabPageRS485;
                    txtRS485DeviceAddress.Focus();
                    return false;
                }
            }
            return true;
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
            int RS485DeviceAddress = 0;
            RS485DeviceAddress = cmbmetertypeRS485.SelectedIndex;
            List<byte> RS485DeviceAddressbyte = new List<byte>();
            RS485DeviceAddressbyte.Add((byte)RS485DeviceAddress);
            return RS485DeviceAddressbyte;

        }

        private bool ReadRS485Detail()
        {
            try
            {
                TextBox[] texboxobject = new TextBox[] { };
                if (chkmetertpeRS485.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.MeterTypeDataStructure.MeterTypeOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.MeterTypeDataStructure.MeterTypeClassID, DLMSDataStracture.MeterTypeDataStructure.MeterTypeValueAttribute)) return false;
                    DisplayMeterTypeDetail(GlobalObjects.objSerialComm.ReceiveBuffer);
                }
                if (chkrs485address.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressClassID, DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressValueAttribute)) return false;
                    DisplayRS485DeviceAddress(GlobalObjects.objSerialComm.ReceiveBuffer);
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


        }

        private void DisplayMeterTypeDetail(byte[] receivedData)
        {
            try
            {
                int compValue = 0;
                compValue = (int)receivedData[19];
                if (compValue < 0 || compValue > 1)
                {
                    objLI.DisplayStatusMsg("Invalid Meter Type !", true);
                    MessageBox.Show("Invalid Meter Type, It must be either RS232 or RS485 !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                cmbmetertypeRS485.SelectedIndex = compValue;
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }

        }



        private bool IsValidatedRS485()
        {

            if (!chkmetertpeRS485.Checked && !chkrs485address.Checked)
            {
                this.tabConfigurations.SelectedTab = tabPageRS485;
                MessageBox.Show("Please Select any one option from RS-485 configuration !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                return false;

            }

            return true;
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
                txtFCSRevisionNo.Text = objfc.FCSRevisionNumber.ToString();
                if (objstrctfFacong.g_iFactoryConfigurabilityError != "" || (objfc.FCSRevisionNumber > 0 && objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2))
                {
                    objLI.DisplayStatusMsg("Invalid Factory Configurability File Selected !" , true);
                    MessageBox.Show("Factory Configurability File Error/ Invalid File Selected !" + "\n" + "Please Select a valid FCS, Compatible to selected meter Variants." +   "\n\n" + objstrctfFacong.g_iFactoryConfigurabilityError, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtFactoryConfigPath.Text = "";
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
                string filePath = AppDomain.CurrentDomain.BaseDirectory + @"\Configuration\" + StaticConstants_3Phase.File_Factory_Configurable_MMP_Sheet_Sample_E250;
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2) filePath = AppDomain.CurrentDomain.BaseDirectory + @"\Configuration\" + StaticConstants_3Phase.File_Factory_Configurable_MMP_Sheet_Sample_E250_S2;
                SaveFileDialog saveFile = new SaveFileDialog();

                saveFile.DefaultExt = ".xlsx"; // Default file extension
                saveFile.FileName = "Factory_Configurable_MMP_Sheet_E250_Sample.xlsx";
                //saveFile.FileName.re
                saveFile.Filter = "Excel documents (.xlsx)|*.xlsx|Excel 2003 documents (.xls)|*.xls"; // Filter files by       extension            
                this.Cursor = Cursors.WaitCursor;
                DialogResult result = saveFile.ShowDialog();
                if (result == DialogResult.Cancel) return;

                File.Copy(filePath, saveFile.FileName);
                this.Cursor = Cursors.Default;
                MessageBox.Show("Factory Configurability Sample File Generated !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                objLI.DisplayStatusMsg("Factory Configurability Sample File Generated !", false);
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("Unable To Generate Factory Configurability Sample File !", true);
                MessageBox.Show("Unable To Generate Factory Configurability Sample File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }


        #endregion
 
        #region ResetsScreen

        private void ResetMagnetThreshould()
        {

               txtVUOPersistence.Text = "300";

                txtVURPersistence.Text = "300";

                txtVUOParam1.Text = "20";

                cmbVUOParam3.SelectedIndex = 0x01;

                txtVUOParam2.Text = "60";

                txtVURParam1.Text = "20";

                cmbVURParam3.SelectedIndex = 0x01;

                txtVURParam2.Text = "60";
            
                txtPFOPersistence.Text = "5";
            
                txtOVOPersistence.Text = "300";

                txtOVRPersistence.Text = "300";

                txtOVOParam1.Text = "101";

                txtOVRParam1.Text = "101";
            
                txtLVOPersistence.Text = "300";

                txtLVRPersistence.Text = "300";

                txtLVOParam1.Text = "50";

                txtLVRParam1.Text = "50";

                txtCTBOPersistence.Text = "300";

                txtCTBRPersistence.Text = "300";

                txtCTBOParam1.Text = "20";

                txtCTBOParam2.Text = "20";

                txtCTBRParam1.Text = "20";

                txtCTBRParam2.Text = "20";

                txtCTOOPersistence.Text = "300";

                txtCTORPersistence.Text = "300";

                txtCTOOParam1.Text = "20";

                txtCTORParam1.Text = "20";

                //txtCTOOParam2.Text = "1";
                //txtCTORParam2.Text = "1";

                txtVLPFOPersistence.Text = "300";

                txtVLPFRPersistence.Text = "300";

                txtVLPFOParam1.Text = "0";

                txtVLPFRParam1.Text = "0";


                txtCUOPersistence.Text = "300";

                txtCURPersistence.Text = "300";

                txtCUOParam1.Text = "20";

                cmbCUOParam3.SelectedIndex = 0x01;

                txtCURParam1.Text = "20";

                cmbCURParam3.SelectedIndex = 0x01;


                txtOCOPersistence.Text = "300";

                txtOCRPersistence.Text = "300";

                txtOCOParam1.Text = "120";

                txtOCRParam1.Text = "108";



                txtCTROPersistence.Text = "300";

                txtCTRRPersistence.Text = "300";

                txtCTROParam1.Text = "20";

                txtCTRRParam1.Text = "20";

                txtMIOPersistence.Text = "300";

                txtMIRPersistence.Text = "300";

                txtNDOPersistence.Text = "300";

                txtNDRPersistence.Text = "300";


                txtMPOPersistence.Text = "300";

                txtMPRPersistence.Text = "300";

                txtMPOParam1.Text = "40";
                txtMPOParam1Current.Text = "0";


                txtMPRParam1.Text = "40";



                txt2PNPersistanceOCC.Text = "300";
                txt2PNPersistanceRES.Text = "300";
                txtInvalidPhaseAssPersistanceOCC.Text = "300";
                txtInvalidPhaseAssPersistanceRES.Text = "300";
                txtInvalidVoltagePersistanceOCC.Text = "300";
                txtInvalidVoltagePersistanceRES.Text = "300";

                txtoloccptime.Text = "300";
                txtoloccsl.Text = "43.20";
                txtolocct.Text = "101";
                txtolresptime.Text = "300";
                txtolrest.Text = "100";
                
        }

        private void ClearMagnetThreshould()
        {

            txtVUOPersistence.Text = "";

            txtVURPersistence.Text = "";

            txtVUOParam1.Text = "";

            cmbVUOParam3.SelectedIndex = 0x01;

            txtVUOParam2.Text = "";

            txtVURParam1.Text = "";

            cmbVURParam3.SelectedIndex = 0x01;

            txtVURParam2.Text = "";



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
            txtCTBOParam1.Text = "";

            txtCTBOParam2.Text = "";

            txtCTBRParam1.Text = "";

            txtCTBRParam2.Text = "";



            txtCTOOPersistence.Text = "";

            txtCTORPersistence.Text = "";

            txtCTOOParam1.Text = "";

            txtCTORParam1.Text = "";

            //txtCTOOParam2.Text = "1";
            //txtCTORParam2.Text = "1";

            txtVLPFOPersistence.Text = "";

            txtVLPFRPersistence.Text = "";

            txtVLPFOParam1.Text = "";

            txtVLPFRParam1.Text = "";


            txtCUOPersistence.Text = "";

            txtCURPersistence.Text = "";

            txtCUOParam1.Text = "";

            cmbCUOParam3.SelectedIndex = 0x01;

            txtCURParam1.Text = "";

            cmbCURParam3.SelectedIndex = 0x01;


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
            txtMPOParam1Current.Text = "";


            txtMPRParam1.Text = "";

            txt2PNPersistanceOCC.Text = "";
            txt2PNPersistanceRES.Text = "";
            txtInvalidPhaseAssPersistanceOCC.Text = "";
            txtInvalidPhaseAssPersistanceRES.Text = "";
            txtInvalidVoltagePersistanceOCC.Text = "";
            txtInvalidVoltagePersistanceRES.Text = "";

            txtoloccptime.Text = "";
            txtoloccsl.Text = "";
            txtolocct.Text = "";
            txtolresptime.Text = "";
            txtolrest.Text = "";

        }

        private void ResetTamperThreshold_TPDDL()
        {
            txtOverLoadThresholdValueOP.Text = "300";
            txtOverLoadThresholdValueOV.Text = "40";
            txtOverLoadThresholdValueRP.Text = "300";
            txtOverLoadThresholdValueRV.Text = "40";
            txtOverVoltageThresholdValueOP.Text = "300";
            txtOverVoltageThresholdValueOV.Text = "102";
            txtOverVoltageThresholdValueRP.Text = "300";
            txtOverVoltageThresholdValueRV.Text = "102";
            txtLowVoltageThresholdValueOP.Text = "300";
            txtLowVoltageThresholdValueOV.Text = "70";
            txtLowVoltageThresholdValueRP.Text = "300";
            txtLowVoltageThresholdValueRV.Text = "70";
            txtVeryLowPFThresholdValueOP.Text = "300";
            txtVeryLowPFThresholdValueOV.Text = "0.5";
            txtVeryLowPFThresholdValueRP.Text = "300";
            txtVeryLowPFThresholdValueRV.Text = "0.5";
            
        }

        private void ClearTamperThreshold_TPDDL()
        {
            txtOverLoadThresholdValueOP.Text = "";
            txtOverLoadThresholdValueOV.Text = "";
            txtOverLoadThresholdValueRP.Text = "";
            txtOverLoadThresholdValueRV.Text = "";
            txtOverVoltageThresholdValueOP.Text = "";
            txtOverVoltageThresholdValueOV.Text = "";
            txtOverVoltageThresholdValueRP.Text = "";
            txtOverVoltageThresholdValueRV.Text = "";
            txtLowVoltageThresholdValueOP.Text = "";
            txtLowVoltageThresholdValueOV.Text = "";
            txtLowVoltageThresholdValueRP.Text = "";
            txtLowVoltageThresholdValueRV.Text = "";
            txtVeryLowPFThresholdValueOP.Text = "";
            txtVeryLowPFThresholdValueOV.Text = "";
            txtVeryLowPFThresholdValueRP.Text = "";
            txtVeryLowPFThresholdValueRV.Text = "";

        }

        #endregion    
         
        #region SaveConfigurationFile

        private string GetConfigurationCommandValue(bool isAutoSaved)
        {
            string CmdInterFrameTimeout = "", CmdInActivityTimeoutt = "", CmdkVAhSelection = "", CmdResolutionData = "", CmdBillingDateTimeData = "", CmdMDResetLockoutTime = "", CmdLSCapturePeriod = "", CmdLSCaptureobject = "", CmdIntegrationPeriod = "", CmdIntegrationPeriodSliding = "", CmdDispPushButton = "", CmdDispAutoScroll = "", CmdDispHR = "", CmdDispTimeout = "", CmdLCDBacklight = "", CmdTamperComp = "", CmdTamperThreshold = "", CmdBillingonLCD = "", CmdMfgYear = "", cmdlcdBacklight = "", cmdCTRatio = "", cmdPTRatio = "", cmdEventLog = "", CmdAutoBilling = "", cmdRS232LockUnlock = "", cmdTPDDLThreshold_OverLoad = "", cmdTPDDLThreshold_OverVoltage = "", cmdTPDDLThreshold_LowVoltage = "", cmdTPDDLThreshold_VerylowPF = "", cmdFactoryConfigurabelity = "", cmdRS485meterType = "", cmdRS485DeviceAddress = ""; ;

            if (isAutoSaved || chkHDLCTimeout.Checked)
            {
               
                CmdInterFrameTimeout = "\n" + "<InterFrameTimeout>," + GetInterFrameTimeoutCommandValue() + ",</InterFrameTimeout>";
                CmdInActivityTimeoutt = "\n" + "<InActivityTimeout>," + GetInActivityTimeoutCommandValue() + ",</InActivityTimeout>";
            }
            if (isAutoSaved || chkKVAhSelection.Checked) CmdkVAhSelection = "\n" + "<kVAhSelection>," + GetkVAhSelectionCommandValue() + ",</kVAhSelection>";
            if (isAutoSaved || chkResolutionSelection.Checked) CmdResolutionData = "\n" + "<Resolution>," + GetResolutionDataCommandValue() + ",</Resolution>";
            if (isAutoSaved || ChkBillingDateTimeCycleSelection.Checked) CmdBillingDateTimeData = "\n" + "<BillingDateTime>," + GetBillingDateTimeCommandValue() + ",</BillingDateTime>";  
            if (isAutoSaved || chkMDRestLockOutSelection.Checked) CmdMDResetLockoutTime = "\n" + "<MDResetLockoutTime>," + GetMDResetLockoutTimeCommandValue() + ",</MDResetLockoutTime>";
            if (isAutoSaved || chkLSCapturePeriodSelection.Checked) CmdLSCapturePeriod = "\n" + "<SurveyIP>," + GetLSCapturePerioCommandValue() + ",</SurveyIP>";
            if (isAutoSaved || chkLSCaptureobjectSelection.Checked) CmdLSCaptureobject = "\n" + "<LSCaptureobject>," + GetLSCaptureobjectCommandValue() + ",</LSCaptureobject>";
            if (isAutoSaved || chkIPSelection.Checked)
            {
                string tempCmdblockdemand = "\n" + "<DemandIP>," + GetIntegrationPeriodCommandValue() + ",</DemandIP>";
                
                 
                string tempcmdSlidingdemand = "\n" + "<DemandIPSliding>," + GetIntegrationPeriodSlidingCommandValue() + ",</DemandIPSliding>";
                //--------------------If Sliding Demand Checked the Send Block Demand 1st Then Sliding Demand--------------------------
                if (chkSlidingDemand.Checked) CmdIntegrationPeriod = tempCmdblockdemand + tempcmdSlidingdemand;
                //--------------------If Block Demand Checked the Send Sliding Demand 1st Then Block Demand--------------------------
                else CmdIntegrationPeriod = tempcmdSlidingdemand +  tempCmdblockdemand;
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2) CmdIntegrationPeriod = tempCmdblockdemand; //Only Block demand supported
            }
            if (isAutoSaved || chkDispPushButton.Checked) CmdDispPushButton = "\n" + "<DispPushButton>," + GetDispPushButtonCommandValue() + ",</DispPushButton>";
            if (isAutoSaved || chkDispAutoScroll.Checked) CmdDispAutoScroll = "\n" + "<DispAutoScroll>," + GetDispAutoScrollCommandValue() + ",</DispAutoScroll>";
            if (isAutoSaved || chkdispHR.Checked) CmdDispHR = "\n" + "<DispHR>," + GetDispHRCommandValue() + ",</DispHR>";
            if (isAutoSaved || chkDisplayTimeoutSelection.Checked) { CmdDispTimeout = "\n" + "<DispTimeout>,"  + GetDispTimeoutCommandValue() + ",</DispTimeout>"; }
            if (isAutoSaved || chkTampercompartmentSelection.Checked) CmdTamperComp = "\n" + "<TamperComp>," + GetTamperCompCommandValue() + ",</TamperComp>";
            if (isAutoSaved || chkTamperThresholdSelection.Checked) CmdTamperThreshold = "\n" + "<TamperThreshold>," + GetTamperThresholdCommandValueGeneric() + ",</TamperThreshold>";
            if (isAutoSaved || chkNoofBillingOnLCDSelection.Checked) CmdBillingonLCD = "\n" + "<BillingonLCD>," + GetBillingonLCDCommandValue() + ",</BillingonLCD>";
            if (isAutoSaved || chkManufactureYearSelection.Checked) CmdMfgYear = "\n" + "<MfgYear>," + GetMfgYearCommandValue() + ",</MfgYear>";
            if (isAutoSaved || chkNoofBillingOnLCDSelection.Checked) cmdlcdBacklight = "\n" + "<LCDBacklight>," + GetLCDBacklightCommandValue() + ",</LCDBacklight>";
            if (isAutoSaved || chkCTPTSelection.Checked)
            {
                if (chkCTRation.Checked) cmdCTRatio = "\n" + "<CTRatio>," + GetCTRationCommandValue() + ",</CTRatio>";
                if (chkPTRatio.Checked) cmdPTRatio = "\n" + "<PTRatio>," + GetPTRatioCommandValue() + ",</PTRatio>";
            }
            if (isAutoSaved || chkEventLogSelection.Checked) cmdEventLog = "\n" + "<EventLog>," + GetEventLogCommandValue() + ",</EventLog>";
            if (isAutoSaved || chkRS485Selection.Checked)
            {
                if (isAutoSaved || chkmetertpeRS485.Checked)
                    cmdRS485meterType = "\n" + "<MeterType>," + GetMeterTypeCommandValue() + ",</MeterType>";
                if (isAutoSaved || chkrs485address.Checked)
                    cmdRS485DeviceAddress = "\n" + "<RS485DeviceAddress>," + GetRS485CommandValue() + ",</RS485DeviceAddress>";

            }
            if (chkAutoBillingSelection.Checked) CmdAutoBilling = "\n" + "<AutoBilling>," + GetAutoBillingCommandValue() + ",</AutoBilling>";
            if (chkRS232LockUnlockSelection.Checked) cmdRS232LockUnlock = "\n" + "<RS232>," + GetRS232CommandValue() + ",</RS232>";
            if (chkTamperThresholdTPDDLSelection.Checked)
            {
                if (chkoverload.Checked) cmdTPDDLThreshold_OverLoad = "\n" + "<OverLoad>," + GetTamperThreshold_OverLoad_CommandValue() + ",</OverLoad>";
                if (chkovervoltage.Checked) cmdTPDDLThreshold_OverVoltage = "\n" + "<OverVoltage>," + GetTamperThreshold_OverVoltage_CommandValue() + ",</OverVoltage>";
                if (chklowvoltage.Checked) cmdTPDDLThreshold_LowVoltage = "\n" + "<LowVoltage>," + GetTamperThreshold_LowVoltage_CommandValue() + ",</LowVoltage>";
                if (chkverylowpf.Checked) cmdTPDDLThreshold_VerylowPF = "\n" + "<VeryLowPF>," + GetTamperThreshold_VeryLowPF_CommandValue() + ",</VeryLowPF>";
            }
            if (chkFactoryConfigSelection.Checked)
            {
               if(File.Exists(txtFactoryConfigPath.Text.Trim())) cmdFactoryConfigurabelity = "\n" + "<FactoryConfigurabelity>," + GetFactoryConfigurabelityCommandValue() + ",</FactoryConfigurabelity>";
            }
            string CommandValue = CmdInterFrameTimeout + CmdInActivityTimeoutt + CmdkVAhSelection + CmdResolutionData + CmdBillingDateTimeData + CmdMDResetLockoutTime + CmdLSCapturePeriod + CmdLSCaptureobject + CmdIntegrationPeriod + CmdIntegrationPeriodSliding + CmdDispPushButton + CmdDispAutoScroll + CmdDispHR + CmdDispTimeout + CmdLCDBacklight + CmdTamperComp + CmdTamperThreshold + CmdBillingonLCD + CmdMfgYear + cmdlcdBacklight + cmdCTRatio + cmdPTRatio + cmdEventLog + cmdRS485meterType + cmdRS485DeviceAddress + CmdAutoBilling + cmdRS232LockUnlock + cmdTPDDLThreshold_OverLoad + cmdTPDDLThreshold_OverVoltage + cmdTPDDLThreshold_LowVoltage + cmdTPDDLThreshold_VerylowPF + cmdFactoryConfigurabelity + "\n" + "</END>";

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
                /*+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.KVAHSelectionDataStracture.KVAHSelectionDataLength)*/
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
            byte commandDataType = 0x00;
            List<byte> LSCaptureobjectList = GetLSCaptureobjectBytes();
            int byteCnt = 0;
            while (byteCnt < LSCaptureobjectList.Count)
            {
                CmdLSCaptureobjectData += LSCaptureobjectList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            if (chkNetMetering.Checked) commandDataType = DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectDataType_NetMetering;
            else commandDataType = DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectDataType;
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(commandDataType)
                //+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LSCaptureobjectDataStracture.LSCaptureobjectDataLength)//As Long unsigned No Len Required
                + CmdLSCaptureobjectData);
        }

        private string GetIntegrationPeriodCommandValue()
        {
            string CmdIPData = string.Empty;
            List<byte> IPList = GetIPBytes();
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

        private string GetIntegrationPeriodSlidingCommandValue()
        {
            string CmdIPData = string.Empty;
            List<byte> IPList = GetIPSlidingBytes();
            
            int byteCnt = 0;
            while (byteCnt < IPList.Count)
            {
                CmdIPData += IPList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPSlidingDataStracture.DemandIPSlidingDataType)
                //+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DemandIPDataStracture.DemandIPDataLength)// Length Not Required as numeric data type
                + CmdIPData);
        }    

        private string GetDispPushButtonCommandValue()
        {
            string CmdPushButtonDisplay = string.Empty;
            tabControlDisplayParams.SelectedIndex = 0;
            //List<byte> PushButtonDisplay = GetDisplayParametersByte();
            List<byte> PushButtonDisplay = new List<byte>();
            if (displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.OneByte)
            {
                PushButtonDisplay = GetDisplayParametersByte();
            }
            else if (displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.TwoByte)
            {
                PushButtonDisplay = GetDisplayParametersTwoByteVariant();
            }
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
                + DLMSDataStracture.GetHexStringPatternByte((byte)PushButtonDisplay.Count)
                + CmdPushButtonDisplay;
        }

        private string GetDispAutoScrollCommandValue()
        {
            string CmdAutoScrollDisplay = string.Empty;
            tabControlDisplayParams.SelectedIndex = 1;
            //List<byte> DispAutoScrollList = GetDisplayParametersByte();
            List<byte> DispAutoScrollList = new List<byte>();
            if (displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.OneByte)
            {
                DispAutoScrollList = GetDisplayParametersByte();
            }
            else if (displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.TwoByte)
            {
                DispAutoScrollList = GetDisplayParametersTwoByteVariant();
            }
            int byteCnt = 0;
            while (byteCnt < DispAutoScrollList.Count)
            {
                CmdAutoScrollDisplay += DispAutoScrollList[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }

            return DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayOBIS)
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
            //List<byte> DispHRList = GetDisplayParametersByte();
            List<byte> DispHRList = new List<byte>(); ;
            if (displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.OneByte)
            {
                DispHRList = GetDisplayParametersByte();
            }
            else if (displayProgrammingVariant == (int)ApplicationInterface.LayerInterface.DisplayProgrammingTypes.TwoByte)
            {
                DispHRList = GetDisplayParametersTwoByteVariant();
            }
            int byteCnt = 0;
            while (byteCnt < DispHRList.Count)
            {
                CmdHRDisplay += DispHRList[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }

            return DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayHRDataStracture.DisplayHRClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayHRDataStracture.DisplayHROBIS)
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
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayTimeoutDataStracture.DisplayTimeoutDataLength_3PhaseNonSmart)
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
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperCompartmentDataStracture.TamperCompartmentDataLength_3PhaseDLMS)
                + CmdTamperCompartmentData);
        }

      
        private string GetTamperThresholdCommandValueGeneric()
        {
            string CmdTamperThresholData = string.Empty;
            List<byte> TamperThresholList = GetTamperThresholdBytes();
            byte dataLen = (byte)TamperThresholList.Count;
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
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdDataType_3PNONDLMS)
                + DLMSDataStracture.GetHexStringPatternByte(dataLen)/*DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdDataLength)*/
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

        private string GetLCDBacklightCommandValue()
        {
            string CmdLcdBacklightData = string.Empty;
            List<byte> LCDBacklightList = GetLCDBacklightBytes();
            int byteCnt = 0;
            while (byteCnt < LCDBacklightList.Count)
            {
                CmdLcdBacklightData += LCDBacklightList[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LCDBacklightDataStracture.LCDBacklightClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LCDBacklightDataStracture.LCDBacklightOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LCDBacklightDataStracture.LCDBacklightValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LCDBacklightDataStracture.LCDBacklightDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.LCDBacklightDataStracture.LCDBacklightDataLength)
                + CmdLcdBacklightData);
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
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationOBIS_Event)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationDataLength_NONAMI)
                + CmdEventLogData);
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

        private string GetMeterTypeCommandValue()
        {
            string Cmdrs485Data = string.Empty;
            List<byte> RS485List = GetMeterTypeByte();
            int byteCnt = 0;
            while (byteCnt < RS485List.Count)
            {
                Cmdrs485Data += RS485List[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MeterTypeDataStructure.MeterTypeClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MeterTypeDataStructure.MeterTypeOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MeterTypeDataStructure.MeterTypeValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MeterTypeDataStructure.MeterTypeDataType)
                /*+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.RS485DeviceAddressDataStracture.RS485DeviceaddressDataLength)*/
                + Cmdrs485Data);
        }

        private string GetAutoBillingCommandValue()
        {
            string CmdAutoBillingData = string.Empty;
            List<byte> AutobillingList = GetAutoBillingBytes();
            int byteCnt = 0;
            while (byteCnt < AutobillingList.Count)
            {
                CmdAutoBillingData += AutobillingList[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.AutoBillingEnableDisableDataStracture.AutoBillingEnableDisableClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.AutoBillingEnableDisableDataStracture.AutoBillingEnableDisableOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.AutoBillingEnableDisableDataStracture.AutoBillingEnableDisableValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.AutoBillingEnableDisableDataStracture.AutoBillingEnableDisableDataType)
                //+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.AutoBillingEnableDisableDataStracture.AutoBillingEnableDisableDataLength)//As Long unsigned No Len Required
                + CmdAutoBillingData);
        }

        private string GetRS232CommandValue()
        {
            string Cmdrs232Data = string.Empty;
            List<byte> RS232List = GetRS232LockUnlockBytes();
            int byteCnt = 0;
            while (byteCnt < RS232List.Count)
            {
                Cmdrs232Data += RS232List[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.RS232LockUnlockDataStracture.RS232LockUnlockClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.RS232LockUnlockDataStracture.RS232LockUnlockOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.RS232LockUnlockDataStracture.RS232LockUnlockValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.RS232LockUnlockDataStracture.RS232LockUnlockDataType)
               // + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.RS232LockUnlockDataStracture.RS232LockUnlockDataLength)//As Long unsigned No Len Required
                + Cmdrs232Data);
        }

        private string GetTamperThreshold_OverLoad_CommandValue()
        {
            string CmdTamperThresholData_overload = string.Empty;
            List<byte> TamperThresholList_overload = GetTamperThresholdBytes_TPDDL_OverLoad();
            int byteCnt = 0;
            while (byteCnt < TamperThresholList_overload.Count)
            {
                CmdTamperThresholData_overload += TamperThresholList_overload[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverLoadDataStracture.TamperThresholdOverLoadDataType)
                + DLMSDataStracture.GetHexStringPatternByte((byte)TamperThresholList_overload.Count)
                + CmdTamperThresholData_overload);
        }

        private string GetTamperThreshold_OverVoltage_CommandValue()
        {
            string CmdTamperThresholData_overvoltage = string.Empty;
            List<byte> TamperThresholList_overvoltage = GetTamperThresholdBytes_TPDDL_OverVoltage();
            int byteCnt = 0;
            while (byteCnt < TamperThresholList_overvoltage.Count)
            {
                CmdTamperThresholData_overvoltage += TamperThresholList_overvoltage[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdOverVoltageDataStracture.TamperThresholdOverVoltageDataType)
                + DLMSDataStracture.GetHexStringPatternByte((byte)TamperThresholList_overvoltage.Count)
                + CmdTamperThresholData_overvoltage);
        }

        private string GetTamperThreshold_LowVoltage_CommandValue()
        {
            string CmdTamperThresholData_lowvoltage = string.Empty;
            List<byte> TamperThresholList_lowVoltage= GetTamperThresholdBytes_TPDDL_LowVoltage();
            int byteCnt = 0;
            while (byteCnt < TamperThresholList_lowVoltage.Count)
            {
                CmdTamperThresholData_lowvoltage += TamperThresholList_lowVoltage[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdLowVoltageDataStracture.TamperThresholdLowVoltageDataType)
                + DLMSDataStracture.GetHexStringPatternByte((byte)TamperThresholList_lowVoltage.Count)
                + CmdTamperThresholData_lowvoltage);
        }

        private string GetTamperThreshold_VeryLowPF_CommandValue()
        {
            string CmdTamperThresholData_verylowPF = string.Empty;
            List<byte> TamperThresholList_veryLowPF = GetTamperThresholdBytes_TPDDL_VeryLowPF();
            int byteCnt = 0;
            while (byteCnt < TamperThresholList_veryLowPF.Count)
            {
                CmdTamperThresholData_verylowPF += TamperThresholList_veryLowPF[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdVeryLowPFDataStracture.TamperThresholdVeryLowPFClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdVeryLowPFDataStracture.TamperThresholdVeryLowPFOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdVeryLowPFDataStracture.TamperThresholdVeryLowPFValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdVeryLowPFDataStracture.TamperThresholdVeryLowPFDataType)
                + DLMSDataStracture.GetHexStringPatternByte((byte)TamperThresholList_veryLowPF.Count)
                + CmdTamperThresholData_verylowPF);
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
               
        #region TabSelectionONoptionChecks

        private void chkHDLCTimeout_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHDLCTimeout.Checked) this.tabConfigurations.SelectedTab = tabHDLCTimeout;
        }

        private void chkKVAhSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkKVAhSelection.Checked) this.tabConfigurations.SelectedTab = tabKvah;
        }

        private void chkResolutionSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkResolutionSelection.Checked) this.tabConfigurations.SelectedTab = tabResolution;
        }

        private void chkMDRestLockOutSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMDRestLockOutSelection.Checked) this.tabConfigurations.SelectedTab = tabMDResetLockOutTime;
        }

        private void chkLSCapturePeriodSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkLSCapturePeriodSelection.Checked) this.tabConfigurations.SelectedTab = tabLSCapturePeriod;
        }

        private void chkLSCaptureobjectSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkLSCaptureobjectSelection.Checked) this.tabConfigurations.SelectedTab = tabLSCalptureObject;
        }

        private void chkDispPushButton_CheckedChanged(object sender, EventArgs e)
        {

            if (chkDispPushButton.Checked)
            {
                this.tabConfigurations.SelectedTab = tabDisplayParams;
                this.tabControlDisplayParams.SelectedTab = tabPagePushButton;
            }
        }

        private void chkDispAutoScroll_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDispAutoScroll.Checked)
            {
                this.tabConfigurations.SelectedTab = tabDisplayParams;
                this.tabControlDisplayParams.SelectedTab = tabPageScrollButton;
            }
        }

        private void chkdispHR_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdispHR.Checked)
            {
                this.tabConfigurations.SelectedTab = tabDisplayParams;
                this.tabControlDisplayParams.SelectedTab = tabPageHighResolution;
            }
        }

        private void chkDisplayTimeoutSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDisplayTimeoutSelection.Checked) this.tabConfigurations.SelectedTab = tabDispTimeout;
        }

        private void chkTampercompartmentSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTampercompartmentSelection.Checked) this.tabConfigurations.SelectedTab = tabTamperCompartment;
        }

        private void chkTamperThresholdSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTamperThresholdSelection.Checked)
            {
                this.tabConfigurations.SelectedTab = tabTamperThreshold;
                tabControlThreshold.SelectedTab = tabPageComp1;
            }


        }

        private void chkNoofBillingOnLCDSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkNoofBillingOnLCDSelection.Checked) this.tabConfigurations.SelectedTab = tabnoofBillingonLCD;
        }

        private void chkManufactureYearSelection_CheckedChanged(object sender, EventArgs e)
        {
            chkManufactureYearSelection.Checked = false;
            if (chkManufactureYearSelection.Checked) this.tabConfigurations.SelectedTab = tabMfgYear;
        }

        private void CHKlcdBacklightSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKlcdBacklightSelection.Checked) this.tabConfigurations.SelectedTab = tabLCDBacklight;
        }

        private void chkCTPTSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCTPTSelection.Checked) { this.tabConfigurations.SelectedTab = tabPageCTPT; chkCTRation.Checked = true; }
            else chkCTRation.Checked = false; 
        }

        private void chkAutoBillingSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAutoBillingSelection.Checked) this.tabConfigurations.SelectedTab = tbAutoBilling;
        }

        private void chkRS232LockUnlockSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkRS232LockUnlockSelection.Checked) this.tabConfigurations.SelectedTab = tabRS232LockUnlock;
        }

        private void chkFactoryConfigSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkFactoryConfigSelection.Checked) this.tabConfigurations.SelectedTab = tabPageFactoryConfigurability;
        }

        private void chkTamperThresholdTPDDL_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTamperThresholdTPDDLSelection.Checked)
            {
                this.tabConfigurations.SelectedTab = tabTamperThreshold;
                tabControlThreshold.SelectedTab = tabTamperThresholdTPDDL;
                chkselectallTPDDL.Checked = true;
            }
            else chkselectallTPDDL.Checked = false;
        }

        private void chkselectall_CheckedChanged(object sender, EventArgs e)
        {
            Control.ControlCollection objselectedOption = this.tlpTPDDLTamperThreshold.Controls;
            foreach (Control C in objselectedOption)
            {
                try
                {
                    ((CheckBox)C).Checked = chkselectallTPDDL.Checked;
                }
                catch (Exception)
                {
                }
            }
        }

        #endregion

        private void cmbVUOParam3_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbVURParam3.SelectedIndex = cmbVUOParam3.SelectedIndex;
        }

        private void cmbCUOParam3_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbCURParam3.SelectedIndex = cmbCUOParam3.SelectedIndex;
            cmbCUOParam3IN.SelectedIndex = cmbCUOParam3.SelectedIndex;
        }

        private void chkEventLogSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkEventLogSelection.Checked) { this.tabConfigurations.SelectedTab = tabEventlog; }
             
        }

        private void cmbIntegrationPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetSlidingIP();
        }

        private void chkRS485Selection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkRS485Selection.Checked) { this.tabConfigurations.SelectedTab = tabPageRS485; }
        }

        private void chkNetMetering_CheckedChanged(object sender, EventArgs e)
        {
            if (chkNetMetering.Checked) grpNetMetering.Enabled = true;
            else
            {

                Control.ControlCollection objNetselectedOption = this.grpNetMetering.Controls;
                foreach (Control C in objNetselectedOption)
                {
                    try
                    {
                        ((CheckBox)C).Checked = chkNetMetering.Checked;
                    }
                    catch (Exception)
                    {
                    }
                }
                 
                grpNetMetering.Enabled = false;
            }
        }

        private void cmbmetertypeRS485_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbmetertypeRS485.SelectedIndex == 1){ chkrs485address.Checked = true; grpRS485.Enabled = true;}
            else { chkrs485address.Checked = false; grpRS485.Enabled = false; txtRS485DeviceAddress.Text = ""; }
        }

      
         
    }
}

