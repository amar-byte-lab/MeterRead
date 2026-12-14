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
namespace App_1Phase
{
    public partial class frmCPP : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        decimal CPPscalar = 0;
        string Cppunit = string.Empty;
        public frmCPP()
        {
            InitializeComponent();
        }

        private void lblRead_Click(object sender, EventArgs e)
        {

            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                ScreenReset();
                if (!chkRate.Checked && !chkScalarUnit.Checked && !chkActDeactivation.Checked)
                {
                    MessageBox.Show("Select Atleast One Option To Read!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return;
                }
                CPPscalar = 0;
                 txtcppRate.Text="";
                Cppunit = string.Empty;
                GrpCPP.Enabled = false;
                TextBox[] txtboxobject = new TextBox[] { txtcppRate };
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (chkRate.Checked)
                {
                    objLI.DisplayStatusMsg("Reading CPP Rate...", false);
                    Application.DoEvents();
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CPPRateDataStracture.CPPRateOBIS, txtboxobject, "0", 1M, DLMSDataStracture.CPPRateDataStracture.CPPRateClassID_1Phase, DLMSDataStracture.CPPRateDataStracture.CPPRateValueAttribute)) { CPPRateNo.Visible = true; }
                    else
                    {
                        DisplayCPPRate(GlobalObjects.objSerialComm.ReceiveBuffer, txtboxobject, Cppunit, CPPscalar);
                        CPPRateYes.Visible = true;
                    }
                }
                 txtboxobject = new TextBox[] { };
                if (chkScalarUnit.Checked)
                {
                    objLI.DisplayStatusMsg("Reading CPP Scalar && Unit...", false);
                    Application.DoEvents();
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CPPRateDataStracture.CPPRateOBIS, txtboxobject, "0", 1M, DLMSDataStracture.CPPRateDataStracture.CPPRateClassID_1Phase, DLMSDataStracture.CPPRateDataStracture.CPPRateValueAttribute_ScalarUnit)) { CPPScalUnitNo.Visible = true; }
                    {
                        DisplayUnit(GlobalObjects.objSerialComm.ReceiveBuffer);
                        CPPUNITSCALYes.Visible = true;
                    }

                }
                if (chkActDeactivation.Checked)
                {
                    objLI.DisplayStatusMsg("Reading CPP Activation && Deactivation Time...", false);
                    Application.DoEvents();
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CPPActivationDeactivationDataStracture.CPPActivationDeactivationOBIS, txtboxobject, "0", 1M, DLMSDataStracture.CPPActivationDeactivationDataStracture.CPPActivationDeactivationClassID, DLMSDataStracture.CPPActivationDeactivationDataStracture.CPPActivationDeactivationValueAttribute)) { CPPActDeactNo.Visible = true; }
                    else
                    {
                        DisplayActivationDeactivation(GlobalObjects.objSerialComm.ReceiveBuffer);
                        CPPActDeActYes.Visible = true;
                    }
                }
                objLI.DisplayStatusMsg("Configuration Read Successfully !", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                GrpCPP.Enabled = true;
            }


        }

        private void lblWrite_Click(object sender, EventArgs e)
        {

            Decimal objdec;
            chkScalarUnit.Checked = false;
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            objLI.DisplayStatusMsg("", false);
            ScreenReset();
            if (!chkRate.Checked && !chkActDeactivation.Checked)
            {
                MessageBox.Show("Select CPP Rate OR Activation/ De-Activation Time Option To Write!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();
                return;
            }

            if (chkRate.Checked)
            {
                if (!Decimal.TryParse(txtcppRate.Text.Trim(), out objdec))
                {
                    objLI.DisplayStatusMsg("Please Enter Valid CPP Rate as Numeric only!", true);
                    return;
                }
                if (Convert.ToDecimal(txtcppRate.Text.Trim()) <= 0 || Convert.ToDecimal(txtcppRate.Text.Trim()) > 300)
                {
                    objLI.DisplayStatusMsg("Please Enter Valid CPP Rate > 0 and <= 300 as Numeric only!", true);
                    return;
                }

            }
            try
            {              
                
                GrpCPP.Enabled = false;
                objLI.DisplayStatusMsg("", false);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (chkRate.Checked)
                {
                    objLI.DisplayStatusMsg("Writing CPP Rate...", false);
                    Application.DoEvents();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CPPRateDataStracture.CPPRateValueAttribute, DLMSDataStracture.CPPRateDataStracture.CPPRateOBIS, DLMSDataStracture.CPPRateDataStracture.CPPRateClassID_1Phase, DLMSDataStracture.CPPRateDataStracture.CPPRateDataType_1Phase, DLMSDataStracture.CPPRateDataStracture.CPPRateDataLength, GetCPPRateBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { CPPRateNo.Visible = true;  }
                    CPPRateYes.Visible = true;
                }                
                if (chkActDeactivation.Checked)
                {
                    objLI.DisplayStatusMsg("Writing CPP Activation && Deactivation Time...", false);
                    Application.DoEvents();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CPPActivationDeactivationDataStracture.CPPActivationDeactivationValueAttribute, DLMSDataStracture.CPPActivationDeactivationDataStracture.CPPActivationDeactivationOBIS, DLMSDataStracture.CPPActivationDeactivationDataStracture.CPPActivationDeactivationClassID, DLMSDataStracture.CPPActivationDeactivationDataStracture.CPPActivationDeactivationDataType, DLMSDataStracture.CPPActivationDeactivationDataStracture.CPPActivationDeactivationDataLength, GetCPPActivationBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { CPPActDeactNo.Visible = true;  }
                    CPPActDeActYes.Visible = true;
                }
                objLI.DisplayStatusMsg("Configuration Writting Successfully !", false);

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                GrpCPP.Enabled = true;
            }

        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkActDeactivation_CheckedChanged(object sender, EventArgs e)
        {
            if (chkActDeactivation.Checked) grpactdect.Enabled = true;
            else grpactdect.Enabled = false;
        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void frmCPP_Load(object sender, EventArgs e)
        {
            chkActDeactivation.Checked = false;
            grpactdect.Enabled = false;
            ScreenReset();
        }        
     
        private List<byte> GetCPPRateBytes()
        {

            List<byte> CPPRatebyte = new List<byte>();
            long cpprate = Convert.ToInt32(Convert.ToDecimal(txtcppRate.Text.Trim()) * 100);

            CPPRatebyte.Add(Convert.ToByte((cpprate & 0xFF00) >> 24));
            CPPRatebyte.Add(Convert.ToByte((cpprate & 0xFF00) >> 16));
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

        private List<byte> GetCPPActivationBytes()
        {

            List<byte> RTCbyte = new List<byte>();
            DateTime setdatetime = System.DateTime.Now;
            //------------------Activation Date Time--------------------------------
             setdatetime = dtpicActivation.Value;
             RTCbyte.Add(0x19);
             //RTCbyte.Add(0x09);
             //RTCbyte.Add(0x0C);
             RTCbyte.Add(Convert.ToByte((setdatetime.Year & 0xFF00) >> 8));
             RTCbyte.Add(Convert.ToByte(setdatetime.Year & 0x00FF));

            RTCbyte.Add(Convert.ToByte(setdatetime.Month));
            RTCbyte.Add(Convert.ToByte(setdatetime.Day));

            //RTCbyte.Add(0xff);
            RTCbyte.Add(Convert.ToByte(setdatetime.DayOfWeek));
            RTCbyte.Add(Convert.ToByte(setdatetime.Hour));
            RTCbyte.Add(Convert.ToByte(setdatetime.Minute));
            RTCbyte.Add(Convert.ToByte(setdatetime.Second));

            RTCbyte.Add(0xFF);
            RTCbyte.Add(0x80);
            RTCbyte.Add(0x00);
            RTCbyte.Add(0x00);
            //------------------De Activation Date Time--------------------------------
            setdatetime = dtpicDeActivation.Value;
            RTCbyte.Add(0x19);
            //RTCbyte.Add(0x09);
            //RTCbyte.Add(0x0C);
            RTCbyte.Add(Convert.ToByte((setdatetime.Year & 0xFF00) >> 8));
            RTCbyte.Add(Convert.ToByte(setdatetime.Year & 0x00FF));

            RTCbyte.Add(Convert.ToByte(setdatetime.Month));
            RTCbyte.Add(Convert.ToByte(setdatetime.Day));

            //RTCbyte.Add(0xff);
            RTCbyte.Add(Convert.ToByte(setdatetime.DayOfWeek));
            RTCbyte.Add(Convert.ToByte(setdatetime.Hour));
            RTCbyte.Add(Convert.ToByte(setdatetime.Minute));
            RTCbyte.Add(Convert.ToByte(setdatetime.Second));

            RTCbyte.Add(0xFF);
            RTCbyte.Add(0x80);
            RTCbyte.Add(0x00);
            RTCbyte.Add(0x00);
            return RTCbyte;
        }

        private void DisplayCPPRate(byte[] receivedData, TextBox[] txtboxobject, string displayFormat, decimal emf)
        {
            try
            {
                int startDataindx = 18;
                string[] TamperpersistanceTime = new string[8];

                
                        if (receivedData[startDataindx] == 0x06)//Double Long unsigned 4 byte
                        {
                            startDataindx++;
                            TamperpersistanceTime[0] = receivedData[startDataindx++].ToString("X");
                            TamperpersistanceTime[1] = receivedData[startDataindx++].ToString("X");
                            TamperpersistanceTime[2] = receivedData[startDataindx++].ToString("X");
                            TamperpersistanceTime[3] = receivedData[startDataindx++].ToString("X");
                            txtboxobject[0].Text = (Convert.ToDecimal(Convert.ToInt32((TamperpersistanceTime[0] + TamperpersistanceTime[1] + TamperpersistanceTime[2] + TamperpersistanceTime[3]), 16))/100M).ToString("0.00");
                        }
                   


            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }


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
                    string bUnit =Convert.ToInt32(Blockdata[nByteIndex++]).ToString("X");
                    if (bUnit == "A") cmbUnit.SelectedIndex=0;
                }
             }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }

              
        }

        private void DisplayActivationDeactivation(byte[] receivedData)
        {
            //------------------Activation---------------------------
            int year = 0; 
            year = (year | (int)receivedData[21]) << 8;
            year = (year | (int)receivedData[22]);

            int month = receivedData[23];
            int date = receivedData[24];
            int hour = receivedData[26];
            int minute = receivedData[27];
            int second = receivedData[28];

            dGVReadRTC.Rows.Add();
            dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colSNo"].Value = dGVReadRTC.RowCount;
            dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["colRTC"].Value = date.ToString("d2") + "/" + month.ToString("d2") + "/" + year.ToString("d2") + " " + hour.ToString("d2") + ":" + minute.ToString("d2") + ":" + second.ToString("d2");
            //----------------------------------Deactivation Time------------------------------------------------
            year = 0;
            year = (year | (int)receivedData[34]) << 8;
            year = (year | (int)receivedData[35]);

            month = receivedData[36];
            date = receivedData[37];
            hour = receivedData[39];
            minute = receivedData[40];
            second = receivedData[41];
            dGVReadRTC.Rows[dGVReadRTC.RowCount - 1].Cells["Deactivation"].Value = date.ToString("d2") + "/" + month.ToString("d2") + "/" + year.ToString("d2") + " " + hour.ToString("d2") + ":" + minute.ToString("d2") + ":" + second.ToString("d2");
        }
 

        private void txtcppRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void ScreenReset()
        {
            CPPRateNo.Visible = false;
            CPPRateYes.Visible = false;
            CPPScalUnitNo.Visible = false;
            CPPUNITSCALYes.Visible = false;
            CPPActDeactNo.Visible = false;
            CPPActDeActYes.Visible = false;            
        }

       
    }
}
