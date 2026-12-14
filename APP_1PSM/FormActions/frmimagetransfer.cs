using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using Utilities;
using ApplicationInterface;
using System.Threading;
using System.Diagnostics;

namespace App_1Phase.FormActions
{
    public partial class frmimagetransfer : Form
    {
        imageoptimiser objimgopt = new imageoptimiser();
        string strfiledatatx;
        string strfiledata;
        bool statuscontrol;
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        LayerInterface objLI = new LayerInterface();
        TextBox[] controllist;
        bool isthreadstop;
        string myfooter;
        List<byte> imgcrc = new List<byte>();
        List<byte> imgfooter = new List<byte>();
        public List<string> ImageTransferStatusEnum = new List<string>();
        string stepcrc;
        int iselected;
        public GlobalVariable.METERTYPE metertype;
        AppSettings objappSettings = new AppSettings();
        /// <summary>
        /// ENUM : IMAGE_TRANSFER_STATUS
        /// </summary>
        public enum IMAGE_TRANSFER_STATUS
        {
            IMGAE_TRANSFER_NOT_INITIATED = 0,
            IMAGE_TRANSFER_INITIATED,
            IMAGE_VERIFICATION_INITIATED,
            IMAGE_VERIFICATION_SUCCESSFULLY,
            IMAGE_VERIFICATION_FAILED,
            IMAGE_ACTIVICATION_INITIATED,
            IMAGE_ACTIVICATION_SUCCESSFULLY,
            IMAGE_ACTIVICATION_FAILED,
        }

        /// <summary>
        /// Constructor
        /// </summary>
        public frmimagetransfer(bool IsExportImageFile)
        {
            InitializeComponent();
            if (IsExportImageFile) { gpimgcontrol.Visible = false; btnStoptn.Visible = false; }
            else { gpimgcontrol.Visible = true; btnStoptn.Visible = true; }
        }

        /// <summary>
        /// Method Name :   btnbrowse_Click
        /// Purpose :       This method is used to load , format and display the image file for 1P and 3P meters
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnbrowse_Click(object sender, EventArgs e)
        {
            try
            {   
                btnbrowse.Enabled = false;
                btnimageblocksize.Enabled = false;
                txtimageidentifier.Enabled = true;
                rdstartfmselected.Enabled = true;
                gpimgcontrol.Enabled = false;
                btnStoptn.Enabled = false;
                if (objappSettings.GetMeterMode() > 1) openImageFileDialog.Filter = "HEX/MOT/TEXT|*.hex; *.mot; *.txt;";
                else openImageFileDialog.Filter = "HEX/MOT/TEXT/BIN|*.hex; *.mot; *.txt; *.bin;";
                if (openImageFileDialog.ShowDialog() == DialogResult.OK)
                {
                    if (openImageFileDialog.FileNames[0].Contains("mot"))
                    {
                        metertype = GlobalVariable.METERTYPE.E350;
                        // LGZ-SM_110-000.047
                        //txtimageidentifier.Text = "LGZ-SM_110-000.047";
                        txtimageidentifier.MaxLength = txtimageidentifier.TextLength;
                        btnblocktxstatus.Enabled = false;
                        btnimgactivation.Enabled = false;
                        objLI.DisplayStatusMsg("", false);
                        lbstatus.Text = "Loading Image File, Please wait . . . .";
                        lbstatus.ForeColor = Color.Black;
                        Application.DoEvents();
                        richTextBox1.Text = openImageFileDialog.FileName;

                        // load and decrypt the mot file provided by 1P meters
                        if (!parsemotfile())
                        {
                            lbstatus.Text = "Error in file uploading";
                            lbstatus.ForeColor = Color.Red;
                            return;
                        }

                        lbstatus.ForeColor = Color.Black;

                        btnexport.Enabled = true;

                        // connect to meter command send here
                        objLI.AssociationDisconnect();
                        if (!objLI.ConnectToMeter())
                        {
                            lbstatus.Text = args.msg;
                            return;
                        }
                        this.Cursor = Cursors.WaitCursor;

                        // read image block size to update the data gridview
                        if (!ReadImageBlockSize())
                        {
                            lbstatus.Text = args.msg;
                            return;
                        }

                        //generate the complete data as string with step crc
                        strfiledatatx = stepcrc + strfiledata;

                        // update the datagridview
                        updatelist(strfiledatatx, int.Parse(txtpktsize.Text));

                        btnexport.Enabled = true;

                        lbstatus.Text = "Image File Loaded successfully !";

                        objLI.DisplayStatusMsg("Image File Loaded successfully !", false);


                    }
                    else if (openImageFileDialog.FileNames[0].Contains("txt"))
                    {

                        metertype = GlobalVariable.METERTYPE.E450;
                        //txtimageidentifier.Text = "12345678";
                        //txtimageidentifier.MaxLength = 8;
                        btnblocktxstatus.Enabled = true;
                        btnimgactivation.Enabled = true;
                        objLI.DisplayStatusMsg("", false);
                        lbstatus.Text = "Loading Image File, Please wait . . . .";
                        lbstatus.ForeColor = Color.Black;
                        Application.DoEvents();
                        richTextBox1.Text = openImageFileDialog.FileName;

                        // load and decrypt the image file provided by 3P meters
                        if (!parsetxtfile())
                        {
                            lbstatus.Text = "Error in Loading Image File !";
                            lbstatus.ForeColor = Color.Red;
                            return;
                        }

                        btnexport.Enabled = true;

                        lbstatus.Text = "Image File Loaded successfully !";
                        lbstatus.ForeColor = Color.Black;
                        btnimgcorrection.Enabled = true;

                        // connect to meter command send here
                        objLI.AssociationDisconnect();
                        if (!objLI.ConnectToMeter()) return;
                        this.Cursor = Cursors.WaitCursor;

                        // read image block size to update the data gridview
                        if (!ReadImageBlockSize()) return;

                        //generate the complete data as string with step crc
                        //strfiledatatx = stepcrc + strfiledata;
                        strfiledatatx = strfiledata;

                        // update the datagridview
                        updatelist(strfiledatatx, int.Parse(txtpktsize.Text));

                        btnexport.Enabled = true;

                        objLI.DisplayStatusMsg("", false);
                    }
                    else if (openImageFileDialog.FileNames[0].Contains("hex"))
                    {

                        metertype = GlobalVariable.METERTYPE.E350;
                        //txtimageidentifier.Text = "12345678";
                        //txtimageidentifier.MaxLength = 8;
                        btnblocktxstatus.Enabled = true;
                        btnimgactivation.Enabled = true;
                        objLI.DisplayStatusMsg("", false);
                        lbstatus.Text = "Loading Image File, Please wait . . . .";
                        lbstatus.ForeColor = Color.Black;
                        Application.DoEvents();
                        richTextBox1.Text = openImageFileDialog.FileName;

                        // load and decrypt the image Hex file provided by 1P meters
                        if (!parsehexfile())
                        {
                            lbstatus.Text = "Error in Loading Image File !";
                            lbstatus.ForeColor = Color.Red;
                            return;
                        }

                        btnexport.Enabled = true;

                        lbstatus.Text = "Image File Loaded successfully !";
                        lbstatus.ForeColor = Color.Black;
                        btnimgcorrection.Enabled = true;

                        // connect to meter command send here
                        objLI.AssociationDisconnect();
                       if (!objLI.ConnectToMeter()) return;
                        this.Cursor = Cursors.WaitCursor;

                        // read image block size to update the data gridview
                       if (!ReadImageBlockSize()) return;

                        //generate the complete data as string with step crc
                        //strfiledatatx = stepcrc + strfiledata;
                        strfiledatatx = strfiledata;

                        // update the datagridview
                        updatelist(strfiledatatx, int.Parse(txtpktsize.Text));

                        btnexport.Enabled = true;

                        objLI.DisplayStatusMsg("", false);
                    }
                    else if (openImageFileDialog.FileNames[0].Contains("bin"))
                    {
                        if (objappSettings.GetMeterMode() == 1) //---Meter Type 1P DLMS NON-AMI
                        {
                            richTextBox1.Text = openImageFileDialog.FileName;
                            metertype = GlobalVariable.METERTYPE.E150;
                            parsebinfileForE150();
                            lbstatus.Text = "Image File Uploaded !";
                            btnexport.Enabled = true;
                            return;
                        }
                        metertype = GlobalVariable.METERTYPE.E350;
                        //txtimageidentifier.Text = "12345678";
                        //txtimageidentifier.MaxLength = 8;
                        btnblocktxstatus.Enabled = true;
                        btnimgactivation.Enabled = true;
                        objLI.DisplayStatusMsg("", false);
                        lbstatus.Text = "Loading Image File, Please wait . . . .";
                        lbstatus.ForeColor = Color.Black;
                        Application.DoEvents();
                        richTextBox1.Text = openImageFileDialog.FileName;

                        // load and decrypt the image Hex file provided by 1P meters
                        if (!parsebinfile())
                        {
                            lbstatus.Text = "Error in Loading Image File !";
                            lbstatus.ForeColor = Color.Red;
                            return;
                        }

                        btnexport.Enabled = true;

                        lbstatus.Text = "Image File Loaded successfully !";
                        lbstatus.ForeColor = Color.Black;
                        btnimgcorrection.Enabled = true;

                        // connect to meter command send here
                        objLI.AssociationDisconnect();
                        if (!objLI.ConnectToMeter()) return;
                        this.Cursor = Cursors.WaitCursor;

                        // read image block size to update the data gridview
                        if (!ReadImageBlockSize()) return;

                        //generate the complete data as string with step crc
                        //strfiledatatx = stepcrc + strfiledata;
                        strfiledatatx = strfiledata;

                        // update the datagridview
                        updatelist(strfiledatatx, int.Parse(txtpktsize.Text));

                        btnexport.Enabled = true;

                        objLI.DisplayStatusMsg("", false);
                    }
                }
            }
            catch (System.Exception)
            {
                lbstatus.Text = "Error in Loading Image File !";
                lbstatus.ForeColor = Color.Red;
            }
            finally
            {
                objLI.AssociationDisconnect();
                btnbrowse.Enabled = true;
                btnimageblocksize.Enabled = true;
                gpimgcontrol.Enabled = true;
                this.Cursor = Cursors.Arrow;
            }


        }

