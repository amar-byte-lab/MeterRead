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
namespace App_1Phase
{
    public partial class FrmMeterCalibrationPhase2 : Form
    {
        long maxvalueVolt = 30000;
        long minvalueVolt = 24000;
        long maxvalueCurr = 5000;
        long minvalueCurr = 4000;
        long maxvalueActivP = 8000;
        long minvalueActivP = 7000;
      
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        int sampleCount = 15;
        bool isConstantOverFlow = false;
        byte TestSampleByte = 0x00;
        TextBox[] txtboxControl;
        enum CalibrationType 
        {
            ResetPhase = 0x01,
            InitPhaseCalibration = 0x02,
            PhaseCalibration = 0x03,
            InitPhaseCalibrationLag = 0x04,
            PhaseCalibrationLag = 0x05,
            ResetNeutral = 0x06,
            InitNeutralCalibration = 0x07,
            NeutralCalibration = 0x08,
            InitNeutrallagCalibrationLag = 0x09,
            NeutralCalibrationLag = 0x0A,
            TemperatureCalibration = 0x0B,
            WriteDefaultCalibrationAll = 0x0C,
            WriteDefaultCalibrationPhase = 0x0D,
            WriteDefaultCalibrationNeutral = 0x0E,
        };
        public FrmMeterCalibrationPhase2()
        {
            InitializeComponent();
            txtboxControl = new TextBox[] { txtMeterVoltage, txtMeterCurrent, txtMeterNeuCurrent, txtMeterPhaseActivePower, txtMeterNeuActivePower,txtMeterPhaseReactivePower,txtMeterNeuReactivePower,txtPhaseVtoICorrection,txtNeuVtoICorrection,txtMetertemperature };

            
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
            txtStandVoltage.Text = "23000";
            txtStandCurrent.Text = "10000";
            txtStandActive.Text = "230000";
            txtStandReactivePower.Text = "230000";
            txtStdSingedPF.Text = "1000";
             
        }
       

