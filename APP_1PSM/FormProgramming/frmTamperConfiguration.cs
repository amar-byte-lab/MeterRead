using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using Utilities;
using System.Threading;
using ApplicationInterface;
namespace App_1Phase
{
    public partial class frmTamperConfiguration : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        Label[] lstEventList;
        CheckBox[] lstEventLog;
        CheckBox[] lstAlarm;
        public enum TAMPERCONFIGBIT
        {
            Earth_Tamper_Eanble=0,
            Reverse_Tamper_Eanble=1,
            Magnet_Tamper_Eanble = 2,
            Single_wire_Tamper_Eanble = 3,
            Neutral_Disturb_Tamper_Eanble = 4,
            Over_Voltage_Eanble = 5,
            Low_Voltage_Eanble = 6,
            Over_Current_Eanble = 7,
            Power_fail_Log_Eanble = 8,
            Over_Load_Eanble = 9,
            Cover_Open_Log_Eanble = 10,
            Coms_Card_Removal = 11,
            Relay_Disconnect_log_Eanble = 12,
            Relay_Connect_log_Eanble = 13,
            Relay_Malfunction_Eanble = 14,
            Reserved_1 = 15,
            Reserved_2 = 16,
            Reserved_3 = 17,
            Reserved_4 = 18,
            Reserved_5 = 19,
            Reserved_6 = 20,
            Reserved_7 = 21,
            Reserved_8 = 22,
            Reserved_9 = 23,
            Reserved_10 = 24,
            Reserved_11 = 25,
            Reserved_12 = 26,
            Reserved_13 = 27,
            Reserved_14 = 28,
            Reserved_15 = 29,
            Reserved_16 = 30,
            Reserved_17 = 31,
            
            
 
        }

        private string[] strtamperdetails = new string[]{
                                                           "Earth Tamper",
                                                            "Reverse Tamper",
                                                            "Magnet Tamper",
                                                            "Single wire Tamper",
                                                            "Neutral Disturb Tamper",
                                                            "Over Voltage",
                                                            "Low Voltage",
                                                            "Over Current",
                                                            "Power fail Log",
                                                            "Over Load",
                                                            "Cover Open Log",
                                                            "Coms Card Removal",
                                                            "Relay Disconnect log",
                                                            "Relay Connect log",
                                                            "Relay Malfunction",
                                                            
                                            };


       
        public frmTamperConfiguration()
        {
            InitializeComponent();

             
            lstEventList = new Label[] { lblEventList1, lblEventList2, lblEventList3, lblEventList4, lblEventList5, lblEventList6, lblEventList7, lblEventList8, lblEventList9, lblEventList10, lblEventList11, lblEventList12, lblEventList13, lblEventList14, lblEventList15};
            lstEventLog = new CheckBox[] { chkEventLog1, chkEventLog2, chkEventLog3, chkEventLog4, chkEventLog5, chkEventLog6, chkEventLog7, chkEventLog8, chkEventLog9, chkEventLog10, chkEventLog11, chkEventLog12, chkEventLog13, chkEventLog14, chkEventLog15};
            lstAlarm =  new CheckBox[] { chkAlarm1, chkAlarm2, chkAlarm3, chkAlarm4, chkAlarm5, chkAlarm6, chkAlarm7, chkAlarm8, chkAlarm9, chkAlarm10, chkAlarm11, chkAlarm12, chkAlarm13, chkAlarm14, chkAlarm15};
            int paraCnt = 0;
            while (paraCnt < strtamperdetails.Length)
            {
                lstEventList[paraCnt].Text = strtamperdetails[paraCnt++];
                
            }
        
        }

