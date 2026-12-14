using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ApplicationInterface;
using SerialCommunication;
using Utilities;

namespace App_1Phase.Others
{
    public partial class frmbootenabler : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        AppSettings objappSettings = new AppSettings();
        SerialComm objserial = new SerialComm();
        LayerInterface objLI = new LayerInterface();

        public frmbootenabler()
        {
            InitializeComponent();
        }

        private void frmbootenabler_Load(object sender, EventArgs e)
        {

        }

        private void btnenable_Click(object sender, EventArgs e)
        {
            try
            {
                gpbootenable.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
               // if (!objLI.WriteDataToMeter(DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKValueAttribute, DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKOBIS, DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKClassID, DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKDataType, DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKDataLength, GetMeterLockBytes((byte)LOCKUNLOCK.UNLOCK), DLMSDataStracture.DataStractureRequest.SetRequest_Normal))
                if (!objLI.WriteDataToMeter(DLMSDataStracture.BootModeEnableDataStracture.BootModeEnableAttribute, DLMSDataStracture.BootModeEnableDataStracture.BootModeEnableOBIS, DLMSDataStracture.BootModeEnableDataStracture.BootModeEnableClassID, DLMSDataStracture.BootModeEnableDataStracture.BootModeEnableDataType, 0, (new byte[] { 0xFF }).ToList(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;

                objLI.DisplayStatusMsg("Configuration Writting Successfully !", false);

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                gpbootenable.Enabled = true;
            }
        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
    }
}
