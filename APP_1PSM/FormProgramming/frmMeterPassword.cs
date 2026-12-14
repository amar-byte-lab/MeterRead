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
using ManagedMath; 
namespace App_1Phase
{
    public partial class frmMeterPassword : Form
    {
        Class1 ManageObj = new Class1();
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        public frmMeterPassword()
        {
            InitializeComponent();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }        
        private void btnReadMeterPassword_Click(object sender, EventArgs e)
        {
            try
            {
                if (!chkLLSKey.Checked && !chkHLSKeyUS.Checked && !chkHLSKeyFU.Checked && !chkSecurityKey.Checked)
                {
                    MessageBox.Show("Select Atleast one Option to Read!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                grpPwd.Enabled = false;
                TextBox[] texboxobject = new TextBox[] {txtLLSKey };
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;

                if (chkLLSKey.Checked)
                {
                    txtLLSKey.Text = "";
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.LNAssociationDataStracture.LNAssociationOBIS_MR, texboxobject, "0", 1M, DLMSDataStracture.LNAssociationDataStracture.LNAssociationClassID, DLMSDataStracture.LNAssociationDataStracture.LNAssociationValueAttribute)) return;
                    texboxobject = new TextBox[] { txtLLSKey };
                    DisplayPassword(GlobalObjects.objSerialComm.ReceiveBuffer, texboxobject, "", 0);
                }
 
                if (chkHLSKeyUS.Checked)
                {
                    txtHLSKeyUS.Text = "";
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.LNAssociationDataStracture.LNAssociationOBIS_US, texboxobject, "0", 1M, DLMSDataStracture.LNAssociationDataStracture.LNAssociationClassID, DLMSDataStracture.LNAssociationDataStracture.LNAssociationValueAttribute)) return;
                    texboxobject = new TextBox[] { txtHLSKeyUS };
                    DisplayPassword(GlobalObjects.objSerialComm.ReceiveBuffer, texboxobject, "", 0);
                }
                if (chkHLSKeyFU.Checked)
                {
                    txtHLSKeyUS.Text = "";
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.LNAssociationDataStracture.LNAssociationOBIS_FU, texboxobject, "0", 1M, DLMSDataStracture.LNAssociationDataStracture.LNAssociationClassID, DLMSDataStracture.LNAssociationDataStracture.LNAssociationValueAttribute)) return;
                    texboxobject = new TextBox[] { txtHLSKeyFU };
                    DisplayPassword(GlobalObjects.objSerialComm.ReceiveBuffer, texboxobject, "", 0);
                }
                if (chkSecurityKey.Checked)
                {
                    //---US mode security setup OBIS used instead of Global key bcz it is generic OBIS for key's
                    txtHLSKeyUS.Text = "";
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.SecuritySetupDataStracture.SecuritySetupOBIS_US, texboxobject, "0", 1M, DLMSDataStracture.SecuritySetupDataStracture.SecuritySetupClassID, DLMSDataStracture.SecuritySetupDataStracture.SecuritySetupValueAttribute_Read)) return;
                    texboxobject = new TextBox[] { txtSecurityKey };
                    DisplayPassword(GlobalObjects.objSerialComm.ReceiveBuffer, texboxobject, "", 0);
                }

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
                grpPwd.Enabled = true;
            }
        }

        private bool ValidateMRUSMeterPassword()
        {
            string meterPassword = "";
            int passwordLen = 8;
             if (chkLLSKey.Checked) meterPassword = txtLLSKey.Text.Trim();
             else if (chkHLSKeyUS.Checked) { meterPassword = txtHLSKeyUS.Text.Trim(); passwordLen = 32; }
             else if (chkHLSKeyFU.Checked) { meterPassword = txtHLSKeyFU.Text.Trim(); passwordLen = 32; }
             else if (chkSecurityKey.Checked) { meterPassword = txtSecurityKey.Text.Trim(); passwordLen = 32; }
             else
             {
                 MessageBox.Show("Select Atleast one Option to Write!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                 return false;
             }
            if (meterPassword.Trim().Length < passwordLen)
            {
                MessageBox.Show("Please Enter Valid Meter Password !" + "\n" + "LLS --> 8 Byte and HLS/Security Key--> 16 Byte", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            if (chkSecurityKey.Checked)
            {
                if (txtMasterKey.Text.Trim().Length < passwordLen)
                {
                    MessageBox.Show("Please Enter Valid Master Key !" + "\n" + "Master Key must be 16 Byte", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    txtMasterKey.Focus();
                    return false;
                }
            }
            if (ServiceClass.ServiceInstance.ValidateRegEx(meterPassword, @"^([a-fA-F0-9]*$)") == false)
            {
                MessageBox.Show("Invalid meter password. Meter password Must contain Valid Hex Bytes Data Format", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            else
            {
                return true;
            }
        }

        private void btnWriteMeterPassword_Click(object sender, EventArgs e)
        {
            try
            {
                AppSettings objApps = new AppSettings();
                if (!ValidateMRUSMeterPassword()) return;
                if (!chkLLSKey.Checked && !chkHLSKeyUS.Checked && !chkHLSKeyFU.Checked && !chkSecurityKey.Checked)
                {
                    MessageBox.Show("Select Atleast one Option to Write!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                grpPwd.Enabled = false;
                Application.DoEvents();

                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;

               
                if (chkLLSKey.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.LNAssociationDataStracture.LNAssociationValueAttribute, DLMSDataStracture.LNAssociationDataStracture.LNAssociationOBIS_MR, DLMSDataStracture.LNAssociationDataStracture.LNAssociationClassID, DLMSDataStracture.LNAssociationDataStracture.LNAssociationDataType_LLS, DLMSDataStracture.LNAssociationDataStracture.LNAssociationDataLength_LLS, GetPasswordBytes(txtLLSKey), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                }
                if (chkHLSKeyUS.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.LNAssociationDataStracture.LNAssociationValueAttribute_Method, DLMSDataStracture.LNAssociationDataStracture.LNAssociationOBIS_US, DLMSDataStracture.LNAssociationDataStracture.LNAssociationClassID, DLMSDataStracture.LNAssociationDataStracture.LNAssociationDataType_HLS, DLMSDataStracture.LNAssociationDataStracture.LNAssociationDataLength_HLS, GetPasswordBytes(txtHLSKeyUS), DLMSDataStracture.DataStractureRequest.ActionRequest_Normal)) return;
                    objApps.SetHLSPWD(txtHLSKeyUS.Text);
                }
                if (chkHLSKeyFU.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.LNAssociationDataStracture.LNAssociationValueAttribute_Method, DLMSDataStracture.LNAssociationDataStracture.LNAssociationOBIS_FU, DLMSDataStracture.LNAssociationDataStracture.LNAssociationClassID, DLMSDataStracture.LNAssociationDataStracture.LNAssociationDataType_HLS, DLMSDataStracture.LNAssociationDataStracture.LNAssociationDataLength_HLS, GetPasswordBytes(txtHLSKeyFU), DLMSDataStracture.DataStractureRequest.ActionRequest_Normal)) return;
                    //objApps.SetHLSPWD(txtHLSKeyFU.Text);
                }
                if (chkSecurityKey.Checked)
                {
                    //---US mode security setup OBIS used instead of Global key bcz it is generic OBIS for key's
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.SecuritySetupDataStracture.SecuritySetupValueAttribute_Write, DLMSDataStracture.SecuritySetupDataStracture.SecuritySetupOBIS_US, DLMSDataStracture.SecuritySetupDataStracture.SecuritySetupClassID, DLMSDataStracture.SecuritySetupDataStracture.SecuritySetupDataType, DLMSDataStracture.SecuritySetupDataStracture.SecuritySetupDataLength, GetPasswordBytes(txtSecurityKey), DLMSDataStracture.DataStractureRequest.ActionRequest_Normal)) return;
                    //objApps.SetHLSPWD(txtHLSKeyUS.Text);
                }

                objLI.DisplayStatusMsg("Writting Successfull!", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpPwd.Enabled = true;
            }     
        }

        private List<byte> GetPasswordBytes(TextBox txtpwd)
        {
            string passwordstr = txtpwd.Text;
            string Masterkey= txtMasterKey.Text;
            string Securitykey =   txtSecurityKey.Text;
            byte[] MasterKeyArr = new byte[16];
            byte[] SecuritykeyArr = new byte[16];
            byte[] Wraptext = new byte[24];
            string KeyCipher=string.Empty;
            List<byte> pwdbyte = new List<byte>();
            int countlen = 0;
            while (countlen < passwordstr.Length)
            {
                pwdbyte.Add(Convert.ToByte(passwordstr.Substring(countlen, 2), 16));
                countlen += 2;
            }
                 int IndexLen = 0;
                 int Enckcount = 0;
                    while (IndexLen < Masterkey.Length)
                    {
                       MasterKeyArr[Enckcount++] = Convert.ToByte(Masterkey.Substring(IndexLen, 2), 16);
                        IndexLen += 2;
                    }
                  IndexLen = 0;
                  Enckcount = 0;
                  while (IndexLen < Securitykey.Length)
                    {
                       SecuritykeyArr[Enckcount++] = Convert.ToByte(Securitykey.Substring(IndexLen, 2), 16);
                        IndexLen += 2;
                    }
            if (chkSecurityKey.Checked)
            {
                ManageObj.p_securityAESWrap(MasterKeyArr, SecuritykeyArr, ref Wraptext);
                countlen = 0;
                pwdbyte = new List<byte>();
                pwdbyte.Add(0x02);
                pwdbyte.Add(0x02);
                pwdbyte.Add(0x16);
                pwdbyte.Add(0x00);
                pwdbyte.Add(0x09);
                pwdbyte.Add(0x18);
                while (countlen < Wraptext.Length)
                {
                    pwdbyte.Add(Wraptext[countlen++]);
                 
                }

            }
       
            return pwdbyte;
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
                    while (startDataindx < stractcount) txtboxobject[0].Text += (receivedData[startDataindx++]).ToString("X2");        
                 }
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }
        }       

        private void txtpwdUSMode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetterOrDigit(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtpwdFSMode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetterOrDigit(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtpwdHLSMode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetterOrDigit(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void frmMeterPassword_Load(object sender, EventArgs e)
        {
            lblMasterKey.Visible = false;
            txtMasterKey.Visible = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkHLSKey_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHLSKeyUS.Checked) btnReadMeterPassword.Enabled = false;
            else btnReadMeterPassword.Enabled = true;
        }

        private void chkLLSKey_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHLSKeyUS.Checked) btnReadMeterPassword.Enabled = false;
            else btnReadMeterPassword.Enabled = true;
        }

        private void chkSecurityKey_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSecurityKey.Checked)
            {
                lblMasterKey.Visible = true;
                txtMasterKey.Visible = true;
            }
            else
            {
                lblMasterKey.Visible = false;
                txtMasterKey.Visible = false;
            }
        }

        private void txtSecurityKey_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetterOrDigit(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtMasterKey_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetterOrDigit(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }
    }
}
