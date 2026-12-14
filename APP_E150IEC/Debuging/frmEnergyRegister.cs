using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.IO;
using System.Collections;
using ApplicationInterface;
using SerialCommunication;
namespace APP_1PhaseNonDLMS
{
    public partial class frmEnergyRegister : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        IECSerialComm objIECSerial = new IECSerialComm();
        IECLayerInterface objIECLI = new IECLayerInterface();
        IECCommonMethods objiecCmmmethod = new IECCommonMethods();
        public frmEnergyRegister()
        {
            InitializeComponent();
        }

        private void frmEnergyRegister_Load(object sender, EventArgs e)
        {
            stslblmsg.Text = "";
            InsertHeaders();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        
        private void InsertHeaders()
        {
            gridEnergyRegisters.RowCount = 0;
            gridEnergyRegisters.RowCount = 10;
            gridEnergyRegisters.RowHeadersVisible = false;
            int count = 0;
            for (count = 0; count <= 9; count++)
            {
                gridEnergyRegisters[0, count].Style.BackColor = frmEnergyRegister.DefaultBackColor;
                gridEnergyRegisters[0, count].ReadOnly = true;

            }
            gridEnergyRegisters.Rows[0].Cells[0].Value = "Active Energy Rate [1]";
            gridEnergyRegisters.Rows[1].Cells[0].Value = "Active Energy Rate [2]";
            gridEnergyRegisters.Rows[2].Cells[0].Value = "Active Energy Rate [3]";
            gridEnergyRegisters.Rows[3].Cells[0].Value = "Active Energy Rate [4]";
            gridEnergyRegisters.Rows[4].Cells[0].Value = "Active Energy Rate [5]";
            gridEnergyRegisters.Rows[5].Cells[0].Value = "Active Energy Rate [6]";
            gridEnergyRegisters.Rows[6].Cells[0].Value = "Reactive Energy";
            gridEnergyRegisters.Rows[7].Cells[0].Value = "Apparent Energy";
            gridEnergyRegisters.Rows[8].Cells[0].Value = "Fraud Register";
            gridEnergyRegisters.Rows[9].Cells[0].Value = "Seconds";       
           

 
        }

        private bool DisplayReadRegister(string[] strreaddata)
        {
            try
            {
                int rCnt = 0;
                decimal number = 0;
                int celindext=1;
                while (rCnt < strreaddata.Length)
                {
                    string strdata = strreaddata[rCnt] + strreaddata[rCnt+1];
                    //strdata=strdata.Replace("(", "");
                    //strdata=strdata.Replace(")", "");
                    string StrData = objIECSerial.HexToDecimalConversion(strdata.Substring(0, 8));
                    if (Decimal.TryParse(StrData, out number)) { gridEnergyRegisters.Rows[0].Cells[celindext].Value = (Convert.ToDecimal(StrData) / 1000).ToString("0.000"); }
                    else gridEnergyRegisters.Rows[0].Cells[celindext].Value = StrData;
                    StrData = objIECSerial.HexToDecimalConversion(strdata.Substring(8, 8));
                    if (Decimal.TryParse(StrData, out number)) { gridEnergyRegisters.Rows[1].Cells[celindext].Value = (Convert.ToDecimal(StrData) / 1000).ToString("0.000"); }
                    else gridEnergyRegisters.Rows[1].Cells[celindext].Value = StrData;
                    StrData = objIECSerial.HexToDecimalConversion(strdata.Substring(16, 8));
                    if (Decimal.TryParse(StrData, out number)) { gridEnergyRegisters.Rows[2].Cells[celindext].Value = (Convert.ToDecimal(StrData) / 1000).ToString("0.000"); }
                    else gridEnergyRegisters.Rows[2].Cells[celindext].Value = StrData;
                    StrData = objIECSerial.HexToDecimalConversion(strdata.Substring(24, 8));
                    if (Decimal.TryParse(StrData, out number)) { gridEnergyRegisters.Rows[3].Cells[celindext].Value = (Convert.ToDecimal(StrData) / 1000).ToString("0.000"); }
                    else gridEnergyRegisters.Rows[3].Cells[celindext].Value = StrData;
                    StrData = objIECSerial.HexToDecimalConversion(strdata.Substring(32, 8));
                    if (Decimal.TryParse(StrData, out number)) { gridEnergyRegisters.Rows[4].Cells[celindext].Value = (Convert.ToDecimal(StrData) / 1000).ToString("0.000"); }
                    else gridEnergyRegisters.Rows[4].Cells[celindext].Value = StrData;
                    StrData = objIECSerial.HexToDecimalConversion(strdata.Substring(40, 8));
                    if (Decimal.TryParse(StrData, out number)) { gridEnergyRegisters.Rows[5].Cells[celindext].Value = (Convert.ToDecimal(StrData) / 1000).ToString("0.000"); }
                    else gridEnergyRegisters.Rows[5].Cells[celindext].Value = StrData;
                    StrData = objIECSerial.HexToDecimalConversion(strdata.Substring(48, 8));
                    if (Decimal.TryParse(StrData, out number)) { gridEnergyRegisters.Rows[6].Cells[celindext].Value = (Convert.ToDecimal(StrData) / 1000).ToString("0.000"); }
                    else gridEnergyRegisters.Rows[7].Cells[celindext].Value = StrData;
                    StrData = objIECSerial.HexToDecimalConversion(strdata.Substring(56, 8));
                    if (Decimal.TryParse(StrData, out number)) { gridEnergyRegisters.Rows[7].Cells[celindext].Value = (Convert.ToDecimal(StrData) / 1000).ToString("0.000"); }
                    else gridEnergyRegisters.Rows[8].Cells[celindext].Value = StrData;
                    StrData = objIECSerial.HexToDecimalConversion(strdata.Substring(64, 8));
                    if (Decimal.TryParse(StrData, out number)) { gridEnergyRegisters.Rows[8].Cells[celindext].Value = (Convert.ToDecimal(StrData) / 1000).ToString("0.000"); }
                    else gridEnergyRegisters.Rows[8].Cells[celindext].Value = StrData;
                    StrData = objIECSerial.HexToDecimalConversion(strdata.Substring(72, 8));
                    if (Decimal.TryParse(StrData, out number)) { gridEnergyRegisters.Rows[9].Cells[celindext].Value = (Convert.ToDecimal(StrData)).ToString("0"); }
                    else gridEnergyRegisters.Rows[9].Cells[celindext].Value = StrData;
                
                    celindext++;
                    rCnt+=2;
                }

            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString());
            }
            return true;
        }

         
        
