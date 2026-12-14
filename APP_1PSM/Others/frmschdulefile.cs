using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Utilities;
using ApplicationInterface;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Linq;
using System.Threading;
using System.IO;
using System.Xml.Schema;
using System.Xml.Serialization;
using Utilities;
using ApplicationInterface;
using System.Security.Cryptography;
using SystemSecurityLibrary;
namespace App_1Phase
{
    public partial class frmschdulefile : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        LayerInterface objLI = new LayerInterface();
        List<string> listavbid = new List<string>();

        string[] tamperthresholtags3p = new string[] { "OverVoltage", "LowVoltage", "OverLoad", "VeryLowPF", "MissingPotential", "NeutralDisturbance", "MagneticInfluence", "CurrentReversal", "CurrentImbalance", "OverCurrent", "CTOpen", "CTShort", "VoltageUnb", "PowerOnOff", "TamperThreshold" };
        string[] tamperthresholtags1p = new string[] { "OverVoltage", "LowVoltage", "OverLoad", "OverCurrent" };

        string[] programmingtags = new string[] { "RTC", "TamperThreshold", "MDReset", "IntegrationPeriod", "BillingDateTime", "BillingCycle", "TOU", "ARMBUTTON" };
        string[] programmingtags1p = new string[] { "RTC", "DemandIP", "MDReset", "BillingDateTime", "BillingCycle", "TamperThreshold", "TOU", "ARMBUTTON" };

        string strfiltag = "";
        string strCfgFileData = "";
        string strtouFileData = "";

        public Utilities.DLMSDataStracture.METERTYPE metertype;

