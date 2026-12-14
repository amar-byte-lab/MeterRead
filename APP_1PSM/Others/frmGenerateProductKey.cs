using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SystemSecurityLibrary;
using System.IO;
using ApplicationInterface;
using LicenseKeyGenerator;
using System.IO.Compression;
namespace App_1Phase
{
    public partial class frmGenerateProductKey : Form
    {
        MyCrypro objCrypto = new MyCrypro();
        LayerInterface objLI = new LayerInterface();
       
        public frmGenerateProductKey()
        {
            InitializeComponent();
        }
 
        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_OK_Click(object sender, EventArgs e)
        {
            lblKeyValid.Text = "";
            txtProductKey.Text = "";
            txtProductKey.Text = "";
            txtMac.Text = "";
            txtPCName.Text = "";
            txtDomain.Text = "";
            txtUsername.Text = "";
            txtProductVersion.Text = "";
            if (!IsValidSelection())
            {
                MessageBox.Show("Select Atleast one option !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblmsg.Text = "Connecting to server... Please wait, it may take few seconds...";
            Application.DoEvents();
            Application.DoEvents();
            Application.DoEvents();
            //if (!objCrypto.IsSystemConnectWithDomain())
            //{
            //    MessageBox.Show("System must connected with Registered Domain to generate the Key !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    lblmsg.Text = "";
            //    return;
            //}
            
            GenerateProductKey();
             lblmsg.Text = "";
        }

        private void GenerateProductKey()
        {          
            try
            {
               // AESEncryption objaes=new AESEncryption();
                List<string> selectedValueList = new List<string>();
                List<string> licienceFileContent = new List<string>();
                CheckBox[] ListFilenGeneral = new CheckBox[] { chk_File1, chk_File2, chk_File3, chk_File4, chk_File5, chk_File6, chk_File7, chk_File8, chk_File9, chk_File10, chk_File11, chk_File12 };
                CheckBox[] ListReadouts = new CheckBox[] { chk_Readout1, chk_Readout2, chk_Readout3, chk_Readout4, chk_Readout5, chk_Readout6, chk_Readout7, chk_Readout8, chk_Readout9, chk_Readout12, chk_Readout10, chk_Readout13, chk_Readout15, chk_Readout14, chk_Readout11 };
                CheckBox[] ListProgramming = new CheckBox[] { chk_Programming1, chk_Programming2, chk_Programming3, chk_Programming4, chk_Programming5, chk_Programming6, chk_Programming7, chk_Programming8, chk_Programming9, chk_Programming10, chk_Programming11, chk_Programming12 };
                CheckBox[] ListDebuging = new CheckBox[] { chk_Debuging1, chk_Debuging2, chk_Debuging3, chk_Debuging4, chk_Debuging5, chk_Debuging6, chk_Debuging7, chk_Debuging8, chk_Debuging9, chk_Debuging10 };
                CheckBox[] ListAction = new CheckBox[] { chk_Action1, chk_Action2, chk_Action3};
                string mfgcfgparameter = string.Empty;
                string productkey = string.Empty;
                List<int> ProductCode = new List<int>();
                string FilenGeneralKey = "";
                string ListReadoutsKey = "";
                string ListProgrammingKey = "";
                string ListDebugingKey = "";
                string ListActionKey = "";
                int itemCnt = 0;
                while (itemCnt < ListFilenGeneral.Length)
                {
                    if (ListFilenGeneral[itemCnt++].Checked) FilenGeneralKey = "1" + FilenGeneralKey;
                    else FilenGeneralKey = "0" + FilenGeneralKey ;
                }
                itemCnt = 0;
                while (itemCnt < ListReadouts.Length)
                {
                    if (ListReadouts[itemCnt++].Checked) ListReadoutsKey = "1" + ListReadoutsKey;
                    else ListReadoutsKey = "0" + ListReadoutsKey;
                }
                itemCnt = 0;
                while (itemCnt < ListProgramming.Length)
                {
                    if (ListProgramming[itemCnt++].Checked) ListProgrammingKey = "1" + ListProgrammingKey;
                    else ListProgrammingKey = "0" + ListProgrammingKey;
                }
                itemCnt = 0;
                while (itemCnt < ListDebuging.Length)
                {
                    if (ListDebuging[itemCnt++].Checked) ListDebugingKey = "1" + ListDebugingKey;
                    else ListDebugingKey = "0" + ListDebugingKey;
                }
                itemCnt = 0;
                while (itemCnt < ListAction.Length)
                {
                    if (ListAction[itemCnt++].Checked) ListActionKey = "1" + ListActionKey;
                    else ListActionKey = "0" + ListActionKey;
                }
                string AccessLevel = Convert.ToString(cmbClientType.SelectedIndex,2).ToString().PadLeft(3,'0');
                string ApplicationType = Convert.ToString(cmbApplicationType.SelectedIndex, 2).ToString().PadLeft(3, '0');
                string OthersSettings = AccessLevel + ApplicationType;

                string MeterTypeListBitCollection = "";
                var collection = this.dataGridView1.Rows;
                foreach (DataGridViewRow row in collection)
                {
                    if ((bool)row.Cells[0].Value) MeterTypeListBitCollection += "1";
                    else MeterTypeListBitCollection += "0";
                }
                MeterTypeListBitCollection = MeterTypeListBitCollection.PadRight(16, '0');
                string MeterTypeBytes = String.Format("{0:X4}", Convert.ToUInt64(MeterTypeListBitCollection, 2));


                selectedValueList.Add(String.Format("{0:X5}",Convert.ToInt32(FilenGeneralKey, 2)));
                selectedValueList.Add(String.Format("{0:X5}",Convert.ToInt32(ListReadoutsKey, 2)));
                selectedValueList.Add(String.Format("{0:X5}",Convert.ToInt32(ListProgrammingKey, 2)));
                selectedValueList.Add(String.Format("{0:X5}",Convert.ToInt32(ListDebugingKey, 2)));
                selectedValueList.Add(String.Format("{0:X3}",Convert.ToInt32(ListActionKey, 2)));
                selectedValueList.Add(String.Format("{0:X2}", Convert.ToInt32(OthersSettings, 2)));
                selectedValueList.Add(String.Format("{0:X4}", Convert.ToUInt64(MeterTypeListBitCollection, 2)));

                if (!File.Exists(txtfilename.Text))
                {
                    MessageBox.Show("Please Select Valid File To Generate Product Key!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                KeyGenerator objlic = new KeyGenerator();
                LicenseFileEntity objlicEnty =  objlic.GetProductKey(dtPickerKeyValidity.Value, selectedValueList, txtfilename.Text, cmbClientType.Text, cmbApplicationType.Text);
                if (objlicEnty.FileError == null)
                {
                    txtProductKey.Text = objlicEnty.ProductKey;
                    txtMac.Text = objlicEnty.SystemMac;
                    txtPCName.Text = objlicEnty.SystemName;
                    txtDomain.Text = objlicEnty.SystemDomain;
                    txtUsername.Text = objlicEnty.SystemUser;
                    txtProductVersion.Text = objlicEnty.ProductVersion;

                    string licienseKyMessage = "Hello, \nPlease find the below the license key for " + cmbApplicationType.Text + " " + objlicEnty.ProductVersion + " to the system " + objlicEnty.SystemName
                        + ": \n" + objlicEnty.ProductKey
                        + "\n\n" + "Note: To avoid any issue in registration & execution process, always launch the application “Run as Administrator” only.\n";
                    
                    if (MessageBox.Show(licienseKyMessage, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                        Clipboard.SetText(licienseKyMessage);
                }
                else MessageBox.Show(objlicEnty.FileError, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                 
            }
            
            catch (Exception ex)
            {
                MessageBox.Show("Ubable To Generate Product Key!" + "\n" + ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);

            }

        }
    
        private void chk_All_Click(object sender, EventArgs e)
        {
            try
            {
                Control.ControlCollection objall = null;
                if (this.tabControlProductKey.SelectedTab == tabPageReadouts) objall = this.grp_Readouts.Controls;
                else if (this.tabControlProductKey.SelectedTab == tabPageProgramming) objall = this.grp_Programming.Controls;
                else if (this.tabControlProductKey.SelectedTab == tabPageDataDebuging) objall = this.grp_DataDebuging.Controls;
                else if (this.tabControlProductKey.SelectedTab == tabPageActions) objall = this.grp_Actions.Controls;
                else if (this.tabControlProductKey.SelectedTab == tabPageFile) objall = this.Grp_File.Controls;
                if (objall == null && MessageBox.Show("Nothing is selected. \n\n Do you Want to Select All ?" , "PowerTool", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    SelectAllOptions();
                    return;
                }
                else objall = this.Grp_File.Controls;
               
                    foreach (Control C in objall)
                    {
                        if (chk_All.Checked) ((CheckBox)C).Checked = true;
                        else ((CheckBox)C).Checked = false;
                    }
                    if (chk_File10.Checked) chk_File10.Checked = false;
            }
               
            catch (Exception)
            {
                MessageBox.Show("Unable To Select All Controls", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            } 
        }
        private void SelectAllOptions()
        {
            Control.ControlCollection[] objall = new Control.ControlCollection[5];
            objall[0] = this.grp_Readouts.Controls;
            objall[1] = this.grp_Programming.Controls;
            objall[2] = this.grp_DataDebuging.Controls;
            objall[3] = this.grp_Actions.Controls;
            objall[4] = this.Grp_File.Controls;
             
                foreach (var item in objall)
                {
                    foreach (Control C in item)
                    {
                        if (chk_All.Checked) ((CheckBox)C).Checked = true;
                        else ((CheckBox)C).Checked = false;
                    }
                    if (chk_File10.Checked) chk_File10.Checked = false;
                }
        }
        private bool IsValidSelection()
        {
            bool isflgSelect = false;
           Control.ControlCollection objReadot = this.grp_Readouts.Controls;
           Control.ControlCollection objProgg = this.grp_Programming.Controls;
           Control.ControlCollection objDataDebug= this.grp_DataDebuging.Controls;
           Control.ControlCollection objAction= this.grp_Actions.Controls;
           Control.ControlCollection objFile = this.Grp_File.Controls;
            try
            {
                foreach (Control C in objFile) if (((CheckBox)C).Checked) { isflgSelect = true; break; }
                foreach (Control C in objReadot) if (((CheckBox)C).Checked) { isflgSelect = true; break; }
                foreach (Control C in objProgg) if (((CheckBox)C).Checked) { isflgSelect = true; break; }
                foreach (Control C in objDataDebug) if (((CheckBox)C).Checked) { isflgSelect = true; break; }
                foreach (Control C in objAction) if (((CheckBox)C).Checked) { isflgSelect = true; break; }
                return isflgSelect;
            }
            catch (Exception)
            {
                MessageBox.Show("Unable To Select All Controls", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            } 
        }

        private void frmMfgCfg_Load(object sender, EventArgs e)
        {
            List<string> MeterTypeList = objLI.GetMeterTypeList();
            KeyGenerator objkeyGen=new KeyGenerator();
            foreach (string item in MeterTypeList)
            {
                dataGridView1.Rows.Add(true, item);
            }
            cmbApplicationType.DataSource = objkeyGen.ApplicationTypeList;
            lblKeyValid.Text = "";
            cmbApplicationType.SelectedIndex = 0;
            cmbClientType.SelectedIndex = 2;
            chkKeyValidityDate.Checked = true;
            dtPickerKeyValidity.Value = dtPickerKeyValidity.Value.AddMonths(1);
            
            //cmbRegistrationType.SelectedIndex = 2;

        }

        

        private void btnBrowseLicienceFile_Click(object sender, EventArgs e)
        {
             
            OpenFileDialog Openfile = new OpenFileDialog();
            Openfile.Filter = "License files (*.lic)|*.lic";
            Openfile.RestoreDirectory = true;
            if (Openfile.ShowDialog() == DialogResult.OK)
            {
                if (File.Exists(Openfile.FileName))
                {
                   KeyGenerator objkeyGen = new KeyGenerator();
                    txtfilename.Text = Openfile.FileName;
                     int ApptypeIndex = objkeyGen.GetApplicationTypeIndex(txtfilename.Text);
                     if (ApptypeIndex >= 0) cmbApplicationType.SelectedIndex = ApptypeIndex;
                     else { MessageBox.Show("Non Supported File Selected!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop); }
                    
                }
                else
                {
                    MessageBox.Show("InValid File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);

                }
            }
        }

        private string IsValidLicienceFile()
        {
            string systemProductID = "";
            try
            {
                if (!File.Exists(txtfilename.Text.Trim()))
                {
                    MessageBox.Show("Please Select Key File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return "";

                }

                string File_Comtent = "";
                string str_StoreFileContent = "";
                if (File.Exists(txtfilename.Text.Trim()))
                {
                    StreamReader SR = File.OpenText(txtfilename.Text.Trim());
                    FileStream fs = new FileStream(txtfilename.Text.Trim(), FileMode.Open, FileAccess.Read);
                    while (((File_Comtent = SR.ReadLine()) != null))
                    {
                        str_StoreFileContent = File_Comtent;
                    }
                    SR.Close();
                    fs.Close();
                }
                str_StoreFileContent = objCrypto.DecryptString(str_StoreFileContent);
                if (str_StoreFileContent != "")
                {
                    string bcc = objCrypto.CalFileBcc(str_StoreFileContent.Substring(0, str_StoreFileContent.Length - 1));
                    if (bcc != str_StoreFileContent.Substring(str_StoreFileContent.Length - 1, 1))
                    {
                        MessageBox.Show("Corrupt File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return "";
                    }
                    else
                    {
                        string SysSerialNumber = str_StoreFileContent.Substring(str_StoreFileContent.IndexOf("STARTS") + 6, (str_StoreFileContent.IndexOf("ENDS") - (str_StoreFileContent.IndexOf("STARTS") + 6)));
                       List<string> licienceFileContent = SysSerialNumber.Split(',').ToList();
                        if (licienceFileContent.Count > 0) txtMac.Text = licienceFileContent[0];
                        if (licienceFileContent.Count > 1) txtPCName.Text = licienceFileContent[1];
                        if (licienceFileContent.Count > 2) txtDomain.Text = licienceFileContent[2];
                        if (licienceFileContent.Count > 3) txtUsername.Text = licienceFileContent[3];
                        if (licienceFileContent.Count > 4) txtProductVersion.Text = licienceFileContent[4];
                        systemProductID = SysSerialNumber.Trim(); 
                        
                    }
                }
                else
                {
                    MessageBox.Show("Corrupt File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return "";
                }
                return systemProductID;
            }
            catch (Exception)
            {
                return "";
            }
        }

        private void tabControlProductKey_SelectedIndexChanged(object sender, EventArgs e)
        {
            chk_All.Checked = false;
        }

        private void lblmsg_Click(object sender, EventArgs e)
        {

        }

       
     }

    
}
