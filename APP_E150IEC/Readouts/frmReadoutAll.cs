using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Utilities;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using System.Data.OleDb;
using ApplicationInterface;
using System.Threading;
using SerialCommunication;
using System.Text.RegularExpressions;
using System.Collections.ObjectModel;
namespace APP_1PhaseNonDLMS
{
    public partial class frmReadoutAll : Form
    {
        IECLayerInterface objIECLI = new IECLayerInterface();
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        IECCommonMethods objiecCmmmethod = new IECCommonMethods();
        IECSerialComm objscom = new IECSerialComm();
        IECMeterReadoutData objreadoutdata = new IECMeterReadoutData();
        DataSet ReadoutDS = new DataSet();
       
        public frmReadoutAll()
        {
            InitializeComponent();
        }
               
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void fAllDataRead_Load(object sender, EventArgs e)
        {
            ResetScreen();
            int lsIndex = 1;
            int maxEventsCount = 40;
            while (lsIndex <= maxEventsCount)
            {
                cmbTamperCounts.Items.Add(lsIndex++);
            }
            if (cmbTamperCounts.Items.Count >= 1) cmbTamperCounts.SelectedIndex = cmbTamperCounts.Items.Count - 1;

            
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    
        private void ResetScreen()
        {             
            TickBilling.Image = null;
            TickTamper.Image = null;
            TickLS.Image = null;
            TickDS.Image = null; 
           
        }     

        private void lblReadData_Click(object sender, EventArgs e)
        {
            objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();
            if (!IsValidReadoutSelection()) return;
            objreadoutdata.MeterConfiguration.Clear();
            objreadoutdata.MeterData.Clear();
            objreadoutdata.DataNodes.Clear();                 
            ResetScreen();            
            try
            {
                ts_ActionControl.Enabled = false;
                grpcontrol.Enabled = false;
                this.Cursor = Cursors.WaitCursor;
                if (chkTamper.Checked) chkBilling.Checked = true;
                if (chkBilling.Checked)
                {
                    objIECLI.DisplayStatusMsg("Reading Billing Data...", false);
                    Application.DoEvents();
                    if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_READ)) return;
                    if (objIECLI.MeterReadoutnResponse.Length <= 0)
                    {
                        objIECLI.DisplayStatusMsg("General/ Billing Data Reading Failed !", false);
                        TickBilling.Image = APP_1PhaseNonDLMS.Properties.Resources.Cancel_View;
                        return;
                    }
                    AppendReadoutFilesData("BillingReadout", "NA", objIECLI.MeterReadoutnResponse);
                    objIECLI.IECAssociationDisconnect();
                    TickBilling.Image = APP_1PhaseNonDLMS.Properties.Resources.Tick_View;
                }
                int getMaxTamperCounts = GetTamperCountFromBillingData(objIECLI.MeterReadoutnResponse);
                if (cmbTamperCounts.SelectedIndex + 1 >= getMaxTamperCounts) cmbTamperCounts.Text = getMaxTamperCounts.ToString();
                if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return;
                if (chkTamper.Checked)
                {
                    string responseMagnetcommand = "", responseEarthcommand = "", responseRevcommand = "", responseSWcommand = "", responseNDcommand = "", responseESDcommand = "", responseLowPFcommand = "", responseLowVoltagecommand = "", responseOverLoadcommand = "", responseCoverOpencommand = "";
               
                    string responseTamperConfig = objIECLI.ExtractDataFromResponse(objIECLI.ReadDataBuffer("TamperTCommand"));
                    char[] TamperBitsList = GetTamperConfigBitsList(responseTamperConfig);

                    if (TamperBitsList.Length > 0 && TamperBitsList[0]=='1')
                    responseMagnetcommand = objIECLI.ReadProfileBuffer("TamperMagnetCommand", cmbTamperCounts.SelectedIndex + 1);
                    AppendReadoutFilesData("TamperMagnetCommand", responseTamperConfig, responseMagnetcommand);

                    if (TamperBitsList.Length > 1 && TamperBitsList[1] == '1')
                    responseEarthcommand = objIECLI.ReadProfileBuffer("TamperEarthCommand", cmbTamperCounts.SelectedIndex + 1);
                    AppendReadoutFilesData("TamperEarthCommand", responseTamperConfig, responseEarthcommand);

                    if (TamperBitsList.Length > 2 && TamperBitsList[2] == '1')
                    responseRevcommand = objIECLI.ReadProfileBuffer("TamperReverseCommand", cmbTamperCounts.SelectedIndex + 1);
                    AppendReadoutFilesData("TamperReverseCommand", responseTamperConfig, responseRevcommand);

                    if (TamperBitsList.Length > 3 && TamperBitsList[3] == '1')
                    responseSWcommand = objIECLI.ReadProfileBuffer("TamperSWCommand", cmbTamperCounts.SelectedIndex + 1);
                    AppendReadoutFilesData("TamperSWCommand", responseTamperConfig, responseSWcommand);

                    if (TamperBitsList.Length > 4 && TamperBitsList[4] == '1')
                    responseNDcommand = objIECLI.ReadProfileBuffer("TamperNDCommand", cmbTamperCounts.SelectedIndex + 1);
                    AppendReadoutFilesData("TamperNDCommand", responseTamperConfig, responseNDcommand);

                    if (TamperBitsList.Length > 5 && TamperBitsList[5] == '1')
                    responseESDcommand = objIECLI.ReadProfileBuffer("TamperESDCommand", cmbTamperCounts.SelectedIndex + 1);
                    AppendReadoutFilesData("TamperESDCommand", responseTamperConfig, responseESDcommand);


                    if (TamperBitsList.Length > 6 && TamperBitsList[6] == '1')
                        responseLowPFcommand = objIECLI.ReadProfileBuffer("TamperLowPFCommand", cmbTamperCounts.SelectedIndex + 1);
                    AppendReadoutFilesData("TamperLowPFCommand", responseTamperConfig, responseLowPFcommand);

                    if (TamperBitsList.Length > 7 && TamperBitsList[7] == '1')
                    responseLowVoltagecommand = objIECLI.ReadProfileBuffer("TamperLowVoltageCommand", cmbTamperCounts.SelectedIndex + 1);
                    AppendReadoutFilesData("TamperLowVoltageCommand", responseTamperConfig, responseLowVoltagecommand);


                    if (TamperBitsList.Length > 8 && TamperBitsList[8] == '1')
                        responseOverLoadcommand = objIECLI.ReadProfileBuffer("TamperOverLoadCommand", cmbTamperCounts.SelectedIndex + 1);
                    AppendReadoutFilesData("TamperOverLoadCommand", responseTamperConfig, responseOverLoadcommand);

                    if (TamperBitsList.Length > 9 && TamperBitsList[9] == '1')
                        responseCoverOpencommand = objIECLI.ReadProfileBuffer("TamperCoverOpenCommand", cmbTamperCounts.SelectedIndex + 1);
                    AppendReadoutFilesData("TamperCoverOpenCommand", responseTamperConfig, responseCoverOpencommand);
                  

                    TickTamper.Image = APP_1PhaseNonDLMS.Properties.Resources.Tick_View;
                   
                }
                if (chkDailyProfile.Checked)
                {
                    string responseDailyConfig = objIECLI.ExtractDataFromResponse(objIECLI.ReadDataBuffer("DPWCommand"));
                    string responseDailyProfilecommand = objIECLI.ReadProfileBuffer("DailyProfileCommand", cmbDPdays.SelectedIndex + 2);
                    if (responseDailyProfilecommand.Contains("ER")) TickDS.Image = APP_1PhaseNonDLMS.Properties.Resources.Cancel_View;
                    else TickDS.Image = APP_1PhaseNonDLMS.Properties.Resources.Tick_View; 
                    AppendReadoutFilesData("DailyProfileReadout", responseDailyConfig, responseDailyProfilecommand);
                }
                if (chkLoadSurvey.Checked)
                {
                    LoadSurveyLookUpTable();
                    string responseLoadConfig = objIECLI.ExtractDataFromResponse(objIECLI.ReadDataBuffer("LPZCommand"));
                    string responseLoadProfilecommand = objIECLI.ReadProfileBuffer("LoadProfileCommand", cmbLPDays.SelectedIndex + 1);
                    if (responseLoadProfilecommand.Contains("ER")) TickLS.Image = APP_1PhaseNonDLMS.Properties.Resources.Cancel_View; 
                    else TickLS.Image = APP_1PhaseNonDLMS.Properties.Resources.Tick_View; 
                    AppendReadoutFilesData("LoadProfileReadout", responseLoadConfig, responseLoadProfilecommand);
                }
                objIECLI.IECAssociationDisconnect();
                objIECLI.DisplayStatusMsg("Data Saving ...", false);

                string tempFileName = "IEC_E150_Readout_" + System.DateTime.Now.ToString("ddMMHHmmss");
                SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
                SaveFileDialog1.Filter = "XML Files (*.xml)|*.xml";
                SaveFileDialog1.FileName = tempFileName;
                DialogResult result = SaveFileDialog1.ShowDialog();
                if (result != DialogResult.OK) return;
                string strFileName = SaveFileDialog1.FileName;

                CreateReadoutFile(strFileName);
                if (chkAutoUpload.Checked) { objIECLI.DisplayStatusMsg("File Uploading ...", false); UploadReadoutFile(strFileName); }
                objIECLI.DisplayStatusMsg("Command Executed !", false);
            }
            catch (Exception ex)
            {   
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objIECLI.IECPortDisconnect();
                this.Cursor = Cursors.Default;
                ts_ActionControl.Enabled = true;
                grpcontrol.Enabled = true;
            }         
        }
        /// <Tamper Bit Configuration>
        ///
        /// Byte -1
        ///uint8_t PFforSingleWire                           :1;
        ///uint8_t VoltforDefraudMetering                    :1;
        ///uint8_t Snapshot_Magnetic                         :1;
        ///uint8_t Snapshot_Earth                            :1;                    
        ///uint8_t Snapshot_Reverse                          :1;
        ///uint8_t Snapshot_SingleWire                       :1;
        ///uint8_t Snapshot_Neutraldisturb                   :1;
        ///uint8_t Snapshot_ ESD                             :1 

