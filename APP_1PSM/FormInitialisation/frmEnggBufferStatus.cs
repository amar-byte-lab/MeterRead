using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Text.RegularExpressions;
using Utilities;
using System.Threading;
using ApplicationInterface;
namespace App_1Phase
{
    public partial class frmEnggBufferStatus : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;

        public frmEnggBufferStatus()
        {
            InitializeComponent();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                int nRowIndex = 0;
                while (nRowIndex < dgvengbufferstatus.RowCount) dgvengbufferstatus.Rows[nRowIndex++].Cells[2].Value = "";
                
            TextBox[] texboxobject = new TextBox[] {  };
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();
            if (!objLI.ConnectToMeter()) return;
            this.Cursor = Cursors.WaitCursor;
            if (!objLI.ReadByteFromMeter(DLMSDataStracture.ReadEnggBufferDataStracture.ReadEnggBufferOBIS, texboxobject, "0", 100M, DLMSDataStracture.ReadEnggBufferDataStracture.ReadEnggBufferClassID, DLMSDataStracture.ReadEnggBufferDataStracture.ReadEnggBufferValueAttribute)) return;
            List<string> datavalueList = FillDataInGrid(GlobalObjects.objSerialComm.ReceiveBuffer);
             }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                 
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private List<string> FillDataInGrid(byte[] Blockdata)
        {
            try
            {
                string data = string.Empty;
                int capture_object_definition;
                string[] datavalue = new string[2];
                List<string> datavalueList = new List<string>();               
                int nRowIndex = 0;
                //int nClassID = 0;
                int nByteIndex = 18;
                nByteIndex++;
                capture_object_definition = Blockdata[nByteIndex++];
                nByteIndex++;       // Structure 02
               
                //---------------------------1st Byte------------------------------------------
                datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, false);
                nByteIndex = Convert.ToInt32(datavalue[1]);
                string bitsting = Convert.ToString(Convert.ToInt16(datavalue[0]), 2).PadLeft(8, '0');
                string FailMsg = "";
                int gridrowCnt = 0;
                string EEPROMTEST = bitsting.Substring(6, 2);
                if (EEPROMTEST == "00") FailMsg = "Not Tested";
                else if (EEPROMTEST == "01") FailMsg = "Erase Failed";
                else if (EEPROMTEST == "10") FailMsg = "Verification Failed";
                else FailMsg = "EEPROM Test Pass";
                dgvengbufferstatus.Rows[gridrowCnt++].Cells[2].Value = FailMsg;

                if (bitsting.Substring(5, 1) == "0") dgvengbufferstatus.Rows[gridrowCnt++].Cells[2].Value = "Failed";
                else dgvengbufferstatus.Rows[gridrowCnt++].Cells[2].Value = "Pass";

                //if (bitsting.Substring(4, 1) == "0") dgvengbufferstatus.Rows[gridrowCnt++].Cells[2].Value = "Failed";
                //else dgvengbufferstatus.Rows[gridrowCnt++].Cells[2].Value = "Pass";
                //------------------------------2nd Byte-----------------------------------
                
                datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, false);
                dgvengbufferstatus.Rows[gridrowCnt++].Cells[2].Value = datavalue[0].ToString();
                nByteIndex = Convert.ToInt32(datavalue[1]);

                //------------------------------3rd Byte-----------------------------------
                
                datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, false);
                dgvengbufferstatus.Rows[gridrowCnt++].Cells[2].Value = datavalue[0].ToString();
                nByteIndex = Convert.ToInt32(datavalue[1]);

                //------------------------------4th Byte-----------------------------------
                datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex++, false);
                dgvengbufferstatus.Rows[gridrowCnt++].Cells[2].Value = datavalue[0].ToString();
                nByteIndex = Convert.ToInt32(datavalue[1]);
               //------------------------------5th Byte-----------------------------------
                
                datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex++, false);
                dgvengbufferstatus.Rows[gridrowCnt++].Cells[2].Value = datavalue[0].ToString();
                nByteIndex = Convert.ToInt32(datavalue[1]);

               //---------------------------6th Byte------------------------------------------
                nByteIndex++;  //oct String 09
                byte lenofString = Blockdata[nByteIndex++];  //len of string
               nRowIndex = 0;
               while (nRowIndex < lenofString)
               {
                   if (nRowIndex == 5) break;
                   bitsting = Convert.ToString(Convert.ToInt16(Blockdata[nByteIndex++]), 2).PadLeft(8, '0');
                   char[] bitList = bitsting.ToCharArray();
                   int bitcnt = 7;
                   while (bitcnt >= 0)
                   {
                       if (bitList[bitcnt] == '0') dgvengbufferstatus.Rows[gridrowCnt++].Cells[2].Value = "Absent";
                       else dgvengbufferstatus.Rows[gridrowCnt++].Cells[2].Value = "Present";
                       bitcnt--;
                   }
                   nRowIndex++;
               }
               
               while (nRowIndex < lenofString)
               {                  
                   int statusValue = (Blockdata[nByteIndex++] * 16 ) + Blockdata[nByteIndex++];
                   dgvengbufferstatus.Rows[gridrowCnt++].Cells[2].Value = statusValue.ToString();
                   nRowIndex +=2;
               }


                return datavalueList;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private void frmEnggBufferStatus_Load(object sender, EventArgs e)
        {
            List<string> ParaList = new List<string>();
            ParaList.Add("EEPROM Read Write Status");
            ParaList.Add("Flash Read Write Status");
           // ParaList.Add("Relay Malfunction Status");

            ParaList.Add("Main Battery voltage");

            ParaList.Add("RTC Battery voltage");

            ParaList.Add("Push Button Press counter");

            ParaList.Add("AC magnet Field count");

            //-------------------------39 Bytes ------------------------

            ParaList.Add("Magnetic");
            ParaList.Add("New Magnetic");
            ParaList.Add("Restore Magnetic");
            ParaList.Add("Earth");
            ParaList.Add("NewEarth   ");
            ParaList.Add("RestoreEarth   ");
            ParaList.Add("Reverse       "); 
            ParaList.Add("New Reverse ");
            ParaList.Add("Restore Reverse ");
            ParaList.Add("Over Current     ");   
            ParaList.Add("New Over Current ");
            ParaList.Add("Restore Over Current ");
            ParaList.Add("Single Wire  ");
            ParaList.Add("New Single Wire ");
            ParaList.Add("Restore Single Wire");
            ParaList.Add("Over Voltage       ");
            ParaList.Add("New Over Voltage ");
            ParaList.Add("Restore Over Voltage ");
            ParaList.Add("Low Voltage       ");
            ParaList.Add("New Low Voltage ");
            ParaList.Add("Restore Low Voltage  ");
            ParaList.Add("Neutral Disturb    ");   
            ParaList.Add("New Neutral Disturb ");
            ParaList.Add("Restore Neutral Disturb  ");
            ParaList.Add("Case Tamper ");
            ParaList.Add("New Case Tamper ");
            ParaList.Add("Comms Remove Tamper ");
            ParaList.Add("New Comms Remove Tamper ");
            ParaList.Add("ACPI Tamper");
            ParaList.Add("DCPI Tamper");
            ParaList.Add("Timer Switch Tamper");
            ParaList.Add("V_Resistance Tamper");
            ParaList.Add("Neutral Disturb Set");
            ParaList.Add("Overload");
            ParaList.Add("New Overload");
            ParaList.Add("Restore Overload");
            ParaList.Add("Relay Disconnect");
            ParaList.Add("Relay Malfunction");
            ParaList.Add("New Relay Malfunction");
            ParaList.Add("Restore Relay Malfunction");


            //------------------------Bytes 6 to 39 Counter----------------------

            ParaList.Add("Magnetic Count");           
            ParaList.Add("Earth Count");
            ParaList.Add("ReverseCount");
            ParaList.Add("OverCurrent Count");
            ParaList.Add("Single Wire Count");
            ParaList.Add("Over Voltage Count");
            ParaList.Add("Low Voltage Count");
            ParaList.Add("NeutralDisturb Count");
            ParaList.Add("Case Tamper Count");
            ParaList.Add("ESD Event Count");
            ParaList.Add("Reset Count");
            ParaList.Add("Txn. Event Count");
            ParaList.Add("Connect-Disconnect Count");
            ParaList.Add("Power Down Count");
            ParaList.Add("Comms Remove Tamper Count");
            ParaList.Add("Overload Count");
            ParaList.Add("Relay Malfunction Count");
             int nRowIndex = 0;
             while (nRowIndex < ParaList.Count)
            {

                dgvengbufferstatus.Rows.Add();
                dgvengbufferstatus.Rows[nRowIndex].Cells[0].Value = (nRowIndex + 1).ToString();
                dgvengbufferstatus.Rows[nRowIndex].Cells[1].Value = ParaList[nRowIndex];                         
                nRowIndex++;
            }


        }
    }
}
