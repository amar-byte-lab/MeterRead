using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using Utilities;
using System.IO;
using System.Configuration;
using System.Diagnostics;
using ApplicationInterface;
namespace APP_3Phase.Initialisation
{
    public partial class frmImageTransfer : Form
    {
        public enum DATASTRUCTURE
        {

        };

        ImageTransfer objimgtx = new ImageTransfer();
        int imageblocksize;
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
       
        UpdateEventArgs args = null;

        List<byte> imageInititData = new List<byte>();
        public byte class_id = 18;
        public byte[] logicalname = new byte[] { 0x0,0x1,0x10,0x0,0x10,0xFF};
        public byte image_block_size_attid = 0x02;
        public byte image_transferred_blocks_status_attid = 0x03;
        public byte image_first_not_transferred_block_number_attid = 0x04;
        public byte image_transfer_enabled_attid = 0x05;
        public int image_transfer_status_attid = 0x06;
        public byte image_to_activate_info_attid = 0x07;
        byte[] HDLCCommand = new byte[200];        
        string data = string.Empty;

        #region Enums

        private enum ResetCode
        {
            Success,
            Fail,
            TimeOut,
            SignOnFailed,
            CosemConnectionFailed,
            AccessDenied
        }

        #endregion
        
        public frmImageTransfer()
        {
            InitializeComponent();
        }

        private void btnbrowse_Click(object sender, EventArgs e)
        {
            if(openImageFileDialog.ShowDialog() == DialogResult.OK)
            {
                StreamReader streamReader = new StreamReader(openImageFileDialog.FileName, Encoding.UTF8);
                string text = streamReader.ReadToEnd();
                streamReader.Close();

                text = text.Replace(":", "");
                text = text.Replace("\r\n", "");
                //text = text.Replace("\")
                //int size = new System.IO.FileInfo(openImageFileDialog.FileName).Length;
                lbfilesize.Text = (text.Length/2).ToString();
                richTextBox1.Text = openImageFileDialog.FileName;
            }
        }

        private void frmImageTransfer_Load(object sender, EventArgs e)
        {
            openImageFileDialog.Filter = "All files (*)|*|All files (*.*)|*.*";
            openImageFileDialog.InitialDirectory = @"C:\";
            openImageFileDialog.Title = "Select Image File . . . .";
            string strpath = ConfigurationManager.AppSettings["filepath"];
        }

