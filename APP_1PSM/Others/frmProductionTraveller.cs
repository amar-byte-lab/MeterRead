using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SerialCommunication;
using ApplicationInterface;
using Utilities;
namespace App_1Phase
{       
    public partial class frmProductionTraveller : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        LayerInterface objLI = new LayerInterface();
        AppSettings objappSettings = new AppSettings();
       // int selectedMeterType = 0;
        public frmProductionTraveller(int meterType)
        {
            InitializeComponent();
            //selectedMeterType = meterType;
            List<string> metersubType = objLI.GetSelectedMeterTypeValue();
            //foreach (var item in metersubType) cmbMeterVariants.Items.Add(item);
            //if (cmbMeterVariants.Items.Count>=0) cmbMeterVariants.SelectedIndex = 0;
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {

            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void frmProductionTraveller_Load(object sender, EventArgs e)
        {
            cmbTravellerStage.SelectedIndex = 0;
            cmbTravellerStatus.SelectedIndex = 2;
            lblProductionWriteStamp.Text = "";
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            objLI.DisplayStatusMsg("", false);
            TextBox[] txtboxobject = new TextBox[] { };
            Application.DoEvents();
            lblProductionWriteStamp.Text = "";
            this.Cursor = Cursors.WaitCursor;

            try
            {
                if (!objLI.ConnectToMeter()) return;
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH || objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH || objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE || objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2)
                {
                    GetTravelerData();
                }
                else if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.DLMS_3PH)
                {
                    GetTravelerData_3PhaseDLMS();
                }
                else
                {
                    MessageBox.Show("Feature Not Supported By Selected Meter type !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                objLI.DisplayStatusMsg("Reading Successfully !", false);
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
            }
        }

        private void btnWrite_Click(object sender, EventArgs e)
        {
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            objLI.DisplayStatusMsg("", false);
            TextBox[] txtboxobject = new TextBox[] { };
            Application.DoEvents();
            lblProductionWriteStamp.Text = "";
            this.Cursor = Cursors.WaitCursor;
            int travellerCount = 0;
            try
            {
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH || objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH || objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE || objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2)
                {
                    while (travellerCount <= cmbTravellerStage.SelectedIndex)
                    {
                        
                            if (!SetTravelerData(travellerCount++)) return;
                         
                    }
                }
                else if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.DLMS_3PH)
                {
                    while (travellerCount <= cmbTravellerStage.SelectedIndex)
                    {
                        if (!SetTravelerData_3PhaseDLMS(travellerCount++)) return;
                    }

                }
                else
                {
                    MessageBox.Show("Feature Not Supported By Selected Meter type !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                objLI.DisplayStatusMsg("Command Executed Successfully !", false);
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
      
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #region 3Phase DLMS & Sapphire Meters Variants

        public bool SetTravelerData_3PhaseDLMS(int travellerCount)
        {
            try
            {
                if (!objLI.ConnectToMeter()) return false;
                //-------------Smart Meter RefReferenceVoltageDataStracture are same as 3Phase DLMS Meter Traveller object and here we are using the same
                TextBox[] texboxobject = new TextBox[] { };
                List<byte> travelerBytes = GetTravelerWritebytes_3PhaseDLMS(travellerCount);
                if (!objLI.WriteDataToMeter(DLMSDataStracture.ReferenceVoltageDataStracture.ReadRefVoltageValueAttribute, DLMSDataStracture.ReferenceVoltageDataStracture.ReferenceVoltageOBIS, DLMSDataStracture.ReferenceVoltageDataStracture.RefVoltageClassID, 0x09, (byte)travelerBytes.Count, travelerBytes, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { return false; }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                objLI.AssociationDisconnect();
                
            }
        }

        public List<byte> GetTravelerWritebytes_3PhaseDLMS(int travellerCount)
        {

            List<byte> travelerbyte = new List<byte>();
            travelerbyte.Add((byte)(travellerCount + 1));//---Stage Number 1,2,3 or 4
            if (cmbTravellerStatus.SelectedIndex == 0) travelerbyte.Add(0x00);//---Status Fail:0x00, Pass:0x01, ReworkPass 0x11
            else if (cmbTravellerStatus.SelectedIndex == 1) travelerbyte.Add(0x01);
            else travelerbyte.Add(0x11);
            travelerbyte.Add((byte)DateTime.Now.Day);
            travelerbyte.Add((byte)DateTime.Now.Month);
            travelerbyte.Add((byte)(DateTime.Now.Year - 2000));
            travelerbyte.Add((byte)DateTime.Now.Hour);
            travelerbyte.Add((byte)DateTime.Now.Minute);
            travelerbyte.Add((byte)DateTime.Now.Second);
            return travelerbyte;
        }

        public string GetTravelerData_3PhaseDLMS()
        {
            try
            {
                //--------Smart Meter Ref Meter Voltage and 3Phase DLMS Meter OBIS are Same----------------------------
                TextBox[] texboxobject = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.ReferenceVoltageDataStracture.ReferenceVoltageOBIS, texboxobject, "0", 1M, DLMSDataStracture.ReferenceVoltageDataStracture.RefVoltageClassID, DLMSDataStracture.ReferenceVoltageDataStracture.ReadRefVoltageValueAttribute)) { return "COMM Failed."; }
                return (IsValidTravelerData_3PhaseDLMS(GlobalObjects.objSerialComm.ReceiveBuffer));
            }
            catch (Exception Ex)
            {
                return Ex.ToString();
            }
        }

        public string IsValidTravelerData_3PhaseDLMS(byte[] Blockdata)
        {
            string dtFlag = "";
            string metertravelerstatus = "";
            try
            {
                int testPosition = 0;
                cmbTravellerStage.SelectedIndex = 0;
                if (Blockdata[15] == 0x02) testPosition = 23;
                else testPosition = 20;

                while (testPosition < Blockdata[19])
                {
                    if (Blockdata[testPosition] == 0x00 || Blockdata[testPosition] - 1 < cmbTravellerStage.SelectedIndex) break;

                    cmbTravellerStage.SelectedIndex = Blockdata[testPosition] - 1;
                    if (Blockdata[testPosition + 1] == 0x01) cmbTravellerStatus.SelectedIndex = 1;
                    else if (Blockdata[testPosition + 1] == 0x00) cmbTravellerStatus.SelectedIndex = 0;
                    else cmbTravellerStatus.SelectedIndex = 2;

                    lblProductionWriteStamp.Text = "Traveller Stage Time Stamp =" + String.Format("{0:dd/MM/yy HH:mm:ss}", new DateTime(Blockdata[testPosition + 4]
                          , Blockdata[testPosition + 3]
                          , Blockdata[testPosition + 2]
                          , Blockdata[testPosition + 5]
                          , Blockdata[testPosition + 6]
                          , Blockdata[testPosition + 7]));

                    testPosition += 8;
                }
                return "";
            }
            catch (Exception)
            {
                return metertravelerstatus + ", Invalid Date & Time =" + dtFlag;
            }
        }

        #endregion

        
        #region 1P Smart Meters

        public bool SetTravelerData(int TravelerType)
        {
            try
            {
                if (!objLI.ConnectToMeter()) return false;
                TextBox[] texboxobject = new TextBox[] { };
                List<byte> travellerWritebytes = GetTravelerWritebytes(TravelerType);
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH || objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE )
                {
                    travellerWritebytes = GetTravelerWritebytes_3PhaseSmartMeter(TravelerType);
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMValueAttribute, DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMOBIS, DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMClassID, 0x09, (byte)travellerWritebytes.Count, travellerWritebytes, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { return false; }

                }
                else if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2)
                {
                    travellerWritebytes = GetTravelerWritebytes_SapphireS2(TravelerType);
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMValueAttribute, DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMOBIS, DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMClassID, 0x09, (byte)travellerWritebytes.Count, travellerWritebytes, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { return false; }
                }
                else
                {
                    travellerWritebytes = GetTravelerWritebytes_3PhaseSmartMeter(TravelerType);
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMValueAttribute, DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMOBIS, DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMClassID, 0x09, (byte)travellerWritebytes.Count, travellerWritebytes, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { return false; }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                objLI.AssociationDisconnect();
            }
        }

        public string GetTravelerData()
        {
            try
            {
                TextBox[] texboxobject = new TextBox[] { };
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH || objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH || objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE || objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMOBIS, texboxobject, "0", 1M, DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMClassID, DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMValueAttribute)) return "COMM Failed.";

                }
                else
                {
                    List<byte> parabyte = GetReadTravelerStructByte();
                    if (!objLI.ReadBlockFromMeter(DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMOBIS, texboxobject, "0", 1M, DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMClassID, DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMValueAttribute, DLMSDataStracture.DataStractureAccessSelector.Range_descriptor, parabyte)) return "COMM Failed.";
                }
                return (IsValidTravelerData(GlobalObjects.objSerialComm.ReceiveBuffer));
            }
            catch (Exception Ex)
            {
                return Ex.ToString();
            }
        }