        private void frmimagetransfer_Load(object sender, EventArgs e)
        {
            //openImageFileDialog.InitialDirectory = @"C:\";
            openImageFileDialog.Title = "Select Image File";
            controllist = new TextBox[] { txtpktsize };
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            statuscontrol = false;
            ImageTransferStatusEnum.Add("Image transfer not initiated");
            ImageTransferStatusEnum.Add("Image transfer initiated");
            ImageTransferStatusEnum.Add("Image verification initiated");
            ImageTransferStatusEnum.Add("Image verification successful");
            ImageTransferStatusEnum.Add("Image verification failed");
            ImageTransferStatusEnum.Add("Image activation initiated");
            ImageTransferStatusEnum.Add("Image activation successful");
            ImageTransferStatusEnum.Add("Image activation failed");
            btnimgcorrection.Enabled = false;
            gpoptional.Visible = false;
            panel2.Location = new Point(panel2.Location.X, 430);
            //this.Height = 480;
            rdstartfmselected.Enabled = true;
            // rdimgfirstnottxblockno.Enabled = false;
            btnexport.Enabled = false;
            rdgetimgtoactivateinfo.Text = "Get Image To Activate Info";
                            
            if (objappSettings.GetMeterMode() == 0)
            {
                metertype = GlobalVariable.METERTYPE.E350;
                //txtimageidentifier.Text = "LGZ-SM_110-000.047";
                txtimageidentifier.Text = "LGZ-SM0110-B1010100010000-00.000.14";
                txtimageidentifier.MaxLength = txtimageidentifier.TextLength;
                rdstartfmselected.Enabled = false;
                rdimgfirstnottxblockno.Enabled = true;
                rdgetimgtoactivateinfo.Text = "Image To Activate Info";
            }
            else if (objappSettings.GetMeterMode() == 1)//---Meter Type 1P DLMS NON-AMI
            {
             
                metertype = GlobalVariable.METERTYPE.E150;
                txtimageidentifier.Text = "53.50A";
                txtimageidentifier.MaxLength = txtimageidentifier.TextLength;
                //btnexport.Enabled = true;
                btnWoExport.Visible = false;
            }
            else
            {
                metertype = GlobalVariable.METERTYPE.E450;
                txtimageidentifier.Text = "LGZ-SM_310-B1110111010000-01.001.00";
                txtimageidentifier.MaxLength = txtimageidentifier.TextLength;
                btnexport.Enabled = true;
            }
             

        }

