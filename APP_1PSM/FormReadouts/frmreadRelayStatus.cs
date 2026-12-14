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
    public partial class frmreadRelayStatus : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        TextBox[] txtboxobject = new TextBox[] { };
        public frmreadRelayStatus()
        {
            InitializeComponent();
        }

        private void frmReadNeutralCurrent_Load(object sender, EventArgs e)
        {
            lblRelayStatus.Text = "";
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void btnNeutralRead_Click(object sender, EventArgs e)
        {
            try
            {
                txtobis.Text = "";
                txtattr.Text = "";
                txtclassid.Text = " ";

                lblRelayStatus.Text = "";
                grpReadNeutralCurrent.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                byte[] obis = DLMSDataStracture.ConnectControlDataStracture.ConnectControlOBIS;
                txtobis.Text = string.Join(".", obis.Select(b => b.ToString("X2")));
                txtattr.Text =Convert.ToString( DLMSDataStracture.ConnectControlDataStracture.DisconnectControlControlStateValueAttribute);
                txtclassid.Text =Convert.ToString( DLMSDataStracture.ConnectControlDataStracture.ConnectControlClassID);

                if (!objLI.ReadByteFromMeter(DLMSDataStracture.ConnectControlDataStracture.ConnectControlOBIS, txtboxobject, "0", 1M, DLMSDataStracture.ConnectControlDataStracture.ConnectControlClassID, DLMSDataStracture.ConnectControlDataStracture.DisconnectControlControlStateValueAttribute)) { }// return;
                DisplayDisconnectControl(GlobalObjects.objSerialComm.ReceiveBuffer);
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
                grpReadNeutralCurrent.Enabled = true;
            }
        }
        private void DisplayDisconnectControl(byte[] receivedData)
        {
            if ((int)receivedData[19] == 0) { lblRelayStatus.ForeColor = Color.Red; lblRelayStatus.Text = "Relay State : Dis-connected"; }
            else if ((int)receivedData[19] == 1) { lblRelayStatus.ForeColor = Color.Green; lblRelayStatus.Text = "Relay State : Connected"; }
            else if ((int)receivedData[19] == 2) { lblRelayStatus.ForeColor = Color.Gold; lblRelayStatus.Text = "Relay State : Ready For Re-Connection"; }
            else { lblRelayStatus.ForeColor = Color.Black; lblRelayStatus.Text = "Relay State : Undefined State"; }
            lblRelayStatus.Left = (this.Width - lblRelayStatus.Width) / 2;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
