using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.IO;
using System.Diagnostics;
using Utilities;
using ApplicationInterface;
using SystemSecurityLibrary;
namespace APP_3Phase_NonSmartMeter
{
    public partial class frmBootLoaded : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        IECLayerInterface objIECLI = new IECLayerInterface();
        List<string> Commandlist = new List<string>();
        List<BSLCommandPacketList> BSLCommandList = new List<BSLCommandPacketList>();
        BSLCommandPacketList objBSLcommand = new BSLCommandPacketList();
        bool isAborted = false;
        public frmBootLoaded()
        {
            InitializeComponent();
            btnstart.Enabled = false;
        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void btnselection_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Do you want to Upgrade FW in BSL Fast Mode ?", "MeterRead", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) chkbslFastUpgrade.Checked = true;
                else chkbslFastUpgrade.Checked = false;

                Commandlist = new List<string>();
                lblValidateKey.Image = null;
                OpenFileDialog FileDialog = new OpenFileDialog();
                FileDialog.Filter = "BootLoaded(*.txt)|*.txt";
                objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
                panelBootLoader.Enabled = false;
                objIECLI.DisplayStatusMsg("Loading File . . .", false);
                int maxBlocksize;
                if (!int.TryParse(txtBlockSize.Text.Trim(), out maxBlocksize)) { objIECLI.DisplayStatusMsg("Invalid BSL Command Size !", true); return; }
                Application.DoEvents();
                Application.DoEvents();
                Application.DoEvents();
                this.Cursor = Cursors.WaitCursor;
                if (FileDialog.ShowDialog() == DialogResult.OK)
                {
                    txtfilepath.Text = FileDialog.FileName;
                    if (!GetBSLCoreCommand(FileDialog.FileName, maxBlocksize)) { objIECLI.DisplayStatusMsg("Unable to Prroces the selected file!", true); }
                }
                btnstart.Enabled = true;
                objIECLI.DisplayStatusMsg("Selected File Loaded, Ready to Send !", false);                
                Application.DoEvents();
             }
            catch (Exception)
            {
                return ;
            }
            finally
            {
                panelBootLoader.Enabled = true;
               
               this.Cursor = Cursors.Default;
            }
        }
        private bool GetBSLCoreCommand(string strfilename, int maxBlocksize)
        {
            try
            {
                StreamReader streamReader = new StreamReader(strfilename, Encoding.UTF8);
                string text = streamReader.ReadToEnd();
                string text1 = text;
                text = text.Replace("q", "");//remove the last char from the file most of the time it will be q, unused charachter
                text = text.Replace("\r\n", "\n");
                streamReader.Close();
                List<string> datalist = new List<string>();
                BSLCommandList = new List<BSLCommandPacketList>();
                datalist.AddRange(text.Split('@'));
                foreach (string item in datalist)
                {
                    if(item.Length <=0)continue;
                    BSLCommandPacketList objbl = new BSLCommandPacketList();
                    string addressBytes = DLMSDataStracture.FormatData(DLMSDataStracture.ConvertStrToByte(item.Substring(0, item.IndexOf('\n'))).ToArray(), false);
                    
                    string dataBytes = item.Substring(item.IndexOf('\n'));
                    List<string> datalistAddresWise = new List<string>();
                    dataBytes = dataBytes.Replace("\n", "");

                    dataBytes = dataBytes.Replace(" ", "");
                    int dataByteIndex = 0;
                    while (dataByteIndex < dataBytes.Length)
                    {
                        objbl = new BSLCommandPacketList();
                        string datapacket = "";
                        if (dataBytes.Length - dataByteIndex > maxBlocksize * 2) datapacket = dataBytes.Substring(dataByteIndex, maxBlocksize * 2);
                        else datapacket = dataBytes.Substring(dataByteIndex);
                        if(chkbslFastUpgrade.Checked)objbl.BSLCommandData = CreateBSLCoreCommand(addressBytes, datapacket, (byte)BSLCommandPacketList.BSLCoreCommandID.RXDataBlockFast);
                        else objbl.BSLCommandData = CreateBSLCoreCommand(addressBytes, datapacket, (byte)BSLCommandPacketList.BSLCoreCommandID.RXDataBlock);

                        addressBytes = (Convert.ToInt32(addressBytes) + datapacket.Length / 2).ToString();
                        dataByteIndex += datapacket.Length;
                        BSLCommandList.Add(objbl);
                    }
                }
               
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

        }

        private List<byte> CreateBSLCoreCommand(string addressBytes, string dataBytes, byte bsclCommandType)
        {
            List<byte> commandPcket = new List<byte>();
            commandPcket.Add(bsclCommandType);
            if (addressBytes.Length > 0)
            {
                List<byte> Address = DLMSDataStracture.ConvertStrToByte(Convert.ToInt32(addressBytes).ToString("X6"));
                Address.Reverse();
                commandPcket.AddRange(Address);
            }
            List<byte> Data = DLMSDataStracture.ConvertStrToByte(dataBytes);
            commandPcket.AddRange(Data);
            Utilities.CRC16 objcrc16 = new Utilities.CRC16(CRC16.Crc16Mode.CcittKermit);
            string CRCbyte = objcrc16.CalcCRC16(commandPcket.ToArray());
            List<byte> commandCRC = DLMSDataStracture.ConvertStrToByte(CRCbyte);//FB91
            commandCRC.Reverse();
            commandPcket.AddRange(commandCRC);
            return commandPcket;
        }
        private List<byte> CreateUARTBSLCommand(List<byte> bslCommand)
        {
            List<byte> urtBslCommand = new List<byte>();
            urtBslCommand.Add(BSLCommandPacketList.URTcommandHeader);//UART BSL Command Header
            string lengthofBSLCoreCommand = (bslCommand.Count - 2).ToString("X4");//BSL Command - CRC length
            List<byte> DataLength = DLMSDataStracture.ConvertStrToByte(lengthofBSLCoreCommand);
            DataLength.Reverse();
            urtBslCommand.AddRange(DataLength);// BSL Command Length
            urtBslCommand.AddRange(bslCommand);// BSL Command 
            return urtBslCommand;
        }
        
        private void btnstart_Click(object sender, EventArgs e)
        {           
            panelBootLoader.Enabled = false;
            btnstart.Enabled = false;
            btnClose.Enabled = false;
            btnAbort.Enabled = true;
            isAborted = false;
            byte[] readValueList=new byte[3];
            string Writeresponse = "";
            lblElapsedTime.Text = "Total Upload Time: 00:00:00";
            Stopwatch objstopwatch = new Stopwatch();
            try
            {
                    if (BSLCommandList.Count <= 0)
                    {
                        MessageBox.Show("Please Select the File to Upload.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }
                    objIECLI.DisplayStatusMsg("Switching To BSL Mode...", false);
                    Application.DoEvents();
                
                    if (!objIECLI.IECPhysicalLayerConnect(false))
                    {
                        MessageBox.Show("Communication Port Open Error", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }
                    Application.DoEvents();
                    if (!chkActivateBSLMode.Checked)
                    {
                        /*-------------------------Step 1: Establishing a Connection---------------------------------------*/
                        string commandforBSLEntrance = "EE0101080000000000000000";//BSL Mote Initiation Hard core command as per design document.
                        commandforBSLEntrance = commandforBSLEntrance + CheckSum.GetCheckSum(commandforBSLEntrance, false);
                        List<byte> commandforBSLEntranceList = DLMSDataStracture.ConvertStrToByte(commandforBSLEntrance);
                        Writeresponse = objIECLI.WriteNonProtocolPacket(commandforBSLEntranceList, 0x00, (byte)BSLCommandPacketList.URTcommandHeader);
                        //if (Writeresponse.ToUpperInvariant().IndexOf('\x06') < 0)
                        if (Writeresponse.Length <= 0)
                        {
                            objIECLI.DisplayStatusMsg("Unable To Switch To BSL Mode !", true);
                            MessageBox.Show("Unable To Switch To BSL Mode !" + "\n" + Writeresponse, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return;
                        }
                    }
                    /*-------------------------Step 2: Erasing the Device---------------------------------------*/
                    List<byte> commandforBSLWrongPassword = CreateBSLCoreCommand("", "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF0000", (byte)BSLCommandPacketList.BSLCoreCommandID.RXPassword);//Any 32 Byte wrong Password
                    List<byte> commandforBSLCorrectPassword = CreateBSLCoreCommand("", txtBSLPassword.Text.Trim(), (byte)BSLCommandPacketList.BSLCoreCommandID.RXPassword);
                    objIECLI.DisplayStatusMsg("Erasing memory...", false);
                    Application.DoEvents();
                    Writeresponse = objIECLI.WriteNonProtocolPacket(CreateUARTBSLCommand(commandforBSLWrongPassword), 0x00, (byte)BSLCommandPacketList.URTcommandHeader);
                    if (!VerifyBSLResponse(0, ref readValueList)) { /*return;*/ }//response will come fail always as wrong password sended for erasing the memory
                    objIECLI.DisplayStatusMsg("Verifying Password...", false);
                    Application.DoEvents();
                    Thread.Sleep(100);
                    Writeresponse = objIECLI.WriteNonProtocolPacket(CreateUARTBSLCommand(commandforBSLCorrectPassword), 0x00, (byte)BSLCommandPacketList.URTcommandHeader);
                    Thread.Sleep(100);   
                    if (!VerifyBSLResponse(0, ref readValueList)) return;
                    //Thread.Sleep(100);
                    /*-------------------------Step 3: Downloading the Firmware Image File---------------------------------------*/
                    int packetCounts = 0;
                    int VerifyByteCounts = 0;
                    if (chkbslFastUpgrade.Checked) VerifyByteCounts = -1;
                    objstopwatch.Start();
                    foreach (var item in BSLCommandList)
                    {
                        TimeSpan ts = objstopwatch.Elapsed;
                        lblElapsedTime.Text = "FW Upload Time: " + String.Format("{0:00}:{1:00}:{2:00}", ts.Hours, ts.Minutes, ts.Seconds);
                        GlobalObjects.objIECMeterSerialComm.ReceiveBuffer[0] = 0xFF;//---Default wrong Value
                        if (VerifyByteCounts==-1) Writeresponse = objIECLI.WriteNonProtocolPacket(CreateUARTBSLCommand(item.BSLCommandData), 0x00, (byte?)null);
                        else Writeresponse = objIECLI.WriteNonProtocolPacket(CreateUARTBSLCommand(item.BSLCommandData), 0x00, (byte)BSLCommandPacketList.URTcommandHeader);
                        if (!VerifyBSLResponse(VerifyByteCounts, ref readValueList)) return;
                        objIECLI.DisplayStatusMsg("Sending Packet [" + (++packetCounts) + "/" + BSLCommandList.Count.ToString() + "]...", false);
                        Application.DoEvents();
                        Application.DoEvents();
                        Application.DoEvents();
                        if (isAborted) break;
                    }
                   
                    if (isAborted){ objIECLI.DisplayStatusMsg("User Aborted the communication !", true); return;}
                    /*-------------------------Step 4: Verify Firmware Image File---------------------------------------*/
                                   //Under development at firmware side
                    /*-------------------------Step 5: Executing the Application---------------------------------------*/
                    //----------------Get BSL Activation Address------------------
                    List<byte> commandforBSLActivationAddress = CreateBSLCoreCommand("65534", "0200", (byte)BSLCommandPacketList.BSLCoreCommandID.TXDataBlock);// Address = 0x00FFFE;
                    Writeresponse = objIECLI.WriteNonProtocolPacket(CreateUARTBSLCommand(commandforBSLActivationAddress), 0x00, (byte)BSLCommandPacketList.URTcommandHeader);
                    if (!VerifyBSLResponse(2, ref readValueList)) { /*return;*/ }//response will come fail always as wrong password sended for erasing the memory
                    //--------------------Activate firmware---------------------
                    List<byte> activationAddress = new List<byte>();
                    activationAddress.AddRange(readValueList);
                    activationAddress.Add(0x00); // Add one more byte as 0x00 to make it 3 Byte address 
                    activationAddress.Reverse();
                    List<byte> commandforBSLActivate = CreateBSLCoreCommand(DLMSDataStracture.FormatData(activationAddress.ToArray(), false), "", (byte)BSLCommandPacketList.BSLCoreCommandID.LoadPC);// Address = 0x00FFFE;
                    Writeresponse = objIECLI.WriteNonProtocolPacket(CreateUARTBSLCommand(commandforBSLActivate), 0x00, (byte)BSLCommandPacketList.URTcommandHeader);
                    if (!VerifyBSLResponse(0, ref readValueList)) { /*return;*/ }//No Responce/Grabage response may come as meter switched to application mode.
                    /*-------------------------Boot loader process completed---------------------------------------*/
                    objIECLI.DisplayStatusMsg("Uploading Firmware Succesfull !", false);
                    Application.DoEvents();
                    
            }
            catch (Exception)
            {
                return ;
            }
            finally
            {
                objstopwatch.Stop();
                TimeSpan ts = objstopwatch.Elapsed;
                lblElapsedTime.Text = "FW Upload Time: " + String.Format("{0:00}:{1:00}:{2:00}", ts.Hours, ts.Minutes, ts.Seconds);
                panelBootLoader.Enabled = true;
                btnstart.Enabled = true;
                btnClose.Enabled = true;
                btnAbort.Enabled = true;
                this.Cursor = Cursors.Default;
                objIECLI.IECPortDisconnect();
            }
        }
        private bool VerifyBSLResponse(int ReadbyteLength,ref byte[] ReadValue)
        {
            if (ReadbyteLength == -1) //--To Check Fast mode response only
            {
                if (GlobalObjects.objIECMeterSerialComm.ReceiveBuffer[0] != 0x00)
                {
                    objIECLI.DisplayStatusMsg("Invalid Meter Response!", true);
                    return false;  
                }
                return true;
            }
            if (GlobalObjects.objIECMeterSerialComm.ReceiveBuffer[0] != 0x00 || GlobalObjects.objIECMeterSerialComm.ReceiveBuffer[1] != BSLCommandPacketList.URTcommandHeader)
            {
                objIECLI.DisplayStatusMsg("Invalid Meter Response!", true);
                return false;  
            }
            if (GlobalObjects.objIECMeterSerialComm.ReceiveBuffer[4] == (byte)BSLCommandPacketList.BSLResponseCommandID.BSLResponseMessage)
            {
                if (GlobalObjects.objIECMeterSerialComm.ReceiveBuffer[5] == (byte)BSLCommandPacketList.BSLResponseMessage.OperationSuccessful) return true;
                else objIECLI.DisplayStatusMsg("Error : " + objBSLcommand.GetBSLResponseMEssage(GlobalObjects.objIECMeterSerialComm.ReceiveBuffer[5]), true);
            }
            else if (GlobalObjects.objIECMeterSerialComm.ReceiveBuffer[4] == (byte)BSLCommandPacketList.BSLResponseCommandID.DataBlock)
            {
                ReadValue = new byte[ReadbyteLength];
                Array.Copy(GlobalObjects.objIECMeterSerialComm.ReceiveBuffer, 5, ReadValue, 0, ReadbyteLength);
                return true;
            }
            return false;
        }
       

        private void frmbootfiletransfer_Load(object sender, EventArgs e)
        {
            lblValidateKey.Image = null;
        }
        private void btnstop_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnAbort_Click(object sender, EventArgs e)
        {
            isAborted = true;
            Application.DoEvents();
            Application.DoEvents();
            Application.DoEvents();
        }
    }

    public class BSLCommandPacketList
    {
        public List<byte> BSLCommandData { get; set; }
        public enum BSLResponseCommandID {DataBlock=0x3A, BSLVersion = 0x3A,CRCValue = 0x3A, BSLResponseMessage=0x3B };
        public enum BSLResponseMessage { OperationSuccessful = 0x00, Flashwritecheckfailed = 0x01, BSLlocked = 0x04, BSLpassworderror = 0x05, Unknowncommand = 0x07 }
        public enum BSLCoreCommandID { RXDataBlock = 0x10,RXDataBlockFast = 0x1B, RXPassword = 0x11, CRCCheck = 0x16, LoadPC = 0x17, TXDataBlock = 0x18 };
        public static byte URTcommandHeader = 0x80;
        public string GetBSLResponseMEssage(byte ResponseCode)
        {
            Dictionary<byte, string>  ResponseMessage = new Dictionary<byte, string>();
            ResponseMessage.Add(0x00, "Operation Successful");
            ResponseMessage.Add(0x01,"Flash Write Check Failed");
            ResponseMessage.Add(0x04,"BSL Locked");
            ResponseMessage.Add(0x05,"BSL Password Error");
            ResponseMessage.Add(0x07,"Unknown Command");
            return ResponseMessage[ResponseCode];
        }
    }

}
