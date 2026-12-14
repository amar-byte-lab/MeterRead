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
    public partial class frmAnomaly : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
       // Label[] lblParametersList;
      
        AppSettings objappSettings = new AppSettings();
       // Label[] lblstatusList;
        public frmAnomaly()
        {
            InitializeComponent();
            FillParameterList();
        }

        private void frmReadFlashStatus_Load(object sender, EventArgs e)
        {
           
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void btnPCBARead_Click(object sender, EventArgs e)
        {
            try
            {
                grpFlashStatus.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                TextBox[] texboxobject = new TextBox[] { };
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                byte[] OBIS = DLMSDataStracture.AnomalyDataStracture.AnomalyOBIS;
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE || objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2) OBIS = DLMSDataStracture.AnomalyDataStracture.AnomalyOBIS_Sapphire;
                if (!objLI.ReadByteFromMeter(OBIS, texboxobject, "0", 1M, DLMSDataStracture.AnomalyDataStracture.AnomalyClassID, DLMSDataStracture.AnomalyDataStracture.AnomalyValueAttribute)) return;
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH) FillAnamolyStatus(GlobalObjects.objSerialComm.ReceiveBuffer);
                else if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH) FillAnamolyStatus_1Phase(GlobalObjects.objSerialComm.ReceiveBuffer);
                else if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE) FillAnomalyStatus_Sapphire(GlobalObjects.objSerialComm.ReceiveBuffer);
                else if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2) FillAnamolyStatus_SapphireS2(GlobalObjects.objSerialComm.ReceiveBuffer);
                 
                objLI.DisplayStatusMsg("Reading Successfull!", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpFlashStatus.Enabled = true;
            }
        }
        /// <Anamoly Byte structure>
        ///    Parameter Name							Bytes Length
         ///   Magnitron Tamper Status ( E005) - Bit 0"	    1
        ///    Flash ( Flash1 + Flash2)					    1
        ///    EEPROM										1
        ///    SMPS										    1
        ///    RTC Bad + RTC Stop + RTC bat Remove			1
        ///    Reserved									    1
        ///    Reserved									    1
        ///    Reserved									    1
        ///    RTC Bat Low									1
        ///    Main Bat Low								    1
        ///    Reserved									    1
        ///    Reserved									    1
        ///    Main battery Voltage						    2
        ///    RTC battery Voltage							2
        /// </summary>
        /// <param name="receivedData"></param>
        private void FillAnamolyStatus(byte[] receivedData)
        {

            float RecevData = 0;
            Int16 TempCounter = 0;

            List<string> statusValue = new List<string>();

             int paracnt = 0;

             while (paracnt++ < listViewAnamoly.Items.Count) statusValue.Add("NOT WORKING");
             

           
            TempCounter = 20;

            if (receivedData[TempCounter++] == 1) statusValue[0] = "WORKING";
            if (receivedData[TempCounter++] == 1) statusValue[1] = "WORKING";          
            if (receivedData[TempCounter++] == 1) statusValue[2] = "WORKING";           
            if (receivedData[TempCounter++] == 1) statusValue[3] = "WORKING";            
            if (receivedData[TempCounter++] == 1) statusValue[4] = "WORKING";
            TempCounter += 3;//-----3 reserve Bytes
            if (receivedData[TempCounter++] == 1) statusValue[5] = "WORKING";
            if (receivedData[TempCounter++] == 1) statusValue[6] = "WORKING";
            TempCounter += 2;//-----2 reserve Bytes

            //--Main battery Voltage 2 bytes
            RecevData = Convert.ToInt32((receivedData[TempCounter] << 8) | receivedData[TempCounter + 1]);
            TempCounter+=2;
            RecevData /= 1000;
            statusValue[7] = RecevData.ToString();


            //--RTC battery Voltage 2 bytes
            RecevData = Convert.ToInt32((receivedData[TempCounter] << 8) | receivedData[TempCounter + 1]);
            TempCounter += 2;
            RecevData /= 1000;
            statusValue[8] =  RecevData.ToString();

            UpdateDataToListView(statusValue);
            //paracnt = 0;
            //while (paracnt < statusValue.Count)
            //{
            //    if (statusValue[paracnt].IndexOf("NOT WORKING") >= 0) lblstatusList[paracnt].ForeColor = Color.Red;
            //    else if (statusValue[paracnt].IndexOf("NOT SUPPORTED") >= 0) lblstatusList[paracnt].ForeColor = Color.Black;
            //    else lblstatusList[paracnt].ForeColor = Color.Green;
            //    lblstatusList[paracnt].Text = statusValue[paracnt++];
            //}

        }
        /// <Anamoly Byte structure 1PSM>
        ///    Parameter Name							Bytes Length
        ///    Reserved                        	            1
        ///    Flash                					    1
        ///    EEPROM										1
        ///    Reserved									    1
        ///    RTC Status                       			1
        ///    Reserved									    1
        ///    Reserved									    1
        ///    Reserved									    1
        ///    RTC battery Status							1
        ///    Main battery Status  					    1
        ///    Reserved									    1
        ///    Reserved									    1
        ///    Main battery Voltage						    2
        ///    Reserved         							2
        /// </summary>
        /// <param name="receivedData"></param>
        private void FillAnamolyStatus_1Phase(byte[] receivedData)
        {

            float RecevData = 0;
            Int16 TempCounter = 0;

            List<string> statusValue = new List<string>();

            int paracnt = 0;

            while (paracnt++ < listViewAnamoly.Items.Count) statusValue.Add("NOT WORKING");



            TempCounter = 20;
            TempCounter += 1;//-----1 reserve Bytes
            if (receivedData[TempCounter++] == 1) statusValue[0] = "WORKING";
            if (receivedData[TempCounter++] == 1) statusValue[1] = "WORKING";
            TempCounter += 1;//-----1 reserve Bytes
            if (receivedData[TempCounter++] == 1) statusValue[2] = "WORKING";
            TempCounter += 3;//-----3 reserve Bytes
            if (receivedData[TempCounter++] == 1) statusValue[3] = "WORKING";
            if (receivedData[TempCounter++] == 1) statusValue[4] = "WORKING";
            TempCounter += 2;//-----2 reserve Bytes

            //--Main battery Voltage 2 bytes
            RecevData = Convert.ToInt32((receivedData[TempCounter] << 8) | receivedData[TempCounter + 1]);
            TempCounter += 2;
            RecevData /= 100;
            statusValue[5] = RecevData.ToString();
            UpdateDataToListView(statusValue);

            //paracnt = 0;
            //while (paracnt < statusValue.Count)
            //{
            //    if (statusValue[paracnt].IndexOf("NOT WORKING") >= 0) lblstatusList[paracnt].ForeColor = Color.Red;
            //    else if (statusValue[paracnt].IndexOf("NOT SUPPORTED") >= 0) lblstatusList[paracnt].ForeColor = Color.Black;
            //    else lblstatusList[paracnt].ForeColor = Color.Green;
            //    lblstatusList[paracnt].Text = statusValue[paracnt++];
            //}

        }

        private void FillAnomalyStatus_Sapphire(byte[] receivedData)
        {
            Int16 TempCounter = 0;
            List<string> statusValue = new List<string>();
            int paracnt = 0;
            while (paracnt++ < listViewAnamoly.Items.Count) statusValue.Add("NOT WORKING");
            TempCounter = 20;

            if (receivedData[TempCounter++] == 0) statusValue[0] = "WORKING";
            TempCounter++;// "NOT SUPPORTED";
            if (receivedData[TempCounter++] == 0) statusValue[1] = "WORKING";
            if (receivedData[TempCounter++] == 0) statusValue[2] = "WORKING";
            if (receivedData[TempCounter++] == 0) statusValue[3] = "WORKING";
            if (receivedData[TempCounter++] == 0) statusValue[4] = "WORKING";
            if (receivedData[TempCounter++] == 0) statusValue[5] = "WORKING";

            TempCounter++;// "NOT SUPPORTED";
            TempCounter++;// "NOT SUPPORTED"; 
            TempCounter++;// "NOT SUPPORTED"; 
            TempCounter++;// "NOT SUPPORTED";
            
            if (receivedData[TempCounter++] == 0) statusValue[6] = "WORKING";
            if (receivedData[TempCounter++] == 0) statusValue[7] = "WORKING";
            if (receivedData[TempCounter++] == 0) statusValue[8] = "WORKING";
            if (receivedData[TempCounter++] == 0) statusValue[9] = "WORKING";
            UpdateDataToListView(statusValue);
        }

        /// <Anamoly Byte structure Sapphire S2> 
        /// PCBA Status flag are used for Anomaly as below
        /// Byte No.	Bit No.	  Parameter Name
        ///  Byte 0	    Bit0		Flash 1                     Default Value Come as PASS
        ///	            Bit1		Flash 2 					Default Value Come as PASS
		///	            Bit2		EEPROM 1					 
        ///	            Bit3		EEPROM 2					Default Value Come as PASS
		///	            Bit4		SMPS
		///	            Bit5		RTC Bat Low 
		///	            Bit6		RTC Stop
		///	            Bit7		RTC Bad
        ///   Byte 1	Bit0		RTC Battery Remove
		///	            Bit1		UP Key Status
		///	            Bit2		Down Key Status
		///	            Bit3		MD Key Status
		///	            Bit4		FCO Button Pin Status
		///	            Bit5		PCBA Test LCD Indication
		///	            Bit6		Magnet Sensor Indication
		///	            Bit7		Free bit
        /// </summary>
        /// <param name="receivedData"></param>
        private void FillAnamolyStatus_SapphireS2(byte[] receivedData)
        {

            Int16 indexCounter = 0;
            List<string> statusValue = new List<string>();
            int paracnt = 0;
            while (paracnt++ < listViewAnamoly.Items.Count)
                statusValue.Add("NOT WORKING");

            indexCounter = 20;
            List<char> meterFlag = new List<char>();
            List<object> meterStatusValue = new List<object>();
            char[] Byte1Value = Convert.ToString(Convert.ToInt32(receivedData[indexCounter].ToString()), 2).PadLeft(8, '0').ToCharArray();
            char[] Byte2Value = Convert.ToString(Convert.ToInt32(receivedData[indexCounter + 1].ToString()), 2).PadLeft(8, '0').ToCharArray();
            Array.Reverse(Byte1Value);
            Array.Reverse(Byte2Value);

            int itemCount = 0;
            foreach (var item in Byte1Value)
            {

                //if (itemCount <= 1 || itemCount == 3) { itemCount++; continue; } //Not in use
                meterStatusValue.Add(item == '1' ? true : false);
                itemCount++;
            }
            itemCount = 0;
            foreach (var item in Byte2Value)
            {
                if (itemCount < 7) meterStatusValue.Add(item == '1' ? true : false);
                itemCount++;
            }
            
            paracnt = 0;
            bool isWorking = false;
            foreach (var item in meterStatusValue)
            {
                if (!bool.TryParse(item.ToString(), out isWorking)) statusValue[paracnt] = item.ToString();
                else statusValue[paracnt] = (bool)item == true ? "WORKING" : "NOT WORKING";
                paracnt++;
            }

            UpdateDataToListView(statusValue);
        }



        private void AddParametersToListView(List<string> ParametersListValue)
        {
            try
            {
                listViewAnamoly.Items.Clear();
                foreach (var item in ParametersListValue)
                {
                    ListViewItem lvi = new ListViewItem(item);
                    lvi.SubItems.Add("");
                    listViewAnamoly.Items.Add(lvi);
                }
            }
            catch (Exception)
            {
                return;
            }
        }

        private void UpdateDataToListView(List<string> ParametersListValue)
        {
            try
            {
                int indexCount = 0;
                foreach (var item in ParametersListValue)
                {

                    ListViewItem lvi = listViewAnamoly.Items[indexCount++];
                    if (lvi.SubItems[0].Text == "") lvi.SubItems[1].Text = "";
                    else lvi.SubItems[1].Text = item;

                }
            }
            catch (Exception)
            {
                return;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FillParameterList()
        {
            List<string> ParametersListValue = new List<string>();
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
            {
                ParametersListValue.Add("Magnitron Tamper Status ( E005)");
                ParametersListValue.Add("Flash ( Flash1 + Flash2)");
                ParametersListValue.Add("EEPROM");
                ParametersListValue.Add("SMPS");
                ParametersListValue.Add("RTC Bad + RTC Stop + RTC bat Remove");
                ParametersListValue.Add("RTC Bat Low");
                ParametersListValue.Add("Main Bat Low");
                ParametersListValue.Add("Main Battery Voltage");
                ParametersListValue.Add("RTC Battery Voltage");
            }
            else if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH)
            {

                ParametersListValue.Add("Flash");
                ParametersListValue.Add("EEPROM");
                ParametersListValue.Add("RTC Status");
                ParametersListValue.Add("RTC Battery Status");
                ParametersListValue.Add("Main Battery Status");
                ParametersListValue.Add("Main Battery Voltage");

            }
            else if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2)
            {
                ParametersListValue.Add("Flash 1");
                ParametersListValue.Add("Flash 2");
                ParametersListValue.Add("EEPROM 1(U21)");
                ParametersListValue.Add("EEPROM 2(U15)");
                ParametersListValue.Add("SMPS");
                ParametersListValue.Add("RTC Bat Low");
                ParametersListValue.Add("RTC Stop");
                ParametersListValue.Add("RTC Bad");
                ParametersListValue.Add("RTC Battery Remove");
                ParametersListValue.Add("UP Key Status");
                ParametersListValue.Add("Down Key Status");
                ParametersListValue.Add("MD Key Status");
                ParametersListValue.Add("FCO Button Pin Status");
                ParametersListValue.Add("PCBA Test LCD Indication");
                ParametersListValue.Add("Magnet Sensor Indication");

            }
            else if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE)
            {
                ParametersListValue.Add("FLASH 1");
               // ParametersListValue.Add("FLASH 2");// Not Supported in Sapphitre
                ParametersListValue.Add("FRAM");
                ParametersListValue.Add("UP Button");
                ParametersListValue.Add("Down Button");
                ParametersListValue.Add("MD Button");
                ParametersListValue.Add("FC Button  ");
                //ParametersListValue.Add("Comms Card Removal Button  ");// Not Supported in Sapphitre
                //ParametersListValue.Add("R Phase Relay Malfunction Circuit");// Not Supported in Sapphitre
                //ParametersListValue.Add("Y Phase Relay Malfunction Circuit");// Not Supported in Sapphitre
                //ParametersListValue.Add("B Phase Relay Malfunction Circuit ");// Not Supported in Sapphitre
                ParametersListValue.Add("SMPS -- > Power Supply");
                ParametersListValue.Add("RTC Battery");
                ParametersListValue.Add("RTC");
                ParametersListValue.Add("RTC Value");
            }

            


            AddParametersToListView(ParametersListValue);
        }
 
    }
}
