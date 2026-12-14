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
using SystemSecurityLibrary;
namespace App_1Phase
{
    public partial class frmAnalysisReport : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        const string regexFile = @"(<DLMS-PT-1PH>[\w\W](.*?)</DLMS-PT-1PH>)";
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
        const string XMLSUFileName = "\\E350_TempSU.xml";
        AppSettings objappSettings = new AppSettings();
        string FileMeterID = string.Empty;
        string ReadingDateTime = string.Empty;
        string ReadingFileName = string.Empty;
        string[] TamperStarausPara = new string[] { "reserved", "ESD", "OV", "LV", "OC", "OL", "REV", "ETH", "PFT", "MGT", "NDT", "SWT", "COT", "CCR", "RLYM", "RLY", };
        string rdFileName = string.Empty;

        public string mFileName
        {
            get { return rdFileName; }
            set { rdFileName = value; }
        }
        System.Data.DataTable lsdatatable = new System.Data.DataTable();
        StandardDateTime objstddt = new StandardDateTime();
        List<MeterReadoutData> listmeterdata = new List<MeterReadoutData>();

        /// <summary>
        /// Constructor
        /// </summary>
        public frmAnalysisReport()
        {
            InitializeComponent();
            dgvTamperGrid = new DataGridView[] { dgvTamperCompartment1, dgvTamperCompartment2, dgvTamperCompartment3, dgvTamperCompartment4, dgvTamperCompartment5, dgvTamperCompartment6, dgvTamperCompartment7, dgvTamperCompartment8 };
            
        }

