using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using DLMSLIB;
using Utilities;
using System.Data.OleDb;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using SerialCommunication;
using ApplicationInterface;
using App_1Phase;
namespace App_1Phase
{
    public partial class frmExportCSV : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        LayerInterface objLI = new LayerInterface();
        AppSettings objappSettings = new AppSettings();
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
           
            int objint;
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);

            try
            {
                if (!File.Exists(txtcfhFile.Text.Trim()))
                {
                    MessageBox.Show("Selected CFG File Not Found, Please Select a Valid *.CFG File To Export !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (txtTOUFile.Text.Trim().Length > 0)
                {
                    if (!File.Exists(txtTOUFile.Text.Trim()))
                    {
                        MessageBox.Show("Selected TOU File Not Found, Please Select a Valid *.TOU File To Export !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                if (chkFWVersion.Checked && txtMeterFwVersion.Text.Trim().Length < 5)
                {
                    MessageBox.Show("Please Provide Valid Meter Firmware Version To Ensure File Compatibility !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMeterFwVersion.Focus();
                    return;
                }  
                //---------------------------Magnetic Threshold Value Checking--------------------------------
                if (chkmgtThreshold.Checked)
                {
                    if (!int.TryParse(txtmgtThreshold.Text, out objint) || Convert.ToInt32(txtmgtThreshold.Text) > 12 || Convert.ToInt32(txtmgtThreshold.Text) < 0)
                    {
                        MessageBox.Show("Please Enter Magnetic Threshold Value Between 0 to 12", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                        Application.DoEvents();
                        txtmgtThreshold.Text = "5";
                        txtmgtThreshold.Focus();
                        return;
                    }
                }
                //-------------------------------------------------------------------------------------------------

                string strCfgFileData = DLMSDataStracture.ReadUserFileData(txtcfhFile.Text.Trim());
                if (chkFWVersion.Checked ) strCfgFileData = strCfgFileData.Replace("<Info>", "<Info>FwVersion:" + txtMeterFwVersion.Text.Trim());
                string strtouFileData = DLMSDataStracture.ReadUserFileData(txtTOUFile.Text.Trim());
                String strFileName;
                string tempFileName = "E350_" + System.DateTime.Now.ToString("ddMMHHmmss");
                if (objappSettings.GetMeterMode() == 1)tempFileName =  "E150DLMS_" + System.DateTime.Now.ToString("ddMMHHmmss");
                SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
                SaveFileDialog1.Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*";
                SaveFileDialog1.FileName = tempFileName;
                DialogResult result = SaveFileDialog1.ShowDialog();

                if (result != DialogResult.OK) return;
                strFileName = SaveFileDialog1.FileName;

                FileStream file1 = new FileStream(strFileName, FileMode.Create);
                StreamWriter wr1 = new StreamWriter(file1);
                string mgtThresholdValue = "";
                if (chkmgtThreshold.Checked)
                {
                    mgtThresholdValue = GetMagneticThresholdCommand() + "\n" + "</END>";
                    strCfgFileData = strCfgFileData.Replace("</END>", mgtThresholdValue);
                }
                wr1.Write(strCfgFileData + "\n" + strtouFileData);
                wr1.Close();
                file1.Close();
                objLI.DisplayStatusMsg(strFileName + " File Exported Successfully", false);

                MessageBox.Show(strFileName + " File Exported Successfully", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("Unable To Save *.CSV File !", true);
                MessageBox.Show("Unable To Save *.CSV File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
                string[] dataPacket = strFileData.Split(',');
                if (dataPacket.Length <= 1)
                {
                    MessageBox.Show("Invalid/ Blank File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtcfhFile.Text = "";
                }
                if (objappSettings.GetMeterMode() == 1)
                {
                    if (dataPacket[1].IndexOf("E150DLMS") < 0)
                    {
                        MessageBox.Show("Invalid I/P File, Please Select Valid 1Phase-DLMS Meter *.CFG File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        txtcfhFile.Text = "";
                        return;
                    }
                }
                else if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH)
                {
                    if (dataPacket[1].IndexOf("E350") < 0)
                    {
                        MessageBox.Show("Invalid I/P File, Please Select Valid 1Phase Smart Meter *.CFG File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        txtcfhFile.Text = "";
                        return;
                    }
                }
                else if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
                {
                    if (dataPacket[1].IndexOf("E450") < 0)
                    {
                        MessageBox.Show("Invalid I/P File, Please Select Valid 3Phase Smart Meter *.CFG File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        txtcfhFile.Text = "";
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Invalid I/P File, Please Select Valid 1Phase Smart Meter/DLMS Meter *.CFG File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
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
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH || objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
                {
                    if (strFileData.IndexOf("E450") <= 0)
                    {
                        MessageBox.Show("Invalid I/P File, Please Select Valid Smart Meter *.CFG File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        txtcfhFile.Text = "";
                        return;
                    }
                }
                 
                //if (strFileData.IndexOf("E350") <= 0)
                //{
                //    MessageBox.Show("Invalid I/P File, Please Select Valid 1Phase Smart Meter *.tou File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                //    txtTOUFile.Text = "";
                //    return;
                //}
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
            txtmgtThreshold.Enabled = false;
            chkmgtThreshold.Checked = false;
        }

        private void chkmgtThreshold_CheckedChanged(object sender, EventArgs e)
        {
            if (chkmgtThreshold.Checked) txtmgtThreshold.Enabled = true;
            else txtmgtThreshold.Enabled = false;
        }
 
    }
}
