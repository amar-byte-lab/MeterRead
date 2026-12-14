using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Utilities;
using SerialCommunication;
using System.Threading;

namespace APP_3Phase
{
    public partial class HostControllerReset : Form
    {
        byte[] HOSTCommand = new byte[200];
        byte HOSTIndex = 0;

        string[] EventsID = new string[310];
        bool IsTamperPresent = false;

        public HostControllerReset()
        {
            InitializeComponent();

            EventsID[1] = "R-Phase – PT link Missing (Missing Potential) – Occurrence";
            EventsID[2] = "R-Phase – PT link Missing (Missing Potential) – Restoration";
            EventsID[3] = "Y-Phase – PT link Missing (Missing Potential) – Occurrence";
            EventsID[4] = "Y-Phase – PT link Missing (Missing Potential) – Restoration";
            EventsID[5] = "B-Phase – PT link Missing (Missing Potential) – Occurrence";
            EventsID[6] = "B-Phase – PT link Missing (Missing Potential) – Restoration";
            EventsID[7] = "Over Voltage in any Phase  - Occurrence";
            EventsID[8] = "Over Voltage in any Phase  - Restoration";
            EventsID[9] = "Low Voltage in any Phase  - Occurrence";
            EventsID[10] = "Low Voltage in any Phase  - Restoration";
            EventsID[11] = "Voltage Unbalance   - Occurrence";
            EventsID[12] = "Voltage Unbalance   - Restoration";
            EventsID[51] = "Phase – R CT reverse – Occurrence";
            EventsID[52] = "Phase – R CT reverse – Restoration";
            EventsID[53] = "Phase – Y CT reverse – Occurrence";
            EventsID[54] = "Phase – Y CT reverse – Restoration";
            EventsID[55] = "Phase – B CT reverse – Occurrence";
            EventsID[56] = "Phase – B CT reverse – Restoration";
            EventsID[57] = "Phase – R CT Open  - Occurrence";
            EventsID[58] = "Phase – R CT Open  - Restoration";
            EventsID[59] = "Phase – Y CT Open  - Occurrence";
            EventsID[60] = "Phase – Y CT Open  - Restoration";
            EventsID[61] = "Phase – B CT Open  - Occurrence";
            EventsID[62] = "Phase – B CT Open  - Restoration";
            EventsID[63] = "Current Unbalance   - Occurrence";
            EventsID[64] = "Current Unbalance   - Restoration";
            EventsID[65] = "CT Bypass – Occurrence";
            EventsID[66] = "CT Bypass – Restoration";
            EventsID[67] = "Over Current in any Phase – Occurrence";
            EventsID[68] = "Over Current in any Phase – Restoration";
            EventsID[101] = "Power failure (3 phase) – Occurrence";
            EventsID[102] = "Power failure (3 phase) – Restoration";
            EventsID[151] = "Real Time Clock – Date and Time";
            EventsID[152] = "Demand Integration Period";
            EventsID[153] = "Profile Capture Period";
            EventsID[154] = "Single-action Schedule for Billing Dates";
            EventsID[155] = "Activity Calendar for Time Zones etc.";
            EventsID[201] = "Influence of Permanent Magnet or AC/ DC Electromagnet - Occurrence";
            EventsID[202] = "Influence of Permanent Magnet or AC/ DC Electromagnet  - Restoration";
            EventsID[203] = "Neutral Disturbance  - HF & DC  - Occurrence";
            EventsID[204] = "Neutral Disturbance  - HF & DC  - Restoration";
            EventsID[205] = "Very Low PF  - Occurrence";
            EventsID[206] = "Very Low PF  - Restoration";
            EventsID[251] = "Meter Cover Opening – Occurrence";
            EventsID[301] = "Meter disconnected";
            EventsID[302] = "Meter connected";
        }

        #region Enums

        private enum HostCode
        {
            Fail,
            Success,            
        }

        #endregion

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public string DecimalToBase(int iDec, int numbase)
        {
            const int base10 = 10;
            char[] cHexa = new char[] { 'A', 'B', 'C', 'D', 'E', 'F' };
            int[] iHexaNumeric = new int[] { 10, 11, 12, 13, 14, 15 };
            int[] iHexaIndices = new int[] { 0, 1, 2, 3, 4, 5 };
             

            string strBin = "";
            int[] result = new int[32];
            int MaxBit = 32;
            for (; iDec > 0; iDec /= numbase)
            {
                int rem = iDec % numbase;
                result[--MaxBit] = rem;
            }
            for (int i = 0; i < result.Length; i++)
                if ((int)result.GetValue(i) >= base10)
                    strBin += cHexa[(int)result.GetValue(i) % base10];
                else
                    strBin += result.GetValue(i);
            strBin = strBin.TrimStart(new char[] { '0' });

            if (strBin == "")
            {
                return "00";
            }
            else if (strBin.Length == 1)
            {
                return "0" + strBin;
            }
            else
            {
                return strBin;
            }
        }

        public uint BaseToDecimal(string sBase, uint numbase)
        {
            const uint base10 = 10;
            char[] cHexa = new char[] { 'A', 'B', 'C', 'D', 'E', 'F' };
            uint[] iHexaNumeric = new uint[] { 10, 11, 12, 13, 14, 15 };
            uint[] iHexaIndices = new uint[] { 0, 1, 2, 3, 4, 5 };
            const uint asciiDiff = 48;

            uint dec = 0;
            uint b;
            uint iProduct = 1;
            string sHexa = "";
            if (numbase > base10)
                for (uint i = 0; i < cHexa.Length; i++)
                    sHexa += cHexa.GetValue(i).ToString();
            for (int i = sBase.Length - 1; i >= 0; i--, iProduct *= numbase)
            {
                string sValue = sBase[i].ToString();
                if (sValue.IndexOfAny(cHexa) >= 0)
                    b = iHexaNumeric[sHexa.IndexOf(sBase[i])];
                else
                    b = (uint)sBase[i] - asciiDiff;
                dec += (b * iProduct);
            }
            return dec;
        }

        public void ReadEnergy(string strCommandName)
        {
            int iIndex;
            int iCountForUnit;
            int returnCode = 0;

            GlobalObjects.objSerialComm.CommandTimeout = SerialPortSettings.Default.CommandTimeOut;
            returnCode = Host_ReadEnergy();

            if (returnCode == (int)HostCode.Success)
            {
                //KWh
                iIndex = 2;
                iCountForUnit = 3;
                richTextBoxStatus.Text = "\n----------------Energy----------------\n";
                richTextBoxStatus.Text +=  "-------------------------------------------\n";

                richTextBoxStatus.Text += "  " + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += "." + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += " ";
                for (int i = 0; i < iCountForUnit; i++)
                {
                    richTextBoxStatus.Text += Convert.ToChar(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++]).ToString();
                }
                richTextBoxStatus.Text += "\n";

                //KVAh
                iIndex = 12;
                iCountForUnit = 4;
                richTextBoxStatus.Text += "  " + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += "." + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += " ";
                for (int i = 0; i < iCountForUnit; i++)
                {
                    richTextBoxStatus.Text += Convert.ToChar(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++]).ToString();
                }
                richTextBoxStatus.Text += "\n";

                //LagKVArh
                iIndex = 23;
                iCountForUnit = 8;
                richTextBoxStatus.Text += "  " + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += "." + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += " ";
                for (int i = 0; i < iCountForUnit; i++)
                {
                    richTextBoxStatus.Text += Convert.ToChar(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++]).ToString();
                }
                richTextBoxStatus.Text += "\n";

