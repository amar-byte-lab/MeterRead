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
namespace APP_3Phase
{
    public partial class frmExportCSV : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        LayerInterface objLI = new LayerInterface();
        AppSettings objappSettings = new AppSettings();
        string fileType = "E250";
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
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            string csvfileName = "3Phase";
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE) csvfileName = "SAPPHIRE_" + System.DateTime.Now.ToString("ddMMHHmmss");
            else if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.DLMS_3PH) csvfileName = "PUMA_" + System.DateTime.Now.ToString("ddMMHHmmss");
            else if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.DLMS_3PH_RUBY) csvfileName = "RUBY_" + System.DateTime.Now.ToString("ddMMHHmmss");
            else if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH) csvfileName = "3PH_SM_" + System.DateTime.Now.ToString("ddMMHHmmss");
            
            
            try
            {
                if (!File.Exists(txtcfhFile.Text.Trim()))
                {
                    MessageBox.Show("Selected CFG File Not Found, Please Select a Valid *.CFH File To Export !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH) fileType = "E450";

                string strCfgFileData = DLMSDataStracture.ReadUserFileData(txtcfhFile.Text.Trim());
                if (chkFWVersion.Checked) strCfgFileData = strCfgFileData.Replace("<Info>", "<Info>FwVersion:" + txtMeterFwVersion.Text.Trim());
                string strtouFileData = DLMSDataStracture.ReadUserFileData(txtTOUFile.Text.Trim());
                String strFileName;
                SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
                SaveFileDialog1.Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*";
                SaveFileDialog1.FileName = csvfileName;
                DialogResult result = SaveFileDialog1.ShowDialog();

                if (result != DialogResult.OK) return;
                strFileName = SaveFileDialog1.FileName;

                FileStream file1 = new FileStream(strFileName, FileMode.Create);
                StreamWriter wr1 = new StreamWriter(file1);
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
                 
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH) fileType = "E450";
             
                openFileDialog1.Filter = "Configuration Files (*.cfh)|*.CFH";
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
                if (dataPacket[1].IndexOf(fileType) < 0)
                {
                    MessageBox.Show("Invalid I/P File, Please Select Valid 3Phase Smart/Non-Smart Meter *.CFH File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtcfhFile.Text = "";
                    return;
                }
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH) MessageBox.Show("Selected *.CFH File Should Contain Generic Threshold Configuration !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                   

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
                
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH) fileType = "E450";
                openFileDialog1.Filter = "TOU Files (*.tou)|*.TOU";
                openFileDialog1.Title = "Select TOU Configuration File";
                openFileDialog1.FileName = "";
                if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                txtTOUFile.Text = openFileDialog1.FileName;
                string strFileData = DLMSDataStracture.ReadUserFileData(txtTOUFile.Text);
                if (strFileData.IndexOf(fileType) <= 0)
                {
                    MessageBox.Show("Invalid I/P File, Please Select Valid 3Phase Smart/Non-Smart Meter Meter *.tou File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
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

        private void frmExportCSV_Load(object sender, EventArgs e)
        {

        }
    }
}
