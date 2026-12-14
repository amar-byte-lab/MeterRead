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
namespace APP_3Phase
{
    public partial class frmCalibrationMethods : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;      
        public frmCalibrationMethods()
        {
            InitializeComponent();
        }

        private void frmCalibrationMethods_Load(object sender, EventArgs e)
        {

        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void btnCalRead_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
                grpCalibrationMethod.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.CalibrationStractureDataStracture.CalibrationStractureOBIS, txtboxobject, "0", 1M, DLMSDataStracture.CalibrationStractureDataStracture.CalibrationStractureClassID, DLMSDataStracture.CalibrationStractureDataStracture.CalibrationStractureValueAttribute)) return;
                DisplayCalibrationMethod(GlobalObjects.objSerialComm.ReceiveBuffer);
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
                grpCalibrationMethod.Enabled = true;
            }
        }

        private void DisplayCalibrationMethod(byte[] receivedData)
        {
            if (receivedData[19] == 0x00) rdErrorMethod.Checked = true;
            else rdPowerMethod.Checked = true;
             
        }
        private void btnCalWrite_Click(object sender, EventArgs e)
        {
            try
            {
                grpCalibrationMethod.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationStractureDataStracture.CalibrationStractureValueAttribute, DLMSDataStracture.CalibrationStractureDataStracture.CalibrationStractureOBIS, DLMSDataStracture.CalibrationStractureDataStracture.CalibrationStractureClassID, DLMSDataStracture.CalibrationStractureDataStracture.CalibrationStractureDataType, DLMSDataStracture.CalibrationStractureDataStracture.CalibrationStractureDataLength, GetCalibrationMethodBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;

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
                grpCalibrationMethod.Enabled = true;
            }   
        }

         private List<byte> GetCalibrationMethodBytes()
        {
            List<byte> CalibrationMethodbyte = new List<byte>();
            if (rdErrorMethod.Checked) CalibrationMethodbyte.Add(0x01);
            else CalibrationMethodbyte.Add(0x00);
            return CalibrationMethodbyte;
        }

         private void btnClose_Click(object sender, EventArgs e)
         {
             this.Close();
         }
    }
}