        private void btnread_Click(object sender, EventArgs e)
        {
            InsertHeaders();
              
              
            objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();              
            string readresponse = "";
            List<string> commandList = new List<string>() { "EnergyRegister_RCommand1", "EnergyRegister_RCommand2", "EnergyRegister_RCommand3", "EnergyRegister_RCommand4", "EnergyRegister_RCommand5", "EnergyRegister_RCommand6", "EnergyRegister_RCommand7", "EnergyRegister_RCommand8", "EnergyRegister_RCommand9", "EnergyRegister_RCommand10", "EnergyRegister_RCommand11", "EnergyRegister_RCommand12", "EnergyRegister_RCommand13", "EnergyRegister_RCommand14", "EnergyRegister_RCommand15", "EnergyRegister_RCommand16" };
            string[] readdata = new string[commandList.Count];
            
            try
            {                
                this.Cursor = Cursors.WaitCursor;
                if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return;
                int commandCount = 0;
                while (commandCount < commandList.Count)
                {                 
                     readresponse = objIECLI.ReadDataBuffer(commandList[commandCount]);
                     readdata[commandCount++] = objiecCmmmethod.GetMattachedRecords(readresponse);
                    if (readresponse.IndexOf("Error") >= 0)                     
                    {
                        MessageBox.Show("Meter Response :" + readresponse, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        objIECLI.DisplayStatusMsg("Invalid Meter Response !", true);
                        return;
                    }                  
                        Application.DoEvents();
                }
                if (readresponse.IndexOf("Error") < 0) DisplayReadRegister(readdata);
                objIECLI.DisplayStatusMsg("Command Executed !", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objIECLI.IECAssociationDisconnect();
                this.Cursor = Cursors.Default;               
            }       
     
        
        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
