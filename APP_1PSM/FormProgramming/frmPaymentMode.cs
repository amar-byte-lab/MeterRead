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
    public partial class frmPaymentMode : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        AppSettings objappSettings = new AppSettings();
        UpdateEventArgs args = null;
       // bool IsMultiPhaseSmartmeter = false;
        public frmPaymentMode()
        {
            InitializeComponent();
            //if (objappSettings.GetMeterMode() == 2) IsMultiPhaseSmartmeter = true;
        }

        private void lblRead_Click(object sender, EventArgs e)
        {

            try
            {
                ResetScreen();
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                if (!chkPaymentMode.Checked && !chkLastRechargeAmount.Checked && !chkLastRechargeTime.Checked && !chkTotalAmountatLastRecharge.Checked && !chkCurrentBalance.Checked && !chkCurrentBalanceTime.Checked)
                {
                    MessageBox.Show("Select at Least one Option To Read!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return;
                }
                
                 
                 
                
                GrpCPP.Enabled = false;
                TextBox[] txtboxobject = new TextBox[] {  };
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                
                if (chkPaymentMode.Checked)
                {
                   
                    cmbPaymentMode.SelectedIndex = -1;
                    objLI.DisplayStatusMsg("Reading Payment Mode...", false);
                    Application.DoEvents();
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.PaymentOpertationDataStracture.PaymentModeOBIS, txtboxobject, "0", 1M, DLMSDataStracture.PaymentOpertationDataStracture.PaymentClassID, DLMSDataStracture.PaymentOpertationDataStracture.PaymentValueAttribute)) { PBPaymentMode.Image = App_1Phase.Properties.Resources.Cancel_View; }
                    else
                    {
                        if (GlobalObjects.objSerialComm.ReceiveBuffer[19] <= 1) cmbPaymentMode.SelectedIndex = GlobalObjects.objSerialComm.ReceiveBuffer[19];
                        PBPaymentMode.Image = App_1Phase.Properties.Resources.Tick_View;
                    }
                }
                if (chkLastRechargeAmount.Checked)
                {
                    txtLatRechargeAmount.Text = "";
                   
                    objLI.DisplayStatusMsg("Reading Last Token Recharge Amount...", false);
                    Application.DoEvents();
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.PaymentOpertationDataStracture.LastTokenRechargeAmountOBIS, txtboxobject, "0", 1M, DLMSDataStracture.PaymentOpertationDataStracture.PaymentClassID, DLMSDataStracture.PaymentOpertationDataStracture.PaymentValueAttribute)) {PBLastRechargeAmount.Image = App_1Phase.Properties.Resources.Cancel_View;  }
                    else 
                    {
                       DisplayPaymentDetails(GlobalObjects.objSerialComm.ReceiveBuffer, txtLatRechargeAmount);
                       PBLastRechargeAmount.Image = App_1Phase.Properties.Resources.Tick_View;
                    }
                }
                if (chkLastRechargeTime.Checked)
                {
                    objLI.DisplayStatusMsg("Reading Last Token Recharge Time ...", false);
                    Application.DoEvents();
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.PaymentOpertationDataStracture.LastTokenRechargeTimeOBIS, txtboxobject, "0", 1M, DLMSDataStracture.PaymentOpertationDataStracture.PaymentClassID, DLMSDataStracture.PaymentOpertationDataStracture.PaymentValueAttribute)) { PBLastRechargeTime.Image = App_1Phase.Properties.Resources.Cancel_View; }
                    else
                    {
                        DisplayTimeStamp(GlobalObjects.objSerialComm.ReceiveBuffer,dpLastRechargeTime);
                        PBLastRechargeTime.Image = App_1Phase.Properties.Resources.Tick_View;
                    }
                }
                if (chkTotalAmountatLastRecharge.Checked)
                {
                    txtTotalAmount.Text = "";
                  
                    objLI.DisplayStatusMsg("Reading Amount At Last Recharge ...", false);
                    Application.DoEvents();
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.PaymentOpertationDataStracture.TotalAmountAtLastRechargeOBIS, txtboxobject, "0", 1M, DLMSDataStracture.PaymentOpertationDataStracture.PaymentClassID, DLMSDataStracture.PaymentOpertationDataStracture.PaymentValueAttribute)) { PBTotalRechargeAmount.Image = App_1Phase.Properties.Resources.Cancel_View; }
                    else
                    {
                        DisplayPaymentDetails(GlobalObjects.objSerialComm.ReceiveBuffer, txtTotalAmount);
                        PBTotalRechargeAmount.Image = App_1Phase.Properties.Resources.Tick_View;
                    }
                }
                if (chkCurrentBalance.Checked)
                {
                    txtCurrentBalance.Text = "";
                    objLI.DisplayStatusMsg("Reading Current Balance Amount...", false);
                    Application.DoEvents();
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.PaymentOpertationDataStracture.CurrentBalanceAmountOBIS, txtboxobject, "0", 1M, DLMSDataStracture.PaymentOpertationDataStracture.PaymentClassID, DLMSDataStracture.PaymentOpertationDataStracture.PaymentValueAttribute)) { PBCurrentBalanceAmount.Image = App_1Phase.Properties.Resources.Cancel_View; }
                    else
                    {
                        DisplayPaymentDetails(GlobalObjects.objSerialComm.ReceiveBuffer, txtCurrentBalance);
                        PBCurrentBalanceAmount.Image = App_1Phase.Properties.Resources.Tick_View;
                    }
                }
                if (chkCurrentBalanceTime.Checked)
                {
                    objLI.DisplayStatusMsg("Reading Current Balance Time...", false);
                    Application.DoEvents();
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.PaymentOpertationDataStracture.CurrentBalanceTimeOBIS, txtboxobject, "0", 1M, DLMSDataStracture.PaymentOpertationDataStracture.PaymentClassID, DLMSDataStracture.PaymentOpertationDataStracture.PaymentValueAttribute)) { PBCurrentBalanceTime.Image = App_1Phase.Properties.Resources.Cancel_View; }
                    else
                    {
                        DisplayTimeStamp(GlobalObjects.objSerialComm.ReceiveBuffer, dpCurrentBalanceTime);
                        PBCurrentBalanceTime.Image = App_1Phase.Properties.Resources.Tick_View;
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

          
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            objLI.DisplayStatusMsg("", false);
            if (!chkPaymentMode.Checked && !chkLastRechargeAmount.Checked && !chkLastRechargeTime.Checked && !chkTotalAmountatLastRecharge.Checked && !chkCurrentBalance.Checked && !chkCurrentBalanceTime.Checked)
            {
                MessageBox.Show("Select at Least one Option To Write!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();
                return;
            }
            ResetScreen();
            if (!IsValidConfiguration()) return;

            try
            {              
                
                GrpCPP.Enabled = false;
                objLI.DisplayStatusMsg("", false);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                byte AmountDataType = AmountDataType = DLMSDataStracture.PaymentOpertationDataStracture.LastTokenRechargeAmountDataType_1PSM;//Signed value, will be same for both 1&3PSM// DLMSDataStracture.PaymentOpertationDataStracture.LastTokenRechargeAmountDataType;
                //if (!IsMultiPhaseSmartmeter) AmountDataType = DLMSDataStracture.PaymentOpertationDataStracture.LastTokenRechargeAmountDataType_1PSM;
                if (chkPaymentMode.Checked)
                {
                    objLI.DisplayStatusMsg("Writing CPP Rate...", false);
                    Application.DoEvents();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.PaymentOpertationDataStracture.PaymentValueAttribute, DLMSDataStracture.PaymentOpertationDataStracture.PaymentModeOBIS, DLMSDataStracture.PaymentOpertationDataStracture.PaymentClassID, DLMSDataStracture.PaymentOpertationDataStracture.PaymentModeDataType, DLMSDataStracture.PaymentOpertationDataStracture.PaymentModeDataLength, GetPaymentModeBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { PBPaymentMode.Image = App_1Phase.Properties.Resources.Cancel_View;}
                    else PBPaymentMode.Image = App_1Phase.Properties.Resources.Tick_View;
                }
                if (chkLastRechargeAmount.Checked)
                {
                    objLI.DisplayStatusMsg("Writing Payment Mode...", false);
                    Application.DoEvents();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.PaymentOpertationDataStracture.PaymentValueAttribute, DLMSDataStracture.PaymentOpertationDataStracture.LastTokenRechargeAmountOBIS, DLMSDataStracture.PaymentOpertationDataStracture.PaymentClassID, AmountDataType, DLMSDataStracture.PaymentOpertationDataStracture.LastTokenRechargeAmountDataLength, GetRechargeAmountBytes(txtLatRechargeAmount), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { PBLastRechargeAmount.Image = App_1Phase.Properties.Resources.Cancel_View; }
                    else PBLastRechargeAmount.Image = App_1Phase.Properties.Resources.Tick_View;
                }
                if (chkLastRechargeTime.Checked)
                {
                    objLI.DisplayStatusMsg("Writing Last Token Recharge Time...", false);
                    Application.DoEvents();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.PaymentOpertationDataStracture.PaymentValueAttribute, DLMSDataStracture.PaymentOpertationDataStracture.LastTokenRechargeTimeOBIS, DLMSDataStracture.PaymentOpertationDataStracture.PaymentClassID, DLMSDataStracture.PaymentOpertationDataStracture.LastTokenRechargeTimeDataType, DLMSDataStracture.PaymentOpertationDataStracture.LastTokenRechargeTimeDataLength, GetPaymentTimeBytes(dpLastRechargeTime), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { PBLastRechargeTime.Image = App_1Phase.Properties.Resources.Cancel_View; }
                    else PBLastRechargeTime.Image = App_1Phase.Properties.Resources.Tick_View;
                }
                if (chkTotalAmountatLastRecharge.Checked)
                {
                    objLI.DisplayStatusMsg("Writing Total Amount At Last Recharge...", false);
                    Application.DoEvents();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.PaymentOpertationDataStracture.PaymentValueAttribute, DLMSDataStracture.PaymentOpertationDataStracture.TotalAmountAtLastRechargeOBIS, DLMSDataStracture.PaymentOpertationDataStracture.PaymentClassID, AmountDataType, DLMSDataStracture.PaymentOpertationDataStracture.TotalAmountAtLastRechargeDataLength, GetRechargeAmountBytes(txtTotalAmount), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { PBTotalRechargeAmount.Image = App_1Phase.Properties.Resources.Cancel_View; }
                    else PBTotalRechargeAmount.Image = App_1Phase.Properties.Resources.Tick_View;
                }
                if (chkCurrentBalance.Checked)
                {
                    objLI.DisplayStatusMsg("Writing Current Balance Amount...", false);
                    Application.DoEvents();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.PaymentOpertationDataStracture.PaymentValueAttribute, DLMSDataStracture.PaymentOpertationDataStracture.CurrentBalanceAmountOBIS, DLMSDataStracture.PaymentOpertationDataStracture.PaymentClassID, AmountDataType, DLMSDataStracture.PaymentOpertationDataStracture.CurrentBalanceAmountDataLength, GetRechargeAmountBytes(txtCurrentBalance), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { PBCurrentBalanceAmount.Image = App_1Phase.Properties.Resources.Cancel_View; }
                    else PBCurrentBalanceAmount.Image = App_1Phase.Properties.Resources.Tick_View;
                }
                if (chkCurrentBalanceTime.Checked)
                {
                    objLI.DisplayStatusMsg("Writing Current Balance Time...", false);
                    Application.DoEvents();
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.PaymentOpertationDataStracture.PaymentValueAttribute, DLMSDataStracture.PaymentOpertationDataStracture.CurrentBalanceTimeOBIS, DLMSDataStracture.PaymentOpertationDataStracture.PaymentClassID, DLMSDataStracture.PaymentOpertationDataStracture.CurrentBalanceTimeDataType, DLMSDataStracture.PaymentOpertationDataStracture.CurrentBalanceTimeDataLength, GetPaymentTimeBytes(dpCurrentBalanceTime), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) { PBCurrentBalanceTime.Image = App_1Phase.Properties.Resources.Cancel_View; }
                    else PBCurrentBalanceTime.Image = App_1Phase.Properties.Resources.Tick_View;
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

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
              
        private List<byte> GetPaymentModeBytes()
        {
            List<byte> paymentModebyte = new List<byte>();
            paymentModebyte.Add((byte)cmbPaymentMode.SelectedIndex);
            return paymentModebyte;
        }

        private List<byte> GetRechargeAmountBytes(TextBox txtip)
        {
            List<byte> LastRechargeAmount = new List<byte>();
            long PaymentLastRechargeAmount = Convert.ToInt32(Convert.ToDecimal(txtip.Text.Trim()));

            LastRechargeAmount.Add(Convert.ToByte((PaymentLastRechargeAmount & 0xFF000000) >> 24));
            LastRechargeAmount.Add(Convert.ToByte((PaymentLastRechargeAmount & 0xFF0000) >> 16));
            LastRechargeAmount.Add(Convert.ToByte((PaymentLastRechargeAmount & 0xFF00) >> 8));
            LastRechargeAmount.Add(Convert.ToByte(PaymentLastRechargeAmount & 0x00FF));
            return LastRechargeAmount;
        }

        private List<byte> GetPaymentTimeBytes(DateTimePicker dtpicker)
        {
            List<byte> RTCbyte = new List<byte>();
            DateTime setdatetime = System.DateTime.Now;
            //------------------Activation Date Time--------------------------------
            setdatetime = dtpicker.Value;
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
            RTCbyte.Add(0xFF);
            return RTCbyte;
        }

        private void DisplayPaymentDetails(byte[] receivedData, TextBox txtbox)
        {
            try
            {
                string[] data = DLMSDataStracture.DLMSDataFormator(GlobalObjects.objSerialComm.ReceiveBuffer, 18, false);
                if (data.Length < 1) return ;
                txtbox.Text = data[0]; 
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
                   // cmbScalar.Text = strTemp;
                    string bUnit =Convert.ToInt32(Blockdata[nByteIndex++]).ToString("X");
                    //if (bUnit == "A") cmbUnit.SelectedIndex=0;
                }
             }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }

              
        }

        private void DisplayTimeStamp(byte[] receivedData, DateTimePicker ptp)
        {
            try
            {
                int year = 0;// receivedData[21];
                year = (year | (int)receivedData[20]) << 8;
                year = (year | (int)receivedData[21]);

                int month = receivedData[22];
                int date = receivedData[23];
                int dayofWeek = receivedData[24];
                int hour = receivedData[25];
                int minute = receivedData[26];
                int second = receivedData[27];

                //int year = 0;
                //year = (year | (int)receivedData[21]) << 8;
                //year = (year | (int)receivedData[22]);

                //int month = receivedData[23];
                //int date = receivedData[24];
                //int hour = receivedData[26];
                //int minute = receivedData[27];
                //int second = receivedData[28];

                ptp.Value = new DateTime(year, month, date, hour, minute, second);// date.ToString("d2") + "/" + month.ToString("d2") + "/" + year.ToString("d2") + " " + hour.ToString("d2") + ":" + minute.ToString("d2") + ":" + second.ToString("d2");
            }
            catch (Exception)
            {
                ptp.Value = new DateTime();

            }
        }

       

        private void frmPaymentMode_Load(object sender, EventArgs e)
        {
            ResetScreen();
                       
        }

        private void ResetScreen()
        {
            PBPaymentMode.Image = null;
            PBLastRechargeAmount.Image = null;
            PBLastRechargeTime.Image = null;
            PBTotalRechargeAmount.Image = null;
            PBCurrentBalanceAmount.Image = null;
            PBCurrentBalanceTime.Image = null;
        }
        private bool IsValidConfiguration()
        {
            long minVal = 0;
            long maxVal = 0xFFFFFFFF;
           /* if (!IsMultiPhaseSmartmeter) //--Set common for both 1&3 PSM*/ { minVal = -1000000; maxVal = 999999; } //--Value should be between -999999 & 999999
            try
            {
                if (chkPaymentMode.Checked)
                {
                    if (cmbPaymentMode.SelectedIndex < 0)
                    {
                        objLI.DisplayStatusMsg("Please Select Valid Payment Mode!", true);
                        return false;
                    }
                }
                if (chkLastRechargeAmount.Checked)
                {
                    if (Convert.ToDecimal(txtLatRechargeAmount.Text.Trim()) <= minVal || Convert.ToDecimal(txtLatRechargeAmount.Text.Trim()) > maxVal)
                    {
                        objLI.DisplayStatusMsg("Please Enter Valid Value between " + minVal.ToString() + " and " + maxVal.ToString(), true);
                        txtLatRechargeAmount.Focus();
                        return false;
                    }
                }
               
                if (chkTotalAmountatLastRecharge.Checked)
                {
                    if (Convert.ToDecimal(txtTotalAmount.Text.Trim()) <= minVal || Convert.ToDecimal(txtTotalAmount.Text.Trim()) > maxVal)
                    {
                        objLI.DisplayStatusMsg("Please Enter Valid Value between " + minVal.ToString() + " and " + maxVal.ToString(), true);
                        txtTotalAmount.Focus();
                        return false;
                    }
                }
                if (chkCurrentBalance.Checked)
                {
                    if (Convert.ToDecimal(txtCurrentBalance.Text.Trim()) <= minVal || Convert.ToDecimal(txtCurrentBalance.Text.Trim()) > maxVal)
                    {
                        objLI.DisplayStatusMsg("Please Enter Valid Value between " + minVal.ToString() + " and " + maxVal.ToString(), true);
                        txtCurrentBalance.Focus();
                        return false;
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            bool isChecked = false;
            if (chkAll.Checked) isChecked = true;
            chkPaymentMode.Checked = isChecked;
            chkLastRechargeAmount.Checked = isChecked;
            chkLastRechargeTime.Checked = isChecked;
            chkTotalAmountatLastRecharge.Checked = isChecked;
            chkCurrentBalance.Checked = isChecked;
            chkCurrentBalanceTime.Checked = isChecked;
        }
        private void txtcppRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (IsMultiPhaseSmartmeter)
            //{
            //    if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            //    else e.Handled = e.KeyChar != (char)Keys.Back;
            //}
            //else
            //{
                if (char.IsNumber(e.KeyChar) || e.KeyChar == '-') { } //-----No decimal and Negative value allowed incase of meter is 3PSM
                else e.Handled = e.KeyChar != (char)Keys.Back;
           // }
        }
        private void txtTotalAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (!IsMultiPhaseSmartmeter)
            //{
                if (char.IsNumber(e.KeyChar) || e.KeyChar == '-') { } //-----Nodecimal and Negative value allowed incase of meter is 3PSM
                else e.Handled = e.KeyChar != (char)Keys.Back;
           // }
        }

        private void txtCurrentBalance_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (!IsMultiPhaseSmartmeter)
            //{
                if (char.IsNumber(e.KeyChar) || e.KeyChar == '-') { } //-----Nodecimal and Negative value allowed incase of meter is 3PSM
                else e.Handled = e.KeyChar != (char)Keys.Back;
            //}
        }
       
    }
}