                //LeadKVArh
                iIndex = 38;
                iCountForUnit = 9;
                richTextBoxStatus.Text += "  " + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += "." + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += " ";
                for (int i = 0; i < iCountForUnit; i++)
                {
                    richTextBoxStatus.Text += Convert.ToChar(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++]).ToString();
                }
                richTextBoxStatus.Text += "\n";
                
                Application.DoEvents();
            }
            else //if (returnCode == (int)HostCode.Fail)
            {
                MessageBox.Show(strCommandName + " Fail.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        public void ResetEnergy(string strCommandName)
        {
            int iIndex;            
            int returnCode = 0;

            GlobalObjects.objSerialComm.CommandTimeout = SerialPortSettings.Default.CommandTimeOut;
            returnCode = Host_ResetEnergy();

            if (returnCode == (int)HostCode.Success)
            {
                //KWh
                iIndex = 0;                
                richTextBoxStatus.Text = "";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);

                richTextBoxStatus.Text += "\n";
                
                Application.DoEvents();
            }
            else //if (returnCode == (int)HostCode.Fail)
            {
                MessageBox.Show(strCommandName + " Fail.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        public void DummyData()
        {
            byte val = 0;
            int iIndex;            
            iIndex = 0;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++; val = 6;

            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++; val = 6;

            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++; val = 6;

            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++; val = 6;

            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;


            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++;
            GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] = val++; 
        }

        public void ReadDemand(string strCommandName)
        {
            int iIndex;
            int iCountForUnit;
            int returnCode = 0;

            GlobalObjects.objSerialComm.CommandTimeout = SerialPortSettings.Default.CommandTimeOut;
            returnCode = Host_ReadDemand();

            if (returnCode == (int)HostCode.Success)
            {
                //DummyData();

                //KW
                iIndex = 2;
                iCountForUnit = 8;
                richTextBoxStatus.Text = "\nMD1: \n\n";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += ".";
                for (int i = 0; i < iCountForUnit; i++)
                {
                    if (i == 3)// || i == 6)
                    {
                        richTextBoxStatus.Text += "  ";
                        iCountForUnit = 2;
                        for (int j = 11; j < iCountForUnit + 11; j++)  //Unit as KW
                        {
                            richTextBoxStatus.Text += Convert.ToChar(GlobalObjects.objSerialComm.ReceiveBuffer[j]).ToString();
                        }
                        richTextBoxStatus.Text += "\n\nMM HH DD MM YY\n ";
                        iCountForUnit = 8;
                    }
                    richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                    if (i >= 3)
                    {
                        richTextBoxStatus.Text += "  ";
                    }
                }
                richTextBoxStatus.Text += "\n";

                //KVA
                iIndex = 15;
                iCountForUnit = 8;
                richTextBoxStatus.Text += "\n\nMD2: \n\n";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += ".";
                for (int i = 0; i < iCountForUnit; i++)
                {
                    if (i == 3)// || i == 6)
                    {
                        richTextBoxStatus.Text += "  ";
                        iCountForUnit = 3;
                        for (int j = 24; j < iCountForUnit + 24; j++) //Unit as KVA
                        {
                            richTextBoxStatus.Text += Convert.ToChar(GlobalObjects.objSerialComm.ReceiveBuffer[j]).ToString();
                        }
                        richTextBoxStatus.Text += "\n\nMM HH DD MM YY\n ";
                        iCountForUnit = 8;
                    }
                    richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                    if (i >= 3)
                    {
                        richTextBoxStatus.Text += "  ";
                    }
                }
                richTextBoxStatus.Text += "\n";

                
                Application.DoEvents();
            }
            else //if (returnCode == (int)HostCode.Fail)
            {
                MessageBox.Show(strCommandName + " Fail.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        public void ResetDemand(string strCommandName)
        {
            int iIndex;
            int returnCode = 0;

            GlobalObjects.objSerialComm.CommandTimeout = SerialPortSettings.Default.CommandTimeOut;
            returnCode = Host_ResetDemand();

            if (returnCode == (int)HostCode.Success)
            {
                iIndex = 0;
                richTextBoxStatus.Text = "";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += "\n";                
                Application.DoEvents();
            }
            else 
            {
                MessageBox.Show(strCommandName + " Fail.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        public void ReadRisingDemand(string strCommandName)
        {

        }

        public void ResetLP(string strCommandName)
        {
            int iIndex;
            int returnCode = 0;

            GlobalObjects.objSerialComm.CommandTimeout = SerialPortSettings.Default.CommandTimeOut;
            returnCode = Host_ResetLP();

            if (returnCode == (int)HostCode.Success)
            {
                iIndex = 0;
                richTextBoxStatus.Text = "";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += "\n";
                Application.DoEvents();
            }
            else
            {
                MessageBox.Show(strCommandName + " Fail.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        public void ReadLPBW(string strCommandName, decimal uiEnterLPAddressInDecimal)
        {
            int iIndex;            
            int returnCode = 0;
            string strSplitByte;

            GlobalObjects.objSerialComm.CommandTimeout = SerialPortSettings.Default.CommandTimeOut;
            returnCode = Host_ReadLPBW(uiEnterLPAddressInDecimal);

            if (returnCode == -1)
            {
                return;
            }

            if (returnCode == (int)HostCode.Success)
            {
                //DummyData();

                //Time stamp
                iIndex = 2;
                richTextBoxStatus.Text = "\t\tTime Stamp";
                richTextBoxStatus.Text += "\n---------------------------------------------------------------------------------------"; 
                richTextBoxStatus.Text += "\nDD MM YY HH MM\n ";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + "  " + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + "  " + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + "  " + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + "  " + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);

                //Current
                richTextBoxStatus.Text += "\n\n\t\tCurrent";
                richTextBoxStatus.Text += "\n---------------------------------------------------------------------------------------"; 
                richTextBoxStatus.Text += "\n              R                            Y                            B              \n";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                strSplitByte = DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += strSplitByte.Substring(0, 1) + "." + strSplitByte.Substring(1, 1);
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);

                richTextBoxStatus.Text += "            "; // "\n----Y----\n";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                strSplitByte = DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += strSplitByte.Substring(0, 1) + "." + strSplitByte.Substring(1, 1);
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);

                richTextBoxStatus.Text += "            "; // "\n----B----\n";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                strSplitByte = DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += strSplitByte.Substring(0, 1) + "." + strSplitByte.Substring(1, 1);
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);

                //Voltage                
                richTextBoxStatus.Text += "\n\n\t\tVoltage";
                richTextBoxStatus.Text += "\n---------------------------------------------------------------------------------------";
                richTextBoxStatus.Text += "\n              R                            Y                            B              \n";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);                
                richTextBoxStatus.Text += ".";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);

                richTextBoxStatus.Text += "            "; // "\n----Y----\n";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);                
                richTextBoxStatus.Text += ".";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);

                richTextBoxStatus.Text += "            "; // "\n----B----\n";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += ".";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);

                //Block Energy                
                richTextBoxStatus.Text += "\n\n\t\tBlock Energy";
                richTextBoxStatus.Text += "\n---------------------------------------------------------------------------------------";
                richTextBoxStatus.Text += "\nActive    : ";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += ".";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);

                richTextBoxStatus.Text += "\n\nLag        : ";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += ".";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);

                richTextBoxStatus.Text += "\n\nLead      : ";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += ".";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);

                richTextBoxStatus.Text += "\n\nApperant: ";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += ".";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);

                
                Application.DoEvents();
            }
            else //if (returnCode == (int)HostCode.Fail)
            {
                MessageBox.Show(strCommandName + " Fail.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        public void ResetTamper(string strCommandName)
        {
            int iIndex;
            int returnCode = 0;

            GlobalObjects.objSerialComm.CommandTimeout = SerialPortSettings.Default.CommandTimeOut;
            returnCode = Host_ResetTamper();

            if (returnCode == (int)HostCode.Success)
            {
                iIndex = 0;
                richTextBoxStatus.Text = "";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += "\n";
                Application.DoEvents();
            }
            else
            {
                MessageBox.Show(strCommandName + " Fail.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        public void ResetBilling(string strCommandName)
        {
            int iIndex;
            int returnCode = 0;

            GlobalObjects.objSerialComm.CommandTimeout = SerialPortSettings.Default.CommandTimeOut;
            returnCode = Host_ResetBilling();

            if (returnCode == (int)HostCode.Success)
            {
                iIndex = 0;
                richTextBoxStatus.Text = "";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += "\n";
                Application.DoEvents();
            }
            else
            {
                MessageBox.Show(strCommandName + " Fail.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        public void DoGUIBilling(string strCommandName)
        {
            int iIndex;
            int returnCode = 0;

            GlobalObjects.objSerialComm.CommandTimeout = SerialPortSettings.Default.CommandTimeOut;
            returnCode = Host_DoGUIBilling();

            if (returnCode == (int)HostCode.Success)
            {
                iIndex = 0;
                richTextBoxStatus.Text = "";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += "\n";
                Application.DoEvents();
            }
            else
            {
                MessageBox.Show(strCommandName + " Fail.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        public void WriteMeterID(string strCommandName)
        {
            int iIndex;
            int returnCode = 0;

            GlobalObjects.objSerialComm.CommandTimeout = SerialPortSettings.Default.CommandTimeOut;
            returnCode = Host_WriteMeterID();

            if (returnCode == (int)HostCode.Success)
            {
                iIndex = 0;
                richTextBoxStatus.Text = "";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += "\n";
                Application.DoEvents();
            }
            else
            {
                MessageBox.Show(strCommandName + " Fail.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        public void ReadMeterID(string strCommandName)
        {
            int iIndex;
            int returnCode = 0;

            GlobalObjects.objSerialComm.CommandTimeout = SerialPortSettings.Default.CommandTimeOut;
            returnCode = Host_ReadMeterID();

            if (returnCode == (int)HostCode.Success)
            {                
                richTextBoxStatus.Text = "\nMeter ID: ";
                for (iIndex = 0; iIndex < 8; iIndex++)
                {
                    richTextBoxStatus.Text += Convert.ToChar(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex]);
                }
                richTextBoxStatus.Text += "\n";
                Application.DoEvents();
            }
            else
            {
                MessageBox.Show(strCommandName + " Fail.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        public void ReadRTCForceWriteCounter(string strCommandName)
        {
            int iIndex1;
            int returnCode = 0;
            string strReadRTCForceWriteCounter = "";
            int[] iVal = new int[6];


            GlobalObjects.objSerialComm.CommandTimeout = SerialPortSettings.Default.CommandTimeOut;
            returnCode = Host_ReadRTCForceWriteCounter();

            if (returnCode == (int)HostCode.Success)
            {
                           
                //Read RTC Force Write Counter                
                richTextBoxStatus.Text = "\n RTC Force Write Counter: ";                
                
                ////Temp
                //iIndex1 = 0;
                //iVal[iIndex1] = GlobalObjects.objSerialComm.ReceiveBuffer[iIndex1] = 0xFF; iIndex1++;
                //iVal[iIndex1] = GlobalObjects.objSerialComm.ReceiveBuffer[iIndex1] = 0xFF; iIndex1++;
                //iVal[iIndex1] = GlobalObjects.objSerialComm.ReceiveBuffer[iIndex1] = 0xFF; iIndex1++;
                //iVal[iIndex1] = GlobalObjects.objSerialComm.ReceiveBuffer[iIndex1] = 0xFF; iIndex1++;

                iIndex1 = 0;
                strReadRTCForceWriteCounter = DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex1++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex1++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex1++], 16) + DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex1++], 16);
                richTextBoxStatus.Text += BaseToDecimal(strReadRTCForceWriteCounter.Substring(0, 8), 16);
                
                richTextBoxStatus.Text += "\n";

                Application.DoEvents();
            }
            else //if (returnCode == (int)HostCode.Fail)
            {
                MessageBox.Show(strCommandName + " Fail.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        public string PaddingZeroAtLeftNDecimalPlace(string strTemp, int iStringLength, int iDecimalPoint)
        {
            string strLoc = strTemp;
            if (iStringLength <= iDecimalPoint)
            {
                iStringLength = iDecimalPoint+1;
            }
            for (int iIndex = strTemp.Length; iIndex < iStringLength; iIndex++)
            {
                strLoc = "0" + strLoc;
            }
            strTemp = strLoc;
            strLoc = strTemp.Substring(0, strTemp.Length - iDecimalPoint) + "." + strTemp.Substring(strTemp.Length - iDecimalPoint, iDecimalPoint);
            return strLoc;
        }

        public long DataConversion(int iBufferIndex, int iNumberOfByte) //XX1 XX2 XX3 XX4 XX5 XX6 => XX6 XX5 XX4 XX3 XX2 XX1 Hex => Decimal
        {
            int iIndex1 = 0;
            long[] lVal = new long[6];

            //GlobalObjects.objSerialComm.ReceiveBuffer[7] = 0x87; // 0x12;
            //GlobalObjects.objSerialComm.ReceiveBuffer[8] = 0xD6; // 0x34;
            //GlobalObjects.objSerialComm.ReceiveBuffer[9] = 0x12; // 0x56;
            //GlobalObjects.objSerialComm.ReceiveBuffer[10] = 0x0; // 0x78;
            //GlobalObjects.objSerialComm.ReceiveBuffer[11] = 0x0; //0x90;
            //GlobalObjects.objSerialComm.ReceiveBuffer[12] = 0x0; //0x98;

            if (iNumberOfByte == 6)
            {
                for (iIndex1 = 0; iIndex1 < 6; iIndex1++)
                {
                    lVal[iIndex1] = (long)GlobalObjects.objSerialComm.ReceiveBuffer[iBufferIndex++];
                }
                iIndex1 = 0;
                return (lVal[iIndex1++] << 8 * 0) + (lVal[iIndex1++] << 8 * 1) + (lVal[iIndex1++] << 8 * 2) + (lVal[iIndex1++] << 8 * 3) + (lVal[iIndex1++] << 8 * 4) + (lVal[iIndex1++] << 8 * 5);
            }
            else if (iNumberOfByte == 4)
            {
                for (iIndex1 = 0; iIndex1 < 4; iIndex1++)
                {
                    lVal[iIndex1] = (long)GlobalObjects.objSerialComm.ReceiveBuffer[iBufferIndex++];
                }
                iIndex1 = 0;
                return (lVal[iIndex1++] << 8 * 0) + (lVal[iIndex1++] << 8 * 1) + (lVal[iIndex1++] << 8 * 2) + (lVal[iIndex1++] << 8 * 3);
            }
            else
            {
                return 0;
            }
        }

        public string TimeStamp(int iIndexOfTimeStamp)
        {
            string strTimeStamp;
            strTimeStamp = "Time Stamp: ";
            //strTimeStamp += "\n-------------------------------";            
            for (int iCount = 0; iCount < 5; iCount++)
            {
                if (iCount != 0)
                {
                    strTimeStamp += "  ";
                }
                strTimeStamp += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndexOfTimeStamp++], 16);
            }
            return strTimeStamp + " (HH MM DD MM YY)";
        }

        public string TimeStamp_1(int iIndexOfTimeStamp)
        {
            string strTimeStamp;
            strTimeStamp = "Time Stamp: ";
            //strTimeStamp += "\n-------------------------------";            
            for (int iCount = 0; iCount < 5; iCount++)
            {
                if (iCount != 0)
                {
                    strTimeStamp += "  ";
                }
                strTimeStamp += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndexOfTimeStamp++], 16);
            }
            return strTimeStamp + " (DD MM YY HH MM)";
        }

        public string TimeStamp_2(int iIndexOfTimeStamp)
        {
            string strTimeStamp;
            strTimeStamp = "Time Stamp: ";
            //strTimeStamp += "\n-------------------------------";            
            for (int iCount = 0; iCount < 5; iCount++)
            {
                if (iCount != 0)
                {
                    strTimeStamp += "  ";
                }
                strTimeStamp += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndexOfTimeStamp++], 16);
            }
            return strTimeStamp + " (MM HH DD MM YY)";
        }

        public void ReadBillingBW(string strCommandName, decimal uiEnterLPAddressInDecimal)
        {
            int iIndex;
            int iIndex1;
            int returnCode = 0;
                  
            long lResult;            


            GlobalObjects.objSerialComm.CommandTimeout = SerialPortSettings.Default.CommandTimeOut;
            returnCode = Host_ReadBBW(uiEnterLPAddressInDecimal);

            if (returnCode == -1)
            {
                return;
            }

            if (returnCode == (int)HostCode.Success)
            {
                //DummyData();

                //Time stamp
                iIndex = 0;
                richTextBoxStatus.Text += TimeStamp_2(iIndex);
                iIndex += 5;
               
                //Average PF
                richTextBoxStatus.Text += "\n\nAverage PF: ";
                iIndex++; //GlobalObjects.objSerialComm.ReceiveBuffer[iIndex] = 255; 
                richTextBoxStatus.Text += PaddingZeroAtLeftNDecimalPlace((GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++]).ToString(), 3, 2);

                //Cumulative Active Energy
                richTextBoxStatus.Text += "\n\nCumulative Active Energy: ";
                lResult = DataConversion(iIndex, 6); //XX1 XX2 XX3 XX4 XX5 XX6 => XX6 XX5 XX4 XX3 XX2 XX1 Hex => Decimal
                iIndex += 6;
                richTextBoxStatus.Text += PaddingZeroAtLeftNDecimalPlace(lResult.ToString(), lResult.ToString().Length, 6) + "  KWh";

                //TOD Active Energy
                richTextBoxStatus.Text += "\n\n---------------------------------------------------------------------------------------------------------------TOD Active Energy---------------------------------------------------------------------------------------------------------------";
                for (iIndex1 = 0; iIndex1 < 8; iIndex1++)
                {
                    if (iIndex1 == 0 || iIndex1 == 4)
                    {
                        richTextBoxStatus.Text += "\n\nTOD " + (iIndex1 + 1).ToString() + ": ";                     
                    }
                    else
                    {
                        richTextBoxStatus.Text += "               TOD " + (iIndex1 + 1).ToString() + ": ";    
                    }
                    lResult = DataConversion(iIndex, 6); //XX1 XX2 XX3 XX4 XX5 XX6 => XX6 XX5 XX4 XX3 XX2 XX1 Hex => Decimal
                    iIndex += 6;
                    richTextBoxStatus.Text += PaddingZeroAtLeftNDecimalPlace(lResult.ToString(), lResult.ToString().Length, 6) + "  KWh";
                }

                //Cumulative Energy;
                richTextBoxStatus.Text += "\n\n---------------------------------------------------------------------------------------------------------------Cumulative Energy---------------------------------------------------------------------------------------------------------------";

                //Cumulative Reactive Lag Energy
                richTextBoxStatus.Text += "\n\nReactive Lag: ";
                lResult = DataConversion(iIndex, 6); //XX1 XX2 XX3 XX4 XX5 XX6 => XX6 XX5 XX4 XX3 XX2 XX1 Hex => Decimal
                iIndex += 6;
                richTextBoxStatus.Text += PaddingZeroAtLeftNDecimalPlace(lResult.ToString(), lResult.ToString().Length, 6) + "  KVArh Lag";

                //Cumulative Reactive Lead Energy
                richTextBoxStatus.Text += "                   " + "Reactive Lead: ";
                lResult = DataConversion(iIndex, 6); //XX1 XX2 XX3 XX4 XX5 XX6 => XX6 XX5 XX4 XX3 XX2 XX1 Hex => Decimal
                iIndex += 6;
                richTextBoxStatus.Text += PaddingZeroAtLeftNDecimalPlace(lResult.ToString(), lResult.ToString().Length, 6) + "  KVArh Lead";

                //Cumulative Apperent Energy
                richTextBoxStatus.Text += "                   " + "Apperant: ";
                lResult = DataConversion(iIndex, 6); //XX1 XX2 XX3 XX4 XX5 XX6 => XX6 XX5 XX4 XX3 XX2 XX1 Hex => Decimal
                iIndex += 6;
                richTextBoxStatus.Text += PaddingZeroAtLeftNDecimalPlace(lResult.ToString(), lResult.ToString().Length, 6) + "  KVAh";

                //TOD Apperant Energy
                richTextBoxStatus.Text += "\n\n--------------------------------------------------------------------------------------------------------------TOD Apperant Energy--------------------------------------------------------------------------------------------------------------";
                for (iIndex1 = 0; iIndex1 < 8; iIndex1++)
                {
                    if (iIndex1 == 0 || iIndex1 == 4)
                    {
                        richTextBoxStatus.Text += "\n\nTOD " + (iIndex1 + 1).ToString() + ": ";
                    }
                    else
                    {
                        richTextBoxStatus.Text += "               TOD " + (iIndex1 + 1).ToString() + ": ";
                    }
                    lResult = DataConversion(iIndex, 6); //XX1 XX2 XX3 XX4 XX5 XX6 => XX6 XX5 XX4 XX3 XX2 XX1 Hex => Decimal
                    iIndex += 6;
                    richTextBoxStatus.Text += PaddingZeroAtLeftNDecimalPlace(lResult.ToString(), lResult.ToString().Length, 6) + "  KVAh";
                }

                //TOD MD1                
                richTextBoxStatus.Text += "\n\n---------------------------------------------------   " + " MD1      ------------------------------------------------";
                lResult = DataConversion(iIndex, 4); //XX1 XX2 XX3 XX4 XX5 XX6 => XX6 XX5 XX4 XX3 XX2 XX1 Hex => Decimal
                iIndex += 4;
                richTextBoxStatus.Text += "\n\nMD1: " + PaddingZeroAtLeftNDecimalPlace(lResult.ToString(), lResult.ToString().Length, 6);
                //Time stamp                
                richTextBoxStatus.Text += "  KW" + "          " + TimeStamp_2(iIndex);
                iIndex += 5;                

                //TOD n MD1
                for (iIndex1 = 0; iIndex1 < 8; iIndex1++)
                {
                    //MD1
                    richTextBoxStatus.Text += "\n\n------------------------------------------------  TOD " + (iIndex1 + 1).ToString() + " MD 1     ------------------------------------------------";
                    lResult = DataConversion(iIndex, 4); //XX1 XX2 XX3 XX4 XX5 XX6 => XX6 XX5 XX4 XX3 XX2 XX1 Hex => Decimal
                    iIndex += 4;
                    richTextBoxStatus.Text += "\n\nMD1: " + PaddingZeroAtLeftNDecimalPlace(lResult.ToString(), lResult.ToString().Length, 6);

                    //Time stamp                
                    richTextBoxStatus.Text += "  KW" + "          " + TimeStamp_2(iIndex);
                    iIndex += 5;
                }

                //TOD MD2
                richTextBoxStatus.Text += "\n\n";                
                richTextBoxStatus.Text += "\n\n---------------------------------------------------   " + " MD2      ------------------------------------------------";
                lResult = DataConversion(iIndex, 4); //XX1 XX2 XX3 XX4 XX5 XX6 => XX6 XX5 XX4 XX3 XX2 XX1 Hex => Decimal
                iIndex += 4;
                richTextBoxStatus.Text += "\n\nMD2: " + PaddingZeroAtLeftNDecimalPlace(lResult.ToString(), lResult.ToString().Length, 6);
                //Time stamp                
                richTextBoxStatus.Text += "  KVA" + "          " + TimeStamp_2(iIndex);
                iIndex += 5;                

                //TOD n MD2
                richTextBoxStatus.Text += "";
                for (iIndex1 = 0; iIndex1 < 8; iIndex1++)
                {
                    //MD2
                    richTextBoxStatus.Text += "\n\n------------------------------------------------  TOD " + (iIndex1 + 1).ToString() + " MD 2     ------------------------------------------------";
                    lResult = DataConversion(iIndex, 4); //XX1 XX2 XX3 XX4 XX5 XX6 => XX6 XX5 XX4 XX3 XX2 XX1 Hex => Decimal
                    iIndex += 4;
                    richTextBoxStatus.Text += "\n\nMD2: " + PaddingZeroAtLeftNDecimalPlace(lResult.ToString(), lResult.ToString().Length, 6);

                    //Time stamp                
                    richTextBoxStatus.Text += "  KVA" + "          " + TimeStamp_2(iIndex);
                    iIndex += 5;
                }


                richTextBoxStatus.Text += "\n";
                Application.DoEvents();
            }
            else //if (returnCode == (int)HostCode.Fail)
            {
                MessageBox.Show(strCommandName + " Fail.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        public void ResetAll(string strCommandName)
        {
            int iIndex;
            int returnCode = 0;

            GlobalObjects.objSerialComm.CommandTimeout = SerialPortSettings.Default.CommandTimeOut;
            returnCode = Host_ResetAll();

            if (returnCode == (int)HostCode.Success)
            {
                iIndex = 0;
                richTextBoxStatus.Text = "";
                richTextBoxStatus.Text += DecimalToBase(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++], 16);
                richTextBoxStatus.Text += "\n";
                Application.DoEvents();
            }
            else
            {
                MessageBox.Show(strCommandName + " Fail.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        public void ReadTamperCounter(string strCommandName)
        {
            int iIndex;           
            int returnCode = 0;           
            GlobalObjects.objSerialComm.CommandTimeout = SerialPortSettings.Default.CommandTimeOut;
            returnCode = Host_ReadTamperCounter();

            if (returnCode == -1)
            {
                return;
            }

            if (returnCode == (int)HostCode.Success)
            {
                //DummyData();

                //Voltage Missing Tamper
                iIndex = 4;
                richTextBoxStatus.Text = "\nVoltage Missing Tamper - R Phase: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                iIndex = 12;
                richTextBoxStatus.Text += "\nVoltage Missing Tamper - Y Phase: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                iIndex = 20;
                richTextBoxStatus.Text += "\nVoltage Missing Tamper - B Phase: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                //Over Voltage
                iIndex = 27;
                richTextBoxStatus.Text += "\nOver Voltage..................................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                //Voltage Imbalance
                iIndex = 36;
                richTextBoxStatus.Text += "\nVoltage Imbalance.........................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                //Low Voltage
                iIndex = 43;
                richTextBoxStatus.Text += "\nLow Voltage...................................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                //Magnet Tamper
                iIndex = 51;
                richTextBoxStatus.Text += "\nMagnet Tamper..............................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                //Current Reverse
                iIndex = 60;
                richTextBoxStatus.Text += "\nCurrent Reverse - R........................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                iIndex = 69;
                richTextBoxStatus.Text += "\nCurrent Reverse - Y........................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                iIndex = 78;
                richTextBoxStatus.Text += "\nCurrent Reverse - B........................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                //Current Imbalance
                iIndex = 87;
                richTextBoxStatus.Text += "\nCurrent Imbalance...........................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                //Over Current
                iIndex = 94;
                richTextBoxStatus.Text += "\nOver Current....................................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                //City bypass
                iIndex = 103;
                richTextBoxStatus.Text += "\nCity bypass.......................................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                //City Open
                iIndex = 113;
                richTextBoxStatus.Text += "\nCity Open - R....................................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                iIndex = 123;
                richTextBoxStatus.Text += "\nCity Open - Y....................................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                iIndex = 133;
                richTextBoxStatus.Text += "\nCity Open - B....................................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                //Low PF
                iIndex = 143;
                richTextBoxStatus.Text += "\nLow PF.............................................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                //Power Off
                iIndex = 153;
                richTextBoxStatus.Text += "\nPower Off.........................................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                //Neutral Disturbance
                iIndex = 160;
                richTextBoxStatus.Text += "\nNeutral Disturbance..........................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                //Total Tamper
                iIndex = 172;
                richTextBoxStatus.Text += "\nTotal Tamper.....................................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                //First Compartment
                iIndex = 184;
                richTextBoxStatus.Text += "\nFirst Compartment..............................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                //Second Compartment
                iIndex = 196;
                richTextBoxStatus.Text += "\nSecond Compartment........................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                //Third Compartment
                iIndex = 208;
                richTextBoxStatus.Text += "\nThird Compartment.............................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                //Fourth Compartment
                iIndex = 220;
                richTextBoxStatus.Text += "\nFourth Compartment..........................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                //Fifth Compartment
                iIndex = 232;
                richTextBoxStatus.Text += "\nFifth Compartment..............................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                //Sixth Compartment
                iIndex = 244;
                richTextBoxStatus.Text += "\nSixth Compartment..............................: ";
                richTextBoxStatus.Text += (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString() + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] - 48).ToString();
                richTextBoxStatus.Text += "\n\n";

                
                richTextBoxStatus.Text += "\n";
                Application.DoEvents();
            }
            else //if (returnCode == (int)HostCode.Fail)
            {
                MessageBox.Show(strCommandName + " Fail.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        public void ReadTamperLog(string strCommandName, decimal uiEnterLPAddressInDecimal, decimal uiEnterLPAddressInDecimal1)
        {
            int iIndex;            
            int returnCode = 0;

            IsTamperPresent = false;

            GlobalObjects.objSerialComm.CommandTimeout = SerialPortSettings.Default.CommandTimeOut;
            returnCode = Host_ReadTamperLog(uiEnterLPAddressInDecimal, uiEnterLPAddressInDecimal1);

            if (returnCode == -1)
            {
                return;
            }

            if (returnCode == (int)HostCode.Success)
            {
                //DummyData();    

                //Time stamp
                string strTimeStamp;
                iIndex = 0;


                for (int iCount = 0; iCount < 6; iCount++)
                {
                    strTimeStamp = TimeStamp_1(iIndex);
                    iIndex += 5;

                    if (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex] > 0)
                    {
                        IsTamperPresent = true;
                        //Tamper type                
                        richTextBoxStatus.Text += "\n\n\nTamper type: ";
                        richTextBoxStatus.Text += EventsID[GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++]]; //(GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++]).ToString();
                        richTextBoxStatus.Text += "\n\n";

                        richTextBoxStatus.Text += strTimeStamp;

                        richTextBoxStatus.Text += "\n\nCurrent                                                                                     Voltage                                                                                   PF";
                        richTextBoxStatus.Text += "\n--------------------------------------------------------------------------------                ---------------------------------------------------------------------------------              ----------------------------------------------------------------------------------";
                        //Current
                        richTextBoxStatus.Text += "\nR: ";
                        richTextBoxStatus.Text += PaddingZeroAtLeftNDecimalPlace(((GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] * 256) + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++])).ToString(), 5, 3);
                        richTextBoxStatus.Text += "\t\tY: ";
                        richTextBoxStatus.Text += PaddingZeroAtLeftNDecimalPlace(((GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] * 256) + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++])).ToString(), 5, 3);
                        richTextBoxStatus.Text += "\t\tB: ";
                        richTextBoxStatus.Text += PaddingZeroAtLeftNDecimalPlace(((GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] * 256) + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++])).ToString(), 5, 3);

                        //Voltage
                        richTextBoxStatus.Text += "\t\tR: ";
                        richTextBoxStatus.Text += PaddingZeroAtLeftNDecimalPlace(((GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] * 256) + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++])).ToString(), 5, 2);
                        richTextBoxStatus.Text += "\t\tY: ";
                        richTextBoxStatus.Text += PaddingZeroAtLeftNDecimalPlace(((GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] * 256) + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++])).ToString(), 5, 2);
                        richTextBoxStatus.Text += "\t\tB: ";
                        richTextBoxStatus.Text += PaddingZeroAtLeftNDecimalPlace(((GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] * 256) + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++])).ToString(), 5, 2);

                        //PF
                        richTextBoxStatus.Text += "\t\tR: ";
                        richTextBoxStatus.Text += PaddingZeroAtLeftNDecimalPlace(((GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++])).ToString(), 5, 2);
                        richTextBoxStatus.Text += "\t\tY: ";
                        richTextBoxStatus.Text += PaddingZeroAtLeftNDecimalPlace(((GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++])).ToString(), 5, 2);
                        richTextBoxStatus.Text += "\t\tB: ";
                        richTextBoxStatus.Text += PaddingZeroAtLeftNDecimalPlace(((GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++])).ToString(), 5, 2);

                        //Cumulative Active Energy
                        richTextBoxStatus.Text += "\n\nCumulative Active Energy: ";
                        decimal uiVal = (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] << 8 * 5) + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] << 8 * 4) + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] << 8 * 3) + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] << 8 * 2) + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] << 8 * 1) + (GlobalObjects.objSerialComm.ReceiveBuffer[iIndex++] << 8 * 0);
                        richTextBoxStatus.Text += PaddingZeroAtLeftNDecimalPlace(uiVal.ToString(), 15, 6);
                    }
                }
                if (!IsTamperPresent)
                {
                    richTextBoxStatus.Text = "\n\nTampers NOT available.";
                }
                richTextBoxStatus.Text += "\n";
                Application.DoEvents();
            }
            else //if (returnCode == (int)HostCode.Fail)
            {
                MessageBox.Show(strCommandName + " Fail.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        private void btnExecuteCommand_Click(object sender, EventArgs e)
        //private void btnReset_Click(object sender, EventArgs e)
        {
            //bool bIsFocusNeedInAddressBox = false;
            //bool bIsFocusNeedInAddressBox1 = false;
            //decimal uiEnterLPAddressInDecimal = 0;
            //decimal uiEnterLPAddressInDecimal1 = 0;
            try
            {
            //    int iCommandTimeOut = 0;
            //    int iInterCharacterTimeOut = 0;
            //    string strCommandName = "";

            //    richTextBoxStatus.Text = "";
            //    if (rdEnergyRead.Checked == true)
            //    {
            //        iCommandTimeOut = 5000;
            //        iInterCharacterTimeOut = 1200;
            //        strCommandName = "Read Energy";
            //    }
            //    else if (rdEnergyReset.Checked == true)
            //    {
            //        iCommandTimeOut = 10000;
            //        iInterCharacterTimeOut = 1200;
            //        strCommandName = "Reset Energy";
            //    }
            //    else if (rdDemandRead.Checked == true)
            //    {
            //        iCommandTimeOut = 10000;
            //        iInterCharacterTimeOut = 1200;
            //        strCommandName = "Read Demand";
            //    }
            //    else if (rdDemandReset.Checked == true)
            //    {
            //        iCommandTimeOut = 5000;
            //        iInterCharacterTimeOut = 1200;
            //        strCommandName = "Reset Demand";
            //    }
            //    else if (rdReadRTCForceWriteCounter.Checked == true)
            //    {
            //        iCommandTimeOut = 5000;
            //        iInterCharacterTimeOut = 1200;
            //        strCommandName = "Read RTC Force Write Counter";
            //    }
            //    else if (rdResetLP.Checked == true)
            //    {
            //        iCommandTimeOut = 2*60*1000;
            //        iInterCharacterTimeOut = 1200;
            //        strCommandName = "Reset LP";
            //    }
            //    else if (rdReadLPBW.Checked == true)
            //    {
            //        if (txtEnterLPAddress.Text == "")
            //        {
            //            MessageBox.Show("Please enter address between (0 & 65535)", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //            bIsFocusNeedInAddressBox = true;
            //            return;// (-1);
            //        }
            //        uiEnterLPAddressInDecimal = Convert.ToDecimal(txtEnterLPAddress.Text);
            //        if (uiEnterLPAddressInDecimal < 0 || uiEnterLPAddressInDecimal > 65535)
            //        {
            //            MessageBox.Show("Address should be between (0 & 65535)", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //            return;// (-1);
            //        }
 
            //        iCommandTimeOut = 20000;
            //        iInterCharacterTimeOut = 1200;
            //        strCommandName = "Read LP Blockwise";
            //    }
            //    else if (rdResetTamper.Checked == true)
            //    {
            //        iCommandTimeOut = 1*60*1000;
            //        iInterCharacterTimeOut = 1200;
            //        strCommandName = "Reset Tamper";
            //    }
            //    else if (rdResetBilling.Checked == true)
            //    {
            //        iCommandTimeOut = 1 * 60 * 1000;
            //        iInterCharacterTimeOut = 1200;
            //        strCommandName = "Reset Billing";
            //    }
            //    else if (rdDoGUIBilling.Checked == true)
            //    {
            //        iCommandTimeOut = 10 * 1000;
            //        iInterCharacterTimeOut = 1200;
            //        strCommandName = "Do GUI Billing";
            //    }
            //    else if (rdReadBillingBW.Checked == true)
            //    {
            //        if (txtEnterLPAddress.Text == "")
            //        {
            //            MessageBox.Show("Please enter address between (1 & 12)", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //            bIsFocusNeedInAddressBox = true;
            //            return;// (-1);
            //        }
            //        uiEnterLPAddressInDecimal = Convert.ToDecimal(txtEnterLPAddress.Text);
            //        if (uiEnterLPAddressInDecimal < 1 || uiEnterLPAddressInDecimal > 12)
            //        {
            //            MessageBox.Show("Address should be between (1 & 12)", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //            return;// (-1);
            //        }

            //        iCommandTimeOut = 10 * 1000;
            //        iInterCharacterTimeOut = 1200;
            //        strCommandName = "Read Billing BW";
            //    }
            //    else if (rdResetAll.Checked == true)
            //    {
            //        iCommandTimeOut = 2*60*1000;
            //        iInterCharacterTimeOut = 1200;
            //        strCommandName = "Reset All";
            //    }
            //    else if (rdReadTamperCounter.Checked == true)
            //    {
            //        iCommandTimeOut = 20 * 1000;
            //        iInterCharacterTimeOut = 1200;
            //        strCommandName = "Read Tamper Counter";
            //    }
            //    else if (rdReadTamperLog.Checked == true)
            //    {
            //        if (txtEnterLPAddress.Text == "")
            //        {
            //            MessageBox.Show("Please enter compartment number between (1 & 6)", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //            bIsFocusNeedInAddressBox = true;
            //            return;// (-1);
            //        }
            //        if (txtEnterLPAddress1.Text == "")
            //        {
            //            MessageBox.Show("Please enter No. of logs to be read between (1 & 255)", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //            bIsFocusNeedInAddressBox1 = true;
            //            return;// (-1);
            //        }

            //        uiEnterLPAddressInDecimal = Convert.ToDecimal(txtEnterLPAddress.Text);
            //        if (uiEnterLPAddressInDecimal < 1 || uiEnterLPAddressInDecimal > 6)
            //        {
            //            MessageBox.Show("Compartment number should be between (1 & 6)", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //            return;// (-1);
            //        }
            //        uiEnterLPAddressInDecimal1 = Convert.ToDecimal(txtEnterLPAddress1.Text);
            //        if (uiEnterLPAddressInDecimal1 < 1 || uiEnterLPAddressInDecimal1 > 255)
            //        {
            //            MessageBox.Show("No. of logs to be read should be between (1 & 255)", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //            return;// (-1);
            //        }
 
            //        iCommandTimeOut = 20 * 1000;
            //        iInterCharacterTimeOut = 1200;
            //        strCommandName = "Read Tamper Log";
            //    }
            //    else if (rdWriteMeterID.Checked == true)
            //    {
            //        if (txtEnterLPAddress.Text.Length < 8)
            //        {
            //            MessageBox.Show("Please enter 8 digits meter ID", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);                        
            //            return;
            //        }
            //        iCommandTimeOut = 5 * 1000;
            //        iInterCharacterTimeOut = 1200;
            //        strCommandName = "Write Meter ID";
            //    }
            //    else if (rdReadMeterID.Checked == true)
            //    {
            //        iCommandTimeOut = 5 * 1000;
            //        iInterCharacterTimeOut = 1200;
            //        strCommandName = "Read Meter ID";
            //    }


            //    if (MessageBox.Show("Do you want to \"" + strCommandName + "\"?", strCommandName, MessageBoxButtons.YesNo).Equals(DialogResult.No))
            //    {
            //        return;
            //    }

            //    btnExecuteCommand.Enabled = false;
            //    btnCancel.Enabled = false;
            //    this.Cursor = Cursors.WaitCursor;
            //    Application.DoEvents();
            //    richTextBoxStatus.Text = "";
            //    GlobalObjects.objSerialComm.SetSerialPortSettings(SerialPortSettings.Default.SerialPort, "9600", "None", "8", "1", SerialPortSettings.Default.CommandTimeOut = iCommandTimeOut, SerialPortSettings.Default.IntercharacterDelay = iInterCharacterTimeOut);
            //    GlobalObjects.objSerialComm.OpenPort();
            //    if (rdEnergyRead.Checked == true)
            //    {
            //        GlobalObjects.objSerialComm.g_iCommandName = GlobalObjects.objSerialComm.ENERGY_READ;
            //        ReadEnergy(strCommandName);
            //    }
            //    else if (rdEnergyReset.Checked == true)
            //    {
            //        GlobalObjects.objSerialComm.g_iCommandName = GlobalObjects.objSerialComm.ENERGY_RESET;
            //        ResetEnergy(strCommandName);
            //    }
            //    else if (rdDemandRead.Checked == true)
            //    {
            //        GlobalObjects.objSerialComm.g_iCommandName = GlobalObjects.objSerialComm.DEMAND_READ;
            //        ReadDemand(strCommandName);
            //    }
            //    else if (rdDemandReset.Checked == true)
            //    {
            //        GlobalObjects.objSerialComm.g_iCommandName = GlobalObjects.objSerialComm.DEMAND_RESET;
            //        ResetDemand(strCommandName);
            //    }
            //    else if (rdReadRTCForceWriteCounter.Checked == true)
            //    {
            //        GlobalObjects.objSerialComm.g_iCommandName = GlobalObjects.objSerialComm.RTC_FORCE_WRITE_COUNTER_READ;
            //        ReadRTCForceWriteCounter(strCommandName);
            //    }
            //    else if (rdResetLP.Checked == true)
            //    {
            //        GlobalObjects.objSerialComm.g_iCommandName = GlobalObjects.objSerialComm.LP_RESET;
            //        ResetLP(strCommandName);
            //    }
            //    else if (rdReadLPBW.Checked == true)
            //    {
            //        GlobalObjects.objSerialComm.g_iCommandName = GlobalObjects.objSerialComm.LP_BW_READ;
            //        ReadLPBW(strCommandName, uiEnterLPAddressInDecimal);
            //    }
            //    else if (rdResetTamper.Checked == true)
            //    {
            //        GlobalObjects.objSerialComm.g_iCommandName = GlobalObjects.objSerialComm.TAMPER_RESET;
            //        ResetTamper(strCommandName);
            //    }
            //    else if (rdResetBilling.Checked == true)
            //    {
            //        GlobalObjects.objSerialComm.g_iCommandName = GlobalObjects.objSerialComm.BILLING_RESET;
            //        ResetBilling(strCommandName);
            //    }
            //    else if (rdDoGUIBilling.Checked == true)
            //    {
            //        GlobalObjects.objSerialComm.g_iCommandName = GlobalObjects.objSerialComm.DO_GUI_BILLING;
            //        DoGUIBilling(strCommandName);
            //    }
            //    else if (rdReadBillingBW.Checked == true)
            //    {
            //        GlobalObjects.objSerialComm.g_iCommandName = GlobalObjects.objSerialComm.BBW_READ;
            //        ReadBillingBW(strCommandName, uiEnterLPAddressInDecimal);
            //    }
            //    else if (rdResetAll.Checked == true)
            //    {
            //        GlobalObjects.objSerialComm.g_iCommandName = GlobalObjects.objSerialComm.ALL_RESET;
            //        ResetAll(strCommandName);
            //    }
            //    else if (rdReadTamperCounter.Checked == true)
            //    {
            //        GlobalObjects.objSerialComm.g_iCommandName = GlobalObjects.objSerialComm.TAMPER_COUNTER_READ;
            //        ReadTamperCounter(strCommandName);
            //    }
            //    else if (rdReadTamperLog.Checked == true)
            //    {
            //        GlobalObjects.objSerialComm.g_iCommandName = GlobalObjects.objSerialComm.TAMPER_LOG_READ;
            //        ReadTamperLog(strCommandName, uiEnterLPAddressInDecimal, uiEnterLPAddressInDecimal1);
            //        btnSaveAs.Enabled = true;
            //    }
            //    else if (rdWriteMeterID.Checked == true)
            //    {
            //        GlobalObjects.objSerialComm.g_iCommandName = GlobalObjects.objSerialComm.METER_ID_WRITE;
            //        WriteMeterID(strCommandName);
            //    }
            //    else if (rdReadMeterID.Checked == true)
            //    {
            //        GlobalObjects.objSerialComm.g_iCommandName = GlobalObjects.objSerialComm.METER_ID_READ;
            //        ReadMeterID(strCommandName);
             //}

 

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {               
                //Thread.Sleep(1000);
                GlobalObjects.objSerialComm.ClosePort();
                this.Cursor = Cursors.Default;
                btnCancel.Enabled = true;
                btnExecuteCommand.Enabled = true;

                //if (bIsFocusNeedInAddressBox)
                //{
                //    txtEnterLPAddress.Focus();
                //}
                //else if (bIsFocusNeedInAddressBox1)
                //{
                //    txtEnterLPAddress1.Focus();
                //}
                //else
                //{
                //    btnExecuteCommand.Focus();
                //}                
                GlobalObjects.objSerialComm.CommandTimeout = SerialPortSettings.Default.CommandTimeOut;
                Application.DoEvents();
            }
        }

        private int Host_ReadEnergy()
        {
            try
            {
                HOSTIndex = 0;
                HOSTCommand[HOSTIndex++] = 0xEE;
                HOSTCommand[HOSTIndex++] = 0xAA;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x31;
                HOSTCommand[HOSTIndex] = 0x00;

                if (GlobalObjects.objSerialComm.fSendDataToPort(HOSTCommand, HOSTIndex) == false)
                {
                    return (int)HostCode.Fail;
                }
                else
                {
                    return (int)HostCode.Success;
                }
            }
            catch (Exception)
            {
                return (int)HostCode.Fail;
            }
            finally
            {
            }
        }

        private int Host_ReadDemand()
        {
            try
            {
                HOSTIndex = 0;
                HOSTCommand[HOSTIndex++] = 0xEE;
                HOSTCommand[HOSTIndex++] = 0xAC;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x33;
                HOSTCommand[HOSTIndex] = 0x00;

                if (GlobalObjects.objSerialComm.fSendDataToPort(HOSTCommand, HOSTIndex) == false)
                {
                    return (int)HostCode.Fail;
                }
                else
                {
                    return (int)HostCode.Success;
                }
            }
            catch (Exception)
            {
                return (int)HostCode.Fail;
            }
            finally
            {
            }
        }

        private int Host_ReadLPBW(decimal uiEnterLPAddressInDecimal)
        {
            try
            {
                string strEnterLPAddress = DecimalToBase((int)uiEnterLPAddressInDecimal, 16);
                if (strEnterLPAddress.Length == 0)
                {
                    strEnterLPAddress = "0000" + strEnterLPAddress;
                }
                else if (strEnterLPAddress.Length == 1)
                {
                    strEnterLPAddress = "000" + strEnterLPAddress;
                }
                else if (strEnterLPAddress.Length == 2)
                {
                    strEnterLPAddress = "00" + strEnterLPAddress;
                }
                else if (strEnterLPAddress.Length == 3)
                {
                    strEnterLPAddress = "0" + strEnterLPAddress;
                }

                uint iMSB = BaseToDecimal(strEnterLPAddress.Substring(0,2),16);
                uint iLSB = BaseToDecimal(strEnterLPAddress.Substring(2, 2), 16);
                
                HOSTIndex = 0;
                HOSTCommand[HOSTIndex++] = 0xEE;
                HOSTCommand[HOSTIndex++] = 0xBA;
                HOSTCommand[HOSTIndex++] = (byte)iMSB;
                HOSTCommand[HOSTIndex++] = (byte)iLSB;
                HOSTCommand[HOSTIndex++] = 0x37;
                HOSTCommand[HOSTIndex] = 0x00;

                if (GlobalObjects.objSerialComm.fSendDataToPort(HOSTCommand, HOSTIndex) == false)
                {
                    return (int)HostCode.Fail;
                }
                else
                {
                    return (int)HostCode.Success;
                }
            }
            catch (Exception)
            {
                return (int)HostCode.Fail;
            }
            finally
            {
            }
        }

        private int Host_ReadBBW(decimal uiEnterLPAddressInDecimal)
        {
            try
            {
                string strEnterLPAddress = DecimalToBase((int)uiEnterLPAddressInDecimal, 16);
                if (strEnterLPAddress.Length == 0)
                {
                    strEnterLPAddress = "0000" + strEnterLPAddress;
                }
                else if (strEnterLPAddress.Length == 1)
                {
                    strEnterLPAddress = "000" + strEnterLPAddress;
                }
                else if (strEnterLPAddress.Length == 2)
                {
                    strEnterLPAddress = "00" + strEnterLPAddress;
                }
                else if (strEnterLPAddress.Length == 3)
                {
                    strEnterLPAddress = "0" + strEnterLPAddress;
                }

                uint iMSB = BaseToDecimal(strEnterLPAddress.Substring(0, 2), 16);
                uint iLSB = BaseToDecimal(strEnterLPAddress.Substring(2, 2), 16);

                HOSTIndex = 0;
                HOSTCommand[HOSTIndex++] = 0xEE;
                HOSTCommand[HOSTIndex++] = 0xBE;
                HOSTCommand[HOSTIndex++] = (byte)iMSB;
                HOSTCommand[HOSTIndex++] = (byte)(iLSB - 1);
                HOSTCommand[HOSTIndex++] = 0x3B;
                HOSTCommand[HOSTIndex] = 0x00;

                if (GlobalObjects.objSerialComm.fSendDataToPort(HOSTCommand, HOSTIndex) == false)
                {
                    return (int)HostCode.Fail;
                }
                else
                {
                    return (int)HostCode.Success;
                }
            }
            catch (Exception)
            {
                return (int)HostCode.Fail;
            }
            finally
            {
            }
        }

        private int Host_ReadTamperCounter()
        {
            try
            {
                HOSTIndex = 0;
                HOSTCommand[HOSTIndex++] = 0xEE;
                HOSTCommand[HOSTIndex++] = 0xC0;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x3D;
                HOSTCommand[HOSTIndex] = 0x00;

                if (GlobalObjects.objSerialComm.fSendDataToPort(HOSTCommand, HOSTIndex) == false)
                {
                    return (int)HostCode.Fail;
                }
                else
                {
                    return (int)HostCode.Success;
                }
            }
            catch (Exception)
            {
                return (int)HostCode.Fail;
            }
            finally
            {
            }
        }

        private int Host_ReadTamperLog(decimal uiEnterLPAddressInDecimal, decimal uiEnterLPAddressInDecimal1)
        {
            try
            {
                HOSTIndex = 0;
                HOSTCommand[HOSTIndex++] = 0xEE;
                HOSTCommand[HOSTIndex++] = 0xC1;
                HOSTCommand[HOSTIndex++] = (byte)uiEnterLPAddressInDecimal;
                HOSTCommand[HOSTIndex++] = (byte)uiEnterLPAddressInDecimal1;
                HOSTCommand[HOSTIndex++] = 0x3E;
                HOSTCommand[HOSTIndex] = 0x00;

                if (GlobalObjects.objSerialComm.fSendDataToPort(HOSTCommand, HOSTIndex) == false)
                {
                    return (int)HostCode.Fail;
                }
                else
                {
                    return (int)HostCode.Success;
                }
            }
            catch (Exception)
            {
                return (int)HostCode.Fail;
            }
            finally
            {
            }   
        }

        private int Host_ResetEnergy()
        {
            try
            {
                HOSTIndex = 0;
                HOSTCommand[HOSTIndex++] = 0xEE;
                HOSTCommand[HOSTIndex++] = 0xAB;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x32;
                HOSTCommand[HOSTIndex] = 0x00;

                if (GlobalObjects.objSerialComm.fSendDataToPort(HOSTCommand, HOSTIndex) == false)
                {
                    return (int)HostCode.Fail;
                }
                else
                {
                    return (int)HostCode.Success;
                }
            }
            catch (Exception)
            {
                return (int)HostCode.Fail;
            }
            finally
            {
            }
        }

        private int Host_ResetDemand()
        {
            try
            {
                HOSTIndex = 0;
                HOSTCommand[HOSTIndex++] = 0xEE;
                HOSTCommand[HOSTIndex++] = 0xAD;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x34;
                HOSTCommand[HOSTIndex] = 0x00;

                if (GlobalObjects.objSerialComm.fSendDataToPort(HOSTCommand, HOSTIndex) == false)
                {
                    return (int)HostCode.Fail;
                }
                else
                {
                    return (int)HostCode.Success;
                }
            }
            catch (Exception)
            {
                return (int)HostCode.Fail;
            }
            finally
            {
            }
        }

        private int Host_ResetLP()
        {
            try
            {
                HOSTIndex = 0;
                HOSTCommand[HOSTIndex++] = 0xEE;
                HOSTCommand[HOSTIndex++] = 0xAF;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x36;
                HOSTCommand[HOSTIndex] = 0x00;

                if (GlobalObjects.objSerialComm.fSendDataToPort(HOSTCommand, HOSTIndex) == false)
                {
                    return (int)HostCode.Fail;
                }
                else
                {
                    return (int)HostCode.Success;
                }
            }
            catch (Exception)
            {
                return (int)HostCode.Fail;
            }
            finally
            {
            }
        }

        private int Host_ResetTamper()
        {
            try
            {
                HOSTIndex = 0;
                HOSTCommand[HOSTIndex++] = 0xEE;
                HOSTCommand[HOSTIndex++] = 0xBB;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x38;
                HOSTCommand[HOSTIndex] = 0x00;

                if (GlobalObjects.objSerialComm.fSendDataToPort(HOSTCommand, HOSTIndex) == false)
                {
                    return (int)HostCode.Fail;
                }
                else
                {
                    return (int)HostCode.Success;
                }
            }
            catch (Exception)
            {
                return (int)HostCode.Fail;
            }
            finally
            {
            }
        }

        private int Host_DoGUIBilling()
        {
            try
            {
                HOSTIndex = 0;
                HOSTCommand[HOSTIndex++] = 0xEE;
                HOSTCommand[HOSTIndex++] = 0xBD;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x3A;
                HOSTCommand[HOSTIndex] = 0x00;

                if (GlobalObjects.objSerialComm.fSendDataToPort(HOSTCommand, HOSTIndex) == false)
                {
                    return (int)HostCode.Fail;
                }
                else
                {
                    return (int)HostCode.Success;
                }
            }
            catch (Exception)
            {
                return (int)HostCode.Fail;
            }
            finally
            {
            }
        }

        private int Host_ResetBilling()
        {
            try
            {
                HOSTIndex = 0;
                HOSTCommand[HOSTIndex++] = 0xEE;
                HOSTCommand[HOSTIndex++] = 0xBC;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x39;
                HOSTCommand[HOSTIndex] = 0x00;

                if (GlobalObjects.objSerialComm.fSendDataToPort(HOSTCommand, HOSTIndex) == false)
                {
                    return (int)HostCode.Fail;
                }
                else
                {
                    return (int)HostCode.Success;
                }
            }
            catch (Exception)
            {
                return (int)HostCode.Fail;
            }
            finally
            {
            }
        }

        private int Host_WriteMeterID()
        {
            try
            {
                int iIndexLoc = 0;
                HOSTIndex = 0;
                HOSTCommand[HOSTIndex++] = 0xEE;
                HOSTCommand[HOSTIndex++] = 0xC2;

                char []sztxtEnterLPAddress = txtEnterLPAddress.Text.ToCharArray(0, txtEnterLPAddress.Text.Length);

                HOSTCommand[HOSTIndex++] = (byte)sztxtEnterLPAddress[iIndexLoc++];
                HOSTCommand[HOSTIndex++] = (byte)sztxtEnterLPAddress[iIndexLoc++];
                HOSTCommand[HOSTIndex++] = (byte)sztxtEnterLPAddress[iIndexLoc++];
                HOSTCommand[HOSTIndex++] = (byte)sztxtEnterLPAddress[iIndexLoc++];
                HOSTCommand[HOSTIndex++] = (byte)sztxtEnterLPAddress[iIndexLoc++];
                HOSTCommand[HOSTIndex++] = (byte)sztxtEnterLPAddress[iIndexLoc++];
                HOSTCommand[HOSTIndex++] = (byte)sztxtEnterLPAddress[iIndexLoc++];
                HOSTCommand[HOSTIndex++] = (byte)sztxtEnterLPAddress[iIndexLoc++];

                HOSTCommand[HOSTIndex++] = 0x3F;
                HOSTCommand[HOSTIndex] = 0x00;

                if (GlobalObjects.objSerialComm.fSendDataToPort(HOSTCommand, HOSTIndex) == false)
                {
                    return (int)HostCode.Fail;
                }
                else
                {
                    return (int)HostCode.Success;
                }
            }
            catch (Exception)
            {
                return (int)HostCode.Fail;
            }
            finally
            {
            }
        }
        private int Host_ReadMeterID()
        {
            try
            {
                 
                HOSTIndex = 0;
                HOSTCommand[HOSTIndex++] = 0xEE;
                HOSTCommand[HOSTIndex++] = 0xC3;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x40;
                HOSTCommand[HOSTIndex] = 0x00;

                if (GlobalObjects.objSerialComm.fSendDataToPort(HOSTCommand, HOSTIndex) == false)
                {
                    return (int)HostCode.Fail;
                }
                else
                {
                    return (int)HostCode.Success;
                }
            }
            catch (Exception)
            {
                return (int)HostCode.Fail;
            }
            finally
            {
            }
        }

        private int Host_ResetAll()
        {
            try
            {
                HOSTIndex = 0;
                HOSTCommand[HOSTIndex++] = 0xEE;
                HOSTCommand[HOSTIndex++] = 0xBF;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x3C;
                HOSTCommand[HOSTIndex] = 0x00;

                if (GlobalObjects.objSerialComm.fSendDataToPort(HOSTCommand, HOSTIndex) == false)
                {
                    return (int)HostCode.Fail;
                }
                else
                {
                    return (int)HostCode.Success;
                }
            }
            catch (Exception)
            {
                return (int)HostCode.Fail;
            }
            finally
            {
            }
        }

        private int Host_ReadRTCForceWriteCounter()
        {
            try
            {
                HOSTIndex = 0;
                HOSTCommand[HOSTIndex++] = 0xEE;
                HOSTCommand[HOSTIndex++] = 0xAE;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x35;
                HOSTCommand[HOSTIndex] = 0x00;

                if (GlobalObjects.objSerialComm.fSendDataToPort(HOSTCommand, HOSTIndex) == false)
                {
                    return (int)HostCode.Fail;
                }
                else
                {
                    return (int)HostCode.Success;
                }
            }
            catch (Exception)
            {
                return (int)HostCode.Fail;
            }
            finally
            {
            }
        }

        public void SelectedRadiaButton()
        {

        }

        private void rdReadLPBW_CheckedChanged(object sender, EventArgs e)
        {
            txtEnterLPAddress.Text = "";
            if (rdReadLPBW.Checked == true)
            {
                txtEnterLPAddress.Visible = true;
                txtEnterLPAddress.MaxLength = 5;
                txtEnterLPAddress.Enabled = true;                
                txtEnterLPAddress.Focus();

                //txtEnterLPAddress.Text = "11111";
                lblAddress.Text = "Enter LP Address:";
            }
            else
            {
                txtEnterLPAddress.Enabled = false;
                txtEnterLPAddress.Visible = false;
                lblAddress.Text = "";
            }
        }

        private void HostControllerReset_Load(object sender, EventArgs e)
        {

        }

        private void rdReadBillingBW_CheckedChanged(object sender, EventArgs e)
        {
            txtEnterLPAddress.Text = "";
            if (rdReadBillingBW.Checked == true)
            {
                txtEnterLPAddress.Visible = true;
                txtEnterLPAddress.MaxLength = 2;
                txtEnterLPAddress.Enabled = true;
                txtEnterLPAddress.Focus();

                //txtEnterLPAddress.Text = "111";
                lblAddress.Text = "Enter Billing Address:";
            }
            else
            {
                txtEnterLPAddress.Enabled = false;
                txtEnterLPAddress.Visible = false;
                lblAddress.Text = "";
            }
        }

        private void rdReadTamperLog_CheckedChanged(object sender, EventArgs e)
        {
            txtEnterLPAddress.Text = "";
            if (rdReadTamperLog.Checked == true)
            {
                //Address 
                txtEnterLPAddress.Text = "";
                txtEnterLPAddress.Visible = true;
                txtEnterLPAddress.MaxLength = 1;
                txtEnterLPAddress.Enabled = true;
                txtEnterLPAddress.Focus();

                //txtEnterLPAddress.Text = "111";
                lblAddress.Text = "Enter Compartment No.:";

                //Address 1
                txtEnterLPAddress1.Text = "";
                txtEnterLPAddress1.Visible = true;
                txtEnterLPAddress1.MaxLength = 3;
                txtEnterLPAddress1.Enabled = true;
                //txtEnterLPAddress1.Focus();

                //txtEnterLPAddress.Text = "111";
                lblAddress1.Text = "Enter no. of log to be read:";

                //Save button
                btnSaveAs.Visible = true;
            }
            else
            {
                //Address
                txtEnterLPAddress.Enabled = false;
                txtEnterLPAddress.Visible = false;
                lblAddress.Text = "";

                //Address 1
                txtEnterLPAddress1.Enabled = false;
                txtEnterLPAddress1.Visible = false;
                lblAddress1.Text = "";

                //Save button
                btnSaveAs.Visible = false;
            }
        }

        private void rdWriteMeterID_CheckedChanged(object sender, EventArgs e)
        {
            txtEnterLPAddress.Text = "";
            if (rdWriteMeterID.Checked == true)
            {
                txtEnterLPAddress.Visible = true;
                txtEnterLPAddress.MaxLength = 8;
                txtEnterLPAddress.Enabled = true;
                txtEnterLPAddress.Focus();

                //txtEnterLPAddress.Text = "111";
                lblAddress.Text = "Enter Meter ID:";
            }
            else
            {
                txtEnterLPAddress.Enabled = false;
                txtEnterLPAddress.Visible = false;
                lblAddress.Text = "";
            }
        }

        private void btnSaveAs_Click(object sender, EventArgs e)
        {
            try
            {

                DateTime dt = DateTime.Now;
                string strTemp = "";
                string[] strTempArray = new string[500];
                int j = 0, i = 0, iLen = 0;
                bool IsRemoved = false;


                string strPath = "TamperLog-" + dt.Day.ToString() + "-" + dt.Month.ToString() + "-" + dt.Year.ToString() + "  " + dt.Hour.ToString() + "-" + dt.Minute.ToString() + "-" + dt.Second.ToString() + ".txt";
                //System.IO.File.WriteAllText(strPath, richTextBoxStatus.Text);

                while (true)
                {
                    if (richTextBoxStatus.Text.Substring(i++, 1) != "\n")
                    {
                        break;
                    }
                }
                i--;
                for (iLen = richTextBoxStatus.Text.Length; i < iLen; i++)
                {
                    if (richTextBoxStatus.Text.Substring(i, 1) != "\n")
                    {
                        strTemp += richTextBoxStatus.Text.Substring(i, 1);
                        if (!IsRemoved)
                        {
                            if (richTextBoxStatus.Text.Substring(i, 2) == "--")
                            {
                                i += 24;
                                IsRemoved = true;
                            }
                        }
                        if (IsRemoved)
                        {
                            if (richTextBoxStatus.Text.Substring(i, 1) == " ")
                            {
                                IsRemoved = false;
                            }
                        }
                    }
                    else
                    {
                        IsRemoved = false;
                        strTempArray[j++] = strTemp;
                        strTemp = "";
                        while (true)
                        {
                            if (i >= iLen)
                            {
                                if (richTextBoxStatus.Text.Substring(++i, 1) != "\n")
                                {
                                    break;
                                }
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                }
                System.IO.File.WriteAllLines(strPath, strTempArray);
            }
            catch (Exception)
            {

            }
            finally
            {
                btnSaveAs.Enabled = false;
            }
        }       
    }
}
