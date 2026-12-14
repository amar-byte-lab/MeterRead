using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ApplicationInterface;
using Utilities;

namespace APP_3Phase
{
    public partial class frmNominalVoltage : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;

        public frmNominalVoltage()
        {
            InitializeComponent();
        }

        private void frmNominalVoltage_Load(object sender, EventArgs e)
        {
            cmbnomvoltage.SelectedIndex = 0;
        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void DisplayNeutralCurrent(byte[] receivedData)
        {
            if(receivedData[20] == 0xF0)
                cmbnomvoltage.SelectedIndex = 1;
             else if (receivedData[20] == 0xE6)
                cmbnomvoltage.SelectedIndex = 0;
            else
            {

                MessageBox.Show("Invalid Value", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
             }

           

        }

        private void btnread_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                gpnominalvoltage.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.ReferenceVoltageDataStracture.ReferenceVoltageOBIS, txtboxobject, "0", 1M, DLMSDataStracture.ReferenceVoltageDataStracture.RefVoltageClassID, DLMSDataStracture.ReferenceVoltageDataStracture.ReadRefVoltageValueAttribute)) return;
                DisplayNeutralCurrent(GlobalObjects.objSerialComm.ReceiveBuffer);
                objLI.DisplayStatusMsg("Reading Successfully!", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                gpnominalvoltage.Enabled = true;
            }
        }

        private void btnwrite_Click(object sender, EventArgs e)
        {
            byte value = byte.Parse(cmbnomvoltage.Text);

            try
            {
                gpnominalvoltage.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.WriteDataToMeter(DLMSDataStracture.ReferenceVoltageDataStracture.ReadRefVoltageValueAttribute, DLMSDataStracture.ReferenceVoltageDataStracture.ReferenceVoltageOBIS, DLMSDataStracture.ReferenceVoltageDataStracture.RefVoltageClassID, DLMSDataStracture.ReferenceVoltageDataStracture.ReferenceVoltageDataType, DLMSDataStracture.ReferenceVoltageDataStracture.ReferenceVoltageDataLength, RefVoltageByte(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                objLI.DisplayStatusMsg("Parameter written Successfully!", false);
            }
            catch (System.Exception)
            {
            	
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                gpnominalvoltage.Enabled = true;
            }
        }
        public List<byte> RefVoltageByte()
        {
            List<byte> RefVolbyte = new List<byte>();
            RefVolbyte.Add(byte.Parse(cmbnomvoltage.Text));
            return RefVolbyte;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
