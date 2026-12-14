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
    public partial class frmReadNeutralCurrent : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        TextBox[] txtboxobject = new TextBox[] { };
        AppSettings objappSettings = new AppSettings();
        public frmReadNeutralCurrent()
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
               
                grpReadNeutralCurrent.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                //if (objLI.GetSelectedMeterType() == "3Phase-Sapphire" || objLI.GetSelectedMeterType() == "3Phase - Sapphire - S2")
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE || objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.ReadNeutralCurrentDataStracture.ReadNeutralCurrentOBIS, txtboxobject, "0", 1M, DLMSDataStracture.ReadNeutralCurrentDataStracture.ReadNeutralCurrentClassID, DLMSDataStracture.ReadNeutralCurrentDataStracture.ReadNeutralCurrentValueAttribute))
                    {
                        if (!objLI.ReadByteFromMeter(DLMSDataStracture.ReadNeutralCurrentDataStracture.ReadNeutralCurrentOBIS, txtboxobject, "0", 1M, DLMSDataStracture.EngineeringCommandDataStracture_3Phase.EngineeringCommand_3Phase_ClassID, DLMSDataStracture.ReadNeutralCurrentDataStracture.ReadNeutralCurrentValueAttribute)) return;
                    }
                }
                else
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationNeutralCurrentReadOBIS, txtboxobject, "0", 1M, DLMSDataStracture.CalibrationDataStracture.CalibrationNonPowerReadClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute))
                    {
                        if (!objLI.ReadByteFromMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationNeutralCurrentReadOBIS, txtboxobject, "0", 1M, DLMSDataStracture.CalibrationDataStracture.CalibrationNonPowerReadClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute)) return;
                    }
                }

                byte[] obis = DLMSDataStracture.CalibrationDataStracture.CalibrationNeutralCurrentReadOBIS;
                txtOBIS.Text = string.Join(".", obis.Select(b => b.ToString("X2")));
                
                txtattri.Text = Convert.ToString(DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute);
                txtClassid.Text = Convert.ToString(DLMSDataStracture.CalibrationDataStracture.CalibrationNonPowerReadClassID);

                DisplayNeutralCurrent(GlobalObjects.objSerialComm.ReceiveBuffer);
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
        private void DisplayNeutralCurrent(byte[] receivedData)
        {
            int RecevData = 0;
            if (GlobalObjects.objSerialComm.ReceiveBuffer[18] == 0x09)
            {
                if (GlobalObjects.objSerialComm.ReceiveBuffer[19] == 0x03)
                {
                    RecevData = (RecevData | (((int)GlobalObjects.objSerialComm.ReceiveBuffer[20]) << 16));
                    RecevData = (RecevData | (((int)GlobalObjects.objSerialComm.ReceiveBuffer[21]) << 8));
                    RecevData = (RecevData | (int)GlobalObjects.objSerialComm.ReceiveBuffer[22]);
                }
                else
                {
                    // RecevData = (RecevData | (((int)GlobalObjects.objSerialComm.ReceiveBuffer[20]) << 16));
                    RecevData = (RecevData | (((int)GlobalObjects.objSerialComm.ReceiveBuffer[20]) << 8));
                    RecevData = (RecevData | (int)GlobalObjects.objSerialComm.ReceiveBuffer[21]);
                }
                txtNeutral.Text = (Convert.ToDecimal(RecevData) / 1000M).ToString("0.000");
            }
            else
            {
                int nByteIndex = 18;
                string[] datavalue = DLMSDataStracture.DLMSDataFormator(GlobalObjects.objSerialComm.ReceiveBuffer, nByteIndex, false);
                if (datavalue == null) { return; }
                //if (objLI.GetSelectedMeterType() == "3Phase-Sapphire" || objLI.GetSelectedMeterType() == "3Phase - Sapphire - S2")
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE || objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.ReadNeutralCurrentDataStracture.ReadNeutralCurrentOBIS, txtboxobject, "0", 100M, DLMSDataStracture.EngineeringCommandDataStracture_3Phase.EngineeringCommand_3Phase_ClassID, DLMSDataStracture.EngineeringCommandDataStracture_3Phase.EngineeringCommand_3Phase_Attribute_Scalar)) { return; }
                }
                else
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CalibrationDataStracture.CalibrationNeutralCurrentReadOBIS, txtboxobject, "0", 100M, DLMSDataStracture.CalibrationDataStracture.CalibrationNonPowerReadClassID, DLMSDataStracture.CalibrationDataStracture.CalibrationValueAttribute_Scalar)) { return; }
                }
                txtNeutral.Text = ApplyScalarUnits(GlobalObjects.objSerialComm.ReceiveBuffer, datavalue[0]);

            }        
        }

        private string ApplyScalarUnits(byte[] Blockdata, string data)
        {

            int arraySize;
            int nByteIndex = 18;
            String strTemp = "";
            if (Blockdata[nByteIndex] == 0x01)
            {
                nByteIndex++;
                nByteIndex++;
                arraySize = Blockdata[nByteIndex++];
            }
            else
            {
                arraySize = Blockdata[nByteIndex++];
            }


            if (Blockdata[nByteIndex] == 0x02)
            {
                nByteIndex++;
                nByteIndex++;
                int bScale = Blockdata[nByteIndex++];
                nByteIndex++;
                if ((Blockdata[nByteIndex] >= 0x1B) && (Blockdata[nByteIndex] <= 0x20))
                {
                    bScale = (Byte)(bScale - 3);
                }

                if (bScale > 127)
                {
                    bScale = 255 - bScale + 1;
                    strTemp = "-" + bScale.ToString();
                }
                else
                {
                    strTemp = bScale.ToString();
                }
            }
            string formatedData = ServiceClass.ServiceInstance.AllignData(data, Convert.ToInt16(strTemp));
            return formatedData;

        }
    }
}
