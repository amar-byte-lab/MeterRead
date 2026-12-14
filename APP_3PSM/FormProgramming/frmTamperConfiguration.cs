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
namespace APP_3Phase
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
            PHASE_MISSING = 0,
            OVER_VOLTAGE = 1,
            LOW_VOLTAGE = 2,
            VOLTAGE_UNBALANCE = 3,
            CT_REVERSE = 4,
            CT_OPEN = 5,
            CURRENT_UNBALANCE = 6,
            CT_BYPASS = 7,
            OVER_CURRENT = 8,
            MAGNET = 9,
            ND = 10,
            LOW_PF = 11,
            COVER_OPEN = 12,
            RELAY_MALFUNCTION = 13,
            COMMS_REMOVAL = 14,
            CONNECT_DISCONNECT = 15,
            OVERLOAD = 16,
            
            
 
        }

        private string[] strtamperdetails = new string[]{
                                                "Phase Missing",
                                                "Over Voltage",
                                                "Low Voltage",
                                                "Voltage Unbalance",
                                                "CT Reverse",
                                                "CT Open",
                                                "Current Unbalance",
                                                "CT ByPass",
                                                "Over Current",
                                                "Magnet",
                                                "ND",
                                                "Low PF",
                                                "Cover Open",
                                                "Relay Malfunction",
                                                "Comms Removal",
                                                "Connect Disconnect",
                                                 "Overload",
                                                            
                                            };



        public frmTamperConfiguration()
        {
            InitializeComponent();
            lstEventList = new Label[] { lblEventList1, lblEventList2, lblEventList3, lblEventList4, lblEventList5, lblEventList6, lblEventList7, lblEventList8, lblEventList9, lblEventList10, lblEventList11, lblEventList12, lblEventList13, lblEventList14, lblEventList15, lblEventList16, lblEventList17};
            lstEventLog = new CheckBox[] { chkEventLog1, chkEventLog2, chkEventLog3, chkEventLog4, chkEventLog5, chkEventLog6, chkEventLog7, chkEventLog8, chkEventLog9, chkEventLog10, chkEventLog11, chkEventLog12, chkEventLog13, chkEventLog14, chkEventLog15, chkEventLog16, chkEventLog17};
            lstAlarm = new CheckBox[] { chkAlarm1, chkAlarm2, chkAlarm3, chkAlarm4, chkAlarm5, chkAlarm6, chkAlarm7, chkAlarm8, chkAlarm9, chkAlarm10, chkAlarm11, chkAlarm12, chkAlarm13, chkAlarm14, chkAlarm15, chkAlarm16, chkAlarm17};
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
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationOBIS_Event, texboxobject, "0", 1M, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationClassID, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationValueAttribute)) { return; }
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
                if (!objLI.WriteDataToMeter(DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationValueAttribute, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationOBIS_Event, DLMSDataStracture.TamperConfigurationDataStracture.TamperConfigurationClassID, DLMSDataStracture.OctetString_Type, (byte)tampConfigByte.Count, tampConfigByte, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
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
            BitArray myarra = new BitArray(48);
            

            myarra[(int)TAMPERCONFIGBIT.PHASE_MISSING] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.OVER_VOLTAGE] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.LOW_VOLTAGE] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.VOLTAGE_UNBALANCE] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.CT_REVERSE] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.CT_OPEN] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.CURRENT_UNBALANCE] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.CT_BYPASS] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.OVER_CURRENT] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.MAGNET] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.ND] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.LOW_PF] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.COVER_OPEN] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.RELAY_MALFUNCTION] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.COMMS_REMOVAL] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.CONNECT_DISCONNECT] = (bool)lstEventLog[uintret++].Checked;
            myarra[(int)TAMPERCONFIGBIT.OVERLOAD] = (bool)lstEventLog[uintret++].Checked;
           
            
            uintret = 0;
            int priority = 24;

            myarra[priority + (int)TAMPERCONFIGBIT.PHASE_MISSING] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.OVER_VOLTAGE] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.LOW_VOLTAGE] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.VOLTAGE_UNBALANCE] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.CT_REVERSE] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.CT_OPEN] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.CURRENT_UNBALANCE] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.CT_BYPASS] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.OVER_CURRENT] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.MAGNET] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.ND] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.LOW_PF] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.COVER_OPEN] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.RELAY_MALFUNCTION] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.COMMS_REMOVAL] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.CONNECT_DISCONNECT] = (bool)lstAlarm[uintret++].Checked;
            myarra[priority + (int)TAMPERCONFIGBIT.OVERLOAD] = (bool)lstAlarm[uintret++].Checked;
                    
          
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
          
            BitArray myarra = new BitArray(BitConverter.GetBytes(tamperbyte1).ToArray());
 

            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.PHASE_MISSING];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.OVER_VOLTAGE];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.LOW_VOLTAGE];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.VOLTAGE_UNBALANCE];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.CT_REVERSE];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.CT_OPEN];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.CURRENT_UNBALANCE];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.CT_BYPASS];

            myarra = new BitArray(BitConverter.GetBytes(tamperbyte2).ToArray());
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.OVER_CURRENT - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.MAGNET - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.ND - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.LOW_PF - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.COVER_OPEN - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.RELAY_MALFUNCTION - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.COMMS_REMOVAL - 8];
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.CONNECT_DISCONNECT - 8];

            myarra = new BitArray(BitConverter.GetBytes(tamperbyte3).ToArray());
            lstEventLog[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.OVERLOAD - 16];

            
            //-------------------------Prority------------------------------
            myarra = new BitArray(BitConverter.GetBytes(tamperbyte4).ToArray());
            myindex = 0;            
            
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.PHASE_MISSING];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.OVER_VOLTAGE];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.LOW_VOLTAGE];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.VOLTAGE_UNBALANCE];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.CT_REVERSE];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.CT_OPEN];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.CURRENT_UNBALANCE];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.CT_BYPASS];

            myarra = new BitArray(BitConverter.GetBytes(tamperbyte5).ToArray());
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.OVER_CURRENT - 8];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.MAGNET - 8];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.ND - 8];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.LOW_PF - 8];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.COVER_OPEN - 8];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.RELAY_MALFUNCTION - 8];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.COMMS_REMOVAL - 8];
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.CONNECT_DISCONNECT - 8];

            myarra = new BitArray(BitConverter.GetBytes(tamperbyte6).ToArray());
            lstAlarm[myindex++].Checked = myarra[(int)TAMPERCONFIGBIT.OVERLOAD - 16];
           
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
        private void chkAlarm16_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm16);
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
        private void chkEventLog16_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog16);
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

        private void chkEventLog17_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatusEnabled(chkEventLog17);
        }

        private void chkAlarm17_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckStatus(chkAlarm17);
        }

      

      
       
    }
}
