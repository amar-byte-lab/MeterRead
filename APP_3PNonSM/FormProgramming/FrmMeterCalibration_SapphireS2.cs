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
    public partial class FrmMeterCalibration_SapphireS2 : Form
    {
        
            LayerInterface objLI = new LayerInterface();
            public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
            public event UpdateMainMsgHandler UpdateMsg;
            UpdateEventArgs args = null;
            int sampleCount = 15;
            bool isConstantOverFlow = false;
            byte TestSampleByte = 0x00;
            TextBox[] objectMeterParameterTextbox;
            TextBox[] objectReferenceStandardTextbox;
            List<string> parameterList = new List<string>();
            Dictionary<int, string> calibrationParameterList = new Dictionary<int, string>();
            enum CalibrationParameterCode
            {
                Voltage=0x01,
                Current = 0x02,
                ActivePower = 0x03,
                ReactivePower = 0x04,
                NeutralCurrent = 0x0A,//10
                Temperature = 0x0C,//12
                SampleCount = 0x31//49
            }

            enum CalibrationCommandFlag
            {
                Init_Calibration = 0x00, // To Init sampling
                Set_Reset_Calibration = 0x01 // To Set or Reset Calibration
            }

            public FrmMeterCalibration_SapphireS2()
            {
                InitializeComponent();
                objectReferenceStandardTextbox = new TextBox[] { txtStandVoltage, txtStandCurrent, txtStandActive, txtStandReactive, txtStandneutal, txtStdTemprature, txtSampleCounts, txtStdPhaseAngle };
                calibrationParameterList.Add(1,"Voltage");
                calibrationParameterList.Add(2,"Current");
                calibrationParameterList.Add(3,"Active Power");
                calibrationParameterList.Add(4,"Reactive Power");
                calibrationParameterList.Add(5,"Fundamental Voltage");
                calibrationParameterList.Add(6,"Fundamental Active Power");
                calibrationParameterList.Add(7,"Fundamental Reactive Power");
                calibrationParameterList.Add(8,"Phase Compensation");
                calibrationParameterList.Add(9,"I-Offset");
                calibrationParameterList.Add(10,"I-Neutral");
                calibrationParameterList.Add(11,"I-Neutral Offset");
                calibrationParameterList.Add(12,"Temperature");
                calibrationParameterList.Add(13,"Checksum");
            }

            public void AddressForm_PingLed(object sender, UpdateEventArgs e)
            {
                args = new UpdateEventArgs(e.msg, e.isError);
                UpdateMsg(this, args);
            }

            private void FrmMeterCalibration_SapphireS2_Load(object sender, EventArgs e)
            {
                TestSampleByte = (byte)(sampleCount - 5);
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

            private void btnClose_Click(object sender, EventArgs e)
            {
                this.Close();
            }

            private void ResetOPScreen()
            {
                txtStandVoltage.ForeColor = Color.Black;
                txtStandCurrent.ForeColor = Color.Black;
                txtStandActive.ForeColor = Color.Black;
                txtStandReactive.ForeColor = Color.Black;
                txtStdPhaseAngle.ForeColor = Color.Black;
            }

            private void btnCalibrate_Click(object sender, EventArgs e)
            {
                ResetOPScreen();
                if (!IsValidPara()) return;
                if (MessageBox.Show("Please Check Reference Standard Value Settings !" + "\n\n" + "Do You Want To Continue With Existing Settings ? ", "PowerTool", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return; ;

                sampleCount = Convert.ToInt16(txtSampleCounts.Text) + 5;
                try
                {
                    grpCal.Enabled = false;
                    isConstantOverFlow = false;
                    if (!objLI.ConnectToMeter()) return;
                    this.Cursor = Cursors.WaitCursor;
                    if (rd_Reset.Checked)
                    {
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationGetOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, 0x08, Get_CalibrationBytes((byte)CalibrationCommandFlag.Set_Reset_Calibration), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                        objLI.DisplayStatusMsg("Calibration Rest - Done", false);
                    }
                    else
                    {
                        //------------------------Send command to start sampling----------------------
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationGetOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, 0x08, Get_CalibrationBytes((byte)CalibrationCommandFlag.Init_Calibration), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                        //--------------------------------Wait for sampling---------------------------
                        timerSampleWait.Enabled = true;
                        while (sampleCount > 0) { objLI.DisplayStatusMsg("Collecting Sample: Meter & GUI - Please Wait " + sampleCount.ToString() + " Sec.", false); Application.DoEvents(); }
                        //------------------Send calibration command once sampling time elapsed--------
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationGetOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, 0x08, Get_CalibrationBytes((byte)CalibrationCommandFlag.Set_Reset_Calibration), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                        objLI.DisplayStatusMsg("Meter Calibration - Done", false);
                    }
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

            private void btncoefficient_Click(object sender, EventArgs e)
            {
                try
                {
                    grpCal.Enabled = false;
                    isConstantOverFlow = false;
                    TextBox[] txtbox = new TextBox[] { }; 
                    if (!objLI.ConnectToMeter()) return;
                    this.Cursor = Cursors.WaitCursor;
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationSetOBIS, txtbox, null, 1, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute)) return;
                    //if (!objLI.ReadBlockFromMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationSetOBIS, txtbox, "0", 1M, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) return;
                    DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer);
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

            private bool IsValidPara()
            {
                long objlong;

                
                    TextValueonLength(txtStandVoltage, 5);
                    TextValueonLength(txtStandCurrent, 5);
                    TextValueonLength(txtStandActive, 6);
                    TextValueonLength(txtStandReactive, 6);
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
                 
                    
                    if (!long.TryParse(txtStandReactive.Text.Trim(), out objlong))
                    {
                        MessageBox.Show("Please Provide Valid Reference Standard Reactive Power ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        txtStandReactive.Focus();
                        return false;
                    }

                    if (!long.TryParse(txtStandneutal.Text.Trim(), out objlong))
                    {
                        MessageBox.Show("Please Provide Valid Reference Standard Neutral Current ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        txtStandneutal.Focus();
                        return false;
                    }
                    if (!long.TryParse(txtStdTemprature.Text.Trim(), out objlong))
                    {
                        MessageBox.Show("Please Provide Valid Temprature in °C", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        txtStdTemprature.Focus();
                        return false;
                    }
                    if (!long.TryParse(txtStdPhaseAngle.Text.Trim(), out objlong))
                    {
                        MessageBox.Show("Please Provide Valid Reference Standard Phase Angle ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        txtStdPhaseAngle.Focus();
                        return false;
                    }
                    if (!long.TryParse(txtSampleCounts.Text.Trim(), out objlong))
                    {
                        MessageBox.Show("Please Provide Valid Sample Counts ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        txtSampleCounts.Focus();
                        return false;
                    }

                return true;
            }

            /// <Calibration Read Structure>
            /// Calibration Parameters	     Tag	Tag	Parameter Code	Tag	R-Phase	    Tag	Y-Phase	    Tag	B-Phase
            ///Voltage	                    02 04	0x11	Code - 1	0x12	Value	0x12	Value	0x12	Value
            ///Current	                    02 04	0x11	Code - 2	0x12	Value	0x12	Value	0x12	Value
            ///P-Active	                    02 04	0x11	Code - 3	0x12	Value	0x12	Value	0x12	Value
            ///P-Reactive	                02 04	0x11	Code - 4	0x12	Value	0x12	Value	0x12	Value
            ///Fundamental Voltage	        02 04	0x11	Code - 5	0x12	Value	0x12	Value	0x12	Value
            ///Fundamental P-Active	        02 04	0x11	Code - 6	0x12	Value	0x12	Value	0x12	Value
            ///Fundamental P-Reactive	    02 04	0x11	Code - 7	0x12	Value	0x12	Value	0x12	Value
            ///Phase Compensation	        02 02	0x11	Code - 8	0x12	Value				
            ///I-Offset	                    02 02	0x11	Code -9	    0x12	Value	 	 	 	 
            ///I-Neutral	                02 02	0x11	Code -10	0x12	Value	 	 	 	 
            ///I-Neutral Offset	            02 02	0x11	Code -11	0x12	Value	
            /// </summary>
            /// <param name="receivedData"></param>
            /// <returns></returns>
            private void DisplayDatainControl(byte[] receivedData)
            {

                //string ss = "7ea08181000204015278d4e6e700c401c100096c020a0204110112413412413412413402041102123a25123a25123a250204110312131f12131f12131f0204110412b47812b47812b47802041108126101126101126101020411091200001200001200000202110a12c08f0202110b1200000202110c1200000202110d12000d6ec67e";
                //int countx = 0;
                //int countindex = 0;
                //while (countx < ss.Length / 2 - 1)
                //{
                //    receivedData[countx] = (byte)(Convert.ToInt32(ss.Substring(countindex, 2), 16));
                //    countindex += 2;
                //    countx++;
                //}
                try
                {
                    dataGridView1.RowCount = 1;
                    Application.DoEvents();
                    Application.DoEvents();
                    int startDataindx = 18;
                    string[] datavalue = new string[2];
                    if (receivedData[startDataindx++] == 0x09) //srtact
                    {
                        int lengthodstruct = receivedData[startDataindx++];//length of stract
                        startDataindx++;//srtact
                        int NoofParametersData = receivedData[startDataindx++];
                        int objCnt = 0;
                        while (objCnt < NoofParametersData)
                        {
                            startDataindx++;//srtact
                            int lengthodstructData = receivedData[startDataindx++];
                            int ValCnt = 0;
                            string[] RowsValue=new string[4];
                            while (ValCnt < lengthodstructData)
                            {
                                datavalue = DLMSDataStracture.DLMSDataFormator(receivedData, startDataindx, false);
                                if (datavalue != null & datavalue.Length >= 1)
                                {
                                   RowsValue[ValCnt] =(ValCnt ==0) ? datavalue[0] + " - " + calibrationParameterList[Convert.ToInt32( datavalue[0])] : RowsValue[ValCnt] = datavalue[0];
                                }
                                ValCnt++;
                                startDataindx = Convert.ToInt32(datavalue[1]);
                            }
                            dataGridView1.Rows.Add(RowsValue);
                            objCnt ++;
                        }
                    }
                    else MessageBox.Show("Noting to display, Invalid Data Structure Received !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                catch (Exception ex)
                {
                    objLI.DisplayStatusMsg("", false);
                    MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                }
            }
            private List<byte> GetParameterParsedValueList(string refValueValue, Byte SelectedDataType)
            {
                List<byte> valueList = new List<byte>();
                switch (SelectedDataType)
                {
                    case 0x06://Unsigned int 4 byte
                        Int32 parseValue = Int32.Parse(refValueValue, System.Globalization.NumberStyles.Integer);
                        valueList.Add(0x06);
                        valueList.Add( Convert.ToByte((parseValue & 0xFF000000) >> 24));
                        valueList.Add( Convert.ToByte((parseValue & 0xFF0000) >> 16));
                        valueList.Add( Convert.ToByte((parseValue & 0xFF00) >> 8));
                        valueList.Add( Convert.ToByte(parseValue & 0x00FF));
                        break;
                    case 0x11: //unsigned int 1 Byte
                        sbyte parseValuesByte = sbyte.Parse(refValueValue, System.Globalization.NumberStyles.Integer);
                        valueList.Add(0x11);
                        valueList.Add(Convert.ToByte(parseValuesByte));
                        break;
                    default:
                        break;
                }
                return valueList;
            }

            public List<byte> Get_CalibrationBytes(byte CalibrationCommandType)
            {
                string refValue="";
                List<byte> Calisetbyte = new List<byte>();
                Calisetbyte.Add(0x11);
                Calisetbyte.Add(CalibrationCommandType);
                int refStandardParaCount = 0;
                foreach (int parameterCode in Enum.GetValues(typeof(CalibrationParameterCode)))
                {
                    switch (parameterCode)
                    {
                        case (byte)CalibrationParameterCode.Voltage :
                        case (byte)CalibrationParameterCode.Current:
                        case (byte)CalibrationParameterCode.ActivePower:
                        case (byte)CalibrationParameterCode.ReactivePower:
                            Calisetbyte.Add(0x02);//-----------Struct
                            Calisetbyte.Add(0x04);//-----------Struct Len
                            Calisetbyte.Add(0x11); //----------Data type 
                            Calisetbyte.Add((byte)parameterCode);
                            refValue = (rd_Reset.Checked == true && parameterCode != (byte)CalibrationParameterCode.Voltage) ? "0" : objectReferenceStandardTextbox[refStandardParaCount].Text;
                            Calisetbyte.AddRange(GetParameterParsedValueList(refValue, 0x06));//R
                            Calisetbyte.AddRange(GetParameterParsedValueList(refValue, 0x06));//Y
                            Calisetbyte.AddRange(GetParameterParsedValueList(refValue, 0x06));//B
                            break;
                        case (byte)CalibrationParameterCode.NeutralCurrent:
                        case (byte)CalibrationParameterCode.Temperature:
                            Calisetbyte.Add(0x02);//-----------Struct
                            Calisetbyte.Add(0x02);//-----------Struct Len
                            Calisetbyte.Add(0x11); //----------Data type 
                            Calisetbyte.Add((byte)parameterCode);
                            refValue = (rd_Reset.Checked == true) ? "0" : objectReferenceStandardTextbox[refStandardParaCount].Text;
                            if ((refStandardParaCount + 1) == (byte)CalibrationParameterCode.SampleCount) Calisetbyte.AddRange(GetParameterParsedValueList(refValue, 0x11));
                            else Calisetbyte.AddRange(GetParameterParsedValueList(refValue, 0x06));
                            break;
                        case (byte)CalibrationParameterCode.SampleCount:
                            Calisetbyte.Add(0x02);//-----------Struct
                            Calisetbyte.Add(0x02);//-----------Struct Len
                            Calisetbyte.Add(0x11); //----------Data type 
                            Calisetbyte.Add((byte)parameterCode);
                            refValue = objectReferenceStandardTextbox[refStandardParaCount].Text;
                            Calisetbyte.AddRange(GetParameterParsedValueList(refValue, 0x11));
                            break;
                    }
                    refStandardParaCount++;
                }
                return Calisetbyte;
            }

            private void timerSampleWait_Tick(object sender, EventArgs e)
            {
                sampleCount--;
            }

            private void TextValueonLength(TextBox objtextbox, long minLen)
            {

                try
                {
                    int tempratedecimal = objtextbox.Text.Trim().Length;
                    if (tempratedecimal < minLen) objtextbox.ForeColor = Color.Red;
                    else objtextbox.ForeColor = Color.Black;


                }
                catch (Exception)
                {
                }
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
                    btnCalibrate.Text = "Reset Calibration";
                    objLI.DisplayStatusMsg("Run Meter At 240 Volt", true);
                    MessageBox.Show("Run Meter At 240 Volt", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
                else btnCalibrate.Text = "Calibrate";
            }

         

           

    }
}
