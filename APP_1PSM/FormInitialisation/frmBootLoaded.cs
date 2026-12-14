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
using Starlight;
using System.Threading;
using Utilities;
using ApplicationInterface;
using SystemSecurityLibrary;
namespace App_1Phase.FormInitialisation
{
    public partial class frmBootLoaded : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        LayerInterface objLI = new LayerInterface();
        IECLayerInterface objIECLI = new IECLayerInterface();

        AESEncryption objaes = new AESEncryption();
        StandardDateTime objdt = new StandardDateTime();
        MyCrypro objCrypto = new MyCrypro();

        byte[] HDLCCommand = new byte[200];
        List<byte[]> listcommand = new List<byte[]>();
        List<string> Commandlist = new List<string>();
        string[] configurationWriteList;
        int icommandcounter = 0;
        string FileFWV = string.Empty;
        string FileCRC = string.Empty;
        public frmBootLoaded()
        {
            InitializeComponent();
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
                Commandlist = new List<string>();
                FileFWV = "";
                FileCRC = "";
                lblValidateKey.Image = null;
                OpenFileDialog FileDialog = new OpenFileDialog();
                FileDialog.Filter = "BootLoaded(*.bin)|*.bin";
                objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
                //FileDialog.FilterIndex = 1;
                panelBootLoader.Enabled = false;
               
                if (FileDialog.ShowDialog() == DialogResult.OK)
                {
                    uploadfiletocommandlist(FileDialog.FileName);
                }
                objIECLI.DisplayStatusMsg("Loading File . . .", false);
                
                Application.DoEvents();
                Application.DoEvents();
                Application.DoEvents();
                this.Cursor = Cursors.WaitCursor;
                if (!CreatePacketStruct())
                {
                    MessageBox.Show("Command Creation Error", "MMP", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                     return;
                }
                objIECLI.DisplayStatusMsg("Selected File Loaded, Ready For Send !", false);                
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

        private bool uploadfiletocommandlist(string strfilename)
        {
            try
            {
                
                txtfilepath.Text = strfilename;
                byte[] bindataarray = File.ReadAllBytes(strfilename);
                int ipacketsize = 0;
                int.TryParse(txtsize.Text, out ipacketsize);
                listcommand.Clear();
                if (ipacketsize < 56)
                {
                    MessageBox.Show("Invalid Packet Size", "MMP", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                    if(bindataarray[0] != 0x01 || bindataarray[1] != 0x04)
                    {
                        MessageBox.Show("Invalid File Selected", "MMP", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                    //-------------Data Validation---------------------------
                    byte[] DataCRC = new byte[4];
                    byte[] FWVersion = new byte[16];
                    byte[] Datalen = new byte[4];
                    byte[] DataBytesLen = new byte[bindataarray[22]];//--Length Byte

                    Array.Copy(bindataarray, 2, DataCRC, 0, DataCRC.Length);
                    Array.Copy(bindataarray, 6, FWVersion, 0, FWVersion.Length);
                    Array.Copy(bindataarray, 23, DataBytesLen, 0, bindataarray[22]);

                    Array.Reverse(DataBytesLen); //need the bytes in the reverse order
                    int DatavalueLen = BitConverter.ToInt32(DataBytesLen, 0);
                    byte[] bdataarray = new byte[DatavalueLen];
                    Array.Copy(bindataarray, 23 + DataBytesLen.Length, bdataarray, 0, DatavalueLen);

                    //---------------------Verify CRC-------------------
                    List<byte> imgcrc = new List<byte>();
                    string strfiledata = string.Join(string.Empty, Array.ConvertAll(bdataarray, b => b.ToString("X2")));
                    int test = strfiledata.Length;
                    Utilities.CRC16 objcrc16 = new Utilities.CRC16(CRC16.Crc16Mode.CcittKermit);
                    string fileCRCCalCulated = Utilities.crc32.ComputeCRC(DLMSDataStracture.ConvertStrToByte(strfiledata).ToArray()).ToString("X8");
                    imgcrc.AddRange(DLMSDataStracture.ConvertStrToByte(fileCRCCalCulated));
                    FileCRC = BitConverter.ToString(DataCRC).Replace("-","");
                    string CalculatedCRC = BitConverter.ToString(imgcrc.ToArray()).Replace("-", "");
                    if (FileCRC != CalculatedCRC)
                    {
                        MessageBox.Show("File Is Corrupted !", "MMP", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                    //---------------------Verify FW Version-------------------
                    FileFWV = System.Text.Encoding.ASCII.GetString(FWVersion);
                    if (FileFWV.Length < 6)
                    {
                        MessageBox.Show("In-Compatible Firmware Version !", "MMP", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                    
                    //-------------------------------------------------------


                    int itotalpacket = bdataarray.Count() / ipacketsize;
                    int irempacket = bdataarray.Count() % ipacketsize;
                    byte[] btemparray = new byte[ipacketsize];

                    // Fill Packets Byte
                    for (int icount = 0; icount < itotalpacket; icount++)
                    {
                        Array.Clear(btemparray, 0, ipacketsize);
                        Array.Copy(bdataarray, icount * ipacketsize, btemparray, 0, ipacketsize);
                        listcommand.Add(btemparray.ToList().GetRange(0, btemparray.Count()).ToArray());

                    }

                    Array.Clear(btemparray, 0, ipacketsize);

                    // Fill Remaining Bytes
                    for (int icount = 0; icount < irempacket; icount++)
                        btemparray[icount] = bdataarray[itotalpacket * ipacketsize + icount];

                    // Padding Bytes
                    for (int icount = irempacket; icount < ipacketsize; icount++)
                        btemparray[icount] = 0xFF;

                    if (irempacket != 0)
                        listcommand.Add(btemparray.ToList().GetRange(0, btemparray.Count()).ToArray());


                
            }
            catch (Exception ex)
            {
            }
            finally
            { 
            }
            return false;
        }

        private void btnstart_Click(object sender, EventArgs e)
        {           
            panelBootLoader.Enabled = false;
            try{
                    objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
                    if (!IsValidBootLoaderKey()) { txtFWUploadKey.Focus(); return; }
                    if (chkEnablebootloader.Checked)
                    {
                        if (fwtxtbox.Text.Length < 7)
                        {
                            MessageBox.Show("Please Enter FW Ver in 7 Digits", "MMP", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return;

                        }
                        if (!EanleBootLoadedMode())
                        {
                            objIECLI.DisplayStatusMsg("Unable To Enable Boot mode !", true);
                            Application.DoEvents();
                            return;
                        }
                    }

                   
                    Application.DoEvents();

                    if (listcommand.Count == 0)
                    {
                        MessageBox.Show("Please Load the File", "MMP", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }
                   
                   
                    if (!objIECLI.IECPhysicalLayerConnect(false))
                    {
                        MessageBox.Show("Communication Port Open Error", "MMP", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }
                    icommandcounter = 0;
                    Application.DoEvents();
                    objIECLI.DisplayStatusMsg("Total"+configurationWriteList.Length+ "Packets to be Write !", true);
                    string Bootloaderfileversion = objIECLI.WriteBootLoaderProfileBufferinitiate(configurationWriteList, Commandlist);
                    label4.Text = "BootLoader File Version : "+Bootloaderfileversion;
                    label4.Visible = true;
                    string Writeresponse = objIECLI.WriteBootLoaderProfileBuffer(configurationWriteList, Commandlist);
                    if (Writeresponse.ToUpperInvariant().IndexOf("6") < 0)
                    {
                        objIECLI.DisplayStatusMsg("Unable To Write Data !" , true);
                        MessageBox.Show("Unable To Write Data !" + "\n" + Writeresponse, "MMP", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }
                    objIECLI.DisplayStatusMsg("Data Writing Succesfull !", false);
                    Application.DoEvents();
                    
            }
            catch (Exception)
            {
                return ;
            }
            finally
            {
                objIECLI.IECPortDisconnect();
                panelBootLoader.Enabled = true;
                this.Cursor = Cursors.Default;
            }
        }

        private bool EanleBootLoadedMode()
        {
            int defcmdtimeout = GlobalObjects.objSerialComm.CommandTimeout;
            try
            {
                          
                byte[] meterid = new byte[0x09];
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return false;

                if (objLI.MeterInfoValue.Length > 3 && FileFWV.Length > 3)
                {
                    if (objLI.MeterInfoValue.Substring(2, 1) != FileFWV.Substring(1, 1)) //--Hardware version compatibility check
                    {
                        MessageBox.Show("In-Compatible Firmware Vaersion", "MMP", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                }
                GlobalObjects.objSerialComm.CommandTimeout  = 25000;//----Enable Boot Mode Timeout
                this.Cursor = Cursors.WaitCursor;
                TextBox[] texboxobject = new TextBox[] { fwtxtbox1 };

                objLI.ReadByteFromMeter(DLMSDataStracture.MeterIDDataStracture.MeterIDOBIS, texboxobject, "0", 1M, DLMSDataStracture.MeterIDDataStracture.MeterIDClassID, DLMSDataStracture.MeterIDDataStracture.MeterIDValueAttribute);
                Array.Copy(GlobalObjects.objSerialComm.ReceiveBuffer,20, meterid,0,9);
               
                objLI.ReadByteFromMeter(DLMSDataStracture.ReadMeterInfoDataStracture.ReadMeterInfoOBIS, texboxobject, "0", 100M, DLMSDataStracture.ReadMeterInfoDataStracture.ReadMeterInfoClassID, DLMSDataStracture.ReadMeterInfoDataStracture.ReadMeterInfoValueAttribute);

                objLI.WriteDataToMeter(DLMSDataStracture.ImageTransfer.BootModeEnableAttribute, DLMSDataStracture.ImageTransfer.ImageTransferOBIS, DLMSDataStracture.ImageTransfer.ImageTransferClassID, DLMSDataStracture.ImageTransfer.BootModeEnableDataType, DLMSDataStracture.ImageTransfer.BootModeEnableDataLength, GetBootEnableBytes_initiate(GlobalObjects.objSerialComm.ReceiveBuffer, meterid), DLMSDataStracture.DataStractureRequest.ActionRequest_Normal);
                objLI.WriteDataToMeter(DLMSDataStracture.ImageTransfer.BootModeEnableAttribute_Activate, DLMSDataStracture.ImageTransfer.ImageTransferOBIS, DLMSDataStracture.ImageTransfer.ImageTransferClassID, DLMSDataStracture.ImageTransfer.BootModeEnableDataType_Activate, DLMSDataStracture.ImageTransfer.BootModeEnableDataLength_Activate, GetBootEnableBytes_Activate(), DLMSDataStracture.DataStractureRequest.ActionRequest_Normal);
                for (int i = 0; i < 100; i++)
                {
                    Thread.Sleep(10);
                    if (GlobalObjects.objSerialComm.ReceiveBuffer[0x15] == 0x06)
                    {
                        break;
                    }
                }

                if(GlobalObjects.objSerialComm.ReceiveBuffer[0x15] == 0x06) return true; //--Response is "READY" check 1st and Last Charachtor
                else return false;
                
            }

            catch (Exception)
            {
                return false;
            }
            finally
            {
                GlobalObjects.objSerialComm.CommandTimeout = defcmdtimeout;//----All Data Resets
                objLI.PhysicalLayerDisconnect();
            }
        }

        private List<byte> GetBootEnableBytes_initiate(byte[] Blockdata,byte[] meterid)
        {
                AESEncryption objaes = new AESEncryption(); 
                byte[] version=new byte[7];
                List<byte> BootEnablebyte = new List<byte>();
                List<byte> returnbytes = new List<byte>();
           
                int startDataindx = 26;
                int startIDX = 15;
                int EndIDX = 2;
                string infodata = string.Empty;
               
                    startIDX = 17;
                    EndIDX = 2;                 
                    Array.Copy(Blockdata, startDataindx, version, 0, 7);
                    BootEnablebyte.AddRange(version);

                    string str = fwtxtbox.Text;
                    char[] charValues = str.ToCharArray();
                    string hexOutput = "";
                    foreach (char _eachChar in charValues)
                    {
                        // Get the integral value of the character.
                        int value = Convert.ToInt32(_eachChar);
                        // Convert the decimal value to a hexadecimal value in string form.
                        hexOutput += String.Format("{0:X}", value);
                        // to make output as your eg 
                        //  hexOutput +=" "+ String.Format("{0:X}", value);

                        BootEnablebyte.Add((byte)value);


                    }
                    int Enablecount = BootEnablebyte.Count;
                    if (Enablecount < 16)
                    {
                        for (int i = 1; i <= 16- Enablecount; i++)
                        {
                            BootEnablebyte.Add(0x20);
                        }
                    }
           
            byte[] dataarray = BootEnablebyte.ToArray();
            byte[] keyarray = version.Concat(meterid).ToArray();
            //string data=String.Empty;
            //string key = String.Empty;
            //ASCIIEncoding encoding = new ASCIIEncoding();
            //char[] chararray = System.Text.Encoding.UTF8.GetString(dataarray).ToCharArray();
            //char[] chararray1 = System.Text.Encoding.UTF8.GetString(keyarray).ToCharArray();

            //foreach (char _eachChar in chararray)
            //{
            //    // Get the integral value of the character.
            //    int value1 = Convert.ToInt32(_eachChar);
            //    // Convert the decimal value to a hexadecimal value in string form.
            //    data += String.Format("{0:X}", value1);
            //}
            //foreach (char _eachChar1 in chararray1)
            //{
            //    // Get the integral value of the character.
            //    int value2 = Convert.ToInt32(_eachChar1);
            //    // Convert the decimal value to a hexadecimal value in string form.
            //    key += String.Format("{0:X}", value2);
            //}

            byte[] ciphertext = objaes.aes_encrypt(dataarray, keyarray);
            returnbytes.AddRange(ciphertext);

            return returnbytes;
        }

        private List<byte> GetBootEnableBytes_Activate()
        {
             List<byte> Activate= new List<byte>();
             Activate.Add(0x00);
             return Activate;
        }

        private bool IsValidBootLoaderKey()
        {
            try
            {
                string orginalProductKey = txtFWUploadKey.Text.Trim();
                string Bcc = objCrypto.CalFileBcc(orginalProductKey.Substring(0, orginalProductKey.Length - 2));
                System.Text.ASCIIEncoding encoding = new System.Text.ASCIIEncoding();
                Byte[] bytes = encoding.GetBytes(Convert.ToChar(Bcc).ToString());
                string bccByte = bytes[0].ToString("X");
                if (orginalProductKey.Substring(orginalProductKey.Length - 2, 2) != bccByte.PadLeft(2, '0'))
                {
                    MessageBox.Show("Invalid Key !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                string PlainTest1 = objaes.GeneratePlainText(orginalProductKey.Substring(0, 32), objaes.DefaultPublicAESKey);
                string PlainTest2 = objaes.GeneratePlainText(orginalProductKey.Substring(32, 32), objaes.DefaultPublicAESKey);

                if (PlainTest2 != "0".PadRight(16, '0'))
                {
                    if (PlainTest2 != SystemInfo.GetSystemMACAddress().PadRight(16, '0'))
                    {
                        MessageBox.Show("Invalid Key !" + "\n" + "Get key for your System !", "LG-MTR", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                }

                string KeyFileCRC = PlainTest1.Substring(0, 8);

                string dtFormat = Convert.ToInt32((PlainTest1.Substring(8, 3)), 16).ToString().PadLeft(4, '0');

                DateTime ValiditydateTime = new DateTime(Convert.ToInt32(dtFormat.Substring(2, 2)) + 2000, Convert.ToInt32(dtFormat.Substring(0, 2)), 28, Convert.ToInt32(23), Convert.ToInt32(59), Convert.ToInt32(59));
                TimeSpan ts = ValiditydateTime - DateTime.Now;
                if (ts.TotalDays < 0)
                {
                    MessageBox.Show("Key Expired!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                if (FileCRC != KeyFileCRC)
                {
                    MessageBox.Show("Invalid Key !" + "\n" + "Get key for Selected *.Bin File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                return true;
            }
            catch (Exception)
            {
                MessageBox.Show("Invalid Key !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

        }


        private void frmbootfiletransfer_Load(object sender, EventArgs e)
        {
            lblValidateKey.Image = null;
        }

        private void frmbootfiletransfer_FormClosing(object sender, FormClosingEventArgs e)
        {
          
            objIECLI.AssociationDisconnect();
        }

        private bool CreatePacketStruct()
        {
            try
            {
                Commandlist = new List<string>();
                configurationWriteList = new string[listcommand.Count + 1];
                configurationWriteList[0] = "Initiate_Bootloaded";
                Commandlist.Add(GetInitCommCommand());
                int commandIndex = 0;
                icommandcounter = 0;
                this.Cursor = Cursors.WaitCursor;
                while (commandIndex++ < listcommand.Count)
                {
                    objIECLI.DisplayStatusMsg("Loading File Packet :[ " + commandIndex.ToString() + "/" + listcommand.Count.ToString() + " ]", false);
                    configurationWriteList[commandIndex] = "Packet : " + commandIndex.ToString();
                    Commandlist.Add(GetFileDataCommand());
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
       
        private string GetInitCommCommand()
        {
            List<string> commnadByte = new List<string>();
            try
            {
                byte bhipkt = (byte)(listcommand.Count >> 8);
                byte blopkt = (byte)(listcommand.Count);

                CRC16 _crc16 = new CRC16(CRC16.Crc16Mode.CcittKermit);
                UInt16 _ufilecrc = GetFileCRC();
                byte _hifilecrc = (byte)(_ufilecrc >> 8);
                byte _lofilecrc = (byte)(_ufilecrc);
                //'S'  'T'    'A'   'R'   'T'               
                byte[] bcommand = new byte[] { 0x53, 0x54, 0x41, 0x52, 0x54, bhipkt, blopkt, _hifilecrc, _lofilecrc };

                uint ucrc = _crc16.ComputeChecksum(bcommand);
                byte bhicrc = (byte)(ucrc >> 8);
                byte blocrc = (byte)(ucrc);

                Array.Resize(ref bcommand, bcommand.Count() + 2);
                bcommand[bcommand.Count() - 2] = bhicrc;
                bcommand[bcommand.Count() - 1] = blocrc;
                string temp = "";
                int byteCnt = 0;
                while (byteCnt < bcommand.Length) { temp += bcommand[byteCnt++].ToString("X").PadLeft(2, '0'); }
                commnadByte.Add(String.Join("", GetCommandList(temp, false).ToArray()));
                List<string> getCommandByte = new List<string>();
                return commnadByte[0];

                //string[] configurationWriteList = new string[] { "Initiate_Bootloaded" };
                //string Writeresponse = objIECLI.WriteBootLoaderProfileBuffer(configurationWriteList, getCommandByte);
                //if (Writeresponse.ToUpperInvariant().IndexOf("6") >= 0) return true;
                //return false;

            }
            catch (Exception)
            {
                return "";
            }
        }

        private string GetFileDataCommand()
        {
            List<string> commnadByte = new List<string>();
            try
            {
                    byte[] bcomdata = listcommand[icommandcounter++];

                    CRC16 _crc16 = new CRC16(CRC16.Crc16Mode.CcittKermit);
                    uint ucrc = _crc16.ComputeChecksum(bcomdata);
                    byte bhicrc = (byte)(ucrc >> 8);
                    byte blocrc = (byte)(ucrc);

                    Array.Resize(ref bcomdata, bcomdata.Count() + 2);
                    bcomdata[bcomdata.Count() - 2] = bhicrc;
                    bcomdata[bcomdata.Count() - 1] = blocrc;

                    string temp = "";
                    int byteCnt = 0;
                    while (byteCnt < bcomdata.Length) { temp += bcomdata[byteCnt++].ToString("X").PadLeft(2, '0'); }
                    commnadByte.Add(String.Join("", GetCommandList(temp, false).ToArray()));
                    List<string> getCommandByte = new List<string>();
                    return commnadByte[0];
                   
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "MMP", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                 return "";
            }

        }

        public List<string> GetCommandList(string commandValue, bool isWrite)
        {
            if (isWrite) commandValue = StrToHexCmd(commandValue);
            List<string> commandList = new List<string>();
            string commandByte = "";
            try
            {
                int commandCharCount = 0;
                while (commandCharCount < commandValue.Length)
                {
                    commandByte += "." + commandValue.Substring(commandCharCount, 2);
                    commandCharCount += 2;
                }
                commandList.Add(commandByte.Substring(1));
                return commandList;

            }
            catch (Exception)
            {
                return null;
            }
        }

        public string StrToHexCmd(string GetStr)
        {
            try
            {
                int indecount = 0;
                char AsciiCh;
                int chrascii;
                string tempstr = "";
                char[] _hexChars = new char[] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'D', 'E', 'F' };
                while (indecount < GetStr.Length)
                {
                    AsciiCh = Convert.ToChar(GetStr.Substring(indecount, 1));
                    if ((AsciiCh >= 48) && AsciiCh <= 57)
                    {

                        chrascii = (Convert.ToInt16(AsciiCh) - 48) + 30;
                        tempstr += chrascii.ToString();

                    }
                    else
                    {

                        if (AsciiCh != 32)
                        {
                            chrascii = Convert.ToInt16(AsciiCh);
                            AsciiCh = _hexChars[chrascii / 16];
                            tempstr += (_hexChars[chrascii / 16]).ToString() + (_hexChars[chrascii % 16]).ToString();
                        }
                        else
                        {
                            tempstr += "3230";       //Space
                        }
                    }
                    indecount++;

                }
                return tempstr;
            }
            catch (Exception)
            {
                return "";
            }
        }

        private UInt16 GetFileCRC()
        {
            UInt16 _ucrc = 0x00;
            List<byte> rawdata = new List<byte>();

            try
            {
                for (int i = 0; i < listcommand.Count; i++)
                {
                    rawdata.AddRange(listcommand[i]);
                }
                CRC16 _crc16 = new CRC16(CRC16.Crc16Mode.CcittKermit);
                _ucrc = _crc16.ComputeChecksum(rawdata.ToArray());
                return _ucrc;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return _ucrc;
        }

        private void btnstop_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFWUploadKey_TextChanged(object sender, EventArgs e)
        {
            if (txtFWUploadKey.Text.Length >= 66)
            {
                if (!IsValidBootLoaderKey()) { lblValidateKey.Image = App_1Phase.Properties.Resources.Cancel_View; txtFWUploadKey.Focus(); return; }
                else lblValidateKey.Image = App_1Phase.Properties.Resources.Tick_View;
            }
        }
    }
}
