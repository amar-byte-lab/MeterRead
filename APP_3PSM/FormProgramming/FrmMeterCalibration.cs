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
namespace APP_3Phase
{
    public partial class FrmMeterCalibration : Form
    {
        long maxvalueVolt = 30000;
        long minvalueVolt = 24000;
        long maxvalueCurr = 5000;
        long minvalueCurr = 4000;
        long maxvalueActivP = 8000;
        long minvalueActivP = 7000;
        long maxvalueReactivP = 1600;
        long minvalueReactivP = 700;
        long maxvalueFundamentalVolt = 30500;
        long minvalueFundamentalVolt = 23500;
        long maxvalueFundamentalCurr = 5500;
        long minvalueFundamentalCurr = 3500;
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        int sampleCount = 15;
        bool isConstantOverFlow = false;
        byte TestSampleByte = 0x00;
        TextBox[] txtboxControl, texboxobjectVoltage, texboxobjectCurrent, texboxobjectActivePower, texboxobjectReactive, texboxobjectTHDVoltage, texboxobjectTHDCurrent, texboxobjectNeutral, texboxobjecttemperature;
        enum CalibrationType { CALVOLTAGE = 1, CALCURRENT = 2, CALACTIVEPOWER = 3, CALREACTIVEPOWER = 4, CALTHDVOLTAGE = 5, CALTHDCURRENT = 6, CALNEUTRAL = 7, CALTEMPERATURE = 8 };
        public FrmMeterCalibration()
        {
            InitializeComponent();
            txtboxControl = new TextBox[] { txtCalculatedVoltageR, txtCalculatedVoltageY, txtCalculatedVoltageB, txtCalculatedCurrentR, txtCalculatedCurrentY, txtCalculatedCurrentB, txtCalculatedActivePowerR, txtCalculatedActivePowerY, txtCalculatedActivePowerB, txtCalculatedRectivePowerR, txtCalculatedRectivePowerY, txtCalculatedRectivePowerB, txtCalculatedVolTHDR, txtCalculatedVolTHDY, txtCalculatedVolTHDB, txtCalculatedCurrTHDR, txtCalculatedCurrTHDY, txtCalculatedCurrTHDB, txtCalculatedNeutralCoef, txtCalculatedtemperature };

            texboxobjectVoltage = new TextBox[] { txtCalculatedVoltageR, txtCalculatedVoltageY, txtCalculatedVoltageB };
            texboxobjectCurrent = new TextBox[] { txtCalculatedCurrentR, txtCalculatedCurrentY, txtCalculatedCurrentB };
            texboxobjectActivePower = new TextBox[] { txtCalculatedActivePowerR, txtCalculatedActivePowerY, txtCalculatedActivePowerB };
            texboxobjectReactive = new TextBox[] { txtCalculatedRectivePowerR, txtCalculatedRectivePowerY, txtCalculatedRectivePowerB };
            texboxobjectTHDVoltage = new TextBox[] { txtCalculatedVolTHDR, txtCalculatedVolTHDY, txtCalculatedVolTHDB };
            texboxobjectTHDCurrent = new TextBox[] { txtCalculatedCurrTHDR, txtCalculatedCurrTHDY, txtCalculatedCurrTHDB };
            texboxobjectNeutral = new TextBox[] { txtCalculatedNeutralCoef };
            texboxobjecttemperature = new TextBox[] { txtCalculatedtemperature };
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
        private void LoadActiveDefaultValue()
        {
            txtStandVoltage.Text = "24000";
            txtStandCurrent.Text = "05000";
            txtStandActive.Text = "120000";
            txtStandReactive.Text = "0";
            txtStdPhaseAngle.Text = "0";
            txtStandneutal.Text = "0";
             
        }
        private void LoadReactiveDefaultValue()
        {
            txtStandVoltage.Text = "24000";
            txtStandCurrent.Text = "05000";
            txtStandActive.Text = "60000";
            txtStandReactive.Text = "103900";
            txtStdPhaseAngle.Text = "60";
            txtStandneutal.Text = "0";

        }

        private void LoadNeutralDefaultValue()
        {
            txtStandVoltage.Text = "24000";
            txtStandCurrent.Text = "0";
            txtStandActive.Text = "0";
            txtStandReactive.Text = "0";
            txtStdPhaseAngle.Text = "0";
            txtStandneutal.Text = "0";

        }

        private void rd_ActiveCalibration_CheckedChanged(object sender, EventArgs e)
        {
            if (rd_ActiveCalibration.Checked)
            {
                LoadActiveDefaultValue();
                objLI.DisplayStatusMsg("Run Meter At 240 V, 10 Amp, UPF", true);
                MessageBox.Show("Run Meter At 240 V, 10 Amp, UPF", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
               // txtStandActive.Text = "240000";
                
            }
        }

        private void rd_ReactiveCalibration_CheckedChanged(object sender, EventArgs e)
        {
            LoadReactiveDefaultValue();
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

            txtCalculatedActivePowerR.Text = "";
            txtCalculatedActivePowerY.Text = "";
            txtCalculatedActivePowerB.Text = "";

            txtCalculatedRectivePowerR.Text = "";
            txtCalculatedRectivePowerY.Text = "";
            txtCalculatedRectivePowerB.Text = "";

            txtCalculatedVolTHDR.Text = "";
            txtCalculatedVolTHDY.Text = "";
            txtCalculatedVolTHDB.Text = "";

            txtMeterVolTHDR.Text = "";
            txtMeterVolTHDY.Text = "";
            txtMeterVolTHDB.Text = "";

            txtMeterCurrTHDR.Text = "";
            txtMeterCurrTHDY.Text = "";
            txtMeterCurrTHDB.Text = "";

            txtCalculatedCurrTHDR.Text = "";
            txtCalculatedCurrTHDY.Text = "";
            txtCalculatedCurrTHDB.Text = "";

            txtCalculatedNeutralCoef.Text = "";
            txtCalculatedtemperature.Text = "";
            txtMeterNeutral.Text = "";
            txtMetertemperature.Text = "";


             txtStandVoltage.ForeColor = Color.Black;
             txtStandCurrent.ForeColor = Color.Black;
             txtStandActive.ForeColor = Color.Black;
             txtStandReactive.ForeColor = Color.Black;
             txtStdPhaseAngle.ForeColor = Color.Black;

             texboxobjectVoltage = new TextBox[] { txtMeterVoltageR, txtMeterVoltageY, txtMeterVoltageB };
             texboxobjectCurrent = new TextBox[] { txtMeterCurrentR, txtMeterCurrentY, txtMeterCurrentB };
             texboxobjectActivePower = new TextBox[] { txtMeterActivePowerR, txtMeterActivePowerY, txtMeterActivePowerB };
             texboxobjectReactive = new TextBox[] { txtMeterReactivePowerR, txtMeterReactivePowerY, txtMeterReactivePowerB };
             texboxobjectTHDVoltage = new TextBox[] { txtMeterVolTHDR, txtMeterVolTHDY, txtMeterVolTHDB };
             texboxobjectTHDCurrent = new TextBox[] { txtMeterCurrTHDR, txtMeterCurrTHDY, txtMeterCurrTHDB };
             texboxobjectNeutral = new TextBox[] { txtMeterNeutral };
             texboxobjecttemperature = new TextBox[] { txtMetertemperature };

        }

        private void btnCalibrate_Click(object sender, EventArgs e)
        {
            ResetOPScreen();
            if (!IsValidPara()) return;
            if (MessageBox.Show("Please Check Reference Standard Value Settings !" + "\n\n" + "Do You Want To Continue With Existing Settings ? ", "PowerTool", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return; ;

            TextBox[] texboxobject = new TextBox[] { txtMeterVoltageR, txtMeterVoltageY, txtMeterVoltageB, txtMeterCurrentR, txtMeterCurrentY, txtMeterCurrentB, txtMeterActivePowerR, txtMeterActivePowerY, txtMeterActivePowerB };

            sampleCount = Convert.ToInt16(txtSampleCounts.Text);
            TestSampleByte = (byte)sampleCount ;
            sampleCount += 5;//For timer only to execute command for sample collection

            try
            {
                grpCal.Enabled = false;
                isConstantOverFlow = false;
                
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (rd_Reset.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationInitiateOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCalibrationResetByte(DLMSDataStracture.CalibrationDataStracture.CalibrationInitiate_ResetCalibration, TestSampleByte), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                        objLI.DisplayStatusMsg("Calibration Reset - Done", false);  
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
                //else if (rd_CToffsetCalibration.Checked)
                //{
                //    texboxobject = new TextBox[] { txtMeterActivePowerR, txtMeterActivePowerY, txtMeterActivePowerB};
                //    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationInitiateOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCalibrationResetByte(DLMSDataStracture.CalibrationDataStracture.CalibrationInitiate_CToffsetCalibration, TestSampleByte), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                // }
                //else if (rd_CToffsetandReactive.Checked)
                //{
                //     texboxobject = new TextBox[] { txtMeterActivePowerR, txtMeterActivePowerY, txtMeterActivePowerB, txtMeterReactivePowerR, txtMeterReactivePowerY, txtMeterReactivePowerB };
                //    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationInitiateOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCalibrationResetByte(DLMSDataStracture.CalibrationDataStracture.CalibrationInitiate_Neutral, TestSampleByte), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                //}
                else if (rd_NuetralCalibration.Checked)
                {
                    texboxobject = new TextBox[] { txtMeterNeutral };
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationInitiateOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCalibrationResetByte(DLMSDataStracture.CalibrationDataStracture.CalibrationInitiate_Neutral, TestSampleByte), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                else if (rd_temperature.Checked)
                {
                    texboxobject = new TextBox[] { txtMetertemperature };
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationInitiateOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCalibrationResetByte(DLMSDataStracture.CalibrationDataStracture.CalibrationInitiate_Temperature, TestSampleByte), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                else if (rd_FundamentalTHD.Checked)
                {
                    //sampleCount = Convert.ToInt16(txtSampleCounts.Text);
                    texboxobject = new TextBox[] { txtMeterVoltageR, txtMeterVoltageY, txtMeterVoltageB};
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationInitiateOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCalibrationResetByte(DLMSDataStracture.CalibrationDataStracture.CalibrationInitiate_VoltageTHD, (byte)(TestSampleByte)), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                //else if (rd_CurrentTHD.Checked)
                //{
                //    sampleCount = TestSampleByte + 5;
                //    texboxobject = new TextBox[] { txtMeterCurrentR, txtMeterCurrentY, txtMeterCurrentB};
                //    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationInitiateOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCalibrationResetByte(DLMSDataStracture.CalibrationDataStracture.CalibrationInitiate_CurrentTHD, (byte)(TestSampleByte + 10)), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
               // }
                timerSampleWait.Enabled = true;
                if (rd_temperature.Checked) sampleCount = 1;
                while (sampleCount > 0) { objLI.DisplayStatusMsg("Collecting Sample From Meter - Please Wait " + sampleCount.ToString() + " Sec.", false); Application.DoEvents(); }
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationGetOBIS, texboxobject, "0", 1M, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute)) return;
                DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, txtboxControl, "0", 1M);
                CalculateCoffecient();
                if (isConstantOverFlow)
                {
                    objLI.DisplayStatusMsg("Calculated Cofficient Value is to High , Try Again !", true);
                    MessageBox.Show("Calculated Cofficient Value is to High , Try Again !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                //if (rd_ActiveCalibration.Checked)
                //{                    
                    List<byte> CaliByte = Get_SetCalibrationByte();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationSetOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationSet_DataType, DLMSDataStracture.CalibrationDataStracture.CalibrationSet_DataLength, CaliByte, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                //}
                //if (rd_ReactiveCalibration.Checked)
                //{
                //    List<byte> CaliByte = Get_SetCalibrationByte();
                //    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationSetOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationSet_DataType, DLMSDataStracture.CalibrationDataStracture.CalibrationSet_DataLength, CaliByte, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                //}
                //if (rd_CToffsetCalibration.Checked)
                //{
                //    List<byte> CaliByte = Get_SetCalibrationByte();
                //    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationSetOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationSet_DataType, DLMSDataStracture.CalibrationDataStracture.CalibrationSet_DataLength, CaliByte, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                //}
                //if (rd_CToffsetandReactive.Checked)
                //{
                //    List<byte> CaliByte = Get_SetCalibrationByte();
                //    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationSetOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationSet_DataType, DLMSDataStracture.CalibrationDataStracture.CalibrationSet_DataLength, CaliByte, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                //}
                //if (rd_NuetralCalibration.Checked)
                //{
                //    List<byte> CaliByte = Get_SetCalibrationNeutralByte();
                //    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationSetOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationSet_DataType, DLMSDataStracture.CalibrationDataStracture.CalibrationSet_DataLength, CaliByte, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                //}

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

            if (!long.TryParse(txtSampleCounts.Text.Trim(), out objlong))
            {
                MessageBox.Show("Please Provide Valid No. of sample Counts", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                txtSampleCounts.Focus();
                return false;
            }
            if (rd_temperature.Checked)
            {
                decimal objdec;
                if (!decimal.TryParse(txtRefTemperature.Text.Trim(), out objdec))
                {
                    MessageBox.Show("Please Provide Valid Reference Temperature between 0-100 degree ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    txtRefTemperature.Focus();
                    return false;
                }
                if (objdec > 100 || objdec < 0)
                {
                    MessageBox.Show("Please Provide Valid Reference Temperature between 0-100", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    txtRefTemperature.Focus();
                    return false;
                }

            }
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
            decimal stdTemperature = Convert.ToDecimal(txtRefTemperature.Text.Trim());

            if (txtMeterVoltageR.Text.Trim().Length > 0)
            {
                txtCalculatedVoltageR.Text = GetCalculateCoffecient(txtMeterVoltageR, StdVoltage).ToString();
                txtCalculatedVoltageY.Text = GetCalculateCoffecient(txtMeterVoltageY, StdVoltage).ToString();
                txtCalculatedVoltageB.Text = GetCalculateCoffecient(txtMeterVoltageB, StdVoltage).ToString();
            }
            if (txtMeterCurrentR.Text.Trim().Length > 0)
            {
                txtCalculatedCurrentR.Text = GetCalculateCoffecient(txtMeterCurrentR, stdCurrent).ToString();
                txtCalculatedCurrentY.Text = GetCalculateCoffecient(txtMeterCurrentY, stdCurrent).ToString();
                txtCalculatedCurrentB.Text = GetCalculateCoffecient(txtMeterCurrentB, stdCurrent).ToString();
            }
            if (txtMeterActivePowerR.Text.Trim().Length > 0)
            {
                txtCalculatedActivePowerR.Text = GetCalculateCoffecient(txtMeterActivePowerR, StdActivePower).ToString();
                txtCalculatedActivePowerY.Text = GetCalculateCoffecient(txtMeterActivePowerY, StdActivePower).ToString();
                txtCalculatedActivePowerB.Text = GetCalculateCoffecient(txtMeterActivePowerB, StdActivePower).ToString();
            }
            if (txtMeterReactivePowerR.Text.Trim().Length > 0)
            {
                txtCalculatedRectivePowerR.Text = GetCalculateCoffecient(txtMeterReactivePowerR, stdReactivePower).ToString();
                txtCalculatedRectivePowerY.Text = GetCalculateCoffecient(txtMeterReactivePowerY, stdReactivePower).ToString();
                txtCalculatedRectivePowerB.Text = GetCalculateCoffecient(txtMeterReactivePowerB, stdReactivePower).ToString();
            }

             
            if (txtMeterVolTHDR.Text.Trim().Length > 0)
            {
                txtCalculatedVolTHDR.Text = GetCalculateCoffecient(txtMeterVolTHDR, StdVoltage).ToString();
                txtCalculatedVolTHDY.Text = GetCalculateCoffecient(txtMeterVolTHDY, StdVoltage).ToString();
                txtCalculatedVolTHDB.Text = GetCalculateCoffecient(txtMeterVolTHDB, StdVoltage).ToString();
            }

            if (txtMeterCurrTHDR.Text.Trim().Length > 0)
            {
                txtCalculatedCurrTHDR.Text = GetCalculateCoffecient(txtMeterCurrTHDR, stdCurrent).ToString();
                txtCalculatedCurrTHDY.Text = GetCalculateCoffecient(txtMeterCurrTHDY, stdCurrent).ToString();
                txtCalculatedCurrTHDB.Text = GetCalculateCoffecient(txtMeterCurrTHDB, stdCurrent).ToString();

            }
            if (txtMeterNeutral.Text.Trim().Length > 0)
            {
                txtCalculatedNeutralCoef.Text = GetCalculateCoffecient(txtMeterNeutral, stdNeutral).ToString();
            }
            if (txtMetertemperature.Text.Trim().Length > 0)
            {
                txtCalculatedtemperature.Text = GetCalculateTemperatureCoffecient(txtMetertemperature, stdTemperature).ToString();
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
        private long GetCalculateTemperatureCoffecient(TextBox txtmeterconst, decimal stdcoff)
        {
            Int32 calculatedCoff = 0;
            if (Convert.ToInt32(txtmeterconst.Text.Trim()) >= 0) calculatedCoff = Convert.ToInt32(txtmeterconst.Text.Trim()) - Convert.ToInt16(stdcoff * 10);//Convert.ToInt16(stdcoff * 10M);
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
                TextBox[] SetTextobx = new TextBox[] { null};
                 TextBox textBoxtemp1 = new System.Windows.Forms.TextBox();
                 TextBox textBoxtemp2 = new System.Windows.Forms.TextBox();
                 TextBox textBoxtemp3 = new System.Windows.Forms.TextBox();
                 TextBox[] SetTextobxTemp = new TextBox[] { textBoxtemp1, textBoxtemp2, textBoxtemp3 };
                int startDataindx = 18;             
                string[] datavalue = new string[2];
                int textValIndex = 0;
                if (receivedData[startDataindx++] == 0x02) //srtact
                {
                    int lengthodstruct = receivedData[startDataindx++];//length of stract
                    int objCnt = 0;
                    while (objCnt < lengthodstruct)
                    {
                            startDataindx++; //------Coff Structure
                            int coffStructLen = receivedData[startDataindx++]; //-----Coff Len
                            startDataindx++; //-----Para data type
                            int paraCode =  receivedData[startDataindx++];//------Para Code
                            textValIndex = 0;
                            switch (paraCode)
                            {
                                     
                                case  (int)CalibrationType.CALVOLTAGE :
                                    SetTextobx = texboxobjectVoltage;
                                    break;
                                case (int)CalibrationType.CALCURRENT:
                                    SetTextobx = texboxobjectCurrent;
                                    break;
                                case (int)CalibrationType.CALACTIVEPOWER:
                                    SetTextobx = texboxobjectActivePower;
                                    break;
                                case (int)CalibrationType.CALREACTIVEPOWER:
                                    SetTextobx = texboxobjectReactive;
                                    break;
                                case (int)CalibrationType.CALTHDVOLTAGE:
                                    SetTextobx = texboxobjectTHDVoltage;
                                    break;
                                case (int)CalibrationType.CALTHDCURRENT:
                                    SetTextobx = texboxobjectTHDCurrent;
                                    break;
                                case (int)CalibrationType.CALNEUTRAL:
                                    SetTextobx = texboxobjectNeutral;
                                    break;
                                case (int)CalibrationType.CALTEMPERATURE:
                                    SetTextobx = texboxobjecttemperature;
                                    break;
                                default:
                                    SetTextobx = SetTextobxTemp;
                                    break;
                                
                            }
                                int byteIndex = startDataindx; 
                                //------------------------R Phase Value--------------------
                                datavalue = DLMSDataStracture.DLMSDataFormator(receivedData, byteIndex, false);
                                if (datavalue == null) { objCnt++; continue; }
                                string data = datavalue[0];
                                if (textValIndex < txtboxobject.Length) SetTextobx[textValIndex].Text = data;
                                textValIndex++;
                                byteIndex = Convert.ToInt32(datavalue[1]);
                                //------------------------Y Phase Value--------------------
                                if (coffStructLen == 2) { startDataindx = byteIndex; objCnt++; continue; }
                                datavalue = DLMSDataStracture.DLMSDataFormator(receivedData, byteIndex, false);
                                if (datavalue == null) { objCnt++; continue; }
                                data = datavalue[0];
                                if (textValIndex < txtboxobject.Length) SetTextobx[textValIndex].Text = data;
                                textValIndex++;
                                byteIndex = Convert.ToInt32(datavalue[1]);
                                //------------------------B Phase Value--------------------
                                datavalue = DLMSDataStracture.DLMSDataFormator(receivedData, byteIndex, false);
                                if (datavalue == null) { objCnt++; continue; }
                                data = datavalue[0];
                                if (textValIndex < txtboxobject.Length) SetTextobx[textValIndex].Text = data;
                                textValIndex++;
                                startDataindx = Convert.ToInt32(datavalue[1]);

                                objCnt++; 
                       
                         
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
            //TextBox[] texboxobjectVoltage = new TextBox[] { txtCalculatedVoltageR, txtCalculatedVoltageY, txtCalculatedVoltageB};
            //TextBox[] texboxobjectCurrent = new TextBox[] { txtCalculatedCurrentR, txtCalculatedCurrentY, txtCalculatedCurrentB};
            //TextBox[] texboxobjectActivePower = new TextBox[] { txtCalculatedActivePowerR, txtCalculatedActivePowerY, txtCalculatedActivePowerB };
            //TextBox[] texboxobjectReactive = new TextBox[] { txtCalculatedRectivePowerR, txtCalculatedRectivePowerY, txtCalculatedRectivePowerB };
            //TextBox[] texboxobjectTHDVoltage = new TextBox[] { txtCalculatedVolTHDR, txtCalculatedVolTHDY, txtCalculatedVolTHDB };
            //TextBox[] texboxobjectTHDCurrent = new TextBox[] { txtCalculatedVolTHDR, txtCalculatedVolTHDY, txtCalculatedVolTHDB };
            //TextBox[] texboxobjectNeutral = new TextBox[] { txtCalculatedNeutralCoef };
            //TextBox[] texboxobject = new TextBox[] {};
            List<byte> coffCode =new List<byte>{};
            List<byte> Calisetbyte = new List<byte>();
            coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_VoltageValue);
            coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_CurrentValue);
            coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_ActiveValue);
            coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_ReactiveValue);
            coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_FundamentalVoltage);
            coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_FundamentalCurrent);
            coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_Falcon2NeutralCofficient);
            coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_Falcon2TemperatureCofficient);
             
                int objCount = 0;
                //Calisetbyte.Add(0x02);//-----------Struct
                //Calisetbyte.Add(0x07);//-----------Struct Len
                for (int cccount = 0; cccount < coffCode.Count; cccount++)
                {
                    ushort CalculatedcoffR = 0;
                    ushort CalculatedcoffY = 0;
                    ushort CalculatedcoffB = 0; 
                    Calisetbyte.Add(0x02);//-----------Struct
                    if (cccount >= 6) Calisetbyte.Add(0x02);//-----------Struct Len
                    else Calisetbyte.Add(0x04);//-----------Struct Len
                    Calisetbyte.Add(0x11); //----------Cofficient Data type 
                    if (txtboxControl[objCount].Text.Trim().Length <= 0) Calisetbyte.Add(0x00);
                    else  Calisetbyte.Add(coffCode[cccount]);

                        if (objCount >= txtboxControl.Length) break;
                        if (coffCode[cccount] == 8) Calisetbyte.Add(0x10); //----------Data type //--Temperature data type is Unsigned.
                        else Calisetbyte.Add(0x12); //----------Data type 
                        if (ushort.TryParse(txtboxControl[objCount++].Text.Trim(), out CalculatedcoffR)) { };
                        Calisetbyte.Add(Convert.ToByte((CalculatedcoffR & 0xFF00) >> 8));
                        Calisetbyte.Add(Convert.ToByte(CalculatedcoffR & 0x00FF));
                        if (cccount >= 6) continue;  //-------For neutral & Temperature
                        Calisetbyte.Add(0x12); //----------Data type 
                        if (ushort.TryParse(txtboxControl[objCount++].Text.Trim(), out CalculatedcoffY)) { };
                         
                        Calisetbyte.Add(Convert.ToByte((CalculatedcoffY & 0xFF00) >> 8));
                        Calisetbyte.Add(Convert.ToByte(CalculatedcoffY & 0x00FF));
                        if (objCount >= txtboxControl.Length) break;
                        Calisetbyte.Add(0x12); //----------Data type 
                        if (ushort.TryParse(txtboxControl[objCount++].Text.Trim(), out CalculatedcoffB)) { };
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
            TextBox[] texboxobjectCToffSet = new TextBox[] { txtCalculatedVolTHDR, txtCalculatedVolTHDY, txtCalculatedVolTHDB };
            TextBox[] texboxobjectCToffSetandReactive = new TextBox[] { txtCalculatedRectivePowerR, txtCalculatedRectivePowerY, txtCalculatedRectivePowerB, txtCalculatedVolTHDR, txtCalculatedVolTHDY, txtCalculatedVolTHDB };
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
            else if (rd_temperature.Checked)
            {
                texboxobject = new TextBox[] { txtCalculatedtemperature };
                coffCode.Add(DLMSDataStracture.CalibrationDataStracture.CalibrationSet_Falcon2TemperatureCofficient);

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

        private void TextValueDataFormatCheck(TextBox objtextbox, long minvalue, long maxvalue)
        {
            double objdec;           
            try
            {
                if (double.TryParse(objtextbox.Text.Trim(), out objdec))
                {
                    long tempratedecimal = Convert.ToInt32(objtextbox.Text.Trim());
                  //  if (tempratedecimal <= maxvalue || tempratedecimal >= minvalue)  objtextbox.ForeColor = Color.Red;
                    if (tempratedecimal >= minvalue && tempratedecimal <= maxvalue) objtextbox.ForeColor = Color.Black;
                    else objtextbox.ForeColor = Color.Red;
                    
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
            
            TextValueDataFormatCheck(txtCalculatedVoltageR, minvalueVolt , maxvalueVolt);
        }

        private void txtCalculatedVoltageY_TextChanged(object sender, EventArgs e)
        {
           // TextValueDataFormatCheck(txtCalculatedVoltageY, 0xFFFF);
            TextValueDataFormatCheck(txtCalculatedVoltageY, minvalueVolt, maxvalueVolt);
        }

        private void txtCalculatedVoltageB_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedVoltageB, minvalueVolt, maxvalueVolt);
            //TextValueDataFormatCheck(txtCalculatedVoltageB, 0xFFFF);
        }

        private void txtCalculatedCurrentR_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedCurrentR, minvalueCurr, maxvalueCurr);
           // TextValueDataFormatCheck(txtCalculatedCurrentR, 0xFFFF);
        }

        private void txtCalculatedCurrentY_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedCurrentY, minvalueCurr, maxvalueCurr);
           // TextValueDataFormatCheck(txtCalculatedCurrentY, 0xFFFF);
        }

        private void txtCalculatedCurrentB_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedCurrentB, minvalueCurr, maxvalueCurr);
            //TextValueDataFormatCheck(txtCalculatedCurrentB, 0xFFFF);
        }

        private void txtCalculatedActivePowerR_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedActivePowerR, minvalueActivP, maxvalueActivP);
            //TextValueDataFormatCheck(txtCalculatedActivePowerR, 0xFFFF);
        }

        private void txtCalculatedActivePowerY_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedActivePowerY, minvalueActivP, maxvalueActivP);
           // TextValueDataFormatCheck(txtCalculatedActivePowerY, 0xFFFF);
        }

