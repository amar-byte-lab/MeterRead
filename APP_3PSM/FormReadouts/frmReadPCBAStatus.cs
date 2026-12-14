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
    public partial class frmReadFlashStatus : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        List<string> ParametersListValue;
        AppSettings objappSettings = new AppSettings();
        public frmReadFlashStatus()
        {
            InitializeComponent();
            ParametersListValue = new List<string>();
        }

        private void frmReadFlashStatus_Load(object sender, EventArgs e)
        {
            FillParameters();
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
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.ReadFlashStatusDataStracture.ReadFlashStatusOBIS, texboxobject, "0", 1M, DLMSDataStracture.ReadFlashStatusDataStracture.ReadFlashStatusClassID, DLMSDataStracture.ReadFlashStatusDataStracture.ReadFlashStatusValueAttribute)) return;
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE) FillPCBAStatus(GlobalObjects.objSerialComm.ReceiveBuffer);
                else if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2) FillPCBAStatus_SapphireS2(GlobalObjects.objSerialComm.ReceiveBuffer);
                else FillPCBAStatus_Falcon2(GlobalObjects.objSerialComm.ReceiveBuffer);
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

        private void FillPCBAStatus_Falcon2(byte[] receivedData)
        {

            float RecevData = 0;
            Int16 TempCounter = 0;

            List<string> statusValue = new List<string>();

             int paracnt = 0;

             while (paracnt++ < listViewPcbaStatus.Items.Count) statusValue.Add("NOT WORKING");
             statusValue[20] ="NOT LOGED";

           
            TempCounter = 20;

            if (receivedData[TempCounter++] == 1) statusValue[0] = "WORKING";
            if (receivedData[TempCounter++] == 1) statusValue[1] = "WORKING";          
            if (receivedData[TempCounter++] == 1) statusValue[2] = "WORKING";           
            if (receivedData[TempCounter++] == 1) statusValue[3] = "WORKING";            
            if (receivedData[TempCounter++] == 1) statusValue[4] = "WORKING";
            if (receivedData[TempCounter++] == 1) statusValue[5] = "WORKING";
            if (receivedData[TempCounter++] == 1) statusValue[6] = "WORKING";
            if (receivedData[TempCounter++] == 1) statusValue[7] = "WORKING";

            //string Sensorstatus = Convert.ToString(receivedData[TempCounter++], 2).ToString().PadLeft(8, '0');
            //if (Sensorstatus.Substring(7, 1) == "1") statusValue[8] = "WORKING";
            //if (Sensorstatus.Substring(6, 1) == "1") statusValue[9] = "WORKING";

            
            string relaymalfunstatus = Convert.ToString(receivedData[TempCounter++], 2).ToString().PadLeft(8, '0');
            if (relaymalfunstatus.Substring(7, 1) == "1") statusValue[8] = "WORKING";
            if (relaymalfunstatus.Substring(6, 1) == "1") statusValue[9] = "WORKING";
            if (relaymalfunstatus.Substring(5, 1) == "1") statusValue[10] = "WORKING";
            
            if (receivedData[TempCounter++] == 1) statusValue[11] = "WORKING";
            if (receivedData[TempCounter++] == 1) statusValue[12] = "WORKING";
            if (receivedData[TempCounter++] == 1) statusValue[13] = "WORKING";
            if (receivedData[TempCounter++] == 1) statusValue[14] = "WORKING";
           
            RecevData = Convert.ToInt32((receivedData[TempCounter] << 8) | receivedData[TempCounter + 1]);
            TempCounter++;
            TempCounter++;
            RecevData /= 1000;
            statusValue[15] = RecevData.ToString();

            RecevData = Convert.ToInt32((receivedData[TempCounter] << 8) | receivedData[TempCounter + 1]);
            TempCounter++;
            TempCounter++;
            RecevData /= 1000;
            statusValue[16] = RecevData.ToString();

            RecevData = Convert.ToInt32((receivedData[TempCounter] << 8) | receivedData[TempCounter + 1]);
            TempCounter += 2;
            RecevData /= 1000;
            statusValue[17] =  RecevData.ToString();

            string magneticSensorTest = Convert.ToString(receivedData[TempCounter++], 2).ToString().PadLeft(8, '0');
            if (magneticSensorTest.Substring(7, 1) == "1") statusValue[18] = "WORKING";
            if (magneticSensorTest.Substring(6, 1) == "1") statusValue[19] = "WORKING";
            string coveropenTest = Convert.ToString(receivedData[TempCounter++], 2).ToString().PadLeft(8, '0');
            if (coveropenTest.Substring(7, 1) == "1") statusValue[20] = "LOGED";

            string DidiFlagBits= Convert.ToString(receivedData[TempCounter++], 2).ToString().PadLeft(8, '0');
            string didoFlagStatus = "";
            if (DidiFlagBits.Substring(7, 1) == "1") didoFlagStatus = "Pin1-High,";
            else didoFlagStatus = "Pin1-Low,";
            if (DidiFlagBits.Substring(6, 1) == "1") didoFlagStatus += "Pin2-High,";
            else didoFlagStatus += "Pin2-Low,";
            if (DidiFlagBits.Substring(5, 1) == "1") didoFlagStatus += "Pin3-High,";
            else didoFlagStatus += "Pin3-Low,";
            if (DidiFlagBits.Substring(4, 1) == "1") didoFlagStatus += "Pin4-High,";
            else didoFlagStatus += "Pin4-Low,";
            if (DidiFlagBits.Substring(3, 1) == "1") didoFlagStatus += "Pin5-High";
            else didoFlagStatus += "Pin5-Low";
            statusValue[21] = didoFlagStatus;

            UpdateDataToListView(statusValue);

            //paracnt = 0;
            //while (paracnt < statusValue.Count)
            //{
            //    if (statusValue[paracnt].IndexOf("NOT WORKING") >= 0 || statusValue[paracnt] == "LOGED") lblstatusList[paracnt].ForeColor = Color.Red;
            //    else if (statusValue[paracnt].IndexOf("NOT SUPPORTED") >= 0) lblstatusList[paracnt].ForeColor = Color.Black;
            //    else lblstatusList[paracnt].ForeColor = Color.Green;
            //    lblstatusList[paracnt].Text = statusValue[paracnt++];
            //}

        }

        private void FillPCBAStatus(byte[] receivedData)
        {

            float RecevData = 0;
            Int16 TempCounter = 0;

            List<string> statusValue = new List<string>();

            int paracnt = 0;

            while (paracnt++ < listViewPcbaStatus.Items.Count) statusValue.Add("NOT WORKING");
           


            TempCounter = 20;

            if (receivedData[TempCounter++] == 1) statusValue[0] = "WORKING";
            TempCounter++;// "NOT SUPPORTED";
          
            if (receivedData[TempCounter++] == 1) statusValue[1] = "WORKING";
            if (receivedData[TempCounter++] == 1) statusValue[2] = "WORKING";
            if (receivedData[TempCounter++] == 1) statusValue[3] = "WORKING";
            if (receivedData[TempCounter++] == 1) statusValue[4] = "WORKING";
            if (receivedData[TempCounter++] == 1) statusValue[5] = "WORKING";
            TempCounter++;//  "NOT SUPPORTED";
            TempCounter++;// "NOT SUPPORTED";
            TempCounter++;//  "NOT SUPPORTED"; 
            TempCounter++;//  "NOT SUPPORTED";
             
            if (receivedData[TempCounter++] == 1) statusValue[6] = "WORKING";
            if (receivedData[TempCounter++] == 1) statusValue[7] = "WORKING";
            if (receivedData[TempCounter++] == 1) statusValue[8] = "WORKING";
            if (receivedData[TempCounter++] == 1) statusValue[9] = "WORKING";


            RecevData = Convert.ToInt32((receivedData[TempCounter] << 8) | receivedData[TempCounter + 1]);
            TempCounter++;
            TempCounter++;
            RecevData /= 1000;
            statusValue[10] = RecevData.ToString("0.000");


            TempCounter++;// "NOT SUPPORTED";
            


            RecevData = Convert.ToInt32((receivedData[TempCounter] << 8) | receivedData[TempCounter + 1]);
            TempCounter += 2;
            RecevData /= 1000;
            statusValue[11] = RecevData.ToString("0.000");

            string magneticSensorTest = Convert.ToString(receivedData[TempCounter++], 2).ToString().PadLeft(8, '0');
            if (magneticSensorTest.Substring(7, 1) == "1") statusValue[12] = "WORKING";
            if (magneticSensorTest.Substring(6, 1) == "1") statusValue[13] = "WORKING";
            string coveropenTest = Convert.ToString(receivedData[TempCounter++], 2).ToString().PadLeft(8, '0');
            if (coveropenTest.Substring(7, 1) == "1") statusValue[14] = "LOGED";

            
                if (receivedData[TempCounter++] == 1) statusValue[15] = "WORKING";
            
            

            UpdateDataToListView(statusValue);
            //paracnt = 0;
            //while (paracnt < statusValue.Count)
            //{
            //    if (statusValue[paracnt].IndexOf("NOT WORKING") >= 0 || statusValue[paracnt] == "LOGED") lblstatusList[paracnt].ForeColor = Color.Red;
            //    else if (statusValue[paracnt].IndexOf("NOT SUPPORTED") >= 0) lblstatusList[paracnt].ForeColor = Color.Black;
            //    else lblstatusList[paracnt].ForeColor = Color.Green;
            //    lblstatusList[paracnt].Text = statusValue[paracnt++];
            //}

        }

        private void FillPCBAStatus_SapphireS2(byte[] receivedData)
        {
           // receivedData = DLMSDataStracture.GetByteFromHexStringPattern("7ea055810002040152dc4fe6e700c401c1000940ff2128000000000068014a012c01f0d50100030002000000000000000000000000000000000000000000000000000000000000000000000000000000000000009aee7e");
            
            float RecevData = 0;
            Int16 indexCounter = 0;
            byte[] tempBuffer = new byte[2];
            List<string> statusValue = new List<string>();
            int paracnt = 0;
            while (paracnt++ < listViewPcbaStatus.Items.Count)
                  statusValue.Add("NOT WORKING");
                 

            indexCounter = 20;
            List<char> meterFlag = new List<char>();
            List<object> meterStatusValue = new List<object>();
            char[] Byte1Value = Convert.ToString(Convert.ToInt32(receivedData[indexCounter].ToString()), 2).PadLeft(8, '0').ToCharArray();
            char[] Byte2Value = Convert.ToString(Convert.ToInt32(receivedData[indexCounter+1].ToString()), 2).PadLeft(8, '0').ToCharArray();
            char[] Byte3Value = Convert.ToString(Convert.ToInt32(receivedData[indexCounter+2].ToString()), 2).PadLeft(8, '0').ToCharArray();
            Array.Reverse(Byte1Value);
            Array.Reverse(Byte2Value);
            Array.Reverse(Byte3Value);

            int itemCount = 0;
            foreach (var item in Byte1Value)
            {
                meterStatusValue.Add(item == '1' ? true : false);
                itemCount++;
            }
            itemCount = 0;
            foreach (var item in Byte2Value)
            {
                if (itemCount < 7) meterStatusValue.Add(item == '1' ? true : false);
                itemCount++;
            }
            //----------------Byte 3 is free----------------

            indexCounter += 3;//Reserve Bytes
            indexCounter += 5;//Reserve Bytes
            //--------------------------Numeric data coming in reverse order---------------------
            Array.Copy(receivedData, indexCounter, tempBuffer, 0, tempBuffer.Length);
            Array.Reverse(tempBuffer);
            meterStatusValue.Add((decimal.Parse(DLMSDataStracture.FormatData(tempBuffer,false)) / 100).ToString("0.00"));//DVcc voltage
            indexCounter += 2;

            Array.Copy(receivedData, indexCounter, tempBuffer, 0, tempBuffer.Length);
            Array.Reverse(tempBuffer);
            meterStatusValue.Add((decimal.Parse(DLMSDataStracture.FormatData(tempBuffer, false)) / 100).ToString("0.00"));//Main battery Voltage
            indexCounter += 2;

            Array.Copy(receivedData, indexCounter, tempBuffer, 0, tempBuffer.Length);
            Array.Reverse(tempBuffer);
            meterStatusValue.Add((decimal.Parse(DLMSDataStracture.FormatData(tempBuffer, false)) / 100).ToString("0.00"));//RTC battery Voltage
            indexCounter += 2;
            
            //--------Magnet Interrupt Count--------------------------------------
            tempBuffer = new byte[2];
            Array.Copy(receivedData, indexCounter, tempBuffer, 0, tempBuffer.Length);
            Array.Reverse(tempBuffer);
            meterStatusValue.Add(DLMSDataStracture.FormatData(tempBuffer, false)); 
            indexCounter += 2;
            //-------------Current status of Production Traveller------------------
            RecevData = Convert.ToInt32(receivedData[indexCounter]);
            meterStatusValue.Add(RecevData.ToString());
            indexCounter += 1;
            
            paracnt = 0;
            bool isWorking=false;
            foreach (var item in meterStatusValue)
	            {
		            if(!bool.TryParse(item.ToString(), out isWorking))statusValue[paracnt] = item.ToString();
                    else  statusValue[paracnt] = (bool)item == true ? "WORKING" : "NOT WORKING";
                    paracnt++;
	            }
            UpdateDataToListView(statusValue);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FillParameters()
        {
                ParametersListValue = new List<string>();
           
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2)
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
                    ParametersListValue.Add("DVcc voltage");
                    ParametersListValue.Add("Main battery Voltage");
                    ParametersListValue.Add("RTC battery Voltage");
                    ParametersListValue.Add("Magnet Interrupt Count");
                    ParametersListValue.Add("Current status of Production Traveler");
                    ParametersListValue.Add("");
                    ParametersListValue.Add("");
                    ParametersListValue.Add("");
                    ParametersListValue.Add("");
                    ParametersListValue.Add("");
                }
                else if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE)
                {
                    ParametersListValue.Add("FLASH 1");
                    //ParametersListValue.Add("FLASH 2");
                    ParametersListValue.Add("FRAM");
                    ParametersListValue.Add("UP Button");
                    ParametersListValue.Add("Down Button");
                    ParametersListValue.Add("MD Button");
                    ParametersListValue.Add("FC Button  ");
                    //ParametersListValue.Add("Comms Card Removal Button  ");
                    //ParametersListValue.Add("R Phase Relay Malfunction Circuit");
                    //ParametersListValue.Add("Y Phase Relay Malfunction Circuit");
                    //ParametersListValue.Add("B Phase Relay Malfunction Circuit ");
                    ParametersListValue.Add("SMPS -- > Power Supply");
                    ParametersListValue.Add("RTC Battery");
                    ParametersListValue.Add("RTC");
                    ParametersListValue.Add("RTC Value");
                    ParametersListValue.Add("RTC Battery Voltage");
                    //ParametersListValue.Add("Main Supply Voltage");
                    ParametersListValue.Add("Main Battery Voltage");
                    ParametersListValue.Add("Magnetic Sensor - Right");
                    ParametersListValue.Add("Magnetic Sensor - Left");
                    ParametersListValue.Add("Cover open Tamper Status");
                    ParametersListValue.Add("RTC Battery Removal Flag");//---For Sapphire
                }
                else
                {
                    ParametersListValue.Add("FLASH 1");
                    ParametersListValue.Add("FLASH 2");
                    ParametersListValue.Add("FRAM");
                    ParametersListValue.Add("UP Key Status");
                    ParametersListValue.Add("Down Key Status");
                    ParametersListValue.Add("MD Key Status");
                    ParametersListValue.Add("FCO Button Pin Status");
                    ParametersListValue.Add("Comms Card Removal Button ");
                    ParametersListValue.Add("R Phase Relay Malfunction Circuit");
                    ParametersListValue.Add("Y Phase Relay Malfunction Circuit");
                    ParametersListValue.Add("B Phase Relay Malfunction Circuit ");
                    ParametersListValue.Add("SMPS -- > Power Supply");
                    ParametersListValue.Add("RTC Battery Low");
                    ParametersListValue.Add("RTC Stop");
                    ParametersListValue.Add("RTC Bad");
                    ParametersListValue.Add("RTC Battery Voltage");
                    ParametersListValue.Add("DVcc voltage");
                    ParametersListValue.Add("Main Battery Voltage");
                    ParametersListValue.Add("Sensor 1");
                    ParametersListValue.Add("Sensor 2");
                    ParametersListValue.Add("FCO Logged Status");
                    ParametersListValue.Add("DIDO Flag Status");
                   
                }
            AddParametersToListView(ParametersListValue);
            //int paracnt = 0;

            //while (paracnt < lblParametersList.Length) { lblParametersList[paracnt].Text = ParametersListValue[paracnt]; lblstatusList[paracnt].Text = ""; paracnt++; }
        }

        private void AddParametersToListView(List<string> ParametersListValue)
        {
            try
            {
                listViewPcbaStatus.Items.Clear();
                foreach (var item in ParametersListValue)
                {
                    ListViewItem lvi = new ListViewItem(item);
                    lvi.SubItems.Add("");
                    listViewPcbaStatus.Items.Add(lvi);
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

                    ListViewItem lvi = listViewPcbaStatus.Items[indexCount++];
                    if (lvi.SubItems[0].Text =="") lvi.SubItems[1].Text = "";
                    else lvi.SubItems[1].Text = item;
                   
                }
            }
            catch (Exception)
            {
                return;
            }
        }
 
    }
}