        public List<byte> GetTravelerWritebytes(int TravelerType)
        {
             
            string StartAddress = GetTravelerAddress(TravelerType);
            List<byte> travelerbyte = new List<byte>();
             
            StartAddress = StartAddress.PadLeft(4, '0');
            travelerbyte.Add(0x12);//double-long-unsigned
            travelerbyte.Add((byte)Convert.ToInt32(StartAddress.Substring(0, 2), 16));
            travelerbyte.Add((byte)Convert.ToInt32(StartAddress.Substring(2, 2), 16));
            travelerbyte.Add(0x09);//Hex String
            byte totalLen = GetTravelerBytes(cmbTravellerStage.SelectedIndex);
            travelerbyte.Add(totalLen);
            travelerbyte.Add((byte)(TravelerType + 1));//---Stage Number 1,2,3 or 4

            if (cmbTravellerStatus.SelectedIndex == 0) travelerbyte.Add(0x00);//---Status Fail:0x00, Pass:0x01, ReworkPass 0x11
            else if (cmbTravellerStatus.SelectedIndex == 1) travelerbyte.Add(0x01);
            else travelerbyte.Add(0x11);

            long dtbyte = Convert.ToInt64(String.Format("{0:yyyyMMddHHmmss}", DateTime.Now));
            travelerbyte.Add(Convert.ToByte((dtbyte & 0xFF0000000000) >> 40));
            travelerbyte.Add(Convert.ToByte((dtbyte & 0xFF00000000) >> 32));
            travelerbyte.Add(Convert.ToByte((dtbyte & 0xFF000000) >> 24));
            travelerbyte.Add(Convert.ToByte((dtbyte & 0xFF0000) >> 16));
            travelerbyte.Add(Convert.ToByte((dtbyte & 0xFF00) >> 8));
            travelerbyte.Add(Convert.ToByte(dtbyte & 0x00FF));
            while (travelerbyte.Count < totalLen + 5) { travelerbyte.Add(0x00); }
            return travelerbyte;
        }

