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
using DLMSLIB;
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
using LicenseKeyGenerator;
using SystemSecurityLibrary;
namespace App_1Phase
{

    public partial class DLMSMain : Form
    {
        AESEncryption objaes = new AESEncryption();
        StandardDateTime objdt = new StandardDateTime();
        MyCrypro objCrypto = new MyCrypro();
        string userID = string.Empty;
        string userPassword = string.Empty;

        #region Declaration
        string objAccessPassword = string.Empty;
        string objAccessUSer = string.Empty;
        string commandResponse = string.Empty;
        byte[] HDLCCommand = new byte[200];
        byte[] MODEMCommand = new byte[20];
        
        DataSet ds = null;
        AppSettings objappSettings = new AppSettings();
        #endregion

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

            this.AutoScaleMode = AutoScaleMode.Dpi;
            // InitMainForm();
            panel1.SizeChanged += Panel1_SizeChanged;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;


        }

        private void Panel1_SizeChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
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
            resetToolStripMenuItem.Enabled = false;
        }

        private void InitMainForm()
        {

            try
            {

                int width, height;
                width = System.Windows.Forms.SystemInformation.PrimaryMonitorSize.Width;
                height = System.Windows.Forms.SystemInformation.PrimaryMonitorSize.Height;
                Image img1;

                this.ClientSize = panel1.Size;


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
            
           
        }
        private void FillDLMSInterfaceGrid()
        {
            try
            {

                ds = new DataSet();
                XPathNavigator nav;
                XPathDocument docNav;
                string path = AppDomain.CurrentDomain.BaseDirectory + @"\Configuration\" + "DLMSInterfaceClass.xml";

                string tempStr = string.Empty;

                DataTable tabInterfaceClass = new DataTable("tabInterfaceClass");
                tabInterfaceClass.Columns.Add("classID");
                tabInterfaceClass.Columns.Add("Name");
                tabInterfaceClass.Columns.Add("AttributeCount");

                DataTable tabAttributeClass = new DataTable("tabAttributeClass");
                tabAttributeClass.Columns.Add("transID");
                tabAttributeClass.Columns.Add("classID");
                tabAttributeClass.Columns.Add("className");
                tabAttributeClass.Columns.Add("AttributeID");
                tabAttributeClass.Columns.Add("AttributeName");

                DataTable tabOBISClass = new DataTable("tabOBISClass");
                tabOBISClass.Columns.Add("transID");
                tabOBISClass.Columns.Add("classID");
                tabOBISClass.Columns.Add("className");
                tabOBISClass.Columns.Add("OBISParamCode");
                tabOBISClass.Columns.Add("OBISParamName");

                ds.Tables.Add(tabInterfaceClass);
                ds.Tables.Add(tabAttributeClass);
                ds.Tables.Add(tabOBISClass);


                //XPathNodeIterator NodeIter;
                //XPathExpression expr;

                //Open the XML
                docNav = new XPathDocument(path);


                nav = docNav.CreateNavigator();

                nav.MoveToRoot();
                nav.MoveToFirstChild();
                nav.MoveToFirstChild();

                //Move to the first child node (comment field).
                //nav.MoveToFirstChild();

                do
                {
                    //Find the first element.
                    if (nav.NodeType == XPathNodeType.Element)
                    {
                        if (nav.Name == "LTCT_3Phase")
                        {
                            //Determine whether children exist.
                            if (nav.HasChildren == true)
                            {
                                //Move to the first child.
                                nav.MoveToFirstChild();

                                //Loop through all of the children.
                                do
                                {
                                    //Check for Class attributes.
                                    if (nav.Name == "Class" && nav.HasAttributes == true)
                                    {
                                        DataRow row = tabInterfaceClass.NewRow();

                                        row["classID"] = nav.GetAttribute("ID", nav.NamespaceURI);
                                        row["Name"] = nav.GetAttribute("Name", nav.NamespaceURI);
                                        row["AttributeCount"] = nav.GetAttribute("AttributeCount", nav.NamespaceURI);

                                        tabInterfaceClass.Rows.Add(row);

                                        //Check for Attribute node and OBIS node
                                        if (nav.HasChildren == true)
                                        {
                                            //Move to the first child.
                                            nav.MoveToFirstChild();
                                            do
                                            {
                                                if (nav.HasAttributes == true)
                                                {

                                                    if (nav.Name == "Attribute")
                                                    {
                                                        DataRow rowTemp = tabAttributeClass.NewRow();

                                                        rowTemp["transID"] = 1;
                                                        rowTemp["classID"] = row["classID"];
                                                        rowTemp["className"] = row["Name"];
                                                        rowTemp["AttributeID"] = nav.GetAttribute("ID", nav.NamespaceURI);
                                                        rowTemp["AttributeName"] = nav.GetAttribute("Description", nav.NamespaceURI);
                                                        tabAttributeClass.Rows.Add(rowTemp);
                                                    }
                                                    else if (nav.Name == "OBIS")
                                                    {
                                                        DataRow rowTemp = tabOBISClass.NewRow();

                                                        rowTemp["transID"] = 1;
                                                        rowTemp["classID"] = row["classID"];
                                                        rowTemp["className"] = row["Name"];
                                                        rowTemp["OBISParamCode"] = ServiceClass.ServiceInstance.ConvertObisCode(nav.GetAttribute("ParamCode", nav.NamespaceURI), 16);
                                                        rowTemp["OBISParamName"] = nav.GetAttribute("ParamName", nav.NamespaceURI);
                                                        tabOBISClass.Rows.Add(rowTemp);
                                                    }
                                                }

                                                //DataRow rowTemp = tabTamperCondition.NewRow();

                                            } while (nav.MoveToNext());

                                        }
                                        nav.MoveToParent();
                                    }

                                } while (nav.MoveToNext());
                            }
                        }//end of D5 if condition
                    }
                } while (nav.MoveToNext());
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void DLMSMain_Load(object sender, EventArgs e)
        {
            try
            {
                LayerInterface objLI = new LayerInterface();
                objappSettings.SetScaleXMLPath(AppDomain.CurrentDomain.BaseDirectory + "Configuration");
                tssMainsMsg.Text = "";
                this.Text = SystemInfo.GetCurrentProductName();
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
            try{
            ToolStripButton[] ts = new ToolStripButton[] { toolStripShowAll, toolStripButton2, toolStripButton3, toolStripTamper, toolStripLoadProfile, tsIconConfig, tsIconTOUConfig, tsicoRTC, toolStripButtonFWUpgrade, toolStripButtonRelayConnectDisConnect, sct_Association };
            ToolStripSeparator[] tc = new ToolStripSeparator[] { toolStripSeparator1, toolStripSeparator2, toolStripSeparator3, toolStripSeparator4, toolStripSeparator5, toolStripSeparator6, toolStripSeparator7, toolStripSeparator8, toolStripSeparator9, toolStripSeparator10 };
            if (userID == "PTAdmin" && userPassword == "Cabcon") { if (!objCrypto.IsDomainAutherizedUser()) { tsm_Settings_getProductKey.Visible = false; } return; }
            else tsm_Settings_getProductKey.Visible = false;
           
            KeyGenerator objgenKey = new KeyGenerator();
            LicenseFileEntity objlicEnty = objgenKey.IsRegisteredApplication();
            if (objlicEnty.FileError != null)
            {
                
                MessageBox.Show("Invalid Product Key !" + "\n" + objlicEnty.FileError, "MeterReadMeterRead", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.Exit();
            }
            
             
            List<bool[]> permissionBitArrayList = objlicEnty.AccessPermissionList;
            if (permissionBitArrayList == null)
            {
                MessageBox.Show("Access Permission Not Granted!, Re-Registration May Required!", "MeterRead", MessageBoxButtons.OK, MessageBoxIcon.Stop);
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
                        MainMenu_ABCDecryptions.Visible = permissionList[menuitemIndex];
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
                            ts[menuitemIndex + 8].Visible = permissionList[menuitemIndex];
                            tc[menuitemIndex + 8].Visible = permissionList[menuitemIndex];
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

        private void serialPortSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //SerialSettings objSerialSettings = new SerialSettings();
            //objSerialSettings.ShowDialog();
            App_1Phase.Others.frmSystemSettings objsysSettings = new App_1Phase.Others.frmSystemSettings();
            objsysSettings.ShowDialog();

        }

        private void generalReadoutToolStripMenuItem_Click(object sender, EventArgs e)
        {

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

            tssAssociation.Text = "Association :" + tssAssociation.Text;   
        }





        private void resetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMeterResets objmresets = new frmMeterResets(true);
            objmresets.UpdateMsg += new frmMeterResets.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objmresets.ShowDialog();
        }



        private void scalarUnitsToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }



        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            SerialSettings objSerialSettings = new SerialSettings();
            objSerialSettings.ShowDialog();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {

            Association objAssociation = new Association();
            objAssociation.ShowDialog();

        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == 0)
            {
                App_1Phase.FormsInitialisation.frmConfiguration objconfiguration = new App_1Phase.FormsInitialisation.frmConfiguration("");
                objconfiguration.UpdateMsg += new App_1Phase.FormsInitialisation.frmConfiguration.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objconfiguration.ShowDialog();
            }
            else 
            {
                ShowConfigurationDialog("Configuration Type", "");
                //APP_E150MicroStar.frmConfiguration_MSD objconfiguration = new APP_E150MicroStar.frmConfiguration_MSD("");
                //objconfiguration.UpdateMsg += new APP_E150MicroStar.frmConfiguration_MSD.UpdateMainMsgHandler(MainForm_UpdateMsg);
                //objconfiguration.ShowDialog();
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {

            GeneralRead objGeneralRead = new GeneralRead();
            objGeneralRead.UpdateMsg += new GeneralRead.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objGeneralRead.ShowDialog();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            frmBillingDataReadout objBillingProfileReadout = new frmBillingDataReadout();
            objBillingProfileReadout.UpdateMsg += new frmBillingDataReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objBillingProfileReadout.ShowDialog();
        }

        private void toolStripShowAll_Click(object sender, EventArgs e)
        {
            frmReadoutAll objGeneralRead = new frmReadoutAll();
            objGeneralRead.UpdateMsg += new frmReadoutAll.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objGeneralRead.ShowDialog();
        }

        

        private void allReadoutsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReadoutAll objGeneralRead = new frmReadoutAll();
            objGeneralRead.UpdateMsg += new frmReadoutAll.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objGeneralRead.ShowDialog();
        }

        private void instantaneousReadoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GeneralRead objGeneralRead = new GeneralRead();
            objGeneralRead.UpdateMsg += new GeneralRead.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objGeneralRead.ShowDialog();
        }


        private void eventLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTamperDataReadout objTamperProfile = new frmTamperDataReadout();
            objTamperProfile.UpdateMsg += new frmTamperDataReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objTamperProfile.ShowDialog();

        }

        private void eventCodeToolStripMenuItem1_Click(object sender, EventArgs e)
        {

            frmTamperDataReadout objTamperProfile = new frmTamperDataReadout();
            objTamperProfile.UpdateMsg += new frmTamperDataReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objTamperProfile.ShowDialog();
        }

        private void instantaneousProfileToolStripMenuItem_Click(object sender, EventArgs e)
        {

            GeneralRead objGeneralRead = new GeneralRead();
            objGeneralRead.UpdateMsg += new GeneralRead.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objGeneralRead.ShowDialog();

        }

        private void billingProfileToolStripMenuItem1_Click(object sender, EventArgs e)
        {

            frmBillingDataReadout objBillingProfileReadout = new frmBillingDataReadout();
            objBillingProfileReadout.UpdateMsg += new frmBillingDataReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objBillingProfileReadout.ShowDialog();

        }

        private void dailyLogProfileToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmDailyProfileDataReadoutLog objfrmDailyLog = new frmDailyProfileDataReadoutLog();
            objfrmDailyLog.UpdateMsg += new frmDailyProfileDataReadoutLog.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objfrmDailyLog.ShowDialog();
        }

        private void loadSurveyProfileToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmLoadSurveyDataReadout objfrmLoadSurvey = new frmLoadSurveyDataReadout();
            objfrmLoadSurvey.UpdateMsg += new frmLoadSurveyDataReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objfrmLoadSurvey.ShowDialog();
        }

        private void toolStripTamper_Click(object sender, EventArgs e)
        {
            frmTamperDataReadout objTamperProfile = new frmTamperDataReadout();
            objTamperProfile.UpdateMsg += new frmTamperDataReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objTamperProfile.ShowDialog();
        }

        private void toolStripLoadProfile_Click(object sender, EventArgs e)
        {
            frmLoadSurveyDataReadout objfrmLoadSurvey = new frmLoadSurveyDataReadout();
            objfrmLoadSurvey.UpdateMsg += new frmLoadSurveyDataReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objfrmLoadSurvey.ShowDialog();
        }

        
        private void fWUpgradeOTAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == 0)
            {
                FormActions.frmimagetransfer objOTAFWUpgrade = new FormActions.frmimagetransfer(false);
                objOTAFWUpgrade.UpdateMsg += new FormActions.frmimagetransfer.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objOTAFWUpgrade.ShowDialog();
            }
            else
            {
                FormInitialisation.frmBootLoaded objbootLoader = new FormInitialisation.frmBootLoaded();
                objbootLoader.UpdateMsg += new FormInitialisation.frmBootLoaded.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objbootLoader.ShowDialog();
            }
        }


        private void toolStripExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void toolStripButtonFWUpgrade_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == 0)
            {
                FormActions.frmimagetransfer objOTAFWUpgrade = new FormActions.frmimagetransfer(false);
                objOTAFWUpgrade.UpdateMsg += new FormActions.frmimagetransfer.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objOTAFWUpgrade.ShowDialog();
            }
            else
            {
                FormInitialisation.frmBootLoaded objbootLoader = new FormInitialisation.frmBootLoaded();
                objbootLoader.UpdateMsg += new FormInitialisation.frmBootLoaded.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objbootLoader.ShowDialog();
            }
        }

        private void toolStripButtonRelayConnectDisConnect_Click(object sender, EventArgs e)
        {
            FormActions.frmDisconnectControl objdissctl = new FormActions.frmDisconnectControl();
            objdissctl.UpdateMsg += new FormActions.frmDisconnectControl.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objdissctl.ShowDialog();
        }

        private void disconnectControlToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormActions.frmDisconnectControl objdissctl = new FormActions.frmDisconnectControl();
            objdissctl.UpdateMsg += new FormActions.frmDisconnectControl.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objdissctl.ShowDialog();
        }

        private void configurationFileToolStripMenuItem_Click(object sender, EventArgs e)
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
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH)
                {
                    App_1Phase.FormsInitialisation.frmConfiguration objconfiguration = new App_1Phase.FormsInitialisation.frmConfiguration(fileName);
                    objconfiguration.UpdateMsg += new App_1Phase.FormsInitialisation.frmConfiguration.UpdateMainMsgHandler(MainForm_UpdateMsg);
                    objconfiguration.ShowDialog();
                }
                else
                {
                    string strFileData = DLMSDataStracture.ReadUserFileData(fileName);
                    string fileHeader = string.Empty;
                    if (strFileData != null && strFileData != "")
                    {
                        string[] dataPacket = strFileData.Split(',');
                        fileHeader = dataPacket[1];
                        if (dataPacket.Length <= 0)
                        {
                            MessageBox.Show("Invalid/ Blank File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return ;
                        }
                        if (fileHeader.IndexOf("E150DLMS") < 0)
                        {
                            MessageBox.Show("Invalid File Selected !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return ;
                        }
                    }
                    if (fileHeader.IndexOf("128E150DLMS") >= 0)
                    {
                        APP_E150MicroStar.frmConfiguration_MSD128K objconfiguration = new APP_E150MicroStar.frmConfiguration_MSD128K(fileName);
                        objconfiguration.UpdateMsg += new APP_E150MicroStar.frmConfiguration_MSD128K.UpdateMainMsgHandler(MainForm_UpdateMsg);
                        objconfiguration.ShowDialog();
                    }
                    else
                    {
                        APP_E150MicroStar.frmConfiguration_MSD objconfiguration = new APP_E150MicroStar.frmConfiguration_MSD(fileName);
                        objconfiguration.UpdateMsg += new APP_E150MicroStar.frmConfiguration_MSD.UpdateMainMsgHandler(MainForm_UpdateMsg);
                        objconfiguration.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void exportCSVFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                string strFileData = DLMSDataStracture.ReadUserFileData(Application.StartupPath + @"\E350.cfg");
                String strFileName;
                SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
                SaveFileDialog1.Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*";
                SaveFileDialog1.FileName = "E350_" + System.DateTime.Now.ToString("ddMMHHmmss");
                DialogResult result = SaveFileDialog1.ShowDialog();

                if (result != DialogResult.OK) return;
                strFileName = SaveFileDialog1.FileName;

                FileStream file1 = new FileStream(strFileName, FileMode.Create);
                StreamWriter wr1 = new StreamWriter(file1);
                wr1.Write(strFileData);
                wr1.Close();
                file1.Close();
                MessageBox.Show("*.CSV File Exported Successfully", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Save *.CSV File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void configutationFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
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
                string importFileName = "E350";
                if (objappSettings.GetMeterMode() == 1)
                {
                    if (strFileData.IndexOf("128E150DLMS") >= 0) importFileName = "128E150";
                    else importFileName = "E150";

                   
                }
                if (strFileData.IndexOf(importFileName) >= 50 || strFileData.IndexOf(importFileName) < 0)
                {
                    MessageBox.Show("Invalid File Selected! Please Select Valid *.CSV File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                string configData = "";
                string configTouData = "";
                if (strFileData.IndexOf("</END>") >= 0)
                {
                    configData = strFileData.Substring(0, strFileData.IndexOf("</END>") + 6);
                    configTouData = strFileData.Substring(strFileData.IndexOf("</END>") + 7);
                }
                string strFileName = Application.StartupPath + "\\" + importFileName + ".cfg";
                if (!DLMSDataStracture.WriteUserFileData(strFileName, configData))
                {
                    MessageBox.Show("Unable To Import Selected CSV File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                strFileName = Application.StartupPath + @"\E350.tou";
                if (objappSettings.GetMeterMode() == 1) strFileName = Application.StartupPath + @"\E150.tou";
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

        private void configurationFileToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                App_1Phase.FormsInitialisation.frmConfiguration objconfiguration = new App_1Phase.FormsInitialisation.frmConfiguration("NEW");
                objconfiguration.UpdateMsg += new App_1Phase.FormsInitialisation.frmConfiguration.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objconfiguration.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Create New Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void exportCSVFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmExportCSV objexpcsv = new frmExportCSV();
            objexpcsv.UpdateMsg += new frmExportCSV.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objexpcsv.ShowDialog();

           
        }



        private void tsm_NewTouFile_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH)
            {
                APP_1Phase.frmTOUConfigurationSM objtouconfiguration = new APP_1Phase.frmTOUConfigurationSM("NEW","E350");
                objtouconfiguration.UpdateMsg += new APP_1Phase.frmTOUConfigurationSM.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objtouconfiguration.ShowDialog();
            }
            else
            {
                App_1Phase.FormsInitialisation.frmTOUConfigurationNonAMI objtouconfiguration = new App_1Phase.FormsInitialisation.frmTOUConfigurationNonAMI("NEW");
                objtouconfiguration.UpdateMsg += new App_1Phase.FormsInitialisation.frmTOUConfigurationNonAMI.UpdateMainMsgHandler(MainForm_UpdateMsg);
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

                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH)
                {
                    APP_1Phase.frmTOUConfigurationSM objtouconfiguration = new APP_1Phase.frmTOUConfigurationSM(fileName, "E350");
                    objtouconfiguration.UpdateMsg += new APP_1Phase.frmTOUConfigurationSM.UpdateMainMsgHandler(MainForm_UpdateMsg);
                    objtouconfiguration.ShowDialog();
                }
                else
                {
                    App_1Phase.FormsInitialisation.frmTOUConfigurationNonAMI objtouconfiguration = new App_1Phase.FormsInitialisation.frmTOUConfigurationNonAMI(fileName);
                    objtouconfiguration.UpdateMsg += new App_1Phase.FormsInitialisation.frmTOUConfigurationNonAMI.UpdateMainMsgHandler(MainForm_UpdateMsg);
                    objtouconfiguration.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected TOU Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsm_Init_meterCalibration_Click(object sender, EventArgs e)
        {
           
        }

        private void tsm_Init_configuration_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == 0)//----1P Smart Meter
            {
                App_1Phase.FormsInitialisation.frmConfiguration objconfiguration = new App_1Phase.FormsInitialisation.frmConfiguration("");
                objconfiguration.UpdateMsg += new App_1Phase.FormsInitialisation.frmConfiguration.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objconfiguration.ShowDialog();
            }
            else
            {
                ShowConfigurationDialog("Configuration Type", "");
                //APP_E150MicroStar.frmConfiguration_MSD objconfiguration = new APP_E150MicroStar.frmConfiguration_MSD("");
                //objconfiguration.UpdateMsg += new APP_E150MicroStar.frmConfiguration_MSD.UpdateMainMsgHandler(MainForm_UpdateMsg);
                //objconfiguration.ShowDialog();
            }
        }

        public void ShowConfigurationDialog(string text, string caption)
        {

            Form prompt = new Form();
            prompt.Width = 440;
            prompt.Height = 250;
            prompt.MinimizeBox = false;
            prompt.MaximizeBox = false;
            prompt.Text = text;
            prompt.AutoScaleMode = AutoScaleMode.Dpi;
            prompt.StartPosition = FormStartPosition.CenterScreen;


            Button Curr = new Button() { Text = "Configuration Generic", Left = 20, Width = 120, Top = 70, Height = 70 };
            Curr.Click += (sender, e) =>
            {
                prompt.Dispose();
                APP_E150MicroStar.frmConfiguration_MSD objconfiguration = new APP_E150MicroStar.frmConfiguration_MSD("");
                objconfiguration.UpdateMsg += new APP_E150MicroStar.frmConfiguration_MSD.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objconfiguration.ShowDialog();

            };

            Button Prev = new Button() { Text = "Configuration 128K", Left = 150, Width = 120, Top = 70, Height = 70 };
            Prev.Click += (sender, e) =>
            {
                prompt.Dispose();
                APP_E150MicroStar.frmConfiguration_MSD128K objconfiguration = new APP_E150MicroStar.frmConfiguration_MSD128K("");
                objconfiguration.UpdateMsg += new APP_E150MicroStar.frmConfiguration_MSD128K.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objconfiguration.ShowDialog();

            };

            Button close = new Button() { Text = "Close", Left = 280, Width = 120, Top = 70, Height = 70 };
            close.Click += (sender, e) =>
            {
                prompt.Close();

            };

            prompt.Controls.Add(Curr);
            prompt.Controls.Add(Prev);
            prompt.Controls.Add(close);

            prompt.ShowDialog();


        }


        private void tsm_init_TOUConfiguration_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH)
            {
                APP_1Phase.frmTOUConfigurationSM objtouconfiguration = new APP_1Phase.frmTOUConfigurationSM("", "E350");
                objtouconfiguration.UpdateMsg += new APP_1Phase.frmTOUConfigurationSM.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objtouconfiguration.ShowDialog();
            }
            else
            {
                App_1Phase.FormsInitialisation.frmTOUConfigurationNonAMI objtouconfiguration = new App_1Phase.FormsInitialisation.frmTOUConfigurationNonAMI("");
                objtouconfiguration.UpdateMsg += new App_1Phase.FormsInitialisation.frmTOUConfigurationNonAMI.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objtouconfiguration.ShowDialog();
            }
        }



        private void tsm_init_meterLockUnlock_Click(object sender, EventArgs e)
        {
            App_1Phase.FormsInitialisation.frmMeterLock objMeterlck = new App_1Phase.FormsInitialisation.frmMeterLock();
            objMeterlck.UpdateMsg += new App_1Phase.FormsInitialisation.frmMeterLock.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objMeterlck.ShowDialog();
        }

        private void tsm_init_writeMeterID_Click(object sender, EventArgs e)
        {
            App_1Phase.FormsInitialisation.frmMeterID objMeterid = new App_1Phase.FormsInitialisation.frmMeterID();
            objMeterid.UpdateMsg += new App_1Phase.FormsInitialisation.frmMeterID.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objMeterid.ShowDialog();
        }

        private void sm_rd_captureObjects_Click(object sender, EventArgs e)
        {
           
        }

        private void tsm_Init_ReadMeterBuffer_Click(object sender, EventArgs e)
        {
            FormInitialisation.frmMeterBuffer objReadMeterBuff = new FormInitialisation.frmMeterBuffer();
            objReadMeterBuff.UpdateMsg += new FormInitialisation.frmMeterBuffer.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objReadMeterBuff.ShowDialog();          
            
        }

        private void tsm_Init_readStatusFlag_Click(object sender, EventArgs e)
        {
            FormInitialisation.frmStatusFlg objReadstsflg = new FormInitialisation.frmStatusFlg();
            objReadstsflg.UpdateMsg += new FormInitialisation.frmStatusFlg.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objReadstsflg.ShowDialog();
        }

        private void tsm_Init_readCalibrationStruct_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == 0)
            {
                FormInitialisation.frmReadCalibrationStruct objcalistruct = new FormInitialisation.frmReadCalibrationStruct();
                objcalistruct.UpdateMsg += new FormInitialisation.frmReadCalibrationStruct.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objcalistruct.ShowDialog();
            }
            else
            {
                APP_E150MicroStar.frmReadCalibrationStruct_MSD objcalistruct = new APP_E150MicroStar.frmReadCalibrationStruct_MSD();
                objcalistruct.UpdateMsg += new APP_E150MicroStar.frmReadCalibrationStruct_MSD.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objcalistruct.ShowDialog();
               
            }
            
        }

        private void tsm_Init_readMemoryLocation_Click(object sender, EventArgs e)
        {
          
        }

        private void tsm_Prog_MeterPassword_Click(object sender, EventArgs e)
        {
            frmMeterPassword objmpwd = new frmMeterPassword();
            objmpwd.UpdateMsg += new frmMeterPassword.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objmpwd.ShowDialog();
        }

        private void meterRTCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMeterRTC objmrtc = new frmMeterRTC();
            objmrtc.UpdateMsg += new frmMeterRTC.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objmrtc.ShowDialog();
        }

        private void tsm_Prog_HDLCTimeout_Click(object sender, EventArgs e)
        {
            frmHDLCTimeout objhdlctout = new frmHDLCTimeout();
            objhdlctout.UpdateMsg += new frmHDLCTimeout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objhdlctout.ShowDialog();
        }
        private void manyalReadWriteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReadoutCommand objmrwcmd = new frmReadoutCommand();
            objmrwcmd.UpdateMsg += new frmReadoutCommand.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objmrwcmd.ShowDialog();
        }

        private void tsm_Prog_criticalPeakPricing_Click(object sender, EventArgs e)
        {
            App_1Phase.frmPaymentMode objpayMode = new App_1Phase.frmPaymentMode();
            objpayMode.UpdateMsg += new App_1Phase.frmPaymentMode.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objpayMode.ShowDialog();
        }

        private void tsm_Prog_manfactureYear_Click(object sender, EventArgs e)
        {
            frmMfgYear objmfgyear = new frmMfgYear();
            objmfgyear.UpdateMsg += new frmMfgYear.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objmfgyear.ShowDialog();
        }

        private void tsm_Prog_currentRating_Click(object sender, EventArgs e)
        {
            frmCurrentRating objIrating = new frmCurrentRating();
            objIrating.UpdateMsg += new frmCurrentRating.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objIrating.ShowDialog();
        }

        private void tsm_rdout_namePlate_Click(object sender, EventArgs e)
        {
            frmNamePlate objScalarUnitReadOut = new frmNamePlate();
            objScalarUnitReadOut.UpdateMsg += new frmNamePlate.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objScalarUnitReadOut.ShowDialog();
        }

        private void tsm_prog_tamperConfiguration_Click(object sender, EventArgs e)
        {
            frmTamperConfiguration obj1PHtampconfig = new frmTamperConfiguration();
            obj1PHtampconfig.UpdateMsg += new frmTamperConfiguration.UpdateMainMsgHandler(MainForm_UpdateMsg);
            obj1PHtampconfig.ShowDialog();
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
                
                frmAnalysisReport obj1phAnalysisrpt = new frmAnalysisReport();
                obj1phAnalysisrpt.mFileName = fileName;
                obj1phAnalysisrpt.UpdateMsg += new frmAnalysisReport.UpdateMainMsgHandler(MainForm_UpdateMsg);
                obj1phAnalysisrpt.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected Readout File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

        }

        private void tsm_Prog_magnetCalibration_Click(object sender, EventArgs e)
        {
            frmMagnetCalibration objmgtcali = new frmMagnetCalibration();
            objmgtcali.UpdateMsg += new frmMagnetCalibration.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objmgtcali.ShowDialog();
        }

        
        private void tsm_Action_MDReset_Click(object sender, EventArgs e)
        {
            App_1Phase.frmMDReset objmdResets = new App_1Phase.frmMDReset();
            objmdResets.UpdateMsg += new App_1Phase.frmMDReset.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objmdResets.ShowDialog();
        }

        private void meterRTCForcingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmMeterRTCForcing objmrf = new App_1Phase.frmMeterRTCForcing();
            objmrf.UpdateMsg += new App_1Phase.frmMeterRTCForcing.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objmrf.ShowDialog();
        }

        private void DLMSMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void tsm_File_Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void getProductKeyToolStripMenuItem_Click(object sender, EventArgs e)
        {
          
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

        private void tsm_New_configurationFile_Click(object sender, EventArgs e)
        {           
            if (objappSettings.GetMeterMode() == 0)
            {
                App_1Phase.FormsInitialisation.frmConfiguration objconfiguration = new App_1Phase.FormsInitialisation.frmConfiguration("NEW");
                objconfiguration.UpdateMsg += new App_1Phase.FormsInitialisation.frmConfiguration.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objconfiguration.ShowDialog();
            }
            else
            {
                APP_E150MicroStar.frmConfiguration_MSD objconfiguration = new APP_E150MicroStar.frmConfiguration_MSD("NEW");
                objconfiguration.UpdateMsg += new APP_E150MicroStar.frmConfiguration_MSD.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objconfiguration.ShowDialog();
            }
        }

        private void tsm_New_TOUFile_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH)
            {
                APP_1Phase.frmTOUConfigurationSM objtouconfiguration = new APP_1Phase.frmTOUConfigurationSM("NEW", "E350");
                objtouconfiguration.UpdateMsg += new APP_1Phase.frmTOUConfigurationSM.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objtouconfiguration.ShowDialog();
            }
            else
            {
                App_1Phase.FormsInitialisation.frmTOUConfigurationNonAMI objtouconfiguration = new App_1Phase.FormsInitialisation.frmTOUConfigurationNonAMI("NEW");
                objtouconfiguration.UpdateMsg += new App_1Phase.FormsInitialisation.frmTOUConfigurationNonAMI.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objtouconfiguration.ShowDialog();
            }
        }

        private void scheduleFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmschdulefile objschd = new App_1Phase.frmschdulefile();
            //objtouconfiguration.UpdateMsg += new App_1Phase.FormsInitialisation.frmTOUConfiguration.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objschd.ShowDialog();
        }

        private void registerProductToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            RegisterProduct objpk = new RegisterProduct();
            objpk.ShowDialog();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutDLMSPT objabout = new AboutDLMSPT();
            objabout.ShowDialog();
        }

        private void tsm_DataDebug_readMeterInfo_Click(object sender, EventArgs e)
        {
            
        }

        private void tsIconTOUConfig_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH)
            {
                APP_1Phase.frmTOUConfigurationSM objtouconfiguration = new APP_1Phase.frmTOUConfigurationSM("", "E350");
                objtouconfiguration.UpdateMsg += new APP_1Phase.frmTOUConfigurationSM.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objtouconfiguration.ShowDialog();
            }
            else
            {
                App_1Phase.FormsInitialisation.frmTOUConfigurationNonAMI objtouconfiguration = new App_1Phase.FormsInitialisation.frmTOUConfigurationNonAMI("");
                objtouconfiguration.UpdateMsg += new App_1Phase.FormsInitialisation.frmTOUConfigurationNonAMI.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objtouconfiguration.ShowDialog();
            }
        }

        private void tsm_DataDebug_readEnggBuffer_Click(object sender, EventArgs e)
        {
            frmEnggBufferStatus objReadMeterBuff = new frmEnggBufferStatus();
            objReadMeterBuff.UpdateMsg += new frmEnggBufferStatus.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objReadMeterBuff.ShowDialog();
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

        private void exportXMLFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmExportXML objexpxml = new frmExportXML();
            objexpxml.metertype = DLMSDataStracture.METERTYPE.SM110;
            objexpxml.UpdateMsg += new frmExportXML.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objexpxml.ShowDialog();
        }

        private void bootModeEnableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.FormInitialisation.frmBootLoaded _frmbootmodeenabler = new App_1Phase.FormInitialisation.frmBootLoaded();
            _frmbootmodeenabler.UpdateMsg += new App_1Phase.FormInitialisation.frmBootLoaded.UpdateMainMsgHandler(MainForm_UpdateMsg);
            _frmbootmodeenabler.ShowDialog();
        }

        private void productionTravellerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmProductionTraveller objpt = new App_1Phase.frmProductionTraveller(objappSettings.GetMeterMode());
            objpt.UpdateMsg += new App_1Phase.frmProductionTraveller.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objpt.ShowDialog();
        }

        private void readWriteEEPROMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormInitialisation.frmReadEEPROM objeeprom = new FormInitialisation.frmReadEEPROM();
            objeeprom.UpdateMsg += new FormInitialisation.frmReadEEPROM.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objeeprom.ShowDialog();
        }

        private void writeAESTableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (objappSettings.GetMeterMode() == 1)
            {
                FormInitialisation.AESTableWrite objaes = new FormInitialisation.AESTableWrite();
                objaes.UpdateMsg += new FormInitialisation.AESTableWrite.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objaes.ShowDialog();
            }
            else
            {
                MessageBox.Show("Feature Not Supported For Selectet Meter Type!", "BCS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void gnerateProgramCRCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.Others.frmProgramCRCGenerator objcrc = new App_1Phase.Others.frmProgramCRCGenerator();
            objcrc.ShowDialog();
        }

        private void writeCSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmWriteCSV objwcsv = new frmWriteCSV();
            objwcsv.UpdateMsg += new frmWriteCSV.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objwcsv.ShowDialog();
 
        }

        

        private void baudRateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.MiscellaneousProgrammability objfprog = new App_1Phase.MiscellaneousProgrammability();
            objfprog.UpdateMsg += new App_1Phase.MiscellaneousProgrammability.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objfprog.ShowDialog();
        }

        private void digitDecriptionType1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmABCDecryption objabcEncryption = new frmABCDecryption();
            objabcEncryption.ShowDialog();
        }

        private void digitDecriptionType2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmABCDecryption1 objabcEncryption = new frmABCDecryption1();
            objabcEncryption.ShowDialog();
        }

        private void digitDecriptionDLMSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmABCDecryptionDLMS objabc = new App_1Phase.frmABCDecryptionDLMS();
            objabc.ShowDialog();
        }

        private void ts_criticalPeakPricingMode_Click(object sender, EventArgs e)
        {
            frmCPP objcpp = new frmCPP();
            objcpp.UpdateMsg += new frmCPP.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objcpp.ShowDialog();
        }

        private void ts_paymentMode_Click(object sender, EventArgs e)
        {
            App_1Phase.frmPaymentMode objpayMode = new App_1Phase.frmPaymentMode();
            objpayMode.UpdateMsg += new App_1Phase.frmPaymentMode.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objpayMode.ShowDialog();
        }

        private void captureReadoutObjectsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmScalarUnitReadout objScalarUnitReadOut = new frmScalarUnitReadout("Capture objects");
            objScalarUnitReadOut.UpdateMsg += new frmScalarUnitReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objScalarUnitReadOut.ShowDialog();
        }

        private void readScalarUnitsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmScalarUnitReadout objScalarUnitReadOut = new frmScalarUnitReadout("Read Scalar & Unit");
            objScalarUnitReadOut.UpdateMsg += new frmScalarUnitReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objScalarUnitReadOut.ShowDialog();
        }

        private void loadSwitchProfileReadoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLoadSwitchProfileDataReadout objdp = new frmLoadSwitchProfileDataReadout();
            objdp.UpdateMsg += new App_1Phase.frmLoadSwitchProfileDataReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objdp.ShowDialog(); 
        }

        private void meterPasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMeterPassword objMeterid = new frmMeterPassword();
            objMeterid.UpdateMsg += new frmMeterPassword.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objMeterid.ShowDialog();
        }

        private void accuracyCheckToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAccuracyCheck objaccCheck = new App_1Phase.frmAccuracyCheck();
            objaccCheck.UpdateMsg += new App_1Phase.frmAccuracyCheck.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objaccCheck.ShowDialog();
        }

        private void neutralCurrentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReadNeutralCurrent objrdNeuCurrent = new frmReadNeutralCurrent();
            objrdNeuCurrent.UpdateMsg += new frmReadNeutralCurrent.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objrdNeuCurrent.ShowDialog(); 
        }

        private void buildVersionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmreadBuildVersion objbuildver = new frmreadBuildVersion();
            objbuildver.UpdateMsg += new frmreadBuildVersion.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objbuildver.ShowDialog();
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

        private void meterInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
                frmReadMeterInfo objrmi = new frmReadMeterInfo();
                objrmi.UpdateMsg += new frmReadMeterInfo.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objrmi.ShowDialog();
            
        }

        private void meterSignatureToolStripMenuItem_Click(object sender, EventArgs e)
        {
                APP_E150MicroStar.frmMeterSignature objrmi = new APP_E150MicroStar.frmMeterSignature();
                objrmi.UpdateMsg += new APP_E150MicroStar.frmMeterSignature.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objrmi.ShowDialog();
        }

        private void fWUpgradeLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MSE150.FormInitialisation.frmFirmwarelog objrmi = new MSE150.FormInitialisation.frmFirmwarelog();
            objrmi.UpdateMsg += new MSE150.FormInitialisation.frmFirmwarelog.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objrmi.ShowDialog();
        }

        private void exportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormActions.frmimagetransfer objOTAFWUpgrade = new FormActions.frmimagetransfer(true);
            objOTAFWUpgrade.UpdateMsg += new FormActions.frmimagetransfer.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objOTAFWUpgrade.ShowDialog();
        }

        private void getProductKeyToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            App_1Phase.frmGenerateProductKey objmfgAdmin = new App_1Phase.frmGenerateProductKey();
            objmfgAdmin.ShowDialog();
        }

        private void getBootLoaderKeyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmGenerateBootLoaderKey objblKey = new App_1Phase.frmGenerateBootLoaderKey();
            objblKey.ShowDialog();
        }

        private void anomalyStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.frmAnomaly objMeterid = new App_1Phase.frmAnomaly();
            objMeterid.UpdateMsg += new App_1Phase.frmAnomaly.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objMeterid.ShowDialog();
        }

        private void mergeBootLoaderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.Others.frmMergeBootLoader objmergbl = new App_1Phase.Others.frmMergeBootLoader();
            objmergbl.ShowDialog();
        }

        private void motToBinExportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.Others.frmmot2bin objmb = new App_1Phase.Others.frmmot2bin();
            objmb.ShowDialog();
        }

        private void compartmentWiseTamperCountsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            APP_1Phase.frmAdHocTamperCountsReadout objinstrd = new APP_1Phase.frmAdHocTamperCountsReadout();
            objinstrd.UpdateMsg += new APP_1Phase.frmAdHocTamperCountsReadout.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objinstrd.ShowDialog();
        }

        private void tsicoRTC_Click(object sender, EventArgs e)
        {
            frmMeterRTC objmrtc = new frmMeterRTC();
            objmrtc.UpdateMsg += new frmMeterRTC.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objmrtc.ShowDialog();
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

        private void meterCalibrationPhase2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if (objappSettings.GetMeterMode() == 0)
            //{
                App_1Phase.FrmMeterCalibrationPhase2 objcaliDetails = new App_1Phase.FrmMeterCalibrationPhase2();
                objcaliDetails.UpdateMsg += new App_1Phase.FrmMeterCalibrationPhase2.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objcaliDetails.ShowDialog();
            //}
            //else
            //{
            //    APP_E150MicroStar.frmCalibrationDetailsMSD objcaliDetails = new APP_E150MicroStar.frmCalibrationDetailsMSD();
            //    objcaliDetails.UpdateMsg += new APP_E150MicroStar.frmCalibrationDetailsMSD.UpdateMainMsgHandler(MainForm_UpdateMsg);
            //    objcaliDetails.ShowDialog();
            //}
        }

        private void periodicPushProfileToolStripMenuItem_Click(object sender, EventArgs e)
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

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_SizeChanged(object sender, EventArgs e)
        {
            this.ClientSize = panel1.Size;
        }

        private void exitToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void meterSlNoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            App_1Phase.FormsInitialisation.frmMeterID objMeterid = new App_1Phase.FormsInitialisation.frmMeterID();
            objMeterid.UpdateMsg += new App_1Phase.FormsInitialisation.frmMeterID.UpdateMainMsgHandler(MainForm_UpdateMsg);
            objMeterid.ShowDialog();
        }

        private void meterCalibrationToolStripMenuItem1_Click(object sender, EventArgs e)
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

        private void meterCalibrationPhase2ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                App_1Phase.FrmMeterCalibrationPhase2 objcaliDetails = new App_1Phase.FrmMeterCalibrationPhase2();
                objcaliDetails.UpdateMsg += new App_1Phase.FrmMeterCalibrationPhase2.UpdateMainMsgHandler(MainForm_UpdateMsg);
                objcaliDetails.ShowDialog();
            }
            catch
            {

            }
        }
    }
}
