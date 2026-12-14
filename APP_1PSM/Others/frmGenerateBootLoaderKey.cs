using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SystemSecurityLibrary;
using Utilities;
using System.IO;
using ApplicationInterface;
namespace App_1Phase
{
    public partial class frmGenerateBootLoaderKey : Form
    {
        MyCrypro objCrypto = new MyCrypro();
        LayerInterface objLI = new LayerInterface();

        public frmGenerateBootLoaderKey()
        {
            InitializeComponent();
        }
 
        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_OK_Click(object sender, EventArgs e)
        {
            
            txtProductKey.Text = "";
             
            if (!File.Exists(txtfilename.Text.Trim()) || !File.Exists(txtBootloaderFile.Text.Trim()))
            {
                MessageBox.Show("Select Atleast Files !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            GenerateProductKey();
        }

        private void GenerateProductKey()
        {          
            try
            {
                AESEncryption objaes=new AESEncryption();
                
                string pkMonthCode = Convert.ToInt32(dtPickerKeyValidity.Value.Month).ToString("X");
                string pkYeadCode = Convert.ToInt32(String.Format("{0:yy}", dtPickerKeyValidity.Value)).ToString("X");
              
                string dtFormat = String.Format("{0:MM}", dtPickerKeyValidity.Value) + String.Format("{0:yy}", dtPickerKeyValidity.Value);
                
                
                if (chkKeyValidityDate.Checked)
                {
                    dtPickerKeyValidity.Value = new DateTime(dtPickerKeyValidity.Value.Year, dtPickerKeyValidity.Value.Month, 28, 23, 59, 59);
                   
                    pkMonthCode = pkMonthCode.PadLeft(2, '0');
                    pkYeadCode = pkYeadCode.PadLeft(2, '0');
                    TimeSpan ts = dtPickerKeyValidity.Value - DateTime.Now;
                    if (ts.TotalDays < 0)
                    {
                        MessageBox.Show("Registration Key Validaity Date Should be >= Current System Date !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    //lblKeyValid.Text = "Key is Valid upto : " + String.Format("{0:MMM/yy}", dtPickerKeyValidity.Value);
                }
                else 
                {
                    dtFormat = String.Format("{0:MM}", dtPickerKeyValidity.Value, dtPickerKeyValidity.Value) + "99";
                
                    //lblKeyValid.Text = "Key is Valid upto Product Life Cycle"; 
                }

               dtFormat = (Convert.ToInt32(dtFormat).ToString("X")).PadLeft(3, '0');

               string FileCRC = IsValidBootLoaderFile();
              
                
                
                string systemIP = "";
                if (chkPCBased.Checked)
                {
                    systemIP = IsValidLicienceFile();
                    if (systemIP == "") { txtProductKey.Text = ""; Application.DoEvents(); return; }
                    if (systemIP.IndexOf(',') >= 0) systemIP = systemIP.Substring(0, systemIP.IndexOf(',')); // To make backward compatible for Application key file and bootloaded key, as in bootloader key only system IP is used.
                }
                else systemIP = systemIP.PadRight(16, '0');

                string productkey = FileCRC + dtFormat ;

                productkey = productkey.PadRight(16, '0');

                string CipherTest1 = objaes.GenerateCipherText(productkey.Substring(0, 16), objaes.DefaultPublicAESKey);
                string CipherTest2 = objaes.GenerateCipherText(systemIP.PadRight(16, '0'), objaes.DefaultPublicAESKey);



                string Bcc = objCrypto.CalFileBcc(CipherTest1 + CipherTest2);
                System.Text.ASCIIEncoding encoding = new System.Text.ASCIIEncoding();
                Byte[] bytes = encoding.GetBytes(Bcc);
                string bccByte = bytes[0].ToString("X");
                bccByte = bccByte.PadLeft(2, '0');
                productkey = CipherTest1 + CipherTest2 + bccByte;
                            

                txtProductKey.Text = productkey;
                MessageBox.Show("Product Key :" + productkey + bccByte, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                 
            }
            
            catch (Exception )
            {
                MessageBox.Show("Ubable To Generate Product Key!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

        }     

        
        

        private void frmMfgCfg_Load(object sender, EventArgs e)
        {
            

        }

        private void chkPCBased_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPCBased.Checked) btnBrowseLicienceFile.Enabled = true;
            else btnBrowseLicienceFile.Enabled = false;
            btnBrowseLicienceFile_Click(this, e);
        }

        private void btnBrowseLicienceFile_Click(object sender, EventArgs e)
        {
             
            OpenFileDialog Openfile = new OpenFileDialog();
            Openfile.Filter = "License files (*.lic)|*.lic";
            Openfile.RestoreDirectory = true;
            if (Openfile.ShowDialog() == DialogResult.OK)
            {
                if (File.Exists(Openfile.FileName))
                {
                    txtfilename.Text = Openfile.FileName;
                    string sysID = IsValidLicienceFile();
                    if (sysID == "") { txtfilename.Text = ""; return; }
                }
                else
                {
                    MessageBox.Show("InValid File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);

                }
            }
        }

        private string IsValidLicienceFile()
        {
            string systemProductID = "";
            try
            {
                if (!File.Exists(txtfilename.Text.Trim()))
                {
                    MessageBox.Show("Please Select Key File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return "";

                }

                string File_Comtent = "";
                string str_StoreFileContent = "";
                if (File.Exists(txtfilename.Text.Trim()))
                {
                    StreamReader SR = File.OpenText(txtfilename.Text.Trim());
                    FileStream fs = new FileStream(txtfilename.Text.Trim(), FileMode.Open, FileAccess.Read);
                    while (((File_Comtent = SR.ReadLine()) != null))
                    {
                        str_StoreFileContent = File_Comtent;
                    }
                    SR.Close();
                    fs.Close();
                }
                str_StoreFileContent = objCrypto.DecryptString(str_StoreFileContent);
                if (str_StoreFileContent != "")
                {
                    string bcc = objCrypto.CalFileBcc(str_StoreFileContent.Substring(0, str_StoreFileContent.Length - 1));
                    if (bcc != str_StoreFileContent.Substring(str_StoreFileContent.Length - 1, 1))
                    {
                        MessageBox.Show("Corrupt File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return "";
                    }
                    else
                    {
                        string SysSerialNumber = str_StoreFileContent.Substring(str_StoreFileContent.IndexOf("STARTS") + 6, (str_StoreFileContent.IndexOf("ENDS") - (str_StoreFileContent.IndexOf("STARTS") + 6)));
                        //string SysProID = str_StoreFileContent.Substring(str_StoreFileContent.IndexOf("STARTP") + 6, (str_StoreFileContent.IndexOf("ENDP") - (str_StoreFileContent.IndexOf("STARTP") + 6)));
                        systemProductID = SysSerialNumber.Trim();// +SysProID.Trim();
                        //textBox3.Text = GenerateKey(SysSerialNumber);
                        //lblmsg.Text = "Key Generated !";
                        //textBox3.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Corrupt File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return "";
                }
                return systemProductID;
            }
            catch (Exception)
            {
                return "";
            }


             
        }

       

        private string IsValidBootLoaderFile()
        {
            try
            {
                
                byte[] bindataarray = File.ReadAllBytes(txtBootloaderFile.Text.Trim());

                if (bindataarray.Length < 56)
                {
                    MessageBox.Show("Invalid Packet Size", "MMP", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return "";
                }
                if (bindataarray[0] != 0x01 || bindataarray[1] != 0x04)
                {
                    MessageBox.Show("Invalid *.Bin File Selected", "MMP", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return "";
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
                string FileCRC = BitConverter.ToString(DataCRC).Replace("-","");
                string CalculatedCRC = BitConverter.ToString(imgcrc.ToArray()).Replace("-", "");
                if (FileCRC != CalculatedCRC)
                {
                    MessageBox.Show("File Is Corrupted !", "MMP", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return "";
                }
                return FileCRC;

            }
            catch (Exception ex)
            {
                MessageBox.Show("File Is Corrupted !", "MMP", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return "";
            }
             
        }
        

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog Openfile = new OpenFileDialog();
            Openfile.Filter = "FW files (*.Bin)|*.bin";
            Openfile.RestoreDirectory = true;
            if (Openfile.ShowDialog() == DialogResult.OK)
            {
                if (File.Exists(Openfile.FileName))
                {
                    txtBootloaderFile.Text = Openfile.FileName;
                    string FileCRC = IsValidBootLoaderFile();
                    if (FileCRC == "") { txtBootloaderFile.Text = ""; return; }
                }
                else
                {
                    MessageBox.Show("InValid File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);

                }
            }
        }
 
 
     }
}