        private void btnimageblocksize_Click(object sender, EventArgs e)
        {
            try
            {
               
                if (dataGridView1.RowCount < 1)
                {
                    MessageBox.Show("Image file not available", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                
                if (!timerimagetrasfer.Enabled)
                {
                    // if not run the timer and update labels
                    gpimgcontrol.Enabled = false;
                    timerimagetrasfer.Interval = 20;
                    btnbrowse.Enabled = false;
                    lbstatus.ForeColor = Color.Black;
                    lbstatus.Text = "Data Transfer Initiate...";
                    Application.DoEvents();
                    statuscontrol = false;
                    lbstatus.ForeColor = Color.Black;
                    txtimageidentifier.Enabled = false;
                    txtpktsize.Enabled = false;
                    strfiledatatx = "";
                    this.Cursor = Cursors.WaitCursor;
                    // connect to meter
                    objLI.AssociationDisconnect();
                    if (!objLI.ConnectToMeter()) return;

                    // Init request
                    //if (!objLI.WriteDataToMeter(DLMSDataStracture.ImageTransfer.ImageTransferInitMethodID, DLMSDataStracture.ImageTransfer.ImageTransferOBIS, DLMSDataStracture.ImageTransfer.ImageTransferClassID, DLMSDataStracture.ImageTransfer.ImageTransferInittypeofdata, DLMSDataStracture.ImageTransfer.ImageTransferInitdatalength, getimageInitBuffer(), DLMSDataStracture.DataStractureRequest.ActionRequest_Normal))
                    //{
                    //    txtimageidentifier.Enabled = true;
                    //    return;
                    //}
                    // Start Timer
                    timerimagetrasfer.Enabled = true;

                    // Set count to zero
                    iselected = 0;
                  
                }
                else
                {
                    // if timer is running stop it and update the labels and controls
                    timerimagetrasfer.Enabled = false;
                    Application.DoEvents();
                }
            }
            catch (System.Exception)
            {
                objLI.DisplayStatusMsg("Error", false);
               
            }
            finally
            {
               
                btnbrowse.Enabled = true;
                this.Cursor = Cursors.Arrow;
                gpimgcontrol.Enabled = true;
                lbstatus.Text = args.msg;
                objLI.DisplayStatusMsg(args.msg, false);
            }

        }

        private bool parsemotfile()
        {
            try
            {
                myfooter = "";
                StreamReader streamReader = new StreamReader(openImageFileDialog.FileName, Encoding.UTF8);
                string text = streamReader.ReadToEnd();
                streamReader.Close();
                text = text.Replace("\r", "");
                imgfooter.Clear();
                imgcrc.Clear();
                string[] mydataarr = text.Split('\n');
                strfiledata = "";
                for (int i = 0; i < mydataarr.Count(); i++)
                {
                    if (mydataarr[i].Contains("S2"))
                    {
                        string strtemp = mydataarr[i].Replace("S2", "");
                        strfiledata += strtemp;
                    }
                }
                lbfilesize.Text = (strfiledata.Length / 2).ToString();
                txtcrc.Text = Crc8.ComputeChecksum(DLMSDataStracture.ConvertStrToByte(strfiledata + myfooter).ToArray()).ToString("X8");
                imgcrc.AddRange(DLMSDataStracture.ConvertStrToByte(txtcrc.Text));
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
        }

        private bool parsetxtfile()
        {
            try
            {
                StreamReader streamReader = new StreamReader(openImageFileDialog.FileName, Encoding.UTF8);
                string text = streamReader.ReadToEnd();
                string text1 = text;

                text = text.Replace(":", "");
                text = text.Replace("\r\n", "");

                // txtcrc.Text = Utilities.crc32.ComputeCRC(convertstrtobyte(text).ToArray()).ToString("X8");

                streamReader.Close();
                strfiledata = "";
                btnimgcorrection_Click(null, null);
                List<string> datalist = new List<string>();


                datalist.AddRange(strfiledata.Split('\n'));

                datalist = imgoptimiser(datalist);
                //  datalist.AddRange(text.Split(':'));

                strfiledata = "";

                for (int i = 0; i < datalist.Count; i++)
                {
                    // if (datalist[i].Length % 2 != 0) MessageBox.Show("");
                    strfiledata += datalist[i];
                }

                //  text = strfiledata.Replace(":", "");
                //  text = strfiledata.Replace("\r\n", "");
                //  strfiledata = text;

                strfiledata = strfiledata.Replace("\n", "");
                strfiledata = strfiledata.Replace("\r", "");
                strfiledata = strfiledata.Replace("\r\n", "");

                txtcrc.Text = Utilities.crc32.ComputeCRC(DLMSDataStracture.ConvertStrToByte(strfiledata).ToArray()).ToString("X8");
                lbfilesize.Text = (strfiledata.Length / 2).ToString();

                //txtcrc.Text = Utilities.crc32.ComputeCRC(DLMSDataStracture.ConvertStrToByte(strfiledata).ToArray()).ToString("X8");

              

                calculateStepCRC(datalist);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

        }

        private bool parsehexfile()
        {
            try
            {
                IECLayerInterface objiecLI = new IECLayerInterface();
                myfooter = "";
                StreamReader streamReader = new StreamReader(openImageFileDialog.FileName, Encoding.UTF8);
                string text = streamReader.ReadToEnd();
                streamReader.Close();
                text = text.Replace("\r", "");
                imgfooter.Clear();
                imgcrc.Clear();
                string[] mydataarr = text.Split('\n');
                strfiledata = "";
                int prevAddressByte = 0;
                int flagByte = 0;
                int baseAddress = 0;
                for (int i = 0; i < mydataarr.Count(); i++)
                {
                    if (mydataarr[i].Contains(":"))
                    {
                        string temprawdata = "";
                        string strtemp = mydataarr[i].Replace(":", "");
                        int lenofInfo = Convert.ToInt32(strtemp.Substring(0, 2),16);
                        int addressByte = Convert.ToInt32(strtemp.Substring(2, 4), 16);
                        addressByte += baseAddress;
                        //if (addressByte == 0x12E1E) { }
                        if (flagByte == 2)
                        {
                            baseAddress = prevAddressByte * 16;
                            strfiledata = strfiledata.PadRight((baseAddress) * 2, 'F');
                        }
                        else if (flagByte == 0)
                        {
                            strfiledata = strfiledata.PadRight((addressByte) * 2, 'F');
                        }

                        flagByte = Convert.ToInt32(strtemp.Substring(6, 2), 16);
                        int crcByte = Convert.ToInt32(strtemp.Substring(strtemp.Length -2 , 2), 16);
                        //latflagByte = flagByte;
                        if (flagByte == 0) temprawdata = strtemp.Substring(8, lenofInfo * 2);
                        else if (flagByte == 1) { break; } //--Last Packet
                        else if (flagByte == 2) { prevAddressByte = Convert.ToInt32(strtemp.Substring(8, 4), 16);  } //--Next packet addres index * 16 and padd with FF till this calculated address
                        else { return false; }
                        if (!IsValidPacketCRC(strtemp.Substring(0, strtemp.Length - 2), (byte)crcByte))
                        {
                            MessageBox.Show("Invalid Packet !" + "\n" + "Packet CRC not Matched !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return false;
                        }
                        strfiledata += temprawdata;
                    }
                }

               lbfilesize.Text = (strfiledata.Length / 2).ToString();
               Utilities.CRC16 objcrc16 = new Utilities.CRC16(CRC16.Crc16Mode.CcittKermit);
               txtcrc.Text = objcrc16.ComputeChecksum(DLMSDataStracture.ConvertStrToByte(strfiledata + myfooter).ToArray()).ToString("X8");
               imgcrc.AddRange(DLMSDataStracture.ConvertStrToByte(txtcrc.Text));
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
        }

        private bool parsebinfile()
        {
            try
            {
                IECLayerInterface objiecLI = new IECLayerInterface();
                myfooter = "";
                byte[] Tempinputfiledata=File.ReadAllBytes(openImageFileDialog.FileName);
                //int startArrayIndex = 8 * 1024;//---Actual Data strart after 8K bytes
                int startArrayIndex = 10 * 1024;//---Actual Data strart after 8K bytes change as per manish and vikash raj
                byte[] inputfiledata = new byte[(Tempinputfiledata.Length) - (startArrayIndex)];
                Array.Copy(Tempinputfiledata, startArrayIndex, inputfiledata, 0, Tempinputfiledata.Length - (startArrayIndex));
                imgfooter.Clear();
                imgcrc.Clear();
                strfiledata = string.Join(string.Empty, Array.ConvertAll(inputfiledata, b => b.ToString("X2")));
                int test = strfiledata.Length;
                lbfilesize.Text = inputfiledata.Length.ToString();// (strfiledata.Length / 2).ToString();
                Utilities.CRC16 objcrc16 = new Utilities.CRC16(CRC16.Crc16Mode.CcittKermit);
                txtcrc.Text = Utilities.crc32.ComputeCRC(DLMSDataStracture.ConvertStrToByte(strfiledata).ToArray()).ToString("X8");
                imgcrc.AddRange(DLMSDataStracture.ConvertStrToByte(txtcrc.Text));
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
        }

        private bool parsebinfileForE150()
        {
            try
            {
                IECLayerInterface objiecLI = new IECLayerInterface();
                myfooter = "";
                byte[] Tempinputfiledata = File.ReadAllBytes(openImageFileDialog.FileName);
                int totalLen = Tempinputfiledata.Length;
               // byte[] inputfiledata = new byte[totalLen];
               // byte[] bytes = Encoding.ASCII.GetBytes(txtimageidentifier.Text.Trim()); 
               // Array.Copy(bytes, 0, inputfiledata, 0, bytes.Length);
               // Array.Copy(Tempinputfiledata, 0, inputfiledata, 0, Tempinputfiledata.Length);
                imgfooter.Clear();
                imgcrc.Clear();
                strfiledata = string.Join(string.Empty, Array.ConvertAll(Tempinputfiledata, b => b.ToString("X2")));
                int test = strfiledata.Length;
                lbfilesize.Text = Tempinputfiledata.Length.ToString();
                Utilities.CRC16 objcrc16 = new Utilities.CRC16(CRC16.Crc16Mode.CcittKermit);
                txtcrc.Text = Utilities.crc32.ComputeCRC(DLMSDataStracture.ConvertStrToByte(strfiledata).ToArray()).ToString("X8");
                imgcrc.AddRange(DLMSDataStracture.ConvertStrToByte(txtcrc.Text));
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
        }

        private bool IsValidPacketCRC (string RecInpData,byte pcktCRC)
        {
            try
            {
                int Bcc = 0;
                byte[] bytelist = Enumerable.Range(0, RecInpData.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(RecInpData.Substring(x, 2), 16))
                             .ToArray();



               foreach (byte b in bytelist) { Bcc += b; }
                
                string strtemp = Bcc.ToString("X8");
                byte comp2nd = (byte)~(Convert.ToInt32(strtemp.Substring(strtemp.Length - 2), 16) - 1);
                if (comp2nd == pcktCRC) return true;
                else return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static byte[] StringToByteArray(string hex)
        {
            return Enumerable.Range(0, hex.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                             .ToArray();
        }

        

        private void calculateStepCRC(List<string> datalist)
        {
            stepcrc = "";
            uint datacrc = 0xffffffff;
            
            try
            {
                for (int i = 0; i < datalist.Count-1; i++)
                {
                    string strdata1 = datalist[i];
                    strdata1 = strdata1.Replace("\r", "");
                    string straddtype = strdata1.Substring(6, 2);
                    if (straddtype != "00") continue;
                    int istartlen = 8;
                    int iendlen = int.Parse(strdata1.Substring(0, 2), System.Globalization.NumberStyles.HexNumber) * 2;
                    strdata1 = strdata1.Substring(istartlen, iendlen);
                    datacrc = crc32.ComputeStepCRC(DLMSDataStracture.ConvertStrToByte(strdata1).ToArray(), datacrc);
                }

                stepcrc = datacrc.ToString("X8");

            }
            catch (Exception)
            {
                 MessageBox.Show("Invalid File Selected !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }

            datalist.Clear();

        }

        /// <summary>
        /// Method Name: ReadImageBlockSize
        /// Purpose : Read block size for image trasfer
        /// </summary>
        /// <returns></returns>
        private bool ReadImageBlockSize()
        {
            try
            {
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.ImageTransfer.ImageTransferOBIS, controllist, "0", 1M, DLMSDataStracture.ImageTransfer.ImageTransferClassID, DLMSDataStracture.ImageTransfer.ImageBlockSize)) return false;
                string[] data = DLMSDataStracture.DLMSDataFormator(GlobalObjects.objSerialComm.ReceiveBuffer, 18, false);
                if (data[0] == "0") return false;
                txtpktsize.Text = data[0]; //"256";
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        /// <summary>
        /// Method Name : updatelist
        /// Purpose: Update datagridview based on image block size
        /// </summary>
        /// <param name="data"></param>
        /// <param name="iblocksize"></param>
        public void updatelist(string data, int iblocksize)
        {
            // calculate number of pakets 
            int pktsize = int.Parse(txtpktsize.Text) * 2;
            double d = ((data.Length * 10.0) / (iblocksize * 10.0));
            int itotalpkt = (int)Math.Ceiling((decimal)(d));

            Application.DoEvents();
            dataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.EnableResizing;
            DataTable mydt = new DataTable();

            // prepare data table
            mydt.Columns.Add("Block No");
            mydt.Columns.Add("Image Data");

            for (int i = 0; i < itotalpkt; i++)
            {
                try
                {
                    // fill data table with data
                    if ((i * pktsize + pktsize) < data.Length)
                        mydt.Rows.Add((i + 1).ToString(), data.Substring(i * pktsize, pktsize));
                    else
                    {
                        mydt.Rows.Add((i + 1).ToString(), data.Substring((i) * pktsize));
                        break;
                    }

                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }

                // update datagridview with data table
                dataGridView1.DataSource = mydt;
                dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
                dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            Application.DoEvents();
        }

        /// <summary>
        /// Method Name : getimageInitBuffer
        /// Purpose : prepare buffer for image init command
        /// </summary>
        /// <returns></returns>
        private List<byte> getimageInitBuffer()
        {
            List<byte> retlist = new List<byte>();

            txtimageidentifier.Text = txtimageidentifier.Text.PadRight(txtimageidentifier.MaxLength, ' ');

            /*if (metertype == GlobalVariable.METERTYPE.E450)
            {
                retlist.Add(DLMSDataStracture.OctetString_Type);
                retlist.Add((byte)txtimageidentifier.TextLength);

                char[] temparr = txtimageidentifier.Text.ToCharArray();

                for (int i = 0; i < temparr.Count(); i++)
                    retlist.Add((byte)temparr[i]);

                retlist.Add(DLMSDataStracture.DoubleLongUnsigned_Type);
                byte[] bytesize = BitConverter.GetBytes(int.Parse(lbfilesize.Text));
                Array.Reverse(bytesize);

                for (int i = 0; i < bytesize.Count(); i++)
                    retlist.Add(bytesize[i]);
            }
            else*/
            {
                imgcrc.Clear();
                retlist.Add(DLMSDataStracture.OctetString_Type);
                imgcrc.AddRange(DLMSDataStracture.ConvertStrToByte(txtcrc.Text));
                retlist.Add((byte)(txtimageidentifier.TextLength + imgcrc.Count()));

                //------------------4 Byte CRC------------------------------------------
                for (int i = 0; i < imgcrc.Count(); i++)
                {
                    retlist.Add((byte)imgcrc[i]);
                }
                //------------------- Byte Identifier----------------------------
                char[] temparr = txtimageidentifier.Text.ToCharArray();
                for (int i = 0; i < temparr.Count(); i++)
                {
                    retlist.Add((byte)temparr[i]);
                }

                retlist.Add(DLMSDataStracture.DoubleLongUnsigned_Type);
                byte[] bytesize = BitConverter.GetBytes(int.Parse(lbfilesize.Text));
                Array.Reverse(bytesize);

                for (int i = 0; i < bytesize.Count(); i++)
                    retlist.Add(bytesize[i]);
            }

            return retlist;
        }

        public void image_block_transfer()
        {
            try
            {
                System.Text.UTF8Encoding encoding = new System.Text.UTF8Encoding();
                objLI.DisplayStatusMsg("Data Transfer, Please Wait . . .", false);
                isthreadstop = false;

                if (!objLI.WriteImageBlockDataToMeter(DLMSDataStracture.ImageTransfer.ImageTransferblockmethodid, DLMSDataStracture.ImageTransfer.ImageTransferOBIS, DLMSDataStracture.ImageTransfer.ImageTransferClassID, 1, strfiledatatx.Length / 2, DLMSDataStracture.ConvertStrToByte(strfiledatatx).ToList(), DLMSDataStracture.DataStractureRequest.ActionRequest_FirstBlock, imgcrc, imgfooter))
                {
                    isthreadstop = true;
                    Thread.Sleep(500);
                    FormTxtUpdate(args.msg, Color.Red);
                    return;
                }
                else
                {
                    isthreadstop = true;
                    Thread.Sleep(500);
                    objLI.DisplayStatusMsg("Data Transfer Completed !", false);
                    FormTxtUpdate("Data Transfer Completed !", Color.Green);
                    statuscontrol = true;
                    Application.DoEvents();
                }

                return;
            }
            catch (System.Exception)
            {
                isthreadstop = true;
                Thread.Sleep(500);
                FormTxtUpdate(args.msg, Color.Red);
            }
            finally
            {
                isthreadstop = true;
                EnableFormControls();
                GlobalObjects.objCOSEMLIB.nMaxBufferSize = 0x4d;
               
              //  this.Cursor = Cursors.Arrow;
            }

            return;
        }

        public delegate void UpdateMeLabel(string _str, Color _fontcolor);
        public void FormTxtUpdate(string str, Color fontcolor)
        {
            if (this.lbstatus.InvokeRequired)
            {
                UpdateMeLabel updaterdelegate = new UpdateMeLabel(FormTxtUpdate);
                this.Invoke(updaterdelegate, new object[] { str, fontcolor });
            }
            else
            {
                lbstatus.Text = str;
                lbstatus.ForeColor = fontcolor;
            }

        }

        public void EnableFormControls()
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action(EnableFormControls));
                return;
            }
            btnimageblocksize.Enabled = true;
            btnbrowse.Enabled = true;
            txtimageidentifier.Enabled = true;
            txtpktsize.Enabled = true;
           
            this.Cursor = Cursors.Default;
        }

        public void UpdatelbStatus()
        {
             if (InvokeRequired)
                {
                    this.Invoke(new Action(UpdatelbStatus));
                    return;
                }
                if (isthreadstop) return;
                lbstatus.Text = "Packet Transfer : " + dataGridView1.SelectedRows[0].Index.ToString() + " / " + dataGridView1.RowCount.ToString();
                if (dataGridView1.FirstDisplayedScrollingRowIndex >= dataGridView1.RowCount)
                {
                    lbstatus.Text = "Image Transfer Completed !";
                }

                Application.DoEvents();
            
        }

        private void UpdateText(int index)
        {

            if (index < dataGridView1.Rows.Count)
            {
                dataGridView1.Rows[index].Selected = true;
                dataGridView1.FirstDisplayedScrollingRowIndex = index;
            }

        }

        public delegate void UpdateTextCallback(int index);

        //private void updatemydatagrid()
        //{
        //    try
        //    {
        //        while (myThread.IsAlive)
        //        {
        //            // int isec = (int)(sp1.ElapsedMilliseconds / 1000);
        //            // string str = ((int)(isec/60)).ToString() + " : " + ((int)(isec%60)).ToString()
        //            UpdatelbStatus();
        //            dataGridView1.Invoke(new UpdateTextCallback(this.UpdateText),
        //            new object[] { GlobalObjects.objCOSEMLIB.nBlockNumber });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        objLI.DisplayStatusMsg("Unable To Process The Execution !", false);
        //        MessageBox.Show("Unable To Process The Execution OR Invalid File Selected !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                
        //    }
        //}

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        /// <summary>
        /// Method Name : btnimageactivationstatus_Click
        /// Purpose : Read attribute 7 details
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnimageactivationstatus_Click(object sender, EventArgs e)
        {
            try
            {
                // Att 6
                objLI.AssociationDisconnect();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.ImageTransfer.ImageTransferOBIS, null, "0", 1M, DLMSDataStracture.ImageTransfer.ImageTransferClassID, DLMSDataStracture.ImageTransfer.ImageTransferStatus)) return;
                
                int iindex = Utilities.GlobalObjects.objSerialComm.ReceiveBuffer[19];

                if (iindex < 0 || iindex > 7)
                {
                    MessageBox.Show("Enum Index is out of range", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                lbstatus.Text = ImageTransferStatusEnum[iindex];

                MessageBox.Show(ImageTransferStatusEnum[iindex], "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (System.Exception)
            {

            }
            finally
            {
                objLI.AssociationDisconnect();
                objLI.DisplayStatusMsg(lbstatus.Text, false);
                this.Cursor = Cursors.Default;
             
            }

        }

        private void btnblocktxstatus_Click(object sender, EventArgs e)
        {
            try
            {
                // Attribute 3
                objLI.AssociationDisconnect();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                TextBox [] objtemptxt = new TextBox[]{};
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.ImageTransfer.ImageTransferOBIS, objtemptxt, "0", 1M, DLMSDataStracture.ImageTransfer.ImageTransferClassID, DLMSDataStracture.ImageTransfer.ImageTransferBlockStatus, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null))
                {
                    lbstatus.Text = "Image Block Transfer Status Read Failed !";
                    if (metertype == GlobalVariable.METERTYPE.E450)
                    {
                        
                        MessageBox.Show("Image Block Transfer Status Read Failed !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                    objLI.DisplayStatusMsg(lbstatus.Text, true);
                    return;
                }
                else
                {
                    lbstatus.Text = "Image Block Transfer Status Read Successfully !";
                    MessageBox.Show("Image Block Transfer Status Read Successfully !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    objLI.DisplayStatusMsg(lbstatus.Text, false);
                }
            }
            catch (System.Exception)
            {

            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                
            }
        }

        private void btnimgverification_Click(object sender, EventArgs e)
        {
            try
            {
                // method: 3
                objLI.AssociationDisconnect();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.WriteDataToMeter(DLMSDataStracture.ImageTransfer.Imageverifymethodid, DLMSDataStracture.ImageTransfer.ImageTransferOBIS, DLMSDataStracture.ImageTransfer.ImageTransferClassID, 0xff, 0xff, new byte[] { 0x0f, 0x0 }.ToList(), DLMSDataStracture.DataStractureRequest.ActionRequest_Normal))
                {
                    lbstatus.Text = "Image Verification Failed !";
                    MessageBox.Show("Image Verification Failed !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                else
                {
                    lbstatus.Text = "Image Verification Successfully !";
                    MessageBox.Show("Image Verification Successfully !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (System.Exception)
            {

            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                
            }
        }

        private void btnimgactivation_Click(object sender, EventArgs e)
        {
            txtimageidentifier.Text = txtimageidentifier.Text.PadRight(txtimageidentifier.MaxLength, ' ');

            try
            {
                // att 7 set
                objLI.AssociationDisconnect();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.WriteDataToMeter(DLMSDataStracture.ImageTransfer.ImageToActivateInfo, DLMSDataStracture.ImageTransfer.ImageTransferOBIS, DLMSDataStracture.ImageTransfer.ImageTransferClassID, DLMSDataStracture.ImageTransfer.Imageactivatearray, DLMSDataStracture.ImageTransfer.Imageactivatearraylength, getimageactivationinfo(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal))
                {
                    lbstatus.Text = "Image to activate Info Written Failed !";
                    MessageBox.Show("Image to activate Info Written Failed !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    objLI.DisplayStatusMsg(lbstatus.Text, true);
                    return;
                }
                else
                {
                    lbstatus.Text = "Image to activate Info Written Successfully !";
                    MessageBox.Show("Image to activate Info Written Successfully !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    objLI.DisplayStatusMsg(lbstatus.Text, false);
                }
            }
            catch (System.Exception)
            {
                objLI.DisplayStatusMsg(lbstatus.Text, false);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                
            }
        }

        List<byte> getimageactivationinfo()
        {
            const byte noofstsructelements = 0x03;
            System.Text.UTF8Encoding encoding = new System.Text.UTF8Encoding();
            List<byte> retlist = new List<byte>();

            if (lbfilesize.Text.Length < 1) { MessageBox.Show("File Not Found", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop); return null; };

            byte[] imgid = encoding.GetBytes(txtimageidentifier.Text);


            UInt32 myimgsize = UInt32.Parse(lbfilesize.Text);
            byte[] byteArray = BitConverter.GetBytes(myimgsize);
            Array.Reverse(byteArray);

            UInt32 mysignature = UInt32.Parse(txtcrc.Text, System.Globalization.NumberStyles.HexNumber);
            byte[] bytesigArray = BitConverter.GetBytes(mysignature);
            Array.Reverse(bytesigArray);

            retlist.Add(DLMSDataStracture.Structure);
            retlist.Add(noofstsructelements);
            retlist.Add(DLMSDataStracture.DoubleLongUnsigned_Type);
            retlist.AddRange(byteArray);
            retlist.Add(DLMSDataStracture.OctetString_Type);
            retlist.Add((byte)imgid.Count());
            retlist.AddRange(imgid);
            retlist.Add(DLMSDataStracture.OctetString_Type);
            retlist.Add((byte)bytesigArray.Count());
            retlist.AddRange(bytesigArray);
            return retlist;
        }

        private void btnimgactivate_Click(object sender, EventArgs e)
        {
            try
            {
                // method 4
                objLI.AssociationDisconnect();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.WriteDataToMeter(DLMSDataStracture.ImageTransfer.ImageFirstNotTransferedBlockNumber, DLMSDataStracture.ImageTransfer.ImageTransferOBIS, DLMSDataStracture.ImageTransfer.ImageTransferClassID, 0xff, 0xff, new byte[] { 0xf, 0x00 }.ToList(), DLMSDataStracture.DataStractureRequest.ActionRequest_Normal))
                {
                    lbstatus.Text = "Image Activated Request Submission Failed !";
                    MessageBox.Show("Image Activated Request Submission Failed !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                else
                {
                    lbstatus.Text = "Image Activated Request Submitted Successfully !";
                    MessageBox.Show("Image Activated Request Submitted Successfully !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (System.Exception)
            {

            }
            finally
            {
                objLI.AssociationDisconnect();
                objLI.DisplayStatusMsg(args.msg, false);
                this.Cursor = Cursors.Default;
            }
        }

        private void btnimgcorrection_Click(object sender, EventArgs e)
        {
            strfiledata = "";
            StreamReader streamReader = new StreamReader(openImageFileDialog.FileName, Encoding.UTF8);
            string text = streamReader.ReadToEnd();
            string text1 = text;
            streamReader.Close();
            List<string> datalist = new List<string>();
            datalist.AddRange(text.Split(':'));

            for (int i = 0; i < datalist.Count; )
            {
                string tempdata = datalist[i];

                if (tempdata.Length < 6) {  i++; continue; };
                int idatalength = int.Parse(tempdata.Substring(0,2), System.Globalization.NumberStyles.HexNumber);
                int iaddress1 = int.Parse(tempdata.Substring(2,4), System.Globalization.NumberStyles.HexNumber);
                int irecordtype1 = int.Parse(tempdata.Substring(6,2), System.Globalization.NumberStyles.HexNumber);

                if (irecordtype1 != 0) { i++; continue; }

                i++;
                tempdata = datalist[i];
                int idatalength2 = int.Parse(tempdata.Substring(0,2), System.Globalization.NumberStyles.HexNumber);
                int iaddress2 = int.Parse(tempdata.Substring(2,4), System.Globalization.NumberStyles.HexNumber);
                int irecordtype2 = int.Parse(tempdata.Substring(6,2), System.Globalization.NumberStyles.HexNumber);
                
                //i++;

                if ((idatalength + iaddress1) != iaddress2)
                {
                    int iextrabyte = iaddress2 - (idatalength + iaddress1);

                    if (iextrabyte != 1) continue;

                    idatalength2 = idatalength2 + 1;

                    iaddress2 = iaddress2 - 1;

                    tempdata = datalist[i-1];

                    string mydata = tempdata.Substring(8, (idatalength) * 2);

                    idatalength += 1;

                    mydata = idatalength.ToString("X2") + iaddress1.ToString("X4") + irecordtype1.ToString("00") +  mydata + "FF";

                    mydata = mydata + updatechecksum(mydata);

                    datalist[i-1] = mydata + "\r\n";
                }
            }

            for (int i = 0; i < datalist.Count; i++)
            {
                strfiledata += datalist[i];
            }
            //savetofile(strfiledata);
        }

        private void savetofile(string datalist)
        {
           
            string strFileName = "D:\\temp1.txt";
            FileStream file1 = new FileStream(strFileName, FileMode.Create);
            StreamWriter wr1 = new StreamWriter(file1);

            // for (int i = 0; i < datalist.Count; i++ )
            wr1.Write(datalist);
            wr1.Close();
            file1.Close();

            MessageBox.Show("File Saved Successfully !");
        }

        /// <summary>
        /// Method Name : updatechecksum
        /// Purpose: calulate the check sum for image block
        /// </summary>
        /// <param name="strdata"></param>
        /// <returns></returns>
        private string updatechecksum(string strdata)
        {
            string retstr = "";

            if (strdata.Length == 0) return strdata;

            List<byte> myrawdata = DLMSDataStracture.ConvertStrToByte(strdata);

            UInt16 mychksum = 0x00;

            for (int i = 0; i < myrawdata.Count ; i++)
            {
                mychksum += myrawdata[i];
            }

            // Two's complement
            mychksum = (byte)~mychksum;

            byte mybchk = (byte)mychksum;

            mybchk += 1;
            
            //// end
            retstr = mybchk.ToString("X2");
            
            return retstr;
        }

        private void gpimgcontrol_Enter(object sender, EventArgs e)
        {

        }

        private void lboptional_Click(object sender, EventArgs e)
        {
            if (lboptional.Text.Contains("+"))
            {
                gpoptional.Visible = true;
                panel2.Location = new Point(panel2.Location.X, 487);
                this.Height = 540;
                lboptional.Text = "-";
            }
            else
            {
                gpoptional.Visible = false;
                panel2.Location = new Point(panel2.Location.X, 430);
                this.Height = 480;
                lboptional.Text = "+";
            }
            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Method Name : imgoptimiser
        /// Purpose : This method is used to revove / encrpt the image file as per encrption details provided by FW team 3P
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private List<string> imgoptimiser(List<string> data)
        {
            try
            {
                List<string> listdata = new List<string>();
                string mystrret = "";
                int MAXALLOWLENGTH = 256;// Convert.ToInt32(txtpktsize.Text); 
                string mydata = "";

                int icount = 0;

                for (icount = 0; icount < data.Count; )
                {
                    mydata = "";
                    int imyadd = objimgopt.getaddress(data[icount]);
                    
                    bool isbyteadd = false;

                    int imyincrement = 0;

                    while (mydata.Length != 2 * MAXALLOWLENGTH)
                    {
                        if (objimgopt.getimagerecordtype(data[icount]) != "00") { mydata = data[icount++]; break; }

                        int ipresentadd = objimgopt.getaddress(data[icount]);
                        int iprelength = objimgopt.getlength(data[icount]);

                        if ((icount + 1) >= data.Count)
                        {
                            mydata += objimgopt.getdata(data[icount]);
                            break;
                        }

                        int inextaddress = objimgopt.getaddress(data[icount + 1]);
                        int ipostlength = objimgopt.getlength(data[icount + 1]);

                        if (mydata.Length + ipostlength > 2 * MAXALLOWLENGTH) break;

                        if ((ipresentadd + iprelength) != inextaddress)
                        {
                            isbyteadd = false;

                            if (imyincrement >= 1)
                            {
                                isbyteadd = true;
                                
                                mydata += objimgopt.getdata(data[icount]);
                            }
                            else if(icount < data.Count)
                                mydata += data[icount];

                            icount++;
                            break;
                        }

                        mydata += objimgopt.getdata(data[icount]);
                        isbyteadd = true;
                        icount++;

                        imyincrement++;
                    }

                    if (isbyteadd)
                    {
                        string lenByte="";
                        if ((mydata.Length / 2) <= 255) lenByte = (mydata.Length / 2).ToString("X2");
                        else lenByte = "82" + (mydata.Length / 2).ToString("X4");
                        string strcompdata = lenByte + imyadd.ToString("X4") + "00" + mydata;
                        strcompdata = strcompdata + updatechecksum(strcompdata);
                        listdata.Add(strcompdata);
                    }
                    else
                    {
                        if (mydata.Length > 0)
                            listdata.Add(mydata);
                    }
                }


                for (int i = 0; i < listdata.Count; i++)
                    mystrret += listdata[i];

                // test code
                //System.IO.File.WriteAllLines(@"D:\WriteLines.txt", listdata.ToArray());

                return listdata;

            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
               
            }
            
        }

        private void monitortimer_Tick(object sender, EventArgs e)
        {

        }

        // timer to update data gridview
        private void timerimagetrasfer_Tick(object sender, EventArgs e)
        {
            timerimagetrasfer.Stop();
            btnbrowse.Enabled = false;
            gpimgcontrol.Enabled = false;
            int iretry = 3;

            try
            {
                if (iselected < dataGridView1.RowCount)
                {
                    lbstatus.Text = "Packet Transfer : " + dataGridView1.SelectedRows[0].Index.ToString() + " / " + dataGridView1.RowCount.ToString();
                    Application.DoEvents();
                    List<byte> blisttemp = getimageblocknormal(dataGridView1.Rows[iselected].Cells[1].Value.ToString(), iselected);
                    byte nbytecmd = 0;

                    while(iretry != 0)
                    {
                        nbytecmd = GlobalObjects.objHDLCLIB.nCMDByte;
                        objLI.DisplayStatusMsg("Data Transfer, Please wait . . .", false);
                        if (!objLI.WriteImageActionNormalToMeter(DLMSDataStracture.ImageTransfer.ImageTransferblockmethodid, DLMSDataStracture.ImageTransfer.ImageTransferOBIS, DLMSDataStracture.ImageTransfer.ImageTransferClassID, 1, blisttemp.Count, blisttemp, DLMSDataStracture.DataStractureRequest.ActionRequest_Normal, imgcrc, imgfooter))
                        {   iretry=0;
                            GlobalObjects.objHDLCLIB.nCMDByte = nbytecmd;
                        }
                        else
                        {
                            iretry = 3;
                            break;
                        }
                    }

                    if (iretry != 3)
                    {
                        timerimagetrasfer.Enabled = false;
                        btnbrowse.Enabled = true;
                        btnimageblocksize.Enabled = true;
                        lbstatus.Text = "Cosem connection failed";
                        objLI.DisplayStatusMsg("Cosem connection failed", true);
                        this.Cursor = Cursors.Arrow;
                        gpimgcontrol.Enabled = true;
                        return;
                    }
                    dataGridView1.Rows[iselected].Selected = true;
                    //dataGridView1.Rows[dataGridView1.SelectedRows[0].Index].DefaultCellStyle.BackColor = Color.LightGreen;
                    dataGridView1.FirstDisplayedScrollingRowIndex = iselected;
                    iselected++;
                }
                else
                {
                    timerimagetrasfer.Stop();
                    btnbrowse.Enabled = true;
                    lbstatus.Text = "Image Transfer Completed !";
                    objLI.DisplayStatusMsg("Image Transfer Completed !", false);
                    this.Cursor = Cursors.Arrow;
                    btnimageblocksize.Enabled = true;
                    gpimgcontrol.Enabled = true;
                    return;
                }

                timerimagetrasfer.Start();
            }
            catch (Exception)
            {
                timerimagetrasfer.Enabled = false;
                btnbrowse.Enabled = true;
                btnimageblocksize.Enabled = true;
                lbstatus.Text = "Unknown Error";
                this.Cursor = Cursors.Arrow;
                gpimgcontrol.Enabled = true;
                timerimagetrasfer.Stop();
                return;
            }

           
        }

        // prepare packet to send to meter
        private List<byte> getimageblocknormal(string strdata, int iblocknumber)
        {
            List<byte> mydatalist = new List<byte>();
            mydatalist.Add(0x01);       // add as data 
            mydatalist.Add(0x2);        // add as data 
            mydatalist.Add(0x2);        // add as data 
            mydatalist.Add(0x6);        // add as data 
            mydatalist.Add(0x00);
            mydatalist.Add(0x00);
            mydatalist.Add(Convert.ToByte(iblocknumber >> 8));
            mydatalist.Add(Convert.ToByte(iblocknumber & 0xFF));
            mydatalist.Add(0x09);
            List<byte> btemp = DLMSDataStracture.ConvertStrToByte(strdata);

            if (btemp.Count > 255)
            {
                mydatalist.Add(0x82);
                mydatalist.Add((byte)(btemp.Count >> 8));
                mydatalist.Add((byte)(btemp.Count));
            }
            else if (btemp.Count > 127 && btemp.Count < 256)
            {
                mydatalist.Add(0x81);
                mydatalist.Add((byte)(btemp.Count));
            }
            else if (btemp.Count < 128)
            {
                mydatalist.Add((byte)(btemp.Count));
            }

            mydatalist.AddRange(btemp.ToArray());
            return mydatalist;
        }

        // event to send packet from selected
        private void startfmselected()
        {
            try
            {
                // check timer is enable or not

                if (dataGridView1.RowCount < 1)
                {
                    MessageBox.Show("Image file not available", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                timerimagetrasfer.Interval = 20;
                if (!timerimagetrasfer.Enabled)
                {
                    // if not run the timer and update labels
                    btnbrowse.Enabled = false;
                    btnexport.Enabled = false;
                    lbstatus.ForeColor = Color.Black;
                    lbstatus.Text = "Data Transfer Initiate...";
                    Application.DoEvents();
                    statuscontrol = false;
                    lbstatus.ForeColor = Color.Black;
                    btnimageblocksize.Enabled = false;
                    txtimageidentifier.Enabled = false;
                    txtpktsize.Enabled = false;
                    strfiledatatx = "";

                    // connect to meter
                    objLI.AssociationDisconnect();
                    if (!objLI.ConnectToMeter()) return;

                    this.Cursor = Cursors.WaitCursor;

                    timerimagetrasfer.Enabled = true;

                    // get current selected item from datagridview
                    iselected = dataGridView1.SelectedRows[0].Index;
                }
                else
                {
                    // if timer is running stop it and update the labels and controls
                    timerimagetrasfer.Enabled = false;
                    Application.DoEvents();
                }
            }
            catch (System.Exception)
            {
                objLI.DisplayStatusMsg("Error", false);
               
            }
            finally
            {              
                btnbrowse.Enabled = true;
                btnexport.Enabled = true;
                this.Cursor = Cursors.Arrow;
                objLI.DisplayStatusMsg(args.msg, false);
            }

        }


        // function is used for 1P only
        private void blocktxstatus()
        {
            try
            {
                // Attribute 4

                int ifilesize = 0;
                int ipktsize = 0;
                int itotalpkt = 0;

                if (lbfilesize.Text.Length > 0)
                    ifilesize = int.Parse(lbfilesize.Text);

                if (lbfilesize.Text.Length > 0)
                    ipktsize = int.Parse(txtpktsize.Text);

                if (ipktsize != 0)
                    itotalpkt = (int)Math.Ceiling(ifilesize / (decimal)ipktsize);
                objLI.AssociationDisconnect();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;

                TextBox[] temparr = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.ImageTransfer.ImageTransferOBIS, temparr, "0", 1M, DLMSDataStracture.ImageTransfer.ImageTransferClassID, DLMSDataStracture.ImageTransfer.ImageFirstNotTransferedBlockNumber))//    (DLMSDataStracture.ImageTransfer.ImageToActivateInfo, DLMSDataStracture.ImageTransfer.ImageTransferOBIS, DLMSDataStracture.ImageTransfer.ImageTransferClassID, DLMSDataStracture.ImageTransfer.Imageactivatearray, DLMSDataStracture.ImageTransfer.Imageactivatearraylength, getimageactivationinfo(), DLMSDataStracture.DataStractureRequest.GetRequest_Normal))
                {
                    lbstatus.Text = "Request for image first not transferred block number is failed";
                    MessageBox.Show("Request for image first not transferred block number is failed", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    objLI.DisplayStatusMsg("Request for image first not transferred block number is failed", true);
                    return;
                }
                else
                {
                    string[] data = DLMSDataStracture.DLMSDataFormator(GlobalObjects.objSerialComm.ReceiveBuffer, 18, false);

                    if (data[0].Length < 1) data[0] = "0";

                    int iblocknumbers = int.Parse(data[0]);

                    if (iblocknumbers == itotalpkt)
                    {
                        lbstatus.Text = "All Image blocks are trasferred successfully !";
                        MessageBox.Show("All Image blocks are trasferred successfully !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        objLI.DisplayStatusMsg("All Image blocks are trasferred successfully !", true);
                    }
                    else
                    {
                        iselected = iblocknumbers;
                        if (iselected < dataGridView1.RowCount)
                            dataGridView1.Rows[iselected].Selected = true;
                        lbstatus.Text = "Mismatch in image block count !";
                        MessageBox.Show("Mismatch in image block count!\nTotal Image Blocks: " + dataGridView1.RowCount.ToString() + "\nTransferred Blocks: " + iblocknumbers.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        objLI.DisplayStatusMsg("Mismatch in image block count !", true);
                    }

                }
            }
            catch (System.Exception)
            {

            }
            finally
            {
                objLI.AssociationDisconnect();
                objLI.DisplayStatusMsg(args.msg, false);
                this.Cursor = Cursors.Default;
            }
        }

        // get image image activate info from 1P meter
        private void getimgactivationinfo()
        {
            try
            {
                objLI.AssociationDisconnect();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                controllist = new TextBox[] { };
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.ImageTransfer.ImageTransferOBIS, controllist, "0", 1M, DLMSDataStracture.ImageTransfer.ImageTransferClassID, DLMSDataStracture.ImageTransfer.ImageToActivateInfo))//    (DLMSDataStracture.ImageTransfer.ImageToActivateInfo, DLMSDataStracture.ImageTransfer.ImageTransferOBIS, DLMSDataStracture.ImageTransfer.ImageTransferClassID, DLMSDataStracture.ImageTransfer.Imageactivatearray, DLMSDataStracture.ImageTransfer.Imageactivatearraylength, getimageactivationinfo(), DLMSDataStracture.DataStractureRequest.GetRequest_Normal))
                {
                    lbstatus.Text = "Request for image activate info failed";
                    MessageBox.Show("Request for image activate info failed", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    objLI.DisplayStatusMsg("Request for image activate info failed", true);
                    return;
                }
                else
                {
                    string data = string.Empty;
                    string[] datavalue = new string[2];
                    byte[] barrsize = new byte[4];
                    byte[] barroctet = new byte[35];
                    byte[] barrcrc = new byte[4];
                    byte[] tempBuffer = new byte[100];
                    int nByteIndex = 18;
                    nByteIndex++;       // Array 01
                    nByteIndex++;       // Array 01
                    nByteIndex++;       // Structure 02
                    int capture_object_definition = GlobalObjects.objSerialComm.ReceiveBuffer[nByteIndex];
                    nByteIndex++;       // Structure 02


                    datavalue = DLMSDataStracture.DLMSDataFormator(GlobalObjects.objSerialComm.ReceiveBuffer, nByteIndex, false);
                    Array.Copy(GlobalObjects.objSerialComm.ReceiveBuffer, 33, barroctet, 0, barroctet.Count());
                    Array.Copy(GlobalObjects.objSerialComm.ReceiveBuffer, 70, barrcrc, 0, barrcrc.Count());

                    string stroctet = Encoding.ASCII.GetString(barroctet);
                    string strcrc = new System.Runtime.Remoting.Metadata.W3cXsd2001.SoapHexBinary(barrcrc).ToString();

                    if (datavalue[0].Length < 1 || datavalue[0] != lbfilesize.Text || stroctet != txtimageidentifier.Text || strcrc != txtcrc.Text)
                    {
                        MessageBox.Show("Get image to activate data are incorrect\nImage Size : " + datavalue[0] + "\nIdentifier : " + stroctet + "\nSignature : " + strcrc, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        objLI.DisplayStatusMsg("Get image to activate data are incorrect", true);
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Image to activate data received succcssfully\nImage Size : " + datavalue[0] + "\nIdentifier : " + stroctet + "\nSignature : " + strcrc, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        objLI.DisplayStatusMsg("Image to activate data received succcssfully", false);
                    }

                }
            }
            catch (System.Exception)
            {

            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
            }
        }

        private void rdstarttrasfer_Click(object sender, EventArgs e)
        {
            
        }

        private void rdstartfmselected_Click(object sender, EventArgs e)
        {
            
        }

        private void rdgetimgtxstatus_Click(object sender, EventArgs e)
        {
            
        }

        private void rdgettxblockstatus_Click(object sender, EventArgs e)
        {
          
        }

        private void rdimgfirstnottxblockno_Click(object sender, EventArgs e)
        {
            
        }

        private void rdverifyimage_Click(object sender, EventArgs e)
        {
           
        }

        private void rdgetimgtoactivateinfo_Click(object sender, EventArgs e)
        {
            
        }

        private void rdactivateimage_Click(object sender, EventArgs e)
        {
            
        }

        private void rdgetimgtoactivateinfo_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdstarttrasfer_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnexport_Click(object sender, EventArgs e)
        {
            try
            {
                string myfile = "";
                SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
                SaveFileDialog1.Filter = "Binary Files (*.bin)|*.bin | All Files (*.*)|*.*";
                SaveFileDialog1.FileName = txtimageidentifier.Text;// "E110_" + System.DateTime.Now.ToString("ddMMHHmmss");
                //App_1Phase.Others.frmimgfilename objfilename = new App_1Phase.Others.frmimgfilename();
                //objfilename.metertype = metertype;
                DialogResult result = SaveFileDialog1.ShowDialog();// objfilename.ShowDialog();
                if (result != DialogResult.OK) return;
                myfile = SaveFileDialog1.FileName;// objfilename.mypath;
                if (metertype == GlobalVariable.METERTYPE.E350 && createexportfile(myfile))
                {
                    MessageBox.Show("Image file exported successfully", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                if (metertype == GlobalVariable.METERTYPE.E150 && createexportfileE150(myfile))
                {
                    MessageBox.Show("Image file exported successfully", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (metertype == GlobalVariable.METERTYPE.E450 && createexportfile(myfile))
                {
                    MessageBox.Show("Image file exported successfully", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        /// <summary>
        /// Method Name:    createexportfile
        /// Purpose:        This function is used to create export image file in binary
        /// Author:         Mohsin Raza, Updated for Falcon 2-1Phase by BG
        /// Date:           16-07-14    
        /// </summary>
        /// <param name="filename"></param>
        private bool createexportfile(string filename)
        {
            try
            {
                const int iPADDINGBYTES = 200;

                int ipacketsize = 0x64;

                if (txtpktsize.TextLength > 0) ipacketsize = int.Parse(txtpktsize.Text);

                uint myfilesize = uint.Parse(lbfilesize.Text);

                byte[] bytesfile = BitConverter.GetBytes(myfilesize);

                Array.Reverse(bytesfile);

                int icrc = int.Parse(txtcrc.Text, System.Globalization.NumberStyles.HexNumber);

                byte[] bytescrc = BitConverter.GetBytes(icrc);

                char[] arridentifier = txtimageidentifier.Text.ToCharArray();

                Array.Reverse(bytescrc);

               // byte[] bytesnl = new byte[] { 0xd, 0x0a };

                //strfiledata = strfiledata.Substring(0, 30); 
                List<byte> btemp = DLMSDataStracture.ConvertStrToByte(strfiledata);

                // addtion 32 bytes FF for padding as discussed by MKHAN on 130814

               // for (int i = 0; i < iPADDINGBYTES; i++)
                 //   btemp.Add(0xff);

                var bw = new BinaryWriter(File.Open(filename, FileMode.OpenOrCreate));
                byte[] fileHeaderVersionConstant = new byte[] { 0x01 };
                byte[] fileHeaderFILLConstant = new byte[] { 0xFF };

                bw.Write(fileHeaderVersionConstant);
                bw.Write(fileHeaderFILLConstant);
                bw.Write(bytesfile);
                bw.Write(bytescrc);
              
               // bw.Write(bytesnl);
              
                bw.Write(arridentifier);
                //bw.Write(bytesnl);
                bw.Write(btemp.ToArray());
                bw.Close();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private bool createexportfileE150(string filename)
        {
            try
            {
                uint myfilesize = uint.Parse(lbfilesize.Text);
                byte[] bytesfile = BitConverter.GetBytes(myfilesize);
               
                Array.Reverse(bytesfile);
                int icrc = int.Parse(txtcrc.Text, System.Globalization.NumberStyles.HexNumber);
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
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Method Name:    createexportfile_SM310
        /// Purpose:        This function is used to create export image file in binary for SM310 (3 phase meter)
        /// Author:         Mohsin Raza
        /// Date:           15-10-14    
        /// </summary>
        /// <param name="filename"></param>
        private bool createexportfile_SM310(string filename)
        {
            try
            {
                const int iPADDINGBYTES = 200;

                int ipacketsize = 0x64;

                if (txtpktsize.TextLength > 0) ipacketsize = int.Parse(txtpktsize.Text);

                uint myfilesize = uint.Parse(lbfilesize.Text);

                byte[] bytesfile = BitConverter.GetBytes(myfilesize);

                Array.Reverse(bytesfile);

                int icrc = int.Parse(txtcrc.Text, System.Globalization.NumberStyles.HexNumber);

                byte[] bytescrc = BitConverter.GetBytes(icrc);

                char[] arridentifier = txtimageidentifier.Text.ToCharArray();

                Array.Reverse(bytescrc);

                byte[] bytesnl = new byte[] { 0xd, 0x0a };

                List<byte> btemp = DLMSDataStracture.ConvertStrToByte(strfiledata);

                for (int i = 0; i < iPADDINGBYTES; i++)
                    btemp.Add(0xff);

                var bw = new BinaryWriter(File.Open(filename, FileMode.OpenOrCreate));

                bw.Write(bytesfile);
                bw.Write(bytesnl);
                bw.Write(bytescrc);
                bw.Write(arridentifier);
                bw.Write(bytesnl);
                bw.Write(btemp.ToArray());
                bw.Close();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private bool createexportfile_withoutheader(string filename)
        {
            try
            {
                const int iPADDINGBYTES = 200;

                int ipacketsize = 0x64;

                if (txtpktsize.TextLength > 0) ipacketsize = int.Parse(txtpktsize.Text);

                uint myfilesize = uint.Parse(lbfilesize.Text);

                byte[] bytesfile = BitConverter.GetBytes(myfilesize);

                Array.Reverse(bytesfile);

                int icrc = int.Parse(txtcrc.Text, System.Globalization.NumberStyles.HexNumber);

                byte[] bytescrc = BitConverter.GetBytes(icrc);

                char[] arridentifier = txtimageidentifier.Text.ToCharArray();

                Array.Reverse(bytescrc);

                byte[] bytesnl = new byte[] { 0xd, 0x0a };

                List<byte> btemp = DLMSDataStracture.ConvertStrToByte(strfiledata);

                //for (int i = 0; i < iPADDINGBYTES; i++)
                //    btemp.Add(0xff);

                var bw = new BinaryWriter(File.Open(filename, FileMode.OpenOrCreate));

                //bw.Write(bytesfile);
                //bw.Write(bytesnl);
                //bw.Write(bytescrc);
                //bw.Write(arridentifier);
                //bw.Write(bytesnl);
                bw.Write(btemp.ToArray());
                bw.Close();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void btnexecute_Click(object sender, EventArgs e)
        {
            try
            {
                gpimgcontrol.Enabled = false;
                btnexecute.Enabled = false;
                btnStoptn.Enabled = true;
                Application.DoEvents();
                if (rdInitiateTransfer.Checked)
                {
                    objLI.AssociationDisconnect();
                    if (!objLI.ConnectToMeter()) return;

                    // Init request
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.ImageTransfer.ImageTransferInitMethodID, DLMSDataStracture.ImageTransfer.ImageTransferOBIS, DLMSDataStracture.ImageTransfer.ImageTransferClassID, DLMSDataStracture.ImageTransfer.ImageTransferInittypeofdata, DLMSDataStracture.ImageTransfer.ImageTransferInitdatalength, getimageInitBuffer(), DLMSDataStracture.DataStractureRequest.ActionRequest_Normal))
                    {
                        MessageBox.Show("Unable To Initiate the Transfer !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }
                    objLI.AssociationDisconnect();
                    MessageBox.Show("Image Transfer Initiated successfully !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                     
                }
                if (rdstarttrasfer.Checked)
                {
                    if (dataGridView1.RowCount < 1)
                    {
                        MessageBox.Show("No file is selected", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    btnimageblocksize_Click(sender, e);
                }
                else if (rdstartfmselected.Checked)
                {
                    if (dataGridView1.RowCount < 1)
                    {
                        MessageBox.Show("No file is selected", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }
                    startfmselected();
                }
                else if (rdgetimgtxstatus.Checked)
                {
                    btnimageactivationstatus_Click(sender, e);
                }
                else if (rdgettxblockstatus.Checked)
                {
                    btnblocktxstatus_Click(sender, e);
                }
                else if (rdimgfirstnottxblockno.Checked)
                {
                    blocktxstatus();
                }
                else if (rdverifyimage.Checked)
                {
                    btnimgverification_Click(sender, e);
                }
                else if (rdgetimgtoactivateinfo.Checked)
                {
                   // if (metertype == GlobalVariable.METERTYPE.E350)
                        getimgactivationinfo();
                   // else if (metertype == GlobalVariable.METERTYPE.E450)
                   // {
                   //     btnimgactivation_Click(sender, e);
                   // }
                }
                else if (rdactivateimage.Checked)
                {
                    btnimgactivate_Click(sender, e);
                }
            }
            catch (Exception)
            {
            }
            finally
            {
               // objLI.AssociationDisconnect();
                gpimgcontrol.Enabled = true;
                btnexecute.Enabled = true;
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnWoExport_Click(object sender, EventArgs e)
        {
            try
            {
                string myfile = "";
                SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
                SaveFileDialog1.Filter = "Binary Files (*.bin)|*.bin | All Files (*.*)|*.*";
                SaveFileDialog1.FileName = "E110_" + System.DateTime.Now.ToString("ddMMHHmmss");
                App_1Phase.Others.frmimgfilename objfilename = new App_1Phase.Others.frmimgfilename();
                objfilename.metertype = metertype;
                DialogResult result = objfilename.ShowDialog();
                if (result != DialogResult.OK) return;
                myfile = objfilename.mypath;
                if (metertype == GlobalVariable.METERTYPE.E350 && createexportfile_withoutheader(myfile))
                {
                    MessageBox.Show("Image file exported successfully", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                if (metertype == GlobalVariable.METERTYPE.E150 && createexportfileE150(myfile))
                {
                    MessageBox.Show("Image file exported successfully", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (metertype == GlobalVariable.METERTYPE.E450 && createexportfile_withoutheader(myfile))
                {
                    MessageBox.Show("Image file exported successfully", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void btnStoptn_Click(object sender, EventArgs e)
        {
            try
            {
             
                timerimagetrasfer.Stop();
                btnStoptn.Enabled = false;
                Application.DoEvents();
                Application.DoEvents();
            }
            catch (Exception)
            {
            }
            finally
            {
                gpimgcontrol.Enabled = true;
                btnexecute.Enabled = true;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.RowCount <= 0)
                {
                    MessageBox.Show("No Data in Grid To Export !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                SaveFileDialog dialog = new SaveFileDialog();
                dialog.Filter = "Text File|*.txt";
                var result = dialog.ShowDialog();
                if (result != DialogResult.OK)
                    return;
                StringBuilder builder = new StringBuilder();
                int rowcount = dataGridView1.Rows.Count;
                int columncount = dataGridView1.Columns.Count;

                for (int i = 0; i < rowcount; i++)
                {
                    List<string> cols = new List<string>();
                    for (int j = 1; j < columncount; j++)
                    {
                        cols.Add(dataGridView1.Rows[i].Cells[j].Value.ToString());
                    }
                    builder.AppendLine(string.Join("\t", cols.ToArray()));
                }
                System.IO.File.WriteAllText(dialog.FileName, builder.ToString());
                MessageBox.Show("Grid Data Saved !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            
        }

       
    }
}
