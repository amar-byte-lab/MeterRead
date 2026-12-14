using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.IO.Ports;
using System.Threading;
using System.Text.RegularExpressions;
using System.Collections.ObjectModel;
using System.Collections;
using Utilities;
using System.Xml;
using System.Xml.XPath;
using System.Data.OleDb;
using ApplicationInterface;
using SerialCommunication;
namespace APP_1PhaseNonDLMS
{
    public partial class frmConfigurationDetails : Form
    {
        #region PublicVariables

        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;

        IECLayerInterface objIECLI = new IECLayerInterface();
        LayerInterface objLI = new LayerInterface();
        IECCommonMethods objiecCmmmethod = new IECCommonMethods();
        IECSerialComm objscom = new IECSerialComm();
        IECMeterReadoutData objreadoutdata = new IECMeterReadoutData();
        AppSettings objappSettings = new AppSettings();
        DisplayParameterList objdispara = new DisplayParameterList();
        public bool flgFileOpen = false;
        public string strFileOpenName = "";


        string[] parameters = new string[100];
        //int[] paramCodes = new int[100];
        string[] code = new string[100];
        string[] pushParameters = new string[100];
        string[] readResponse;


        string[] getConfigurationProfileCommand = new string[] { "ConfigurationGeneralProfile",
                                                            "ConfigurationPushButtonDisplayProfile1", "ConfigurationPushButtonDisplayProfile2", "ConfigurationPushButtonDisplayProfile3", "ConfigurationPushButtonDisplayProfile4",
                                                            "ConfigurationAutoScrollDisplayProfile1", "ConfigurationAutoScrollDisplayProfile2", "ConfigurationAutoScrollDisplayProfile3", "ConfigurationAutoScrollDisplayProfile4",
                                                            "ConfigurationReadoutProfile1", "ConfigurationReadoutProfile2", "ConfigurationReadoutProfile3", "ConfigurationReadoutProfile4",
                                                            "ConfigurationResolution",
                                                            "ConfigurationDemand",
                                                            "ConfigurationTamperSnap",                                                           
                                                            "ConfigurationWishlist",
                                                             "ConfigurationLDSM"
                };

        public struct LookupTable
        {
            public readonly string param;
            public readonly string type;
            public readonly int initvalue;
            public readonly int maxvalue;
            public readonly int offset;
            public readonly int arrstart;
            public readonly int arrend;
            public readonly int step;



            public LookupTable(string nparam, string ntype, int ninitvalue, int nmaxvalue, int noffset, int narrstart, int narrend, int nstep)
            {
                this.param = nparam;
                this.type = ntype;
                this.initvalue = ninitvalue;
                this.maxvalue = nmaxvalue;
                this.offset = noffset;
                this.arrstart = narrstart;
                this.arrend = narrend;
                this.step = nstep;
            }

        }

        public static readonly IList<LookupTable> LookupList = new ReadOnlyCollection<LookupTable>
            (
            new[]
            { 
			           					
                new LookupTable ("Test Mode Count",            null,                 1,            31,           0,         4,       7,          1),  
                new LookupTable ("Test Mode Duration",         null,                 1,            15,           0,         0,       3,          1),
                new LookupTable ("LDSM Limit",                 null,                 1,            7,            0,         2,       4,          1),
                new LookupTable ("LDSM Enable",               "Disable#Enable",      0,            1,            0,         1,       1,          1),    
                new LookupTable ("LDSM Lock",                 "UnLock#Lock",         0,            1,            0,         0,       0,          1),  
      
            }
            );

        #endregion
             
        public frmConfigurationDetails(string configType)
        {
            InitializeComponent();
            readResponse = new string[9];
            FillLDSMControls();
            strFileOpenName = configType;
        }

        private void frmConfigurationDetails_Load(object sender, EventArgs e)
        {
            try
            {

                FillCombo();
                string opentouFilePath = strFileOpenName;
                if (opentouFilePath == "") opentouFilePath = AppDomain.CurrentDomain.BaseDirectory + Utilities.StaticConstants_1Phase.ObjectFile_tempConfig_1P_IEC;
                if (opentouFilePath != "NEW") DispFromFile(opentouFilePath);
                else
                {
                    ResetStatusScreen();
                    ResetsConfigurations();
                    chkSelectALLConfigOption.Checked = false;
                    SelectAllReset(false);
                }
                this.tbConfigMain.SelectedTab = tbGeneral;
            }
            catch (Exception)
            {
               
            }
            
        }

