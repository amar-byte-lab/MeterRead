using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Utilities;
using System.Threading;
using ApplicationInterface;

namespace APP_3Phase
{
    public partial class frmTOUPriceSlab : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        public static decimal DefaultTOUPriceSlab = 10.50M;
        TextBox[] texobjTouPrice;
        public frmTOUPriceSlab()
        {
            InitializeComponent();
            texobjTouPrice = new TextBox[] { txtRateRs1, txtRateRs2, txtRateRs3, txtRateRs4, txtRateRs5, txtRateRs6, txtRateRs7, txtRateRs8 };
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void frmTOUPriceSlab_Load(object sender, EventArgs e)
        {

        }

        private void btnTouPriceSlabRead_Click(object sender, EventArgs e)
        {
            try
            {
                grpTOUPriceSlab.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.TouPriceSlabDataStracture.TouPriceSlabOBIS, texobjTouPrice, "0", 1M, DLMSDataStracture.TouPriceSlabDataStracture.TouPriceSlabClassID, DLMSDataStracture.TouPriceSlabDataStracture.TouPriceSlabValueAttribute)) return;
                DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, texobjTouPrice, "0.00", 100M);
                objLI.DisplayStatusMsg("Reading Successfull!", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpTOUPriceSlab.Enabled = true;
            }
        }

        private void btnTouPriceSlabWrite_Click(object sender, EventArgs e)
        {
            try
            {
                grpTOUPriceSlab.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.WriteDataToMeter(DLMSDataStracture.TouPriceSlabDataStracture.TouPriceSlabValueAttribute, DLMSDataStracture.TouPriceSlabDataStracture.TouPriceSlabOBIS, DLMSDataStracture.TouPriceSlabDataStracture.TouPriceSlabClassID, DLMSDataStracture.TouPriceSlabDataStracture.TouPriceSlabDataType, DLMSDataStracture.TouPriceSlabDataStracture.TouPriceSlabDataLength_3Phase, GetTOUPriceBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                 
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
                grpTOUPriceSlab.Enabled = true;
            }   
        }
        private List<byte> GetTOUPriceBytes()
        {
            List<byte> pricebyte = new List<byte>();
            string Rate1Price, Rate2Price, Rate3Price, Rate4Price, Rate5Price, Rate6Price, Rate7Price, Rate8Price;
            Rate1Price = txtRateRs1.Text.Trim().Replace(".", "");
            Rate2Price = txtRateRs2.Text.Trim().Replace(".", "");
            Rate3Price = txtRateRs3.Text.Trim().Replace(".", "");
            Rate4Price = txtRateRs4.Text.Trim().Replace(".", "");
            Rate5Price = txtRateRs5.Text.Trim().Replace(".", "");
            Rate6Price = txtRateRs6.Text.Trim().Replace(".", "");
            Rate7Price = txtRateRs7.Text.Trim().Replace(".", "");
            Rate8Price = txtRateRs8.Text.Trim().Replace(".", "");
            if (Rate1Price.Length <= 0) Rate1Price = "0";
            if (Rate2Price.Length <= 0) Rate2Price = "0";
            if (Rate3Price.Length <= 0) Rate3Price = "0";
            if (Rate4Price.Length <= 0) Rate4Price = "0";
            if (Rate5Price.Length <= 0) Rate5Price = "0";
            if (Rate6Price.Length <= 0) Rate6Price = "0";
            if (Rate7Price.Length <= 0) Rate7Price = "0";
            if (Rate8Price.Length <= 0) Rate8Price = "0";

            string slabt1 = string.Format("{0:x}", Convert.ToInt32(Rate1Price));
            string slabt2 = string.Format("{0:x}", Convert.ToInt32(Rate2Price));
            string slabt3 = string.Format("{0:x}", Convert.ToInt32(Rate3Price));
            string slabt4 = string.Format("{0:x}", Convert.ToInt32(Rate4Price));
            string slabt5 = string.Format("{0:x}", Convert.ToInt32(Rate5Price));
            string slabt6 = string.Format("{0:x}", Convert.ToInt32(Rate6Price));
            string slabt7 = string.Format("{0:x}", Convert.ToInt32(Rate7Price));
            string slabt8 = string.Format("{0:x}", Convert.ToInt32(Rate8Price));

            slabt1 = slabt1.PadLeft(4, '0');
            slabt2 = slabt2.PadLeft(4, '0');
            slabt3 = slabt3.PadLeft(4, '0');
            slabt4 = slabt4.PadLeft(4, '0');
            slabt5 = slabt5.PadLeft(4, '0');
            slabt6 = slabt6.PadLeft(4, '0');
            slabt7 = slabt7.PadLeft(4, '0');
            slabt8 = slabt8.PadLeft(4, '0');
          

            pricebyte.Add(0x12);
            pricebyte.Add(Convert.ToByte(slabt1.Substring(0, 2), 16));
            pricebyte.Add(Convert.ToByte(slabt1.Substring(2, 2), 16));

            pricebyte.Add(0x12);
            pricebyte.Add(Convert.ToByte(slabt2.Substring(0, 2), 16));
            pricebyte.Add(Convert.ToByte(slabt2.Substring(2, 2), 16));

            pricebyte.Add(0x12);
            pricebyte.Add(Convert.ToByte(slabt3.Substring(0, 2), 16));
            pricebyte.Add(Convert.ToByte(slabt3.Substring(2, 2), 16));

            pricebyte.Add(0x12);
            pricebyte.Add(Convert.ToByte(slabt4.Substring(0, 2), 16));
            pricebyte.Add(Convert.ToByte(slabt4.Substring(2, 2), 16));

            pricebyte.Add(0x12);
            pricebyte.Add(Convert.ToByte(slabt5.Substring(0, 2), 16));
            pricebyte.Add(Convert.ToByte(slabt5.Substring(2, 2), 16));

            pricebyte.Add(0x12);
            pricebyte.Add(Convert.ToByte(slabt6.Substring(0, 2), 16));
            pricebyte.Add(Convert.ToByte(slabt6.Substring(2, 2), 16));

            pricebyte.Add(0x12);
            pricebyte.Add(Convert.ToByte(slabt7.Substring(0, 2), 16));
            pricebyte.Add(Convert.ToByte(slabt7.Substring(2, 2), 16));

            pricebyte.Add(0x12);
            pricebyte.Add(Convert.ToByte(slabt8.Substring(0, 2), 16));
            pricebyte.Add(Convert.ToByte(slabt8.Substring(2, 2), 16));
            return pricebyte;
        }

        private bool IsValidTOUPriceSlab()
        {
            decimal objDec;
            if (!decimal.TryParse(txtRateRs1.Text, out objDec)) return false;
            if (!decimal.TryParse(txtRateRs2.Text, out objDec)) return false;
            if (!decimal.TryParse(txtRateRs3.Text, out objDec)) return false;
            if (!decimal.TryParse(txtRateRs4.Text, out objDec)) return false;
            if (!decimal.TryParse(txtRateRs5.Text, out objDec)) return false;
            if (!decimal.TryParse(txtRateRs6.Text, out objDec)) return false;
            if (!decimal.TryParse(txtRateRs7.Text, out objDec)) return false;
            if (!decimal.TryParse(txtRateRs8.Text, out objDec)) return false;
            return true;
        }

        private void txtRateRs1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtRateRs2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtRateRs3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtRateRs4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtRateRs5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtRateRs6_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtRateRs7_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtRateRs8_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || e.KeyChar == '.') { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtRateRs8_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtRateRs8, 654.99, 10.50, true);
        }

        private void txtRateRs7_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtRateRs7, 654.99, 10.50, true);
        }

        private void txtRateRs6_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtRateRs6, 654.99, 10.50, true);
        }

        private void txtRateRs5_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtRateRs5, 654.99, 10.50, true);
        }

        private void txtRateRs4_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtRateRs4, 654.99, 10.50, true);
        }

        private void txtRateRs3_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtRateRs3, 654.99, 10.50, true);
        }

        private void txtRateRs2_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtRateRs2, 654.99, 10.50, true);
        }

        private void txtRateRs1_Leave(object sender, EventArgs e)
        {
            TextValueDataFormatCheck(txtRateRs1, 654.99, 10.50, true);
        }
        private void DisplayDatainControl(byte[] receivedData, TextBox[] txtboxobject, string displayFormat, decimal emf)
        {
            try
            {
                int startDataindx = 18;
                string[] TamperpersistanceTime = new string[8];

                if (receivedData[startDataindx++] == 0x02) //srtact
                {
                    int stractcount = 0;
                    int lengthodstruct = receivedData[startDataindx++];//length of stract
                    while (stractcount < lengthodstruct)
                    {
                        if (receivedData[startDataindx] == 18)//unsigned 2 byte
                        {
                            startDataindx++;
                            TamperpersistanceTime[0] = receivedData[startDataindx++].ToString("X").PadLeft(2, '0');
                            TamperpersistanceTime[1] = receivedData[startDataindx++].ToString("X").PadLeft(2, '0');
                            txtboxobject[stractcount].Text = (Convert.ToInt32((TamperpersistanceTime[0] + TamperpersistanceTime[1]), 16) / emf).ToString(displayFormat);
                        }
                        else if (receivedData[startDataindx] == 17)//unsigned long 1 byte
                        {
                            startDataindx++;
                            TamperpersistanceTime[0] = receivedData[startDataindx++].ToString("X");
                            txtboxobject[stractcount].Text = (Convert.ToInt32((TamperpersistanceTime[0]), 16) / emf).ToString(displayFormat);

                        }
                        stractcount++;
                    }

                }


            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }


        }
        private void TextValueDataFormatCheck(TextBox objtextbox, double maxvalue, double defaltvalue, bool isPrice)
        {
            double objdec;
            try
            {
                if (objtextbox.Text.Trim().Length <= 0) objtextbox.Text = defaltvalue.ToString();
                if (double.TryParse(objtextbox.Text.Trim(), out objdec))
                {
                    double tempratedecimal = Convert.ToDouble(objtextbox.Text.Trim());
                    if (tempratedecimal > maxvalue)
                    {
                        MessageBox.Show("Value Should <=" + maxvalue, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        objtextbox.Focus();
                        return;
                    }
                    if (isPrice) objtextbox.Text = tempratedecimal.ToString("0.00");
                    else objtextbox.Text = tempratedecimal.ToString();
                }
                else
                {
                    MessageBox.Show("Enter only Numeric Value <=654.99", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    objtextbox.Focus();
                    return;
                }

            }
            catch (Exception)
            {
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            Control.ControlCollection objtouprslab = this.tablpTOUPriceslab.Controls;
            foreach (Control C in objtouprslab)
            {
                try
                {
                    if (((TextBox)C).Name.IndexOf("txt") >= 0)
                    {
                        ((TextBox)C).Text = DefaultTOUPriceSlab.ToString();
                        
                    }
                }
                catch (Exception)
                {
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
