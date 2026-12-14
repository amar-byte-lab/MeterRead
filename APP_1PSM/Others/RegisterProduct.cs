using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Text.RegularExpressions;
using System.Management;
using System.Net.NetworkInformation;
using SystemSecurityLibrary;
using ApplicationInterface;
using LicenseKeyGenerator;
namespace App_1Phase
{
    public partial class RegisterProduct : Form
    {
       // ManagementObjectSearcher searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_BaseBoard"); 
        AESEncryption objaes = new AESEncryption();
        StandardDateTime objdt = new StandardDateTime();
        MyCrypro objCrypto = new MyCrypro();
        AppSettings objappsettings = new AppSettings();
        KeyGenerator objkeygen = new KeyGenerator();
        public RegisterProduct()
        {
            InitializeComponent();
        }

        private void RegisterProduct_Load(object sender, EventArgs e)
        {
           
            txt_ProductCode.Focus();
           
        }

         public bool IsAlphaNumericchar(string strToCheck)
        {
            Regex objAlphaNumericPattern = new Regex("[^a-zA-Z0-9.{\\s}]");

            return !objAlphaNumericPattern.IsMatch(strToCheck);
        } 
       
        public bool IsAlphaNumeric(string strToCheck)
        {
           Regex objAlphaPattern = new Regex("[^a-zA-Z0-9]");

           return !objAlphaPattern.IsMatch(strToCheck);
        }

        private void btnproback_Click(object sender, EventArgs e)
        {
            try
            {
                 
                if (txt_ProductCode.Text.Trim() == "")
                {

                    MessageBox.Show("Product Key Cannot Be Blank", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txt_ProductCode.Focus();
                    return;
                }
                KeyGenerator objgenKey = new KeyGenerator();
                //if (!objgenKey.SetRegistryKeyPermission())
                //{
                //    MessageBox.Show("Write Application is Success !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                //    return;
                //}
                //if (!objgenKey.GetRegistryKeyPermission())
                //{
                //    MessageBox.Show("Read Application is Success !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                //    return;
                //}
                LicenseFileEntity objlicEnty = objkeygen.RegisterProductKey(txt_ProductCode.Text.Replace("-", ""));
                if (objlicEnty.FileError != null)
                {

                    MessageBox.Show(objlicEnty.FileError, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txt_ProductCode.Focus();
                    return;
                }
                 objappsettings.SetAssociationType(objlicEnty.KeySubCodeAccessLevel);
                MessageBox.Show("Registration Succesfull, Please Restart Your Application ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Application.Exit();
                 
            }
            catch (Exception Ex)
            {
                MessageBox.Show("Application Error !" + "\n\n" + Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);

            }
        }
/*
        private bool GenerateProductKey(string chkalphanum)
        {
            try
            {
                string orginalProductKey = chkalphanum;
                string Bcc = objCrypto.CalFileBcc(chkalphanum.Substring(0,chkalphanum.Length-2));
                System.Text.ASCIIEncoding encoding = new System.Text.ASCIIEncoding();
                Byte[] bytes = encoding.GetBytes(Convert.ToChar(Bcc).ToString());
                string bccByte = bytes[0].ToString("X");
                if (chkalphanum.Substring(chkalphanum.Length - 2, 2) != bccByte.PadLeft(2, '0'))
                {
                    MessageBox.Show("Invalid Product Key !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                string PlainTest1 = objaes.GeneratePlainText(chkalphanum.Substring(0, 32), objaes.DefaultPublicAESKey);
                string PlainTest2 = objaes.GeneratePlainText(chkalphanum.Substring(32, 32), objaes.DefaultPublicAESKey);
                string PlainTest3 = objaes.GeneratePlainText(chkalphanum.Substring(64, 32), objaes.DefaultPublicAESKey);
                if (PlainTest3 != "0".PadRight(16, '0'))
                {
                    if (PlainTest3 != objCrypto.GetSystemMACAddress().PadRight(16, '0'))
                    {
                        MessageBox.Show("Invalid Product Key !" + "\n" + "Please Buy Product Key !", "LG-MTR", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                }

                chkalphanum = PlainTest1 + PlainTest2 + PlainTest3 ;
                int FeatureIDX = 0;
               string  pkDateCode = chkalphanum.Substring(FeatureIDX, 1);
               FeatureIDX += 1;
               string FilenGeneralCode = chkalphanum.Substring(FeatureIDX, 5);
               FeatureIDX += 5;
               string ListReadoutsCode = chkalphanum.Substring(FeatureIDX, 5);
               FeatureIDX += 5;
               string pkMonthCode = chkalphanum.Substring(FeatureIDX, 2);
               FeatureIDX += 2;
               string ListProgrammingCode = chkalphanum.Substring(FeatureIDX, 5);
               FeatureIDX += 5;
               string ListDebugingCode = chkalphanum.Substring(FeatureIDX, 5);
               FeatureIDX += 5;
               //string  pkYeadCode = chkalphanum.Substring(FeatureIDX, 2);
               //FeatureIDX += 2;
               string ListActionCode = chkalphanum.Substring(FeatureIDX, 3);
               FeatureIDX += 3;
               string ListOthersCode = chkalphanum.Substring(FeatureIDX, 2);
               string applicationType = Convert.ToString(Convert.ToInt32(ListOthersCode, 16), 2).PadLeft(8, '0');
               int AssociationTypeIndex = Convert.ToInt32(applicationType.Substring(2, 3), 2);
               objappsettings.SetAssociationType(AssociationTypeIndex);
               if (!objCrypto.GetApplicationAuthentisity(ListOthersCode))
               {
                   MessageBox.Show("Non Supported Product Key !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                   return false;
               }


               string dtFormat = Convert.ToInt32((pkDateCode + pkMonthCode),16).ToString().PadLeft(4,'0');
 
                   DateTime ValiditydateTime = new DateTime(Convert.ToInt32(dtFormat.Substring(2, 2)) + 2000, Convert.ToInt32(dtFormat.Substring(0, 2)), 28, Convert.ToInt32(23), Convert.ToInt32(59), Convert.ToInt32(59));
                   TimeSpan ts = ValiditydateTime - DateTime.Now;
                   if (ts.TotalDays < 0)
                   {
                       MessageBox.Show("Registration Key Expired!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                       return false;
                   }
                
               CreateProductRegistrationFile(orginalProductKey, true);
               return true;
            }

            catch (Exception Ex)
            {
                MessageBox.Show("Ubable To Register Product Key!" + "\n" + Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

        }     
        */
        private void btnproclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        

        private void btnprofinish_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog savefile = new SaveFileDialog();
                savefile.Filter = "License files (*.lic)|*.lic";
                savefile.RestoreDirectory = true;
                savefile.FileName = SystemInfo.GetCurrentSystemName();
                if (savefile.ShowDialog() == DialogResult.OK)
                {
                    KeyGenerator objLic = new KeyGenerator();
                    if (objLic.GenerateLicenseFile(savefile.FileName)) MessageBox.Show("License File Generated !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else MessageBox.Show("Unable To Generate License File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                   
                }

              
            }

            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void GrpCompanyDetail_Enter(object sender, EventArgs e)
        {

        }

        //private string GetSystemMACAddress()
        //{
        //    string macAddresses = string.Empty;

        //    foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
        //    {
        //        if (nic.NetworkInterfaceType.ToString() == "Ethernet")
        //        {
        //            macAddresses = nic.GetPhysicalAddress().ToString();

        //        }
        //    }
        //    return macAddresses;
        //}

    }
}
