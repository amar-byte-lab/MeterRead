///****************************************************************************
//'*
//'*  Projet       : DLMS With LTCT
//'*
//'*  Component    : MMP
//'*
//'*  Module       : Main Form
//'*
//'*  Environment  : Visual Studio 2008 - C#.net
//'*
//'*------+----------+------------------------------------------------------------
//'*Vers |   Date    |    Programmer and Comments
//'*------+----------+------------------------------------------------------------
//'* 0.01 | 10/08/13 | Bal Govind Gupta : creation.
//'*------+----------+------------------------------------------------------------
//'*      |          | XXXXX: Change Details
//'******************************************************************************/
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
using System.Diagnostics;
using System.Xml;
using System.Xml.XPath;
using SerialCommunication;
using ApplicationInterface;
using System.Text.RegularExpressions;
using System.Management;
using App_1Phase;
using LicenseKeyGenerator;
using SystemSecurityLibrary;
namespace APP_1PhaseNonDLMS
{
    public partial class frmIECMain : Form
    {
        AESEncryption objaes = new AESEncryption();
        StandardDateTime objdt = new StandardDateTime();
        MyCrypro objCrypto = new MyCrypro();
        IECSerialComm objscom = new IECSerialComm();
        string userID = string.Empty;
        string userPassword = string.Empty;

        #region Declaration
        string objAccessPassword = string.Empty;
        string objAccessUSer = string.Empty;
        string commandResponse = string.Empty;
        byte[] HDLCCommand = new byte[200];
        byte[] MODEMCommand = new byte[20];

        AppSettings objappSettings = new AppSettings();
        #endregion

        public frmIECMain(string userMode, string userPwd)
        {
            userID = userMode;
            userPassword = userPwd;
            InitializeComponent();
            tssMainsMsg.Text = "cdfhg";
            InitMainForm();
        }

        public frmIECMain()
        {

            InitializeComponent();



        }


        public void MainForm_UpdateMsg(object sender, UpdateEventArgs e)
        {
            if (e.isError) tssMainsMsg.ForeColor = Color.Red;
            else tssMainsMsg.ForeColor = Color.Green;
            tssMainsMsg.Text = e.msg;
            Application.DoEvents();

        }


        private void UpdateMenuItemsOnDisconnect()
        {
            MainMenu_Programming.Enabled = false;
        }

