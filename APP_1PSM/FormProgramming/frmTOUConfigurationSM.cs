using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Utilities;
using System.Threading;
using System.IO;
using ApplicationInterface;
using System.Text.RegularExpressions;
namespace APP_1Phase
{
    public partial class frmTOUConfigurationSM : Form
    {
        LayerInterface objLI = new LayerInterface();
        AppSettings objappSettings = new AppSettings();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        DataGridView[] gridnames;
        string[] touCommands;
        DataGridView Grid = new DataGridView();
        public string respTOURead;
        string opentouFilePath = "";
        byte[] HDLCCommand = new byte[200];
        
        int yearstart = 2010;
        int yearEnd = 2014;
        bool isDefaultClose = true;
        string defaultFileName = "";
        public frmTOUConfigurationSM(string ipfilePath,string defFileName)
        {
            InitializeComponent();
            respTOURead = "";
            gridnames = new DataGridView[] { gridTOUDay1, gridTOUDay2, gridTOUDay3, gridTOUDay4};
            touCommands = new string[30];
            opentouFilePath = ipfilePath;
            defaultFileName = defFileName;
        }

        private void frmTOUConfiguration_Load(object sender, EventArgs e)
        {
            try
            {
                chkTOUAll.Checked = false;
                 INITGridStruct();
                 if (opentouFilePath == "") opentouFilePath = Application.StartupPath + @"\" + defaultFileName + ".tou";
                if (opentouFilePath != "NEW")
                {
                    if (!DisplayFillConfigData(opentouFilePath)) return;
                }
               // if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH) 
                { gridsplday.Enabled = false; chkSpecialDay.Checked = false; lblSpacialDayProfile.Visible = false; gridsplday.Visible = false; chkSpecialDay.Enabled = false; }
            }
            catch (Exception)
            {
                INITGridStruct();
            }
        }

        private void INITGridStruct()
        {
            INITActivationDate();
            if (gridTOUDay1.Rows.Count == 0 && gridWeekProfile.RowCount == 0)
            {
                GetDayTablecolumns();
                GetWeekTableColumns();
                GetSessionTableColumns();
                GetSpecialDayTableColumns();
            }
        }

        private void INITActivationDate()
        {
            cmbDay.Items.Clear();
            cmbMonth.Items.Clear();
            cmbYear.Items.Clear();
            int MonthandDaysStart = 1;
            yearstart = Convert.ToInt16(String.Format("{0:yyyy}", DateTime.Now)) - 4;
            yearEnd = Convert.ToInt16(String.Format("{0:yyyy}", DateTime.Now)) + 10;
            while (yearstart <= yearEnd) cmbYear.Items.Add((yearstart++).ToString("0000"));
            while (MonthandDaysStart <= 12) cmbMonth.Items.Add((MonthandDaysStart++).ToString("00"));
            MonthandDaysStart = 1;
            while (MonthandDaysStart <= 31) cmbDay.Items.Add((MonthandDaysStart++).ToString("00"));
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void chkTOUAll_CheckedChanged(object sender, EventArgs e)
        {
            bool ischecked = false;
            if (chkTOUAll.Checked) ischecked = true;
            chkDay.Checked = ischecked;
            chkWeek.Checked = ischecked;
            chkSeason.Checked = ischecked;
            chkSpecialDay.Checked = ischecked;
            if (rdActive.Checked) { chkAct.Checked = false; chkAct.Enabled = false; }
            else { chkAct.Checked = ischecked; chkAct.Enabled = true; }
            //if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH) 
            { gridsplday.Enabled = false; gridsplday.Visible = false; chkSpecialDay.Checked = false; chkSpecialDay.Enabled = false; }
        }
 

        private void chkAct_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAct.Checked) { panelActivationDate.Enabled = true; }
            else panelActivationDate.Enabled = false;
        }

        private void lblReset_Click(object sender, EventArgs e)
        {

            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                int timeInterval = 15;
                const int totalTariffCount = 8;
                 
                int totalDays = gridnames.Length;

                for (int gridCount = 0; gridCount <= gridnames.GetUpperBound(0); gridCount++)
                {
                    if (rdActive.Checked) timeInterval =15;
                    else timeInterval = 30;

                    for (int rowCount = 0; rowCount < gridnames[gridCount].Rows.Count; rowCount++)
                    {

                        switch (rowCount % totalTariffCount)
                        {
                            case 0:
                                gridnames[gridCount].Rows[rowCount].Cells["colTariff"].Value = "T1";
                                break;
                            case 1:
                                gridnames[gridCount].Rows[rowCount].Cells["colTariff"].Value = "T2";
                                break;
                            case 2:
                                gridnames[gridCount].Rows[rowCount].Cells["colTariff"].Value = "T3";
                                break;
                            case 3:
                                gridnames[gridCount].Rows[rowCount].Cells["colTariff"].Value = "T4";
                                break;
                            case 4:
                                gridnames[gridCount].Rows[rowCount].Cells["colTariff"].Value = "T5";
                                break;
                            case 5:
                                gridnames[gridCount].Rows[rowCount].Cells["colTariff"].Value = "T6";
                                break;
                            case 6:
                                gridnames[gridCount].Rows[rowCount].Cells["colTariff"].Value = "T7";
                                break;
                            case 7:
                                gridnames[gridCount].Rows[rowCount].Cells["colTariff"].Value = "T8";
                                break;
                            default:
                                gridnames[gridCount].Rows[rowCount].Cells["colTariff"].Value = null;
                                break;
                        }

                        gridnames[gridCount].Rows[rowCount].Cells["colStartHour"].Value = rowCount.ToString("d2");
                        if (rowCount == 0) gridnames[gridCount].Rows[rowCount].Cells["colStartMin"].Value = rowCount.ToString("d2");
                        else gridnames[gridCount].Rows[rowCount].Cells["colStartMin"].Value = timeInterval.ToString("d2");

                    }
                }

                for (int weekcmt = 0; weekcmt < 4; weekcmt++)
                {
                    int tabcount = 1;
                    for (int dayCount = 0; dayCount < 7; dayCount++)
                    {
                        if (tabcount > gridnames.Length) tabcount = 1;
                        gridWeekProfile.Rows[weekcmt].Cells[dayCount + 1].Value = (tabcount++).ToString("d1");
                    }                    
                     
                }



                for (int season = 0; season < 4; season++)
                {
                    gridSeasonProfile.Rows[season].Cells["colMonth"].Value = (season + 1).ToString("d2");
                    gridSeasonProfile.Rows[season].Cells["colDay"].Value = (season + 1).ToString("d2");
                    gridSeasonProfile.Rows[season].Cells["colSeason"].Value = (season + 1).ToString("d1");
                    gridSeasonProfile.Rows[season].Cells["colweekID"].Value = (season + 1).ToString("d1");
                }
                int defaultval = 1;
                int dayCnt = 1;
                for (int spdaycnt = 0; spdaycnt < 20; spdaycnt++)
                {
                    if (defaultval > 12) defaultval = 1;
                    if (dayCnt > gridnames.Length) dayCnt = 1;
                    gridsplday.Rows[spdaycnt].Cells[0].Value = (spdaycnt + 1).ToString("0");
                    gridsplday.Rows[spdaycnt].Cells[1].Value = (defaultval++).ToString("0");
                    gridsplday.Rows[spdaycnt].Cells[2].Value = (spdaycnt + 1).ToString("0");
                    gridsplday.Rows[spdaycnt].Cells[3].Value = (dayCnt++).ToString("0");

                }
                cmbDay.Text = String.Format("{0:dd}", DateTime.Now.AddDays(1));
                cmbMonth.Text = String.Format("{0:MM}", DateTime.Now);
                cmbYear.Text = String.Format("{0:yyyy}", DateTime.Now);     
              
                objLI.DisplayStatusMsg("TOU Screen Resets Successfully !", false);
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
         
        }

