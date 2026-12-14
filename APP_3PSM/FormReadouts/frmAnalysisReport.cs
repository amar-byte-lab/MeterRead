using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Globalization;
using System.IO;
using Microsoft.Office.Interop.Excel;
using System.Text.RegularExpressions;
using Utilities;
using System.Xml.XPath;
using ApplicationInterface;
using App_1Phase;
using SystemSecurityLibrary;
namespace APP_3Phase
{
    public partial class frmAnalysisReport : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        const string regexFile = @"(<DLMS-PT-3PH>[\w\W](.*?)</DLMS-PT-3PH>)";
        const string regexMID = @"(<METERID>[\w\W](.*?)</METERID>)";
        const string regexRDSTAMP = @"(<READOUTTIMESTAMP>[\w\W](.*?)</READOUTTIMESTAMP>)";
        const string regexINST = @"(<INSTANT>[\w\W](.*?)</INSTANT>)";
        const string regexBILL = @"(<BILLING>[\w\W](.*?)</BILLING>)";
        const string regexTAMP = @"(<TAMPER>[\w\W](.*?)</TAMPER>)";
        const string regexLS = @"(<LS>[\w\W](.*?)</LS>)";
        const string regexDS = @"(<DS>[\w\W](.*?)</DS>)";
        const string regexLDSW = @"(<LoadSwitch>[\w\W](.*?)</LoadSwitch>)";
        const string regexNP = @"(<NAMEPLATE>[\w\W](.*?)</NAMEPLATE>)";
        const string regexDataValue = @"(<START>[\w\W](.*?)<END>)";
        const string regexObjectDataValue = @"(\r\n[\w\W](.*?)\r\n)";
        DataGridView[] dgvTamperGrid;
        const string  dsName = "TempSU";
        const string XMLSUFileName = "\\E450_TempSU.xml";
        AppSettings objappSettings = new AppSettings();
        string FileMeterID = string.Empty;
        string ReadingDateTime = string.Empty;
        string ReadingFileName = string.Empty;
        Dictionary<string, string> tampaerstatus = new Dictionary<string, string>();
        string rdFileName = string.Empty;
        StandardDateTime objstddt = new StandardDateTime();
        List<MeterReadoutData> listmeterdata = new List<MeterReadoutData>();
        AppSettings objaps = new AppSettings();
        DisplayParameterList objDip = new DisplayParameterList();
        int TamperStatusdataPosition = -1;
        public string mFileName
        {
            get { return rdFileName; }
            set { rdFileName = value; }
        }

