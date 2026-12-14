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
//'* 1.00 | 10/08/13 | Bal Govind Gupta : creation.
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
using DLMSLIB;
using Utilities;
using System.Data.OleDb;
using LicenseKeyGenerator;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using SerialCommunication;
using ApplicationInterface;
using App_1Phase;
using APP_3Phase_NonSmartMeter;
using SystemSecurityLibrary;
namespace APP_3Phase
{

    public partial class DLMSMain : Form
    {
        AESEncryption objaes = new AESEncryption();
        StandardDateTime objdt = new StandardDateTime();
        MyCrypro objCrypto = new MyCrypro();

        string commandResponse = string.Empty;
        byte[] HDLCCommand = new byte[200];
        byte[] MODEMCommand = new byte[20];
        AppSettings objappSettings = new AppSettings();         
        string userID = string.Empty;
        string userPassword = string.Empty;
        public DLMSMain(string userMode, string userPwd)
        {
            userID = userMode;
            userPassword = userPwd;
            InitializeComponent();
            tssMainsMsg.Text = "cdfhg";
            InitMainForm();
        }

        public DLMSMain()
        {
            InitializeComponent();
          //  InitMainForm();
        }
       
        public void MainForm_UpdateMsg(object sender, UpdateEventArgs e)
        {
            if (e.isError) tssMainsMsg.ForeColor = Color.Red;
            else tssMainsMsg.ForeColor = Color.Green;
            tssMainsMsg.Text = e.msg;
            Application.DoEvents();

        }       
      

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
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
                tssProductDetails.Text = SystemInfo.GetCurrentProductName() + " Ver. " + SystemInfo.ProductVersion() + "   |   Built On :" + SystemInfo.GetLastBuildDate();
                tssMainsMsg.Width = statusStrip1.Width - (tssProductDetails.Width + tssAssociation.Width + 50);
                SetDLMSPTAccessPermission();
                //--------------------Always open the default setting window on login------------------------
                Application.DoEvents();
                Application.DoEvents();
                App_1Phase.Others.frmSystemSettings objsysSettings = new App_1Phase.Others.frmSystemSettings();
               // objsysSettings.ShowDialog();
                Application.DoEvents();
            }
            catch (Exception)
            {

            }
        }

        private void SetDLMSPTAccessPermission()
        {
            try
            {
                ToolStripButton[] ts = new ToolStripButton[] { toolStripShowAll, sct_InstantReadout, sct_BillingReadout, tsIconTamper, sct_LoadSurveyReadout, tsIconConfig, tsicoTOU,tsicoRTC, tsFWUpload, toolStripButton2, sct_Association, tsFWUpload };
                ToolStripSeparator[] tc = new ToolStripSeparator[] { toolStripSeparator1, toolStripSeparator2, toolStripSeparator3, toolStripSeparator4, toolStripSeparator5, toolStripSeparator6, toolStripSeparator7, toolStripSeparator8, toolStripSeparator9, toolStripSeparator10 };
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
                menuList.Add(MainMenu_Actions.DropDownItems);

                List<ToolStripItem> mainMenuList = new List<ToolStripItem>();
                mainMenuList.Add(MainMenu_File);
                mainMenuList.Add(MainMenu_Readouts);
                mainMenuList.Add(MainMenu_Programming);
                mainMenuList.Add(MainMenu_DataDebug);
                mainMenuList.Add(MainMenu_Actions);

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
                            tsm_Settings_dLMSAssociation.Visible = permissionList[menuitemIndex];
                            sct_Association.Visible = permissionList[menuitemIndex];
                            toolStripSeparator10.Visible = permissionList[menuitemIndex];
                            menuitemIndex++;
                            tsm_Settings_UserMgt.Visible = permissionList[menuitemIndex];
                            menuitemIndex++;
                            menuitemIndex++;
                            tsm_IrDA.Visible = permissionList[menuitemIndex];
                            break;
                        case (int)StaticConstantsCommon.ToolMainMenuList.Readouts:
                            menuitemIndex = 0;
                            do
                            {
                                ts[menuitemIndex].Visible = permissionList[menuitemIndex];
                                tc[menuitemIndex].Visible = permissionList[menuitemIndex];
                            } while (menuitemIndex++ < 4);
                            break;
                        case (int)StaticConstantsCommon.ToolMainMenuList.Programming:
                            menuitemIndex = 0;
                            do
                            {
                                ts[menuitemIndex + 5].Visible = permissionList[menuitemIndex];
                                tc[menuitemIndex + 5].Visible = permissionList[menuitemIndex];
                            } while (menuitemIndex++ < 2);
                            break;
                        case (int)StaticConstantsCommon.ToolMainMenuList.Actions:
                            menuitemIndex = 0;
                            do
                            {
                               menuList[(int)StaticConstantsCommon.ToolMainMenuList.Actions][menuitemIndex].Visible = /*(objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH) ? false :*/ permissionList[menuitemIndex];
                               ts[menuitemIndex + 8].Visible =/*(objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH) ? false : */permissionList[menuitemIndex];
                               tc[menuitemIndex + 8].Visible = /*(objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH) ? false :*/ permissionList[menuitemIndex];
                            } while (menuitemIndex++ < 1);


                            break;

                    }
                    if (permissionList.All(x => x == false))
                    {
                        mainMenuList[menulistIndex].Enabled = false;
                        mainMenuList[menulistIndex].Visible = false;
                    }
                    //if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH) MainMenu_Actions.Visible = false;//--Smart meter Specefic
                    menulistIndex++;
                }
                

            }
            catch (Exception)
            {
                MessageBox.Show("Product Re-Registration Required!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.Exit();
            }


        }
 
        private void InitMainForm()
        {
             
            try
            {
               
                int width, height;               
                width = System.Windows.Forms.SystemInformation.PrimaryMonitorSize.Width;
                height = System.Windows.Forms.SystemInformation.PrimaryMonitorSize.Height;
                Image img1;
                string filePath = AppDomain.CurrentDomain.BaseDirectory + @"Image\Logo.png";
                if (File.Exists(filePath))
                {
                    img1 = new Bitmap(filePath, true);
                    img1 = resizeImage(img1, this.Size);
                  panel1.BackgroundImage = img1;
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

        private void serialPortSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //SerialSettings objSerialSettings = new SerialSettings();
            //objSerialSettings.ShowDialog();
            App_1Phase.Others.frmSystemSettings objsysSettings = new App_1Phase.Others.frmSystemSettings();
            objsysSettings.ShowDialog();

        }
 
        private void interfaceClassToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            DLMSInterfaceClass objDLMSInterfaceClass = new DLMSInterfaceClass();
            objDLMSInterfaceClass.ShowDialog();
            
        }
                 
        private void AssocSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
             
            Association objAssociation = new Association();
            objAssociation.ShowDialog();
            
            string path = SerialPortSettings.Default.ReadOut;//openFileDialog1.FileName;
            if (System.IO.File.Exists(path) == false)
            {
                MessageBox.Show("Please specify Readout File in association settings.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
            else
            {
                tsm_InstantReadout.Text = System.IO.Path.GetFileNameWithoutExtension(path) + " - Readout";
            }
        }

        private void DLMSMain_Activated(object sender, EventArgs e)
        {

            tssAssociation.Text = objappSettings.GetPortName() + ", " + objappSettings.GetBaudRate();
            string ClientSAP = Convert.ToInt32(objappSettings.GetClientSAP(), 10).ToString("X");

            if (ClientSAP == "10")
                tssAssociation.Text += ", " + " PC ";
            else if (ClientSAP == "20")
                tssAssociation.Text += ", " + " MR ";
            else if (ClientSAP == "30")
                tssAssociation.Text += ", " + " US ";
            else if (ClientSAP == "40" || ClientSAP == "7E")
                tssAssociation.Text += ", " + " FS ";
            else if (ClientSAP == "50")
                tssAssociation.Text += ", " + " FU ";

            tssAssociation.Text ="Association :" + tssAssociation.Text;            
        }
       

        private void scalarUnitsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLoadSwitchProfileDataReadout objdp = new frmLoadSwitchProfileDataReadout();
            objdp.UpdateMsg += new App_1Phase.frmLoadSwitchProfileDataReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objdp.ShowDialog(); 
           
        }
        
        private void hostResetsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HostControllerReset objHostreset = new HostControllerReset();
            objHostreset.ShowDialog();
        }
        
        private void DailyLogProfileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDailyProfileDataReadoutLog objdp = new frmDailyProfileDataReadoutLog();
            objdp.UpdateMsg += new APP_3Phase.frmDailyProfileDataReadoutLog.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objdp.ShowDialog();
           
        }
     
        private void serialPortSettingsToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            SerialSettings objSerialSettings = new SerialSettings();
            objSerialSettings.ShowDialog();
        }
 
        private void DLMSMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void captureObjectsToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void dLMSAssociationChannelToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Association objchannelAss = new Association();
            objchannelAss.ShowDialog();
        }
 

        private void meterRTCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMeterRTC objrtc = new APP_3Phase.frmMeterRTC();
            objrtc.UpdateMsg += new APP_3Phase.frmMeterRTC.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objrtc.ShowDialog();
        }

        private void tsm_InstantReadout_Click(object sender, EventArgs e)
        {

            frmInstantaneousDataReadout objinstrd = new APP_3Phase.frmInstantaneousDataReadout();
            objinstrd.UpdateMsg += new APP_3Phase.frmInstantaneousDataReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objinstrd.ShowDialog();
        }

        private void sct_InstantReadout_Click(object sender, EventArgs e)
        {
            frmInstantaneousDataReadout objinstrd = new APP_3Phase.frmInstantaneousDataReadout();
            objinstrd.UpdateMsg += new APP_3Phase.frmInstantaneousDataReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objinstrd.ShowDialog();
        }

        private void tsm_BillingReadout_Click(object sender, EventArgs e)
        {
            frmBillingDataReadout objinstrd = new APP_3Phase.frmBillingDataReadout();
            objinstrd.UpdateMsg += new APP_3Phase.frmBillingDataReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objinstrd.ShowDialog();
        }

        private void sct_BillingReadout_Click(object sender, EventArgs e)
        {
            frmBillingDataReadout objinstrd = new APP_3Phase.frmBillingDataReadout();
            objinstrd.UpdateMsg += new APP_3Phase.frmBillingDataReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objinstrd.ShowDialog();
        }
 

        private void tsm_TamperDataReadout_Click(object sender, EventArgs e)
        {
            frmTamperDataReadout objinstrd = new APP_3Phase.frmTamperDataReadout();
            objinstrd.UpdateMsg += new APP_3Phase.frmTamperDataReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objinstrd.ShowDialog();
        }

        private void tsm_LoadSurveyDataReadout_Click(object sender, EventArgs e)
        {
            frmLoadSurveyDataReadout objinstrd = new APP_3Phase.frmLoadSurveyDataReadout();
            objinstrd.UpdateMsg += new APP_3Phase.frmLoadSurveyDataReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objinstrd.ShowDialog();
        }

       

        private void tsm_Prog_MeterRTC_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
            {
                App_1Phase.frmMeterRTC objrtc = new App_1Phase.frmMeterRTC();
                objrtc.UpdateMsg += new App_1Phase.frmMeterRTC.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objrtc.ShowDialog();
            }
            else
            {
                //------Week Day FF
                frmMeterRTC objrtc = new frmMeterRTC();
                objrtc.UpdateMsg += new frmMeterRTC.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objrtc.ShowDialog();
            }
        }

        private void tsm_Prog_MeterSerialNumber_Click(object sender, EventArgs e)
        {
            frmMeterID objMeterid = new frmMeterID();
            objMeterid.UpdateMsg += new frmMeterID.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objMeterid.ShowDialog();
        }

        private void tsm_Prog_BaudRate_Click(object sender, EventArgs e)
        {
            frmBaudRate objMeterid = new frmBaudRate();
            objMeterid.UpdateMsg += new frmBaudRate.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objMeterid.ShowDialog();
        }
        private void tsm_Prog_MeterPassword_Click(object sender, EventArgs e)
        {
            frmMeterPassword objMeterid = new frmMeterPassword();
            objMeterid.UpdateMsg += new frmMeterPassword.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objMeterid.ShowDialog();
        }

        private void tsm_Prog_TamperConfiguration_Click(object sender, EventArgs e)
        {
            frmTamperConfiguration objMeterid = new frmTamperConfiguration();
            objMeterid.UpdateMsg += new frmTamperConfiguration.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objMeterid.ShowDialog();
        }

        private void tsm_Prog_TOUPriceSlab_Click(object sender, EventArgs e)
        {
            frmTOUPriceSlab objMeterid = new frmTOUPriceSlab();
            objMeterid.UpdateMsg += new frmTOUPriceSlab.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objMeterid.ShowDialog();
        }

        private void pCBAStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
           
        }

        private void tsm_prog_meterResets_Click(object sender, EventArgs e)
        {
            frmMeterResets objMeterid = new frmMeterResets(false);
            objMeterid.UpdateMsg += new frmMeterResets.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objMeterid.ShowDialog();
        }

        private void tsm_Prog_TOUConfiguration_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
            {
                APP_1Phase.frmTOUConfigurationSM objtouconfiguration = new APP_1Phase.frmTOUConfigurationSM("", "E450");
                objtouconfiguration.UpdateMsg += new APP_1Phase.frmTOUConfigurationSM.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objtouconfiguration.ShowDialog();
            }
            else
            {
                frmTOUConfiguration3PNonSmart objtouconfiguration = new frmTOUConfiguration3PNonSmart("");
                objtouconfiguration.UpdateMsg += new frmTOUConfiguration3PNonSmart.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objtouconfiguration.ShowDialog();
            }
        }

        private void tsm_Prog_CalibrationMethod_Click(object sender, EventArgs e)
        {
            frmCalibrationMethods objcalimethod = new frmCalibrationMethods();
            objcalimethod.UpdateMsg += new frmCalibrationMethods.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objcalimethod.ShowDialog(); 
        }

        private void tsm_Prog_MeterLock_Click(object sender, EventArgs e)
        {
            frmMeterLock objmtrlock = new frmMeterLock();
            objmtrlock.UpdateMsg += new frmMeterLock.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objmtrlock.ShowDialog(); 
        }

       
        private void tsm_Action_disconnectControl_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
            {
                MessageBox.Show("Feature Not Supported for the selected Meter !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            App_1Phase.FormActions.frmDisconnectControl objdissctl = new App_1Phase.FormActions.frmDisconnectControl();
            objdissctl.UpdateMsg += new App_1Phase.FormActions.frmDisconnectControl.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objdissctl.ShowDialog();
        }

        private void sct_DisconnectControl_Click(object sender, EventArgs e)
        {
            App_1Phase.FormActions.frmDisconnectControl objdissctl = new App_1Phase.FormActions.frmDisconnectControl();
            objdissctl.UpdateMsg += new App_1Phase.FormActions.frmDisconnectControl.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objdissctl.ShowDialog();
        }

        private void sct_PortSettings_Click(object sender, EventArgs e)
        {
            SerialSettings objSerialSettings = new SerialSettings();
            objSerialSettings.ShowDialog();
        }

        private void tsm_readAll_Click(object sender, EventArgs e)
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

        private void manualDataReadWriteToolStripMenuItem_Click(object sender, EventArgs e)
        { 
            frmReadoutCommand objmrwcmd = new frmReadoutCommand();
            objmrwcmd.UpdateMsg += new frmReadoutCommand.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objmrwcmd.ShowDialog();            
         
        }

        private void tsm_openconfigurationFile_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialog1.Filter = "Configuration Files (*.cfh)|*.CFH";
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
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
                {
                    frmConfiguration objconfiguration = new frmConfiguration(fileName);
                    objconfiguration.UpdateMsg += new frmConfiguration.UpdateMainMsgHandler(MainForm_UpdateMsg);
                    objconfiguration.ShowDialog();
                }
                else
                {
                    string strFileData = DLMSDataStracture.ReadUserFileData(fileName);
                    if (strFileData.Contains("E250S2-") && objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2)
                    {
                        MessageBox.Show("Non Compatible Meter Configuration File Selected!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    else if (strFileData.Contains("E250-") && objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.SAPPHIRE)
                    {
                        MessageBox.Show("Non Compatible Meter Configuration File Selected!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    
                    frmConfiguration3PNonSmart objmtrCfg = new APP_3Phase_NonSmartMeter.frmConfiguration3PNonSmart(fileName);
                    objmtrCfg.UpdateMsg += new APP_3Phase_NonSmartMeter.frmConfiguration3PNonSmart.UpdateMainMsgHandler(MainForm_UpdateMsg);
                    objmtrCfg.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void configurationFileToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
                {
                    frmConfiguration objmtrCfg = new APP_3Phase.frmConfiguration("NEW");
                    objmtrCfg.UpdateMsg += new APP_3Phase.frmConfiguration.UpdateMainMsgHandler(MainForm_UpdateMsg);
                    objmtrCfg.ShowDialog();
                }
                else
                {
                    frmConfiguration3PNonSmart objmtrCfg = new APP_3Phase_NonSmartMeter.frmConfiguration3PNonSmart("NEW");
                    objmtrCfg.UpdateMsg += new APP_3Phase_NonSmartMeter.frmConfiguration3PNonSmart.UpdateMainMsgHandler(MainForm_UpdateMsg);
                    objmtrCfg.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Create New Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsm_Prog_Configuration_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
            {
                frmConfiguration objmtrCfg = new APP_3Phase.frmConfiguration("");
                objmtrCfg.UpdateMsg += new APP_3Phase.frmConfiguration.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objmtrCfg.ShowDialog();
            }
            else
            {
                frmConfiguration3PNonSmart objmtrCfg = new APP_3Phase_NonSmartMeter.frmConfiguration3PNonSmart("");
                objmtrCfg.UpdateMsg += new APP_3Phase_NonSmartMeter.frmConfiguration3PNonSmart.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objmtrCfg.ShowDialog();
            }
        }

        private void tsm_NewTouFile_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
            {
                APP_1Phase.frmTOUConfigurationSM objtouconfiguration = new APP_1Phase.frmTOUConfigurationSM("NEW", "E450");
                objtouconfiguration.UpdateMsg += new APP_1Phase.frmTOUConfigurationSM.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objtouconfiguration.ShowDialog();
            }
            else
            {
                frmTOUConfiguration3PNonSmart objtouconfiguration = new frmTOUConfiguration3PNonSmart("NEW");
                objtouconfiguration.UpdateMsg += new frmTOUConfiguration3PNonSmart.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objtouconfiguration.ShowDialog();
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

                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
                {
                    APP_1Phase.frmTOUConfigurationSM objtouconfiguration = new APP_1Phase.frmTOUConfigurationSM(fileName,"E450");
                    objtouconfiguration.UpdateMsg += new APP_1Phase.frmTOUConfigurationSM.UpdateMainMsgHandler(MainForm_UpdateMsg);
                    objtouconfiguration.ShowDialog();
                }
                else
                {
                    frmTOUConfiguration3PNonSmart objtouconfiguration = new frmTOUConfiguration3PNonSmart(fileName);
                    objtouconfiguration.UpdateMsg += new frmTOUConfiguration3PNonSmart.UpdateMainMsgHandler(MainForm_UpdateMsg);
                    objtouconfiguration.ShowDialog();
                }

                //frmTOUConfiguration objtouconfiguration = new frmTOUConfiguration(fileName);
                //objtouconfiguration.UpdateMsg += new frmTOUConfiguration.UpdateMainMsgHandler(MainForm_UpdateMsg);
                //objtouconfiguration.ShowDialog();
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
                string meterTypeTag = "E450";
                if (objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH) meterTypeTag = "E250";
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
                string[] metermodel = strFileData.Split('\n');
                if (metermodel.Length <= 0)
                {
                    MessageBox.Show("Invalid File Selected, File Not Exist!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (metermodel[0].IndexOf(meterTypeTag) < 0)
                {
                    MessageBox.Show("Invalid File Selected! Please Select " + meterTypeTag + " Meter *.CSV File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                string configData = "";
                string configTouData = "";
                if (strFileData.IndexOf("</END>") >= 0)
                {
                    configData = strFileData.Substring(0, strFileData.IndexOf("</END>") + 6);
                    configTouData = strFileData.Substring(strFileData.IndexOf("</END>") + 7);
                }

                string strFileName = Application.StartupPath + @"\" + meterTypeTag + ".cfh";
                if (configData.Contains("E250S2")) strFileName = Application.StartupPath + @"\" + "E250S2" + ".cfh";
                if (!DLMSDataStracture.WriteUserFileData(strFileName, configData))
                {
                    MessageBox.Show("Unable To Import Selected CSV File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                strFileName = Application.StartupPath + @"\" + meterTypeTag + ".tou";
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

        private void sct_LoadSurveyReadout_Click(object sender, EventArgs e)
        {
            frmLoadSurveyDataReadout objinstrd = new APP_3Phase.frmLoadSurveyDataReadout();
            objinstrd.UpdateMsg += new APP_3Phase.frmLoadSurveyDataReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objinstrd.ShowDialog();
        }

        private void referenceVoltageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCTPT ctpt = new APP_3Phase.frmCTPT();
            ctpt.UpdateMsg += new APP_3Phase.frmCTPT.UpdateMainMsgHandler(MainForm_UpdateMsg);
            ctpt.ShowDialog();
        }

        
        private void fWUpgradeOTAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2)
            {
                APP_3Phase_NonSmartMeter.frmBootLoaded objOTAFWUpgrade = new APP_3Phase_NonSmartMeter.frmBootLoaded();
                objOTAFWUpgrade.UpdateMsg += new APP_3Phase_NonSmartMeter.frmBootLoaded.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objOTAFWUpgrade.ShowDialog();
            }
            else
            {
                App_1Phase.FormActions.frmimagetransfer objOTAFWUpgrade = new App_1Phase.FormActions.frmimagetransfer(false);
                objOTAFWUpgrade.UpdateMsg += new App_1Phase.FormActions.frmimagetransfer.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objOTAFWUpgrade.metertype = GlobalVariable.METERTYPE.E450;
                objOTAFWUpgrade.ShowDialog();
            }

            //App_1Phase.FormActions.frmimagetransfer objOTAFWUpgrade = new App_1Phase.FormActions.frmimagetransfer(false);
            //objOTAFWUpgrade.UpdateMsg += new App_1Phase.FormActions.frmimagetransfer.UpdateMainMsgHandler(MainForm_UpdateMsg);
            //objOTAFWUpgrade.ShowDialog();
        }
 

        private void sct_Close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void tsm_File_Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void compareCSVFileToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            App_1Phase.frmCompareCSV objconcsv = new App_1Phase.frmCompareCSV(0);
            objconcsv.ShowDialog();
        }

        private void compareTOUFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmCompareCSV objconcsv = new App_1Phase.frmCompareCSV(1);
            objconcsv.ShowDialog();
        }

        private void compareCFHFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmCompareCSV objconcsv = new App_1Phase.frmCompareCSV(3);
            objconcsv.ShowDialog();
        }

        private void compareOtherFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmCompareCSV objconcsv = new App_1Phase.frmCompareCSV(9);
            objconcsv.ShowDialog();
        }

        private void cPPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmPaymentMode objpayMode = new App_1Phase.frmPaymentMode();
            objpayMode.UpdateMsg += new App_1Phase.frmPaymentMode.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objpayMode.ShowDialog();
        }

        private void tsm_Prog_meterCalibration_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
            {
                FrmMeterCalibration objmcalibration = new FrmMeterCalibration();
                objmcalibration.UpdateMsg += new FrmMeterCalibration.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objmcalibration.ShowDialog();
            }
            else if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2)
            {
                FrmMeterCalibration_SapphireS2 objmcalibration = new FrmMeterCalibration_SapphireS2();
                objmcalibration.UpdateMsg += new FrmMeterCalibration_SapphireS2.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objmcalibration.ShowDialog();
            }
            else
            {
                FrmMeterCalibration3PDLMS objmcalibration = new FrmMeterCalibration3PDLMS();
                objmcalibration.UpdateMsg += new FrmMeterCalibration3PDLMS.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objmcalibration.ShowDialog();
            }
        }

        private void tsm_Instant_C_DataReadout_Click(object sender, EventArgs e)
        {
            frmInstantaneousDataReadout_C objinstrd = new APP_3Phase.frmInstantaneousDataReadout_C();
            objinstrd.UpdateMsg += new APP_3Phase.frmInstantaneousDataReadout_C.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objinstrd.ShowDialog();
        }

        private void tsm_Rd_tamperEventCodeReadout_Click(object sender, EventArgs e)
        {
            frmEventCode objeventc = new APP_3Phase.frmEventCode();
            objeventc.UpdateMsg += new APP_3Phase.frmEventCode.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objeventc.ShowDialog();
        }

        private void profileGenericDataReadoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReadProfileGeneric objpg = new frmReadProfileGeneric();
            objpg.UpdateMsg += new APP_3Phase.frmReadProfileGeneric.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objpg.ShowDialog(); 
        }        

        private void registerProductToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            App_1Phase.RegisterProduct objpk = new App_1Phase.RegisterProduct();
            objpk.ShowDialog();
        }

        private void manufacturingDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            APP_3Phase.frmMfgData objmfgdata = new APP_3Phase.frmMfgData();
            objmfgdata.UpdateMsg += new APP_3Phase.frmMfgData.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objmfgdata.ShowDialog();
        }

        public void tsm_File_uploadReadoutFile_Click(object sender, EventArgs e)
        {
            try
            {

                openFileDialog1.Filter = "Readout Files (*.xml)|*.XML";
                openFileDialog1.Title = "Select Readout File";
                openFileDialog1.FileName = "";
                string fileName = "";
                if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                fileName = openFileDialog1.FileName;
                if (!File.Exists(fileName))
                {
                    MessageBox.Show("Invalid File Selected, File Not Exist!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                
                
                //frmAnalysisReport obj1phAnalysisrpt = new frmAnalysisReport(fileName);
                frmAnalysisReport obj1phAnalysisrpt = new frmAnalysisReport(fileName);
                obj1phAnalysisrpt.UpdateMsg += new frmAnalysisReport.UpdateMainMsgHandler(MainForm_UpdateMsg);
                obj1phAnalysisrpt.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected Readout File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }      
        }

        private void scheduleFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmschdulefile objscdfile = new frmschdulefile();
            objscdfile.metertype = DLMSDataStracture.METERTYPE.SM310;
            objscdfile.ShowDialog();
        }

        private void tsIconTamper_Click(object sender, EventArgs e)
        {
            frmTamperDataReadout objinstrd = new APP_3Phase.frmTamperDataReadout();
            objinstrd.UpdateMsg += new APP_3Phase.frmTamperDataReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objinstrd.ShowDialog();
        }

        private void tsIconConfig_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
            {
                frmConfiguration objmtrCfg = new APP_3Phase.frmConfiguration("");
                objmtrCfg.UpdateMsg += new APP_3Phase.frmConfiguration.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objmtrCfg.ShowDialog();
            }
            else
            {
                frmConfiguration3PNonSmart objmtrCfg = new APP_3Phase_NonSmartMeter.frmConfiguration3PNonSmart("");
                objmtrCfg.UpdateMsg += new APP_3Phase_NonSmartMeter.frmConfiguration3PNonSmart.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objmtrCfg.ShowDialog();
            }
        }

        private void sct_OTA_Click(object sender, EventArgs e)
        {

        }

        private void tsicoTOU_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
            {
                APP_1Phase.frmTOUConfigurationSM objtouconfiguration = new APP_1Phase.frmTOUConfigurationSM("", "E450");
                objtouconfiguration.UpdateMsg += new APP_1Phase.frmTOUConfigurationSM.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objtouconfiguration.ShowDialog();
            }
            else
            {
                frmTOUConfiguration3PNonSmart objtouconfiguration = new frmTOUConfiguration3PNonSmart("");
                objtouconfiguration.UpdateMsg += new frmTOUConfiguration3PNonSmart.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objtouconfiguration.ShowDialog();
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
            {
                MessageBox.Show("Feature Not Supported for the selected Meter !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            App_1Phase.FormActions.frmDisconnectControl objdissctl = new App_1Phase.FormActions.frmDisconnectControl();
            objdissctl.UpdateMsg += new App_1Phase.FormActions.frmDisconnectControl.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objdissctl.ShowDialog();
        }

        private void tsm_Settings_getProductKey_Click(object sender, EventArgs e)
        {
            App_1Phase.frmGenerateProductKey objmfgAdmin = new App_1Phase.frmGenerateProductKey();
            objmfgAdmin.ShowDialog();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.AboutDLMSPT objabout = new App_1Phase.AboutDLMSPT();
            objabout.ShowDialog();
        }

        private void tsFWUpload_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2)
            {
                APP_3Phase_NonSmartMeter.frmBootLoaded objOTAFWUpgrade = new APP_3Phase_NonSmartMeter.frmBootLoaded();
                objOTAFWUpgrade.UpdateMsg += new APP_3Phase_NonSmartMeter.frmBootLoaded.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objOTAFWUpgrade.ShowDialog();
            }
            else
            {
                App_1Phase.FormActions.frmimagetransfer objOTAFWUpgrade = new App_1Phase.FormActions.frmimagetransfer(false);
                objOTAFWUpgrade.UpdateMsg += new App_1Phase.FormActions.frmimagetransfer.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objOTAFWUpgrade.metertype = GlobalVariable.METERTYPE.E450;
                objOTAFWUpgrade.ShowDialog();
            }
        }

        private void sct_Association_Click(object sender, EventArgs e)
        {
            Association objchannelAss = new Association();
            objchannelAss.ShowDialog();
        }

        private void tsm_readout_phasorReadout_Click(object sender, EventArgs e)
        {
           
             
        }

        private void tsm_neutralCurrent_Click(object sender, EventArgs e)
        {
           
        }

        private void contentsToolStripMenuItem_Click(object sender, EventArgs e)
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

        private void exportXMLFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmExportXML objexpxml = new frmExportXML();
            objexpxml.metertype = DLMSDataStracture.METERTYPE.SM310;
            objexpxml.UpdateMsg += new frmExportXML.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objexpxml.ShowDialog();
        }

        private void meterRTCForcingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // byte weekdayByte = 0x00;
            //if (objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH || objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2) weekdayByte = 0xFF; //--For 3Phase Non Smrt meters
            App_1Phase.frmMeterRTCForcing _frmmeterrtcforcing  = new  App_1Phase.frmMeterRTCForcing();
            _frmmeterrtcforcing.UpdateMsg += new App_1Phase.frmMeterRTCForcing.UpdateMainMsgHandler(MainForm_UpdateMsg);
            _frmmeterrtcforcing.ShowDialog();

        }

        

        private void productionTravellerToolStripMenuItem_Click(object sender, EventArgs e)
        {

            App_1Phase.frmProductionTraveller objpt = new App_1Phase.frmProductionTraveller(objappSettings.GetMeterMode());
            objpt.UpdateMsg += new App_1Phase.frmProductionTraveller.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objpt.ShowDialog();
            
        }

        private void namePlateReadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNamePlate objScalarUnitReadOut = new frmNamePlate();
            objScalarUnitReadOut.UpdateMsg += new frmNamePlate.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objScalarUnitReadOut.ShowDialog();
        }

        private void genericNamePlateProfileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmNamePlate _frmnameplate = new App_1Phase.frmNamePlate();

            _frmnameplate.ShowDialog();
        }

        private void readoutsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            APP_3Phase_NonSmartMeter.IrDA.frmIrDAReadouts objirdaReadouts = new APP_3Phase_NonSmartMeter.IrDA.frmIrDAReadouts();
            objirdaReadouts.ShowDialog();
        }

        private void writeCSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmWriteCSV objwcsv = new frmWriteCSV();
            objwcsv.UpdateMsg += new frmWriteCSV.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objwcsv.ShowDialog();
        }

        private void accuracyCheckToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmAccuracyCheck objaccCheck = new App_1Phase.frmAccuracyCheck();
            objaccCheck.UpdateMsg += new App_1Phase.frmAccuracyCheck.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objaccCheck.ShowDialog();
        }

        private void fieldProgrammabilityToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2)
            {
                APP_3Phase_NonSmartMeter.MiscellaneousProgrammability objfprog = new APP_3Phase_NonSmartMeter.MiscellaneousProgrammability();
                objfprog.UpdateMsg += new APP_3Phase_NonSmartMeter.MiscellaneousProgrammability.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objfprog.ShowDialog();
            }
            else
            {
                App_1Phase.MiscellaneousProgrammability objfprog = new App_1Phase.MiscellaneousProgrammability();
                objfprog.UpdateMsg += new App_1Phase.MiscellaneousProgrammability.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objfprog.ShowDialog();
            }
        }

        private void tsm_anamolyStatus_Click(object sender, EventArgs e)
        {
            
        }

        private void TS_anomalyStatus_Click(object sender, EventArgs e)
        {
            App_1Phase.frmAnomaly objMeterid = new App_1Phase.frmAnomaly();
            objMeterid.UpdateMsg += new App_1Phase.frmAnomaly.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objMeterid.ShowDialog();
        }

        private void ts_PCBAStatus_Click(object sender, EventArgs e)
        {
            frmReadFlashStatus objMeterid = new frmReadFlashStatus();
            objMeterid.UpdateMsg += new frmReadFlashStatus.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objMeterid.ShowDialog();
        }

        private void ts_neutralCurrentRead_Click(object sender, EventArgs e)
        {
            frmReadNeutralCurrent objrdNeuCurrent = new frmReadNeutralCurrent();
            objrdNeuCurrent.UpdateMsg += new frmReadNeutralCurrent.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objrdNeuCurrent.ShowDialog();  
        }

        private void ts_BuildVersionRead_Click(object sender, EventArgs e)
        {
            frmreadBuildVersion objbuildver = new frmreadBuildVersion();
            objbuildver.UpdateMsg += new frmreadBuildVersion.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objbuildver.ShowDialog();
        }

        private void criticalPeakPricingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
            {
                MessageBox.Show("Sorry !!!, CPP Is Not Supported in NON-Smart Meter !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            APP_3Phase.FormProgramming.frmCPP objcpp = new APP_3Phase.FormProgramming.frmCPP();
            objcpp.UpdateMsg += new APP_3Phase.FormProgramming.frmCPP.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objcpp.ShowDialog();
        }

        private void paymentModeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmPaymentMode objpayMode = new App_1Phase.frmPaymentMode();
            objpayMode.UpdateMsg += new App_1Phase.frmPaymentMode.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objpayMode.ShowDialog();
        }

        private void tsm_readScalarUnit_Click(object sender, EventArgs e)
        {
            frmScalarUnitReadout objScalarUnitReadOut = new frmScalarUnitReadout("Read Scalar & Unit");
            objScalarUnitReadOut.UpdateMsg += new APP_3Phase.frmScalarUnitReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objScalarUnitReadOut.ShowDialog();
        }

        private void tsm_captureReadoutObject_Click(object sender, EventArgs e)
        {
            frmScalarUnitReadout objScalarUnitReadOut = new frmScalarUnitReadout("Capture objects");
            objScalarUnitReadOut.UpdateMsg += new APP_3Phase.frmScalarUnitReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objScalarUnitReadOut.ShowDialog();
        }

        private void billingResetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmMDReset objmdResets = new App_1Phase.frmMDReset();
            objmdResets.UpdateMsg += new App_1Phase.frmMDReset.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objmdResets.ShowDialog();
        }

        private void disconnectControlStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmreadRelayStatus objbddcstatus = new frmreadRelayStatus();
            objbddcstatus.UpdateMsg += new frmreadRelayStatus.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objbddcstatus.ShowDialog();
        }

        private void readMeterRTCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmReadMeterRTC objreadrtc = new App_1Phase.frmReadMeterRTC();
            objreadrtc.UpdateMsg += new App_1Phase.frmReadMeterRTC.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objreadrtc.ShowDialog();
        }

        private void phasorDiagramToolStripMenuItem_Click(object sender, EventArgs e)
        {
            APP_3Phase.FormReadouts.frmPhasor objps = new APP_3Phase.FormReadouts.frmPhasor();
            objps.UpdateMsg += new APP_3Phase.FormReadouts.frmPhasor.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objps.ShowDialog();
        }

        private void phasorProfileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            APP_3Phase.frmPhasorProfileReadout objps = new APP_3Phase.frmPhasorProfileReadout();
            objps.UpdateMsg += new APP_3Phase.frmPhasorProfileReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objps.ShowDialog();
        }

        private void displayAdHocReadoutsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAdHocDisplayDataReadout objinstrd = new APP_3Phase.frmAdHocDisplayDataReadout();
            objinstrd.UpdateMsg += new APP_3Phase.frmAdHocDisplayDataReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objinstrd.ShowDialog();
        }

        private void compartmentWiseTamperCountsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            APP_1Phase.frmAdHocTamperCountsReadout objinstrd = new APP_1Phase.frmAdHocTamperCountsReadout();
            objinstrd.UpdateMsg += new APP_1Phase.frmAdHocTamperCountsReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objinstrd.ShowDialog();
        }

        private void HRProfiletoolStripMenuItem_Click(object sender, EventArgs e)
        {
            APP_3Phase.frmHRDataReadout objps = new APP_3Phase.frmHRDataReadout();
            objps.UpdateMsg += new APP_3Phase.frmHRDataReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objps.ShowDialog();
        }

        private void tsicoRTC_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
            {
                App_1Phase.frmMeterRTC objrtc = new App_1Phase.frmMeterRTC();
                objrtc.UpdateMsg += new App_1Phase.frmMeterRTC.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objrtc.ShowDialog();
            }
            else
            {
                //------Week Day FF
                frmMeterRTC objrtc = new frmMeterRTC();
                objrtc.UpdateMsg += new frmMeterRTC.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objrtc.ShowDialog();
            }
        }

        private void periodicPushToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmPeriodicPushReadout objreadrtc = new App_1Phase.frmPeriodicPushReadout();
            objreadrtc.UpdateMsg += new App_1Phase.frmPeriodicPushReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objreadrtc.ShowDialog();
        }

        private void eventPushToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmEventPushReadout objreadrtc = new App_1Phase.frmEventPushReadout();
            objreadrtc.UpdateMsg += new App_1Phase.frmEventPushReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objreadrtc.ShowDialog();
        }

        private void readMeterSignatureInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            APP_E150MicroStar.frmMeterSignature objrmi = new APP_E150MicroStar.frmMeterSignature();
            objrmi.UpdateMsg += new APP_E150MicroStar.frmMeterSignature.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objrmi.ShowDialog();
        }

        private void pcbBackgroundImage_Click(object sender, EventArgs e)
        {

        }

        private void meterCalibrationPhase2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.FrmMeterCalibrationPhase2 objcaliDetails = new App_1Phase.FrmMeterCalibrationPhase2();
            objcaliDetails.UpdateMsg += new App_1Phase.FrmMeterCalibrationPhase2.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objcaliDetails.ShowDialog();
        }

        private void meterCalibrationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == 0)
            {
                App_1Phase.FormsInitialisation.frmCalibrationDetails objcaliDetails = new App_1Phase.FormsInitialisation.frmCalibrationDetails();
                objcaliDetails.UpdateMsg += new App_1Phase.FormsInitialisation.frmCalibrationDetails.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objcaliDetails.ShowDialog();
            }
            else
            {
                APP_E150MicroStar.frmCalibrationDetailsMSD objcaliDetails = new APP_E150MicroStar.frmCalibrationDetailsMSD();
                objcaliDetails.UpdateMsg += new APP_E150MicroStar.frmCalibrationDetailsMSD.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objcaliDetails.ShowDialog();
            }
        }

        private void exitToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void meterSerialNoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.FormsInitialisation.frmMeterID objMeterid = new App_1Phase.FormsInitialisation.frmMeterID();
            objMeterid.UpdateMsg += new App_1Phase.FormsInitialisation.frmMeterID.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objMeterid.ShowDialog();
        }
    }
}
