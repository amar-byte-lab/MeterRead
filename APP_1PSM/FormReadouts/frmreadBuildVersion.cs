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
    public partial class frmreadBuildVersion : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        TextBox[] txtboxobject = new TextBox[] { };
        public frmreadBuildVersion()
        {
            InitializeComponent();
        }

        private void frmReadNeutralCurrent_Load(object sender, EventArgs e)
        {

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
                AppSettings objappSettings = new AppSettings(); 
                txtBuildVersion.Text = "";
                grpReadNeutralCurrent.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                byte[] buildversionOBIS = DLMSDataStracture.BuildVersionDataStracture.BuildVersionOBIS;
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE) buildversionOBIS = DLMSDataStracture.ReadMeterInfoDataStracture.ReadMeterInfoOBIS_3PHDLMS;
                if (!objLI.ReadByteFromMeter(buildversionOBIS, txtboxobject, "0", 1M, DLMSDataStracture.BuildVersionDataStracture.BuildVersionClassID, DLMSDataStracture.BuildVersionDataStracture.BuildVersionValueAttribute)) return;
                DisplayBuildVersion(GlobalObjects.objSerialComm.ReceiveBuffer);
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
        private void DisplayBuildVersion(byte[] receivedData)
        {
            int nByteIndex = 18;
            string[] datavalue = DLMSDataStracture.DLMSDataFormator(GlobalObjects.objSerialComm.ReceiveBuffer, nByteIndex, true);
            if (datavalue == null) { return; }
            txtBuildVersion.Text = datavalue[0];
        }
    }
}
