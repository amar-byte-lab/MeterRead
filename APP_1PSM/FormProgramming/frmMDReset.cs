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
    public partial class frmMDReset : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        AppSettings objappSettings = new AppSettings(); 
        public frmMDReset()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMDResets_Click(object sender, EventArgs e)
        {
            try
            {
                List<byte> ResetBytes = new List<byte> { 0x00 };
               
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                Application.DoEvents();
                grpMDReset.Enabled = false;
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                objLI.DisplayStatusMsg("Billing Reseting...", false);
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH || objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
                {
                    ResetBytes = new List<byte> { 0x00, 0x01 };
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.ResetDataStracture.ResetValueAttribute, DLMSDataStracture.ResetDataStracture.MDResetsOBIS_Falcon, DLMSDataStracture.ResetDataStracture.ResetClassID, DLMSDataStracture.ResetDataStracture.ResetDataType_Falcon2, DLMSDataStracture.ResetDataStracture.ResetDataLength_Falcon2, ResetBytes, DLMSDataStracture.DataStractureRequest.ActionRequest_Normal)) return;
                }
                else
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.ResetDataStracture.ResetValueAttribute, DLMSDataStracture.ResetDataStracture.MDResetsOBIS, DLMSDataStracture.ResetDataStracture.ResetClassID, DLMSDataStracture.ResetDataStracture.ResetDataType, DLMSDataStracture.ResetDataStracture.ResetDataLength, ResetBytes, DLMSDataStracture.DataStractureRequest.ActionRequest_Normal)) return;
                }
                objLI.DisplayStatusMsg("Billing Reset Succesfully !", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpMDReset.Enabled = true;
            }
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

       
    }
}
