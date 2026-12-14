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
    public partial class frmABCDecryption1 : Form
    {
        public const int DATA_LONG_PORTION_FIRST = 0;
        public const int DATA_LONG_PORTION_SECOND = (DATA_LONG_PORTION_FIRST + 1);
        public const int DATA_LONG_PORTION_THIRD = (DATA_LONG_PORTION_SECOND + 1);
        public const int DATA_LONG_PORTION_FOURTH = (DATA_LONG_PORTION_THIRD + 1);
        public const int TOTAL_DATA_LONG_PORTION = (DATA_LONG_PORTION_FOURTH + 1);
        public const int DATA_ENCRYPTION_BASE = 22;
        ////public char[] xg_cEncryptBase = new char[DATA_ENCRYPTION_BASE] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'c', 'd', 'E', 'F', 'h', 'J', 'L', 'n', 'P', 't', 'u' };
        ////public char[] xg_cEncryptBase = new char[DATA_ENCRYPTION_BASE] { 'd', 'F', 't', 'L', '1', 'h', '7', '3', '8', 'c', '4', '0', 'J', '9', 'A', '2', 'n', '6', 'P', '5', 'E', 'u' };
        public char[] xg_cEncryptBase = new char[DATA_ENCRYPTION_BASE] { 'D', 'F', 'T', 'L', '1', 'H', '7', '3', '8', 'C', '4', '0', 'J', '9', 'A', '2', 'N', '6', 'P', '5', 'E', 'U' };
        ////    public int[] ScrambleFrame = new int[20]{ 18, 5, 7, 10, 8, 3, 2, 19, 16, 14, 12, 9, 4, 6, 1, 11, 13, 15, 17, 0};
        ////    public int[] KeyFrame = new int[20] { 4, 3, 7, 2, 1, 5, 6, 3, 4, 2, 5, 1, 7, 5, 2, 4, 1, 6, 3, 6 };

        string[] g_strEncrypt = new string[TOTAL_DATA_LONG_PORTION];
        string[] g_strDecrypt = new string[TOTAL_DATA_LONG_PORTION];
        public bool g_bDataUpdateFlag = false;

        public frmABCDecryption1()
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

            fn_Decrypt();
        }
        private void fn_Decrypt()
        {
            try
            {
            TextBox[] encriptedText = new TextBox[] { txtCode1, txtCode2, txtCode3, txtCode4 };
            string l_strDecrypt;
            Int32[] ll_DataValueLong = new Int32[TOTAL_DATA_LONG_PORTION];
            string[] ll_DataValue = new string[TOTAL_DATA_LONG_PORTION];
            if (encriptedText[0].Text.Trim().Length < 5 || encriptedText[1].Text.Trim().Length < 5 || encriptedText[2].Text.Trim().Length < 5 || encriptedText[3].Text.Trim().Length < 5)
            {
                MessageBox.Show("Please Enter Valid 20 Digit ABC Code !", "ABC Code", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtCode1.Focus();
                return;
            }
            for (int l_iIndexDataPortion = DATA_LONG_PORTION_FIRST; l_iIndexDataPortion < TOTAL_DATA_LONG_PORTION; l_iIndexDataPortion++)
            {
                ll_DataValueLong[l_iIndexDataPortion] = 0;
                l_strDecrypt = encriptedText[l_iIndexDataPortion].Text.ToUpperInvariant();
                for (int l_iIndex = 0; l_iIndex < 5; l_iIndex++)
                {
                    ll_DataValueLong[l_iIndexDataPortion] = ll_DataValueLong[l_iIndexDataPortion] + (Array.IndexOf(xg_cEncryptBase, l_strDecrypt[l_iIndex]) * ((Int32)Math.Pow(DATA_ENCRYPTION_BASE, l_iIndex)));
                }
                ll_DataValue[l_iIndexDataPortion] = ll_DataValueLong[l_iIndexDataPortion].ToString().PadLeft(7, '0');
            }
            GVABC.DataSource = null;
            GVABC.RowCount = 0;
            string meterID = Convert.ToString(ll_DataValue[2]).Substring(1);
            meterID += Convert.ToString(ll_DataValue[3]).Substring(3, 2);
            GVABC.Rows.Add();
            GVABC.Rows[0].Cells[0].Value = "Meter ID";
            GVABC.Rows[0].Cells[1].Value = meterID;

            string BillingDate = Convert.ToString(ll_DataValue[1]).Substring(0, 1);
            BillingDate += Convert.ToString(ll_DataValue[3]).Substring(1, 1);
            string BillingMonth = Convert.ToString(ll_DataValue[2]).Substring(0, 1);
            BillingMonth += Convert.ToString(ll_DataValue[3]).Substring(2, 1);
            string BillingYear = Convert.ToString(ll_DataValue[3]).Substring(5);
            GVABC.Rows.Add();
            GVABC.Rows[1].Cells[0].Value = "Bill Date";
            GVABC.Rows[1].Cells[1].Value = BillingDate + "/" + BillingMonth + "/" + BillingYear;

            string kWh = Convert.ToString(ll_DataValue[1]).Substring(1);
            GVABC.Rows.Add();
            GVABC.Rows[2].Cells[0].Value = "Energy (kWh)";
            GVABC.Rows[2].Cells[1].Value = kWh;


            string MD = (Convert.ToString(ll_DataValue[0]).Substring(0, 2) + "." + Convert.ToString(ll_DataValue[0]).Substring(2, 1));
            GVABC.Rows.Add();
            GVABC.Rows[3].Cells[0].Value = "Demand (kW)";
            GVABC.Rows[3].Cells[1].Value = MD;


            string TamperCount = Convert.ToString(ll_DataValue[0]).Substring(3);
            GVABC.Rows.Add();
            GVABC.Rows[4].Cells[0].Value = "Tamper Counts";
            GVABC.Rows[4].Cells[1].Value = TamperCount;

           }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Decrypt ABC Code: " + ex.Message, MessageBoxIcon.Warning.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Decrypt ABC Code: " + ex.Message, MessageBoxIcon.Warning.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != 8)
            {
                MessageBox.Show("Please Enter Only Letter Or Digit Value", MessageBoxIcon.Warning.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != 8)
            {
                MessageBox.Show("Please Enter Only Letter Or Digit Value", MessageBoxIcon.Warning.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != 8)
            {
                MessageBox.Show("Please Enter Only Letter Or Digit Value", MessageBoxIcon.Warning.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Handled = true;
            }
        }

        private void btnRpt_Click(object sender, EventArgs e)
        {
            try
            {
                
                    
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
            if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != 8)
            {
                MessageBox.Show("Please Enter Only Letter Or Digit Value", MessageBoxIcon.Warning.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Handled = true;
            }
        }

        private void txtCode4_TextChanged(object sender, EventArgs e)
        {
            if (txtCode4.Text.Length == 5)
            {
                btnDecrypt.Focus();
            }
        }

        private void txt_EnterMID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13) 
                btnDecrypt.Focus();
        }

        private void frmABCDecryption1_Load(object sender, EventArgs e)
        {

        }

        

        
    }
}