        ///Byte-2
        ///uint8_t a_bSnapshotLowVoltage                     :1;  Bit -0
        ///uint8_t a_bSnapshot Low PF                        :1;  Bit -1
        ///uint8_t a_bSnapshot OverLoad                      :1;  Bit -2
        ///uint8_t a_bSnapshot Cover Open                    :1;  Bit 3
        ///uint8_t a_bReserve                                :5;  Bit 3-7

        /// </summary>
        /// <param name="TempTamperConfigurationBytes">Meter readout Configuration</param>
        /// <returns>Char Array of Config bytes</returns>
        private char[] GetTamperConfigBitsList(string tamperConfigBytes)
        {             
            string TempTamperConfigurationBytes = objiecCmmmethod.GetMattachedRecords(tamperConfigBytes).PadRight(4, '0');
            string binConfigByte1 = Convert.ToString(Convert.ToInt32(TempTamperConfigurationBytes.Substring(0, 2), 16), 2).PadLeft(8, '0');
            string binConfigByte2 = Convert.ToString(Convert.ToInt32(TempTamperConfigurationBytes.Substring(2, 2), 16), 2).PadLeft(8, '0');
            string bitConfig = binConfigByte2.Substring(4, 1) + binConfigByte2.Substring(5, 1) + binConfigByte2.Substring(6, 1) + binConfigByte2.Substring(7, 1) + binConfigByte1.Substring(0, 6); //----Overload 2's  + Low PF 1's + LowVoltage 0's (1st Bit + 2nd Bit + 3rd bit of 2nd Byte) +  (6 bit of 1st Byte)
            char[] TamperBitsList = bitConfig.ToCharArray();
            Array.Reverse(TamperBitsList);
            return TamperBitsList;
        }
        private int GetTamperCountFromBillingData(string billingData)
        {
            int tamperCounifgCounts = 40;
            //------------Test Magnet Log-------------
            if (billingData.IndexOf("C.50.3.20") > 0)
            {
                tamperCounifgCounts = 20;
                if (billingData.IndexOf("C.50.3.25") > 0) tamperCounifgCounts = 25;
                if (billingData.IndexOf("C.50.3.40") > 0) tamperCounifgCounts = 40;
                return tamperCounifgCounts;
            }
            //------------Test Earth Log-------------
            if (billingData.IndexOf("C.50.2.20") > 0)
            {
                tamperCounifgCounts = 20;
                if (billingData.IndexOf("C.50.2.25") > 0) tamperCounifgCounts = 25;
                if (billingData.IndexOf("C.50.2.40") > 0) tamperCounifgCounts = 40;
                 return tamperCounifgCounts;
            }
            //------------Test Reverse  Log-------------
            if (billingData.IndexOf("C.50.1.20") > 0)
            {
                tamperCounifgCounts = 20;
                if (billingData.IndexOf("C.50.1.25") > 0) tamperCounifgCounts = 25;
                if (billingData.IndexOf("C.50.1.40") > 0) tamperCounifgCounts = 40;
                 return tamperCounifgCounts;
            }
            return tamperCounifgCounts;
        }
        private void AppendReadoutFilesData(string nodeName,string dataConfiguration,string readoutData)
        {
            objreadoutdata.DataNodes.Add(nodeName);
            objreadoutdata.MeterConfiguration.Add(dataConfiguration);
            objreadoutdata.MeterData.Add(readoutData);           
        }

