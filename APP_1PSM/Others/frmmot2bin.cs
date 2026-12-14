using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using Utilities;
namespace App_1Phase.Others
{
    public partial class frmmot2bin : Form
    {
        string exportfilePath = string.Empty;
        public frmmot2bin()
        {
            InitializeComponent();
        }

        private void btnMerge_Click(object sender, EventArgs e)
        {
            lblmsg.Text = "";
            try
            {
                ProcessStartInfo procInfo = new ProcessStartInfo();
                procInfo.FileName = AppDomain.CurrentDomain.BaseDirectory + "LNGBootLoaderMerger.exe";
                procInfo.Arguments = txtmotFile.Text + " " + txtimageidentifier.Text + " " + txtoutputFile.Text;
                Process.Start(procInfo);
                lblmsg.ForeColor = Color.Green;
                lblmsg.Text = txtoutputFile.Text + " File Exported at selected Path !";

            }
            catch (Exception ex)
            {
                lblmsg.ForeColor = Color.Red;
                lblmsg.Text = "Unable To Export Bin File !";
                MessageBox.Show("Unable To Export Bin File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



            /*--------------------Source Based Implementation-----------------------------------------
            lblmsg.Text = "";
            lblmsg.Text = "";
            string ipFilepath = "";
            lblmsg.ForeColor = Color.Green;
            
            try
            {
                lblmsg.Text = "Converting *.MOT 2 *.BIN.....";
                Application.DoEvents();
                FileInfo fInfo = new FileInfo(txtmotFile.Text);
                string FileDirectoryPath = fInfo.DirectoryName;
               
                string seletedfileextention = fInfo.Extension;
                //--------------------------Exporting Mot 2 Bin--------------------------------
                ProcessStartInfo procInfo = new ProcessStartInfo();
                procInfo.FileName = AppDomain.CurrentDomain.BaseDirectory + "mot2bin.exe";
                procInfo.Arguments = txtmotFile.Text;
                Process.Start(procInfo);
                //--------------------------Exporting Bin 2 Bin with Header---------------------

             
                ipFilepath = txtmotFile.Text.Replace(seletedfileextention, ".bin");
                //---------------------Wait for temp file to create-------------------------
                lblmsg.Text = "Processing Bin File.....";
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
                Utilities.CRC16 objcrc16 = new Utilities.CRC16(CRC16.Crc16Mode.CcittKermit);
                string txtcrc = Utilities.crc32.ComputeCRC(DLMSDataStracture.ConvertStrToByte(strfiledata).ToArray()).ToString("X8");
                imgcrc.AddRange(DLMSDataStracture.ConvertStrToByte(txtcrc));
                //----------------------------------Export---------------------------------------
                lblmsg.Text = "Converting *.Bin 2 *.BIN Headered.....";
                Application.DoEvents();
                uint myfilesize = uint.Parse(lbfilesize);
                byte[] bytesfile = BitConverter.GetBytes(myfilesize);
                string filename = FileDirectoryPath + "\\" + txtoutputFile.Text;
                Array.Reverse(bytesfile);
                int icrc = int.Parse(txtcrc, System.Globalization.NumberStyles.HexNumber);
                byte[] bytescrc = BitConverter.GetBytes(icrc);
                char[] arridentifier = (txtimageidentifier.Text + "FFFFFFFFFF").ToCharArray();//--6+10 Byte
                Array.Reverse(bytescrc);
                List<byte> btemp = DLMSDataStracture.ConvertStrToByte(strfiledata);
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
                //-------------------------------------End---------------------------------------
                lblmsg.ForeColor = Color.Green;
                lblmsg.Text = txtoutputFile.Text + " File Exported at selected Path !";
                Application.DoEvents();
            }
            catch (Exception ex)
            {
                lblmsg.ForeColor = Color.Red;
                lblmsg.Text = "Unable To Export BIN File !";
                MessageBox.Show("Unable To Export BIN File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                System.Threading.Thread.Sleep(1000);
                Application.DoEvents();
                //lblmsg.Text = "Closing objects.....";
                Application.DoEvents();
                System.Threading.Thread.Sleep(1000);
                Application.DoEvents();
                if (File.Exists(ipFilepath)) File.Delete(ipFilepath);
            }
           */
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
 
        private void btnBrowseBootloaderFile_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Firmware Files(*.mot)|*.mot";
            openFileDialog1.Title = "Firmware Files";
            openFileDialog1.FileName = "";
            if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
            txtmotFile.Text = openFileDialog1.FileName;
        }
        
        private void txtBootLoaderSize_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void frmMergeBootLoader_Load(object sender, EventArgs e)
        {
            lblmsg.Text = "";
        }
    }
}
