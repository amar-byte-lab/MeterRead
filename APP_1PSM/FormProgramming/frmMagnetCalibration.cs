using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using SerialCommunication;
using Utilities;
using ApplicationInterface;
namespace App_1Phase
{
    public partial class frmMagnetCalibration : Form
    {
        CalibrationConstants_1Phase objcalconstant = new CalibrationConstants_1Phase();
        frmErrDeatils objErrDetails = new frmErrDeatils();
        IECSerialComm objSerialComm = new IECSerialComm();

        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;

        public frmMagnetCalibration()
        {
            InitializeComponent();
        }

        private void frmMagnetCalibration_Load(object sender, EventArgs e)
        {

        }

        private void btncalibrate_Click(object sender, EventArgs e)
        {
              
            try
            {               
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                Application.DoEvents();
                grpMgtcali.Enabled = false;
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;  
                objLI.DisplayStatusMsg("Calibrating Magnet...", false);
                if (!objLI.WriteDataToMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute, DLMSDataStracture.CalibrationDataStracture.CalibrationOBIS, DLMSDataStracture.CalibrationDataStracture.CalibrationClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationDataType, DLMSDataStracture.CalibrationDataStracture.CalibrationDataLength, App_1Phase.FormsInitialisation.frmCalibrationDetails.GetCaliBytes(null, 0x06, DLMSDataStracture.CalibrationDataStracture.CalibrationFactorIentifier_Magnet), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                objLI.DisplayStatusMsg("Meter Calibrated Succesfully !", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpMgtcali.Enabled = true;
            }
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
         
    }
}
