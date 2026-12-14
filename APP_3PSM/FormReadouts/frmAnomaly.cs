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
    public partial class frmAnomaly : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        Label[] lblParametersList;
        List<string> ParametersListValue;
        AppSettings objappSettings = new AppSettings();
        Label[] lblstatusList;
        public frmAnomaly()
        {
            InitializeComponent();
            ParametersListValue = new List<string>();
            lblParametersList = new Label[] { lblPara1, lblPara2, lblPara3, lblPara4, lblPara5, lblPara6, lblPara7, lblPara8, lblPara9};

            lblstatusList = new Label[] { lblsts1, lblsts2, lblsts3, lblsts4, lblsts5, lblsts6, lblsts7, lblsts8, lblsts9};
             
                ParametersListValue.Add("Magnitron Tamper Status ( E005)");
                ParametersListValue.Add("Flash ( Flash1 + Flash2)");
                ParametersListValue.Add("EEPROM");
                ParametersListValue.Add("SMPS");
                ParametersListValue.Add("RTC Bad + RTC Stop + RTC bat Remove");
                ParametersListValue.Add("RTC Bat Low");
                ParametersListValue.Add("Main Bat Low");
                ParametersListValue.Add("Main Battery Voltage");
                ParametersListValue.Add("RTC Battery Voltage");
                
            
            int paracnt = 0;

            while (paracnt < lblParametersList.Length) lblParametersList[paracnt].Text = ParametersListValue[paracnt++];
            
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
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.AnomalyDataStracture.AnomalyOBIS, texboxobject, "0", 1M, DLMSDataStracture.AnomalyDataStracture.AnomalyClassID, DLMSDataStracture.AnomalyDataStracture.AnomalyValueAttribute)) return;
                FillAnamolyStatus(GlobalObjects.objSerialComm.ReceiveBuffer);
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
        /// <summary>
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

             while (paracnt++ < lblParametersList.Length) statusValue.Add("NOT WORKING");
             

           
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


            paracnt = 0;
            while (paracnt < statusValue.Count)
            {
                if (statusValue[paracnt].IndexOf("NOT WORKING") >= 0) lblstatusList[paracnt].ForeColor = Color.Red;
                else if (statusValue[paracnt].IndexOf("NOT SUPPORTED") >= 0) lblstatusList[paracnt].ForeColor = Color.Black;
                else lblstatusList[paracnt].ForeColor = Color.Green;
                lblstatusList[paracnt].Text = statusValue[paracnt++];
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
 
    }
}