        public frmAnalysisReport(string fname)
        {
            InitializeComponent();
            //dgvTamperGrid = new DataGridView[] { dgvTamperCompartment1, dgvTamperCompartment2, dgvTamperCompartment3, dgvTamperCompartment4, dgvTamperCompartment5, dgvTamperCompartment6, dgvTamperCompartment7 };
            rdFileName = fname;

            //if (objaps.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH) 
                dgvTamperGrid = new DataGridView[] { dgvTamperCompartment1, dgvTamperCompartment2, dgvTamperCompartment3, dgvTamperCompartment4, dgvTamperCompartment5, dgvTamperCompartment6, dgvTamperCompartment7, dgvTamperCompartment8, dgvTamperCompartment9 };
            //else
            //{
            //    tabControlTamper.TabPages.RemoveAt(tabControlTamper.TabPages.Count - 1);
            //    dgvTamperGrid = new DataGridView[] { dgvTamperCompartment1, dgvTamperCompartment2, dgvTamperCompartment3, dgvTamperCompartment4, dgvTamperCompartment5, dgvTamperCompartment6 };
            //}
        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void frmAnalysisReport_Load(object sender, EventArgs e)
        { 
            try
            {
                ResetScreen();
                AddTamperStatus();
                updatelablstamperdetails();
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                System.Windows.Forms.Application.DoEvents();
                objLI.DisplayStatusMsg("Uploading file ....", false);
                if(UploadReadoutXML())
                    objLI.DisplayStatusMsg("File Uploaded Successfully", false);
                else
                    objLI.DisplayStatusMsg("Error in File Uploading", true);
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }


        private bool UploadReadoutXML()
        {
           
            if (!File.Exists(rdFileName))
            {
                MessageBox.Show("Invalid File Selected, File Not Exist!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            string strFileData = DLMSDataStracture.ReadUserFileData(rdFileName);
            string filetag = Utilities.GlobalVariable.XmlMeterType.GSDLMSE350.ToString() + "<"; //---1Phase File Format
       
           // if (objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH) filetag = Utilities.GlobalVariable.XmlMeterType.RFE250.ToString() + "<";
            if (strFileData.Contains(filetag)) //--If Contain 1 Phase Readout File-----
            {
                MessageBox.Show("Invalid File Selection\nPlease select correct readout file", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            XMLFileHandle _objxmlfile = new XMLFileHandle();


            if (!XMLFileHandle.ComputeReadoutChecksumFromXml(rdFileName))
            {
                MessageBox.Show("Invalid file\nProgram CRC is mismatched", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            ResetScreen();
           
            System.Windows.Forms.Application.DoEvents();

            listmeterdata = _objxmlfile.uploadfromfile(rdFileName);

            if (listmeterdata == null || listmeterdata.Count == 0)
                return false;

            DisplayData();

            return true;
        }


        /// <summary>
        /// Method Name : DisplayData
        /// Details : Format data and parse to datagridview based on index
        /// </summary>
        /// <param name="iindex"></param>
        private void DisplayData()
        {
            try
            {
                string MeterID = string.Empty;
                string readoutDateTime = string.Empty;
                this.Cursor = Cursors.WaitCursor;
                string InstantDataValue = string.Empty;
                string BillingDataValue = string.Empty;
                string TamperDataValue = string.Empty;
                string LSDataValue = string.Empty;
                string DSDataValue = string.Empty;
                string NamePlateDataValue = string.Empty;
                int iindex = 0;
                lbmeterid.Text = "";

                DataGridView[] dgv = new DataGridView[] { dgvGeneralProfile, dgvBillingProfile, dgvTamperCompartment1, dgvLSProfile, dgvDSProfile, dgvLoadSwitchProfile, dgvNamePlate };
                string[] readparam = new string[] { "Instant", "Billing", "Tamper", "LoadSurvey", "DailySurvey", "LoadSwitch", "NamePlate" };
                PictureBox[] TickArray = new PictureBox[] { TickInstant, TickBilling, TickTamper, TickLS, TickDS, TickLDSW, TickNamePlate };
                
                objLI.DisplayStatusMsg("Uploading Data . . . .", false);

                lbmeterid.Text = listmeterdata[0].MeterID;
                lbtimestamp.Text = listmeterdata[0].TimeStamp;
              
                for (int iparamcount = 0; iparamcount < readparam.Count(); iparamcount++)
                {
                    args = new UpdateEventArgs("Uploading " + readparam[iparamcount] + "Data...", false);
                    UpdateMsg(this, args);
                   // objLI.DisplayStatusMsg("Uploading " + readparam[iparamcount] + "Data...", false);

                    System.Windows.Forms.Application.DoEvents();

                    if (DisplayDLMSUploadData(iindex, readparam[iparamcount], dgv[iparamcount]))
                    {
                        TickArray[iparamcount].Image = APP_3Phase.Properties.Resources.Tick_View;
                    }
                    else
                    {
                        TickArray[iparamcount].Image = APP_3Phase.Properties.Resources.Cancel_View;
                    }

                }

                objLI.DisplayStatusMsg("Data Uploaded Successfully !", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Display Selected Readout File Data!" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                objLI.DisplayStatusMsg("Unable To Display Selected Readout File Data!", true);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private bool DisplayDLMSUploadData(int iindex, string strtagname, DataGridView dgv)
        {
            try
            {
                List<byte> ObjectList = new List<byte>();
                List<byte> ValueList = new List<byte>();
                List<byte> ObjectScalarList = new List<byte>();
                List<byte> ValueUnitList = new List<byte>();
                int idataindex = XMLFileHandle.GetObjectIndex(listmeterdata, strtagname, iindex);
                int iscalarindex = XMLFileHandle.GetScalarIndex(listmeterdata, strtagname, iindex);
                int historyIndex = -1;
                int objint;
                int MAXTAMPERCOUNT = dgvTamperGrid.Length;

                if (dgv != null || dgv.RowCount > 0) dgv.Rows.Clear();

                if (idataindex < 0) return false;

                ObjectList = listmeterdata[iindex].MeterObjectData[idataindex].ObjectData[0].ToList();// DLMSDataStracture.GetByteFromHexStringPattern(InstData[0]).ToList();
                ValueList = listmeterdata[iindex].MeterObjectData[idataindex].DataValue[0].ToList();

                if (!strtagname.Contains("NamePlate"))
                {
                    ObjectScalarList = listmeterdata[iindex].MeterScalarData[iscalarindex].ScalarObjct[0].ToList();
                    ValueUnitList = listmeterdata[iindex].MeterScalarData[iscalarindex].ScalarData[0].ToList();

                    if (ObjectList.Count <= 0 || ValueList.Count <= 0) return false;
                }

                string strcal = listmeterdata[iindex].MeterObjectData[idataindex].DataCount.ToString();
                int.TryParse(strcal, out objint);
                historyIndex = objint;

                switch (strtagname)
                {
                    case "Instant":
                        if (ValueUnitList.Count <= 0 || iscalarindex < 0) return false;
                        FillObjectInGrid(ObjectList.ToArray(), dgv);
                        FillInstDataInGrid(ValueList.ToArray());
                        System.Data.DataTable instantDT = DisplayUnitObjectInGrid(ObjectScalarList.ToArray());
                        if (ValueUnitList.Count <= 0) return false;
                        UpdateUnit(ValueUnitList.ToArray(), instantDT);
                        ApplyScalarUnit(dgv);
                        break;

                    case "Billing":
                        if (ValueUnitList.Count <= 0 || iscalarindex < 0) return false;
                        FillObjectInGrid(ObjectList.ToArray(), dgv);
                        FillBillingDataInGrid(ValueList.ToArray(), historyIndex);
                        System.Data.DataTable BillDT = DisplayUnitObjectInGrid(ObjectScalarList.ToArray());
                        if (ValueUnitList.Count <= 0) return false;
                        UpdateUnit(ValueUnitList.ToArray(), BillDT);
                        ApplyScalarUnit(dgv);
                        break;

                    case "Tamper":
                        historyIndex += 1;
                        if (ValueUnitList.Count <= 0) return false;
                        System.Data.DataTable TampDT = DisplayUnitObjectInGrid(ObjectScalarList.ToArray());
                        UpdateUnit(ValueUnitList.ToArray(), TampDT);
                        int cmpCount = 0;

                        while (cmpCount <= MAXTAMPERCOUNT)
                        {
                            if (idataindex >= listmeterdata[iindex].MeterObjectData.Count) break;

                            if (!listmeterdata[iindex].MeterObjectData[idataindex].NodeName.Contains(strtagname)) break;
                            
                            //if (listmeterdata[iindex].MeterObjectData[idataindex].DataNodeName != strtagname + " " + (cmpCount + 1).ToString()) { cmpCount++; continue; }
                            
                            dgvTamperGrid[cmpCount].RowCount = 0; dgvTamperGrid[cmpCount].ColumnCount = 0; dgvTamperGrid[cmpCount].DataSource = null;
                            
                                ObjectList = listmeterdata[iindex].MeterObjectData[idataindex].ObjectData[0].ToList();
                                ValueList = listmeterdata[iindex].MeterObjectData[idataindex].DataValue[0].ToList();
                                if (ValueList.Count > 1 && ValueList[1] > 0)
                                {
                                    FillProfileObjectInGrid(ObjectList.ToArray(), dgvTamperGrid[cmpCount]);
                                    if (ValueList.Count <= 0) { cmpCount++; continue; }
                                    FillTamperDataInGrid(ValueList.ToArray(), dgvTamperGrid[cmpCount], historyIndex);
                                    ApplyProfileScalarUnit(dgvTamperGrid[cmpCount]);
                                    ApplyTamperEventCodeParameterName(dgvTamperGrid[cmpCount]);
                                }
                            idataindex++;
                            cmpCount++;
                        }
                        break;

                    case "LoadSurvey":
                        TamperStatusdataPosition = 0;
                        if (ValueUnitList.Count <= 0 || iscalarindex < 0) return false;
                        TampDT = DisplayUnitObjectInGrid(ObjectScalarList.ToArray());
                        UpdateUnit(ValueUnitList.ToArray(), TampDT);
                        FillProfileObjectInGrid(ObjectList.ToArray(), dgv);
                        FillLSDataInGrid(ValueList.ToArray(), dgv);
                        ApplyLoadSurveyScalarUnit();
                        break;

                    case "DailySurvey":
                        if (ValueUnitList.Count <= 0 || iscalarindex < 0) return false;
                        TampDT = DisplayUnitObjectInGrid(ObjectScalarList.ToArray());
                        UpdateUnit(ValueUnitList.ToArray(), TampDT);
                        dgv.RowCount = 0; dgv.ColumnCount = 0; dgv.DataSource = null;
                        FillProfileObjectInGrid(ObjectList.ToArray(), dgv);
                        FillDSDataInGrid(ValueList.ToArray(), dgv);
                        if (ValueUnitList.Count <= 0) return false;
                        ApplyProfileScalarUnit(dgv);
                        break;
                    case "LoadSwitch":
                        if (ValueUnitList.Count <= 0 || iscalarindex < 0) return false;
                        TampDT = DisplayUnitObjectInGrid(ObjectScalarList.ToArray());
                        UpdateUnit(ValueUnitList.ToArray(), TampDT);
                        dgv.RowCount = 0; dgv.ColumnCount = 0; dgv.DataSource = null;
                        FillProfileObjectInGrid(ObjectList.ToArray(), dgv);
                        FillLDSWDataInGrid(ValueList.ToArray(), dgv);
                        if (ValueUnitList.Count <= 0) return false;
                        ApplyProfileScalarUnit(dgv);
                        break;
                    case "NamePlate":
                        FillObjectInGrid(ObjectList.ToArray(), dgv);
                        FillNamePlateDataInGrid(ValueList.ToArray());
                        //int istart = idataindex;
                        //FillObject();
                        //while (true)
                        //{
                        //    if (istart >= listmeterdata[iindex].MeterObjectData.Count || !listmeterdata[iindex].MeterObjectData[istart].NodeName.Contains(strtagname)) break;
                        //    //FillDataInGridObjectWise(listmeterdata[iindex].MeterObjectData[istart].DataValue[0], istart - idataindex);
                        //    FillNamePlateDataInGrid(listmeterdata[iindex].MeterObjectData[istart].DataValue[0]);
                        //    istart++;
                        //}
                        break;
                };

                return true;
            }
            catch (Exception)
            {
            }
            finally
            {
                //tabControl1.TabPages[0].Show();
                GC.Collect();
            }

            return false;

        }

        private void AddTamperStatus()
        { 
            if (objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)tampaerstatus = objDip.FillEventStatusNonSmartMeter();
            else  tampaerstatus = objDip.FillEventStatusSmartMeter();
        }


        private void updatelablstamperdetails()
        {
            for (int i = 1; i <= tampaerstatus.Count; i++)
            {
                System.Windows.Forms.Label lb = (System.Windows.Forms.Label)panel1.Controls["lbval" + i.ToString()];
                lb.Text = tampaerstatus.Values.ElementAt(i - 1).Replace("/", ":");

                lb = (System.Windows.Forms.Label)panel1.Controls["lbkey" + i.ToString()];
                lb.Text = tampaerstatus.Keys.ElementAt(i - 1);
            }

        }

        private void ResetScreen()
        {

           
            TickInstant.Image = null;
            TickBilling.Image = null;
            TickTamper.Image = null;
            TickLS.Image = null;
            TickDS.Image = null;
            TickLDSW.Image = null;
            TickNamePlate.Image = null;

            dgvGeneralProfile.RowCount = 0;
            dgvGeneralProfile.DataSource = null;
          

            dgvNamePlate.RowCount = 0;
            dgvNamePlate.DataSource = null;
            

            dgvBillingProfile.RowCount = 0;
            dgvBillingProfile.ColumnCount = 5;
            dgvBillingProfile.DataSource = null;
            int tampgridCount=0;
            while (tampgridCount < dgvTamperGrid.Length)
            {
                dgvTamperGrid[tampgridCount].RowCount = 0;
                dgvTamperGrid[tampgridCount].ColumnCount = 0;
                dgvTamperGrid[tampgridCount++].DataSource = null;
            }

            dgvLSProfile.RowCount = 0;
            dgvLSProfile.ColumnCount = 0;
            dgvLSProfile.DataSource = null;
            
            dgvDSProfile.RowCount = 0;
            dgvDSProfile.ColumnCount = 0;
            dgvDSProfile.DataSource = null;

            dgvLoadSwitchProfile.RowCount = 0;
            dgvLoadSwitchProfile.ColumnCount = 0;
            dgvLoadSwitchProfile.DataSource = null;
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblUpload_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialog1.Filter = "Readout Files (*.xml)|*.XML";
                openFileDialog1.Title = "Select Readout File";
                openFileDialog1.FileName = "";

                if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                rdFileName = openFileDialog1.FileName;
                if(UploadReadoutXML())
                    objLI.DisplayStatusMsg("File Uploaded Successfully", false);
                else
                    objLI.DisplayStatusMsg("Error in File Uploading", true);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Process The Selected Readout File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetFileData()
        {
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                openFileDialog1.Filter = "Readout Files (*.lng)|*.LNG";
                openFileDialog1.Title = "Select Readout File";
                openFileDialog1.FileName = "";
                string fileName = "";
                if (openFileDialog1.ShowDialog() != DialogResult.OK) return "";
                fileName = openFileDialog1.FileName;
                if (!File.Exists(fileName))
                {
                    MessageBox.Show("Invalid File Selected, File Not Exist!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return "";
                }
                string strFileData = DLMSDataStracture.ReadUserFileData(fileName);
                if (!strFileData.Contains("DLMS-PT-3PH"))
                {
                    MessageBox.Show("Invalid File Selected, Please Select 3Phase Readout File!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return "";
                }
                if (fileName.LastIndexOf("\\") > 0) ReadingFileName = fileName.Substring(fileName.LastIndexOf("\\") + 1);
                return strFileData;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected Readout File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "";
            }
        }

        private void DisplayData(string fileContentData)
        {
            try
            {
                string MeterID = string.Empty;
                string readoutDateTime = string.Empty;
                string InstantDataValue = string.Empty;
                string BillingDataValue = string.Empty;
                string TamperDataValue = string.Empty;
                string LSDataValue = string.Empty;
                string DSDataValue = string.Empty;
                string LDSWDataValue = string.Empty;
                string NamePlateDataValue = string.Empty;
                this.Cursor = Cursors.WaitCursor;
                ReadingDateTime = "";
                FileMeterID = "";
                if (ISValidTagedData(fileContentData, regexFile).Length <= 0)
                {
                    MessageBox.Show("Invalid Readout File Tag !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if ((MeterID = ISValidTagedData(fileContentData, regexMID)).Length <= 0)
                {
                    MessageBox.Show("Invalid Readout File Meter ID !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if ((readoutDateTime = ISValidTagedData(fileContentData, regexRDSTAMP)).Length <= 0)
                {
                    MessageBox.Show("Invalid Readout File Time Stamp !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
               
               
                string MeterIDValue = GetobjectDataValue(MeterID).Replace("\r\n", "");
                string dattime = GetobjectDataValue(readoutDateTime).Replace("\r\n", "");
               // this.Text = "Analysis Report For " + "  File :[" + rdFileName.Substring(rdFileName.LastIndexOf("\\") + 1) + "]     Meter Sno. : [" + MeterIDValue + " ]    Readout Date Time : [" + dgvFileRecodsList.Rows[selfileListIDX].Cells[2].Value + " ]";
                FileMeterID = MeterIDValue;
                if (dattime.Length >= 14) ReadingDateTime = dattime.Substring(6, 2) + "/" + dattime.Substring(4, 2) + "/" + dattime.Substring(0, 4) + "/" + "  " + dattime.Substring(8, 2) + ":" + dattime.Substring(10, 2) + ":"  + dattime.Substring(12, 2);
                if ((InstantDataValue = ISValidTagedData(fileContentData, regexINST)).Length > 0)
                {
                    objLI.DisplayStatusMsg("Uploading Instant Data...", false);
                    DisplayInstantData(InstantDataValue);
                    TickInstant.Image = APP_3Phase.Properties.Resources.Tick_View;
                }
                if ((BillingDataValue = ISValidTagedData(fileContentData, regexBILL)).Length > 0)
                {
                    objLI.DisplayStatusMsg("Uploading Billing Data...", false);
                    DisplayBillingData(BillingDataValue);
                    TickBilling.Image = APP_3Phase.Properties.Resources.Tick_View;
                }
                if ((TamperDataValue = ISValidTagedData(fileContentData, regexTAMP)).Length > 0)
                {
                    objLI.DisplayStatusMsg("Uploading Tamper Data...", false);
                    DisplayTamperData(TamperDataValue);
                    TickTamper.Image = APP_3Phase.Properties.Resources.Tick_View;
                }
                if ((LSDataValue = ISValidTagedData(fileContentData, regexLS)).Length > 0)
                {
                    objLI.DisplayStatusMsg("Uploading Load Survey Data...", false);
                    DisplayLSData(LSDataValue);
                    TickLS.Image = APP_3Phase.Properties.Resources.Tick_View;
                }
                if ((DSDataValue = ISValidTagedData(fileContentData, regexDS)).Length > 0)
                {
                    objLI.DisplayStatusMsg("Uploading Daily Profile Data...", false);
                    DisplayDSData(DSDataValue);
                    TickDS.Image = APP_3Phase.Properties.Resources.Tick_View;
                }
                if ((LDSWDataValue = ISValidTagedData(fileContentData, regexLDSW)).Length > 0)
                {
                    objLI.DisplayStatusMsg("Uploading Load Switch Profile Data...", false);
                    DisplayLoadSwitchData(LDSWDataValue);
                    TickDS.Image = APP_3Phase.Properties.Resources.Tick_View;
                }
                if ((NamePlateDataValue = ISValidTagedData(fileContentData, regexNP)).Length > 0)
                {
                    objLI.DisplayStatusMsg("Uploading Nampe Plate Data...", false);
                    DisplayNamePlateData(NamePlateDataValue);
                    TickNamePlate.Image = APP_3Phase.Properties.Resources.Tick_View;
                }
                objLI.DisplayStatusMsg("Data Uploaded !", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Display Selected Readout File Data!" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                objLI.DisplayStatusMsg("Unable To Display Selected Readout File Data!", true);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private string ISValidTagedData(string fileContentData,string regestag)
        {
            try
            {
                MatchCollection matches = Regex.Matches(fileContentData, regestag, RegexOptions.Singleline | RegexOptions.Compiled | RegexOptions.Multiline);
                int MatchCnt = 0;                 
                string[] MatchResult = new string[matches.Count];
                string tagdata=string.Empty;
                foreach (Match match in matches)
                {
                    GroupCollection groups = match.Groups;
                    MatchResult[MatchCnt++] = groups["0"].Value;
                    tagdata += MatchResult[MatchCnt - 1];
                }
                if (MatchResult.Length > 0) return tagdata;
                else return "";
            }
            catch (Exception)
            {
                return "";
            }
        }

        private string[] SpeceficGroupDataValue(string speceficGroupData, string regDataValue)
        {
            try
            {
                MatchCollection matches = Regex.Matches(speceficGroupData, regDataValue, RegexOptions.Singleline | RegexOptions.Compiled | RegexOptions.Multiline);
                int MatchCnt = 0;                 
                string[] MatchResult = new string[matches.Count];
                string tagdata=string.Empty;
                foreach (Match match in matches)
                {
                    GroupCollection groups = match.Groups;
                    MatchResult[MatchCnt++] = groups["0"].Value;                    
                }
                if (MatchResult.Length > 0) return MatchResult;
                else return null;
            }
            catch (Exception)
            {
               return null;
            }
        }       

        private string GetobjectDataValue(string objectDataValue)
        {
            try
            {
                MatchCollection matches = Regex.Matches(objectDataValue, regexObjectDataValue, RegexOptions.Singleline | RegexOptions.Compiled | RegexOptions.Multiline);
                int MatchCnt = 0;
                string[] MatchResult = new string[matches.Count];
                string tagdata = string.Empty;
                foreach (Match match in matches)
                {
                    GroupCollection groups = match.Groups;
                    MatchResult[MatchCnt++] = groups["0"].Value;
                }
                if (MatchResult.Length > 0) return MatchResult[0].ToString();
                else return "";
            }
            catch (Exception)
            {
                return "";
            }
        }

        private void DisplayInstantData(string InstantDataValue)
        {
            try
            {
                string[] InstData = SpeceficGroupDataValue(InstantDataValue, regexDataValue);
                if (InstData.Length < 4) return;
                byte[] InstDataBytes = new byte[InstData.Length];
                List<byte> InstObjectList = new List<byte>();
                List<byte> InstValueList = new List<byte>();
                List<byte> InstObjectScalarList = new List<byte>();
                List<byte> InstValueUnitList = new List<byte>();
                int iDxCount=0;
                while(iDxCount < InstData.Length)
                {
                    InstData[iDxCount] = GetobjectDataValue(InstData[iDxCount]).Replace("\r\n","");
                    iDxCount++;
                }
                InstObjectList = DLMSDataStracture.GetByteFromHexStringPattern(InstData[0]).ToList();
                InstValueList = DLMSDataStracture.GetByteFromHexStringPattern(InstData[1]).ToList();
                InstObjectScalarList = DLMSDataStracture.GetByteFromHexStringPattern(InstData[2]).ToList();
                InstValueUnitList = DLMSDataStracture.GetByteFromHexStringPattern(InstData[3]).ToList();
                //---------------Display Instant Value----------------------------------------
                if (InstObjectList.Count <= 0) return;      
                FillObjectInGrid(InstObjectList.ToArray(),dgvGeneralProfile);
                if (InstValueList.Count <= 0) return;      
                FillInstDataInGrid(InstValueList.ToArray());
                System.Data.DataTable instantDT = DisplayUnitObjectInGrid(InstObjectScalarList.ToArray());
                UpdateUnit(InstValueUnitList.ToArray(), instantDT);
                ApplyScalarUnit(dgvGeneralProfile);
            }
            catch (Exception)
            {
            }

        }

        private void DisplayBillingData(string BillingDataValue)
        {
            try
            {
                int objint;
                string[] BillingData = SpeceficGroupDataValue(BillingDataValue, regexDataValue);
                if (BillingData.Length < 4) return;
                byte[] BillingDataBytes = new byte[BillingData.Length];
                List<byte> BillingObjectList = new List<byte>();
                List<byte> BillingValueList = new List<byte>();
                List<byte> BillingObjectScalarList = new List<byte>();
                List<byte> BillingValueUnitList = new List<byte>();
                int iDxCount = 0;
                while (iDxCount < BillingData.Length)
                {
                    BillingData[iDxCount] = GetobjectDataValue(BillingData[iDxCount]).Replace("\r\n", "");
                    iDxCount++;
                }
                int historyIndex = -1;
                if (int.TryParse(BillingData[0], out objint)) historyIndex = Convert.ToInt16(BillingData[0]);
                BillingObjectList = DLMSDataStracture.GetByteFromHexStringPattern(BillingData[1]).ToList();
                BillingValueList = DLMSDataStracture.GetByteFromHexStringPattern(BillingData[2]).ToList();
                BillingObjectScalarList = DLMSDataStracture.GetByteFromHexStringPattern(BillingData[3]).ToList();
                BillingValueUnitList = DLMSDataStracture.GetByteFromHexStringPattern(BillingData[4]).ToList();
                
                //---------------Display Billingant Value----------------------------------------
                if (BillingObjectList.Count <= 0) return;     
                FillObjectInGrid(BillingObjectList.ToArray(), dgvBillingProfile);
                if (BillingValueList.Count <= 0) return;     
                FillBillingDataInGrid(BillingValueList.ToArray(), historyIndex);
                System.Data.DataTable BillDT = DisplayUnitObjectInGrid(BillingObjectScalarList.ToArray());
                UpdateUnit(BillingValueUnitList.ToArray(), BillDT);
                ApplyScalarUnit(dgvBillingProfile);
            }
            catch (Exception)
            {
            }

        }

        private void DisplayTamperData(string TamperDataValue)
        {
            try
            {
                int objint;
                string[] TamperData = SpeceficGroupDataValue(TamperDataValue, regexDataValue);
                if (TamperData.Length < 12) return;
                byte[] TamperDataBytes = new byte[TamperData.Length];
                List<byte> TamperObjectList = new List<byte>();
                List<byte> TamperObjectList1 = new List<byte>();
                List<byte> TamperObjectList2 = new List<byte>();
                List<byte> TamperValueList = new List<byte>();
                List<byte> TamperObjectScalarList = new List<byte>();
                List<byte> TamperValueUnitList = new List<byte>();
                int iDxCount = 0;
                while (iDxCount < TamperData.Length)
                {
                    TamperData[iDxCount] = GetobjectDataValue(TamperData[iDxCount]).Replace("\r\n", "");
                    iDxCount++;
                }
                int historyIndex = -1;
                if (int.TryParse(TamperData[0], out objint)) historyIndex = Convert.ToInt16(TamperData[0]) + 1;
                TamperObjectList = DLMSDataStracture.GetByteFromHexStringPattern(TamperData[1]).ToList();
                TamperObjectList1 = DLMSDataStracture.GetByteFromHexStringPattern(TamperData[2]).ToList();               
                TamperObjectScalarList = DLMSDataStracture.GetByteFromHexStringPattern(TamperData[TamperData.Length-2]).ToList();
                TamperValueUnitList = DLMSDataStracture.GetByteFromHexStringPattern(TamperData[TamperData.Length - 1]).ToList();

                //---------------Display Tamperant Value----------------------------------------
                System.Data.DataTable TampDT = DisplayUnitObjectInGrid(TamperObjectScalarList.ToArray());            
                UpdateUnit(TamperValueUnitList.ToArray(), TampDT);

                int cmpCount=0;
                while (cmpCount < tabControlTamper.TabCount)
                {
                     
                    dgvTamperGrid[cmpCount].RowCount = 0; dgvTamperGrid[cmpCount].ColumnCount = 0; dgvTamperGrid[cmpCount].DataSource = null;
                    
                    if (cmpCount == 2)
                    {
                        if (TamperObjectList1.Count <= 0) { cmpCount++; continue; }
                        FillProfileObjectInGrid(TamperObjectList1.ToArray(), dgvTamperGrid[cmpCount]); //---Power
                    }                    
                    else
                    {
                        if (TamperObjectList.Count <= 0) { cmpCount++; continue; }
                        FillProfileObjectInGrid(TamperObjectList.ToArray(), dgvTamperGrid[cmpCount]);
                    }
                    TamperValueList = DLMSDataStracture.GetByteFromHexStringPattern(TamperData[cmpCount + 3]).ToList();
                    if (TamperValueList.Count <= 0) { cmpCount++; continue; } 
                     FillTamperDataInGrid(TamperValueList.ToArray(), dgvTamperGrid[cmpCount], historyIndex);
                   
                   
                        if (dgvTamperGrid[cmpCount].Rows.Count > 3) { ApplyProfileScalarUnit(dgvTamperGrid[cmpCount]);  }                       
                   
                    if (dgvTamperGrid[cmpCount].Rows.Count > 3) { ApplyTamperEventCodeParameterName(dgvTamperGrid[cmpCount]); }
                    cmpCount++;
                }
                
                
            }
            catch (Exception)
            {
            }
        }

        private void DisplayLSData(string LSDataValue)
        {
            try
            {                
                string[] LSData = SpeceficGroupDataValue(LSDataValue, regexDataValue);
                if (LSData.Length < 4) return;
                byte[] LSDataBytes = new byte[LSData.Length];
                List<byte> LSObjectList = new List<byte>();
                List<byte> LSValueList = new List<byte>();
                List<byte> LSObjectScalarList = new List<byte>();
                List<byte> LSValueUnitList = new List<byte>();
                int iDxCount = 0;
                while (iDxCount < LSData.Length)
                {
                    LSData[iDxCount] = GetobjectDataValue(LSData[iDxCount]).Replace("\r\n", "");
                    iDxCount++;
                }                
                LSObjectList = DLMSDataStracture.GetByteFromHexStringPattern(LSData[0]).ToList();
                LSValueList = DLMSDataStracture.GetByteFromHexStringPattern(LSData[1]).ToList();
                LSObjectScalarList = DLMSDataStracture.GetByteFromHexStringPattern(LSData[2]).ToList();
                LSValueUnitList = DLMSDataStracture.GetByteFromHexStringPattern(LSData[3]).ToList();

                //---------------Display LSant Value----------------------------------------
                if (LSObjectScalarList.Count <= 0) return;  
                System.Data.DataTable TampDT = DisplayUnitObjectInGrid(LSObjectScalarList.ToArray());
                UpdateUnit(LSValueUnitList.ToArray(), TampDT);               
                dgvLSProfile.RowCount = 0; dgvLSProfile.ColumnCount = 0; dgvLSProfile.DataSource = null;
                FillProfileObjectInGrid(LSObjectList.ToArray(), dgvLSProfile);
                if (LSValueList.Count <= 0) return;  
                 FillLSDataInGrid(LSValueList.ToArray(), dgvLSProfile);
                ApplyLoadSurveyScalarUnit();
               
            }
            catch (Exception)
            {
            }

        }

        private void DisplayDSData(string DSDataValue)
        {
            try
            {
                string[] DSData = SpeceficGroupDataValue(DSDataValue, regexDataValue);
                if (DSData.Length < 4) return;
                byte[] DSDataBytes = new byte[DSData.Length];
                List<byte> DSObjectList = new List<byte>();
                List<byte> DSValueList = new List<byte>();
                List<byte> DSObjectScalarList = new List<byte>();
                List<byte> DSValueUnitList = new List<byte>();
                int iDxCount = 0;
                while (iDxCount < DSData.Length)
                {
                    DSData[iDxCount] = GetobjectDataValue(DSData[iDxCount]).Replace("\r\n", "");
                    iDxCount++;
                }
                DSObjectList = DLMSDataStracture.GetByteFromHexStringPattern(DSData[0]).ToList();
                DSValueList = DLMSDataStracture.GetByteFromHexStringPattern(DSData[1]).ToList();
                DSObjectScalarList = DLMSDataStracture.GetByteFromHexStringPattern(DSData[2]).ToList();
                DSValueUnitList = DLMSDataStracture.GetByteFromHexStringPattern(DSData[3]).ToList();

                //---------------Display DSant Value----------------------------------------
                if (DSObjectScalarList.Count <= 0) return;  
                System.Data.DataTable TampDT = DisplayUnitObjectInGrid(DSObjectScalarList.ToArray());
                UpdateUnit(DSValueUnitList.ToArray(), TampDT);
                dgvDSProfile.RowCount = 0; dgvDSProfile.ColumnCount = 0; dgvDSProfile.DataSource = null;
                FillProfileObjectInGrid(DSObjectList.ToArray(), dgvDSProfile);
                if (DSValueList.Count <= 0) return;  
                 FillDSDataInGrid(DSValueList.ToArray(), dgvDSProfile);
                ApplyProfileScalarUnit(dgvDSProfile);
            }
            catch (Exception)
            {
            }

        }

        private void DisplayLoadSwitchData(string LDSDataValue)
        {
            try
            {
                string[] DSData = SpeceficGroupDataValue(LDSDataValue, regexDataValue);
                if (DSData.Length < 4) return;
                byte[] DSDataBytes = new byte[DSData.Length];
                List<byte> LDSObjectList = new List<byte>();
                List<byte> LDSValueList = new List<byte>();
                List<byte> LDSObjectScalarList = new List<byte>();
                List<byte> LDSValueUnitList = new List<byte>();
                int iDxCount = 0;
                while (iDxCount < DSData.Length)
                {
                    DSData[iDxCount] = GetobjectDataValue(DSData[iDxCount]).Replace("\r\n", "");
                    iDxCount++;
                }
                LDSObjectList = DLMSDataStracture.GetByteFromHexStringPattern(DSData[0]).ToList();
                LDSValueList = DLMSDataStracture.GetByteFromHexStringPattern(DSData[1]).ToList();
                LDSObjectScalarList = DLMSDataStracture.GetByteFromHexStringPattern(DSData[2]).ToList();
                LDSValueUnitList = DLMSDataStracture.GetByteFromHexStringPattern(DSData[3]).ToList();

                //---------------Display DSant Value----------------------------------------
                if (LDSObjectScalarList.Count <= 0) return;
                System.Data.DataTable TampDT = DisplayUnitObjectInGrid(LDSValueUnitList.ToArray());
                UpdateUnit(LDSValueUnitList.ToArray(), TampDT);
                dgvLoadSwitchProfile.RowCount = 0; dgvLoadSwitchProfile.ColumnCount = 0; dgvLoadSwitchProfile.DataSource = null;
                FillProfileObjectInGrid(LDSObjectList.ToArray(), dgvLoadSwitchProfile);
                if (LDSValueList.Count <= 0) return;
                FillDSDataInGrid(LDSValueList.ToArray(), dgvLoadSwitchProfile);
                ApplyProfileScalarUnit(dgvLoadSwitchProfile);
            }
            catch (Exception)
            {
            }

        }

        private void DisplayNamePlateData(string NamePlateDataValue)
        {
            try
            {
                string[] NamePlateData = SpeceficGroupDataValue(NamePlateDataValue, regexDataValue);
                if (NamePlateData.Length < 2) return;               
                List<byte> NamePlateObjectList = new List<byte>();
                List<byte> NamePlateValueList = new List<byte>();         
                int iDxCount = 0;
                if (NamePlateData.Length > 0) FillObject();
                while (iDxCount < NamePlateData.Length)
                {
                    NamePlateData[iDxCount] = GetobjectDataValue(NamePlateData[iDxCount]).Replace("\r\n", "");
                    List<byte>  DSObjectList = DLMSDataStracture.GetByteFromHexStringPattern(NamePlateData[iDxCount]).ToList();
                    FillDataInGridObjectWise(DSObjectList.ToArray(), iDxCount); 
                    iDxCount++;
                }
               
                              
            }
            catch (Exception)
            {
            }

        }
        private void FillObject()
        {
            dgvNamePlate.RowCount = 0;
            dgvNamePlate.DataSource = null;
            try
            {

                string[] resultArr = new string[4];
                string path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ObjectFile_NamePlate;
                if (!System.IO.File.Exists(path))
                {
                    MessageBox.Show("Object File Not Found !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }
                DataSet dataSet = new DataSet();
                dataSet.ReadXml(path);

                if (dataSet != null && dataSet.Tables[0] != null)
                {

                    for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
                    {
                        dgvNamePlate.Rows.Add();
                        dgvNamePlate.Rows[i].Cells[0].Value = i + 1;
                        dgvNamePlate.Rows[i].Cells[1].Value = dataSet.Tables[0].Rows[i][0].ToString();
                        dgvNamePlate.Rows[i].Cells[2].Value = dataSet.Tables[0].Rows[i][1].ToString();
                        dgvNamePlate.Rows[i].Cells[3].Value = dataSet.Tables[0].Rows[i][2].ToString();
                        dgvNamePlate.Rows[i].Cells[4].Value = dataSet.Tables[0].Rows[i][3].ToString();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private bool FillDataInGridObjectWise(byte[] Blockdata, int rIDX)
        {
            try
            {
                string data = string.Empty;
                int capture_object_definition;
                string[] datavalue = new string[2];
                
                int nByteIndex = 0;
                nByteIndex++;       // Array 01
                nByteIndex++;       // Array 01
                nByteIndex++;       // Structure 02
                capture_object_definition = Blockdata[nByteIndex];
                nByteIndex = 18;       // Structure 02

                // if (dgvNamePlateProfile.Rows[rIDX].Cells["colObis"].Value.ToString() == "0.0.96.1.0.255") 
                if (Blockdata[nByteIndex] == 0x0A || Blockdata[nByteIndex] == 0x09) datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, true);
                else datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, false);
                
                if (datavalue == null) return true;
                data = datavalue[0];
                nByteIndex = Convert.ToInt32(datavalue[1]);

                dgvNamePlate.Rows[rIDX].Cells["colNPValue"].Value = data;



                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool ApplyScalarUnit(DataGridView dv)
        {
            int objint;
            try
            {
                if (dv.RowCount == 0 || dv.Rows[1].Cells[5].Value == null)
                {
                    MessageBox.Show("No data Available.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                string[] resultArr = new string[2];
                string path = objappSettings.GetScaleXMLPath() + XMLSUFileName;
                if (System.IO.File.Exists(path) == false)
                {
                    MessageBox.Show("Please First Read Scaler Profile.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
                for (int i = 0; i < dv.RowCount; i++)
                {
                    if (dv.Rows[i].Cells[3].Value.ToString() == "5") continue;
                   
                    resultArr = ServiceClass.ServiceInstance.GetScaleAndUnitsFromXMLFile(dv.Rows[i].Cells[1].Value.ToString(), dv.Rows[i].Cells[2].Value.ToString(), dv.Rows[i].Cells[3].Value.ToString(), path);

                    for (int j = 5; j < dv.ColumnCount; j++)
                    {
                        if (int.TryParse(resultArr[0], out objint))
                        {
                            dv.Rows[i].Cells[j].Value = ServiceClass.ServiceInstance.AllignData(dv.Rows[i].Cells[j].Value.ToString(), Convert.ToInt32(resultArr[0]));
                            dv.Rows[i].Cells[j].Value += " " + resultArr[1];
                        }
                    }

                   
                }
                return true;
            }
            catch (Exception)
            {
                MessageBox.Show("Applying Scalar & Unit Error !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
        }

        private bool ApplyProfileScalarUnit(DataGridView dv)
        {
            try
            {
                if (dv.RowCount <= 3) return false;

                string[] resultArr = new string[2];
                string path = objappSettings.GetScaleXMLPath() + XMLSUFileName;
                if (System.IO.File.Exists(path) == false)
                {
                    MessageBox.Show("Please First Read Scaler Profile.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
                for (int colCnt = 1; colCnt < dv.ColumnCount; colCnt++)
                {
                    resultArr = ServiceClass.ServiceInstance.GetScaleAndUnitsFromXMLFile(dv.Rows[0].Cells[colCnt].Value.ToString(), dv.Rows[1].Cells[colCnt].Value.ToString(), dv.Rows[2].Cells[colCnt].Value.ToString(), path);

                    for (int rowCnt = 3; rowCnt < dv.RowCount; rowCnt++)
                    {
                        {
                            dv.Rows[rowCnt].Cells[colCnt].Value = ServiceClass.ServiceInstance.AllignData(dv.Rows[rowCnt].Cells[colCnt].Value.ToString(), Convert.ToInt32(resultArr[0]));
                            dv.Rows[rowCnt].Cells[colCnt].Value += " " + resultArr[1];
                        }
                    }
                }
                return true;
            }
            catch (Exception)
            {
                MessageBox.Show("Applying Scalar & Unit Error !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
        }
        /*
        private bool ApplyProfileScalarUnit(DataGridView dgvTamper)
        {
            try
            {


                if (dgvTamper.RowCount < 4) return true;               

                int i = 1;

                string path = objappSettings.GetScaleXMLPath() + XMLSUFileName;

                if (System.IO.File.Exists(path) == false)
                {
                    MessageBox.Show("Please First Read Scaler Profile.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }



                XPathNavigator nav;
                XPathDocument docNav;

                docNav = new XPathDocument(@path);
                nav = docNav.CreateNavigator();
                nav.MoveToRoot();
                nav.MoveToFirstChild();
                nav.MoveToFirstChild();


                do
                {
                    //Find the first element.
                    if (nav.NodeType == XPathNodeType.Element)
                    {
                        if (nav.Name == "DLMS")
                        {
                            //Determine whether children exist.
                            if (nav.HasChildren == true)
                            {
                                //Move to the first child.
                                nav.MoveToFirstChild();

                                //Loop through all of the children.
                                do
                                {
                                    //Check for EVENT attributes.
                                    if (nav.Name == "Scale")
                                    {

                                        for (int j = 3; j < dgvTamper.RowCount; j++)
                                        {
                                            string scalval = ServiceClass.ServiceInstance.AllignData(dgvTamper.Rows[j].Cells[i].Value.ToString(), Convert.ToInt32(nav.Value));
                                            dgvTamper.Rows[j].Cells[i].Value = scalval;
                                        }

                                    }
                                    else if (nav.Name == "Unit")
                                    {

                                        for (int j = 3; j < dgvTamper.RowCount; j++)
                                        {
                                            dgvTamper.Rows[j].Cells[i].Value += " " + nav.Value;
                                        }

                                    }

                                } while (nav.MoveToNext());
                                i++;
                            }
                        }
                    }
                    nav.MoveToParent();
                } while (nav.MoveToNext());

                return true;
            }
            catch (Exception)
            {
                MessageBox.Show("Applying Scalar & Unit Error !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
        }
        */
        private bool ApplyTamperEventCodeParameterName(DataGridView dvEventProfile)
        {
            try
            {
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<int, string> EventCodeList = objdispara.GetTamperCodeParameterList();
                DataGridView dgvTamper = dvEventProfile;
                if (dgvTamper.RowCount < 4)
                {
                    MessageBox.Show("Please click Read Data and then try.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                for (int j = 3; j < dgvTamper.RowCount; j++)
                {
                    if (EventCodeList.ContainsKey(Convert.ToInt16(dgvTamper.Rows[j].Cells[2].Value)))
                    {
                        string pataname = EventCodeList[Convert.ToInt16(dgvTamper.Rows[j].Cells[2].Value)];
                        dgvTamper.Rows[j].Cells[2].Value = dgvTamper.Rows[j].Cells[2].Value + " - " + pataname;
                    }
                }

                return true;
            }
            catch (Exception)
            {
                MessageBox.Show("Applying Event Code Parameter Name Error !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
        }


        private bool ApplyLoadSurveyScalarUnit()
        {
            try
            {
                if (dgvLSProfile.RowCount < 4) return false;

                int i = 0;
                string[] resultArr = new string[2];
               string path = objappSettings.GetScaleXMLPath() + XMLSUFileName;
                if (!System.IO.File.Exists(path))
                {
                    MessageBox.Show("Please First Read Scaler Profile.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
                for (int j = 1; j < dgvLSProfile.ColumnCount; j++)
                {
                    if (dgvLSProfile.Rows[i + 1].Cells[j].Value.ToString() == "0.0.96.1.152.255") continue;
                    if (dgvLSProfile.Columns[j].HeaderText.Contains("Tamper")) continue;
                    resultArr = ServiceClass.ServiceInstance.GetScaleAndUnitsFromXMLFile(dgvLSProfile.Rows[i].Cells[j].Value.ToString(), dgvLSProfile.Rows[i + 1].Cells[j].Value.ToString(), dgvLSProfile.Rows[i + 2].Cells[j].Value.ToString(), path);

                    for (int k = 3; k < dgvLSProfile.RowCount; k++)
                    {
                        dgvLSProfile.Rows[k].Cells[j].Value = ServiceClass.ServiceInstance.AllignData(dgvLSProfile.Rows[k].Cells[j].Value.ToString(), Convert.ToInt32(resultArr[0]));
                        dgvLSProfile.Rows[k].Cells[j].Value += " " + resultArr[1];
                    }
                }
                return true;

            }
            catch (Exception)
            {
                MessageBox.Show("Applying Scalar & Unit Error !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                objLI.DisplayStatusMsg("Applying Scalar & Unit Error !", true);
                return false;
            }
        }


        private bool FillObjectInGrid(byte[] Blockdata,DataGridView dv)
        {
            try
            {
                string data = string.Empty;
                int capture_object_definition;
                int attribute_index;
                int i = 0;
                int nRowIndex = 0;
                int nClassID = 0;
                int nByteIndex = 0;

                dv.RowCount = 0;
                dv.DataSource = null;

                nByteIndex++;       // Array 01
                capture_object_definition = Blockdata[nByteIndex];

                for (i = 0; i < capture_object_definition; i++)
                {
                    dv.Rows.Add();

                    nByteIndex++;       // Structure 02
                    nByteIndex++;       // Structure of 04

                    nByteIndex++;       // Long unsigned
                    nByteIndex++;       // Class ID
                    nByteIndex++;       // Class ID
                    nClassID = Blockdata[nByteIndex++];

                    nByteIndex++;       // Octet String 09
                    nByteIndex++;       // length 06
                    data = Blockdata[nByteIndex++].ToString();
                    data = data + "." + Blockdata[nByteIndex++].ToString();
                    data = data + "." + Blockdata[nByteIndex++].ToString();
                    data = data + "." + Blockdata[nByteIndex++].ToString();
                    data = data + "." + Blockdata[nByteIndex++].ToString();
                    data = data + "." + Blockdata[nByteIndex++].ToString();

                    nByteIndex++;       // integer
                    attribute_index = Blockdata[nByteIndex++];        // attribute index


                    nByteIndex++;       // long unsigned
                    nByteIndex++;       // data index
                    //nByteIndex++;       //data index

                    dv.Rows[nRowIndex].Cells[0].Value = i + 1;//"colSNo"
                    dv.Rows[nRowIndex].Cells[1].Value = nClassID;//"colClass"
                    dv.Rows[nRowIndex].Cells[2].Value = data;//"colObis"

                    dv.Rows[nRowIndex].Cells[3].Value = attribute_index;//"colAttribute"

                    data = ServiceClass.ServiceInstance.ConvertObisCode(data, 10);
                    dv.Rows[nRowIndex].Cells[4].Value = ServiceClass.ServiceInstance.GetObisNameFromObisCode(nClassID, data, attribute_index);//"colParameter"

                    nRowIndex++;
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        
        private bool FillProfileObjectInGrid(byte[] Blockdata, DataGridView dgvobject)
        {
            try
            {
                string tamperstatus_ClassID = string.Empty;
                string tamperstatus_OBIS = string.Empty;
                string tamperstatus_Attribute = string.Empty;
                string tamperstatus_Label = string.Empty;
                string data = string.Empty;
                int capture_object_definition;
                int attribute_index;
                int i = 0;
                int nRowIndex = 0;
                int nClassID = 0;
                int nByteIndex = 0;
                int isSatatusFlg=0;
                nByteIndex++;       // Array 01
                capture_object_definition = Blockdata[nByteIndex];

                dgvobject.Columns.Add("colSNo", "S.No");

                dgvobject.Rows.Add(3);
                dgvobject.Rows[1].Frozen = true;
                dgvobject.Rows[2].Frozen = true;


                dgvobject.Rows[nRowIndex].Cells["colSNo"].Value = "Class ID";
                dgvobject.Rows[nRowIndex + 1].Cells["colSNo"].Value = "OBIS Code";
                dgvobject.Rows[nRowIndex + 2].Cells["colSNo"].Value = "Attribute";
                
                for (i = 0; i < capture_object_definition; i++)
                {


                    nByteIndex++;       // Structure 02
                    nByteIndex++;       // Structure of 04

                    nByteIndex++;       // Long unsigned
                    nByteIndex++;       // Class ID
                    nByteIndex++;       // Class ID
                    nClassID = Blockdata[nByteIndex++];

                    nByteIndex++;       // Octet String 09
                    nByteIndex++;       // length 06
                    data = Blockdata[nByteIndex++].ToString();
                    data = data + "." + Blockdata[nByteIndex++].ToString();
                    data = data + "." + Blockdata[nByteIndex++].ToString();
                    data = data + "." + Blockdata[nByteIndex++].ToString();
                    data = data + "." + Blockdata[nByteIndex++].ToString();
                    data = data + "." + Blockdata[nByteIndex++].ToString();

                    nByteIndex++;       // integer
                    attribute_index = Blockdata[nByteIndex++];        // attribute index


                    nByteIndex++;       // long unsigned
                    nByteIndex++;       // data index
                    //nByteIndex++;       //data index

                    string tempStr = ServiceClass.ServiceInstance.GetObisNameFromObisCode(nClassID, ServiceClass.ServiceInstance.ConvertObisCode(data, 10), attribute_index);
                    if (tempStr == "Tamper Status Flag") //;
                    {
                        TamperStatusdataPosition = i;
                        isSatatusFlg = dgvobject.ColumnCount + 1;
                        tamperstatus_Label = tempStr;
                        tamperstatus_ClassID = nClassID.ToString();
                        tamperstatus_OBIS = data;
                        tamperstatus_Attribute = attribute_index.ToString();
                    }
                    else
                    {
                        dgvobject.Columns.Add("col" + tempStr, tempStr);
                        dgvobject.Rows[nRowIndex].Cells[dgvobject.ColumnCount - 1].Value = nClassID;
                        dgvobject.Rows[nRowIndex + 1].Cells[dgvobject.ColumnCount - 1].Value = data;
                        dgvobject.Rows[nRowIndex + 2].Cells[dgvobject.ColumnCount - 1].Value = attribute_index;
                    }
                      
                }
                //-------------------------------Tamper Status Colun Added-------------------------------------------
                if (isSatatusFlg > 0)
                {

                    dgvobject.Columns.Add("Tamperstatus", tamperstatus_Label);
                    dgvobject.Rows[nRowIndex].Cells[dgvobject.ColumnCount - 1].Value = tamperstatus_ClassID;
                    dgvobject.Rows[nRowIndex + 1].Cells[dgvobject.ColumnCount - 1].Value = tamperstatus_OBIS;
                    dgvobject.Rows[nRowIndex + 2].Cells[dgvobject.ColumnCount - 1].Value = tamperstatus_Attribute;
                }
                
                if (dgvobject.Columns.Count > 0)
                    for (int j = 0; j < dgvobject.Columns.Count; j++)
                        dgvobject.Columns[j].SortMode = DataGridViewColumnSortMode.NotSortable;

                for (int rcnt = 0; rcnt < dgvobject.Rows.Count; rcnt++)
                {

                    dgvobject.Rows[rcnt].DefaultCellStyle.BackColor = Color.FromArgb(185, 214, 13);

                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }
       
        private bool FillInstDataInGrid(byte[] Blockdata)
        {


            try
            {
                string data = string.Empty;
                int capture_object_definition;                
                int i = 0;
                int nRowIndex = 0;               
                int nByteIndex = 0;               
                string[] datavalue = new string[2];
                nByteIndex++;       // Array 01
                nByteIndex++;       // Array 01
                nByteIndex++;       // Structure 02
                capture_object_definition = Blockdata[nByteIndex];
                nByteIndex++;       // Structure 02
                i = 0;
                while (i < capture_object_definition)
                {
                    datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex,false);
                    if (datavalue == null) { i++; continue; }
                    data = datavalue[0];
                    nByteIndex = Convert.ToInt32(datavalue[1]);
                    if (dgvGeneralProfile.Rows[nRowIndex].Cells[2].Value.ToString() == "0.0.17.0.0.255")//--Load Limit kW Scalar Not come from Meter
                    {
                        string strtemp = data;
                        long itotalmin = long.Parse(strtemp);
                        decimal ihr = (decimal)(itotalmin / 100000M);
                        data = ihr.ToString("0.00000") + " kW";  

                    }
                    dgvGeneralProfile.Rows[nRowIndex].Cells["colValue"].Value = data;
                    nRowIndex++;
                    i++;
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        private bool FillBillingDataInGrid(byte[] Blockdata, int historyIndex)
        {
            try
            {
                dgvBillingProfile.ColumnCount = 5;
                string data = string.Empty;
                int capture_object_definition, no_of_months;
                string[] datavalue = new string[2];
                //int attribute_index;
                int i = 0;
                int nRowIndex = 0;
                //int nClassID = 0;
                int nByteIndex = 0;              
                nByteIndex++;       // Array 01
                no_of_months = Blockdata[nByteIndex];
                nByteIndex++;       // Array 01
                int monthstart = historyIndex;
                if (monthstart < 0) monthstart = 0;
                for (int k = 1; k <= no_of_months; k++)
                {

                    dgvBillingProfile.ColumnCount = dgvBillingProfile.ColumnCount + 1;
                    if (monthstart + k == 1) dgvBillingProfile.Columns[dgvBillingProfile.ColumnCount - 1].HeaderText = "Oldest History";
                    else dgvBillingProfile.Columns[dgvBillingProfile.ColumnCount - 1].HeaderText = "History " + (monthstart + (k - 1)).ToString();
                    nByteIndex++;       // Structure 02
                    capture_object_definition = Blockdata[nByteIndex];
                    nByteIndex++;       // Structure 02
                    i = 0;
                    nRowIndex = 0;
                    while (i < capture_object_definition)
                    {
                        datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, false);
                        if (datavalue == null) { i++; continue; }
                        data = datavalue[0];
                        nByteIndex = Convert.ToInt32(datavalue[1]);
                        if (dgvBillingProfile.Rows[nRowIndex].Cells[2].Value.ToString() == "0.0.96.1.200.255" )
                        {
                            string strtemp = data;
                            long itotalmin = long.Parse(strtemp);
                            long ihr = (long)(itotalmin / 60.0);
                            long imin = (long)(itotalmin % 60.0);
                            data = ihr.ToString("00") + ":" + imin.ToString("00");
                        }
                        dgvBillingProfile.Rows[nRowIndex].Cells[k + 4].Value = data;
                        nRowIndex++;
                        i++;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool FillTamperDataInGrid(byte[] Blockdata, DataGridView dgvTamper, int historyIndex)
        {
            try
            {
                
                string data = string.Empty;
                int capture_object_definition, no_of_records=0;
                string[] datavalue = new string[2];
                //int attribute_index;
                int i = 0;
                int serialNo = historyIndex;
                int nRowIndex = 0;
                serialNo = historyIndex;
                //int nClassID = 0;
                int nByteIndex = 0;

                no_of_records = Utilities.DLMSDataStracture.GetRecordsCount(Blockdata, ref nByteIndex);

                if (no_of_records <= 0) return false;

                for (int k = 1; k <= no_of_records; k++)
                {

                    dgvTamper.Rows.Add();
                    dgvTamper.Rows[nRowIndex + 3].Cells[0].Value = serialNo++;

                    nByteIndex++;       // Structure 02
                    capture_object_definition = Blockdata[nByteIndex];
                    nByteIndex++;       // Structure 02
                    i = 0;

                    while (i < capture_object_definition)
                    {                        
                        if (dgvTamper.ColumnCount <= i + 1) break;
                        if (dgvTamper.Rows[1].Cells[i + 1].Value.ToString() == "1.0.0.2.0.255" || dgvTamper.Rows[1].Cells[i + 1].Value.ToString() == "1.0.0.2.1.152") datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, true);
                        else datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, false);
                        if (datavalue == null) { i++; continue; }
                        data = datavalue[0];
                        nByteIndex = Convert.ToInt32(datavalue[1]);
                        dgvTamper.Rows[nRowIndex + 3].Cells[i + 1].Value = data;
                        i++;
                    }
                    nRowIndex++;

                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }
      
        private bool FillLSDataInGrid(byte[] Blockdata, DataGridView dgvLS)
        {
            try
            {                
                string[] datavalue = new string[2];
                string data = string.Empty;
                int capture_object_definition, no_of_records;
                int i = 0;
                int nRowIndex = 0;
                int nByteIndex = 0;
                nRowIndex = 0;

                no_of_records = Utilities.DLMSDataStracture.GetRecordsCount(Blockdata, ref nByteIndex);

                if (no_of_records <= 0) return false;
               
                for (int k = 1; k <= no_of_records; k++)
                {
                    dgvLS.Rows.Add();
                    dgvLS.Rows[nRowIndex + 3].Cells[0].Value = nRowIndex + 1;

                    nByteIndex++;       // Structure 02
                    capture_object_definition = Blockdata[nByteIndex];
                    nByteIndex++;       // Structure 02
                    i = 0;
                    int itamperrow = 0;

                    while (i < capture_object_definition)
                    {
                        datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, false);
                        if (datavalue == null) { i++; continue; }
                        data = datavalue[0];
                        nByteIndex = Convert.ToInt32(datavalue[1]);

                        if (i == TamperStatusdataPosition && dgvLSProfile.Columns[dgvLSProfile.ColumnCount - 1].HeaderText.Contains("Tamper"))
                        {
                            dgvLSProfile.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                                                    

                            itamperrow = 1;

                            int intValue = int.Parse(data);

                            byte[] intBytes = BitConverter.GetBytes(intValue);

                            BitArray b = new BitArray(intBytes);

                            string strtamperstatus = "";

                            int icnt = 31;

                            for (icnt = tampaerstatus.Count; icnt > 0; icnt--)
                            {
                                if (b[tampaerstatus.Count - icnt]) strtamperstatus += tampaerstatus.Values.ElementAt(tampaerstatus.Count - icnt);
                                if (tampaerstatus.Values.ElementAt(tampaerstatus.Count - icnt).Contains("RLYC") && b[tampaerstatus.Count - icnt] == true)
                                    strtamperstatus = strtamperstatus.Replace("RLYC", "RLYD");
                                else if (tampaerstatus.Values.ElementAt(tampaerstatus.Count - icnt).Contains("RLYC") && b[tampaerstatus.Count - icnt] == false)
                                {
                                    if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH) strtamperstatus += "RLYC/";
                                }
                                
                            }

                            dgvLSProfile.Rows[nRowIndex + 3].Cells[dgvLSProfile.ColumnCount - 1].Value = strtamperstatus;
                        }
                        else
                        {
                            dgvLSProfile.Rows[nRowIndex + 3].Cells[i + 1 - itamperrow].Value = data;

                        }

                        i++;
                    }

                    nRowIndex++;
                }
               

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool FillDSDataInGrid(byte[] Blockdata, DataGridView dgvDS)
        {

           
            try
            {
            string data = string.Empty;
            int capture_object_definition, no_of_records;
            string[] datavalue = new string[2];
            //int attribute_index;
            int i = 0;
            int nRowIndex = 0;
            //int nClassID = 0;
            int nByteIndex = 0;
            int Temp = 0;
            if (Blockdata[0] == 0x01) nByteIndex++;       // Array 01 
            else if (Blockdata[19] == 0x01) nByteIndex += 20; //-----incase of HHU Billing & MD Reset Counter Data for 3 Phase only
            nRowIndex = 0; 
       
           no_of_records = 0;
            if ((Blockdata[nByteIndex] & 0x80) == 0x80)
            {
                Temp = Blockdata[nByteIndex] & 0x0F;
                nByteIndex++;       // variable length encoding data type

                for (int ind = 0; ind < Temp; ind++)
                {
                    no_of_records = no_of_records << 8;
                    no_of_records = no_of_records | (int)Blockdata[nByteIndex];
                    nByteIndex++;
               }              
            }
            else
            {
                no_of_records = (int)Blockdata[nByteIndex];
                nByteIndex++;
            }                

            for (int k = 1; k <= no_of_records; k++)
            {
                dgvDS.Rows.Add();
                dgvDS.Rows[nRowIndex + 3].Cells[0].Value = nRowIndex + 1;              

                nByteIndex++;       // Structure 02
                capture_object_definition = Blockdata[nByteIndex];
                nByteIndex++;       // Structure 02
                i = 0;
                while (i < capture_object_definition)
                {
                    datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, false);
                    if (datavalue == null) { i++; continue; }
                    data = datavalue[0];
                    nByteIndex = Convert.ToInt32(datavalue[1]);
                    dgvDS.Rows[nRowIndex + 3].Cells[i + 1].Value = data;
                    dgvDS.Rows[nRowIndex + 3].Cells[i + 1].Value = data;
                    dgvDS.Rows[nRowIndex + 3].Cells[i + 1].Value = data;
                    i++;
                }                
                nRowIndex++;
            }
            return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
       


        }

        private bool FillLDSWDataInGrid(byte[] Blockdata, DataGridView dgvLDSW)
        {


            try
            {
                string data = string.Empty;
                int capture_object_definition, no_of_records;
                string[] datavalue = new string[2];
                //int attribute_index;
                int i = 0;
                int nRowIndex = 0;
                //int nClassID = 0;
                int nByteIndex = 0;
                int Temp = 0;
                if (Blockdata[0] == 0x01) nByteIndex++;       // Array 01 
                else if (Blockdata[19] == 0x01) nByteIndex += 20; //-----incase of HHU Billing & MD Reset Counter Data for 3 Phase only
                nRowIndex = 0;

                no_of_records = 0;
                if ((Blockdata[nByteIndex] & 0x80) == 0x80)
                {
                    Temp = Blockdata[nByteIndex] & 0x0F;
                    nByteIndex++;       // variable length encoding data type

                    for (int ind = 0; ind < Temp; ind++)
                    {
                        no_of_records = no_of_records << 8;
                        no_of_records = no_of_records | (int)Blockdata[nByteIndex];
                        nByteIndex++;
                    }
                }
                else
                {
                    no_of_records = (int)Blockdata[nByteIndex];
                    nByteIndex++;
                }

                for (int k = 1; k <= no_of_records; k++)
                {
                    dgvLDSW.Rows.Add();
                    dgvLDSW.Rows[nRowIndex + 3].Cells[0].Value = nRowIndex + 1;

                    nByteIndex++;       // Structure 02
                    capture_object_definition = Blockdata[nByteIndex];
                    nByteIndex++;       // Structure 02
                    i = 0;
                    while (i < capture_object_definition)
                    {
                        datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, false);
                        if (datavalue == null) { i++; continue; }
                        data = datavalue[0];
                        nByteIndex = Convert.ToInt32(datavalue[1]);
                       // dgvLDSW.Rows[nRowIndex + 3].Cells[i + 1].Value = data;
                        if (dgvLDSW.Rows[1].Cells[i + 1].Value.ToString() == "0.0.96.50.4.255") //---Reason for Disconnection
                        {
                            if (data == "1") data = "Remote Connect";
                            else if (data == "2") data = "Remote disconnect";
                            else if (data == "3") data = "Local connect";
                            else if (data == "4") data = "Local disconnect";
                            else if (data == "5") data = "Manual connect";
                            dgvLDSW.Rows[nRowIndex + 3].Cells[i + 1].Value = data;
                        }
                        else dgvLDSW.Rows[nRowIndex + 3].Cells[i + 1].Value = data; 

                        //dgvLDSW.Rows[nRowIndex + 3].Cells[i + 1].Value = data;
                        //dgvLDSW.Rows[nRowIndex + 3].Cells[i + 1].Value = data;
                        i++;
                    }
                    nRowIndex++;
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }



        }

        private bool FillNamePlateDataInGrid(byte[] Blockdata)
        {


            try
            {
                string data = string.Empty;
                int capture_object_definition;
                int i = 0;
                int nRowIndex = 0;
                int nByteIndex = 0;
                string[] datavalue = new string[2];
                nByteIndex++;       // Array 01
                nByteIndex++;       // Array 01
                nByteIndex++;       // Structure 02
                capture_object_definition = Blockdata[nByteIndex];
                nByteIndex++;       // Structure 02
                i = 0;
                while (i < capture_object_definition)
                {
                    datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, true);
                    if (datavalue == null) { i++; continue; }
                    data = datavalue[0];
                    nByteIndex = Convert.ToInt32(datavalue[1]);
                    dgvNamePlate.Rows[nRowIndex].Cells["colNPValue"].Value = data;
                    nRowIndex++;
                    i++;
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        private System.Data.DataTable DisplayUnitObjectInGrid(byte[] Blockdata)
        {
            string data = string.Empty;
            int capture_object_definition;
            int attribute_index;
            int i = 0;
            int nRowIndex = 0;
            int nClassID = 0;
            int nByteIndex = 0;
            System.Data.DataTable dt = new System.Data.DataTable();
            dt.Columns.Add("colSNo");
            dt.Columns.Add("colClass");
            dt.Columns.Add("colObis");
            dt.Columns.Add("colAttribute");
            dt.Columns.Add("colParameterName");
            dt.Columns.Add("colScale");
            dt.Columns.Add("colUnit");


            nByteIndex++;       // Array 01
            capture_object_definition = Blockdata[nByteIndex];

            for (i = 0; i < capture_object_definition; i++)
            {
                dt.Rows.Add();

                nByteIndex++;       // Structure 02
                nByteIndex++;       // Structure of 04

                nByteIndex++;       // Long unsigned
                nByteIndex++;       // Class ID
                nByteIndex++;       // Class ID
                nClassID = Blockdata[nByteIndex++];

                nByteIndex++;       // Octet String 09
                nByteIndex++;       // length 06
                data = Blockdata[nByteIndex++].ToString();
                data = data + "." + Blockdata[nByteIndex++].ToString();
                data = data + "." + Blockdata[nByteIndex++].ToString();
                data = data + "." + Blockdata[nByteIndex++].ToString();
                data = data + "." + Blockdata[nByteIndex++].ToString();
                data = data + "." + Blockdata[nByteIndex++].ToString();

                nByteIndex++;       // integer
                attribute_index = Blockdata[nByteIndex++];        // attribute index


                nByteIndex++;       // long unsigned
                nByteIndex++;       // data index
                //nByteIndex++;       //data index

                dt.Rows[nRowIndex]["colSNo"] = i + 1;
                dt.Rows[nRowIndex]["colClass"] = nClassID;
                dt.Rows[nRowIndex]["colObis"] = data;
                dt.Rows[nRowIndex]["colAttribute"] = attribute_index;
                dt.Rows[nRowIndex]["colParameterName"] = ServiceClass.ServiceInstance.GetObisNameFromObisCode(nClassID, ServiceClass.ServiceInstance.ConvertObisCode(data, 10), attribute_index);

                nRowIndex++;
            }
            return dt;
        }

        private void UpdateUnit(byte[] Blockdata, System.Data.DataTable instantDT)
        {
            string data = string.Empty;
            int arraySize;
            int i = 0;
            int nRowIndex = 0;
            int nByteIndex = 0;
            nByteIndex++;
            if (Blockdata[nByteIndex] == 0x01)
            {
                nByteIndex++;
                nByteIndex++;
                arraySize = Blockdata[nByteIndex++];
            }
            else
            {
                arraySize = Blockdata[nByteIndex++];
            }

            i = 0;
            while (i < instantDT.Rows.Count)
            {
                nByteIndex++;
                if (Blockdata.Length <= nByteIndex) break;
                if (Blockdata[nByteIndex] == 0x02)
                {
                    nByteIndex++;
                    nByteIndex++;
                    int bScale = Blockdata[nByteIndex++];
                    nByteIndex++;


                    if ((Blockdata[nByteIndex] >= 0x1B) && (Blockdata[nByteIndex] <= 0x20))
                    {
                        bScale = (Byte)(bScale - 3);
                    }
                    String strTemp = "";
                    if (bScale > 127)
                    {
                        bScale = 255 - bScale + 1;
                        strTemp = "-" + bScale.ToString();
                    }
                    else
                    {
                        strTemp = bScale.ToString();
                    }
                    instantDT.Rows[nRowIndex]["colScale"] = strTemp;
                    instantDT.Rows[nRowIndex]["colUnit"] = ServiceClass.ServiceInstance.GetUnitNameFromCosemEnum(System.Windows.Forms.Application.StartupPath + @"\Configuration\CosemEnumeratedUnits.xml", Blockdata[nByteIndex++]);
                   //-- instantDT.Rows[nRowIndex]["colUnit"] = ServiceClass.ServiceInstance.GetUnitNameFromCosemEnum(System.Windows.Forms.Application.StartupPath + @"\Configuration\CosemEnumeratedUnits-HTCT-MEGA.xml", Blockdata[nByteIndex++]);
                   //instantDT.Rows[nRowIndex]["colUnit"] = ServiceClass.ServiceInstance.GetUnitNameFromCosemEnum(System.Windows.Forms.Application.StartupPath + @"\Configuration\CosemEnumeratedUnits.xml", Blockdata[nByteIndex++]);
                }
                nRowIndex++;
                i++;
            }

            GenerateScalarUnitXML(instantDT,0);
        }

        private bool GenerateScalarUnitXML(System.Data.DataTable dtValue, int rdoutTypeIndex)
        {
            try
            {
                string datasetName = string.Empty;
                string XMLFileName = string.Empty;


                datasetName = dsName;
                XMLFileName = XMLSUFileName;
                

                DataSet ds = new DataSet(datasetName);
                System.Data.DataTable dt = new System.Data.DataTable("DLMS");
                dt.Columns.Add("Class");
                dt.Columns.Add("ObisCode");
                dt.Columns.Add("Attribute");
                dt.Columns.Add("ParameterName");
                dt.Columns.Add("Scale");
                dt.Columns.Add("Unit");


                ds.Tables.Add(dt);
                DataRow row;

                foreach (DataRow rowDGV in dtValue.Rows)
                {
                    row = dt.NewRow();
                    row["Class"] = rowDGV["colClass"];
                    row["ObisCode"] = rowDGV["colObis"];
                    row["Attribute"] = rowDGV["colAttribute"];
                    row["ParameterName"] = rowDGV["colParameterName"];
                    row["Scale"] = rowDGV["colScale"];
                    row["Unit"] = rowDGV["colUnit"];
                    dt.Rows.Add(row);
                }
                ds.Tables[0].WriteXml(AppDomain.CurrentDomain.BaseDirectory + "\\Configuration" + XMLFileName, XmlWriteMode.IgnoreSchema);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void lblExport_Click(object sender, EventArgs e)
        {
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("Generating Report...", false);
                this.Cursor = Cursors.WaitCursor;
                System.Data.DataSet EXCELLDS = new DataSet();
                System.Data.DataTable dt = new System.Data.DataTable();
                DataGridView dv = new DataGridView();
                DataGridViewColumn column1 = new DataGridViewTextBoxColumn();
                column1.DataPropertyName = "Meter_ID";
                column1.Name = "Meter_ID";
                column1.HeaderText = "Meter ID";
                dv.Columns.Add(column1);
                DataGridViewColumn column2 = new DataGridViewTextBoxColumn();
                column2.DataPropertyName = "Reading_Date_Time";
                column2.Name = "Reading_Date_Time";
                column2.HeaderText = "Reading Date Time";
                dv.Columns.Add(column2);
                DataGridViewColumn column3 = new DataGridViewTextBoxColumn();
                column3.DataPropertyName = "File_Name";
                column3.Name = "File_Name";
                column3.HeaderText = "File Name";
                dv.Columns.Add(column3);
                if (FileMeterID.Length > 0 || ReadingDateTime.Length > 0 || ReadingFileName.Length > 0)
                {
                    dv.Rows.Add();
                    dv.Rows[0].Cells[0].Value = FileMeterID;
                    dv.Rows[0].Cells[1].Value = ReadingDateTime;
                    dv.Rows[0].Cells[2].Value = ReadingFileName;
                    dt = ServiceClass.ServiceInstance.GetGridDataTable("Cover", dv);
                    if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                }
                dt = ServiceClass.ServiceInstance.GetGridDataTable("Instant", dgvGeneralProfile);
                if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                dt = ServiceClass.ServiceInstance.GetGridDataTable("Billing", dgvBillingProfile);
                if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                dt = ServiceClass.ServiceInstance.GetGridDataTable("Tamper_Voltage", dgvTamperCompartment1);
                if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                dt = ServiceClass.ServiceInstance.GetGridDataTable("Tamper_Current", dgvTamperCompartment2);
                if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                dt = ServiceClass.ServiceInstance.GetGridDataTable("Tamper_Power", dgvTamperCompartment3);
                if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                dt = ServiceClass.ServiceInstance.GetGridDataTable("Tamper_Transaction", dgvTamperCompartment4);
                if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                dt = ServiceClass.ServiceInstance.GetGridDataTable("Tamper_Others", dgvTamperCompartment5);
                if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                dt = ServiceClass.ServiceInstance.GetGridDataTable("Tamper_NonRollOver", dgvTamperCompartment6);
                if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                dt = ServiceClass.ServiceInstance.GetGridDataTable("Tamper_Disconnect", dgvTamperCompartment7);
                if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                dt = ServiceClass.ServiceInstance.GetGridDataTable("Tamper_DIDO", dgvTamperCompartment8);
                if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                dt = ServiceClass.ServiceInstance.GetGridDataTable("Tamper_UtilitySpecific", dgvTamperCompartment9);
                if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt); 
                dt = ServiceClass.ServiceInstance.GetGridDataTable("LoadSurvey", dgvLSProfile);
                if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                dt = ServiceClass.ServiceInstance.GetGridDataTable("DailySurvey", dgvDSProfile);
                if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                dt = ServiceClass.ServiceInstance.GetGridDataTable("LoadSwitch", dgvLoadSwitchProfile);
                if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                dt = ServiceClass.ServiceInstance.GetGridDataTable("NamePlate", dgvNamePlate);
                if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                //------------Start Exporting------------------------
                if (EXCELLDS.Tables.Count <= 0) { objLI.DisplayStatusMsg("No Data To Generate Report!", true); return; }

                    Thread waitwindowTh = null;
                    waitwindowTh = new Thread(new ThreadStart(objLI.DoSplash));
                    waitwindowTh.Start();
                    ServiceClass.ServiceInstance.ExportDataSetToExcell(EXCELLDS);
                    objLI.DisplayStatusMsg("Report Generated !", false);
                    waitwindowTh.Abort();
                
                
            }
            catch (Exception)
            {
                MessageBox.Show("Unable To Generat Report !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                objLI.DisplayStatusMsg("Unable To Generat Report !", true);
                return;
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }
       
       

        private System.Data.DataTable GetLSFormattedData()
        {
            
            System.Data.DataTable tabDT = new System.Data.DataTable("LoadSurvey");
            int actualColCount = 0;
            foreach (DataGridViewColumn col in dgvLSProfile.Columns)
            {
                if (actualColCount >= 1 && actualColCount <= 5)
                {
                    if (col.HeaderText == "Real Time Clock - Date and Time") tabDT.Columns.Add("LoadSurveyTimeStamp");
                    else tabDT.Columns.Add(col.HeaderText);
                }
                actualColCount++;
            }
            actualColCount = 0;
            int dgvrowcnt = 0;
            StandardDateTime objstd = new StandardDateTime();
            foreach (DataGridViewRow gridRow in dgvLSProfile.Rows)
            {
                if (dgvrowcnt++ < 3) continue;
                DataRow dtRow = tabDT.NewRow();
                int temptabrowCnt = 0;
                actualColCount = 0;
                for (int i1 = 0; i1 < dgvLSProfile.Columns.Count; i1++)
                {
                    if (actualColCount >= 1 && actualColCount <= 5)
                    {
                        string tempval = (gridRow.Cells[i1].Value == null ? DBNull.Value : gridRow.Cells[i1].Value).ToString();
                        if (tempval.IndexOf("/") >= 0)
                        {
                            long datetimestamp = objstd.StringToLongDateTimeFormatForTamper(tempval);
                            tempval = datetimestamp.ToString();
                        }
                        if (tempval.IndexOf(" ") >= 0) tempval = tempval.Substring(0, tempval.IndexOf(" "));
                        dtRow[temptabrowCnt++] = tempval;
                    }
                    if (actualColCount++ > 6) break; ;
                }
                tabDT.Rows.Add(dtRow);
            }
            return tabDT; 
        }

    }
}