        private void InitMainForm()
        {

            try
            {

                int width, height;
                width = System.Windows.Forms.SystemInformation.PrimaryMonitorSize.Width;
                height = System.Windows.Forms.SystemInformation.PrimaryMonitorSize.Height;
                Image img1;
                string filePath = AppDomain.CurrentDomain.BaseDirectory + @"Image\BackgroundLogo.bmp";
                if (File.Exists(filePath))
                {
                    img1 = new Bitmap(filePath, true);
                    img1 = resizeImage(img1, this.Size);
                    this.BackgroundImage = img1;
                }

            }
            catch (Exception)
            {
                return;
            }
        }
        private static Image resizeImage(Image imgToResize, Size size)
        {
            int sourceWidth = imgToResize.Width;
            int sourceHeight = imgToResize.Height;

            float nPercent = 0;
            float nPercentW = 0;
            float nPercentH = 0;

            nPercentW = ((float)size.Width / (float)sourceWidth);
            nPercentH = ((float)size.Height / (float)sourceHeight);

            if (nPercentH < nPercentW)
                nPercent = nPercentH;
            else
                nPercent = nPercentW;

            int destWidth = (int)(sourceWidth * nPercent);
            int destHeight = (int)(sourceHeight * nPercent);

            Bitmap b = new Bitmap(destWidth, destHeight);
            Graphics g = Graphics.FromImage((Image)b);
            //g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            g.DrawImage(imgToResize, 0, 0, destWidth, destHeight);
            g.Dispose();

            return (Image)b;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        private void DLMSMain_Load(object sender, EventArgs e)
        {
            try
            {
                LayerInterface objLI = new LayerInterface();
                objappSettings.SetScaleXMLPath(AppDomain.CurrentDomain.BaseDirectory + "Configuration");
                tssMainsMsg.Text = "";
                this.Text = SystemInfo.GetCurrentProductName();// +Utilities.ApplicationInformation.ProductVersion();
                objappSettings.SetScaleXMLPath(AppDomain.CurrentDomain.BaseDirectory + "Configuration");
                lblVersionmsg.Text = SystemInfo.GetCurrentProductName() + " [" + objLI.GetSelectedMeterType() + "] Ver. " + SystemInfo.ProductVersion();
                tssProductDetails.Text = SystemInfo.GetCurrentProductName() + "-IEC Ver. " + SystemInfo.ProductVersion() + "   |   Built On :" + SystemInfo.GetLastBuildDate();
                tssMainsMsg.Width = statusStrip1.Width - (tssProductDetails.Width + tssAssociation.Width + 50);
                SetDLMSPTAccessPermission();

            }
            catch (Exception)
            {

            }
        }

        private void SetDLMSPTAccessPermission()
        {
            try
            {
                ToolStripButton[] ts = new ToolStripButton[] { toolStripShowAll, tsIconConfig, tsIconTOUConfig, sct_Association };
                ToolStripSeparator[] tc = new ToolStripSeparator[] { toolStripSeparator1, toolStripSeparator2, toolStripSeparator3, toolStripSeparator4 };
                if (userID == "PTAdmin" && userPassword == "Cabcon") { if (!objCrypto.IsDomainAutherizedUser()) { tsm_Settings_getProductKey.Visible = false; } return; }
                else tsm_Settings_getProductKey.Visible = false;
                
                KeyGenerator objgenKey = new KeyGenerator();
                LicenseFileEntity objlicEnty = objgenKey.IsRegisteredApplication();
                if (objlicEnty.FileError != null)
                {

                    MessageBox.Show("Invalid Product Key !" + "\n" + objlicEnty.FileError, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.Exit();
                }

                 
                List<bool[]> permissionBitArrayList = objlicEnty.AccessPermissionList;
                if (permissionBitArrayList == null)
                {
                    MessageBox.Show("Access Permission Not Granted!, Re-Registration May Required!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.Exit();
                }
                

                List<ToolStripItemCollection> menuList = new List<ToolStripItemCollection>();
                menuList.Add(MainMenu_File.DropDownItems);
                menuList.Add(MainMenu_Readouts.DropDownItems);
                menuList.Add(MainMenu_Programming.DropDownItems);
                menuList.Add(MainMenu_DataDebug.DropDownItems);
                

                List<ToolStripItem> mainMenuList = new List<ToolStripItem>();
                mainMenuList.Add(MainMenu_File);
                mainMenuList.Add(MainMenu_Readouts);
                mainMenuList.Add(MainMenu_Programming);
                mainMenuList.Add(MainMenu_DataDebug);
               

                int menulistIndex = 0;
                int menuitemIndex = 0;
                foreach (ToolStripItemCollection menuItemList in menuList)
                {
                    menuitemIndex = 0;
                    bool[] permissionList = permissionBitArrayList[menulistIndex];
                    foreach (ToolStripItem menuitem in menuItemList)
                    {
                        menuitem.Enabled = permissionList[menuitemIndex];
                        menuitem.Visible = permissionList[menuitemIndex];
                        if (menuitem.Name != "tsm_File_Exit") menuitemIndex++;
                    }
                    switch (menulistIndex)
                    {
                        case (int)StaticConstantsCommon.ToolMainMenuList.File:
                            toolStripSeparator10.Visible = permissionList[menuitemIndex];
                            sct_Association.Visible = permissionList[menuitemIndex];
                            toolStripSeparator10.Visible = permissionList[menuitemIndex];
                            menuitemIndex++;
                            tsm_Settings_UserMgt.Visible = permissionList[menuitemIndex];
                            menuitemIndex++;
                            MainMenu_ABCDecryptions.Visible = permissionList[menuitemIndex];
                            break;
                        case (int)StaticConstantsCommon.ToolMainMenuList.Readouts:
                            menuitemIndex = 0;
                            do
                            {
                                ts[menuitemIndex].Visible = permissionList[menuitemIndex];
                                tc[menuitemIndex].Visible = permissionList[menuitemIndex];
                            } while (menuitemIndex++ < 0);
                            break;
                        case (int)StaticConstantsCommon.ToolMainMenuList.Programming:
                            menuitemIndex = 0;
                            do
                            {
                                ts[menuitemIndex + 1].Visible = permissionList[menuitemIndex];
                                tc[menuitemIndex + 1].Visible = permissionList[menuitemIndex];
                            } while (menuitemIndex++ < 1);
                            break;
                    }
                    if (permissionList.All(x => x == false))
                    {
                        mainMenuList[menulistIndex].Enabled = false;
                        mainMenuList[menulistIndex].Visible = false;
                    }

                    menulistIndex++;
                }
                

            }
            catch (Exception)
            {
                MessageBox.Show("Product Re-Registration Required!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.Exit();
            }


        }

     
        private void tsm_rdout_allReadouts_Click(object sender, EventArgs e)
        {
            frmReadoutAll objGeneralRead = new frmReadoutAll();
            objGeneralRead.UpdateMsg += new frmReadoutAll.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objGeneralRead.ShowDialog();
        }

        private void tsIconAssociation_Click(object sender, EventArgs e)
        {
            Association objAssociation = new Association();
            objAssociation.ShowDialog();
        }

        private void frmIECMain_Activated(object sender, EventArgs e)
        {
            tssAssociation.Text = objappSettings.GetPortName() + ", " + objappSettings.GetBaudRate() + ", " + objappSettings.GetDatabits() + ", " + objappSettings.GetParity() + ", " + objappSettings.GetStopBits() + " | SignOn @ " + objappSettings.GetSignonBaudRate();
           tssAssociation.Text = "Association : " + tssAssociation.Text;  
        }

        private void tsIconTOUConfig_Click(object sender, EventArgs e)
        {
            frmTOUDisplay objtou = new frmTOUDisplay("");
            objtou.UpdateMsg += new frmTOUDisplay.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objtou.ShowDialog();
            
        }

        private void tsIconConfig_Click(object sender, EventArgs e)
        {
            frmConfigurationDetails objcfg = new frmConfigurationDetails("");
            objcfg.UpdateMsg += new frmConfigurationDetails.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objcfg.ShowDialog();
        }

        private void tsm_Prog_configuration_Click(object sender, EventArgs e)
        {
            frmConfigurationDetails objcfg = new frmConfigurationDetails("");
            objcfg.UpdateMsg += new frmConfigurationDetails.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objcfg.ShowDialog();
        }

        private void tsm_Prog_MagnetCalibration_Click(object sender, EventArgs e)
        {
            frmMeterWriteCommands objcfg = new frmMeterWriteCommands();
            objcfg.UpdateMsg += new frmMeterWriteCommands.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objcfg.ShowDialog();
        }

        private void meterReadoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReadoutAll objGeneralRead = new frmReadoutAll();
            objGeneralRead.UpdateMsg += new frmReadoutAll.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objGeneralRead.ShowDialog();
        }

        private void toolStripShowAll_Click(object sender, EventArgs e)
        {
            frmReadoutAll objGeneralRead = new frmReadoutAll();
            objGeneralRead.UpdateMsg += new frmReadoutAll.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objGeneralRead.ShowDialog();
        }

        private void tsm_Init_ReadMeterBuffer_Click(object sender, EventArgs e)
        {
            frmReadMeterBuffer objGeneralRead = new frmReadMeterBuffer();
            objGeneralRead.UpdateMsg += new frmReadMeterBuffer.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objGeneralRead.ShowDialog();
            
        }

        private void tsm_Init_readCalibrationStruct_Click(object sender, EventArgs e)
        {
            frmReadCalibrationData objGeneralRead = new frmReadCalibrationData();
            objGeneralRead.UpdateMsg += new frmReadCalibrationData.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objGeneralRead.ShowDialog();
            
        }

        private void tsm_init_EnergyRegister_Click(object sender, EventArgs e)
        {
            frmEnergyRegister objGeneralRead = new frmEnergyRegister();
            objGeneralRead.UpdateMsg += new frmEnergyRegister.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objGeneralRead.ShowDialog();
        }

        private void tsm_Init_readStatusFlag_Click(object sender, EventArgs e)
        {
            frmReadStatus objReadstatus = new frmReadStatus();
            objReadstatus.UpdateMsg += new frmReadStatus.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objReadstatus.ShowDialog();
        }

        private void tsm_init_ReadFraudStatus_Click(object sender, EventArgs e)
        {
            frmFraudStrcture objFraudstatus = new frmFraudStrcture();
            objFraudstatus.UpdateMsg += new frmFraudStrcture.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objFraudstatus.ShowDialog();
        }

        private void tsm_init_ReadDataStructure_Click(object sender, EventArgs e)
        {
            frmReadDataStructure objdatastucture = new frmReadDataStructure();
            objdatastucture.UpdateMsg += new frmReadDataStructure.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objdatastucture.ShowDialog();
        }

        private void tsm_init_AccuracyCheck_Click(object sender, EventArgs e)
        {
            frmAccuracyCheck objaccCheck = new frmAccuracyCheck();
            objaccCheck.UpdateMsg += new frmAccuracyCheck.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objaccCheck.ShowDialog();
        }

        private void tsm_Prog_TOUConfiguration_Click(object sender, EventArgs e)
        {
            frmTOUDisplay objtou = new frmTOUDisplay("");
            objtou.UpdateMsg += new frmTOUDisplay.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objtou.ShowDialog();
        }

        private void meterRTCForcingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMeterRTCForcing objforceRTC = new frmMeterRTCForcing();
            objforceRTC.UpdateMsg += new frmMeterRTCForcing.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objforceRTC.ShowDialog();
            
        }

        private void digitDecriptionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmABCDecryption objabcEncryption = new frmABCDecryption();
             objabcEncryption.ShowDialog();
            
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.AboutDLMSPT objabout = new App_1Phase.AboutDLMSPT();
            objabout.ShowDialog();
        }

        private void contentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Help.ShowHelp(this, AppDomain.CurrentDomain.BaseDirectory + "\\Configuration\\DLMS_Power_Tool.chm");
            }
            catch (Exception)
            {
                MessageBox.Show("Unable To open Help File !", "BCS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void registerProductToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            App_1Phase.RegisterProduct objpk = new App_1Phase.RegisterProduct();
            objpk.ShowDialog();
        }

        private void tsm_Settings_serialPort_Click(object sender, EventArgs e)
        {
            SerialSettings objSerialSettings = new SerialSettings();
            objSerialSettings.ShowDialog();
        }

        private void tsm_Settings_dLMSAssociation_Click(object sender, EventArgs e)
        {
            Association objchannelAss = new Association();
            objchannelAss.ShowDialog();
        }

        private void tsm_Settings_getProductKey_Click(object sender, EventArgs e)
        {
            App_1Phase.frmGenerateProductKey objmfgAdmin = new App_1Phase.frmGenerateProductKey();
            objmfgAdmin.ShowDialog();
        }

        private void tsm_New_configurationFile_Click(object sender, EventArgs e)
        {
            frmConfigurationDetails objcfg = new frmConfigurationDetails("NEW");
            objcfg.UpdateMsg += new frmConfigurationDetails.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objcfg.ShowDialog();
        }

        private void tsm_New_TOUFile_Click(object sender, EventArgs e)
        {
            frmTOUDisplay objtou = new frmTOUDisplay("NEW");
            objtou.UpdateMsg += new frmTOUDisplay.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objtou.ShowDialog();
        }

        private void tsm_openconfigurationFile_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialog1.Filter = "Configuration Files (*.cfg)|*.CFG";
                openFileDialog1.Title = "Select Configuration File";
                openFileDialog1.FileName = "";
                string fileName = "";
                if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                fileName = openFileDialog1.FileName;
                if (!File.Exists(fileName))
                {
                    MessageBox.Show("Invalid File Selected, File Not Exist!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                frmConfigurationDetails objconfiguration = new frmConfigurationDetails(fileName);
                objconfiguration.UpdateMsg += new frmConfigurationDetails.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objconfiguration.ShowDialog();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsm_openTOUFile_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialog1.Filter = "TOU Configuration Files (*.tou)|*.TOU";
                openFileDialog1.Title = "Select TOU Configuration File";
                openFileDialog1.FileName = "";
                string fileName = "";
                if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                fileName = openFileDialog1.FileName;
                if (!File.Exists(fileName))
                {
                    MessageBox.Show("Invalid File Selected, File Not Exist!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                frmTOUDisplay objtouconfiguration = new frmTOUDisplay(fileName);
                objtouconfiguration.UpdateMsg += new frmTOUDisplay.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objtouconfiguration.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected TOU Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void exportCSVFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmExportCSV objexpcsv = new frmExportCSV();
            objexpcsv.UpdateMsg += new frmExportCSV.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objexpcsv.ShowDialog();
        }

        private void tsm_ImportconfigutationFile_Click(object sender, EventArgs e)
        {
            try
            {
                tssMainsMsg.Text = "";
                openFileDialog1.Filter = "Configuration Files (*.csv)|*.CSV";
                openFileDialog1.Title = "Select Configuration File";
                openFileDialog1.FileName = "";
                string fileName = "";
                if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                fileName = openFileDialog1.FileName;
                if (!File.Exists(fileName))
                {
                    MessageBox.Show("Invalid File Selected, File Not Exist!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string strFileData = DLMSDataStracture.ReadUserFileData(fileName);               
                if (strFileData.IndexOf("E150-IEC") < 0)
                {
                    MessageBox.Show("Invalid File Selected! Please Select Valid *.CSV File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                string[] csvFileData = strFileData.Split('\n');
                int displayCount = 0;
                string tempCommadStruct = "";
                string cfgData = "";
                string touData = "";
                string labelName = "";               
                foreach (string item in csvFileData)
                {
                    if (item.Contains("SOFTWARE ")) break;
                     string[] paraValue = item.Split(',');
                     if (paraValue.Length >= 3)
                     {

                         if (paraValue[2].Contains("TOU") || paraValue[2].Contains("Table"))
                         {
                             touData +="(" + paraValue[1] + ")";
                             continue;
                         }
                         int addressValue = Convert.ToInt32(paraValue[0].Substring(2),16);
                         if (paraValue[2].Contains("Push") || paraValue[2].Contains("Scroll") || paraValue[2].Contains("Readout")) displayCount++;
                         else displayCount = 0;
                         if (displayCount <= 1) { tempCommadStruct = ""; labelName = (LookupTable.commAddressTable[LookupTable.getHeaderOnAddressTableIndex(addressValue)].m_Header); }
                         string commandValue =  paraValue[1];
                         tempCommadStruct += commandValue;
                         if (displayCount == 0 || displayCount == 4) { displayCount = 0; cfgData += labelName + tempCommadStruct + labelName.Replace("<", "</") + "\r\n"; }
                         
                     }
                }

                string configData = "";
                string configTouData = "";
                configData = "<Info>NV Map Code = IECE150-11</Info>" + "\r\n" + cfgData + "</END>";
                    configTouData = "1P-IEC" +  touData;
                
                string strFileName = Application.StartupPath + "\\" + "1P_IEC_temp.cfg";
                if (!DLMSDataStracture.WriteUserFileData(strFileName, configData))
                {
                    MessageBox.Show("Unable To Import Selected CSV File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                strFileName = Application.StartupPath + @"\1P_IEC_temp.tou";
                if (!DLMSDataStracture.WriteUserFileData(strFileName, configTouData))
                {
                    MessageBox.Show("Unable To Import Selected CSV File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                tssMainsMsg.Text = "*.CSV File Imported Successfully";


            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void compareCSVFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmCompareCSV objconcsv = new App_1Phase.frmCompareCSV(0);
            objconcsv.ShowDialog();
        }

        private void compareTOUFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmCompareCSV objconcsv = new App_1Phase.frmCompareCSV(1);
            objconcsv.ShowDialog();
        }

        private void compareCFGFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmCompareCSV objconcsv = new App_1Phase.frmCompareCSV(2);
            objconcsv.ShowDialog();
        }

        private void compareOtherFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmCompareCSV objconcsv = new App_1Phase.frmCompareCSV(9);
            objconcsv.ShowDialog();
        }

        private void meterCalibrationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMeterCalibration objexpcsv = new frmMeterCalibration();
            objexpcsv.UpdateMsg += new frmMeterCalibration.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objexpcsv.ShowDialog();
        }

        private void tsm_Init_readMemoryLocation_Click(object sender, EventArgs e)
        {
            frmReadEEPROM objreadEEPROM = new frmReadEEPROM();
            objreadEEPROM.UpdateMsg += new frmReadEEPROM.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objreadEEPROM.ShowDialog();
        }

        private void tsm_File_uploadReadoutFile_Click(object sender, EventArgs e)
        {
            try
            {
                frmReadoutAll objreadall = new frmReadoutAll();
                //openFileDialog1.Filter = "Readout File (*.xml)|*.XML";
                //openFileDialog1.Title = "Select Readout File";
                //openFileDialog1.FileName = "";
                //string fileName = "";
                //if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                //fileName = openFileDialog1.FileName;
                //if (!File.Exists(fileName))
                //{
                //    MessageBox.Show("Invalid File Selected, File Not Exist!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //    return;
                //}
                objreadall.lblUpload_Click(this,e);
            }
            catch (Exception ex)
            {
                
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            SerialSettings objSerialSettings = new SerialSettings();
            objSerialSettings.ShowDialog();
        }

        private void toolStripExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void digitDecriptionType2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmABCDecryption1 objabcEncryption = new frmABCDecryption1();
            objabcEncryption.ShowDialog();
        }

        private void writeCSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmWriteCSV objwcsv = new frmWriteCSV();
            objwcsv.UpdateMsg += new frmWriteCSV.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objwcsv.ShowDialog();
        }

        private void readoutsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            APP_1PhaseNonDLMS.IrDA.frmIrDAReadouts objirdaReadouts = new APP_1PhaseNonDLMS.IrDA.frmIrDAReadouts();
            objirdaReadouts.ShowDialog();
        }
             
        
    }

       
}
