using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms; 
using System.IO;
namespace App_1Phase
{
    public partial class frmABCDecryptionDLMS : Form
    {
        public frmABCDecryptionDLMS()
        {
            InitializeComponent();
        }
        string EncyCode = "";
        //=============================
        //Decimal To Binary Conversion Variable Decleration
        const int base10 = 10;
        char[] cHexa = new char[] { 'A', 'B', 'C', 'D', 'E', 'F' };
        int[] iHexaNumeric = new int[] { 10, 11, 12, 13, 14, 15 };
        int[] iHexaIndices = new int[] { 0, 1, 2, 3, 4, 5 };
        const int asciiDiff = 48;
        //============================

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// This function converts the specified decimal value to the base pased as parameter. 
        /// </summary>
        /// <param name="iDec"></param>
        /// <param name="numbase"></param>
        /// <returns>The converted string.</returns>
        string DecimalToBase(int iDec, int numbase)
        {
            string strBin = "";
            int[] result = new int[32];
            int MaxBit = 32;
            for (; iDec > 0; iDec /= numbase)
            {
                int rem = iDec % numbase;
                result[--MaxBit] = rem;
            }
            for (int i = 0; i < result.Length; i++)
                if ((int)result.GetValue(i) >= base10)
                    strBin += cHexa[(int)result.GetValue(i) % base10];
                else
                    strBin += result.GetValue(i);
            strBin = strBin.TrimStart(new char[] { '0' });
            if (strBin == "")
            {
                strBin = "0";
            }
            strBin = string.Format("{0:0000}", Convert.ToDouble(strBin));
            return strBin;
        }

