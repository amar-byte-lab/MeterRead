using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using ApplicationInterface;
using SerialCommunication;
namespace APP_1PhaseNonDLMS 
{
    public partial class frmReadDataStructure : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        IECSerialComm objIECSerial = new IECSerialComm();
        IECLayerInterface objIECLI = new IECLayerInterface();
        IECCommonMethods objiecCmmmethod = new IECCommonMethods();
        public frmReadDataStructure()
        {
            InitializeComponent();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void btnRead_Click_1(object sender, EventArgs e)
        {
            ResetAll();
             
            objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();
            string readresponse = "";
            try
            {
                btnRead.Enabled = false;
                this.Cursor = Cursors.WaitCursor;
                if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return;
                readresponse = objIECLI.ReadDataBuffer("DatadStructure_RCommand");
                if (readresponse.IndexOf("Error") >= 0)
                {
                    MessageBox.Show("Meter Response :" + readresponse, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    objIECLI.DisplayStatusMsg("Invalid Meter Response !", true);
                    return;
                }
                Application.DoEvents();
                DisplayDataStuct(readresponse);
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
                btnRead.Enabled = true;
            }       
        

        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool DisplayDataStuct(string strdata)
        {
            try
            {
                strdata = objiecCmmmethod.GetMattachedRecords(strdata);
                decimal number = 0;
                txtOnSecondcnt.Text = objIECSerial.HexToDecimalConversion(strdata.Substring(0, 8));
                txtOnStart.Text = objIECSerial.HexToDecimalConversion(strdata.Substring(8, 8));
                string StrData = objIECSerial.HexToDecimalConversion(strdata.Substring(16, 8));               
                if (Decimal.TryParse(StrData, out number)) {  txtEnergyIPstart.Text = (Convert.ToDecimal(StrData) / 1000).ToString("0.000"); }
                else  txtEnergyIPstart.Text = StrData;
                txtdatetime.Text = objIECSerial.HexToDecimalConversion(strdata.Substring(24, 8));
                txtdemandreset.Text = objIECSerial.HexToDecimalConversion(strdata.Substring(32, 4));
                txtpowerfail.Text = objIECSerial.HexToDecimalConversion(strdata.Substring(36, 4));                 
                txtdemandSlot.Text = objIECSerial.HexToDecimalConversion(strdata.Substring(40, 2));
                txtpresenttariff.Text = objIECSerial.HexToDecimalConversion(strdata.Substring(42, 2));
                return true;
            }
            catch (Exception)
            {
                  return false;
            }
        }
 

        private void ResetAll()
        {           
            txtOnSecondcnt.Text = "";
            txtOnStart.Text = "";
            txtEnergyIPstart.Text = "";
            txtdatetime.Text = "";
            txtdemandreset.Text = "";
            txtpowerfail.Text = "";
            //txtMAXpower.Text = "";
            txtdemandSlot.Text = "";
            txtpresenttariff.Text = "";
        }

        private void frmReadDataStructure_Load(object sender, EventArgs e)
        {
            ResetAll();
            stslblmsg.Text = "";
        }

        private void btncancel_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
