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
namespace App_1Phase
{
    public partial class MiscellaneousProgrammability : Form
    {
        AppSettings objappSettings = new AppSettings();
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;

        public MiscellaneousProgrammability()
        {
            InitializeComponent();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void TreeViewExplorer_AfterSelect(object sender, TreeViewEventArgs e)
        {
            this.tabControlWriteCommand.SelectedTab = tabControlWriteCommand.TabPages[TreeViewExplorer.SelectedNode.Index];
        }

        private void FrmFieldProgrammability_Load(object sender, EventArgs e)
        {
            //MyCrypro objCrypto = new MyCrypro();
            //List<bool[]> permissionBitArrayList = objCrypto.GetAccessPermistionList("");
            //char[] ProgrammBits = permissionBitArrayList[2];
            //Array.Reverse(ProgrammBits);


            TreeViewExplorer.Nodes.Add("Image Activation");
            TreeViewExplorer.Nodes.Add("Reset MD/Billing");
            TreeViewExplorer.Nodes.Add("Digital Output Configuration");
            TreeViewExplorer.Nodes.Add("Baud Rate");
            TreeViewExplorer.Nodes.Add("FS Mode Locking");
            TreeViewExplorer.Nodes.Add("JTAG Locking");
            TreeViewExplorer.Nodes.Add("LAN ID");

            if (TreeViewExplorer.Nodes.Count <= 0) { lblWrite.Enabled = false; lblRead.Enabled = false; }
        }

        private void lblRead_Click(object sender, EventArgs e)
        {

            
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();
            TextBox[] texboxobject = new TextBox[] { };
            this.Cursor = Cursors.WaitCursor;
            List<string> getCommandByte = new List<string>();
            string readresponse = "";
            txtLanID.Text = "";
            try
            {
                tabControlWriteCommand.Enabled = false;
                TreeViewExplorer.Enabled = false;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.ConnectToMeter()) return;
                switch (TreeViewExplorer.SelectedNode.Text)
                {

                   case "Image Activation":
                        if (!objLI.ReadByteFromMeter(DLMSDataStracture.SingleActionScheduleDataStracture.SingleActionScheduleOBIS_ImageActivation, texboxobject, "0", 1M, DLMSDataStracture.SingleActionScheduleDataStracture.SingleActionScheduleClassID, DLMSDataStracture.SingleActionScheduleDataStracture.SingleActionScheduleValueAttribute_ExecutionTime)) return;
                        DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, texboxobject, "0", 1M);
                        break;
                   case "Digital Output Configuration":
                        if (!objLI.ReadByteFromMeter(DLMSDataStracture.DigitalIOConfigurationDataStracture.DigitalIOConfigurationOBIS, texboxobject, "0", 1M, DLMSDataStracture.DigitalIOConfigurationDataStracture.DigitalIOConfigurationClassID, DLMSDataStracture.DigitalIOConfigurationDataStracture.DigitalIOConfigurationValueAttribute)) return;
                        DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, texboxobject, "0", 1M);
                        break;
                   case "Baud Rate":
                        if (!objLI.ReadByteFromMeter(DLMSDataStracture.BaudRateDataStracture.BaudRateOBIS, texboxobject, "0", 1M, DLMSDataStracture.BaudRateDataStracture.BaudRateClassID, DLMSDataStracture.BaudRateDataStracture.BaudRateValueAttribute)) return;
                        DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, texboxobject, "0", 1M);
                        break;
                   case "FS Mode Locking":
                        if (!objLI.ReadByteFromMeter(DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingOBIS, texboxobject, "0", 1M, DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingClassID, DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingValueAttribute)) return;
                        DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, texboxobject, "0", 1M);
                        break;
                   case "JTAG Locking":
                        if (!objLI.ReadByteFromMeter(DLMSDataStracture.JTAGLockingDataStructure.JTAGLockingOBIS, texboxobject, "0", 1M, DLMSDataStracture.JTAGLockingDataStructure.JTAGLockingClassID, DLMSDataStracture.JTAGLockingDataStructure.JTAGLockingValueAttribute)) return;
                        DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, texboxobject, "0", 1M);
                        break;
                   case "LAN ID":
                        if (!objLI.ReadByteFromMeter(DLMSDataStracture.LANIDDataStructure.LANIDOBIS, texboxobject, "0", 1M, DLMSDataStracture.LANIDDataStructure.LANIDClassID, DLMSDataStracture.LANIDDataStructure.LANIDValueAttribute)) return;
                        DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, texboxobject, "0", 1M);
                        break;
                 
                }


                if (readresponse.IndexOf("Error") >= 0)
                {
                    MessageBox.Show("Meter Response :" + readresponse, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    objLI.DisplayStatusMsg("Invalid Meter Response !", true);
                    return;
                }
                objLI.DisplayStatusMsg("Command Executed !", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                tabControlWriteCommand.Enabled = true;
                TreeViewExplorer.Enabled = true;
                this.Cursor = Cursors.Default;
            }

        
        }

        private void lblWrite_Click(object sender, EventArgs e)
        {

            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();
            TextBox[] texboxobject = new TextBox[] { };
            this.Cursor = Cursors.WaitCursor;
            List<byte> CommandByte = new List<byte>();
            List<byte> ResetBytes;
            try
            {
                tabControlWriteCommand.Enabled = false;
                TreeViewExplorer.Enabled = false;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.ConnectToMeter()) return;
                switch (TreeViewExplorer.SelectedNode.Text)
                {

                    case "Image Activation":
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.SingleActionScheduleDataStracture.SingleActionScheduleValueAttribute_ExecutionTime, DLMSDataStracture.SingleActionScheduleDataStracture.SingleActionScheduleOBIS_ImageActivation, DLMSDataStracture.SingleActionScheduleDataStracture.SingleActionScheduleClassID, DLMSDataStracture.SingleActionScheduleDataStracture.SingleActionScheduleDataType, DLMSDataStracture.SingleActionScheduleDataStracture.SingleActionScheduleDataLength, GetImageActivationBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                        break;
                    case "Reset MD/Billing":
                        ResetBytes = new List<byte> { 0x00, 0x00 };
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.ResetDataStracture.ResetValueAttribute, DLMSDataStracture.ResetDataStracture.MDResetsOBIS_Falcon, DLMSDataStracture.ResetDataStracture.ResetClassID, DLMSDataStracture.ResetDataStracture.ResetDataType, DLMSDataStracture.ResetDataStracture.ResetDataLength, ResetBytes, DLMSDataStracture.DataStractureRequest.ActionRequest_Normal)) return;
                        break;
                    case "Digital Output Configuration":
                        ResetBytes = new List<byte> { 0x01 };
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.DigitalIOConfigurationDataStracture.DigitalIOConfigurationValueAttribute, DLMSDataStracture.DigitalIOConfigurationDataStracture.DigitalIOConfigurationOBIS, DLMSDataStracture.DigitalIOConfigurationDataStracture.DigitalIOConfigurationClassID, DLMSDataStracture.DigitalIOConfigurationDataStracture.DigitalIOConfigurationDataType, DLMSDataStracture.DigitalIOConfigurationDataStracture.DigitalIOConfigurationDataLength, ResetBytes, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                        break;
                    case "Baud Rate":
                        if (cmbBaudRate.SelectedIndex < 0) { objLI.DisplayStatusMsg("Invalid Value Selected !", true); return; }
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.BaudRateDataStracture.BaudRateValueAttribute, DLMSDataStracture.BaudRateDataStracture.BaudRateOBIS, DLMSDataStracture.BaudRateDataStracture.BaudRateClassID, DLMSDataStracture.BaudRateDataStracture.BaudRateDataType, DLMSDataStracture.BaudRateDataStracture.BaudRateDataLength, GetBaudBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                        break;
                    case "FS Mode Locking":
                        if (cmbFSModeLocking.SelectedIndex < 0) { objLI.DisplayStatusMsg("Invalid Value Selected !", true); return; }
                        //---------------------------------Read FS Mode Lock & Replace the Lock bit that is 8th Bit-----------------------
                        if (!objLI.ReadByteFromMeter(DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingOBIS, texboxobject, "0", 1M, DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingClassID, DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingValueAttribute)) return;
                        int startDataindx = 18;
                        string[] datavalue = DLMSDataStracture.DLMSDataFormator(GlobalObjects.objSerialComm.ReceiveBuffer, startDataindx, true);
                        if (datavalue.Length < 2)
                        {
                            MessageBox.Show("Invalid Response, Unable To Process FS Mode Lock Command !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            return;
                        }
                        string receivedData = Convert.ToString(Convert.ToInt32(datavalue[0], 16), 2);
                        receivedData = receivedData.PadLeft(8, '0');
                        receivedData = receivedData.Substring(0, 7) + cmbFSModeLocking.SelectedIndex.ToString();
                        receivedData = (Convert.ToInt32(receivedData, 2)).ToString("X");
                        ResetBytes = new List<byte> { Convert.ToByte(receivedData, 16) };
                        //------------------------------------------------------------------------------------------------------------------
                        //ResetBytes = new List<byte> { (byte)cmbFSModeLocking.SelectedIndex };
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingValueAttribute, DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingOBIS, DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingClassID, DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingDataType, DLMSDataStracture.FSModeLockingDataStructure.FSModeLockingDataLength, ResetBytes, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                        break;
                    case "JTAG Locking":
                        if (cmbJTAGLocking.SelectedIndex < 0) { objLI.DisplayStatusMsg("Invalid Value Selected !", true); return; }
                        ResetBytes = new List<byte> { (byte)cmbJTAGLocking.SelectedIndex };
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.JTAGLockingDataStructure.JTAGLockingValueAttribute, DLMSDataStracture.JTAGLockingDataStructure.JTAGLockingOBIS, DLMSDataStracture.JTAGLockingDataStructure.JTAGLockingClassID, DLMSDataStracture.JTAGLockingDataStructure.JTAGLockingDataType, DLMSDataStracture.JTAGLockingDataStructure.JTAGLockingDataLength, ResetBytes, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                        break;
                    case "LAN ID":
                        if (txtLanID.Text.Trim().Length < 8) { objLI.DisplayStatusMsg("Invalid Inputs !", true); return; }
                        ResetBytes = GetLANIDBytes();
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.LANIDDataStructure.LANIDValueAttribute, DLMSDataStracture.LANIDDataStructure.LANIDOBIS, DLMSDataStracture.LANIDDataStructure.LANIDClassID, DLMSDataStracture.LANIDDataStructure.LANIDDataType, DLMSDataStracture.LANIDDataStructure.LANIDDataLength, ResetBytes, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                        break;
                    

                }



                objLI.DisplayStatusMsg("Command Executed !", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                tabControlWriteCommand.Enabled = true;
                TreeViewExplorer.Enabled = true;
                this.Cursor = Cursors.Default;
            }

        }

        private void DisplayDatainControl(byte[] receivedData, TextBox[] txtboxobject, string displayFormat, decimal emf)
        {
            try
            {
                int objintval;
                int startDataindx = 18;
                string[] datavalue = DLMSDataStracture.DLMSDataFormator(receivedData, startDataindx, true);
                if (datavalue.Length < 2)
                {
                    MessageBox.Show("Invalid Response, Unable To Parse Received Packet !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }
                string commonMessage = "Invalid Value : ";
                switch (TreeViewExplorer.SelectedNode.Text)
                {

                    case "Image Activation":
                        DisplayImageActivationDatetime(receivedData);
                        break;
                    case "Baud Rate":
                        DisplayBaudRate(receivedData);
                        break;
                    case "FS Mode Locking":
                        DisplayFSModeLocking(receivedData);
                        break;
                    case "JTAG Locking":
                        DisplayJTAGLocking(receivedData);
                        break;
                    case "LAN ID":
                        DisplayLANID(receivedData);
                        break;
                }

            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }
        }
        private void DisplayImageActivationDatetime(byte[] receivedData)
        {
 


            int year = 0;// receivedData[21];
            year = (year | (int)receivedData[30]) << 8;
            year = (year | (int)receivedData[31]);
            int month = receivedData[32];
            int date = receivedData[33];
           
            int hour = receivedData[24];
            int minute = receivedData[25];
           
            dGVReadRTC.Rows.Add();
            dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colSNo"].Value = dGVReadRTC.RowCount;
            dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colRTC"].Value = date.ToString("d2") + "/" + month.ToString("d2") + "/" + year.ToString("d2") + " " + hour.ToString("d2") + ":" + minute.ToString("d2");
     

            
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
        /// <summary>
        /// FS Mode Locking Bit Structure for (1Byte) 
        /// Bit 7th to 2nd --> Reserved
        /// Bit 1st --> RTC Back Forcing Enable
        /// Bit 0th --> Loacking FS Mode (Right Most Bit Position) 
        /// </summary>
        /// <param name="receivedData"></param>
        private void DisplayFSModeLocking(byte[] receivedData)
        {
            //if (receivedData[19] <= 1) cmbFSModeLocking.SelectedIndex = (int)receivedData[19];
            string[] configByte = new string[2];
            configByte[0] = receivedData[19].ToString("X");
            string Byte0 = Convert.ToString(Convert.ToInt32(configByte[0], 16), 2);
            Byte0 = Byte0.PadLeft(8, '0');
            if (Byte0.Substring(7, 1) == "1") cmbFSModeLocking.SelectedIndex = 1;
            else cmbFSModeLocking.SelectedIndex = 0;
           
        }
        private void DisplayJTAGLocking(byte[] receivedData)
        {
            if (receivedData[19] <= 1) cmbJTAGLocking.SelectedIndex = (int)receivedData[19];
        }

        private void DisplayLANID(byte[] receivedData)
        {
            //int InvoDecrypt = 0;
            int InitIndex = 20;
            //InvoDecrypt = (InvoDecrypt | (int)GlobalObjects.objSerialComm.ReceiveBuffer[InitIndex]) << 24;
            //InvoDecrypt = (InvoDecrypt | (int)GlobalObjects.objSerialComm.ReceiveBuffer[InitIndex + 1]) << 16;
            //InvoDecrypt = (InvoDecrypt | (int)GlobalObjects.objSerialComm.ReceiveBuffer[InitIndex + 2]) << 8;
            //InvoDecrypt = (InvoDecrypt | (int)GlobalObjects.objSerialComm.ReceiveBuffer[InitIndex + 3]);
            txtLanID.Text = GlobalObjects.objSerialComm.ReceiveBuffer[InitIndex].ToString("X2") + GlobalObjects.objSerialComm.ReceiveBuffer[InitIndex + 1].ToString("X2") + GlobalObjects.objSerialComm.ReceiveBuffer[InitIndex + 2].ToString("X2") + GlobalObjects.objSerialComm.ReceiveBuffer[InitIndex + 3].ToString("X2");
        }

        private List<byte> GetLANIDBytes()
        {
            List<byte> LanIdbyte = new List<byte>();
            long InvoDecrypt = Convert.ToInt64(txtLanID.Text.Trim(),16);
            LanIdbyte.Add(Convert.ToByte((InvoDecrypt & 0xFF000000) >> 24));
            LanIdbyte.Add(Convert.ToByte((InvoDecrypt & 0xFF0000) >> 16));
            LanIdbyte.Add( Convert.ToByte((InvoDecrypt & 0xFF00) >> 8));
            LanIdbyte.Add(Convert.ToByte(InvoDecrypt & 0x00FF));
            return LanIdbyte;
        }

        private List<byte> GetBaudBytes()
        {
            List<byte> BaudRateIPbyte = new List<byte>();
            BaudRateIPbyte.Add((byte)cmbBaudRate.SelectedIndex);
            return BaudRateIPbyte;
        }

        private List<byte> GetImageActivationBytes()
        {
            List<byte> RTCbyte = new List<byte>();
            DateTime setdatetime = System.DateTime.Now;
            setdatetime = dtpicImageActivation.Value;
            RTCbyte.Add(0x01);
            RTCbyte.Add(0x01);
            RTCbyte.Add(0x02);
            RTCbyte.Add(0x02);
            RTCbyte.Add(0x09);
            RTCbyte.Add(0x04);
            RTCbyte.Add(Convert.ToByte(setdatetime.Hour));
            RTCbyte.Add(Convert.ToByte(setdatetime.Minute));
            RTCbyte.Add(0xFF);
            RTCbyte.Add(0xFF);
            RTCbyte.Add(0x09);
            RTCbyte.Add(0x05);
            RTCbyte.Add(Convert.ToByte((setdatetime.Year & 0xFF00) >> 8));
            RTCbyte.Add(Convert.ToByte(setdatetime.Year & 0x00FF));
            RTCbyte.Add(Convert.ToByte(setdatetime.Month));
            RTCbyte.Add(Convert.ToByte(setdatetime.Day));
            RTCbyte.Add(0xFF);
            return RTCbyte;
        }

         

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
