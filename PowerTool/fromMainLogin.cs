using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Windows.Forms;
using App_1Phase;
using APP_3Phase;
using APP_1PhaseNonDLMS;
using System.Diagnostics;
using ApplicationInterface;
using LicenseKeyGenerator;
using Utilities;
using SystemSecurityLibrary;

namespace APP_DLMSPT
{
    public partial class fromMainLogin : Form
    {
        AppSettings objaps = new AppSettings();
        LayerInterface objLI = new LayerInterface();
      
        List<string> MeterTypeList;
        public fromMainLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!IsValidEntry()) return;
            if (!PowerToolStaticUsers.universalUserID.Contains(txtUserID.Text.Trim()) || !PowerToolStaticUsers.universalPassword.Contains(txtUserPassword.Text.Trim()))
            {
                MessageBox.Show("Invalid User !", "MeterRead Tool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserID.Focus();
                return;
            }
            Form objMain=null;
            int selectedMeterModel = 0;
         
            switch (cmbAppType.Text)
            {
                case "1Phase-Smart Meter":
                    objMain = new App_1Phase.DLMSMain(txtUserID.Text.Trim(), txtUserPassword.Text.Trim());
                    selectedMeterModel = 0;
                    break;
                case "1Phase -DLMS":
                    objMain = new App_1Phase.DLMSMain(txtUserID.Text.Trim(), txtUserPassword.Text.Trim());
                    selectedMeterModel = 1;
                     break;
                case "3Phase-Smart Meter":
                     objMain = new APP_3Phase.DLMSMain(txtUserID.Text.Trim(), txtUserPassword.Text.Trim());
                     selectedMeterModel = 2;
                     break;
                case "3Phase-DLMS-PUMA":
                     objMain = new APP_3Phase.DLMSMain(txtUserID.Text.Trim(), txtUserPassword.Text.Trim());
                     selectedMeterModel = 3;
                     break;
                case "3Phase-Sapphire":
                     objMain = new APP_3Phase.DLMSMain(txtUserID.Text.Trim(), txtUserPassword.Text.Trim());
                     selectedMeterModel = 4;
                     break;
                case "3Phase-RUBY":
                      objMain = new APP_3Phase.DLMSMain(txtUserID.Text.Trim(), txtUserPassword.Text.Trim());
                      selectedMeterModel = 5;
                      break;
                case "1Phase-NON-DLMS":
                    objMain = new APP_1PhaseNonDLMS.frmIECMain(txtUserID.Text.Trim(), txtUserPassword.Text.Trim());
                    selectedMeterModel = 6;
                    break;
                case "3Phase-Sapphire-S2":
                    objMain = new APP_3Phase.DLMSMain(txtUserID.Text.Trim(), txtUserPassword.Text.Trim());
                    selectedMeterModel = 7;
                    break;
            }     
            if (objMain == null)
            {
                MessageBox.Show("Select Valid Meter Configuration !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
            objaps.SetMeterMode(selectedMeterModel);
            objMain.Show();
            if (chkRememberMe.Checked) { objaps.SetAppUser(txtUserID.Text.Trim()); objaps.SetApppwd(txtUserPassword.Text.Trim()); }
            objaps.SetAppUserRememberMe(chkRememberMe.Checked);
            this.Hide();
            Application.DoEvents();
        }

        private bool IsValidEntry()
        {
            if (txtUserID.Text.Trim() == "")
            {
                MessageBox.Show("Username cannot be left blank!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserID.Focus();
                return false;
            }

            if (txtUserPassword.Text == "")
            {
                MessageBox.Show("Password cannot be left blank!", "MeterRead Tool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserPassword.Focus();
                return false;
            }
            return true;
        }


        private void fromMainLogin_Load(object sender, EventArgs e)
        {
            try
            {

                if (picbxlogin.Image != null)
                {
                    Bitmap bmp = new Bitmap(picbxlogin.Image);
                    Color bgColor = bmp.GetPixel(5, 5); // pick near corner
                    this.BackColor = bgColor;
                }


                char[] meterTypeAuthenticatedBits = new char[16];
                lblLink.Text = "";
                txtUserID.Text = "";
                 MyCrypro objCrypto = new MyCrypro();
                cmbAppType.Items.Clear();

                KeyGenerator objgenKey = new KeyGenerator();
                LicenseFileEntity objlicEnty = objgenKey.IsRegisteredApplication();
                if (objlicEnty.FileError != null)
                {
                    lblLink.Text = "Program Registration may Required !, Click here.";
                    lblLink.ForeColor = Color.Red;
                    PanelLoginControl.Enabled = false;
                    MessageBox.Show(objlicEnty.FileError, "MeterRead Tool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                MeterTypeList = objLI.GetMeterTypeList();
                int meterCounts = 0;
                foreach (string item in MeterTypeList)
                {
                    if (objlicEnty.MeterTypeList[meterCounts++] == '1')
                    cmbAppType.Items.Add(item);

                }
                if (cmbAppType.Items.Count >= objaps.GetMeterMode()) cmbAppType.Text = objLI.GetMeterTypeList()[objaps.GetMeterMode()];//SetMeterModel();
                else if (cmbAppType.Items.Count >= 0) cmbAppType.SelectedIndex = 0;
                txtUserID.Focus();
                chkRememberMe.Checked = objaps.GetAppUserRememberMe();
                objaps.SetAssociationType(objlicEnty.KeySubCodeAccessLevel);
                if (chkRememberMe.Checked)
                {
                    txtUserID.Text = objaps.GetAppUser();
                    if (Application.StartupPath.IndexOf("Debug") > 1 || Application.StartupPath.IndexOf("Release") > 1) { txtUserPassword.Text = objaps.GetApppwd(); btnLogin.Focus(); }
                    else { txtUserPassword.Text = ""; txtUserPassword.Focus(); }
                    Application.DoEvents();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "MeterRead Tool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
           

        }
        //private string SetMeterModel()
        //{
        //    string getMeterModelonIndex = "";
        //    switch (objaps.GetMeterMode())
        //    {
        //        case 0 :
        //            getMeterModelonIndex = "1Phase-Smart Meter";
        //            break;
        //        case 1 :
        //            getMeterModelonIndex = "1Phase -DLMS";
        //            break;
        //        case 2 :
        //            getMeterModelonIndex = "3Phase-Smart Meter";
        //            break;
        //        case 3 :
        //            getMeterModelonIndex = "3Phase-DLMS-PUMA";
        //            break;
        //        case 4 :
        //            getMeterModelonIndex = "3Phase-Sapphire";
        //            break;
        //        case 5 :
        //            getMeterModelonIndex = "3Phase-RUBY";
        //            break;
        //        case 6 :
        //            getMeterModelonIndex = "1Phase-NON-DLMS";
        //            break;

        //    }
        //   return getMeterModelonIndex;
        //}

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void fromMainLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            RemoveInstances();
        }

        public void RemoveInstances()
        {
            string currPrsName = Process.GetCurrentProcess().ProcessName.ToUpper(); 
            System.Diagnostics.Process[] prs = System.Diagnostics.Process.GetProcesses();
            foreach (System.Diagnostics.Process proces in prs)
            {
                if (proces.ProcessName.ToUpper() == currPrsName)
                {
                    proces.Refresh();
                    if (!proces.HasExited)
                        proces.Kill();
                }
            }

        }

        private void fromMainLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            RemoveInstances();
        }

        private void lblLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegisterProduct objpk = new RegisterProduct();
            objpk.ShowDialog();
           
        }

        private void txtUserID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter) txtUserPassword.Focus();
        }

        private void txtUserPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter) btnLogin_Click(this, e);
        }

        private void chkRememberMe_CheckedChanged(object sender, EventArgs e)
        {
            txtUserID.Focus();
        }

        private void cmbAppType_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter) txtUserID.Focus();
        }

        private void cmbAppType_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbAppType.Text)
            {
                case "1Phase-Smart Meter":
                    picbxlogin.Image = APP_DLMSPT.Properties.Resources._1PhaseMeter;
                    break;
                case "1Phase -DLMS":
                    picbxlogin.Image = APP_DLMSPT.Properties.Resources._1Phase_E150MicroStar; 
                    break;
                case "3Phase-Smart Meter":
                    picbxlogin.Image = APP_DLMSPT.Properties.Resources._3PhaseMeterLogin; 
                    break;
                case "3Phase-DLMS-PUMA":
                case "3Phase-Sapphire":
                case "3Phase-RUBY":
                case "3Phase-Sapphire-S2":
                    picbxlogin.Image = APP_DLMSPT.Properties.Resources.E650_Puma; 
                    break;
                case "1Phase-NON-DLMS":
                    picbxlogin.Image = APP_DLMSPT.Properties.Resources.E150_IEC; 
                    break;
            }     

        }

        
    }
}
