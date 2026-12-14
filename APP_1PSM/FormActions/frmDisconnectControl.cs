using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using Utilities;
using ApplicationInterface;
namespace App_1Phase.FormActions
{
    public partial class frmDisconnectControl : Form
    {        
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        LayerInterface objLI = new LayerInterface();

        public frmDisconnectControl()
        {
            InitializeComponent();
        }

        private void frmDisconnectControl_Load(object sender, EventArgs e)
        {
            lblRelayStatus.Text = "";
            lblConMsg.Text = "";
             
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }      

        private List<byte> GetDisconnectControlBytes()
        {
            int integrationPeriod = Convert.ToInt32("00");
            List<byte> IPbyte = new List<byte>();
            IPbyte.Add(Convert.ToByte(integrationPeriod));          
            return IPbyte;
        }   
 
        private void DisplayDisconnectControl(byte[] receivedData)
        {
            if ((int)receivedData[19] == 0) { lblRelayStatus.ForeColor = Color.Red; lblRelayStatus.Text = "Relay State : Dis-connected"; }
            else if ((int)receivedData[19] == 1) { lblRelayStatus.ForeColor = Color.Green; lblRelayStatus.Text = "Relay State : Connected"; }
            else if ((int)receivedData[19] == 2) { lblRelayStatus.ForeColor = Color.Gold; lblRelayStatus.Text = "Relay State : Ready For Re-Connection"; }
            else { lblRelayStatus.ForeColor = Color.Black; lblRelayStatus.Text = "Relay State : Undefined State"; }
            lblRelayStatus.Left = (this.Width - lblRelayStatus.Width) / 2;

        }

        private void pbRelayStatus_Click(object sender, EventArgs e)
        {
            try
            {
                pgWait.Value = 0;
                grpDisconnectControl.Enabled = false;
                lblRelayStatus.Text = "";
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                Application.DoEvents();
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.ConnectControlDataStracture.ConnectControlOBIS, txtboxobject, "0", 1M, DLMSDataStracture.ConnectControlDataStracture.ConnectControlClassID, DLMSDataStracture.ConnectControlDataStracture.DisconnectControlControlStateValueAttribute)) { }// return;
                DisplayDisconnectControl(GlobalObjects.objSerialComm.ReceiveBuffer);
                objLI.DisplayStatusMsg("", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpDisconnectControl.Enabled = true;

            }
        }

        private void pbRelayConnect_Click(object sender, EventArgs e)
        {
              
            try
            {
                pgWait.Value = 0;
                pbRelayConnect.Enabled = false;
                grpDisconnectControl.Enabled = false;
                lblRelayStatus.Text = "";
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);          
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.WriteDataToMeter(DLMSDataStracture.ConnectControlDataStracture.ConnectControlValueAttribute, DLMSDataStracture.ConnectControlDataStracture.ConnectControlOBIS, DLMSDataStracture.ConnectControlDataStracture.ConnectControlClassID, DLMSDataStracture.ConnectControlDataStracture.ConnectControlDataType, DLMSDataStracture.ConnectControlDataStracture.ConnectControlDataLength, GetDisconnectControlBytes(), DLMSDataStracture.DataStractureRequest.ActionRequest_Normal)) { objLI.AssociationDisconnect(); return; }
                if (GlobalObjects.objSerialComm.ReceiveBuffer[17] == 0x01) { objLI.DisplayStatusMsg("Command Not Exicuted/Relay Already Connected", false); return; }
                else objLI.DisplayStatusMsg("Relay Connected", false);
 
                objLI.AssociationDisconnect();
                WaitActivation(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
               
                this.Cursor = Cursors.Default;
                grpDisconnectControl.Enabled = true;
                //objLI.DisplayStatusMsg("", false);
                pbRelayConnect.Enabled = true;
            }

        

        }
        private void WaitActivation(bool isConnect)
        {
            lblRelayStatus.ForeColor = Color.Green;
            int executeTime=100;
            int cycleTime = 0;
            while (cycleTime <= executeTime)
            {
                Application.DoEvents();
                if (isConnect) { objLI.DisplayStatusMsg("Connecting " + pgWait.Value.ToString() + " %...", false); }
                else {  objLI.DisplayStatusMsg("Dis-Connecting " + pgWait.Value.ToString() + " %...", false); }
                Application.DoEvents();
                pgWait.Value = (cycleTime * 100) / executeTime;
                Thread.Sleep(50);
                cycleTime += 1;
                
            }

            if (isConnect) { objLI.DisplayStatusMsg("Relay Connected", false); lblRelayStatus.Text = "Relay Connected"; }
            else { objLI.DisplayStatusMsg("Relay Dis-Connected", false); lblRelayStatus.Text = "Relay Dis-Connected"; }
            Application.DoEvents();
            Application.DoEvents();
        }
        private void pbRelayDisconnect_Click(object sender, EventArgs e)
        {              
            try
            {
                pgWait.Value = 0;
                grpDisconnectControl.Enabled = false;
                lblRelayStatus.Text = "";
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.WriteDataToMeter(DLMSDataStracture.ConnectControlDataStracture.DisconnectControlValueAttribute, DLMSDataStracture.ConnectControlDataStracture.ConnectControlOBIS, DLMSDataStracture.ConnectControlDataStracture.ConnectControlClassID, DLMSDataStracture.ConnectControlDataStracture.ConnectControlDataType, DLMSDataStracture.ConnectControlDataStracture.ConnectControlDataLength, GetDisconnectControlBytes(), DLMSDataStracture.DataStractureRequest.ActionRequest_Normal)) { objLI.AssociationDisconnect(); return; }
                if (GlobalObjects.objSerialComm.ReceiveBuffer[17] == 0x01) { objLI.DisplayStatusMsg("Command Not Exicuted/Relay Already Disconnected", false); return; }
                else objLI.DisplayStatusMsg("Relay Disconnected", false);
                
                objLI.AssociationDisconnect();
                WaitActivation(false);
              
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
               
                this.Cursor = Cursors.Default;
                grpDisconnectControl.Enabled = true;
              

            }
       

        }

       

    }
}