        private void txtCalculatedActivePowerB_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedActivePowerB, minvalueActivP, maxvalueActivP);
            //TextValueDataFormatCheck(txtCalculatedActivePowerB, 0xFFFF);
        }

        private void txtCalculatedRectivePowerR_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedRectivePowerR, minvalueReactivP, maxvalueReactivP);
           // TextValueDataFormatCheck(txtCalculatedRectivePowerR, 0xFFFF);
        }

        private void txtCalculatedRectivePowerY_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedRectivePowerY, minvalueReactivP, maxvalueReactivP);
           // TextValueDataFormatCheck(txtCalculatedRectivePowerY, 0xFFFF);
        }

        private void txtCalculatedRectivePowerB_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedRectivePowerB, minvalueReactivP, maxvalueReactivP);
           // TextValueDataFormatCheck(txtCalculatedRectivePowerB, 0xFFFF);
        }

        //private void txtCalculatedCToffsetR_TextChanged(object sender, EventArgs e)
        //{
        //    TextValueDataFormatCheck(txtCalculatedVolTHDR, 0x0A);
        //}

        //private void txtCalculatedCToffsetY_TextChanged(object sender, EventArgs e)
        //{
        //    TextValueDataFormatCheck(txtCalculatedVolTHDY, 0x0A);
        //}

        //private void txtCalculatedCToffsetB_TextChanged(object sender, EventArgs e)
        //{
        //    TextValueDataFormatCheck(txtCalculatedVolTHDB, 0x0A);
        //}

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
                txtStandCurrent.Text = "";
                txtStandActive.Text = "";
            }
        }

        private void btncoefficient_Click(object sender, EventArgs e)
        {
            try
            {
                grpCal.Enabled = false;
                isConstantOverFlow = false;
                TextBox[] txtbox = new TextBox[] { txtCalculatedVoltageR, txtCalculatedVoltageY, txtCalculatedVoltageB, txtCalculatedCurrentR, txtCalculatedCurrentY, txtCalculatedCurrentB, txtCalculatedActivePowerR, txtCalculatedActivePowerY, txtCalculatedActivePowerB, txtCalculatedRectivePowerR, txtCalculatedRectivePowerY, txtCalculatedRectivePowerB, txtCalculatedVolTHDR, txtCalculatedVolTHDY, txtCalculatedVolTHDB, txtCalculatedCurrTHDR, txtCalculatedCurrTHDY, txtCalculatedCurrTHDB, txtCalculatedNeutralCoef };
                texboxobjectVoltage = new TextBox[] { txtCalculatedVoltageR, txtCalculatedVoltageY, txtCalculatedVoltageB };
                texboxobjectCurrent = new TextBox[] { txtCalculatedCurrentR, txtCalculatedCurrentY, txtCalculatedCurrentB };
                texboxobjectActivePower = new TextBox[] { txtCalculatedActivePowerR, txtCalculatedActivePowerY, txtCalculatedActivePowerB };
                texboxobjectReactive = new TextBox[] { txtCalculatedRectivePowerR, txtCalculatedRectivePowerY, txtCalculatedRectivePowerB };
                texboxobjectTHDVoltage = new TextBox[] { txtCalculatedVolTHDR, txtCalculatedVolTHDY, txtCalculatedVolTHDB };
                texboxobjectTHDCurrent = new TextBox[] { txtCalculatedCurrTHDR, txtCalculatedCurrTHDY, txtCalculatedCurrTHDB };
                texboxobjectNeutral = new TextBox[] { txtCalculatedNeutralCoef };
                texboxobjecttemperature = new TextBox[] { txtCalculatedtemperature };

                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationSetOBIS, txtbox, null, 1, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute)) return;
               // parsecalibratitioncoeffdata();
               DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, txtboxControl, "0", 1M);
               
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

        private void parsecalibratitioncoeffdata()
        {
            int startindex = 25;

            TextBox[] txtbox = new TextBox[] { txtCalculatedVoltageR, txtCalculatedVoltageY, txtCalculatedVoltageB, txtCalculatedCurrentR, txtCalculatedCurrentY, txtCalculatedCurrentB, txtCalculatedActivePowerR, txtCalculatedActivePowerY, txtCalculatedActivePowerB, txtCalculatedRectivePowerR, txtCalculatedRectivePowerY, txtCalculatedRectivePowerB, txtCalculatedVolTHDR, txtCalculatedVolTHDY, txtCalculatedVolTHDB, txtCalculatedCurrTHDR, txtCalculatedCurrTHDY, txtCalculatedCurrTHDB, txtCalculatedNeutralCoef };

            for (int icount = 0; icount < txtbox.Count(); icount++)
            {
                
                if (icount < txtbox.Count() - 4)
                {
                    UInt16 uitemp = 0;
                    uitemp = BitConverter.ToUInt16(new byte[] { GlobalObjects.objSerialComm.ReceiveBuffer[startindex+1 ], GlobalObjects.objSerialComm.ReceiveBuffer[startindex] }, 0); startindex += 2;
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
                    startindex++;
                }
                else if (icount == txtbox.Count()-1)
                {
                    // Neutral Current Calculation Display
                    startindex++;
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
            if (rd_FundamentalTHD.Checked)
            {
                LoadActiveDefaultValue();
                objLI.DisplayStatusMsg("Run Meter At 240 V, 10 Amp, UPF", true);
                MessageBox.Show("Run Meter At 240 V, 10 Amp, UPF", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
               // txtStandActive.Text = "240000";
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

        private void rd_NuetralCalibration_CheckedChanged(object sender, EventArgs e)
        {
            LoadActiveDefaultValue();
           // LoadNeutralDefaultValue();
        }

        private void txtCalculatedVolTHDR_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedVolTHDR, minvalueFundamentalVolt, maxvalueFundamentalVolt);
        }

        private void txtCalculatedVolTHDY_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedVolTHDY, minvalueFundamentalVolt, maxvalueFundamentalVolt);
        }

        private void txtCalculatedVolTHDB_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedVolTHDB, minvalueFundamentalVolt, maxvalueFundamentalVolt);
        }

        private void txtCalculatedCurrTHDR_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedCurrTHDR, minvalueFundamentalCurr, maxvalueFundamentalCurr);
        }

        private void txtCalculatedCurrTHDY_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedCurrTHDY, minvalueFundamentalCurr, maxvalueFundamentalCurr);
        }

        private void txtCalculatedCurrTHDB_TextChanged(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtCalculatedCurrTHDB, minvalueFundamentalCurr, maxvalueFundamentalCurr);
        }



   }
}