        public List<byte> GetTravelerWritebytes_3PhaseSmartMeter(int TravelerType)
        {
            
            string StartAddress = GetTravelerAddress(TravelerType);
            List<byte> travelerbyte = new List<byte>();
            StartAddress = StartAddress.PadLeft(4, '0');
            byte totalLen = GetTravelerBytes(TravelerType);

            travelerbyte.Add((byte)Convert.ToInt32(StartAddress.Substring(0, 2), 16));
            travelerbyte.Add((byte)Convert.ToInt32(StartAddress.Substring(2, 2), 16));
            travelerbyte.Add((byte)(TravelerType + 1));//---Stage Number 1,2,3 or 4

            if (cmbTravellerStatus.SelectedIndex == 0) travelerbyte.Add(0x00);//---Status Fail:0x00, Pass:0x01, ReworkPass 0x11
            else if (cmbTravellerStatus.SelectedIndex == 1) travelerbyte.Add(0x01);
            else travelerbyte.Add(0x11);
            long dtbyte = Convert.ToInt64(String.Format("{0:yyyyMMddHHmmss}", DateTime.Now));
            travelerbyte.Add(Convert.ToByte((dtbyte & 0xFF0000000000) >> 40));
            travelerbyte.Add(Convert.ToByte((dtbyte & 0xFF00000000) >> 32));
            travelerbyte.Add(Convert.ToByte((dtbyte & 0xFF000000) >> 24));
            travelerbyte.Add(Convert.ToByte((dtbyte & 0xFF0000) >> 16));
            travelerbyte.Add(Convert.ToByte((dtbyte & 0xFF00) >> 8));
            travelerbyte.Add(Convert.ToByte(dtbyte & 0x00FF));
            while (travelerbyte.Count < totalLen + 2) { travelerbyte.Add(0x00); } //---2 Bytes for Address
            return travelerbyte;
        }
        public List<byte> GetTravelerWritebytes_SapphireS2(int TravelerType)
        {
            byte totalLen = GetTravelerBytes(TravelerType);
            List<byte> travelerbyte = new List<byte>();
             
            travelerbyte.Add((byte)(TravelerType + 1));//---Stage Number 1,2,3 or 4

            if (cmbTravellerStatus.SelectedIndex == 0) travelerbyte.Add(0x00);//---Status Fail:0x00, Pass:0x01, ReworkPass 0x11
            else if (cmbTravellerStatus.SelectedIndex == 1) travelerbyte.Add(0x01);
            else travelerbyte.Add(0x03);
            //----------------DD MM YY hh mm ss-------------------------------
            travelerbyte.Add(Convert.ToByte(DateTime.Now.Day));
            travelerbyte.Add(Convert.ToByte(DateTime.Now.Month));
            travelerbyte.Add(Convert.ToByte(String.Format("{0:yy}", DateTime.Now)));
            travelerbyte.Add(Convert.ToByte(DateTime.Now.Hour));
            travelerbyte.Add(Convert.ToByte(DateTime.Now.Minute));
            travelerbyte.Add(Convert.ToByte(DateTime.Now.Second));
            //while (travelerbyte.Count < totalLen ) { travelerbyte.Add(0x00); }
            return travelerbyte;
        }

