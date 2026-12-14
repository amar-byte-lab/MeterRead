using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using Utilities;
using System.IO;
using ApplicationInterface;
namespace App_1Phase.FormInitialisation
{
    public partial class frmReadEEPROM : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        LayerInterface objLI = new LayerInterface();
        byte[] HDLCCommand = new byte[200];
        string data = string.Empty;
        bool flgstop = false;
        int MaxBuffSize = 65535;
        public frmReadEEPROM()
        {
            InitializeComponent();
        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {

            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void lblRead_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;         
            try
            {
                lblstatus.Text = "";
                flgstop = false;
                lblHold.Enabled = true;
                lblExport.Enabled = false;
                grpconfigEEPROM.Enabled = false;
                lstDisplay.Items.Clear();
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                if (!IsValidateInput()) return;
                objLI.DisplayStatusMsg("", false);
                TextBox[] texobj = new TextBox[] { };
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;

                int addressstart = Convert.ToInt32(txtstartAdd.Text, 16);
                int noofBytes = Convert.ToInt32(txtNoofBytes.Text);
                int CurrentReadAddress = addressstart;
                int totalPacketToRead = (noofBytes / 30) + 1;
                int BytestoRead = 30;
                int nobyteRemain = noofBytes;
                lstDisplay.Items.Add("");
                while (CurrentReadAddress < addressstart + noofBytes)
                {
                    if (flgstop) break;
                    if (nobyteRemain < 30) BytestoRead = nobyteRemain;
                    if (CurrentReadAddress + BytestoRead >= (MaxBuffSize + 1)) BytestoRead = (MaxBuffSize + 1) - CurrentReadAddress;
                    if (CurrentReadAddress >= MaxBuffSize + 1) {  break; }
                    List<byte> parabyte = GetReadStructByte(CurrentReadAddress, BytestoRead);
                    if (!objLI.ReadBlockFromMeter(DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMOBIS, texobj, "0", 1M, DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMClassID, DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMValueAttribute, DLMSDataStracture.DataStractureAccessSelector.Range_descriptor, parabyte)) return;
                   
                    if (!FillDataInGrid(GlobalObjects.objSerialComm.ReceiveBuffer, CurrentReadAddress)) break;
                    CurrentReadAddress = CurrentReadAddress + BytestoRead;
                    nobyteRemain = nobyteRemain - BytestoRead;
                    lstDisplay.SelectedIndex = lstDisplay.Items.Count-1;
                    lblstatus.Text = "              Reading Packet : " + (lstDisplay.Items.Count - 1).ToString() + "/" + totalPacketToRead.ToString();
                    Application.DoEvents();
                    Thread.Sleep(100);
                }
                lblstatus.Text = "              Readout Packet : " + (lstDisplay.Items.Count - 1).ToString() + "/" + totalPacketToRead.ToString();
                objLI.DisplayStatusMsg("Reading Data Succesfully !", false);
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString());
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpconfigEEPROM.Enabled = true;
                lblExport.Enabled = true;
            }
        }
        private bool FillDataInGrid(byte[] Blockdata, int Readaddress)
        {
            try
            {
                string StartAddress = Readaddress.ToString("X");
                StartAddress = StartAddress.PadLeft(4, '0');
                string data = string.Empty;
                int capture_object_definition;                
                int nRowIndex = 0;
                int nByteIndex = 18;
                int byteCnt = nByteIndex + 2;
                string[] strvalue = new string[56];
                capture_object_definition = Blockdata[nByteIndex + 1];

                byte[] buffer = new byte[capture_object_definition];
                string StrData = "";
                while (nRowIndex++ < capture_object_definition)
                {
                    string tmpval=Blockdata[byteCnt++].ToString("X");
                    StrData = StrData + " " + tmpval.PadLeft(2,'0');
                }
                StrData = "0x" + StartAddress + "  " + StrData;
                lstDisplay.Items.Add(StrData);
               
                Application.DoEvents();
                Application.DoEvents();
                Application.DoEvents();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        private bool IsValidateInput()
        {
            try
            {
                int objint;
                if (!int.TryParse(txtNoofBytes.Text, out objint))
                {
                    MessageBox.Show("Please Enter No. of Bytes as Numeric Only !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtNoofBytes.Focus();
                    return false;
                }
                if (Convert.ToInt32(txtNoofBytes.Text) > MaxBuffSize + 1 || Convert.ToInt32(txtNoofBytes.Text) <= 0)
                {
                    MessageBox.Show("Please Enter No. of Bytes <=" + (MaxBuffSize + 1).ToString() + " and > 0 !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtNoofBytes.Focus();
                    return false;
                }
                int addressstart = Convert.ToInt32(txtstartAdd.Text, 16);
                if (addressstart > MaxBuffSize || addressstart < 0)
                {
                    MessageBox.Show("Please Enter Address In Range of 0x00 to 0xFFFF !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtstartAdd.Focus();
                    return false;
                }

                return true;

            }
            catch (Exception)
            {
                MessageBox.Show("Invalid Address/Input", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtstartAdd.Focus();
                return false;
            }
        }
        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmReadEEPROM_Load(object sender, EventArgs e)
        {
            lblHold.Enabled = false;
            lblExport.Enabled = false;
            lstDisplay.DrawMode = DrawMode.OwnerDrawFixed;
            lstDisplay.DrawItem += new DrawItemEventHandler(lstDisplay_DrawItem);
        }
        private List<byte> GetReadStructByte(int CurrentReadAddress, int BytestoRead)
        {
           
            int noofBytes = BytestoRead;
            string StartAddress = CurrentReadAddress.ToString("X");
            StartAddress = StartAddress.PadLeft(4, '0');

            List<byte> EEPROMbyte = new List<byte>();
            EEPROMbyte.Add(DLMSDataStracture.DataStractureAccessSelector.Range_descriptor);
            EEPROMbyte.Add(DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMDataType);
            EEPROMbyte.Add(DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMDataLength);


            EEPROMbyte.Add(0x12);//double-long-unsigned
            EEPROMbyte.Add((byte)Convert.ToInt32(StartAddress.Substring(0, 2),16));
            EEPROMbyte.Add((byte)Convert.ToInt32(StartAddress.Substring(2, 2), 16));

            EEPROMbyte.Add(0x12);//double-long-unsigned
            EEPROMbyte.Add(Convert.ToByte((noofBytes & 0xFF00) >> 8));
            EEPROMbyte.Add(Convert.ToByte(noofBytes & 0x00FF));
           
            return EEPROMbyte;


        }

        private void txtNoofBytes_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtstartAdd_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtstartAdd.Text = txtstartAdd.Text.ToUpper();
            if (char.IsNumber(e.KeyChar) || e.KeyChar == 'A' || e.KeyChar == 'B' || e.KeyChar == 'C' || e.KeyChar == 'D' || e.KeyChar == 'E' || e.KeyChar == 'F' ) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void chkReadEEPROM_CheckedChanged(object sender, EventArgs e)
        {
            if (chkReadEEPROM.Checked) { txtstartAdd.Text = "0"; txtNoofBytes.Text = (MaxBuffSize + 1).ToString(); }
            else { txtstartAdd.Text = ""; txtNoofBytes.Text = ""; txtstartAdd.Focus(); }
        }

        private void lstDisplay_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            Brush textBrush = SystemBrushes.ControlText;
            Font drawFont = e.Font;

            if (e.Index > 0)
            {
                if (e.Index % 2 == 0) textBrush = Brushes.Red;
                else textBrush = Brushes.Blue;                
                e.Graphics.DrawString(lstDisplay.Items[e.Index].ToString(), drawFont, textBrush, e.Bounds);
            }
        }

        private void lblHold_Click(object sender, EventArgs e)
        {
            flgstop = true;
            lblHold.Enabled = false;
            lblExport.Enabled = true;
            Application.DoEvents();
            Application.DoEvents();
            Application.DoEvents();
        }

        private void lblExport_Click(object sender, EventArgs e)
        {
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                if (lstDisplay.Items.Count <= 0) { objLI.DisplayStatusMsg("No Data To Save !", true); return; }
                String strFileName;
                SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
                SaveFileDialog1.Filter = "TXT Files (*.txt)|*.cfg|All Files (*.*)|*.*";
                SaveFileDialog1.FileName = "E350_EEPROM_" + System.DateTime.Now.ToString("ddMMHHmmss");
                DialogResult result = SaveFileDialog1.ShowDialog();
                if (result != DialogResult.OK) return;
                strFileName = SaveFileDialog1.FileName;
                FileStream file1 = new FileStream(strFileName, FileMode.Create);
                StreamWriter wr1 = new StreamWriter(file1);

                string StrData = "";
                int nRowIndex = 0;
                while (nRowIndex < lstDisplay.Items.Count)
                {

                    StrData = StrData + lstDisplay.Items[nRowIndex++] + "\n";
                }
                wr1.Write(StrData);
                wr1.Close();
                file1.Close();
                objLI.DisplayStatusMsg("File Saved Successfully !", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Save Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnWrite_Click(object sender, EventArgs e)
        {
            try
            {
                
                int MaxWriteAddress = 0xFFFF;
                lblstatus.Text = "";
                int addressstart = -1;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                grpconfigEEPROM.Enabled = false;
               //  txtInputBytes.Text.Length;
                addressstart = Convert.ToInt32(txtstartAdd.Text, 16);

                if (addressstart < 0 || addressstart > MaxWriteAddress )
                {
                    MessageBox.Show("Please Enter Address In Range of 0x00 to 0x" +  MaxWriteAddress.ToString("X2") , "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtstartAdd.Focus();
                    return;
                }
               

                if (txtInputBytes.Text.Trim().Length < 2 || txtInputBytes.Text.Trim().Length % 2 != 0)
                {
                    MessageBox.Show("Please Enter Valid Data Value In 2 Digit Hex Format only !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    txtInputBytes.Focus();
                    return;
                }
                
                
                Application.DoEvents();
                
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;

                if (!objLI.WriteDataToMeter(DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMValueAttribute, DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMOBIS, DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMClassID, DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMDataType, DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMDataLength, GetEEPROMbytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;

                 
                objLI.DisplayStatusMsg("Writting Successfull!", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpconfigEEPROM.Enabled = true;
            }     
        }

        public List<byte> GetEEPROMbytes()
        {
            int addressstart = Convert.ToInt32(txtstartAdd.Text, 16);
            string ipValue = txtInputBytes.Text.Trim();
            ipValue = ipValue.Replace("\r\n", "");
            List<byte> EEPROMbyte = new List<byte>();
            byte len = Convert.ToByte(ipValue.Length/2);
            //EEPROMbyte.Add(0x02);
            //EEPROMbyte.Add(0x02);
           
            string StartAddress = addressstart.ToString("X");
            StartAddress = StartAddress.PadLeft(4, '0');
            EEPROMbyte.Add(0x12);//double-long-unsigned
            EEPROMbyte.Add((byte)Convert.ToInt32(StartAddress.Substring(0, 2), 16));
            EEPROMbyte.Add((byte)Convert.ToInt32(StartAddress.Substring(2, 2), 16));
            EEPROMbyte.Add(0x09);//Hex String
            EEPROMbyte.Add(len);
 
            int countchar = 0;
            while (countchar < ipValue.Length)
            {
                EEPROMbyte.Add(Convert.ToByte(ipValue.Substring(countchar, 2), 16));
                countchar += 2;
            }
            return EEPROMbyte;
        }

        private void txtInputBytes_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtInputBytes.Text = txtInputBytes.Text.ToUpper();
            if (char.IsNumber(e.KeyChar) || e.KeyChar == 'A' || e.KeyChar == 'B' || e.KeyChar == 'C' || e.KeyChar == 'D' || e.KeyChar == 'E' || e.KeyChar == 'F') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;

            txtNoofBytes.Text = (txtInputBytes.Text.Length + 1).ToString();
        }

    }
}
