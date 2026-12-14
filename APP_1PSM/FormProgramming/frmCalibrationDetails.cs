/*--------------------------------------------------------------------------------------------------------------------------------------------------------/
* Work File      : frmCalibrationDetails.cs
* Date Started   : 14/10/2013
* Date Completed : 21/10/2013
* Project        : DLMS-PT Software Tools
* Copyright      : Landis + Gyr
* Revision       : 0.17
* Author         : Balgovind Gupta
* Last Modified  :
* Discription    : Calibrate the meter useing GUI with reference Standards , Calibration Constant & Calculation of Cofficient are same as E150
*                                     
----------------------------------------------------------------------------------------------------------------------------------------------------------*/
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
using SerialCommunication;
using Utilities;
using ApplicationInterface;
namespace App_1Phase.FormsInitialisation
{
    public partial class frmCalibrationDetails : Form
    {
        CalibrationConstants_1Phase objcalconstant = new CalibrationConstants_1Phase();      
        frmErrDeatils objErrDetails = new frmErrDeatils();
        IECSerialComm objSerialComm = new IECSerialComm();

        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;

        public int CaliPhaseFlg = 0;
        public int CaliNeutralFlg = 0;        
        bool isValid;
        bool reset = false;
        public frmCalibrationDetails()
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
            rdPmax.Checked = false;
            rdMgThreshold.Checked = false;
            rdMagnetCalibration.Checked = false;
         
            Option_Neutral.Enabled = false;
            Option_NeutralCurrent.Enabled = false;
            option_Phase.Enabled = false;
            Option_Phasecurrent.Enabled = false;
            Option_voltage.Enabled = false;
            //cmdWrite.Enabled = false;
            btnread.Enabled = false;
            btncalculate.Enabled = false;
            btncalibrate.Enabled = false;
            btnReset.Enabled = false;
            grpParameters.Enabled = true;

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
            txt_Voltage.ForeColor = Color.Black;
            txt_phaseCurrent.ForeColor = Color.Black;
            txt_NeutralCurrent.ForeColor = Color.Black;
            ReadCalibration();
        }

