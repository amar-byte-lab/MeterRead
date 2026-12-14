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
    public partial class frmTOUDisplay : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;

        IECLayerInterface objIECLI = new IECLayerInterface();
        LayerInterface objLI = new LayerInterface();       
        IECCommonMethods objiecCmmmethod = new IECCommonMethods();
        IECSerialComm objscom = new IECSerialComm();
        IECMeterReadoutData objreadoutdata = new IECMeterReadoutData();
        AppSettings objappSettings = new AppSettings();

        public bool flgFileOpen = false;
        public string strFileOpenName = "";
       
        public string respTOURead;
        bool flgdataValid;
        DataGridView[] gridnames;
      
        DataGridView Grid = new DataGridView();
        string opentouFilePath = "";

        public frmTOUDisplay(string ipfilePath)
        {
            try
            {
                InitializeComponent();            
                respTOURead = "";
                gridnames = new DataGridView[] { gridTOUDay1, gridTOUDay2, gridTOUDay3, gridTOUDay4 };
                flgdataValid = true;           
                opentouFilePath = ipfilePath;
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                 
            }
        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void frmTOUDisplay_Load(object sender, EventArgs e)
        {
            try
            {
                rdRate6.Checked = true;
                INITGridStruct();                
                if (opentouFilePath == "") opentouFilePath = AppDomain.CurrentDomain.BaseDirectory + Utilities.StaticConstants_1Phase.ObjectFile_tempTOU_1P_IEC;
                if (opentouFilePath != "NEW")
                {
                    respTOURead = DLMSDataStracture.ReadUserFileData(opentouFilePath);
                    DisplayTOU();
                }
            }
            catch (Exception)
            {
                INITGridStruct();
            }
        }

        private void lblOpen_Click(object sender, EventArgs e)
        {
            try
            {
               
                openFileDialog1.Filter = "TOU Files (*.tou)|*.TOU";
                openFileDialog1.Title = "Select TOU Configuration File";
                openFileDialog1.FileName = "";
                string fileName = "";
                if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                fileName = openFileDialog1.FileName;

                respTOURead = DLMSDataStracture.ReadUserFileData(fileName);
                INITGridStruct();
                DisplayTOU();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected TOU Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblSave_Click(object sender, EventArgs e)
        {

            try
            {
                if (gridTOUDay1.Rows[0].Cells[1].Value == null)
                {
                    MessageBox.Show("No data to be saved!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.DoEvents();
                    return;
                }
                if (gridTOUDay1.Rows[0].Cells[1].Value != null && (gridWeekProfile.Rows[0].Cells[1].Value == null || gridSeasonProfile.Rows[0].Cells[1].Value == null))
                {
                    MessageBox.Show("Invalid data! Cannot be saved!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.DoEvents();
                    return;
                }
                if (flgdataValid == false)
                {
                    MessageBox.Show("Invalid data! Cannot be Saved!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.DoEvents();
                    return;
                }

                string fileName = GetFileName();
                if (fileName == "") return;

                fileName = fileName.Trim();
                FileStream file1 = new FileStream(fileName, FileMode.Create);
                StreamWriter wr1 = new StreamWriter(file1);
                string fileContent = GetFileDataFromGrid();
                wr1.Write(fileContent);
                wr1.Close();
                file1.Close();
                MessageBox.Show("File created successfully at location : " + fileName, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Application.DoEvents();
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void lblWrite_Click(object sender, EventArgs e)
        {
            objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();
            stsLblTOU.Text = "";
            grpTou.Enabled = false;
            respTOURead = "";
            if (flgdataValid == false)
            {
                MessageBox.Show("Invalid Data! Cannot be programmed!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.DoEvents();
                return;
            }
            if (gridTOUDay1.Rows[0].Cells[1].Value == null)
            {
                MessageBox.Show("No data to be programmed!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.DoEvents();
                return;
            }
            if (gridTOUDay1.Rows[0].Cells[1].Value != null && (gridWeekProfile.Rows[0].Cells[1].Value == null || gridSeasonProfile.Rows[0].Cells[1].Value == null))
            {
                MessageBox.Show("Invalid data! Cannot be programmed!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.DoEvents();
                return;
            }

            try
            {
                tsCommandSet.Enabled = false;
                this.Cursor = Cursors.WaitCursor;
                if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return;
                //-----------------------------TOU Profile with Rate-6 Supported Command Set-----------------------------------
                string[] getTouProfileCommand = new string[] { "TOUProfileDay1Rate1", "TOUProfileDay1Rate2", "TOUProfileDay1Rate3", "TOUProfileDay1Rate4", "TOUProfileDay1Rate5", "TOUProfileDay1_Rate6",
                                                                "TOUProfileDay2Rate1", "TOUProfileDay2Rate2", "TOUProfileDay2Rate3", "TOUProfileDay2Rate4", "TOUProfileDay2Rate5", "TOUProfileDay2_Rate6",
                                                                "TOUProfileDay3Rate1", "TOUProfileDay3Rate2", "TOUProfileDay3Rate3", "TOUProfileDay3Rate4", "TOUProfileDay3Rate5", "TOUProfileDay3_Rate6",
                                                                "TOUProfileDay4Rate1", "TOUProfileDay4Rate2", "TOUProfileDay4Rate3", "TOUProfileDay4Rate4", "TOUProfileDay4Rate5", "TOUProfileDay4_Rate6",
                                                                "TOUWeekProfile1", "TOUWeekProfile2", "TOUWeekProfile3", "TOUWeekProfile4"
                };
                //-----------------------------TOU Profile with Rate-8 Supported Command Set-----------------------------------
                if (rdRate8.Checked || rdRate6Tariff10.Checked)
                {
                    getTouProfileCommand = new string[] { "TOUProfileDay1Rate1", "TOUProfileDay1Rate2", "TOUProfileDay1Rate3", "TOUProfileDay1Rate4", "TOUProfileDay1Rate5", "TOUProfileDay1Rate6","TOUProfileDay1Rate7","TOUProfileDay1Rate8","TOUProfileDay1Rate9","TOUProfileDay1Rate10",
                                                           "TOUProfileDay2Rate1", "TOUProfileDay2Rate2", "TOUProfileDay2Rate3", "TOUProfileDay2Rate4", "TOUProfileDay2Rate5", "TOUProfileDay2Rate6","TOUProfileDay2Rate7","TOUProfileDay2Rate8","TOUProfileDay2Rate9","TOUProfileDay2Rate10",
                                                           "TOUProfileDay3Rate1", "TOUProfileDay3Rate2", "TOUProfileDay3Rate3", "TOUProfileDay3Rate4", "TOUProfileDay3Rate5", "TOUProfileDay3Rate6","TOUProfileDay3Rate7","TOUProfileDay3Rate8","TOUProfileDay3Rate9","TOUProfileDay3Rate10",
                                                           "TOUProfileDay4Rate1", "TOUProfileDay4Rate2", "TOUProfileDay4Rate3", "TOUProfileDay4Rate4", "TOUProfileDay4Rate5", "TOUProfileDay4Rate6","TOUProfileDay4Rate7","TOUProfileDay4Rate8","TOUProfileDay4Rate9","TOUProfileDay4Rate10",
                                                           "TOUWeekProfile1", "TOUWeekProfile2", "TOUWeekProfile3", "TOUWeekProfile4"
                };
                }
                string Readresponse = "";
                List<string> touCommandDataBytes = CreateTOUCommands();
                Readresponse = objIECLI.WriteProfileBuffer(getTouProfileCommand, touCommandDataBytes);
                if (Readresponse.Length <= 0) objIECLI.DisplayStatusMsg("Command Executed !", false);
                else
                {
                    objIECLI.DisplayStatusMsg("Writing TOU Profile Failed !", false);
                    MessageBox.Show(Readresponse, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objIECLI.IECAssociationDisconnect();
                this.Cursor = Cursors.Default;
                tsCommandSet.Enabled = true;
                grpTou.Enabled = true;
            }
        }

        private void lblRead_Click(object sender, EventArgs e)
        {

            objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();
            stsLblTOU.Text = "";
            grpTou.Enabled = false;
            respTOURead = "";

            try
            {
                int activeRateCount = 6;
                if (rdRate8.Checked) activeRateCount = 8;
                tsCommandSet.Enabled = false;
                this.Cursor = Cursors.WaitCursor;
                if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return;
                string Readresponse = ""; 
                Readresponse += objIECLI.ReadProfileBuffer("TOUDayProfileD1Command", activeRateCount);
                Readresponse += objIECLI.ReadProfileBuffer("TOUDayProfileD2Command", activeRateCount);
                Readresponse += objIECLI.ReadProfileBuffer("TOUDayProfileD3Command", activeRateCount);
                Readresponse += objIECLI.ReadProfileBuffer("TOUDayProfileD4Command", activeRateCount);
                Readresponse += objIECLI.ReadProfileBuffer("TOUProfileWeekCommand", 4);
                respTOURead = Utilities.StaticConstants_1Phase.ObjectFile_FileTag_1P_IEC + Readresponse;
                DisplayTOU();
                objIECLI.DisplayStatusMsg("Command Executed !", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objIECLI.IECAssociationDisconnect();
                tsCommandSet.Enabled = true;
                this.Cursor = Cursors.Default;
                grpTou.Enabled = true;
            }

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            ResetTOU();
            objLI.DisplayStatusMsg("Selected TOU Profile Resets Successfully !", false);
        }

        private void lblDefault_Click(object sender, EventArgs e)
        {
            try
            {

                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
               if(rdRate6.Checked) respTOURead = DLMSDataStracture.ReadUserFileData(objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ObjectFile_DefaultTOU_1P_IEC);
               else respTOURead = DLMSDataStracture.ReadUserFileData(objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ObjectFile_DefaultTOU_1P_IEC_Rate8);
               DisplayTOU();
                objLI.DisplayStatusMsg("TOU Screen Resets Successfully !", false);
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblNew_Click(object sender, EventArgs e)
        {
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            InitScreen();
            objLI.DisplayStatusMsg("TOU Tables Refresh Successfully !", false);
        }
      
        private void DisplayTOU()
        {
            int count = 0;
            if (respTOURead.IndexOf(Utilities.StaticConstants_1Phase.ObjectFile_FileTag_1P_IEC) < 0)
            {
                MessageBox.Show("Invalid File Selected" + "\n" + "Please Select 1P-IEC Meter Compatible TOU Configuration File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                DataGridView[] Grid = new DataGridView[] { gridTOUDay1, gridTOUDay2, gridTOUDay3, gridTOUDay4 };
                const string regexTou = @"(\(([\w\W]*?)\))";
                MatchCollection matches = Regex.Matches(respTOURead, regexTou, RegexOptions.Multiline | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);
                string[] TOUData = new string[matches.Count];
                int TOUCount = 0;
                foreach (Match match in matches)
                {
                    GroupCollection groups = match.Groups;
                    TOUData[TOUCount++] = groups["0"].Value;
                }
                if (TOUData.Length > 28)
                {
                    if (!rdRate8.Checked && !rdRate6Tariff10.Checked) rdRate8.Checked = true;
                }
                else
                    rdRate6.Checked = true;
                int gridIndex = 0;
                int index = 0;
                for (gridIndex = 0; gridIndex <= 3; gridIndex++)
                {
                    if (TOUData.Length > 28) Grid[gridIndex].RowCount = 10;
                    else Grid[gridIndex].RowCount = 6;
                    Grid[gridIndex].ColumnCount = 4;
                    index = 0;
                    while (index < Grid[gridIndex].RowCount)
                    {
                        if (TOUData[count].Substring(1, 1) == "0")
                        {
                            if (TOUData[count].Substring(2, 2) == "00" && TOUData[count].Substring(4, 2) == "00")
                            {
                                Grid[gridIndex].Rows[index].Cells[1].Value = null;
                                Grid[gridIndex].Rows[index].Cells[2].Value = null;
                                Grid[gridIndex].Rows[index].Cells[3].Value = null;
                            }
                        }
                        else
                        {
                            Grid[gridIndex].Rows[index].Cells[1].Value = "T" + TOUData[count].Substring(1, 1);
                            Grid[gridIndex].Rows[index].Cells[2].Value = TOUData[count].Substring(2, 2);
                            Grid[gridIndex].Rows[index].Cells[3].Value = TOUData[count].Substring(4, 2);
                        }
                        count++;
                        index++;
                    }
                }
                index = 0;

                int jIndex = 0;
                gridWeekProfile.RowCount = 4;
                gridWeekProfile.ColumnCount = 8;
                while (jIndex < 4)
                {
                    if (TOUData[count].Length > 2)
                    {
                        index = 1;
                        while (index < 8)
                        {
                            if (TOUData[count].Substring(1, 1) == "0")
                            {
                                gridWeekProfile.Rows[jIndex].Cells[index].Value = null;
                            }
                            else
                                gridWeekProfile.Rows[jIndex].Cells[index].Value = TOUData[count].Substring(index, 1);

                            index++;
                        }
                    }
                    jIndex++;
                    count++;
                }
                count = TOUData.Length-4;
                jIndex = 0;
                gridSeasonProfile.RowCount = 4;
                gridSeasonProfile.ColumnCount = 3;
                while (jIndex < 4)
                {
                    if (TOUData[count].Length > 2)
                    {
                        if (TOUData[count].Substring(8, 2) == "00")
                        {
                            gridSeasonProfile.Rows[jIndex].Cells[1].Value = null;
                        }
                        else { gridSeasonProfile.Rows[jIndex].Cells[1].Value = TOUData[count].Substring(8, 2); }
                        if (TOUData[count].Substring(10, 2) == "00")
                        {
                            gridSeasonProfile.Rows[jIndex].Cells[2].Value = null;
                        }
                        else { gridSeasonProfile.Rows[jIndex].Cells[2].Value = TOUData[count].Substring(10, 2); }
                    }
                        jIndex++;
                        count++;
                     
                }
            }
            
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                 
            }
        }

        private string GetValue(int tableCnt,int rateCount)
        {
            try
            {
                int index = rateCount;
                Grid = gridnames[tableCnt];
                int count = 0;
                string TOUVal = "";
                if (Grid.Rows[index].Cells[1].Value == null) { TOUVal += "30"; }
                else
                {
                    TOUVal += GetTariff(Grid.Rows[index].Cells[1].Value.ToString());
                    TOUVal = (Convert.ToInt16(TOUVal) + 30).ToString();
                }
                if (Grid.Rows[index].Cells[2].Value == null) { TOUVal += "3030"; }
                else
                {
                    for (count = 0; count <= 1; count++)
                    {
                        TOUVal += (Convert.ToInt16(Grid.Rows[index].Cells[2].Value.ToString().Substring(count, 1)) + 30).ToString();
                    }
                }
                if (Grid.Rows[index].Cells[3].Value == null) { TOUVal += "3030"; }
                else
                {
                    for (count = 0; count <= 1; count++)
                    {
                        TOUVal += (Convert.ToInt16(Grid.Rows[index].Cells[3].Value.ToString().Substring(count, 1)) + 30).ToString();
                    }
                }
                string touCommandVal = "";
                count = 0;
                while (count < TOUVal.Length)
                {
                    touCommandVal += "." + TOUVal.Substring(count, 2) ;
                    count+=2;
                }
                return touCommandVal.Substring(1);
            }
            catch (Exception )
            {
                return "";

            }
        }

        private int GetTariff(string rate)
        {
            switch (rate)
            {
                case "T1":
                    {
                        return 1;
                    }
                case "T2":
                    {
                        return 2;
                    }
                case "T3":
                    {
                        return 3;
                    }
                case "T4":
                    {
                        return 4;
                    }
                case "T5":
                    {
                        return 5;
                    }
                case "T6":
                    {
                        return 6;
                    }
                case "T7":
                    {
                        return 7;
                    }
                case "T8":
                    {
                        return 8;
                    }
            }
            return 0;
        }
 
        private string GetAssignDaysVal(int index)
        {
            try
            {
                int count = 0;
                string assignDaysVal = "";
                for (count = 1; count <= 7; count++)
                {
                    if (gridWeekProfile.Rows[index].Cells[count].Value == null) { assignDaysVal += "30"; }
                    else { assignDaysVal += (Convert.ToInt16(gridWeekProfile.Rows[index].Cells[count].Value.ToString().Substring(0, 1)) + 30).ToString(); }
                }
                if (gridSeasonProfile.Rows[index].Cells[1].Value == null) { assignDaysVal += "3030"; }
                else
                {
                    assignDaysVal += (Convert.ToInt16(gridSeasonProfile.Rows[index].Cells[1].Value.ToString().Substring(0, 1)) + 30).ToString();
                    assignDaysVal += (Convert.ToInt16(gridSeasonProfile.Rows[index].Cells[1].Value.ToString().Substring(1, 1)) + 30).ToString();
                }
                if (gridSeasonProfile.Rows[index].Cells[2].Value == null) { assignDaysVal += "3030"; }
                else
                {
                    assignDaysVal += (Convert.ToInt16(gridSeasonProfile.Rows[index].Cells[2].Value.ToString().Substring(0, 1)) + 30).ToString();
                    assignDaysVal += (Convert.ToInt16(gridSeasonProfile.Rows[index].Cells[2].Value.ToString().Substring(1, 1)) + 30).ToString();
                }

                string touCommandVal = "";
                count = 0;
                while (count < assignDaysVal.Length)
                {
                    touCommandVal += "." + assignDaysVal.Substring(count, 2);
                    count += 2;
                }
                return touCommandVal.Substring(1);
                
            }
            catch (Exception)
            {
                return "";

            }
        }

        private bool validateGridCell(DataGridView dtView, object sender, DataGridViewCellValidatingEventArgs e)
        {
            int count = 0;
            int rcount = 0;
            int rIndex = 0;
            try
            {
                if (dtView.CurrentCell.IsInEditMode == true)
                {
                   
                    if (e.ColumnIndex == 1)
                    {
                        if (e.FormattedValue == null && (e.FormattedValue.ToString() != "T1" || e.FormattedValue.ToString() != "T2" || e.FormattedValue.ToString() != "T3" || e.FormattedValue.ToString() != "T4" || e.FormattedValue.ToString() != "T5" || e.FormattedValue.ToString() != "T6"))
                        {
                            e.Cancel = true;
                            InvalidData();
                            return false;
                        }
                        else { flgdataValid = true; }
                        if (e.FormattedValue.ToString() != "")
                        {
                            if (e.RowIndex == 0)
                            {
                                dtView.Rows[e.RowIndex].Cells[2].Value = "00";
                                dtView.Rows[e.RowIndex].Cells[3].Value = "00";
                            }
                            //dtView.Rows[e.RowIndex].Cells[2].ReadOnly = true;
                            //dtView.Rows[e.RowIndex].Cells[3].ReadOnly = true;
                        }
                        rcount = dtView.CurrentCell.RowIndex;
                        if (dtView.Rows[rcount].Cells[1].Value == null && (dtView.Rows[rcount].Cells[2].Value == null || dtView.Rows[rcount].Cells[3].Value == null))
                        {
                            if (dtView.Rows[rcount].Cells[1].EditedFormattedValue.ToString() !="")
                            {
                                rIndex = rcount + 1;
                                while (rIndex <= 5)
                                {
                                    dtView.Rows[rIndex].ReadOnly = true;
                                    rIndex++;
                                }
                                flgdataValid = false;
                                return false;
                            }
                            else
                            {
                                rIndex = rcount + 1;
                                while (rIndex <= 5)
                                {
                                    dtView.Rows[rIndex].ReadOnly = true;
                                    rIndex++;
                                }
                                return false;
                            }
                        }
                        else
                        {
                            rIndex = rcount + 1;
                            while (rIndex <= 5)
                            {
                                dtView.Rows[rIndex].ReadOnly = false;
                                rIndex++;
                            }
                        }

                        rcount = dtView.CurrentCell.RowIndex;
                        if (dtView.Rows[rcount].Cells[1].Value != null && (dtView.Rows[rcount].Cells[2].Value == null && dtView.Rows[rcount].Cells[3].Value == null))
                        {
                            rIndex = rcount + 1;
                            while (rIndex <= 5)
                            {
                                dtView.Rows[rIndex].ReadOnly = true;
                                rIndex++;
                            }
                            flgdataValid = false;
                            return false;
                        }
                        else
                        {
                            rIndex = rcount + 1;
                            while (rIndex <= 5)
                            {
                                dtView.Rows[rIndex].ReadOnly = false;
                                rIndex++;
                            }
                            flgdataValid = true;
                        }

                    }
                    if (e.ColumnIndex == 2)
                    {
                        if (e.RowIndex == 0)
                        {
                            if (e.FormattedValue.ToString() != "00")
                            {
                                e.Cancel = true;
                                InvalidData();
                                //return false;
                            }
                        }
                        else { flgdataValid = true; }
                        if (e.FormattedValue == null || Convert.ToInt16(e.FormattedValue) > 23)
                        {
                            e.Cancel = true;
                            InvalidData();
                            //return false;
                        }
                        else { flgdataValid = true; }
                        if (e.RowIndex != dtView.Rows.Count-1 && dtView.Rows[e.RowIndex + 1].Cells[e.ColumnIndex].Value != null)
                        {
                            if (Convert.ToInt16(e.FormattedValue) > Convert.ToInt16(dtView.Rows[e.RowIndex + 1].Cells[e.ColumnIndex].Value))
                            {
                                e.Cancel = true;
                                InvalidData();
                                return false;
                            }
                            else if (e.FormattedValue.ToString() == dtView.Rows[e.RowIndex + 1].Cells[e.ColumnIndex].Value.ToString())
                            {
                                if (Convert.ToInt16(dtView.Rows[e.RowIndex].Cells[e.ColumnIndex + 1].Value) >= Convert.ToInt16(dtView.Rows[e.RowIndex + 1].Cells[e.ColumnIndex + 1].Value))
                                {
                                    for (count = e.RowIndex + 2; count <= 5; count++)
                                    {
                                        dtView.Rows[count].ReadOnly = true;
                                    }
                                    flgdataValid = false;
                                }
                                else { flgdataValid = true; }
                            }
                        }
                        if (e.RowIndex != 0 && e.RowIndex != 1)
                        {
                            if (dtView.Rows[e.RowIndex - 1].Cells[e.ColumnIndex].Value != null)//added on 13 Aug
                            {
                                if (Convert.ToInt16(e.FormattedValue) < Convert.ToInt16(dtView.Rows[e.RowIndex - 1].Cells[e.ColumnIndex].Value))
                                {
                                    e.Cancel = true;
                                    InvalidData();
                                    return false;
                                }

                                else if (e.FormattedValue.ToString() == dtView.Rows[e.RowIndex - 1].Cells[e.ColumnIndex].Value.ToString())
                                {
                                    if (Convert.ToInt16(dtView.Rows[e.RowIndex - 1].Cells[e.ColumnIndex + 1].Value).ToString() == "55")
                                    {
                                        e.Cancel = true;
                                        InvalidData();
                                        return false;
                                    }
                                    else if (Convert.ToInt16(dtView.Rows[e.RowIndex].Cells[e.ColumnIndex + 1].Value) <= Convert.ToInt16(dtView.Rows[e.RowIndex - 1].Cells[e.ColumnIndex + 1].Value))
                                    {
                                        for (count = e.RowIndex + 1; count <= 5; count++)
                                        {
                                            dtView.Rows[count].ReadOnly = true;
                                        }
                                        flgdataValid = false;
                                        return false;
                                    }
                                    else { flgdataValid = true; }
                                }
                            }
                                 
                        }
                        rcount = dtView.CurrentCell.RowIndex;
                        if (dtView.Rows[rcount].Cells[1].Value != null && (dtView.Rows[rcount].Cells[2].Value == null || dtView.Rows[rcount].Cells[3].Value == null))
                        {
                            rIndex = rcount + 1;
                            while (rIndex <= 5)
                            {
                                dtView.Rows[rIndex].ReadOnly = true;
                                rIndex++;
                            }
                            flgdataValid = false;
                            return false;
                        }
                        else
                        {
                            rIndex = rcount + 1;
                            while (rIndex <= 5)
                            {
                                dtView.Rows[rIndex].ReadOnly = false;
                                rIndex++;
                            }
                        }
                    }
                    if (e.ColumnIndex == 3)
                    {
                        if (e.RowIndex == 0)
                        {
                            if (e.FormattedValue.ToString() != "00")
                            {
                                e.Cancel = true;
                                InvalidData();
                                return false;
                            }
                        }
                        else { flgdataValid = true; }
                        if (e.FormattedValue == null || Convert.ToInt16(e.FormattedValue) > 55)//|| Convert.ToInt16(e.FormattedValue) / 5 != null
                        {
                            e.Cancel = true;
                            InvalidData();
                            return false;
                        }
                        else { flgdataValid = true; }
                        if (e.RowIndex != dtView.Rows.Count-1 && dtView.Rows[e.RowIndex + 1].Cells[1].Value != null)
                        {
                            if (Convert.ToInt16(e.FormattedValue) >= Convert.ToInt16(dtView.Rows[e.RowIndex + 1].Cells[e.ColumnIndex].Value))
                            {
                                if (dtView.Rows[e.RowIndex].Cells[e.ColumnIndex - 1].Value.ToString() == dtView.Rows[e.RowIndex + 1].Cells[e.ColumnIndex - 1].Value.ToString())
                                {
                                    e.Cancel = true;
                                    InvalidData();
                                    return false;
                                }
                                else { flgdataValid = true; }
                            }
                        }
                        if (e.RowIndex != 0 && Convert.ToInt16(e.FormattedValue) <= Convert.ToInt16(dtView.Rows[e.RowIndex - 1].Cells[e.ColumnIndex].Value))
                        {
                            if (dtView.Rows[e.RowIndex].Cells[e.ColumnIndex - 1].Value.ToString() == dtView.Rows[e.RowIndex - 1].Cells[e.ColumnIndex - 1].Value.ToString())
                            {
                                e.Cancel = true;
                                InvalidData();
                                return false;
                            }
                            else { flgdataValid = true; }
                        }
                    }
                }

                return true;
            }

            catch
            {
                dtView.Rows[e.RowIndex].ErrorText = "Invalid Value ";
                e.Cancel = true;
                InvalidData();
                return false;
            }
        }

        private void InvalidData()
        {
            flgdataValid=false;
            stsLblTOU.ForeColor = Color.Red;
            stsLblTOU.Text = "Invalid Entry!";
            Application.DoEvents();
            Application.DoEvents();
            Application.DoEvents();
        }

        private void GridCellClick(DataGridView dataGrid)
        {
            try
            {

                int rIndex = 0;
                int count = 0;
                int rcount = 0;
                //int count1 = 0;
                stsLblTOU.Text = "";
                int gIndex=0;

                rcount = dataGrid.CurrentCell.RowIndex;
                for (rIndex = 0; rIndex <= 3; rIndex++)
                {
                    if (gridSeasonProfile.Rows[rIndex].Cells[1].Value != null && gridSeasonProfile.Rows[rIndex].Cells[2].Value == null)
                    {
                        dataGrid.ReadOnly = true;
                        return;
                    }
                    else
                    {
                        dataGrid.ReadOnly = false;
                    }
                }
                int DayTableRow = 0;
                for (DayTableRow = 0; DayTableRow <= 3; DayTableRow++)
                {
                    if (gridWeekProfile.Rows[DayTableRow].Cells[1].Value != null && gridWeekProfile.Rows[DayTableRow].Cells[7].Value == null)
                    {
                        dataGrid.ReadOnly = true;
                        flgdataValid = false;
                        return;
                    }
                    else
                    {
                        dataGrid.ReadOnly = false;
                    }
                }
               
                rcount = dataGrid.CurrentCell.RowIndex;
                if (rcount != 0 && dataGrid.Rows[rcount - 1].Cells[1].Value != null)
                {
                    if (dataGrid.Rows[rcount - 1].Cells[2].Value != null && dataGrid.Rows[rcount - 1].Cells[3].Value != null)
                    {
                        if (dataGrid.Rows[rcount - 1].Cells[2].Value.ToString() == "23" && dataGrid.Rows[rcount - 1].Cells[3].Value.ToString() == "55")
                        {
                            for (count = rcount; count <= 5; count++)
                            {
                                dataGrid.Rows[count].ReadOnly = true;
                            }
                            stsLblTOU.ForeColor = Color.Red;
                            stsLblTOU.Text = "No more enteries allowed as the day is complete";
                            flgdataValid = true;
                            return;
                        }
                        //else
                        //{
                        //    for (count = rcount; count <= 5; count++)
                        //    {
                        //        dataGrid.Rows[count].ReadOnly = false;
                        //    }
                        //    stsLblTOU.Text = " ";
                        //    flgdataValid = true;
                        //}
                    }
                }

                rcount = dataGrid.CurrentCell.RowIndex;
                for (gIndex = 0; gIndex <= 3; gIndex++)
                {
                    for (rcount = 0; rcount <= 4; rcount++)
                    {
                        if ((gridnames[gIndex].Rows[rcount].Cells[2].Value != null) && (gridnames[gIndex].Rows[rcount].Cells[3].Value != null) && (gridnames[gIndex].Rows[rcount + 1].Cells[2].Value != null) && (gridnames[gIndex].Rows[rcount + 1].Cells[3].Value != null))
                        {
                            if ((gridnames[gIndex].Rows[rcount].Cells[2].Value.ToString() == gridnames[gIndex].Rows[rcount + 1].Cells[2].Value.ToString()) && (Convert.ToInt16(gridnames[gIndex].Rows[rcount].Cells[3].Value) >= Convert.ToInt16(gridnames[gIndex].Rows[rcount + 1].Cells[3].Value)))
                            {
                                while (rcount < 4)
                                {
                                    gridnames[gIndex].Rows[rcount + 2].ReadOnly = true;
                                    rcount++;
                                }
                                flgdataValid = false;
                                return;
                            }
                        }
                    }
                }
                //******************added on 25 aug 09*******************
                rcount = dataGrid.CurrentCell.RowIndex;
                if (rcount != 0)
                {
                    if (dataGrid.Rows[rcount - 1].Cells[3].Value == null)
                    {
                        //for (count = 1; count <= 3; count++)
                        //{
                        while (rcount <= 5)
                        {
                            dataGrid.Rows[rcount].ReadOnly = true;
                            rcount++;
                        }
                        //}
                        //rIndex = rcount + 1;
                        //while (rIndex <= 5)
                        //{
                        //    dataGrid.Rows[rIndex].ReadOnly = true;
                        //    rIndex++;
                        //}
                        if (dataGrid.Rows[rcount - 1].Cells[1].Value == null && dataGrid.Rows[rcount - 1].Cells[2].Value == null)
                            flgdataValid = true;
                        else
                        {
                            flgdataValid = false;
                            return;
                        }
                    }
                    else
                    {
                        for (count = 1; count <= 3; count++)
                        {
                            dataGrid.Rows[rcount].Cells[count].ReadOnly = false;
                        }
                        rIndex = rcount + 1;
                        while (rIndex <= 5)
                        {
                            dataGrid.Rows[rIndex].ReadOnly = false;
                            rIndex++;
                        }
                    }
                }
                //******************added on 25 aug 09*******************

                rcount = dataGrid.CurrentCell.RowIndex;
                if (dataGrid.Rows[rcount].Cells[1].Value == null)
                {
                    for (count = 2; count <= 3; count++)
                    {
                        dataGrid.Rows[rcount].Cells[count].Value = null;
                        dataGrid.Rows[rcount].Cells[count].ReadOnly = true;
                    }
                    count = 0;
                    while (gridnames[count].Name != dataGrid.Name)
                    {
                        count++;
                    }
                     
                    gIndex = 0;
                    for (gIndex = 0; gIndex <= 3; gIndex++)
                    {
                        for (rIndex = 0; rIndex <= 5; rIndex++)
                        {
                            if (gridnames[gIndex].Rows[rIndex].Cells[1].Value != null && (gridnames[gIndex].Rows[rIndex].Cells[2].Value == null || gridnames[gIndex].Rows[rIndex].Cells[3].Value == null))
                            {
                                count = gIndex;
                                while (count < 3)
                                {
                                    gridnames[count + 1].ReadOnly = true;
                                    count++;
                                }

                                if (gIndex > 0)
                                {
                                    count = gIndex;
                                    while (count != 0)
                                    {
                                        gridnames[count - 1].ReadOnly = true;
                                        count--;
                                    }
                                }
                                gridWeekProfile.ReadOnly = true;
                                gridSeasonProfile.ReadOnly = true;
                                flgdataValid = false;
                                return;
                            }
                            else
                            {
                                count = gIndex;
                                while (count < 3)
                                {
                                    gridnames[count + 1].ReadOnly = false;
                                    count++;
                                }

                                if (gIndex > 0)
                                {
                                    count = gIndex;
                                    while (count != 0)
                                    {
                                        gridnames[count - 1].ReadOnly = false;
                                        count--;
                                    }
                                }
                                gridWeekProfile.ReadOnly = false;
                                gridSeasonProfile.ReadOnly = false;

                            }
                        }
                        
                    }
                    


                    rIndex = rcount + 1;
                    
                    return;
                }
                else
                {
                    for (count = 2; count <= 3; count++)
                    {
                        dataGrid.Rows[rcount].Cells[count].ReadOnly = false;
                    }
                    rIndex = rcount + 1;
                    while (rIndex <= 5)
                    {
                        dataGrid.Rows[rIndex].ReadOnly = false;
                        rIndex++;
                    }
                }


                //rcount = dataGrid.CurrentCell.RowIndex;
                //if(rcount>=2 )
                //{
                //    if ((dataGrid.Rows[rcount - 1].Cells[2].Value.ToString() == dataGrid.Rows[rcount - 2].Cells[2].Value.ToString()) && (dataGrid.Rows[rcount - 1].Cells[3].Value.ToString() == dataGrid.Rows[rcount - 2].Cells[3].Value.ToString()))
                //    {
                //        while (rcount <= 5)
                //        {
                //            dataGrid.Rows[rIndex].ReadOnly = true;
                //        }
                //        return;
                //    }
                //}


                rcount = dataGrid.CurrentCell.RowIndex;
                if (dataGrid.Rows[rcount].Cells[1].Value != null && dataGrid.Rows[rcount].Cells[2].Value == null)
                {
                    dataGrid.Rows[rcount].Cells[3].ReadOnly = true;
                    rIndex = rcount + 1;
                    while (rIndex <= 5)
                    {
                        dataGrid.Rows[rIndex].ReadOnly = true;
                        rIndex++;
                    }
                    flgdataValid = false;
                    return;
                }
                else
                {
                    dataGrid.Rows[rcount].Cells[3].ReadOnly = false;
                    rIndex = rcount + 1;
                    while (rIndex <= 5)
                    {
                        dataGrid.Rows[rIndex].ReadOnly = false;
                        rIndex++;
                    }
                }

                rcount = dataGrid.CurrentCell.RowIndex;
                if (dataGrid.Rows[rcount].Cells[1].Value != null && (dataGrid.Rows[rcount].Cells[2].Value == null && dataGrid.Rows[rcount].Cells[3].Value == null))
                {
                    rIndex = rcount + 1;
                    while (rIndex <= 5)
                    {
                        dataGrid.Rows[rIndex].ReadOnly = true;
                        rIndex++;
                    }
                    flgdataValid = false;
                    return;
                }
                else
                {
                    rIndex = rcount + 1;
                    while (rIndex <= 5)
                    {
                        dataGrid.Rows[rIndex].ReadOnly = false;
                        rIndex++;
                    }
                }
                //int rcount = dataGrid.CurrentCell.RowIndex;
                //for (rcount = dataGrid.CurrentCell.RowIndex; rcount <= 5; rcount++)
                //{
                //    if (rcount == 0 && dataGrid.Rows[rcount].Cells[3].Value == null) { dataGrid.Rows[rcount].Cells[1].ReadOnly = false; }
                //    else if (rcount > 1)
                //    {
                //        if (!(dataGrid.Rows[rcount - 1].Cells[3].Value == dataGrid.Rows[rcount - 2].Cells[3].Value && dataGrid.Rows[rcount - 1].Cells[2].Value == dataGrid.Rows[rcount - 2].Cells[2].Value) && dataGrid.Rows[rcount].Cells[3].Value == null) { dataGrid.Rows[rcount].Cells[1].ReadOnly = false; }
                //    }
                //    else if (rcount != 0 && dataGrid.Rows[rcount - 1].Cells[3].Value != null) { dataGrid.Rows[rcount].Cells[1].ReadOnly = false; }
                //    else { dataGrid.Rows[rcount].Cells[1].ReadOnly = true; }
                //}

                ////rcount = dataGrid.CurrentCell.RowIndex;
                ////int cCount = dataGrid.CurrentCell.ColumnIndex;
                ////if (cCount == 2)
                ////{
                ////    if (dataGrid.Rows[rcount].Cells[1].Value == null)
                ////    {
                ////        dataGrid.Rows[rcount].Cells[2].ReadOnly = true;
                ////        return;
                ////    }
                ////    else 
                ////    {
                ////        dataGrid.Rows[rcount].Cells[2].ReadOnly = false;
                ////    }
                ////}
                ////else if (cCount == 3)
                ////{
                ////    if (dataGrid.Rows[rcount].Cells[2].Value == null)
                ////    {
                ////        dataGrid.Rows[rcount].Cells[3].ReadOnly = true;
                ////        return;
                ////    }
                ////    else
                ////    {
                ////        dataGrid.Rows[rcount].Cells[3].ReadOnly = false;
                ////    }
                //}
                //complete the year table and activation date before entering a new slot in day table********
                


                rcount = dataGrid.CurrentCell.RowIndex;
                if (rcount != 0)
                {
                    if (dataGrid.Rows[rcount].Cells[1].Value == null && dataGrid.Rows[rcount].Cells[2].Value == null && dataGrid.Rows[rcount].Cells[3].Value == null)
                    {
                        flgdataValid = true;
                    }
                }


                

               // //********
                gIndex = 0;
                for (gIndex = 0; gIndex <= 3; gIndex++)
                {
                    for (rIndex = 0; rIndex <= 5; rIndex++)
                    {
                        if (gridnames[gIndex].Rows[rIndex].Cells[1].Value != null && (gridnames[gIndex].Rows[rIndex].Cells[2].Value == null || gridnames[gIndex].Rows[rIndex].Cells[3].Value == null))
                        {
                            count = gIndex; 
                            while (count < 3)
                            {
                                gridnames[count + 1].ReadOnly = true;
                                count++;
                            }

                            if (gIndex > 0)
                            {
                                count = gIndex;
                                while (count != 0)
                                {
                                    gridnames[count - 1].ReadOnly = true;
                                    count--;
                                }
                            }
                            gridWeekProfile.ReadOnly = true;
                            gridSeasonProfile.ReadOnly = true;
                            flgdataValid = false;
                            return;
                        }
                        else
                        {
                            count = gIndex;
                            while (count < 3)
                            {
                                gridnames[count + 1].ReadOnly = false;
                                count++;
                            }
                            
                            if (gIndex > 0)
                            {
                                count = gIndex;
                                while (count != 0)
                                {
                                    gridnames[count - 1].ReadOnly = false;
                                    count--;
                                }
                            }
                            gridWeekProfile.ReadOnly = false;
                            gridSeasonProfile.ReadOnly = false;

                        }
                    }
                     
                }

                 
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                flgdataValid = false;
                ResetTOU();
            }
            finally
            {
                dataGrid.Rows[0].Cells[2].ReadOnly = true;
                dataGrid.Rows[0].Cells[3].ReadOnly = true;
                dataGrid.Columns[0].ReadOnly = true;
            }

        }

        private void gridDayTables_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            try
            {
                if (gridWeekProfile[e.ColumnIndex, e.RowIndex].IsInEditMode == true)
                {
                    if (e.RowIndex >= 0)
                    {
                        if (e.ColumnIndex == 1)
                        {
                            string gridVal = e.FormattedValue.ToString();
                            if (gridVal == "")
                            {
                                gridWeekProfile.Rows[e.RowIndex].ErrorText = "Invalid";
                                e.Cancel = true;
                                flgdataValid = false;
                                InvalidData();
                            }
                            else
                            {
                                if (Convert.ToInt16(gridVal) < 1 || Convert.ToInt16(gridVal) >4)
                                {
                                    gridWeekProfile.Rows[e.RowIndex].ErrorText = "Invalid";
                                    e.Cancel = true;
                                    flgdataValid = false;
                                    InvalidData();
                                }
                                else
                                {
                                    flgdataValid = true;
                                    gridWeekProfile.Rows[e.RowIndex].ErrorText = "";
                                    stsLblTOU.Text = "";
                                }
                            }
                        }
                        if ( e.RowIndex==0 &&  e.ColumnIndex == 7)//new addition
                        {
                            gridSeasonProfile.Rows[e.RowIndex].Cells[1].Value= "01";
                            gridSeasonProfile.Rows[e.RowIndex].Cells[2].Value = "01";
                            flgdataValid = true;
                        }
                    }
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void gridActivationDate_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            try
            {
                if (gridSeasonProfile[e.ColumnIndex, e.RowIndex].IsInEditMode == true)
                {
                    if (e.RowIndex >= 0)
                    {
                        if (e.ColumnIndex == 0)
                        {
                            if (e.RowIndex == 0)
                            {
                                if (e.FormattedValue.ToString() != "01")
                                {
                                    e.Cancel = true;
                                    InvalidData();
                                    return;
                                }
                            }

                            if (e.FormattedValue.ToString() == "") { }
                            else if (Convert.ToInt16(e.FormattedValue) < 1 || (Convert.ToInt16(e.FormattedValue) > 31))
                            {
                                gridSeasonProfile.Rows[e.RowIndex].ErrorText = "Invalid";
                                e.Cancel = true;
                                InvalidData();
                                flgdataValid = false;
                                return;
                            }
                            else
                            {
                                flgdataValid = true;
                                gridSeasonProfile.Rows[e.RowIndex].ErrorText = "";
                                stsLblTOU.Text = "";
                            }
                            //added on 20 Aug 09
                            if (e.RowIndex != 3 && gridSeasonProfile[e.ColumnIndex, e.RowIndex + 1].Value != null && Convert.ToInt16(e.FormattedValue) >= Convert.ToInt16(gridSeasonProfile[e.ColumnIndex, e.RowIndex + 1].Value))
                            {
                                if (Convert.ToInt16(gridSeasonProfile[e.ColumnIndex + 1, e.RowIndex].Value) == Convert.ToInt16(gridSeasonProfile[e.ColumnIndex + 1, e.RowIndex + 1].Value))
                                {
                                    e.Cancel = true;
                                    InvalidData();
                                    flgdataValid = false;
                                    return;
                                }

                                else
                                {
                                    e.Cancel = false;
                                    flgdataValid = true;
                                }
                            }
                            else
                            {
                                e.Cancel = false;
                                flgdataValid = true;
                            }
                            //added on 20 Aug 09
                            if (e.RowIndex != 0 && e.FormattedValue.ToString() != "" && e.FormattedValue.ToString() != null && Convert.ToInt16(e.FormattedValue) <= Convert.ToInt16(gridSeasonProfile[e.ColumnIndex, e.RowIndex - 1].Value))
                            {
                                if (Convert.ToInt16(gridSeasonProfile[e.ColumnIndex + 1, e.RowIndex].Value) == Convert.ToInt16(gridSeasonProfile[e.ColumnIndex + 1, e.RowIndex - 1].Value))
                                {
                                    e.Cancel = true;
                                    InvalidData();
                                    flgdataValid = false;
                                    return;
                                }

                                else
                                {
                                    e.Cancel = false;
                                    flgdataValid = true;
                                }
                            }
                            else
                            {
                                e.Cancel = false;
                                flgdataValid = true;
                            }
                        }
                        else if (e.ColumnIndex == 1)
                        {
                            if (e.RowIndex == 0)
                            {
                                if (e.FormattedValue.ToString() != "01")
                                {
                                    e.Cancel = true;
                                    InvalidData();
                                    return;
                                }
                            }
                            if (Convert.ToInt16(gridSeasonProfile[e.ColumnIndex - 1, e.RowIndex].Value) > 29)
                            {
                                if (Convert.ToInt16(e.FormattedValue) == 2)
                                {
                                    gridSeasonProfile.Rows[e.RowIndex].ErrorText = "Invalid";
                                    e.Cancel = true;
                                    InvalidData();
                                    flgdataValid = false;
                                    return;
                                }
                            }
                            if (e.FormattedValue.ToString() == "")
                            {
                                //gridActivationDate.Rows[e.RowIndex].ErrorText = "Invalid";
                                //e.Cancel = true;
                                //InvalidData();
                                //flgdataValid = false;
                                //return;
                            }
                            else if (Convert.ToInt16(e.FormattedValue) < 1 || (Convert.ToInt16(e.FormattedValue) > 12))
                            {
                                gridSeasonProfile.Rows[e.RowIndex].ErrorText = "Invalid";
                                e.Cancel = true;
                                InvalidData();
                                flgdataValid = false;
                                return;
                            }
                            else
                            {
                                flgdataValid = true;
                                gridSeasonProfile.Rows[e.RowIndex].ErrorText = "";
                                stsLblTOU.Text = "";
                            }
                            //new additions
                            if (e.RowIndex != 0 && e.FormattedValue != null && e.FormattedValue.ToString() != "" && Convert.ToInt16(e.FormattedValue) == Convert.ToInt16(gridSeasonProfile[e.ColumnIndex, e.RowIndex - 1].Value))
                            {
                                if (Convert.ToInt16(gridSeasonProfile[e.ColumnIndex - 1, e.RowIndex].Value) <= Convert.ToInt16(gridSeasonProfile[e.ColumnIndex - 1, e.RowIndex - 1].Value))
                                {
                                    e.Cancel = true;
                                    InvalidData();
                                    flgdataValid = false;
                                    return;
                                }

                                else
                                {
                                    e.Cancel = false;
                                    flgdataValid = true;
                                }
                            }
                            else
                            {
                                e.Cancel = false;
                                flgdataValid = true;
                            }

                            //new additions
                            if (e.RowIndex != 3 && gridSeasonProfile[e.ColumnIndex, e.RowIndex + 1].Value != null && Convert.ToInt16(e.FormattedValue) == Convert.ToInt16(gridSeasonProfile[e.ColumnIndex, e.RowIndex + 1].Value))
                            {
                                if (Convert.ToInt16(gridSeasonProfile[e.ColumnIndex - 1, e.RowIndex].Value) >= Convert.ToInt16(gridSeasonProfile[e.ColumnIndex - 1, e.RowIndex + 1].Value))
                                {
                                    e.Cancel = true;
                                    InvalidData();
                                    flgdataValid = false;
                                    return;
                                }

                                else
                                {
                                    e.Cancel = false;
                                    flgdataValid = true;
                                }
                            }
                            else
                            {
                                e.Cancel = false;
                                flgdataValid = true;
                            }
                            //added on 20 Aug 09
                            if (e.RowIndex != 3 && gridSeasonProfile[e.ColumnIndex, e.RowIndex + 1].Value != null && Convert.ToInt16(e.FormattedValue) > Convert.ToInt16(gridSeasonProfile[e.ColumnIndex, e.RowIndex + 1].Value))
                            {
                                e.Cancel = true;
                                InvalidData();
                                flgdataValid = false;
                                return;
                            }
                            else
                            {
                                e.Cancel = false;
                                flgdataValid = true;
                            }
                            if (e.RowIndex != 3 && e.FormattedValue != null && e.FormattedValue.ToString() != "" && Convert.ToInt16(e.FormattedValue) < Convert.ToInt16(gridSeasonProfile[e.ColumnIndex, e.RowIndex - 1].Value))
                            {
                                e.Cancel = true;
                                InvalidData();
                                flgdataValid = false;
                                return;
                            }
                            else
                            {
                                e.Cancel = false;
                                flgdataValid = true;
                            }
                            if (e.FormattedValue != null && e.FormattedValue.ToString() != "" && Convert.ToInt16(e.FormattedValue) == 2)
                            {
                                if (Convert.ToInt16(gridSeasonProfile[e.ColumnIndex - 1, e.RowIndex].Value) == 29)
                                {
                                    e.Cancel = true;
                                    InvalidData();
                                    flgdataValid = false;
                                    return;
                                }
                            }
                        }
                    }
                    if (e.RowIndex != 0 && e.ColumnIndex == 0)//new additions
                    {

                        if (e.RowIndex != 0 && e.FormattedValue != null && e.FormattedValue.ToString() != "" && Convert.ToInt16(e.FormattedValue) <= Convert.ToInt16(gridSeasonProfile[e.ColumnIndex, e.RowIndex - 1].Value))
                        {
                            if (Convert.ToInt16(gridSeasonProfile[e.ColumnIndex + 1, e.RowIndex].Value) <= Convert.ToInt16(gridSeasonProfile[e.ColumnIndex + 1, e.RowIndex - 1].Value))
                            {
                                int count = e.RowIndex + 1;
                                while (count <= 3)
                                {
                                    gridWeekProfile[1, count].ReadOnly = true;
                                    count++;
                                }
                                flgdataValid = false;
                                return;
                            }
                            else
                            {
                                int count = e.RowIndex + 1;
                                while (count <= 3)
                                {
                                    gridWeekProfile[1, count].ReadOnly = false;
                                    count++;
                                }
                                flgdataValid = true;
                            }
                        }
                        else
                        {
                            flgdataValid = true;
                        }
                    }

                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gridTOUDay1_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            bool retval = validateGridCell(gridTOUDay1, sender, e);
        }

        private void gridTOUDay1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            GridCellClick(gridTOUDay1);
        }

        private void gridTOUDay2_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            bool retval = validateGridCell(gridTOUDay2, sender, e);
        }

        private void gridTOUDay2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            GridCellClick(gridTOUDay2);
        }

        private void gridTOUDay3_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            bool retval = validateGridCell(gridTOUDay3, sender, e);
        }

        private void gridTOUDay3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            GridCellClick(gridTOUDay3);
        }

        private void gridTOUDay4_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            bool retval = validateGridCell(gridTOUDay4, sender, e);
        }

        private void gridTOUDay4_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            GridCellClick(gridTOUDay4);
        }

        private string GetFileName()
        {
            try
            {
            string fileName = string.Empty;
            string value = System.DateTime.Now.Day.ToString() + System.DateTime.Now.Month.ToString() + System.DateTime.Now.Year.ToString() + System.DateTime.Now.Hour.ToString() + System.DateTime.Now.Minute.ToString();
            SaveFileDialog FileDialog = new SaveFileDialog();
            FileDialog.InitialDirectory = (@"C:\Configurations\");
            FileDialog.Filter = "TOU Files (*.tou)|*.tou";
            FileDialog.FileName = "IEC_E150_" + System.DateTime.Now.ToString("ddMMHHmmss");
            FileDialog.FilterIndex = 1;
            if (FileDialog.ShowDialog() == DialogResult.Cancel)
                fileName = "";
            else
                fileName = FileDialog.FileName;
            return fileName;
            }
            catch (Exception)
            {
                return "";

            }
        }

       
              
        private void ResetTOU()
        {
            try
            {
                int gridIndex = 0;
                int rIndex = 0;
                int cIndex = 0;
                 

                for (gridIndex = 0; gridIndex <= 3; gridIndex++)
                {
                    Grid = gridnames[gridIndex];
                    for (rIndex = 0; rIndex <= gridnames[0].Rows.Count-1; rIndex++)
                    {
                        for (cIndex = 1; cIndex <= 3; cIndex++)
                        {
                            Grid.Rows[rIndex].Cells[cIndex].Value = null;
                        }
                    }
                }
                for (rIndex = 0; rIndex <= 3; rIndex++)
                {
                    for (cIndex = 1; cIndex <= 7; cIndex++)
                    {
                        gridWeekProfile.Rows[rIndex].Cells[cIndex].Value = null;
                    }
                }
                for (rIndex = 0; rIndex <= 3; rIndex++)
                {
                    for (cIndex = 0; cIndex <= 1; cIndex++)
                    {
                        gridSeasonProfile.Rows[rIndex].Cells[cIndex+1].Value = null;
                    }
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }
         
        private void gridDayTables_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int rIndex = 0;
                int count = 0;
                int gCount = 0;
                int cIndex = 0;
               
                rIndex = gridWeekProfile.CurrentCell.RowIndex;
                if (rIndex != 0 && gridSeasonProfile.Rows[rIndex - 1].Cells[1].Value == null)
                {
                    count = 1;
                    //cIndex = rIndex + 1;
                    while (rIndex <= 3)
                    {
                        gridWeekProfile.Rows[rIndex].ReadOnly = true;
                        rIndex++;
                    }
                    flgdataValid = false;
                    return;
                }
                else
                {
                    count = 1;
                    cIndex = rIndex + 1;
                    while (cIndex <= 3)
                    {
                        gridWeekProfile.ReadOnly = false;
                        cIndex++;
                    }
                    flgdataValid = true;
                }

                rIndex = gridWeekProfile.CurrentCell.RowIndex;
                cIndex = gridWeekProfile.CurrentCell.ColumnIndex;
                if (cIndex != 0 && (gridWeekProfile.Rows[rIndex].Cells[cIndex - 1].Value == null))
                {
                    gridWeekProfile.Rows[rIndex].Cells[cIndex].Value = null;
                    gridWeekProfile.Rows[rIndex].Cells[cIndex].ReadOnly = true;
                    return;
                }
                else
                {
                    gridWeekProfile.Rows[rIndex].Cells[cIndex].ReadOnly = false;
                }
                 
                for (rIndex = 0; rIndex <= 3; rIndex++)
                {
                    if (gridWeekProfile.Rows[rIndex].Cells[1].Value != null && (gridWeekProfile.Rows[rIndex].Cells[7].Value == null))
                    {
                        for (gCount = 0; gCount <= 3; gCount++)
                        {
                            gridnames[gCount].ReadOnly = true;
                        }
                        gridSeasonProfile.ReadOnly = true;
                        flgdataValid = false;
                        return;
                    }
                    else
                    {

                        for (gCount = 0; gCount <= 3; gCount++)
                        {
                            gridnames[gCount].ReadOnly = false;
                        }
                        gridSeasonProfile.ReadOnly = false;
                    }
                }
                 

                for (count = 0; count <= 3; count++)
                {
                    for (rIndex = 0; rIndex <= 5; rIndex++)
                    {
                        if (gridnames[count].Rows[rIndex].Cells[1].Value != null && (gridnames[count].Rows[rIndex].Cells[2].Value == null || gridnames[count].Rows[rIndex].Cells[3].Value == null))
                        {
                            gridWeekProfile.ReadOnly = true;
                            return;
                        }
                        else
                        {
                            gridWeekProfile.ReadOnly = false;
                        }
                    }
                }
                int rcount = 0;
                int gIndex = 0;
                for (gIndex = 0; gIndex <= 3; gIndex++)
                {
                    for (rcount = 0; rcount <= 4; rcount++)
                    {
                        if ((gridnames[gIndex].Rows[rcount].Cells[2].Value != null) && (gridnames[gIndex].Rows[rcount].Cells[3].Value != null) && (gridnames[gIndex].Rows[rcount + 1].Cells[2].Value != null) && (gridnames[gIndex].Rows[rcount + 1].Cells[3].Value != null))
                        {
                            if ((gridnames[gIndex].Rows[rcount].Cells[2].Value.ToString() == gridnames[gIndex].Rows[rcount + 1].Cells[2].Value.ToString()) && (Convert.ToInt16(gridnames[gIndex].Rows[rcount].Cells[3].Value) >= Convert.ToInt16(gridnames[gIndex].Rows[rcount + 1].Cells[3].Value)))
                            {
                                while (rcount < 4)
                                {
                                    gridnames[gIndex].Rows[rcount + 2].ReadOnly = true;
                                    rcount++;
                                }
                                gridWeekProfile.ReadOnly = true;
                                gridSeasonProfile.ReadOnly = true;
                                flgdataValid = false;
                                return;
                            }
                        }
                    }
                }
                 
                rIndex = gridWeekProfile.CurrentCell.RowIndex;
                count = gridWeekProfile.CurrentCell.ColumnIndex;
                if (count >= 2)
                {
                    if (gridWeekProfile.Rows[rIndex].Cells[count].Value == null)
                    {
                        if (gridWeekProfile.Rows[rIndex].Cells[count - 1].Value == null)
                        {
                            gridWeekProfile.Rows[rIndex].Cells[count].ReadOnly = true;
                            gridSeasonProfile.Rows[rIndex].ReadOnly = true;
                        }
                        while (count < 7)
                        {
                            gridWeekProfile.Rows[rIndex].Cells[count + 1].ReadOnly = true;
                            count++;
                        }
                        flgdataValid = false;
                        return;
                    }
                    else
                    {
                        gridWeekProfile.Rows[rIndex].Cells[count].ReadOnly = false;
                        while (count < 7)
                        {
                            gridWeekProfile.Rows[rIndex].Cells[count + 1].ReadOnly = false;
                            count++;
                        }
                        flgdataValid = true;
                    }
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                gridWeekProfile.Columns[0].ReadOnly = true;
            }
        }

        private void gridActivationDate_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                //new additions
                int rIndex = 0;
                int count = 0;
                
                int gCount = 0;

                
                rIndex = gridSeasonProfile.CurrentCell.RowIndex;
                if (gridWeekProfile.Rows[rIndex].Cells[7].Value == null)
                {
                    gridSeasonProfile.ReadOnly = true;
                    return;
                }
                else
                {
                    gridSeasonProfile.ReadOnly = false;
                }

                rIndex = gridSeasonProfile.CurrentCell.RowIndex;
                if (gridSeasonProfile.Rows[rIndex].Cells[0].Value == null)
                {
                    gridSeasonProfile.Rows[rIndex].Cells[1].Value = null;
                    gridSeasonProfile.Rows[rIndex].Cells[1].ReadOnly = true;
                    return;
                }
                else
                {
                    gridSeasonProfile.Rows[rIndex].Cells[1].ReadOnly = false;
                }

                

                
                for (count = 0; count <= 3; count++)
                {
                    for (rIndex = 0; rIndex <= 5; rIndex++)
                    {
                        if (gridnames[count].Rows[rIndex].Cells[1].Value != null && (gridnames[count].Rows[rIndex].Cells[2].Value == null || gridnames[count].Rows[rIndex].Cells[3].Value == null))
                        {
                            gridSeasonProfile.ReadOnly  = true;
                            return;
                        }
                        else
                        {
                            gridSeasonProfile.ReadOnly = false;
                        }
                    }
                }

                //*****$$******
                for (rIndex = 0; rIndex <= 3; rIndex++)
                {
                    if (gridSeasonProfile.Rows[rIndex].Cells[0].Value != null && (gridSeasonProfile.Rows[rIndex].Cells[1].Value == null))
                    {
                        for (gCount = 0; gCount <= 3; gCount++)
                        {
                            gridnames[gCount].ReadOnly = true;
                        }
                        gridWeekProfile.ReadOnly = true;
                        flgdataValid = false;
                        return;
                    }
                    else
                    {

                        for (gCount = 0; gCount <= 3; gCount++)
                        {
                            gridnames[gCount].ReadOnly = false;
                        }
                        gridWeekProfile.ReadOnly = false;
                    }
                }
                //*****$$******
                rIndex = gridSeasonProfile.CurrentCell.RowIndex;
                {
                    if (rIndex != 0)
                    {

                       

                        if (gridSeasonProfile.Rows[0].Cells[0].Value == null && gridWeekProfile.Rows[0].Cells[1].Value == null)
                        {
                            for (rIndex = 1; rIndex <= gridSeasonProfile.RowCount - 1; rIndex++)
                            {
                                gridSeasonProfile.Rows[rIndex].ReadOnly = true;
                               
                            }
                            return;
                        }
                        if (gridSeasonProfile.Rows[rIndex - 1].Cells[0].Value == null)
                        {
                            count = 0;
                            while (count <= 1)
                            {
                                gridSeasonProfile.Rows[rIndex].Cells[count].ReadOnly = true;

                                count++;
                            }
                            flgdataValid = false;
                            return;
                        }            
                    }
                    if (gridWeekProfile.Rows[rIndex].Cells[1].Value != null)
                    {
                        if (gridWeekProfile.Rows[rIndex].Cells[7].Value == null)
                        {
                            gridSeasonProfile.Rows[rIndex].Cells[0].ReadOnly = true;
                            gridSeasonProfile.Rows[rIndex].Cells[1].ReadOnly = true;
                            flgdataValid = false;
                        }
                        else
                        {
                            gridSeasonProfile.Rows[rIndex].Cells[0].ReadOnly = false;
                            gridSeasonProfile.Rows[rIndex].Cells[1].ReadOnly = false;
                            flgdataValid = true;
                        }
                    }
                    if (gridWeekProfile.Rows[rIndex].Cells[7].Value != null)
                    {
                        if (gridSeasonProfile.Rows[rIndex].Cells[0].Value == null)
                        {
                            gridSeasonProfile.Rows[rIndex].Cells[1].ReadOnly = true;
                            flgdataValid = false;
                        }
                        else
                        {
                            gridSeasonProfile.Rows[rIndex].Cells[1].ReadOnly = false;
                            flgdataValid = true;
                        }
                    }
                    
                }
                
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            finally
            {
                gridSeasonProfile.Rows[0].Cells[0].ReadOnly = true;
                gridSeasonProfile.Rows[0].Cells[1].ReadOnly = true;
            }
        }
        
        private void frmTOUDisplay_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {

                string fileName = AppDomain.CurrentDomain.BaseDirectory + Utilities.StaticConstants_1Phase.ObjectFile_tempTOU_1P_IEC;               
                FileStream file1 = new FileStream(fileName, FileMode.Create);
                StreamWriter wr1 = new StreamWriter(file1);
                string fileContent = GetFileDataFromGrid();               

                wr1.Write(fileContent);
                wr1.Close();
                file1.Close();
            }
            
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);

            }
        }

        private void frmTOUDisplay_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                int gIndex = 0;
                int index = 1;
                int count = 0;
                for (gIndex = 0; gIndex <= 3; gIndex++)
                {
                    index = 0;
                    Grid = gridnames[gIndex];
                    while (index != 6)
                    {
                        if (Grid.Rows[index].Cells[1].Value != null)
                        {
                            if (Grid.Rows[index].Cells[2].Value == null || Grid.Rows[index].Cells[3].Value == null)
                            {
                                MessageBox.Show("Please complete the Day Profile before exit!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                e.Cancel = true;
                                return;
                            }
                            
                        }
                        index++;
                    }
                }
                count = 1;
                index = 0;
                while (index != 3)
                {
                    if (gridWeekProfile.Rows[index].Cells[1].Value != null)
                    {
                        count = 0;
                        while (count <= 7)
                        {
                            if (gridWeekProfile.Rows[index].Cells[count].Value == null)
                            {
                                MessageBox.Show("Please complete the Week Profile before exit!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                e.Cancel = true;
                                return;
                            }
                            count++;
                        }
                    }
                    index++;
                }

                index = 0;
                while (index != 3)
                {
                    if (gridSeasonProfile.Rows[index].Cells[1].Value != null)
                    {
                        if (gridSeasonProfile.Rows[index].Cells[2].Value == null)
                        {
                            MessageBox.Show("Please complete the Season Profile before exit!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            e.Cancel = true;
                            return;
                        }
                    }
                    index++;
                }
                index = 0;
                while (index != 3)
                {
                    if (gridWeekProfile.Rows[index].Cells[7].Value != null)
                    {
                        if (gridSeasonProfile.Rows[index].Cells[0].Value == null)
                        {
                            MessageBox.Show("Please enter the activation date for the year slot before you exit!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            e.Cancel = true;
                            return;
                        }
                    }
                    index++;
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }
               
        private bool InitScreen()
        {
            try
            {
                for (int gridCount = 0; gridCount <= gridnames.GetUpperBound(0); gridCount++)
                {
                    gridnames[gridCount].Rows.Clear();
                    gridnames[gridCount].Refresh();
                }
                gridSeasonProfile.Rows.Clear();
                gridSeasonProfile.Refresh();
                gridWeekProfile.Refresh();
                gridWeekProfile.Rows.Clear();
                INITGridStruct();
                return true;
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void INITGridStruct()
        { 
            //if (gridTOUDay1.Rows.Count == 0 && gridDayTables.RowCount == 0)
            //{
                GetDayProfilecolumns();
                GetWeekProfileColumns();
                GetSeasonProfileColumns();
           // }
             
        }
        
        private void GetDayProfilecolumns()
        {
            try
            {
                DataGridView[] gridnames = { gridTOUDay1, gridTOUDay2, gridTOUDay3, gridTOUDay4 };
                int count = 0;

                for (count = 0; count <= gridnames.GetUpperBound(0); count++)
                {
                    DataGridViewComboBoxColumn gridcombo = new DataGridViewComboBoxColumn();
                    gridcombo.Width = 35;
                    gridcombo.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                    gridcombo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    gridcombo.Name = "colZone";
                    gridcombo.HeaderText = "Zone";
                    gridcombo.Items.Add("1");
                    gridcombo.Items.Add("2");
                    gridcombo.Items.Add("3");
                    gridcombo.Items.Add("4");
                    gridcombo.Items.Add("5");
                    gridcombo.Items.Add("6");
                    if (rdRate8.Checked || rdRate6Tariff10.Checked)
                    {
                        gridcombo.Items.Add("7");
                        gridcombo.Items.Add("8");
                        gridcombo.Items.Add("9");
                        gridcombo.Items.Add("10");
                    }
                    

                    DataGridViewComboBoxColumn gridcombo1 = new DataGridViewComboBoxColumn();
                    gridcombo1.Width = 39;
                    gridcombo1.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                    gridcombo1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    gridcombo1.Name = "colTariff";
                    gridcombo1.HeaderText = "Tariff";
                    gridcombo1.Items.Add("T1");
                    gridcombo1.Items.Add("T2");
                    gridcombo1.Items.Add("T3");
                    gridcombo1.Items.Add("T4");
                    gridcombo1.Items.Add("T5");
                    gridcombo1.Items.Add("T6");
                    if (rdRate8.Checked)
                    {
                        gridcombo1.Items.Add("T7");
                        gridcombo1.Items.Add("T8");
                    }


                    DataGridViewComboBoxColumn gridcombo2 = new DataGridViewComboBoxColumn();
                    gridcombo2.Width = 39;
                    gridcombo2.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                    gridcombo2.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    gridcombo2.Name = "colStartHour";
                    gridcombo2.HeaderText = "Start Hour";
                    int index = 0;
                    for (index = 0; index <= 23; index++)
                    {
                         gridcombo2.Items.Add(index.ToString("d2")); 
                    }

                    DataGridViewComboBoxColumn gridcombo3 = new DataGridViewComboBoxColumn();
                    gridcombo3.Width = 39;
                    gridcombo3.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                    gridcombo3.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    gridcombo3.Name = "colStartMin";
                    gridcombo3.HeaderText = "Start Min";

                    for (index = 0; index <= 45; index += 15)
                    {
                        if (index < 10) { gridcombo3.Items.Add("0" + index.ToString()); }
                        else { gridcombo3.Items.Add(index.ToString()); }
                    }

                    DataGridView GridName = new DataGridView();

                    GridName = gridnames[count];
                    GridName.ColumnCount = 0;
                    GridName.RowHeadersVisible = false;
                    GridName.Columns.Add(gridcombo);
                    GridName.Columns.Add(gridcombo1);
                    GridName.Columns.Add(gridcombo2);
                    GridName.Columns.Add(gridcombo3);

                    if(rdRate8.Checked  || rdRate6Tariff10.Checked) GridName.RowCount = 10;
                    else GridName.RowCount = 6;

                    for (index = 0; index < GridName.RowCount; index++)
                    {
                        GridName.Rows[index].Cells[0].Value = (index + 1).ToString();
                       
                    }
                    GridName.Columns[0].ReadOnly = true;
                    GridName.Rows[0].Cells[2].ReadOnly = true;
                    GridName.Rows[0].Cells[3].ReadOnly = true;
                    GridName.Rows[0].Cells[1].Value = "T1";
                    GridName.Rows[0].Cells[2].Value = "00";
                    GridName.Rows[0].Cells[3].Value = "00";
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GetWeekProfileColumns()
        {
            try
            {
                gridWeekProfile.DataSource = null;
                gridWeekProfile.RowCount = 0;
                gridWeekProfile.ColumnCount = 0;

                DataGridViewComboBoxColumn gridcombo = new DataGridViewComboBoxColumn();
                gridcombo.Width = 37;
                gridcombo.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo.Name = "colZone";
                gridcombo.HeaderText = "Zone";
                gridcombo.Items.Add("1");
                gridcombo.Items.Add("2");
                gridcombo.Items.Add("3");
                gridcombo.Items.Add("4");

                gridWeekProfile.RowHeadersVisible = false;

                gridWeekProfile.Columns.Add(gridcombo);

                DataGridViewComboBoxColumn gridcombo1 = new DataGridViewComboBoxColumn();
                gridcombo1.Width = 37;
                gridcombo1.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo1.Name = "colMon";
                gridcombo1.HeaderText = "Mon";
                gridcombo1.Items.Add("1");
                gridcombo1.Items.Add("2");
                gridcombo1.Items.Add("3");
                gridcombo1.Items.Add("4");


                gridWeekProfile.Columns.Add(gridcombo1);

                DataGridViewComboBoxColumn gridcombo2 = new DataGridViewComboBoxColumn();
                gridcombo2.Width = 37;
                gridcombo2.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo2.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo2.Name = "colTue";
                gridcombo2.HeaderText = "Tue";
                gridcombo2.Items.Add("1");
                gridcombo2.Items.Add("2");
                gridcombo2.Items.Add("3");
                gridcombo2.Items.Add("4");


                gridWeekProfile.Columns.Add(gridcombo2);

                DataGridViewComboBoxColumn gridcombo3 = new DataGridViewComboBoxColumn();
                gridcombo3.Width = 37;
                gridcombo3.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo3.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo3.Name = "colWed";
                gridcombo3.HeaderText = "Wed";
                gridcombo3.Items.Add("1");
                gridcombo3.Items.Add("2");
                gridcombo3.Items.Add("3");
                gridcombo3.Items.Add("4");


                gridWeekProfile.Columns.Add(gridcombo3);

                DataGridViewComboBoxColumn gridcombo4 = new DataGridViewComboBoxColumn();
                gridcombo4.Width = 37;
                gridcombo4.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo4.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo4.Name = "colThu";
                gridcombo4.HeaderText = "Thu";
                gridcombo4.Items.Add("1");
                gridcombo4.Items.Add("2");
                gridcombo4.Items.Add("3");
                gridcombo4.Items.Add("4");


                gridWeekProfile.Columns.Add(gridcombo4);

                DataGridViewComboBoxColumn gridcombo5 = new DataGridViewComboBoxColumn();
                gridcombo5.Width = 37;
                gridcombo5.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo5.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo5.Name = "colFri";
                gridcombo5.HeaderText = "Fri";
                gridcombo5.Items.Add("1");
                gridcombo5.Items.Add("2");
                gridcombo5.Items.Add("3");
                gridcombo5.Items.Add("4");


                gridWeekProfile.Columns.Add(gridcombo5);

                DataGridViewComboBoxColumn gridcombo6 = new DataGridViewComboBoxColumn();
                gridcombo6.Width = 37;
                gridcombo6.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo6.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo6.Name = "colSat";
                gridcombo6.HeaderText = "Sat";
                gridcombo6.Items.Add("1");
                gridcombo6.Items.Add("2");
                gridcombo6.Items.Add("3");
                gridcombo6.Items.Add("4");


                gridWeekProfile.Columns.Add(gridcombo6);

                DataGridViewComboBoxColumn gridcombo7 = new DataGridViewComboBoxColumn();
                gridcombo7.Width = 37;
                gridcombo7.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo7.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo7.Name = "colSun";
                gridcombo7.HeaderText = "Sun";
                gridcombo7.Items.Add("1");
                gridcombo7.Items.Add("2");
                gridcombo7.Items.Add("3");
                gridcombo7.Items.Add("4");


                gridWeekProfile.Columns.Add(gridcombo7);



                gridWeekProfile.RowCount = 4;
                int index = 0;
                for (index = 0; index <= 3; index++)
                {
                    gridWeekProfile.Rows[index].Cells["colZone"].Value = (index + 1).ToString();
                }
                gridWeekProfile.Columns["colZone"].ReadOnly = true;
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void GetSeasonProfileColumns()
        {
            try
            {
                gridSeasonProfile.DataSource = null;
                gridSeasonProfile.RowCount = 0;
                gridSeasonProfile.ColumnCount = 0;
                                
                //----------------------------Season Column----------------------------------
                DataGridViewComboBoxColumn gridcomboseason = new DataGridViewComboBoxColumn();
                gridcomboseason.Width = 57;
                gridcomboseason.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcomboseason.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcomboseason.Name = "colSeason";
                gridcomboseason.HeaderText = "Season";
                gridcomboseason.Items.Add("1");
                gridcomboseason.Items.Add("2");
                gridcomboseason.Items.Add("3");
                gridcomboseason.Items.Add("4");

                gridSeasonProfile.Columns.Add(gridcomboseason);
                //----------------------------Day Column----------------------------------
               
                DataGridViewComboBoxColumn gridcombo = new DataGridViewComboBoxColumn();
                gridcombo.Width = 57;
                gridcombo.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo.Name = "colDay";
                gridcombo.HeaderText = "Day";
                int index = 0;
                for (index = 0; index <= 31; index++)
                {
                    if (index < 10) { gridcombo.Items.Add("0" + index.ToString()); }
                    else { gridcombo.Items.Add(index.ToString()); }
                }
                gridSeasonProfile.RowHeadersVisible = false;
                gridSeasonProfile.Columns.Add(gridcombo);
                //----------------------------------Month Column----------------------------------
                DataGridViewComboBoxColumn gridcombo1 = new DataGridViewComboBoxColumn();
                gridcombo1.Width = 57;
                gridcombo1.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo1.Name = "colMonth";
                gridcombo1.HeaderText = "Month";
                for (index = 0; index <= 12; index++)
                {
                    if (index < 10) { gridcombo1.Items.Add("0" + index.ToString()); }
                    else { gridcombo1.Items.Add(index.ToString()); }
                }

                gridSeasonProfile.Columns.Add(gridcombo1);
                gridSeasonProfile.RowCount = 4;
               
               
                for (index = 0; index <= 3; index++)
                {
                    gridSeasonProfile.Rows[index].Cells["colSeason"].Value = (index + 1).ToString();
                }
                gridSeasonProfile.Rows[0].Cells["colDay"].Value = "01";
                gridSeasonProfile.Rows[0].Cells["colMonth"].Value = "01";
                gridSeasonProfile.Columns["colSeason"].ReadOnly = true;
                gridSeasonProfile.Rows[0].Cells["colDay"].ReadOnly = true;
                gridSeasonProfile.Rows[0].Cells["colMonth"].ReadOnly = true;
                

                gridSeasonProfile.RowHeadersVisible = false;

            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
               
        private List<string> CreateTOUCommands()
        {
            try
            {
                List<string> touCommands = new List<string>();                        
                string Command = "";
                int tableCount = 0;
                int rateCount = 0;
                int weekProfileCount = 0;
                for (tableCount = 0; tableCount < 4; tableCount++)
                {
                    for (rateCount = 0; rateCount < gridTOUDay1.Rows.Count; rateCount++)
                    {
                        Command = GetValue(tableCount, rateCount);
                         touCommands.Add(Command); 
                    }
                }

                for (weekProfileCount = 0; weekProfileCount < 4; weekProfileCount++)
                {
                    
                    Command = GetAssignDaysVal(weekProfileCount);
                    touCommands.Add(Command);                                                  
                }
                return touCommands;
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private string GetFileDataFromGrid()
        {
            string fileContent = "";
            int index = 0;
            string strTempFile = "";
            List<string> touCommandDataBytes = new List<string>();
            touCommandDataBytes = CreateTOUCommands();            
            for (int count = 0; count < touCommandDataBytes.Count; count++)
            {
                string datapckt = touCommandDataBytes[count];
                datapckt = datapckt.Replace(".", "");
                strTempFile = "";
                for (index = 0; index <= datapckt.Length - 2; index += 2)
                {
                    int i = Convert.ToInt32(datapckt.Substring(index, 2), 16);
                    strTempFile += Convert.ToChar(i).ToString();
                }
                fileContent += "(" + strTempFile + ")";
            }
            return Utilities.StaticConstants_1Phase.ObjectFile_FileTag_1P_IEC + fileContent;
        }

        private void rdRate6_CheckedChanged(object sender, EventArgs e)
        {
            INITGridStruct(); 
        }

        private void rdRate8_CheckedChanged(object sender, EventArgs e)
        {
            INITGridStruct(); 
        }

        private void rdRate6Tariff10_CheckedChanged(object sender, EventArgs e)
        {
            INITGridStruct();
        }
        private void lblAutoFill_Click(object sender, EventArgs e)
        { 
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            objLI.DisplayStatusMsg("", false);
            if (gridnames[0].Rows[0].Cells["colTariff"].Value == null)
            {
                MessageBox.Show("First TOU table can not be left blank.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
            for (int Dayprofilecount = 1; Dayprofilecount < 4; Dayprofilecount++)
            {
                for (int gridCount = 0; gridCount <= 5; gridCount++)
                {
                    if (gridCount + Dayprofilecount >= 4) continue;
                    for (int rowCount = 0; rowCount < gridnames[gridCount].Rows.Count; rowCount++)
                    {
                       
                        gridnames[gridCount + Dayprofilecount].Rows[rowCount].Cells["colTariff"].Value = gridnames[gridCount].Rows[rowCount].Cells["colTariff"].Value;
                        gridnames[gridCount + Dayprofilecount].Rows[rowCount].Cells["colStartHour"].Value = gridnames[gridCount].Rows[rowCount].Cells["colStartHour"].Value;
                        gridnames[gridCount + Dayprofilecount].Rows[rowCount].Cells["colStartMin"].Value = gridnames[gridCount].Rows[rowCount].Cells["colStartMin"].Value;
                    }
                }
            }

            
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            objLI.DisplayStatusMsg("TOU Tables Auto Filled Successfully !", false);
         
        }

       
      
    }
}