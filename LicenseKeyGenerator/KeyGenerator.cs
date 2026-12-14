using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SystemSecurityLibrary;
using System.IO;
using System.Windows.Forms;
using System.Security.AccessControl;

namespace LicenseKeyGenerator
{
    public class KeyGenerator
    {
        MyCrypro objCrypto = new MyCrypro();
        AESEncryption objaes = new AESEncryption();
        RegisteryEntry objregentry = new RegisteryEntry();
        public List<string> ApplicationTypeList = new List<string>() { "POWERTOOL", "POWERWIN", "IANALYZER", "CONFIGLITE","LGDCTT","KCT" };
        public enum ApplicationTypeIndex { POWERTOOL = 0, POWERWIN = 1, IANALYZER = 2 };

        public bool GenerateLicenseFile(string licenseFilePath)
        {
            try
            {
                string macAddresses = SystemInfo.GetSystemMACAddress();
                string machineName = SystemInfo.GetCurrentSystemName();
                string mDomainName = SystemInfo.GetDomainName();
                string mUserName = SystemInfo.GetLoggedUserName();
                string mProductVersion = SystemInfo.ProductVersion();
                string mProductName = SystemInfo.GetCurrentProductName();

                string keyDetails = macAddresses + "," + machineName + "," + mDomainName + "," + mUserName + "," + mProductVersion + "," + mProductName;
                Random r = new Random();
                string randnumber = "";
                while (randnumber.Length < 200) randnumber += r.Next().ToString();
                // string SysInfo = randnumber + "STARTS" + macAddresses + "ENDS" + randnumber;
                string SysInfo = randnumber + "STARTS" + keyDetails + "ENDS" + randnumber;
                randnumber = "";
                while (randnumber.Length < 200) randnumber += r.Next().ToString();
                randnumber = "";
                while (randnumber.Length < 200) randnumber += r.Next().ToString();
                string bcc = objCrypto.CalFileBcc(SysInfo);
                SysInfo = objCrypto.EncryptString(SysInfo + bcc);

                FileStream file1 = new FileStream(licenseFilePath, FileMode.Create);
                StreamWriter wr1 = new StreamWriter(file1);
                wr1.Write(SysInfo);
                wr1.Close();
                file1.Close();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public LicenseFileEntity RegisterProductKey(string keyValue)
        {
            LicenseFileEntity objLicEnty = new LicenseFileEntity();
            RegisteryEntry objreg = new RegisteryEntry();
            try
            {
                objLicEnty = objreg.ReadKeyFromRegistry(objLicEnty);
                if (objLicEnty != null && objLicEnty.ProductKey == keyValue)
                {
                    objLicEnty.FileError = "Duplicate Product Key Used !";
                    return objLicEnty;
                }
                objLicEnty = new LicenseFileEntity();
                objLicEnty.ProductKey = keyValue;
                objLicEnty.ElapedSystemDate = String.Format("{0:dd}", DateTime.Now) + String.Format("{0:MM}", DateTime.Now) + String.Format("{0:yy}", DateTime.Now);
                objLicEnty = ValidateProductKey(objLicEnty);
                if (objLicEnty.FileError != null) return objLicEnty;
                objregentry.WriteKeyInRegistry(objLicEnty);
                // objregentry.WriteKey(objLicEnty);
                return objLicEnty;

            }
            catch (Exception ex)
            {
                objLicEnty.FileError = ex.ToString();
                return objLicEnty;
            }
        }

        public LicenseFileEntity IsRegisteredApplication()
        {
            LicenseFileEntity objlicEnty = new LicenseFileEntity();
            try
            {
                RegisteryEntry objreg = new RegisteryEntry();
                objlicEnty = objreg.ReadKeyFromRegistry(objlicEnty);
                if (objlicEnty.FileError == null) objlicEnty = ValidateProductKey(objlicEnty);
                return objlicEnty;

            }
            catch (Exception ex)
            {
                objlicEnty.FileError = ex.ToString();
                return objlicEnty;
            }
        }

        public LicenseFileEntity GetProductKey(DateTime validity, List<string> valueList, string licFile, string AccessLevel, string ApplicationType)
        {
            LicenseFileEntity objLicEnty = IsValidLicienceFile(licFile);
            if (objLicEnty.ProductName.ToUpperInvariant() != ApplicationType.ToUpperInvariant())
            {
                objLicEnty.FileError = "Selected Application Type is not Compatible with Selected File ";
                return objLicEnty;
            }
            objLicEnty.KeyExpiryDate = validity;
            objLicEnty.KeyGeneratedDate = DateTime.Now;
            objLicEnty.AccessLevel =AccessLevel;
            objLicEnty.ToolType = ApplicationType;
            if (objLicEnty.FileError != null) return objLicEnty;
            try
            {

                int dtFormat =Convert.ToInt32( String.Format("{0:MM}", validity) + String.Format("{0:yy}", validity));

                TimeSpan ts = validity - DateTime.Now;
                if (ts.TotalDays < 0)
                { 
                    objLicEnty.FileError = "Registration Key Validaity Date Should be >= Current System Date.";
                    return objLicEnty;
                }

                string productkey = dtFormat.ToString("X3");
                 foreach (var item in valueList)
                 {
                     productkey += item;
                 }

                string CipherTest1 = objaes.GenerateCipherText(productkey.Substring(0, 16), objaes.DefaultPublicAESKey);
                string CipherTest2 = objaes.GenerateCipherText(productkey.Substring(16), objaes.DefaultPublicAESKey);
                string systemIP = objLicEnty.SystemMac;

                string CipherTest3 = objaes.GenerateCipherText(systemIP.PadRight(16, '0'), objaes.DefaultPublicAESKey);
                string Bcc = objCrypto.CalFileBcc(CipherTest1 + CipherTest2 + CipherTest3);
                System.Text.ASCIIEncoding encoding = new System.Text.ASCIIEncoding();
                Byte[] bytes = encoding.GetBytes(Bcc);
                string bccByte = bytes[0].ToString("X");
                bccByte = bccByte.PadLeft(2, '0');
                productkey = CipherTest1 + CipherTest2 + CipherTest3 + bccByte;

                
                int itemCnt = 1;
                while (itemCnt <= 12)
                {
                    productkey = productkey.Insert((itemCnt++) * 8, "-");
                }

                objLicEnty = SaveLogToDatabase(objLicEnty);
                if (objLicEnty.FileError ==null) objLicEnty.ProductKey = productkey;
                return objLicEnty;
            }
            catch (Exception ex)
            {
                objLicEnty.FileError = ex.ToString();
                return objLicEnty;
            }
        }

        private LicenseFileEntity SaveLogToDatabase(LicenseFileEntity objLicEnty)
        {
            LicenseDAL objlicdal=new LicenseDAL();
            try
            {
                ToolManagerEntity objtoolmgrenty = new ToolManagerEntity();
                 objtoolmgrenty.MacID = objLicEnty.SystemMac;
                 objtoolmgrenty.SystemName = objLicEnty.SystemName;
                 objtoolmgrenty.Domain = objLicEnty.SystemDomain;
                 objtoolmgrenty.PrductVersion = objLicEnty.ProductVersion;
                 objtoolmgrenty.ProductKey = "";
                 objtoolmgrenty.AccessLevel = objLicEnty.AccessLevel;
                 objtoolmgrenty.ToolType = objLicEnty.ToolType;
                 objtoolmgrenty.KeyGeneratedDate = objLicEnty.KeyGeneratedDate;
                 objtoolmgrenty.KeyExpiryDate = objLicEnty.KeyExpiryDate;
                 objtoolmgrenty.KeyGeneratedBy = objLicEnty.KeyGeneratedBy;
                 objtoolmgrenty.KeyIssueTo = objLicEnty.SystemUser;

                 string sqlResponse = objlicdal.InsertInTo_ToolManager(objtoolmgrenty);
                 if (sqlResponse == "") objLicEnty.FileError = null;
                 else objLicEnty.FileError = sqlResponse;
                return objLicEnty;
            }
            catch (Exception ex)
            {
                objLicEnty.FileError = ex.ToString();
                return objLicEnty;
            }
        }

        private LicenseFileEntity ValidateProductKey(LicenseFileEntity objLicEnty)
        {
           
            try
            {

                objLicEnty.ProductKey = objLicEnty.ProductKey;
                string checkKey = objLicEnty.ProductKey;
                string Bcc = objCrypto.CalFileBcc(checkKey.Substring(0, checkKey.Length - 2));
                System.Text.ASCIIEncoding encoding = new System.Text.ASCIIEncoding();
                Byte[] bytes = encoding.GetBytes(Convert.ToChar(Bcc).ToString());
                string bccByte = bytes[0].ToString("X");
                if (checkKey.Substring(checkKey.Length - 2, 2) != bccByte.PadLeft(2, '0'))
                {
                    objLicEnty.FileError = "Invalid Product Key.";
                    return objLicEnty;
                }
                string PlainTest1 = objaes.GeneratePlainText(checkKey.Substring(0, 32), objaes.DefaultPublicAESKey);
                string PlainTest2 = objaes.GeneratePlainText(checkKey.Substring(32, 32), objaes.DefaultPublicAESKey);
                string PlainTest3 = objaes.GeneratePlainText(checkKey.Substring(64, 32), objaes.DefaultPublicAESKey);
                if (PlainTest3 != "0".PadRight(16, '0'))
                {
                    if (PlainTest3 != SystemInfo.GetSystemMACAddress().PadRight(16, '0'))
                    {
                        objLicEnty.FileError = "Invalid Product Key.";
                        return objLicEnty;
                    }
                }

          
                string ProductKey = PlainTest1 + PlainTest2 + PlainTest3;

                string ListOthersCode = ProductKey.Substring(26, 2);

                string applicationType = Convert.ToString(Convert.ToInt32(ListOthersCode, 16), 2).PadLeft(8, '0');
                int AssociationTypeIndex = Convert.ToInt32(applicationType.Substring(2, 3), 2);
                int ApplicationTypeIndex = Convert.ToInt32(applicationType.Substring(5, 3), 2);

                objLicEnty.KeySubCodeAccessLevel = AssociationTypeIndex;
                objLicEnty.KeySubCodeApplicationType = ApplicationTypeIndex.ToString();
                if (!GetApplicationAuthentisity(ApplicationTypeIndex))
                {
                    objLicEnty.FileError = "Non Supported Product Key.";
                    return objLicEnty;

                }

                string keyDateCode = ProductKey.Substring(0, 3);
                string dtFormat = Convert.ToInt32((keyDateCode), 16).ToString().PadLeft(4, '0');

                DateTime ValiditydateTime = new DateTime(Convert.ToInt32(dtFormat.Substring(2, 2)) + 2000, Convert.ToInt32(dtFormat.Substring(0, 2)), 28, Convert.ToInt32(23), Convert.ToInt32(59), Convert.ToInt32(59));
                TimeSpan ts = ValiditydateTime - DateTime.Now;
                if (ts.TotalDays < 0)
                {
                    objLicEnty.FileError = "Registration Key Expired.";
                    return objLicEnty;
                   
                }
                if (!IsvalidityDateExpired(ValiditydateTime, objLicEnty))
                {
                    objLicEnty.FileError = "Invalid Product Key.";
                    return objLicEnty;
                }
                objLicEnty.ProductName = SystemInfo.GetCurrentProductName();
                objLicEnty.AccessPermissionList = GetAccessPermistionList(PlainTest1 + PlainTest2);

                string metertyps = PlainTest2.Substring(PlainTest2.Length - 4);
                string MeterTypebitString = Convert.ToString(Convert.ToInt32(metertyps, 16), 2).PadLeft(16, '0');
                objLicEnty.MeterTypeList = MeterTypebitString.ToCharArray();
                return objLicEnty;
                
            }
            catch (Exception ex)
            {
                objLicEnty.FileError = ex.ToString();
                return objLicEnty;
            }
        }

        private bool IsvalidityDateExpired(DateTime regDate, LicenseFileEntity objLicEnty)
        {
            try
            {
                RegisteryEntry objregEntry=new RegisteryEntry();
                string elapseddt = objLicEnty.ElapedSystemDate;
                DateTime ValiditydateTime = new DateTime(Convert.ToInt32(elapseddt.Substring(4, 2)) + 2000, Convert.ToInt32(elapseddt.Substring(2, 2)), Convert.ToInt32(elapseddt.Substring(0, 2)), Convert.ToInt32(23), Convert.ToInt32(59), Convert.ToInt32(59));
                TimeSpan ts = regDate - ValiditydateTime;
                if (ts.TotalDays < 0) return false;
                else  
                {
                    DateTime refDate = DateTime.Now;
                    TimeSpan systemBackForce = DateTime.Now - ValiditydateTime;
                    if (systemBackForce.TotalDays < -1) refDate = regDate.AddDays(1); //--Incase of RTC Backforce

                    objLicEnty.ElapedSystemDate = String.Format("{0:dd}", refDate) + String.Format("{0:MM}", refDate) + String.Format("{0:yy}", refDate);
               
                    objregEntry.UpdateKeyInRegistry(objLicEnty, LicenseKeyGenerator.RegisteryEntry.RegistryComponentType.RegDT);
                }
                 return true;
            }
            catch (Exception)
            {
                return false;
            }

        }

        public int GetApplicationTypeIndex(string licFile)
        {
            try
            {
                LicenseFileEntity objLicEnty = IsValidLicienceFile(licFile);
                return ApplicationTypeList.IndexOf(objLicEnty.ProductName.ToUpperInvariant());
            }
            catch (Exception)
            {
                return -1;
            }


        }

        private LicenseFileEntity IsValidLicienceFile(string selectedFile)
        {
            LicenseFileEntity objlicenty = new LicenseFileEntity();
            try
            {
                string File_Comtent = "";
                string str_StoreFileContent = "";
                 
                    StreamReader SR = File.OpenText(selectedFile);
                    FileStream fs = new FileStream(selectedFile, FileMode.Open, FileAccess.Read);
                    while (((File_Comtent = SR.ReadLine()) != null))
                    {
                        str_StoreFileContent = File_Comtent;
                    }
                    SR.Close();
                    fs.Close();
                
                str_StoreFileContent = objCrypto.DecryptString(str_StoreFileContent);
                if (str_StoreFileContent != "")
                {
                    string bcc = objCrypto.CalFileBcc(str_StoreFileContent.Substring(0, str_StoreFileContent.Length - 1));
                    if (bcc != str_StoreFileContent.Substring(str_StoreFileContent.Length - 1, 1)) { objlicenty.FileError = "Error: Corrupted File"; return objlicenty; }
                    
                        string SysSerialNumber = str_StoreFileContent.Substring(str_StoreFileContent.IndexOf("STARTS") + 6, (str_StoreFileContent.IndexOf("ENDS") - (str_StoreFileContent.IndexOf("STARTS") + 6)));
                        List<string> licienceFileContent = SysSerialNumber.Split(',').ToList();
                        if (licienceFileContent.Count > 0) objlicenty.SystemMac = licienceFileContent[0];
                        if (licienceFileContent.Count > 1) objlicenty.SystemName = licienceFileContent[1];
                        if (licienceFileContent.Count > 2) objlicenty.SystemDomain = licienceFileContent[2];
                        if (licienceFileContent.Count > 3) objlicenty.SystemUser = licienceFileContent[3];
                        if (licienceFileContent.Count > 4) objlicenty.ProductVersion = licienceFileContent[4];
                        if (licienceFileContent.Count > 5) objlicenty.ProductName = licienceFileContent[5];
                        objlicenty.KeyGeneratedBy = SystemInfo.GetLoggedUserName();
                       
                    
                }
                else objlicenty.FileError = "Invalid File !";

                return objlicenty;
            }
            catch (Exception ex)
            {
                objlicenty.FileError = ex.ToString();
                return objlicenty;
            }
        }

        private bool GetApplicationAuthentisity(int applicationTypeIndex)
        {
            try
            {
                if (System.Reflection.Assembly.GetEntryAssembly().ToString().ToUpperInvariant().Contains(ApplicationTypeList[applicationTypeIndex])) 
                {
                    return true;
                }
                //else if (System.Reflection.Assembly.GetEntryAssembly().ToString().ToUpperInvariant().Contains("POWERWIN") && applicationTypeIndex == 1)
                //{
                //    return true;
                //}
                //else if (System.Reflection.Assembly.GetEntryAssembly().ToString().ToUpperInvariant().Contains("I2S") && applicationTypeIndex == 2)
                //{
                //    return true;
                //}
                return false;
            }
            catch (Exception)
            {

                return false;
            }
        }

        private List<bool[]> GetAccessPermistionList(string keyCode)
        {
            List<bool[]> permissionBitArrayList = new List<bool[]>();
            try
            {
                 
                string chkalphanum = keyCode;
                int FeatureIDX = 0;
                string pkDateCode = chkalphanum.Substring(FeatureIDX, 3);
                FeatureIDX += 3;
                string FilenGeneralCode = chkalphanum.Substring(FeatureIDX, 5);
                FeatureIDX += 5;
                string ListReadoutsCode = chkalphanum.Substring(FeatureIDX, 5);
                FeatureIDX += 5;
                string ListProgrammingCode = chkalphanum.Substring(FeatureIDX, 5);
                FeatureIDX += 5;
                string ListDebugingCode = chkalphanum.Substring(FeatureIDX, 5);
                FeatureIDX += 5;
                string ListActionCode = chkalphanum.Substring(FeatureIDX, 3);
                List<bool[]> menuitemList = new List<bool[]>();
                menuitemList.Add(Convert.ToString(Convert.ToInt32(FilenGeneralCode, 16), 2).PadLeft(20, '0').Select(c => c == '1').ToArray());
                menuitemList.Add(Convert.ToString(Convert.ToInt32(ListReadoutsCode, 16), 2).PadLeft(20, '0').Select(c => c == '1').ToArray());
                menuitemList.Add(Convert.ToString(Convert.ToInt32(ListProgrammingCode, 16), 2).PadLeft(20, '0').Select(c => c == '1').ToArray());
                menuitemList.Add(Convert.ToString(Convert.ToInt32(ListDebugingCode, 16), 2).PadLeft(20, '0').Select(c => c == '1').ToArray());
                menuitemList.Add(Convert.ToString(Convert.ToInt32(ListActionCode, 16), 2).PadLeft(20, '0').Select(c => c == '1').ToArray());
                foreach (bool[] itemlist in menuitemList)
                {
                    Array.Reverse(itemlist, 0, itemlist.Length);
                    permissionBitArrayList.Add(itemlist);
                }
                return permissionBitArrayList;
            }
            catch (Exception)
            {
                return null;
            }
        }

        //public bool SetRegistryKeyPermission()
        //{
        //    try
        //    {

        //        System.Security.AccessControl.RegistrySecurity rs = new RegistrySecurity(); // it is right string for this code
        //        string currentUserStr = Environment.UserDomainName + "\\" + Environment.UserName;
        //        rs.AddAccessRule(new RegistryAccessRule(currentUserStr, RegistryRights.WriteKey | RegistryRights.ReadKey | RegistryRights.Delete | RegistryRights.FullControl, AccessControlType.Allow));
        //        return true;
        //    }
        //    catch (Exception)
        //    {

        //        return false;
        //    }
        //}
        // public bool GetRegistryKeyPermission()
        // {
        //     try
        //     {
        //         System.Security.AccessControl.RegistrySecurity rs = new RegistrySecurity(); // it is right string for this code
        //         string currentUserStr = Environment.UserDomainName + "\\" + Environment.UserName;
        //         rs.AddAccessRule(new RegistryAccessRule(currentUserStr, RegistryRights.WriteKey | RegistryRights.ReadKey | RegistryRights.Delete | RegistryRights.FullControl, AccessControlType.Allow));
        //         return true;
        //     }
        //     catch (Exception)
        //     {

        //         return false;
        //     }
        // }

    }
}
