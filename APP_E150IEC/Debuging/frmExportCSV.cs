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
using System.Data.OleDb;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using SerialCommunication;
using ApplicationInterface;
using System.Text.RegularExpressions;
using SystemSecurityLibrary;
namespace APP_1PhaseNonDLMS
{
    public partial class frmExportCSV : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        LayerInterface objLI = new LayerInterface();
        public frmExportCSV()
        {
            InitializeComponent();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {

            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void btnExport_Click(object sender, EventArgs e)
        {
            AppSettings objappSettings = new AppSettings();
            int objint;
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);

            try
            {
                if (!File.Exists(txtcfhFile.Text.Trim()))
                {
                    MessageBox.Show("Selected CFG File Not Found, Please Select a Valid *.CFG File To Export !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (!File.Exists(txtTOUFile.Text.Trim()))
                {
                    MessageBox.Show("Selected TOU File Not Found, Please Select a Valid *.TOU File To Export !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                
                //---------------------------Magnetic Threshold Value Checking--------------------------------

                if (!int.TryParse(txtmgtThreshold.Text, out objint) || Convert.ToInt32(txtmgtThreshold.Text) > 12 || Convert.ToInt32(txtmgtThreshold.Text) < 0)
                {
                    MessageBox.Show("Please Enter Magnetic Threshold Value Between 0 to 12", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                    Application.DoEvents();
                    txtmgtThreshold.Text = "5";
                    txtmgtThreshold.Focus();
                    return;
                }
                if (chkFWVersion.Checked && txtMeterFwVersion.Text.Trim().Length < 6)
                {
                    MessageBox.Show("Please Provide Valid Meter Firmware Version To Ensure File Compatibility !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMeterFwVersion.Focus();
                    return;
                }  
                //-------------------------------------------------------------------------------------------------

                string strCfgFileData = DLMSDataStracture.ReadUserFileData(txtcfhFile.Text.Trim());
                string strtouFileData = DLMSDataStracture.ReadUserFileData(txtTOUFile.Text.Trim());
                 
                string tempFileName = "IEC_E150_" + System.DateTime.Now.ToString("ddMMHHmmss");
                SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
                SaveFileDialog1.Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*";
                SaveFileDialog1.FileName = tempFileName;
                DialogResult result = SaveFileDialog1.ShowDialog();
            
                if (result != DialogResult.OK) return;
                string strFileName = SaveFileDialog1.FileName;
                CreateExportFile(strFileName);

                
                objLI.DisplayStatusMsg(strFileName + " File Exported Successfully", false);
                MessageBox.Show(strFileName + " File Exported Successfully", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("Unable To Save *.CSV File !", true);
                MessageBox.Show("Unable To Save *.CSV File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CreateExportFile(string expFilename)
        {
            const int TOUMAXDAY = 4;
            int TOUMAXRATE = 6;
            
            string strtemp = "";
            string filename = "";
            string fileContent = "";
           
            if (File.Exists(txtcfhFile.Text)) filename = txtcfhFile.Text;
            else
            {
                MessageBox.Show("Configuration Settings not programmed!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            StringBuilder FileData = new StringBuilder();
            StreamReader SR = File.OpenText(filename);
            FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
            if (fs.Length > 0)
            {

                while ((strtemp = SR.ReadLine()) != null)
                {
                    if (strtemp == "") break;
                    if (strtemp.IndexOf("Info") < 0 && strtemp.IndexOf("END") < 0) fileContent += strtemp + "\n";
                }
            }
            SR.Close();
            fs.Close();
            
            if (File.Exists(txtTOUFile.Text))  filename = txtTOUFile.Text;
            else
            {
                MessageBox.Show("TOU Settings not programmed!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            FileData = new StringBuilder();
            SR = File.OpenText(filename);
            fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
            if (fs.Length > 0)
            {

                while ((strtemp = SR.ReadLine()) != null)
                {
                    if (strtemp == "") break;
                    fileContent += "<TOU>" + strtemp.Substring(strtemp.IndexOf("(")) + "<TOU>" + "\n";
                }
            }
            SR.Close();
            fs.Close();

            if (File.Exists(AppDomain.CurrentDomain.BaseDirectory + @"\\tempSoftLocks.txt"))
            {
                filename = AppDomain.CurrentDomain.BaseDirectory + @"\\tempSoftLocks.txt";

                FileData = new StringBuilder();
                SR = File.OpenText(filename);
                fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
                if (fs.Length > 0)
                {

                    while ((strtemp = SR.ReadLine()) != null)
                    {
                        if (strtemp == "") break;
                        fileContent += strtemp + "\n";
                    }
                }
                SR.Close();
                fs.Close();
            }
            else { fileContent += "<SoftLocks>00<SoftLocks>"; }
             
            int count = 0;
            const string regexReadout = @"(\<([\w\W]+?)\>[\w\W]+?\<([\w\W]+?)\>)";
            MatchCollection matchesAll = Regex.Matches(fileContent, regexReadout, RegexOptions.Multiline | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);
            string[] Data = new string[matchesAll.Count];
            int dataIndex = 0;
            foreach (Match match in matchesAll)
            {
                GroupCollection groups = match.Groups;
                Data[dataIndex++] = groups["0"].Value.Replace("/","") ;
            }
            MyCrypro objcrypto = new MyCrypro();
            FileStream file1 = new FileStream(expFilename, FileMode.Create);
            StreamWriter wr1 = new StreamWriter(file1);
            string ProductVersion = SystemInfo.ProductVersion();
            string StartHeader = "<Info> " + string.Format("{0:dd/MM/yy}", DateTime.Now) + ",CONFIGURATION DESCRIPTION,0" + "\r\n";
            if (chkFWVersion.Checked) wr1.Write("<Info>FwVersion:" + txtMeterFwVersion.Text.Trim() + "," + "E150-IEC NV Map Code = 0001" + "\r\n");
            else wr1.Write("<Info>" + "E150-IEC NV Map Code = 0001" + "\r\n");
            wr1.WriteLine();
          
            int addCount = 0;

            for (count = 0; count <= matchesAll.Count - 1; count++)
            {
                string header = GetParamName(Data[count], count);

                if (header == "<TOU>")
                {
                    string TouData = Data[count];
                    TouData = TouData.Replace("<TOU>", "");
                    string[] DataTOU = TouData.Split(')');
                    int Toucount = 0;
                    if (DataTOU.Length >= 44) TOUMAXRATE = 10;
                    for (int touday = 0; touday < TOUMAXDAY; touday++)
                    {
                        wr1.Write("0x" + ((LookupTable.commAddressTable[LookupTable.getcommAddressTableIndex(header)].m_Address + touday).ToString("X") + "," + DataTOU[Toucount++].Replace("(", "") + String.Format("0, \"TOU Day{0} Rate{1}\"\n", touday + 1, 1)));

                        for (int tourate = 2; tourate <= TOUMAXRATE; tourate++)
                        {
                            wr1.Write("" + "," + DataTOU[Toucount++].Replace("(", "") + String.Format("0, \"TOU Day{0} Rate{1}\"\n", touday + 1, tourate));
                        }
                    }

                    wr1.Write("0x" + ((LookupTable.commAddressTable[LookupTable.getcommAddressTableIndex("<TOUYR>")].m_Address).ToString("X") + "," + DataTOU[Toucount++].Replace("(", "") + "0" + ",\"Year Table 1\"" + "\n"));
                    wr1.Write("" + "," + DataTOU[Toucount++].Replace("(", "") + "0" + ",\"Year Table 2\"" + "\n");
                    wr1.Write("" + "," + DataTOU[Toucount++].Replace("(", "") + "0" + ",\"Year Table 3\"" + "\n");
                    wr1.Write("" + "," + DataTOU[Toucount++].Replace("(", "") + "0" + ",\"Year Table 4\"" + "\n");

                    wr1.Write("SOFTWARE LOCKS");
                    wr1.WriteLine();
                    continue;
                }

                if (count == matchesAll.Count - 1)
                {
                    wr1.Write("0x000" + (LookupTable.commAddressTable[LookupTable.getcommAddressTableIndex(header)].m_Address.ToString("X") + "," + Data[count].Replace(header, "") + "," + LookupTable.commAddressTable[LookupTable.getcommAddressTableIndex(header)].m_Description + "\n")); addCount++;
                    break;
                }

                string tempStr = "";
                Data[count] = Data[count].Replace(header, "");
                if (header == "<Push>" || header == "<Scroll>" || header == "<Read>")
                {
                    int sIndex = 0;
                    int comcount = 0;
                    for (comcount = 1; comcount <= 4; comcount++)
                    {
                        tempStr = Data[count].Substring(sIndex,32);
                        
                        sIndex += 32;
                        wr1.Write("0x" + (LookupTable.commAddressTable[LookupTable.getcommAddressTableIndex(header)].m_Address + 16 * (comcount - 1)).ToString("X") + "," + tempStr + "," + LookupTable.commAddressTable[LookupTable.getcommAddressTableIndex(header)].m_Description + " " + comcount + "\"\n"); addCount++;
                    }
                    continue;
                }


                tempStr = Data[count]; 
                
                wr1.Write("0x" + (LookupTable.commAddressTable[LookupTable.getcommAddressTableIndex(header)].m_Address).ToString("X") + "," + tempStr + "," + LookupTable.commAddressTable[LookupTable.getcommAddressTableIndex(header)].m_Description + "\n"); addCount++;
            }

            wr1.Close();
            file1.Close();
            Application.DoEvents();
        }

        private string GetParamName(string str, int index)
        {
            string[] headername = str.Split('>');
            if (headername.Count() < 1)
                return "";
            return headername[0] + ">";


        }

        private void btnBrowseCFH_Click(object sender, EventArgs e)
        {
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                openFileDialog1.Filter = "Configuration Files (*.cfg)|*.CFG";
                openFileDialog1.Title = "Please Select Configuration File";
                openFileDialog1.FileName = "";
                if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                txtcfhFile.Text = openFileDialog1.FileName;
                string strFileData = DLMSDataStracture.ReadUserFileData(txtcfhFile.Text);
                string[] dataPacket = strFileData.Split('<');
                if (dataPacket.Length <= 1)
                {
                    MessageBox.Show("Invalid/ Blank File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtcfhFile.Text = "";
                }
                if (dataPacket[1].IndexOf("IECE150") < 0 )
                {
                    MessageBox.Show("Invalid I/P File, Please Select Valid 1Phase Smart Meter *.CFG File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtcfhFile.Text = "";
                    return;
                }
                   

            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBrowseTOU_Click(object sender, EventArgs e)
        {
            try
            {
                 
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                openFileDialog1.Filter = "TOU Files (*.tou)|*.TOU";
                openFileDialog1.Title = "Select TOU Configuration File";
                openFileDialog1.FileName = "";
                if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                txtTOUFile.Text = openFileDialog1.FileName;
                string strFileData = DLMSDataStracture.ReadUserFileData(txtTOUFile.Text);
                if (strFileData.IndexOf("1P-IEC") < 0)
                {
                    MessageBox.Show("Invalid I/P File, Please Select Valid 1Phase Smart Meter *.tou File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtTOUFile.Text = "";
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected TOU Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtmgtThreshold_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }
        private string GetMagneticThresholdCommand()
        {
            string mgtCommandData = ""  + "<MagneticThreshold>," + GetThresholdCommandData() + ",</MagneticThreshold>";
            return mgtCommandData;
        }
        private string GetThresholdCommandData()
        {
            string cmdmgtThresholdVlaue = string.Empty;
            List<byte> MagneticThresholdData = GetMgtThreshouldBytes();
            int byteCnt = 0;
            while (byteCnt < MagneticThresholdData.Count)
            {
                cmdmgtThresholdVlaue += MagneticThresholdData[byteCnt].ToString("X").PadLeft(2, '0');

                byteCnt++;
            }
            return (DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MagnetThreshouldDataStracture.MagnetThreshouldClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MagnetThreshouldDataStracture.MagnetThreshouldOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MagnetThreshouldDataStracture.MagnetThreshouldValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MagnetThreshouldDataStracture.MagnetThreshouldDataType)
                /*+ DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.MagnetThreshouldDataStracture.MagnetThreshouldDataLength)*/
                + cmdmgtThresholdVlaue);
        }
        private List<byte> GetMgtThreshouldBytes()
        {
            int mgtthre = Convert.ToInt32(txtmgtThreshold.Text);
            List<byte> mshbyte = new List<byte>();
            mshbyte.Add(Convert.ToByte(mgtthre));
            return mshbyte;
        }

        private void frmExportCSV_Load(object sender, EventArgs e)
        {

        }
 
    }
}