        private void lblRead_Click(object sender, EventArgs e)
        {
             
            try
            {
                 
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);    
                //if (rdActive.Checked) this.tabActiveTOU.SelectedTab = tabPageActive;
                //else this.tabActiveTOU.SelectedTab = tabPageFuture; 
              
                if (!rdActive.Checked && !rdFuture.Checked)
                {
                    MessageBox.Show("Select Active or Future TOU Read!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
               
                if (!chkDay.Checked && !chkWeek.Checked && !chkSeason.Checked && !chkAct.Checked && !chkSpecialDay.Checked)
                {
                    MessageBox.Show("Select Atleast one Profile !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                
                
                ClearTOUDataGrids();
                
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;

                this.Cursor = Cursors.WaitCursor;


                if (rdActive.Checked) ReadTOUConfiguration(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_ActiveSeason, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_ActiveWeek, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_ActiveDays, "Reading Active TOU");
                else ReadTOUConfiguration(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureSeason, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureWeek, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureDays, "Reading Future TOU");
               
            }
            catch (Exception ex)
            {
                 
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();                
                this.Cursor = Cursors.Default;
            }            
 
        
        }

        private void ReadTOUConfiguration(byte seasonProfileAttribute, byte weekProfileAttribute, byte dayProfileAttribute, string msgTouType)
        {
            
            TextBox[] lstboxobject = new TextBox[] { };
            //----------------------Reading Day's Profile------------------------------------            
            if (chkDay.Checked)
            {               
                objLI.DisplayStatusMsg(msgTouType + "- Day's Profile...", false);
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS, lstboxobject, "0", 1M, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationClassID, dayProfileAttribute, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) { return; }
                FillDayProfileParameters(GlobalObjects.objCOSEMLIB.BlockBuffer, dayProfileAttribute);
            }
           
            //----------------------Reading Week Profile-------------------------------------
           
            if (chkWeek.Checked)
            {
                objLI.DisplayStatusMsg(msgTouType + "- Week Profile...", false);
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS, lstboxobject, "0", 1M, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationClassID, weekProfileAttribute, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) { return; }
                FillWeekProfileParameters(GlobalObjects.objCOSEMLIB.BlockBuffer);
            }
          
            //----------------------Reading Seassion Profile--------------------------------                   
            
            if (chkSeason.Checked)
            {
                objLI.DisplayStatusMsg(msgTouType + "- Seassion Profile...", false);
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS, lstboxobject, "0", 1M, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationClassID, seasonProfileAttribute, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) { return; }
                FillSeasonProfileParameters(GlobalObjects.objCOSEMLIB.BlockBuffer);
            }
            //----------------------Reading Seassion Profile--------------------------------                   

            if (chkSpecialDay.Checked)
            {
                objLI.DisplayStatusMsg(msgTouType + "- Special Day's Profile...", false);
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfiguration_SpecialDaysOBIS, lstboxobject, "0", 1M, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfiguration_SpecialDaysClassID, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfiguration_SpecialDaysValueAttribute, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) { return; }
                FillSpecialDaysProfileParameters(GlobalObjects.objCOSEMLIB.BlockBuffer);
            }
            
            //----------------------Reading Future Activation Date---------------------------           
            