        public string GetTravelerAddress(int TravelerType)
        {
            string StartAddress = string.Empty;
            try
            {

                switch (TravelerType)
                {
                    case (int)StaticConstantsCommon.ProduTraveler.EMSTest:
                        if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH) StartAddress = StaticConstants_1Phase.Traveler_EMS_Add;
                        else StartAddress = StaticConstants_3Phase.Traveler_EMS_Add;
                        break;
                    case (int)StaticConstantsCommon.ProduTraveler.FunctionTest:
                        if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH) StartAddress = StaticConstants_1Phase.Traveler_FT_Add;
                        else StartAddress = StaticConstants_3Phase.Traveler_FT_Add;
                        break;
                    case (int)StaticConstantsCommon.ProduTraveler.CalibrationTest:
                        if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH) StartAddress = StaticConstants_1Phase.Traveler_CALI_Add;
                        else StartAddress = StaticConstants_3Phase.Traveler_CALI_Add;
                        break;
                    case (int)StaticConstantsCommon.ProduTraveler.SirializationTest:
                        if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH) StartAddress = StaticConstants_1Phase.Traveler_SERIAL_Add;
                        else StartAddress = StaticConstants_3Phase.Traveler_SERIAL_Add;
                        break;
                }
            }
            catch (Exception)
            {
                return "";
            }
            return StartAddress;
        }

        public byte GetTravelerBytes(int TravelerType)
        {           
            byte byteLen = 0x08;
            try
            {

                switch (TravelerType)
                {
                    case (int)StaticConstantsCommon.ProduTraveler.EMSTest:
                        byteLen = 0x20;
                        break;
                    case (int)StaticConstantsCommon.ProduTraveler.FunctionTest:
                        byteLen = 0x18;
                        break;
                    case (int)StaticConstantsCommon.ProduTraveler.CalibrationTest:
                        byteLen = 0x10;
                        break;
                    case (int)StaticConstantsCommon.ProduTraveler.SirializationTest:
                        byteLen = 0x08;
                        break;
                }
            }
            catch (Exception)
            {
                return 0x08;
            }
            return byteLen;
        }

       

        public List<byte> GetReadTravelerStructByte()
        {
            
            string StartAddress = GetTravelerAddress(0);
            StartAddress = StartAddress.PadLeft(4, '0');

            List<byte> EEPROMbyte = new List<byte>();
            EEPROMbyte.Add(DLMSDataStracture.DataStractureAccessSelector.Range_descriptor);
            EEPROMbyte.Add(DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMDataType);
            EEPROMbyte.Add(DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMDataLength);


            EEPROMbyte.Add(0x12);//double-long-unsigned
            EEPROMbyte.Add((byte)Convert.ToInt32(StartAddress.Substring(0, 2), 16));
            EEPROMbyte.Add((byte)Convert.ToInt32(StartAddress.Substring(2, 2), 16));

            EEPROMbyte.Add(0x12);//double-long-unsigned
            EEPROMbyte.Add(0x00);
            EEPROMbyte.Add(0x1E);
            return EEPROMbyte;
        }

        public string IsValidTravelerData(byte[] Blockdata)
        {
            string dtFlag = "";
            string metertravelerstatus = "";
            try
            {
                string formatter = "X2";
                int testPosition = 20;
                cmbTravellerStage.SelectedIndex = 0;
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2){ testPosition = 21; formatter = "d2";}

                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH) testPosition += 21;
                while (testPosition < Blockdata[19] + testPosition)
                {
                    if (Blockdata[testPosition] == 0x00 || Blockdata[testPosition] - 1 < cmbTravellerStage.SelectedIndex) break;
                    if (cmbTravellerStage.SelectedIndex >= 3) break;
                    if (Blockdata[testPosition]-1 <=3) cmbTravellerStage.SelectedIndex = Blockdata[testPosition] - 1;
                    else MessageBox.Show("Invalid Traveller Stage Detected!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (Blockdata[testPosition + 1] == 0x01) cmbTravellerStatus.SelectedIndex = 1;
                    else if (Blockdata[testPosition + 1] == 0x00) cmbTravellerStatus.SelectedIndex = 0;
                    else cmbTravellerStatus.SelectedIndex = 2;
                   
                    string travellertimestampHex = Blockdata[testPosition + 2].ToString(formatter) + Blockdata[testPosition + 3].ToString(formatter) + Blockdata[testPosition + 4].ToString(formatter) + Blockdata[testPosition + 5].ToString(formatter) + Blockdata[testPosition + 6].ToString(formatter) + Blockdata[testPosition + 7].ToString(formatter);
                    string travellertimestamp = Convert.ToInt64(travellertimestampHex, 16).ToString();
                    //-------------Incase of 1P Smart Meter only able to read 30 Bytes.
                    if (cmbTravellerStage.SelectedIndex <= 3 || objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
                    {
                        if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2)lblProductionWriteStamp.Text = "Traveller Stage Time Stamp =" + travellertimestampHex.Substring(0, 2) + "/" + travellertimestampHex.Substring(2, 2) + "/" + travellertimestampHex.Substring(4, 2) + " " + travellertimestampHex.Substring(6, 2) + ":" + travellertimestampHex.Substring(8, 2) + ":" + travellertimestampHex.Substring(10, 2);
                        else lblProductionWriteStamp.Text = "Traveller Stage Time Stamp =" + travellertimestamp.Substring(6, 2) + "/" + travellertimestamp.Substring(4, 2) + "/" + travellertimestamp.Substring(0, 4) + " " + travellertimestamp.Substring(8, 2) + ":" + travellertimestamp.Substring(10, 2) + ":" + travellertimestamp.Substring(12, 2);
                    }
                    else lblProductionWriteStamp.Text = "";
                    testPosition += 8;
                }
                return "";
            }
            catch (Exception)
            {
                return metertravelerstatus + ", Invalid Date & Time =" + dtFlag;
            }
        }

        #endregion

      

    }
    
}
