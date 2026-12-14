using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using ApplicationInterface;
using SerialCommunication;
using System.Xml;
namespace APP_1PhaseNonDLMS
{
    public partial class frmReadEEPROM : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        IECSerialComm objIECSerial = new IECSerialComm();
        IECLayerInterface objIECLI = new IECLayerInterface();
        IECCommonMethods objiecCmmmethod = new IECCommonMethods();        
        bool flgstop = false;

        public frmReadEEPROM()
        {
            InitializeComponent();
        }

        private void frmEEPROMread_Load(object sender, EventArgs e)
        {
            lstDisplay.DrawMode = DrawMode.OwnerDrawFixed;
            lstDisplay.DrawItem += new DrawItemEventHandler(lstDisplay_DrawItem);
            chkReadEEPROM.Checked = true;
            stslblmsg.Text = "";
            btnhold.Enabled = false;

            
        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void optionReadEEPROM_CheckedChanged(object sender, EventArgs e)
        {
            txtstartAdd.Text = "0000";
            txtEndAdd.Text = "7FFF";
            if (chkReadEEPROM.Checked)
            {                 
                txtstartAdd.ReadOnly = true;
                txtEndAdd.ReadOnly = true;
            }
            else
            {
                txtstartAdd.ReadOnly = false;
                txtEndAdd.ReadOnly = false;               
                txtstartAdd.Focus();
            }

        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            btnhold.Enabled = true;
            btnRead.Enabled = false;
            btncancel.Enabled = false;
            flgstop = false;
            btnhold.Focus();
            lstDisplay.Items.Clear();
            lstDisplay.Items.Add("-----------------------Start----------------------");
            objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();              
            string readresponse = "";            
            try
            {
                string[] straddress = EEPROMaddress();
                this.Cursor = Cursors.WaitCursor;
                if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return;
                int Cmdcount=0;
                while (straddress[Cmdcount]!=null)
                {

                        //-----------------------Creating Command------------------------------
                        string[] strcmd = straddress[Cmdcount++].Split(',');
                        string strtNoofBytes = strcmd[1];
                        string addressByte = strcmd[0];
                        string tempaddressByte = (Int64.Parse(addressByte, System.Globalization.NumberStyles.HexNumber) - 12288).ToString("X").PadLeft(4, '0');
                        string Command = objIECSerial._SOH + objIECSerial._R1 + objIECSerial._STX + objIECSerial.StrToHexCmd(addressByte) + objIECSerial._BStart + objIECSerial.StrToHexCmd(strtNoofBytes) + objIECSerial._BEnd + objIECSerial._ETX + "14"; //--14 --> default BCC
                        Command =string.Join("", objiecCmmmethod.GetCommandList(Command,false).ToArray());
                        objIECLI.DisplayStatusMsg("Reading Address : " + addressByte + "[" + strtNoofBytes + "]", false);
                        Application.DoEvents();
                       //----------------------Updating XML File for read Command --------------------
                        if(!UpdateXMLTag("EEPROM_RCommand", Command))break;
                       //----------------------------Reading Data From Address----------------------
                        readresponse = objIECLI.ReadDataBuffer("EEPROM_RCommand");
                        if (readresponse.IndexOf("Error") < 0) lstDisplay.Items.Add(tempaddressByte + "     " + DisplayData(readresponse));
                        else
                        {
                            MessageBox.Show("Meter Response :" + readresponse, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            objIECLI.DisplayStatusMsg("Invalid Meter Response !", true);
                            return;
                        }                   
                        if (flgstop) break;
                        Application.DoEvents();
                        Application.DoEvents();
                        Application.DoEvents();
                 }  
                objIECLI.DisplayStatusMsg("Command Executed !", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objIECLI.IECAssociationDisconnect();
                flgstop = false;
                btnhold.Enabled = false;
                btnRead.Enabled = true;
                btncancel.Enabled = true;
                this.Cursor = Cursors.Default;               
            }       
        }

        private bool UpdateXMLTag(string TagName, string tagNamedValue)
        {
            try
            {
                string filePath = AppDomain.CurrentDomain.BaseDirectory + @"\Configuration\" + "1PCommandRepository.xml";
                DataSet ds = new DataSet();
                ds.ReadXml(filePath);
                foreach (DataRow row in ds.Tables[0].Select("TAGNO = '" + TagName + "'"))
                {
                    row[1] = tagNamedValue;
                }

                ds.Tables[0].AcceptChanges();
                ds.WriteXml(filePath);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
         
        private string DisplayData(string strdata)
        {
             int rcnt=0;
             strdata = objiecCmmmethod.GetMattachedRecords(strdata);
             string strfvalue="";
             while(rcnt< strdata.Length)
             {
             strfvalue+=strdata.Substring(rcnt,2) + " ";
              rcnt+=2;
             }

             return strfvalue;
         }

        private string[] EEPROMaddress()
        {
            string[] straddress = new string[1100];
            long startadd = 0;
            long endadd = 32768;            
            int addcnt = 0;
            try
            {
                txtstartAdd.Text = txtstartAdd.Text.ToUpper();
                txtEndAdd.Text = txtEndAdd.Text.ToUpper();
                    string strtempaddress = "0000";
                    if (!chkReadEEPROM.Checked)
                    {
                        startadd = Int64.Parse(txtstartAdd.Text, System.Globalization.NumberStyles.HexNumber);
                        endadd = Int64.Parse(txtEndAdd.Text, System.Globalization.NumberStyles.HexNumber);
                    }
                    while ((startadd+30) < endadd)
                    {
                         
                            strtempaddress = (startadd + 12288).ToString("X"); //Add 3000 in base address
                            while (strtempaddress.Length < 4) strtempaddress = "0" + strtempaddress;
                            straddress[addcnt] = strtempaddress +",1E";
                            addcnt++;
                        
                        startadd += 30;
                    }
                    if (endadd-startadd  > 0)
                    {
                        strtempaddress = ((startadd) + 12288).ToString("X"); //Add 3000 in base address
                        while (strtempaddress.Length < 4) strtempaddress = "0" + strtempaddress;
                        string noofBytes = "";
                        noofBytes =((endadd - startadd)+1).ToString("X");
                        while (noofBytes.Length < 2) noofBytes = "0" + noofBytes;
                        straddress[addcnt] = strtempaddress + "," + noofBytes;
                        addcnt++;
                    }
                
                return straddress;
            }
            catch (Exception)
            {
                return straddress;
            }
        }

        private void lstDisplay_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            Brush textBrush = SystemBrushes.ControlText;
            Font drawFont = e.Font;

            if (e.Index>0)
            {
                if (e.Index % 2==0) textBrush = Brushes.Red;
                else textBrush = Brushes.Blue;
                //if((e.State & DrawItemState.Selected) > 0)
                //drawFont = new Font(drawFont.FontFamily, drawFont.Size, FontStyle.Bold);
                //else if((e.State & DrawItemState.Selected) > 0)
                //{
                //textBrush = SystemBrushes.HighlightText;
                //}
                e.Graphics.DrawString(lstDisplay.Items[e.Index].ToString(), drawFont, textBrush, e.Bounds);
            }

        }

        private void txtstartAdd_Leave(object sender, EventArgs e)
        {
            txtstartAdd.Text = txtstartAdd.Text.ToUpper();
           
        }

        private void txtEndAdd_Leave(object sender, EventArgs e)
        {
            txtEndAdd.Text = txtEndAdd.Text.ToUpper();
        }

        private void btnhold_Click(object sender, EventArgs e)
        {
            flgstop = true;             
         
        }
        
    }
}
