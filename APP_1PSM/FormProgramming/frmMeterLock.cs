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
    public partial class frmMeterLock : Form
    {
        LayerInterface objLI = new LayerInterface();
        IECLayerInterface objIECLI = new IECLayerInterface();

        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;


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

        
       
        private void btnMeterLockWrite(byte lockByte)
        {
            try
            {
                lbstatus.Text = "";
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                grpMeterLock.Enabled = false;
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.WriteDataToMeter(DLMSDataStracture.MeterSoftwareLockDataStracture.MeterSoftwareLockValueAttribute, DLMSDataStracture.MeterSoftwareLockDataStracture.MeterSoftwareLockOBIS, DLMSDataStracture.MeterSoftwareLockDataStracture.MeterSoftwareLockClassID, DLMSDataStracture.MeterSoftwareLockDataStracture.MeterSoftwareLockDataType, DLMSDataStracture.MeterSoftwareLockDataStracture.MeterSoftwareLockDataLength, GetMeterLockConfigByte(lockByte), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                objLI.DisplayStatusMsg("Parameters Write Succesfull !", false);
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

        private void DisplayMeterLock(byte[] receivedData)
        {
            try
            {
                int startDataindx = 18;
                string configByte = "";
                if (receivedData[startDataindx++] == 0x11) //srtact
                {
                    configByte = receivedData[startDataindx++].ToString("X");
                    if (configByte == "FF") { lbstatus.ForeColor = Color.Red; lbstatus.Text = "Status : Locked !"; }
                    else { lbstatus.ForeColor = Color.DarkGreen; lbstatus.Text = "Status : Un-Locked !"; }
 
                }
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }

        private List<byte> GetMeterLockConfigByte(byte lockByte)
        {
            List<byte> MeterLockConfigbyte = new List<byte>();
            MeterLockConfigbyte.Add(lockByte);           
            return MeterLockConfigbyte;
        }
 
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMtrLock_Click(object sender, EventArgs e)
        {
            btnMeterLockWrite(0xFF);
        }

        private void btnunlock_Click(object sender, EventArgs e)
        {
            btnMeterLockWrite(0x00);
        }

        private void btnstatus_Click(object sender, EventArgs e)
        {
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                grpMeterLock.Enabled = false;
                TextBox[] lstboxobject = new TextBox[] { };
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> displayPara = objdispara.GetDisplayParameterList();
                grpMeterLock.Enabled = false;
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.MeterSoftwareLockDataStracture.MeterSoftwareLockOBIS, lstboxobject, "0", 1M, DLMSDataStracture.MeterSoftwareLockDataStracture.MeterSoftwareLockClassID, DLMSDataStracture.MeterSoftwareLockDataStracture.MeterSoftwareLockValueAttribute)) { return; }
                DisplayMeterLock(GlobalObjects.objSerialComm.ReceiveBuffer);
                objLI.DisplayStatusMsg("Parameters Read Succesfull !", false);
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
 
      
    }
}