            if (chkAct.Checked)
            {
                objLI.DisplayStatusMsg(msgTouType + "- Future Activation Date...", false);
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS, lstboxobject, "0", 1M, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationClassID, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureActivationDate, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) { return; }
                FillTOUActivationDate(GlobalObjects.objSerialComm.ReceiveBuffer, 0x14);
            }           
            objLI.DisplayStatusMsg("Reading TOU Successfully!", false);
       }

        private void ClearTOUDataGrids()
        {

            

            if (chkDay.Checked)
            {
                for (int gridCount = 0; gridCount <= gridnames.GetUpperBound(0); gridCount++)
                {
                    for (int rowCount = 0; rowCount < gridnames[1].RowCount; rowCount++)
                    {
                        gridnames[gridCount].Rows[rowCount].Cells["colTariff"].Value = null;
                        gridnames[gridCount].Rows[rowCount].Cells["colStartHour"].Value = null;
                        gridnames[gridCount].Rows[rowCount].Cells["colStartMin"].Value = null;
                    }
                }
            }

            if (chkWeek.Checked)
            {
                for (int rowCount = 0; rowCount < gridWeekProfile.RowCount; rowCount++)
                {
                    for (int colCount = 1; colCount < gridWeekProfile.ColumnCount; colCount++)
                    {
                        gridWeekProfile.Rows[rowCount].Cells[colCount].Value = null;
                    }
                }
            }
            if (chkSeason.Checked)
            {
                for (int rowCount = 0; rowCount < gridSeasonProfile.RowCount; rowCount++)
                {

                    gridSeasonProfile.Rows[rowCount].Cells["colMonth"].Value = null;
                    gridSeasonProfile.Rows[rowCount].Cells["colDay"].Value = null;
                    //gridSeasonProfile.Rows[rowCount].Cells["colSeason"].Value = null;
                    gridSeasonProfile.Rows[rowCount].Cells["colweekID"].Value = null;
                }
            }
            if (chkSpecialDay.Checked)
            {
                for (int rowCount = 0; rowCount < gridsplday.RowCount; rowCount++)
                {

                   // gridsplday.Rows[rowCount].Cells[0].Value = null;
                    gridsplday.Rows[rowCount].Cells[1].Value = null;
                    gridsplday.Rows[rowCount].Cells[2].Value = null;
                    gridsplday.Rows[rowCount].Cells[3].Value = null;
                }
            }

        }
        private void FillSeasonProfileParameters(byte[] buffer)
        {
            int nIndex = 2;           
                      
            for (byte i = 1; i < 5; i++)
            {
            
                nIndex+=4;
                //if (buffer[nIndex] > 4 || buffer[nIndex] <= 0) gridSeasonProfile.Rows[i - 1].Cells["colSeason"].Value = null;
                //else gridSeasonProfile.Rows[i - 1].Cells["colSeason"].Value = buffer[nIndex].ToString("d1");
                nIndex += 5;
                if (buffer[nIndex] > 12 || buffer[nIndex] <= 0) gridSeasonProfile.Rows[i - 1].Cells["colMonth"].Value = null;
                else gridSeasonProfile.Rows[i - 1].Cells["colMonth"].Value = buffer[nIndex].ToString("d2");
                nIndex++;
                if (buffer[nIndex] > 31 || buffer[nIndex] <= 0) gridSeasonProfile.Rows[i - 1].Cells["colDay"].Value = null;
                else gridSeasonProfile.Rows[i - 1].Cells["colDay"].Value = buffer[nIndex].ToString("d2");
                nIndex += 11;
                if (buffer[nIndex] > 4 || buffer[nIndex] <= 0) gridSeasonProfile.Rows[i - 1].Cells["colweekID"].Value = null;
                else gridSeasonProfile.Rows[i - 1].Cells["colweekID"].Value = buffer[nIndex].ToString("d1");
                nIndex++;
            }
        }

        private void FillSpecialDaysProfileParameters(byte[] buffer)
        {
            int nIndex = 2;
            int MaxArrayLen = Convert.ToInt16(buffer[1]);
            if (buffer.Length < MaxArrayLen) return;
            for (byte i = 1; i <= MaxArrayLen; i++)
            {
                 nIndex += 3;  
                 int dayIndex = 0;

                dayIndex = (dayIndex | (int)buffer[nIndex++]) << 8;
                dayIndex = (dayIndex | (int)buffer[nIndex++]);
                if (buffer[nIndex] > 20|| buffer[nIndex] <= 0) gridsplday.Rows[i - 1].Cells[0].Value = dayIndex.ToString();
                gridsplday.Rows[i - 1].Cells[0].Value = i.ToString();
                nIndex += 4;  

                if (buffer[nIndex] > 12 || buffer[nIndex] <= 0) gridsplday.Rows[i - 1].Cells[1].Value = null;
                else gridsplday.Rows[i - 1].Cells[1].Value = buffer[nIndex].ToString("0");
                nIndex++;
                if (buffer[nIndex] > 31 || buffer[nIndex] <= 0) gridsplday.Rows[i - 1].Cells[2].Value = null;
                else gridsplday.Rows[i - 1].Cells[2].Value = buffer[nIndex].ToString("0");
                nIndex+=3;
                if (buffer[nIndex] > gridnames.Length || buffer[nIndex] <= 0) gridsplday.Rows[i - 1].Cells[2].Value = null;
                else gridsplday.Rows[i - 1].Cells[3].Value = buffer[nIndex].ToString("0");
                nIndex ++;

            }
        }

        private void FillWeekProfileParameters(byte[] buffer)
        {
            try
            {
                int nIndex = 2;
                for (byte i = 1; i <= gridnames.Length; i++)
                {
                    nIndex+=5;          //Number of Week profile 
                    for (byte j = 1; j < gridWeekProfile.ColumnCount; j++)
                    {
                        nIndex++;
                        if (buffer[nIndex] >= 0x01 && buffer[nIndex] <= gridnames.Length) gridWeekProfile.Rows[i - 1].Cells[j].Value = buffer[nIndex].ToString();
                        else gridWeekProfile.Rows[i - 1].Cells[j].Value = null;
                        nIndex++;                        
                    }
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FillDayProfileParameters(byte[] buffer, byte dayProfileAttribute)
        {
            try
            {

                int nIndex = 2;  //Number of day Profile 
                byte dayTable = 1;
                for (byte i = dayTable; i < 25; i++)
                {
                    nIndex += 2;
                    nIndex += 2;         //Day Id 
                    nIndex += 2;        //Array Of 10

                    for (byte j = 1; j <= 10; j++)
                    {
                        nIndex += 4;
                         

                        if (buffer[nIndex] > 23 || buffer[nIndex] < 0) gridnames[i - 1].Rows[j - 1].Cells["colStartHour"].Value = null;
                        else gridnames[i - 1].Rows[j - 1].Cells["colStartHour"].Value = buffer[nIndex].ToString("d2");   //   Slot Start Hour
                        nIndex++;
                        if (buffer[nIndex] != 00 && buffer[nIndex] != 15 && buffer[nIndex] != 30 && buffer[nIndex] != 45) gridnames[i - 1].Rows[j - 1].Cells["colStartMin"].Value = null;
                        else gridnames[i - 1].Rows[j - 1].Cells["colStartMin"].Value = buffer[nIndex].ToString("d2");   //   Slot Start min
                        nIndex++;
                        nIndex += 12;

                        switch (buffer[nIndex++])
                        {
                            case 1:
                                gridnames[i - 1].Rows[j - 1].Cells["colTariff"].Value = "T1";
                                break;
                            case 2:
                                gridnames[i - 1].Rows[j - 1].Cells["colTariff"].Value = "T2";
                                break;
                            case 3:
                                gridnames[i - 1].Rows[j - 1].Cells["colTariff"].Value = "T3";
                                break;
                            case 4:
                                gridnames[i - 1].Rows[j - 1].Cells["colTariff"].Value = "T4";
                                break;
                            case 5:
                                gridnames[i - 1].Rows[j - 1].Cells["colTariff"].Value = "T5";
                                break;
                            case 6:
                                gridnames[i - 1].Rows[j - 1].Cells["colTariff"].Value = "T6";
                                break;
                            case 7:
                                gridnames[i - 1].Rows[j - 1].Cells["colTariff"].Value = "T7";
                                break;
                            case 8:
                                gridnames[i - 1].Rows[j - 1].Cells["colTariff"].Value = "T8";
                                break;
                            default:
                                gridnames[i - 1].Rows[j - 1].Cells["colTariff"].Value = null;
                                gridnames[i - 1].Rows[j - 1].Cells["colStartHour"].Value = null;   //   Slot Start Hour
                                gridnames[i - 1].Rows[j - 1].Cells["colStartMin"].Value = null;
                                break;
                        }


                    }
                }
            }
            catch (System.Exception)
            {

            }
        }

        private void FillTOUActivationDate(byte[] buffer , int startIdx)
        {
            try
            {
                int nIndex = startIdx;
                int activationYear = 0;
                activationYear = (activationYear | (int)buffer[nIndex++]) << 8;
                activationYear = (activationYear | (int)buffer[nIndex++]);
                int activationMonth = buffer[nIndex++];
                int activationDay = buffer[nIndex];
                cmbDay.Text = activationDay.ToString("00");
                cmbMonth.Text = activationMonth.ToString("00");
                cmbYear.Text = activationYear.ToString("0000");  
            }
            catch (Exception)
            {
                
            }
        }               
        
        private void GetDayTablecolumns()
        {
            try
            {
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
                    gridcombo.Items.Add("7");
                    gridcombo.Items.Add("8");
                    gridcombo.Items.Add("9");
                    gridcombo.Items.Add("10");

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
                    gridcombo1.Items.Add("T7");
                    gridcombo1.Items.Add("T8");


                    DataGridViewComboBoxColumn gridcombo2 = new DataGridViewComboBoxColumn();
                    gridcombo2.Width = 39;
                    gridcombo2.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                    gridcombo2.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    gridcombo2.Name = "colStartHour";
                    gridcombo2.HeaderText = "Start Hour";
                    int index = 0;
                    for (index = 0; index <= 23; index++)
                    {
                        if (index < 10) { gridcombo2.Items.Add("0" + index.ToString()); }
                        else { gridcombo2.Items.Add(index.ToString()); }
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

                    GridName.RowCount = 10;

                    for (index = 0; index <= 9; index++)
                    {
                        GridName.Rows[index].Cells[0].Value = (index + 1).ToString();
                    }
                    //GridName.Columns[0].ReadOnly = true;
                    //GridName.Rows[0].Cells[2].ReadOnly = true;
                    //GridName.Rows[0].Cells[3].ReadOnly = true;
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GetWeekTableColumns()
        {
            try
            {
                gridWeekProfile.DataSource = null;
                gridWeekProfile.RowCount = 0;
                gridWeekProfile.ColumnCount = 0;
                int totaltabCnt = 1;
                DataGridViewComboBoxColumn gridcombo = new DataGridViewComboBoxColumn();
                gridcombo.Width = 37;
                gridcombo.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo.Name = "colZone";
                gridcombo.HeaderText = "Zone";              
                gridWeekProfile.RowHeadersVisible = false;
               
                

                DataGridViewComboBoxColumn gridcombo1 = new DataGridViewComboBoxColumn();
                gridcombo1.Width = 37;
                gridcombo1.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo1.Name = "colMon";
                gridcombo1.HeaderText = "Mon";
               

                DataGridViewComboBoxColumn gridcombo2 = new DataGridViewComboBoxColumn();
                gridcombo2.Width = 37;
                gridcombo2.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo2.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo2.Name = "colTue";
                gridcombo2.HeaderText = "Tue";
               

                DataGridViewComboBoxColumn gridcombo3 = new DataGridViewComboBoxColumn();
                gridcombo3.Width = 37;
                gridcombo3.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo3.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo3.Name = "colWed";
                gridcombo3.HeaderText = "Wed";
               

                DataGridViewComboBoxColumn gridcombo4 = new DataGridViewComboBoxColumn();
                gridcombo4.Width = 37;
                gridcombo4.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo4.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo4.Name = "colThu";
                gridcombo4.HeaderText = "Thu";
               
                DataGridViewComboBoxColumn gridcombo5 = new DataGridViewComboBoxColumn();
                gridcombo5.Width = 37;
                gridcombo5.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo5.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo5.Name = "colFri";
                gridcombo5.HeaderText = "Fri";
                

                DataGridViewComboBoxColumn gridcombo6 = new DataGridViewComboBoxColumn();
                gridcombo6.Width = 37;
                gridcombo6.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo6.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo6.Name = "colSat";
                gridcombo6.HeaderText = "Sat";
                
                DataGridViewComboBoxColumn gridcombo7 = new DataGridViewComboBoxColumn();
                gridcombo7.Width = 37;
                gridcombo7.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo7.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo7.Name = "colSun";
                gridcombo7.HeaderText = "Sun";


                while (totaltabCnt <= gridnames.Length) 
                {
                    gridcombo.Items.Add(totaltabCnt.ToString());
                    gridcombo1.Items.Add(totaltabCnt.ToString());
                    gridcombo2.Items.Add(totaltabCnt.ToString());
                    gridcombo3.Items.Add(totaltabCnt.ToString());
                    gridcombo4.Items.Add(totaltabCnt.ToString());
                    gridcombo5.Items.Add(totaltabCnt.ToString());
                    gridcombo6.Items.Add(totaltabCnt.ToString());
                    gridcombo7.Items.Add(totaltabCnt.ToString());
                    totaltabCnt++;
                }
                gridWeekProfile.Columns.Add(gridcombo);
                gridWeekProfile.Columns.Add(gridcombo1);
                gridWeekProfile.Columns.Add(gridcombo2);
                gridWeekProfile.Columns.Add(gridcombo3);
                gridWeekProfile.Columns.Add(gridcombo4);
                gridWeekProfile.Columns.Add(gridcombo5);
                gridWeekProfile.Columns.Add(gridcombo6);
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

        private void GetSessionTableColumns()
        {
            try
            {
                gridSeasonProfile.DataSource = null;
                gridSeasonProfile.RowCount = 0;
                gridSeasonProfile.ColumnCount = 0;
                int index = 0;      
                DataGridViewComboBoxColumn gridcomboSeason = new DataGridViewComboBoxColumn();
                gridcomboSeason.Width = 47;
                gridcomboSeason.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcomboSeason.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcomboSeason.Name = "colSeason";
                gridcomboSeason.HeaderText = "Season";
                for (index = 1; index <= 4; index++)
                {
                    gridcomboSeason.Items.Add(index.ToString("d1"));

                }  

                DataGridViewComboBoxColumn gridcombo1 = new DataGridViewComboBoxColumn();
                gridcombo1.Width = 40;
                gridcombo1.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo1.Name = "colMonth";
                gridcombo1.HeaderText = "Month";
                for (index = 0; index <= 12; index++)
                {
                    gridcombo1.Items.Add(index.ToString("d2"));  
                    
                }

                DataGridViewComboBoxColumn gridcombo = new DataGridViewComboBoxColumn();
                gridcombo.Width = 35;
                gridcombo.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo.Name = "colDay";
                gridcombo.HeaderText = "Day";
               
                for (index = 0; index <= 31; index++)
                {
                    gridcombo.Items.Add(index.ToString("d2")); 
                    
                }

                DataGridViewComboBoxColumn gridcomboweek = new DataGridViewComboBoxColumn();
                gridcomboweek.Width = 60;
                gridcomboweek.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcomboweek.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcomboweek.Name = "colweekID";
                gridcomboweek.HeaderText = "Week ID";

                for (index = 1; index <= 4; index++)
                {
                     gridcomboweek.Items.Add( index.ToString("d1")); 
                     
                }   

                //gridActivationDate.ColumnCount = 0;
                gridSeasonProfile.RowHeadersVisible = false;
                gridSeasonProfile.Columns.Add(gridcomboSeason);
                gridSeasonProfile.Columns.Add(gridcombo);
                gridSeasonProfile.Columns.Add(gridcombo1);               
                gridSeasonProfile.Columns.Add(gridcomboweek);
                gridSeasonProfile.RowCount = 4;

                //new addition
                //gridActivationDate.Rows[0].Cells["colDay"].ReadOnly = true;
                //gridActivationDate.Rows[0].Cells["colMonth"].ReadOnly = true;

                gridSeasonProfile.Rows[0].Cells["colDay"].ReadOnly = true;
                gridSeasonProfile.Rows[0].Cells["colMonth"].ReadOnly = true;
                gridSeasonProfile.Rows[0].Cells["colDay"].Value = "01";
                gridSeasonProfile.Rows[0].Cells["colMonth"].Value = "01";

                
                for (index = 0; index <= 3; index++)
                {
                    gridSeasonProfile.Rows[index].Cells["colSeason"].Value = (index + 1).ToString();
                }
                gridSeasonProfile.Columns["colSeason"].ReadOnly = true;
             
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GetSpecialDayTableColumns()
        {
            try
            {
                const int Noofdays = 20;
                const int maxdate = 31;
                const int maxmonth = 12;
                int maxDayID = gridnames.Length;

                gridsplday.DataSource = null;
                gridsplday.RowCount = 0;
                gridsplday.ColumnCount = 0;
                DataGridViewComboBoxColumn gridcombo = new DataGridViewComboBoxColumn();
                gridcombo.Width = 35;
                gridcombo.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo.Name = "spldays";
                gridcombo.HeaderText = "Days";

                for (int i = 0; i < Noofdays; i++)
                    gridcombo.Items.Add((i + 1).ToString());


                gridsplday.RowHeadersVisible = false;
                //gridDayTables.ColumnCount = 0;
                gridsplday.Columns.Add(gridcombo);

                DataGridViewComboBoxColumn gridcombo2 = new DataGridViewComboBoxColumn();
                gridcombo2.Width = 40;
                gridcombo2.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo2.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo2.Name = "month";
                gridcombo2.HeaderText = "Month";

                for (int i = 0; i < maxmonth; i++)
                    gridcombo2.Items.Add((i + 1).ToString());

                gridsplday.Columns.Add(gridcombo2);

                DataGridViewComboBoxColumn gridcombo1 = new DataGridViewComboBoxColumn();
                gridcombo1.Width = 35;
                gridcombo1.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo1.Name = "date";
                gridcombo1.HeaderText = "Date";

                for (int i = 0; i < maxdate; i++)
                    gridcombo1.Items.Add((i + 1).ToString());

                gridsplday.Columns.Add(gridcombo1);
               

                DataGridViewComboBoxColumn gridcombo3 = new DataGridViewComboBoxColumn();
                gridcombo3.Width = 40;
                gridcombo3.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcombo3.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcombo3.Name = "DayID";
                gridcombo3.HeaderText = "Day ID";

                for (int i = 0; i < maxDayID; i++)
                    gridcombo3.Items.Add((i + 1).ToString());

                gridsplday.Columns.Add(gridcombo3);

                gridsplday.RowCount = 20;
                int index = 0;
                for (index = 0; index <= 19; index++)
                {
                    gridsplday.Rows[index].Cells["spldays"].Value = (index + 1).ToString();
                }
                gridsplday.Columns["spldays"].ReadOnly = true;
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void GridCellClick(DataGridView dataGrid)
        {
            try
            {

                int rIndex = 0;
                int count = 0;
                int rcount = 0;
                //int count1 = 0;
                //label1.Text = "";
                int gIndex = 0;

                rcount = dataGrid.CurrentCell.RowIndex;
                for (rIndex = 0; rIndex <= 3; rIndex++)
                {
                    if (gridSeasonProfile.Rows[rIndex].Cells[0].Value != null && gridSeasonProfile.Rows[rIndex].Cells[1].Value == null)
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
                        if (dataGrid.Rows[rcount - 1].Cells[2].Value.ToString() == "23" && dataGrid.Rows[rcount - 1].Cells[3].Value.ToString() == "45")
                        {
                            for (count = rcount; count <= 5; count++)
                            {
                                dataGrid.Rows[count].ReadOnly = true;
                            }
                            

                            return;
                        }
                        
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
                         
                        while (rcount <= 5)
                        {
                            dataGrid.Rows[rcount].ReadOnly = true;
                            rcount++;
                        }
                        
                        if (dataGrid.Rows[rcount - 1].Cells[1].Value == null && dataGrid.Rows[rcount - 1].Cells[2].Value == null) { }
                        else
                        {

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
                


                rcount = dataGrid.CurrentCell.RowIndex;
                if (rcount != 0)
                {
                    if (dataGrid.Rows[rcount].Cells[1].Value == null && dataGrid.Rows[rcount].Cells[2].Value == null && dataGrid.Rows[rcount].Cells[3].Value == null)
                    {

                    }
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

                //ResetTOU();
            }
            finally
            {
                dataGrid.Rows[0].Cells[2].ReadOnly = true;
                dataGrid.Rows[0].Cells[3].ReadOnly = true;
                dataGrid.Columns[0].ReadOnly = true;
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
                        else { }
                        if (e.FormattedValue.ToString() != "")
                        {
                            if (e.RowIndex == 0)
                            {
                                dtView.Rows[e.RowIndex].Cells[2].Value = "00";
                                dtView.Rows[e.RowIndex].Cells[3].Value = "00";
                            }
                            
                        }
                        rcount = dtView.CurrentCell.RowIndex;
                        if (dtView.Rows[rcount].Cells[1].Value == null && (dtView.Rows[rcount].Cells[2].Value == null || dtView.Rows[rcount].Cells[3].Value == null))
                        {
                            if (dtView.Rows[rcount].Cells[1].EditedFormattedValue.ToString() != "")
                            {
                                rIndex = rcount + 1;
                                while (rIndex <= 5)
                                {
                                    dtView.Rows[rIndex].ReadOnly = true;
                                    rIndex++;
                                }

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
                        else { }
                        if (e.FormattedValue == null || Convert.ToInt16(e.FormattedValue) > 23)
                        {
                            e.Cancel = true;
                            InvalidData();
                            //return false;
                        }
                        else { }
                        if (e.RowIndex != 9 && dtView.Rows[e.RowIndex + 1].Cells[e.ColumnIndex].Value != null)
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

                                }
                                else { }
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
                                    if (Convert.ToInt16(dtView.Rows[e.RowIndex - 1].Cells[e.ColumnIndex + 1].Value).ToString() == "45")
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

                                        return false;
                                    }
                                    else { }
                                }
                            }

                        }
                        rcount = dtView.CurrentCell.RowIndex;
                        if (dtView.Rows[rcount].Cells[1].Value != null && (dtView.Rows[rcount].Cells[2].Value == null || dtView.Rows[rcount].Cells[3].Value == null))
                        {
                            rIndex = rcount + 1;
                            while (rIndex <= 9)
                            {
                                dtView.Rows[rIndex].ReadOnly = true;
                                rIndex++;
                            }

                            return false;
                        }
                        else
                        {
                            rIndex = rcount + 1;
                            while (rIndex <= 9)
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
                        else { }
                        if (e.FormattedValue == null || Convert.ToInt16(e.FormattedValue) > 45)//|| Convert.ToInt16(e.FormattedValue) / 5 != null
                        {
                            e.Cancel = true;
                            InvalidData();
                            return false;
                        }
                        else { }
                        if (e.RowIndex != 9 && dtView.Rows[e.RowIndex + 1].Cells[1].Value != null)
                        {
                            if (Convert.ToInt16(e.FormattedValue) >= Convert.ToInt16(dtView.Rows[e.RowIndex + 1].Cells[e.ColumnIndex].Value))
                            {
                                if (dtView.Rows[e.RowIndex].Cells[e.ColumnIndex - 1].Value.ToString() == dtView.Rows[e.RowIndex + 1].Cells[e.ColumnIndex - 1].Value.ToString())
                                {
                                    e.Cancel = true;
                                    InvalidData();
                                    return false;
                                }
                                else { }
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
                            else { }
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
 
            Application.DoEvents();
            Application.DoEvents();
            Application.DoEvents();
        }
       
        private void lblWrite_Click(object sender, EventArgs e)
        {
             if (!IsValidTOUData()) return; 
             objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);             
             this.Cursor = Cursors.WaitCursor;
             GlobalObjects.objCOSEMLIB.nBlockIndex = 0;
             GlobalObjects.objCOSEMLIB.nTotalPacketSize = 0;
             GlobalObjects.objCOSEMLIB.nBlockNumber = 0;
             chkTOUAll.Focus();
             Application.DoEvents();
             try
             {
                 if (!objLI.ConnectToMeter()) return;                
                 if (chkDay.Checked == true)
                 {
                     objLI.DisplayStatusMsg("Writing Day's Profile...", false);
                     List<byte> dayProfileByteList = GetFutureDayProfileByte();
                     if (!objLI.WriteBlockDataToMeter(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureDays, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationClassID, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureDays, dayProfileByteList.Count, dayProfileByteList, DLMSDataStracture.DataStractureRequest.SetRequest_Block)) return;
                 }
                     Thread.Sleep(200);            
                 if (chkWeek.Checked == true)
                 {
                     objLI.DisplayStatusMsg("Writing Week Profile...", false);              
                     List<byte> WeekProfileByteList = GetWeekProfileByte();
                     if (!objLI.WriteBlockDataToMeter(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureWeek, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationClassID, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureWeek, WeekProfileByteList.Count, WeekProfileByteList, DLMSDataStracture.DataStractureRequest.SetRequest_Block)) return;

                   
                  }             
                    Thread.Sleep(200);              
                 if (chkSeason.Checked)
                 { 
                         objLI.DisplayStatusMsg("Writing Seasion Profile...", false);
                         List<byte> SeasonProfileByteList = GetSeasonProfileByte();
                         if (!objLI.WriteBlockDataToMeter(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureSeason, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationClassID, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureWeek, SeasonProfileByteList.Count, SeasonProfileByteList, DLMSDataStracture.DataStractureRequest.SetRequest_Block)) return;

                     
                     
                  }
                Thread.Sleep(200);
                if (chkSpecialDay.Checked)
                {

                    objLI.DisplayStatusMsg("Writing Special Day's Profile...", false);
                    List<byte> SpecialDaysProfileByteList =  GetSpecialDaysProfileByte();
                     if (!objLI.WriteBlockDataToMeter(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfiguration_SpecialDaysValueAttribute, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfiguration_SpecialDaysOBIS, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfiguration_SpecialDaysClassID, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfiguration_SpecialDaysDataType, SpecialDaysProfileByteList.Count, SpecialDaysProfileByteList, DLMSDataStracture.DataStractureRequest.SetRequest_Block)) return;
                   
                }
                Thread.Sleep(200);
                  if (chkAct.Checked)
                 {
                     objLI.DisplayStatusMsg("Writing Future Activation Date...", false);
                     List<byte> ActivationDateProfileByteList = GetActivationDateProfileByte();
                     if (!objLI.WriteDataToMeter(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureActivationDate, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationClassID, DLMSDataStracture.OctetString_Type, (byte)ActivationDateProfileByteList.Count, ActivationDateProfileByteList, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                  }                 
                  objLI.DisplayStatusMsg("Writing TOU successfully!", false);
                  
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
             }
             finally
             {
                 this.Cursor = Cursors.Default;
                 objLI.AssociationDisconnect();
                  
             }
           
        }

        private List<byte> GetFutureDayProfileByte()
        {
            List<byte> FuturedayProfileByteList = new List<byte>();


            FuturedayProfileByteList.Add(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureDays);
            FuturedayProfileByteList.Add(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataLength_FutureDays);          //0x18- for 24 table Number of day Profile

            for (byte i = 1; i <= gridnames.Length; i++)            
            {
                FuturedayProfileByteList.Add(0x02);
                FuturedayProfileByteList.Add(0x02);

                FuturedayProfileByteList.Add(0x11);
                FuturedayProfileByteList.Add(i);             //Day Id 

                FuturedayProfileByteList.Add(0x01);
                FuturedayProfileByteList.Add(0x0A);             //Array Of 10

                for (byte j = 1; j <= gridnames[i - 1].Rows.Count; j++)
                {
                    FuturedayProfileByteList.Add(0x02);
                    FuturedayProfileByteList.Add(0x03);


                    FuturedayProfileByteList.Add(0x09);
                    FuturedayProfileByteList.Add(0x04);

                    FuturedayProfileByteList.Add(Convert.ToByte(gridnames[i - 1].Rows[j - 1].Cells["colStartHour"].Value));      //   Slot Start Hour
                    FuturedayProfileByteList.Add(Convert.ToByte(gridnames[i - 1].Rows[j - 1].Cells["colStartMin"].Value));       //   Slot Start min
                    FuturedayProfileByteList.Add(0xFF);
                    FuturedayProfileByteList.Add(0xFF);


                    FuturedayProfileByteList.Add(0x09);
                    FuturedayProfileByteList.Add(0x06);

                    FuturedayProfileByteList.Add(0x00);
                    FuturedayProfileByteList.Add(0x00);
                    FuturedayProfileByteList.Add(0x0A);
                    FuturedayProfileByteList.Add(0x00);
                    FuturedayProfileByteList.Add(0x64);
                    FuturedayProfileByteList.Add(0xFF);

                    FuturedayProfileByteList.Add(0x12);
                    FuturedayProfileByteList.Add(0x00);

                    switch (Convert.ToString(gridnames[i - 1].Rows[j - 1].Cells["colTariff"].Value))
                    {
                        case "T1":
                            FuturedayProfileByteList.Add(0x01);
                            break;
                        case "T2":
                            FuturedayProfileByteList.Add(0x02);
                            break;
                        case "T3":
                            FuturedayProfileByteList.Add(0x03);
                            break;
                        case "T4":
                            FuturedayProfileByteList.Add(0x04);
                            break;
                        case "T5":
                            FuturedayProfileByteList.Add(0x05);
                            break;
                        case "T6":
                            FuturedayProfileByteList.Add(0x06);
                            break;
                        case "T7":
                            FuturedayProfileByteList.Add(0x07);
                            break;
                        case "T8":
                            FuturedayProfileByteList.Add(0x08);
                            break;
                        default:
                            FuturedayProfileByteList.Add(0x00);
                            break;
                    }


                }
            }
            return FuturedayProfileByteList;
        }

     

        private List<byte> GetSeasonProfileByte()
        {
            List<byte> SeasonProfileByteList = new List<byte>();      
            SeasonProfileByteList.Add(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureSeason);
            SeasonProfileByteList.Add(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataLength_FutureSeason);
            for (byte i = 1; i < 5; i++)
                 {
                     SeasonProfileByteList.Add(0x02);
                     SeasonProfileByteList.Add(0x03);          //structure of 3 

                     SeasonProfileByteList.Add(0x09);
                     SeasonProfileByteList.Add(0x01);
                   
                     SeasonProfileByteList.Add(Convert.ToByte(gridSeasonProfile.Rows[i - 1].Cells["colSeason"].Value));

                     SeasonProfileByteList.Add(0x09);
                     SeasonProfileByteList.Add(0x0C);

                     SeasonProfileByteList.Add(0xFF);
                     SeasonProfileByteList.Add(0xFF);
                     SeasonProfileByteList.Add(Convert.ToByte(gridSeasonProfile.Rows[i - 1].Cells["colMonth"].Value));       //   Season Start month 
                     SeasonProfileByteList.Add(Convert.ToByte(gridSeasonProfile.Rows[i - 1].Cells["colDay"].Value));       //   Season Start date 
                     SeasonProfileByteList.Add(0xFF);
                     SeasonProfileByteList.Add(0xFF);
                     SeasonProfileByteList.Add(0xFF);
                     SeasonProfileByteList.Add(0xFF);
                     SeasonProfileByteList.Add(0xFF);
                     SeasonProfileByteList.Add( 0x80);
                     SeasonProfileByteList.Add(0x00);
                     SeasonProfileByteList.Add(0xFF);

                     SeasonProfileByteList.Add( 0x09);
                     SeasonProfileByteList.Add(0x01);
                     SeasonProfileByteList.Add(Convert.ToByte(gridSeasonProfile.Rows[i - 1].Cells["colweekID"].Value));
                 }
            return SeasonProfileByteList;
        }

        private List<byte> GetWeekProfileByte()
        {
            List<byte> WeekProfileByteList = new List<byte>();
            WeekProfileByteList.Add(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureWeek);
            WeekProfileByteList.Add(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataLength_FutureWeek);          //0x18- for 24 table Number of day Profile

            for (byte i = 1; i <= gridWeekProfile.Rows.Count ; i++)
            {
                WeekProfileByteList.Add( 0x02);
                WeekProfileByteList.Add( 0x08);

                WeekProfileByteList.Add( 0x09);
                WeekProfileByteList.Add( 0x01);
                WeekProfileByteList.Add( i);             //Number of Week profile 

                for (byte j = 1; j < gridWeekProfile.ColumnCount ; j++)
                {
                    WeekProfileByteList.Add( 0x11);
                    WeekProfileByteList.Add( Convert.ToByte(gridWeekProfile.Rows[i - 1].Cells[j].Value));      //day Id
                }
            }

            return WeekProfileByteList;


        }

        private List<byte> GetActivationDateProfileByte()
        {
            List<byte> ActivationDateProfileByteList = new List<byte>();
            int yearval = Convert.ToInt16(cmbYear.Text);
            ActivationDateProfileByteList.Add(Convert.ToByte((yearval & 0xFF00) >> 8));
            ActivationDateProfileByteList.Add(Convert.ToByte(yearval & 0x00FF));
            ActivationDateProfileByteList.Add(Convert.ToByte(Convert.ToInt16(cmbMonth.Text))); //month
            ActivationDateProfileByteList.Add(Convert.ToByte(Convert.ToInt16(cmbDay.Text)));  //day of month
            ActivationDateProfileByteList.Add( 0xFF);  //day of week

            ActivationDateProfileByteList.Add( 0x00);  //hh
            ActivationDateProfileByteList.Add( 0x00);  //mm
            ActivationDateProfileByteList.Add( 0xFF);  //ss

            ActivationDateProfileByteList.Add( 0xFF);
            ActivationDateProfileByteList.Add( 0x80);
            ActivationDateProfileByteList.Add( 0x00);
            ActivationDateProfileByteList.Add( 0xFF);

            return ActivationDateProfileByteList;


        }


        private List<byte> GetSpecialDaysProfileByte()
        {
            List<byte> SpecialDaysProfileByteList = new List<byte>();
            SpecialDaysProfileByteList.Add(0x01);
            SpecialDaysProfileByteList.Add(0x14);
            byte i = 0;
            for (i = 1; i <= 20; i++)
            {
                if (gridsplday.Rows[i - 1].Cells[1].Value == null || gridsplday.Rows[i - 1].Cells[2].Value == null || gridsplday.Rows[i - 1].Cells[3].Value == null) break;
                SpecialDaysProfileByteList.Add(0x02);
                SpecialDaysProfileByteList.Add(0x03);          //structure of 3 

                SpecialDaysProfileByteList.Add(0x12);
                SpecialDaysProfileByteList.Add(0x00);
                SpecialDaysProfileByteList.Add(0x00);

                SpecialDaysProfileByteList.Add(0x09);
                SpecialDaysProfileByteList.Add(0x05);
                SpecialDaysProfileByteList.Add(0xFF);
                SpecialDaysProfileByteList.Add(0xFF);
                SpecialDaysProfileByteList.Add(Convert.ToByte(gridsplday.Rows[i - 1].Cells["Month"].Value));       //   month 
                SpecialDaysProfileByteList.Add(Convert.ToByte(gridsplday.Rows[i - 1].Cells["Date"].Value));       //   Day
                SpecialDaysProfileByteList.Add(0xFF);
                SpecialDaysProfileByteList.Add(0x11);
                SpecialDaysProfileByteList.Add(Convert.ToByte(gridsplday.Rows[i - 1].Cells["DayID"].Value));  //Day ID
               
            }
             if (SpecialDaysProfileByteList.Count >= 15) SpecialDaysProfileByteList[1] = Convert.ToByte(i-1);
            return SpecialDaysProfileByteList;
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblSave_Click(object sender, EventArgs e)
        {
            isDefaultClose = false;
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            try
            {
                if (!chkDay.Checked && !chkWeek.Checked && !chkSeason.Checked && !chkAct.Checked && !chkSpecialDay.Checked)
                {
                    MessageBox.Show("Select Atleast one Profile To Save!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                if (!IsValidTOUData())
                {
                    return;
                }
               
                objLI.DisplayStatusMsg("", false);
                String strFileName;
                SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
                SaveFileDialog1.Filter = "TOU Files (*.tou)|*.tou|All Files (*.*)|*.*";
                SaveFileDialog1.FileName = defaultFileName + "_"+ System.DateTime.Now.ToString("ddMMHHmmss");
                DialogResult result = SaveFileDialog1.ShowDialog();

                if (result != DialogResult.OK) return;
                strFileName = SaveFileDialog1.FileName;
                CreateToUFile(strFileName);
                objLI.DisplayStatusMsg("File Saved Successfully !", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Save Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateToUFile(string strFileName)
        {
            try{
              
                FileStream file1 = new FileStream(strFileName, FileMode.Create);
                StreamWriter wr1 = new StreamWriter(file1);
                string GetCommandValue = GetConfigurationCommandValue();
                string[] getTotalCommand = GetCommandValue.Split('\n');
                string dataValue = "<Info>," + "NV Map Code = E450-" + (getTotalCommand.Length).ToString("00") + ",</Info>";
                wr1.Write(dataValue + GetCommandValue);
                wr1.Close();
                file1.Close();
            }
            catch (Exception)
            {
               
            }
        }

        private string GetConfigurationCommandValue()
        {
            string CmdActiveDayProfile = "", CmdWeekProfile = "", CmdSeasonProfile = "", CmdSpecialDaysProfile = "", CmdFutureActivation = "";
            if (isDefaultClose || chkDay.Checked) CmdActiveDayProfile = "\n" + "<FutureDayProfile>," + GetActiveDayProfileCommandValue() + ",</FutureDayProfile>";
            if (isDefaultClose || chkWeek.Checked) CmdWeekProfile = "\n" + "<WeekProfile>," + GetWeekProfileCommandValue() + ",</WeekProfile>";
            if (isDefaultClose || chkSeason.Checked) CmdSeasonProfile = "\n" + "<SeasonProfile>," + GetSeasonProfileCommandValue() + ",</SeasonProfile>";
            if (isDefaultClose || chkSpecialDay.Checked) CmdSpecialDaysProfile = "\n" + "<SpecialDaysProfile>," + GetSpecialDaysProfileCommandValue() + ",</SpecialDaysProfile>";
            if (isDefaultClose || chkAct.Checked) CmdFutureActivation = "\n" + "<FutureActivationDate>," + GetFutureActivationCommandValue() + ",</FutureActivationDate>";


            return ( CmdActiveDayProfile                  
                  +  CmdWeekProfile 
                  +  CmdSeasonProfile 
                  +  CmdSpecialDaysProfile 
                  +  CmdFutureActivation                
                   + "\n" + "</END>"
                  );
        }

        private string GetActiveDayProfileCommandValue()
        {
            string CmdDayProfile = string.Empty;
            List<byte> DayProfile = GetFutureDayProfileByte();
            int byteCnt = 0;
            while (byteCnt < DayProfile.Count)
            {
                CmdDayProfile += DayProfile[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }

            return DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureDays)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureDays)
                + DLMSDataStracture.GetHexStringPatternByte((byte)DayProfile.Count)
                + CmdDayProfile;

        }

        private string GetFutureDayProfileCommandValue()
        {
            string CmdDayProfile = string.Empty;
            List<byte>  DayProfile = GetFutureDayProfileByte();
            int byteCnt = 0;
            while (byteCnt < DayProfile.Count)
            {
                CmdDayProfile += DayProfile[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }

            return DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureDays)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureDays)
                + DLMSDataStracture.GetHexStringPatternByte((byte)DayProfile.Count)
                + CmdDayProfile;

        }

        private string GetWeekProfileCommandValue()
        {
            string CmdWeekProfile = string.Empty;
            List<byte> WeekProfile = GetWeekProfileByte();
            int byteCnt = 0;
            while (byteCnt < WeekProfile.Count)
            {
                CmdWeekProfile += WeekProfile[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }

            return DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureWeek)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureDays)
                + DLMSDataStracture.GetHexStringPatternByte((byte)WeekProfile.Count)
                + CmdWeekProfile;

        }

        private string GetSeasonProfileCommandValue()
        {
            string CmdSeasonProfile = string.Empty;
            List<byte> SeasonProfile = GetSeasonProfileByte();
            int byteCnt = 0;
            while (byteCnt <  SeasonProfile.Count)
            {
                CmdSeasonProfile += SeasonProfile[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }

            return DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureSeason)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureSeason)
                + DLMSDataStracture.GetHexStringPatternByte((byte)SeasonProfile.Count)
                + CmdSeasonProfile;

        }
        private string GetSpecialDaysProfileCommandValue()
        {
            string CmdSpecialDayProfile = string.Empty;
            List<byte> SpecialDayProfile = GetSpecialDaysProfileByte();
            int byteCnt = 0;
            while (byteCnt < SpecialDayProfile.Count)
            {
                CmdSpecialDayProfile += SpecialDayProfile[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }

            return DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfiguration_SpecialDaysClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfiguration_SpecialDaysOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfiguration_SpecialDaysValueAttribute)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfiguration_SpecialDaysDataType)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfiguration_SpecialDaysDataLength)
                + CmdSpecialDayProfile;

        }

        private string GetFutureActivationCommandValue()
        {
            string CmdFutureActivation = string.Empty;
            List<byte>  FutureActivation = GetActivationDateProfileByte();
            int byteCnt = 0;
            while (byteCnt < FutureActivation.Count)
            {
                CmdFutureActivation += FutureActivation[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }

            return DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureActivationDate)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureActivationDate)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataLength_FutureActivationDate)
                + CmdFutureActivation;

        }

        private bool IsValidTOUData()
        {
            if (!rdFuture.Checked)
            {
                MessageBox.Show("Select Future TOU To Write!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            if (!chkDay.Checked && !chkWeek.Checked && !chkSeason.Checked && !chkAct.Checked && !chkSpecialDay.Checked)
            {
                MessageBox.Show("Select Atleast one Profile !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            System.DateTime tdate;
            tdate = DateTime.Now.Date.AddDays(+1);          
            if (chkDay.Checked)
            {
                int checkfornull = 0;
                for (int gridCount = 0; gridCount <= gridnames.GetUpperBound(0); gridCount++)
                {
                    if (gridnames[gridCount].Rows[0].Cells[1].Value != null && gridnames[gridCount].Rows[0].Cells[2].Value != null && gridnames[gridCount].Rows[0].Cells[3].Value != null) checkfornull++;
                }
                if (checkfornull <= 0)
                {
                    MessageBox.Show("Day Profile table can not be left blank.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
            }
            if (chkSeason.Checked)
            {
                int checkfornull = 0;
                for (int rowCount = 0; rowCount < gridSeasonProfile.RowCount; rowCount++)
                {
                    if (gridSeasonProfile.Rows[0].Cells[0].Value != null && gridSeasonProfile.Rows[0].Cells[1].Value != null && gridSeasonProfile.Rows[0].Cells[2].Value != null) checkfornull++;
                }
                if (checkfornull <= 0)
                {
                    MessageBox.Show("Season Profile table can not be left blank.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
            }
            if (chkWeek.Checked)
            {
                int checkfornull = 0;
                 
                    for (int colCount = 1; colCount < gridWeekProfile.ColumnCount; colCount++)
                    {
                        if (gridWeekProfile.Rows[0].Cells[colCount].Value == null) { checkfornull = 0; break; }
                        else checkfornull++;
                                     
                    }                   
                 
                if (checkfornull <= 0)
                {
                    MessageBox.Show("Week Profile table can not be left blank.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
            }
            if (chkSpecialDay.Checked)
            {
                int checkfornull = 0;
                if (gridsplday.Rows[0].Cells[1].Value != null && gridsplday.Rows[0].Cells[2].Value != null && gridsplday.Rows[0].Cells[3].Value != null) checkfornull++;
                if (checkfornull <= 0)
                {
                    MessageBox.Show("Special Day's Profile table can not be left blank.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }

                if (!isValidSplDayData())
                {
                    MessageBox.Show("Special Day's Profile table could not contain same data ", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
            }
            if (chkAct.Checked)
            {
                yearEnd = Convert.ToInt16(String.Format("{0:yyyy}", DateTime.Now)) + 10;
                yearstart = Convert.ToInt16(String.Format("{0:yyyy}", DateTime.Now)) - 4;
                if (!TextValueDataFormatCheck(cmbDay, 31, 1)) return false;
                if (!TextValueDataFormatCheck(cmbMonth, 12, 1)) return false;
                if (!TextValueDataFormatCheck(cmbYear, yearEnd, yearstart)) return false;

                var lastDayOfMonth = DateTime.DaysInMonth(Convert.ToInt16(cmbYear.Text), Convert.ToInt16(cmbMonth.Text));
                if (Convert.ToInt16(cmbDay.Text) > lastDayOfMonth)
                {
                    MessageBox.Show("Date Should be <= " + lastDayOfMonth.ToString("00") + " For Selected Month !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
            }
            return true;
        }

        private bool isValidSplDayData()
        {  
            int irowdatacount = 0;
            List<string> mylist = new List<string>();

            for (int icount = 0; icount < gridsplday.RowCount; icount++)
            {
                irowdatacount = icount;
                if (gridsplday.Rows[icount].Cells[1].Value == null || gridsplday.Rows[icount].Cells[2].Value == null) break;
                string strval = gridsplday.Rows[icount].Cells[1].Value.ToString() + "-" + gridsplday.Rows[icount].Cells[2].Value.ToString();
                int ival = mylist.IndexOf(strval);

                if (ival >= 0)
                {
                    gridsplday.ClearSelection();
                    gridsplday.Rows[icount].Cells[1].Selected = true;
                    return false;
                }

                mylist.Add(gridsplday.Rows[icount].Cells[1].Value.ToString() + "-" + gridsplday.Rows[icount].Cells[2].Value.ToString());
            }

            return true;
        }

        private bool TextValueDataFormatCheck(ComboBox objcmbbox, int maxvalue, int minval)
        {
            int objint;
            try
            {
                if (int.TryParse(objcmbbox.Text.Trim(), out objint))
                {
                    int tempratedecimal = Convert.ToInt16(objcmbbox.Text.Trim());
                    if (tempratedecimal > maxvalue || tempratedecimal < minval)
                    {
                        MessageBox.Show("Activation Date Should >=" + minval.ToString() + " And <=" + maxvalue.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        objcmbbox.Focus();
                        return false;
                    }
                    return true;

                }
                else
                {
                    MessageBox.Show("Please Enter Valid Activation Date", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    objcmbbox.Focus();
                    return false;
                }

            }
            catch (Exception)
            {
                return false;
            }
        }
        private void frmTOUConfiguration_FormClosing(object sender, FormClosingEventArgs e)
        {
            isDefaultClose = true;
            string strFileName = AppDomain.CurrentDomain.BaseDirectory + @"\" + defaultFileName + ".tou";
            if (!IsValidTOUData()) {
                e.Cancel = true;
                return;
            }
            CreateToUFile(strFileName);
        }

        private void lblNew_Click(object sender, EventArgs e)
        {
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            InitScreen();
            objLI.DisplayStatusMsg("TOU Tables Refresh Successfully !", false);
           
         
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
                
 
                    gridWeekProfile.Rows.Clear();
                    gridWeekProfile.Refresh();
                 
                    gridSeasonProfile.Rows.Clear();
                    gridSeasonProfile.Refresh();
                
                   gridsplday.Rows.Clear();
                   gridsplday.Refresh();
                   INITGridStruct();
                return true;
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool ResetSelectedScreen()
        {
            try
            {
                if (chkDay.Checked)
                {
                    for (int gridCount = 0; gridCount <= gridnames.GetUpperBound(0); gridCount++)
                    {
                        gridnames[gridCount].Rows.Clear();
                        gridnames[gridCount].Refresh();
                    }
                }

                if (chkWeek.Checked)
                {
                    gridWeekProfile.Rows.Clear();
                    gridWeekProfile.Refresh();
                }
                if (chkSeason.Checked)
                {
                    gridSeasonProfile.Rows.Clear();
                    gridSeasonProfile.Refresh();
                }
                if (chkSpecialDay.Checked)
                {
                    gridsplday.Rows.Clear();
                    gridsplday.Refresh();
                }
 
                if (chkDay.Checked) GetDayTablecolumns();
                if (chkWeek.Checked) GetWeekTableColumns();
                if (chkSeason.Checked) GetSessionTableColumns();
                if (chkSpecialDay.Checked) GetSpecialDayTableColumns();
                if (chkAct.Checked)
                {
                    INITActivationDate();
                    cmbDay.SelectedIndex = 0;
                    cmbMonth.SelectedIndex = 0;
                    cmbYear.Text = String.Format("{0:yyyy}", DateTime.Now);
                }
                return true;
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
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
                if (!DisplayFillConfigData(fileName)) return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected TOU Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool DisplayFillConfigData(string srcFileName)
        {
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                string strFileData = DLMSDataStracture.ReadUserFileData(srcFileName);
                if (strFileData.IndexOf("E450") <= 0)
                {
                    MessageBox.Show("Invalid File Selected! Please Select Valid Meter supported *.tou File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                string[] dataPacket = strFileData.Split(',');
                if (dataPacket.Length <= 0)
                {
                    MessageBox.Show("Invalid/ Blank File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                if (dataPacket[1].IndexOf("E450") < 0)
                {
                    MessageBox.Show("Invalid File Selected !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                int paraCount = 2;
                if(!InitScreen())return false;
                while (paraCount < dataPacket.Length - 1)
                {
                    int paraIDX = GetParaIndex(dataPacket[paraCount++].ToString());
                    if (paraIDX < 0)
                    {
                        MessageBox.Show("Invalid File Selected!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }

                    if (!DisplayTOUConfigurationData(dataPacket[paraCount++].ToString(), paraIDX))
                    {
                        MessageBox.Show("Unable To Display File Configuration !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }

                }
                
                objLI.DisplayStatusMsg("TOU File open Successfully !", false);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Display Error!" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private int GetParaIndex(string inpPra)
        {
            try
            {
                if (inpPra.IndexOf("<FutureDayProfile>") >= 0) return (int)DLMSDataStracture.TOUConfigStruct_3Ph.FutureDayProfile;
                else if (inpPra.IndexOf("<WeekProfile>") >= 0) return (int)DLMSDataStracture.TOUConfigStruct_3Ph.WeekProfile;
                else if (inpPra.IndexOf("<SeasonProfile>") >= 0) return (int)DLMSDataStracture.TOUConfigStruct_3Ph.SeasonProfile;
                else if (inpPra.IndexOf("<SpecialDaysProfile>") >= 0) return (int)DLMSDataStracture.TOUConfigStruct_3Ph.SpecialDaysProfile;
                else if (inpPra.IndexOf("<FutureActivationDate>") >= 0) return (int)DLMSDataStracture.TOUConfigStruct_3Ph.FutureActivationDate;               
                else return -1;
            }
            catch (Exception )
            {
                return -1;
            }
        }


        private bool DisplayTOUConfigurationData(string ConfigData, int paraType)
        {
            try
            {
                int valdataStart = 9;
                if ( paraType <= 3) valdataStart = 11;
                List<byte> paradata = new List<byte>();
                paradata = DLMSDataStracture.GetByteFromHexStringPattern(ConfigData).ToList();
                int prefixByte = 0;
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> displayPara = objdispara.GetDisplayParameterList();
                while (prefixByte++ < valdataStart) paradata.RemoveAt(0);
                switch (paraType)
                {
                    case (int)DLMSDataStracture.TOUConfigStruct_3Ph.FutureDayProfile:
                        FillDayProfileParameters(paradata.ToArray(), DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_ActiveDays);
                        chkDay.Checked = true;
                        break;                  
                    case (int)DLMSDataStracture.TOUConfigStruct_3Ph.WeekProfile:
                        FillWeekProfileParameters(paradata.ToArray());
                        chkWeek.Checked = true;
                        break;
                    case (int)DLMSDataStracture.TOUConfigStruct_3Ph.SeasonProfile:
                        FillSeasonProfileParameters(paradata.ToArray());
                        chkSeason.Checked = true;
                        break;
                    case (int)DLMSDataStracture.TOUConfigStruct_3Ph.SpecialDaysProfile:
                        FillSpecialDaysProfileParameters(paradata.ToArray());
                        chkSpecialDay.Checked = true;
                        break;
                    case (int)DLMSDataStracture.TOUConfigStruct_3Ph.FutureActivationDate:
                        FillTOUActivationDate(paradata.ToArray(), 0x02);
                        chkAct.Checked = true;
                        break;
                    

                }
                return true;
            }
            catch (Exception)
            {
                return false;

            }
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
            for (int Dayprofilecount = 1; Dayprofilecount < 6; Dayprofilecount++)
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

            for (int Dayprofilecount = 6; Dayprofilecount < gridnames.GetUpperBound(0); Dayprofilecount = Dayprofilecount + 6)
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

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (!chkDay.Checked && !chkWeek.Checked && !chkSeason.Checked && !chkSpecialDay.Checked && !chkAct.Checked)
            {
                MessageBox.Show("Select Atleast one Profile To Reset !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Do You Want To Reset Selected TOU Profile Screen ? ", "DLMS-PT", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return;
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            ResetSelectedScreen();
            objLI.DisplayStatusMsg("Selected Profile Resets Successfully !", false);
        }

        private void rdActive_CheckedChanged(object sender, EventArgs e)
        {
            if (rdActive.Checked) { lblWrite.Enabled = false; chkAct.Checked = false; chkAct.Enabled = false; }
            else { chkAct.Enabled = true; lblWrite.Enabled = true; }
        }
        private void cmbDay_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void cmbMonth_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void cmbYear_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

      

    }
}