        private void lblRead_Click(object sender, EventArgs e)
        {
            try
            {
                gptamperconfig.Enabled = false;
                TextBox[] texboxobject = new TextBox[] { };
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationOBIS_Alarm, texboxobject, "0", 1M, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationClassID, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationValueAttribute)) { return; }
                DisplayTamperCinfig(GlobalObjects.objSerialComm.ReceiveBuffer);
                objLI.DisplayStatusMsg("Reading Successfull!", false);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                gptamperconfig.Enabled = true;
            }

        }

        private void lblWrite_Click(object sender, EventArgs e)
        {
            try
            {
                gptamperconfig.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                List<byte> tampConfigByte = GetTamperConfigByte();
                if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationValueAttribute, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationOBIS_Alarm, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationClassID, DLMSDataStracture.OctetString_Type, (byte)tampConfigByte.Count, tampConfigByte, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                objLI.DisplayStatusMsg("Writting Successfull!", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                gptamperconfig.Enabled = true;
            }
        }

        private void lblReset_Click(object sender, EventArgs e)
        {
            
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            chkAllEventLog.Checked = false;
            chkAllAlarm.Checked = false;
            chkAllEventLog_CheckedChanged(this, e);
            chkAllAlarm_CheckedChanged(this, e);
            objLI.DisplayStatusMsg("Screen Reset Successfull!", false);
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }   
        private void frmTamperConfiguration_Load(object sender, EventArgs e)
        {
             
        }
         
       
        private List<byte> GetTamperConfigByte()
        {
            UInt16 uintret = 0x00;
            BitArray myarra = new BitArray(64);
           
            myarra[(int)TAMPERCONFIGBIT.Earth_Tamper_Eanble] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Reverse_Tamper_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Magnet_Tamper_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Single_wire_Tamper_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Neutral_Disturb_Tamper_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Over_Voltage_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Low_Voltage_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Over_Current_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Power_fail_Log_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Over_Load_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Cover_Open_Log_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Coms_Card_Removal] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Relay_Disconnect_log_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Relay_Connect_log_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Relay_Malfunction_Eanble] = (bool)(bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.Reserved_1] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_2] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_3] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_4] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_5] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_6] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_7] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_8] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_9] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_10] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_11] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_12] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_13] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_14] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_15] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_16] = (bool)false;
            myarra[(int)TAMPERCONFIGBIT.Reserved_17] = (bool)false;
            
            
            uintret = 0;
            int priority = 32;
            myarra[priority + (int)TAMPERCONFIGBIT.Earth_Tamper_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Reverse_Tamper_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Magnet_Tamper_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Single_wire_Tamper_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Neutral_Disturb_Tamper_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Over_Voltage_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Low_Voltage_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Over_Current_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Power_fail_Log_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Over_Load_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Cover_Open_Log_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Coms_Card_Removal] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Relay_Disconnect_log_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Relay_Connect_log_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Relay_Malfunction_Eanble] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_1] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_2] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_3] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_4] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_5] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_6] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_7] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_8] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_9] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_10] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_11] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_12] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_13] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_14] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_15] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_16] = (bool)false;
            myarra[priority + (int)TAMPERCONFIGBIT.Reserved_17] = (bool)false;
          
            byte[] ret = new byte[myarra.Length / 8];
            myarra.CopyTo(ret, 0);
            return (ret.ToList());
        }

        private void DisplayTamperCinfig(byte[] ReceiveBuffer) 
        {
             
            int myindex = 0;
            byte tamperbyte1 = ReceiveBuffer[20];
            byte tamperbyte2 = ReceiveBuffer[21];
            byte tamperbyte3 = ReceiveBuffer[22];
            byte tamperbyte4 = ReceiveBuffer[23];
            byte tamperbyte5 = ReceiveBuffer[24];
            byte tamperbyte6 = ReceiveBuffer[25];
            byte tamperbyte7 = ReceiveBuffer[26];
            byte tamperbyte8 = ReceiveBuffer[27];
              
            BitArray myarra = new BitArray(BitConverter.GetBytes(tamperbyte1).ToArray());

            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Earth_Tamper_Eanble];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Reverse_Tamper_Eanble];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Magnet_Tamper_Eanble];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Single_wire_Tamper_Eanble];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Neutral_Disturb_Tamper_Eanble];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Over_Voltage_Eanble];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Low_Voltage_Eanble];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Over_Current_Eanble];

            myarra = new BitArray(BitConverter.GetBytes(tamperbyte2).ToArray());
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Power_fail_Log_Eanble - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Over_Load_Eanble - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Cover_Open_Log_Eanble - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Coms_Card_Removal - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Relay_Disconnect_log_Eanble - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Relay_Connect_log_Eanble - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Relay_Malfunction_Eanble - 8];

             //-------------------------Reserved----------------------------

            myarra = new BitArray(BitConverter.GetBytes(tamperbyte3).ToArray());
            myindex = 0;
            myarra = new BitArray(BitConverter.GetBytes(tamperbyte4).ToArray());
            myindex = 0;

            //-------------------------Prority------------------------------
            myarra = new BitArray(BitConverter.GetBytes(tamperbyte5).ToArray());
            myindex = 0;

            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Earth_Tamper_Eanble];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Reverse_Tamper_Eanble];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Magnet_Tamper_Eanble];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Single_wire_Tamper_Eanble];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Neutral_Disturb_Tamper_Eanble];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Over_Voltage_Eanble];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Low_Voltage_Eanble];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Over_Current_Eanble];

            myarra = new BitArray(BitConverter.GetBytes(tamperbyte6).ToArray());
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Power_fail_Log_Eanble - 8];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Over_Load_Eanble - 8];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Cover_Open_Log_Eanble - 8];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Coms_Card_Removal - 8];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Relay_Disconnect_log_Eanble - 8];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Relay_Connect_log_Eanble - 8];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.Relay_Malfunction_Eanble - 8];
           
        }

        private void chkAlarm1_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm1);
        }
        private void SetCheckStatus(CheckBox chkSelectedBox)
        {
            int getitemIDX=0;
            while (getitemIDX < lstAlarm.Length)
            {
                if (chkSelectedBox == lstAlarm[getitemIDX])
                {
                    if (chkSelectedBox.Checked) lstEventLog[getitemIDX].Checked = true;
                    break;
                }
                getitemIDX++;
            }
        }
        private void SetCheckStatusEnabled(CheckBox chkSelectedBox)
        {
            int getitemIDX = 0;
            while (getitemIDX < lstAlarm.Length)
            {
                if (chkSelectedBox == lstEventLog[getitemIDX])
                {
                    if (chkSelectedBox.Checked) { lstAlarm[getitemIDX].Enabled = true; }
                    else { lstAlarm[getitemIDX].Enabled = false; lstAlarm[getitemIDX].Checked = false; }
                    break;
                }
                getitemIDX++;
            }
        }

        private void chkAlarm2_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm2);
        }

        private void chkAlarm3_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm3);
        }

        private void chkAlarm4_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm4);
        }

        private void chkAlarm5_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm5);
        }

        private void chkAlarm6_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm6);
        }

        private void chkAlarm7_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm7);
        }

        private void chkAlarm8_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm8);
        }

        private void chkAlarm9_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm9);
        }

        private void chkAlarm10_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm10);
        }

        private void chkAlarm11_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm11);
        }

        private void chkAlarm12_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm12);
        }

        private void chkAlarm13_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm13);
        }

        private void chkAlarm14_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm14);
        }

        private void chkAlarm15_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm15);
        }

        private void chkEventLog1_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog1);
        }

        private void chkEventLog2_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog2);
        }

        private void chkEventLog3_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog3);
        }

        private void chkEventLog4_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog4);
        }

        private void chkEventLog5_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog5);
        }

        private void chkEventLog6_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog6);
        }

        private void chkEventLog7_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog7);
        }

        private void chkEventLog8_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog8);
        }

        private void chkEventLog9_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog9);
        }

        private void chkEventLog10_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog10);
        }

        private void chkEventLog11_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog11);
        }

        private void chkEventLog12_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog12);
        }

        private void chkEventLog13_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog13);
        }

        private void chkEventLog14_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog14);
        }

        private void chkEventLog15_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog15);
        }

        private void chkAllAlarm_CheckedChanged(object sender, EventArgs e)
        {
            int getitemIDX = 0;            
            while (getitemIDX < lstAlarm.Length)
            {
                lstAlarm[getitemIDX].Enabled = chkAllAlarm.Checked;
                lstAlarm[getitemIDX++].Checked = chkAllAlarm.Checked;                    
            }               
             
        }

        private void chkAllEventLog_CheckedChanged(object sender, EventArgs e)
        {
            int getitemIDX = 0;         
            while (getitemIDX < lstEventLog.Length)
            {                 
                lstEventLog[getitemIDX++].Checked = chkAllEventLog.Checked;
            }
        }
       
    }
}
