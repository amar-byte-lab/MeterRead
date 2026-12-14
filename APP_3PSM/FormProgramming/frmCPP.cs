using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Utilities;
using System.Threading;
using ApplicationInterface;


namespace APP_3Phase.FormProgramming
{
    public partial class frmCPP : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        string Cppunit = string.Empty;
        int CPPRateMax = 50000;
        int CPPDurationMax = 24 * 60 * 60;
        public enum IMGTYPE
        { 
            PASS,
            FAIL,
        };

        public enum SURVEYIP
        {
            LS_15MIN = 900,
            LS_30MIN = 1800,
            LS_60MIN = 3600,
        };

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        public frmCPP()
        {
            InitializeComponent();
           
        }

        private void txtcppduration_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void frmCPP_Load(object sender, EventArgs e)
        {           
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            ScreenReset();
            dtstarttime.Value = DateTime.Now;
            chkstarttime.Checked = true;
            chkRate.Checked = true;
            chkScalarUnit.Checked = true;
            chkcppduration.Checked = true;
            txthr.Enabled = false;
            cmbdatemin.Enabled = false;

            dtstarttime.Enabled = false;
            txthr.Enabled = false;
            cmbdatemin.Enabled = false;
          
        }

        private void btncppdurationread_Click(object sender, EventArgs e)
        {
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                ScreenReset();
                TextBox[] txtboxobject = new TextBox[] { txtcppduration };
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                objLI.DisplayStatusMsg("Reading CPP Duration...", false);
                Application.DoEvents();
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.CPPRateDataStracture.CPPDurationOBIS, txtboxobject, "0", 1M, DLMSDataStracture.CPPRateDataStracture.CPPDurationClassID, DLMSDataStracture.CPPRateDataStracture.CPPDurationValueAttribute)) {
                    showimg((int)IMGTYPE.FAIL, piccppduration);
                    gpcppsett.Enabled = false;
                }
                else
                {
                    
                    showimg((int)IMGTYPE.PASS, piccppduration);
                    gpcppsett.Enabled = true;
                    int ndatatype = 18;
                    string[] data = DLMSDataStracture.DLMSDataFormator(GlobalObjects.objSerialComm.ReceiveBuffer, ndatatype, true);
                    int ival = int.Parse(data[0]);
                    string db = (ival / (decimal)60.0).ToString();
                    txtcppduration.Text = db;

                }
                
            }
            catch(Exception)
            {

            }
            finally
            {
                objLI.PhysicalLayerDisconnect();
                objLI.DisplayStatusMsg("", false);
                this.Cursor = Cursors.Default;
            }
        }

        private void btncppdurationwrite_Click(object sender, EventArgs e)
        {
            try
            {
                gpcppsett.Enabled = false;
                gpcppduration.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                ScreenReset();
                TextBox[] txtboxobject = new TextBox[] { txtcppduration };
                Application.DoEvents();

                if(txtcppduration.TextLength < 1) 
                {
                    MessageBox.Show("Invalid CPP duration", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                int ival = int.Parse(txtcppduration.Text);

                if(ival > 64800)
                {
                    MessageBox.Show("Invalid CPP duration\nValue should be >= 0  and <= 18 hrs", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                objLI.DisplayStatusMsg("Writing CPP Duration..", false);
                Application.DoEvents();

                if (!objLI.WriteDataToMeter(DLMSDataStracture.CPPRateDataStracture.CPPDurationValueAttribute, DLMSDataStracture.CPPRateDataStracture.CPPDurationOBIS, DLMSDataStracture.CPPRateDataStracture.CPPDurationClassID, DLMSDataStracture.CPPRateDataStracture.CPPDurationDataType, DLMSDataStracture.CPPRateDataStracture.CPPDurationDataLength, GetCPPDurationBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal))
                {
                    showimg((int)IMGTYPE.FAIL, piccppduration);
                  
                }
                else
                {
                   showimg((int)IMGTYPE.PASS, piccppduration);
                }

            }
            catch (Exception)
            {

            }
            finally
            {
                objLI.PhysicalLayerDisconnect();
                objLI.DisplayStatusMsg("", false);
                this.Cursor = Cursors.Default;
                gpcppduration.Enabled = true;
                gpcppsett.Enabled = true;
            }
        }

        private void txtcppRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void ScreenReset()
        { 
            piccppduration.Image = null;
            piccpprate.Image = null;
            picstarttime.Image = null;
            piccppscaler.Image = null;
            
        }

       
        private void showimg(int imgtype, PictureBox pbox)
        {
            Bitmap img = null;
            switch(imgtype)
            {
                case (int)IMGTYPE.PASS:
                    img = new Bitmap(APP_3Phase.Properties.Resources.Tick_View);
                    pbox.Image = img;
                    break;
                case (int)IMGTYPE.FAIL:
                    img = new Bitmap(APP_3Phase.Properties.Resources.Cancel_View);
                    pbox.Image = img;
                    break;
            }
        }

        private List<byte> GetCPPRateBytes()
        {

            List<byte> CPPRatebyte = new List<byte>();
            UInt16 cpprate = Convert.ToUInt16(txtcppRate.Text.Trim());
            CPPRatebyte.Add(Convert.ToByte((cpprate & 0xFF00) >> 8));
            CPPRatebyte.Add(Convert.ToByte(cpprate & 0x00FF));
            return CPPRatebyte;
        }

        private List<byte> GetCPPScalarUNITBytes()
        {
            List<byte> CPPScalarUnitbyte = new List<byte>();
            CPPScalarUnitbyte.Add(0x15);
            if (cmbScalar.SelectedIndex == (int)DLMSDataStracture.CPP_Scalar.FF) CPPScalarUnitbyte.Add(0xFF);
            else if (cmbScalar.SelectedIndex == (int)DLMSDataStracture.CPP_Scalar.FE) CPPScalarUnitbyte.Add(0xFE);
            else if (cmbScalar.SelectedIndex == (int)DLMSDataStracture.CPP_Scalar.FD) CPPScalarUnitbyte.Add(0xFD);
            CPPScalarUnitbyte.Add(0x16);
            CPPScalarUnitbyte.Add(0x0A);
            return CPPScalarUnitbyte;
        }

        private List<byte> GetCPPDurationBytes()
        {
            List<byte> CPPDuration = new List<byte>();
            int ival = 60*60*byte.Parse(txtcppduration.Text) + 60* byte.Parse(cmbstartmin.Text);
            CPPDuration.Add((byte)(ival >> 24));
            CPPDuration.Add((byte)(ival >> 16));
            CPPDuration.Add((byte)(ival >> 8));
            CPPDuration.Add((byte)ival);
            return CPPDuration;
        }

        private List<byte> GetCPPStarttimeBytes()
        {
            List<byte> RTCbyte = new List<byte>();
            DateTime setdatetime = System.DateTime.Now;
            //------------------Activation Date Time--------------------------------
            setdatetime = dtstarttime.Value;
            
            RTCbyte.Add(Convert.ToByte((setdatetime.Year & 0xFF00) >> 8));
            RTCbyte.Add(Convert.ToByte(setdatetime.Year & 0x00FF));

            RTCbyte.Add(Convert.ToByte(setdatetime.Month));
            RTCbyte.Add(Convert.ToByte(setdatetime.Day));

            //RTCbyte.Add(0xff);
            RTCbyte.Add(0xff);
            RTCbyte.Add(Convert.ToByte(byte.Parse(txthr.Text)));
            RTCbyte.Add(Convert.ToByte(byte.Parse(cmbdatemin.Text)));
            RTCbyte.Add(Convert.ToByte(0));

            RTCbyte.Add(0xFF);
            RTCbyte.Add(0x80);
            RTCbyte.Add(0x00);
            RTCbyte.Add(0x00);
            return RTCbyte;
        }

        private void DisplayUnit(byte[] Blockdata)
        {
            try
            {
                string data = string.Empty;
                int nByteIndex = 0;
                nByteIndex = 18;
                nByteIndex++;
                if (Blockdata[nByteIndex] == 0x02)
                {
                    nByteIndex++;
                    nByteIndex++;
                    int bScale = Blockdata[nByteIndex++];
                    nByteIndex++;

                    if ((Blockdata[nByteIndex] >= 0x1B) && (Blockdata[nByteIndex] <= 0x20))
                    {
                        bScale = (Byte)(bScale - 3);
                    }
                    String strTemp = "";
                    if (bScale > 127)
                    {
                        bScale = 255 - bScale + 1;
                        strTemp = "-" + bScale.ToString();
                    }
                    else
                    {
                        strTemp = bScale.ToString();
                    }
                    cmbScalar.Text = strTemp;
                    string bUnit = Convert.ToInt32(Blockdata[nByteIndex++]).ToString("X");
                    if (bUnit == "A") cmbUnit.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }


        }

        private void btnreadcppsett_Click(object sender, EventArgs e)
        {
            if (!chkstarttime.Checked && !chkRate.Checked && !chkScalarUnit.Checked && !chkcppduration.Checked)
            {
                MessageBox.Show("Please select atleast one option", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            objLI.DisplayStatusMsg("", false);
            ScreenReset();
            TextBox txtb = new TextBox();
            TextBox[] txtboxobject = new TextBox[] { txtb };
            Application.DoEvents();
            gpcppsett.Enabled = false;
            gpcppduration.Enabled = false;

            try
            {
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;

                if (chkstarttime.Checked)
                {
                    objLI.DisplayStatusMsg("Reading CPP Start time...", false);
                    Application.DoEvents();
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CPPRateDataStracture.CPPRateOBIS, txtboxobject, "0", 1M, DLMSDataStracture.CPPRateDataStracture.CPPStarttimeClassID, DLMSDataStracture.CPPRateDataStracture.CPPStarttimeAttribute))
                    {
                        showimg((int)IMGTYPE.FAIL, picstarttime);
                    }
                    else
                    {
                        showimg((int)IMGTYPE.PASS, picstarttime);
                        int year = 0;
                        year = (year | (int)GlobalObjects.objSerialComm.ReceiveBuffer[20]) << 8;
                        year = (year | (int)GlobalObjects.objSerialComm.ReceiveBuffer[21]);
                        int month = GlobalObjects.objSerialComm.ReceiveBuffer[22];
                        int date = GlobalObjects.objSerialComm.ReceiveBuffer[23];
                        int hour = GlobalObjects.objSerialComm.ReceiveBuffer[25];
                        int minute = GlobalObjects.objSerialComm.ReceiveBuffer[26];
                        int second = GlobalObjects.objSerialComm.ReceiveBuffer[27];
                        DateTime dt = new DateTime(year, month, date, hour, minute, second);
                        dtstarttime.Value = dt;
                    }
                }

                if (chkRate.Checked)
                {
                    objLI.DisplayStatusMsg("Reading CPP Rate...", false);
                    Application.DoEvents();
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CPPRateDataStracture.CPPRateOBIS, txtboxobject, "0", 1M, DLMSDataStracture.CPPRateDataStracture.CPPRateClassID, DLMSDataStracture.CPPRateDataStracture.CPPRateValueAttribute)) 
                    {
                        showimg((int)IMGTYPE.FAIL, piccpprate);
                    }
                    else
                    {
                        showimg((int)IMGTYPE.PASS, piccpprate);
                        int ndatatype = 18;
                        string[] data = DLMSDataStracture.DLMSDataFormator(GlobalObjects.objSerialComm.ReceiveBuffer, ndatatype, true);
                        txtcppRate.Text = data[0];
                    }
                }

                if (chkScalarUnit.Checked)
                {
                    objLI.DisplayStatusMsg("Reading CPP Scaler...", false);
                    Application.DoEvents();
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CPPRateDataStracture.CPPRateOBIS, txtboxobject, "0", 1M, DLMSDataStracture.CPPRateDataStracture.CPPRateClassID, DLMSDataStracture.CPPRateDataStracture.CPPRateValueAttribute_ScalarUnit))
                    {
                        showimg((int)IMGTYPE.FAIL, piccppscaler);
                    }
                    else
                    {
                        showimg((int)IMGTYPE.PASS, piccppscaler);
                        DisplayUnit(GlobalObjects.objSerialComm.ReceiveBuffer);
                    }
                }
            }
            catch (System.Exception )
            {
            	
            }
            finally
            {
                objLI.PhysicalLayerDisconnect();
                objLI.DisplayStatusMsg("", false);
                gpcppsett.Enabled = true;
                gpcppduration.Enabled = true;
                this.Cursor = Cursors.Default;
            }
                    
        }

        private void btnwritecppsett_Click(object sender, EventArgs e)
        {
            if (!chkstarttime.Checked && !chkRate.Checked && !chkScalarUnit.Checked && !chkcppduration.Checked)
            {
                MessageBox.Show("Please select at least one option", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            gpcppsett.Enabled = false;
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            objLI.DisplayStatusMsg("", false);
            ScreenReset();
            TextBox txtb = new TextBox();
            TextBox[] txtboxobject = new TextBox[] { txtb };
            Application.DoEvents();

            try
            {
                if(chkcppduration.Checked)
                {
                    if (txtcppduration.TextLength < 1)
                    {
                        MessageBox.Show("Invalid CPP duration", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    int ival = int.Parse(txtcppduration.Text);

                    if (ival > 18)
                    {
                        MessageBox.Show("Invalid CPP duration\nValue should be >= 0 and <= 18 hrs", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }
                
                }
                if (chkRate.Checked)
                {
                    int objint;

                    if (!int.TryParse(txtcppRate.Text.Trim(), out objint))
                    {
                        objLI.DisplayStatusMsg("Please Enter Valid CPP Rate as Numeric only!", true);
                        return;
                    }
                    if (Convert.ToInt32(txtcppRate.Text.Trim()) <= 0 || Convert.ToInt32(txtcppRate.Text.Trim())> 50000)
                    {
                        objLI.DisplayStatusMsg("Please Enter Valid CPP Rate in Range of 0-" + CPPRateMax.ToString() + " as Numeric only!", true);
                        return;
                    }
                }

                gpcppsett.Enabled = false;
                gpcppduration.Enabled = false;
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;

                if(chkcppduration.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CPPRateDataStracture.CPPDurationValueAttribute, DLMSDataStracture.CPPRateDataStracture.CPPDurationOBIS, DLMSDataStracture.CPPRateDataStracture.CPPDurationClassID, DLMSDataStracture.CPPRateDataStracture.CPPDurationDataType, DLMSDataStracture.CPPRateDataStracture.CPPDurationDataLength, GetCPPDurationBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal))
                    {
                        showimg((int)IMGTYPE.FAIL, piccppduration);
                        return;
                    }
                    else
                    {
                        showimg((int)IMGTYPE.PASS, piccppduration);
                    }
                }
                if (chkstarttime.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CPPRateDataStracture.CPPStarttimeAttribute, DLMSDataStracture.CPPRateDataStracture.CPPRateOBIS, DLMSDataStracture.CPPRateDataStracture.CPPStarttimeClassID, DLMSDataStracture.CPPRateDataStracture.CPPStarttimeDataType, DLMSDataStracture.CPPRateDataStracture.CPPStarttimeDataLength, GetCPPStarttimeBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal))
                    {
                        showimg((int)IMGTYPE.FAIL, picstarttime);
                        return;
                    }
                    else
                    {
                        showimg((int)IMGTYPE.PASS, picstarttime);
                    }
                }

                if (chkRate.Checked)
                {
                    objLI.DisplayStatusMsg("Writing CPP Rate...", false);
                    Application.DoEvents();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CPPRateDataStracture.CPPRateValueAttribute, DLMSDataStracture.CPPRateDataStracture.CPPRateOBIS, DLMSDataStracture.CPPRateDataStracture.CPPRateClassID, DLMSDataStracture.CPPRateDataStracture.CPPRateDataType, DLMSDataStracture.CPPRateDataStracture.CPPRateDataLength, GetCPPRateBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { showimg((int)IMGTYPE.FAIL, piccpprate); return; }
                    showimg((int)IMGTYPE.PASS, piccpprate);
                }
               
            }
            catch (System.Exception)
            {
            	
            }
            finally
            {
                objLI.PhysicalLayerDisconnect();
                objLI.DisplayStatusMsg("", false);
                gpcppsett.Enabled = true;
                gpcppduration.Enabled = true;
                this.Cursor = Cursors.Default;
            }
        }

        private void lblRead_Click(object sender, EventArgs e)
        {
            if (!chkstarttime.Checked && !chkRate.Checked && !chkScalarUnit.Checked && !chkcppduration.Checked)
            {
                MessageBox.Show("Please select at least one option", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            objLI.DisplayStatusMsg("", false);
            ScreenReset();
            TextBox txtb = new TextBox();
            TextBox[] txtboxobject = new TextBox[] { txtb };
            Application.DoEvents();
            gpcppsett.Enabled = false;
            gpcppduration.Enabled = false;
          
            try
            {
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;

                if (chkcppduration.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CPPRateDataStracture.CPPDurationOBIS, txtboxobject, "0", 1M, DLMSDataStracture.CPPRateDataStracture.CPPDurationClassID, DLMSDataStracture.CPPRateDataStracture.CPPDurationValueAttribute))
                    {
                        showimg((int)IMGTYPE.FAIL, piccppduration);
                        gpcppsett.Enabled = false;
                    }
                    else
                    {
                        showimg((int)IMGTYPE.PASS, piccppduration);
                        gpcppsett.Enabled = true;
                        int ndatatype = 18;
                        string[] data = DLMSDataStracture.DLMSDataFormator(GlobalObjects.objSerialComm.ReceiveBuffer, ndatatype, true);
                        int ival = int.Parse(data[0]);
                        
                        int ihr = (int)(ival / (decimal)3600.0);
                        string db = ihr.ToString();
                        txtcppduration.Text = db;

                        int itemp  = (ival - ihr * 3600);
                        int imin = itemp / 60;

                        cmbstartmin.Text = imin.ToString();
                    }
                }

                if (chkstarttime.Checked)
                {
                    objLI.DisplayStatusMsg("Reading CPP Start time...", false);
                    Application.DoEvents();
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CPPRateDataStracture.CPPRateOBIS, txtboxobject, "0", 1M, DLMSDataStracture.CPPRateDataStracture.CPPStarttimeClassID, DLMSDataStracture.CPPRateDataStracture.CPPStarttimeAttribute))
                    {
                        showimg((int)IMGTYPE.FAIL, picstarttime);
                    }
                    else
                    {
                        showimg((int)IMGTYPE.PASS, picstarttime);
                        int year = 0;
                        year = (year | (int)GlobalObjects.objSerialComm.ReceiveBuffer[20]) << 8;
                        year = (year | (int)GlobalObjects.objSerialComm.ReceiveBuffer[21]);
                        int month = GlobalObjects.objSerialComm.ReceiveBuffer[22];
                        int date = GlobalObjects.objSerialComm.ReceiveBuffer[23];
                        int hour = GlobalObjects.objSerialComm.ReceiveBuffer[25];
                        int minute = GlobalObjects.objSerialComm.ReceiveBuffer[26];
                        int second = GlobalObjects.objSerialComm.ReceiveBuffer[27];
                        DateTime dt = new DateTime(year, month, date, hour, minute, second);
                        txthr.Text = hour.ToString();
                        cmbdatemin.Text = minute.ToString();
                        dtstarttime.Value = dt;
                    }
                }

                if (chkRate.Checked)
                {
                    objLI.DisplayStatusMsg("Reading CPP Rate...", false);
                    Application.DoEvents();
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CPPRateDataStracture.CPPRateOBIS, txtboxobject, "0", 1M, DLMSDataStracture.CPPRateDataStracture.CPPRateClassID, DLMSDataStracture.CPPRateDataStracture.CPPRateValueAttribute))
                    {
                        showimg((int)IMGTYPE.FAIL, piccpprate);
                    }
                    else
                    {
                        showimg((int)IMGTYPE.PASS, piccpprate);
                        int ndatatype = 18;
                        string[] data = DLMSDataStracture.DLMSDataFormator(GlobalObjects.objSerialComm.ReceiveBuffer, ndatatype, true);
                        txtcppRate.Text = data[0];
                    }
                }

                if (chkScalarUnit.Checked)
                {
                    Thread.Sleep(200);
                    objLI.DisplayStatusMsg("Reading CPP Scaler...", false);
                    Application.DoEvents();
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CPPRateDataStracture.CPPRateOBIS, txtboxobject, "0", 1M, DLMSDataStracture.CPPRateDataStracture.CPPRateClassID, DLMSDataStracture.CPPRateDataStracture.CPPRateValueAttribute_ScalarUnit))
                    {
                        showimg((int)IMGTYPE.FAIL, piccppscaler);
                    }
                    else
                    {
                        showimg((int)IMGTYPE.PASS, piccppscaler);
                        DisplayUnit(GlobalObjects.objSerialComm.ReceiveBuffer);
                    }
                }
            }
            catch (System.Exception)
            {

            }
            finally
            {
                objLI.AssociationDisconnect();
                objLI.DisplayStatusMsg("", false);
                gpcppsett.Enabled = true;
                gpcppduration.Enabled = true;
                this.Cursor = Cursors.Default;
            }
            
        }

        private void lblWrite_Click(object sender, EventArgs e)
        {
            if (!chkstarttime.Checked && !chkRate.Checked && !chkScalarUnit.Checked && !chkcppduration.Checked)
            {
                MessageBox.Show("Please select at least one option", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            gpcppsett.Enabled = false;
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            objLI.DisplayStatusMsg("", false);
            ScreenReset();
            TextBox txtb = new TextBox();
            TextBox[] txtboxobject = new TextBox[] { txtb };
            Application.DoEvents();

            try
            {
                if (chkcppduration.Checked)
                {
                    
                    if (txtcppduration.TextLength < 1)
                    {
                        MessageBox.Show("Invalid CPP duration", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    int ival = 60 * 60* int.Parse(txtcppduration.Text) + 60 * int.Parse(cmbstartmin.Text);

                    if (ival <= 0 || ival > CPPDurationMax)
                    {
                        objLI.DisplayStatusMsg("Invalid CPP duration\nValue should be > 0 &&  <= 24 hrs", true);
                        MessageBox.Show("Invalid CPP duration\nValue should be > 0 && <= 24 hrs", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;


                    }
 

                }
                if (chkRate.Checked)
                {
                    int objint;

                    if (!int.TryParse(txtcppRate.Text.Trim(), out objint))
                    {
                        objLI.DisplayStatusMsg("Please Enter Valid CPP Rate as Numeric only!", true);                       
                        MessageBox.Show("Please Enter Valid CPP Rate as Numeric only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                        
                    }
                    if (Convert.ToInt32(txtcppRate.Text.Trim()) <= 0 || Convert.ToInt32(txtcppRate.Text.Trim()) > CPPRateMax)
                    {
                        objLI.DisplayStatusMsg("Please Enter Valid CPP Rate in Range of 0-" + CPPRateMax.ToString() + " as Numeric only!", true);
                        MessageBox.Show("Please Enter Valid CPP Rate in Range of 0-" + CPPRateMax.ToString() + " as Numeric only!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                       
                        
                    }
                }

                if(chkstarttime.Checked)
                {
                    if(cmbstartmin.Items.Count <= 0)
                    {
                        MessageBox.Show("Please read meter clock first", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    if(!isvalidate())
                    {
                        MessageBox.Show("Invalid start date", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }
                }

                gpcppsett.Enabled = false;
                gpcppduration.Enabled = false;
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;

                if (chkcppduration.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CPPRateDataStracture.CPPDurationValueAttribute, DLMSDataStracture.CPPRateDataStracture.CPPDurationOBIS, DLMSDataStracture.CPPRateDataStracture.CPPDurationClassID, DLMSDataStracture.CPPRateDataStracture.CPPDurationDataType, DLMSDataStracture.CPPRateDataStracture.CPPDurationDataLength, GetCPPDurationBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal))
                    {
                        showimg((int)IMGTYPE.FAIL, piccppduration);
                    }
                    else
                    {
                        showimg((int)IMGTYPE.PASS, piccppduration);
                    }
                }
                if (chkstarttime.Checked)
                {
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CPPRateDataStracture.CPPStarttimeAttribute, DLMSDataStracture.CPPRateDataStracture.CPPRateOBIS, DLMSDataStracture.CPPRateDataStracture.CPPStarttimeClassID, DLMSDataStracture.CPPRateDataStracture.CPPStarttimeDataType, DLMSDataStracture.CPPRateDataStracture.CPPStarttimeDataLength, GetCPPStarttimeBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal))
                    {
                        showimg((int)IMGTYPE.FAIL, picstarttime);
                    }
                    else
                    {
                        showimg((int)IMGTYPE.PASS, picstarttime);
                    }
                }

                if (chkRate.Checked)
                {
                    objLI.DisplayStatusMsg("Writing CPP Rate...", false);
                    Application.DoEvents();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CPPRateDataStracture.CPPRateValueAttribute, DLMSDataStracture.CPPRateDataStracture.CPPRateOBIS, DLMSDataStracture.CPPRateDataStracture.CPPRateClassID, DLMSDataStracture.CPPRateDataStracture.CPPRateDataType, DLMSDataStracture.CPPRateDataStracture.CPPRateDataLength, GetCPPRateBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { showimg((int)IMGTYPE.FAIL, piccpprate); }
                    showimg((int)IMGTYPE.PASS, piccpprate);
                }
            }
            catch (System.Exception )
            {

            }
            finally
            {
                objLI.PhysicalLayerDisconnect();
                objLI.DisplayStatusMsg("", false);
                gpcppsett.Enabled = true;
                gpcppduration.Enabled = true;
                this.Cursor = Cursors.Default;
            }
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       

        private void chkcppduration_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcppduration.Checked)
            {
                if(ReadLSCapturePeriod())
                {
                    txtcppduration.Enabled = true;
                    cmbstartmin.Enabled = true;
                }
                else
                {
                    txtcppduration.Enabled = false;
                    cmbstartmin.Enabled = false;
                }

            }
            else
            {
                txtcppduration.Enabled = false;
                cmbstartmin.Enabled = false;
            }
        }

        private bool ReadLSCapturePeriod()
        {
            try
            {
               
                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ConnectToMeter()) return false;
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.LSCapturePeriodDataStracture.LSCapturePeriodOBIS, txtboxobject, "0", 1M, DLMSDataStracture.LSCapturePeriodDataStracture.LSCapturePeriodClassID, DLMSDataStracture.LSCapturePeriodDataStracture.LSCapturePeriodValueAttribute)) return false;
                DisplayLSCapturePeriod(GlobalObjects.objSerialComm.ReceiveBuffer);
                
                return true;
            }
            catch (Exception )
            {
                
                return false;
            }
            finally
            {
                objLI.AssociationDisconnect();
                objLI.DisplayStatusMsg("", false);
                Thread.Sleep(200);
            }
        }

        private void DisplayLSCapturePeriod(byte[] receivedData)
        {
            int compValue = 0;
            int[] itemarr = null;
            compValue = (compValue | (int)receivedData[19]) << 8;
            compValue = (compValue | (int)receivedData[20]);

            cmbstartmin.Items.Clear();
            cmbdatemin.Items.Clear();

            if(compValue == (int)SURVEYIP.LS_15MIN)
            {
                itemarr = new int[] { 0, 15, 30, 45 };
            }
            else if (compValue == (int)SURVEYIP.LS_30MIN)
            {
                itemarr = new int[] { 0, 30};
            }
            else if (compValue == (int)SURVEYIP.LS_60MIN)
            {
                itemarr = new int[] { 0 };
            }
           
            for (int i = 0; i <  itemarr.Count(); i++)
            {
                cmbstartmin.Items.Add(itemarr[i].ToString());
                cmbdatemin.Items.Add(itemarr[i].ToString());
            }

            cmbstartmin.SelectedIndex = 0;
            cmbdatemin.SelectedIndex = 0;
        }

        private void txtcppduration_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int ival = int.Parse(txtcppduration.Text);

               if (ival > 24 || ival < 0)
                {
                    MessageBox.Show("Invalid value \nValue should be from 0 to 24", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtcppduration.Text = "24";
                }
            }
            catch (System.Exception )
            {
                MessageBox.Show("Invalid value", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtcppduration.Text = "0";
            }
            
        }

        private bool ReadMeterClock()
        {
            try
            {

                TextBox[] txtboxobject = new TextBox[] { };
                if (!objLI.ConnectToMeter()) return false;
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.MeterRTCDataStracture.MeterRTCOBIS, txtboxobject, "0", 1M, DLMSDataStracture.MeterRTCDataStracture.MeterRTCClassID, DLMSDataStracture.MeterRTCDataStracture.MeterRTCValueAttribute)){
                    return false;
                }
                DisplayMeterRTC(GlobalObjects.objSerialComm.ReceiveBuffer);

                return true;
            }
            catch (Exception )
            {

                return false;
            }
            finally
            {
                objLI.AssociationDisconnect();
                objLI.DisplayStatusMsg("", false);
            }
        }

        private void DisplayMeterRTC(byte[] receivedData)
        {
            int year = 0;// receivedData[21];
            year = (year | (int)receivedData[20]) << 8;
            year = (year | (int)receivedData[21]);

            int month = receivedData[22];
            int date = receivedData[23];
            int hour = receivedData[25];
            int minute = receivedData[26];
            int second = receivedData[27];

            
            dtstarttime.Value = new DateTime(year, month, date, hour, 0, 0);

            if (cmbdatemin.Items.Count > 0) cmbdatemin.SelectedIndex = 0;

            lbmeterclock.Text = date.ToString("d2") + "/" + month.ToString("d2") + "/" + year.ToString("d2") + " " + hour.ToString("d2") + ":" + minute.ToString("d2") + ":" + second.ToString("d2");

            txthr.Text = hour.ToString();
        }

        private void chkmeterclock_CheckedChanged(object sender, EventArgs e)
        {
            if (!chkmeterclock.Checked) return;

            if(ReadMeterClock())
            {
                dtstarttime.Enabled = true;
                txthr.Enabled = true;
                cmbdatemin.Enabled = true;
               
            }
            else
            {
                dtstarttime.Enabled = false;
                txthr.Enabled = false;
                cmbdatemin.Enabled = false;
               
            }
        }

        private void txthr_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int ival = int.Parse(txthr.Text);

                if (ival > 23 || ival < 0)
                {
                    MessageBox.Show("Invalid value \nValue should be from 0 to 23", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txthr.Text = "23";
                }

                int year = dtstarttime.Value.Year;
                int month = dtstarttime.Value.Month;
                int day = dtstarttime.Value.Day;
                int cmbmin = 0;

                if(cmbdatemin.Text.Length > 0)
                 cmbmin= int.Parse(cmbdatemin.Text);

                dtstarttime.Value = new DateTime(year, month, day, ival, cmbmin, 0);
            }
            catch (System.Exception )
            {
                MessageBox.Show("Invalid value", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txthr.Text = "0";
            }
        }

        private bool isvalidate()
        {
            try
            {
                DateTime dt1 = dtstarttime.Value;

                IFormatProvider culture = new System.Globalization.CultureInfo("fr-FR", true);

                DateTime dt2 = DateTime.Parse(lbmeterclock.Text, culture, System.Globalization.DateTimeStyles.AssumeLocal);


                if (dt1.Ticks < dt2.Ticks)
                    return false;

                return true;

            }
            catch (Exception)
            {
            	
            }
            
            return false;
        }

        private void cmbdatemin_SelectedIndexChanged(object sender, EventArgs e)
        {
            int year = dtstarttime.Value.Year;
            int month = dtstarttime.Value.Month;
            int day = dtstarttime.Value.Day;
            int hour = dtstarttime.Value.Hour;
            int cmbmin = 0;

            if (cmbdatemin.Text.Length > 0)
                cmbmin = int.Parse(cmbdatemin.Text);

            dtstarttime.Value = new DateTime(year, month, day, hour, cmbmin, 0);

        }
    }
}