        private void LoadNeutralDefaultValue()
        {
            txtStandVoltage.Text = "23000";
            txtStandCurrent.Text = "10000";
            txtStandActive.Text = "230000";
            txtStandReactivePower.Text = "230000";
            txtStdSingedPF.Text = "1000";

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ResetOPScreen()
        {
            foreach (TextBox item in txtboxControl)
            {
                item.Text = "";
            }
             txtStandVoltage.ForeColor = Color.Black;
             txtStandCurrent.ForeColor = Color.Black;
             txtStandActive.ForeColor = Color.Black;
             txtStandReactivePower.ForeColor = Color.Black;
             txtStdSingedPF.ForeColor = Color.Black;
        }

        private void btnCalibrate_Click(object sender, EventArgs e)
        {
            ResetOPScreen();
            if (!IsValidPara()) return;
            if (MessageBox.Show("Please Check Reference Standard Value Settings !" + "\n\n" + "Do You Want To Continue With Existing Settings ? ", "PowerTool", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return; ;

            TextBox[] texboxobject = new TextBox[] {};
            sampleCount = Convert.ToInt16(txtSampleCounts.Text);
            TestSampleByte = (byte)sampleCount ;
            sampleCount += 5;//For timer only to execute command for sample collection

            try
            {
                grpCal.Enabled = false;
                isConstantOverFlow = false;
                List<byte> CaliByte;
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                //---------------------Reset to default Calibration as per selection and return --------------------------------------------
                if (rdDefault.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationGetOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, 0x06, Get_SetCalibrationByte(false, true), DLMSDataStracture.DataStractureRequest.SetRequest_Normal))
                        objLI.DisplayStatusMsg("Calibration Reset To Default - Fail", true);
                    else objLI.DisplayStatusMsg("Calibration Reset To Default - Done", false);
                    return; 
                }
                /*------------------Always Rest calibration if selected option is Reset only OR selected calibration is PHASE/NEUTRAL on UPF*/
                if (!chkLag.Checked && !rd_ActionTemprature.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationGetOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, 0x06, Get_SetCalibrationByte(false, true), DLMSDataStracture.DataStractureRequest.SetRequest_Normal))
                        return;
                    objLI.DisplayStatusMsg("Calibration Reset - Done", false);
                }
                if (rd_Resets.Checked) return;//----Return only incase of Manual Rest Selected-----
                if (!rd_ActionTemprature.Checked)
                {
                  /*------------------Send Init Command to Meter & wait for sampling--------------*/
                   CaliByte = Get_SetCalibrationByte(true, false);
                   if (CaliByte == null) return;
                   if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationGetOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationSet_DataType, 0x06, CaliByte, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) 
                        return;
                   timerSampleWait.Enabled = true;
                   if (rd_ActionTemprature.Checked) sampleCount = 1;
                   while (sampleCount > 0) { objLI.DisplayStatusMsg("Collecting Sample From Reference - Please Wait " + sampleCount.ToString() + " Sec.", false); Application.DoEvents(); }
                }
                /*--Send Reference average sample value To Meter for calibration, In Case of This GUI, reference standard value will be send as it is--*/       
                CaliByte = Get_SetCalibrationByte(false,false);
                if (CaliByte == null) return;
                if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationGetOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationSet_DataType, 0x06, CaliByte, DLMSDataStracture.DataStractureRequest.SetRequest_Normal))
                   return;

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
            if (rd_Resets.Checked && (!rd_ActionPhase.Checked && !rd_ActionNeutral.Checked))
            {
                MessageBox.Show("Please Select an Action To Reset", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            if (rd_Calibration.Checked && (!rd_ActionPhase.Checked && !rd_ActionNeutral.Checked && !rd_ActionTemprature.Checked))
            {
                MessageBox.Show("Please Select an Action To Calibrate", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            if (!long.TryParse(txtSampleCounts.Text.Trim(), out objlong))
            {
                MessageBox.Show("Please Provide Valid No. of sample Counts", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                txtSampleCounts.Focus();
                return false;
            }
            if (rd_ActionTemprature.Checked)
            {
                decimal objdec;
                if (!decimal.TryParse(txtRefTemperature.Text.Trim(), out objdec))
                {
                    MessageBox.Show("Please Provide Valid Reference Temperature between 0-999 degree ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    txtRefTemperature.Focus();
                    return false;
                }
                if (objdec > 999 || objdec < 0)
                {
                    MessageBox.Show("Please Provide Valid Reference Temperature between 0-999", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    txtRefTemperature.Focus();
                    return false;
                }

            }
            if (rd_Resets.Checked)
            {
                TextValueonLength(txtStandVoltage, 5);
                TextValueonLength(txtStandCurrent, 5);
                TextValueonLength(txtStandActive, 6);
                TextValueonLength(txtStandReactivePower, 6);
                TextValueonLength(txtStdSingedPF, 5);

               
                if (!long.TryParse(txtStandActive.Text.Trim(), out objlong))
                {
                    MessageBox.Show("Please Provide Valid Reference Standard Active Power ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    txtStandActive.Focus();
                    return false;
                }

              }
            else if (rd_Calibration.Checked)
            {
                TextValueonLength(txtStandVoltage, 5);
                
               
                    if (!long.TryParse(txtStandVoltage.Text.Trim(), out objlong))
                    {
                        MessageBox.Show("Please Provide Valid Reference Standard Voltage ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        txtStandVoltage.Focus();
                        return false;
                    }
                    if (rd_ActionPhase.Checked)
                    {
                        TextValueonLength(txtStandCurrent, 5);
                        if (!long.TryParse(txtStandCurrent.Text.Trim(), out objlong))
                        {
                            MessageBox.Show("Please Provide Valid Reference Standard Current ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            txtStandCurrent.Focus();
                            return false;
                        }
                    }
                    
                        TextValueonLength(txtStandActive, 6);
                        if (!long.TryParse(txtStandActive.Text.Trim(), out objlong))
                        {
                            MessageBox.Show("Please Provide Valid Reference Standard Active Power ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            txtStandActive.Focus();
                            return false;
                        }
                        TextValueonLength(txtStandReactivePower, 6);
                        if (!long.TryParse(txtStandReactivePower.Text.Trim(), out objlong))
                        {
                            MessageBox.Show("Please Provide Valid Reference Standard Reactive Power ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            txtStandReactivePower.Focus();
                            return false;
                        }
                    if (chkLag.Checked)
                    {
                        TextValueonLength(txtStdSingedPF, 6);
                        if (!long.TryParse(txtStdSingedPF.Text.Trim(), out objlong))
                        {
                            MessageBox.Show("Please Provide Valid Reference Standard Singed PF Value ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            txtStdSingedPF.Focus();
                            return false;
                        }
                    }
            }
            return true;
        }
         

        public List<byte> Get_SetCalibrationByte(bool isInitCalibration, bool isCalibrationResetCommand)
        {
           
            List<byte> coffCode =new List<byte>{};
            List<byte> Calisetbyte = new List<byte>();
         
                    //Calisetbyte.Add(0x02);//-----------Struct
                    //Calisetbyte.Add(0x06);//-----------Struct Len
                    Calisetbyte.Add(0x11); //----------Cofficient Data type 

                    if (rdDefault.Checked)
                    {
                        if (rdDefault.Checked && rd_ActionPhase.Checked) Calisetbyte.Add((byte)CalibrationType.WriteDefaultCalibrationPhase);
                        else if (rdDefault.Checked && rd_ActionNeutral.Checked) Calisetbyte.Add((byte)CalibrationType.WriteDefaultCalibrationNeutral);
                        else if (rdDefault.Checked && rd_DefaultAll.Checked) Calisetbyte.Add((byte)CalibrationType.WriteDefaultCalibrationAll);
                        else return null;
                    }
                    else
                    {
                        if (isCalibrationResetCommand && rd_ActionPhase.Checked) Calisetbyte.Add((byte)CalibrationType.ResetPhase);
                        else if (isCalibrationResetCommand && rd_ActionNeutral.Checked) Calisetbyte.Add((byte)CalibrationType.ResetNeutral);

                        else if (rd_Calibration.Checked && rd_ActionPhase.Checked && chkLag.Checked && isInitCalibration) Calisetbyte.Add((byte)CalibrationType.InitPhaseCalibrationLag);
                        else if (rd_Calibration.Checked && rd_ActionPhase.Checked && chkLag.Checked) Calisetbyte.Add((byte)CalibrationType.PhaseCalibrationLag);

                        else if (rd_Calibration.Checked && rd_ActionPhase.Checked && isInitCalibration) Calisetbyte.Add((byte)CalibrationType.InitPhaseCalibration);
                        else if (rd_Calibration.Checked && rd_ActionPhase.Checked) Calisetbyte.Add((byte)CalibrationType.PhaseCalibration);

                        else if (rd_Calibration.Checked && rd_ActionNeutral.Checked && chkLag.Checked && isInitCalibration) Calisetbyte.Add((byte)CalibrationType.InitNeutrallagCalibrationLag);
                        else if (rd_Calibration.Checked && rd_ActionNeutral.Checked && chkLag.Checked) Calisetbyte.Add((byte)CalibrationType.NeutralCalibrationLag);

                        else if (rd_Calibration.Checked && rd_ActionNeutral.Checked && isInitCalibration) Calisetbyte.Add((byte)CalibrationType.InitNeutralCalibration);
                        else if (rd_Calibration.Checked && rd_ActionNeutral.Checked) Calisetbyte.Add((byte)CalibrationType.NeutralCalibration);

                        else if (rd_Calibration.Checked && rd_ActionTemprature.Checked) Calisetbyte.Add((byte)CalibrationType.TemperatureCalibration);
                        else return null;//--No Action selected
                    }
                    //-----------Data Byte-1-----------------------------------------
                    string ReferenceValue = txtStandVoltage.Text;
                    if (isInitCalibration) ReferenceValue = txtSampleCounts.Text;
                    if (rd_ActionTemprature.Checked) ReferenceValue = txtRefTemperature.Text;
                    List<byte> TempcoffCode = Get_SetCalibrationNeutralByte(0x12, ReferenceValue, isCalibrationResetCommand);
                    foreach (byte item in TempcoffCode) Calisetbyte.Add(item);

                    //-----------Data Byte-2-----------------------------------------
                    if (isInitCalibration) ReferenceValue = "0";       
                    else ReferenceValue = txtStandCurrent.Text;
                    TempcoffCode = Get_SetCalibrationNeutralByte(0x12, ReferenceValue, isCalibrationResetCommand);//-----------Data Byte-1
                    foreach (byte item in TempcoffCode) Calisetbyte.Add(item);

                    //-----------Data Byte-3-----------------------------------------
                    ReferenceValue = txtStandActive.Text;
                    TempcoffCode = Get_SetCalibrationNeutralByte(0x06, ReferenceValue, isCalibrationResetCommand);//-----------Data Byte-2
                    foreach (byte item in TempcoffCode) Calisetbyte.Add(item);

                    //-----------Data Byte-4-----------------------------------------
                    ReferenceValue = txtStdSingedPF.Text;
                    TempcoffCode = Get_SetCalibrationNeutralByte(0x10, ReferenceValue, isCalibrationResetCommand);//-----------Data Byte-3
                    foreach (byte item in TempcoffCode) Calisetbyte.Add(item);

                    //-----------Data Byte-5-----------------------------------------
                    ReferenceValue = txtStandReactivePower.Text;
                    TempcoffCode = Get_SetCalibrationNeutralByte(0x06, ReferenceValue, isCalibrationResetCommand);//-----------Data Byte-4
                    foreach (byte item in TempcoffCode) Calisetbyte.Add(item);
               return Calisetbyte;
        }

        // For Neutral
        public List<byte> Get_SetCalibrationNeutralByte(byte dataType, string cofficient, bool isCalibrationResetCommand)
        {
           
            List<byte> coffCode = new List<byte> { };
            switch (dataType)
            {
                case 0x12:
                    coffCode.Add(0x12);//-----------long unsigned
                    if (isCalibrationResetCommand)
                    {
                        coffCode.Add(0x00); coffCode.Add(0x00);
                    }
                    else
                    {
                        UInt16 CalculatedcoffN = Convert.ToUInt16(cofficient.Trim());
                        coffCode.Add(Convert.ToByte((CalculatedcoffN & 0xFF00) >> 8));
                        coffCode.Add(Convert.ToByte(CalculatedcoffN & 0x00FF));
                    }
                    break;
                case 0x10:
                    coffCode.Add(0x10);//----------- long 
                    if (isCalibrationResetCommand)
                    {
                        coffCode.Add(0x00); coffCode.Add(0x00);
                    }
                    else
                    {
                        Int16 CalculatedcoffN = Convert.ToInt16(cofficient.Trim());
                        coffCode.Add(Convert.ToByte((CalculatedcoffN & 0xFF00) >> 8));
                        coffCode.Add(Convert.ToByte(CalculatedcoffN & 0x00FF));
                    }
                    break;
                case 0x06:
                    coffCode.Add(0x06);//-----------double long unsigned
                    if (isCalibrationResetCommand)
                    {
                        coffCode.Add(0x00); coffCode.Add(0x00); coffCode.Add(0x00); coffCode.Add(0x00);
                    }
                    else
                    {
                        UInt32 CalculatedcoffN = Convert.ToUInt32(cofficient.Trim());
                        coffCode.Add(Convert.ToByte((CalculatedcoffN & 0xFF000000) >> 24));
                        coffCode.Add(Convert.ToByte((CalculatedcoffN & 0xFF0000) >> 16));
                        coffCode.Add(Convert.ToByte((CalculatedcoffN & 0xFF00) >> 8));
                        coffCode.Add(Convert.ToByte(CalculatedcoffN & 0x00FF));
                    }
                    break;
            }
            return coffCode;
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
        private void txtCalculatedCurrentR_TextChanged(object sender, EventArgs e)
        {
            //TextValueDataFormatCheck(txtMeterNeuActivePower, minvalueCurr, maxvalueCurr);
           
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

        private void rd_ActionPhase_CheckedChanged(object sender, EventArgs e)
        {
            if (rd_ActionPhase.Checked && rd_Calibration.Checked)
            {
                 if(rd_Calibration.Checked)chkLag.Enabled = true;  
                LoadActiveDefaultValue();
                if (chkLag.Checked)
                {
                    objLI.DisplayStatusMsg("Run Meter At 230 V, 10 Amp, 0.5 lag", true);
                    MessageBox.Show("Run Meter At 230 V, 10 Amp, 0.5 lag", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    objLI.DisplayStatusMsg("Run Meter At 230 V, 10 Amp, UPF", true);
                    MessageBox.Show("Run Meter At 230 V, 10 Amp, UPF", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        private void rd_ActionNeutral_CheckedChanged(object sender, EventArgs e)
        {
            if (rd_ActionNeutral.Checked && rd_Calibration.Checked)
            {
                if (rd_Calibration.Checked) chkLag.Enabled = true; 
                LoadNeutralDefaultValue();
                if (chkLag.Checked)
                {
                    objLI.DisplayStatusMsg("Run Meter At 230 V, 10 Amp, 0.5 lag", true);
                    MessageBox.Show("Run Meter At 230 V, 10 Amp, 0.5 lag", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    objLI.DisplayStatusMsg("Run Meter At 230 V, 10 Amp, UPF", true);
                    MessageBox.Show("Run Meter At 230 V, 10 Amp, UPF", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                
            }
        }

        private void btncoefficient_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (TextBox item in txtboxControl) item.Text = "";
                
                grpCal.Enabled = false;
                isConstantOverFlow = false;
                TextBox[] txtbox = new TextBox[] { };
                
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                
               if (!objLI.ReadByteFromMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationSetOBIS, txtbox, null, 1, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute)) return;
               parsecalibratitioncoeffdata();
               //DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, txtbox, "0", 1M);
               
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
            int startindex = 20;

            TextBox[] txtbox = txtboxControl;

            for (int icount = 0; icount < txtbox.Count(); icount++)
            {

                if (icount <= txtbox.Count() - 4)
                {
                    UInt32 uitemp = BitConverter.ToUInt32(new byte[] { GlobalObjects.objSerialComm.ReceiveBuffer[startindex], GlobalObjects.objSerialComm.ReceiveBuffer[startindex + 1], GlobalObjects.objSerialComm.ReceiveBuffer[startindex + 2], GlobalObjects.objSerialComm.ReceiveBuffer[startindex + 3] }, 0); startindex += 4;
                    txtbox[icount].Text = uitemp.ToString();

                }
                else
                {
                    UInt16 uitemp = BitConverter.ToUInt16(new byte[] { GlobalObjects.objSerialComm.ReceiveBuffer[startindex], GlobalObjects.objSerialComm.ReceiveBuffer[startindex + 1] }, 0); startindex += 2;
                    txtbox[icount].Text = uitemp.ToString();
                }
                
                 
            }
        }


        private void rd_ActionTemprature_CheckedChanged(object sender, EventArgs e)
        {
            if (rd_ActionTemprature.Checked){ chkLag.Checked = false; chkLag.Enabled = false;}
        }

        private void rd_Resets_CheckedChanged(object sender, EventArgs e)
        {
            if (rd_Resets.Checked) { btnCalibrate.Text = "Reset"; rd_DefaultAll.Checked = false; rd_DefaultAll.Enabled = false; rd_ActionTemprature.Checked = false; rd_ActionTemprature.Enabled = false; chkLag.Enabled = false; }
        }

        private void rd_Calibration_CheckedChanged(object sender, EventArgs e)
        {
            btnCalibrate.Text = "Calibrate"; rd_ActionTemprature.Enabled = true; chkLag.Enabled = true; rd_DefaultAll.Checked = false; rd_DefaultAll.Enabled = false;
        }
        private void rdDefault_CheckedChanged(object sender, EventArgs e)
        {
            if (rdDefault.Checked) { btnCalibrate.Text = "Reset To Default"; rd_DefaultAll.Enabled = true; rd_ActionTemprature.Checked = false; rd_ActionTemprature.Enabled = false; chkLag.Enabled = false; }
       
        }
  

   }
}