        public frmschdulefile()
        {
            InitializeComponent();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void frmschdulefile_Load(object sender, EventArgs e)
        {
       
            Loadmeteridfromfile();
            lbc_programming.Items.Clear();
            if (metertype == Utilities.DLMSDataStracture.METERTYPE.SM110)
            {
                for (int ilistcount = 0; ilistcount < programmingtags1p.Count(); ilistcount++ )
                    lbc_programming.Items.Add(programmingtags1p[ilistcount]);
            }
            else
            {
                for (int ilistcount = 0; ilistcount < programmingtags.Count(); ilistcount++)
                    lbc_programming.Items.Add(programmingtags[ilistcount]);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btngenerate_Click(object sender, EventArgs e)
        {
            try
            {
                if(lst_selected.Items.Count < 1)
                {
                    MessageBox.Show("Please select meter id from available list\n", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                if (lbtoufile.Text.Length < 1 && lbcfgname.Text.Length < 1)
                {
                    MessageBox.Show("Please select configuration file\n", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                                
                SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
                SaveFileDialog1.Filter = "Schedule File (*.scd)|*.scd|All Files (*.*)|*.*";
                SaveFileDialog1.FileName = strfiltag + System.DateTime.Now.ToString("ddMMHHmmss");
                DialogResult result = SaveFileDialog1.ShowDialog();

                if (result != DialogResult.OK) return;

                string data = "";

                for (int iprogcnt = 0; iprogcnt < lbc_programming.Items.Count; iprogcnt++)
                {

                    if (!lbc_programming.GetItemChecked(iprogcnt)) continue;
                    if (lbc_programming.Items[iprogcnt].ToString().Contains("RTC") || lbc_programming.Items[iprogcnt].ToString().Contains("MDReset"))
                        data += "<" +  lbc_programming.Items[iprogcnt].ToString() + ">,1,</" + lbc_programming.Items[iprogcnt].ToString() + ">\r\n";
                    else if (lbc_programming.Items[iprogcnt].ToString().Contains("TOU"))
                    {
                        if (lbtoufile.Text.Length > 1 && metertype == DLMSDataStracture.METERTYPE.SM310)
                        {
                            data += gettagdata("FutureDayProfile", strtouFileData);
                            data += gettagdata("WeekProfile", strtouFileData);
                            data += gettagdata("SeasonProfile", strtouFileData);
                            data += gettagdata("FutureActivationDate", strtouFileData);
                            data += gettagdata("SpecialDaysProfile", strtouFileData);
                        }
                        else if (lbtoufile.Text.Length > 1 && metertype == DLMSDataStracture.METERTYPE.SM110)
                        {
                            data += gettagdata("FutureDayProfile", strtouFileData);
                            data += gettagdata("WeekProfile", strtouFileData);
                            data += gettagdata("SeasonProfile", strtouFileData);
                            data += gettagdata("FutureActivationDate", strtouFileData);
                        }
                        
                    }
                    else if (lbc_programming.Items[iprogcnt].ToString().Contains("Tamper"))
                    {
                        if (lbcfgname.Text.Length > 1 && metertype == DLMSDataStracture.METERTYPE.SM310)
                        {
                            for (int ithresholdtagcnt = 0; ithresholdtagcnt < tamperthresholtags3p.Count(); ithresholdtagcnt++)
                            {
                                data += gettagdata(tamperthresholtags3p[ithresholdtagcnt], strCfgFileData);
                            }
                        }
                        else if (lbcfgname.Text.Length > 1 && metertype == DLMSDataStracture.METERTYPE.SM110)
                        {
                            for (int ithresholdtagcnt = 0; ithresholdtagcnt < tamperthresholtags1p.Count(); ithresholdtagcnt++)
                            {
                                data += gettagdata(tamperthresholtags1p[ithresholdtagcnt], strCfgFileData);
                            }
                        }

                    }
                    else
                    {
                        if (lbcfgname.Text.Length > 1)
                        {
                            data += gettagdata(lbc_programming.Items[iprogcnt].ToString(), strCfgFileData);
                        }
                        
                    }
                }

                string strmeterid = "<MeterID>\n";

                for (int i = 0; i < lst_selected.Items.Count; i++)
                {
                    strmeterid += "," + lst_selected.Items[i].ToString() + ", P\n";
                }

                strmeterid += "</MeterID>";

                string myschfile = data + strmeterid;

                FileStream file1 = new FileStream(SaveFileDialog1.FileName, FileMode.Create);

                StreamWriter wr1 = new StreamWriter(file1);

                wr1.Write(myschfile);

                wr1.Close();

                MessageBox.Show("Schedule file generated successfully", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Unable to generate successfully\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            finally
            {
            }
            
        }

        private void btnPushMove_Click(object sender, EventArgs e)
        {
            if (lst_all.SelectedItems.Count == 0) { return; }
            foreach (object item in lst_all.SelectedItems)
            {
                lst_selected.Items.Add(item);
            }
            foreach (object item in lst_selected.Items)
            {
                lst_all.Items.Remove(item);
            }
            if (lst_all.Items.Count >= 1)
            { lst_all.SelectedIndex = 0; }
            lst_all.Focus();
        }

        private void btnPushMoveAll_Click(object sender, EventArgs e)
        {
            int count = 0;
            while (count < lst_all.Items.Count)
            {
                lst_selected.Items.Add(lst_all.Items[count]);
                count++;
            }
            lst_all.Items.Clear();
            if (lst_selected.Items.Count > 0) lst_selected.SelectedIndex = 0;
        }

        private void btnPushRemove_Click(object sender, EventArgs e)
        {
            if (lst_selected.SelectedItems.Count == 0) { return; }
            foreach (object item in lst_selected.SelectedItems)
            {
                lst_all.Items.Add(item);
            }
            foreach (object item in lst_all.Items)
            {
                lst_selected.Items.Remove(item);
                if (lst_all.Items.Count == 0) { return; }
            }
            if (lst_selected.Items.Count >= 1)
            { lst_selected.SelectedIndex = 0; }
            lst_selected.Focus();
        }

        private void btnPushRemoveAll_Click(object sender, EventArgs e)
        {

            int count = 0;
            while (count < lst_selected.Items.Count)
            {
                lst_all.Items.Add(lst_selected.Items[count]);
                count++;
            }
            lst_selected.Items.Clear();
            if (lst_all.Items.Count > 0) lst_all.SelectedIndex = 0;
        }

        private void chkselectall_CheckedChanged(object sender, EventArgs e)
        {
            for (int iprogcnt = 0; iprogcnt < lbc_programming.Items.Count; iprogcnt++)
            {
                lbc_programming.SetItemChecked(iprogcnt, chkselectall.Checked);
            }
        }

        private void btnidgenerate_Click(object sender, EventArgs e)
        {
            try
            {
                Grp_Parameters.Enabled = false;
                gpprogramming.Enabled = false;
                if (!IsValidated()) return;
                int prfixLength = txtPrefix.Text.Trim().Length;
                string formatDigit = "";
                while (formatDigit.Length < Convert.ToInt16(cmb_MeterIdDigit.Text) - prfixLength) formatDigit += "0";
                long startRange = Convert.ToInt64(txtStartFrom.Text);
                long ToRange = Convert.ToInt64(txtTo.Text);
                lstMeterID.Items.Clear();
                long indexcnt = startRange;
                Grp_Parameters.Enabled = false;
                while (indexcnt <= ToRange)
                {
                    lstMeterID.Items.Add(txtPrefix.Text.Trim() + (indexcnt++).ToString(formatDigit));
                   Application.DoEvents();
                }
               
            }
            catch (Exception)
            {
            }
            finally
            {
                Grp_Parameters.Enabled = true;
                gpprogramming.Enabled = true;
            }
        }

        private bool IsValidated()
        {
            long validlong;
            if (!long.TryParse(txtStartFrom.Text, out validlong))
            {
                MessageBox.Show("Enter Only Numeric Value for Start Range", "BCS", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                txtStartFrom.Focus();
                return false;
            }
            if (!long.TryParse(txtTo.Text, out validlong))
            {
                MessageBox.Show("Enter Only Numeric Value For to Range Value", "BCS", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                txtTo.Focus();
                return false;
            }
            int Maxlength = txtStartFrom.Text.Trim().Length;
            if (Maxlength < txtTo.Text.Trim().Length) Maxlength = txtTo.Text.Trim().Length;
            if ((txtPrefix.Text.Trim().Length + Maxlength) > 16)
            {
                MessageBox.Show("Meter ID and Prefix should Not More than 16 Digit", "BCS", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                txtPrefix.Focus();
                return false;
            }
            if ((txtPrefix.Text.Trim().Length + Maxlength) > Convert.ToInt16(cmb_MeterIdDigit.Text))
            {
                MessageBox.Show("Length of Meter ID and Prefix should Not More Than Selected Meter ID Digit Length", "BCS", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                txtPrefix.Focus();
                return false;
            }
            if (Convert.ToInt64(txtStartFrom.Text) > Convert.ToInt64(txtTo.Text))
            {
                MessageBox.Show("To Range Value Should Be Greater Than Start Range Value ", "BCS", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                txtTo.Focus();
                return false;
            }
            if (Convert.ToInt64(txtStartFrom.Text) <= 0)
            {
                MessageBox.Show("Start Range Value Should Be Greater Than Zero ", "BCS", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                txtStartFrom.Focus();
                return false;
            }
            return true;
        }

        private void btnsavemeterid_Click(object sender, EventArgs e)
        {
            try
            {
                Grp_Parameters.Enabled = false;
                gpprogramming.Enabled = false;
                
                string strpath = AppDomain.CurrentDomain.BaseDirectory + "meterid.txt";

                FileStream file1 = new FileStream(strpath, FileMode.Create);

                StreamWriter wr1 = new StreamWriter(file1);

                string strdata = "<MeterID>\n";

                for (int i = 0; i < lst_all.Items.Count; i++)
                {
                    strdata += lst_all.Items[i].ToString() + "\n";
                }

                for (int i = 0; i < lstMeterID.Items.Count; i++)
                {
                    if (strdata.Contains(lstMeterID.Items[i].ToString() + "\n")) continue;
                    strdata += lstMeterID.Items[i].ToString() + "\n";
                }

                strdata += "</MeterID>";

                wr1.Write(strdata);

                wr1.Close();

                MessageBox.Show("File generated successfully", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Loadmeteridfromfile();

            }
            catch (System.Exception ex)
            {
                MessageBox.Show("File generation failed\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            finally
            {
                Grp_Parameters.Enabled = true;
                gpprogramming.Enabled=true;
            }

        }

        private void meteridfileupdate()
        {
            //string strmeteriddetail = DLMSDataStracture.ReadUserFileData(AppDomain.CurrentDomain.

            try
            {
                string strmeteriddetail = "<MeterID>\n";

                for (int i = 0; i < lst_all.Items.Count; i++)
                {
                    strmeteriddetail += lst_all.Items[i].ToString() + "\n";
                }

                strmeteriddetail += "</MeterID>";

                FileStream file1 = new FileStream(AppDomain.CurrentDomain.BaseDirectory + "meterid.txt", FileMode.Create);

                StreamWriter wr1 = new StreamWriter(file1);

                wr1.Write(strmeteriddetail);

                wr1.Close();

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);            	
            }
            finally
            {
            }

        }

        private void Loadmeteridfromfile()
        {
            try
            {
                lst_all.Items.Clear();

                string strpath = AppDomain.CurrentDomain.BaseDirectory + "meterid.txt";

                string strmeteriddata = DLMSDataStracture.ReadUserFileData(strpath);

                if (strmeteriddata.Length < 1)
                {
                    MessageBox.Show("Invalid File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                if (!strmeteriddata.Contains("<MeterID>") || !strmeteriddata.Contains("</MeterID>"))
                {
                    MessageBox.Show("Invalid File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                string[] meteridtag = strmeteriddata.Split(new string[] { "</MeterID>" }, StringSplitOptions.None);

                string[] meteridlist = meteridtag[0].Split(new string[] { "<MeterID>\n" }, StringSplitOptions.None);

                string[] meterid = meteridlist[1].Split(new string[] { "\n" }, StringSplitOptions.None);

                for (int i = 0; i < meterid.Count(); i++)
                {
                    if (meterid[i].Length < 1) continue;

                    lst_all.Items.Add(meterid[i]);
                }


            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            finally
            {
            }
            
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (lst_all.SelectedItems.Count == 0) { return; }

            if (MessageBox.Show("Are you sure to delete selected meter ID", "DLMS-PT", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                for (int i = lst_all.SelectedIndices.Count - 1; i >= 0; i--)
                {
                    lst_all.Items.RemoveAt(lst_all.SelectedIndices[i]);
                }

                meteridfileupdate();
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private string gettagdata(string tag, string data)
        {
            try
            {
                string strdata = "";
                int startIndex = data.IndexOf("<" + tag + ">") + tag.Length + 3;
                int endIndex = data.IndexOf("</" + tag + ">");
                string newString = data.Substring(startIndex, endIndex - startIndex);
                strdata = "<" + tag + ">," + newString + "</" + tag + ">\r\n";
                return strdata;
            }
            catch (Exception)
            {
            }
            return "";

        }

        private void lst_all_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnselectcfg_Click(object sender, EventArgs e)
        {
            try
            {
                if (metertype == DLMSDataStracture.METERTYPE.SM110)
                {
                    openFileDialog1.Filter = "Configuration Files (*.cfg)|*.CFG";
                    openFileDialog1.Title = "Please Select Configuration File";
                    openFileDialog1.FileName = "";
                    if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                    lbcfgname.Text = openFileDialog1.FileName;
                    strCfgFileData = DLMSDataStracture.ReadUserFileData(lbcfgname.Text);
                    strtouFileData = DLMSDataStracture.ReadUserFileData(lbcfgname.Text);
                    strfiltag = "SM110_";
                }
                else
                {
                    openFileDialog1.Filter = "Configuration Files (*.cfh)|*.CFH";
                    openFileDialog1.Title = "Please Select Configuration File";
                    openFileDialog1.FileName = "";
                    if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                    lbcfgname.Text = openFileDialog1.FileName;
                    strCfgFileData = DLMSDataStracture.ReadUserFileData(lbcfgname.Text);
                    strfiltag = "SM310_";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnselecttou_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialog1.Filter = "TOU Files (*.tou)|*.TOU";
                openFileDialog1.Title = "Please Select TOUs File";
                if (metertype == DLMSDataStracture.METERTYPE.SM110)
                {
                    if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                    lbtoufile.Text = openFileDialog1.FileName;
                    strtouFileData = DLMSDataStracture.ReadUserFileData(lbtoufile.Text);
                    strfiltag = "SM110_";
                }
                else
                {   
                    openFileDialog1.FileName = "";
                    if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                    lbtoufile.Text = openFileDialog1.FileName;
                    strtouFileData = DLMSDataStracture.ReadUserFileData(lbtoufile.Text);
                    strfiltag = "SM310_";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected TOU File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gpprogramming_Enter(object sender, EventArgs e)
        {

        }

        private void btnSecurityKey_Click(object sender, EventArgs e)
        {
            try
            {
          
                if (lst_selected.Items.Count <= 0)
                {
                    MessageBox.Show("Please select atleast one meter ID to continue.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (txtMasterKey.Text.Trim().Length < 32)
                {
                    MessageBox.Show("Please Enter valid Master key to continue.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMasterKey.Focus();
                    return;
                }
                if (MessageBox.Show("Do you want to continue with selected validity for key script file i.e.Valid Till : " + string.Format("{0:dd/MM/yyyy}", dtpicValidity.Value), "PowerTool", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return;
                MyCrypro objCrypto = new MyCrypro();
                AESEncryption objaes = new AESEncryption();
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                string tempFileName = string.Format("{0:yyyyMMddHHmmss}", DateTime.Now);


                SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
                SaveFileDialog1.Filter = "Key Test Script (*.kts)|*.kts|All Files (*.*)|*.*";
                SaveFileDialog1.FileName = tempFileName;
                DialogResult result = SaveFileDialog1.ShowDialog();

                if (result != DialogResult.OK) return;
                string ScriptFileName = SaveFileDialog1.FileName;


                List<string> MatcheddataList = new List<string>();
                string resultval = string.Empty;

                foreach (var item in lst_selected.Items)
                {
                    resultval += DLMSDataStracture.GetASCIIStringToHex(item.ToString()) + "03";
                }
                resultval += txtHLSKey.Text.Trim() + "03";
                resultval +=  txtMasterKey.Text.Trim() + "03";
                resultval += string.Format("{0:ddMMyy}", dtpicValidity.Value);

                string CRCByte = Utilities.crc32.ComputeCRC(DLMSDataStracture.ConvertStrToByte(resultval).ToArray()).ToString("X8");
                string CipheredText = objCrypto.EncryptString(resultval + CRCByte);

                FileStream file1 = new FileStream(SaveFileDialog1.FileName, FileMode.Create);
                StreamWriter wr1 = new StreamWriter(file1);
                wr1.Write(CipheredText);
                wr1.Close();
                MessageBox.Show("Script File Created.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Create Script File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

     }
}

        