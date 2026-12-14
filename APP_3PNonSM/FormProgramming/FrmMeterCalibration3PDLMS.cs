using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Utilities;
using System.Threading;
using ApplicationInterface;
namespace APP_3Phase_NonSmartMeter
{
    public partial class FrmMeterCalibration3PDLMS : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        int sampleCount = 15;
        bool isConstantOverFlow = false;
        byte TestSampleByte = 0x00;

        public FrmMeterCalibration3PDLMS()
        {
            InitializeComponent();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void FrmMeterCalibration_Load(object sender, EventArgs e)
        {
            TestSampleByte = (byte)(sampleCount-5);
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            
        }

        private void rd_ActiveCalibration_CheckedChanged(object sender, EventArgs e)
        {
            if (rd_ActiveCalibration.Checked)
            {
                objLI.DisplayStatusMsg("Run Meter At 240 V, 10 Amp, UPF", true);
                MessageBox.Show("Run Meter At 240 V, 10 Amp, UPF", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStandActive.Text = "240000";
            }
        }

        private void rd_ReactiveCalibration_CheckedChanged(object sender, EventArgs e)
        {
            if (rd_ReactiveCalibration.Checked)
            {
                objLI.DisplayStatusMsg("Run Meter At 240 V, 10 Amp, 0.5 lag", true);
                MessageBox.Show("Run Meter At 240 V, 10 Amp, 0.5 lag", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                
            }
        }

        private void rd_CToffsetCalibration_CheckedChanged(object sender, EventArgs e)
        {
            if (rd_CToffsetCalibration.Checked)
            {
                objLI.DisplayStatusMsg("Run Meter At 240 V, 10 Amp, 0.5 lag", true);
                MessageBox.Show("Run Meter At 240 V, 10 Amp, 0.5 lag", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStandActive.Text = "120000";
            }
           
        }

        private void rd_CToffsetandReactive_CheckedChanged(object sender, EventArgs e)
        {
            if (rd_CToffsetandReactive.Checked)
            {
                objLI.DisplayStatusMsg("Run Meter At 240 V, 10 Amp, 0.5 lag", true);
                MessageBox.Show("Run Meter At 240 V, 10 Amp, 0.5 lag", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStandActive.Text = "120000";
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ResetOPScreen()
        {
            txtMeterVoltageR.Text = "";
            txtMeterVoltageY.Text = "";
            txtMeterVoltageB.Text = "";

            txtMeterCurrentR.Text = "";
            txtMeterCurrentY.Text = "";
            txtMeterCurrentB.Text = "";

            txtMeterActivePowerR.Text = "";
            txtMeterActivePowerY.Text = "";
            txtMeterActivePowerB.Text = "";

            txtMeterReactivePowerR.Text = "";
            txtMeterReactivePowerY.Text = "";
            txtMeterReactivePowerB.Text = "";

            txtCalculatedVoltageR.Text = "";
            txtCalculatedVoltageY.Text = "";
            txtCalculatedVoltageB.Text = "";

            txtCalculatedCurrentR.Text = "";
            txtCalculatedCurrentY.Text = "";
            txtCalculatedCurrentB.Text = "";

            //txtCalculatedActivePowerR.Text = "";
            //txtCalculatedActivePowerY.Text = "";
            //txtCalculatedActivePowerB.Text = "";

            txtCalculatedRectivePowerR.Text = "";
            txtCalculatedRectivePowerY.Text = "";
            txtCalculatedRectivePowerB.Text = "";

            txtCalculatedCToffsetR.Text = "";
            txtCalculatedCToffsetY.Text = "";
            txtCalculatedCToffsetB.Text = "";

             txtStandVoltage.ForeColor = Color.Black;
             txtStandCurrent.ForeColor = Color.Black;
             txtStandActive.ForeColor = Color.Black;
             txtStandReactive.ForeColor = Color.Black;
             txtStdPhaseAngle.ForeColor = Color.Black;
        }

        private void btncoefficient_Click(object sender, EventArgs e)
        {
            try
            {
                grpCal.Enabled = false;
                isConstantOverFlow = false;
                TextBox[] txtbox = new TextBox[] { txtCalculatedVoltageR, txtCalculatedVoltageY, txtCalculatedVoltageB, txtCalculatedCurrentR, txtCalculatedCurrentY, txtCalculatedCurrentB, txtCalculatedActivePowerR, txtCalculatedActivePowerY, txtCalculatedActivePowerB, txtCalculatedRectivePowerR, txtCalculatedRectivePowerY, txtCalculatedRectivePowerB, txtCalculatedCToffsetR, txtCalculatedCToffsetY, txtCalculatedCToffsetB, txtnoloadR, txtnoloadY, txtnoloadB, txtCalculatedNeutralCoef };

                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;

                if (!objLI.ReadByteFromMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationSetOBIS, txtbox, null, 1, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute)) return;
                parsecalibratitioncoeffdata();

                objLI.DisplayStatusMsg("Data Read Successfully", false);
            }
            catch (Exception)
            {
                objLI.DisplayStatusMsg("Unable to read values", true);
            }
            finally
            {
                grpCal.Enabled = true;
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Arrow;

            }
        }

        private void btnCalibrate_Click(object sender, EventArgs e)
        {
            ResetOPScreen();
            if (!IsValidPara()) return;
            if (MessageBox.Show("Please Check Reference Standard Value Settings !" + "\n\n" + "Do You Want To Continue With Existing Settings ? ", "PowerTool", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return; ;

            TextBox[] texboxobject = new TextBox[] { txtMeterVoltageR, txtMeterVoltageY, txtMeterVoltageB, txtMeterCurrentR, txtMeterCurrentY, txtMeterCurrentB, txtMeterActivePowerR, txtMeterActivePowerY, txtMeterActivePowerB };

            sampleCount = TestSampleByte + 5;
            try
            {
                grpCal.Enabled = false;
                isConstantOverFlow = false;
                
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (rd_Reset.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationInitiateOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCalibrationResetByte(DLMSDataStracture.CalibrationDataStracture.CalibrationInitiate_ResetCalibration, TestSampleByte), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                        objLI.DisplayStatusMsg("Calibration Rest - Done", false);  
                        return;
                }
                else if (rd_ActiveCalibration.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationInitiateOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCalibrationResetByte(DLMSDataStracture.CalibrationDataStracture.CalibrationInitiate_ActiveCalibration, TestSampleByte), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                else if (rd_ReactiveCalibration.Checked)
                {
                     texboxobject = new TextBox[] { txtMeterReactivePowerR, txtMeterReactivePowerY, txtMeterReactivePowerB };
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationInitiateOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCalibrationResetByte(DLMSDataStracture.CalibrationDataStracture.CalibrationInitiate_ReactiveCalibration, TestSampleByte), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                else if (rd_CToffsetCalibration.Checked)
                {
                    texboxobject = new TextBox[] { txtMeterActivePowerR, txtMeterActivePowerY, txtMeterActivePowerB};
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationInitiateOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCalibrationResetByte(DLMSDataStracture.CalibrationDataStracture.CalibrationInitiate_CToffsetCalibration, TestSampleByte), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                 }
                else if (rd_CToffsetandReactive.Checked)
                {
                     texboxobject = new TextBox[] { txtMeterActivePowerR, txtMeterActivePowerY, txtMeterActivePowerB, txtMeterReactivePowerR, txtMeterReactivePowerY, txtMeterReactivePowerB };
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationInitiateOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCalibrationResetByte(DLMSDataStracture.CalibrationDataStracture.CalibrationInitiate_Neutral, TestSampleByte), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                else if (rd_NuetralCalibration.Checked)
                {
                    texboxobject = new TextBox[] { txtMeterNeutral };
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationInitiateOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCalibrationResetByte(DLMSDataStracture.CalibrationDataStracture.CalibrationInitiate_Neutral, TestSampleByte), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                else if (rd_VoltageTHD.Checked)
                {
                    sampleCount = TestSampleByte + 10;
                    texboxobject = new TextBox[] { txtMeterVoltageR, txtMeterVoltageY, txtMeterVoltageB};
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationInitiateOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCalibrationResetByte(DLMSDataStracture.CalibrationDataStracture.CalibrationInitiate_VoltageTHD, (byte)(TestSampleByte + 10)), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                else if (rd_CurrentTHD.Checked)
                {
                    sampleCount = TestSampleByte + 10;
                    texboxobject = new TextBox[] { txtMeterCurrentR, txtMeterCurrentY, txtMeterCurrentB};
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationInitiateOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCalibrationResetByte(DLMSDataStracture.CalibrationDataStracture.CalibrationInitiate_CurrentTHD, (byte)(TestSampleByte + 10)), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                timerSampleWait.Enabled = true;
                while (sampleCount > 0) { objLI.DisplayStatusMsg("Collecting Sample From Meter - Please Wait " + sampleCount.ToString() + " Sec.", false); Application.DoEvents(); }
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationGetOBIS, texboxobject, "0", 1M, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute)) return;
                DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, texboxobject, "0", 1M);
                CalculateCoffecient();
                if (isConstantOverFlow)
                {
                    objLI.DisplayStatusMsg("Calculated Cofficient Value is to High , Try Again !", true);
                    MessageBox.Show("Calculated Cofficient Value is to High , Try Again !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (rd_ActiveCalibration.Checked)
                {                    
                    List<byte> CaliByte = Get_SetCalibrationByte();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationSetOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationSet_DataType, (byte)CaliByte.Count, CaliByte, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                if (rd_ReactiveCalibration.Checked)
                {
                    List<byte> CaliByte = Get_SetCalibrationByte();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationSetOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationSet_DataType, (byte)CaliByte.Count, CaliByte, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                if (rd_CToffsetCalibration.Checked)
                {
                    List<byte> CaliByte = Get_SetCalibrationByte();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationSetOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationSet_DataType, (byte)CaliByte.Count, CaliByte, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                if (rd_CToffsetandReactive.Checked)
                {
                    List<byte> CaliByte = Get_SetCalibrationByte();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationSetOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationSet_DataType, (byte)CaliByte.Count, CaliByte, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                if (rd_NuetralCalibration.Checked)
                {
                    List<byte> CaliByte = Get_SetCalibrationNeutralByte();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationSetOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationSet_DataType, (byte)CaliByte.Count, CaliByte, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                if (rd_VoltageTHD.Checked)
                {
                    List<byte> CaliByte = Get_SetCalibrationByteVoltageTHD();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationSetOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationSet_DataType, (byte)CaliByte.Count, CaliByte, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                if (rd_CurrentTHD.Checked)
                {
                    List<byte> CaliByte = Get_SetCalibrationByteCurrentTHD();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationSetOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationSet_DataType, (byte)CaliByte.Count, CaliByte, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }

                objLI.DisplayStatusMsg("Meter Calibration - Done", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                timerSampleWait.Enabled = false;
                grpCal.Enabled = true;
            }     
        }

        private bool IsValidPara()
        {
            long objlong;
           
            if (rd_ActiveCalibration.Checked)
            {
                TextValueonLength(txtStandVoltage, 5);
                TextValueonLength(txtStandCurrent, 5);
                TextValueonLength(txtStandActive, 6);

                if (!long.TryParse(txtStandVoltage.Text.Trim(), out objlong))
                {
                    MessageBox.Show("Please Provide Valid Reference Standard Voltage ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    txtStandVoltage.Focus();
                    return false;
                }
                if (!long.TryParse(txtStandCurrent.Text.Trim(), out objlong))
                {
                    MessageBox.Show("Please Provide Valid Reference Standard Current ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    txtStandCurrent.Focus();
                    return false;
                }
                if (!long.TryParse(txtStandActive.Text.Trim(), out objlong))
                {
                    MessageBox.Show("Please Provide Valid Reference Standard Active Power ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    txtStandActive.Focus();
                    return false;
                }
              }
              else if (rd_ReactiveCalibration.Checked)
               {
                    TextValueonLength(txtStandReactive, 6);
                    if (!long.TryParse(txtStandReactive.Text.Trim(), out objlong))
                    {
                        MessageBox.Show("Please Provide Valid Reference Standard Reactive Power ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        txtStandReactive.Focus();
                        return false;
                    }
                }
            else if (rd_CToffsetCalibration.Checked)
            {
                TextValueonLength(txtStandActive, 6);
                TextValueonLength(txtStdPhaseAngle, 2);
                if (!long.TryParse(txtStandActive.Text.Trim(), out objlong))
                {
                    MessageBox.Show("Please Provide Valid Reference Standard Active Power ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    txtStandActive.Focus();
                    return false;
                }
                if (!long.TryParse(txtStdPhaseAngle.Text.Trim(), out objlong))
                {
                    MessageBox.Show("Please Provide Valid Reference Standard Phase Angle ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    txtStdPhaseAngle.Focus();
                    return false;
                }
            }
           else if (rd_CToffsetandReactive.Checked) 
           {
                TextValueonLength(txtStandReactive, 6);                
                TextValueonLength(txtStandActive, 6);
                TextValueonLength(txtStdPhaseAngle, 2);
                if (!long.TryParse(txtStandReactive.Text.Trim(), out objlong))
                {
                    MessageBox.Show("Please Provide Valid Reference Standard Reactive Power ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    txtStandReactive.Focus();
                    return false;
                }               
                if (!long.TryParse(txtStandActive.Text.Trim(), out objlong))
                {
                    MessageBox.Show("Please Provide Valid Reference Standard Active Power ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    txtStandActive.Focus();
                    return false;
                }
                if (!long.TryParse(txtStdPhaseAngle.Text.Trim(), out objlong))
                {
                    MessageBox.Show("Please Provide Valid Reference Standard Phase Angle ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    txtStdPhaseAngle.Focus();
                    return false;
                }
            }
            
            return true;
        }

        private void CalculateCoffecient()
        {

            long StdVoltage = Convert.ToInt32(txtStandVoltage.Text.Trim());
            long stdCurrent = Convert.ToInt32(txtStandCurrent.Text.Trim());
            long StdActivePower = Convert.ToInt32(txtStandActive.Text.Trim());
            long stdReactivePower = Convert.ToInt32(txtStandReactive.Text.Trim());
            long stdNeutral = Convert.ToInt32(txtStandneutal.Text.Trim());

            if (rd_ActiveCalibration.Checked)
            {
                txtCalculatedVoltageR.Text = GetCalculateCoffecient(txtMeterVoltageR, StdVoltage).ToString();
                txtCalculatedVoltageY.Text = GetCalculateCoffecient(txtMeterVoltageY, StdVoltage).ToString();
                txtCalculatedVoltageB.Text = GetCalculateCoffecient(txtMeterVoltageB, StdVoltage).ToString();

                txtCalculatedCurrentR.Text = GetCalculateCoffecient(txtMeterCurrentR, stdCurrent).ToString();
                txtCalculatedCurrentY.Text = GetCalculateCoffecient(txtMeterCurrentY, stdCurrent).ToString();
                txtCalculatedCurrentB.Text = GetCalculateCoffecient(txtMeterCurrentB, stdCurrent).ToString();

                txtCalculatedActivePowerR.Text = GetCalculateCoffecient(txtMeterActivePowerR, StdActivePower).ToString();
                txtCalculatedActivePowerY.Text = GetCalculateCoffecient(txtMeterActivePowerY, StdActivePower).ToString();
                txtCalculatedActivePowerB.Text = GetCalculateCoffecient(txtMeterActivePowerB, StdActivePower).ToString();
            }
            else if (rd_VoltageTHD.Checked)
            {
                txtCalculatedVoltageR.Text = GetCalculateCoffecient(txtMeterVoltageR, StdVoltage).ToString();
                txtCalculatedVoltageY.Text = GetCalculateCoffecient(txtMeterVoltageY, StdVoltage).ToString();
                txtCalculatedVoltageB.Text = GetCalculateCoffecient(txtMeterVoltageB, StdVoltage).ToString();
            }
            else if ( rd_CurrentTHD.Checked)
            {
                txtCalculatedCurrentR.Text = GetCalculateCoffecient(txtMeterCurrentR, stdCurrent).ToString();
                txtCalculatedCurrentY.Text = GetCalculateCoffecient(txtMeterCurrentY, stdCurrent).ToString();
                txtCalculatedCurrentB.Text = GetCalculateCoffecient(txtMeterCurrentB, stdCurrent).ToString();

            }
            else if (rd_CToffsetCalibration.Checked )
            {
                txtCalculatedCToffsetR.Text = GetCalculateCToffSetCoffecient(txtMeterActivePowerR,txtCalculatedActivePowerR, StdActivePower).ToString();
                txtCalculatedCToffsetY.Text = GetCalculateCToffSetCoffecient(txtMeterActivePowerY, txtCalculatedActivePowerY, StdActivePower).ToString();
                txtCalculatedCToffsetB.Text = GetCalculateCToffSetCoffecient(txtMeterActivePowerB, txtCalculatedActivePowerB, StdActivePower).ToString();
            }
            else if (rd_ReactiveCalibration.Checked)
            {
                txtCalculatedRectivePowerR.Text = GetCalculateCoffecient(txtMeterReactivePowerR, stdReactivePower).ToString();
                txtCalculatedRectivePowerY.Text = GetCalculateCoffecient(txtMeterReactivePowerY, stdReactivePower).ToString();
                txtCalculatedRectivePowerB.Text = GetCalculateCoffecient(txtMeterReactivePowerB, stdReactivePower).ToString();
            }
            else if (rd_ReactiveCalibration.Checked || rd_CToffsetandReactive.Checked)
            {
                txtCalculatedCToffsetR.Text = GetCalculateCToffSetCoffecient(txtMeterActivePowerR, txtCalculatedActivePowerR, StdActivePower).ToString();
                txtCalculatedCToffsetY.Text = GetCalculateCToffSetCoffecient(txtMeterActivePowerY, txtCalculatedActivePowerY, StdActivePower).ToString();
                txtCalculatedCToffsetB.Text = GetCalculateCToffSetCoffecient(txtMeterActivePowerB, txtCalculatedActivePowerB, StdActivePower).ToString();

                txtCalculatedRectivePowerR.Text = GetCalculateCoffecient(txtMeterReactivePowerR, stdReactivePower).ToString();
                txtCalculatedRectivePowerY.Text = GetCalculateCoffecient(txtMeterReactivePowerY, stdReactivePower).ToString();
                txtCalculatedRectivePowerB.Text = GetCalculateCoffecient(txtMeterReactivePowerB, stdReactivePower).ToString();
            }
            else if (rd_NuetralCalibration.Checked)
            {
                //txtMeterNeutral.Text = "32000";
                txtCalculatedNeutralCoef.Text = GetCalculateCoffecient(txtMeterNeutral, stdNeutral).ToString();
            }

        }

        private long GetCalculateCoffecient(TextBox txtmeterconst,long stdcoff)
        {
            long objlong;
            if(!long.TryParse(txtmeterconst.Text.Trim(),out objlong))return 0;
            long CalCoff = 4096;          
            long calculatedCoff = 0;
            if (Convert.ToInt32(txtmeterconst.Text.Trim()) > 0) calculatedCoff = (stdcoff * CalCoff) / Convert.ToInt32(txtmeterconst.Text.Trim());
            if (calculatedCoff > 0xFFFF && !isConstantOverFlow) isConstantOverFlow = true;
            return calculatedCoff;
        }

        private long GetCalculateCToffSetCoffecient(TextBox txtmeterconst,TextBox txtcalculatedtCoff, long stdcoff)
        {
            decimal objdec;
            if (!decimal.TryParse(txtmeterconst.Text.Trim(), out objdec)) return 0;
            decimal CToffsetcoff = 0.000299606M;
            decimal PI = 3.14M;
            decimal CalCoff = 4096M; 
            //---------------------% Error-------------------------
            decimal CTcossent = (Convert.ToDecimal(txtmeterconst.Text.Trim()) * Convert.ToDecimal(txtcalculatedtCoff.Text.Trim())) / CalCoff;
            decimal PerError = ((CTcossent - Convert.ToDecimal(txtStandActive.Text.Trim())) / (Convert.ToDecimal(txtStandActive.Text.Trim()))) * 100;
            decimal PhaseAngle = Convert.ToDecimal(txtStdPhaseAngle.Text.Trim()); 
           
             double BB = (double)((-1) * PhaseAngle * PI / 180);
             double AA = (double)(((PerError) / 100M) + 1); 
        
             decimal CT_Offset = Convert.ToDecimal(Math.Acos(AA * Math.Cos(BB)) - (-1 * (double)(PhaseAngle * PI) / 180)) / CToffsetcoff;
             if (CT_Offset < 0) CT_Offset *= -1;
             return (long)CT_Offset;
        }

        private void DisplayDatainControl(byte[] receivedData, TextBox[] txtboxobject, string displayFormat, decimal emf)
        {
            try
            {
                int startDataindx = 18;             
                string[] datavalue = new string[2];
                int textValIndex = 0;
                if (receivedData[startDataindx++] == 0x09) //srtact
                {
                    int lengthodstruct = receivedData[startDataindx++];//length of stract
                    int objCnt = 0;
                    while (objCnt < txtboxobject.Length)
                    {
                        int ParaCode = receivedData[startDataindx++];
                        startDataindx++;//srtact
                        int strLen = receivedData[startDataindx++];//srtact Len
                        int ValCnt = 0;
                         
                            while (ValCnt < strLen)
                            {
                                datavalue = DLMSDataStracture.DLMSDataFormator(receivedData, startDataindx, false);
                                if (datavalue == null) { objCnt++; continue; }
                                string data = datavalue[0];
                                if (textValIndex < txtboxobject.Length) txtboxobject[textValIndex].Text = data;
                                textValIndex++;
                                ValCnt++;
                                startDataindx = Convert.ToInt32(datavalue[1]);
                            }
                        
                       
                        objCnt+=ValCnt;
                    }
                }
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }
        }

        public List<byte> Get_SetCalibrationByte()
        {
            List<byte> Calisetbyte = new List<byte>();
            TextBox[] texboxobjectActive = new TextBox[] { txtCalculatedVoltageR, txtCalculatedVoltageY, txtCalculatedVoltageB, txtCalculatedCurrentR, txtCalculatedCurrentY, txtCalculatedCurrentB, txtCalculatedActivePowerR, txtCalculatedActivePowerY, txtCalculatedActivePowerB };
            TextBox[] texboxobjectReactive = new TextBox[] { txtCalculatedRectivePowerR, txtCalculatedRectivePowerY, txtCalculatedRectivePowerB };
            TextBox[] texboxobjectCToffSet = new TextBox[] { txtCalculatedCToffsetR, txtCalculatedCToffsetY, txtCalculatedCToffsetB };
            TextBox[] texboxobjectCToffSetandReactive = new TextBox[] { txtCalculatedRectivePowerR, txtCalculatedRectivePowerY, txtCalculatedRectivePowerB,txtCalculatedCToffsetR, txtCalculatedCToffsetY, txtCalculatedCToffsetB };
            TextBox[] texboxobject = new TextBox[] {};
            List<byte> coffCode =new List<byte>{};
            if (rd_ActiveCalibration.Checked) 
            { 
                texboxobject = texboxobjectActive;
                coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_VoltageCofficient);
                coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_CurrentCofficient);
                coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_ActiveCofficient);
            }
            else  if (rd_ReactiveCalibration.Checked) 
            { 
                texboxobject = texboxobjectReactive;
                coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_ReactiveCofficient);
            }
            else  if (rd_CToffsetCalibration.Checked) 
            { 
                texboxobject = texboxobjectCToffSet;
                coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_CToffsetCofficient);
            }
            else if (rd_CToffsetandReactive.Checked)
            {
                texboxobject = texboxobjectCToffSetandReactive;
                coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_ReactiveCofficient);
                coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_CToffsetCofficient);
            }
            else if (rd_NuetralCalibration.Checked)
            {
                texboxobject = new TextBox []{ txtCalculatedNeutralCoef};
                coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_NeutralCofficient);
               
            }
             
                //------------------------Voltage-------------------------------------------------------------                
               

                int objCount = 0;
                int ParaCodeCount = 0;
                while (objCount < texboxobject.Length)
                {
                         Calisetbyte.Add(coffCode[ParaCodeCount++]); 
                         Calisetbyte.Add(0x02);//-----------Struct
                         Calisetbyte.Add(0x03);//-----------Struct Len
                         Calisetbyte.Add(0x12); //----------Data type 
                         UInt16 CalculatedcoffR = Convert.ToUInt16(texboxobject[objCount++].Text.Trim());
                         Calisetbyte.Add(Convert.ToByte((CalculatedcoffR & 0xFF00) >> 8));
                         Calisetbyte.Add(Convert.ToByte(CalculatedcoffR & 0x00FF));
                         Calisetbyte.Add(0x12); //----------Data type 
                         UInt16 CalculatedcoffY = Convert.ToUInt16(texboxobject[objCount++].Text.Trim());
                         Calisetbyte.Add(Convert.ToByte((CalculatedcoffY & 0xFF00) >> 8));
                         Calisetbyte.Add(Convert.ToByte(CalculatedcoffY & 0x00FF));
                         Calisetbyte.Add(0x12); //----------Data type 
                         UInt16 CalculatedcoffB = Convert.ToUInt16(texboxobject[objCount++].Text.Trim());
                         Calisetbyte.Add(Convert.ToByte((CalculatedcoffB & 0xFF00) >> 8));
                         Calisetbyte.Add(Convert.ToByte(CalculatedcoffB & 0x00FF));                         
                      
                }
               
            
            return Calisetbyte;
        }

        // For Neutral
        public List<byte> Get_SetCalibrationNeutralByte()
        {
            List<byte> Calisetbyte = new List<byte>();
            TextBox[] texboxobjectActive = new TextBox[] { txtCalculatedVoltageR, txtCalculatedVoltageY, txtCalculatedVoltageB, txtCalculatedCurrentR, txtCalculatedCurrentY, txtCalculatedCurrentB, txtCalculatedActivePowerR, txtCalculatedActivePowerY, txtCalculatedActivePowerB };
            TextBox[] texboxobjectReactive = new TextBox[] { txtCalculatedRectivePowerR, txtCalculatedRectivePowerY, txtCalculatedRectivePowerB };
            TextBox[] texboxobjectCToffSet = new TextBox[] { txtCalculatedCToffsetR, txtCalculatedCToffsetY, txtCalculatedCToffsetB };
            TextBox[] texboxobjectCToffSetandReactive = new TextBox[] { txtCalculatedRectivePowerR, txtCalculatedRectivePowerY, txtCalculatedRectivePowerB, txtCalculatedCToffsetR, txtCalculatedCToffsetY, txtCalculatedCToffsetB };
            TextBox[] texboxobject = new TextBox[] { };
            List<byte> coffCode = new List<byte> { };
            if (rd_ActiveCalibration.Checked)
            {
                texboxobject = texboxobjectActive;
                coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_VoltageCofficient);
                coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_CurrentCofficient);
                coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_ActiveCofficient);
            }
            else if (rd_ReactiveCalibration.Checked)
            {
                texboxobject = texboxobjectReactive;
                coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_ReactiveCofficient);
            }
            else if (rd_CToffsetCalibration.Checked)
            {
                texboxobject = texboxobjectCToffSet;
                coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_CToffsetCofficient);
            }
            else if (rd_CToffsetandReactive.Checked)
            {
                texboxobject = texboxobjectCToffSetandReactive;
                coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_ReactiveCofficient);
                coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_CToffsetCofficient);
            }
            else if (rd_NuetralCalibration.Checked)
            {
                texboxobject = new TextBox[] { txtCalculatedNeutralCoef };
                coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_NeutralCofficient);

            }

            //------------------------Voltage-------------------------------------------------------------                


            int objCount = 0;
            int ParaCodeCount = 0;
            while (objCount < texboxobject.Length)
            {
                Calisetbyte.Add(coffCode[ParaCodeCount++]);
                Calisetbyte.Add(0x02);//-----------Struct
                Calisetbyte.Add(0x01);//-----------Struct Len
                Calisetbyte.Add(0x12); //----------Data type 
                UInt16 CalculatedcoffN = Convert.ToUInt16(texboxobject[objCount++].Text.Trim());// 0x0702;//
                Calisetbyte.Add(Convert.ToByte((CalculatedcoffN & 0xFF00) >> 8));
                Calisetbyte.Add(Convert.ToByte(CalculatedcoffN & 0x00FF));
                
            }


            return Calisetbyte;
        }

        public List<byte> Get_SetCalibrationByteVoltageTHD()
        {
            List<byte> Calisetbyte = new List<byte>();
            TextBox[] texboxobjectActive = new TextBox[] { txtCalculatedVoltageR, txtCalculatedVoltageY, txtCalculatedVoltageB, };
            TextBox[] texboxobject = new TextBox[] { };
            List<byte> coffCode = new List<byte> { };
            if (rd_VoltageTHD.Checked)
            {
                texboxobject = texboxobjectActive;
                coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_THDVoltageCoefficient);
            }
            
            //------------------------Voltage-------------------------------------------------------------                


            int objCount = 0;
            int ParaCodeCount = 0;
            while (objCount < texboxobject.Length)
            {
                Calisetbyte.Add(coffCode[ParaCodeCount++]);
                Calisetbyte.Add(0x02);//-----------Struct
                Calisetbyte.Add(0x03);//-----------Struct Len
                Calisetbyte.Add(0x12); //----------Data type 
                UInt16 CalculatedcoffR = Convert.ToUInt16(texboxobject[objCount++].Text.Trim());
                Calisetbyte.Add(Convert.ToByte((CalculatedcoffR & 0xFF00) >> 8));
                Calisetbyte.Add(Convert.ToByte(CalculatedcoffR & 0x00FF));
                Calisetbyte.Add(0x12); //----------Data type 
                UInt16 CalculatedcoffY = Convert.ToUInt16(texboxobject[objCount++].Text.Trim());
                Calisetbyte.Add(Convert.ToByte((CalculatedcoffY & 0xFF00) >> 8));
                Calisetbyte.Add(Convert.ToByte(CalculatedcoffY & 0x00FF));
                Calisetbyte.Add(0x12); //----------Data type 
                UInt16 CalculatedcoffB = Convert.ToUInt16(texboxobject[objCount++].Text.Trim());
                Calisetbyte.Add(Convert.ToByte((CalculatedcoffB & 0xFF00) >> 8));
                Calisetbyte.Add(Convert.ToByte(CalculatedcoffB & 0x00FF));

            }


            return Calisetbyte;
        }

        public List<byte> Get_SetCalibrationByteCurrentTHD()
        {
            List<byte> Calisetbyte = new List<byte>();
            TextBox[] texboxobjectActive = new TextBox[] {txtCalculatedCurrentR, txtCalculatedCurrentY, txtCalculatedCurrentB};
            TextBox[] texboxobject = new TextBox[] { };
            List<byte> coffCode = new List<byte> { };
            if (rd_CurrentTHD.Checked)
            {
                texboxobject = texboxobjectActive;
                coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_THDCurrentCoefficient);
            }

            int objCount = 0;
            int ParaCodeCount = 0;
            while (objCount < texboxobject.Length)
            {
                Calisetbyte.Add(coffCode[ParaCodeCount++]);
                Calisetbyte.Add(0x02);//-----------Struct
                Calisetbyte.Add(0x03);//-----------Struct Len
                Calisetbyte.Add(0x12); //----------Data type 
                UInt16 CalculatedcoffR = Convert.ToUInt16(texboxobject[objCount++].Text.Trim());
                Calisetbyte.Add(Convert.ToByte((CalculatedcoffR & 0xFF00) >> 8));
                Calisetbyte.Add(Convert.ToByte(CalculatedcoffR & 0x00FF));
                Calisetbyte.Add(0x12); //----------Data type 
                UInt16 CalculatedcoffY = Convert.ToUInt16(texboxobject[objCount++].Text.Trim());
                Calisetbyte.Add(Convert.ToByte((CalculatedcoffY & 0xFF00) >> 8));
                Calisetbyte.Add(Convert.ToByte(CalculatedcoffY & 0x00FF));
                Calisetbyte.Add(0x12); //----------Data type 
                UInt16 CalculatedcoffB = Convert.ToUInt16(texboxobject[objCount++].Text.Trim());
                Calisetbyte.Add(Convert.ToByte((CalculatedcoffB & 0xFF00) >> 8));
                Calisetbyte.Add(Convert.ToByte(CalculatedcoffB & 0x00FF));

            }


            return Calisetbyte;
        }

        public List<byte> GetCalibrationResetByte(byte calidataval, byte noofSample)
        {
            List<byte> CaliResetbyte = new List<byte>();

            CaliResetbyte.Add(0x11);
            CaliResetbyte.Add(calidataval);
            CaliResetbyte.Add(0x11);
            CaliResetbyte.Add(noofSample);
            return CaliResetbyte;
        }

        private void timerSampleWait_Tick(object sender, EventArgs e)
        {
            sampleCount--;
        }

        private void TextValueDataFormatCheck(TextBox objtextbox, long maxvalue)
        {
            double objdec;           
            try
            {
                if (double.TryParse(objtextbox.Text.Trim(), out objdec))
                {
                    double tempratedecimal = Convert.ToDouble(objtextbox.Text.Trim());
                    if (tempratedecimal > maxvalue) objtextbox.ForeColor = Color.Red;
                    else objtextbox.ForeColor = Color.Black;
                }

            }
            catch (Exception)
            {
            }
        }

        private void TextValueonLength(TextBox objtextbox, long minLen)
        {
          
            try
            {
                    int tempratedecimal =  objtextbox.Text.Trim().Length;
                    if (tempratedecimal < minLen) objtextbox.ForeColor = Color.Red;
                    else objtextbox.ForeColor = Color.Black;
                

            }
            catch (Exception)
            {
            }
        }

        private void txtCalculatedVoltageR_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedVoltageR, 0xFFFF);
        }

        private void txtCalculatedVoltageY_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedVoltageY, 0xFFFF);
        }

        private void txtCalculatedVoltageB_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedVoltageB, 0xFFFF);
        }

        private void txtCalculatedCurrentR_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedCurrentR, 0xFFFF);
        }

        private void txtCalculatedCurrentY_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedCurrentY, 0xFFFF);
        }

        private void txtCalculatedCurrentB_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedCurrentB, 0xFFFF);
        }

        private void txtCalculatedActivePowerR_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedActivePowerR, 0xFFFF);
        }

        private void txtCalculatedActivePowerY_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedActivePowerY, 0xFFFF);
        }

        private void txtCalculatedActivePowerB_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedActivePowerB, 0xFFFF);
        }

        private void txtCalculatedRectivePowerR_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedRectivePowerR, 0xFFFF);
        }

        private void txtCalculatedRectivePowerY_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedRectivePowerY, 0xFFFF);
        }

        private void txtCalculatedRectivePowerB_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedRectivePowerB, 0xFFFF);
        }

        private void txtCalculatedCToffsetR_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedCToffsetR, 0x0A);
        }

        private void txtCalculatedCToffsetY_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedCToffsetY, 0x0A);
        }

        private void txtCalculatedCToffsetB_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedCToffsetB, 0x0A);
        }

        private void txtStandVoltage_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtStandCurrent_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtStandActive_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtStandReactive_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtPhaseAngle_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '-') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void rd_Reset_CheckedChanged(object sender, EventArgs e)
        {
            if (rd_Reset.Checked)
            {
                objLI.DisplayStatusMsg("Run Meter At 240 Volt", true);
                MessageBox.Show("Run Meter At 240 Volt", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                
            }
        }

        private void parsecalibratitioncoeffdata()
        {
            int startindex = 24;

            TextBox[] txtbox = new TextBox[] { txtCalculatedVoltageR, txtCalculatedVoltageY, txtCalculatedVoltageB, txtCalculatedCurrentR, txtCalculatedCurrentY, txtCalculatedCurrentB, txtCalculatedActivePowerR, txtCalculatedActivePowerY, txtCalculatedActivePowerB, txtCalculatedRectivePowerR, txtCalculatedRectivePowerY, txtCalculatedRectivePowerB, txtCalculatedCToffsetR, txtCalculatedCToffsetY, txtCalculatedCToffsetB, txtnoloadR, txtnoloadY, txtnoloadB, txtCalculatedNeutralCoef };

            for (int icount = 0; icount < txtbox.Count(); icount++)
            {
                
                if (icount < txtbox.Count() - 4)
                {
                    UInt16 uitemp = 0;
                    uitemp = BitConverter.ToUInt16(new byte[] { GlobalObjects.objSerialComm.ReceiveBuffer[startindex + 1], GlobalObjects.objSerialComm.ReceiveBuffer[startindex] }, 0); startindex += 2;
                    txtbox[icount++].Text = uitemp.ToString();
                    startindex++;
                    uitemp = BitConverter.ToUInt16(new byte[] { GlobalObjects.objSerialComm.ReceiveBuffer[startindex + 1], GlobalObjects.objSerialComm.ReceiveBuffer[startindex] }, 0); startindex += 2;
                    txtbox[icount++].Text = uitemp.ToString();
                    startindex++;
                    uitemp = BitConverter.ToUInt16(new byte[] { GlobalObjects.objSerialComm.ReceiveBuffer[startindex + 1], GlobalObjects.objSerialComm.ReceiveBuffer[startindex] }, 0); startindex += 2;
                    txtbox[icount].Text = uitemp.ToString();
                    startindex++;
                    startindex++;
                    startindex++;
                    startindex++;
                }
                else if (icount == txtbox.Count()-1)
                {
                    // Neutral Current Calculation Display
                    UInt16 uitemp = 0;
                    uitemp = BitConverter.ToUInt16(new byte[] { GlobalObjects.objSerialComm.ReceiveBuffer[startindex +1 ], GlobalObjects.objSerialComm.ReceiveBuffer[startindex] }, 0); startindex += 2;
                    txtbox[icount].Text = uitemp.ToString();
                }
                else
                {
                    Int16 itemp = 0;
                    itemp = BitConverter.ToInt16(new byte[] { GlobalObjects.objSerialComm.ReceiveBuffer[startindex + 1], GlobalObjects.objSerialComm.ReceiveBuffer[startindex] }, 0); startindex += 2;
                    txtbox[icount++].Text = itemp.ToString();
                    startindex++;
                    itemp = BitConverter.ToInt16(new byte[] { GlobalObjects.objSerialComm.ReceiveBuffer[startindex + 1], GlobalObjects.objSerialComm.ReceiveBuffer[startindex] }, 0); startindex += 2;
                    txtbox[icount++].Text = itemp.ToString();
                    startindex++;
                    itemp = BitConverter.ToInt16(new byte[] { GlobalObjects.objSerialComm.ReceiveBuffer[startindex + 1], GlobalObjects.objSerialComm.ReceiveBuffer[startindex] }, 0); startindex += 2;
                    txtbox[icount].Text = itemp.ToString();
                    startindex++;
                    startindex++;
                    startindex++;
                    startindex++;
                }
            }
        }

        private void rd_VoltageTHD_CheckedChanged(object sender, EventArgs e)
        {
            if (rd_VoltageTHD.Checked)
            {
                objLI.DisplayStatusMsg("Run Meter At 240 V, 10 Amp, UPF", true);
                MessageBox.Show("Run Meter At 240 V, 10 Amp, UPF", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStandActive.Text = "240000";
            }
        }

        private void rd_CurrentTHD_CheckedChanged(object sender, EventArgs e)
        {
            if (rd_CurrentTHD.Checked)
            {
                objLI.DisplayStatusMsg("Run Meter At 240 V, 10 Amp, UPF", true);
                MessageBox.Show("Run Meter At 240 V, 10 Amp, UPF", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStandActive.Text = "240000";
            }
        }



   }
}