        /// <summary>
        /// Delegate Defiition
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        /// <summary>
        /// Form Load Method
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frmAnalysisReport_Load(object sender, EventArgs e)
        {
            try
            {
                ResetScreen();
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                System.Windows.Forms.Application.DoEvents();
                if (UploadReadoutXML())
                    objLI.DisplayStatusMsg("File Uploaded Successfully", false);
                else
                    objLI.DisplayStatusMsg("Error in File Uploading", true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        /// <summary>
        /// Method Name : UploadReadoutXML
        /// Details: This method load the xml readout file and display the readout data meter id and timestamp
        /// </summary>
        /// <returns>success/fail</returns>
        private bool UploadReadoutXML()
        {
           /* openFileDialog1.Filter = "Readout Files (*.xml)|*.XML|(*.lng)|*.LNG";
            openFileDialog1.Title = "Select Readout File";
            openFileDialog1.FileName = "";
            string fileName = "";
            if (openFileDialog1.ShowDialog() != DialogResult.OK) return false;
            fileName = openFileDialog1.FileName;*/
         
            if (!File.Exists(rdFileName))
            {
                MessageBox.Show("Invalid File Selected, File Not Exist!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            string strFileData = DLMSDataStracture.ReadUserFileData(rdFileName);

            if (!strFileData.Contains(Utilities.GlobalVariable.XmlMeterType.GSDLMSE350.ToString() + "<"))
            {
                MessageBox.Show("Invalid File Selection\nPlease select correct file for SM-110", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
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
        /// Method Name : Reset screen, clear all variables
        /// </summary>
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
            dgvLSProfile.DataSource = null;
            dgvLSProfile.DataBindings.Clear();
            dgvLSProfile.RowCount = 0;
            dgvLSProfile.ColumnCount = 0;
            dgvDSProfile.RowCount = 0;
            dgvDSProfile.ColumnCount = 0;
            dgvDSProfile.DataSource = null;
            dgvLDSWProfile.ColumnCount = 0;
            dgvLDSWProfile.DataSource = null;
        }

        /// <summary>
        /// Event Name: lblClose_Click
        /// Details: Close application when mouse clidck on close button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Event Name : lblUpload_Click
        /// Details: Browse window will popup when user clisck on Upload
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void lblUpload_Click(object sender, EventArgs e)
        {
            try
            {
               openFileDialog1.Filter = "Readout Files (*.xml)|*.XML";
               openFileDialog1.Title = "Select Readout File";
               openFileDialog1.FileName = "";
            
               if (openFileDialog1.ShowDialog() != DialogResult.OK) return ;
                rdFileName = openFileDialog1.FileName;
                if (UploadReadoutXML())
                    objLI.DisplayStatusMsg("File Uploaded Successfully", false);
                else
                    objLI.DisplayStatusMsg("Error in File Uploading", true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Process The Selected Readout File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
                string LDSWDataValue = string.Empty;
                string NamePlateDataValue = string.Empty;
                int iindex = 0;

                DataGridView[] dgv = new DataGridView[] { dgvGeneralProfile, dgvBillingProfile, dgvTamperCompartment1, dgvLSProfile, dgvDSProfile,dgvLDSWProfile, dgvNamePlate };
                string[] readparam = new string[]{"Instant", "Billing", "Tamper", "LoadSurvey", "DailySurvey", "LoadSwitch","NamePlate"};
                PictureBox[] TickArray = new PictureBox[] { TickInstant, TickBilling, TickTamper, TickLS, TickDS, TickLDSW, TickNamePlate };

                lbmeterid.Text = listmeterdata[0].MeterID;
                lbtimestamp.Text = listmeterdata[0].TimeStamp;

                for(int iparamcount = 0; iparamcount < readparam.Count(); iparamcount++)
                {
                     objLI.DisplayStatusMsg("Uploading " + readparam[iparamcount] + "Data...", false);
                     System.Windows.Forms.Application.DoEvents();

                     if (DisplayDLMSUploadData(iindex, readparam[iparamcount], dgv[iparamcount])) TickArray[iparamcount].Image = App_1Phase.Properties.Resources.Tick_View;
                     else TickArray[iparamcount].Image = App_1Phase.Properties.Resources.Cancel_View;  

                }
               

              /*  objLI.DisplayStatusMsg("Uploading Billing Data...", false);
                if( DisplayBillingData(iindex))
                    TickBilling.Visible = true; UntickBilling.Visible = false;


                objLI.DisplayStatusMsg("Uploading Tamper Data...", false);
                if(DisplayTamperData(iindex))
                    TickTamper.Visible = true; UntickTamper.Visible = false;

                objLI.DisplayStatusMsg("Uploading Load Survey Data...", false);
                if(DisplayLSData(iindex))
                    TickLS.Visible = true; UntickLS.Visible = false;

                objLI.DisplayStatusMsg("Uploading Daily Profile Data...", false);
                if(DisplayDSData(iindex))
                    TickDS.Visible = true; UntickDS.Visible = false;

                objLI.DisplayStatusMsg("Uploading Nampe Plate Data...", false);
                if(DisplayNamePlateData(iindex))
                    TickNamePlate.Visible = true; UntickNamePlate.Visible = false;*/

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
                const int MAXTAMPERCOUNT = 7;
                //dgv = null;
               // if(dgv != null || dgv.Rows.Count > 0)
               // dgv.Rows.Clear();

                if (idataindex < 0 ) return false;

                ObjectList = listmeterdata[iindex].MeterObjectData[idataindex].ObjectData[0].ToList();// DLMSDataStracture.GetByteFromHexStringPattern(InstData[0]).ToList();
                ValueList = listmeterdata[iindex].MeterObjectData[idataindex].DataValue[0].ToList();

                if (!strtagname.Contains("NamePlate"))
                {
                    ObjectScalarList = listmeterdata[iindex].MeterScalarData[iscalarindex].ScalarObjct[0].ToList();
                    ValueUnitList = listmeterdata[iindex].MeterScalarData[iscalarindex].ScalarData[0].ToList();

                    if (ObjectList.Count <= 0 || ValueList.Count <= 0) return false;
                }

                string strcal = listmeterdata[iindex].MeterObjectData[idataindex].DataCount.ToString(); ;
                int.TryParse(strcal, out objint);
                historyIndex = objint  ;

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
                                    if (objappSettings.GetMeterMode() != 0) tabControlTamper.TabPages.Remove(tabPageCompartment7);
                                    int cmpCount = 0;

                                    while (cmpCount <= MAXTAMPERCOUNT)
                                    {
                                        if (idataindex >= listmeterdata[iindex].MeterObjectData.Count) break;

                                        if (!listmeterdata[iindex].MeterObjectData[idataindex].NodeName.Contains(strtagname)) break;

                                       // if (listmeterdata[iindex].MeterObjectData[idataindex].DataNodeName != strtagname + " " + (cmpCount + 1).ToString()) { cmpCount++; continue; }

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
                                    break;
                };

                return true;
            }
            catch (Exception)
            {
            }

            return false;

        }

        /// <summary>
        /// Method Name : ApplyScalarUnit
        /// Details : Method to apply scalar units
        /// </summary>
        /// <param name="dv"></param>
        /// <returns></returns>
        private bool ApplyScalarUnit(DataGridView dv)
        {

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
                        dv.Rows[i].Cells[j].Value = ServiceClass.ServiceInstance.AllignData(dv.Rows[i].Cells[j].Value.ToString(), Convert.ToInt32(resultArr[0]));
                        dv.Rows[i].Cells[j].Value += " " + resultArr[1];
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

        /// <summary>
        /// Method Name : ApplyLoadSurveyScalarUnit
        /// Details : Method to apply scalar to load survey data
        /// </summary>
        /// <returns></returns>
        private bool ApplyLoadSurveyScalarUnit()
        {
            try
            {
                if (lsdatatable.Rows.Count < 4) return false;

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
                    //if (lsdatatable.Rows[i + 1][j].ToString() == "0.0.96.1.152.255") continue;
                    //if (lsdatatable.Columns[j].ToString().Contains("Tamper")) continue;
                    resultArr = ServiceClass.ServiceInstance.GetScaleAndUnitsFromXMLFile(lsdatatable.Rows[i][j].ToString(), lsdatatable.Rows[i + 1][j].ToString(), lsdatatable.Rows[i + 2][j].ToString(), path);

                    for (int k = 3; k < lsdatatable.Rows.Count; k++)
                    {
                        if (lsdatatable.Rows[k][j].ToString() != "--")
                        {
                            lsdatatable.Rows[k][j] = ServiceClass.ServiceInstance.AllignData(lsdatatable.Rows[k][j].ToString(), Convert.ToInt32(resultArr[0]));
                            lsdatatable.Rows[k][j] += " " + resultArr[1];
                        }
                    }
                }
                dgvLSProfile.Columns.Clear();
                dgvLSProfile.DataSource = lsdatatable;
                lsdatatable = new System.Data.DataTable();
                return true;

            }
            catch (Exception)
            {
                dgvLSProfile.Columns.Clear();
                dgvLSProfile.DataSource = lsdatatable;
                MessageBox.Show("Applying Scalar & Unit Error !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
        }
      
        /// <summary>
        /// Method Name : ApplyProfileScalarUnit
        /// Details : method to apply scalar to profile data
        /// </summary>
        /// <param name="dv"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Method Name : ApplyTamperEventCodeParameterName
        /// Details : Method to use to apply tamper event codes
        /// </summary>
        /// <param name="dvEventProfile"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Method Name : FillObjectInGrid
        /// Details : Method is used fill objecs from byte array
        /// </summary>
        /// <param name="Blockdata"></param>
        /// <param name="dv"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Method Name : FillProfileObjectInGrid
        /// Details : Fill profile object 
        /// </summary>
        /// <param name="Blockdata"></param>
        /// <param name="dgvobject"></param>
        /// <returns></returns>
        private bool FillProfileObjectInGrid(byte[] Blockdata, DataGridView dgvobject)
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
                int isSatatusFlg=0;
                nByteIndex++;       // Array 01
                capture_object_definition = Blockdata[nByteIndex];
                lsdatatable.Rows.Clear();
                lsdatatable.Columns.Clear();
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
                    dgvobject.Columns.Add("col" + tempStr, tempStr);

                    dgvobject.Rows[nRowIndex].Cells[dgvobject.ColumnCount - 1].Value = nClassID;
                    dgvobject.Rows[nRowIndex + 1].Cells[dgvobject.ColumnCount - 1].Value = data;
                    dgvobject.Rows[nRowIndex + 2].Cells[dgvobject.ColumnCount - 1].Value = attribute_index;
                    if (tempStr == "Tamper status flag") isSatatusFlg++;
                    //nRowIndex++;
                }
              
                lsdatatable = App_1Phase.frmLoadSurveyDataReadout.FillMyTable(dgvobject);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        /// <summary>
        /// Method Name : FillInstDataInGrid
        /// </summary>
        /// <param name="Blockdata"></param>
        /// <returns></returns>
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
                    if (dgvGeneralProfile.Rows[nRowIndex].Cells["colObis"].Value.ToString() == "0.0.96.2.196.255") datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, true);//--ABC code readouts
                    else datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, false);
                    
                    if (datavalue == null) { i++; continue; }
                    if (dgvGeneralProfile.Rows[nRowIndex].Cells["colObis"].Value.ToString() == "0.0.96.2.196.255") data = "\"" + datavalue[0] + "\"";
                    else data = datavalue[0];
                    nByteIndex = Convert.ToInt32(datavalue[1]);
                    if (dgvGeneralProfile.Rows[nRowIndex].Cells[2].Value.ToString() == "0.0.17.0.0.255")//--Load Limit kW Scalar Not come from Meter
                    {
                        string strtemp = data;
                        long itotalmin = long.Parse(strtemp);
                        decimal ihr = (decimal)(itotalmin / 1000M);
                        data = ihr.ToString("0.000") + " kW";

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

        /// <summary>
        /// Method Name : FillBillingDataInGrid
        /// Details : Fill Billing Data
        /// </summary>
        /// <param name="Blockdata"></param>
        /// <param name="historyIndex"></param>
        /// <returns></returns>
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
                        if (dgvBillingProfile.Rows[nRowIndex].Cells["OBISCode"].Value.ToString() == "0.0.96.2.196.255") datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, true);//--ABC code readouts
                        else datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, false);
                        if (datavalue == null) { i++; continue; }
                        data = datavalue[0];
                        nByteIndex = Convert.ToInt32(datavalue[1]);                      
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

        /// <summary>
        /// Method Name : FillTamperDataInGrid
        /// Details : Fill Tamper Data
        /// </summary>
        /// <param name="Blockdata"></param>
        /// <param name="dgvTamper"></param>
        /// <param name="historyIndex"></param>
        /// <returns></returns>
        private bool FillTamperDataInGrid(byte[] Blockdata, DataGridView dgvTamper, int historyIndex)
        {
            try
            {
                string data = string.Empty;
                int capture_object_definition, no_of_records;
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

                        datavalue = DLMSDataStracture.DLMSDataFormator(Blockdata, nByteIndex, false);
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

        /// <summary>
        /// Method Name : FillLSDataInGrid
        /// Details : Fill Load Survey Data
        /// </summary>
        /// <param name="Blockdata"></param>
        /// <param name="dgvLS"></param>
        /// <returns></returns>
        private bool FillLSDataInGrid(byte[] Blockdata, DataGridView dgvLS)
        {            
            try
            {
                string data = string.Empty;
                int capture_object_definition, no_of_records;            
                int i = 0;
                string[] datavalue = new string[2];
                int nRowIndex = 0;           
                int nByteIndex = 0;           
                nByteIndex++;       // Array 01          
                nRowIndex = 0;

                no_of_records = Utilities.DLMSDataStracture.GetRecordsCount(Blockdata, ref nByteIndex);
                       
                if (no_of_records <= 0) return false;
               
                for (int k = 1; k <= no_of_records; k++)
                {
                    lsdatatable.Rows.Add();
                    lsdatatable.Rows[nRowIndex + 3][0] = nRowIndex + 1;
                                        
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
                       // lsdatatable.Rows[nRowIndex + 3][i + 1] = data;

                        if (lsdatatable.Rows[1][i + 1].ToString() == "0.0.96.9.129.255" && data == "-258") lsdatatable.Rows[nRowIndex + 3][i + 1] = "--";
                        else lsdatatable.Rows[nRowIndex + 3][i + 1] = data;

                        //if (i == 5)
                        //{
                        //    string tampFlgStatus = Convert.ToString(Convert.ToInt32(data), 2);//"11021"
                        //    tampFlgStatus = tampFlgStatus.PadLeft(16, '0');
                        //    char[] bitstatus = tampFlgStatus.ToCharArray();
                        //    int tapstatCnt = 0;
                        //    string tapStatus = "";
                        //    while (tapstatCnt < tampFlgStatus.Length )
                        //    {
                        //        if (bitstatus[tapstatCnt] == '1') tapStatus += TamperStarausPara[tapstatCnt] + "/ ";
                        //        tapstatCnt++;
                        //    }
                            
                        //    if (tapStatus.Length > 2) lsdatatable.Rows[nRowIndex + 3][i + 1] = tapStatus.Substring(0, tapStatus.LastIndexOf("/"));
                        //    else lsdatatable.Rows[nRowIndex + 3][i + 1] ="No Tamper" ;

                        //}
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

        /// <summary>
        /// Method Name : FillDSDataInGrid
        /// Details : Fill Daily Survey 
        /// </summary>
        /// <param name="Blockdata"></param>
        /// <param name="dgvDS"></param>
        /// <returns></returns>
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
           // nByteIndex++;       // Array 01  
            if (Blockdata[0] == 0x01) nByteIndex++;       // Array 01 
            else if (Blockdata[17] == 0x01) nByteIndex += 18; //-----incase of HHU Billing & MD Reset Counter Data for 1 Phase only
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

        private bool FillLDSWDataInGrid(byte[] Blockdata, DataGridView dgvDS)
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
                // nByteIndex++;       // Array 01  
                if (Blockdata[0] == 0x01) nByteIndex++;       // Array 01 
                else if (Blockdata[17] == 0x01) nByteIndex += 18; //-----incase of HHU Billing & MD Reset Counter Data for 1 Phase only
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
                        if (dgvDS.Rows[1].Cells[i + 1].Value.ToString() == "0.0.96.50.4.255") //---Reason for Disconnection
                        {
                            if (data == "1") data = "Remote Connect";
                            else if (data == "2") data = "Remote disconnect";
                            else if (data == "3") data = "Local connect";
                            else if (data == "4") data = "Local disconnect";
                            else if (data == "5") data = "Manual connect";
                            dgvDS.Rows[nRowIndex + 3].Cells[i + 1].Value = data;
                        }
                        else dgvDS.Rows[nRowIndex + 3].Cells[i + 1].Value = data;

                       // dgvDS.Rows[nRowIndex + 3].Cells[i + 1].Value = data;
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

        /// <summary>
        /// Method Name : FillNamePlateDataInGrid
        /// Details : Fill nameplate data
        /// </summary>
        /// <param name="Blockdata"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Method Name : DisplayUnitObjectInGrid
        /// Details : Get unit object 
        /// </summary>
        /// <param name="Blockdata"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Method Name : UpdateUnit
        /// Details : Update unit details
        /// </summary>
        /// <param name="Blockdata"></param>
        /// <param name="instantDT"></param>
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
                }
                nRowIndex++;
                i++;
            }

            GenerateScalarUnitXML(instantDT,0);
        }

        /// <summary>
        /// Method Name : GenerateScalarUnitXML
        /// Details : Generate unit xml
        /// </summary>
        /// <param name="dtValue"></param>
        /// <param name="rdoutTypeIndex"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Event Name :lblExport_Click
        /// Details : Export grid data
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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
                dt = ServiceClass.ServiceInstance.GetGridDataTable("Tamper_UtilitySpecific", dgvTamperCompartment8);
                if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                dt = ServiceClass.ServiceInstance.GetGridDataTable("LoadSurvey", dgvLSProfile);
                if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                dt = ServiceClass.ServiceInstance.GetGridDataTable("DailySurvey", dgvDSProfile);
                if (dt != null && dt.Rows.Count > 0) EXCELLDS.Tables.Add(dt);
                dt = ServiceClass.ServiceInstance.GetGridDataTable("LoadSwitch", dgvLDSWProfile);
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
