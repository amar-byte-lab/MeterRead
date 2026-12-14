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
namespace App_1Phase.FormsInitialisation
{

    public partial class frmConfiguration : Form
    {
       
        TextBox[] texobjLoadControl;
        Control[] mycontrol;
        
        public enum LSOBJECTBIT
        {
            Date_Time = 0,
            Average_Voltage = 1,
            Block_KWh_import_forwarded = 2,
            Block_KVAh_import_forwarded = 3,
            Block_KWh_export = 4,
            Block_KVAh_export = 5,
            Average_Current = 6,
            Average_PH_Current = 7,
            Average_Neu_Current = 8,
            Average_Temperature = 9,
            
        }
        public enum ERRORNUMBERCONFIGURATIONS
        {
            Error1 = 15,
            Error2 = 14,
            Error3 = 13,
            Error4 = 12,
            Error5 = 11,
            Error6 = 10,
            Error7 = 9,
            Error8 = 8,
            Error9 = 7,
            Error10 = 6,
            Error11 = 5,
            Error12 = 4,
            Error13 = 3,
            Error14 = 2,
            Error15 = 1,
            Error16 = 0,

        }
        public enum LOADCONTROLBIT
        {
            // BIT 7: Over Current BIT 12: Low PF     BIT 13: OverLoad
            Over_Current = 2,
            OverLoad = 3,
        }

        public enum EVENTLOGBIT
        {
            Earth = 0,
            Reverse = 1,
            Over_Current = 2,
            Over_Load = 3,
            ND = 4,
            Low_Voltage = 5,
            Over_Voltage = 6,
            Single_Wire = 7,
            Magnet = 8,
            ESD = 9,
            Temperature = 10,
            Current_Mismatch = 11,
            Power_transition = 12,
            Comms_Removal = 13,
            Case_Open = 14,
            Magnetron = 30, // add on 17-6-19
            Relay_Operation = 31,
            
        }
        
        public enum ESWFBIT
        {
            R_Phase_Voltage_missing_Occurrence_Restoration = 0,
            Y_Phase_Voltage_missing_Occurrence_Restoration = 1,
            B_Phase_Voltage_missing_Occurrence_Restoration = 2,
            Over_Voltage_Occurrence_Restoration = 3,
            Low_Voltage_Occurrence_Restoration = 4,
            Voltage_unbalance_Occurrence_Restoration = 5,
            Current_Reverse_Occurrence_Restoration_and_R_Phase_Current_reverse_Occurrence_Restoration = 6,
            Y_Phase_Current_reverse_Occurrence_Restoration = 7,
            B_Phase_Current_reverse_Occurrence_Restoration = 8,
            Current_unbalance_Occurrence_Restoration = 9,
            Current_bypass_Occurrence_Restoration = 10,
            Over_Current_Occurrence_Restoration = 11,
            Very_Low_PF_Occurrence_Restoration = 12,
            //Reserved_for_future_use = 13_50,
            Earth_Loading_Occurrence_Restoration = 51,
            //Reserved_for_future_use = 52-80,
            Magnet_Tamper_Occurrence_Restoration = 81,
            Neutral_Disturbance_Occurrence_Restoration = 82,
            Meter_Cover_Open = 83,
            Relay_Disconnected_Relay_Connected = 84,
            Last_Gasp_Occurance = 85,
            First_Breath_Restoration = 86,
            Increment_in_billing_Counter_Manual_MRI_reset = 87,
            //Reserved_for_future_use  = 88-111,
            Current_Mis_match_Occurrence_Restoration = 112,
            High_Neutral_current_Occurrence_Restoration = 113,
            Digital_Output_Operation = 114,
            Digital_Input_1_Set_Reset = 115,
            Digital_Input_2_Set_Reset = 116,
            Digital_Input_3_Set_Reset = 117,
            Digital_Input_4_Set_Reset = 118,
            Digital_Input_5_Set_Reset = 119,
            Temperature_Rise_Occurrence_Restoration = 120,
            Over_Load_Occurrence_Restoration = 121,
            Abnormal_frequency_Tamper_Occurance_Restoration = 122,
            Single_Wire_Occurrence_Restoration = 123,
            Plug_in_Communication_module_removal_Occurrence_Restoration = 124,
            R_Phase_Current_Open_Occurrence_Restoration = 125,
            Y_Phase_Current_Open_Occurrence_Restoration = 126,
            B_Phase_Current_Open_Occurrence_Restoration = 127,
        }

        private string[] strtamperdetails = new string[] { "Earth Tamper", "Reverse Tamper", "Magnet Tamper", "Single wire Tamper", "Neutral Disturb Tamper", "Over Voltage", "Low Voltage", "Over Current", "Power fail Log", "Over Load", "Cover Open Log", "Coms Card Removal", "Relay Connect-Disconnect Log", "Relay Malfunction", "ESD Event" };

        #region Constant Variables

        public static int DefaultTamperPersistanceTime = 60;
        public static decimal DefaultTOUPriceSlab = 10.50M;

        #endregion

        
        TextBox[] texobjTampPersist;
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

        public frmConfiguration(string openFilePath)
        {
            InitializeComponent();
            int paraCnt = 0;
            opencfgFilePath = openFilePath;
        }            

