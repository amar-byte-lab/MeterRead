using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Threading;
using System.Collections;
using ApplicationInterface;
using SerialCommunication;
namespace APP_1PhaseNonDLMS
{
    public partial class frmMeterCalibration : Form
    {
        CalibrationConstants objcalconstant = new CalibrationConstants();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        IECSerialComm objIECSerial = new IECSerialComm();
        IECLayerInterface objIECLI = new IECLayerInterface();
        IECCommonMethods objiecCmmmethod = new IECCommonMethods();
        public int CaliPhaseFlg = 0;
        public int CaliNeutralFlg = 0;     
  
        public frmMeterCalibration()
        {
            InitializeComponent();
            
        }

        private void frmCalibrationDetails_Load(object sender, EventArgs e)
        {
            chkNeutralCalib.Checked = false;
            chkPhaseCalib.Checked = false;
            chkVoltageCalib.Checked = false;
            chkAll.Checked = false;
            cmbPmax.SelectedIndex = 1;
            cmbCommandType.SelectedIndex=0;
            rd530.Checked = true;
            rd1060.Checked = false;
            Option_Neutral.Enabled = false;
            Option_NeutralCurrent.Enabled = false;
            option_Phase.Enabled = false;
            Option_Phasecurrent.Enabled = false;
            Option_voltage.Enabled = false;
            btnread.Enabled = false;
            btncalculate.Enabled = false;
            btncalibrate.Enabled = false;
            btnReset.Enabled = false;
            grpParameters.Enabled = true;
            stslblmsg.Text = "";
            RadioButton[] rdBtn = new RadioButton[] { Option_voltage, Option_Phasecurrent, Option_NeutralCurrent, option_Phase, Option_Neutral };
            int count = 0;
            for (count = 0; count <= 4; count++) { rdBtn[count].Checked = false; }
            TextBox[] txtBox = new TextBox[] { txt_calvoltage, txt_calPC, txt_calNC, txt_calPhase, txt_calNeutral };
            for (count = 0; count <= 4; count++) { txtBox[count].Text = ""; }
            txt_Voltage.Text = "000";
            txt_phaseCurrent.Text = "00.00";
            txt_NeutralCurrent.Text = "00.00";
            txt_Phase.Text = "+00.00";
            txt_Neutral.Text = "+00.00";
        }

