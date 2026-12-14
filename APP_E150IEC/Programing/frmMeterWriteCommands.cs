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
using Utilities;
using LicenseKeyGenerator;
namespace APP_1PhaseNonDLMS
{
    public partial class frmMeterWriteCommands : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        IECSerialComm objIECSerial = new IECSerialComm();
        IECLayerInterface objIECLI = new IECLayerInterface();
        IECCommonMethods objiecCmmmethod = new IECCommonMethods();
       
        string[] DayOfWeek = new string[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };

        public frmMeterWriteCommands()
        {
            InitializeComponent();           
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmMagneticFraud_Load(object sender, EventArgs e)
        {
            KeyGenerator objgenKey = new KeyGenerator();
            LicenseFileEntity objlicEnty = objgenKey.IsRegisteredApplication();
            List<bool[]> ProgrammBits = objlicEnty.AccessPermissionList;
            if (objlicEnty.FileError != null)
            {

                MessageBox.Show("Invalid Product Key !" + "\n" + objlicEnty.FileError, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }


            List<bool[]> permissionBitArrayList = objlicEnty.AccessPermissionList;
            if (permissionBitArrayList == null)
            {
                MessageBox.Show("Access Permission Not Granted!, Re-Registration May Required!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (permissionBitArrayList[(int)StaticConstantsCommon.ToolMainMenuList.Programming][4])
            {
                TreeViewExplorer.Nodes.Add("Meter ID");
                TreeViewExplorer.Nodes.Add("PCBA ID");
            }
            else
            {
                tabControlWriteCommand.TabPages.Remove(tabPageMeterID);
                tabControlWriteCommand.TabPages.Remove(tabPagePCBAID);
            }
            if (permissionBitArrayList[(int)StaticConstantsCommon.ToolMainMenuList.Programming][5]) TreeViewExplorer.Nodes.Add("Meter Password");
            else tabControlWriteCommand.TabPages.Remove(tabPageMeterPassword);

            if (permissionBitArrayList[(int)StaticConstantsCommon.ToolMainMenuList.Programming][2]) TreeViewExplorer.Nodes.Add("Meter RTC");
            else tabControlWriteCommand.TabPages.Remove(tabPageMeterRTC);

            if (permissionBitArrayList[(int)StaticConstantsCommon.ToolMainMenuList.Programming][7])
            {
                TreeViewExplorer.Nodes.Add("Reset Frauds");
                TreeViewExplorer.Nodes.Add("Reset Stored Value");
                TreeViewExplorer.Nodes.Add("Reset MD/Billing");
                TreeViewExplorer.Nodes.Add("Demand IP");
                TreeViewExplorer.Nodes.Add("Billing Date & Time");
            }
            else
            {
                tabControlWriteCommand.TabPages.Remove(tabPageResetFrauds);
                tabControlWriteCommand.TabPages.Remove(tabPageResetStoredValue);
                tabControlWriteCommand.TabPages.Remove(tabPageResetMDBilling);
                tabControlWriteCommand.TabPages.Remove(tabPageSetDemandID);
                tabControlWriteCommand.TabPages.Remove(tabPageSetBillingDateTime);
            }
            if (permissionBitArrayList[(int)StaticConstantsCommon.ToolMainMenuList.Programming][9]) TreeViewExplorer.Nodes.Add("Manufacturing Data");
            else tabControlWriteCommand.TabPages.Remove(tabPageWriteManufacturingdata);

            if (permissionBitArrayList[(int)StaticConstantsCommon.ToolMainMenuList.Programming][8]) TreeViewExplorer.Nodes.Add("Software Lock");
            else tabControlWriteCommand.TabPages.Remove(tabPageSoftwareLocks);

            if (permissionBitArrayList[(int)StaticConstantsCommon.ToolMainMenuList.Programming][3]) TreeViewExplorer.Nodes.Add("Magnet Calibration");
            else tabControlWriteCommand.TabPages.Remove(tabPageMagnetCalibration);

            rdInterval15.Checked = true;
            //--------------------Set Billing Date & Time-------------------
            rdAutoBilling.Checked = true;
            rdProgBilling.Checked = false;
            cmbBillDate.SelectedIndex = 0;
            cmbBillHour.SelectedIndex = 0;
            cmbBillMin.SelectedIndex = 0;
            rd_everyMonth.Checked = true;
            rd_EvenMonth.Checked = false;
            rd_oddMonth.Checked = false;
            //----------------------Write Manufacturing Data----------------
            cmb_MeterType.SelectedIndex = 0;
            cmb_Ib.SelectedIndex = 0;
            cmb_Imax.SelectedIndex = 0;
            cmb_Vref.SelectedIndex = 0;
            txt_MfgDate.Text = string.Format("{0:dd}", System.DateTime.Now) + "/" + string.Format("{0:MM}", System.DateTime.Now) + "/" + string.Format("{0:yy}", System.DateTime.Now) + "  " + string.Format("{0:HH}", System.DateTime.Now) + ":" + string.Format("{0:mm}", System.DateTime.Now);

            cmbSoftwareLocktypeSelection.SelectedIndex = 0;
            if (TreeViewExplorer.Nodes.Count <= 0) { lblWrite.Enabled = false; lblRead.Enabled = false; }

        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void lblRead_Click(object sender, EventArgs e)
        {
            objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();
            List<string> getCommandByte = new List<string>();
            string readresponse = "";
            try
            {
                tabControlWriteCommand.Enabled = false;
                TreeViewExplorer.Enabled = false;
                this.Cursor = Cursors.WaitCursor;
                if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return;
                switch (TreeViewExplorer.SelectedNode.Text)
                {

                    case "Meter ID":
                        txtMeterSerialNo.Text = "";
                        readresponse = objIECLI.ReadDataBuffer("MeterID_RCommand");
                        if (readresponse.IndexOf("Error") < 0) DisplaySerialID(readresponse, txtMeterSerialNo);
                        break;
                    case "PCBA ID":
                        txtPCBSNo.Text = "";
                        readresponse = objIECLI.ReadDataBuffer("PCBAID_RCommand");
                        if (readresponse.IndexOf("Error") < 0) DisplaySerialID(readresponse, txtPCBSNo);
                        break;
                    case "Meter Password":
                        txtPCBSNo.Text = "";
                        readresponse = objIECLI.ReadDataBuffer("MeterPassword_RCommand");
                        if (readresponse.IndexOf("Error") < 0) DisplaySerialID(readresponse, txtMeterPassword);
                        break;
                    case "Meter RTC":
                        readresponse = objIECLI.ReadDataBuffer("MeterRTC_RCommand");
                        if (readresponse.IndexOf("Error") < 0) DisplayMeterRTC(readresponse);
                        break;
                    case "Demand IP":
                        readresponse = objIECLI.ReadDataBuffer("DemandIP_RCommand");
                        if (readresponse.IndexOf("Error") < 0) DisplayDIPSP(readresponse);
                        break;
                    case "Billing Date & Time":
                        readresponse = objIECLI.ReadDataBuffer("BillingDateTime_RCommand");
                        if (readresponse.IndexOf("Error") < 0) DisplayBillingType(readresponse);
                        break;
                    case "Manufacturing Data":
                        readresponse = objIECLI.ReadDataBuffer("ManufacturingData_RCommand");
                        if (readresponse.IndexOf("Error") < 0) DisplayManufacturingDetails(readresponse);
                        break;
                    case "Software Lock":
                        readresponse = objIECLI.ReadDataBuffer("SoftwareLock_RCommand");
                        if (readresponse.IndexOf("Error") < 0) DisplaySoftwareLock(readresponse);
                        break;
                 
                }


                if (readresponse.IndexOf("Error") >= 0)
                {
                    MessageBox.Show("Meter Response :" + readresponse, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    objIECLI.DisplayStatusMsg("Invalid Meter Response !", true);
                    return;
                }
                objIECLI.DisplayStatusMsg("Command Executed !", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objIECLI.IECAssociationDisconnect();
                tabControlWriteCommand.Enabled = true;
                TreeViewExplorer.Enabled = true;
                this.Cursor = Cursors.Default;
            }

        }

        private void lblWrite_Click(object sender, EventArgs e)
        {         
            objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();  
            List<string> getCommandByte = new List<string>();
            string[] configurationWriteList;
            string Writeresponse = "";
            if (!IsValidSettings()) return;
            try
            {
                tabControlWriteCommand.Enabled = false;
                TreeViewExplorer.Enabled = false;
                this.Cursor = Cursors.WaitCursor;
                if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return;
                switch (TreeViewExplorer.SelectedNode.Text)
                {
                    case "Meter ID":
                        while (txtMeterSerialNo.Text.Length < 16) txtMeterSerialNo.Text += " ";
                        getCommandByte = objiecCmmmethod.GetCommandList(objIECSerial.StrToHexForSerial(txtMeterSerialNo.Text.PadRight(16,' ')), false);
                        configurationWriteList = new string[] { "MeterID_WCommand" };
                        Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                        break;
                    case "PCBA ID":
                        while (txtPCBSNo.Text.Length < 10) txtPCBSNo.Text += " ";
                        getCommandByte = objiecCmmmethod.GetCommandList(objIECSerial.StrToHexForSerial(txtPCBSNo.Text.PadRight(10, ' ')), false);
                        configurationWriteList = new string[] { "PCBAID_WCommand" };
                        Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                        break;
                    case "Meter Password":
                        getCommandByte = objiecCmmmethod.GetCommandList(objIECSerial.StrToHexForSerial(txtMeterPassword.Text.PadRight(8, ' ')), false);
                        configurationWriteList = new string[] { "MeterPassword_WCommand" };
                        Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                        break;
                    case "Meter RTC":
                        getCommandByte = objiecCmmmethod.GetCommandList(GetSystemRtc(), false);
                        configurationWriteList = new string[] { "MeterRTC_WCommand" };
                        Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                        break;
                    case "Reset Frauds":
                        getCommandByte = objiecCmmmethod.GetCommandList(GetResetFraudsBytes(), false);
                        configurationWriteList = new string[] { "ResetFrauds_WCommand" };
                        Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                        break;
                    case "Reset Stored Value":
                        getCommandByte = objiecCmmmethod.GetCommandList(GetResetsStoredValueBytes(), false);
                        configurationWriteList = new string[] { "ResetStoredValue_WCommand" };
                        Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                        break;
                    case "Reset MD/Billing":
                        getCommandByte = new List<string> { "30.30" };
                        configurationWriteList = new string[] { "ResetMD_Billing_WCommand" };
                        Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                        break;
                    case "Demand IP":
                        getCommandByte = objiecCmmmethod.GetCommandList(GetDemandIPConfigurationBytes(), false);
                        configurationWriteList = new string[] { "SetDemandIP_WCommand" };
                        Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                        break;
                    case "Billing Date & Time":
                        getCommandByte = objiecCmmmethod.GetCommandList(GetBillingDateTimeBytes(), false);
                        configurationWriteList = new string[] { "SetBillingDateTime_WCommand" };
                        Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                        break;
                    case "Manufacturing Data":
                        txt_MfgDate.Text = string.Format("{0:dd}", System.DateTime.Now) + "/" + string.Format("{0:MM}", System.DateTime.Now) + "/" + string.Format("{0:yy}", System.DateTime.Now) + "  " + string.Format("{0:HH}", System.DateTime.Now) + ":" + string.Format("{0:mm}", System.DateTime.Now);
                        getCommandByte = objiecCmmmethod.GetCommandList(GetManufacturingDataBytes(), false);
                        if (chk_WriteMfgDate.Checked) configurationWriteList = new string[] { "ManufacturingDate_WCommand" };
                        else configurationWriteList = new string[] { "ManufacturingData_WCommand" }; 
                        Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                        break;
                    case "Software Lock":
                        getCommandByte = objiecCmmmethod.GetCommandList(GetSoftwareLockBytes(), false);
                        configurationWriteList = new string[] { "SoftwareLock_WCommand" };
                        Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                        break;
                    case "Magnet Calibration":
                        getCommandByte = new List<string> { "30.31" };
                        configurationWriteList = new string[] { "MagnetCalibration_WCommand" };
                        Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                        break;
                }
               
                if (Writeresponse.IndexOf("Error") >= 0) 
                {
                    string tempresp = Writeresponse.Substring(Writeresponse.IndexOf(":") + 2);
                    if (tempresp.Length == 1) MessageBox.Show("Meter Response :0x" + Convert.ToInt32(Convert.ToChar(tempresp)).ToString("X"), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else MessageBox.Show( "Meter Response :" + Writeresponse, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    objIECLI.DisplayStatusMsg("Invalid Meter Response !", true); 
                    return; 
                }
                objIECLI.DisplayStatusMsg("Command Executed !", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objIECLI.IECAssociationDisconnect();
                tabControlWriteCommand.Enabled = true;
                TreeViewExplorer.Enabled = true;
                this.Cursor = Cursors.Default;
               
            }         
        
        }

        private bool IsValidSettings()
        {
            switch (TreeViewExplorer.SelectedNode.Text)
            {
                case "Reset Frauds":
                    Control.ControlCollection objselectedOption = this.grpResetFraud.Controls;
                    foreach (Control C in objselectedOption) if (((CheckBox)C).Checked) { return true; } 
                    break;
                case "Reset Stored Value":
                    Control.ControlCollection objselectedOptionStoredVal = this.grpResetStoredValue.Controls;
                    foreach (Control C in objselectedOptionStoredVal) if (((CheckBox)C).Checked) { return true; } 
                    break;                
                case "Demand IP":                    
                    if (rdInterval15.Checked || rdInterval30.Checked || rdInterval60.Checked) return true;
                     break;
                case "Billing Date & Time":                    
                     if (rdAutoBilling.Checked || rdProgBilling.Checked) return true;
                     break;
                default:
                     return true;
            }
            MessageBox.Show("Please Select atleast one option for selected Parameter !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
            return false;
        }

        private void TreeViewExplorer_AfterSelect(object sender, TreeViewEventArgs e)
        {
            lblRead.Enabled = true;
            switch (TreeViewExplorer.SelectedNode.Text)
            {
               case "Meter ID":
                    this.tabControlWriteCommand.SelectedTab = tabPageMeterID;
                    break;
                case "PCBA ID":
                    this.tabControlWriteCommand.SelectedTab = tabPagePCBAID;
                    break;
                case "Meter Password":
                    this.tabControlWriteCommand.SelectedTab = tabPageMeterPassword;
                    break;
                case "Meter RTC":
                    this.tabControlWriteCommand.SelectedTab = tabPageMeterRTC;
                    rdAutoRTC.Checked = true;
                    rdManualRTC.Checked = false;
                    dtpicMeterRTC.Value = DateTime.Now;
                    break;
                case "Reset Frauds":
                    this.tabControlWriteCommand.SelectedTab = tabPageResetFrauds;
                    lblRead.Enabled = false;
                    break;
                case "Reset Stored Value":
                    this.tabControlWriteCommand.SelectedTab = tabPageResetStoredValue;
                    lblRead.Enabled = false;
                    break;
                case "Reset MD/Billing":
                    this.tabControlWriteCommand.SelectedTab = tabPageResetMDBilling;
                    lblRead.Enabled = false;
                    break;
                case "Demand IP":
                    this.tabControlWriteCommand.SelectedTab = tabPageSetDemandID;
                    cmbStoredMDValues.SelectedIndex = 11;
                    //lblRead.Enabled = false;
                    break;
                case "Billing Date & Time":
                    this.tabControlWriteCommand.SelectedTab = tabPageSetBillingDateTime;
                    //lblRead.Enabled = false;
                    break;
                case "Manufacturing Data":
                    this.tabControlWriteCommand.SelectedTab = tabPageWriteManufacturingdata;
                    break;
                case "Software Lock":
                    this.tabControlWriteCommand.SelectedTab = tabPageSoftwareLocks;
                    break;
                case "Magnet Calibration":
                    this.tabControlWriteCommand.SelectedTab = tabPageMagnetCalibration;
                    lblRead.Enabled = false;
                    break;
                                  
            }
        }

        #region MeterRTC

        public string GetSystemRtc()
        {

            int weekdayindex = 0;
            string sysrtc = string.Empty;
            string strrtc = string.Empty;
            DateTime DTPdatetime;
            DTPdatetime = dtpicMeterRTC.Value;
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
            string WeekDay = dtpicMeterRTC.Value.DayOfWeek.ToString();
            while (DayOfWeek[weekdayindex] != WeekDay) { weekdayindex++; }
            sysrtc += "30" + ((weekdayindex + 30).ToString());
            return sysrtc;
        }

        private void timerRTC_Tick(object sender, EventArgs e)
        {
            dtpicMeterRTC.Value = DateTime.Now;
        }

        private void rdManualRTC_CheckedChanged(object sender, EventArgs e)
        {
            timerRTC.Enabled = false;
            dtpicMeterRTC.Enabled = true;
        }

        private void rdAutoRTC_CheckedChanged(object sender, EventArgs e)
        {
            timerRTC.Enabled = true;
            dtpicMeterRTC.Enabled = false;
        }


        #endregion
             
        #region ResetFraudandStoredValue

        private void chk_ResetFraudsAll_CheckedChanged(object sender, EventArgs e)
        {
            Control.ControlCollection objselectedOption = this.grpResetFraud.Controls;
            foreach (Control C in objselectedOption)
            {
                try
                {
                    ((CheckBox)C).Checked = chk_ResetFraudsAll.Checked;
                }
                catch (Exception)
                {
                }
            }
        }

        private void chkResetStoredValueALL_CheckedChanged(object sender, EventArgs e)
        {
            Control.ControlCollection objselectedOption = this.grpResetStoredValue.Controls;
            foreach (Control C in objselectedOption)
            {
                try
                {
                    ((CheckBox)C).Checked = chkResetStoredValueALL.Checked;
                }
                catch (Exception)
                {
                }
            }
        }

        private string GetResetFraudsBytes()
        {
            try
            {
                string CmdResponse = "";
                if (chk_TransLog.Checked == true) CmdResponse = CmdResponse + "1";
                else CmdResponse = CmdResponse + "0";
                if (chk_Casetamper.Checked == true) CmdResponse = CmdResponse + "1";
                else CmdResponse = CmdResponse + "0";
                if (chk_NeuDisturb.Checked == true) CmdResponse = CmdResponse + "1";
                else CmdResponse = CmdResponse + "0";
                if (chk_SingleWire.Checked == true) CmdResponse = CmdResponse + "1";
                else CmdResponse = CmdResponse + "0";
                if (chk_powerFail.Checked == true) CmdResponse = CmdResponse + "1";
                else CmdResponse = CmdResponse + "0";
                if (chk_magnetfraud.Checked == true) CmdResponse = CmdResponse + "1";
                else CmdResponse = CmdResponse + "0";
                if (chk_earthfraud.Checked == true) CmdResponse = CmdResponse + "1";
                else CmdResponse = CmdResponse + "0";
                if (chk_reversefraud.Checked == true) CmdResponse = CmdResponse + "1";
                else CmdResponse = CmdResponse + "0";
                CmdResponse = Convert.ToInt32(CmdResponse, 2).ToString();
                CmdResponse = Convert.ToInt32(CmdResponse).ToString("X");
                while (CmdResponse.Length < 2) CmdResponse = "0" + CmdResponse;
                return objIECSerial.StrToHexCmd(CmdResponse);
            }
            catch (Exception)
            {
                return "";
            }
        }

        private string GetResetsStoredValueBytes()
        {
            try
            {
                string response = "";
                if (chk_StoredValue.Checked == true) response = "1" + response;
                else response = "0" + response;
                if (chkLoadSurvey.Checked == true) response = "1" + response;
                else response = "0" + response;
                if (chk_DailyProfile.Checked == true) response = "1" + response;
                else response = "0" + response;
                if (chkresetlobatt.Checked == true) response = "1" + response;
                else response = "0" + response;
                while (response.Length < 8) { response = "0" + response; }
                response = Convert.ToInt32(response, 2).ToString();
                response = Convert.ToInt32(response).ToString("X");
                while (response.Length < 2) response = "0" + response;
                return objIECSerial.StrToHexCmd(response);
            }
            catch (Exception)
            {
                return "";
            }
        }

        #endregion

        private string GetDemandIPConfigurationBytes()
        {
            try
            {
                string mdData = "";
                mdData = (Convert.ToInt16(cmbStoredMDValues.Text)).ToString("X");
                mdData = Convert.ToString(Convert.ToInt32(mdData, 16), 2);
                while (mdData.Length < 4) { mdData = "0" + mdData; }

                if (rdInterval15.Checked == true) { mdData = "00" + mdData; }
                else if (rdInterval30.Checked == true) { mdData = "10" + mdData; }
                else if (rdInterval60.Checked == true) { mdData = "11" + mdData; }
                mdData = "00" + mdData;
                mdData = objIECSerial.BinarytoHex(mdData);
                return mdData;
            }
            catch (Exception)
            {
                return "";
            }
        }

        public string GetBillingDateTimeBytes()
        {
            try
            {
               
                string data1 = "00000";
                if (rdAutoBilling.Checked) { data1 = "0" + data1; }
                else if (rdProgBilling.Checked) { data1 = "1" + data1; }
               
                if (rd_EvenMonth.Checked) data1 = "00" + data1; //0
                else if (rd_oddMonth.Checked) data1 = "01" + data1; //1
                else if (rd_everyMonth.Checked) data1 = "10" + data1; //2
               

                data1 = data1.PadLeft(8,'0');
                data1 = objIECSerial.BinarytoHex(data1);

                string data2 = (Convert.ToInt32(cmbBillDate.Text)).ToString("X");
                data2 = data2.PadLeft(2, '0');
                data2 = objIECSerial.StrToHexCmd(data2);

                string data3 = (Convert.ToInt32(cmbBillHour.Text)).ToString("X");
                data3 = data3.PadLeft(2, '0');
                data3 = objIECSerial.StrToHexCmd(data3);

                string data4 = (Convert.ToInt32(cmbBillMin.Text)).ToString("X");
                data4 = data4.PadLeft(2, '0');
                data4 = objIECSerial.StrToHexCmd(data4);

               
                return data1 + data2 + data3 + data4;
            }
            catch (Exception)
            {
                return "";
            }
        }

        private void rdAutoBilling_CheckedChanged(object sender, EventArgs e)
        {
            if (rdAutoBilling.Checked) pnProgrammableBilling.Enabled = false;
            else pnProgrammableBilling.Enabled = true;
        }

        private void rdProgBilling_CheckedChanged(object sender, EventArgs e)
        {
            if (rdProgBilling.Checked) pnProgrammableBilling.Enabled = true;
            else pnProgrammableBilling.Enabled = false;
        }

        private void chk_WriteMfgDate_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_WriteMfgDate.Checked)
            {
                cmb_MeterType.Enabled = false;
                cmb_Ib.Enabled = false;
                cmb_Imax.Enabled = false;
                cmb_Vref.Enabled = false;
            }
            else
            {
                cmb_MeterType.Enabled = true;
                cmb_Ib.Enabled = true;
                cmb_Imax.Enabled = true;
                cmb_Vref.Enabled = true;
            }
        }

        private string GetManufacturingDataBytes()
        {
            string meterDetailsCommand = string.Empty;
            string mType = string.Empty;
            if (cmb_MeterType.SelectedIndex == 0) mType = "01";
            else mType = "02";
            meterDetailsCommand = objIECSerial.StrToHexCmd(mType);

            int mIB = 0;
            if (cmb_Ib.SelectedIndex == 0) mIB = 05;
            else if (cmb_Ib.SelectedIndex == 1) mIB = 10;
            else mIB = 05;
            string meterIb = objIECSerial.StrToHexCmd(mIB.ToString("X"));
            while (meterIb.Length < 4) meterIb = "30" + meterIb;
            meterDetailsCommand += meterIb;

            int mImax = Convert.ToInt16(cmb_Imax.Text.Trim());
            string meterImax = objIECSerial.StrToHexCmd(mImax.ToString("X"));
            while (meterImax.Length < 4) meterImax = "30" + meterImax;
            meterDetailsCommand += meterImax;

            int mVref = 0;
            if (cmb_Vref.SelectedIndex == 0) mVref = 230;
            else if (cmb_Vref.SelectedIndex == 1) mVref = 240;
            else mVref = 230;
            meterDetailsCommand += objIECSerial.StrToHexCmd(mVref.ToString("X"));


            string MfgDate = GetManufacturingTimestamp();
            if (chk_WriteMfgDate.Checked) meterDetailsCommand = ""; //For Writing Mfg Date only
            meterDetailsCommand += objIECSerial.StrToHexCmd(MfgDate);

            if (!chk_WriteMfgDate.Checked) meterDetailsCommand += objIECSerial.StrToHexCmd("00");//Dummy Byte

            return meterDetailsCommand;

        }

        private string GetManufacturingTimestamp()
        {
            string data = txt_MfgDate.Text;
            data = data.Replace("/", "");
            data = data.Replace(":", "");
            data = data.Replace("  ", "");

            string getYear = Convert.ToInt32(data.Substring(4, 2)).ToString("X");
            if (getYear.Length < 2) { getYear = "0" + getYear; }

            string getMonth = Convert.ToString(Convert.ToInt32(data.Substring(2, 2), 10), 2);
            while (getMonth.Length < 8) { getMonth = "0" + getMonth; }
            getMonth = "0" + getMonth.Substring(1);
            getMonth = Convert.ToInt32(getMonth, 2).ToString("X");
            if (getMonth.Length < 2) { getMonth = "0" + getMonth; }
            getMonth = getMonth + getYear;


            string getDate = Convert.ToString(Convert.ToInt32(data.Substring(0, 2), 10), 2);
            while (getDate.Length < 8) { getDate = "0" + getDate; }
            getDate = getDate.Substring(3);

            string gethrs = Convert.ToString(Convert.ToInt32(data.Substring(6, 2), 10), 2);
            while (gethrs.Length < 8) { gethrs = "0" + gethrs; }
            gethrs = gethrs.Substring(3);

            string getmin = Convert.ToString(Convert.ToInt32(data.Substring(8, 2), 10), 2);
            while (getmin.Length < 8) { getmin = "0" + getmin; }
            getmin = getmin.Substring(2);

            string tmpdttime = getDate + gethrs + getmin;
            string dt1 = Convert.ToInt32(tmpdttime, 2).ToString("X");
            while (dt1.Length < 4) dt1 = "0" + dt1;
            string getDateTime = getMonth + dt1.Substring(2, 2) + dt1.Substring(0, 2);
            return getDateTime;

        }

        private void cmbSoftwareLocktypeSelection_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool lockStatus=false;
            if (cmbSoftwareLocktypeSelection.SelectedIndex < 3) lockStatus = true;
            Control.ControlCollection objselectedOption = this.grpSoftwareLocks.Controls;
            foreach (Control C in objselectedOption)
            {
                try
                {
                    ((CheckBox)C).Checked = lockStatus;
                }
                catch (Exception)
                {
                }
            }
            if (cmbSoftwareLocktypeSelection.SelectedIndex == 1) chkLockTables.Checked = false;
            if (cmbSoftwareLocktypeSelection.SelectedIndex == 2) { chkLockTables.Checked = false; chkLockdisplay.Checked = false; }
           
        }

        private string GetSoftwareLockBytes()
        {
            try
            {
                string CmdResponse = "";
                if (chkLockGeneral.Checked == true) CmdResponse = "1" + CmdResponse;
                else CmdResponse = "0" + CmdResponse;
                if (chkLockdisplay.Checked == true) CmdResponse = "1" + CmdResponse;
                else CmdResponse = "0" + CmdResponse;
                if (chkLockReadout.Checked == true) CmdResponse = "1" + CmdResponse;
                else CmdResponse = "0" + CmdResponse;
                if (chkLockCaliberation.Checked == true) CmdResponse = "1" + CmdResponse;
                else CmdResponse = "0" + CmdResponse;
                if (chkLockMeterID.Checked == true) CmdResponse = "1" + CmdResponse;
                else CmdResponse = "0" + CmdResponse;
                if (chkLockRegister.Checked == true) CmdResponse = "1" + CmdResponse;
                else CmdResponse = "0" + CmdResponse;
                if (chkLockTables.Checked == true) CmdResponse = "1" + CmdResponse;
                else CmdResponse = "0" + CmdResponse;
                if (chkLockTamper.Checked == true) CmdResponse = "1" + CmdResponse;
                else CmdResponse = "0" + CmdResponse;
                CmdResponse = Convert.ToInt32(CmdResponse, 2).ToString();
                CmdResponse = Convert.ToInt32(CmdResponse).ToString("X");
                while (CmdResponse.Length < 2) CmdResponse = "0" + CmdResponse;
                return objIECSerial.StrToHexCmd(CmdResponse);
            }
            catch (Exception)
            {
                return "";
            }
        }

        private void DisplaySerialID(string CmdResponse, TextBox txtid)
        {
            CmdResponse = objiecCmmmethod.GetMattachedRecords(CmdResponse);              
            CmdResponse =objIECSerial.GetASCII(CmdResponse);                 
            txtid.Text = CmdResponse;                                       
            Application.DoEvents();
             
        }

        private void DisplayMeterRTC(string CmdResponse)
        {
            string RTCRead = objiecCmmmethod.GetMattachedRecords(CmdResponse);            
            RTCRead = RTCRead.Substring(6, 2) + "/" + RTCRead.Substring(8, 2) + "/" + RTCRead.Substring(10, 2) + "  " + RTCRead.Substring(4, 2) + ":" + RTCRead.Substring(2, 2) + ":" + RTCRead.Substring(0, 2) + "  " + DayOfWeek[Convert.ToInt16(RTCRead.Substring(12, 2))].Substring(0, 3);
            dGVReadRTC.Rows.Add();
            dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colSNo"].Value = dGVReadRTC.RowCount;
            dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colRTC"].Value = RTCRead;
        }

        private void DisplayDIPSP(string mdData)
        {
            try
            {
                if (mdData.Length > 2)
                {
                    string binaryval = Convert.ToString(Convert.ToInt32(mdData.Substring(mdData.IndexOf("(") + 1, 2), 16), 2);//convert to binary
                    while (binaryval.Length < 8) { binaryval = "0" + binaryval; }
                     
                    if (binaryval.Substring(2, 2) == "00")  rdInterval15.Checked = true;
                    else if (binaryval.Substring(2, 2) == "10") rdInterval30.Checked = true;
                    else if (binaryval.Substring(2, 2) == "11") rdInterval60.Checked = true;
                    else MessageBox.Show("Data Display Error/ Unknown Value Received !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                    //string stVal = Convert.ToString(Convert.ToInt32(binaryval.Substring(4, 4), 2), 16);
                    //cmbStoredMDValues.Text = Convert.ToInt32(stVal, 16).ToString();
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void DisplayBillingType(string data)
        {
            try
            {
                if (data.Length > 2)
                {
                    //first byte 
                    string wishListData = "";
                    //wishListData = data.Substring(data.IndexOf("(") + 1, 32);
                    wishListData = data.Substring(data.IndexOf("(") + 1, 12); //User Story 478249. Billing Type generic 6 byte data 
                    string binaryval = Convert.ToString(Convert.ToInt32(wishListData.Substring(0, 2), 16), 2);
                    while (binaryval.Length < 8)
                    {
                        binaryval = "0" + binaryval;
                    }

                    // Scroll Mode, Reverse Mode

                    if (binaryval.Substring(5, 1) == "1")
                    {
                        //chkScrollMode.Checked = true; scr_en_cb.Enabled = true;
                    }
                    else
                    {
                        //chkScrollMode.Checked = false; scr_en_cb.Enabled = false;
                    }
                    if (binaryval.Substring(4, 1) == "1")
                    {
                        //chkReverseMode.Checked = true; cmb_RevEnabled.Enabled = true;
                    }
                    else
                    {
                        //chkReverseMode.Checked = false; cmb_RevEnabled.Enabled = false;
                    }
                    //
                    //Billing Mode
                    if (binaryval.Substring(3, 1) == "1")
                    {
                        //signon_cb.Checked = true;
                    }
                    else
                    {
                        //signon_cb.Checked = false;
                    }
                    if (binaryval.Substring(2, 1) == "1")
                    {
                        rdProgBilling.Checked = true;
                       
                    }
                    else
                    {
                        rdAutoBilling.Checked = true;
                    }

                    //bill Cycle
                    string billcycle = binaryval.Substring(0, 2);
                    billcycle = Convert.ToInt32(billcycle, 2).ToString();
                    if (billcycle == "0")
                    {
                        rd_EvenMonth.Checked = true;
                    }
                    else if (billcycle == "1")
                    {
                        rd_oddMonth.Checked = true;
                    }
                    else
                    {
                        rd_everyMonth.Checked = true;
                    }
                    //second byte

                    string billDate = (Convert.ToInt32(wishListData.Substring(2, 2), 16)).ToString();
                    while (billDate.Length < 2)
                    {
                        billDate = "0" + billDate;
                    }
                    cmbBillDate.Text = billDate;

                    //third byte
                    string billHour = (Convert.ToInt32(wishListData.Substring(4, 2), 16)).ToString();
                    while (billHour.Length < 2)
                    {
                        billHour = "0" + billHour;
                    }
                    cmbBillHour.Text = billHour;

                    //forth byte
                    string billMin = (Convert.ToInt32(wishListData.Substring(6, 2), 16)).ToString();
                    while (billMin.Length < 2)
                    {
                        billMin = "0" + billMin;
                    }
                    cmbBillMin.Text = billMin;

                     
                  
                }
            }
            catch (Exception)
            {

            }
        }

        private void DisplayManufacturingDetails(string CmdResponse)
        {
            try
            {
                string GetDetails = objiecCmmmethod.GetMattachedRecords(CmdResponse); 
                int charCount = 0;
                string decimal_Value = objIECSerial.HexToDecimalConversion(GetDetails.Substring(charCount, 2));
                if (decimal_Value == "1") cmb_MeterType.SelectedIndex = 0;
                else cmb_MeterType.SelectedIndex = 1;

                charCount += 2;
                decimal_Value = objIECSerial.HexToDecimalConversion(GetDetails.Substring(charCount, 2));
                if (decimal_Value == "5") cmb_Ib.SelectedIndex = 0;
                else cmb_Ib.SelectedIndex = 1;

                charCount += 2;
                decimal_Value = objIECSerial.HexToDecimalConversion(GetDetails.Substring(charCount, 2));
                cmb_Imax.Text = decimal_Value;

                charCount += 2;
                decimal_Value = objIECSerial.HexToDecimalConversion((GetDetails.Substring(charCount, 2)));
                if (decimal_Value == "230") cmb_Vref.SelectedIndex = 0;
                else cmb_Vref.SelectedIndex = 1;

                charCount += 2;

                string mfgDT = GetTimestamp(GetDetails.Substring(charCount, 8));

                txt_MfgDate.Text = mfgDT;


            }
            catch (Exception)
            {
                MessageBox.Show("Data Display Error!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);

            }

        }

        private void DisplaySoftwareLock(string strGetValue)
        {
            try
            {
                string CmdResponse = objiecCmmmethod.GetMattachedRecords(strGetValue);                 
                CmdResponse = Convert.ToString(Convert.ToInt32(CmdResponse,16), 2);
                while (CmdResponse.Length < 8) CmdResponse = "0" + CmdResponse;
                if (CmdResponse.Substring(7, 1) == "1") chkLockGeneral.Checked = true;
                else chkLockGeneral.Checked = false;
                if (CmdResponse.Substring(6, 1) == "1") chkLockdisplay.Checked = true;
                else chkLockdisplay.Checked = false;
                if (CmdResponse.Substring(5, 1) == "1") chkLockReadout.Checked = true;
                else chkLockReadout.Checked = false;
                if (CmdResponse.Substring(4, 1) == "1") chkLockCaliberation.Checked = true;
                else chkLockCaliberation.Checked = false;
                if (CmdResponse.Substring(3, 1) == "1") chkLockMeterID.Checked = true;
                else chkLockMeterID.Checked = false;
                if (CmdResponse.Substring(2, 1) == "1") chkLockRegister.Checked = true;
                else chkLockRegister.Checked = false;
                if (CmdResponse.Substring(1, 1) == "1") chkLockTables.Checked = true;
                else chkLockTables.Checked = false;
                if (CmdResponse.Substring(0, 1) == "1") chkLockTamper.Checked = true;
                else chkLockTamper.Checked = false;
                 
            }
            catch (Exception)
            {
                 
            }
        }

        private string GetTimestamp(string data)
        {
            string getMonth = Convert.ToString(Convert.ToInt32(data.Substring(0, 2), 16), 2);
            string year = Convert.ToString(Convert.ToInt32(data.Substring(2, 2), 16));
            if (year.Length < 2) { year = "0" + year; }
            while (getMonth.Length < 8) { getMonth = "0" + getMonth; }
            getMonth = "0" + getMonth.Substring(1);
            getMonth = Convert.ToInt32(getMonth, 2).ToString();
            if (getMonth.Length < 2) { getMonth = "0" + getMonth; }
            getMonth += "/" + year;
            string time1 = Convert.ToString(Convert.ToInt32(data.Substring(6, 2), 16), 2);
            string time2 = Convert.ToString(Convert.ToInt32(data.Substring(4, 2), 16), 2);
            while (time1.Length < 8) { time1 = "0" + time1; }
            while (time2.Length < 8) { time2 = "0" + time2; }


            string timeDate = time1 + time2;
            string day = timeDate.Substring(0, 5);
            while (day.Length < 8) { day = "0" + day; }
            string tempDay = Convert.ToInt32(day, 2).ToString();
            if (tempDay.Length < 2) { tempDay = "0" + tempDay; }
            getMonth = tempDay + "/" + getMonth; ;// Convert.ToString(Convert.ToInt32(time.Substring(0, 5), 16), 2) + "-" + date;

            string hour = timeDate.Substring(5, 5);
            while (hour.Length < 8) { hour = "0" + hour; }
            string min = timeDate.Substring(10, 6);
            while (min.Length < 8) { min = "0" + min; }
            string tempHour = Convert.ToInt32(hour, 2).ToString();
            if (tempHour.Length < 2) { tempHour = "0" + tempHour; }
            string tempMin = Convert.ToInt32(min, 2).ToString();
            if (tempMin.Length < 2) { tempMin = "0" + tempMin; }
            timeDate = tempHour + ":" + tempMin;

            return getMonth + "  " + timeDate;
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtMeterSerialNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetterOrDigit(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtPCBSNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetterOrDigit(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtMeterPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetterOrDigit(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        
    }
}
