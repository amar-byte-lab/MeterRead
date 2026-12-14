using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Management;
using System.Reflection;
using System.Globalization;
using System.Net.NetworkInformation;
using Microsoft.Win32;
using SystemSecurityLibrary;
using System.Security.AccessControl;

namespace LicenseKeyGenerator
{
    class RegisteryEntry
    {
        AESEncryption objaes = new AESEncryption();
        //StandardDateTime objdt = new StandardDateTime();
        MyCrypro objCrypto = new MyCrypro();
        
        string regSubDirectoryL1 = "Landis+Gyr";
        string regSubDirectoryL2 = "ToolData";
        string regSubKeyValueReg = "AssemblyInfo";
        string regSubKeyElasedReg = "AppInfo";
        
        private string appDataPath = string.Empty;
        public enum RegistryComponentType{RegKey=0, RegDT=1};

        public LicenseFileEntity WriteKeyInRegistry(LicenseFileEntity objLicEnty)
        {
            try
            {
                string appVersion = SystemInfo.ProductVersion();
                RegistryKey key = Registry.CurrentUser.OpenSubKey("Software", true);
                //RegistryKey key = Registry.LocalMachine.OpenSubKey("Software", true);

                key.CreateSubKey(regSubDirectoryL1);
                key = key.OpenSubKey(regSubDirectoryL1, true);

                key.CreateSubKey(regSubDirectoryL2);
                key = key.OpenSubKey(regSubDirectoryL2, true);

                key.CreateSubKey(SystemInfo.GetCurrentProductName());
                key = key.OpenSubKey(SystemInfo.GetCurrentProductName(), true);

                string encrptedKey = objCrypto.EncryptString(objLicEnty.ProductKey);
                key.SetValue(regSubKeyValueReg, encrptedKey);

                string encrptedelapseddate = objCrypto.EncryptString(objLicEnty.ElapedSystemDate);
                key.SetValue(regSubKeyElasedReg, encrptedelapseddate);

                key.Close();
                return objLicEnty;
            }
            catch (Exception ex)
            {
                if (ex.Message == "Requested registry access is not allowed.") objLicEnty.FileError = "Please run the program as an administrator!";
                else objLicEnty.FileError = ex.ToString();
                return objLicEnty;
            }
        }

        public string UpdateKeyInRegistry(LicenseFileEntity objLicEnty,RegistryComponentType objRegComp)
        {
            try
            {
                string appVersion = SystemInfo.ProductVersion();
                //RegistryKey key = Registry.LocalMachine.OpenSubKey("Software", true);
                RegistryKey key = Registry.CurrentUser.OpenSubKey("Software", true);

                // key.CreateSubKey(regSubDirectoryL1);
                key = key.OpenSubKey(regSubDirectoryL1, true);

                //key.CreateSubKey(regSubDirectoryL2);
                key = key.OpenSubKey(regSubDirectoryL2, true);

               // key.CreateSubKey(SystemInfo.GetCurrentProductName());
                key = key.OpenSubKey(SystemInfo.GetCurrentProductName(), true);

                //key.CreateSubKey(objLicEnty.ProductName);
                //key = key.OpenSubKey(objLicEnty.ProductName, true);
                switch (objRegComp)
                {
                    case RegistryComponentType.RegKey:
                        string encrptedKey = objCrypto.EncryptString(objLicEnty.ProductKey);
                        key.SetValue(regSubKeyValueReg, encrptedKey);

                        break;
                    case RegistryComponentType.RegDT:
                        string encrptedelapseddate = objCrypto.EncryptString(objLicEnty.ElapedSystemDate);
                        key.SetValue(regSubKeyElasedReg, encrptedelapseddate);
                        break;
                }

                key.Close();
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public LicenseFileEntity ReadKeyFromRegistry(LicenseFileEntity objLicEnty)
        {
            try
            {
                string appVersion = SystemInfo.ProductVersion();
                //RegistryKey key = Registry.LocalMachine.OpenSubKey("Software", true);
                RegistryKey key = Registry.CurrentUser.OpenSubKey("Software", true);

                key.CreateSubKey(regSubDirectoryL1);
                key = key.OpenSubKey(regSubDirectoryL1, true);

                key.CreateSubKey(regSubDirectoryL2);
                key = key.OpenSubKey(regSubDirectoryL2, true);

                key.CreateSubKey(SystemInfo.GetCurrentProductName());
                key = key.OpenSubKey(SystemInfo.GetCurrentProductName(), true);

                string kyval = (string)key.GetValue(regSubKeyValueReg);

                string elapsedSystemDateval = (string)key.GetValue(regSubKeyElasedReg);
                key.Close();

                if (kyval == null) { objLicEnty.FileError = "Program Registration may Required !"; return objLicEnty; }
                string decryptedVal = objCrypto.DecryptString(kyval);
                objLicEnty.ProductKey = decryptedVal;

                string decryptedValelapsedDate = objCrypto.DecryptString(elapsedSystemDateval);
                objLicEnty.ElapedSystemDate = decryptedValelapsedDate;

                return objLicEnty;
            }
            catch (Exception ex)
            {
                if (ex.Message == "Requested registry access is not allowed.") objLicEnty.FileError = "Please run the program as an administrator!";
                else objLicEnty.FileError = ex.Message;
                return objLicEnty;
            }
        }

        public bool SetRegistryKeyPermission()
        {
            try
            {

                System.Security.AccessControl.RegistrySecurity rs = new RegistrySecurity(); // it is right string for this code
        string currentUserStr = Environment.UserDomainName + "\\" + Environment.UserName;
        rs.AddAccessRule(new RegistryAccessRule(currentUserStr, RegistryRights.WriteKey | RegistryRights.ReadKey | RegistryRights.Delete | RegistryRights.FullControl, AccessControlType.Allow));
                return true;
            }
            catch (Exception)
            {

                return false;
            }
        }
        //public LicenseFileEntity ReadKey(LicenseFileEntity objLicEnty)
        //{
        //    try
        //    {
        //        objLicEnty.ProductKey = null;
        //        RegistryKey nodeKey = registryKey.OpenSubKey(appDataPath);
        //        object keyValue = nodeKey.GetValue(SystemInfo.GetCurrentProductName(), null);
        //        // Open a subKey as read-only
        //        if (keyValue != null) objLicEnty.ProductKey = keyValue.ToString();

        //        return objLicEnty;


        //    }
        //    catch (Exception ex)
        //    {
        //        objLicEnty.FileError = ex.ToString();
        //        return objLicEnty;
        //    }

        //}

        //public void WriteKey(LicenseFileEntity objLicEnty)
        //{
        //    try
        //    {
        //        string encrptedKey = objCrypto.EncryptString(objLicEnty.ProductKey);
        //        RegistryKey nodeKey = registryKey.OpenSubKey(appDataPath, true);
        //        nodeKey.SetValue(SystemInfo.GetCurrentProductName(), objLicEnty.ProductKey);
        //        // Open a subKey as read-only
        //    }
        //    catch (Exception ex)
        //    {
        //        // do nothing
        //    }
        //}



    }
}
