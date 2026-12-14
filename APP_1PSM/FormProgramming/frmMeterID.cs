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
namespace App_1Phase.FormsInitialisation
{
    public partial class frmMeterID : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        AppSettings objappSettings = new AppSettings();

        public frmMeterID()
        {
            InitializeComponent();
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
                if (!chkPCBAID.Checked && !chkMeterID.Checked)
                {
                    MessageBox.Show("Select Atleast one Option to Write!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                grpMeterID.Enabled = false;
                Application.DoEvents();
                if (chkMeterID.Checked && !ValidateMeterID(txtBoxMeterID.Text)) { txtBoxMeterID.Focus(); return; }
                if (chkPCBAID.Checked && !ValidateMeterID(txtPCBAID.Text)) { txtPCBAID.Focus(); return; }
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (chkMeterID.Checked)
                {
                    if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH)
                    {
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.MeterIDDataStracture.MeterIDValueAttribute, DLMSDataStracture.MeterIDDataStracture.MeterIDOBIS, DLMSDataStracture.MeterIDDataStracture.MeterIDClassID, DLMSDataStracture.MeterIDDataStracture.MeterIDDataType, (byte)txtBoxMeterID.Text.Trim().Length, GetMeterIDByte(txtBoxMeterID.Text.Trim(), (byte)txtBoxMeterID.Text.Trim().Length), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                    }
                    else
                    {
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.MeterIDDataStracture.MeterIDValueAttribute, DLMSDataStracture.MeterIDDataStracture.MeterIDOBIS, DLMSDataStracture.MeterIDDataStracture.MeterIDClassID, DLMSDataStracture.MeterIDDataStracture.MeterIDDataType, DLMSDataStracture.MeterIDDataStracture.MeterIDDataLength, GetMeterIDByte(txtBoxMeterID.Text.Trim(), 16), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                    }
                }
                if (chkPCBAID.Checked)
                {
                    byte pcbaidlen = DLMSDataStracture.PCBAIDDataStracture.PCBAIDDataLength;
                    if (objappSettings.GetMeterMode() == 1) pcbaidlen = DLMSDataStracture.PCBAIDDataStracture.PCBAIDDataLength_E150DLMS;
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.PCBAIDDataStracture.PCBAIDValueAttribute, DLMSDataStracture.PCBAIDDataStracture.PCBAIDOBIS, DLMSDataStracture.PCBAIDDataStracture.PCBAIDClassID, DLMSDataStracture.PCBAIDDataStracture.PCBAIDDataType, pcbaidlen, GetMeterIDByte(txtPCBAID.Text.Trim(), pcbaidlen), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;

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
        public List<byte> GetMeterIDByte( string meterID , byte charLen)
        {
            List<byte> MeterID = new List<byte>();
            byte len = Convert.ToByte(meterID.Length);           
            foreach (char ch in meterID)
            {
               MeterID.Add(Convert.ToByte(ch));
            }
            while (MeterID.Count < charLen) MeterID.Add(Convert.ToByte(' '));
            return MeterID;
        }
        private bool ValidateMeterID(string meterID)
        {
             
            if (meterID.Trim().Length <= 0)
            {
                MessageBox.Show("ID Cann't be Blank", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }             
            
            if (!ServiceClass.ServiceInstance.ValidateRegEx(meterID, @"^([a-zA-Z0-9])"))
            {
                MessageBox.Show("Invalid ID ,  It Should Be only Alphanumeric !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            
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
                string MeterIDReadbuff ="";

                if (receivedData[startDataindx++] == 0x0A) //srtact
                {
                    int stractcount = 0;
                    int lengthodstruct = receivedData[startDataindx++];//length of stract
                    while (stractcount < lengthodstruct)
                    {
                        MeterIDReadbuff = receivedData[startDataindx++].ToString("X");
                        txtboxobject[0].Text = txtboxobject[0].Text + ((char)(Convert.ToInt32((MeterIDReadbuff), 16)));
                        stractcount++;
                    }
                 }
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
            if (objappSettings.GetMeterMode() == 1) txtPCBAID.MaxLength = DLMSDataStracture.PCBAIDDataStracture.PCBAIDDataLength_E150DLMS;
            else txtPCBAID.MaxLength = DLMSDataStracture.PCBAIDDataStracture.PCBAIDDataLength;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