        /// <summary>
        /// This event is generated on the click of Decrypt button to decrypt the AB code.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            if (txt_EnterMID.Text.Trim()==string.Empty)
            {
                MessageBox.Show("Please Enter Meter ID", MessageBoxIcon.Stop.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txt_EnterMID.Focus();
                return;
            }
            string BinValue = "";
            string TampValue = "";
            string DcodeByte = "";
            int DecodeValue = 0;
            txtet.Text = ""; txtet.ForeColor = Color.Green;
            txtrt.Text = ""; txtrt.ForeColor = Color.Green;
            txtmt.Text = ""; txtmt.ForeColor = Color.Green;
            txtct.Text = ""; txtct.ForeColor = Color.Green;
            txtnd.Text = ""; txtnd.ForeColor = Color.Green;
            txtswt.Text = ""; txtswt.ForeColor = Color.Green;

            EncyCode = txtCode1.Text + txtCode2.Text + txtCode3.Text + txtCode4.Text;
            int[] XorByte = new int[] { 4, 3, 7, 2, 1, 5, 6, 3, 4, 2, 5, 1, 7, 5, 2, 4, 1, 6, 3, 6 };
            if (EncyCode.Length == 20)
            {
                for (int a = 0; a < 20; a++)
                {
                    DecodeValue = Convert.ToInt16(EncyCode.Substring(a, 1));
                    if (DecodeValue <= XorByte[a])
                    {
                        DcodeByte = DcodeByte + Convert.ToString((XorByte[a] - DecodeValue));
                    }
                    else
                    {
                        DcodeByte = DcodeByte + Convert.ToString(((10 - DecodeValue) + XorByte[a]));
                    }
                }
                txtmid.Text = DcodeByte.Substring(19, 1) + DcodeByte.Substring(14, 1) + DcodeByte.Substring(6, 1) + DcodeByte.Substring(5, 1) + DcodeByte.Substring(12, 1) + DcodeByte.Substring(1, 1) + DcodeByte.Substring(13, 1) + DcodeByte.Substring(2, 1);
                txtkwh.Text = DcodeByte.Substring(4, 1) + DcodeByte.Substring(11, 1) + DcodeByte.Substring(3, 1) + DcodeByte.Substring(15, 1) + DcodeByte.Substring(10, 1) + DcodeByte.Substring(16, 1) + "." + DcodeByte.Substring(9, 1);
                txtmd.Text = DcodeByte.Substring(17, 1) + DcodeByte.Substring(8, 1) + "." + DcodeByte.Substring(18, 1);
                if (txtmid.Text.Trim() != txt_EnterMID.Text.Trim())
                {
                    txtkwh.Text = "";
                    txtmd.Text = "";
                    txtmd.Text = "";
                    MessageBox.Show("Wrong Code or Meter ID !" + "\r\n" + "Please Enter Valid 20 Digit Code or Valid Meter ID", "ABC Code", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtCode1.Focus();
                    //return;
                }
                BinValue = DecimalToBase(Int32.Parse(DcodeByte.Substring(7, 1)), 2) + DecimalToBase(Int32.Parse(DcodeByte.Substring(0, 1)), 2);
                for (int i = 8; i >= 1; i--)
                {
                    TampValue = String.Format("{0:Present;;Absent}", Convert.ToInt16(BinValue.Substring(i - 1, 1)));
                    if (TampValue == "Present")
                    {
                        if (i == 8)
                        {
                            txtet.Text = "Present";
                            txtet.ForeColor = Color.Red;
                        }
                        if (i == 7)
                        {
                            txtrt.Text = "Present";
                            txtrt.ForeColor = Color.Red;
                        }
                        if (i == 6)
                        {
                            txtmt.Text = "Present";
                            txtmt.ForeColor = Color.Green;
                        }
                        if (i == 4)
                        {
                            txtct.Text = "Present";
                            txtct.ForeColor = Color.Red;
                        }
                        if (i == 3)
                        {
                            txtnd.Text = "Present";
                            txtnd.ForeColor = Color.Red;
                        }
                        if (i == 2)
                        {
                            txtswt.Text = "Connected";
                            txtswt.ForeColor = Color.Green;
                        }
                    }
                    else
                    {
                        if (i == 8)
                        {
                            txtet.Text = "Absent";
                            txtet.ForeColor = Color.Green;
                        }
                        if (i == 7)
                        {
                            txtrt.Text = "Absent";
                            txtrt.ForeColor = Color.Green;
                        }
                        if (i == 6)
                        {
                            txtmt.Text = "Absent";
                            txtmt.ForeColor = Color.Red;
                        }
                        if (i == 4)
                        {
                            txtct.Text = "Absent";
                            txtct.ForeColor = Color.Green;
                        }
                        if (i == 3)
                        {
                            txtnd.Text = "Absent";
                            txtnd.ForeColor = Color.Green;
                        }
                        if (i == 2)
                        {
                            txtswt.Text = "Dis-Connected";
                            txtswt.ForeColor = Color.Red;
                        }
                    }
                }
                string temp_Data= txtmid.Text+ "\r\n";
                temp_Data += txtkwh.Text + "\r\n";
                temp_Data += txtmd.Text + "\r\n";
                temp_Data += txtrt.Text + "\r\n";
                temp_Data += txtet.Text + "\r\n";
                temp_Data += txtmt.Text + "\r\n";
                temp_Data += txtswt.Text + "\r\n";
                temp_Data += txtct.Text + "\r\n";
                temp_Data += txtnd.Text + "\r\n";
                CreateTempFile(temp_Data);
            }
            else
            {
                MessageBox.Show("Please Enter All 20 Digit", MessageBoxIcon.Warning.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCode1.Focus();
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Message"></param>
        public void CreateTempFile(string Message)
        {
            try
            {

                String FilePath = AppDomain.CurrentDomain.BaseDirectory + "\\" + "tmpCrypto.txt";
                FileStream FS = new FileStream(FilePath, FileMode.Create);
                StreamWriter SW = new StreamWriter(FS);
                SW.WriteLine(Message);
                SW.Flush();
                SW.Close();
                FS.Close();

            }
            catch (Exception)
            {

            }

        }

        /// <summary>
        /// This event is generated on the click of the Clear button to clear the controls on the form.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCode1.Text = "";
            txtCode2.Text = "";
            txtCode3.Text = "";
            txtCode4.Text = "";
            txtmid.Text = "";
            txtkwh.Text = "";
            txtmd.Text = "";
            txtet.Text = "";
            txtmt.Text = "";
            txtrt.Text = "";
            txtct.Text = "";
            txtswt.Text = "";
            txt_EnterMID.Text = "";
            txtnd.Text = "";
            txtCode1.Focus();
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// This event is generated when the text on txtCode1 text box is changed.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtCode1_TextChanged(object sender, EventArgs e)
        {
            /*========================================================
            ** Check The Lenth of TextBox
            ** Switch to next TextBox if length of Text Box is 5
            *========================================================*/
            if (txtCode1.Text.Length == 5)
            {
                txtCode2.Focus();
            }
        }

        /// <summary>
        /// This event is generated when the user enters a character in txtCode1 text box.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtCode1_KeyPress(object sender, KeyPressEventArgs e)
        {
            /*========================================================
            ** Check The TextBox Enter Value should be Only Numeric
            ** If not numeric then Disply Message and ask for numeric value
            *========================================================*/
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
            {
                MessageBox.Show("Please Enter Only Numeric Value", MessageBoxIcon.Warning.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Handled = true;
            }
        }

        /// <summary>
        /// This event is generated when the text on txtCode2 text box is changed.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtCode2_TextChanged(object sender, EventArgs e)
        {
            /*========================================================
            ** Check The Lenth of TextBox
            ** Switch to next TextBox if length of Text Box is 5
            *========================================================*/
            if (txtCode2.Text.Length == 5)
            {
                txtCode3.Focus();
            }
        }

        /// <summary>
        /// This event is generated when the user enters a character in txtCode2 text box.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtCode2_KeyPress(object sender, KeyPressEventArgs e)
        {
            /*========================================================
            ** Check The TextBox Enter Value should be Only Numeric
            ** If not numeric then Disply Message and ask for numeric value
            *========================================================*/
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
            {
                MessageBox.Show("Please Enter Only Numeric Value", MessageBoxIcon.Warning.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Handled = true;
            }
        }

        /// <summary>
        /// This event is generated when the text on txtCode3 text box is changed.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtCode3_TextChanged(object sender, EventArgs e)
        {
            /*========================================================
            ** Check The Lenth of TextBox
            ** Switch to next TextBox if length of Text Box is 5
            *========================================================*/
            if (txtCode3.Text.Length == 5)
            {
                txtCode4.Focus();
            }
        }

        /// <summary>
        /// This event is generated when the user enters a character in txtCode3 text box.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtCode3_KeyPress(object sender, KeyPressEventArgs e)
        {
            /*========================================================
            ** Check The TextBox Enter Value should be Only Numeric
            ** If not numeric then Disply Message and ask for numeric value
            *========================================================*/
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
            {
                MessageBox.Show("Please Enter Only Numeric Value", MessageBoxIcon.Warning.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Handled = true;
            }
        }

        private void btnRpt_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtmid.Text == "" || txtkwh.Text == "" || txtmd.Text == "" || txtet.Text == "" || txtmt.Text == "" || txtrt.Text == "" || txtct.Text == "" || txtswt.Text == "" || txt_EnterMID.Text == "" || txtnd.Text == "")
                {
                    MessageBox.Show("Please Enter 20 Digit Code And Decrypt!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtCode1.Focus();
                    return;

                }
                    
                    if (!File.Exists(AppDomain.CurrentDomain.BaseDirectory + "\\" + "tmpCrypto.txt"))
                {
                    
                    MessageBox.Show("Please Enter 20 Digit Code And Decrypt!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtCode1.Focus();
                    return;
                }
                
                
            }
            catch (Exception)
            {

            }
        }

        private void txtCode4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
            {
                MessageBox.Show("Please Enter Only Numeric Value", MessageBoxIcon.Warning.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Handled = true;
            }
        }

        private void txtCode4_TextChanged(object sender, EventArgs e)
        {
            if (txtCode4.Text.Length == 5)
            {
                txt_EnterMID.Focus();
            }
        }

        private void txt_EnterMID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13) 
                btnDecrypt.Focus();
        }

        private void groupBox5_Enter(object sender, EventArgs e)
        {

        }

        

        
    }
}