        private void btnimageblocksize_Click(object sender, EventArgs e)
        {
            try
            {
                btnimageblocksize.Focus();
                if (txtimageidentifier.TextLength < 8) 
                {
                    MessageBox.Show("Please Provide Valid Image Identifier", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (lbfilesize.Text.Length < 1)
                {
                    MessageBox.Show("Please select Image File", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                double imagesize = double.Parse(lbfilesize.Text);
                
                lbimageblocksize.Text = "";
                objimgtx.objl1.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();

                if (!objimgtx.objl1.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (!objimgtx.getImageBlocjsize()) return;
                imagedata objimgdata = new imagedata();
                objimgdata.img_identifier = txtimageidentifier.Text;
                objimgdata.img_size = uint.Parse(lbfilesize.Text);

                if (!objimgtx.image_transfer_initiate(objimgdata)) return;

                lbimageblocksize.Text = objimgtx.image_block_size.ToString();
                string contents = System.IO.File.ReadAllText(openImageFileDialog.FileName);
                contents = contents.Replace(":", "");
                contents = contents.Replace("\r\n", "");
                
                updatelist(contents, (int)objimgtx.image_block_size);
                     if (!image_block_transfer()) return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
             
            }
        }

//         public bool image_transfer_initiate(string imageidentifier, double imgsize)
//         {
//             imageInititData.Clear();
//             System.Text.UTF8Encoding encoding = new System.Text.UTF8Encoding();
//             byte [] imgidentifier = encoding.GetBytes(txtimageidentifier.Text);
//             imageInititData.AddRange(imgidentifier);
//             UInt32 imagesize = (UInt32)imgsize;
//             byte[] byteArray = BitConverter.GetBytes(imagesize);
//             Array.Reverse(byteArray);
//             objLI.ActionToMeter(1, imgidentifier, byteArray);
//             return false;
//         }

        public bool image_block_transfer()
        {
            try
            {
                txtimageidentifier.Enabled = false;
                txtpktsize.Enabled = false;
                btnimageblocksize.Enabled = false;
                btnbrowse.Enabled = false;
                System.Text.UTF8Encoding encoding = new System.Text.UTF8Encoding();
                byte lastblockstatus = 0;
                bool methodblock = false;
                for (int i = 0; i < dataGridView1.Rows.Count-1; i++)
                {
                    lbstatus.Text = "Sending Block No:  " + (i + 1).ToString("00") + " / " + (dataGridView1.Rows.Count-1).ToString();
                    Application.DoEvents();
                    if (i == (dataGridView1.Rows.Count - 2)) lastblockstatus = 0x01;
                    if (!objimgtx.image_block_transfer((UInt32)(i + 1), dataGridView1.Rows[i].Cells[1].Value.ToString(), lastblockstatus, methodblock)) 
                    {
                        lbstatus.Text = "Error in communication";
                        Application.DoEvents();
                        return false; 
                    }
                    
                    dataGridView1.Rows[i].Selected = true;
                    dataGridView1.FirstDisplayedScrollingRowIndex = i;
                    dataGridView1.Update();
                    methodblock = true;
                }
                lbstatus.Text = "Data Transfered Successfully ";
                Application.DoEvents();
                return true;
            }
            catch (System.Exception)
            {
            	
            }
            finally
            {
                btnimageblocksize.Enabled = true;
                btnbrowse.Enabled = true;
                txtimageidentifier.Enabled = true;
                txtpktsize.Enabled = true;
               // this.Cursor = Cursors.Arrow;
                Application.DoEvents();
            }

            return false;
        }

        public void DisplayImageBlocksize(byte[] recvbuffer)
        {
            UInt16 myval1 = (UInt16)(0x100 * recvbuffer[0x13] + recvbuffer[0x14]);
            UInt16 myval2 = (UInt16)(0x100 * recvbuffer[0x15] + recvbuffer[0x16]);
            UInt32 myval = (UInt32)(0x10000 * myval1 + myval2);
            lbimageblocksize.Text = myval.ToString();
            imageblocksize = (int)myval;
            imageblocksize = 256;
        }


        public void updatelist(string data, int iblocksize)
        {
            int pktsize = int.Parse(txtpktsize.Text) * 2;
            double d = ((data.Length * 10.0) / (iblocksize * 10.0));
            int itotalpkt = (int)Math.Ceiling((decimal)(d));
           // dataGridView1.Rows.Clear();
            Application.DoEvents();
            dataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.EnableResizing;
         //   dataGridView1.Rows.Clear();
           // dataGridView1.Rows.Add(itotalpkt);
            DataTable mydt = new DataTable();

            mydt.Columns.Add("Block No");
            mydt.Columns.Add("Image Data");

            for (int i = 0; i < itotalpkt; i++)
            {
                try
                {
                    //256
                    //dataGridView1.Rows[i].Cells[0].Value = (i + 1).ToString();
                    if ((i * pktsize + pktsize) < data.Length)
                    {
                        //listView1.Items[i].SubItems.Add(data.Substring(i * 256, 256));
                        // dataGridView1.Rows[i].Cells[1].Value = data.Substring(i * 256, 256);
                        mydt.Rows.Add((i + 1).ToString(), data.Substring(i * pktsize, pktsize));
                    }
                    else
                    {
                       // listView1.Items[i].SubItems.Add(data.Substring((i) * 256));
                      //  dataGridView1.Rows[i].Cells[1].Value = data.Substring((i) * 256);
                        mydt.Rows.Add((i + 1).ToString(), data.Substring((i) * pktsize));
                        break;
                    }

                }
                catch (System.Exception)
                {
                    MessageBox.Show(""); 
                }

                dataGridView1.DataSource = mydt;
                dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
                dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
                
            }

            Application.DoEvents();
            
        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            lbstatus.Text = e.msg;
            Application.DoEvents();
            System.Threading.Thread.Sleep(300);
           // UpdateMsg(this, args);
        }

        private void textBox1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyValue >= '0' && e.KeyValue <= '9')
                e.Handled = false;
            else if (e.KeyValue >= 'A' && e.KeyValue <= 'F')
                e.Handled = false;
            else if (e.KeyValue >= 'a' && e.KeyValue <= 'f')
                e.Handled = false;
            else if (e.KeyValue == '\b')
                e.Handled = false;
            else
                e.Handled = true;

        }

        private void txtpktsize_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar == '\b')
                e.Handled = false;
            else
                e.Handled = true;
        }
    }
}
