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
    public partial class frmBaudRate : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        public frmBaudRate()
        {
            InitializeComponent();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void btnWriteBaudRate_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbBaudRate.SelectedIndex < 0)
                {
                    MessageBox.Show("Select Atleast one Option to Write!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                grpBaud.Enabled = false;
                Application.DoEvents();               
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.WriteDataToMeter(DLMSDataStracture.IECHDLCSETUPDataStracture.IECHDLCSETUP_BaudRateValueAttribute, DLMSDataStracture.IECHDLCSETUPDataStracture.IECHDLCSETUPOBIS, DLMSDataStracture.IECHDLCSETUPDataStracture.IECHDLCSETUPClassID, DLMSDataStracture.IECHDLCSETUPDataStracture.BaudRate_DataType, DLMSDataStracture.IECHDLCSETUPDataStracture.BaudRate_DataLength, GetBaudBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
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
                grpBaud.Enabled = true;
            }     
        }

        private void btnReadBaudRate_Click(object sender, EventArgs e)
        {
            try
            {
                
                grpBaud.Enabled = false;
                TextBox[] texboxobject = new TextBox[] { };
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.IECHDLCSETUPDataStracture.IECHDLCSETUPOBIS, texboxobject, "0", 1M, DLMSDataStracture.IECHDLCSETUPDataStracture.IECHDLCSETUPClassID, DLMSDataStracture.IECHDLCSETUPDataStracture.IECHDLCSETUP_BaudRateValueAttribute)) return;
                DisplayBaudRate(GlobalObjects.objSerialComm.ReceiveBuffer);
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
                grpBaud.Enabled = true;
            }

        }
        private List<byte> GetBaudBytes()
        {
            List<byte> BaudRateIPbyte = new List<byte>();
            BaudRateIPbyte.Add((byte)cmbBaudRate.SelectedIndex);
            return BaudRateIPbyte;
        }

        private void DisplayBaudRate(byte[] receivedData)
        {
            if (receivedData[19] == 0x05) cmbBaudRate.Text = "9600";            
            else if (receivedData[19] == 0x06) cmbBaudRate.Text = "19200";
            else if (receivedData[19] == 0x07) cmbBaudRate.Text = "38400";
            else if (receivedData[19] == 0x08) cmbBaudRate.Text = "57600";
            else if (receivedData[19] == 0x09) cmbBaudRate.Text = "115200";
            else if (receivedData[19] == 0x0A) cmbBaudRate.Text = "230400";
            else if (receivedData[19] == 0x0B) cmbBaudRate.Text = "460800";
            else if (receivedData[19] == 0x0C) cmbBaudRate.Text = "921600";
            else { }          
     
        }

        private void frmBaudRate_Load(object sender, EventArgs e)
        {
            cmbBaudRate.SelectedIndex = 0;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
