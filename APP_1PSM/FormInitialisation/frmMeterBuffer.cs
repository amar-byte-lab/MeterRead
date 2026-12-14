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
using System.IO; 
using System.Text.RegularExpressions;
using ApplicationInterface;
namespace App_1Phase.FormInitialisation
{
    public partial class frmMeterBuffer : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;        
        LayerInterface objLI = new LayerInterface();
        byte[] HDLCCommand = new byte[200];
        string data = string.Empty;
        bool isStop = false;
        AppSettings objappSettings = new AppSettings();

        string strDecimal = "0.000";
        int divisor = 1000;

        public frmMeterBuffer()
        {
            InitializeComponent();
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.MicroStar_DLMS) { cmbSensorSelection.Visible = true; cmbSensorSelection.SelectedIndex = 0; Fill_ParameterList_1PDLMS(); }
            else cmbSensorSelection.Visible = false;
            
        }
        private void Fill_ParameterList_1PDLMS()
        {
                dgvMeterBuffer.ColumnCount = 0;
                dgvMeterBuffer.DataSource = null;
                if (cmbSensorSelection.SelectedIndex == 0)//Magnet Hall Sensor
                {
                    dgvMeterBuffer.Columns.Add("ColSno", "S.No.");
                    dgvMeterBuffer.Columns.Add("ColVoltage", "Voltage (Volt)");
                    dgvMeterBuffer.Columns.Add("ColPhaseCurrent", "Phase Current (Amp)");
                    dgvMeterBuffer.Columns.Add("ColNeutralCurrent", "Neutral Current (Amp)");
                    dgvMeterBuffer.Columns.Add("ColActivePowerPhase", "Active Power Phase (kW)");
                    dgvMeterBuffer.Columns.Add("ColActivePowerNeutral", "Active Power Neutral (kW)");
                    dgvMeterBuffer.Columns.Add("ColApparentPowerPhase", "Apparent Power Phase (kVA)");
                    dgvMeterBuffer.Columns.Add("ColApparentPowerNeutral", "Apparent Power Neutral (kVA)");
                    dgvMeterBuffer.Columns.Add("ColReactivePowerPhase", "Reactive Power Phase (kVAr)");
                    dgvMeterBuffer.Columns.Add("ColReactivePowerNeutral", "Reactive Power Neutral (kVAr)");
                    dgvMeterBuffer.Columns.Add("ColFrequency", "Frequency (Hz)");
                    dgvMeterBuffer.Columns.Add("ColPowerFactor", "Power Factor");
                    dgvMeterBuffer.Columns.Add("ColTemperature", "Temperature (°C)");
                    dgvMeterBuffer.Columns.Add("ColDCfieldstrength", "DC field strength (unused)");
                    dgvMeterBuffer.Columns.Add("ColCoveropencount", "Cover open count");
                    dgvMeterBuffer.Columns.Add("ColPushbuttoncount", "Push button count");
                    dgvMeterBuffer.Columns.Add("ColACHallsensor1", "AC Hall sensor 1");
                    dgvMeterBuffer.Columns.Add("ColACHallsensor2", "AC Hall sensor 2");
                    dgvMeterBuffer.Columns.Add("ColSWTLimitcountstatusflag", "SWT Limit count status flag");
                    dgvMeterBuffer.Columns.Add("ColDCHallsensor", "DC Hall sensor");
                }
                else //--3D Magnet Sensor
                {
                    dgvMeterBuffer.Columns.Add("ColSno", "S.No.");
                    dgvMeterBuffer.Columns.Add("ColVoltage", "Voltage (Volt)");
                    dgvMeterBuffer.Columns.Add("ColPhaseCurrent", "Phase Current (Amp)");
                    dgvMeterBuffer.Columns.Add("ColNeutralCurrent", "Neutral Current (Amp)");
                    dgvMeterBuffer.Columns.Add("ColActivePowerPhase", "Active Power Phase (kW)");
                    dgvMeterBuffer.Columns.Add("ColActivePowerNeutral", "Active Power Neutral (kW)");
                    dgvMeterBuffer.Columns.Add("ColApparentPowerPhase", "Apparent Power Phase (kVA)");
                    dgvMeterBuffer.Columns.Add("ColApparentPowerNeutral", "Apparent Power Neutral (kVA)");
                    dgvMeterBuffer.Columns.Add("ColReactivePowerPhase", "Reactive Power Phase (kVAr)");
                    dgvMeterBuffer.Columns.Add("ColReactivePowerNeutral", "Reactive Power Neutral (kVAr)");
                    dgvMeterBuffer.Columns.Add("ColFrequency", "Frequency (Hz)");
                    dgvMeterBuffer.Columns.Add("ColPowerFactor", "Power Factor");
                    dgvMeterBuffer.Columns.Add("ColTemperature", "Temperature (°C)");
                    dgvMeterBuffer.Columns.Add("ColDCfieldstrength", "DC field strength (unused)");
                    dgvMeterBuffer.Columns.Add("ColCoveropencount", "Cover open count");
                    dgvMeterBuffer.Columns.Add("ColPushbuttoncount", "Push button count");
                    dgvMeterBuffer.Columns.Add("ColACHallsensor1", "3D Magnet Sensor Strength Counts-X");
                    dgvMeterBuffer.Columns.Add("ColACHallsensor1", "3D Magnet Sensor Strength Status-X");
                    dgvMeterBuffer.Columns.Add("ColACHallsensor1", "3D Magnet Sensor Strength Counts-Y");
                    dgvMeterBuffer.Columns.Add("ColACHallsensor1", "3D Magnet Sensor Strength Status-Y");
                    dgvMeterBuffer.Columns.Add("ColSWTLimitcountstatusflag", "SWT Limit count status flag");
                    dgvMeterBuffer.Columns.Add("ColACHallsensor1", "3D Magnet Sensor Strength Counts-Z");
                    dgvMeterBuffer.Columns.Add("ColACHallsensor1", "3D Magnet Sensor Strength Status-Z");
                }
                foreach (DataGridViewColumn column in dgvMeterBuffer.Columns)
                {
                    column.Width = 55;
                }
        }

        private void frmMeterBuffer_Load(object sender, EventArgs e)
        {
            toolStripCmbDecimal.SelectedIndex = 0;
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {

            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void lblRead_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            isStop = false;
            lblClose.Enabled = false;
            lblExport.Enabled = false;
            lblRead.Enabled = false;
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                TextBox[] texobj = new TextBox[] {  };
               
                dgvMeterBuffer.RowCount = 0;
                dgvMeterBuffer.DataSource = null;

                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                while (!isStop)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.ReadMeterBufferDataStracture.ReadMeterBufferOBIS, texobj, "0", 100M, DLMSDataStracture.ReadMeterBufferDataStracture.ReadMeterBufferClassID, DLMSDataStracture.ReadMeterBufferDataStracture.ReadMeterBufferValueAttribute)) { return; }
                    if (objappSettings.GetMeterMode() == 0)
                    {
                        if (!FillDataInGrid(GlobalObjects.objSerialComm.ReceiveBuffer)) break;
                    }
                    else
                    {
                        if (!FillDataInGrid_1PDLMS(GlobalObjects.objSerialComm.ReceiveBuffer)) break;
                    }
                    Thread.Sleep(100);
                }
                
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
                lblClose.Enabled = true;
                lblExport.Enabled = true;
                lblRead.Enabled = true;
            }
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
       
        private bool FillDataInGrid(byte[] Blockdata)
        {
            try
            {
                string data = string.Empty;
                int capture_object_definition;
                Decimal number;
                int nRowIndex = 0;              
                int nByteIndex = 18;
                int byteCnt = nByteIndex+2;
                List<string> strvalue = new List<string>();
                capture_object_definition = Blockdata[nByteIndex + 1];             
              
                byte[] buffer = new byte[capture_object_definition];
                
                while (nRowIndex < capture_object_definition)
                {
                    buffer[nRowIndex++] = Blockdata[byteCnt++];
                }

                string strcmdresponse = DLMSDataStracture.GetHexStringPatternByte(buffer);
                  if (strcmdresponse.Length >= 80)
                    {
                        int startIndex = 0;
                        string StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 8));
                        if (Decimal.TryParse(StrData, out number)) { strvalue.Add((Convert.ToDecimal(StrData) / 100).ToString("0.00")); }
                        else strvalue.Add(StrData);
                        startIndex += 8;
                        StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 8));
                        if (Decimal.TryParse(StrData, out number)) { strvalue.Add( (Convert.ToDecimal(StrData) / 1000).ToString("0.000")); }
                        else strvalue.Add(StrData);
                        startIndex += 8;
                        StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 8));
                        if (Decimal.TryParse(StrData, out number)) { strvalue.Add( (Convert.ToDecimal(StrData) / 1000).ToString("0.000")); }
                        else strvalue.Add( StrData);
                        startIndex += 8;
                        StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 8));
                        if (Decimal.TryParse(StrData, out number)) { strvalue.Add( (Convert.ToDecimal(StrData) / 1000).ToString("0.000")); }
                        else strvalue.Add( StrData);
                        startIndex += 8;
                        StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 8));
                        if (Decimal.TryParse(StrData, out number)) { strvalue.Add( (Convert.ToDecimal(StrData) / 1000).ToString("0.000")); }
                        else strvalue.Add( StrData);
                        startIndex += 8;
                        StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 8));
                        if (Decimal.TryParse(StrData, out number)) { strvalue.Add( (Convert.ToDecimal(StrData) / 1000).ToString("0.000")); }
                        else strvalue.Add( StrData);
                        startIndex += 8;
                        StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 8));
                        if (Decimal.TryParse(StrData, out number)) { strvalue.Add( (Convert.ToDecimal(StrData) / 1000).ToString("0.000")); }
                        else strvalue.Add( StrData);
                        startIndex += 8;
                        StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 8));
                        if (Decimal.TryParse(StrData, out number)) { strvalue.Add( (Convert.ToDecimal(StrData) / 1000).ToString("0.000")); }
                        else strvalue.Add( StrData);
                        startIndex += 8;
                        StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 8));
                        if (Decimal.TryParse(StrData, out number)) { strvalue.Add( (Convert.ToDecimal(StrData) / 1000).ToString("0.000")); }
                        else strvalue.Add( StrData);
                        startIndex += 8;
                        StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 4));
                        if (Decimal.TryParse(StrData, out number)) { strvalue.Add( (Convert.ToDecimal(StrData) / 100).ToString("0.00")); }
                        else strvalue.Add( StrData);
                        startIndex += 4;
                        StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 4));
                        if (Decimal.TryParse(StrData, out number)) { strvalue.Add( (Convert.ToDecimal(StrData) / 10).ToString("0.0")); }
                        else strvalue.Add( StrData);
                        startIndex += 4;
                        StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 4));
                        if (Decimal.TryParse(StrData, out number)) { strvalue.Add( Convert.ToDecimal(StrData).ToString("0")); }
                        else strvalue.Add( StrData);
                        startIndex += 4;
                        StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 4));
                        if (Decimal.TryParse(StrData, out number)) { strvalue.Add(Convert.ToDecimal(StrData).ToString("0")); }
                        else strvalue.Add(StrData);
                        startIndex += 4;
                        StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 4));
                        if (Decimal.TryParse(StrData, out number)) { strvalue.Add(Convert.ToDecimal(StrData).ToString("0")); }
                        else strvalue.Add(StrData);
                        startIndex += 4;
                        if (strcmdresponse.Length > 92) //-------------For 64K BESCOM Specefic
                        {
                            //----------Test Byte Status - 1 Bytet-----------------------
                            StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 2));
                            if (Decimal.TryParse(StrData, out number)) { strvalue.Add(Convert.ToDecimal(StrData).ToString("0")); }
                            else strvalue.Add(StrData);
                            startIndex += 2;
                            //----------Main Battery Voltage - 2 Bytet-----------------------
                            StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 4));
                            if (Decimal.TryParse(StrData, out number)) { strvalue.Add((Convert.ToDecimal(StrData) / 100).ToString("0.00")); }
                            else strvalue.Add(StrData);
                            startIndex += 4;
                            //----------RTC Battery Voltage - 2 Bytet-----------------------
                            StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 2));
                            if (Decimal.TryParse(StrData, out number))
                            {
                                if (number == 0) strvalue.Add("Not OK");
                                else if (number == 1) strvalue.Add("OK");
                                else strvalue.Add("Unknown");
                            }
                            else strvalue.Add(StrData);
                            startIndex += 2;
                            //----------Magnetron Tamper Counter - 1 Bytet-----------------------
                          
                            StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 2));
                            if (Decimal.TryParse(StrData, out number))
                            {
                                string bitsValue = Convert.ToString(Convert.ToInt32(StrData, 10), 2).PadLeft(8,'0');
                                strvalue.Add(bitsValue.Substring(0, 1)); //LOGIN Pin status: bit 7th
                                strvalue.Add(Convert.ToInt32(bitsValue.Substring(1), 2).ToString("0"));//Magnetron Tamper Counter: bit 0-6
                                // strvalue.Add(Convert.ToDecimal(StrData).ToString("0"));
                            }
                            else { strvalue.Add(StrData); strvalue.Add(StrData); /*LOGIN Pin status & Magnetron Tamper Counter as default*/}
                            startIndex += 2;
                            //----------Push Button Counter - 1 Bytet-----------------------
                            StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 2));
                            if (Decimal.TryParse(StrData, out number)) { strvalue.Add(Convert.ToDecimal(StrData).ToString("0")); }
                            else strvalue.Add(StrData);
                            startIndex += 2;
                            //----------AC magnet Field count - 2 Bytet-----------------------
                            StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 4));
                            if (Decimal.TryParse(StrData, out number)) { strvalue.Add(Convert.ToDecimal(StrData).ToString("0")); }
                            else strvalue.Add(StrData);
                            startIndex += 4;
                            //----------Magnet Tamper count - 2 Bytet-----------------------
                            StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 4));
                            if (Decimal.TryParse(StrData, out number)) { strvalue.Add(Convert.ToDecimal(StrData).ToString("0")); }
                            else strvalue.Add(StrData);
                            startIndex += 4;
                            //----------Case Tamper count - 2 Bytet-----------------------
                            StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 4));
                            if (Decimal.TryParse(StrData, out number)) { strvalue.Add(Convert.ToDecimal(StrData).ToString("0")); }
                            else strvalue.Add(StrData);
                            startIndex += 4;
                            //----------Comms removal status - 1 Bytet 0-->comms present AND 1-->comms remove------------
                            StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 2));
                            if (Decimal.TryParse(StrData, out number)) 
                            {
                                if (number == 0) strvalue.Add("Present");
                                else if (number == 1) strvalue.Add("Removed");
                                else strvalue.Add("Unknown"); 
                            }
                            else strvalue.Add(StrData);
                            startIndex += 2;
                            //----------Hall Sensor Status - 1 Bytet (only 3 bit used)-----------------------
                            //Pin status: bit 0,1,3 are used for status bit 4-7 are reserved 
                            StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(startIndex, 2));
                            if (Decimal.TryParse(StrData, out number))
                            {
                                string bitsValue = Convert.ToString(Convert.ToInt32(StrData, 10), 2).PadLeft(8, '0');
                                string sensorPinStatus = bitsValue.Substring(7, 1) == "1" ? "P5.3-->High" : "P5.3-->Low";
                                sensorPinStatus += bitsValue.Substring(6, 1) == "1" ? ",P5.2-->High" : ",P5.2-->Low";
                                sensorPinStatus += bitsValue.Substring(5, 1) == "1" ? ",P5.4-->High" : ",P5.4-->Low";
                                strvalue.Add(sensorPinStatus);
                            }
                            else { strvalue.Add(StrData); strvalue.Add(StrData); } 
                            startIndex += 2;
                        }

                    }
                    int rcnt = 0;
                    dgvMeterBuffer.Rows.Add();
                    dgvMeterBuffer.Rows[dgvMeterBuffer.RowCount - 1].Cells[rcnt++].Value = dgvMeterBuffer.RowCount;
                    while (rcnt <= strvalue.Count)
                    {
                        dgvMeterBuffer.Rows[dgvMeterBuffer.RowCount - 1].Cells[rcnt].Value = strvalue[rcnt-1];
                        rcnt++;
                    }

                    dgvMeterBuffer.CurrentCell = dgvMeterBuffer[0, dgvMeterBuffer.RowCount - 1];
                    Application.DoEvents();
                    Application.DoEvents();
                    Application.DoEvents();
                                
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

               
        /// <MeterBuffer 1P-DLMS Byte Structure>
        /// S.N.   Parameter						Size (bytes)
       ///    1		Voltage	2
       ///    2		Phase Current					4
       ///    3		Neutral Current					4
       ///    4		Active Power Phase				4
       ///    5		Active Power Neutral			4
       ///    6		Apparent Power Phase			4
       ///    7		Apparent Power Neutral			4
       ///    8		Reactive Power Phase			4
       ///    9		Reactive Power Neutral			4
       ///    10	Frequency						2
       ///    11	Power Factor					2
       ///    12	Temperature						2
       ///    13	DC field strength (unused)		2
       ///    14	Cover open count				1
       ///    15	Push button count				1
       ///    16	AC Hall sensor 					1	(for VIN Cost Down 3D sensor : 7 MSB bits for X direction count, 1 LSB bit for magnet status)
       ///    17	AC Hall sensor 					2	(for VIN Cost Down 3D sensor : 7 MSB bits for Y direction count, 1 LSB bit for magnet status)
       ///    18	SWT Limit count status flag		1 (0 -> data correct, 1 -> data corrupted)
       ///    19	DC Hall sensor					7   (for VIN Cost Down 3D sensor : 7 MSB bits for Z direction count, 1 LSB bit for magnet status)
       /// </summary>
       /// <param name="Blockdata"></param>
       /// <returns></returns>
      
        private bool FillDataInGrid_1PDLMS(byte[] Blockdata)
        {
            try
            {
                string data = string.Empty;
                int capture_object_definition;
                Decimal number;
                int nRowIndex = 0;
                int nByteIndex = 18;
                int byteCnt = nByteIndex + 2;
                List<string> strvalue = new List<string>();
                capture_object_definition = Blockdata[nByteIndex + 1];

                byte[] buffer = new byte[capture_object_definition];

                while (nRowIndex < capture_object_definition)
                {
                    buffer[nRowIndex++] = Blockdata[byteCnt++];
                }
              
                string strcmdresponse = DLMSDataStracture.GetHexStringPatternByte(buffer);
               // strcmdresponse ="3B5DA313000000000000C0D4010000000000C0D4010000000000C0D40100000000007D130000830100000000180A007CC3117E";
                if (strcmdresponse.Length >= 80)
                {
                    string StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(0, 4));
                    if (Decimal.TryParse(StrData, out number)) { strvalue.Add((Convert.ToDecimal(StrData) / 100).ToString("0.00")); }
                    else strvalue.Add(StrData);
                    StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(4, 8));
                    if (Decimal.TryParse(StrData, out number)) { strvalue.Add((Convert.ToDecimal(StrData) / 1000).ToString("0.000")); }
                    else strvalue.Add(StrData);
                    StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(12, 8));
                    if (Decimal.TryParse(StrData, out number)) { strvalue.Add((Convert.ToDecimal(StrData) / 1000).ToString("0.000")); }
                    else strvalue.Add(StrData);
                    StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(20, 8));
                    if (Decimal.TryParse(StrData, out number)) { strvalue.Add((Convert.ToDecimal(StrData) / divisor).ToString(strDecimal)); }
                    else strvalue.Add(StrData);
                    StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(28, 8));
                    if (Decimal.TryParse(StrData, out number)) { strvalue.Add((Convert.ToDecimal(StrData) / divisor).ToString(strDecimal)); }
                    else strvalue.Add(StrData);
                    StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(36, 8));
                    if (Decimal.TryParse(StrData, out number)) { strvalue.Add((Convert.ToDecimal(StrData) / divisor).ToString(strDecimal)); }
                    else strvalue.Add(StrData);
                    StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(44, 8));
                    if (Decimal.TryParse(StrData, out number)) { strvalue.Add((Convert.ToDecimal(StrData) / divisor).ToString(strDecimal)); }
                    else strvalue.Add(StrData);
                    StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(52, 8));
                    if (Decimal.TryParse(StrData, out number)) { strvalue.Add((Convert.ToDecimal(StrData) / divisor).ToString(strDecimal)); }
                    else strvalue.Add(StrData);
                    StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(60, 8));
                    if (Decimal.TryParse(StrData, out number)) { strvalue.Add((Convert.ToDecimal(StrData) / divisor).ToString(strDecimal)); }
                    else strvalue.Add(StrData);
                    StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(68, 4));
                    if (Decimal.TryParse(StrData, out number)) { strvalue.Add((Convert.ToDecimal(StrData) / 100).ToString("0.00")); }
                    else strvalue.Add(StrData);
                    StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(72, 4));
                    if (Decimal.TryParse(StrData, out number)) { strvalue.Add((Convert.ToDecimal(StrData) / 1000).ToString("0.000")); }
                    else strvalue.Add(StrData);
                    StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(76, 4));//--------Temperature------------
                    if (Decimal.TryParse(StrData, out number)) { strvalue.Add((Convert.ToDecimal(StrData) / 10).ToString("0.0")); }
                    else strvalue.Add(StrData);
                    StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(80, 4));
                    if (Decimal.TryParse(StrData, out number)) { strvalue.Add(Convert.ToDecimal(StrData).ToString("0")); }
                    else strvalue.Add(StrData);

                    if (strcmdresponse.Length >= 96) //-------------For 64K BESCOM Specefic
                    {
                        //----------Cover Open Coun - 1 Bytet-----------------------
                        StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(84, 2));
                        if (Decimal.TryParse(StrData, out number)) { strvalue.Add(Convert.ToDecimal(StrData).ToString("0")); }
                        else strvalue.Add(StrData);
                        //----------Push Button Count - 1 Byte-----------------------
                        StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(86, 2));
                        if (Decimal.TryParse(StrData, out number)) { strvalue.Add(Convert.ToDecimal(StrData).ToString("0")); }
                        else strvalue.Add(StrData);
                        //----------AC_HALL_SENSOR-1 Count - 1 Byte-----------------------
                        StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(88, 2));
                        if (cmbSensorSelection.SelectedIndex == 0)// Hall Sensor
                        {
                            if (Decimal.TryParse(StrData, out number)) { strvalue.Add(Convert.ToDecimal(StrData).ToString("0")); }
                            else strvalue.Add(StrData);
                        }
                        else
                        {
                            string bitsValue = Convert.ToString(Convert.ToInt32(StrData, 10), 2).PadLeft(8, '0');
                            strvalue.Add(Convert.ToString(Convert.ToInt32(bitsValue.Substring(0,7), 2), 10));
                            strvalue.Add( bitsValue.Substring(7, 1));
                        }
                        //----------AC_HALL_SENSOR-2 Count - 1 Byte-----------------------
                        StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(90, 2));
                        if (cmbSensorSelection.SelectedIndex == 0)// Hall Sensor
                        {
                            if (Decimal.TryParse(StrData, out number)) { strvalue.Add(Convert.ToDecimal(StrData).ToString("0")); }
                            else strvalue.Add(StrData);
                        }
                        else
                        {
                            string bitsValue = Convert.ToString(Convert.ToInt32(StrData, 10), 2).PadLeft(8, '0');
                            strvalue.Add(Convert.ToString(Convert.ToInt32(bitsValue.Substring(0, 7), 2), 10));
                            strvalue.Add(bitsValue.Substring(7, 1));
                        }
                        //----------Memory Status - 1 Byte----------------------- 
                        //StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(92, 2)); ---Unused
                        StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(92, 2));
                        if (Decimal.TryParse(StrData, out number)) { strvalue.Add(Convert.ToDecimal(StrData).ToString("0")); }
                        else strvalue.Add(StrData);
                        //----------DC_HALL_SENSOR Count - 2 Byte-----------------------
                        StrData = DLMSDataStracture.HexToDecimalConversion(strcmdresponse.Substring(94, 2));
                        if (cmbSensorSelection.SelectedIndex == 0)// Hall Sensor
                        {
                            if (Decimal.TryParse(StrData, out number)) { strvalue.Add(Convert.ToDecimal(StrData).ToString("0")); }
                            else strvalue.Add(StrData);
                        }
                        else
                        {
                            string bitsValue = Convert.ToString(Convert.ToInt32(StrData, 10), 2).PadLeft(8, '0');
                            strvalue.Add(Convert.ToString(Convert.ToInt32(bitsValue.Substring(0, 7), 2), 10));
                            strvalue.Add(bitsValue.Substring(7, 1));
                        }
                    }

                }
                int rcnt = 0;
                dgvMeterBuffer.Rows.Add();
                dgvMeterBuffer.Rows[dgvMeterBuffer.RowCount - 1].Cells[rcnt++].Value = dgvMeterBuffer.RowCount;
                while (rcnt <= strvalue.Count)
                {
                    dgvMeterBuffer.Rows[dgvMeterBuffer.RowCount - 1].Cells[rcnt].Value = strvalue[rcnt - 1];
                    rcnt++;
                }

                dgvMeterBuffer.CurrentCell = dgvMeterBuffer[0, dgvMeterBuffer.RowCount - 1];
                Application.DoEvents();
                Application.DoEvents();
                Application.DoEvents();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        private void lblStop_Click(object sender, EventArgs e)
        {
            isStop = true;
            Application.DoEvents();
        }

        void DataGridToExcel()
        {
            try
            {
                // Create new SaveFileDialog object
                SaveFileDialog DialogSave = new SaveFileDialog();

                // Default file extension
                DialogSave.DefaultExt = "Excel Workbook";

                // Available file extensions
                //DialogSave.Filter = "Excel file (*.xls)|*.xls|All files (*.*)|*.*";
                DialogSave.Filter = "Excel file (*.xls)|*.xls";
                // Adds a extension if the user does not
                DialogSave.AddExtension = true;

                // Restores the selected directory, next time
                DialogSave.RestoreDirectory = true;

                //To Set the Default FileName as the MeterID
                DialogSave.FileName = "ReadMeterBuffer";

                // Dialog title
                DialogSave.Title = "Save Dialog";

                // Startup directory
                //DialogSave.InitialDirectory = System.Windows.Forms.Application.StartupPath;

                // Show the dialog and process the result
                if (DialogSave.ShowDialog() == DialogResult.OK)
                {
                    DialogSave.FileName.Trim();
                    if (DialogSave.FileName == "")
                    {
                        return;
                    }
                }
                else
                {
                    return;
                }
                StreamWriter wr = new StreamWriter(DialogSave.FileName);
                /*For General ReadOut*/
                if (dgvMeterBuffer.RowCount > 1)
                {
                    wr.Write("\r\n" + "         Meter Buffer Parameters " + "\r\n" + "\r\n");
                    for (int i = 0; i < this.dgvMeterBuffer.Columns.Count; i++)
                    {
                        wr.Write(this.dgvMeterBuffer.Columns[i].Name.ToString().ToUpper() + "\t");
                    }
                    wr.WriteLine();

                    for (int i = 0; i < (this.dgvMeterBuffer.Rows.Count - 1); i++)
                    {
                        for (int j = 0; j < this.dgvMeterBuffer.Columns.Count; j++)
                        {
                            if (this.dgvMeterBuffer.Rows[i].Cells[j].Value != null)
                                wr.Write(this.dgvMeterBuffer.Rows[i].Cells[j].Value + "\t");
                            else
                            {
                                wr.Write("\t");
                            }
                        }
                        wr.WriteLine();
                    }
                }
                wr.Close();
                DialogSave.Dispose();
                DialogSave = null;
                MessageBox.Show("Data Saved Successfully", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void lblExport_Click(object sender, EventArgs e)
        {
            DataGridToExcel();
        }

        private void toolStripCmbDecimal_SelectedIndexChanged(object sender, EventArgs e)
        {
            ToolStripComboBox cmb = sender as ToolStripComboBox;
            if (cmb.SelectedItem.ToString().Contains("5"))
            {
                divisor = 100000;
                strDecimal = "0.00000";
            }
            else
            {
                divisor = 1000;
                strDecimal = "0.000";
            }
        }

        private void cmbSensorSelection_SelectedIndexChanged(object sender, EventArgs e)
        {
            Fill_ParameterList_1PDLMS();
        }


    }
}