        private void frmConfiguration_Load(object sender, EventArgs e)
        {
            try
            {
                chkSelectALLConfigOption.Checked = false;
                mycontrol = new Control[] { cmboverload, cmbovercurrent, txttimeintervalbwRetry, txtMaxRetryinaCycle, txtthresoldRetryForNextConnect, txtmaxRetryCycleCount, txtRelayReconnectiontime };
                texobjLoadControl = new TextBox[] { txttimeintervalbwRetry, txtmaxRetryCycleCount, txtthresoldRetryForNextConnect, txtMaxRetryinaCycle };
                ResetsConfigurations(false);
                //LoadDisplayParameters();
                texobjTampPersist = new TextBox[] { txtEOCC, txtEarthRestoration, txtRevOCC, txtReverseRestoration, txtPFailOCC, txtPFailRestoration, txtMagnetOCC, txtMagnetRestoration, txtSWTOCC, txtSWTRestoration, txtNDOCC, txtNDRestoration, txtCaseOpenOCC, txtCaseOpenRes };
                if (opencfgFilePath == "") opencfgFilePath = Application.StartupPath + @"\E350.cfg";
                if (opencfgFilePath == "NEW") ResetsConfigurations(false);
                else if (!DisplayFillConfigData(opencfgFilePath)) return;
            }
            catch (Exception)
            {
            }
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

        private void DisplayFSModeLocking(byte[] receivedData)
        {
            string[] configByte = new string[2];
            configByte[0] = receivedData[19].ToString("X");
             string Byte0 = Convert.ToString(Convert.ToInt32(configByte[0], 16), 2);
            Byte0=Byte0.PadLeft(8,'0');
            if (Byte0.Substring(7, 1) == "1") ChkFSMode.Checked = true;
            else ChkFSMode.Checked = false;
            if (Byte0.Substring(6, 1) == "1") ChkRTCLock.Checked = true;
            else ChkRTCLock.Checked = false;
            //if (configByte[0] == "0") cmbFSModeLocking.SelectedIndex = 0;
            //if (configByte[0] == "1") cmbFSModeLocking.SelectedIndex = 1;
            //if (configByte[0] == "2") cmbFSModeLocking.SelectedIndex = 2;
            //if (configByte[0] == "3") cmbFSModeLocking.SelectedIndex = 3;
          
        }


        private void lblRead_Click(object sender, EventArgs e)
        {
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            objLI.DisplayStatusMsg("", false);
            IsAbort = false;
            if (!IsValidExecutionSelection()) return;
            ResetStatusScreen();
            ControlsStatus(false);
            Application.DoEvents();

            try
            {
                
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                ResetDisplayConfiguration();
                for (int nodeCount = 0; nodeCount < TVEConfigurations.Nodes.Count; nodeCount++)
                {
                    if (TVEConfigurations.Nodes[nodeCount].Checked)
                    {
                        string nodeDescription = TVEConfigurations.Nodes[nodeCount].Name;
                        switch (nodeDescription)
                        {
                            case "NodeDemandIP":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Demand IP...", false);
                                Application.DoEvents();
                                if (ReadIntegrationPeriod())PBDIP.Image = App_1Phase.Properties.Resources.Tick_View;
                                else { PBDIP.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeSurveyIP":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Survey IP...", false);
                                Application.DoEvents();
                                if (ReadSurveyIntegrationPeriod()) PBSIP.Image = App_1Phase.Properties.Resources.Tick_View;
                                else { PBSIP.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeBillingSchedule":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Billing schedule ...", false);
                                Application.DoEvents();
                                if (ReadBillingDatetimeandCycle()) { PBBillingDateTime.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBBillingDateTime.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeAutoScroll":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading AutoScroll Display Parameters...", false);
                                Application.DoEvents();
                                if (ReadAutoScrollDisplayParameters()) { PBDISPAUTOSCROLL.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBDISPAUTOSCROLL.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodePushButton":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Push Button Display Parameters...", false);
                                Application.DoEvents();
                                if (ReadPushButtonDisplayParameters()) { PBDISPPUSH.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBDISPPUSH.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeHRMode":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading HR Mode Display Parameters...", false);
                                Application.DoEvents();
                                if (ReadDisplayHR()) { PBDISPHR.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBDISPHR.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeDispConfig":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Display Configuration...", false);
                                Application.DoEvents();
                                if (ReadDisplayConfig()) { PBDISPCONFIG.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBDISPCONFIG.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeLoadProfileCObject":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading LS Capture Object Parameters...", false);
                                Application.DoEvents();
                                if (ReadLSCaptureobject()) { PBLSOBJECT.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBLSOBJECT.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeEventLog":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Event Log Configuration ...", false);
                                Application.DoEvents();
                                if (ReadEventEnableDisable()) { PBEVENTLOG.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBEVENTLOG.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeTamperThreshold":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Tamper Threshold ...", false);
                                Application.DoEvents();
                                if (ReadIndividualTamperThreshold()) { PBTAMPERTHRESHOLD.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBTAMPERTHRESHOLD.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeTamperConfig":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Tamper Configuration...", false);
                                Application.DoEvents();
                                if (ReadTamperConfig()) { PBTAMPERCONFIG.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBTAMPERCONFIG.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeTampPersist":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Tamper Persistence Configuration...", false);
                                Application.DoEvents();
                                if (ReadTampPersistenceConfig()) { PBTAMPERPERSISTENCE.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBTAMPERPERSISTENCE.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeESWF":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading ESWF Configuration ...", false);
                                Application.DoEvents();
                                if (ReadESWFConfiguration()) { PBESWF.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBESWF.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeLoadControl":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Load Control...", false);
                                Application.DoEvents();
                                if (ReadLoadControl()) { PBLOADCONTROL.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBLOADCONTROL.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeLoadLimit":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Resolution Configuration...", false);
                                Application.DoEvents();
                                if (ReadLoadLimitConfiguration()) { PBLOADLIMIT.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBLOADLIMIT.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodePaymentMode":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading MD Reset Lockout time ...", false);
                                Application.DoEvents();
                                if (ReadPaymentMode()) { PBPAYMENTMODE.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBPAYMENTMODE.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeMeteringMode":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Billing Date and Time ...", false);
                                Application.DoEvents();
                                if (ReadMeteringModeConfiguration()) { PBMETERINGMODE.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBMETERINGMODE.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodePortConfigurations":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading Port Configuration...", false);
                                Application.DoEvents();
                                if (ReadPortConfiguration())PBPORTCONFIG.Image = App_1Phase.Properties.Resources.Tick_View;
                                else PBPORTCONFIG.Image = App_1Phase.Properties.Resources.Cancel_View;
                                break;
                            case "NodeARM":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading ARM Button Status...", false);
                                Application.DoEvents();
                                if (ReadARM()) { PBARM.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBARM.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeFSLock":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Reading FS Mode Locking ...", false);
                                Application.DoEvents();
                                if (ReadFSLockUnlock()) { PBFSLOCK.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBFSLOCK.Image = App_1Phase.Properties.Resources.Cancel_View; }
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
            //chkDisconMagnet.Checked = false;
            //chkDisconCoverOpen.Checked = false;
            IsAbort = false;
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            objLI.DisplayStatusMsg("", false);
            if (!IsValidExecutionSelection()) return;
            ResetStatusScreen();
            if (!IsValidConfigurations()) return;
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
                            case "NodeDemandIP":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting Demand IP...", false);
                                Application.DoEvents();
                                if (WriteIntegrationPeriod()) PBDIP.Image = App_1Phase.Properties.Resources.Tick_View;
                                else { PBDIP.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeSurveyIP":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting Survey IP...", false);
                                Application.DoEvents();
                                if (WriteSurveyPeriod())PBSIP.Image = App_1Phase.Properties.Resources.Tick_View;
                                else { PBSIP.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeBillingSchedule":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing Billing Date & Time...", false);
                                Application.DoEvents();
                                if (WriteBillingDatetime()) { PBBillingDateTime.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBBillingDateTime.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeAutoScroll":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting AutoScroll Display Parameters...", false);
                                Application.DoEvents();
                                if (WriteAutoScrollDisplayParameters()) { PBDISPAUTOSCROLL.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBDISPAUTOSCROLL.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodePushButton":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting Push Button Display Parameters...", false);
                                Application.DoEvents();
                                if (WritePushButtonDisplayParameters()) { PBDISPPUSH.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBDISPPUSH.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeHRMode":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing HR Mode Display Parameters...", false);
                                Application.DoEvents();
                                if (WriteHRDisplayParameters()) { PBDISPHR.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBDISPHR.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeDispConfig":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting Display Configuration...", false);
                                Application.DoEvents();
                                if (WriteDisplayConfig()) { PBDISPCONFIG.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBDISPCONFIG.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeLoadProfileCObject":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing Load Profile capture object Parameters...", false);
                                Application.DoEvents();
                                if (WriteLSCaptureobject()) { PBLSOBJECT.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBLSOBJECT.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeEventLog":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting Event Log Configuration...", false);
                                Application.DoEvents();
                                if (WriteEventEnableDisableLog()) { PBEVENTLOG.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBEVENTLOG.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeTamperThreshold":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing Tamper Threshold...", false);
                                Application.DoEvents();
                                if (WriteIndividualTamperThreshold()) { PBTAMPERTHRESHOLD.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBTAMPERTHRESHOLD.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeTamperConfig":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting Tamper Configuration Status...", false);
                                Application.DoEvents();
                                if (WriteTamperConfig()) { PBTAMPERCONFIG.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBTAMPERCONFIG.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeTampPersist":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting Tamper Persistence Configuration...", false);
                                Application.DoEvents();
                                if (WriteTampPersistenceConfig()) { PBTAMPERPERSISTENCE.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBTAMPERPERSISTENCE.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeESWF":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing ESWF Configuration...", false);
                                Application.DoEvents();
                                if (WriteESWFConfiguration()) { PBESWF.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBESWF.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeLoadControl":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting Load Control Configuration...", false);
                                Application.DoEvents();
                                if (WriteLoadControl()) { PBLOADCONTROL.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBLOADCONTROL.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeLoadLimit":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing Load Limit...", false);
                                Application.DoEvents();
                                if (WriteLoadLimitConfiguration()) { PBLOADLIMIT.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBLOADLIMIT.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodePaymentMode":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing Payment Mode...", false);
                                Application.DoEvents();
                                if (WritePaymentMode()) { PBPAYMENTMODE.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBPAYMENTMODE.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeMeteringMode":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing Metering Mode...", false);
                                Application.DoEvents();
                                if (WriteMeteringModeConfiguration()) { PBMETERINGMODE.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBMETERINGMODE.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodePortConfigurations":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writing Port Configuration Configuration...", false);
                                Application.DoEvents();
                                if (WritePortConfiguration()) { PBPORTCONFIG.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBPORTCONFIG.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeARM":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting ARM Button Status...", false);
                                Application.DoEvents();
                                if (WriteARM()) { PBARM.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBARM.Image = App_1Phase.Properties.Resources.Cancel_View; }
                                break;
                            case "NodeFSLock":
                                if (IsAbort) { objLI.DisplayStatusMsg("Execution Aborted !", true); return; }
                                objLI.DisplayStatusMsg("Writting FS Mode Locking...", false);
                                Application.DoEvents();
                                if (WriteFSModeLock()) { PBFSLOCK.Image = App_1Phase.Properties.Resources.Tick_View; }
                                else { PBFSLOCK.Image = App_1Phase.Properties.Resources.Cancel_View; }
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
            chkSelectALLConfigOption.Checked = false;
            ResetsConfigurations(true);
            string path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ObjectFile_DefaultConfig;
            if (!DisplayFillConfigData(path)) return;
            objLI.DisplayStatusMsg("Configuration Reset Successfully !", false);
        }

        private void lblNew_Click(object sender, EventArgs e)
        {
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            chkSelectALLConfigOption.Checked = false;
          //  ResetsConfigurations(false);
            objLI.DisplayStatusMsg("Configuration Refresh Successfully !", false);
           
        }

        private void lblSave_Click(object sender, EventArgs e)
        {
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                String strFileName;
                SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
                SaveFileDialog1.Filter = "CFG Files (*.cfg)|*.cfg|All Files (*.*)|*.*";
                SaveFileDialog1.FileName = "SM110_" + System.DateTime.Now.ToString("ddMMHHmmss");
                if (!IsValidConfigurations()) return;
                DialogResult result = SaveFileDialog1.ShowDialog();
                if (result != DialogResult.OK) return;
                strFileName = SaveFileDialog1.FileName;
                FileStream file1 = new FileStream(strFileName, FileMode.Create);
                StreamWriter wr1 = new StreamWriter(file1);
              
                string GetCommandValue = GetConfigurationCommandValue(false);
                string[] getTotalCommand = GetCommandValue.Split('\n');
                string dataValue = "<Info>," + "NV Map Code = E350-" + (getTotalCommand.Length).ToString("00") + ",</Info>";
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
                ResetsConfigurations(true);
                string strFileData = DLMSDataStracture.ReadUserFileData(srcFileName);
                string[] dataPacket = strFileData.Split(',');
                if(dataPacket.Length <= 1) 
                {
                    MessageBox.Show("Invalid/ Blank File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }                
                if (dataPacket[1].IndexOf("E350") < 0)
                {
                    MessageBox.Show("Invalid File Selected !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                int paraCount = 2;
               // ResetsConfigurations(false);
                while (paraCount < dataPacket.Length-1)                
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
                if (inpPra.IndexOf("<DemandIP>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.DemandIP;
                else if (inpPra.IndexOf("<SurveyIP>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.SURVEYIP;
                else if (inpPra.IndexOf("<BillingDateTime>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.BillingDateTime;
                else if (inpPra.IndexOf("<AutoScroll>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.AutoScroll;
                else if (inpPra.IndexOf("<PushButton>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.PushButton;
                else if (inpPra.IndexOf("<DispHR>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.DispHR;
                else if (inpPra.IndexOf("<DisplayConfig>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.DisplayConfig;
                else if (inpPra.IndexOf("<LSCaptureobject>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.LSCaptureobject;
                else if (inpPra.IndexOf("<EventLog>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.EventLog;
                else if (inpPra.IndexOf("<NodeOverVoltagePersistence>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.THROverVoltagePersistence;
                else if (inpPra.IndexOf("<NodeOverVoltageThreshold>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.THROverVoltageThreshold;
                else if (inpPra.IndexOf("<NodeLowVoltagePersistence>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.THRLowVoltagePersistence;
                else if (inpPra.IndexOf("<NodeLowVoltageThreshold>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.THRLowVoltageThreshold;
                else if (inpPra.IndexOf("<NodeOverLoad>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.THROverLoadPersistence;
                else if (inpPra.IndexOf("<NodeOverCurrentPersistence>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.THROverCurrentPersistence;
                else if (inpPra.IndexOf("<NodeOverCurrentThreshold>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.THROverCurrentThreshold;
                else if (inpPra.IndexOf("<NodeTemperatureRisePersistence>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.THRTemperatureRisePersistence;
                else if (inpPra.IndexOf("<NodeTemperatureRiseThreshold>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.THRTemperatureRiseThreshold;
                else if (inpPra.IndexOf("<NodeCurrentReversalPersistence>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.THRCurrentReversalPersistence;
                else if (inpPra.IndexOf("<NodeCurrentReversalThreshold>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.THRCurrentReversalThreshold;
                else if (inpPra.IndexOf("<TamperConfig>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.TamperConfig;
                else if (inpPra.IndexOf("<TamperPersistance>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.TamperPersistance;
                else if (inpPra.IndexOf("<ESWFConfig>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.ESWFConfig;
                else if (inpPra.IndexOf("<LoadControl>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.LoadControl;
                else if (inpPra.IndexOf("<LoadLimitValuekW>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.LoadLimitValuekW;
                else if (inpPra.IndexOf("<PaymentMode>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.PaymentMode;
                else if (inpPra.IndexOf("<MeteringMode>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.MeteringMode;
                else if (inpPra.IndexOf("<OpticalPort>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.OpticalPort;
                else if (inpPra.IndexOf("<RJPort>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.RJPort;
                else if (inpPra.IndexOf("<ARMBUTTON>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.ARMBUTTON;
                else if (inpPra.IndexOf("<FSModeLock>") >= 0) return (int)DLMSDataStracture.DisplayConfigStruct.FSModeLock;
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

        private bool ISListCheckBoxItemChecked(int itemIndex, CheckedListBox lstbox)
        {
            if (lstbox.GetItemCheckState(itemIndex) == CheckState.Checked) return true;
            else return false;
        }

        private void ResetStatusScreen()
        {
            PBDIP.Image = null;
            PBSIP.Image = null;
            PBBillingDateTime.Image = null;
            PBDISPAUTOSCROLL.Image = null;
            PBDISPPUSH.Image = null;
            PBDISPHR.Image = null;
            PBESWF.Image = null;
            PBDISPCONFIG.Image = null;
            PBLOADLIMIT.Image = null;
            PBMETERINGMODE.Image = null;
            PBPAYMENTMODE.Image = null;
            PBTAMPERPERSISTENCE.Image = null;
            PBEVENTLOG.Image = null;
            PBPORTCONFIG.Image = null;
            PBLSOBJECT.Image = null;
            PBLOADCONTROL.Image = null;
            PBARM.Image = null;
            PBTAMPERTHRESHOLD.Image = null;
            PBTAMPERCONFIG.Image = null;
            PBPCOticalPortLock.Image = null;
            PBPCRJPortLock.Image = null;
            PBFSLOCK.Image = null;
        }

        private bool IsValidExecutionSelection()
        {
            if (!IsAnyOptionSelected())
            {
                MessageBox.Show("Select Atleast One Option from Configuration options To Execute!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            if (TVEConfigurations.Nodes["NodeTamperThreshold"].Checked)
            {

                if (!IsAnyTamperThresholdOptionSelected())
                {
                    this.tabConfigurations.SelectedTab = tabTamperCofig;
                    MessageBox.Show("Select Atleast One Option from Tamper Threshold Configuration To Execute!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
            }
            if (TVEConfigurations.Nodes["NodePortConfigurations"].Checked)
            {
                if (!chkopticalPortConfig.Checked && !chkRJPortConfig.Checked)
                {
                    this.tabConfigurations.SelectedTab = tabPortConfiguration;
                    MessageBox.Show("Select Atleast One Option from Port Configuration To Execute!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
            }
            return true;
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
           
            for (int nodeCount = 0; nodeCount < TVEConfigurations.Nodes.Count; nodeCount++)
            {
                if (TVEConfigurations.Nodes[nodeCount].Checked) hasSelected = true;

            }
                  
            return hasSelected;
        }

        private bool IsAnyThresholdOptionSelected()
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
            //grpConfigOptions.Enabled = IsEnabled;
            //chkSelectALLConfigOption11.Enabled = IsEnabled;

        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void ResetsConfigurations(bool IsReset)
        {
            try
            {
                ResetStatusScreen();

               
                cmbBoxIntegrationPeriod.SelectedIndex = -1;
                cmbsip.SelectedIndex = -1;

                for (int i = 1; i <= 28; i++) cmbBoxBillingDate.Items.Add(i);
                for (int i = 0; i <= 23; i++) cmbBoxBillingHour.Items.Add(i);
                for (int i = 0; i <= 59; i++) cmbBoxBillingMinute.Items.Add(i);
                cmbBoxBillingDate.SelectedIndex = -1;
                cmbBoxBillingHour.SelectedIndex = -1;
                cmbBoxBillingMinute.SelectedIndex = -1;

                LoadDisplayParameters();

                ResetDisplayConfiguration();

                chkLSobjectAll.Checked = false;

                chkALLEventLog.Checked = false;

                ResetTamperThreshold();

                ResetTamperConfiguration();

                ResetTamperPersistence();

                chkESWFALL.Checked = false;

                ResetLoadControl();

                txtLoadLimitValue.Text = "";

                cmbPaymentMode.SelectedIndex = -1;

                cmbMeteringMode.SelectedIndex = -1;

                chkopticalPortConfig.Checked = false;
                cmbopticalPortConfig.SelectedIndex = -1;
                chkRJPortConfig.Checked = false;
                cmbRJPortConfig.SelectedIndex = -1;

                cmbARMButton.SelectedIndex = -1;
               // cmbFSModeLocking.SelectedIndex = -1;
               
             
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reseting Failed !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void frmConfiguration_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                string strFileName = AppDomain.CurrentDomain.BaseDirectory + "E350.cfg";
                FileStream file1 = new FileStream(strFileName, FileMode.Create);
                StreamWriter wr1 = new StreamWriter(file1);
                string GetCommandValue = GetConfigurationCommandValue(true);
                string[] getTotalCommand = GetCommandValue.Split('\n');
                string dataValue = "<Info>," + "NV Map Code = E350-" + (getTotalCommand.Length).ToString("00") + ",</Info>";
                wr1.Write(dataValue + GetCommandValue);
                wr1.Close();
                file1.Close();

            }
            catch (Exception)
            {

                //MessageBox.Show("Unable To Save Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkSelectALLConfigOption_CheckedChanged(object sender, EventArgs e)
        {
            foreach (TreeNode node in TVEConfigurations.Nodes)
            {
                node.Checked = chkSelectALLConfigOption.Checked;

            }
        }

        private void TVEConfigurations_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string selectedNodeName = TVEConfigurations.SelectedNode.Name;
            switch (selectedNodeName)
            {
                case "NodeDemandIP":
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabIP"];
                    break;
                case "NodeSurveyIP":
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabSurveysip"];
                    break;
                case "NodeBillingSchedule":
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabBillingDateTime"];
                    break;
                case "NodeLoadLimit":
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabLoadLimit"];
                    break;
                case "NodeMeteringMode":
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabMeteringMode"];
                    break;
                case "NodePaymentMode":
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabPaymentMode"];
                    break;
                case "NodeTamperThreshold":
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabTamperCofig"];
                    break;
                case "NodeAutoScroll":
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabDisParaAutoScroll"];
                    break;
                case "NodePushButton":
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabDisParaPushButton"];
                    break;
                case "NodeHRMode":
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabHRMode"];
                    break;
                case "NodeLoadProfileCObject":
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabLoadprofileCaptureObject"];
                    break;
                case "NodePortConfigurations":
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabPortConfiguration"];
                    break;
                case "NodeEventLog":
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabEventEnableDisable"];
                    break;
                case "NodeLoadControl":
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabLoadControl"];
                    break;
                case "NodeARM":
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabARM"];
                    break;
                case "NodeTamperConfig":
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabTamperConfig"];
                    break;
                case "NodeDispConfig":
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabdispConfig"];
                    break;
                case "NodeTampPersist":
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabTampPersist"];
                    break;
                case "NodeESWF":
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabEventStatusWordFilter"];
                    break;

                case "NodeFSLock":
                    this.tabConfigurations.SelectedTab = tabConfigurations.TabPages["tabFSLock"];
                    break;
            }
        }


        #region MeteringModeConfiguration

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

        #endregion

        #region LoadLimitConfiguration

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

        private List<byte> GetLoadLimitConfigurationByte()
        {

            decimal loadlimitkW = Convert.ToDecimal(txtLoadLimitValue.Text);
            long loadlimit = (long)(loadlimitkW);
            List<byte> LoadLimitValue = new List<byte>();
            LoadLimitValue.Add(Convert.ToByte((loadlimit & 0xFF000000) >> 24));
            LoadLimitValue.Add(Convert.ToByte((loadlimit & 0xFF0000) >> 16));
            LoadLimitValue.Add(Convert.ToByte((loadlimit & 0xFF00) >> 8));
            LoadLimitValue.Add(Convert.ToByte(loadlimit & 0x00FF));
            return LoadLimitValue;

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

        private void DisplayLoadLimitConfiguration(byte[] ReceiveBuffer)
        {
            long objlong;
            string[] datavalue = DLMSDataStracture.DLMSDataFormator(ReceiveBuffer, 18, true);
            if (datavalue.Length > 0)
            {
                if (long.TryParse(datavalue[0], out objlong)) { txtLoadLimitValue.Text = (Convert.ToInt64(datavalue[0])).ToString(); txtLoadLimitValue.BackColor = Color.White; }
                else { txtLoadLimitValue.Text = datavalue[0]; txtLoadLimitValue.BackColor = Color.Red; }

            }


        }

        #endregion

        #region DisplayParametersActions

        private bool ReadAutoScrollDisplayParameters()
        {            
            try
            { 
               lstDisplatAutoSelected.Items.Clear();
                tabConfigurations.Enabled = false;               
                TextBox[] lstboxobject = new TextBox[] { };
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> displayPara = objdispara.DisplayParameters_1PHFalcon2();
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayOBIS_Falcon2, lstboxobject, "0", 1M, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayClassID, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayValueAttribute, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) { return false; }
               // if (!objLI.ReadByteFromMeter(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayOBIS_Falcon2, lstboxobject, "0", 1M, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayClassID, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayValueAttribute)) { return false; }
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

        private bool ReadPushButtonDisplayParameters()
        {

            try
            {
                lstDisplayPushSelected.Items.Clear();           
                TextBox[] lstboxobject = new TextBox[] { };
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> displayPara = objdispara.DisplayParameters_1PHFalcon2();
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayOBIS_Falcon2 , lstboxobject, "0", 1M, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayClassID, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayValueAttribute, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) { return false; }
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

        private bool ReadDisplayHR()
        {
            try
            {
                lstDisplatHRSelected.Items.Clear();
                TextBox[] lstboxobject = new TextBox[] { };
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> displayPara = objdispara.HRDisplayParameters_1PHFalcon2();
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.DisplayHRDataStracture.DisplayHROBIS_Falcon2, lstboxobject, "0", 1M, DLMSDataStracture.DisplayHRDataStracture.DisplayHRClassID, DLMSDataStracture.DisplayHRDataStracture.DisplayHRValueAttribute)) { return false; }

                DisplayHRParameters(GlobalObjects.objSerialComm.ReceiveBuffer, lstDisplatHRSelected, displayPara);
                lblDisplayParaTotalSelected.Text = "Total Selected:" + "\n          " + lstDisplatHRSelected.Items.Count.ToString();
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
                List<byte> displayByutes = GetDisplayParaByte(lstDisplatAutoSelected);
                if (!objLI.WriteDataToMeter(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayValueAttribute, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayOBIS_Falcon2, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayClassID, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayDataType, DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayDataLength , displayByutes, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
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
                List<byte> displayByutes = GetDisplayParaByte(lstDisplayPushSelected);
                if (!objLI.WriteDataToMeter(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayValueAttribute, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayOBIS_Falcon2, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayClassID, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayDataType, DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayDataLength, displayByutes, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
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
                List<byte> displayBytes = GetHRDisplayParaByte(lstDisplatHRSelected);
                if (!objLI.WriteDataToMeter(DLMSDataStracture.DisplayHRDataStracture.DisplayHRValueAttribute, DLMSDataStracture.DisplayHRDataStracture.DisplayHROBIS_Falcon2, DLMSDataStracture.DisplayHRDataStracture.DisplayHRClassID, DLMSDataStracture.DisplayHRDataStracture.DisplayHRDataType, DLMSDataStracture.DisplayHRDataStracture.DisplayHRDataLength, displayBytes, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<byte> GetDisplayParaByte(ListBox lstSelectedParameters)
        {

            DisplayParameterList objdispara = new DisplayParameterList();
            Dictionary<string, int> displayPara = objdispara.DisplayParameters_1PHFalcon2();
            if (lstSelectedParameters.Name == "lstDisplatHRSelected") displayPara = objdispara.HRDisplayParameters_1PHFalcon2();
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
            while (Parabyte.Count < 120) Parabyte.Add(0x00);
            return Parabyte;
        }

        private List<byte> GetHRDisplayParaByte(ListBox lstSelectedParameters)
        {

            DisplayParameterList objdispara = new DisplayParameterList();
            Dictionary<string, int> displayPara = objdispara.HRDisplayParameters_1PHFalcon2();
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
            while (Parabyte.Count < 10) Parabyte.Add(0x00);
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
        
        private void DisplayHRParameters(byte[] receivedData, ListBox lstboxobject, Dictionary<string, int> displayPara)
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

        private void LoadDisplayParameters()
        {
            lstDisplayAutoAll.Items.Clear();
            lstDisplayPushAll.Items.Clear();
            lstDisplayHRAll.Items.Clear();
            lstDisplatAutoSelected.Items.Clear();
            lstDisplayPushSelected.Items.Clear();
            lstDisplatHRSelected.Items.Clear();
            DisplayParameterList objdispara = new DisplayParameterList();
            Dictionary<string, int> displayPara = objdispara.DisplayParameters_1PHFalcon2();
            Dictionary<string, int> HRdisplayPara = objdispara.HRDisplayParameters_1PHFalcon2();
            string[] ParameterValue = displayPara.Keys.ToArray();
            string[] HRParameterValue = HRdisplayPara.Keys.ToArray();
            int ItemIndex = 0;
            while (ItemIndex < ParameterValue.Length)
            {
                lstDisplayAutoAll.Items.Add(ParameterValue[ItemIndex]);
                lstDisplayPushAll.Items.Add(ParameterValue[ItemIndex++]);
            }
            ItemIndex = 0;
            while (ItemIndex < HRParameterValue.Length)
            {
                lstDisplayHRAll.Items.Add(HRParameterValue[ItemIndex++]);

            }
        }
       
        private void btnDispAutoMove_Click(object sender, EventArgs e)
        {
            //if (lstDisplatAutoSelected.Items.Count >= 64)
            //{
            //    if (MessageBox.Show("Maximum Selection Limit is Only 64 Parameter!!" + "\n" + "Your Current Selection is: " + lstDisplatAutoSelected.Items.Count.ToString() + " Parameters \n" + "Do You Want to Add Selected Items ?", "DLMS-PT", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return;
            //}
            MoveItem(lstDisplayAutoAll, lstDisplatAutoSelected);
            lblDisplayParaTotalSelected.Text = "Total Selected:" + "\n          " + lstDisplatAutoSelected.Items.Count.ToString();

        }

        private void btnDispAutoMoveAll_Click(object sender, EventArgs e)
        {
            MoveAll(lstDisplayAutoAll, lstDisplatAutoSelected);
            lblDisplayParaTotalSelected.Text = "Total Selected:" + "\n          " + lstDisplatAutoSelected.Items.Count.ToString();
            //if (lstDisplatAutoSelected.Items.Count > 64)
            //{
            //    MessageBox.Show("Maximum Selection Limit is Only 64 Parameter!!" + "\n" + "Your Current Selection is: " + lstDisplatAutoSelected.Items.Count.ToString() + " Parameters", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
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
            //if (lstDisplayPushSelected.Items.Count >= 64)
            //{
            //    if (MessageBox.Show("Maximum Selection Limit is Only 64 Parameter!!" + "\n" + "Your Current Selection is: " + lstDisplayPushSelected.Items.Count.ToString() + " Parameters \n" + "Do You Want to Add Selected Items ?", "DLMS-PT", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return;
            //}
            MoveItem(lstDisplayPushAll, lstDisplayPushSelected);
            lblDispPushTotal.Text = "Total Selected:" + "\n          " + lstDisplayPushSelected.Items.Count.ToString();

        }

        private void btnDispPushMoveAll_Click(object sender, EventArgs e)
        {

            MoveAll(lstDisplayPushAll, lstDisplayPushSelected);
            lblDispPushTotal.Text = "Total Selected:" + "\n          " + lstDisplayPushSelected.Items.Count.ToString();
            //if (lstDisplayPushSelected.Items.Count > 64)
            //{
            //    MessageBox.Show("Maximum Selection Limit is Only 64 Parameter!!" + "\n" + "Your Current Selection is: " + lstDisplayPushSelected.Items.Count.ToString() + " Parameters", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}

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

        private void btnDispMove_Click(object sender, EventArgs e)
        {
            //if (lstDisplatHRSelected.Items.Count >= 64)
            //{
            //    if (MessageBox.Show("Maximum Selection Limit is Only 64 Parameter!!" + "\n" + "Your Current Selection is: " + lstDisplatHRSelected.Items.Count.ToString() + " Parameters \n" + "Do You Want to Add Selected Items ?", "DLMS-PT", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return;
            //}
            MoveItem(lstDisplayHRAll, lstDisplatHRSelected);
            lblHRParaTotalSelected.Text = "Total Selected:" + "\n          " + lstDisplatHRSelected.Items.Count.ToString();
        }

        private void btnDispMoveAll_Click(object sender, EventArgs e)
        {

            MoveAll(lstDisplayHRAll, lstDisplatHRSelected);
            lblHRParaTotalSelected.Text = "Total Selected:" + "\n          " + lstDisplatHRSelected.Items.Count.ToString();
            //if (lstDisplatHRSelected.Items.Count > 64)
            //{
            //    MessageBox.Show("Maximum Selection Limit is Only 64 Parameter!!" + "\n" + "Your Current Selection is: " + lstDisplatHRSelected.Items.Count.ToString() + " Parameters", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
        }

        private void btnDispRemove_Click(object sender, EventArgs e)
        {
            RemoveItem(lstDisplayHRAll, lstDisplatHRSelected);
            lblHRParaTotalSelected.Text = "Total Selected:" + "\n          " + lstDisplatHRSelected.Items.Count.ToString();
        }

        private void btnDispRemoveAll_Click(object sender, EventArgs e)
        {
            lstDisplatHRSelected.Items.Clear();
            lblHRParaTotalSelected.Text = "Total Selected:" + "\n          " + lstDisplatHRSelected.Items.Count.ToString();
        }

        private void btnDispMoveUP_Click(object sender, EventArgs e)
        {
            MoveLstItemsUp(lstDisplatHRSelected);
        }

        private void btnDispMoveDown_Click(object sender, EventArgs e)
        {
            MoveLstItemsDown(lstDisplatHRSelected);
        }
       
        #endregion

        #region TampPersistenceConfig

        private bool ReadTampPersistenceConfig()
        {
            try
            {

                TextBox[] lstboxobject = new TextBox[] { };
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> displayPara = objdispara.GetDisplayParameterList();
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceOBIS, lstboxobject, "0", 1M, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceClassID, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceValueAttribute)) return false;
                DisplayTamperPersistConfig(GlobalObjects.objSerialComm.ReceiveBuffer);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        private bool WriteTampPersistenceConfig()
        {
            try
            {

                if (!objLI.WriteDataToMeter(DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationValueAttribute, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceOBIS, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceClassID, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceDataType, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceDataLength, GetTamperpersistConfigByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        private void DisplayTamperPersistConfig(byte[] receivedData)
        {

            int startDataindx = 18;
            string[] datavalue = new string[2];
            int nRowIndex = 0;
            int recordCount = receivedData[1];
            List<string> dataVal = new List<string>();
            int textlistIndex = 0;
            if (receivedData[startDataindx++] == 0x02)
            {
                int objectLen = receivedData[startDataindx++];
                while (nRowIndex < objectLen)
                {
                    startDataindx++;
                    int persistamceLen = receivedData[startDataindx++];

                    int recDataLen = 0;
                    while (recDataLen < persistamceLen)
                    {
                        datavalue = DLMSDataStracture.DLMSDataFormator(receivedData, startDataindx, false);
                        if (datavalue == null) { recDataLen++; nRowIndex++; continue; }
                        //texobjTampPersist[textlistIndex++].Text = datavalue[0];
                        if (textlistIndex == 8 || textlistIndex == 9 || textlistIndex == 10 || textlistIndex == 11)
                            texobjTampPersist[textlistIndex++].Text = Convert.ToString(Convert.ToInt32(datavalue[0]) / 60);
                        else texobjTampPersist[textlistIndex++].Text = datavalue[0];

                        startDataindx = Convert.ToInt32(datavalue[1]);

                        recDataLen++;
                    }
                    nRowIndex++;


                }
            }

        }

        private List<byte> GetTamperpersistConfigByte()
        {
            List<byte> TamperPersistbyte = new List<byte>();

            int objectCount = 0;
            while (objectCount < texobjTampPersist.Length)
            {
                TamperPersistbyte.Add(0x02);
                TamperPersistbyte.Add(0x02);
                TamperPersistbyte.Add(0x12);
                int occrenceVal = Convert.ToInt16(texobjTampPersist[objectCount++].Text);
                if (objectCount == 9 || objectCount == 11) occrenceVal = occrenceVal * 60;
                TamperPersistbyte.Add(Convert.ToByte((occrenceVal & 0xFF00) >> 8));
                TamperPersistbyte.Add(Convert.ToByte(occrenceVal & 0x00FF));

                TamperPersistbyte.Add(0x12);
                int resVal = Convert.ToInt16(texobjTampPersist[objectCount++].Text);
                if (objectCount == 10 || objectCount == 12) resVal = resVal * 60;
                TamperPersistbyte.Add(Convert.ToByte((resVal & 0xFF00) >> 8));
                TamperPersistbyte.Add(Convert.ToByte(resVal & 0x00FF));

            }

            return TamperPersistbyte;
        }

        #endregion

        #region DisplayConfig

        private bool ReadDisplayConfig()
        {
            try
            {

                TextBox[] lstboxobject = new TextBox[] { };
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> displayPara = objdispara.GetDisplayParameterList();
                if (objLI.ReadByteFromMeter(DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationOBIS, lstboxobject, "0", 1M, DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationClassID, DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationValueAttribute)) { }
                DisplayDisplayConfig(GlobalObjects.objSerialComm.ReceiveBuffer);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        private bool WriteDisplayConfig()
        {
            try
            {

                if (!objLI.WriteDataToMeter(DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationValueAttribute, DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationOBIS, DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationClassID, DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationDataType, DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationDataLength, GetDisplayConfigByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        private List<byte> GetDisplayConfigByte()
        {


            List<byte> DisplayConfigbyte = new List<byte>();

            string Byte1 = "";//start 1 bit
            if (chkDispClockError.Checked) Byte1 = "1" + Byte1;
            else Byte1 = "0" + Byte1;
            if (chkDispEarthicon.Checked) Byte1 = "1" + Byte1;
            else Byte1 = "0" + Byte1;
            if (chkDispReverceIcon.Checked) Byte1 = "1" + Byte1;
            else Byte1 = "0" + Byte1;
            if (chkDispMagtIcon.Checked) Byte1 = "1" + Byte1;
            else Byte1 = "0" + Byte1;
            if (chkDispSWicon.Checked) Byte1 = "1" + Byte1;
            else Byte1 = "0" + Byte1;
            if (chkNDEnable.Checked) Byte1 = "1" + Byte1;
            else Byte1 = "0" + Byte1;
            if (chkCaseOpen.Checked) Byte1 = "1" + Byte1;
            else Byte1 = "0" + Byte1;
            if (chkLowMainsEnable.Checked) Byte1 = "1" + Byte1;
            else Byte1 = "0" + Byte1;
            Byte1 = Convert.ToInt32(Byte1, 2).ToString("X");
            DisplayConfigbyte.Add(Convert.ToByte(Byte1, 16));
            //Byte1 = (Convert.ToInt32(ReverseString(Byte1), 2)).ToString("X");
            ////Byte1 = (Convert.ToInt32(Byte1, 2)).ToString("X");
            //DisplayConfigbyte.Add(Convert.ToByte(Byte1, 16));
            //--------------------------Byte 2---------------------------------

            string Byte2 = "";
            if (chkCommsRemove.Checked) Byte2 = "1" + Byte2;
            else Byte2 = "0" + Byte2;
            if (chkCommsPresent.Checked) Byte2 = "1" + Byte2;
            else Byte2 = "0" + Byte2;
            if (chkESDTamper.Checked) Byte2 = "1" + Byte2;
            else Byte2 = "0" + Byte2;
            if (chkHRMode.Checked) Byte2 = "1" + Byte2;
            else Byte2 = "0" + Byte2;
            if (chkScrollLockMode.Checked) Byte2 = "1" + Byte2;
            else Byte2 = "0" + Byte2;
            if (chkReverseMode.Checked) Byte2 = "1" + Byte2;
            else Byte2 = "0" + Byte2;
            if (chkEnergyLeading.Checked) Byte2 = "1" + Byte2;
            else Byte2 = "0" + Byte2;
            if (cmbPFDisplay.SelectedIndex == 1) Byte2 = "1" + Byte2;
            else Byte2 = "0" + Byte2;
            Byte2 = Convert.ToInt32(Byte2, 2).ToString("X");
            DisplayConfigbyte.Add(Convert.ToByte(Byte2, 16));

            //--------------------------Byte 3---------------------------------

            string Byte3 = "";
            if (chkMDPBM.Checked) Byte3 = "1" + Byte3;
            else Byte3 = "0" + Byte3;
            if (chkToggleCase.Checked) Byte3 = "1" + Byte3;
            else Byte3 = "0" + Byte3;
            //if (chkMDDate.Checked) Byte3 = "1" + Byte3; //---Un Used, will always disable
           // else
            Byte3 = "0" + Byte3;
            if (chkMDASM.Checked) Byte3 = "1" + Byte3;
            else Byte3 = "0" + Byte3;
            if (cmbBillingPBM.Text.Length > 0)
                Byte3 = Convert.ToString(Convert.ToInt32(cmbBillingPBM.Text), 2).PadLeft(4, '0') + Byte3;
            // Byte3 = DecimaltoBinary(Convert.ToInt32(cmbBillingPBM.Text)) + Byte3; 

            Byte3 = (Convert.ToInt32(Byte3, 2)).ToString("X");
            DisplayConfigbyte.Add(Convert.ToByte(Byte3, 16));
            //--------------------------Byte 4---------------------------------
            string Byte4 = "";
            if (cmbMDDisplay.Text.Length > 0)
                Byte4 = Convert.ToString(Convert.ToInt32(cmbMDDisplay.Text), 2).PadLeft(2, '0') + Byte4;
            if (txtLEDConfig.Text.Length > 0)
                Byte4 = Convert.ToString(Convert.ToInt32(txtLEDConfig.Text), 2).PadLeft(2, '0') + Byte4;
            if (cmbASMBillingMonth.Text.Length > 0)
                Byte4 = Convert.ToString(Convert.ToInt32(cmbASMBillingMonth.Text), 2).PadLeft(4, '0') + Byte4;
            if (Byte4.Length > 0)
            {
                Byte4 = (Convert.ToInt32(Byte4, 2)).ToString("X");
                DisplayConfigbyte.Add(Convert.ToByte(Byte4, 16));
            }
            else
                DisplayConfigbyte.Add(Convert.ToByte("0", 16));
            //--------------------------Byte 5---------------------------------
            string Byte5 = "";
            if (cmbPBMEnergyDecimal.Text.Length > 0)
                Byte5 = Convert.ToString(Convert.ToInt32(cmbPBMEnergyDecimal.Text), 2).PadLeft(2, '0') + Byte5;

            if (cmbPBMenergyDigit.Text.Length > 0)
                Byte5 = Convert.ToString(Convert.ToInt32(cmbPBMenergyDigit.Text), 2).PadLeft(3, '0') + Byte5;

            if (cmbSMEnrgyDigit.Text.Length > 0)
                Byte5 = Convert.ToString(Convert.ToInt32(cmbSMEnrgyDigit.Text), 2).PadLeft(3, '0') + Byte5;

            if (Byte5.Length > 0)
            {
                Byte5 = (Convert.ToInt32(Byte5, 2)).ToString("X");
                // Byte5 = (Convert.ToInt32(ReverseString(Byte5), 2)).ToString("X");
                DisplayConfigbyte.Add(Convert.ToByte(Byte5, 16));
            }
            else
                DisplayConfigbyte.Add(Convert.ToByte("0", 16));
            //--------------------------Byte 6---------------------------------
            string Byte6 = "";
            if (cmbASMEnergyDecimal.Text.Length > 0)
                Byte6 = Convert.ToString(Convert.ToInt32(cmbASMEnergyDecimal.Text), 2).PadLeft(2, '0') + Byte6;

            if (chkLDSM.Checked) Byte6 = "1" + Byte6;
            else Byte6 = "0" + Byte6;
            if (cmbLDSMLimit.Text.Length > 0)
                Byte6 = Convert.ToString(Convert.ToInt32(cmbLDSMLimit.Text), 2).PadLeft(3, '0') + Byte6;

            if (chkIcoMainBatteryLow.Checked) Byte6 = "1" + Byte6;
            else Byte6 = "0" + Byte6;
            if (chkIcoRTCBatteryLow.Checked) Byte6 = "1" + Byte6;
            else Byte6 = "0" + Byte6;

            if (Byte6.Length > 0)
            {
                Byte6 = (Convert.ToInt32(Byte6, 2)).ToString("X");
                
                DisplayConfigbyte.Add(Convert.ToByte(Byte6, 16));
            }
            else
                DisplayConfigbyte.Add(Convert.ToByte("0", 16));
            //--------------------------Byte 7---------------------------------
            string Byte7 = "";
            if (txtPBTimeout.Text.Length > 0)
            {
                Byte7 = Convert.ToString(Convert.ToInt32(txtPBTimeout.Text), 2).PadLeft(8, '0') + Byte7;
                Byte7 = (Convert.ToInt32(Byte7, 2)).ToString("X");
                DisplayConfigbyte.Add(Convert.ToByte(Byte7, 16));
            }
            else
                DisplayConfigbyte.Add(Convert.ToByte("0", 16));
            //--------------------------Byte 8---------------------------------
            string Byte8 = "";
            if (txtASParameterDuration.Text.Length > 0)
            {
                Byte8 = Convert.ToString(Convert.ToInt32(txtASParameterDuration.Text), 2).PadLeft(8, '0') + Byte8;
                Byte8 = (Convert.ToInt32(Byte8, 2)).ToString("X");
                DisplayConfigbyte.Add(Convert.ToByte(Byte8, 16));
            }
            else
                DisplayConfigbyte.Add(Convert.ToByte("0", 16));

            //if (txtASParameterDuration.Text.Length > 0)
            //DisplayConfigbyte.Add(Convert.ToByte(txtASParameterDuration.Text.Trim()));
            //else
            //    DisplayConfigbyte.Add(Convert.ToByte("0", 16));
            //--------------------------Byte 9---------------------------------
            string Byte9 = "";
            if (txtASkwhDuration.Text.Length > 0)
            {
                Byte9 = Convert.ToString(Convert.ToInt32(txtASkwhDuration.Text), 2).PadLeft(8, '0') + Byte9;
                Byte9 = (Convert.ToInt32(Byte9, 2)).ToString("X");
                DisplayConfigbyte.Add(Convert.ToByte(Byte9, 16));
            }
            else
                DisplayConfigbyte.Add(Convert.ToByte("0", 16));
            //if (txtASkwhDuration.Text.Length > 0)
            //DisplayConfigbyte.Add(Convert.ToByte(txtASkwhDuration.Text.Trim()));
            //else
            //    DisplayConfigbyte.Add(Convert.ToByte("0", 16));
            //--------------------------Byte 10---------------------------------
            string Byte10 = "";
            if (chkRelayStatus.Checked) Byte10 = "1";
            else Byte10 = "0";
            if (chkMDdateTimeInBatteryAutoScroll.Checked) Byte10 = "1" + Byte10;
            else Byte10 = "0" + Byte10;
            if (chkMDdateTimeInBatteryPush.Checked) Byte10 = "1" + Byte10;
            else Byte10 = "0" + Byte10;
            if (chkBatteryModeAddPrepaidParameters.Checked) Byte10 = "1" + Byte10;
            else Byte10 = "0" + Byte10;
            if (chkBatteryModeIconCaseTamper.Checked) Byte10 = "1" + Byte10;
            else Byte10 = "0" + Byte10;
            Byte10 = Byte10.PadLeft(8, '0');
            Byte10 = (Convert.ToInt32(Byte10, 2)).ToString("X");
            DisplayConfigbyte.Add(Convert.ToByte(Byte10, 16));
            //--------------------------Byte 11---------------------------------
            string Byte11 = "";
            if (txtReverseEnableTime.Text.Length > 0)
            {
                Byte11 = Convert.ToString(Convert.ToInt32(txtReverseEnableTime.Text), 2).PadLeft(8, '0') + Byte11;
                Byte11 = (Convert.ToInt32(Byte11, 2)).ToString("X");
                DisplayConfigbyte.Add(Convert.ToByte(Byte11, 16));
            }
            else
                DisplayConfigbyte.Add(Convert.ToByte("0", 16));
            //if (txtReverseEnableTime.Text.Length > 0)
            //DisplayConfigbyte.Add(Convert.ToByte(txtReverseEnableTime.Text.Trim()));
            //else
            //    DisplayConfigbyte.Add(Convert.ToByte("0", 16));
            //--------------------------Byte 12---------------------------------

            string Byte12 = "";
            if (txtHREnableTime.Text.Length > 0)
            {
                Byte12 = Convert.ToString(Convert.ToInt32(txtHREnableTime.Text), 2).PadLeft(8, '0') + Byte12;
                Byte12 = (Convert.ToInt32(Byte12, 2)).ToString("X");
                DisplayConfigbyte.Add(Convert.ToByte(Byte12, 16));
            }
            else
                DisplayConfigbyte.Add(Convert.ToByte("0", 16));
            //if (txtHREnableTime.Text.Length > 0)
            // DisplayConfigbyte.Add(Convert.ToByte(txtHREnableTime.Text.Trim()));
            //else
            //    DisplayConfigbyte.Add(Convert.ToByte("0", 16));   
            //--------------------------Byte 13-14-------------------------------

            if (txtDispTimeoutBattery.Text.Length > 0)
            {
                int disptimeout = Convert.ToInt32(txtDispTimeoutBattery.Text);
                DisplayConfigbyte.Add(Convert.ToByte((disptimeout & 0xFF00) >> 8));
                DisplayConfigbyte.Add(Convert.ToByte(disptimeout & 0x00FF));
            }
            else
            {
                DisplayConfigbyte.Add(Convert.ToByte("0", 16));
                DisplayConfigbyte.Add(Convert.ToByte("0", 16));
            }
            //--------------------------Byte 15-16-------------------------------

            if (txtSLTimeout.Text.Length > 0)
            {
                int SLTimeout = Convert.ToInt32(txtSLTimeout.Text);
                DisplayConfigbyte.Add(Convert.ToByte((SLTimeout & 0xFF00) >> 8));
                DisplayConfigbyte.Add(Convert.ToByte(SLTimeout & 0x00FF));
            }
            else
            {
                DisplayConfigbyte.Add(Convert.ToByte("0", 16));
                DisplayConfigbyte.Add(Convert.ToByte("0", 16));
            }
            //--------------------------Byte 17-18-------------------------------

            if (txtHRTimeout.Text.Length > 0)
            {
                int HRTimeout = Convert.ToInt32(txtHRTimeout.Text) * 60;// convert in Seconds
                DisplayConfigbyte.Add(Convert.ToByte((HRTimeout & 0xFF00) >> 8));
                DisplayConfigbyte.Add(Convert.ToByte(HRTimeout & 0x00FF));
            }
            else
            {
                DisplayConfigbyte.Add(Convert.ToByte("0", 16));
                DisplayConfigbyte.Add(Convert.ToByte("0", 16));
            }
            //--------------------------Byte 19-20 Error Number Configurations--------------------------------
            UInt16 uintret = 0x00;
            BitArray myarra = new BitArray(16);
            int priority = 0;
            myarra[priority + (int)ERRORNUMBERCONFIGURATIONS.Error1] = ISListCheckBoxItemChecked(uintret++, lstErrorNumber);
            myarra[priority + (int)ERRORNUMBERCONFIGURATIONS.Error2] = ISListCheckBoxItemChecked(uintret++, lstErrorNumber);
            myarra[priority + (int)ERRORNUMBERCONFIGURATIONS.Error3] = ISListCheckBoxItemChecked(uintret++, lstErrorNumber);
            myarra[priority + (int)ERRORNUMBERCONFIGURATIONS.Error4] = ISListCheckBoxItemChecked(uintret++, lstErrorNumber);
            myarra[priority + (int)ERRORNUMBERCONFIGURATIONS.Error5] = ISListCheckBoxItemChecked(uintret++, lstErrorNumber);
            myarra[priority + (int)ERRORNUMBERCONFIGURATIONS.Error6] = ISListCheckBoxItemChecked(uintret++, lstErrorNumber);
            myarra[priority + (int)ERRORNUMBERCONFIGURATIONS.Error7] = ISListCheckBoxItemChecked(uintret++, lstErrorNumber);
            myarra[priority + (int)ERRORNUMBERCONFIGURATIONS.Error8] = ISListCheckBoxItemChecked(uintret++, lstErrorNumber);
            myarra[priority + (int)ERRORNUMBERCONFIGURATIONS.Error9] = ISListCheckBoxItemChecked(uintret++, lstErrorNumber);
            myarra[priority + (int)ERRORNUMBERCONFIGURATIONS.Error10] = ISListCheckBoxItemChecked(uintret++, lstErrorNumber);
            myarra[priority + (int)ERRORNUMBERCONFIGURATIONS.Error11] = ISListCheckBoxItemChecked(uintret++, lstErrorNumber);
            myarra[priority + (int)ERRORNUMBERCONFIGURATIONS.Error12] = ISListCheckBoxItemChecked(uintret++, lstErrorNumber);
            myarra[priority + (int)ERRORNUMBERCONFIGURATIONS.Error13] = ISListCheckBoxItemChecked(uintret++, lstErrorNumber);
            myarra[priority + (int)ERRORNUMBERCONFIGURATIONS.Error14] = ISListCheckBoxItemChecked(uintret++, lstErrorNumber);
            myarra[priority + (int)ERRORNUMBERCONFIGURATIONS.Error15] = ISListCheckBoxItemChecked(uintret++, lstErrorNumber);
            myarra[priority + (int)ERRORNUMBERCONFIGURATIONS.Error16] = ISListCheckBoxItemChecked(uintret++, lstErrorNumber);
            byte[] ret = new byte[myarra.Length / 8];
            myarra.CopyTo(ret, 0);
            List<byte> convertedByteList = DLMSDataStracture.ReverseBitsofByteList(ret);
            DisplayConfigbyte.AddRange(convertedByteList);
            //--------Reserve byte------------
            for (int i = 21; i <= 32; i++)
            {
                DisplayConfigbyte.Add(Convert.ToByte("0", 16));
            }

            return DisplayConfigbyte;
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
                    // while (Byte1.Length < 8) Byte1 = "0" + Byte1;
                    Byte1 = Byte1.PadLeft(8, '0');
                    if (Byte1.Substring(7, 1) == "1") chkDispClockError.Checked = true;
                    else chkDispClockError.Checked = false;
                    if (Byte1.Substring(6, 1) == "1") chkDispEarthicon.Checked = true;
                    else chkDispEarthicon.Checked = false;
                    if (Byte1.Substring(5, 1) == "1") chkDispReverceIcon.Checked = true;
                    else chkDispReverceIcon.Checked = false;
                    if (Byte1.Substring(4, 1) == "1") chkDispMagtIcon.Checked = true;
                    else chkDispMagtIcon.Checked = false;
                    if (Byte1.Substring(3, 1) == "1") chkDispSWicon.Checked = true;
                    else chkDispSWicon.Checked = false;
                    if (Byte1.Substring(2, 1) == "1") chkNDEnable.Checked = true;
                    else chkNDEnable.Checked = false;
                    if (Byte1.Substring(1, 1) == "1") chkCaseOpen.Checked = true;
                    else chkCaseOpen.Checked = false;
                    if (Byte1.Substring(0, 1) == "1") chkLowMainsEnable.Checked = true;
                    else chkLowMainsEnable.Checked = false;

                    //------------------------Display Byte 2-----------------------------------------
                    string Byte2 = Convert.ToString(Convert.ToInt32(configByte[1], 16), 2);
                    Byte2 = Byte2.PadLeft(8, '0');
                    if (Byte2.Substring(7, 1) == "1") chkCommsRemove.Checked = true;
                    else chkCommsRemove.Checked = false;
                    if (Byte2.Substring(6, 1) == "1") chkCommsPresent.Checked = true;
                    else chkCommsPresent.Checked = false;
                    if (Byte2.Substring(5, 1) == "1") chkESDTamper.Checked = true;
                    else chkESDTamper.Checked = false;
                    if (Byte2.Substring(4, 1) == "1") chkHRMode.Checked = true;
                    else chkHRMode.Checked = false;
                    if (Byte2.Substring(3, 1) == "1") chkScrollLockMode.Checked = true;
                    else chkScrollLockMode.Checked = false;
                    if (Byte2.Substring(2, 1) == "1") chkReverseMode.Checked = true;
                    else chkReverseMode.Checked = false;
                    if (Byte2.Substring(1, 1) == "1") chkEnergyLeading.Checked = true;
                    else chkEnergyLeading.Checked = false;
                    if (Byte2.Substring(0, 1) == "1") cmbPFDisplay.SelectedIndex = 1;
                    else cmbPFDisplay.SelectedIndex = 0;


                    //------------------------Display Byte 3------------------------------------------
                    string Byte3 = Convert.ToString(Convert.ToInt32(configByte[2], 16), 2);
                    Byte3 = Byte3.PadLeft(8, '0');
                    if (Byte3.Substring(7, 1) == "1") chkMDPBM.Checked = true;
                    else chkMDPBM.Checked = false;
                    if (Byte3.Substring(6, 1) == "1") chkToggleCase.Checked = true;
                    else chkToggleCase.Checked = false;
                    if (Byte3.Substring(5, 1) == "1") chkMDDate.Checked = true;
                    else chkMDDate.Checked = false;
                    if (Byte3.Substring(4, 1) == "1") chkMDASM.Checked = true;
                    else chkMDASM.Checked = false;
                    // string billingMonthPush = Convert.ToInt32(Byte3.Substring(4, 4), 2).ToString();
                    cmbBillingPBM.Text = Convert.ToInt32(Byte3.Substring(0, 4), 2).ToString();

                    ////------------------------Display Byte 4------------------------------------------
                    string Byte4 = Convert.ToString(Convert.ToInt32(configByte[3], 16), 2);
                    Byte4 = Byte4.PadLeft(8, '0');
                    cmbMDDisplay.Text = Convert.ToInt32(Byte4.Substring(6, 2), 2).ToString();
                    txtLEDConfig.Text = Convert.ToInt32(Byte4.Substring(4, 2), 2).ToString();
                    cmbASMBillingMonth.Text = Convert.ToInt32(Byte4.Substring(0, 4), 2).ToString();


                    ////------------------------Display Byte 5------------------------------------------
                    string Byte5 = Convert.ToString(Convert.ToInt32(configByte[4], 16), 2);
                    Byte5 = Byte5.PadLeft(8, '0');
                    cmbPBMEnergyDecimal.Text = Convert.ToInt32(Byte5.Substring(6, 2), 2).ToString();
                    cmbPBMenergyDigit.Text = Convert.ToInt32(Byte5.Substring(3, 3), 2).ToString();
                    cmbSMEnrgyDigit.Text = Convert.ToInt32(Byte5.Substring(0, 3), 2).ToString();
                    //string Byte5 = Convert.ToString(Convert.ToInt32(configByte[4], 16), 2);
                    //Byte5 = Byte5.PadLeft(8, '0');
                    //cmbScrollNoofBillingMonth.Text = Convert.ToInt32(Byte5.Substring(0, 4), 2).ToString();
                    //cmbPushNoofBillingMonth.Text = Convert.ToInt32(Byte5.Substring(4, 4), 2).ToString();

                    ////------------------------Display Byte 6------------------------------------------
                    string Byte6 = Convert.ToString(Convert.ToInt32(configByte[5], 16), 2);
                    Byte6 = Byte6.PadLeft(8, '0');
                    cmbASMEnergyDecimal.Text = Convert.ToInt32(Byte6.Substring(6, 2), 2).ToString();
                    if (Byte6.Substring(5, 1) == "1") chkLDSM.Checked = true;
                    else chkLDSM.Checked = false;
                    cmbLDSMLimit.Text = Convert.ToInt32(Byte6.Substring(2, 3), 2).ToString();

                    if (Byte6.Substring(1, 1) == "1") chkIcoMainBatteryLow.Checked = true; //---6th bit for Main Battery Low
                    else chkIcoMainBatteryLow.Checked = false;

                    if (Byte6.Substring(0, 1) == "1") chkIcoRTCBatteryLow.Checked = true;//---7th bit for RTC battery Low
                    else chkIcoRTCBatteryLow.Checked = false;

                    ////------------------------Display Byte 7------------------------------------------

                    txtPBTimeout.Text = Convert.ToString(int.Parse(configByte[6], System.Globalization.NumberStyles.HexNumber));
                    ////------------------------Display Byte 8------------------------------------------

                    txtASParameterDuration.Text = Convert.ToString(int.Parse(configByte[7], System.Globalization.NumberStyles.HexNumber));

                    ////------------------------Display Byte 9------------------------------------------

                    txtASkwhDuration.Text = Convert.ToString(int.Parse(configByte[8], System.Globalization.NumberStyles.HexNumber));
                    ////------------------------Display Byte 10------------------------------------------
                    string Byte10 = Convert.ToString(Convert.ToInt32(configByte[9], 16), 2);
                    Byte10 = Byte10.PadLeft(8, '0');
                    if (Byte10.Substring(7, 1) == "1") chkRelayStatus.Checked = true;
                    else chkRelayStatus.Checked = false;
                    if (Byte10.Substring(6, 1) == "1") chkMDdateTimeInBatteryAutoScroll.Checked = true;
                    else chkMDdateTimeInBatteryAutoScroll.Checked = false;
                    if (Byte10.Substring(5, 1) == "1") chkMDdateTimeInBatteryPush.Checked = true;
                    else chkMDdateTimeInBatteryPush.Checked = false;
                    if (Byte10.Substring(4, 1) == "1") chkBatteryModeAddPrepaidParameters.Checked = true;
                    else chkBatteryModeAddPrepaidParameters.Checked = false;
                    if (Byte10.Substring(3, 1) == "1") chkBatteryModeIconCaseTamper.Checked = true;
                    else chkBatteryModeIconCaseTamper.Checked = false;

                    ////------------------------Display Byte 11------------------------------------------

                    txtReverseEnableTime.Text = Convert.ToString(int.Parse(configByte[10], System.Globalization.NumberStyles.HexNumber));
                    ////------------------------Display Byte 12------------------------------------------

                    txtHREnableTime.Text = Convert.ToString(int.Parse(configByte[11], System.Globalization.NumberStyles.HexNumber));

                    ////------------------------Display Byte 13-14------------------------------------------
                    string DispTimeout = configByte[12].PadLeft(2, '0') + configByte[13].PadLeft(2, '0');

                    txtDispTimeoutBattery.Text = Convert.ToString(int.Parse(DispTimeout, System.Globalization.NumberStyles.HexNumber));
                    ////------------------------Display Byte 15-16------------------------------------------
                    string SLTimeout = configByte[14].PadLeft(2, '0') + configByte[15].PadLeft(2, '0');

                    txtSLTimeout.Text = Convert.ToString(int.Parse(SLTimeout, System.Globalization.NumberStyles.HexNumber));
                    ////------------------------Display Byte 17-18------------------------------------------
                    string HRTimeout = configByte[16].PadLeft(2, '0') + configByte[17].PadLeft(2, '0');
                    txtHRTimeout.Text = Convert.ToString(int.Parse(HRTimeout, System.Globalization.NumberStyles.HexNumber) / 60);

                    //-----------------------Byte 19-20 Error Number Display-------------------------
                 
                    byte[] lsobjectData = new byte[2];
                    lsobjectData[0] = Convert.ToByte(int.Parse(configByte[18], System.Globalization.NumberStyles.HexNumber));
                    lsobjectData[1] = Convert.ToByte(int.Parse(configByte[19], System.Globalization.NumberStyles.HexNumber));
                    List<byte> convertedByteList = DLMSDataStracture.ReverseBitsofByteList(lsobjectData);
                    BitArray myarra = new BitArray(convertedByteList.ToArray());
                    int dataindexByte = 0;
                    lstErrorNumber.SetItemChecked(dataindexByte++, myarra[(int)ERRORNUMBERCONFIGURATIONS.Error1]);
                    lstErrorNumber.SetItemChecked(dataindexByte++, myarra[(int)ERRORNUMBERCONFIGURATIONS.Error2]);
                    lstErrorNumber.SetItemChecked(dataindexByte++, myarra[(int)ERRORNUMBERCONFIGURATIONS.Error3]);
                    lstErrorNumber.SetItemChecked(dataindexByte++, myarra[(int)ERRORNUMBERCONFIGURATIONS.Error4]);
                    lstErrorNumber.SetItemChecked(dataindexByte++, myarra[(int)ERRORNUMBERCONFIGURATIONS.Error5]);
                    lstErrorNumber.SetItemChecked(dataindexByte++, myarra[(int)ERRORNUMBERCONFIGURATIONS.Error6]);
                    lstErrorNumber.SetItemChecked(dataindexByte++, myarra[(int)ERRORNUMBERCONFIGURATIONS.Error7]);
                    lstErrorNumber.SetItemChecked(dataindexByte++, myarra[(int)ERRORNUMBERCONFIGURATIONS.Error8]);
                    lstErrorNumber.SetItemChecked(dataindexByte++, myarra[(int)ERRORNUMBERCONFIGURATIONS.Error9]);
                    lstErrorNumber.SetItemChecked(dataindexByte++, myarra[(int)ERRORNUMBERCONFIGURATIONS.Error10]);
                    lstErrorNumber.SetItemChecked(dataindexByte++, myarra[(int)ERRORNUMBERCONFIGURATIONS.Error11]);
                    lstErrorNumber.SetItemChecked(dataindexByte++, myarra[(int)ERRORNUMBERCONFIGURATIONS.Error12]);
                    lstErrorNumber.SetItemChecked(dataindexByte++, myarra[(int)ERRORNUMBERCONFIGURATIONS.Error13]);
                    lstErrorNumber.SetItemChecked(dataindexByte++, myarra[(int)ERRORNUMBERCONFIGURATIONS.Error14]);
                    lstErrorNumber.SetItemChecked(dataindexByte++, myarra[(int)ERRORNUMBERCONFIGURATIONS.Error15]);
                    lstErrorNumber.SetItemChecked(dataindexByte++, myarra[(int)ERRORNUMBERCONFIGURATIONS.Error16]);
                    
                    ////-----------Reserved Display Byte 21-32---------
                }

            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }


        }

        private bool IsValidDisplayConfig()
        {
            //***************** push button timeout **********************
            if (txtPBTimeout.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter push button timeout!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtPBTimeout.Focus();
                return false;
            }
            if (Convert.ToInt16(txtPBTimeout.Text.Trim()) < 2 || Convert.ToInt16(txtPBTimeout.Text.Trim()) > 255)
            {
                MessageBox.Show("Please Enter push button timeout Value between 2-255 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtPBTimeout.Focus();
                return false;
            }

            //***************** Auto scroll duration **********************
            if (txtASParameterDuration.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter Auto scroll duration!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtASParameterDuration.Focus();
                return false;
            }
            if (Convert.ToInt16(txtASParameterDuration.Text.Trim()) < 2 || Convert.ToInt16(txtASParameterDuration.Text.Trim()) > 255)
            {
                MessageBox.Show("Please Enter Auto scroll duration Value between 2-255 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtASParameterDuration.Focus();
                return false;
            }

            //***************** Auto scroll cum. kwh **********************
            if (txtASkwhDuration.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter Auto scroll cum. kwh!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtASkwhDuration.Focus();
                return false;
            }
            if (Convert.ToInt16(txtASkwhDuration.Text.Trim()) < 2 || Convert.ToInt16(txtASkwhDuration.Text.Trim()) > 255)
            {
                MessageBox.Show("Please Enter Auto scroll cum. kwh Value between 2-255 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtASkwhDuration.Focus();
                return false;
            }
            //***************** Reverse mode enable time **********************
            if (txtReverseEnableTime.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter Reverse mode enable time!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtReverseEnableTime.Focus();
                return false;
            }
            if (Convert.ToInt16(txtReverseEnableTime.Text.Trim()) < 5 || Convert.ToInt16(txtReverseEnableTime.Text.Trim()) > 7)
            {
                MessageBox.Show("Please Enter Reverse mode enable time Value between 5-7 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtReverseEnableTime.Focus();
                return false;
            }
            //***************** HR mode enable time **********************
            if (txtHREnableTime.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter HR mode enable time!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtHREnableTime.Focus();
                return false;
            }
            if (Convert.ToInt16(txtHREnableTime.Text.Trim()) < 8 || Convert.ToInt16(txtHREnableTime.Text.Trim()) > 15)
            {
                MessageBox.Show("Please Enter HR mode enable time Value between 8-15 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtHREnableTime.Focus();
                return false;
            }
            //***************** Display Timeout **********************
            if (txtDispTimeoutBattery.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter Display Timeout Value!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtDispTimeoutBattery.Focus();
                return false;
            }
            if (Convert.ToInt16(txtDispTimeoutBattery.Text.Trim()) < 10 || Convert.ToInt16(txtDispTimeoutBattery.Text.Trim()) > 600)
            {
                MessageBox.Show("Please Enter Display Timeout Value between 10-600 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtDispTimeoutBattery.Focus();
                return false;
            }

            //***************** Scroll lock Timeout **********************
            if (txtSLTimeout.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter Scroll lock Timeout Value!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtSLTimeout.Focus();
                return false;
            }
            if (Convert.ToInt16(txtSLTimeout.Text.Trim()) < 10 || Convert.ToInt16(txtSLTimeout.Text.Trim()) > 600)
            {
                MessageBox.Show("Please Enter Scroll lock Timeout Value between 10-600 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtSLTimeout.Focus();
                return false;
            }
            //***************** HR mode Timeout **********************
            if (txtHRTimeout.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter HR mode Timeout Value!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtHRTimeout.Focus();
                return false;
            }
            if (Convert.ToInt16(txtHRTimeout.Text.Trim()) < 1 || Convert.ToInt16(txtHRTimeout.Text.Trim()) > 30)
            {
                MessageBox.Show("Please Enter HR mode Timeout Value between 1-30 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtHRTimeout.Focus();
                return false;
            }
            return true;
        }

        #endregion

        #region LSCaptureObject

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
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.Date_Time]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.Average_Voltage]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.Block_KWh_import_forwarded]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.Block_KVAh_import_forwarded]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.Block_KWh_export]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.Block_KVAh_export]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.Average_Current]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.Average_PH_Current]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.Average_Neu_Current]);
            lstChkLSObject.SetItemChecked(dataindexByte++, myarra[(int)LSOBJECTBIT.Average_Temperature]);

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

            myarra[priority + (int)LSOBJECTBIT.Date_Time] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.Average_Voltage] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.Block_KWh_import_forwarded] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.Block_KVAh_import_forwarded] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.Block_KWh_export] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.Block_KVAh_export] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.Average_Current] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.Average_PH_Current] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.Average_Neu_Current] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            myarra[priority + (int)LSOBJECTBIT.Average_Temperature] = ISListCheckBoxItemChecked(uintret++, lstChkLSObject);
            byte[] ret = new byte[myarra.Length / 8];
            myarra.CopyTo(ret, 0);
            List<byte> convertedByteList = DLMSDataStracture.ReverseBitsofByteList(ret);
            return (convertedByteList);

        }

        private void chkLSobjectAll_CheckedChanged(object sender, EventArgs e)
        {

            if (chkLSobjectAll.Checked) CheckUncheckListLSObjectAllItems(true);
            else CheckUncheckListLSObjectAllItems(false);
        }

        void CheckUncheckListLSObjectAllItems(bool chkStatus)
        {
            for (int listitemindex = 0; listitemindex < lstChkLSObject.Items.Count; listitemindex++)
            {
                lstChkLSObject.SetItemChecked(listitemindex, chkStatus);
            }
        }

        #endregion

        #region DisplayConfigurationActions

        private bool IsValidTamperPersist()
        {
            //***************** Earth Occurence **********************

            if (txtEOCC.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter Earth Occurence!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtEOCC.Focus();
                return false;
            }
            if (Convert.ToInt16(txtEOCC.Text.Trim()) < 60 || Convert.ToInt16(txtEOCC.Text.Trim()) > 3600)
            {
                MessageBox.Show("Please Enter Earth Occurence Value between 60-3600 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtEOCC.Focus();
                return false;
            }
            //***************** Earth Restoration **********************

            if (txtEarthRestoration.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter Earth Restoration!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtEarthRestoration.Focus();
                return false;
            }
            if (Convert.ToInt16(txtEarthRestoration.Text.Trim()) < 60 || Convert.ToInt16(txtEarthRestoration.Text.Trim()) > 3600)
            {
                MessageBox.Show("Please Enter Earth Restoration Value between 60-3600 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtEarthRestoration.Focus();
                return false;
            }
            //***************** Reverse Occurence **********************

            if (txtRevOCC.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter Reverse Occurence!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtRevOCC.Focus();
                return false;
            }
            if (Convert.ToInt16(txtRevOCC.Text.Trim()) < 60 || Convert.ToInt16(txtRevOCC.Text.Trim()) > 3600)
            {
                MessageBox.Show("Please Enter Reverse Occurence Value between 60-3600 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtRevOCC.Focus();
                return false;
            }
            //***************** Reverse Restoration **********************

            if (txtReverseRestoration.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter Reverse Restoration!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtReverseRestoration.Focus();
                return false;
            }
            if (Convert.ToInt16(txtReverseRestoration.Text.Trim()) < 60 || Convert.ToInt16(txtReverseRestoration.Text.Trim()) > 3600)
            {
                MessageBox.Show("Please Enter Reverse Restoration Value between 60-3600 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtReverseRestoration.Focus();
                return false;
            }
            //***************** SWT Occurence **********************

            if (txtSWTOCC.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter SWT Occurence!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtSWTOCC.Focus();
                return false;
            }
            if (Convert.ToInt16(txtSWTOCC.Text.Trim()) < 1 || Convert.ToInt16(txtSWTOCC.Text.Trim()) > 60)
            {
                MessageBox.Show("Please Enter SWT Occurence Value between 1-60 min!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtSWTOCC.Focus();
                return false;
            }
            //***************** SWT Restoration **********************

            if (txtSWTRestoration.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter SWT Restoration!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtSWTRestoration.Focus();
                return false;
            }
            if (Convert.ToInt16(txtSWTRestoration.Text.Trim()) < 1 || Convert.ToInt16(txtSWTRestoration.Text.Trim()) > 60)
            {
                MessageBox.Show("Please Enter SWT Restoration Value between 1-60 min!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtSWTRestoration.Focus();
                return false;
            }
            //***************** ND Occurence **********************

            if (txtNDOCC.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter ND Occurence!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtNDOCC.Focus();
                return false;
            }
            if (Convert.ToInt16(txtNDOCC.Text.Trim()) < 1 || Convert.ToInt16(txtNDOCC.Text.Trim()) > 60)
            {
                MessageBox.Show("Please Enter ND Occurence Value between 1-60 min!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtNDOCC.Focus();
                return false;
            }
            //***************** ND Restoration **********************

            if (txtNDRestoration.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter ND Restoration!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtNDRestoration.Focus();
                return false;
            }
            if (Convert.ToInt16(txtNDRestoration.Text.Trim()) < 1 || Convert.ToInt16(txtNDRestoration.Text.Trim()) > 60)
            {
                MessageBox.Show("Please Enter ND Restoration Value between 1-60 min!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtNDRestoration.Focus();
                return false;
            }
            //***************** Case Open Occurence **********************

            if (txtCaseOpenOCC.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter Case Open Occurence!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtCaseOpenOCC.Focus();
                return false;
            }
            if (Convert.ToInt16(txtCaseOpenOCC.Text.Trim()) < 1 || Convert.ToInt16(txtCaseOpenOCC.Text.Trim()) > 60)
            {
                MessageBox.Show("Please Enter Case Open Occurence Value between 1-15 min!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtCaseOpenOCC.Focus();
                return false;
            }
            //***************** Case Open Restoration **********************

            if (txtCaseOpenRes.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter Case Open Restoration!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtCaseOpenRes.Focus();
                return false;
            }
            if (Convert.ToInt16(txtCaseOpenRes.Text.Trim()) < 1 || Convert.ToInt16(txtCaseOpenRes.Text.Trim()) > 60)
            {
                MessageBox.Show("Please Enter Case Open Restoration Value between 1-15 min!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtCaseOpenRes.Focus();
                return false;
            }
            return true;
        }

        private bool IsValidLoadLimit()
        {
            //***************** Load Limit **********************

            if (txtLoadLimitValue.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter load limit!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtLoadLimitValue.Focus();
                return false;
            }
            if (Convert.ToDecimal(txtLoadLimitValue.Text.Trim()) < 1000 || Convert.ToDecimal(txtLoadLimitValue.Text.Trim()) > 22320)
            {
                MessageBox.Show("Please Enter load limit Value between 1000-22320 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtLoadLimitValue.Focus();
                return false;
            }
            return true;
        }

        private bool IsValidTamperThreshold()
        {
            //***************** Over Voltage **********************
            if (TVTamperThreshold.Nodes["NodeOverVoltagePersistence"].Checked)
            { 
            if (txtOVOPersistence.Text.Trim().Length <= 0 )
            {
                MessageBox.Show("Please Over Voltage Occurence Persistance Time!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtOVOPersistence.Focus();
                return false;
            }
            if (Convert.ToInt16(txtOVOPersistence.Text.Trim()) < 1 || Convert.ToInt16(txtOVOPersistence.Text.Trim()) > 3600)
            {
                MessageBox.Show("Please Enter Over Voltage Occurence Persistance Time Value between 1-3600 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtOVOPersistence.Focus();
                return false;
            }
            if (txtOVRPersistence.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter Over Voltage Restoration Persistance Time!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtOVRPersistence.Focus();
                return false;
            }
            if (Convert.ToInt16(txtOVRPersistence.Text.Trim()) < 1 || Convert.ToInt16(txtOVRPersistence.Text.Trim()) > 3600)
            {
                MessageBox.Show("Please Enter Over Voltage Restoration Persistance Time Value between 1-3600 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtOVOPersistence.Focus();
                return false;
            }
            }
            if (TVTamperThreshold.Nodes["NodeOverVoltageThreshold"].Checked)
            {
                if (txtOVOParam1.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Enter Over Voltage Occurence threshold!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtOVOParam1.Focus();
                    return false;
                }
                if (Convert.ToInt16(txtOVOParam1.Text.Trim()) < 110 || Convert.ToInt16(txtOVOParam1.Text.Trim()) > 120)
                {
                    MessageBox.Show("Please Enter Over Voltage Occurence threshold Value between 110-120 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtOVOParam1.Focus();
                    return false;
                }

                if (txtOVRParam1.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Enter Over Voltage Restoration threshold!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtOVRParam1.Focus();
                    return false;
                }
                if (Convert.ToInt16(txtOVRParam1.Text.Trim()) < 110 || Convert.ToInt16(txtOVRParam1.Text.Trim()) > 120)
                {
                    MessageBox.Show("Please Enter Over Voltage Restoration threshold Value between 110-120 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtOVRParam1.Focus();
                    return false;
                }
            }

            //***************** Low Voltage **********************
            if (TVTamperThreshold.Nodes["NodeLowVoltagePersistence"].Checked)
            {
                if (txtLVOPersistence.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Low Voltage Occurence Persistance Time!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtLVOPersistence.Focus();
                    return false;
                }
                if (Convert.ToInt16(txtLVOPersistence.Text.Trim()) < 1 || Convert.ToInt16(txtLVOPersistence.Text.Trim()) > 3600)
                {
                    MessageBox.Show("Please Enter Low Voltage Occurence Persistance Time Value between 1-3600 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtLVOPersistence.Focus();
                    return false;
                }
                if (txtLVRPersistence.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Enter Low Voltage Restoration Persistance Time!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtLVRPersistence.Focus();
                    return false;
                }
                if (Convert.ToInt16(txtLVRPersistence.Text.Trim()) < 1 || Convert.ToInt16(txtLVRPersistence.Text.Trim()) > 3600)
                {
                    MessageBox.Show("Please Enter Low Voltage Restoration Persistance Time Value between 1-3600 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtLVRPersistence.Focus();
                    return false;
                }
            }
            if (TVTamperThreshold.Nodes["NodeLowVoltageThreshold"].Checked)
            {
                if (txtLVOParam1.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Enter Low Voltage Occurence threshold!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtLVOParam1.Focus();
                    return false;
                }
                if (Convert.ToInt16(txtLVOParam1.Text.Trim()) < 0 || Convert.ToInt16(txtLVOParam1.Text.Trim()) > 70)
                {
                    MessageBox.Show("Please Enter Low Voltage Occurence threshold Value between 0-70 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtLVOParam1.Focus();
                    return false;
                }

                if (txtLVRParam1.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Enter Low Voltage Restoration threshold!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtLVRParam1.Focus();
                    return false;
                }
                if (Convert.ToInt16(txtLVRParam1.Text.Trim()) < 30 || Convert.ToInt16(txtLVRParam1.Text.Trim()) > 85)
                {
                    MessageBox.Show("Please Enter Low Voltage Restoration threshold Value between 30-85 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtLVRParam1.Focus();
                    return false;
                }

                if (txtLVIbaseParam1.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Enter Low Voltage occurence ibasic!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtLVIbaseParam1.Focus();
                    return false;
                }
                if (Convert.ToInt16(txtLVIbaseParam1.Text.Trim()) < 0 || Convert.ToInt16(txtLVIbaseParam1.Text.Trim()) > 100)
                {
                    MessageBox.Show("Please Enter Low Voltage occurence ibasic Value between 0-100 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtLVIbaseParam1.Focus();
                    return false;
                }

                if (txtLVRibasicParam1.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Enter Low Voltage restoration ibasic!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtLVRibasicParam1.Focus();
                    return false;
                }
                if (Convert.ToInt16(txtLVRibasicParam1.Text.Trim()) < 0 || Convert.ToInt16(txtLVRibasicParam1.Text.Trim()) > 100)
                {
                    MessageBox.Show("Please Enter Low Voltage restoration ibasic Value between 0-100 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtLVRibasicParam1.Focus();
                    return false;
                }


            }
            //***************** Over Load **********************
            if (TVTamperThreshold.Nodes["NodeOverLoad"].Checked)
            {

                if (txtoloccptime.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Over Load Occurence Persistance Time!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtoloccptime.Focus();
                    return false;
                }
                if (Convert.ToInt16(txtoloccptime.Text.Trim()) < 1 || Convert.ToInt16(txtoloccptime.Text.Trim()) > 3600)
                {
                    MessageBox.Show("Please Eneter Over Load Occurence Persistance Time Value between 1-3600 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtoloccptime.Focus();
                    return false;
                }
                if (txtolresptime.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Enter Over Load Restoration Persistance Time!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtolresptime.Focus();
                    return false;
                }
                if (Convert.ToInt16(txtolresptime.Text.Trim()) < 1 || Convert.ToInt16(txtolresptime.Text.Trim()) > 3600)
                {
                    MessageBox.Show("Please Enter Over Load Restoration Persistance Time Value between 1-3600 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtolresptime.Focus();
                    return false;
                }
            }
            //***************** Over Current **********************
            if (TVTamperThreshold.Nodes["NodeOverCurrentPersistence"].Checked)
            {
                if (txtOCOPersistence.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Over Current Occurence Persistance Time!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtOCOPersistence.Focus();
                    return false;
                }
                if (Convert.ToInt16(txtOCOPersistence.Text.Trim()) < 1 || Convert.ToInt16(txtOCOPersistence.Text.Trim()) > 3600)
                {
                    MessageBox.Show("Please Enter Over Current Occurence Persistance Time Value between 1-3600 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtOCOPersistence.Focus();
                    return false;
                }
                if (txtOCRPersistence.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Enter Over Current Restoration Persistance Time!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtOCRPersistence.Focus();
                    return false;
                }
                if (Convert.ToInt16(txtOCRPersistence.Text.Trim()) < 1 || Convert.ToInt16(txtOCRPersistence.Text.Trim()) > 3600)
                {
                    MessageBox.Show("Please Enter Over Current Restoration Persistance Time Value between 1-3600 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtOCRPersistence.Focus();
                    return false;
                }
            }
            if (TVTamperThreshold.Nodes["NodeOverCurrentThreshold"].Checked)
            {
                if (txtOCOParam1.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Enter Over Current Occurence threshold!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtOCOParam1.Focus();
                    return false;
                }
                if (Convert.ToInt16(txtOCOParam1.Text.Trim()) < 50 || Convert.ToInt16(txtOCOParam1.Text.Trim()) > 150)
                {
                    MessageBox.Show("Please Enter Over Current Occurence threshold Value between 50-150 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtOCOParam1.Focus();
                    return false;
                }

                if (txtOCRParam1.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Enter Over Current Restoration threshold!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtOCRParam1.Focus();
                    return false;
                }
                if (Convert.ToInt16(txtOCRParam1.Text.Trim()) < 50 || Convert.ToInt16(txtOCRParam1.Text.Trim()) > 150)
                {
                    MessageBox.Show("Please Enter Over Current Restoration threshold Value between 50-150 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtOCRParam1.Focus();
                    return false;
                }
            }


            //***************** Temprature Rise **********************
            if (TVTamperThreshold.Nodes["NodeTemperatureRisePersistence"].Checked)
            {
                if (txtTempROCCPersistance.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Temprature Rise Occurence Persistance Time!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtTempROCCPersistance.Focus();
                    return false;
                }
                if (Convert.ToInt16(txtTempROCCPersistance.Text.Trim()) < 1 || Convert.ToInt16(txtTempROCCPersistance.Text.Trim()) > 3600)
                {
                    MessageBox.Show("Please Enter Temprature Rise Occurence Persistance Time Value between 1-3600 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtTempROCCPersistance.Focus();
                    return false;
                }
                if (txtTempRRestorePersistance.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Enter Temprature Rise Restoration Persistance Time!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtTempRRestorePersistance.Focus();
                    return false;
                }
                if (Convert.ToInt16(txtTempRRestorePersistance.Text.Trim()) < 1 || Convert.ToInt16(txtTempRRestorePersistance.Text.Trim()) > 3600)
                {
                    MessageBox.Show("Please Enter Temprature Rise Restoration Persistance Time Value between 1-3600 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtTempRRestorePersistance.Focus();
                    return false;
                }
            }
            if (TVTamperThreshold.Nodes["NodeTemperatureRiseThreshold"].Checked)
            {
                if (txtTempROccParam1.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Enter Temprature Rise Occurence threshold!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtTempROccParam1.Focus();
                    return false;
                }
                if (Convert.ToDouble(txtTempROccParam1.Text.Trim()) < 40 || Convert.ToDouble(txtTempROccParam1.Text.Trim()) > 70)
                {
                    MessageBox.Show("Please Enter Temprature Rise Occurence threshold Value between 40-70 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtTempROccParam1.Focus();
                    return false;
                }

                if (txtTempRRestoreParam1.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Enter Temprature Rise Restoration threshold!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtTempRRestoreParam1.Focus();
                    return false;
                }
                if (Convert.ToDouble(txtTempRRestoreParam1.Text.Trim()) < 40 || Convert.ToDouble(txtTempRRestoreParam1.Text.Trim()) > 70)
                {
                    MessageBox.Show("Please Enter Temprature Rise Restoration threshold Value between 40-70 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtTempRRestoreParam1.Focus();
                    return false;
                }
            }
            //***************** Current Mismatch **********************
            if (TVTamperThreshold.Nodes["NodeCurrentReversalPersistence"].Checked)
            {
                if (txtCMOPersistence.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Current Mismatch Occurence Persistance Time!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtCMOPersistence.Focus();
                    return false;
                }
                if (Convert.ToInt16(txtCMOPersistence.Text.Trim()) < 1 || Convert.ToInt16(txtCMOPersistence.Text.Trim()) > 3600)
                {
                    MessageBox.Show("Please Enter Current Mismatch Occurence Persistance Time Value between 1-3600 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtCMOPersistence.Focus();
                    return false;
                }
                if (txtCMRPersistence.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Enter Current Mismatch Restoration Persistance Time!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtCMRPersistence.Focus();
                    return false;
                }
                if (Convert.ToInt16(txtCMRPersistence.Text.Trim()) < 1 || Convert.ToInt16(txtCMRPersistence.Text.Trim()) > 3600)
                {
                    MessageBox.Show("Please Enter Current Mismatch Restoration Persistance Time Value between 1-3600 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtCMRPersistence.Focus();
                    return false;
                }
            }
            if (TVTamperThreshold.Nodes["NodeCurrentReversalThreshold"].Checked)
            {
                if (txtCMOParam1.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Enter Current Mismatch Occurence threshold!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtCMOParam1.Focus();
                    return false;
                }
                if (Convert.ToInt16(txtCMOParam1.Text.Trim()) < 6 || Convert.ToInt16(txtCMOParam1.Text.Trim()) > 30)
                {
                    MessageBox.Show("Please Enter Current Mismatch Occurence threshold Value between 6-30 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtCMOParam1.Focus();
                    return false;
                }

                if (txtCMRParam1.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("Please Enter Current Mismatch Restoration threshold!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtCMRParam1.Focus();
                    return false;
                }
                if (Convert.ToInt16(txtCMRParam1.Text.Trim()) < 6 || Convert.ToInt16(txtCMRParam1.Text.Trim()) > 30)
                {
                    MessageBox.Show("Please Enter Current Mismatch Restoration threshold Value between 6-30 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtCMRParam1.Focus();
                    return false;
                }
               
            }
            return true;
        }

        private bool IsValidTamperConfig()
        {
            //***************** I Basic **********************
            if (txtIBasic.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter I Basic Value!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtIBasic.Focus();
                return false;
            }
            if (Convert.ToInt16(txtIBasic.Text.Trim()) < 5 || Convert.ToInt16(txtIBasic.Text.Trim()) > 10)
            {
                MessageBox.Show("Please Enter I Basic Value between 5-10 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtIBasic.Focus();
                return false;
            }

            //***************** I max **********************
            if (txtIMax.Text.Trim().Length <= 0)
            {
                MessageBox.Show("Please Enter I max Value!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtIMax.Focus();
                return false;
            }
            if (Convert.ToInt16(txtIMax.Text.Trim()) < 30 || Convert.ToInt16(txtIMax.Text.Trim()) > 60)
            {
                MessageBox.Show("Please Enter I max Value between 30-60 only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtIMax.Focus();
                return false;
            }
            //******* Pulse mode duration *****vale range 1-20 updated on 18 Jan 2021: new Req.*************
            //if (txtPulseMode.Text.Trim().Length <= 0)
            //{
            //    MessageBox.Show("Please Enter Pulse mode duration!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            //    txtPulseMode.Focus();
            //    return false;
            //}
            //if (Convert.ToInt16(txtPulseMode.Text.Trim()) < 5 || Convert.ToInt16(txtPulseMode.Text.Trim()) > 10)
            if (Convert.ToInt16(txtPulseMode.Text.Trim()) < 1 || Convert.ToInt16(txtPulseMode.Text.Trim()) > 20)
            {
                MessageBox.Show("Please Enter Pulse mode duration Value between 1-20 min only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtPulseMode.Focus();
                return false;
            }
            //***************** Pulse mode limit **vale range 1-30 with 0 as disable value : updated on 18 Jan 2021: new Req.*************
            //if (txtPulseModeLimit.Text.Trim().Length < 0)
            //{
            //    MessageBox.Show("Please Enter Pulse mode limit!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            //    txtPulseModeLimit.Focus();
            //    return false;
            //}
            // if (Convert.ToInt16(txtPulseModeLimit.Text.Trim())!=0 && (Convert.ToInt16(txtPulseModeLimit.Text.Trim()) < 10 || Convert.ToInt16(txtPulseModeLimit.Text.Trim()) > 50))
            if (Convert.ToInt16(txtPulseModeLimit.Text.Trim()) < 0 || Convert.ToInt16(txtPulseModeLimit.Text.Trim()) > 30)
            {
                MessageBox.Show("Please Enter Pulse mode limit Value Between 0-30 min only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtPulseModeLimit.Focus();
                return false;
            }

            return true;
        
        }

        private bool IsValidConfigurations()
        {
           
            if (TVEConfigurations.Nodes["NodeTamperThreshold"].Checked)
            {
                if (!IsValidTamperThreshold()) return false;
            }
            if (TVEConfigurations.Nodes["NodeLoadLimit"].Checked)
            {
                if (!IsValidLoadLimit()) return false;
            
            }
            if (TVEConfigurations.Nodes["NodeTampPersist"].Checked)
            {
                if (!IsValidTamperPersist()) return false;

            }
            if (TVEConfigurations.Nodes["NodeDispConfig"].Checked)
            {
                if (!IsValidDisplayConfig()) return false;

            }
            if (TVEConfigurations.Nodes["NodeTamperConfig"].Checked)
            {
                if (!IsValidTamperConfig()) return false;

            }
            if (TVEConfigurations.Nodes["NodeLoadControl"].Checked)
            {
                if (!IsValidLoadControl())
                {
                    objLI.DisplayStatusMsg("Please Enter Valid Load Controls Value!", true);
                    MessageBox.Show("Please Enter Valid Load Controls Value!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return false;
                }
                 
            }
                  
            return true;
        }

        private string ReverseString(string Getstring)
        {
            string ReverseStr = string.Empty;
            for (int i = Getstring.Length - 1; i > -1; i--)
            {
                ReverseStr += Getstring[i];
            }
            return ReverseStr;
        
        }

        private string DecimaltoBinary(int num)
        {
            //int num = Convert.ToInt32(data); 
            int quot;
            string reminder = "";
            string BinVal = "";
            while (num >= 1)
            {
                quot = num / 2;
                reminder += (num % 2).ToString();
                num = quot;
            }
           return BinVal=ReverseString(reminder);
        
        }
      
       /// <summary>
       /// Tamper Configuration (0.0.96.2.141.255)
       /// 
       /*   Octet String of 10 Bytes
            Bytes	Description	Default
            Byte 1 Bit 0	Defraud PF - 0:0.866, 1:Unity	1:Unity
            Byte 1 Bit 1	Defraud Voltage - 0:230V, 1:240V	1:240V
            Byte 1 Bit 2	Charge at Pmax - 0:Disable, 1:Enable	1:Enable
            Byte 1 Bit 3	Enable ACPI - 0:Disable, 1:Enable	1:Enable
            Byte 1 Bit 4	Enable DCPI - 0:Disable, 1:Enable	1:Enable
            Byte 1 Bit 5	Enable ESD - 0:Disable, 1:Enable	1:Enable
            Byte 1 Bit 6	Enable Timer tamper - 0:Disable, 1:Enable	1:Enable
            Byte 1 Bit 7	Enable Variable Resistance - 0:Disable, 1:Enable	1:Enable
            Byte 2 Bit 0	Enable lag only Q1 method - 0:Disable, 1:Enable	0:Disable
            Byte 2 Bit 1	Enable 3rd Magnet Sensor - 0:Disable, 1:Enable	1:Enable
            Byte 2 Bit 2-7	Reserved	All bits as 0
            Byte 3	Reserved	Byte as 0
            Byte 4	Reserved	Byte as 0
            Byte 5	Reserved	Byte as 0
            Byte 6	I basic- 5 A or 10 A	10 Ampere
            Byte 7	I max- 30 A or 60 A	60 Ampere
            Byte 8	DC magnet Limit	Value as 5
            Byte 9	Pulse mode duration- 5 to 10min	10 min
            Byte 10	Pulse mode limit- 10 to 50 or 0 (for disabling feature	limit as 22
        */
       /// </summary>
       /// <returns></returns>
        private List<byte> GetTamperConfigByte()
        {


            List<byte> TamperConfigbyte = new List<byte>();

            string Byte1 = "";//start 1 bit
            if (cmbPF.Text.Length > 0)
                if (cmbPF.SelectedIndex == 1 ) Byte1 = "1" + Byte1;
                else Byte1 = "0" + Byte1;
              //  Byte1 = DecimaltoBinary(Convert.ToInt32(cmbPF.Text)) + Byte1;
            if (cmbVoltageSelection.Text.Length > 0)
                if (cmbVoltageSelection.SelectedIndex == 1) Byte1 = "1" + Byte1;
                else Byte1 = "0" + Byte1;
              //  Byte1 = DecimaltoBinary(Convert.ToInt32(cmbVoltageSelection.Text)) + Byte1;
            if (chkPMax.Checked) Byte1 = "1" + Byte1;
            else Byte1 = "0" + Byte1;
            if (chkACPI.Checked) Byte1 = "1" + Byte1;
            else Byte1 = "0" + Byte1;
            if (chkDCPI.Checked) Byte1 = "1" + Byte1;
            else Byte1 = "0" + Byte1;
            if (chkLowMains.Checked) Byte1 = "1" + Byte1;
            else Byte1 = "0" + Byte1;
            if (chkTimerTamper.Checked) Byte1 = "1" + Byte1;
            else Byte1 = "0" + Byte1;
            if (chkVariableResist.Checked) Byte1 = "1" + Byte1;
            else Byte1 = "0" + Byte1;
            Byte1 = (Convert.ToInt32(Byte1, 2)).ToString("X");
            TamperConfigbyte.Add(Convert.ToByte(Byte1, 16));
            //--------------------------Byte 2 Reserve byte---------------------------------
            // ******** In display byte 2 only bit 0-3 are used and other 4 bit are Reserved.

            string Byte2 = "";//start 1 bit
            if (chkLagonlyQ1.Checked) Byte2 = "1" + Byte2;
            else Byte2 = "0" + Byte2;

            if (chk3rdMgtSensor.Checked) Byte2 = "1" + Byte2;
            else Byte2 = "0" + Byte2;
            if (chkDefraudSnapshotatMagnetOcc.Checked) Byte2 = "1" + Byte2;
            else Byte2 = "0" + Byte2;
            if (chkDefraudSnapshotatMagnetRes.Checked) Byte2 = "1" + Byte2;
            else Byte2 = "0" + Byte2;
            Byte2 = (Convert.ToInt32(Byte2, 2)).ToString("X");
            TamperConfigbyte.Add(Convert.ToByte(Byte2, 16));
            
            //--------------------------Byte 3 Reserve byte---------------------------------
           
            TamperConfigbyte.Add(Convert.ToByte("0", 16));

            //--------------------------Byte 4 Reserve byte---------------------------------
          
            TamperConfigbyte.Add(Convert.ToByte("0", 16));
            //--------------------------Byte 5 Reserve byte---------------------------------
             TamperConfigbyte.Add(Convert.ToByte("0", 16));
            //--------------------------Byte 6---------------------------------
            if (txtIBasic.Text.Length > 0)
                TamperConfigbyte.Add(Convert.ToByte(txtIBasic.Text.Trim()));
            else
                TamperConfigbyte.Add(Convert.ToByte("0", 16));
            //--------------------------Byte 7---------------------------------
            if (txtIMax.Text.Length > 0)
                TamperConfigbyte.Add(Convert.ToByte(txtIMax.Text.Trim()));
            else
                TamperConfigbyte.Add(Convert.ToByte("0", 16));
            //--------------------------Byte 8---------------------------------
            if (txtDCMagnet.Text.Length > 0)
                TamperConfigbyte.Add(Convert.ToByte(txtDCMagnet.Text.Trim()));
            else
                TamperConfigbyte.Add(Convert.ToByte("0", 16));
            //--------------------------Byte 9---------------------------------
            if (txtPulseMode.Text.Length > 0)
                TamperConfigbyte.Add(Convert.ToByte(txtPulseMode.Text.Trim()));
            else
                TamperConfigbyte.Add(Convert.ToByte("0", 16));
            //--------------------------Byte 10---------------------------------
            if (txtPulseModeLimit.Text.Length > 0)
                TamperConfigbyte.Add(Convert.ToByte(txtPulseModeLimit.Text.Trim()));
            else
                TamperConfigbyte.Add(Convert.ToByte("0", 16));

            return TamperConfigbyte;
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
            chkDispClockError.Checked=false;
            chkDispEarthicon.Checked=false;
            chkDispReverceIcon.Checked=false;
            chkDispMagtIcon.Checked=false;
            chkDispSWicon.Checked=false;
            chkNDEnable.Checked=false;
            chkCaseOpen.Checked=false;
            chkLowMainsEnable.Checked=false;
            chkCommsRemove.Checked=false;
            chkCommsPresent.Checked=false;
            chkESDTamper.Checked=false;

            chkIcoMainBatteryLow.Checked = false;
            chkIcoRTCBatteryLow.Checked = false;


            chkHRMode.Checked=false;
            chkScrollLockMode.Checked=false;
            chkReverseMode.Checked=false;

            chkEnergyLeading.Checked=false;
            chkMDPBM.Checked=false;
            chkToggleCase.Checked=false;
            chkMDDate.Checked=false;
            chkMDASM.Checked=false;
            cmbPFDisplay.SelectedIndex=-1;
            cmbBillingPBM.SelectedIndex=-1;
            cmbMDDisplay.SelectedIndex=-1;
            txtLEDConfig.Text="";
            cmbASMBillingMonth.SelectedIndex=-1;
            cmbPBMEnergyDecimal.SelectedIndex=-1;
            cmbPBMenergyDigit.SelectedIndex=-1;
            cmbSMEnrgyDigit.SelectedIndex=-1;
            cmbASMEnergyDecimal.SelectedIndex=-1;
            chkLDSM.Checked=false;
            cmbLDSMLimit.SelectedIndex=-1;
            txtPBTimeout.Text="";
            txtASParameterDuration.Text="";
            txtASkwhDuration.Text="";
            txtReverseEnableTime.Text="";
            txtHREnableTime.Text="";
            txtDispTimeoutBattery.Text="";
            txtSLTimeout.Text="";
            txtHRTimeout.Text = "";
           
        }

        private void ResetTamperConfiguration()
        {
            cmbPF.SelectedIndex=-1;
            cmbVoltageSelection.SelectedIndex=-1;
            chkPMax.Checked = false;
            chkACPI.Checked=false;
            chkDCPI.Checked=false;
            chkLowMains.Checked=false;
            chkTimerTamper.Checked=false;
            chkVariableResist.Checked=false;
            txtIBasic.Text="";
            txtIMax.Text="";
            txtDCMagnet.Text="";
            txtPulseModeLimit.Text = "";
        }

        private void ResetTamperPersistence()
        {
            txtEOCC.Text = "";
            txtEarthRestoration.Text = "";
            txtRevOCC.Text = "";
            txtReverseRestoration.Text = "";
            txtPFailOCC.Text = "";
            txtPFailRestoration.Text = "";
            txtMagnetOCC.Text = "";
            txtMagnetRestoration.Text = "";
            txtSWTOCC.Text = "";
            txtSWTRestoration.Text = "";
            txtNDOCC.Text = "";
            txtNDRestoration.Text = "";
            txtCaseOpenOCC.Text = "";
            txtCaseOpenRes.Text = "";
        }

        private void ResetLoadControl()
        {
            cmbovercurrent.SelectedIndex=-1;
            cmboverload.SelectedIndex=-1;
            txttimeintervalbwRetry.Text="";
            txtMaxRetryinaCycle.Text="";
            txtthresoldRetryForNextConnect.Text="";
            txtmaxRetryCycleCount.Text="";
            txtRelayReconnectiontime.Text = "";
        }

        private void ResetTamperThreshold()
        {
            if(TVTamperThreshold.Nodes["NodeOverVoltagePersistence"].Checked)
            {
                txtOVOPersistence.Text="";
                txtOVRPersistence.Text="";
            }
            if(TVTamperThreshold.Nodes["NodeOverVoltageThreshold"].Checked)
            {
                txtOVOParam1.Text="";
                txtOVRParam1.Text="";
            }
            if(TVTamperThreshold.Nodes["NodeLowVoltagePersistence"].Checked)
            {
                txtLVOPersistence.Text="";
                txtLVRPersistence.Text="";
            }
            if(TVTamperThreshold.Nodes["NodeLowVoltageThreshold"].Checked)
            {
                txtLVOParam1.Text="";
                txtLVIbaseParam1.Text="";
                txtLVRParam1.Text="";
                txtLVRibasicParam1.Text="";
            }
            if(TVTamperThreshold.Nodes["NodeOverLoad"].Checked)
            {
                txtoloccptime.Text="";
                txtolresptime.Text="";
            }

            if(TVTamperThreshold.Nodes["NodeOverCurrentPersistence"].Checked)
            {
                txtOCOPersistence.Text="";
                txtOCRPersistence.Text="";
            }
            if(TVTamperThreshold.Nodes["NodeOverCurrentThreshold"].Checked)
            {
                txtOCOParam1.Text="";
                txtOCRParam1.Text="";
            }
            if(TVTamperThreshold.Nodes["NodeTemperatureRisePersistence"].Checked)
            {
                txtTempROCCPersistance.Text="";
                txtTempRRestorePersistance.Text="";
            }
            if(TVTamperThreshold.Nodes["NodeTemperatureRiseThreshold"].Checked)
            {
                txtTempROccParam1.Text="";
                txtTempRRestoreParam1.Text="";
            }
            if(TVTamperThreshold.Nodes["NodeCurrentReversalPersistence"].Checked)
            {
                txtCMOPersistence.Text="";
                txtCMRPersistence.Text="";
            }
            if (TVTamperThreshold.Nodes["NodeCurrentReversalThreshold"].Checked)
            {
                txtCMOParam1.Text="";
                txtCMRParam1.Text = "";
            }
                         
        }


        #endregion

        #region TamperConfiguration

        

        private bool WriteTamperConfig()
        {
            try
            {

                if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationValueAttribute, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationOBIS, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationClassID, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationDataType, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationDataLength, GetTamperConfigByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool ReadTamperConfig()
        {
            try
            {
                
                TextBox[] lstboxobject = new TextBox[] { };
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> displayPara = objdispara.GetDisplayParameterList();
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationOBIS, lstboxobject, "0", 1M, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationClassID, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationValueAttribute)) { return false; }
               DisplayTamperConfig(GlobalObjects.objSerialComm.ReceiveBuffer);
               return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }
              

        private void DisplayTamperConfig(byte[] receivedData)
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
                    string Byte0 = Convert.ToString(Convert.ToInt32(configByte[0], 16), 2);
                  //  while (Byte0.Length < 8) Byte0 = "0" + Byte0;
                      Byte0=Byte0.PadLeft(8,'0');
                    if (Byte0.Substring(7, 1) == "1") cmbPF.SelectedIndex = 1;
                    else cmbPF.SelectedIndex = 0;
                    if (Byte0.Substring(6, 1) == "1") cmbVoltageSelection.SelectedIndex = 1;
                    else cmbVoltageSelection.SelectedIndex = 0;
                    if (Byte0.Substring(5, 1) == "1") chkPMax.Checked = true;
                    else chkPMax.Checked = false;
                    if (Byte0.Substring(4, 1) == "1") chkACPI.Checked = true;
                    else chkACPI.Checked = false;
                    if (Byte0.Substring(3, 1) == "1") chkDCPI.Checked = true;
                    else chkDCPI.Checked = false;
                    if (Byte0.Substring(2, 1) == "1") chkLowMains.Checked = true;
                    else chkLowMains.Checked = false;
                    if (Byte0.Substring(1, 1) == "1") chkTimerTamper.Checked = true;
                    else chkTimerTamper.Checked = false;
                    if (Byte0.Substring(0, 1) == "1") chkVariableResist.Checked = true;
                    else chkVariableResist.Checked = false;                 
                    //------------------------Display Byte 2 ------------------------------------------
                    string Byte2 = Convert.ToString(Convert.ToInt32(configByte[1], 16), 2);
                    Byte2 = Byte2.PadLeft(8, '0');
                    if (Byte2.Substring(7, 1) == "1") chkLagonlyQ1.Checked = true;
                    else chkLagonlyQ1.Checked = false;
                    if (Byte2.Substring(6, 1) == "1") chk3rdMgtSensor.Checked = true;
                    else chk3rdMgtSensor.Checked = false;
                    if (Byte2.Substring(5, 1) == "1") chkDefraudSnapshotatMagnetOcc.Checked = true;
                    else chkDefraudSnapshotatMagnetOcc.Checked = false;
                    if (Byte2.Substring(4, 1) == "1") chkDefraudSnapshotatMagnetRes.Checked = true;
                    else chkDefraudSnapshotatMagnetRes.Checked = false;
                    
                    // ******** In display byte 2 only 0 bit is enable for Q1 and other 7 bit are Reserved.

                    //------------------------Display Byte 3 Reserved------------------------------------------
                    //------------------------Display Byte 4 Reserved------------------------------------------
                    //------------------------Display Byte 5 Reserved-----------------------------------------
                                     
                    //------------------------Display Byte 6-----------------------------------------
                    txtIBasic.Text = receivedData[0x19].ToString();
                    
                    //------------------------Display Byte 7-----------------------------------------
                    txtIMax.Text = receivedData[0x1A].ToString();
                   
                    //------------------------Display Byte 8-----------------------------------------
                    txtDCMagnet.Text = receivedData[0x1B].ToString();
                    
                    //------------------------Display Byte 9-----------------------------------------
                    txtPulseMode.Text = receivedData[0x1C].ToString();
                    //------------------------Display Byte 10-----------------------------------------
                    txtPulseModeLimit.Text = receivedData[0x1D].ToString();
              }

            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }

        }
         
     

        #endregion

        #region TamperPersistanceTime

     
 
        
        private bool  WriteTamperPersistanceTime()
        {
            try
            {
                //byte[] TamperPersistanceOBIS = new byte[] { 0x00, 0x00, 0x60, 0x01, 0x83, 0xFF };
                //if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceValueAttribute, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceOBIS, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceClassID, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceDataType, DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceDataLength, GetTamperPersistanceTimeByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return false;
               // else return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
          
        }

     
        private void txtPersistanceOverCurrent_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtPersistanceOverVoltage_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtPersistanceLowVoltage_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

          
        #endregion     

        #region Demand IP And Survey IP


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

        private bool WriteBillingDatetime()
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
 
        private void DisplayBillingDatetime(byte[] receivedData)
        {
             try
             {
                cmbBoxBillingDate.Text = Convert.ToInt32(receivedData[0x21]).ToString();
                cmbBoxBillingHour.Text = receivedData[0x18].ToString();
                cmbBoxBillingMinute.Text = receivedData[0x19].ToString();
             }
             catch (Exception)
             {
                 //MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                 return ;
             }  
        }

        #endregion

        #region LoadControl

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
                            cmboverload.SelectedIndex = Convert.ToInt32(myarra[(int)LOADCONTROLBIT.OverLoad]);
                            stractcount += 1;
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
        private List<byte> GetLoadControlByteByte()
        {
            List<byte> LCbyte = new List<byte>();

            BitArray myarra = new BitArray(32);
            int priority = 0;
            myarra[priority + (int)LOADCONTROLBIT.Over_Current] = (cmbovercurrent.SelectedIndex != 0);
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
             

        private void txtthresldPower_Leave(object sender, EventArgs e)
        {
           // TextValueDataFormatCheck(txtthresldPower, 30.000, 2.000, false);
        }

        private void txtthresoldOverCurrent_Leave(object sender, EventArgs e)
        {
           // TextValueDataFormatCheck(txtthresoldOverCurrent, 100, 15, false);
        }

        private void txtthresoldRetryForConnect_Leave(object sender, EventArgs e)
        {
            //TextValueDataFormatCheck(txttimeintervalbwRetry, 255, 5, false);
        }

        private void txtthresoldRetryForNextConnect_Leave(object sender, EventArgs e)
        {
            //TextValueDataFormatCheck(txtthresoldRetryForNextConnect, 255, 30, false);
        }
        private void txtMaxLockoutTime_Leave(object sender, EventArgs e)
        {
           // TextValueDataFormatCheck(txtMaxLockoutTime, 10, 3, false);
        }
        private void txtmaxRetryCycleCount_Leave(object sender, EventArgs e)
        {
            // TextValueDataFormatCheck(txtmaxRetryCycleCount, 90, 5, false);
        }
        private void txtthresldPower_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtthresoldOverCurrent_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtthresoldRetryForConnect_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtthresoldRetryForNextConnect_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }
        private void txtMaxLockoutTime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }
        private void txtmaxRetryCycleCount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

       

      
        private bool IsValidLoadControl()
        {
            int objint;
            if (!int.TryParse(txttimeintervalbwRetry.Text, out objint)) return false;
            if (!int.TryParse(txtthresoldRetryForNextConnect.Text, out objint)) return false;
            if (!int.TryParse(txtMaxRetryinaCycle.Text, out objint)) return false;
            if (!int.TryParse(txtmaxRetryCycleCount.Text, out objint)) return false;
            int MaxLockoutTime = Convert.ToInt32(txtMaxRetryinaCycle.Text);
            if (MaxLockoutTime <= 0 || MaxLockoutTime > 10) return false;
            int maxRetryCycleCount = Convert.ToInt32(txtmaxRetryCycleCount.Text);
            if (maxRetryCycleCount < 0 || maxRetryCycleCount > 20) return false;
            int maxinterval = Convert.ToInt32(txttimeintervalbwRetry.Text);
            if (maxinterval <= 0 || maxinterval > 10) return false;
            int threshholdretry = Convert.ToInt32(txtthresoldRetryForNextConnect.Text);
            if (threshholdretry < 15 || threshholdretry > 60) return false;
            int RelayTime = Convert.ToInt32(txtRelayReconnectiontime.Text);
            if (RelayTime < 10 || RelayTime > 20) return false;
            
            return true;
           
         
        }
        #endregion

        #region TOUPriceSlab
     

       
        private void txtRateRs1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtRateRs2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtRateRs3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtRateRs4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtRateRs5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtRateRs6_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }
              


        #endregion
        
        #region Resolution

        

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

        
        private List<byte> GetARMByte()
        {
             
            byte aresolutionByte = Convert.ToByte(cmbARMButton.SelectedIndex);

            List<byte> ResolutionByte = new List<byte>();
            ResolutionByte.Add(aresolutionByte);
            return ResolutionByte;

            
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
            //byte FSLUByte = Convert.ToByte(cmbFSModeLocking.SelectedIndex);
            //List<byte> FSMODEByte = new List<byte>();
            //FSMODEByte.Add(FSLUByte);
            //return FSMODEByte;
        }

        private bool ReadARM()
        {
            try
            {
               
                TextBox[] texboxobject = new TextBox[] {  };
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

        // DisplayRS485Details
        private void DisplayRS485Address(byte[] receivedData)
        {
            try
            {
                byte resolutionbyte = receivedData[20];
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

        #region SaveConfigurationFile

        private string GetConfigurationCommandValue(bool isAutosave)
        {
            string  CmdDemandIPData = "",
                    CmdSurveyIPData = "",
                    CmdBillingDateTimeData="",
                    CmdAutoScrollDisplay = "",
                    CmdPushButtonDisplay = "",
                    CmdHRDisplay = "",
                    CmdDisplayConfigData = "",
                    CmdLSObjectData = "",
                    CmdEventLogData = "",
                    CmdTamperThreshold = "",
                    CmdTamperConfigData = "",
                    CmdTamperPersistanceData = "",
                    CmdESWFData = "",
                    CmdLoadControlData = "",
                    CmdLoadLimitData = "",
                    CmdPaymentModeData = "",
                    CmdMeteringModeData = "",
                    CmdOpticalPortConfigData = "",
                    CmdRJPortConfigData = "",
                    CmdARMData = "",
                    CmdFSModeLockData = "";

            if (isAutosave || TVEConfigurations.Nodes["NodeDemandIP"].Checked) CmdDemandIPData = "\n" + "<DemandIP>," + GetDemandIPCommandValue() + ",</DemandIP>";

            if (isAutosave || TVEConfigurations.Nodes["NodeSurveyIP"].Checked) CmdSurveyIPData = "\n" + "<SurveyIP>," + GetSurveyIPCommandValue() + ",</SurveyIP>";

            if (isAutosave || TVEConfigurations.Nodes["NodeBillingSchedule"].Checked) CmdBillingDateTimeData = "\n" + "<BillingDateTime>," + GetBillingDateTimeCommandValue() + ",</BillingDateTime>";

            if (isAutosave || TVEConfigurations.Nodes["NodeAutoScroll"].Checked) CmdAutoScrollDisplay = "\n" + "<AutoScroll>," + GetAutoScrollCommandValue() + ",</AutoScroll>";

            if (isAutosave || TVEConfigurations.Nodes["NodePushButton"].Checked) CmdPushButtonDisplay = "\n" + "<PushButton>," + GetPushButtonCommandValue() + ",</PushButton>";

            if (isAutosave || TVEConfigurations.Nodes["NodeHRMode"].Checked) CmdHRDisplay = "\n" + "<DispHR>," + GetHRDisplayCommandValue() + ",</DispHR>";

            if (isAutosave || TVEConfigurations.Nodes["NodeDispConfig"].Checked) CmdDisplayConfigData = "\n" + "<DisplayConfig>," + GetDisplayConfigurationCommandValue() + ",</DisplayConfig>";

            if (isAutosave || TVEConfigurations.Nodes["NodeLoadProfileCObject"].Checked) CmdLSObjectData = "\n" + "<LSCaptureobject>," + GetLSObjectCommandValue() + ",</LSCaptureobject>";

            if (isAutosave || TVEConfigurations.Nodes["NodeEventLog"].Checked) CmdEventLogData = "\n" + "<EventLog>," + GetEventLogCommandValue() + ",</EventLog>";

            if (isAutosave || TVEConfigurations.Nodes["NodeTamperThreshold"].Checked)
            {
                for (int nodeCount = 0; nodeCount < TVTamperThreshold.Nodes.Count; nodeCount++)
                {
                    if (!TVTamperThreshold.Nodes[nodeCount].Checked) continue;
                    CmdTamperThreshold += "\n" + "<" + TVTamperThreshold.Nodes[nodeCount].Name + ">," + GetTamperThresholdCommandValue(nodeCount) + ",</" + TVTamperThreshold.Nodes[nodeCount].Name + ">";
                }
            }
            if (isAutosave || TVEConfigurations.Nodes["NodeTamperConfig"].Checked) CmdTamperConfigData = "\n" + "<TamperConfig>," + GetTamperConfigurationCommandValue() + ",</TamperConfig>";

            if (isAutosave || TVEConfigurations.Nodes["NodeTampPersist"].Checked) CmdTamperPersistanceData = "\n" + "<TamperPersistance>," + GetTamperPersistanceCommandValue() + ",</TamperPersistance>";

            if (isAutosave || TVEConfigurations.Nodes["NodeESWF"].Checked) CmdESWFData = "\n" + "<ESWFConfig>," + GetESWFCommandValue() + ",</ESWFConfig>";

            if (isAutosave || TVEConfigurations.Nodes["NodeLoadControl"].Checked) CmdLoadControlData = "\n" + "<LoadControl>," + GetLoadControlCommandValue() + ",</LoadControl>";

            if (isAutosave || TVEConfigurations.Nodes["NodeLoadLimit"].Checked) CmdLoadLimitData = "\n" + "<LoadLimitValuekW>," + GetLoadLimitCommandValue() + ",</LoadLimitValuekW>";

            if (isAutosave || TVEConfigurations.Nodes["NodePaymentMode"].Checked) CmdPaymentModeData = "\n" + "<PaymentMode>," + GetPaymentModeCommandValue() + ",</PaymentMode>";

            if (isAutosave || TVEConfigurations.Nodes["NodeMeteringMode"].Checked) CmdMeteringModeData = "\n" + "<MeteringMode>," + GetMeteringModeCommandValue() + ",</MeteringMode>";


             if (isAutosave || TVEConfigurations.Nodes["NodePortConfigurations"].Checked)
                {
                    if (isAutosave || chkopticalPortConfig.Checked) CmdOpticalPortConfigData = "\n" + "<OpticalPort>," + GetOpticalPortCommandValue() + ",</OpticalPort>";
                    if (isAutosave || chkRJPortConfig.Checked) CmdRJPortConfigData = "\n" + "<RJPort>," + GetRJPortCommandValue() + ",</RJPort>";
                }
             if (isAutosave || TVEConfigurations.Nodes["NodeARM"].Checked) CmdARMData = "\n" + "<ARMBUTTON>," + GetARMCommandValue() + ",</ARMBUTTON>";

             if (isAutosave || TVEConfigurations.Nodes["NodeFSLock"].Checked) CmdFSModeLockData = "\n" + "<FSModeLock>," + GetFSLockValue() + ",</FSModeLock>";
            
            
            string rettstr = CmdDemandIPData +
                    CmdSurveyIPData +
                    CmdBillingDateTimeData +
                    CmdPaymentModeData +
                    CmdMeteringModeData +
                    CmdAutoScrollDisplay +
                    CmdPushButtonDisplay +
                    CmdHRDisplay +
                    CmdDisplayConfigData +
                    CmdLSObjectData +
                    CmdEventLogData +
                    CmdTamperThreshold +
                    CmdTamperConfigData +
                    CmdTamperPersistanceData +
                    CmdESWFData +
                    CmdLoadControlData +
                    CmdLoadLimitData +
                    CmdOpticalPortConfigData +
                    CmdRJPortConfigData +
                    CmdARMData  + 
                    CmdFSModeLockData + "\n" + "</END>";

            return rettstr;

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
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayOBIS_Falcon2)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.AutoScrollDisplayDataStracture.AutoDisplayDataLength)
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
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayOBIS_Falcon2)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.PushButtonlDisplayDataStracture.PushButtonDisplayDataLength)
                + CmdPushButtonDisplay;
        }

        private string GetHRDisplayCommandValue()
        {
            string CmdHRDisplay = string.Empty;
            List<byte> HRDisplay = GetHRDisplayParaByte(lstDisplatHRSelected);
            int byteCnt = 0;
            while (byteCnt < HRDisplay.Count)
            {
                CmdHRDisplay += HRDisplay[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayHRDataStracture.DisplayHRClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayHRDataStracture.DisplayHROBIS_Falcon2)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayHRDataStracture.DisplayHRValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayHRDataStracture.DisplayHRDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayHRDataStracture.DisplayHRDataLength)
                + CmdHRDisplay;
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
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DisplayConfigurationDataStracture.DisplayConfigurationDataLength)
                + CmdDisplayConfigData);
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
        
        private string GetTamperThresholdCommandValue(int nodeCount)
        {
            string CmdTamperThresholData = string.Empty;
            List<byte> TamperThresholList = GetIndividualTamperThresholdBytes(nodeCount);
            int byteCnt = 0;
            while (byteCnt < TamperThresholList.Count)
            {
                CmdTamperThresholData += TamperThresholList[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
             
                return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdClassID)
                   + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdDataStracture.ThresholdOBIS_1phFalcon2[nodeCount])
                   + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdValueAttribute)
                   + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                   + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdDataType)
                   + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdDataLength1pH[nodeCount])
                   + CmdTamperThresholData);
            
        }

        private string GetTamperConfigurationCommandValue()
        {
            string CmdtamperConfigData = string.Empty;
            List<byte> TamperConfigData = GetTamperConfigByte();
            int byteCnt = 0;
            while (byteCnt < TamperConfigData.Count)
            {
                CmdtamperConfigData += TamperConfigData[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationDataLength)
                + CmdtamperConfigData);
        }

        private string GetTamperPersistanceCommandValue()
        {
            string CmdtamperpersisData = string.Empty;
            List<byte> TamperpersiData = GetTamperpersistConfigByte();
            int byteCnt = 0;
            while (byteCnt < TamperpersiData.Count)
            {
                CmdtamperpersisData += TamperpersiData[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TamperPersistanceDataStracture.TamperPersistanceDataLength)
                + CmdtamperpersisData);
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
                 + DLMSDataStracture.GetHexStringPatternByte(0x81)//---------If Len Byte >=0x80 then needs to add 0x81 as pre indicator byte
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.ESWFDataStracture.ESWFDataLength)
                + CmddisconmgtData);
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
            List<byte> PaymentModeList = GetPaymentModeBytes();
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

        private string GetARMCommandValue()
        {
            string CmdARMData = string.Empty;
            List<byte> ARMData = GetARMByte();
            int byteCnt = 0;
            while (byteCnt < ARMData.Count)
            {
                CmdARMData += ARMData[byteCnt].ToString("X").PadLeft(2, '0');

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

                  
       

        #endregion

        #region DisplayConfigurationData

        private bool DisplayConfigurationData(string ConfigData, int paraType)
        {
            try
            {
                int objint;
                decimal objdec;
                List<byte> paradata = new List<byte>();
                paradata = DLMSDataStracture.GetByteFromHexStringPattern(ConfigData).ToList();
                int prefixByte = 0;
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> displayPara = objdispara.DisplayParameters_1PHFalcon2();
                int valdataStart = 9;
                while (prefixByte++ < valdataStart) paradata.Insert(0, 0x00);
                switch (paraType)
                {
                   
                   case (int)DLMSDataStracture.DisplayConfigStruct.DemandIP:
                        DisplayIntegrationPeriod(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeDemandIP"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.SURVEYIP:
                        DisplaySurveyPeriod(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeSurveyIP"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.BillingDateTime:
                        DisplayBillingDatetime(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeBillingSchedule"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.AutoScroll:
                        DisplayPushnAutoScrollParameters(paradata.ToArray(), lstDisplatAutoSelected, displayPara);
                        TVEConfigurations.Nodes["NodeAutoScroll"].Checked = true;
                        lblDisplayParaTotalSelected.Text = "Total Selected:" + "\n          " + lstDisplatAutoSelected.Items.Count.ToString();    
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.PushButton:
                        DisplayPushnAutoScrollParameters(paradata.ToArray(), lstDisplayPushSelected, displayPara);
                        TVEConfigurations.Nodes["NodePushButton"].Checked = true;
                        lblDispPushTotal.Text = "Total Selected:" + "\n          " + lstDisplayPushSelected.Items.Count.ToString();    
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.DispHR:
                        DisplayHRParameters(paradata.ToArray(), lstDisplatHRSelected, objdispara.HRDisplayParameters_1PHFalcon2());
                        TVEConfigurations.Nodes["NodeHRMode"].Checked = true;
                        lblHRParaTotalSelected.Text = "Total Selected:" + "\n          " + lstDisplatHRSelected.Items.Count.ToString();    
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.DisplayConfig:
                        DisplayDisplayConfig(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeDispConfig"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.LSCaptureobject:
                        DisplayLSCaptureobject(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeLoadProfileCObject"].Checked = true;
                        break;
                  case (int)DLMSDataStracture.DisplayConfigStruct.EventLog:
                        DisplayEventLog(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeEventLog"].Checked = true;
                        break;

                  case (int)DLMSDataStracture.DisplayConfigStruct.THROverVoltagePersistence:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.OVERVOLTPERSISTENCE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeOverVoltagePersistence"].Checked = true;
                        break;
                  case (int)DLMSDataStracture.DisplayConfigStruct.THROverVoltageThreshold:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.OVERVOLTAGE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeOverVoltageThreshold"].Checked = true;
                        break;
                  case (int)DLMSDataStracture.DisplayConfigStruct.THRLowVoltagePersistence:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.LOWVOLTPERSISTENCE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeLowVoltagePersistence"].Checked = true;
                        break;
                  case (int)DLMSDataStracture.DisplayConfigStruct.THRLowVoltageThreshold:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.LOWVOLTAGE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeLowVoltageThreshold"].Checked = true;
                        break;
                  case (int)DLMSDataStracture.DisplayConfigStruct.THROverLoadPersistence:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.OVERLOAD);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeOverLoad"].Checked = true;
                        break;
                  case (int)DLMSDataStracture.DisplayConfigStruct.THROverCurrentPersistence:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.OVERCURRENTPERSISTENCE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeOverCurrentPersistence"].Checked = true;
                        break;
                  case (int)DLMSDataStracture.DisplayConfigStruct.THROverCurrentThreshold:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.OVERCURRENT);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeOverCurrentThreshold"].Checked = true;
                        break;
                  case (int)DLMSDataStracture.DisplayConfigStruct.THRTemperatureRisePersistence:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.TEMPRISEPERSISTENCE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeTemperatureRisePersistence"].Checked = true;
                        break;
                  case (int)DLMSDataStracture.DisplayConfigStruct.THRTemperatureRiseThreshold:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.TEMPRATURERISE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeTemperatureRiseThreshold"].Checked = true;
                        break;
                   case (int)DLMSDataStracture.DisplayConfigStruct.THRCurrentReversalPersistence:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.CURRENTMISMATCHPERSISTENCE);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeCurrentReversalPersistence"].Checked = true;
                        break;
                   case (int)DLMSDataStracture.DisplayConfigStruct.THRCurrentReversalThreshold:
                        DisplayTamperThreshold(paradata.ToArray(), (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.CURRENTMISMATCHTHRESHOLD);
                        TVEConfigurations.Nodes["NodeTamperThreshold"].Checked = true;
                        TVTamperThreshold.Nodes["NodeCurrentReversalThreshold"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.TamperConfig:
                         DisplayTamperConfig(paradata.ToArray());
                         TVEConfigurations.Nodes["NodeTamperConfig"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.TamperPersistance:
                        DisplayTamperPersistConfig(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeTampPersist"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.ESWFConfig:
                        DisplayESWFConfiguration(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeESWF"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.LoadControl:
                        DisplayLoadControl(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeLoadControl"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.LoadLimitValuekW:
                        DisplayLoadLimitConfiguration(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeLoadLimit"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.PaymentMode:
                        DisplayPaymentMode(paradata.ToArray());
                        TVEConfigurations.Nodes["NodePaymentMode"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.MeteringMode:
                        DisplayMeteringMode(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeMeteringMode"].Checked = true;
                        break;
                   case (int)DLMSDataStracture.DisplayConfigStruct.OpticalPort:
                        DisplayPortConfigOptical(paradata.ToArray());
                        TVEConfigurations.Nodes["NodePortConfigurations"].Checked = true;
                        chkopticalPortConfig.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.RJPort:
                        DisplayPortConfigRJ(paradata.ToArray());
                        TVEConfigurations.Nodes["NodePortConfigurations"].Checked = true;
                        chkRJPortConfig.Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.ARMBUTTON:
                        DisplayARMB(paradata.ToArray());
                        TVEConfigurations.Nodes["NodeARM"].Checked = true;
                        break;
                    case (int)DLMSDataStracture.DisplayConfigStruct.FSModeLock:
                       DisplayFSModeLocking (paradata.ToArray());
                      TVEConfigurations.Nodes["NodeFSLock"].Checked = true;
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
            //--------------cmbSMEnrgyDigit is disable as per FW team requierments------
            //if (chkHRMode.Checked) cmbSMEnrgyDigit.Enabled = true;
            //else { cmbSMEnrgyDigit.Enabled = false; cmbSMEnrgyDigit.Text = "10"; }
        }

            
        #endregion

        #region PortConfiguration
        private bool ReadPortConfiguration()
        {
            try
            {
                TextBox[] texboxobject = new TextBox[] { };
                if (chkopticalPortConfig.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationOPTICALOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationClassID, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationValueAttribute)) PBPCOticalPortLock.Image = App_1Phase.Properties.Resources.Cancel_View;
                    if (DisplayPortConfigOptical(GlobalObjects.objSerialComm.ReceiveBuffer)) PBPCOticalPortLock.Image = App_1Phase.Properties.Resources.Tick_View;
                    else PBPCOticalPortLock.Image = App_1Phase.Properties.Resources.Cancel_View;
                }
                if (chkRJPortConfig.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationRJOBIS, texboxobject, "0.00", 100M, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationClassID, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationValueAttribute)) PBPCRJPortLock.Image = App_1Phase.Properties.Resources.Cancel_View;
                    if (DisplayPortConfigRJ(GlobalObjects.objSerialComm.ReceiveBuffer)) PBPCRJPortLock.Image = App_1Phase.Properties.Resources.Tick_View;
                    else PBPCRJPortLock.Image = App_1Phase.Properties.Resources.Cancel_View;
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


        }

        private bool WritePortConfiguration()
        {
            try
            {
                int FailCount = 0;
                if (chkopticalPortConfig.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationValueAttribute, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationOPTICALOBIS, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationClassID, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationDataType, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationDataLength, GetPortConfigOpticalByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { PBPCOticalPortLock.Image = App_1Phase.Properties.Resources.Cancel_View; FailCount++; }
                    else { PBPCOticalPortLock.Image = App_1Phase.Properties.Resources.Tick_View; }
                }
                if (chkRJPortConfig.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationValueAttribute, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationRJOBIS, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationClassID, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationDataType, DLMSDataStracture.PortConfigurationDataStracture.PortConfigurationDataLength, GetPortConfigRJByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { PBPCRJPortLock.Image = App_1Phase.Properties.Resources.Cancel_View; FailCount++; }
                    else { PBPCRJPortLock.Image = App_1Phase.Properties.Resources.Tick_View; }
                }
                if (FailCount > 0) return false;
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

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

        private bool DisplayPortConfigRJ(byte[] receivedData)
        {
            try
            {
                if ((int)receivedData[19] <= 1) cmbRJPortConfig.SelectedIndex = (int)receivedData[19];
                else return false;
                return true;
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;

            }

        }

        #endregion

        #region ESWFConfiguration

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

        private List<byte> GetESWFConfigurationByte()
        {
            UInt16 uintret = 0x00;
            BitArray myarra = new BitArray(128);
            int priority = 0;

            myarra[priority + (int)ESWFBIT.R_Phase_Voltage_missing_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Y_Phase_Voltage_missing_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.B_Phase_Voltage_missing_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Over_Voltage_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Low_Voltage_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Voltage_unbalance_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Current_Reverse_Occurrence_Restoration_and_R_Phase_Current_reverse_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Y_Phase_Current_reverse_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.B_Phase_Current_reverse_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Current_unbalance_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Current_bypass_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Over_Current_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Very_Low_PF_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Earth_Loading_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Magnet_Tamper_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Neutral_Disturbance_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Meter_Cover_Open] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Relay_Disconnected_Relay_Connected] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Last_Gasp_Occurance] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.First_Breath_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Increment_in_billing_Counter_Manual_MRI_reset] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Current_Mis_match_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.High_Neutral_current_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Digital_Output_Operation] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Digital_Input_1_Set_Reset] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Digital_Input_2_Set_Reset] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Digital_Input_3_Set_Reset] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Digital_Input_4_Set_Reset] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Digital_Input_5_Set_Reset] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Temperature_Rise_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Over_Load_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Abnormal_frequency_Tamper_Occurance_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Single_Wire_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Plug_in_Communication_module_removal_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.R_Phase_Current_Open_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.Y_Phase_Current_Open_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);
            myarra[priority + (int)ESWFBIT.B_Phase_Current_Open_Occurrence_Restoration] = ISListCheckBoxItemChecked(uintret++, lstChkESWF);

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
            byte[] lsobjectData = new byte[recBytelen / 8];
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

        private void chkESWFALL_CheckedChanged(object sender, EventArgs e)
        {
            if (chkESWFALL.Checked) CheckUncheckListESWFAllItems(true);
            else CheckUncheckListESWFAllItems(false);
        }

        void CheckUncheckListESWFAllItems(bool chkStatus)
        {
            for (int listitemindex = 0; listitemindex < lstChkESWF.Items.Count; listitemindex++)
            {
                lstChkESWF.SetItemChecked(listitemindex, chkStatus);
            }
        }

        #endregion

        #region EventLog

        private bool ReadEventEnableDisable()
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

        private bool WriteEventEnableDisableLog()
        {
            try
            {

                List<byte> tampConfigByte = GetEventLogByte();
                if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationValueAttribute, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationOBIS_EventLogFalcon2, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationClassID, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationDataType_EventLog, (byte)(tampConfigByte.Count * 8), tampConfigByte, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;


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

            myarra[priority + (int)EVENTLOGBIT.Earth] = ISListCheckBoxItemChecked(uintret++, lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Reverse] = ISListCheckBoxItemChecked(uintret++, lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Over_Current] = ISListCheckBoxItemChecked(uintret++, lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Over_Load] = ISListCheckBoxItemChecked(uintret++, lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.ND] = ISListCheckBoxItemChecked(uintret++, lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Low_Voltage] = ISListCheckBoxItemChecked(uintret++, lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Over_Voltage] = ISListCheckBoxItemChecked(uintret++, lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Single_Wire] = ISListCheckBoxItemChecked(uintret++, lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Magnet] = ISListCheckBoxItemChecked(uintret++, lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.ESD] = ISListCheckBoxItemChecked(uintret++, lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Temperature] = ISListCheckBoxItemChecked(uintret++, lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Current_Mismatch] = ISListCheckBoxItemChecked(uintret++, lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Power_transition] = ISListCheckBoxItemChecked(uintret++, lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Comms_Removal] = ISListCheckBoxItemChecked(uintret++, lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Case_Open] = ISListCheckBoxItemChecked(uintret++, lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Magnetron] = ISListCheckBoxItemChecked(uintret++, lstChkEventLog);
            myarra[priority + (int)EVENTLOGBIT.Relay_Operation] = ISListCheckBoxItemChecked(uintret++, lstChkEventLog);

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


            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Earth]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Reverse]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Over_Current]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Over_Load]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.ND]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Low_Voltage]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Over_Voltage]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Single_Wire]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Magnet]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.ESD]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Temperature]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Current_Mismatch]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Power_transition]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Comms_Removal]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Case_Open]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Magnetron]);
            lstChkEventLog.SetItemChecked(dataindexByte++, myarra[(int)EVENTLOGBIT.Relay_Operation]);

        }

        void CheckUncheckListEventLogAllItems(bool chkStatus)
        {
            for (int listitemindex = 0; listitemindex < lstChkEventLog.Items.Count; listitemindex++)
            {
                lstChkEventLog.SetItemChecked(listitemindex, chkStatus);
            }
        }

        private void chkALLEventLog_CheckedChanged(object sender, EventArgs e)
        {
            if (chkALLEventLog.Checked) CheckUncheckListEventLogAllItems(true);
            else CheckUncheckListEventLogAllItems(false);
        }

        #endregion

        #region PaymentMode
        private bool ReadPaymentMode()
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                cmbPaymentMode.SelectedIndex = -1;
                objLI.DisplayStatusMsg("Reading Payment Mode...", false);
                Application.DoEvents();
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.PaymentOpertationDataStracture.PaymentModeOBIS, txtboxobject, "0", 1M, DLMSDataStracture.PaymentOpertationDataStracture.PaymentClassID, DLMSDataStracture.PaymentOpertationDataStracture.PaymentValueAttribute)) return false;
                DisplayPaymentMode(GlobalObjects.objSerialComm.ReceiveBuffer);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool WritePaymentMode()
        {
            try
            {
                objLI.DisplayStatusMsg("Writing Payment Mode...", false);
                Application.DoEvents();
                if (!objLI.WriteDataToMeter(DLMSDataStracture.PaymentOpertationDataStracture.PaymentValueAttribute, DLMSDataStracture.PaymentOpertationDataStracture.PaymentModeOBIS, DLMSDataStracture.PaymentOpertationDataStracture.PaymentClassID, DLMSDataStracture.PaymentOpertationDataStracture.PaymentModeDataType, DLMSDataStracture.PaymentOpertationDataStracture.PaymentModeDataLength, GetPaymentModeBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<byte> GetPaymentModeBytes()
        {
            List<byte> paymentModebyte = new List<byte>();
            paymentModebyte.Add((byte)cmbPaymentMode.SelectedIndex);
            return paymentModebyte;
        }

        private void DisplayPaymentMode(byte[] receivedData)
        {
            try
            {
                if ((int)receivedData[19] <= 1) cmbPaymentMode.SelectedIndex = (int)receivedData[19];
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }

        }
        #endregion

        #region TamperThreshold

        private bool ReadIndividualTamperThreshold()
        {

            for (int nodeCount = 0; nodeCount < TVTamperThreshold.Nodes.Count; nodeCount++)
            {
                if (!TVTamperThreshold.Nodes[nodeCount].Checked) continue;
                if (!ReadTamperThresholdbyobis(DLMSDataStracture.TamperThresholdDataStracture.ThresholdOBIS_1phFalcon2[nodeCount], nodeCount)) return false;
            }
            return true;

        }

        private bool WriteIndividualTamperThreshold()
        {
            for (int nodeCount = 0; nodeCount < TVTamperThreshold.Nodes.Count; nodeCount++)
            {
                if (!TVTamperThreshold.Nodes[nodeCount].Checked) continue;
                List<byte> databytes = GetIndividualTamperThresholdBytes(nodeCount);
                if (databytes == null) continue;
                if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdValueAttribute, DLMSDataStracture.TamperThresholdDataStracture.ThresholdOBIS_1phFalcon2[nodeCount], DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdClassID, DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdDataType, (byte)DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdDataLength1pH[nodeCount], databytes, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return false;

            }

            return true;
        }

        private List<byte> GetIndividualTamperThresholdBytes(int iparamtype)
        {

            List<byte> TamperThresholdBytes = new List<byte>();
            //TamperThresholdBytes.Add(DLMSDataStracture.TamperThresholdDataStracture.TamperThresholdDataType);
            byte temp = 0;
            int temp1 = 0;
            double dtemp = 0.0;

            switch (iparamtype)
            {

                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.OVERVOLTPERSISTENCE:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtOVOPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtOVRPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                 //   OCCURRENCE TIME
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

                    break;

                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.OVERVOLTAGE:
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtOVOParam1.Text, out temp) ? temp : (byte)0);                 //   RESTORATION TIME
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtOVRParam1.Text, out temp) ? temp : (byte)0);
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.LOWVOLTPERSISTENCE:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtLVOPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtLVRPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                 //   OCCURRENCE TIME
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

                    break;

                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.LOWVOLTAGE:

                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtLVOParam1.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtLVIbaseParam1.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtLVRParam1.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtLVRibasicParam1.Text, out temp) ? temp : (byte)0);
                    break;

                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.OVERLOAD:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtoloccptime.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtolresptime.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.OVERCURRENTPERSISTENCE:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtOCOPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtOCRPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                 //   OCCURRENCE TIME
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.OVERCURRENT:

                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtOCOParam1.Text, out temp) ? temp : (byte)0);                 //   RESTORATION TIME
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtOCRParam1.Text, out temp) ? temp : (byte)0);
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.TEMPRISEPERSISTENCE:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtTempROCCPersistance.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));

                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtTempRRestorePersistance.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));                 //   OCCURRENCE TIME
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.TEMPRATURERISE:
                    TamperThresholdBytes.Add(0x12);
                    dtemp = double.TryParse(txtTempROccParam1.Text, out dtemp) ? dtemp : 0;
                    temp1 = (int)(dtemp * 10);
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));
                    TamperThresholdBytes.Add(0x12);
                    dtemp = double.TryParse(txtTempRRestoreParam1.Text, out dtemp) ? dtemp : 0;
                    temp1 = (int)(dtemp * 10);
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.CURRENTMISMATCHPERSISTENCE:
                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtCMOPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   OCCURRENCE TIME

                    TamperThresholdBytes.Add(0x12);
                    temp1 = Int32.TryParse(txtCMRPersistence.Text, out temp1) ? temp1 : 0;
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 >> 8));
                    TamperThresholdBytes.Add(Convert.ToByte(temp1 & 0x00FF));                 //   RESTORATION TIME
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.CURRENTMISMATCHTHRESHOLD:
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtCMOParam1.Text, out temp) ? temp : (byte)0);
                    TamperThresholdBytes.Add(0x11);
                    TamperThresholdBytes.Add(byte.TryParse(txtCMRParam1.Text, out temp) ? temp : (byte)0);
                    break;
            };

            return TamperThresholdBytes;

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

        private void DisplayTamperThreshold(byte[] receivedData, int iparamindex)
        {

            int startDataindx = 18;
            string[] datavalue = new string[2];// DLMSDataStracture.DLMSDataFormator(receivedData, startDataindx, true);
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

            switch (iparamindex)
            {

                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.OVERVOLTPERSISTENCE:
                    if (dataVal.Count > 0) txtOVOPersistence.Text = dataVal[0];
                    if (dataVal.Count > 1) txtOVRPersistence.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.OVERVOLTAGE:
                    if (dataVal.Count > 0) txtOVOParam1.Text = dataVal[0];
                    if (dataVal.Count > 1) txtOVRParam1.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.LOWVOLTPERSISTENCE:
                    if (dataVal.Count > 0) txtLVOPersistence.Text = dataVal[0];
                    if (dataVal.Count > 1) txtLVRPersistence.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.LOWVOLTAGE:
                    if (dataVal.Count > 0) txtLVOParam1.Text = dataVal[0];
                    if (dataVal.Count > 1) txtLVIbaseParam1.Text = dataVal[1];
                    if (dataVal.Count > 2) txtLVRParam1.Text = dataVal[2];
                    if (dataVal.Count > 3) txtLVRibasicParam1.Text = dataVal[3];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.OVERLOAD:
                    if (dataVal.Count > 0) txtoloccptime.Text = dataVal[0];
                    if (dataVal.Count > 1) txtolresptime.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.OVERCURRENTPERSISTENCE:
                    if (dataVal.Count > 0) txtOCOPersistence.Text = dataVal[0];
                    if (dataVal.Count > 1) txtOCRPersistence.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.OVERCURRENT:
                    if (dataVal.Count > 0) txtOCOParam1.Text = dataVal[0];
                    if (dataVal.Count > 1) txtOCRParam1.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.TEMPRISEPERSISTENCE:
                    if (dataVal.Count > 0) txtTempROCCPersistance.Text = dataVal[0];
                    if (dataVal.Count > 1) txtTempRRestorePersistance.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.TEMPRATURERISE:
                    double Value1 = Convert.ToDouble(dataVal[0]) / 10;
                    double Value2 = Convert.ToDouble(dataVal[1]) / 10;
                    if (dataVal.Count > 0) txtTempROccParam1.Text = Value1.ToString("0.0");
                    if (dataVal.Count > 1) txtTempRRestoreParam1.Text = Value2.ToString("0.0");
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.CURRENTMISMATCHPERSISTENCE:
                    if (dataVal.Count > 0) txtCMOPersistence.Text = dataVal[0];
                    if (dataVal.Count > 1) txtCMRPersistence.Text = dataVal[1];
                    break;
                case (int)DLMSDataStracture.TAMPERTHRESHOLD1PH.CURRENTMISMATCHTHRESHOLD:
                    if (dataVal.Count > 0) txtCMOParam1.Text = dataVal[0];
                    if (dataVal.Count > 1) txtCMRParam1.Text = dataVal[1];
                    break;

            };
        }

        private void chkSelectAllTamperThreshold_CheckedChanged(object sender, EventArgs e)
        {
            foreach (TreeNode node in TVTamperThreshold.Nodes)
            {
                node.Checked = chkSelectAllTamperThreshold.Checked;

            }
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

        private void TVTamperThreshold_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string selectedNodeName = TVTamperThreshold.SelectedNode.Name;
            switch (selectedNodeName)
            {
                case "NodeOverVoltagePersistence":
                case "NodeOverVoltageThreshold":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabovthreshold"];
                    break;
                case "NodeLowVoltagePersistence":
                case "NodeLowVoltageThreshold":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tablvthreshold"];
                    break;
                case "NodeOverLoad":

                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabOLThreshold"];
                    break;
                case "NodeOverCurrentPersistence":
                case "NodeOverCurrentThreshold":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabOverCurrent"];
                    break;
                case "NodeTemperatureRisePersistence":
                case "NodeTemperatureRiseThreshold":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabTemprise"];
                    break;
                case "NodeCurrentReversalPersistence":
                case "NodeCurrentReversalThreshold":
                    this.tabControlThreshold.SelectedTab = tabControlThreshold.TabPages["tabCurrentMismatch"];
                    break;


            }
        }

        #endregion      

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {

        }

       
    }
}
