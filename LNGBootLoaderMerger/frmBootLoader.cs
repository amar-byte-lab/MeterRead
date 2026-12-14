using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
namespace LNGBootLoaderMerger
{
    public partial class frmBootLoader : Form
    {
         
        public frmBootLoader(string argBootloaderFilePath, string argApplicationFilePath, string argMergeFilePath, string argBootloaderSize)
        {
            InitializeComponent();
            if (!Merge(argBootloaderFilePath, argApplicationFilePath, argMergeFilePath, Convert.ToInt32(argBootloaderSize)))
            {
                MessageBox.Show("Unable To Export Boot Loader File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           
            closeeverything();
        }
        public frmBootLoader(string motFilePath, string fwidentifier, string OPbinFileName)
        {
            InitializeComponent();
            if (!ConvertMot2Bin(motFilePath, fwidentifier, OPbinFileName))
            {
                MessageBox.Show("Unable To Export BIN File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            closeeverything();
        }

        void closeeverything()
        {

            if (System.Windows.Forms.Application.MessageLoop)
            {
                System.Windows.Forms.Application.Exit();
            }
            else
            {
                System.Environment.Exit(1);
            }

        }

        public static bool Merge(string BootloaderFilePath, string ApplicationFilePath, string MergeFilePath, int BootloaderSize)
        {
            try
            {
                string TempFilename = System.IO.Path.GetTempFileName();
                bool Result = false;

                if ((!File.Exists(BootloaderFilePath)) || (!File.Exists(ApplicationFilePath)))
                {
                    return Result;
                }
                if ((CheckHexFile(BootloaderFilePath) == 0) || (CheckHexFile(ApplicationFilePath) == 0))
                {
                    return Result;
                }

                if (!File.Exists(TempFilename))
                {
                    File.Create(TempFilename);
                }
                File.WriteAllText(TempFilename, String.Empty);

                int Address = 0;
                int BaseAddr = 0;
                bool readingComplete = false;
                bool appFound = false;
                bool bootFound = false;

                StreamReader bootReader1 = new StreamReader(BootloaderFilePath);
                StreamReader appReader = new StreamReader(ApplicationFilePath);
                TextWriter writer = new StreamWriter(TempFilename);

                while (readingComplete == false)
                {
                    string str = bootReader1.ReadLine();
                    int strLen = str.Length;

                    byte[] utf8 = System.Text.Encoding.UTF8.GetBytes(str);
                    for (int i = 1; i < utf8.Length; i++)
                    {
                        utf8[i] = GetHexVal(utf8[i]);
                    }

                    byte[] arr = new byte[(utf8.Length - 1) / 2];

                    for (int i = 1; i < utf8.Length; i += 2)
                    {
                        arr[i / 2] = (byte)((utf8[i] << 4) + utf8[i + 1]);
                    }

                    int DataSize = arr[0];
                    int addr = (int)(((int)arr[1] << 8) + arr[2]);
                    int RecordType = arr[3];

                    if (RecordType == 0x02)
                    {
                        BaseAddr = (int)((((int)arr[4] << 8) + arr[5]) << 4);
                    }

                    Address = BaseAddr + addr;

                    if (Address < BootloaderSize)
                    {
                        if ((Address + DataSize) < BootloaderSize)
                        {
                            writer.WriteLine(str);
                            bootFound = true;
                        }
                        else
                        {
                            int requiredData = BootloaderSize - Address;
                            byte[] temp_buff = new byte[5 + requiredData];

                            temp_buff[0] = (byte)requiredData;
                            temp_buff[1] = (byte)(addr >> 8);
                            temp_buff[2] = (byte)addr;
                            temp_buff[3] = 0x00;
                            for (int i = 4; i < temp_buff.Length - 1; i++)
                            {
                                temp_buff[i] = arr[i];
                            }
                            temp_buff[temp_buff.Length - 1] = 0;
                            temp_buff[temp_buff.Length - 1] = GetIntelHexCrc(temp_buff);
                            string temp_str = ":";
                            for (int i = 0; i < temp_buff.Length; i++)
                            {
                                temp_str += (temp_buff[i] / 16).ToString("X");
                                temp_str += (temp_buff[i] % 16).ToString("X");
                            }
                            writer.WriteLine(temp_str);
                            readingComplete = true;
                        }
                    }
                    else
                    {
                        readingComplete = true;
                    }
                }

                readingComplete = false;
                BaseAddr = 0;

                while (readingComplete == false)
                {
                    string str = appReader.ReadLine();
                    int strLen = str.Length;

                    byte[] utf8 = System.Text.Encoding.UTF8.GetBytes(str);
                    for (int i = 1; i < utf8.Length; i++)
                    {
                        utf8[i] = GetHexVal(utf8[i]);
                    }

                    byte[] arr = new byte[(utf8.Length - 1) / 2];

                    for (int i = 1; i < utf8.Length; i += 2)
                    {
                        arr[i / 2] = (byte)((utf8[i] << 4) + utf8[i + 1]);
                    }

                    int DataSize = arr[0];
                    int addr = (int)(((int)arr[1] << 8) + arr[2]);
                    int RecordType = arr[3];

                    if (RecordType == 0x02)
                    {
                        BaseAddr = (int)((((int)arr[4] << 8) + arr[5]) << 4);
                    }

                    Address = BaseAddr + addr;

                    if (Address == BootloaderSize)
                    {
                        appFound = true;
                    }

                    if (appFound == true)
                    {
                        writer.WriteLine(str);
                    }

                    if (RecordType == 0x01)
                    {
                        readingComplete = true;
                    }
                }


                bootReader1.Close();
                appReader.Close();
                writer.Close();

                if ((appFound) && (bootFound))
                {
                    StreamReader rd = new StreamReader(TempFilename);
                    TextWriter wr = new StreamWriter(MergeFilePath);
                    string fileData = rd.ReadToEnd();
                    wr.Write(fileData);
                    rd.Close();
                    wr.Close();
                    Result = true;
                }

                if (File.Exists(TempFilename))
                {
                    File.Delete(TempFilename);
                }

                return Result;
            }
            catch (Exception Ex)
            {

                return false;
            }
           
            
        }

        private static byte GetHexVal(byte hex)
        {
            int val = (int)hex;
            val = val - (val < 58 ? 48 : 55);
            return (byte)val;
        }

        private static byte GetIntelHexCrc(byte[] data)
        {
            byte crc = 0;
            int sum = 0;
            for (int i = 0; i < data.Length; i++)
            {
                sum += data[i];
            }
            sum = ~sum;
            sum = sum & 0xff;
            crc = (byte)(sum + 1);
            return crc;
        }

        private static int CheckHexFile(string file)
        {
            int size = 0;
            bool readingComplete = false;
            int Address = 0, BaseAddr = 0;

            StreamReader reader = new StreamReader(file);

            while ((readingComplete == false) && (!reader.EndOfStream))
            {
                string str = reader.ReadLine();
                int strLen = str.Length;

                byte[] utf8 = System.Text.Encoding.UTF8.GetBytes(str);
                for (int i = 1; i < utf8.Length; i++)
                {
                    utf8[i] = GetHexVal(utf8[i]);
                }

                byte[] arr = new byte[(utf8.Length - 1) / 2];

                for (int i = 1; i < utf8.Length; i += 2)
                {
                    arr[i / 2] = (byte)((utf8[i] << 4) + utf8[i + 1]);
                }

                int DataSize = arr[0];
                int addr = ((int)arr[1] << 8) + arr[2];
                int RecordType = arr[3];
                byte checksum = arr[arr.Length - 1];
                byte[] temp_buf = new byte[arr.Length - 1];
                Array.Copy(arr, 0, temp_buf, 0, temp_buf.Length);

                byte calculatedCrc = GetIntelHexCrc(temp_buf);

                Address = BaseAddr + addr;

                if (calculatedCrc != checksum)
                {
                    size = 0;
                    readingComplete = true;
                }

                if (RecordType == 0x00)
                {
                    size = Address + DataSize;
                }

                if (RecordType == 0x01)
                {
                    readingComplete = true;
                }
                if (RecordType == 0x02)
                {
                    BaseAddr = (int)((((int)arr[4] << 8) + arr[5]) << 4);
                }
            }

            reader.Close();
            readingComplete = false;

            return size;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private static bool ConvertMot2Bin(string motFilePath, string imageIdentifier, string OPbinFileName)
        {
            string ipFilepath = "";
            try
            {
                Application.DoEvents();
                FileInfo fInfo = new FileInfo(motFilePath);
                string FileDirectoryPath = fInfo.DirectoryName;
                string seletedfileextention = fInfo.Extension;
                /*--------------------------Exporting Mot 2 Bin--------------------------------*/
                ProcessStartInfo procInfo = new ProcessStartInfo();
                procInfo.FileName = AppDomain.CurrentDomain.BaseDirectory + "mot2bin.exe";
                procInfo.Arguments = motFilePath;
                Process.Start(procInfo);
                /*--------------------------Exporting Bin 2 Bin with Header---------------------*/
                ipFilepath = motFilePath.Replace(seletedfileextention, ".bin");
                //---------------------Wait for temp file to create-------------------------
                Application.DoEvents();
                if (!File.Exists(ipFilepath)) System.Threading.Thread.Sleep(1000);
                Application.DoEvents();
                if (!File.Exists(ipFilepath)) System.Threading.Thread.Sleep(1000);
                Application.DoEvents();
                if (!File.Exists(ipFilepath)) System.Threading.Thread.Sleep(1000);
                Application.DoEvents();
                //---------------------Wait for temp file to create-------------------------
                byte[] Tempinputfiledata = File.ReadAllBytes(ipFilepath);
                int totalLen = Tempinputfiledata.Length;
                List<byte> imgfooter = new List<byte>();
                List<byte> imgcrc = new List<byte>();
                string strfiledata = string.Join(string.Empty, Array.ConvertAll(Tempinputfiledata, b => b.ToString("X2")));
                int test = strfiledata.Length;
                string lbfilesize = Tempinputfiledata.Length.ToString();
                CRC16 objcrc16 = new CRC16(CRC16.Crc16Mode.CcittKermit);
                string txtcrc = crc32.ComputeCRC(CRC16.ConvertStrToByte(strfiledata).ToArray()).ToString("X8");
                imgcrc.AddRange(CRC16.ConvertStrToByte(txtcrc));
                /*----------------------------------Export---------------------------------------*/
                Application.DoEvents();
                uint myfilesize = uint.Parse(lbfilesize);
                byte[] bytesfile = BitConverter.GetBytes(myfilesize);
                string filename = FileDirectoryPath + "\\" + OPbinFileName;
                Array.Reverse(bytesfile);
                int icrc = int.Parse(txtcrc, System.Globalization.NumberStyles.HexNumber);
                byte[] bytescrc = BitConverter.GetBytes(icrc);
                char[] arridentifier = (imageIdentifier + "FFFFFFFFFF").ToCharArray();//--6+10 Byte
                Array.Reverse(bytescrc);
                List<byte> btemp = CRC16.ConvertStrToByte(strfiledata);
                var bw = new BinaryWriter(File.Open(filename, FileMode.OpenOrCreate));
                byte[] fileHeaderVersionConstant = new byte[] { 0x01 };
                byte[] fileHeaderFILLConstant = new byte[] { 0x04 };

                bw.Write(fileHeaderVersionConstant);
                bw.Write(fileHeaderFILLConstant);
                bw.Write(bytescrc);
                bw.Write(arridentifier);
                bw.Write((byte)bytesfile.Length); //---Data Length
                bw.Write(bytesfile); //---Data Length
                bw.Write(btemp.ToArray());
                bw.Close();
                return true;
               
            }
            catch (Exception)
            {
               return false;
            }
            finally
            {
                System.Threading.Thread.Sleep(1000);
                Application.DoEvents();
                Application.DoEvents();
                System.Threading.Thread.Sleep(1000);
                Application.DoEvents();
                if (File.Exists(ipFilepath)) File.Delete(ipFilepath);
            }
          }
             
        

    }
}