        private bool CreateReadoutFile(string strFileName)
        {
            try
            {
                //String strFileName = "TempIECReadout.XML";
                 
           
                XmlDocument doc = new XmlDocument();

                XmlNode docNode = doc.CreateXmlDeclaration("1.0", "UTF-16", null);
                doc.AppendChild(docNode);

                XmlNode startNode = doc.CreateElement("IEC");
                doc.AppendChild(startNode);

                XmlNode producttypeNode = doc.CreateElement("MeterType");
                producttypeNode.AppendChild(doc.CreateTextNode("1P-IEC"));
                startNode.AppendChild(producttypeNode);

                XmlNode dataNodecrc = doc.CreateElement("ProgramCRC");
                dataNodecrc.AppendChild(doc.CreateTextNode("102.99"));
                startNode.AppendChild(dataNodecrc);

                XmlNode dataNodeconfigcrc = doc.CreateElement("ConfigCRC");
                dataNodeconfigcrc.AppendChild(doc.CreateTextNode("FFFF"));
                startNode.AppendChild(dataNodeconfigcrc);

                XmlNode dataStartNode = doc.CreateElement("MeterReadout");
                XmlAttribute nodeAttribute = doc.CreateAttribute("ID");
                nodeAttribute.Value = "FFFFFFFF";
                dataStartNode.Attributes.Append(nodeAttribute);

                nodeAttribute = doc.CreateAttribute("TimeStamp");
                nodeAttribute.Value = string.Format("{0:dd/MM/yyyy hh:mmss}",DateTime.Now);
                dataStartNode.Attributes.Append(nodeAttribute);

                startNode.AppendChild(dataStartNode);

                for (int inodecount = 0; inodecount < objreadoutdata.DataNodes.Count; inodecount++)
                {                     

                    XmlNode subdataNameNode = doc.CreateElement(objreadoutdata.DataNodes[inodecount]);
                    dataStartNode.AppendChild(subdataNameNode);

                    XmlNode dataNode = doc.CreateElement("ReadoutConfiguration");
                    dataNode.AppendChild(doc.CreateTextNode(objreadoutdata.MeterConfiguration[inodecount]));
                    subdataNameNode.AppendChild(dataNode);

                    dataNode = doc.CreateElement("ReadoutData");

                    dataNode.AppendChild(doc.CreateTextNode(objreadoutdata.MeterData[inodecount]));
                    subdataNameNode.AppendChild(dataNode);                            
                  }
                doc.Save(strFileName);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }

        private bool IsValidReadoutSelection()
        {
            if (!chkBilling.Checked  && !chkTamper.Checked && !chkDailyProfile.Checked && !chkLoadSurvey.Checked)
            {
                MessageBox.Show("Please Select Atleast One Option To Read !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            if (chkTamper.Checked)
            {
                
                    if (cmbTamperCounts.SelectedIndex < 0)
                    {
                        MessageBox.Show("Please Select Tamper Profile Count >=1 For Readout !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                
            }
            if (chkDailyProfile.Checked)
            {
                if (cmbDPdays.SelectedIndex < 0)
                {
                    MessageBox.Show("Please Select Daily Profile Day Count >=1 For Readout !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
            }
            if (chkLoadSurvey.Checked)
            {
                if (cmbLPDays.SelectedIndex < 0)
                {
                    MessageBox.Show("Please Select Load Profile Day Count >=1 For Readout !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                if (cmbLPDays.SelectedIndex >= 99)
                {
                    if (MessageBox.Show("You Can Select Max. Load Profile Day <= 99 For Readout !" + "\n" + "Do You Want To Continue with 99 Days readout", "DLMS-PT", MessageBoxButtons.YesNo, MessageBoxIcon.Stop) == DialogResult.No)
                    {
                        return false;
                    }
                    cmbLPDays.Text = "99";
                }
            }
           
            return true;
        }    

        private void lblReadConfig_Click(object sender, EventArgs e)
        {
            try
            {
                ts_ActionControl.Enabled = false;
                grpcontrol.Enabled = false;               
                cmbDPdays.Items.Clear();
                cmbLPDays.Items.Clear();
                if (!chkDailyProfile.Checked && !chkLoadSurvey.Checked)
                {
                    MessageBox.Show("Please Select Atleast One Option To Read Configuration !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                ResetScreen();
                this.Cursor = Cursors.WaitCursor;
                objiecCmmmethod.GetObisNameFromObisCode("0001");
                objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return;
                //if (chkTamper.Checked)
                //{
                //    if (!ReadingTCommand()) { objIECLI.DisplayStatusMsg("Error in Reading Tamper Profile Configuration", true); return; }
                //}
                if (chkDailyProfile.Checked)
                {
                    if (!ReadingWCommand()) { objIECLI.DisplayStatusMsg("Error in Reading Daily Profile Configuration", true); return; }
                }
                if (chkLoadSurvey.Checked)
                {
                    if (!ReadingZCommand()) { objIECLI.DisplayStatusMsg("Error in Reading Load Profile Configuration", true); return; }
                }
                objIECLI.DisplayStatusMsg("Reading Configuration Completed !", false);
                Application.DoEvents();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objIECLI.IECAssociationDisconnect();
                this.Cursor = Cursors.Default;
                ts_ActionControl.Enabled = true;
                grpcontrol.Enabled = true;
            }
        }
      
        public void lblUpload_Click(object sender, EventArgs e)
        {
             try
             {
                 openFileDialog1.Filter = "Readout File (*.xml)|*.XML";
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
                objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
                //if (objIECLI != null) objIECLI.DisplayStatusMsg("Uploading File, Please Wait...!", false);
                UploadReadoutFile(fileName);
             }
             catch (Exception ex)
             {
                // objIECLI.DisplayStatusMsg("Unable To Uploaded Readout Data !", true);
                 MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
             }
        }

        private void DisplayBillingData(string ParaConfiguration, string ParaData)
        {
            try
            {
                 string paraName;
                string paraValue="";
                Dictionary<string, string> dictionaryDisplayList = clsIECOBISList.GetParameterName();
                ParaData = ParaData.Substring(1);
                string[] paraList = ParaData.Split('\n');
                DataTable dt = new DataTable("Billing Data");
                dt.Columns.Add("Parameter_OBIS", typeof(string));
                dt.Columns.Add("Parameter_Name", typeof(string));
                dt.Columns.Add("Parameter_Value", typeof(string));
                foreach (string paraTempValue in paraList)
                {
                    if (paraTempValue.Length > 5)
                    {
                        string paraOBIS = paraTempValue.Substring(0, paraTempValue.IndexOf("("));
                        dictionaryDisplayList.TryGetValue(paraOBIS, out paraName);
                        paraValue = objIECLI.ExtractDataFromResponse(paraTempValue);
                        paraValue = paraValue.Replace("(", "\"");
                        paraValue = paraValue.Replace(")", "\"");
                        dt.Rows.Add("\"" + paraOBIS + "\"", paraName, paraValue);
                    }
                }
                ReadoutDS.Tables.Add(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Billing Data Display Error !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayTamperData(string ParameterName, string ParaConfiguration, string ParaData)
        {
            string tamperProfileNmae = "";
            try
            {

                if (ParaData.Length < 76) return;
                tamperProfileNmae = ParameterName.Substring(0, ParameterName.IndexOf("Command"));
                const string regex = @"(\(([\w\W]*?)\))";
                MatchCollection matches = Regex.Matches(ParaData, regex, RegexOptions.Multiline | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);
                string[] tamperResult = new string[matches.Count];
                int count = 0;                 
                int count2 = 0;
                foreach (Match match in matches)
                {
                    GroupCollection groups = match.Groups;
                    tamperResult[count++] = groups["0"].Value;
                }
                if (tamperResult.Length <= 0) return;
                int CharCount = 0;
                DataTable dt = new DataTable(tamperProfileNmae);
                dt.Columns.Add("Event_Count", typeof(string));
                dt.Columns.Add("Time_Date", typeof(string));
                dt.Columns.Add("Energy_kWh", typeof(string));
                dt.Columns.Add("Energy_kVAh", typeof(string));                
                dt.Columns.Add("Instant_Voltage", typeof(string));
                dt.Columns.Add("Phase_Current", typeof(string));
                dt.Columns.Add("Neu_Current", typeof(string));
                dt.Columns.Add("Instant_PF", typeof(string));
                count = 0;
                    foreach(string datalist in tamperResult)
                    {
                        count++;
                        string tempResult = "";                       
                        string result = datalist.Substring(datalist.IndexOf('(') + 1, datalist.IndexOf(')') - (datalist.IndexOf('(') + 1));
                        CharCount = 0;
                        count2 = 0;
                        if (result.Length < 76) continue;
                        //-----------Occurance-----------------------
                        string occdateTime = IECCommonMethods.GetProfileTimestamp(result.Substring(CharCount, 8)); count2++;

                        CharCount += 8;
                        tempResult = (Convert.ToDouble(Convert.ToInt32(IECCommonMethods.ReverseProfileString(result.Substring(CharCount, 8)), 16)) / 1000).ToString("00.000");
                        string occkWh = tempResult.Substring(0, (tempResult.IndexOf('.') + 3)); count2++;

                        CharCount += 8;
                        tempResult = (Convert.ToDouble(Convert.ToInt32(IECCommonMethods.ReverseProfileString(result.Substring(CharCount, 8)), 16)) / 1000).ToString("00.000");
                        string occkVAh = tempResult.Substring(0, (tempResult.IndexOf('.') + 3)); count2++;

                        CharCount += 8;
                        string occVoltage = result.Substring(CharCount, 4);
                        occVoltage = (Convert.ToDouble(Convert.ToInt32(IECCommonMethods.ReverseProfileString(occVoltage), 16)) / 100).ToString("00.00"); count2++;

                        CharCount += 4;
                        string phCurrent = result.Substring(CharCount, 4);
                        phCurrent = (Convert.ToDouble(Convert.ToInt16(IECCommonMethods.ReverseProfileString(phCurrent), 16)) / 100).ToString("00.00"); count2++;

                        CharCount += 4;
                        string neuCurrent = result.Substring(CharCount, 4);
                        neuCurrent = (Convert.ToDouble(Convert.ToInt16(IECCommonMethods.ReverseProfileString(neuCurrent), 16)) / 100).ToString("00.00"); count2++;

                        CharCount += 4;
                        string instPF = result.Substring(CharCount, 2);
                        instPF = (Convert.ToDouble(Convert.ToSByte(IECCommonMethods.ReverseProfileString(instPF), 16)) / 100).ToString("00.00");
                        if (Convert.ToDouble(instPF) > 1.0) { instPF = "01.00"; }
                        count2++;

                        dt.Rows.Add((count).ToString("00 - Occurance"), "\"" + occdateTime + "\"", "\"" + occkWh + "\"", "\"" + occkVAh + "\"", "\"" + occVoltage + "\"", "\"" + phCurrent + "\"", "\"" + neuCurrent + "\"", "\"" + instPF + "\"");
                       
                        //----------Restoration-------------------------
                        CharCount += 2;

                        string resdateTime = IECCommonMethods.GetProfileTimestamp(result.Substring(CharCount, 8)); count2++;

                        CharCount += 8;
                        tempResult = (Convert.ToDouble(Convert.ToInt32(IECCommonMethods.ReverseProfileString(result.Substring(CharCount, 8)), 16)) / 1000).ToString("00.000");
                        string reskWh = tempResult.Substring(0, (tempResult.IndexOf('.') + 3)); count2++;

                        CharCount += 8;
                        tempResult = (Convert.ToDouble(Convert.ToInt32(IECCommonMethods.ReverseProfileString(result.Substring(CharCount, 8)), 16)) / 1000).ToString("00.000");
                        string reskVAh = tempResult.Substring(0, (tempResult.IndexOf('.') + 3)); count2++;

                        CharCount += 8;
                        string resVoltage = result.Substring(CharCount, 4);
                        resVoltage = (Convert.ToDouble(Convert.ToInt32(IECCommonMethods.ReverseProfileString(resVoltage), 16)) / 100).ToString("00.00"); count2++;

                        CharCount += 4;
                        string resphCurrent = result.Substring(CharCount, 4);
                        resphCurrent = (Convert.ToDouble(Convert.ToInt16(IECCommonMethods.ReverseProfileString(resphCurrent), 16)) / 100).ToString("00.00"); count2++;

                        CharCount += 4;
                        string resneuCurrent = result.Substring(CharCount, 4);
                        resneuCurrent = (Convert.ToDouble(Convert.ToInt16(IECCommonMethods.ReverseProfileString(resneuCurrent), 16)) / 100).ToString("00.00"); count2++;

                        CharCount += 4;
                        string resinstPF = result.Substring(CharCount, 2);
                        resinstPF = (Convert.ToDouble(Convert.ToSByte(IECCommonMethods.ReverseProfileString(resinstPF), 16)) / 100).ToString("00.00");
                        if (Convert.ToDouble(resinstPF) > 1.0) { resinstPF = "01.00"; }

                        dt.Rows.Add("    - Restoration", "\"" + resdateTime + "\"", "\"" + reskWh + "\"", "\"" + reskVAh + "\"", "\"" + resVoltage + "\"", "\"" + resphCurrent + "\"", "\"" + resneuCurrent + "\"", "\"" + resinstPF + "\"");
                    }

                    ReadoutDS.Tables.Add(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tamper Profile " + tamperProfileNmae + " Data Display Error !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void DisplayDailyProfile(string ParaConfiguration, string ParaData)
        {
            try
            {               

                if (ParaData.Length < 26) return;
                const string regex = @"(\(([\w\W]*?)\))";
                MatchCollection matches = Regex.Matches(ParaData, regex, RegexOptions.Multiline | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);
                string[] tamperResult = new string[matches.Count];
                int count = 0;
                List<char> ConfigBitdata1 = new List<char>();
                foreach (Match match in matches)
                {
                    GroupCollection groups = match.Groups;
                    tamperResult[count++] = groups["0"].Value;
                }
                if (tamperResult.Length <= 0) return;
                //-----------------------Configuration-----------------------------
                if (ParaConfiguration.IndexOf("ER30") < 0)
                {
                    ConfigBitdata1 = Convert.ToString(int.Parse(ParaConfiguration.Substring(1, 2), System.Globalization.NumberStyles.HexNumber), 2).PadLeft(8, '0').ToList();
                    ConfigBitdata1.Reverse();

                    List<char> ConfigBitdata2 = Convert.ToString(int.Parse(ParaConfiguration.Substring(3, 2), System.Globalization.NumberStyles.HexNumber), 2).PadLeft(8, '0').ToList();
                    ConfigBitdata2.Reverse();
                    ConfigBitdata1.AddRange(ConfigBitdata2);
                }
                else ConfigBitdata1 = "1110000000000000".ToCharArray().ToList(); //kwh, kVAh, Date & time as default Parameters
                Dictionary<int, string> paramOption = DailySurveyDisplayParameters();               
                List<string> EnabledParameters = new List<string>();

                //-----------------------------------------------------------------------------------------------
                DataTable dt = new DataTable("Daily_Profile");
                dt.Columns.Add("Profile_Count", typeof(int));
                dt.Columns.Add("DATE-TIME", typeof(string));
                int configParaCount = 0;               

                while (configParaCount < ConfigBitdata1.Count)
                {
                    if (configParaCount != 2)
                    {
                        if (ConfigBitdata1[configParaCount] == '1') dt.Columns.Add(paramOption[configParaCount]);
                        if (ConfigBitdata1[configParaCount] == '1' && configParaCount == 0) dt.Columns.Add("Consumption (kWh)");
                        if (ConfigBitdata1[configParaCount] == '1' && configParaCount == 1) dt.Columns.Add("Consumption (kVA)");
                        if (ConfigBitdata1[configParaCount] == '1' && configParaCount == 3) dt.Columns.Add("Daily Power On Hours\n(HH:MM)");
                    }
                   configParaCount++;
                }
                int iminrequiredlength = 0;
                for (int icount = 0; icount < ConfigBitdata1.Count; icount++)
                {
                    if (ConfigBitdata1[icount].ToString() != "1") continue;
                    iminrequiredlength += dslookUpTable[icount].paramlength;

                }


                for (count = 0; count <= tamperResult.Length - 1; count++) //---To Show (n-1) record
                {
                    if (tamperResult[count].Length < iminrequiredlength) continue;
                    List<string> dataValueList = new List<string>();
                    DataRow dr = dt.NewRow();

                    dr["Profile_Count"] = count + 1;
                    int strIndex = 0;
                    string result = tamperResult[count].Substring(tamperResult[count].IndexOf('(') + 1, tamperResult[count].IndexOf(')') - (tamperResult[count].IndexOf('(') + 1));
                    for (int configParaCountlist = 0; configParaCountlist < ConfigBitdata1.Count; configParaCountlist++)
                    {

                        if (ConfigBitdata1[configParaCountlist] == '0') continue;


                        switch (configParaCountlist)
                        {
                            case 0:
                                string kWh_Profile = IECCommonMethods.ReverseProfileString(result.Substring(strIndex, dslookUpTable[configParaCountlist].paramlength));
                                kWh_Profile = (Convert.ToDouble(Convert.ToInt64(kWh_Profile, 16)) / dslookUpTable[configParaCountlist].decfactor).ToString(dslookUpTable[configParaCountlist].strformatter);
                                strIndex += dslookUpTable[configParaCountlist].paramlength;
                                dataValueList.Add(kWh_Profile);
                                dr[paramOption[0]] = kWh_Profile;
                                break;
                            case 1:
                                string kvah_Profile = IECCommonMethods.ReverseProfileString(result.Substring(strIndex, dslookUpTable[configParaCountlist].paramlength));
                                kvah_Profile = (Convert.ToDouble(Convert.ToInt64(kvah_Profile, 16)) / dslookUpTable[configParaCountlist].decfactor).ToString(dslookUpTable[configParaCountlist].strformatter);
                                strIndex += dslookUpTable[configParaCountlist].paramlength;
                                dataValueList.Add(kvah_Profile);
                                dr[paramOption[1]] = kvah_Profile;

                                break;
                            case 2:
                                string lsTimeStamp = IECCommonMethods.GetProfileTimestamp(result.Substring(strIndex, dslookUpTable[configParaCountlist].paramlength));
                                dataValueList.Add(lsTimeStamp);
                                strIndex += dslookUpTable[configParaCountlist].paramlength;
                                dr[paramOption[2]] = lsTimeStamp;
                                break;
                            case 3:
                                string poff = IECCommonMethods.ReverseProfileString(result.Substring(strIndex, dslookUpTable[configParaCountlist].paramlength));
                                poff = (Convert.ToDouble(Convert.ToInt64(poff, 16)) / dslookUpTable[configParaCountlist].decfactor).ToString(dslookUpTable[configParaCountlist].strformatter);
                                strIndex += dslookUpTable[configParaCountlist].paramlength;
                                dataValueList.Add(poff);
                                dr[paramOption[3]] = poff;
                                break;
                            case 4:
                                break;
                            case 5:
                                break;

                        }
                    }
                    dt.Rows.Add(dr);

                }                
                    //------------Sorting Datatable--------------
                    DataView dv1 = new DataView(dt);
                    dv1.Sort = "Profile_Count DESC";
                    DataTable dtprofiler = IECCommonMethods.CreateTable(dv1);                    
                    //-----------Calculate Consumption-------------
                    dt.DefaultView.Sort = "DATE-TIME desc";
                    DataRow drtemp = dt.NewRow();
                    int rcount = 0;
                    List<string> ponHrsValue = new List<string>();
                    foreach (DataRow rw in dtprofiler.Rows)
                    {                         
                        if (rcount != 0)
                        {                            
                            if (ConfigBitdata1[0] == '1')
                            {
                                decimal conSumptionkWh = Convert.ToDecimal(rw["Daily Profile (kWh)"]) - Convert.ToDecimal(drtemp["Daily Profile (kWh)"]);
                                rw.SetField("Consumption (kWh)", conSumptionkWh.ToString("0.000"));

                            }

                            if (ConfigBitdata1[1] == '1')
                            {
                                decimal conSumptionkVAh = Convert.ToDecimal(rw["Daily Profile (kVAh)"]) - Convert.ToDecimal(drtemp["Daily Profile (kVAh)"]);
                                rw.SetField("Consumption (kVA)", conSumptionkVAh.ToString("0.000"));
                            }

                            if (ConfigBitdata1[3] == '1')
                            {
                                double pon = Convert.ToDouble(rw["Commulative Power On Hours\n(Seconds)"]) - Convert.ToDouble(drtemp["Commulative Power On Hours\n(Seconds)"]);
                                if (pon <= 0) pon = 0;
                                TimeSpan cummulativeSpan = new TimeSpan(0, 0, (int)Convert.ToInt64(rw["Commulative Power On Hours\n(Seconds)"]));
                                TimeSpan dailySpan = new TimeSpan(0, 0, (int)pon);

                                ponHrsValue.Add((24 * cummulativeSpan.Days + cummulativeSpan.Hours).ToString("00") + ":" + cummulativeSpan.Minutes.ToString("00"));
                                // rw.SetField("Commulative Power On Hours\n(Seconds)", (24 * cummulativeSpan.Days + cummulativeSpan.Hours).ToString("00") + ":" + cummulativeSpan.Minutes.ToString("00"));
                                rw.SetField("Daily Power On Hours\n(HH:MM)", (24 * dailySpan.Days + dailySpan.Hours).ToString("00") + ":" + dailySpan.Minutes.ToString("00"));
                            }
                        }
                        drtemp = rw;
                        rcount++;
                    }
                  //----------------Reverse Sorting for Display-------------------------------                    
                    DataView dvtemp = new DataView(dtprofiler);
                    dvtemp.Sort = "Profile_Count ASC";
                    DataTable DPData = IECCommonMethods.CreateTable(dvtemp);
                    DPData = IECCommonMethods.CreateTable(dvtemp);
                  //-------------------Display As string for Exceel Presentation----------------
                    int rCount = 0;
                    foreach (DataRow tempdr in DPData.Rows)
                    {
                        int colcnt = 0;
                        //------------Commulative PON row data display in seconds , if required formatted can be uncommented below code
                        // if (rCount < ponHrsValue.Count) tempdr.SetField("Commulative Power On Hours\n(Seconds)", ponHrsValue[rCount++]);
                        while(colcnt < DPData.Columns.Count)
                        {
                            if (colcnt++ > 0) tempdr.SetField(DPData.Columns[colcnt - 1].ColumnName, "\"" + tempdr.ItemArray[colcnt-1] + "\"");
                        }
                                               
                    }
                    ReadoutDS.Tables.Add(DPData);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Daily Profile Data Display Error !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
        }
        
        private void DisplayLoadProfile(string ParaConfiguration, string ParaData)
        {             
            try
            {
                if (LslookUpTable == null) LoadSurveyLookUpTable();
                if (ParaData.Length < 26) return;
                const string regex = @"(\(([\w\W]*?)\))";
                MatchCollection matches = Regex.Matches(ParaData, regex, RegexOptions.Multiline | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);
                string[] tamperResult = new string[matches.Count];
                int count = 0;                 
                 
                foreach (Match match in matches)
                {
                    GroupCollection groups = match.Groups;
                    tamperResult[count++] = groups["0"].Value;
                }
                if (tamperResult.Length <= 0) return;
                string configByte = ParaConfiguration.Substring(3,4);
                string Configbyte1 = Convert.ToString(Convert.ToInt32(configByte.Substring(0, 2), 16), 2);
                string Configbyte2 = Convert.ToString(Convert.ToInt32(configByte.Substring(2, 2), 16), 2);
                Configbyte1 = Configbyte1.PadLeft(8, '0');
                Configbyte2 = Configbyte2.PadLeft(8,'0');                
                Configbyte1 = ReverseMyString(Configbyte1);
                Configbyte2 = ReverseMyString(Configbyte2);
                configByte = Configbyte1 + Configbyte2;
                char[] configbits=configByte.ToCharArray();

                string IP = ParaConfiguration.Substring(ParaConfiguration.IndexOf('(') + 1, 2);
                IP = Convert.ToString(Convert.ToInt32(IP, 16), 2).PadLeft(8,'0');
                IP = IP.Substring(2, 2);
                DataTable dt = new DataTable("Load_Profile");
                dt.Columns.Add("Profile_Count", typeof(string));
                if (configbits[2]== '1') { dt.Columns.Add(LslookUpTable[2].strtablename, typeof(string)); }
                int pktlen = 0;

                if (ParaConfiguration.Trim(')').Trim('(').Length == 32)
                {
                    /*****************************************************************************************************
						                    |              |             |             |		  	  |
		                       (---)(---)(--|-)(---)(---)(-|--)(---)(---)|(---)(---)(--|-)(---)(---)(-|--)(---)(---)
						                    |              |             |             |		  	  |
			        Scalar       Byte 10 	|    Byte 9	   |	Byte 8	 | 	 Byte 7	   | 	Byte 6	  |    	Byte 5
			        Size         Byte 16 	|    Byte 15   |	Byte 14	 | 	 Byte 13   | 	Byte 12   |    	Byte 11
                    ******************************************************************************************************
						                    Default decimal		Default Bytes	
                    ---------------         ----------			-------------	
                    KWH 		-			3 Decimal	 		2 Byte		
                    KVAH 		-			3                	2		
                    KVARH LAG	-			3                	2		
                    KVARH LEAD	-			3                	2		
                    MIN VOLT	-			3                	2		
                    MAX VOLT	-			3                	2		
                    AVG VOLT	-			2                	2		
                    PHASE CURRENT	-		3                	2		
                    NEUTRAL CURRENT	-		3                	2		
                    AVG PF		-			3                	2		
                    ACTIVE CURRENT	-		2                	2		
                    RESERVE 3	-			3                	2		
                    RESERVE 2	-			3                	2		
                    RESERVE 1	-			0                	0		
                    RESERVE 0	-			0                	0		
                    RESERVE DUMMY	-		0                	0		
                    ******************************************************************************************************/
                    int i = 0, j = 0;
                    //6 Bytes after LS days Byte represents scalar for each LS item consisting of 3 bits
                    string scalarBits = string.Empty, scalarByte, scalarString;
                    scalarString = ParaConfiguration.Substring(9, 12);
                    for (i = 0; i < scalarString.Length; i += 2)
                    {
                        scalarByte = scalarString.Substring(i, 2);
                        scalarBits = Convert.ToString(Convert.ToInt32(scalarByte, 16), 2).PadLeft(8, '0') + scalarBits;
                    }

                    //6 Bytes after Scalar Bytes represents size in Bytes for each LS item consisting of 3 bits
                    string sizeBits = string.Empty, sizeByte, sizeString;
                    sizeString = ParaConfiguration.Substring(9 + 12, 12);
                    for (i = 0; i < sizeString.Length; i += 2)
                    {
                        sizeByte = sizeString.Substring(i, 2);
                        sizeBits = Convert.ToString(Convert.ToInt32(sizeByte, 16), 2).PadLeft(8, '0') + sizeBits;
                    }

                    i = j = 47;
                    int idx = 0;
                    string strDec = string.Empty, strSize = string.Empty;
                    while (i >= 0)
                    {

                        strDec = scalarBits[i--].ToString();
                        strDec = scalarBits[i--] + strDec;
                        strDec = scalarBits[i--] + strDec;

                        strSize = sizeBits[j--].ToString();
                        strSize = sizeBits[j--] + strSize;
                        strSize = sizeBits[j--] + strSize;

                        SetLSParamsDetails(ref idx, strSize, strDec);

                        idx++;
                    }
                }

                for (int i = 0; i < configbits.Length; i++)
                {
                    if (configbits[i] == '1')
                    {
                        pktlen += LslookUpTable[i].paramlength;
                        if (i == 2) continue;
                        dt.Columns.Add(LslookUpTable[i].strtablename, typeof(string));       
                        if (LslookUpTable[i].strtablename == "kWh") { dt.Columns.Add("MD(kW)", typeof(string)); }
                        if (LslookUpTable[i].strtablename == "kVAh") {dt.Columns.Add("MD(kVA)",  typeof(string)); }
                    }
                }

                   count = 0;
                    foreach(string datalist in tamperResult)
                    {
                       
                        count++;
                        string result = datalist.Substring(datalist.IndexOf('(') + 1, datalist.IndexOf(')') - (datalist.IndexOf('(') + 1));
                        int strIndex = 0;

                        string[] tmploadData = new string[6];
                        int loadrecorcnt = 0;
                        while (loadrecorcnt < 6) tmploadData[loadrecorcnt] = result.Substring(loadrecorcnt++ * pktlen, pktlen);                      

                        while (loadrecorcnt > 0)
                        {

                            string tmprecord = tmploadData[--loadrecorcnt];
                            if (tmprecord.Length <= 0) continue;
                            strIndex = 0;
                            DataRow newdr = dt.NewRow();
                            newdr["Profile_Count"] = dt.Rows.Count + 1 ;
                            for (int i = 0; i < configbits.Length; i++)
                            {
                                string strtemp = "";
                                string activeMD = "000.000";
                                string ApprendMD = "000.000";
                                if (configbits[i] == '1')
                                {
                                    if (LslookUpTable[i].strformatter != null)
                                    {
                                        strtemp = IECCommonMethods.ReverseProfileString(tmprecord.Substring(strIndex, LslookUpTable[i].paramlength));
                                        strIndex += LslookUpTable[i].paramlength;
                                        strtemp = (Convert.ToDouble(Convert.ToInt64(strtemp, 16)) / LslookUpTable[i].decfactor).ToString(LslookUpTable[i].strformatter);
                                        newdr[LslookUpTable[i].strtablename] = strtemp; 

                                    }
                                    else
                                    {
                                        string lsTimeStamp =IECCommonMethods.GetProfileTimestamp(tmprecord.Substring(strIndex, LslookUpTable[i].paramlength));
                                        strIndex += LslookUpTable[i].paramlength;
                                        int icount = i + 1;
                                        newdr[LslookUpTable[i].strtablename] =   lsTimeStamp  ;  

                                        if (lsTimeStamp != "00:00  00-00-00" && configbits[0] == '1')
                                        {

                                            if (IP == "10") activeMD = (Convert.ToDecimal(newdr[LslookUpTable[0].strtablename]) * 2).ToString(LslookUpTable[0].strformatter);
                                            else activeMD = (Convert.ToDecimal(newdr[LslookUpTable[0].strtablename]) * LslookUpTable[0].paramlength).ToString(LslookUpTable[0].strformatter);
                                        }
                                        if (configbits[0] == '1') newdr["MD(kW)"] =  activeMD  ;
                                        if (lsTimeStamp != "00:00  00-00-00" && configbits[1] == '1')
                                        {
                                            if (IP == "10") ApprendMD = (Convert.ToDecimal(newdr[LslookUpTable[1].strtablename]) * 2).ToString(LslookUpTable[0].strformatter);
                                            else ApprendMD = (Convert.ToDecimal(newdr[LslookUpTable[1].strtablename]) * LslookUpTable[0].paramlength).ToString(LslookUpTable[0].strformatter);
                                       }
                                        if (configbits[1] == '1') newdr["MD(kVA)"] =  ApprendMD ; 

                                    }

                                }
                            }
                            int colcnt = 0;
                            foreach (string itemValue in newdr.ItemArray.ToArray()) { if (colcnt++ > 0) newdr[colcnt-1] = "\"" + itemValue + "\""; }
                            dt.Rows.Add(newdr);                          
                           
                        }
                       
                    }


                    ReadoutDS.Tables.Add(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Profile Data Display Error !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
        

            
        }

        private void SetLSParamsDetails(ref int idx, string strSize, string strDec)
        {
            if (idx > LslookUpTable.Count - 1) return;
            if (LslookUpTable[idx].strtablename.Contains("TimeStamp")) idx++;

            int size = Convert.ToInt32(strSize, 2);
            int scalar = Convert.ToInt32(strDec, 2);

            LslookUpTable[idx].paramlength = 2 * size;
            LslookUpTable[idx].decfactor = Math.Pow(10, scalar);
        }

        public Dictionary<int, string> DailySurveyDisplayParameters()
        {
            Dictionary<int, string> DsDisplayPara = new Dictionary<int, string>();

            DsDisplayPara.Add(0, "Daily Profile (kWh)");
            DsDisplayPara.Add(1, "Daily Profile (kVAh)");
            DsDisplayPara.Add(2, "DATE-TIME");
            DsDisplayPara.Add(3, "Commulative Power On Hours\n(Seconds)");
            DsDisplayPara.Add(4, "KVARH_LEAD");
            DsDisplayPara.Add(5, "VOLTAGE_MIN");
            DsDisplayPara.Add(6, "VOLTAGE_MAX");
            DsDisplayPara.Add(7, "VOLTAGE_AVG");

            ////Readout Daily Survey Selection Byte 2
            DsDisplayPara.Add(8, "CURRENT_PHASE");
            DsDisplayPara.Add(9, "CURRENT_NEUTRAL");
            DsDisplayPara.Add(10, "PF_AVG");
            DsDisplayPara.Add(11, "ACTIVE_CURRENT");
            DsDisplayPara.Add(12, "RESERVE_3");
            DsDisplayPara.Add(13, "RESERVE_2");
            DsDisplayPara.Add(14, "RESERVE_1");
            DsDisplayPara.Add(15, "RESERVE_0");
            return DsDisplayPara;
        }

        #region Structure_ProfileReadoutLookUpTable

        public class LoadSurveyTable
        {
            public  int srno;
            public  string strtablename;
            public  double decfactor;
            public  string strformatter;
            public  int paramlength;

            public LoadSurveyTable(int nsrno, string ntablename, double nfactor, string nformatter, int nparamlength)
            {
                srno = nsrno;
                strtablename = ntablename;
                decfactor = nfactor;
                strformatter = nformatter;
                paramlength = nparamlength;
            }
        }

        public struct DailySurveyTable
        {
            public readonly int srno;
            public readonly string strtablename;
            public readonly double decfactor;
            public readonly string strformatter;
            public readonly int paramlength;

            public DailySurveyTable(int nsrno, string ntablename, double nfactor, string nformatter, int nparamlength)
            {
                srno = nsrno;
                strtablename = ntablename;
                decfactor = nfactor;
                strformatter = nformatter;
                paramlength = nparamlength;
            }
        }

        public static IList<LoadSurveyTable> LslookUpTable;

        public void LoadSurveyLookUpTable()
        {
            LslookUpTable = new Collection<LoadSurveyTable>
                        (
                          new[]
                            {                           
                                        new LoadSurveyTable(1,            "kWh",                                  1000.0,        "000.000",          4),
                                        new LoadSurveyTable(2,            "kVAh",                                 1000.0,        "000.000",          4),
                                        new LoadSurveyTable(0,            "TimeStamp",                            0,              null,             8),
                                        new LoadSurveyTable(3,            "kVArh/kVArh(Lag)",                     1000.0,        "000.00",          4),
                                        new LoadSurveyTable(4,            "kVArh/kVArh(Lead)",                    1000.0,        "000.00",          4),
                                        new LoadSurveyTable(5,            "Voltage Min",                          1000.0,        "000.00",          4),
                                        new LoadSurveyTable(6,            "Voltage Max",                          1000.0,        "000.00",          4),
                                        new LoadSurveyTable(7,            "Voltage Avg",                          100.0,         "000.00",          4),
                                        new LoadSurveyTable(8,            "Avg Phase Current/ Current",           1000.0,        "000.00",          4),
                                        new LoadSurveyTable(9,            "Avg Neutral Current/ Current",         1000.0,        "000.00",          4),
                                        new LoadSurveyTable(10,           "Avg PF",                               1000.0,        "000.00",          4),
                                        new LoadSurveyTable(11,           "Avg Current",                          100.0,         "000.00",          4),
                                        new LoadSurveyTable(12,           "Reserve",                              1000.0,        "000.00",          4),
                                        new LoadSurveyTable(13,           "Reserve",                              1000.0,        "000.00",          4),
                            }
                      );
        }

        public static readonly IList<DailySurveyTable> dslookUpTable = new ReadOnlyCollection<DailySurveyTable>
       (
           new[]
            {                           
                        new DailySurveyTable(0,            "kWh",                                  1000.0,        "000.000",          4*2),
                        new DailySurveyTable(1,            "kVAh",                                 1000.0,        "000.000",          4*2),
                        new DailySurveyTable(2,            "TimeStamp",                            0,              null,             4*2),
                        new DailySurveyTable(3,            "Power On Hours",                       1,              "0000",           4*2),
                        new DailySurveyTable(4,            "kVArh/kVArh(Lead)",                    1000.0,        "000.00",          4*2),
                        new DailySurveyTable(5,            "Voltage Min",                          1000.0,        "000.00",          4*2),
                        new DailySurveyTable(6,            "Voltage Max",                          1000.0,        "000.00",          4*2),
                        new DailySurveyTable(7,            "Voltage Avg",                          100.0,         "000.00",          4*2),

                        new DailySurveyTable(8,            "Avg Phase Current/ Current",           1000.0,        "000.00",          4),
                        new DailySurveyTable(9,            "Avg Neutral Current/ Current",         1000.0,        "000.00",          4),
                        new DailySurveyTable(10,           "Avg PF",                               1000.0,        "000.00",          4),
                        new DailySurveyTable(11,           "Avg Current",                          100.0,         "000.00",          4),
                        new DailySurveyTable(12,           "Reserve",                              1000.0,        "000.00",          4),
                        new DailySurveyTable(13,           "Reserve",                              1000.0,        "000.00",          4),
                        new DailySurveyTable(14,           "Reserve",                              1000.0,        "000.00",          4),
                        new DailySurveyTable(15,           "Reserve",                              1000.0,        "000.00",          4),

            }
       );

        #endregion

        public static string ReverseMyString(string s)
        {
            char[] arr = s.ToCharArray();
            Array.Reverse(arr);
            return new string(arr);
        }

        /// <summary>
        /// Reading Tamper Configuration
        /// </summary>
        /// <returns></returns>
        private bool ReadingTCommand()
        {
            objIECLI.DisplayStatusMsg("Reading Load Profile Configuration...", false);
            Application.DoEvents();
            Application.DoEvents();            
            int maxEventsCount = 40;
            int lsIndex = 1;
            cmbTamperCounts.Items.Clear();
            string CmdResponse = objIECLI.ReadDataBuffer("TamperTCommand");            
            if (CmdResponse.IndexOf(IECCommonMethods.ERRORPreFix) >= 0) return false;
            else if (CmdResponse.IndexOf(IECCommonMethods.ERRORCOMMFailed) >= 0) return false;
            char[] TamperBitsList = GetTamperConfigBitsList(CmdResponse);
            int tamerFlagCount = 0;
            foreach (char item in TamperBitsList)
            {
                if (item == '1') tamerFlagCount++;
            }
            if (tamerFlagCount <= 0) return true;
            while (lsIndex <= maxEventsCount)
            {
                cmbTamperCounts.Items.Add(lsIndex++);
            }
            if (cmbTamperCounts.Items.Count >= 1) cmbTamperCounts.SelectedIndex = cmbTamperCounts.Items.Count-1;
            
            return true;
        }

        /// <summary>
        /// Reading Daily Profile Configuration
        /// </summary>
        /// <returns></returns>

        private bool ReadingWCommand()
        {
            objIECLI.DisplayStatusMsg("Reading Daily Profile Configuration...", false);
            Application.DoEvents();
            Application.DoEvents();
            int noofdays = 0;
            int lsIndex = 1;
            cmbDPdays.Items.Clear();
            string CmdResponse = objIECLI.ReadDataBuffer("DPWCommand");
            if (CmdResponse.IndexOf(IECCommonMethods.ERRORPreFix) >= 0) return false;
            else if (CmdResponse.IndexOf(IECCommonMethods.ERRORCOMMFailed) >= 0) return false;            
            string BufferData = CmdResponse;
            if (CmdResponse.Contains("ER30")) noofdays = 90;
            else
            {
                string strcmdresponse = CmdResponse.Substring(CmdResponse.IndexOf('(') + 1, 8);
                string configdata = strcmdresponse.Substring(0, 4);// Convert.ToString(Convert.ToInt32(IP, 16), 4);
                string tempdays = strcmdresponse.Substring(4, 4);
                noofdays = Convert.ToInt16(tempdays, 16);
            }
            while (lsIndex <= noofdays)
            {
                cmbDPdays.Items.Add(lsIndex++);

            }
            if (cmbDPdays.Items.Count >= 1) cmbDPdays.SelectedIndex = cmbDPdays.Items.Count-1;
            return true;
        }


        /// <summary>
        /// Reading Load Profile Configuration
        /// </summary>
        /// <returns></returns>

        private bool ReadingZCommand()
        {
            objIECLI.DisplayStatusMsg("Reading Load Profile Configuration...", false);
            Application.DoEvents();
            Application.DoEvents();
            string IP = "";
            int lsdays = 0;
            int lsIndex = 1;
            cmbLPDays.Items.Clear();
            string CmdResponse = objIECLI.ReadDataBuffer("LPZCommand");
            if (CmdResponse.IndexOf(IECCommonMethods.ERRORPreFix) >= 0) return false;
            else if (CmdResponse.IndexOf(IECCommonMethods.ERRORCOMMFailed) >= 0) return false;                                        
            if (CmdResponse.Length < 8)
            {
                IP = CmdResponse.Substring(CmdResponse.IndexOf('(') + 1, 2);
                IP = Convert.ToString(Convert.ToInt32(IP, 16), 2);
                while (IP.Length < 8) { IP = "0" + IP; }
                IP = IP.Substring(2, 2);
                
            }
            else
            {
                IP = CmdResponse.Substring(CmdResponse.IndexOf('(') + 1, 2);
                IP = Convert.ToString(Convert.ToInt32(IP, 16), 2);
                string tempdays = CmdResponse.Substring(CmdResponse.IndexOf('(') + 7, 2);
                lsdays = Convert.ToInt16(tempdays, 16);
                string byte1 = "";
                string byte2 = "";
                byte1 = CmdResponse.Substring(CmdResponse.IndexOf('(') + 3, 2);
                byte1 = Convert.ToString(Convert.ToInt32(byte1, 16), 2);
                byte2 = CmdResponse.Substring(CmdResponse.IndexOf('(') + 5, 2);
                byte2 = Convert.ToString(Convert.ToInt32(byte2, 16), 2);
                 byte1 = byte1.PadLeft(8,'0');
                 byte2 = byte2.PadLeft(8, '0');
                byte1 = IECCommonMethods.ReverseString(byte1);
                byte2 = IECCommonMethods.ReverseString(byte2);
                IP = IP.PadLeft(8, '0');
                string lstabledata = byte1 + byte2;
                IP = IP.Substring(2, 2);

                if (IP == "10") lsdays = lsdays;
                else if (IP == "00") lsdays = lsdays / 2;
                else if (IP == "11") lsdays = lsdays * 2;
            }
            while (lsIndex <= lsdays)
            {
                cmbLPDays.Items.Add(lsIndex++);                 
            }
            if (cmbLPDays.Items.Count >= 1) cmbLPDays.SelectedIndex = 0;
            return true;
        }

      
        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void UploadReadoutFile(string rdFileName)
        {
            try
            {
                objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
                ts_ActionControl.Enabled = false;
                grpcontrol.Enabled = false;
                ReadoutDS = new DataSet();
                //string rdFileName = AppDomain.CurrentDomain.BaseDirectory + @"\TempIECReadout.XML";
                //openFileDialog1.Filter = "Readout Files (*.xml)|*.XML";
                //openFileDialog1.Title = "Select Readout File";
                //openFileDialog1.FileName = "";
                XMLFileHandle _objxmlfile = new XMLFileHandle();
                //if (!isReadout)
                //{
                //    if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                //    rdFileName = openFileDialog1.FileName;
                //}
                if (!File.Exists(rdFileName))
                {
                    MessageBox.Show("Invalid File Selected, File Not Exist!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                this.Cursor = Cursors.WaitCursor;
                IECMeterReadoutData _objmeternode = new IECMeterReadoutData();
                _objxmlfile.uploadfrom_IEC_file(rdFileName, _objmeternode);
                int paraCount = 0;
                while (paraCount < _objmeternode.DataNodes.Count)
                {
                    switch (_objmeternode.DataNodes[paraCount])
                    {
                        case "BillingReadout":
                           // objIECLI.DisplayStatusMsg("Uploading Billing Data ...", false);
                            DisplayBillingData(_objmeternode.MeterConfiguration[paraCount], _objmeternode.MeterData[paraCount]);
                            break;
                        case "TamperMagnetCommand":
                        case "TamperEarthCommand":
                        case "TamperReverseCommand":
                        case "TamperSWCommand":
                        case "TamperNDCommand":
                        case "TamperESDCommand":
                        case "TamperLowVoltageCommand":
                        case "TamperLowPFCommand":
                        case "TamperOverLoadCommand":
                        case "TamperOverVoltageCommand":
                        case "TamperOverCurrentCommand":
                        case "TamperCoverOpenCommand":
                           // objIECLI.DisplayStatusMsg("Uploading Tamper Profile Data ...", false);
                            DisplayTamperData(_objmeternode.DataNodes[paraCount], _objmeternode.MeterConfiguration[paraCount], _objmeternode.MeterData[paraCount]);
                            break;
                        case "DailyProfileReadout":
                           // objIECLI.DisplayStatusMsg("Uploading Daily Profile Data ...", false);
                            DisplayDailyProfile(_objmeternode.MeterConfiguration[paraCount], _objmeternode.MeterData[paraCount]);
                            break;
                        case "LoadProfileReadout":
                            //objIECLI.DisplayStatusMsg("Uploading Load Profile Data ...", false);
                            DisplayLoadProfile(_objmeternode.MeterConfiguration[paraCount], _objmeternode.MeterData[paraCount]);
                            break;
                    }
                    paraCount++;

                }

                if (ReadoutDS.Tables.Count <= 0) { MessageBox.Show("No Data To Generate Report !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
               // objIECLI.DisplayStatusMsg("Generating Report...", false);
                Application.DoEvents();
                Thread waitwindowTh = null;
                waitwindowTh = new Thread(new ThreadStart(objLI.DoSplash));
                waitwindowTh.Start();
                ServiceClass.ServiceInstance.ExportDataSetToExcell(ReadoutDS);
                //objIECLI.DisplayStatusMsg("Report Generated !", false);
                waitwindowTh.Abort();

            }
            catch (Exception ex)
            {
                //objIECLI.DisplayStatusMsg("Unable To Uploaded Readout Data !", true);
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ts_ActionControl.Enabled = true;
                grpcontrol.Enabled = true;
                this.Cursor = Cursors.Default;
            }
        }

        private void chkTamper_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTamper.Checked) chkBilling.Checked = true;
        }

        private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
           // bool uploadcheckstatus = chkAutoUpload.Checked;
            Control.ControlCollection objselectedOption = this.grpReadoutSelection.Controls;
            foreach (Control C in objselectedOption)
            {
                try
                {
                    if (((CheckBox)C).Name != chkAutoUpload.Name) ((CheckBox)C).Checked = chkSelectAll.Checked;
                }
                catch (Exception)
                {
                }
            }
            //chkAutoUpload.Checked = uploadcheckstatus;
        }
        
    }    
}