        private void lblWrite_Click(object sender, EventArgs e)
        {

            objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();
            if (!IsAnyOptionSelected())
            {
                MessageBox.Show("Select Atleast One Option from Configuration options To Read!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();
                return;
            }
            chkGeneralSelection.Checked = true; //----------General Configuration must be default selected
            string[] configurationWriteList;
            ResetStatusScreen();
            if (!IsValidatedConfiguration()) return;
            try
            {
                DisplayParameterList objdispara = new DisplayParameterList();


                tsConfiguration.Enabled = false;
                grpConfigDetails.Enabled = false;
                this.Cursor = Cursors.WaitCursor;
                if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return;


                if (chkGeneralSelection.Checked)
                {
                    List<string> getCommandByte =GetGeneralConfigurationProfileBytes(true);
                    configurationWriteList = new string[] { "ConfigurationGeneralProfile_WCommand" };
                    string Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                    if (Writeresponse.IndexOf("Error") >= 0) { PBGeneralConfig.Image = Properties.Resources.Cancel_View; }
                    else PBGeneralConfig.Image = Properties.Resources.Tick_View;
                }

                if (chkDispPushSelection.Checked)
                {
                    Dictionary<string, int> displayPara = objdispara.PushButtonParameters_1PHIEC();
                    List<string> getCommandByte = GetDisplayProfileBytes(lstPushSelect, displayPara, true);
                    configurationWriteList = new string[] { "ConfigurationPushButtonDisplayProfile1_WCommand", "ConfigurationPushButtonDisplayProfile2_WCommand", "ConfigurationPushButtonDisplayProfile3_WCommand", "ConfigurationPushButtonDisplayProfile4_WCommand" };
                    string Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                    if (Writeresponse.IndexOf("Error") >= 0) { PBDispPush.Image = Properties.Resources.Cancel_View; }
                    else PBDispPush.Image = Properties.Resources.Tick_View;


                }


                if (chkdispAutoScrollSelection.Checked)
                {
                    Dictionary<string, int> displayPara = objdispara.PushButtonParameters_1PHIEC();
                    List<string> getCommandByte = GetDisplayProfileBytes(lstScrollSelect, displayPara, true);
                    configurationWriteList = new string[] { "ConfigurationAutoScrollDisplayProfile1_WCommand", "ConfigurationAutoScrollDisplayProfile2_WCommand", "ConfigurationAutoScrollDisplayProfile3_WCommand", "ConfigurationAutoScrollDisplayProfile4_WCommand" };
                    string Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                    if (Writeresponse.IndexOf("Error") >= 0) { PBDispAutoScroll.Image = Properties.Resources.Cancel_View; }
                    else PBDispAutoScroll.Image = Properties.Resources.Tick_View;

                }


                if (chkReadoutConfigSelection.Checked)
                {
                    Dictionary<string, int> displayPara = objdispara.ReadoutParameters_1PHIEC();
                    List<string> getCommandByte = GetDisplayProfileBytes(lstReadoutSelect, displayPara, true);
                    configurationWriteList = new string[] { "ConfigurationReadoutProfile1_WCommand", "ConfigurationReadoutProfile2_WCommand", "ConfigurationReadoutProfile3_WCommand", "ConfigurationReadoutProfile4_WCommand" };
                    string Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                    if (Writeresponse.IndexOf("Error") >= 0) { PBReadoutConfig.Image = Properties.Resources.Cancel_View; return; }
                    else PBReadoutConfig.Image = Properties.Resources.Tick_View;

                }


                if (chkResolutionSelection.Checked)
                {
                    List<string> getCommandByte = GetResolutionConfigurationBytes(true);
                    configurationWriteList = new string[] { "ConfigurationResolution_WCommand" };
                    string Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                    if (Writeresponse.IndexOf("Error") >= 0) { PBResolution.Image = Properties.Resources.Cancel_View; }
                    else PBResolution.Image = Properties.Resources.Tick_View;
                }

                if (chkDemandconfigSelection.Checked)
                {
                    List<string> getCommandByte = GetMDConfigurationBytes(true);
                    configurationWriteList = new string[] { "ConfigurationDemand_WCommand" };
                    string Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                    if (Writeresponse.IndexOf("Error") >= 0) { PBDemand.Image = Properties.Resources.Cancel_View; }
                    else PBDemand.Image = Properties.Resources.Tick_View;
                }

                if (chkTamperConfigSelection.Checked)
                {
                    List<string> getCommandByte = GetTamperConfigurationBytes(true);
                    configurationWriteList = new string[] { "ConfigurationTamperSnap_WCommand" };
                    string Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                    if (Writeresponse.IndexOf("Error") >= 0) { PBTamperConfig.Image = Properties.Resources.Cancel_View; }
                    else PBTamperConfig.Image = Properties.Resources.Tick_View;

                }

                if (ChkWishListProfileSelection.Checked)
                {
                    List<string> getCommandByte = GetWishListConfigurationBytes(true);
                    configurationWriteList = new string[] { "ConfigurationWishlist_WCommand" };
                    string Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                    if (Writeresponse.IndexOf("Error") >= 0) { PBWishList.Image = Properties.Resources.Cancel_View; }
                    else PBWishList.Image = Properties.Resources.Tick_View;

                }

                if (chkLDSMSelection.Checked)
                {
                    List<string> getCommandByte = GetLDSMConfigurationBytes(true);
                    configurationWriteList = new string[] { "ConfigurationLDSM_WCommand" };
                    string Writeresponse = objIECLI.WriteProfileBuffer(configurationWriteList, getCommandByte);
                    if (Writeresponse.IndexOf("Error") >= 0) { PBLDSM.Image = Properties.Resources.Cancel_View; }
                    else PBLDSM.Image = Properties.Resources.Tick_View;

                }

                Application.DoEvents();
                Application.DoEvents();
                //configurationReadList.Add(getConfigurationProfileCommand[packetCount++] + Readresponse);


                //DisplayConfigurations(configurationReadList);
                objIECLI.DisplayStatusMsg("Command Executed !", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objIECLI.IECAssociationDisconnect();
                tsConfiguration.Enabled = true;
                this.Cursor = Cursors.Default;
                grpConfigDetails.Enabled = true;
            }

        }

        private void lblRead_Click(object sender, EventArgs e)
        {
            objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();
            if (!IsAnyOptionSelected())
            {
                MessageBox.Show("Select Atleast One Option from Configuration options To Read!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.DoEvents();
                return;
            }
            chkGeneralSelection.Checked = true;  //----------General Configuration must be default selected
            List<string> configurationReadList = new List<string>();
            ResetStatusScreen();
            try
            {
                ResetsConfigurations();
                tsConfiguration.Enabled = false;
                grpConfigDetails.Enabled = false;
                this.Cursor = Cursors.WaitCursor;
                if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return;
                int packetCount = 0;
                while (getConfigurationProfileCommand.Length > packetCount)
                {
                    string Readresponse = "";
                    switch (getConfigurationProfileCommand[packetCount])
                    {
                        case "ConfigurationGeneralProfile":
                            if (chkGeneralSelection.Checked)
                            {
                                Readresponse = objIECLI.ReadDataBuffer(getConfigurationProfileCommand[packetCount]);
                                if (Readresponse.IndexOf("Error") >= 0) { PBGeneralConfig.Image = Properties.Resources.Cancel_View; return; }
                                else PBGeneralConfig.Image = Properties.Resources.Tick_View;
                            }
                            break;
                        case "ConfigurationPushButtonDisplayProfile1":
                        case "ConfigurationPushButtonDisplayProfile2":
                        case "ConfigurationPushButtonDisplayProfile3":
                            if (chkDispPushSelection.Checked)
                            {
                                Readresponse = objIECLI.ReadDataBuffer(getConfigurationProfileCommand[packetCount]);
                                if (Readresponse.IndexOf("Error") >= 0) { PBDispPush.Image = Properties.Resources.Cancel_View; return; }
                            }
                            break;
                        case "ConfigurationPushButtonDisplayProfile4":
                            if (chkDispPushSelection.Checked)
                            {
                                Readresponse = objIECLI.ReadDataBuffer(getConfigurationProfileCommand[packetCount]);
                                if (Readresponse.IndexOf("Error") >= 0) { PBDispPush.Image = Properties.Resources.Cancel_View; return; }
                                else PBDispPush.Image = Properties.Resources.Tick_View;
                            }
                            break;
                        case "ConfigurationAutoScrollDisplayProfile1":
                        case "ConfigurationAutoScrollDisplayProfile2":
                        case "ConfigurationAutoScrollDisplayProfile3":
                            if (chkdispAutoScrollSelection.Checked)
                            {
                                Readresponse = objIECLI.ReadDataBuffer(getConfigurationProfileCommand[packetCount]);
                                if (Readresponse.IndexOf("Error") >= 0) { PBDispAutoScroll.Image = Properties.Resources.Cancel_View; return; }
                            }
                            break;
                        case "ConfigurationAutoScrollDisplayProfile4":
                            if (chkdispAutoScrollSelection.Checked)
                            {
                                Readresponse = objIECLI.ReadDataBuffer(getConfigurationProfileCommand[packetCount]);
                                if (Readresponse.IndexOf("Error") >= 0) { PBDispAutoScroll.Image = Properties.Resources.Cancel_View; return; }
                                else PBDispAutoScroll.Image = Properties.Resources.Tick_View;
                            }
                            break;
                        case "ConfigurationReadoutProfile1":
                        case "ConfigurationReadoutProfile2":
                        case "ConfigurationReadoutProfile3":
                            if (chkReadoutConfigSelection.Checked)
                            {
                                Readresponse = objIECLI.ReadDataBuffer(getConfigurationProfileCommand[packetCount]);
                                if (Readresponse.IndexOf("Error") >= 0) { PBReadoutConfig.Image = Properties.Resources.Cancel_View; return; }
                            }
                            break;
                        case "ConfigurationReadoutProfile4":
                            if (chkReadoutConfigSelection.Checked)
                            {
                                Readresponse = objIECLI.ReadDataBuffer(getConfigurationProfileCommand[packetCount]);
                                if (Readresponse.IndexOf("Error") >= 0) { PBReadoutConfig.Image = Properties.Resources.Cancel_View; return; }
                                else PBReadoutConfig.Image = Properties.Resources.Tick_View;
                            }
                            break;
                        case "ConfigurationResolution":
                            if (chkResolutionSelection.Checked)
                            {
                                Readresponse = objIECLI.ReadDataBuffer(getConfigurationProfileCommand[packetCount]);
                                if (Readresponse.IndexOf("Error") >= 0) { PBResolution.Image = Properties.Resources.Cancel_View; return; }
                                else PBResolution.Image = Properties.Resources.Tick_View;
                            }
                            break;
                        case "ConfigurationDemand":
                            if (chkDemandconfigSelection.Checked)
                            {
                                Readresponse = objIECLI.ReadDataBuffer(getConfigurationProfileCommand[packetCount]);
                                if (Readresponse.IndexOf("Error") >= 0) { PBDemand.Image = Properties.Resources.Cancel_View; return; }
                                else PBDemand.Image = Properties.Resources.Tick_View;
                            }
                            break;
                        case "ConfigurationTamperSnap":
                            if (chkTamperConfigSelection.Checked)
                            {
                                Readresponse = objIECLI.ReadDataBuffer(getConfigurationProfileCommand[packetCount]);
                                if (Readresponse.IndexOf("Error") >= 0) { PBTamperConfig.Image = Properties.Resources.Cancel_View; return; }
                                else PBTamperConfig.Image = Properties.Resources.Tick_View;
                            }
                            break;

                        case "ConfigurationWishlist":
                            if (ChkWishListProfileSelection.Checked)
                            {
                                Readresponse = objIECLI.ReadDataBuffer(getConfigurationProfileCommand[packetCount]);
                                if (Readresponse.IndexOf("Error") >= 0) { PBWishList.Image = Properties.Resources.Cancel_View; return; }
                                else PBWishList.Image = Properties.Resources.Tick_View;
                            }
                            break;
                        case "ConfigurationLDSM":
                            if (chkLDSMSelection.Checked)
                            {
                                Readresponse = objIECLI.ReadDataBuffer(getConfigurationProfileCommand[packetCount]);
                                if (Readresponse.IndexOf("Error") >= 0) { PBLDSM.Image = Properties.Resources.Cancel_View; return; }
                                else PBLDSM.Image = Properties.Resources.Tick_View;
                            }
                            break;

                    }
                    Application.DoEvents();

                    if (Readresponse.IndexOf("(") >= 0) configurationReadList.Add(getConfigurationProfileCommand[packetCount] + Readresponse.Substring(Readresponse.IndexOf("(")));
                    packetCount++;
                }

                DisplayConfigurations(configurationReadList);
                objIECLI.DisplayStatusMsg("Command Executed !", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objIECLI.IECAssociationDisconnect();
                tsConfiguration.Enabled = true;
                this.Cursor = Cursors.Default;
                grpConfigDetails.Enabled = true;
            }
        }

        private void lblSave_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("For Production Release Configuration, All options Must be Checked !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (chkTamperConfigSelection.Checked) chkGeneralSelection.Checked = true; //----------Some tamper setting is with General config bytes
                if (!IsValidatedConfiguration()) return;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                String strFileName;
                SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
                SaveFileDialog1.Filter = "CFG Files (*.cfg)|*.cfg|All Files (*.*)|*.*";
                SaveFileDialog1.FileName = "IEC_E150_" + System.DateTime.Now.ToString("ddMMHHmmss");
                //if (!IsValidConfigurations()) return;
                DialogResult result = SaveFileDialog1.ShowDialog();
                if (result != DialogResult.OK) return;
                strFileName = SaveFileDialog1.FileName;
                FileStream file1 = new FileStream(strFileName, FileMode.Create);
                StreamWriter wr1 = new StreamWriter(file1);

                string GetCommandValue = GetConfigurationCommandValue(false);
                string[] getTotalCommand = GetCommandValue.Split('\n');
                string dataValue = "<Info>" + "NV Map Code = IECE150-" + (getTotalCommand.Length).ToString("00") + "</Info>";
                wr1.Write(dataValue + GetCommandValue);
                wr1.Close();
                file1.Close();
                objLI.DisplayStatusMsg("File Saved Successfully !", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Save Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblOpen_Click(object sender, EventArgs e)
        {
            try
            {

                objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                openFileDialog1.Filter = "Configuration Files (*.cfg)|*.CFG";
                openFileDialog1.Title = "Please Select Configuration File";
                openFileDialog1.FileName = "";
                string fileName = "";
                if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                fileName = openFileDialog1.FileName;
                DispFromFile(fileName);
                //objIECLI.DisplayStatusMsg("Selected File Uploaded !", false);
                //else objIECLI.DisplayStatusMsg("Unable to upload selected file !", true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void lblNew_Click(object sender, EventArgs e)
        {
            chkSelectALLConfigOption.Checked = true;
            chkSelectALLConfigOption.Checked = false;
            ResetsConfigurations();
        }

        private void lblReset_Click(object sender, EventArgs e)
        {
            AppSettings objappSettings = new AppSettings();
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            chkSelectALLConfigOption.Checked = true; chkSelectALLConfigOption.Checked = false;
            ResetsConfigurations();
            string path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ObjectFile_DefaultConfig_1P_IEC;
            DispFromFile(path);
            objLI.DisplayStatusMsg("Default Configuration Uploaded Successfully !", false);
        }

        private void lblAbort_Click(object sender, EventArgs e)
        {

        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
       
        private void FillCombo()
        {
            int Count = 0;
            try
            {
                do
                {
                    cmbPushDecPlaces.Items.Add(Count.ToString());
                    cmbScrollDecPlaces.Items.Add(Count.ToString());
                    Count++;

                } while (Count <= 2);
                Count = 5;
                do
                {
                    cmbPushDispDigits.Items.Add(Count.ToString());
                    cmbScrollDispDigits.Items.Add(Count.ToString());
                    Count++;
                } while (Count <= 7);

                cmbEnergyReg.Items.Add("6 visible digits, 1 decimal place");
                cmbEnergyReg.Items.Add("6 visible digits, 2 decimal places");
                cmbEnergyReg.Items.Add("7 visible digits, 1 decimal place");
                cmbEnergyReg.Items.Add("7 visible digits, 2 decimal places");

                cmbMDReg.Items.Add("4 visible digits, 1 decimal place");
                cmbMDReg.Items.Add("4 visible digits, 2 decimal places");

                cmbPFDecPts.Items.Add("1");
                cmbPFDecPts.Items.Add("2");

                cmbDemandDecPts.Items.Add("1");
                cmbDemandDecPts.Items.Add("2");

                for (Count = 1; Count <= 12; Count++)
                {
                    cmbPushBillMonth.Items.Add(Count);
                    cmbScrollBillMonth.Items.Add(Count);
                }

                //for (Count = 10; Count <= 30; Count++)
                //{
                //    cmbFraudPenalty.Items.Add(Count);
                //}

                for (Count = 1; Count <= 35; Count++)
                {
                    if(Count<31)
                    cmbFraudLatching.Items.Add(Count);
                    if (Count >= 3 && Count < 5)
                        scr_en_cb.Items.Add(Count);

                    etamper_occ_cb.Items.Add(Count);
                    etamper_res_cb.Items.Add(Count);
                    rev_occ_cb.Items.Add(Count);
                    rev_res_cb.Items.Add(Count);
                    mag_occ_cb.Items.Add(Count);
                    mag_res_cb.Items.Add(Count);
                    sw_occ_cb.Items.Add(Count);
                    sw_res_cb.Items.Add(Count);
                    nd_occ_cb.Items.Add(Count);
                    nd_res_cb.Items.Add(Count);

                }

                cmbPFSelection.Items.Add("UPF");
                cmbPFSelection.Items.Add(".866");

                cmbRefVoltage.Items.Add("230");
                cmbRefVoltage.Items.Add("240");


                //-------------TNEB----------------              
                cmb_ProgDIP.Items.Add("Disabled");
                cmb_ProgDIP.Items.Add("Enabled");

                cmb_ProgDISP.Items.Add("Disabled");
                cmb_ProgDISP.Items.Add("Enabled");

                Count = 8; 
                while(Count <= 15)
                {
                    cmb_HREnabled.Items.Add(Count++);                    
                }
                cmb_RevEnabled.Items.Add("5");
                cmb_RevEnabled.Items.Add("6");
                cmb_RevEnabled.Items.Add("7");
                Count = 1; 
                while (Count <= 30)
                {
                    cmb_HRTimeout.Items.Add(Count++);
                    
                }
                Count = 1;
                //----------------Case Tamper Timeout -----------------------
                cmbCaseTamperTimeout.Items.Clear();
                while (Count <= 15)cmbCaseTamperTimeout.Items.Add(Count++);
                chkCaseTamperTimeout.Checked = false; cmbCaseTamperTimeout.Enabled = false;
                //--------------------------------
                ResetsConfigurations();
                

                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }
       
        private void ResetsConfigurations()
        {
            try
            {
                //-------General Configuration Resets-------------------
                cmbPushDecPlaces.SelectedIndex = 2;
                cmbScrollDecPlaces.SelectedIndex = 2;
                cmbPushDispDigits.SelectedIndex = 2;
                cmbScrollDispDigits.SelectedIndex = 2;
                cmbEnergyReg.SelectedIndex = 0;
                cmbMDReg.SelectedIndex = 0;
                cmbPFDecPts.SelectedIndex = 0;
                cmbDemandDecPts.SelectedIndex = 0;
                cmbPushBillMonth.SelectedIndex = 0;
                cmbScrollBillMonth.SelectedIndex = 0;
                chkTamperIcon2.Checked = true;
                txtPushTimeDuration.Text = "30";
                cmbScrollBillMonth.Text = "6";
                cmbPushBillMonth.Text = "6";
                txtlScrollTimeKWh.Text = "10";
                txtScrollTimeOthers.Text = "10";
                chkPushKWDisplay.Checked = true;
                chkScrollKWDisplay.Checked = true;
                txtBattPowerUp.Text = "5";
                cmbStoredMDValues.Text = "12";
                cmbFraudLatching.Text = "60";
                etamper_occ_cb.Text = "1";
                etamper_res_cb.Text = "1";
                mag_occ_cb.Text = "1";
                mag_res_cb.Text = "1";
                rev_occ_cb.Text = "1";
                rev_res_cb.Text = "1";
                nd_occ_cb.Text = "1";
                nd_res_cb.Text = "1";
                sw_occ_cb.Text = "1";
                sw_res_cb.Text = "1";
                scr_en_cb.Text = "3";
                cmbCaseTamperTimeout.SelectedIndex = 0;

                //-------Display Configuration Resets-------------------
                int rCount = 0;
                FillDisplayParametersList();
                FillReadoutParametersList();
                lblSelectedPushCount.Text = "Selected Parameters : " + lstReadoutSelect.Items.Count.ToString();
                lblSelectedAutoScrollCount.Text = "Selected Parameters : " + lstReadoutSelect.Items.Count.ToString();
                lblSelectedReadoutCounts.Text = "Selected Parameters : " + lstReadoutSelect.Items.Count.ToString();

                //-------Demand Configuration Resets-------------------
                rdInterval15.Checked = true;
                cmbStoredMDValues.SelectedIndex = 0;
                rdAutoBilling.Checked = true;
                rd_everyMonth.Checked = true;
                rd_EvenMonth.Checked = false;
                rd_oddMonth.Checked = false;
                rdProgBilling.Checked = false;
                cmbBillDate.SelectedIndex = 0;
                cmbBillHour.SelectedIndex = 0;
                cmbBillMin.SelectedIndex = 0;
                cmb_ProgDIP.SelectedIndex = 0;
                cmb_ProgDISP.SelectedIndex = 0;

                //-------Tamper Configuration Resets-------------------
                CheckBox[] chkBox = new CheckBox[8] { chkTamperIcon1, chkTamperIcon3, chkTamperIcon4, chkTamperIcon5, chkTamperIcon6, chkTamperIcon7, chkTamperIcon8, chkTamperIconESD };
                for (rCount = 0; rCount <= 7; rCount++) { chkBox[rCount].Checked = false; }
                chkTamperIcon2.Checked = true;
                chkToggleDisplay.Checked = false;
                chkBox = new CheckBox[4] { chkTamperIcon9, chkTamperIcon10, chkTamperIcon11, chkTamperIconLatchESD };
                for (rCount = 0; rCount <= 3; rCount++) { chkBox[rCount].Checked = false; }
                chkChargeMagneticTamp.Checked = true;
                chkBox = new CheckBox[8] { chkChargeEarthTamp, chkChargeReverseTamp, chkACPI, chkDCPI, chkLowMains, chkTimerSwitch, chkVarResistance, chkESDEnable };
                for (rCount = 0; rCount <= 7; rCount++) { chkBox[rCount].Checked = false; }
               

                cmbPFSelection.SelectedIndex = 0;
                cmbRefVoltage.SelectedIndex = 0;
                cmbFraudLatching.SelectedIndex = 0;

                //-------Wishlist Configuration Resets-------------------
                chkMagneticTamperSnapshot.Checked = false;
                chkEarthTamperSnapshot.Checked = false;
                chkSingleWireTamperSnapshot.Checked = false;
                chkReverseTamperSnapshot.Checked = false;
                chkNeutralTamperSnapshot.Checked = false;
                chkESDSnapshot.Checked = false;
                chkLowPFTamperSnapshot.Checked = false;
                chkOverloadTamperSnapshot.Checked = false;
                chkCoverOpenSnapShot.Checked = false;
                chkLowVoltageTamperSnapshot.Checked = false;
                signon_cb.Checked = false;
                etamper_occ_cb.SelectedIndex = 0;
                etamper_res_cb.SelectedIndex = 0;
                mag_occ_cb.SelectedIndex = 0;
                mag_res_cb.SelectedIndex = 0;
                rev_occ_cb.SelectedIndex = 0;
                rev_res_cb.SelectedIndex = 0;
                nd_occ_cb.SelectedIndex = 0;
                nd_res_cb.SelectedIndex = 0;
                sw_occ_cb.SelectedIndex = 0;
                sw_res_cb.SelectedIndex = 0;
                chkReverseMode.Checked = true;
                chkScrollMode.Checked = true;
                cmb_HREnabled.SelectedIndex = 2;
                cmb_RevEnabled.SelectedIndex = 0;
                cmb_HRTimeout.SelectedIndex = 29;
                scr_en_cb.SelectedIndex = 0;

                //-------LDSM Configuration Resets-------------------
                comboBox_SWTDialTestDuration.SelectedIndex = 0;
                comboBox_SWTNoOfTests.SelectedIndex = 0;
                cmbldsmlimit.SelectedIndex = 0;
                cmbldsmenable.SelectedIndex = 1;
                if (lstReadoutTotal.Items.Count > 0) lstReadoutTotal.SelectedIndex = 0;
                if (lstPushTotal.Items.Count > 0) lstPushTotal.SelectedIndex = 0;
                if (lstScrollTotal.Items.Count > 0) lstScrollTotal.SelectedIndex = 0;
                tbConfigMain.SelectedTab = tbGeneral;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        public string CalBcc(string RecInpData)
        {
            try
            {
                char[] _hexChars = new char[] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'D', 'E', 'F' };
                int Bcc = 0;
                int countbyt = 0;
                string TempStr = "";
                while (countbyt < RecInpData.Length)
                {

                    TempStr += System.Convert.ToChar(System.Convert.ToUInt32(RecInpData.Substring(countbyt, 2), 16)).ToString(); ;
                    countbyt += 2;
                }
                countbyt = 0;
                System.Text.ASCIIEncoding encoding = new System.Text.ASCIIEncoding();
                Byte[] bytes = encoding.GetBytes(TempStr);
                foreach (byte b in bytes)
                {
                    if (countbyt <= RecInpData.Length) Bcc = Bcc ^ b;
                    countbyt++;
                }
                string retval = _hexChars[Bcc / 16].ToString() + _hexChars[Bcc % 16].ToString();

                return retval;
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return "False";
            }
        }
       
        private bool IsValidatedConfiguration()
        {
            try
            {
                if (chkDispPushSelection.Checked)
                {
                    if (lstPushSelect.Items.Count < 0 || lstPushSelect.Items.Count > 64)
                    {
                        MessageBox.Show("Selected Push Button Display Parameters Should be between 1-64 !" + "\r\n" + "Please Add/Remove the Selected Parameters!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                }
                if (chkdispAutoScrollSelection.Checked)
                {
                    if (lstScrollSelect.Items.Count < 0 || lstScrollSelect.Items.Count > 64)
                    {
                        MessageBox.Show("Selected Auto Scroll Display Parameters Should be betewen 1-64 !" + "\r\n" + "Please Add/Remove the Selected Parameters!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                }
                if (chkReadoutConfigSelection.Checked)
                {
                    if (lstReadoutSelect.Items.Count < 0 || lstReadoutSelect.Items.Count > 64)
                    {
                        MessageBox.Show("Selected Readout Parameters Should be between 1-64 !" + "\r\n" + "Please Add/Remove the Selected Parameters!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                }
                if (chkGeneralSelection.Checked)
                {
                    if (txtBattPowerUp.Text == "")
                    {
                        tbConfigMain.SelectedTab = tbGeneral;
                        txtBattPowerUp.Focus();
                        MessageBox.Show("Time for meter to be powered up on battery cannot be left blank!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        Application.DoEvents();
                        return false;
                    }
                    if (Convert.ToInt16(txtBattPowerUp.Text) < 1 || Convert.ToInt16(txtBattPowerUp.Text) > 120)
                    {
                        tbConfigMain.SelectedTab = tbGeneral;
                        txtBattPowerUp.Focus();
                        MessageBox.Show("Time for meter to be powered up on battery can only be between 1-120 seconds!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        Application.DoEvents();
                        return false;
                    }

                    //Push Time Duration
                    if (txtPushTimeDuration.Text == "")
                    {
                        tbConfigMain.SelectedTab = tbPushButton;
                        txtPushTimeDuration.Focus();
                        MessageBox.Show("Time out duration in Push Button mode cannot be left blank!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        Application.DoEvents();
                        return false;
                    }
                    if (Convert.ToInt16(txtPushTimeDuration.Text) < 2 || Convert.ToInt16(txtPushTimeDuration.Text) > 240)
                    {
                        tbConfigMain.SelectedTab = tbPushButton;
                        txtPushTimeDuration.Focus();
                        MessageBox.Show("Time out duration in Push Button mode can only be between 2-240 seconds!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        Application.DoEvents();
                        return false;
                    }
                    //Auto Scroll Duration
                    if (txtlScrollTimeKWh.Text == "")
                    {
                        tbConfigMain.SelectedTab = tbAutoScroll;
                        txtlScrollTimeKWh.Focus();
                        MessageBox.Show("Scroll Time Duration for Cumulative KWh cannot be left blank!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        Application.DoEvents();
                        return false;
                    }
                    if (Convert.ToInt16(txtlScrollTimeKWh.Text) < 1 || Convert.ToInt16(txtlScrollTimeKWh.Text) > 30)
                    {
                        tbConfigMain.SelectedTab = tbAutoScroll;
                        txtlScrollTimeKWh.Focus();
                        MessageBox.Show("Scroll Time Duration for Cumulative KWh can only be between 1-30 seconds!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        Application.DoEvents();
                        return false;
                    }
                    if (txtScrollTimeOthers.Text == "")
                    {
                        tbConfigMain.SelectedTab = tbAutoScroll;
                        txtScrollTimeOthers.Focus();
                        MessageBox.Show("Scroll Time Duration for parameters cannot be left blank!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        Application.DoEvents();
                        return false;
                    }
                    if (Convert.ToInt16(txtScrollTimeOthers.Text) < 1 || Convert.ToInt16(txtScrollTimeOthers.Text) > 30)
                    {
                        tbConfigMain.SelectedTab = tbAutoScroll;
                        txtScrollTimeOthers.Focus();
                        MessageBox.Show("Scroll Time Duration for parameters can only be between 1-30 seconds!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        Application.DoEvents();
                        return false;
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void frmConfigurationDetails_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                string fileName = AppDomain.CurrentDomain.BaseDirectory + Utilities.StaticConstants_1Phase.ObjectFile_tempConfig_1P_IEC;   
                FileStream file1 = new FileStream(fileName, FileMode.Create);
                StreamWriter wr1 = new StreamWriter(file1);                
                string GetCommandValue = GetConfigurationCommandValue(true);
                string[] getTotalCommand = GetCommandValue.Split('\n');
                string dataValue = "<Info>" + "NV Map Code = IECE150-" + (getTotalCommand.Length).ToString("00") + "</Info>";
                wr1.Write(dataValue + GetCommandValue);
                wr1.Close();
                file1.Close();                
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
           
        }

        #region ControlEvents


        private void TamperSWRefVolt_MouseHover(object sender, EventArgs e)
        {
            toolTip2.SetToolTip(TamperSWRefVolt, "If Checked then SW Voltage shall be 250V else Ref Voltage");

        }

        private void TMF_CB_MouseHover(object sender, EventArgs e)
        {
            toolTip2.SetToolTip(TMF_CB, "Display Parameter Timeout in normal mode will be 2 times the programmed value");

        }

        private void chkReverseMode_CheckedChanged(object sender, EventArgs e)
        {
            if (chkReverseMode.Checked == true)
                cmb_RevEnabled.Enabled = true;
            else
                cmb_RevEnabled.Enabled = false;
        }

        private void chkScrollMode_CheckedChanged(object sender, EventArgs e)
        {
            if (chkScrollMode.Checked == true)
                scr_en_cb.Enabled = true;
            else
                scr_en_cb.Enabled = false;
        }

        private void chkCaseTamperTimeout_CheckedChanged(object sender, EventArgs e)
        {
            cmbCaseTamperTimeout.Enabled = chkCaseTamperTimeout.Checked;
        }


        private void chkSelectALLConfigOption_CheckedChanged(object sender, EventArgs e)
        {
            SelectAllReset(chkSelectALLConfigOption.Checked);

        }

        private void SelectAllReset(bool selectAllStatus)
        {
            Control.ControlCollection objselectedOption = this.grpConfigOptions.Controls;
            foreach (Control C in objselectedOption)
            {
                try
                {
                    ((CheckBox)C).Checked = selectAllStatus;
                }
                catch (Exception)
                {
                }
            }
        }

        private void txtBattPowerUp_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 48 && e.KeyChar <= 57) || e.KeyChar == 8) { }
            else { e.KeyChar = Convert.ToChar(0); }
        }

        private void txtPushTimeDuration_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 48 && e.KeyChar <= 57) || e.KeyChar == 8) { }
            else { e.KeyChar = Convert.ToChar(0); }
        }

        private void txtlScrollTimeKWh_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 48 && e.KeyChar <= 57) || e.KeyChar == 8) { }
            else { e.KeyChar = Convert.ToChar(0); }
        }

        private void txtScrollTimeOthers_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 48 && e.KeyChar <= 57) || e.KeyChar == 8) { }
            else { e.KeyChar = Convert.ToChar(0); }
        }

        private void MoveAll(ListBox lstTotal, ListBox lstSelect, Dictionary<string, int> paraList)
        {
            lstSelect.Items.Clear();
            string[] ParameterValue = paraList.Keys.ToArray();
            int ItemIndex = 0;
            while (ItemIndex < ParameterValue.Length)
            {
                lstSelect.Items.Add(ParameterValue[ItemIndex++]);
            }
            if (tbConfigMain.SelectedTab == tbReadout) { lstTotal.Items.Clear(); lblSelectedReadoutCounts.Text = "Selected Parameters : " + lstSelect.Items.Count.ToString(); }
            else if (tbConfigMain.SelectedTab == tbAutoScroll) { lblSelectedAutoScrollCount.Text = "Selected Parameters : " + lstSelect.Items.Count.ToString(); }
            else if (tbConfigMain.SelectedTab == tbPushButton) { lblSelectedPushCount.Text = "Selected Parameters : " + lstSelect.Items.Count.ToString(); }

        }

        private void MoveItem(ListBox lstTotal, ListBox lstSelect)
        {
            const int lstCountMax = 64;
            if (lstSelect.Items.Count >= lstCountMax)
            {
                MessageBox.Show("You Cann't Select More Than 64 Parameter", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (lstTotal.SelectedItems.Count <= 1) lstTotal.SelectionMode = SelectionMode.One;
            else lstTotal.SelectionMode = SelectionMode.MultiExtended;
            if (lstTotal.SelectedItems.Count <= 0) { lstTotal.SelectedIndex = 0; return; }
            if (lstTotal.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please selected an items to Move !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Application.DoEvents();
                return;
            }
            if (lstSelect.Items.Count >= lstTotal.Items.Count)
            {
                MessageBox.Show("Number of selected items cannot exceeed the total number of items", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Application.DoEvents();
                return;
            }
            if (lstTotal.SelectedItems.Count > lstCountMax)
            {
                MessageBox.Show("Maximum Parameter configuration count cannot exceed 64", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Application.DoEvents();
                //statusStrip1.ForeColor = Color.Red;
                //statusStrip1.Text = "Maximum Parameters configuration count cannot exceed 64";
                return;

            }
            int lstAllIdx = lstTotal.SelectedIndex + 1;
            int SelectedIdx = lstSelect.SelectedIndex;
            if (lstTotal.SelectedItems.Count < 0) { lstTotal.SelectedIndex = 0; return; }
            foreach (object item in lstTotal.SelectedItems)
            {
                if (lstSelect.SelectedIndex >= 0) lstSelect.Items.Insert(++SelectedIdx, item);
                else lstSelect.Items.Add(item);
            }
            lstTotal.SelectedIndex = -1;
            lstSelect.SelectedIndex = -1;
            if (lstSelect.Items.Count >= SelectedIdx) lstSelect.SelectedIndex = SelectedIdx;
            if (lstAllIdx < lstTotal.Items.Count) lstTotal.SelectedIndex = lstAllIdx;
            if (tbConfigMain.SelectedTab == tbReadout) { lstTotal.Items.Clear(); lblSelectedReadoutCounts.Text = "Selected Parameters : " + lstSelect.Items.Count.ToString(); }
            else if (tbConfigMain.SelectedTab == tbAutoScroll) { lblSelectedAutoScrollCount.Text = "Selected Parameters : " + lstSelect.Items.Count.ToString(); }
            else if (tbConfigMain.SelectedTab == tbPushButton) { lblSelectedPushCount.Text = "Selected Parameters : " + lstSelect.Items.Count.ToString(); }

            lstTotal.Focus();

        }

        private void RemoveItem(ListBox lstTotal, ListBox lstSelect)
        {
            int lstselectedIdx = lstSelect.SelectedIndex;
            if (lstSelect.SelectedItems.Count == 0 && lstSelect.Items.Count > 0) { lstSelect.SelectedIndex = 0; return; }
            while (lstSelect.SelectedIndices.Count > 0)
            {
                lstSelect.Items.RemoveAt(lstSelect.SelectedIndex);
            }
            if (lstSelect.Items.Count > lstselectedIdx) lstSelect.SelectedIndex = lstselectedIdx;
            else if (lstSelect.Items.Count >= 1) lstSelect.SelectedIndex = lstSelect.Items.Count - 1;
            if (tbConfigMain.SelectedTab == tbReadout) { lstTotal.Items.Clear(); lblSelectedReadoutCounts.Text = "Selected Parameters : " + lstSelect.Items.Count.ToString(); }
            else if (tbConfigMain.SelectedTab == tbAutoScroll) { lblSelectedAutoScrollCount.Text = "Selected Parameters : " + lstSelect.Items.Count.ToString(); }
            else if (tbConfigMain.SelectedTab == tbPushButton) { lblSelectedPushCount.Text = "Selected Parameters : " + lstSelect.Items.Count.ToString(); }

            lstSelect.Focus();
        }

        private void DisplayRemovedData(ListBox lstSelect, ListBox lstTotal)
        {
            try
            {
                lstReadoutTotal.Items.Clear();
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> readoutPara = objdispara.ReadoutParameters_1PHIEC();
                string[] ParameterValue = readoutPara.Keys.ToArray();
                int ItemIndex = 0;
                string[] readoutParameterValue = readoutPara.Keys.ToArray();
                while (ItemIndex < readoutParameterValue.Length)
                {
                    if (!lstSelect.Items.Contains(readoutParameterValue[ItemIndex])) lstReadoutTotal.Items.Add(readoutParameterValue[ItemIndex]);
                    ItemIndex++;
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void RemoveAll(ListBox lstTotal, ListBox lstSelect)
        {

            lstSelect.Items.Clear();
            if (lstSelect == lstReadoutSelect)
            {
                lstTotal.Items.Clear();
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> readoutPara = objdispara.ReadoutParameters_1PHIEC();
                int ItemIndex = 0;
                string[] readoutParameterValue = readoutPara.Keys.ToArray();
                while (ItemIndex < readoutParameterValue.Length)
                {
                    lstReadoutTotal.Items.Add(readoutParameterValue[ItemIndex++]);
                }
            }

        }

        private void btnPushMove_Click(object sender, EventArgs e)
        {
            MoveItem(lstPushTotal, lstPushSelect);
        }

        private void btnPushMoveAll_Click(object sender, EventArgs e)
        {
            DisplayParameterList objdispara = new DisplayParameterList();
            MoveAll(lstPushTotal, lstPushSelect, objdispara.PushButtonParameters_1PHIEC());
        }

        private void btnPushRemove_Click(object sender, EventArgs e)
        {
            RemoveItem(lstPushTotal, lstPushSelect);
        }

        private void btnPushRemoveAll_Click(object sender, EventArgs e)
        {
            RemoveAll(lstPushTotal, lstPushSelect);
            if (lstPushTotal.Items.Count > 0) lstPushTotal.SelectedIndex = 0;
            lblSelectedPushCount.Text = "Selected Parameters : " + lstPushSelect.Items.Count.ToString();
        }

        private void btnScMove_Click(object sender, EventArgs e)
        {
            MoveItem(lstScrollTotal, lstScrollSelect);
        }

        private void btnScMoveAll_Click(object sender, EventArgs e)
        {
            DisplayParameterList objdispara = new DisplayParameterList();
            MoveAll(lstScrollTotal, lstScrollSelect, objdispara.PushButtonParameters_1PHIEC());
        }

        private void btmScRemove_Click(object sender, EventArgs e)
        {
            RemoveItem(lstScrollTotal, lstScrollSelect);
        }

        private void btnScRemoveAll_Click(object sender, EventArgs e)
        {
            RemoveAll(lstScrollTotal, lstScrollSelect);
            if (lstScrollTotal.Items.Count > 0) lstScrollTotal.SelectedIndex = 0;
            lblSelectedAutoScrollCount.Text = "Selected Parameters : " + lstScrollSelect.Items.Count.ToString();
        }

        private void btnReadMove_Click(object sender, EventArgs e)
        {
            if (lstReadoutSelect.Items.Count >= 64)
            {
                MessageBox.Show("You Cann't Select More Than 64 Parameter", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (lstReadoutTotal.SelectedItems.Count <= 0) { lstReadoutTotal.SelectedIndex = 0; return; }
            foreach (object item in lstReadoutTotal.SelectedItems)
            {
                lstReadoutSelect.Items.Add(item);//parameters[count].Substring(parameters[count].IndexOf(",") + 1);
            }
            foreach (object item in lstReadoutSelect.Items)
            {
                lstReadoutTotal.Items.Remove(item);
            }
            if (lstReadoutTotal.Items.Count >= 1)
            { lstReadoutTotal.SelectedIndex = 0; }
            lblSelectedReadoutCounts.Text = "Selected Parameters : " + lstReadoutSelect.Items.Count.ToString();
            lstReadoutTotal.Focus();
        }

        private void btnReadMoveAll_Click(object sender, EventArgs e)
        {
            DisplayParameterList objdispara = new DisplayParameterList();
            MoveAll(lstReadoutTotal, lstReadoutSelect, objdispara.ReadoutParameters_1PHIEC());
        }

        private void btnReadRemove_Click(object sender, EventArgs e)
        {
            if (lstReadoutSelect.Items.Count <= 0) return;
            if (lstReadoutSelect.SelectedItems.Count <= 0) { lstReadoutSelect.SelectedIndex = 0; return; }
            while (lstReadoutSelect.SelectedItems.Count > 0)
            {
                lstReadoutSelect.Items.Remove(lstReadoutSelect.SelectedItems[0]);
            }
            DisplayRemovedData(lstReadoutSelect, lstReadoutTotal);
            if (lstReadoutSelect.Items.Count > 0) lstReadoutSelect.SelectedIndex = 0;
            lblSelectedReadoutCounts.Text = "Selected Parameters : " + lstReadoutSelect.Items.Count.ToString();
            lstReadoutSelect.Focus();
        }

        private void btnReadRemoveAll_Click(object sender, EventArgs e)
        {
            RemoveAll(lstReadoutTotal, lstReadoutSelect);
            if (lstReadoutTotal.Items.Count > 0) lstReadoutTotal.SelectedIndex = 0;
            lblSelectedReadoutCounts.Text = "Selected Parameters : " + lstReadoutSelect.Items.Count.ToString();
        }

        private void rdAutoBilling_CheckedChanged(object sender, EventArgs e)
        {
            if (rdAutoBilling.Checked)
            {
                pnProgrammableBilling.Enabled = false;
                if (lstReadoutTotal.Items.IndexOf("Programmed bill day/time") >= 0)
                { lstReadoutTotal.Items.Remove("Programmed bill day/time"); }
                if (lstReadoutSelect.Items.IndexOf("Programmed bill day/time") >= 0)
                { lstReadoutSelect.Items.Remove("Programmed bill day/time"); }
            }
            else
            {
                pnProgrammableBilling.Enabled = true;
                if (lstReadoutTotal.Items.IndexOf("Programmed bill day/time") < 0)
                { lstReadoutTotal.Items.Add("Programmed bill day/time"); }

            }
        }

        private void rdProgBilling_CheckedChanged(object sender, EventArgs e)
        {
            if (rdProgBilling.Checked)
            {
                pnProgrammableBilling.Enabled = true;
                if (lstReadoutTotal.Items.IndexOf("Programmed bill day/time") < 0)
                { lstReadoutTotal.Items.Add("Programmed bill day/time"); }

            }
            else
            {
                pnProgrammableBilling.Enabled = false;
                if (lstReadoutTotal.Items.IndexOf("Programmed bill day/time") >= 0)
                { lstReadoutTotal.Items.Remove("Programmed bill day/time"); }

            }
        }

        private void MoveLstItemsUp(ListBox lstselected)
        {
            try
            {
                if (lstselected.SelectedItems.Count > 0)
                {
                    object selected = lstselected.SelectedItem;
                    int indx = lstselected.Items.IndexOf(selected);
                    int totl = lstselected.Items.Count;

                    if (indx == 0)
                    {
                        return;
                        //-------------if want Circular Move then code are as--------
                        //lstPushSelect.Items.Remove(selected);
                        //lstPushSelect.Items.Insert(totl - 1, selected);
                        //lstPushSelect.SetSelected(totl - 1, true);
                        //------------------------------------------------------------
                    }
                    else
                    {
                        lstselected.Items.Remove(selected);
                        lstselected.Items.Insert(indx - 1, selected);
                        lstselected.SetSelected(indx - 1, true);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable To Move Item", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void MoveLstItemsDown(ListBox lstselected)
        {
            try
            {
                if (lstselected.SelectedItems.Count > 0)
                {
                    object selected = lstselected.SelectedItem;
                    int indx = lstselected.Items.IndexOf(selected);
                    int totl = lstselected.Items.Count;

                    if (indx == totl - 1)
                    {
                        return;
                        //-------------if want Circular Move then code are as--------
                        //lstselected.Items.Remove(selected);
                        //lstselected.Items.Insert(0, selected);
                        //lstselected.SetSelected(0, true);
                        //-----------------------------------------------------------
                    }
                    else
                    {
                        lstselected.Items.Remove(selected);
                        lstselected.Items.Insert(indx + 1, selected);
                        lstselected.SetSelected(indx + 1, true);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable To Move Item", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void btn_pushMoveUP_Click(object sender, EventArgs e)
        {
            MoveLstItemsUp(lstPushSelect);
        }

        private void btn_pushMoveDown_Click(object sender, EventArgs e)
        {
            MoveLstItemsDown(lstPushSelect);
        }

        private void btn_AutoMoveUP_Click(object sender, EventArgs e)
        {
            MoveLstItemsUp(lstScrollSelect);
        }

        private void btn_ReadMoveUp_Click(object sender, EventArgs e)
        {
            MoveLstItemsUp(lstReadoutSelect);
        }

        private void btn_ReadMoveDown_Click(object sender, EventArgs e)
        {
            MoveLstItemsDown(lstReadoutSelect);
        }

        private void btn_AutoMoveDown_Click(object sender, EventArgs e)
        {
            MoveLstItemsDown(lstScrollSelect);
        }

        private void lstPushTotal_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstPushTotal.SelectionMode = SelectionMode.MultiExtended;
        }

        private void lstScrollTotal_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstScrollTotal.SelectionMode = SelectionMode.MultiExtended;
        }

        private void lstReadoutTotal_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstReadoutTotal.SelectionMode = SelectionMode.MultiExtended;
        }

        private void chkGeneralSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkGeneralSelection.Checked) this.tbConfigMain.SelectedTab = tbGeneral;
        }

        private void chkDispPushSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDispPushSelection.Checked) this.tbConfigMain.SelectedTab = tbPushButton;
        }

        private void chkdispAutoScrollSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdispAutoScrollSelection.Checked) this.tbConfigMain.SelectedTab = tbAutoScroll;
        }

        private void chkReadoutConfigSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkReadoutConfigSelection.Checked) this.tbConfigMain.SelectedTab = tbReadout;
        }

        private void chkResolutionSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkResolutionSelection.Checked) this.tbConfigMain.SelectedTab = tbResolution;
        }

        private void chkDemandconfigSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDemandconfigSelection.Checked) this.tbConfigMain.SelectedTab = tbDemand;
        }

        private void chkTamperConfigSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTamperConfigSelection.Checked) this.tbConfigMain.SelectedTab = tbTamper;
        }

        private void ChkWishListProfileSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkWishListProfileSelection.Checked) this.tbConfigMain.SelectedTab = tbWishlist;
        }

        private void chkLDSMSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (chkLDSMSelection.Checked) this.tbConfigMain.SelectedTab = tbLDSM;
        }

        #endregion
       
        private bool DisplayConfigurations(List<string> readoutdisplayList)
        {
             
            int packetCount = 0;
            string paraConfigurationGeneralProfile="";
            string paraConfigurationPushButtonDisplayProfile="";
            string paraConfigurationAutoScrollDisplayProfile="";
            string paraConfigurationReadoutProfile="";
            string paraConfigurationResolution="";
            string paraConfigurationDemand="";
            string paraConfigurationTamperSnap="";
            string paraConfigurationLDSM="";
            string paraConfigurationWishlist="";
            while (readoutdisplayList.Count > packetCount)
            {
                    string configData = objiecCmmmethod.GetMattachedRecords(readoutdisplayList[packetCount]);
                    //MatchCollection matchesAll = Regex.Matches(readoutdisplayList[packetCount], regexReadout, RegexOptions.Multiline | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);
                    //string[] DataValuelist = new string[matchesAll.Count];
                    //int dataIndex = 0;
                    //foreach (Match match in matchesAll) { GroupCollection groups = match.Groups; DataValuelist[dataIndex++] = groups["0"].Value; }
                    if (configData.Length > 0)
                    {
                        string commandType = readoutdisplayList[packetCount].Substring(0, readoutdisplayList[packetCount].IndexOf("("));
                        switch (commandType)
                        {
                            case "ConfigurationGeneralProfile":
                                paraConfigurationGeneralProfile = configData;
                                break;
                            case "ConfigurationPushButtonDisplayProfile1":
                            case "ConfigurationPushButtonDisplayProfile2":
                            case "ConfigurationPushButtonDisplayProfile3":
                            case "ConfigurationPushButtonDisplayProfile4":
                                paraConfigurationPushButtonDisplayProfile += configData;
                                break;
                            case "ConfigurationAutoScrollDisplayProfile1":
                            case "ConfigurationAutoScrollDisplayProfile2":
                            case "ConfigurationAutoScrollDisplayProfile3":
                            case "ConfigurationAutoScrollDisplayProfile4":
                                paraConfigurationAutoScrollDisplayProfile += configData;
                                break;
                            case "ConfigurationReadoutProfile1":
                            case "ConfigurationReadoutProfile2":
                            case "ConfigurationReadoutProfile3":
                            case "ConfigurationReadoutProfile4":
                                paraConfigurationReadoutProfile += configData;
                                break;
                            case "ConfigurationResolution":
                                paraConfigurationResolution = configData;
                                break;
                            case "ConfigurationDemand":
                                paraConfigurationDemand = configData;
                                break;
                            case "ConfigurationTamperSnap":
                                paraConfigurationTamperSnap = configData;
                                break;
                            case "ConfigurationLDSM":
                                paraConfigurationLDSM = configData;
                                break;
                            case "ConfigurationWishlist":
                                paraConfigurationWishlist = configData;
                                break;

                        }
                    }
                    packetCount++;
                
            }
            if (paraConfigurationGeneralProfile.Length > 0) { DisplayGeneralConfig(paraConfigurationGeneralProfile); this.tbConfigMain.SelectedTab = tbGeneral; }
            if (paraConfigurationPushButtonDisplayProfile.Length > 0) { ShowReadoutAndDisplayConfig(paraConfigurationPushButtonDisplayProfile, lstPushSelect, lstPushTotal, objdispara.PushButtonParameters_1PHIEC()); lblSelectedPushCount.Text = "Selected Parameters : " + lstPushSelect.Items.Count.ToString(); this.tbConfigMain.SelectedTab = tbPushButton; }
            if (paraConfigurationAutoScrollDisplayProfile.Length > 0) { ShowReadoutAndDisplayConfig(paraConfigurationAutoScrollDisplayProfile, lstScrollSelect, lstScrollTotal, objdispara.PushButtonParameters_1PHIEC()); lblSelectedAutoScrollCount.Text = "Selected Parameters : " + lstScrollSelect.Items.Count.ToString(); this.tbConfigMain.SelectedTab = tbAutoScroll; }
            if (paraConfigurationReadoutProfile.Length > 0) { ShowReadoutAndDisplayConfig(paraConfigurationReadoutProfile, lstReadoutSelect, lstReadoutTotal, objdispara.ReadoutParameters_1PHIEC()); lblSelectedReadoutCounts.Text = "Selected Parameters : " + lstReadoutSelect.Items.Count.ToString(); this.tbConfigMain.SelectedTab = tbReadout; }
            if (paraConfigurationResolution.Length > 0) {DisplayResolution(paraConfigurationResolution);this.tbConfigMain.SelectedTab = tbResolution; }
            if (paraConfigurationDemand.Length > 0) {DisplayMDConfig(paraConfigurationDemand);this.tbConfigMain.SelectedTab = tbDemand; }
            if (paraConfigurationTamperSnap.Length > 0){ DisplayTamperConfig(paraConfigurationTamperSnap);this.tbConfigMain.SelectedTab = tbTamper; }            
            if (paraConfigurationWishlist.Length > 0) { DisplayWishListConfig(paraConfigurationWishlist); this.tbConfigMain.SelectedTab = tbWishlist; }
            if (paraConfigurationLDSM.Length > 0) { DisplayLDSMConfig(paraConfigurationLDSM); this.tbConfigMain.SelectedTab = tbLDSM; }
            return true;
        }

        private void DisplayGeneralConfig(string genData)
        {
            try
            {
                if (genData.Length >= 24)
                {
                    //genData = genData.Substring(genData.IndexOf("(") + 1, 24);
                    string binaryval = Convert.ToString(Convert.ToInt32(genData.Substring(0, 2), 16), 2);//decimal to binary
                    while (binaryval.Length < 8) { binaryval = "0" + binaryval; }
                    CheckBox[] chkBox = new CheckBox[8] { chkTamperIcon8, chkTamperIcon7, chkTamperIcon6, chkTamperIcon5, chkTamperIcon4, chkTamperIcon1, chkTamperIcon3, chkTamperIcon2 };
                    int count = 0;
                    for (count = 0; count <= 7; count++)
                    {
                        if (binaryval.Substring(count, 1) == "1") { chkBox[count].Checked = true; }
                        else { chkBox[count].Checked = false; }
                    }
                    //-------------TNEB-----------------------
                    string FieldCfg = Convert.ToString(Convert.ToInt32(genData.Substring(2, 2), 16), 2);//decimal to binary
                    while (FieldCfg.Length < 8) { FieldCfg = "0" + FieldCfg; }
                    if (FieldCfg.Substring(7, 1) == "0") cmb_ProgDIP.SelectedIndex = 0;
                    else cmb_ProgDIP.SelectedIndex = 1;
                    if (FieldCfg.Substring(6, 1) == "0") cmb_ProgDISP.SelectedIndex = 0;
                    else cmb_ProgDISP.SelectedIndex = 1;
                    //----------------------------------------

                    binaryval = Convert.ToString(Convert.ToInt32(genData.Substring(4, 2), 16), 2);
                    while (binaryval.Length < 8) { binaryval = "0" + binaryval; }
                    if (binaryval.Substring(7, 1) == "1") { chkEnLeadZero.Checked = true; }
                    else { chkEnLeadZero.Checked = false; }
                    if (binaryval.Substring(6, 1) == "1") { cmbDemandDecPts.SelectedIndex = 1; }
                    else { cmbDemandDecPts.SelectedIndex = 0; }
                    if (binaryval.Substring(5, 1) == "1") { cmbPFDecPts.SelectedIndex = 1; }
                    else { cmbPFDecPts.SelectedIndex = 0; }

                    if (binaryval.Substring(0, 1) == "1")chkTamperIconESD.Checked = true;
                    else chkTamperIconESD.Checked = false;
                     
                    string hexValforCasetimeout = Convert.ToString(Convert.ToInt32(binaryval.Substring(1, 4), 2), 16);
                    int decValueforCaseTimeout = Convert.ToInt32(hexValforCasetimeout, 16);
                    if (decValueforCaseTimeout > 0) { chkCaseTamperTimeout.Checked = true; cmbCaseTamperTimeout.Text = decValueforCaseTimeout.ToString(); }
                    else { chkCaseTamperTimeout.Checked = false; }

                    int decValue = Convert.ToInt32(genData.Substring(6, 2), 16);
                    txtPushTimeDuration.Text = decValue.ToString();

                    binaryval = Convert.ToString(Convert.ToInt32(genData.Substring(8, 2), 16), 2);
                    while (binaryval.Length < 8) { binaryval = "0" + binaryval; }
                    string hexVal = Convert.ToString(Convert.ToInt32(binaryval.Substring(0, 4), 2), 16);
                    decValue = Convert.ToInt32(hexVal, 16);
                    cmbScrollBillMonth.Text = decValue.ToString();
                    hexVal = Convert.ToString(Convert.ToInt32(binaryval.Substring(4, 4), 2), 16);
                    decValue = Convert.ToInt32(hexVal, 16);
                    cmbPushBillMonth.Text = decValue.ToString();

                    binaryval = Convert.ToString(Convert.ToInt32(genData.Substring(10, 2), 16), 2);
                    while (binaryval.Length < 8) { binaryval = "0" + binaryval; }
                    if (binaryval.Substring(0, 1) == "0") { chkPushKWDisplay.Checked = true; }
                    else { chkPushKWDisplay.Checked = false; }
                    hexVal = Convert.ToString(Convert.ToInt32(binaryval.Substring(1, 3), 2), 16);
                    decValue = Convert.ToInt32(hexVal, 16);
                    cmbPushDispDigits.Text = decValue.ToString();



                    hexVal = Convert.ToString(Convert.ToInt32(binaryval.Substring(4, 1), 2), 16);

                    decValue = Convert.ToInt32(hexVal, 16);
                    if (decValue == 1)
                    {
                        TMF_CB.Checked = true;
                    }
                    else
                    {
                        TMF_CB.Checked = false;
                    }
                    hexVal = Convert.ToString(Convert.ToInt32(binaryval.Substring(5, 1), 2), 16);

                    decValue = Convert.ToInt32(hexVal, 16);
                    if (decValue == 1)
                    {
                        NBM_CB.Checked = true;
                    }
                    else
                    {
                        NBM_CB.Checked = false;
                    }


                    hexVal = Convert.ToString(Convert.ToInt32(binaryval.Substring(6, 2), 2), 16);

                    decValue = Convert.ToInt32(hexVal, 16);
                    cmbPushDecPlaces.Text = decValue.ToString();

                    decValue = Convert.ToInt32(genData.Substring(12, 2), 16);
                    txtlScrollTimeKWh.Text = decValue.ToString();

                    decValue = Convert.ToInt32(genData.Substring(14, 2), 16);
                    txtScrollTimeOthers.Text = decValue.ToString();

                    binaryval = Convert.ToString(Convert.ToInt32(genData.Substring(16, 2), 16), 2);
                    while (binaryval.Length < 8) { binaryval = "0" + binaryval; }
                    if (binaryval.Substring(0, 1) == "0") { chkScrollKWDisplay.Checked = true; }
                    else { chkScrollKWDisplay.Checked = false; }
                    hexVal = Convert.ToString(Convert.ToInt32(binaryval.Substring(1, 3), 2), 16);
                    decValue = Convert.ToInt32(hexVal, 16);
                    cmbScrollDispDigits.Text = decValue.ToString();
                    hexVal = Convert.ToString(Convert.ToInt32(binaryval.Substring(6, 2), 2), 16);
                    decValue = Convert.ToInt32(hexVal, 16);
                    cmbScrollDecPlaces.Text = decValue.ToString();

                    if (genData.Substring(18, 2) == "01") { chkToggleDisplay.Checked = true; }
                    else { chkToggleDisplay.Checked = false; }

                    decValue = Convert.ToInt32(genData.Substring(20, 2), 16);
                    txtBattPowerUp.Text = decValue.ToString();

                    binaryval = Convert.ToString(Convert.ToInt32(genData.Substring(22, 2), 16), 2);
                    while (binaryval.Length < 8) { binaryval = "0" + binaryval; }
                    if (binaryval.Substring(7, 1) == "1") { chkTODConfig.Checked = true; }
                    else { chkTODConfig.Checked = false; }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void ShowReadoutAndDisplayConfig(string configData, ListBox lstParalist,ListBox lstTotal, Dictionary<string, int> displayPara)
        {
            try
            {
                
                    //const string regexReadout = @"(\(([\w\W]*?)\))";
                    //MatchCollection matchesAll = Regex.Matches(configData, regexReadout, RegexOptions.Multiline | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);
                    //string[] Data = new string[matchesAll.Count];
                    //int dataIndex = 0;
                    //foreach (Match match in matchesAll) { GroupCollection groups = match.Groups; Data[dataIndex++] = groups["0"].Value; }



                       for (int count1 = 0; count1 <= configData.Length - 2; count1 += 2)
                        {
                            int itemIndex = Convert.ToInt16(Convert.ToInt32(configData.Substring(count1, 2), 16));
                            if (displayPara.ContainsValue(itemIndex))
                            {
                                string[] keysByValue = displayPara.Where(x => x.Value == itemIndex).Select(pair => pair.Key).ToArray();
                                if (keysByValue.Length > 0) lstParalist.Items.Add(keysByValue[0]);
                                if (lstTotal == lstReadoutTotal) lstTotal.Items.Remove(keysByValue[0]);
                            }                               
                        }
                        
               
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void DisplayResolution(string decValue)
        {
            try
            {
                //int startIndex = decValue.IndexOf("(");
                //int endIndex = decValue.IndexOf(")");
                string data = decValue;// decValue.Substring(startIndex + 1, endIndex - (startIndex + 1));
                //if (startIndex < 0) { return; }
                string binaryval = "";
                binaryval = Convert.ToString(Convert.ToInt32(data, 16), 2);//decimal to binary
                if (binaryval.Length < 8)
                {
                    int count = 0;
                    for (count = binaryval.Length; count < 8; count++)
                    {
                        binaryval = "0" + binaryval;
                    }
                }
                if (binaryval.Substring(0, 1) == "1")
                {
                    chkMIDSpaces.Checked = true;
                }
                else
                {
                    chkMIDSpaces.Checked = false;
                }

                if (binaryval.Substring(1, 2) == "01")
                {
                    cmbMDReg.SelectedIndex = 0;
                }
                else if (binaryval.Substring(1, 2) == "10")
                {
                    cmbMDReg.SelectedIndex = 1;
                }
                if (binaryval.Substring(3, 5) == "01110")
                {
                    cmbEnergyReg.SelectedIndex = 0;
                }
                else if (binaryval.Substring(3, 5) == "01111")
                {
                    cmbEnergyReg.SelectedIndex = 2;
                }
                else if (binaryval.Substring(3, 5) == "10110")
                {
                    cmbEnergyReg.SelectedIndex = 1;
                }
                else if (binaryval.Substring(3, 5) == "10111")
                {
                    cmbEnergyReg.SelectedIndex = 3;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }
        
        private void DisplayMDConfig(string mdData)
        {
            try
            {
                if (mdData.Length >= 2)
                {
                    string binaryval = Convert.ToString(Convert.ToInt32(mdData, 16), 2).PadLeft(8,'0');//convert to binary
                    //while (binaryval.Length < 8) { binaryval = "0" + binaryval; }
                    if (binaryval.Substring(1, 1) == "0") { rdLSIP30.Checked = true; }
                    else { rdLSIP15.Checked = true; }
                    if (binaryval.Substring(2, 2) == "00") { rdInterval15.Checked = true; }
                    else if (binaryval.Substring(2, 2) == "10") { rdInterval30.Checked = true; }
                    else if (binaryval.Substring(2, 2) == "11") { rdInterval60.Checked = true; }
                    string stVal = Convert.ToString(Convert.ToInt32(binaryval.Substring(4, 4), 2), 16);
                    cmbStoredMDValues.Text = Convert.ToInt32(stVal, 16).ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void DisplayTamperConfig(string tampData)
        {
            try
            {
                if (tampData.Length >= 12)
                {
                    //first byte 
                    string tampdata = "";
                  
                    tampdata = tampData; 

                    string binaryval = Convert.ToString(Convert.ToInt32(tampdata.Substring(0, 2), 16), 2).PadLeft(8,'0');
                    
                    if (binaryval.Substring(0, 1) == "1") { TamperSWRefVolt.Checked = true; }
                    else { TamperSWRefVolt.Checked = false; }
                    if (binaryval.Substring(1, 1) == "1") { chkChargeMagneticTamp.Checked = true; }
                    else { chkChargeMagneticTamp.Checked = false; }
                   
                    chkChargeReverseTamp.Checked = false;
                    chkChargeEarthTamp.Checked = false;
                    

                    //one bit NA
                    if (binaryval.Substring(5, 1) == "1") { chkTamperIcon11.Checked = true; }
                    else { chkTamperIcon11.Checked = false; }
                    if (binaryval.Substring(6, 1) == "1") { chkTamperIcon10.Checked = true; }
                    else { chkTamperIcon10.Checked = false; }
                    if (binaryval.Substring(7, 1) == "1") { chkTamperIcon9.Checked = true; }
                    else { chkTamperIcon9.Checked = false; }

                    //second byte 
                    binaryval = Convert.ToString(Convert.ToInt32(tampdata.Substring(2, 2), 16), 2).PadLeft(8,'0');
                 
                    if (binaryval.Substring(0, 1) == "1") { chkACPI.Checked = true; }
                    else { chkACPI.Checked = false; }
                    if (binaryval.Substring(1, 1) == "1") { chkDCPI.Checked = true; }
                    else { chkDCPI.Checked = false; }
                    if (binaryval.Substring(2, 1) == "1") { chkLowMains.Checked = true; }
                    else { chkLowMains.Checked = false; }
                    if (binaryval.Substring(3, 1) == "1") { chkTimerSwitch.Checked = true; }
                    else { chkTimerSwitch.Checked = false; }
                    if (binaryval.Substring(4, 1) == "1") { chkVarResistance.Checked = true; }
                    else { chkVarResistance.Checked = false; }
                    if ("1" == binaryval.Substring(5, 1)) chkESDEnable.Checked = true;
                    else chkESDEnable.Checked = false;
                    if ("1" == binaryval.Substring(6, 1)) chkTamperIconLatchESD.Checked = true;
                    else chkTamperIconLatchESD.Checked = false;
                    if ("1" == binaryval.Substring(7, 1)) rdbkVAhSelLag.Checked = true;
                    else rdbkVAhSelLagLead.Checked = true;
                    int decValue; 
                    cmbFraudPenalty.Text = "";//added in place of the above commented code

                    decValue = Convert.ToInt32(tampdata.Substring(10, 2), 16);
                    string binPfSelection = Convert.ToString(decValue, 2).PadLeft(8, '0');//decimal to binary
                    
                    if (binPfSelection.Substring(7, 1) == "0") { cmbPFSelection.SelectedIndex = 0; }
                    else { cmbPFSelection.SelectedIndex = 1; }
                    if (binPfSelection.Substring(6, 1) == "0") { cmbRefVoltage.SelectedIndex = 0; }
                    else { cmbRefVoltage.SelectedIndex = 1; }
                    if (binPfSelection.Substring(5, 1) == "1") { chkMagneticTamperSnapshot.Checked = true; }
                    else { chkMagneticTamperSnapshot.Checked = false; }
                    if (binPfSelection.Substring(4, 1) == "1") { chkEarthTamperSnapshot.Checked = true; }
                    else { chkEarthTamperSnapshot.Checked = false; }
                    if (binPfSelection.Substring(3, 1) == "1") { chkReverseTamperSnapshot.Checked = true; }
                    else { chkReverseTamperSnapshot.Checked = false; }
                    if (binPfSelection.Substring(2, 1) == "1") { chkSingleWireTamperSnapshot.Checked = true; }
                    else { chkSingleWireTamperSnapshot.Checked = false; }
                    if (binPfSelection.Substring(1, 1) == "1") { chkNeutralTamperSnapshot.Checked = true; }
                    else { chkNeutralTamperSnapshot.Checked = false; }
                    if (binPfSelection.Substring(0, 1) == "1") { chkESDSnapshot.Checked = true; }
                    else { chkESDSnapshot.Checked = false; }

                    //----------------------Tamper Conif 2nd Byte------------------------
                    if (tampdata.Length<14)tampdata=tampdata.PadRight(14,'0');
                    decValue = Convert.ToInt32(tampdata.Substring(12, 2), 16);
                    string tamper2ndByte = Convert.ToString(decValue, 2).PadLeft(8, '0');//decimal to binary

                    if (tamper2ndByte.Substring(7, 1) == "1") { chkLowPFTamperSnapshot.Checked = true; }
                    else { chkLowPFTamperSnapshot.Checked = false; }
                    if (tamper2ndByte.Substring(6, 1) == "1") { chkLowVoltageTamperSnapshot.Checked = true; }
                    else { chkLowVoltageTamperSnapshot.Checked = false; }
                    if (tamper2ndByte.Substring(5, 1) == "1") { chkOverloadTamperSnapshot.Checked = true; }
                    else { chkOverloadTamperSnapshot.Checked = false; }
                    if (tamper2ndByte.Substring(4, 1) == "1") { chkCoverOpenSnapShot.Checked = true; }
                    else { chkCoverOpenSnapShot.Checked = false; }

                }
            }
            catch (Exception)
            {
                MessageBox.Show("Invalid tamper data received!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayWishListConfig(string data)
        {
            try
            {
                if (data.Length >= 32)
                {
                    //first byte 
                    string wishListData = data;
                   // wishListData = data.Substring(data.IndexOf("(") + 1, 32);
                    string binaryval = Convert.ToString(Convert.ToInt32(wishListData.Substring(0, 2), 16), 2).PadLeft(8,'0');
                    //while (binaryval.Length < 8) { binaryval = "0" + binaryval; }

                    // Scroll Mode, Reverse Mode

                    if (binaryval.Substring(5, 1) == "1")
                    {
                        chkScrollMode.Checked = true; scr_en_cb.Enabled = true;
                    }
                    else
                    {
                        chkScrollMode.Checked = false; scr_en_cb.Enabled = false;
                    }
                    if (binaryval.Substring(4, 1) == "1")
                    {
                        chkReverseMode.Checked = true; cmb_RevEnabled.Enabled = true;
                    }
                    else { chkReverseMode.Checked = false; cmb_RevEnabled.Enabled = false; }
                    //
                    //Billing Mode
                    if (binaryval.Substring(3, 1) == "1") { signon_cb.Checked = true; }
                    else { signon_cb.Checked = false; }
                    if (binaryval.Substring(2, 1) == "1") { rdProgBilling.Checked = true; }
                    else { rdAutoBilling.Checked = true; }

                    //bill Cycle
                    string billcycle = binaryval.Substring(0, 2);
                    billcycle = Convert.ToInt32(billcycle, 2).ToString();
                    if (billcycle == "0") { rd_EvenMonth.Checked = true; }
                    else if (billcycle == "1") { rd_oddMonth.Checked = true; }
                    else { rd_everyMonth.Checked = true; }
                    //second byte

                    cmbBillDate.Text = (Convert.ToInt32(wishListData.Substring(2, 2), 16)).ToString().PadLeft(2, '0');
                   // while (billDate.Length < 2) { billDate = "0" + billDate; }
                   // cmbBillDate.Text = billDate;

                    //third byte
                    cmbBillHour.Text = (Convert.ToInt32(wishListData.Substring(4, 2), 16)).ToString().PadLeft(2, '0');
                   // while (billHour.Length < 2) { billHour = "0" + billHour; }
                    //cmbBillHour.Text = billHour;

                    //forth byte
                    cmbBillMin.Text = (Convert.ToInt32(wishListData.Substring(6, 2), 16)).ToString().PadLeft(2, '0');
                   // while (billMin.Length < 2) { billMin = "0" + billMin; }
                    //cmbBillMin.Text = billMin;

                    //Fifth byte
                    string HREnabled = Convert.ToString(Convert.ToInt32(wishListData.Substring(8, 2), 16), 2).PadLeft(8, '0');
                    //while (HREnabled.Length < 8) { HREnabled = "0" + HREnabled; }
                    cmb_RevEnabled.Text = Convert.ToString(Convert.ToInt32(HREnabled.Substring(0, 4), 2));
                    cmb_HREnabled.Text = Convert.ToString(Convert.ToInt32(HREnabled.Substring(4, 4), 2));
                    //sixth Byte
                    string HRTimeOut = Convert.ToString(Convert.ToInt32(wishListData.Substring(10, 2), 16), 2).PadLeft(8, '0');
                   // while (HRTimeOut.Length < 8) { HRTimeOut = "0" + HRTimeOut; }
                    scr_en_cb.Text = Convert.ToString(Convert.ToInt32(HRTimeOut.Substring(0, 3), 2) + 3);

                    cmb_HRTimeout.Text = Convert.ToString(Convert.ToInt32(HRTimeOut.Substring(3, 5), 2));
                    //cmb_HRTimeout.Text = Convert.ToString(Convert.ToInt32(HRTimeOut, 2));


                    int decValue = Convert.ToInt32(objiecCmmmethod.HexToDecimalConversion(wishListData.Substring(12, 2)));
                    etamper_occ_cb.Text = decValue.ToString();

                    decValue = Convert.ToInt32(objiecCmmmethod.HexToDecimalConversion(wishListData.Substring(14, 2)));
                    etamper_res_cb.Text = decValue.ToString();
                    decValue = Convert.ToInt32(objiecCmmmethod.HexToDecimalConversion(wishListData.Substring(16, 2)));
                    rev_occ_cb.Text = decValue.ToString();
                    decValue = Convert.ToInt32(objiecCmmmethod.HexToDecimalConversion(wishListData.Substring(18, 2)));
                    rev_res_cb.Text = decValue.ToString();
                    decValue = Convert.ToInt32(objiecCmmmethod.HexToDecimalConversion(wishListData.Substring(20, 2)));
                    mag_occ_cb.Text = decValue.ToString();
                    decValue = Convert.ToInt32(objiecCmmmethod.HexToDecimalConversion(wishListData.Substring(22, 2)));
                    mag_res_cb.Text = decValue.ToString();
                    decValue = Convert.ToInt32(objiecCmmmethod.HexToDecimalConversion(wishListData.Substring(24, 2)));
                    sw_occ_cb.Text = decValue.ToString();
                    decValue = Convert.ToInt32(objiecCmmmethod.HexToDecimalConversion(wishListData.Substring(26, 2)));
                    sw_res_cb.Text = decValue.ToString();
                    decValue = Convert.ToInt32(objiecCmmmethod.HexToDecimalConversion(wishListData.Substring(28, 2)));
                    nd_occ_cb.Text = decValue.ToString();
                    decValue = Convert.ToInt32(objiecCmmmethod.HexToDecimalConversion(wishListData.Substring(30, 2)));
                    nd_res_cb.Text = decValue.ToString();


                    //rest of the bytes are unused
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Invalid tamper data received!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

       
        private void DisplayLDSMConfig(string val)
        {
            try
            {
                string Byte14 = Convert.ToString(Convert.ToInt32(val.Substring(0,2), 16), 2);
                //**********************1 Bit used from LDSM from next byte structure***************
                string Byte15 = Convert.ToString(Convert.ToInt32(val.Substring(2, 2), 16), 2);
                Byte15 = Byte15.PadLeft(8, '0');
                //**********************************************************************************
                Byte14 = Byte14.PadLeft(8, '0');
                int testmodecount = (Convert.ToInt32(Byte15.Substring(2, 1) + Byte14.Substring(0, 4), 2));
                int testmodeduration = (Convert.ToInt32(Byte14.Substring(4, 4), 2));
                comboBox_SWTNoOfTests.SelectedIndex = testmodecount;
                comboBox_SWTDialTestDuration.SelectedIndex = testmodeduration;
                //------------------------Display Byte 15------------------------------------------
                Byte15 = Convert.ToString(Convert.ToInt32(val.Substring(2, 2), 16), 2);
                Byte15 = Byte15.PadLeft(8, '0');

                string ldsmLimitbits = Byte15.Substring(3, 3);
                int ldsmLimitVal = (Convert.ToInt32(ldsmLimitbits, 2));
                cmbldsmlimit.Text = ldsmLimitVal.ToString();

                if (Byte15.Substring(6, 1) == "1") cmbldsmenable.SelectedIndex = 1;
                else cmbldsmenable.SelectedIndex = 0;

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "MMP", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            


        }
       
        private List<string> GetGeneralConfigurationProfileBytes(bool isWrite)
        {
            CheckBox[] chkBox = new CheckBox[8] { chkTamperIcon2, chkTamperIcon3, chkTamperIcon1, chkTamperIcon4, chkTamperIcon5, chkTamperIcon6, chkTamperIcon7, chkTamperIcon8 };
            int count = 0;
            string tIcon = "";
            string tData = "";
            string ProgCfg = "";
            string decPts = "";
            try
            {
                //
                for (count = 7; count >= 0; count--)
                {
                    if (chkBox[count].Checked == true) { tIcon += "1"; }
                    else { tIcon += "0"; }
                }
               // tData =objscom.BinarytoHex(tIcon);
                tData = Convert.ToInt64(tIcon, 2).ToString("X2");
                //
                if (cmbPFDecPts.Text == "1") { decPts += "0"; }
                else { decPts += "1"; }
                if (cmbDemandDecPts.Text == "1") { decPts += "0"; }
                else { decPts += "1"; }
                if (chkEnLeadZero.Checked == true) { decPts += "1"; }
                else { decPts += "0"; }
                if (!chkCaseTamperTimeout.Checked) decPts = "0000" + decPts;
                else
                {
                    string caseTimeout = Convert.ToString(Convert.ToInt32(cmbCaseTamperTimeout.Text, 10), 2).PadLeft(4, '0'); //---Reserve 
                    decPts = caseTimeout + decPts;
                }
                if (chkTamperIconESD.Checked == true) { decPts = "1" + decPts; }
                else { decPts = "0" + decPts; }
                //decPts = objscom.BinarytoHex(decPts);
                decPts = Convert.ToInt64(decPts, 2).ToString("X2");
                //
                //-------Field Programmable Configuration--------------

                if (cmb_ProgDIP.SelectedIndex == 0) ProgCfg = "0";
                else ProgCfg = "1";
                if (cmb_ProgDISP.SelectedIndex == 0) ProgCfg = "0" + ProgCfg;
                else ProgCfg = "1" + ProgCfg;
                ProgCfg = ProgCfg.PadLeft(8,'0');
                //ProgCfg = objscom.BinarytoHex(ProgCfg);
                ProgCfg = Convert.ToInt64(ProgCfg, 2).ToString("X2");
                //


                string pushTimeDuration = Convert.ToInt16(txtPushTimeDuration.Text).ToString("X2");

                string autoBill = Convert.ToInt16(cmbScrollBillMonth.Text).ToString("X2");
                autoBill = Convert.ToString(Convert.ToInt32(autoBill, 16), 2).PadLeft(4,'0');

                string pushBill = Convert.ToInt16(cmbPushBillMonth.Text).ToString("X2");
                pushBill = Convert.ToString(Convert.ToInt32(pushBill, 16), 2).PadLeft(4, '0');

                string billData = Convert.ToInt64(autoBill + pushBill, 2).ToString("X2");  

                string pushKWDisp = "";
                if (chkPushKWDisplay.Checked == true) { pushKWDisp = "0"; }
                else { pushKWDisp = "1"; }
                string pushEnDispDigits = Convert.ToInt16(cmbPushDispDigits.Text).ToString("X");
                pushEnDispDigits = Convert.ToString(Convert.ToInt32(pushEnDispDigits, 16), 2);
                while (pushEnDispDigits.Length < 3) { pushEnDispDigits = "0" + pushEnDispDigits; };

                string pushEnDecPos = Convert.ToInt16(cmbPushDecPlaces.Text).ToString("X");
                pushEnDecPos = Convert.ToString(Convert.ToInt32(pushEnDecPos, 16), 2);
                while (pushEnDecPos.Length < 2) { pushEnDecPos = "0" + pushEnDecPos; };
                string TMF_String = string.Empty;
                //-------------- Changes for 1 ph MicroStar (instructed as according to vivek and pawan) modified by kapil sharma --------------------------------------------------   
                if (TMF_CB.Checked == true)
                {
                    TMF_String = "1"; // Time multipication factor
                }
                else
                {
                    TMF_String = "0";
                }
                string NBM_String = string.Empty;
                if (NBM_CB.Checked == true)
                {
                    NBM_String = "1"; // no of billing month
                }
                else
                {
                    NBM_String = "0";
                }
                //----------------------------- if not required put "00" in case of TMF_String and NBM_String ---------------------------------------------
                string pushDispFormat = pushKWDisp + pushEnDispDigits + TMF_String + NBM_String + pushEnDecPos;
                //-----------------------------------------------------------------------------------------------------------------------------------------
                pushDispFormat = Convert.ToInt64(pushDispFormat, 2).ToString("X2"); //objscom.BinarytoHex(pushDispFormat);


                string scrollKWhTime = Convert.ToInt16(txtlScrollTimeKWh.Text).ToString("X");
                if (scrollKWhTime.Length < 2) { scrollKWhTime = "0" + scrollKWhTime; }
                string scrollOthersTime = Convert.ToInt16(txtScrollTimeOthers.Text).ToString("X");
                if (scrollOthersTime.Length < 2) { scrollOthersTime = "0" + scrollOthersTime; }
                string scrollKWDisp = "";
                if (chkScrollKWDisplay.Checked == true) { scrollKWDisp = "0"; }
                else { scrollKWDisp = "1"; }
                string scrollEnDispDigits = Convert.ToInt16(cmbScrollDispDigits.Text).ToString("X");
                scrollEnDispDigits = Convert.ToString(Convert.ToInt32(scrollEnDispDigits, 16), 2);
                while (scrollEnDispDigits.Length < 3) { scrollEnDispDigits = "0" + scrollEnDispDigits; };

                string scrollEnDecPos = Convert.ToInt16(cmbScrollDecPlaces.Text).ToString("X");
                scrollEnDecPos = Convert.ToString(Convert.ToInt32(scrollEnDecPos, 16), 2);
                while (scrollEnDecPos.Length < 2) { scrollEnDecPos = "0" + scrollEnDecPos; };

                string scrollDispFormat = scrollKWDisp + scrollEnDispDigits + "00" + scrollEnDecPos;
                scrollDispFormat = Convert.ToInt64(scrollDispFormat, 2).ToString("X2"); //objscom.BinarytoHex(scrollDispFormat);


                string togCaseDisplay = "";
                if (chkToggleDisplay.Checked == true) { togCaseDisplay = "01"; }
                else { togCaseDisplay = "00"; }
                string battPowerUp = Convert.ToInt16(txtBattPowerUp.Text).ToString("X");
                if (battPowerUp.Length < 2) { battPowerUp = "0" + battPowerUp; }
                string touConfig = "";
                if (chkTODConfig.Checked == true) { touConfig = "1"; }
                else { touConfig = "0"; }
                touConfig = "0000000" + touConfig;
                string hexTouConfig = Convert.ToInt64(touConfig, 2).ToString("X2");// objscom.BinarytoHex(touConfig);

                string tempcommand = tData + ProgCfg + decPts + pushTimeDuration + billData + pushDispFormat + scrollKWhTime + scrollOthersTime + scrollDispFormat + togCaseDisplay + battPowerUp + hexTouConfig;
                
                return objiecCmmmethod.GetCommandList(tempcommand,isWrite);
            }
            catch (Exception)
            {
                return null;
            }

        }

        private List<string> GetDisplayProfileBytes(ListBox selectedlistbox, Dictionary<string, int> displayPara, bool isWrite)
        {
            List<string> commnadByte = new List<string>();
            List<byte> Parabyte = new List<byte>();
            int paraIDX = 0;
            string tempBytes = "";
            try
            {
                while (paraIDX < selectedlistbox.Items.Count)
                {
                    if (displayPara.ContainsKey(selectedlistbox.Items[paraIDX].ToString()))
                    {
                        int keyval = displayPara[selectedlistbox.Items[paraIDX].ToString()];
                        tempBytes += string.Format("{0:X2}", keyval);                        
                    }
                    paraIDX++;
                    if (paraIDX >= 64) break;
                }
                tempBytes = tempBytes.PadRight(128, '0');
                string commandByte = tempBytes.PadRight(128, '0');
                paraIDX=0;
                while (paraIDX < commandByte.Length)
                {
                    string temp = commandByte.Substring(paraIDX, 32);
                    paraIDX += 32;
                    commnadByte.Add(String.Join("", objiecCmmmethod.GetCommandList(temp,isWrite).ToArray()));
                }
               
               
                return commnadByte;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private List<string> GetResolutionConfigurationBytes(bool isWrite)
        {
            string data = "";           
            string demReg = "";
            string enReg = "";
            string ShowMID = "";
            try
            {
                if (chkMIDSpaces.Checked == true) ShowMID = "1";
                else ShowMID = "0";
                if (cmbMDReg.SelectedIndex == 0) demReg = "01";
                else demReg = "10";
                if (cmbEnergyReg.SelectedIndex == 0) enReg = "01110";
                else if (cmbEnergyReg.SelectedIndex == 1) enReg = "10110";
                else if (cmbEnergyReg.SelectedIndex == 2) enReg = "01111";
                else if (cmbEnergyReg.SelectedIndex == 3) enReg = "10111";

                data = ShowMID + demReg + enReg;
                string dataHex = Convert.ToInt64(data, 2).ToString("X2");// Convert.ToString(Convert.ToInt32(data, 2), 16);//binary to hex

               
                return objiecCmmmethod.GetCommandList(dataHex,isWrite);
                
            }
            catch (Exception)
            {
                return null;
            }
        }

        private List<string> GetMDConfigurationBytes(bool isWrite)
        {
            try
            {
                string mdData = "";
                mdData = (Convert.ToInt16(cmbStoredMDValues.Text)).ToString("X");
                mdData = Convert.ToString(Convert.ToInt32(mdData, 16), 2);
                //mdData = Convert.ToString(Convert.ToInt32(cmbStoredMDValues.Text, 16), 2);
                while (mdData.Length < 4) { mdData = "0" + mdData; }
                //decPts = BinarytoHex(decPts);
                if (rdInterval15.Checked == true) { mdData = "00" + mdData; }
                else if (rdInterval30.Checked == true) { mdData = "10" + mdData; }
                else if (rdInterval60.Checked == true) { mdData = "11" + mdData; }
                if (rdLSIP30.Checked == true) { mdData = "0" + mdData; }
                else { mdData = "1" + mdData; }
                mdData = "0" + mdData;
                mdData = Convert.ToInt64(mdData, 2).ToString("X2"); //objscom.BinarytoHex(mdData);
                return objiecCmmmethod.GetCommandList(mdData,isWrite);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private List<string> GetTamperConfigurationBytes(bool isWrite)
        {
            try
            {
                string tampData = "";
                if (TamperSWRefVolt.Checked == true) { tampData += "1"; }
                else { tampData += "0"; }
                if (chkChargeMagneticTamp.Checked == true) { tampData += "1"; }
                else { tampData += "0"; }
                tampData += "00";//added in place of the above commented code
                tampData += "0";
                if (chkTamperIcon11.Checked == true) { tampData += "1"; }
                else { tampData += "0"; }
                if (chkTamperIcon10.Checked == true) { tampData += "1"; }
                else { tampData += "0"; }
                if (chkTamperIcon9.Checked == true) { tampData += "1"; }
                else { tampData += "0"; }

                tampData = Convert.ToInt64(tampData, 2).ToString("X2");// objscom.BinarytoHex(tampData);

                string tampData1 = "";
                if (chkACPI.Checked == true) { tampData1 += "1"; }
                else { tampData1 += "0"; }
                if (chkDCPI.Checked == true) { tampData1 += "1"; }
                else { tampData1 += "0"; }
                if (chkLowMains.Checked == true) { tampData1 += "1"; }
                else { tampData1 += "0"; }
                if (chkTimerSwitch.Checked == true) { tampData1 += "1"; }
                else { tampData1 += "0"; }
                if (chkVarResistance.Checked == true) { tampData1 += "1"; }
                else { tampData1 += "0"; }
                //// ESD enable ?
                if (true == chkESDEnable.Checked) tampData1 += "1";
                else tampData1 += "0";

                //// ESD Icon Latch ?
                if (true == chkTamperIconLatchESD.Checked) tampData1 += "1";
                else tampData1 += "0";
                //kVAh Selection
                if (true == rdbkVAhSelLag.Checked) tampData1 += "1";
                else tampData1 += "0";
                //tampData1 += "0";
                tampData1 = Convert.ToInt64(tampData1, 2).ToString("X2");// objscom.BinarytoHex(tampData1);

                string persisTime = (Convert.ToInt16(cmbFraudLatching.Text) * 60).ToString("X");
                //string persisTime = "30";
                while (persisTime.Length < 4) { persisTime = "0" + persisTime; }
                persisTime = persisTime.Substring(2, 2) + persisTime.Substring(0, 2); //Persistance time byte reverse in TNEB
                //persisTime = objscom.StrToHexCmd(persisTime);


                string fraudPF = "00";// "3030";

                string pfSelect = "";
                if (cmbPFSelection.SelectedIndex == 0) { pfSelect = "0"; }
                else { pfSelect = "1"; }
                if (cmbRefVoltage.SelectedIndex == 0) { pfSelect = "0" + pfSelect; }
                else { pfSelect = "1" + pfSelect; }
                //*********added for reading Tamper Log*********
                if (chkMagneticTamperSnapshot.Checked == true) { pfSelect = "1" + pfSelect; }
                else { pfSelect = "0" + pfSelect; }
                if (chkEarthTamperSnapshot.Checked == true) { pfSelect = "1" + pfSelect; }
                else { pfSelect = "0" + pfSelect; }
                if (chkReverseTamperSnapshot.Checked == true) { pfSelect = "1" + pfSelect; }
                else { pfSelect = "0" + pfSelect; }
                if (chkSingleWireTamperSnapshot.Checked == true) { pfSelect = "1" + pfSelect; }
                else { pfSelect = "0" + pfSelect; }
                if (chkNeutralTamperSnapshot.Checked == true) { pfSelect = "1" + pfSelect; }
                else { pfSelect = "0" + pfSelect; }
                if (chkESDSnapshot.Checked == true) { pfSelect = "1" + pfSelect; }
                else { pfSelect = "0" + pfSelect; }
                pfSelect = pfSelect.PadLeft(8, '0');
                pfSelect = Convert.ToInt64(pfSelect, 2).ToString("X2");  //objscom.BinarytoHex(pfSelect);

                //------------------Tamper Log Byte 2----------------------------
                string TamperByteLog2 = "";
                if (chkLowPFTamperSnapshot.Checked == true) { TamperByteLog2 = "1" + TamperByteLog2; }
                else { TamperByteLog2 = "0" + TamperByteLog2; }
                if (chkLowVoltageTamperSnapshot.Checked == true) { TamperByteLog2 = "1" + TamperByteLog2; }
                else { TamperByteLog2 = "0" + TamperByteLog2; }
                if (chkOverloadTamperSnapshot.Checked == true) { TamperByteLog2 = "1" + TamperByteLog2; }
                else { TamperByteLog2 = "0" + TamperByteLog2; }
                if (chkCoverOpenSnapShot.Checked == true) { TamperByteLog2 = "1" + TamperByteLog2; }
                else { TamperByteLog2 = "0" + TamperByteLog2; }
                TamperByteLog2 = TamperByteLog2.PadLeft(8, '0');
                TamperByteLog2 = Convert.ToInt64(TamperByteLog2, 2).ToString("X2");

                string temData = tampData + tampData1 + persisTime + fraudPF + pfSelect + TamperByteLog2;
                return objiecCmmmethod.GetCommandList(temData,isWrite);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private List<string> GetLDSMConfigurationBytes(bool isWrite)
         {
            try
            {
                 string commandByte = "";
                //-----------------------LDSM-SWT  --------------------------- 
                string Byte151 = Convert.ToString(comboBox_SWTNoOfTests.SelectedIndex, 2);
                //Byte151 = Byte151.PadLeft(4, '0');
                Byte151 = Byte151.PadLeft(5, '0'); //---Changed for Pulse Mode
                string Byte152 = Convert.ToString(comboBox_SWTDialTestDuration.SelectedIndex, 2);
                Byte152 = Byte152.PadLeft(4, '0');
                string Byte15 = Byte151.Substring(1) + Byte152;
                Byte15 = (Convert.ToInt32((Byte15), 2)).ToString("X2");
                commandByte = Byte15;
                //-----------------------LDSM 16 ---------------------------
                string Byte16 = "";
                string Byte161 = "00"; // 2 bit reserved 
                Byte161 += Byte151.Substring(0, 1); //---1 Bit used for SWTNoOfTests
                string Byte162 = cmbldsmlimit.Text.Trim();

                Byte162 = Convert.ToString(Convert.ToInt32(Byte162), 2);
                Byte162 = Byte162.PadLeft(3, '0');

                if (cmbldsmenable.SelectedIndex == 1) Byte162 = Byte162 + '1';
                else Byte162 = Byte162 + '0';
                Byte162 = Byte162 + '0'; // Reserved
                Byte16 = Byte161 + Byte162;
                commandByte += (Convert.ToInt32((Byte16), 2)).ToString("X2");
                return objiecCmmmethod.GetCommandList(commandByte, isWrite);
           }
            catch (Exception)
            {
                return null;
            }
           
        }

        private List<string> GetWishListConfigurationBytes(bool isWrite)
        {
            try
            {
                //first byte
                string data1 = "";
                //data1 = "0000";
                data1 = "00";
                //if (rdLSIP30.Checked == true) { data1 = "0" + data1; }
                //else { data1 = "1" + data1; }

                //added by nidhi -------
                if (chkScrollMode.Checked == true) { data1 = "1" + data1; }
                else { data1 = "0" + data1; }
                if (chkReverseMode.Checked == true) { data1 = "1" + data1; }
                else { data1 = "0" + data1; }
                //----------

                if (signon_cb.Checked == true) { data1 = "1" + data1; }
                else { data1 = "0" + data1; }
                if (rdAutoBilling.Checked) { data1 = "0" + data1; }
                else if (rdProgBilling.Checked) { data1 = "1" + data1; }
                //------TNEB------------------
                if (rd_EvenMonth.Checked) data1 = "00" + data1; //0
                else if (rd_oddMonth.Checked) data1 = "01" + data1; //1
                else if (rd_everyMonth.Checked) data1 = "10" + data1; //2
                //------TNEB END-------------

                while (data1.Length < 8) data1 = "0" + data1;
                data1 = Convert.ToInt64(data1, 2).ToString("X2");// objscom.BinarytoHex(data1);

                string data2 = (Convert.ToInt32(cmbBillDate.Text)).ToString("X2");
                //if (data2.Length < 2) { data2 = "0" + data2; }
                //data2 = objscom.StrToHexCmd(data2);

                string data3 = (Convert.ToInt32(cmbBillHour.Text)).ToString("X2");
                //if (data3.Length < 2) { data3 = "0" + data3; }
                //data3 = objscom.StrToHexCmd(data3);

                string data4 = (Convert.ToInt32(cmbBillMin.Text)).ToString("X2");
                //if (data4.Length < 2) { data4 = "0" + data4; }
                //data4 = objscom.StrToHexCmd(data4);
                //-----------TNEB-------------------------
                string data51 = objscom.Decimal2binary(cmb_HREnabled.Text);
                while (data51.Length < 4) data51 = "0" + data51;
                string data52 = objscom.Decimal2binary(cmb_RevEnabled.Text);
                if (data52.Length < 2) { data52 = "0" + data52; }
                while (data52.Length < 4) data52 = "0" + data52;
                string data5 = Convert.ToInt64(data52 + data51, 2).ToString("X2");// objscom.BinarytoHex(data52 + data51);


                string data6 = objscom.Decimal2binary(cmb_HRTimeout.Text);
                while (data6.Length < 5) data6 = "0" + data6;
                //scr_en_cb.Text = "1";
                string test_scr_var = string.Empty;

                switch (scr_en_cb.Text)
                {
                    case "3":
                        //scr_en_cb.Text = "0";
                        test_scr_var = "0";
                        break;
                    case "4":
                        //scr_en_cb.Text = "1";
                        test_scr_var = "1";
                        break;
                    case "5":
                        test_scr_var = "2";
                        //scr_en_cb.Text = "2";
                        break;
                    case "6":
                        test_scr_var = "3";
                        //scr_en_cb.Text = "3";
                        break;
                    case "7":
                        test_scr_var = "4";
                        //scr_en_cb.Text = "4";
                        break;
                    case "8":
                        test_scr_var = "5";
                        // scr_en_cb.Text = "5";
                        break;
                    default:
                        test_scr_var = "0";
                        //scr_en_cb.Text = "0";
                        break;

                }
               
                data6 = objscom.Decimal2binary(test_scr_var) + data6;
                while (data6.Length < 8) data6 = "0" + data6;
                data6 = Convert.ToInt64(data6, 2).ToString("X2");// BinarytoHex(data6);

                //----------------TNEB End---------------
                //string data7 = 00;
                //----------- earth  tamper time  -----------------------------------------------------------------------------------
                string persisTime = (Convert.ToInt32(etamper_occ_cb.Text)).ToString("X2");
                string persisTime1 = (Convert.ToInt32(etamper_res_cb.Text)).ToString("X2");
                //------------- Reverse Tamper time ------------------------------------------------------------------------------------
                string persisTime2 = (Convert.ToInt32(rev_occ_cb.Text)).ToString("X2");
                string persisTime3 = (Convert.ToInt32(rev_res_cb.Text)).ToString("X2");
                //----------- Magnet Tamper Time --------------------------------------------------------------------------------------
                string persisTime4 = (Convert.ToInt32(mag_occ_cb.Text)).ToString("X2");
                string persisTime5 = (Convert.ToInt32(mag_res_cb.Text)).ToString("X2");
                //---------- Single wire tamper time -----------------------------------------------------------------------------------
                string persisTime6 = (Convert.ToInt32(sw_occ_cb.Text)).ToString("X2");
                string persisTime7 = (Convert.ToInt32(sw_res_cb.Text)).ToString("X2");
                //-------- ND Tamper Time ----------------------------------------------------------------------------------------------
                string persisTime8 = (Convert.ToInt32(nd_occ_cb.Text)).ToString("X2");
                string persisTime9 = (Convert.ToInt32(nd_res_cb.Text)).ToString("X2");
                //-------------------------------------------------------------------------------------------------------------------------
                string tempData =  data1 + data2 + data3 + data4 + data5 + data6 + persisTime + persisTime1 + persisTime2 + persisTime3 + persisTime4 + persisTime5 + persisTime6 + persisTime7 + persisTime8 + persisTime9;
                return objiecCmmmethod.GetCommandList(tempData,isWrite);
            }
            catch (Exception)
            {
                return null;
            }
        }
       
        private void FillDisplayParametersList()
        {

            lstPushTotal.Items.Clear();
            lstPushSelect.Items.Clear();

            lstScrollTotal.Items.Clear();
            lstScrollSelect.Items.Clear();

            DisplayParameterList objdispara = new DisplayParameterList();
            Dictionary<string, int> displayPara = objdispara.PushButtonParameters_1PHIEC();
            string[] ParameterValue = displayPara.Keys.ToArray();
            int ItemIndex = 0;
            while (ItemIndex < ParameterValue.Length)
            {
                lstPushTotal.Items.Add(ParameterValue[ItemIndex]);
                lstScrollTotal.Items.Add(ParameterValue[ItemIndex]);
                ItemIndex++;
            }

        }

        private void FillReadoutParametersList()
        {

            lstReadoutTotal.Items.Clear();
            lstReadoutSelect.Items.Clear();

            DisplayParameterList objdispara = new DisplayParameterList();
            Dictionary<string, int> readoutPara = objdispara.ReadoutParameters_1PHIEC();
            string[] ParameterValue = readoutPara.Keys.ToArray();
            int ItemIndex = 0;
            string[] readoutParameterValue = readoutPara.Keys.ToArray();
            while (ItemIndex < readoutParameterValue.Length)
            {
                lstReadoutTotal.Items.Add(readoutParameterValue[ItemIndex++]);
            }
        }

        private string GetConfigurationCommandValue(bool isAutosave)
        {
            string CmdgenralConfiguration = "",
                    CmdPushButtonDisplay = "",
                    CmdAutoScrollDisplay = "",
                    CmdReadoutConfigData = "",                   
                    CmdResolutionConfiguration = "",
                    CmdDemandConfiguration = "",
                    CmdTamperConfiguration = "",
                    CmdLDSMConfiguration = "",
                    CmdWishlistConfiguration = "";


            if (isAutosave || chkGeneralSelection.Checked) CmdgenralConfiguration = "\n" + "<Gen>" + GetGeneralCommandValue("Gen") + "</Gen>";

            if (isAutosave || chkDispPushSelection.Checked) CmdPushButtonDisplay = "\n" + "<Push>" + GetGeneralCommandValue("Push") + "</Push>";

            if (isAutosave || chkdispAutoScrollSelection.Checked) CmdAutoScrollDisplay = "\n" + "<Scroll>" + GetGeneralCommandValue("Scroll") + "</Scroll>";

            if (isAutosave || chkReadoutConfigSelection.Checked) CmdReadoutConfigData = "\n" + "<Read>" + GetGeneralCommandValue("Read") + "</Read>";

            if (isAutosave || chkResolutionSelection.Checked) CmdResolutionConfiguration = "\n" + "<Res>" + GetGeneralCommandValue("Res") + "</Res>";

            if (isAutosave || chkDemandconfigSelection.Checked) CmdDemandConfiguration = "\n" + "<MD>" + GetGeneralCommandValue("MD") + "</MD>";

            if (isAutosave || chkTamperConfigSelection.Checked) CmdTamperConfiguration = "\n" + "<Tamp>" + GetGeneralCommandValue("Tamp") + "</Tamp>";

            if (isAutosave || ChkWishListProfileSelection.Checked) CmdWishlistConfiguration = "\n" + "<Load Survey>" + GetGeneralCommandValue("Load Survey") + "</Load Survey>";

            if (isAutosave || chkLDSMSelection.Checked) CmdLDSMConfiguration = "\n" + "<Ldsm>" + GetGeneralCommandValue("Ldsm") + "</Ldsm>";

            string rettstr = CmdgenralConfiguration + CmdPushButtonDisplay + CmdAutoScrollDisplay + CmdReadoutConfigData + CmdResolutionConfiguration +
                                 CmdDemandConfiguration + CmdTamperConfiguration + CmdWishlistConfiguration + CmdLDSMConfiguration + "\n" + "</END>";


            return rettstr;
        }

        private string GetGeneralCommandValue(string commnadType)
        {           
                   
            List<string> commandData=new List<string>();
            switch (commnadType)
            {
                case "Gen":
                    commandData = GetGeneralConfigurationProfileBytes(false);                    
                    break;
                case "Push":
                     Dictionary<string, int> pushPara = objdispara.PushButtonParameters_1PHIEC();
                     commandData = GetDisplayProfileBytes(lstPushSelect, pushPara, false);
                    break;
                case "Scroll":
                    Dictionary<string, int> scrollPara = objdispara.PushButtonParameters_1PHIEC();
                    commandData = GetDisplayProfileBytes(lstScrollSelect, scrollPara, false);
                    break;
                case "Read":
                    Dictionary<string, int> readPara = objdispara.ReadoutParameters_1PHIEC();
                    commandData = GetDisplayProfileBytes(lstReadoutSelect, readPara, false);
                    break;
                case "Res":
                    commandData = GetResolutionConfigurationBytes(false);
                    break;
                case "MD":
                    commandData = GetMDConfigurationBytes(false);
                    break;
                case "Tamp":
                    commandData = GetTamperConfigurationBytes(false);
                    break;
                case "Load Survey":
                    commandData = GetWishListConfigurationBytes(false);
                    break;
                case "Ldsm":
                    commandData = GetLDSMConfigurationBytes(false);
                    break;
            }
            string tempCommandValue = "";
            foreach (string item in commandData)
            {
                string itemValue = item.Replace(".","");
                tempCommandValue += itemValue;
            }
            return tempCommandValue;

        }

        private void DispFromFile(string filename)
        {

            ResetStatusScreen();
            ResetsConfigurations();
            chkSelectALLConfigOption.Checked = false;
            SelectAllReset(false);
            tsConfiguration.Enabled = false;
            grpConfigDetails.Enabled = false;
            this.Cursor = Cursors.WaitCursor;
            List<string> ReadData = new List<string>();
            List<string> FormattedReadData = new List<string>();
            string strtemp = string.Empty;
            StringBuilder FileData = new StringBuilder();
            try
            {
                StreamReader SR = File.OpenText(filename);
                FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
                if (fs.Length > 0)
                {

                    while ((strtemp = SR.ReadLine()) != null)
                    {
                        if (strtemp == "") break;
                        ReadData.Add(strtemp);
                    }
                }
                else
                {
                    SR.Close();
                    fs.Close();
                    return;
                }
                SR.Close();
                fs.Close();
                if (ReadData.Count <= 0)
                {
                    MessageBox.Show("Invalid/ Blank File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                if (ReadData[0].IndexOf("IECE150") < 0)
                {
                    MessageBox.Show("Invalid File Selected, Please Select E150-IEC Meter Configuration File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                foreach (string item in ReadData)
                {

                    if (item.IndexOf("Info") >= 0 || item.IndexOf("END") >= 0) continue;
                    string commnadType = item.Substring(0, item.IndexOf(">") + 1);
                    string CommandReplacedTag = "";
                    switch (commnadType)
                    {
                        case "<Gen>":
                            CommandReplacedTag = "ConfigurationGeneralProfile";
                            chkGeneralSelection.Checked = true;
                            break;
                        case "<Push>":
                            CommandReplacedTag = "ConfigurationPushButtonDisplayProfile1";
                            chkDispPushSelection.Checked = true;
                            break;
                        case "<Scroll>":
                            CommandReplacedTag = "ConfigurationAutoScrollDisplayProfile1";
                            chkdispAutoScrollSelection.Checked = true;
                            break;
                        case "<Read>":
                            CommandReplacedTag = "ConfigurationReadoutProfile1";
                            chkReadoutConfigSelection.Checked = true;
                            break;
                        case "<Res>":
                            CommandReplacedTag = "ConfigurationResolution";
                            chkResolutionSelection.Checked = true;
                            break;
                        case "<MD>":
                            CommandReplacedTag = "ConfigurationDemand";
                            chkDemandconfigSelection.Checked = true;
                            break;
                        case "<Tamp>":
                            CommandReplacedTag = "ConfigurationTamperSnap";
                            chkTamperConfigSelection.Checked = true;
                            break;
                        case "<Load Survey>":
                            CommandReplacedTag = "ConfigurationWishlist";
                            ChkWishListProfileSelection.Checked = true;
                            break;
                        case "<Ldsm>":
                            CommandReplacedTag = "ConfigurationLDSM";
                            chkLDSMSelection.Checked = true;
                            break;
                    }

                    //string strData = "";
                    string tempstrDataValue = item.Substring(item.IndexOf(commnadType) + commnadType.Length, (item.Length - ((commnadType.Length * 2) + 1)));
                    //for (int index = 0; index <= tempstrDataValue.Length - 2; index += 2)
                    //{
                    //    int i = Convert.ToInt32(tempstrDataValue.Substring(index, 2), 16);
                    //    strData += Convert.ToChar(i).ToString();
                    //}

                    FormattedReadData.Add(CommandReplacedTag + "(" + tempstrDataValue + ")");

                }

                if (DisplayConfigurations(FormattedReadData)) 

                Application.DoEvents();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            finally
            {
               
                tsConfiguration.Enabled = true;
                grpConfigDetails.Enabled = true;
                this.Cursor = Cursors.Default;
            
            }
        }

        private void FillLDSMControls()
        {              
            try
            {
                int i = 0;
                Application.DoEvents();
                string[] array;               
                comboBox_SWTNoOfTests.Items.Add("Disable");
                for (int count = LookupList[i].initvalue; count <= LookupList[i].maxvalue; count++)
                {
                    comboBox_SWTNoOfTests.Items.Add(count.ToString());
                }
                i++;

                comboBox_SWTDialTestDuration.Items.Add("Disable");
                for (int count = LookupList[i].initvalue; count <= LookupList[i].maxvalue; count++)
                {
                    comboBox_SWTDialTestDuration.Items.Add(count.ToString());
                }
                i++;

                for (int count = LookupList[i].initvalue; count <= LookupList[i].maxvalue; count++)
                {
                    cmbldsmlimit.Items.Add(count.ToString());
                }

                i++;

                array = LookupList[i].type.Split('#');
                for (int count = LookupList[i].initvalue; count <= LookupList[i].maxvalue; count++)
                {
                    cmbldsmenable.Items.Add(array[count]);
                }

                i++;

                array = LookupList[i].type.Split('#');
                for (int count = LookupList[i].initvalue; count <= LookupList[i].maxvalue; count++)
                {
                    cmbldsmlock.Items.Add(array[count]);
                }

                cmbldsmlimit.SelectedIndex = 0;
                cmbldsmenable.SelectedIndex = 1;
                cmbldsmlock.SelectedIndex = 0;
                comboBox_SWTDialTestDuration.SelectedIndex = 0;
                comboBox_SWTNoOfTests.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        
            //int i = 0;
            //Application.DoEvents();
            //i++;
            //i++;
            //string[] array = LookupList[i].type.Split('#');
            //i++;
            //for (int count = LookupList[i].initvalue; count <= LookupList[i].maxvalue; count++)
            //{
            //    cmbldsmlimit.Items.Add(count.ToString());
            //}
            //i++;
            //array = LookupList[i].type.Split('#');
            //for (int count = LookupList[i].initvalue; count <= LookupList[i].maxvalue; count++)
            //{
            //    cmbldsmenable.Items.Add(array[count]);
            //}
            //i++;
            //array = LookupList[i].type.Split('#');
            //for (int count = LookupList[i].initvalue; count <= LookupList[i].maxvalue; count++)
            //{
            //    cmbldsmlock.Items.Add(array[count]);
            //}
            //i++;
            //cmbldsmlimit.SelectedIndex = 0;
            //cmbldsmenable.SelectedIndex = 1;
            //cmbldsmlock.SelectedIndex = 0;
        }

        byte ConvertToByte(byte mybyte, int index)
        {
            BitArray bit = new BitArray(new bool[] { false, false, false, false, false, false, false, false });

            var recoveredBit = new BitArray(new[] { mybyte });

            if (recoveredBit.Count != 8)
                return 0;

            byte[] bytes = new byte[1];

            for (int i = LookupList[index].arrstart; i <= LookupList[index].arrend; i++)
            {
                bit[i - LookupList[index].arrstart] = recoveredBit[i];
            }

            bit.CopyTo(bytes, 0);

            return bytes[0];
        }

        private void ResetStatusScreen()
        {
            PBGeneralConfig.Image = null;
            PBDispPush.Image = null;
            PBDispAutoScroll.Image = null;
            PBReadoutConfig.Image = null;
            PBResolution.Image = null;
            PBDemand.Image = null;
            PBTamperConfig.Image = null;
            PBLDSM.Image = null;
            PBWishList.Image = null;
        }

        private bool IsAnyOptionSelected()
        {
            bool hasSelected = false;
            Control.ControlCollection objselectedOption = this.grpConfigOptions.Controls;
            foreach (Control C in objselectedOption)
            {
                try
                {
                    if (((CheckBox)C).Checked) hasSelected = true;
                }
                catch (Exception)
                {
                }
            }
            return hasSelected;
        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

       
       
    }
}
