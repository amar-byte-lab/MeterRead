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
   
    public partial class frmFraudStrcture : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        IECSerialComm objIECSerial = new IECSerialComm();
        IECLayerInterface objIECLI = new IECLayerInterface();
        IECCommonMethods objiecCmmmethod = new IECCommonMethods();
        public frmFraudStrcture()
        {
            InitializeComponent();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRead_Click(object sender, EventArgs e)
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
                readresponse = objIECLI.ReadDataBuffer("FraudStructure_RCommand");
                if (readresponse.IndexOf("Error") >= 0)
                {
                    MessageBox.Show("Meter Response :" + readresponse, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    objIECLI.DisplayStatusMsg("Invalid Meter Response !", true);
                    return;
                }
                Application.DoEvents();
                DisplayFraudStuc(readresponse);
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
         
 
        private bool DisplayFraudStuc(string strdata)
        {
            try
            {
                strdata = objiecCmmmethod.GetMattachedRecords(strdata);
                string CmdResponse = objIECSerial.HexToDecimalConversion(strdata.Substring(0,2));
                CmdResponse = Convert.ToString(Convert.ToInt32(CmdResponse), 2);
                while (CmdResponse.Length < 8) CmdResponse = "0" + CmdResponse;
                if (CmdResponse.Substring(7, 1) == "1") chkmagnet.Checked = true;
                else chkmagnet.Checked = false;
                if (CmdResponse.Substring(6, 1) == "1") chknewmgt.Checked = true;
                else chknewmgt.Checked = false;
                if (CmdResponse.Substring(5, 1) == "1") chkrestoremgt.Checked = true;
                else chkrestoremgt.Checked = false;
                if (CmdResponse.Substring(4, 1) == "1") chkearth.Checked = true;
                else chkearth.Checked = false;
                if (CmdResponse.Substring(3, 1) == "1") chknewearth.Checked = true;
                else chknewearth.Checked = false;
                if (CmdResponse.Substring(2, 1) == "1") chkrestoreearth.Checked = true;
                else chkrestoreearth.Checked = false;
                if (CmdResponse.Substring(1, 1) == "1") chkreverse.Checked = true;
                else chkreverse.Checked = false;
                if (CmdResponse.Substring(0, 1) == "1") chknewreverse.Checked = true;
                else chknewreverse.Checked = false;
                
                //2nd Bytes

                CmdResponse = objIECSerial.HexToDecimalConversion(strdata.Substring(2, 2));
                CmdResponse = Convert.ToString(Convert.ToInt32(CmdResponse), 2);
                while (CmdResponse.Length < 8) CmdResponse = "0" + CmdResponse;
                if (CmdResponse.Substring(7, 1) == "1") chkrestorereverse.Checked = true;
                else chkrestorereverse.Checked = false;
                if (CmdResponse.Substring(6, 1) == "1") chksingle.Checked = true;
                else chksingle.Checked = false;
                if (CmdResponse.Substring(5, 1) == "1") chknewsingle.Checked = true;
                else chknewsingle.Checked = false;
                if (CmdResponse.Substring(4, 1) == "1") chkrestoresingle.Checked = true;
                else chkrestoresingle.Checked = false;
                if (CmdResponse.Substring(3, 1) == "1") chkND.Checked = true;
                else chkND.Checked = false;
                if (CmdResponse.Substring(2, 1) == "1") chknewND.Checked = true;
                else chknewND.Checked = false;
                if (CmdResponse.Substring(1, 1) == "1") chkrestoreND.Checked = true;
                else chkrestoreND.Checked = false;
                if (CmdResponse.Substring(0, 1) == "1") chkcasetamper.Checked = true;
                else chkcasetamper.Checked = false;


                //3nd Bytes

                CmdResponse = objIECSerial.HexToDecimalConversion(strdata.Substring(4, 2));
                CmdResponse = Convert.ToString(Convert.ToInt32(CmdResponse), 2);
                while (CmdResponse.Length < 8) CmdResponse = "0" + CmdResponse;
                if (CmdResponse.Substring(7, 1) == "1") chknewcasetamper.Checked = true;

                else chknewcasetamper.Checked = false;
                if (CmdResponse.Substring(0, 1) == "1") rtcbattery_cb.Checked = true;

                else rtcbattery_cb.Checked = false;
                if (CmdResponse.Substring(1, 1) == "1") mainbattery_cb.Checked = true;

                else mainbattery_cb.Checked = false;
                


                // Remaning Seven Bits Are useless

                txtmgtcnt.Text = objIECSerial.HexToDecimalConversion(strdata.Substring(6, 4));
                txtearthcnt.Text = objIECSerial.HexToDecimalConversion(strdata.Substring(10, 4));
                txtrevcnt.Text = objIECSerial.HexToDecimalConversion(strdata.Substring(14, 4));
                txtsinglewiercnt.Text = objIECSerial.HexToDecimalConversion(strdata.Substring(18, 4));
                txtNDcnt.Text = objIECSerial.HexToDecimalConversion(strdata.Substring(22, 4));
                txtcasetamper.Text = objIECSerial.HexToDecimalConversion(strdata.Substring(26, 4));
                txtDCmagnetcnt.Text = objIECSerial.HexToDecimalConversion(strdata.Substring(30, 4));
                txtResetcnt.Text = objIECSerial.HexToDecimalConversion(strdata.Substring(34, 4));
               
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }

        private void frmFraudStrcture_Load(object sender, EventArgs e)
        {
            ResetAll();
            stslblmsg.Text = "";    
        }

        private void ResetAll()
        {
            chkmagnet.Checked = false;
            chknewmgt.Checked = false;
            chkrestoremgt.Checked = false;
            chkearth.Checked = false;
            chknewearth.Checked = false;
            chkrestoreearth.Checked = false;
            chkreverse.Checked = false;
            chknewreverse.Checked = false;
            chkrestorereverse.Checked = false;
            chksingle.Checked = false;
            chknewsingle.Checked = false;
            chkrestoresingle.Checked = false;
            chkND.Checked = false;
            chknewND.Checked = false;
            chkrestoreND.Checked = false;
            chkcasetamper.Checked = false;
            chknewcasetamper.Checked = false;
            txtmgtcnt.Text = "";
            txtearthcnt.Text = "";
            txtrevcnt.Text = "";
            txtsinglewiercnt.Text = "";
            txtNDcnt.Text = "";
            txtcasetamper.Text = "";
            txtDCmagnetcnt.Text = "";
            txtResetcnt.Text = "";
        }

         
    }
}
