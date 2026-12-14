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
    public partial class frmMeterLock : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;

        enum LOCKUNLOCK {
            UNLOCK = 0x00,
            LOCK = 0x01,
        }

        public frmMeterLock()
        {
            InitializeComponent();
        }

        private void frmMeterLock_Load(object sender, EventArgs e)
        {

        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void btnMtrLock_Click(object sender, EventArgs e)
        {
            try
            {
                lbstatus.ForeColor = Color.Black;
                lbstatus.Text = "";
                Application.DoEvents();
                grpMeterLock.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                if (!objLI.ConnectToMeter())
                {
                    
                    return;
                }
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.WriteDataToMeter(DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKValueAttribute, DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKOBIS, DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKClassID, DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKDataType, DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKDataLength, GetMeterLockBytes((byte)LOCKUNLOCK.LOCK), DLMSDataStracture.DataStractureRequest.SetRequest_Normal))
                {
                     
                    return;
                }

                objLI.DisplayStatusMsg("writing Successfully!", false);
                
            }
            catch (Exception ex)
            {
                
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpMeterLock.Enabled = true;
            }   
        }

        private List<byte> GetMeterLockBytes(byte bstatus)
        {
            List<byte> MeterLockbyte = new List<byte>();
            MeterLockbyte.Add(bstatus);
            return MeterLockbyte;
        }

        private void grpMeterLock_Enter(object sender, EventArgs e)
        {

        }

        private void btnunlock_Click(object sender, EventArgs e)
        {
            try
            {
                lbstatus.ForeColor = Color.Black;
                lbstatus.Text = "";
                Application.DoEvents();
                grpMeterLock.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                if (!objLI.ConnectToMeter())
                {
                    
                    return;
                }
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.WriteDataToMeter(DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKValueAttribute, DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKOBIS, DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKClassID, DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKDataType, DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKDataLength, GetMeterLockBytes((byte)LOCKUNLOCK.UNLOCK), DLMSDataStracture.DataStractureRequest.SetRequest_Normal))
                {
                   
                    return;
                }

                
                objLI.DisplayStatusMsg("Writing Successfully!", false);
                

            }
            catch (Exception ex)
            {
                
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpMeterLock.Enabled = true;
            }   
        }

        private void Displaystatus(string data)
        {
            if (data == "0")
            {
                lbstatus.Text = "Status : Un-Locked";
                lbstatus.ForeColor = Color.DarkGreen;
            }
            else if(data == "1")
            {
                lbstatus.Text = "Status : Locked";
                lbstatus.ForeColor = Color.Red;
            }
            else
            {
                lbstatus.Text = "Status : Invalid";
                lbstatus.ForeColor = Color.Black;
            }
        }

        private void btnstatus_Click(object sender, EventArgs e)
        {
            try
            {
                lbstatus.ForeColor = Color.Black;
                lbstatus.Text = "";
                Application.DoEvents();
                grpMeterLock.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                if (!objLI.ConnectToMeter())
                {
                    
                    return;
                }
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKOBIS, null, "0", 0, DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKClassID, DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKValueAttribute))// (DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKValueAttribute, DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKOBIS, DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKClassID, DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKDataType, DLMSDataStracture.MeterLOCKDataStracture.MeterLOCKDataLength, GetMeterLockBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                {
                   
                    return;
                }
                string[] data = DLMSDataStracture.DLMSDataFormator(GlobalObjects.objSerialComm.ReceiveBuffer, 18, false);
                Displaystatus(data[0]);
                objLI.DisplayStatusMsg("Read Successfully!", false);

            }
            catch (Exception ex)
            {
                lbstatus.ForeColor = Color.Red;
                
                Application.DoEvents();
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpMeterLock.Enabled = true;
            }   
        }
    }
}
