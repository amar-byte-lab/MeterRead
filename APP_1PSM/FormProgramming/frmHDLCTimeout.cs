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
    public partial class frmHDLCTimeout : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        public frmHDLCTimeout()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void btnReadHDLC_Click(object sender, EventArgs e)
        {
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                if (!chkInterFrametimeout.Checked && !chkInactivityTimeout.Checked && !chkLLSKey.Checked)
                {
                    MessageBox.Show("Select Atleast one Option Except HLS Key to Read!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
               
                grphdlcTimeout.Enabled = false;
               
                objLI.DisplayStatusMsg("", false);
                TextBox[] txtboxobject = new TextBox[] { };
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (chkInterFrametimeout.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTOBIS, txtboxobject, "0", 1M, DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTClassID, DLMSDataStracture.HDLCTIMEOUTDataStracture.InterFrameTIMEOUTValueAttribute)) return;
                    DisplayInterFrameTimeOut(GlobalObjects.objSerialComm.ReceiveBuffer);
                }
                if (chkInactivityTimeout.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTOBIS, txtboxobject, "0", 1M, DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTClassID, DLMSDataStracture.HDLCTIMEOUTDataStracture.InActivityTIMEOUTValueAttribute)) return;
                    DisplayInActivityTimeOut(GlobalObjects.objSerialComm.ReceiveBuffer);
                }
                TextBox[] texboxobject = new TextBox[] { txtLLSKey };
                if (chkLLSKey.Checked)
                {
                    txtLLSKey.Text = "";
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.LLSKeyDataStracture.LLSKeyOBIS, texboxobject, "0", 1M, DLMSDataStracture.LLSKeyDataStracture.LLSKeyClassID, DLMSDataStracture.LLSKeyDataStracture.LLSKeyValueAttribute)) return;
                    texboxobject = new TextBox[] { txtLLSKey };
                    DisplayPassword(GlobalObjects.objSerialComm.ReceiveBuffer, texboxobject, "", 0);
                }

                //if (chkHLSKey.Checked)
                //{
                //    txtHLSKey.Text = "";
                //    if (!objLI.ReadByteFromMeter(DLMSDataStracture.HLSKeyDataStracture.HLSKeyOBIS, texboxobject, "0", 1M, DLMSDataStracture.HLSKeyDataStracture.HLSKeyClassID, DLMSDataStracture.HLSKeyDataStracture.HLSKeyValueAttribute_Read)) return;
                //    texboxobject = new TextBox[] { txtHLSKey };
                //    DisplayPassword(GlobalObjects.objSerialComm.ReceiveBuffer, texboxobject, "", 0);
                //}
                objLI.DisplayStatusMsg("Configuration Read Successfully !", false);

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
                grphdlcTimeout.Enabled = true;
            }
        }

        private void DisplayInterFrameTimeOut(byte[] receivedData)
        {

            int compValue = 0;

            compValue = (compValue | (int)receivedData[19]) << 8;
            compValue = (compValue | (int)receivedData[20]);

            txtInterFrameTimeout.Text = Convert.ToString(compValue);

        }
        private void DisplayInActivityTimeOut(byte[] receivedData)
        {

            int compValue = 0;

            compValue = (compValue | (int)receivedData[19]) << 8;
            compValue = (compValue | (int)receivedData[20]);

            txtInactivityTimeout.Text = Convert.ToString(compValue/1000);

        }
        private void DisplayPassword(byte[] receivedData, TextBox[] txtboxobject, string displayFormat, decimal emf)
        {
            try
            {
                int startDataindx = 18;
                if (receivedData[startDataindx] == 0x0A || receivedData[startDataindx] == 0x09) //srtact
                {
                    startDataindx++;
                    int lengthodstruct = receivedData[startDataindx++];//length of stract
                    int stractcount = startDataindx + lengthodstruct;
                    while (startDataindx < stractcount) txtboxobject[0].Text += Convert.ToChar(receivedData[startDataindx++]).ToString();
                }
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }
        }     
        private void btnWriteHDLC_Click(object sender, EventArgs e)
        {
            if (!chkInterFrametimeout.Checked && !chkInactivityTimeout.Checked && !chkLLSKey.Checked && !chkHLSKey.Checked)
            {
                MessageBox.Show("Select Atleast one Option to Write!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!IsValidHDLCTIMEOUT())
            {
                MessageBox.Show("Invalid Input, Please Provide the correct Value within Range!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (chkLLSKey.Checked) if (!ValidateMRUSMeterPassword(txtLLSKey, DLMSDataStracture.LLSKeyDataStracture.LLSKeyDataLength)) { txtLLSKey.Focus(); return; }
            if (chkHLSKey.Checked) if (!ValidateMRUSMeterPassword(txtHLSKey, DLMSDataStracture.HLSKeyDataStracture.HLSKeyDataLength)) { txtHLSKey.Focus(); return; }
               
            try
            {
                 AppSettings objApps = new AppSettings();
                grphdlcTimeout.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                TextBox[] txtboxobject = new TextBox[] { };
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (chkInterFrametimeout.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.HDLCTIMEOUTDataStracture.InterFrameTIMEOUTValueAttribute, DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTOBIS, DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTClassID, DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTDataType, DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTDataLength, GetInterFrameTimeoutBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                if (chkInactivityTimeout.Checked)
                {
                     if (!objLI.WriteDataToMeter(DLMSDataStracture.HDLCTIMEOUTDataStracture.InActivityTIMEOUTValueAttribute, DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTOBIS, DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTClassID, DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTDataType, DLMSDataStracture.HDLCTIMEOUTDataStracture.HDLCTIMEOUTDataLength, GetInActivityTimeoutBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                 }
                if (chkLLSKey.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.LLSKeyDataStracture.LLSKeyValueAttribute, DLMSDataStracture.LLSKeyDataStracture.LLSKeyOBIS, DLMSDataStracture.LLSKeyDataStracture.LLSKeyClassID, DLMSDataStracture.LLSKeyDataStracture.LLSKeyDataType, DLMSDataStracture.LLSKeyDataStracture.LLSKeyDataLength, GetPasswordBytes(txtLLSKey), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                if (chkHLSKey.Checked)
                {
                    if (!objLI.WriteMethodToMeter(DLMSDataStracture.HLSKeyDataStracture.HLSKeyValueAttribute_Write, DLMSDataStracture.HLSKeyDataStracture.HLSKeyOBIS, DLMSDataStracture.HLSKeyDataStracture.HLSKeyClassID, DLMSDataStracture.HLSKeyDataStracture.HLSKeyDataType, DLMSDataStracture.HLSKeyDataStracture.HLSKeyDataLength, GetPasswordBytes(txtHLSKey), DLMSDataStracture.DataStractureRequest.ActionRequest_Normal,DLMSDataStracture.DataStractureAccessSelector.Range_descriptor)) return;
                    objApps.SetHLSPWD(txtHLSKey.Text);                }
                    objLI.DisplayStatusMsg("Configuration Writting Successfully !", false);
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grphdlcTimeout.Enabled = true;
            }
        }

        private bool ValidateMRUSMeterPassword(TextBox textpass,byte passLen)
        {
                string meterPassword = textpass.Text;            
                if (meterPassword.Trim().Length < passLen)
                {
                    MessageBox.Show("Meter Password Should be " + (int)passLen + " Digit Numeric only !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }

                if (ServiceClass.ServiceInstance.ValidateRegEx(meterPassword, @"^([0-9])") == false)
                {
                    MessageBox.Show("Invalid meter password. Please Eneter Mater Password As Numeric only !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
             
               return true;
             
        }

        private List<byte> GetPasswordBytes(TextBox txtpwd)
        {
            string passwordstr = txtpwd.Text;
            List<byte> pwdbyte = new List<byte>();
            foreach (char ch in passwordstr)
            {
                pwdbyte.Add(Convert.ToByte(ch));
            }
            return pwdbyte;
        }
        private List<byte> GetInterFrameTimeoutBytes()
        {
            int integrationPeriod = Convert.ToInt32(txtInterFrameTimeout.Text);
            List<byte> IPbyte = new List<byte>();
            IPbyte.Add(Convert.ToByte((integrationPeriod & 0xFF00) >> 8));
            IPbyte.Add(Convert.ToByte(integrationPeriod & 0x00FF));
            return IPbyte;
        }
        private List<byte> GetInActivityTimeoutBytes()
        {
            int integrationPeriod = Convert.ToInt32(txtInactivityTimeout.Text) * 1000;// Send in ms
            List<byte> IPbyte = new List<byte>();
            IPbyte.Add(Convert.ToByte((integrationPeriod & 0xFF00) >> 8));
            IPbyte.Add(Convert.ToByte(integrationPeriod & 0x00FF));
            return IPbyte;
        }

        private bool IsValidHDLCTIMEOUT()
        {

            int objint;
            if (chkInterFrametimeout.Checked)
            {
                if (!int.TryParse(txtInterFrameTimeout.Text, out objint)) return false;
                int InterFrameTimeout = Convert.ToInt32(txtInterFrameTimeout.Text);   

                if (InterFrameTimeout < 50 || InterFrameTimeout > 900) return false;
            }
            if (chkInactivityTimeout.Checked)
            {
                int InactivityTimeout = Convert.ToInt32(txtInactivityTimeout.Text);
                if (!int.TryParse(txtInactivityTimeout.Text, out objint)) return false;
                if (InactivityTimeout < 10 || InactivityTimeout > 60) return false;
            }
           
            return true;

        }

        private void txtInterFrameTimeout_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtInactivityTimeout_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void txtLLSKey_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtHLSKey_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }
    }
}