        private void ReadCalibration()
        {

            this.Cursor = Cursors.WaitCursor;
            grpCalibrationDetails.Enabled = false;
           
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                TextBox[] texobj = new TextBox[] { txt_Voltage };
                if (!Option_voltage.Checked && !Option_Phasecurrent.Checked && !Option_NeutralCurrent.Checked && !rdMgThreshold.Checked && !rdPmax.Checked && !rdTemperature.Checked)
                {
                    objLI.DisplayStatusMsg("Select at Least one option to Read Data !", true);
                    return;
                }

                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (Option_voltage.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationVoltageReadOBIS, texobj, "0", 100M, DLMSDataStracture.CalibrationDataStracture.CalibrationNonPowerReadClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute)) { btnread.Focus(); return; }
                    DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, texobj, "0.00", 100M);
                }
                else if (Option_Phasecurrent.Checked)
                {
                    texobj = new TextBox[] { txt_phaseCurrent };
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationPhaseCurrentReadOBIS, texobj, "0", 100M, DLMSDataStracture.CalibrationDataStracture.CalibrationNonPowerReadClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute)) { btnread.Focus(); return; }
                    DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, texobj, "0.000", 1000M);
                }
                else if (Option_NeutralCurrent.Checked)
                {
                    texobj = new TextBox[] { txt_NeutralCurrent };
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationNeutralCurrentReadOBIS, texobj, "0", 100M, DLMSDataStracture.CalibrationDataStracture.CalibrationNonPowerReadClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute)) { btnread.Focus(); return; }
                    DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, texobj, "0.000", 1000M);
                }
                else if (rdMgThreshold.Checked)
                {
                    texobj = new TextBox[] { txtmgtThreshold };
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.MagnetThreshouldDataStracture.MagnetThreshouldOBIS, texobj, "0", 1M, DLMSDataStracture.MagnetThreshouldDataStracture.MagnetThreshouldClassID, DLMSDataStracture.MagnetThreshouldDataStracture.MagnetThreshouldValueAttribute)) { btnread.Focus(); return; }
                    DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, texobj, "0", 1M);
                }
                else if (rdPmax.Checked)
                {
                    texobj = new TextBox[] { }; 
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.PmaxDataStracture.PmaxOBIS, texobj, "0", 1M, DLMSDataStracture.PmaxDataStracture.PmaxClassID, DLMSDataStracture.PmaxDataStracture.PmaxValueAttribute)) { btnread.Focus(); return; }
                    DisplayPmax(GlobalObjects.objSerialComm.ReceiveBuffer);
                }
                else if (rdTemperature.Checked)
                {
                    txtTemperature.Text = "";
                    TextBox[] txtboxobject = new TextBox[] { };
                    objLI.DisplayStatusMsg("Reading Temperature ...", false);
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationTemperatureOBIS, txtboxobject, "0", 100M, DLMSDataStracture.CalibrationDataStracture.CalibrationNonPowerReadClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute)) { btnread.Focus(); return; }
                    int compValue = 0;
                    compValue = (compValue | (int)GlobalObjects.objSerialComm.ReceiveBuffer[19]) << 8;
                    compValue = (compValue | (int)GlobalObjects.objSerialComm.ReceiveBuffer[20]);
                    decimal meterTemperature = compValue / 10M;
                    txtTemperature.Text = meterTemperature.ToString("0.0");
                     
                }

                btncalibrate.Enabled = true;
                objLI.DisplayStatusMsg("Reading Data Succesfully !", false);
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString());
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                objSerialComm.flgReadFlag = false;
                grpCalibrationDetails.Enabled = true;
            }
        }

        private void btncalibrate_Click(object sender, EventArgs e)
        {
            try
            {                
                isValid = true;
                btncalculate_Click(this, e);
                if (isValid == false) return;
                string CalFactorCmd = string.Empty;
                string CalAddressCmd = string.Empty;
                if (!IsValidateCali()) return;
                if (!IsValidCaliData()) return;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                Application.DoEvents();
                grpCalibrationDetails.Enabled = false;
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;    
           
                if (Option_voltage.Checked)
                {
                    objLI.DisplayStatusMsg("Calibrating Voltage...", false);
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCaliBytes(txt_calvoltage, 0x06, DLMSDataStracture.CalibrationDataStracture.CalibrationFactorIentifier_Voltage), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                if (Option_Phasecurrent.Checked)
                {
                    objLI.DisplayStatusMsg("Calibrating Phase Current...", false);
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCaliBytes(txt_calPC, 0x06, DLMSDataStracture.CalibrationDataStracture.CalibrationFactorIentifier_PhaseCurrent), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                if (Option_NeutralCurrent.Checked)
                {
                    objLI.DisplayStatusMsg("Calibrating Neutral Current...", false);
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCaliBytes(txt_calNC, 0x06, DLMSDataStracture.CalibrationDataStracture.CalibrationFactorIentifier_NeutralCurrent), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;

                }
                //Phase Power Calibration
                if (option_Phase.Checked && CaliPhaseFlg == 0)
                {
                    objLI.DisplayStatusMsg("Calibrating Phase Energy...", false);
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCaliBytes(txt_calPhase, 0x06, DLMSDataStracture.CalibrationDataStracture.CalibrationFactorIentifier_PhaseEnergy), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                if (option_Phase.Checked && CaliPhaseFlg == 1)
                {
                    objLI.DisplayStatusMsg("Calibrating Phase Phase...", false);
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCaliBytes(txt_calPhase, 0x06, DLMSDataStracture.CalibrationDataStracture.CalibrationFactorIentifier_PhaseAngle), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                    option_Phase.Checked = false;
                }
                //Neutral Power Calibration
                if (Option_Neutral.Checked && CaliNeutralFlg == 0)
                {
                    objLI.DisplayStatusMsg("Calibrating Neutral Energy...", false);
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCaliBytes(txt_calNeutral, 0x06, DLMSDataStracture.CalibrationDataStracture.CalibrationFactorIentifier_Neutral_P_1WH), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;

                }
                if (Option_Neutral.Checked && CaliNeutralFlg == 1)
                {
                    objLI.DisplayStatusMsg("Calibrating Neutral Lower Range...", false);
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCaliBytes(txt_calNeutral, 0x06, DLMSDataStracture.CalibrationDataStracture.CalibrationFactorIentifier_Neutral_P_MagSlope_Low), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                if (Option_Neutral.Checked && CaliNeutralFlg == 2)
                {
                    objLI.DisplayStatusMsg("Calibrating Neutral Phase...", false);
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCaliBytes(txt_calNeutral, 0x06, DLMSDataStracture.CalibrationDataStracture.CalibrationFactorIentifier_Neutral_IS_Delay), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                    Option_Neutral.Checked = false;
                }
                if (rdMagnetCalibration.Checked)
                {
                    objLI.DisplayStatusMsg("Calibrating Magnet...", false);
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCaliBytes(null, 0x06, DLMSDataStracture.CalibrationDataStracture.CalibrationFactorIentifier_Magnet), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                    
                }
                if (rdMgThreshold.Checked)
                {
                    objLI.DisplayStatusMsg("Writting Magnet Threshold...", false);
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.MagnetThreshouldDataStracture.MagnetThreshouldValueAttribute, DLMSDataStracture.MagnetThreshouldDataStracture.MagnetThreshouldOBIS, DLMSDataStracture.MagnetThreshouldDataStracture.MagnetThreshouldClassID, DLMSDataStracture.MagnetThreshouldDataStracture.MagnetThreshouldDataType, DLMSDataStracture.MagnetThreshouldDataStracture.MagnetThreshouldDataLength, GetMgtThreshouldBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;

                }
                if (rdPmax.Checked)
                {
                    objLI.DisplayStatusMsg("Writting Pmax ...", false);
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.PmaxDataStracture.PmaxValueAttribute, DLMSDataStracture.PmaxDataStracture.PmaxOBIS, DLMSDataStracture.PmaxDataStracture.PmaxClassID, DLMSDataStracture.PmaxDataStracture.PmaxDataType, DLMSDataStracture.PmaxDataStracture.PmaxDataLength, GetPMaxBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;

                }
                if (rdTemperature.Checked)
                {
                    TextBox[] txtboxobject = new TextBox[] { };
                    objLI.DisplayStatusMsg("Reading Temperature ...", false);
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationTemperatureOBIS, txtboxobject, "0", 100M, DLMSDataStracture.CalibrationDataStracture.CalibrationNonPowerReadClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute)) { btnread.Focus(); return; }
                    if (!DisplayTemperature(GlobalObjects.objSerialComm.ReceiveBuffer))
                    {
                        objLI.DisplayStatusMsg("Invalid Meter/Input Temperature ...", true);
                        return;
                    }
                    
                    objLI.DisplayStatusMsg("Writting Temperature ...", false);
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetCaliBytes(txtCalTemperature, 0x06, DLMSDataStracture.CalibrationDataStracture.CalibrationFactorIentifier_Temperature), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;

                }
                if (option_Phase.Checked && CaliPhaseFlg == 0) CaliPhaseFlg++;
                else CaliPhaseFlg = 0;
                if (Option_Neutral.Checked && CaliNeutralFlg <= 1) CaliNeutralFlg++;
                else CaliNeutralFlg = 0;
                if (rdPmax.Checked || rdMgThreshold.Checked) objLI.DisplayStatusMsg("Writting Data Succesfully !", false);
                else objLI.DisplayStatusMsg("Meter Calibrated Succesfully !", false);
                WriteCalibrationImputCheck();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpCalibrationDetails.Enabled = true;
            }
        }

        private void DisplayPmax(byte[] receivedData)
        {

            int compValue = ((int)receivedData[19]);
            cmbPmax.Text = Convert.ToString(compValue);

        }

        private bool DisplayTemperature(byte[] receivedData)
        {
            int compValue = 0;
            decimal objdec;
            if (!decimal.TryParse(txtTemperature.Text, out objdec)) return false;
            compValue = (compValue | (int)receivedData[19]) << 8;
            compValue = (compValue | (int)receivedData[20]);
            decimal meterTemperature = compValue / 10M;
            if (meterTemperature < 0 || meterTemperature > 100) return false;
            decimal refTemperature = Convert.ToDecimal(txtTemperature.Text);
            decimal calculatedTemprature = refTemperature - meterTemperature;
            Int16 calculatedTemperatureCofficient = Convert.ToInt16((calculatedTemprature * 10M) + 338); //--Temperature offset for Smart meter 1P  = 338 as per latest design
            txtCalTemperature.Text = calculatedTemperatureCofficient.ToString();
            return true;
        }

        private void DisplayDatainControl(byte[] receivedData, TextBox[] txtboxobject, string displayFormat, decimal emf)
        {
            try
            {
                int startDataindx = 18;
                string[] TamperpersistanceTime = new string[8];
                int stractcount = 0;
                if (receivedData[startDataindx] == 0x02) //srtact
                {
                    stractcount = 0;
                    int lengthodstruct = receivedData[startDataindx++];//length of stract
                    while (stractcount < lengthodstruct)
                    {
                        if (receivedData[startDataindx] == 18)//unsigned 2 byte
                        {
                            startDataindx++;
                            TamperpersistanceTime[0] = receivedData[startDataindx++].ToString("X").PadLeft(2, '0');
                            TamperpersistanceTime[1] = receivedData[startDataindx++].ToString("X").PadLeft(2, '0');
                            txtboxobject[stractcount].Text = (Convert.ToInt32((TamperpersistanceTime[0] + TamperpersistanceTime[1]), 16) / emf).ToString(displayFormat);
                        }
                        else if (receivedData[startDataindx] == 17)//unsigned long 1 byte
                        {
                            startDataindx++;
                            TamperpersistanceTime[0] = receivedData[startDataindx++].ToString("X").PadLeft(2, '0');
                            txtboxobject[stractcount].Text = (Convert.ToInt32((TamperpersistanceTime[0]), 16) / emf).ToString(displayFormat);

                        }
                        stractcount++;
                    }

                }
                else if (receivedData[startDataindx] == 0x06) //Double Long unsigned 4 byte
                {
                    stractcount = 0;
                    startDataindx++;
                    TamperpersistanceTime[0] =  receivedData[startDataindx++].ToString("X").PadLeft(2,'0');
                    TamperpersistanceTime[1] = receivedData[startDataindx++].ToString("X").PadLeft(2, '0');
                    TamperpersistanceTime[2] = receivedData[startDataindx++].ToString("X").PadLeft(2, '0');
                    TamperpersistanceTime[3] = receivedData[startDataindx++].ToString("X").PadLeft(2, '0');
                    txtboxobject[stractcount].Text = (Convert.ToInt32((TamperpersistanceTime[0] + TamperpersistanceTime[1] + TamperpersistanceTime[2] + TamperpersistanceTime[3]), 16) / emf).ToString(displayFormat);
                    
                }
                else if (receivedData[startDataindx] == 0x12) //unsigned 2 byte
                {
                    stractcount = 0;                        
                    startDataindx++;
                    TamperpersistanceTime[0] = receivedData[startDataindx++].ToString("X").PadLeft(2, '0');
                    TamperpersistanceTime[1] = receivedData[startDataindx++].ToString("X").PadLeft(2, '0');
                    txtboxobject[stractcount].Text = (Convert.ToInt32((TamperpersistanceTime[0] + TamperpersistanceTime[1]), 16) / emf).ToString(displayFormat);
                
                }
                else if (receivedData[startDataindx] == 0x11) //unsigned 1 byte
                {
                    stractcount = 0;
                    startDataindx++;
                    TamperpersistanceTime[0] = receivedData[startDataindx++].ToString("X").PadLeft(2, '0');                   
                    txtboxobject[stractcount].Text = (Convert.ToInt32((TamperpersistanceTime[0]), 16) / emf).ToString(displayFormat);

                }



            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }


        }
 
        private void btncalculate_Click(object sender, EventArgs e)
        {

            ClearCalFact();
            if (!CheckSelection("Please Select Parameter(s) For Calibration")) { isValid = false; return; }

            if (Option_voltage.Checked) txt_calvoltage.Text = objcalconstant.CalVoltageFactor(txt_Voltage.Text);
            else txt_calvoltage.Text = "";

            if (Option_Phasecurrent.Checked) txt_calPC.Text = objcalconstant.CalPhaseCurrent(txt_phaseCurrent.Text);
            else txt_calPC.Text = "";

            if (Option_NeutralCurrent.Checked) txt_calNC.Text = objcalconstant.CalNeutralCurrent(txt_NeutralCurrent.Text);
            else txt_calNC.Text = "";

            if (option_Phase.Checked && CaliPhaseFlg == 0) txt_calPhase.Text = objcalconstant.CalPhaseEnergy(txt_Phase.Text);
            else txt_calPhase.Text = "";

            if (option_Phase.Checked && CaliPhaseFlg == 1) txt_calPhase.Text = objcalconstant.CalPhasePhase(txt_Phase.Text);         
                                    

            if (Option_Neutral.Checked && CaliNeutralFlg==0) txt_calNeutral.Text = objcalconstant.CalNeutralEnergy(txt_Neutral.Text);
            else txt_calNeutral.Text = "";
            if (Option_Neutral.Checked && CaliNeutralFlg == 1) txt_calNeutral.Text = objcalconstant.CalNeuLR(txt_Neutral.Text);
            if (Option_Neutral.Checked && CaliNeutralFlg == 2) txt_calNeutral.Text = objcalconstant.CalNeuPhase(txt_Neutral.Text);
                
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                Application.DoEvents();
                grpCalibrationDetails.Enabled = false;
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (chkAll.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetResetCaliBytes(DLMSDataStracture.CalibrationDataStracture.CalibrationDataByte_ResetAllCalibration, 0x06, DLMSDataStracture.CalibrationDataStracture.CalibrationFactorIentifier_ResetAll), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;

                }
                else
                {
                    if (chkVoltageCalib.Checked)
                    {
                        objLI.DisplayStatusMsg("Resetting Voltage Calibration...", false);
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetResetCaliBytes(DLMSDataStracture.CalibrationDataStracture.CalibrationDataByte_ResetVoltageCalibration, 0x06, DLMSDataStracture.CalibrationDataStracture.CalibrationFactorIentifier_ResetAll), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                    }
                    if (chkPhaseCalib.Checked)
                    {
                        objLI.DisplayStatusMsg("Resetting Phase Calibration...", false);
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetResetCaliBytes(DLMSDataStracture.CalibrationDataStracture.CalibrationDataByte_ResetPhaseCalibration, 0x06, DLMSDataStracture.CalibrationDataStracture.CalibrationFactorIentifier_ResetAll), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                    }
                    if (chkNeutralCalib.Checked)
                    {
                        objLI.DisplayStatusMsg("Resetting Neutral Calibration...", false);
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetResetCaliBytes(DLMSDataStracture.CalibrationDataStracture.CalibrationDataByte_ResetNeutralCalibration, 0x06, DLMSDataStracture.CalibrationDataStracture.CalibrationFactorIentifier_ResetAll), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                    }
                    if (chkTemperatureCal.Checked)
                    {
                        objLI.DisplayStatusMsg("Resetting Temperature Calibration...", false);
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, GetResetCaliBytes(DLMSDataStracture.CalibrationDataStracture.CalibrationDataByte_ResetTemperatureCalibration, 0x06, DLMSDataStracture.CalibrationDataStracture.CalibrationFactorIentifier_ResetAll), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                    }
                }
                objLI.DisplayStatusMsg("Calibration Resets Succesfully !", false);
                Option_Neutral.Enabled = true;
                Option_NeutralCurrent.Enabled = true;
                option_Phase.Enabled = true;
                Option_Phasecurrent.Enabled = true;
                Option_voltage.Enabled = true;
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpCalibrationDetails.Enabled = true;
                rdPmax.Checked = false;
                rdMgThreshold.Checked = false;
                
                Option_Neutral.Checked = false;
                Option_NeutralCurrent.Checked = false;
                option_Phase.Checked = false;
                Option_Phasecurrent.Checked = false;
                Option_voltage.Checked = false;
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

        private List<byte> GetMgtThreshouldBytes()
        {
            int mgtthre = Convert.ToInt32(txtmgtThreshold.Text);
            List<byte> mshbyte = new List<byte>();
            mshbyte.Add(Convert.ToByte(mgtthre));
            return mshbyte;
        }
        private List<byte> GetPMaxBytes()
        {
            int PMax = Convert.ToInt32(cmbPmax.Text);
            List<byte> PMaxbyte = new List<byte>();
            PMaxbyte.Add(Convert.ToByte(PMax));
            return PMaxbyte;
        }

        public static List<byte> GetCaliBytes(TextBox txtbx,byte dlmsDataType, byte commandIdetifier)
        {
            List<byte> databyte = new List<byte>();
            string calidatabyte;
            int dataTypeLen = 4;
            if (txtbx == null) calidatabyte = "00";
            else calidatabyte = txtbx.Text.Trim().Replace(".", "");
            if (calidatabyte.Length <= 0) calidatabyte = "0";
            string wholeDataByte = string.Format("{0:x}", Convert.ToInt32(calidatabyte));

            if (dlmsDataType == 0x12) dataTypeLen = 4;
            else if (dlmsDataType == 0x6) dataTypeLen = 8;
            else dataTypeLen = 4;
            wholeDataByte = wholeDataByte.PadLeft(dataTypeLen, '0');
            databyte.Add(0x0F);//Type of Identifier
            databyte.Add(commandIdetifier);
            databyte.Add(dlmsDataType);           
            int bytecnt=0;
            while (bytecnt < wholeDataByte.Length)
            {
                databyte.Add(Convert.ToByte(wholeDataByte.Substring(bytecnt, 2), 16));
                bytecnt += 2;
            }
            return databyte;
        }

        private List<byte> GetResetCaliBytes(byte resetsByte, byte dlmsDataType, byte commandIdetifier)
        {
            List<byte> databyte = new List<byte>();
            string wholeDataByte = resetsByte.ToString("00");            
            int dataTypeLen = 4;            
            if (dlmsDataType == 0x12) dataTypeLen = 4;
            else if (dlmsDataType == 0x6) dataTypeLen = 8;
            else dataTypeLen = 4;
            wholeDataByte = wholeDataByte.PadLeft(dataTypeLen, '0');
            databyte.Add(0x0F);//Type of Identifier
            databyte.Add(commandIdetifier);
            databyte.Add(dlmsDataType);
            int bytecnt = 0;
            while (bytecnt < wholeDataByte.Length)
            {
                databyte.Add(Convert.ToByte(wholeDataByte.Substring(bytecnt, 2), 16));
                bytecnt += 2;
            }
            return databyte;
        }

        private bool IsValidateCali()
        {
            decimal number;
            int objint;
            if (Option_voltage.Checked)
            {
                if (txt_calvoltage.Text=="")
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
            if (rdMgThreshold.Checked)
            {
                if (!int.TryParse(txtmgtThreshold.Text, out objint))
                {
                    MessageBox.Show("Invalid Magnetic Threshold Value!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    txtmgtThreshold.Focus();
                    return false;
                }

                if (Convert.ToInt32(txtmgtThreshold.Text) > 12 || Convert.ToInt32(txtmgtThreshold.Text) < 0)
                {
                    MessageBox.Show("The value for Magnetic Threshold should be between 0 to 12", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                    Application.DoEvents();
                    txtmgtThreshold.Text = "5";
                    return false;
                }
            }
            return true;
        }

        private bool IsValidCaliData()
        {
            if (Option_voltage.Checked)
            {
                //if (Convert.ToDecimal(txt_Voltage.Text) < (Convert.ToInt32(objcalconstant.Ref_Voltage) - 10) || Convert.ToDecimal(txt_Voltage.Text) > (Convert.ToInt32(objcalconstant.Ref_Voltage) + 10))
                //{
                //    MessageBox.Show("Voltage Should be in Range of +10 or -10 of " + objcalconstant.Ref_Voltage + "Volt", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                //    txt_Voltage.Focus();
                //    return false;
                //}
            }
            if (Option_Phasecurrent.Checked)
            {
                if ((Convert.ToDecimal(txt_phaseCurrent.Text)) < 8 || (Convert.ToDecimal(txt_phaseCurrent.Text)) > 12)
                {
                    MessageBox.Show("Phase Current Should be in Range of +2 or -2 of 10Amp", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    txt_phaseCurrent.Focus();
                    return false;
                }
            }
            if (Option_NeutralCurrent.Checked)
            {
                if ((Convert.ToDecimal(txt_NeutralCurrent.Text)) < 8 || (Convert.ToDecimal(txt_NeutralCurrent.Text)) > 12)
                {
                    MessageBox.Show("Neutral Current Should be in Range of +2 or -2 of 10Amp", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    txt_NeutralCurrent.Focus();
                    return false;
                }
            }
            if (option_Phase.Checked && CaliPhaseFlg == 0)
            {
                if ((Convert.ToDecimal(txt_Phase.Text)) < -20 || (Convert.ToDecimal(txt_Phase.Text)) > 20)
                {
                    MessageBox.Show("Phase Error Should be in Range of -20% To +20%", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    txt_Phase.Focus();
                    return false;
                }
            }
            if (Option_Neutral.Checked && CaliNeutralFlg == 0)
            {
                if ((Convert.ToDecimal(txt_Neutral.Text)) < -20 || (Convert.ToDecimal(txt_Neutral.Text)) > 20)
                {
                    MessageBox.Show("Neutral Error Should be in Range of -20% To +20%", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                    txt_Neutral.Focus();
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
            if (rdMagnetCalibration.Checked) flgchk = true;
            if (rdMgThreshold.Checked) flgchk = true;
            if (rdPmax.Checked) flgchk = true;
            if (rdTemperature.Checked) flgchk = true;
            if (!flgchk)
            {
                MessageBox.Show(strmsg, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                return false;
            }
            return true;
        }

        private void WriteCalibrationImputCheck()
        {         
             
                              
                  if (option_Phase.Checked && CaliPhaseFlg == 1)
                    {
                        objLI.DisplayStatusMsg("Run Meter At 230V,10Amp,0.5 Lag", true);                                          
                        Application.DoEvents();
                        MessageBox.Show("Run Meter At 230V,10Amp,0.5 Lag", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txt_Phase.Focus();
                        return;                                       

                    }
                                                     
                    if (Option_Neutral.Checked && CaliNeutralFlg == 1)
                    {
                        objLI.DisplayStatusMsg("Run Meter At 230V,2Amp,UPF", true);                                         
                        Application.DoEvents();
                        MessageBox.Show("Run Meter At 230V,2Amp,UPF", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txt_Neutral.Focus();
                        return; 
                    }
                    if (Option_Neutral.Checked && CaliNeutralFlg == 2)
                    {
                        objLI.DisplayStatusMsg("Run Meter At 230V,10Amp,0.5 Lag", true);                                      
                        Application.DoEvents();                                     
                        MessageBox.Show("Run Meter At 230V,10Amp,0.5 Lag", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txt_Neutral.Focus();
                        return; 
                    }
                     
                     
        }
       
        private string BinarytoHex(string binData)
        {
            try
            {
                string data = "";
                data = Convert.ToInt64(binData, 2).ToString("X");//binary to hex
                while (data.Length < 2) data = "0" + data;
                data = objSerialComm.StrToHexCmd(data);
                return data;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return "";
            }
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
            while (resetByte.Length < 8) { resetByte = "0" + resetByte;  }
            resetByte = BinarytoHex(resetByte);
            return resetByte;

        }
       
        private bool ResetResponse()
        {
            try
            {
                string commandResponse = string.Empty;             
                string Command = "";              
                //Initialize commandIndex
                objSerialComm.commandIndex = 3;
                // <SOH>W1<STX>0023(Byte1.)<ETX><BCC>

                string commByte = GetResetCommandByte();
                Command = objSerialComm._SOH + objSerialComm._W1 + objSerialComm._STX + objSerialComm.StrToHexCmd("0023(") + commByte +objSerialComm.StrToHexCmd(")") +  objSerialComm._ETX;
                string bcc = objSerialComm.CalBcc(Command.Substring(2));
                Command += bcc;
                objSerialComm.Command = Command;

                //clear the buffer
                objSerialComm.strOutBuff = "";
                objSerialComm.flgReadFlag = false;

                Thread.Sleep(200);

                //check untill response is recived within the timeout limit
                if (objSerialComm.SendCommand())
                {
                    objSerialComm.TimeStamp = DateTime.Now;
                    do
                    {
                        if (objSerialComm.Timeout()) return false;
                        if (objSerialComm.flgReadFlag) return true;
                    } while (true);
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
             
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
        
        public string StrToHexForSerial(string GetStr)
        {
            try
            {
                int indecount = 0;
                char AsciiCh;
                string tempstr = "";
                while (indecount < GetStr.Length)
                {
                    AsciiCh = Convert.ToChar(GetStr.Substring(indecount, 1));
                    if ((AsciiCh >= 48) && AsciiCh <= 57)
                    {
                        tempstr += (Convert.ToInt16(AsciiCh) - 48) + 30;
                        //tempstr += "33" + chrascii.ToString();
                    }
                    indecount++;
                }
                return tempstr;
            }
            catch (Exception)
            {
                return "";
            }
        }

        private bool WritePmax()
        {
            //Initialize commandIndex
            objSerialComm.commandIndex = 3;

            //Command to be sent to meter in string 
            string pmax = cmbPmax.Text;
            pmax = String.Format("{0:x2}", (uint)System.Convert.ToUInt32(pmax));
            while (pmax.Length < 4) { pmax += "0"; }
            pmax = pmax.ToUpper();
            string pmaxtByte1 = String.Format("{0:X}", Convert.ToInt32(Convert.ToChar(pmax.Substring(0, 1))));
            string pmaxtByte2 = String.Format("{0:X}", Convert.ToInt32(Convert.ToChar(pmax.Substring(1, 1))));
            string pmaxtByte3 = String.Format("{0:X}", Convert.ToInt32(Convert.ToChar(pmax.Substring(2, 1))));
            string pmaxtByte4 = String.Format("{0:X}", Convert.ToInt32(Convert.ToChar(pmax.Substring(3, 1))));
            pmax = (pmaxtByte1 + pmaxtByte2 + pmaxtByte3 + pmaxtByte4).ToUpper();
            //pmaxtByte1 = StrToHexForSerial(pmaxtByte1);
            //pmaxtByte2 = StrToHexForSerial(pmaxtByte2);
            //pmaxtByte3 = StrToHexForSerial(pmaxtByte3);
            //pmaxtByte4 = StrToHexForSerial(pmaxtByte4);

            string commAdd = "3181";
            string add = "";
            try
            {
                foreach (char c in commAdd)
                {
                    int tmp = c;
                    add += String.Format("{0:x2}", (uint)System.Convert.ToUInt32(tmp.ToString()));
                }

                string Command = "01573102" + add + "28" + pmax + "2903";
                string bcc = CalBcc(Command.Substring(2));
                Command += bcc;
                objSerialComm.Command = Command;

                //clear the buffer
                objSerialComm.strOutBuff = "";
                objSerialComm.flgReadFlag = false;

                Thread.Sleep(200);
                //Send the command to COM port and check untill response is recived.
                objSerialComm.TimeStamp = DateTime.Now;
                objSerialComm.strOutBuff = "";
                if (objSerialComm.SendCommand())
                {
                    objSerialComm.TimeStamp = DateTime.Now;
                    do
                    {
                        //Command Timed Out
                        if (objSerialComm.Timeout() == true)
                        {
                            this.Cursor = Cursors.Default;
                            return false;
                        }
                        else
                        {
                            if (objSerialComm.flgReadFlag == true)
                            {
                                //stslblmsg.ForeColor = Color.Green;
                                //stsMeterCalibration.Text = "Write successful";
                                //Application.DoEvents();
                                objSerialComm.strOutBuff = "";
                                break;
                            }
                        }
                    } while (true);
                }
                else
                {
                    MessageBox.Show("Error in sending command", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private bool WriteMgThreshold()
        {
            //Initialize commandIndex
            objSerialComm.commandIndex = 3;

            //Command to be sent to meter in string 
            string thresholdValue = "";
           
            thresholdValue = String.Format("{0:x2}", (uint)System.Convert.ToUInt32(thresholdValue));
            while (thresholdValue.Length < 4) { thresholdValue += "0"; }
            thresholdValue = thresholdValue.ToUpper();

            string thresholdByte1 = String.Format("{0:X}", Convert.ToInt32(Convert.ToChar(thresholdValue.Substring(0, 1))));
            string thresholdByte2 = String.Format("{0:X}", Convert.ToInt32(Convert.ToChar(thresholdValue.Substring(1, 1))));
            string thresholdByte3 = String.Format("{0:X}", Convert.ToInt32(Convert.ToChar(thresholdValue.Substring(2, 1))));
            string thresholdByte4 = String.Format("{0:X}", Convert.ToInt32(Convert.ToChar(thresholdValue.Substring(3, 1))));
            thresholdValue = thresholdByte1 + thresholdByte2 + thresholdByte3 + thresholdByte4;

            string commAdd = "317F";
            string add = "";
            try
            {
                foreach (char c in commAdd)
                {
                    int tmp = c;
                    add += String.Format("{0:x2}", (uint)System.Convert.ToUInt32(tmp.ToString()));
                }

                string Command = "01573102" + add + "28" + thresholdValue + "2903";
                string bcc = CalBcc(Command.Substring(2));
                Command += bcc;
                objSerialComm.Command = Command;

                //clear the buffer
                objSerialComm.strOutBuff = "";
                objSerialComm.flgReadFlag = false;

                Thread.Sleep(200);
                //Send the command to COM port and check untill response is recived.
                objSerialComm.TimeStamp = DateTime.Now;
                objSerialComm.strOutBuff = "";
                if (objSerialComm.SendCommand())
                {
                    objSerialComm.TimeStamp = DateTime.Now;
                    do
                    {
                        //Command Timed Out
                        if (objSerialComm.Timeout() == true)
                        {
                            this.Cursor = Cursors.Default;
                            return false;
                        }
                        else
                        {
                            if (objSerialComm.flgReadFlag == true)
                            {
                                //stslblmsg.ForeColor = Color.Green;
                                //stsMeterCalibration.Text = "Write successful";
                                //Application.DoEvents();
                                objSerialComm.strOutBuff = "";
                                break;
                            }
                        }
                    } while (true);
                }
                else
                {
                    MessageBox.Show("Error in sending command", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return true; 
            }
            catch (Exception)
            {
                return false;
            }
        }  
       
        private bool WriteCommands()
        {
            try
            {
                if (rdPmax.Checked == true)
                {
                    
                    Application.DoEvents();
                    if (!WritePmax())
                    {
                        MessageBox.Show("Failure in writing Pmax!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                        Application.DoEvents();
                        return false;
                    }
                    else { return true; }
                }
                else
                {
                     
                    Application.DoEvents();
                    if (!WriteMgThreshold())
                    {
                        MessageBox.Show("Failure in writing Magnetic Threshold!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                        Application.DoEvents();
                        return false;
                    }
                    else { return true; }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

       

        private void DisplayPmax(string data)
        {
            string hexPmax = data.Substring(2, 2) + data.Substring(0, 2);
            int decPmax = Convert.ToInt32(hexPmax, 16);
            cmbPmax.Text = decPmax.ToString();
        }

        private void DisplayMgThreshold(string mgData)
        {
            string hexMgData = mgData.Substring(2, 2) + mgData.Substring(0, 2);
            int decMgData = Convert.ToInt32(hexMgData, 16);
            MessageBox.Show("The currently configured value for Magnetic Threshold is: " + decMgData.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool ReadPmax()
        {
            //Initialize commandIndex
            objSerialComm.commandIndex = 2;

            //Command to be sent to meter in string 
            string commAdd = "3181";
            string add = "";
            try
            {
                foreach (char c in commAdd)
                {
                    int tmp = c;
                    add += String.Format("{0:x2}", (uint)System.Convert.ToUInt32(tmp.ToString()));
                }

                string Command = "01523102" + add + "2830322903";
                string bcc = CalBcc(Command.Substring(2));
                Command += bcc;
                objSerialComm.Command = Command;

                //clear the buffer
                objSerialComm.strOutBuff = "";
                objSerialComm.flgReadFlag = false;

                Thread.Sleep(200);
                //Send the command to COM port and check untill response is recived.
                objSerialComm.TimeStamp = DateTime.Now;
                objSerialComm.strOutBuff = "";
                if (objSerialComm.SendCommand())
                {
                    objSerialComm.TimeStamp = DateTime.Now;
                    do
                    {
                        //Command Timed Out
                        if (objSerialComm.Timeout() == true)
                        {
                            this.Cursor = Cursors.Default;
                            return false;
                        }
                        else
                        {
                            if (objSerialComm.flgReadFlag == true)
                            {
                                int sIndex = objSerialComm.strOutBuff.IndexOf('(') + 1;
                                string pamx = objSerialComm.strOutBuff.Substring(sIndex, 4);
                                DisplayPmax(pamx);
                                objSerialComm.strOutBuff = "";
                                break;
                            }
                        }
                    } while (true);
                }
                else
                {
                    MessageBox.Show("Error in sending command", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private bool ReadMgThreshold()
        {
            //Initialize commandIndex
            objSerialComm.commandIndex = 2;

            //Command to be sent to meter in string 
            string commAdd = "317F";
            string add = "";
            try
            {
                foreach (char c in commAdd)
                {
                    int tmp = c;
                    add += String.Format("{0:x2}", (uint)System.Convert.ToUInt32(tmp.ToString()));
                }

                string Command = "01523102" + add + "2830322903";
                string bcc = CalBcc(Command.Substring(2));
                Command += bcc;
                objSerialComm.Command = Command;

                //clear the buffer
                objSerialComm.strOutBuff = "";
                objSerialComm.flgReadFlag = false;

                Thread.Sleep(200);
                //Send the command to COM port and check untill response is recived.
                objSerialComm.TimeStamp = DateTime.Now;
                objSerialComm.strOutBuff = "";
                if (objSerialComm.SendCommand())
                {
                    objSerialComm.TimeStamp = DateTime.Now;
                    do
                    {
                        //Command Timed Out
                        if (objSerialComm.Timeout() == true)
                        {
                            this.Cursor = Cursors.Default;
                            return false;
                        }
                        else
                        {
                            if (objSerialComm.flgReadFlag == true)
                            {
                                int sIndex = objSerialComm.strOutBuff.IndexOf('(') + 1;
                                string threshold = objSerialComm.strOutBuff.Substring(sIndex, 4);
                                DisplayMgThreshold(threshold);
                                objSerialComm.strOutBuff = "";
                                break;
                            }
                        }
                    } while (true);
                }
                else
                {
                    MessageBox.Show("Error in sending command", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private bool ReadCommands()
        {
            try
            {
                if (rdPmax.Checked == true)
                {
                    //stslblmsg.ForeColor = Color.Green;
                    //stslblmsg.Text = "Reading Pmax...";
                    Application.DoEvents();
                    if (!ReadPmax())
                    {
                        MessageBox.Show("Failure in reading Pmax!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                        Application.DoEvents();
                        return false;
                    }
                    else { return true; }
                }
                else
                {
                    //stslblmsg.ForeColor = Color.Green;
                    //stslblmsg.Text = "Reading Magnetic Threshold....";
                    Application.DoEvents();
                    if (!ReadMgThreshold())
                    {
                        MessageBox.Show("Failure in reading Magnetic Threshold.!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                        Application.DoEvents();
                        return false;
                    }
                    else { return true; }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void btnReadPmax()
        {
            this.Cursor = Cursors.WaitCursor;
           
            btnread.Enabled = false;
            btncalibrate.Enabled = false;
            btnReset.Enabled = false;
            
            objSerialComm.CommandTimeout = 2200;
            objSerialComm.InterchatracterDelay = 2500;
            objSerialComm.PortName = objSerialComm.selectedCOM;
            objSerialComm.BaudRate = "300";           
            try
            {
                
                                if (!ReadCommands())
                                {
                                    this.Cursor = Cursors.Default;
                                    //stslblmsg.ForeColor = Color.Red;
                                    //stslblmsg.Text = "Failure in readout!";
                                }
                                else
                                {
                                    this.Cursor = Cursors.Default;
                                    //stslblmsg.ForeColor = Color.Green;
                                    //stslblmsg.Text = "Readout Successful!";
                                    if (rdPmax.Checked == true)
                                    {
                                       // MessageBox.Show("Readout Successful!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                        Application.DoEvents();
                                    }
                                }
                             
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString());
            }
            finally
            {
                this.Cursor = Cursors.Default;
                objSerialComm.strOutBuff = "";
                objSerialComm.flgReadFlag = false;
                Thread.Sleep(200);
                objSerialComm.Command = objSerialComm._BreakCommand;
                objSerialComm.SendCommand();
                objSerialComm.ClosePort();
                
                chkNeutralCalib.Checked = false;
                chkPhaseCalib.Checked = false;
                chkVoltageCalib.Checked = false;
                chkAll.Checked = false;
                if (reset == true)
                {
                    if (Option_voltage.Checked == true || Option_Phasecurrent.Checked == true || Option_NeutralCurrent.Checked == true )
                    { btnread.Enabled = true; }
                    btncalibrate.Enabled = true;
                    btnReset.Enabled = true;
                }
            }
        }

        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAll.Checked)
            {
                chkNeutralCalib.Checked = true;
                chkPhaseCalib.Checked = true;
                chkVoltageCalib.Checked = true;
                chkTemperatureCal.Checked = true;
                chkNeutralCalib.Enabled = false;
                chkPhaseCalib.Enabled = false;
                chkVoltageCalib.Enabled = false;
                chkTemperatureCal.Enabled = false;
                btnread.Enabled = false; 
                btncalibrate.Enabled = false;
                btnReset.Enabled = true;
                 
            }
            else
            {
                chkNeutralCalib.Checked = false;
                chkPhaseCalib.Checked = false;
                chkVoltageCalib.Checked = false;
                chkTemperatureCal.Checked = false;
                chkNeutralCalib.Enabled = true;
                chkPhaseCalib.Enabled = true;
                chkTemperatureCal.Enabled = true;
                chkVoltageCalib.Enabled = true;
                btnread.Enabled = false;
                btncalibrate.Enabled = false;
                btnReset.Enabled = false;
                 
            }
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
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.Close();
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
        

        private void Option_voltage_CheckedChanged(object sender, EventArgs e)
        {
           
            if (Option_voltage.Checked)
            {
                btncalibrate.Text = "Calibrate";
                btnread.Enabled = true;
                MessageBox.Show("Run Meter At 230V", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                Application.DoEvents();
                btncalibrate.Enabled = false;
                txt_Voltage.Focus();
            }
        }

        private void Option_Phasecurrent_CheckedChanged(object sender, EventArgs e)
        {
           
            if (Option_Phasecurrent.Checked)
            {
                btncalibrate.Text = "Calibrate";
                btnread.Enabled = true;
                MessageBox.Show("Run Meter At 230V,10Amp ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                Application.DoEvents();
                btncalibrate.Enabled = false;
                txt_phaseCurrent.Focus();
            }
        }

        private void option_Phase_CheckedChanged(object sender, EventArgs e)
        {
            
            if (option_Phase.Checked)
            {
                btncalibrate.Text = "Calibrate";
                btnread.Enabled = false;
                btncalibrate.Enabled = true;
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
                btncalibrate.Text = "Calibrate";
                btnread.Enabled = true;
                MessageBox.Show("Run Meter At 230V,10Amp", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                Application.DoEvents();
                btncalibrate.Enabled = false;
                txt_NeutralCurrent.Focus();
            }
        }

        private void Option_Neutral_CheckedChanged(object sender, EventArgs e)
        {
           
            if (Option_Neutral.Checked)
            {
                btncalibrate.Text = "Calibrate";
                btnread.Enabled = false;
                CaliNeutralFlg = 0;
                MessageBox.Show("Run Meter At 230V,10Amp,UPF", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                Application.DoEvents();
                btncalibrate.Enabled = true;
                txt_Neutral.Focus();
            }
        }

        private void rdPmax_CheckedChanged(object sender, EventArgs e)
        {
            OtherEnable();
        }

        private void rdMgThreshold_CheckedChanged(object sender, EventArgs e)
        {
            OtherEnable();
        }

        private void rdMagnetCalibration_CheckedChanged(object sender, EventArgs e)
        {
            OtherEnable();
        }

        private void OtherEnable()
        {
            btncalibrate.Text = "Write";
            chkAll.Checked = false;
            if (rdPmax.Checked || rdMgThreshold.Checked || rdMagnetCalibration.Checked) { btnReset.Enabled = false; chkAll.Checked = false; chkNeutralCalib.Checked = false; chkPhaseCalib.Checked = false; chkVoltageCalib.Checked = false; }
            if (rdPmax.Checked) { cmbPmax.Enabled = true; txtmgtThreshold.Enabled = false; }
            else if (rdMgThreshold.Checked) { cmbPmax.Enabled = false; txtmgtThreshold.Enabled = true; }
            else if (rdMagnetCalibration.Checked) { cmbPmax.Enabled = false; txtmgtThreshold.Enabled = false; btncalibrate.Text = "Calibrate"; btnread.Enabled = false; btncalibrate.Enabled = true; return; }
            else if (rdTemperature.Checked) { cmbPmax.Enabled = false; txtmgtThreshold.Enabled = false; btncalibrate.Text = "Calibrate"; btnread.Enabled = true; btncalibrate.Enabled = true; return; }
            else { cmbPmax.Enabled = false; txtmgtThreshold.Enabled = false; return; }
            btnread.Enabled = true; btncalibrate.Enabled = true; 
        }

        private void txtmgtThreshold_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txt_Phase_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.' || e.KeyChar == '+' || e.KeyChar == '-') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txt_Neutral_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.' || e.KeyChar == '+' || e.KeyChar == '-') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void rdTemperature_CheckedChanged(object sender, EventArgs e)
        {
            OtherEnable();
        }

        private void chkTemperatureCal_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTemperatureCal.Checked == false)
            {
               btnReset.Enabled = false;
            }
            else
            {
                btnReset.Enabled = true;
            }
        }
 

    }
}
