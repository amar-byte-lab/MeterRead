using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Utilities;
using System.Threading;
using ApplicationInterface;
namespace APP_3Phase
{
    public partial class frmMeterID : Form
    {
        AppSettings objappSettings = new AppSettings();    
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;


        public frmMeterID()
        {
            InitializeComponent();
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE) txtBoxMeterID.MaxLength = 16;
            else txtBoxMeterID.MaxLength = 12;
        }

        
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void btnWriteMeterSerial_Click(object sender, EventArgs e)
        {
            try
            {
                int meterIDlen = txtBoxMeterID.MaxLength;
                int pcbaIDlen=13;               
                if (!chkPCBAID.Checked && !chkMeterID.Checked)
                {
                    MessageBox.Show("Select Atleast one Option to Write!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                grpMeterID.Enabled = false;
                Application.DoEvents();
                if (chkMeterID.Checked)
                {
                    if (!ValidateMeterID(txtBoxMeterID.Text, meterIDlen))
                    {
                        MessageBox.Show("Meter ID Length Should Be " + meterIDlen.ToString() + " Digit Alphanumeric Only !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        txtBoxMeterID.Focus();
                        return;
                    }
                }
                if (chkPCBAID.Checked) 
                {
                    if (!ValidateMeterID(txtPCBAID.Text, pcbaIDlen))
                    {
                        MessageBox.Show("PCBA ID Length Should Be " + pcbaIDlen.ToString() + " Digit Alphanumeric Only !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        txtPCBAID.Focus();
                        return;
                    }
                }
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (chkMeterID.Checked)
                {
                    if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
                    {
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.MeterIDDataStracture.MeterIDValueAttribute, DLMSDataStracture.MeterIDDataStracture.MeterIDOBIS, DLMSDataStracture.MeterIDDataStracture.MeterIDClassID, DLMSDataStracture.MeterIDDataStracture.MeterIDDataType, (byte)txtBoxMeterID.Text.Trim().Length, GetMeterIDByte(txtBoxMeterID.Text.Trim(), meterIDlen), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                    }
                    else
                    {
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.MeterIDDataStracture.MeterIDValueAttribute, DLMSDataStracture.MeterIDDataStracture.MeterIDOBIS, DLMSDataStracture.MeterIDDataStracture.MeterIDClassID, DLMSDataStracture.MeterIDDataStracture.MeterIDDataType, (byte)txtBoxMeterID.Text.Trim().Length, GetMeterIDByte(txtBoxMeterID.Text.Trim(), meterIDlen), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;

                    }
                }
                if (chkPCBAID.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.PCBAIDDataStracture.PCBAIDValueAttribute, DLMSDataStracture.PCBAIDDataStracture.PCBAIDOBIS, DLMSDataStracture.PCBAIDDataStracture.PCBAIDClassID, DLMSDataStracture.PCBAIDDataStracture.PCBAIDDataType, DLMSDataStracture.PCBAIDDataStracture.PCBAIDDataLength, GetMeterIDByte(txtPCBAID.Text.Trim(), pcbaIDlen), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;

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
                grpMeterID.Enabled = true;
            }     
        }
        public List<byte> GetMeterIDByte( string meterID , int charLen)
        {
            List<byte> MeterID = new List<byte>();
            byte len = Convert.ToByte(meterID.Length);           
            foreach (char ch in meterID)
            {
               MeterID.Add(Convert.ToByte(ch));
            }
            //while (MeterID.Count < charLen) MeterID.Add(Convert.ToByte(' '));
            return MeterID;
        }
        private bool ValidateMeterID(string meterID, int len)
        {
            //if (meterID.Trim().Length != len) return false;
            if (!ServiceClass.ServiceInstance.ValidateRegEx(meterID, @"^([a-zA-Z0-9])")) return false;
            return true;            
        }

        private void btnReadMeterID_Click(object sender, EventArgs e)
        {
            try
            {
                txtBoxMeterID.Text = "";
                txtPCBAID.Text = "";
                if (!chkPCBAID.Checked && !chkMeterID.Checked)
                {
                    MessageBox.Show("Select Atleast one Option to Read!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                grpMeterID.Enabled = false;               
                TextBox[] texboxobject = new TextBox[] { txtBoxMeterID};
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (chkMeterID.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.MeterIDDataStracture.MeterIDOBIS, texboxobject, "0", 1M, DLMSDataStracture.MeterIDDataStracture.MeterIDClassID, DLMSDataStracture.MeterIDDataStracture.MeterIDValueAttribute)) return;
                    DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, texboxobject, "0", 1M);
                }
                if (chkPCBAID.Checked)
                {
                    texboxobject = new TextBox[] { txtPCBAID };
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.PCBAIDDataStracture.PCBAIDOBIS, texboxobject, "0", 1M, DLMSDataStracture.PCBAIDDataStracture.PCBAIDClassID, DLMSDataStracture.PCBAIDDataStracture.PCBAIDValueAttribute)) return;
                    DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, texboxobject, "0", 1M);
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
                grpMeterID.Enabled = true;
            }

        }

        private void DisplayDatainControl(byte[] receivedData, TextBox[] txtboxobject, string displayFormat, decimal emf)
        {
            try
            {
                int startDataindx = 18;               
                string[] datavalue = DLMSDataStracture.DLMSDataFormator(receivedData, startDataindx, true);
                if (datavalue.Length >= 2) txtboxobject[0].Text = datavalue[0];
               
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }
        }

        private void frmMeterID_Load(object sender, EventArgs e)
        {
            chkMeterID.Checked = true;
            chkPCBAID.Checked = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void grpMeterID_Enter(object sender, EventArgs e)
        {

        }      
 
    }
}