        private void btnread_Click(object sender, EventArgs e)
        {
            if (!Option_voltage.Checked && !Option_Phasecurrent.Checked && !Option_NeutralCurrent.Checked)
            {
                MessageBox.Show("Select Atleast One Option from Voltage & Current Cofficient Read options !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();
                return;
            }
            txt_Voltage.ForeColor = Color.Black;
            txt_phaseCurrent.ForeColor = Color.Black;
            txt_NeutralCurrent.ForeColor = Color.Black;
            grpCalibrationAll.Enabled = false;
            objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();
            string readresponse = "";
            try
            {

                this.Cursor = Cursors.WaitCursor;
                if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return;
                if (Option_voltage.Checked)
                {
                    readresponse = objIECLI.ReadDataBuffer("VoltageCofficient_RCommand");
                    if (readresponse.IndexOf("Error") < 0) DisplayReadCalibrationCofficient(txt_Voltage, readresponse, 100);
                }
                else if (Option_Phasecurrent.Checked)
                {
                    readresponse = objIECLI.ReadDataBuffer("PhaseCurrentCofficient_RCommand");
                    if (readresponse.IndexOf("Error") < 0) DisplayReadCalibrationCofficient(txt_phaseCurrent, readresponse, 1000);
                }
                else if (Option_NeutralCurrent.Checked)
                {
                    readresponse = objIECLI.ReadDataBuffer("NeutralCurrentCofficient_RCommand");
                    if (readresponse.IndexOf("Error") < 0) DisplayReadCalibrationCofficient(txt_NeutralCurrent, readresponse, 1000);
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
                grpCalibrationAll.Enabled = true;
                btnread.Enabled = true;
                btncalibrate.Enabled = true;
                if (Option_voltage.Checked == true) btncalibrate.Enabled = false;
                btnReset.Enabled = true;
                btnReadPmax.Enabled = true;
                cmdWrite.Enabled = true;
                this.Cursor = Cursors.Default;
            }

            //ReadCalibration();
        }

        private void btncalculate_Click(object sender, EventArgs e)
        {

            ClearCalFact();
            if (!CheckSelection("Please Select Parameter(s) For Calibration")) { return; }

            if (Option_voltage.Checked) txt_calvoltage.Text = objcalconstant.CalVoltageFactor(txt_Voltage.Text);
            else txt_calvoltage.Text = "";

            if (Option_Phasecurrent.Checked) txt_calPC.Text = objcalconstant.CalPhaseCurrent(txt_phaseCurrent.Text);
            else txt_calPC.Text = "";

            if (Option_NeutralCurrent.Checked) txt_calNC.Text = objcalconstant.CalNeutralCurrent(txt_NeutralCurrent.Text);
            else txt_calNC.Text = "";

            if (option_Phase.Checked && CaliPhaseFlg == 0) txt_calPhase.Text = objcalconstant.CalPhaseEnergy(txt_Phase.Text);
            else txt_calPhase.Text = "";

            if (option_Phase.Checked && CaliPhaseFlg == 1) txt_calPhase.Text = objcalconstant.CalPhasePhase(txt_Phase.Text);


            if (Option_Neutral.Checked && CaliNeutralFlg == 0) txt_calNeutral.Text = objcalconstant.CalNeutralEnergy(txt_Neutral.Text);
            else txt_calNeutral.Text = "";
            if (Option_Neutral.Checked && CaliNeutralFlg == 1) txt_calNeutral.Text = objcalconstant.CalNeuLR(txt_Neutral.Text);
            if (Option_Neutral.Checked && CaliNeutralFlg == 2) txt_calNeutral.Text = objcalconstant.CalNeuPhase(txt_Neutral.Text);

        }

        private void cmdWrite_Click(object sender, EventArgs e)
        {
            if (cmbCommandType.SelectedIndex < 0)
            {
                MessageBox.Show("Select Atleast One Option from Reset options !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();
                return;
            }
            objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();
            List<string> getCommandByte = new List<string>();
            string[] configurationWriteList = new string[1];
            string Writeresponse = "";
            try
            {

                this.Cursor = Cursors.WaitCursor;
                if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return;


                if (cmbCommandType.SelectedIndex ==0)
                {
                    getCommandByte = objiecCmmmethod.GetCommandList(GetPmaxByte(), false);
                    configurationWriteList = new string[] { "Pmax_WCommand" };
                }
                else if (cmbCommandType.SelectedIndex == 1)
                {
                    getCommandByte = objiecCmmmethod.GetCommandList(GetMagnetThresholdByte(), false);
                    configurationWriteList = new string[] { "MagnetThreshold_WCommand" };
                }
                else if (cmbCommandType.SelectedIndex == 2)
                {
                    if (MessageBox.Show("User Input Temperature Value is : " + tb_temperature.Text + "\n" + "Do You Want to Continue ??", "DLMS-PT", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) { tb_temperature.Focus(); return; }
                    string readresponse = objIECLI.ReadDataBuffer("Tempreture_VIM_RCommand");
                    
                    if (readresponse.IndexOf("Error") < 0)
                    {
                        string temTeperte=GetTemperatureByte(readresponse);
                        if(temTeperte.Length <=0)return;
                        getCommandByte = objiecCmmmethod.GetCommandList(temTeperte, false);
                    }
                    configurationWriteList = new string[] { "Tempreture_VIM_WCommand" };
                }
                else if (cmbCommandType.SelectedIndex == 3)
                {
                    if (MessageBox.Show("User Input Temperature Value is : " + tb_temperature.Text + "\n" + "Do You Want to Continue ??", "DLMS-PT", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) { tb_temperature.Focus(); return; }
                    string readresponse = objIECLI.ReadDataBuffer("Tempreture_EVI_RCommand");
                    if (readresponse.IndexOf("Error") < 0)
                    {
                        string temTeperte = GetTemperatureByte(readresponse);
                        if (temTeperte.Length <= 0) return;
                        getCommandByte = objiecCmmmethod.GetCommandList(temTeperte, false);
                    }
                    configurationWriteList = new string[] { "Tempreture_EVI_WCommand" };
                }
                else return;

                Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                if (Writeresponse.IndexOf("Error") >= 0 || getCommandByte == null)
                {
                    MessageBox.Show("Meter Response :" + Writeresponse, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    objIECLI.DisplayStatusMsg("Invalid Meter Response/Unable To Create Command !", true);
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

                this.Cursor = Cursors.Default;

            }


        }

        private void btncalibrate_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                btncalculate_Click(this, e);

                string strcmd = "", strcmd_1 = "";
                string CalFactorCmd = string.Empty;
                string CalCmdType = string.Empty;
                if (!IsValidateCali()) return;
                if (Option_voltage.Checked)
                {
                    if (Convert.ToDecimal(txt_Voltage.Text) < (Convert.ToInt32(objcalconstant.Ref_Voltage) - 10) || Convert.ToDecimal(txt_Voltage.Text) > (Convert.ToInt32(objcalconstant.Ref_Voltage) + 10))
                    {
                        MessageBox.Show("Voltage Should be in Range of +10 or -10 of " + objcalconstant.Ref_Voltage + "Volt", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                        txt_Voltage.Focus();
                        return;
                    }
                    long calFactor = Convert.ToInt32(txt_calvoltage.Text);
                    strcmd = calFactor.ToString("X");
                    while (strcmd.Length < 8) strcmd = "0" + strcmd;
                    strcmd = strcmd.Substring(strcmd.Length - 8, 8);
                    strcmd = objIECSerial.StrToHexCmd(strcmd);
                    CalFactorCmd = strcmd;
                    CalCmdType = "VoltageCofficient_WCommand";

                }
                if (Option_Phasecurrent.Checked)
                {
                    if ((Convert.ToDecimal(txt_phaseCurrent.Text)) < 8 || (Convert.ToDecimal(txt_phaseCurrent.Text)) > 12)
                    {
                        MessageBox.Show("Phase Current Should be in Range of +2 or -2 of 10Amp", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                        txt_phaseCurrent.Focus();
                        return;
                    }
                    long calFactor = Convert.ToInt32(txt_calPC.Text);
                    strcmd = calFactor.ToString("X");
                    while (strcmd.Length < 8) strcmd = "0" + strcmd;
                    strcmd = strcmd.Substring(strcmd.Length - 8, 8);
                    strcmd = objIECSerial.StrToHexCmd(strcmd);
                    CalFactorCmd = strcmd;
                    CalCmdType = "PhasCurrentCofficient_WCommand";

                }
                if (Option_NeutralCurrent.Checked)
                {
                    if ((Convert.ToDecimal(txt_NeutralCurrent.Text)) < 8 || (Convert.ToDecimal(txt_NeutralCurrent.Text)) > 12)
                    {
                        MessageBox.Show("Neutral Current Should be in Range of +2 or -2 of 10Amp", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                        txt_NeutralCurrent.Focus();
                        return;
                    }
                    long calFactor = Convert.ToInt32(txt_calNC.Text);
                    strcmd = calFactor.ToString("X");
                    while (strcmd.Length < 8) strcmd = "0" + strcmd;
                    strcmd = strcmd.Substring(strcmd.Length - 8, 8);
                    strcmd = objIECSerial.StrToHexCmd(strcmd);
                    CalFactorCmd = strcmd;
                    CalCmdType = "NeutralCurrentCofficient_WCommand";

                }
                //Phase
                if (option_Phase.Checked && CaliPhaseFlg == 0)
                {
                    if ((Convert.ToDecimal(txt_Phase.Text)) < -20 || (Convert.ToDecimal(txt_Phase.Text)) > 20)
                    {
                        MessageBox.Show("Phase Error Should be in Range of -20% To +20%", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                        txt_Phase.Focus();
                        return;
                    }


                    long calFactor = 23000;
                    strcmd = calFactor.ToString("X");
                    while (strcmd.Length < 4) strcmd = "0" + strcmd;
                    strcmd = strcmd.Substring(strcmd.Length - 4, 4);
                    strcmd = objIECSerial.StrToHexCmd(strcmd);

                    strcmd_1 = strcmd.Substring(strcmd.Length - 4, 4);
                    strcmd_1 = strcmd_1 + strcmd.Substring(strcmd.Length - 8, 4);

                    CalFactorCmd = strcmd_1;
                    calFactor = 10000;
                    strcmd = calFactor.ToString("X");
                    while (strcmd.Length < 4) strcmd = "0" + strcmd;
                    strcmd = strcmd.Substring(strcmd.Length - 4, 4);
                    strcmd = objIECSerial.StrToHexCmd(strcmd);


                    strcmd_1 = strcmd.Substring(strcmd.Length - 4, 4);
                    strcmd_1 = strcmd_1 + strcmd.Substring(strcmd.Length - 8, 4);
                    CalFactorCmd = CalFactorCmd + strcmd_1;

                    calFactor = 230000;
                    strcmd = calFactor.ToString("X");
                    while (strcmd.Length < 8) strcmd = "0" + strcmd;
                    strcmd = strcmd.Substring(strcmd.Length - 8, 8);
                    strcmd = objIECSerial.StrToHexCmd(strcmd);

                    strcmd_1 = strcmd.Substring(strcmd.Length - 4, 4);
                    strcmd_1 = strcmd_1 + strcmd.Substring(strcmd.Length - 8, 4);
                    strcmd_1 = strcmd_1 + strcmd.Substring(strcmd.Length - 12, 4);
                    strcmd_1 = strcmd_1 + strcmd.Substring(strcmd.Length - 16, 4);

                    CalFactorCmd = CalFactorCmd + strcmd_1;

                    calFactor = 199185;
                    strcmd = calFactor.ToString("X");
                    while (strcmd.Length < 8) strcmd = "0" + strcmd;
                    strcmd = strcmd.Substring(strcmd.Length - 8, 8);
                    strcmd = objIECSerial.StrToHexCmd(strcmd);

                    strcmd_1 = strcmd.Substring(strcmd.Length - 4, 4);
                    strcmd_1 = strcmd_1 + strcmd.Substring(strcmd.Length - 8, 4);
                    strcmd_1 = strcmd_1 + strcmd.Substring(strcmd.Length - 12, 4);
                    strcmd_1 = strcmd_1 + strcmd.Substring(strcmd.Length - 16, 4);

                    CalFactorCmd = CalFactorCmd + strcmd_1;
                    CalCmdType = "PhasEnergyCofficient_WCommand";

                }
                if (option_Phase.Checked && CaliPhaseFlg == 1)
                {

                    long calFactor = Convert.ToInt32(txt_calPhase.Text);
                    strcmd = calFactor.ToString("X");
                    while (strcmd.Length < 2) strcmd = "0" + strcmd;
                    strcmd = strcmd.Substring(strcmd.Length - 2, 2);
                    strcmd = objIECSerial.StrToHexCmd(strcmd);
                    CalFactorCmd = strcmd;
                    CalCmdType = "PhasPowerCofficient_WCommand";

                }
                //Neutral
                if (Option_Neutral.Checked && CaliNeutralFlg == 0)
                {
                    if ((Convert.ToDecimal(txt_Neutral.Text)) < -20 || (Convert.ToDecimal(txt_Neutral.Text)) > 20)
                    {
                        MessageBox.Show("Neutral Error Should be in Range of -20% To +20%", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                        txt_Neutral.Focus();
                        return;
                    }
                    long calFactor = Convert.ToInt32(txt_calNeutral.Text);
                    strcmd = calFactor.ToString("X");
                    while (strcmd.Length < 8) strcmd = "0" + strcmd;
                    strcmd = strcmd.Substring(strcmd.Length - 8, 8);
                    strcmd = objIECSerial.StrToHexCmd(strcmd);
                    CalFactorCmd = strcmd;
                    CalCmdType = "NeutralEnergyCofficient_WCommand";

                }
                if (Option_Neutral.Checked && CaliNeutralFlg == 1)
                {
                    long calFactor = Convert.ToInt32(txt_calNeutral.Text);
                    strcmd = calFactor.ToString("X");
                    while (strcmd.Length < 4) strcmd = "0" + strcmd;
                    strcmd = strcmd.Substring(strcmd.Length - 4, 4);
                    strcmd = objIECSerial.StrToHexCmd(strcmd);
                    CalFactorCmd = strcmd;
                    CalCmdType = "NeutralLoadCofficient_WCommand";

                }
                if (Option_Neutral.Checked && CaliNeutralFlg == 2)
                {
                    long calFactor = Convert.ToInt32(txt_calNeutral.Text);
                    strcmd = calFactor.ToString("X");
                    while (strcmd.Length < 2) strcmd = "0" + strcmd;
                    strcmd = strcmd.Substring(strcmd.Length - 2, 2);
                    strcmd = objIECSerial.StrToHexCmd(strcmd);
                    CalFactorCmd = strcmd;
                    CalCmdType = "NeutralPowerCofficient_WCommand";
                }

                WriteCalibration(CalFactorCmd, CalCmdType);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (!IsAnyOptionSelected())
            {
                MessageBox.Show("Select Atleast One Option from Reset options !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();
                return;
            }

            btnReset.Enabled = false;
            btncalibrate.Enabled = false;
            btnread.Enabled = false;
            grpPmax.Enabled = false;
            grpResetParam.Enabled = false;
            grpCalibrationAll.Enabled = false;
            stslblmsg.Text = "";
            try
            {
                objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                List<string> getCommandByte = new List<string>();
                string[] configurationWriteList;
                string Writeresponse = "";
                this.Cursor = Cursors.WaitCursor;
                if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return;
                getCommandByte = objiecCmmmethod.GetCommandList(GetResetCommandByte(), false);
                configurationWriteList = new string[] { "ResetCalibration_WCommand" };
                Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                if (Writeresponse.IndexOf("Error") >= 0)
                {
                    string displayMessageLabel = "Invalid Meter Response :";
                    if (Writeresponse.IndexOf("ER20") >= 0) displayMessageLabel = "Meter Calibration Locked !";
                    MessageBox.Show(displayMessageLabel + "\n" + Writeresponse, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    objIECLI.DisplayStatusMsg(displayMessageLabel, true);
                    return;
                }
                EnableControls();
                grpPmax.Enabled = true;
                btncalculate.Enabled = true;
                grpParameters.Enabled = true;
                objIECLI.DisplayStatusMsg("Command Executed !", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objIECLI.IECAssociationDisconnect();
                chkNeutralCalib.Checked = false;
                chkPhaseCalib.Checked = false;
                chkVoltageCalib.Checked = false;
                chkAll.Checked = false;
                btnReset.Enabled = true;
                grpPmax.Enabled = true;
                btncalibrate.Enabled = true;
                grpResetParam.Enabled = true;
                grpCalibrationAll.Enabled = true;
                if (Option_voltage.Checked || Option_Phasecurrent.Checked || option_Phase.Checked || Option_NeutralCurrent.Checked || Option_Neutral.Checked) { btnread.Enabled = true; }
                this.Cursor = Cursors.Default;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReadPmax_Click(object sender, EventArgs e)
        {
            if (cmbCommandType.SelectedIndex < 0)
            {
                MessageBox.Show("Select Atleast One Option from Reset options !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();
                return;
            }
            grpCalibrationAll.Enabled = false;
            objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();
            string readresponse = "";
            try
            {

                this.Cursor = Cursors.WaitCursor;
                if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return;
                if (cmbCommandType.SelectedIndex == 0)
                {
                    readresponse = objIECLI.ReadDataBuffer("Pmax_RCommand");
                    if (readresponse.IndexOf("Error") < 0) DisplayPmax(readresponse);
                }
                else if (cmbCommandType.SelectedIndex == 1)
                {
                    readresponse = objIECLI.ReadDataBuffer("MagnetThreshold_RCommand");
                    if (readresponse.IndexOf("Error") < 0) DisplayMgThreshold(readresponse);
                }
                else if (cmbCommandType.SelectedIndex == 2)
                {
                    readresponse = objIECLI.ReadDataBuffer("Tempreture_VIM_RCommand");
                    if (readresponse.IndexOf("Error") < 0) txtMeterTemerature.Text = GetTemeratureFormattedData(readresponse).ToString("0.0");
                }
                else if (cmbCommandType.SelectedIndex == 3)
                {
                    readresponse = objIECLI.ReadDataBuffer("Tempreture_EVI_RCommand");
                    if (readresponse.IndexOf("Error") < 0) txtMeterTemerature.Text = GetTemeratureFormattedData(readresponse).ToString("0.0");
                }
                else return;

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
                grpCalibrationAll.Enabled = true;
                this.Cursor = Cursors.Default;
            }

        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        #region CalibrationMethods

        private void DisplayReadCalibrationCofficient(TextBox txtparameter, string StrData, int scalarValue)
        {
            decimal number;
            StrData = objIECSerial.HexToDecimalConversion(objiecCmmmethod.GetMattachedRecords(StrData));
            if (Decimal.TryParse(StrData, out number)) { txtparameter.Text = (Convert.ToDecimal(StrData) / scalarValue).ToString("0.000"); }
            else txtparameter.Text = StrData;
        }

        private bool IsValidateCali()
        {
            decimal number;
            if (Option_voltage.Checked)
            {
                if (txt_calvoltage.Text == "")
                {
                    MessageBox.Show("Please Calculate Calibration Factors!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    return false;

                }
                if (!Decimal.TryParse(txt_calvoltage.Text, out number))
                {
                    MessageBox.Show("Invalid Calibration Factors!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    txt_calvoltage.Focus();
                    return false;
                }
            }
            if (Option_Phasecurrent.Checked)
            {
                if (txt_calPC.Text == "")
                {
                    MessageBox.Show("Please Calculate Calibration Factors!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    return false;

                }
                if (!Decimal.TryParse(txt_calPC.Text, out number))
                {
                    MessageBox.Show("Invalid Calibration Factors!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    txt_calPC.Focus();
                    return false;
                }
            }
            if (Option_NeutralCurrent.Checked)
            {
                if (txt_calNC.Text == "")
                {
                    MessageBox.Show("Please Calculate Calibration Factors!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    return false;

                }
                if (!Decimal.TryParse(txt_calNC.Text, out number))
                {
                    MessageBox.Show("Invalid Calibration Factors!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    txt_calNC.Focus();
                    return false;
                }
            }

            if (option_Phase.Checked)
            {
                if (txt_calPhase.Text == "")
                {
                    MessageBox.Show("Please Calculate Calibration Factors!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    return false;

                }
                if (!Decimal.TryParse(txt_calPhase.Text, out number))
                {
                    MessageBox.Show("Invalid Calibration Factors!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    txt_calPhase.Focus();
                    return false;
                }
            }
            if (Option_Neutral.Checked)
            {
                if (txt_calNeutral.Text == "")
                {
                    MessageBox.Show("Please Calculate Calibration Factors!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    return false;

                }
                if (!Decimal.TryParse(txt_calNeutral.Text, out number))
                {
                    MessageBox.Show("Invalid Calibration Factors!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    txt_calNeutral.Focus();
                    return false;
                }
            }

            return true;
        }

        private bool CheckSelection(string strmsg)
        {
            bool flgchk = false;
            if (Option_voltage.Checked) flgchk = true;
            if (Option_Phasecurrent.Checked) flgchk = true;
            if (option_Phase.Checked) flgchk = true;
            if (Option_NeutralCurrent.Checked) flgchk = true;
            if (Option_Neutral.Checked) flgchk = true;
            if (!flgchk)
            {
                MessageBox.Show(strmsg, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                return false;
            }
            return true;
        }

        private void WriteCalibration(string strWritecmd, string strCommandType)
        {
            this.Cursor = Cursors.WaitCursor;
            btnread.Enabled = false;
            btncalibrate.Enabled = false;
            btnReset.Enabled = false;
            btnReadPmax.Enabled = false;
            cmdWrite.Enabled = false;
            objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();
            List<string> getCommandByte = new List<string>();
            string[] configurationWriteList = new string[1];
            string Writeresponse = "";
            try
            {
                grpCalibrationAll.Enabled = false;
                this.Cursor = Cursors.WaitCursor;
                if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return;
                getCommandByte = objiecCmmmethod.GetCommandList(strWritecmd,false);
                configurationWriteList = new string[] { strCommandType };
                Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                if (Writeresponse.IndexOf("Error") >= 0)
                {
                    string displayMessageLabel = "Invalid Meter Response :";
                    if (Writeresponse.IndexOf("ER20") >= 0) displayMessageLabel = "Meter Calibration Locked !";
                    MessageBox.Show(displayMessageLabel + "\n" + Writeresponse, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    objIECLI.DisplayStatusMsg(displayMessageLabel, true);
                    return;
                }
                if (Option_Neutral.Checked && CaliNeutralFlg == 2)
                {
                    CaliNeutralFlg = 0;
                    Option_Neutral.Checked = false;
                }

                ClearCalFact();
                Application.DoEvents();
                objIECLI.DisplayStatusMsg("Command Executed !", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objIECLI.IECAssociationDisconnect();
                this.Cursor = Cursors.Default;
                Thread.Sleep(200);
                btnread.Enabled = true;
                btncalibrate.Enabled = true;
                btnReset.Enabled = true;
                btnReadPmax.Enabled = true;
                cmdWrite.Enabled = true;
                grpCalibrationAll.Enabled = true;
            }
        }

        private void ClearCalFact()
        {
            txt_calvoltage.Text = "";
            txt_calPC.Text = "";
            txt_calPhase.Text = "";
            txt_calNeutral.Text = "";
            txt_calNC.Text = "";
            Application.DoEvents();
            Application.DoEvents();
            Application.DoEvents();
        }

        private string GetPmaxByte()
        {
            string pmax = cmbPmax.Text;
            pmax = String.Format("{0:x2}", (uint)System.Convert.ToUInt32(pmax));
            while (pmax.Length < 4) { pmax += "0"; }
            pmax = pmax.ToUpper();
            string pmaxtByte1 = String.Format("{0:X}", Convert.ToInt32(Convert.ToChar(pmax.Substring(0, 1))));
            string pmaxtByte2 = String.Format("{0:X}", Convert.ToInt32(Convert.ToChar(pmax.Substring(1, 1))));
            string pmaxtByte3 = String.Format("{0:X}", Convert.ToInt32(Convert.ToChar(pmax.Substring(2, 1))));
            string pmaxtByte4 = String.Format("{0:X}", Convert.ToInt32(Convert.ToChar(pmax.Substring(3, 1))));
            pmax = (pmaxtByte1 + pmaxtByte2 + pmaxtByte3 + pmaxtByte4).ToUpper();
            return pmax;
        }

        private string GetMagnetThresholdByte()
        {
            string thresholdValue = "";
            if (rd530.Checked == true) { thresholdValue = txtMgThreshold530.Text; }
            else { thresholdValue = txtMgThreshold1060.Text; }
            thresholdValue = String.Format("{0:x2}", (uint)System.Convert.ToUInt32(thresholdValue));
            while (thresholdValue.Length < 4) { thresholdValue += "0"; }
            thresholdValue = thresholdValue.ToUpper();

            string thresholdByte1 = String.Format("{0:X}", Convert.ToInt32(Convert.ToChar(thresholdValue.Substring(0, 1))));
            string thresholdByte2 = String.Format("{0:X}", Convert.ToInt32(Convert.ToChar(thresholdValue.Substring(1, 1))));
            string thresholdByte3 = String.Format("{0:X}", Convert.ToInt32(Convert.ToChar(thresholdValue.Substring(2, 1))));
            string thresholdByte4 = String.Format("{0:X}", Convert.ToInt32(Convert.ToChar(thresholdValue.Substring(3, 1))));
            thresholdValue = thresholdByte1 + thresholdByte2 + thresholdByte3 + thresholdByte4;
            return thresholdValue;
        }
        private decimal GetTemeratureFormattedData(string data)
        {
            int reftempindex = 32; //"0000000000000000000000008A1300000101FE07"
            int reftemplen = 4;
            string hextem = "";
            data = objiecCmmmethod.GetMattachedRecords(data);
            if (cmbCommandType.SelectedIndex == 3) hextem = data.Substring(reftempindex, reftemplen);//--EVI Meters
            else hextem = data;
            hextem = hextem.Substring(2, 2) + hextem.Substring(0, 2);
            int decPmax = 0;
            decPmax = Convert.ToInt32(hextem, 16);               
            return Convert.ToDecimal(decPmax) / 10;
        }
       

        private string GetTemperatureByte(string MeterTemerature)
        {
             const int positive_offset_temp = 10;
            const int negative_offset_temp = -10;
            string strcmd = "";
            string CalFactorCmd = string.Empty;
            string CalAddressCmd = string.Empty;

                txtMeterTemerature.Text = GetTemeratureFormattedData(MeterTemerature).ToString("0.00");
                decimal temp_offset_actual = Convert.ToDecimal(tb_temperature.Text) - GetTemeratureFormattedData(MeterTemerature);
                
                if (temp_offset_actual > positive_offset_temp || temp_offset_actual<negative_offset_temp)
                {
                    MessageBox.Show("Temperature Should be in Range of +10 or -10 of 25 °C", "Starlight", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                    tb_temperature.Focus();
                    return "";
                }
                long calFactor = Convert.ToInt32(temp_offset_actual * 10) + objcalconstant.Const_Temp_Offset;

                strcmd = calFactor.ToString("X").PadLeft(4, '0');

                strcmd = strcmd.Substring(strcmd.Length - 4, 4);



                string thresholdByte1 = String.Format("{0:X}", Convert.ToInt32(Convert.ToChar(strcmd.Substring(0, 1))));
                string thresholdByte2 = String.Format("{0:X}", Convert.ToInt32(Convert.ToChar(strcmd.Substring(1, 1))));
                string thresholdByte3 = String.Format("{0:X}", Convert.ToInt32(Convert.ToChar(strcmd.Substring(2, 1))));
                string thresholdByte4 = String.Format("{0:X}", Convert.ToInt32(Convert.ToChar(strcmd.Substring(3, 1))));
            string thresholdValue = thresholdByte1 + thresholdByte2 + thresholdByte3 + thresholdByte4;
            return thresholdValue;
        }
        private string GetResetCommandByte()
        {
            string resetByte = "";
            if (chkAll.Checked) { resetByte = "1"; }
            else { resetByte = "0"; }
            if (chkVoltageCalib.Checked) { resetByte = "1" + resetByte; }
            else { resetByte = "0" + resetByte; }
            if (chkPhaseCalib.Checked) { resetByte = "1" + resetByte; }
            else { resetByte = "0" + resetByte; }
            if (chkNeutralCalib.Checked) { resetByte = "1" + resetByte; }
            else { resetByte = "0" + resetByte; }
            resetByte = resetByte.PadLeft(8, '0');
            resetByte = objIECSerial.BinarytoHex(resetByte);
            return resetByte;

        }
        
        public string CalBcc(string RecInpData)
        {
            try
            {
                char[] _hexChars = new char[] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'D', 'E', 'F' };
                int Bcc = 0;
                int countbyt = 0;
                string TempStr = "";
                while (countbyt < RecInpData.Length)
                {

                    TempStr += System.Convert.ToChar(System.Convert.ToUInt32(RecInpData.Substring(countbyt, 2), 16)).ToString(); ;
                    countbyt += 2;
                }
                countbyt = 0;
                System.Text.ASCIIEncoding encoding = new System.Text.ASCIIEncoding();
                Byte[] bytes = encoding.GetBytes(TempStr);
                foreach (byte b in bytes)
                {
                    if (countbyt <= RecInpData.Length) Bcc = Bcc ^ b;
                    countbyt++;
                }
                string retval = _hexChars[Bcc / 16].ToString() + _hexChars[Bcc % 16].ToString();

                return retval;
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "False";
            }
        }
        
        private void SetPmaxParaValue()
        {
            grpMgThreshold.BackColor = grpPmaxValue.BackColor = grpTemerature.BackColor = Color.WhiteSmoke;
            if (cmbCommandType.SelectedIndex == 0) { grpMgThreshold.Enabled = false; grpPmaxValue.Enabled = true; grpPmaxValue.BackColor = Color.DarkGray; grpTemerature.Enabled = false; btnReadPmax.Text = "Read Pmax"; cmdWrite.Text = "Write Pmax"; }
            else if (cmbCommandType.SelectedIndex == 1) { grpMgThreshold.BackColor = Color.DarkGray; grpMgThreshold.Enabled = true; grpPmaxValue.Enabled = false; grpTemerature.Enabled = false; btnReadPmax.Text = "Read Mgt. Threshold"; cmdWrite.Text = "Write Mgt. Threshold"; }
            else if (cmbCommandType.SelectedIndex == 2) { grpTemerature.BackColor = Color.DarkGray; grpMgThreshold.Enabled = false; grpPmaxValue.Enabled = false; grpTemerature.Enabled = true; btnReadPmax.Text = "Read temperature-VIM"; cmdWrite.Text = "Write temperature-VIM"; }
            else if (cmbCommandType.SelectedIndex == 3) { grpTemerature.BackColor = Color.DarkGray; grpMgThreshold.Enabled = false; grpPmaxValue.Enabled = false; grpTemerature.Enabled = true; btnReadPmax.Text = "Read temperature-EVI"; cmdWrite.Text = "Write temperature-EVI"; }
        }

        private void DisplayPmax(string data)
        {
            data = objiecCmmmethod.GetMattachedRecords(data);  
            string hexPmax = data.Substring(2, 2) + data.Substring(0, 2);
            int decPmax = Convert.ToInt32(hexPmax, 16);
            cmbPmax.Text = decPmax.ToString();
        }

        private void DisplayMgThreshold(string mgData)
        {
            mgData = objiecCmmmethod.GetMattachedRecords(mgData);  
            string hexMgData = mgData.Substring(2, 2) + mgData.Substring(0, 2);
            int decMgData = Convert.ToInt32(hexMgData, 16);
            MessageBox.Show("The currently configured value for Magnetic Threshold is: " + decMgData.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void EnableControls()
        {
            if (chkAll.Checked)
            {
                Option_NeutralCurrent.Enabled = true;
                Option_Neutral.Enabled = true;
                Option_Phasecurrent.Enabled = true;
                option_Phase.Enabled = true;
                Option_voltage.Enabled = true;
                return;
            }
            if (chkNeutralCalib.Checked)
            {
                Option_NeutralCurrent.Enabled = true;
                Option_Neutral.Enabled = true;
            }
            if (chkPhaseCalib.Checked)
            {
                Option_Phasecurrent.Enabled = true;
                option_Phase.Enabled = true;
            }
            if (chkVoltageCalib.Checked)
            {
                Option_voltage.Enabled = true;
            }
        }

        private bool IsAnyOptionSelected()
        {
            bool hasSelected = false;
            Control.ControlCollection objselectedOption = this.grpParameters.Controls;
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

        #endregion

        #region ControlEvents

        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAll.Checked)
            {
                chkNeutralCalib.Checked = true;
                chkPhaseCalib.Checked = true;
                chkVoltageCalib.Checked = true;
                chkNeutralCalib.Enabled = false;
                chkPhaseCalib.Enabled = false;
                chkVoltageCalib.Enabled = false;
                txt_NeutralCurrent.Enabled = true;
                txt_phaseCurrent.Enabled = true;
            }
            else
            {
                chkNeutralCalib.Checked = false;
                chkPhaseCalib.Checked = false;
                chkVoltageCalib.Checked = false;
                chkNeutralCalib.Enabled = true;
                chkPhaseCalib.Enabled = true;
                chkVoltageCalib.Enabled = true;
            }
        }

        private void chkNeutralCalib_CheckedChanged(object sender, EventArgs e)
        {
            if (chkNeutralCalib.Checked == false)
            {
                if (chkPhaseCalib.Checked == false && chkVoltageCalib.Checked == false)
                {
                    btnReset.Enabled = false;
                }
                else { btnReset.Enabled = true; }
            }
            else
            {

                btnReset.Enabled = true;
                option_Phase.Enabled = false;
                Option_Phasecurrent.Enabled = false;
                Option_voltage.Enabled = false;
                txt_Voltage.Enabled = false;
                txt_phaseCurrent.Enabled = false;
            }
        }

        private void chkPhaseCalib_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPhaseCalib.Checked == false)
            {
                if (chkNeutralCalib.Checked == false && chkVoltageCalib.Checked == false)
                {
                    btnReset.Enabled = false;
                }
                else { btnReset.Enabled = true; }
            }
            else
            {
                btnReset.Enabled = true;
                Option_Neutral.Enabled = false;
                Option_NeutralCurrent.Enabled = false;
                Option_voltage.Enabled = false;
                txt_Voltage.Enabled = false;
                txt_NeutralCurrent.Enabled = false;
                txt_phaseCurrent.Enabled = true;

            }
        }

        private void chkVoltageCalib_CheckedChanged(object sender, EventArgs e)
        {
            if (chkVoltageCalib.Checked == false)
            {
                if (chkNeutralCalib.Checked == false && chkPhaseCalib.Checked == false)
                {
                    btnReset.Enabled = false;
                }
                else { btnReset.Enabled = true; }
            }
            else
            {
                btnReset.Enabled = true;
                option_Phase.Enabled = false;
                Option_Phasecurrent.Enabled = false;
                Option_NeutralCurrent.Enabled = false;
                Option_Neutral.Enabled = false;
                txt_phaseCurrent.Enabled = false;
                txt_NeutralCurrent.Enabled = false;
                
            }
        }

        private void chk_PhaseEnergy_CheckedChanged(object sender, EventArgs e)
        {
            if (option_Phase.Checked) txt_Phase.Focus();
        }

        private void chk_NeutralEnergy_CheckedChanged(object sender, EventArgs e)
        {
            if (Option_Neutral.Checked) txt_Neutral.Focus();
        }

        private void chk_voltage_CheckedChanged(object sender, EventArgs e)
        {
            if (Option_voltage.Checked) txt_Voltage.Focus();
        }

        private void chk_Phasecurrent_CheckedChanged(object sender, EventArgs e)
        {
            if (Option_Phasecurrent.Checked) txt_phaseCurrent.Focus();
        }

        private void chk_NeutralCurrent_CheckedChanged(object sender, EventArgs e)
        {
            if (Option_NeutralCurrent.Checked) txt_NeutralCurrent.Focus();
        }

        private void txt_Phase_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 8 || e.KeyChar == 43 || e.KeyChar == 45 || e.KeyChar == 46 || (e.KeyChar >= 48 && e.KeyChar <= 57)) { }
            else { e.KeyChar = Convert.ToChar(0); }
        }

        private void txt_Neutral_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 8 || e.KeyChar == 43 || e.KeyChar == 45 || e.KeyChar == 46 || (e.KeyChar >= 48 && e.KeyChar <= 57)) { }
            else { e.KeyChar = Convert.ToChar(0); }
        }

        private void rd530_CheckedChanged(object sender, EventArgs e)
        {
            if (rd530.Checked == true) { txtMgThreshold530.Enabled = true; txtMgThreshold1060.Enabled = false; }
            else { txtMgThreshold530.Enabled = false; txtMgThreshold1060.Enabled = true; }
        }

        private void rd1060_CheckedChanged(object sender, EventArgs e)
        {
            if (rd1060.Checked == true) { txtMgThreshold530.Enabled = false; txtMgThreshold1060.Enabled = true; }
            else { txtMgThreshold530.Enabled = true; txtMgThreshold1060.Enabled = false; }
        }

        private void Option_voltage_CheckedChanged(object sender, EventArgs e)
        {
            if (Option_voltage.Checked)
            {
                btnread.Enabled = true;
                btncalibrate.Enabled = false;
                MessageBox.Show("Run Meter At 230V", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                Application.DoEvents();

                txt_Voltage.Focus();

            }
        }

        private void Option_Phasecurrent_CheckedChanged(object sender, EventArgs e)
        {
            if (Option_Phasecurrent.Checked)
            {
                btnread.Enabled = true;
                MessageBox.Show("Run Meter At 230V,10Amp,0.5 Lag ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                Application.DoEvents();

                txt_phaseCurrent.Focus();
            }
        }

        private void option_Phase_CheckedChanged(object sender, EventArgs e)
        {
            if (option_Phase.Checked)
            {
                btnread.Enabled = false;
                CaliPhaseFlg = 0;
                MessageBox.Show("Run Meter At 230V,10Amp,UPF", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                Application.DoEvents();

                txt_Phase.Focus();
            }
        }

        private void Option_NeutralCurrent_CheckedChanged(object sender, EventArgs e)
        {
            if (Option_NeutralCurrent.Checked)
            {
                btnread.Enabled = true;
                MessageBox.Show("Run Meter At 230V,10Amp,0.5 Lag", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                Application.DoEvents();

                txt_NeutralCurrent.Focus();
            }
        }

        private void Option_Neutral_CheckedChanged(object sender, EventArgs e)
        {
            if (Option_Neutral.Checked)
            {
                btnread.Enabled = false;
                CaliNeutralFlg = 0;
                MessageBox.Show("Run Meter At 230V,10Amp,UPF", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                Application.DoEvents();

                txt_Neutral.Focus();
            }
        }

        private void rdPmax_CheckedChanged(object sender, EventArgs e)
        {
            SetPmaxParaValue();
        }

        private void rdMgThreshold_CheckedChanged(object sender, EventArgs e)
        {
            SetPmaxParaValue();
        }

        #endregion

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbCommandType_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetPmaxParaValue();
        }

    }
}
