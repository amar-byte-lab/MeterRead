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
namespace App_1Phase.FormsInitialisation
{
    public partial class frmTOUConfigurationNonAMI : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        AppSettings objappSettings = new AppSettings();
        UpdateEventArgs args = null;
        DataGridView[] gridnames;
        string[] touCommands;
        DataGridView Grid = new DataGridView();
        public string respTOURead;
        string opentouFilePath = "";
        byte[] HDLCCommand = new byte[200];
        bool isDefaultClose = true;
        int yearstart = 2010;
        int yearEnd =  2014;
        public frmTOUConfigurationNonAMI(string ipfilePath)
        {
            InitializeComponent();
            respTOURead = "";
            gridnames = new DataGridView[] { gridTOUDay1, gridTOUDay2, gridTOUDay3, gridTOUDay4, gridTOUDay5, gridTOUDay6, gridTOUDay7, gridTOUDay8 };
            touCommands = new string[30];
            opentouFilePath = ipfilePath;
        }

        private void frmTOUConfiguration_Load(object sender, EventArgs e)
        {
            try
            {
                if (objappSettings.GetMeterMode() == 0){ chkSingleTOUProfile.Checked = false; chkSingleTOUProfile.Enabled = false;}
                INITGridStruct();
                if (opentouFilePath == "") opentouFilePath = Application.StartupPath + @"\E150.tou";
                if (opentouFilePath != "NEW")
                {
                    if (!DisplayFillConfigData(opentouFilePath)) return;
                }
            }
            catch (Exception)
            {
                INITGridStruct();
            }
            if (rdFuture.Checked) lblWrite.Enabled = true;
        }

        private void INITGridStruct()
        {
            cmbDay.Items.Clear();
            cmbMonth.Items.Clear();
            cmbYear.Items.Clear();
            cmbHrs.Items.Clear();
            cmbMin.Items.Clear();
            int MonthandDaysStart = 1;
            int HrsStart = 0;
            //cmbDayOfWeek.Enabled = false;
            yearstart = Convert.ToInt16(String.Format("{0:yyyy}", DateTime.Now)) - 4;
            yearEnd = Convert.ToInt16(String.Format("{0:yyyy}", DateTime.Now)) + 10;
            while (yearstart <= yearEnd) cmbYear.Items.Add((yearstart++).ToString("0000"));
            while (MonthandDaysStart <= 12) cmbMonth.Items.Add((MonthandDaysStart++).ToString("00"));
            MonthandDaysStart = 1;
            while (MonthandDaysStart <= 31) cmbDay.Items.Add((MonthandDaysStart++).ToString("00"));

            HrsStart = 0;
            while (HrsStart <= 23) cmbHrs.Items.Add((HrsStart++).ToString("00"));
            cmbHrs.Items.Add("255");

            cmbMin.Items.AddRange(new[] { "00", "15", "30", "45" });
            cmbMin.Items.Add("255");
            cmbHrs.SelectedIndex = 0;
            cmbMin.SelectedIndex = 2;


            if (rdActive.Checked) { this.tabActiveTOU.SelectedTab = tabPageActive; lblWrite.Enabled = false; }
            else { this.tabActiveTOU.SelectedTab = tabPageFuture; lblWrite.Enabled = false; }

            GetTOUGridcolumns();
            GetDayTableColumns();
            GetActivationDates();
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
            if (rdActive.Checked) { chkAct.Checked = false; chkAct.Enabled = false; }
            else {chkAct.Checked = ischecked; chkAct.Enabled = true; }
        }

        private void rdActive_CheckedChanged(object sender, EventArgs e)
        {
            if (rdActive.Checked) { this.tabActiveTOU.SelectedTab = tabPageActive; lblWrite.Enabled = false; chkAct.Checked = false; chkAct.Enabled = false; }
            else { this.tabActiveTOU.SelectedTab = tabPageFuture; lblWrite.Enabled = true; chkAct.Enabled = true; }

        }

        private void rdFuture_CheckedChanged(object sender, EventArgs e)
        {
            if (rdActive.Checked) { this.tabActiveTOU.SelectedTab = tabPageActive; lblWrite.Enabled = false; }
            else { this.tabActiveTOU.SelectedTab = tabPageFuture; lblWrite.Enabled = true; }
        }

        private void chkAct_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAct.Checked) {  panelActivationDate.Enabled = true; }
            else panelActivationDate.Enabled = false;
        }

        private void lblReset_Click(object sender, EventArgs e)
        {
            
            try
            {
                AppSettings objappSettings = new AppSettings();
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                if (!DisplayFillConfigData(objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ObjectFile_DefaultTOU_E150DLMS)) return;
                cmbDay.Text = String.Format("{0:dd}", DateTime.Now.AddDays(1));
                cmbMonth.Text = String.Format("{0:MM}", DateTime.Now);
                cmbYear.Text = String.Format("{0:yyyy}", DateTime.Now);
                if (rdFuture.Checked) lblWrite.Enabled = true;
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
                if (rdActive.Checked) this.tabActiveTOU.SelectedTab = tabPageActive;
                else this.tabActiveTOU.SelectedTab = tabPageFuture; 
              
                if (!rdActive.Checked && !rdFuture.Checked)
                {
                    MessageBox.Show("Select Active or Future TOU Read!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
               
                if (!chkDay.Checked && !chkWeek.Checked && !chkSeason.Checked && !chkAct.Checked)
                {
                    MessageBox.Show("Select Atleast one Profile !" , "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            DataGridView[] gridnames = { gridTOUDay1, gridTOUDay2, gridTOUDay3, gridTOUDay4, gridTOUDay5, gridTOUDay6, gridTOUDay7, gridTOUDay8 };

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
                }
            }


        }
      
        private void FillSeasonProfileParameters(byte[] buffer)
        {
            int nIndex = 1;            
            int objint;
            int tempval = 0;
            int sessionLen = buffer[nIndex++];
            for (byte i = 0; i < sessionLen; i++)
            {

                nIndex += 9;
                if (int.TryParse(buffer[nIndex].ToString(), out objint))
                    tempval = Convert.ToInt16(buffer[nIndex].ToString());
                if (tempval > 0 && tempval <= 12) gridSeasonProfile.Rows[i].Cells["colMonth"].Value = buffer[nIndex++].ToString("d2");
                else{ gridSeasonProfile.Rows[i].Cells["colMonth"].Value = null;nIndex++; }

                if (int.TryParse(buffer[nIndex].ToString(), out objint))
                    tempval = Convert.ToInt16(buffer[nIndex].ToString());
                if (tempval > 0 && tempval <= 31) gridSeasonProfile.Rows[i].Cells["colDay"].Value = buffer[nIndex++].ToString("d2");
                else { gridSeasonProfile.Rows[i].Cells["colDay"].Value = null;nIndex++; }

                nIndex += 11;

            }
        }

        private void FillWeekProfileParameters(byte[] buffer)
        {
            try
            {
                int nIndex = 0;
                nIndex++;
                int weekLen = buffer[nIndex++]; //Number of Week Profile


                for (byte i = 1; i <= weekLen; i++)
                {
                    nIndex++;
                    nIndex++;

                    nIndex++;
                    nIndex++;
                    nIndex++;          //Number of Week profile 

                    for (byte j = 1; j < 8; j++)
                    {
                        nIndex++;
                        if (buffer[nIndex].ToString() == "1" || buffer[nIndex].ToString() == "2" || buffer[nIndex].ToString() == "3" || buffer[nIndex].ToString() == "4") gridWeekProfile.Rows[i - 1].Cells[j].Value = buffer[nIndex].ToString();
                        else gridWeekProfile.Rows[i - 1].Cells[j].Value = null;
                        nIndex++;
                        //nTOUData[nIndex++] = Convert.ToByte(gridDayTables.Rows[i - 1].Cells[j].Value);      //day Id
                    }
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show("File is Corrupted : Week Profile Data Error !" + "\n\n" + Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FillDayProfileParameters(byte[] buffer, byte dayProfileAttribute)
        {
            int daytableindex = 1;
            int nIndex = 0;
            int dayTableIndex = 4;
            if (chkSingleTOUProfile.Checked) dayTableIndex = 1;
            nIndex++;
            nIndex++;      //Number of day Profile
            byte dayTable = 1;
            if (dayProfileAttribute == 9)
            {
                if (chkSingleTOUProfile.Checked) dayTable = 2;
                else dayTable = 5;
            }
          
            for (byte i = dayTable; i < dayTable + dayTableIndex; i++)
            {
                if (daytableindex++ > buffer[1]) break;
                nIndex++;
                nIndex++;

                nIndex++;
                nIndex++;         //Day Id 

                nIndex++;
                nIndex++;         //Array Of 10

                for (byte j = 1; j <= 10; j++)
                {
                    nIndex++;
                    nIndex++;

                    nIndex++;
                    nIndex++;
                                        
                        if (buffer[nIndex] > 23 || buffer[nIndex] < 0) gridnames[i - 1].Rows[j - 1].Cells["colStartHour"].Value = null;
                        else gridnames[i - 1].Rows[j - 1].Cells["colStartHour"].Value = buffer[nIndex].ToString("d2");   //   Slot Start Hour
                        nIndex++;
                        if (buffer[nIndex] != 00 && buffer[nIndex] != 15 && buffer[nIndex] != 30 && buffer[nIndex] != 45) gridnames[i - 1].Rows[j - 1].Cells["colStartMin"].Value = null;
                        else gridnames[i - 1].Rows[j - 1].Cells["colStartMin"].Value = buffer[nIndex].ToString("d2");   //   Slot Start min
                        nIndex++;

                    nIndex++;
                    nIndex++;



                    nIndex++;
                    nIndex++;

                    nIndex++;
                    nIndex++;
                    nIndex++;
                    nIndex++;
                    nIndex++;
                    nIndex++;

                    nIndex++;
                    nIndex++;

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
                        case 7:     //A.S. 20180603 //BRPL 7 slots
                            gridnames[i - 1].Rows[j - 1].Cells["colTariff"].Value = "T7";
                            break;
                        default:
                            gridnames[i - 1].Rows[j - 1].Cells["colTariff"].Value = null;
                            gridnames[i - 1].Rows[j - 1].Cells["colStartHour"].Value = null;   //   Slot Start Hour
                            gridnames[i - 1].Rows[j - 1].Cells["colStartMin"].Value = null;
                            break;
                    }
                    //nTOUData[nIndex++] = Convert.ToByte(gridnames[i - 1].Rows[j - 1].Cells[3].Value);       //tariff ID

                }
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
                int activationDay = buffer[nIndex++];
                int activationDayofWeek = buffer[nIndex++];
                int activationHrs = buffer[nIndex++];
                int activationMin = buffer[nIndex++];

                cmbDay.Text = activationDay.ToString("00");
                cmbMonth.Text = activationMonth.ToString("00");
                cmbYear.Text = activationYear.ToString("0000");
                cmbHrs.Text = activationHrs.ToString("00");
                cmbMin.Text = activationMin.ToString("00");
                cmbDayOfWeek.Text = activationDayofWeek.ToString("00"); 
            }
            catch (Exception)
            {
                
            }
        }               
        
        private void GetTOUGridcolumns()
        {
            try
            {
               // DataGridView[] gridnames = { gridTOUDay1, gridTOUDay2, gridTOUDay3, gridTOUDay4, gridTOUDay5, gridTOUDay6, gridTOUDay7, gridTOUDay8 };
                int count = 0;
                if (chkSingleTOUProfile.Checked)
                {
                    DataGridView[] Tempgridnames = { gridTOUDay1, gridTOUDay2, gridTOUDay3, gridTOUDay4, gridTOUDay5, gridTOUDay6, gridTOUDay7, gridTOUDay8 };
                    for (count = 0; count <= Tempgridnames.GetUpperBound(0); count++)
                    {
                        Tempgridnames[count].DataSource = null;
                        Tempgridnames[count].RowCount = 0;
                        Tempgridnames[count].ColumnCount = 0;
                    }
                }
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
                    gridcombo1.Items.Add("T7");     //A.S. 20180603 //BRPL 7 slots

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
                        //GridName.Rows[index].Cells[1].Value = "T1";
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
                MessageBox.Show(Ex.ToString(), "MeterRead Tool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GetDayTableColumns()
        {
            try
            {
                gridWeekProfile.DataSource = null;
                gridWeekProfile.RowCount = 0;
                gridWeekProfile.ColumnCount = 0;
                if (chkSingleTOUProfile.Checked) return;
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

        private void GetActivationDates()
        {
            try
            {
                gridSeasonProfile.DataSource = null;
                gridSeasonProfile.RowCount = 0;
                gridSeasonProfile.ColumnCount = 0;
                if (chkSingleTOUProfile.Checked) return;
                //--------------------------Season Column--------------------------------------------
                DataGridViewComboBoxColumn gridcomboSeason = new DataGridViewComboBoxColumn();
                gridcomboSeason.Width = 50;
                gridcomboSeason.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                gridcomboSeason.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridcomboSeason.Name = "colSeason";
                gridcomboSeason.HeaderText = "Season";
                gridcomboSeason.Items.Add("1");
                gridcomboSeason.Items.Add("2");
                gridcomboSeason.Items.Add("3");
                gridcomboSeason.Items.Add("4");

                gridSeasonProfile.RowHeadersVisible = false;

                gridSeasonProfile.Columns.Add(gridcomboSeason);


                //DataGridViewComboBoxColumn gridcomboSeason = new DataGridViewComboBoxColumn();
                //gridcomboSeason.Width = 50;
                //gridcomboSeason.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                //gridcomboSeason.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                //gridcomboSeason.Name = "colSeason";
                //gridcomboSeason.HeaderText = "Season";
                ////for (index = 1; index <= 4; index++)
                ////{
                ////    gridcomboSeason.Items.Add(index.ToString());
                ////}
                //gridcomboSeason.Items.Add("1");
                //gridcomboSeason.Items.Add("2");
                //gridcomboSeason.Items.Add("3");
                //gridcomboSeason.Items.Add("4");
                //gridSeasonProfile.RowHeadersVisible = false;

                //gridSeasonProfile.Columns.Add(gridcomboSeason);

                //----------------------------Day Column----------------------------------

                DataGridViewComboBoxColumn gridcombo = new DataGridViewComboBoxColumn();
                gridcombo.Width = 40;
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

                gridSeasonProfile.Columns.Add(gridcombo);
                //----------------------------------Month Column----------------------------------
                DataGridViewComboBoxColumn gridcombo1 = new DataGridViewComboBoxColumn();
                gridcombo1.Width = 40;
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

                //new addition
                //gridSeasonProfile.Rows[0].Cells["colSeason"].Value = "01";
                //gridSeasonProfile.Rows[1].Cells["colSeason"].Value = "02";
                //gridSeasonProfile.Rows[2].Cells["colSeason"].Value = "03";
                //gridSeasonProfile.Rows[3].Cells["colSeason"].Value = "04"; 
                //---------------

                gridSeasonProfile.Rows[0].Cells["colDay"].ReadOnly = true;
                gridSeasonProfile.Rows[0].Cells["colMonth"].ReadOnly = true;
                gridSeasonProfile.Rows[0].Cells["colDay"].Value = "01";
                gridSeasonProfile.Rows[0].Cells["colMonth"].Value = "01";

                gridSeasonProfile.Rows[0].Cells["colSeason"].Value = "1";
                gridSeasonProfile.Rows[1].Cells["colSeason"].Value = "2";
                gridSeasonProfile.Rows[2].Cells["colSeason"].Value = "3";
                gridSeasonProfile.Rows[3].Cells["colSeason"].Value = "4";
                
                gridSeasonProfile.Columns["colSeason"].ReadOnly = true;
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
                     //if (!objLI.WriteDataToMeter(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureWeek, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationClassID, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureWeek, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataLength_FutureWeek, WeekProfileByteList, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                     if (!objLI.WriteBlockDataToMeter(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureWeek, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationClassID, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureWeek, WeekProfileByteList.Count, WeekProfileByteList, DLMSDataStracture.DataStractureRequest.SetRequest_Block)) return;
                  }             
                    Thread.Sleep(200);              
                 if (chkSeason.Checked)
                 { 
                         objLI.DisplayStatusMsg("Writing Seasion Profile...", false);
                         List<byte> SeasonProfileByteList = GetSeasonProfileByte();
                         //if (!objLI.WriteDataToMeter(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureSeason, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationClassID, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureSeason, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataLength_FutureSeason, SeasonProfileByteList, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
                         if (!objLI.WriteBlockDataToMeter(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureSeason, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationClassID, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureSeason, SeasonProfileByteList.Count, SeasonProfileByteList, DLMSDataStracture.DataStractureRequest.SetRequest_Block)) return;
                  }
                 Thread.Sleep(200);
                 if (chkAct.Checked == true)
                 {
                     objLI.DisplayStatusMsg("Writing Future Activation Date...", false);
                     List<byte> ActivationDateProfileByteList = GetActivationDateProfileByte();
                     if (!objLI.WriteDataToMeter(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureActivationDate, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationClassID, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureActivationDate, DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataLength_FutureActivationDate, ActivationDateProfileByteList, DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return;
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
            byte noofTableCounts = (byte)(gridnames.Length / 2);
            List<byte> FuturedayProfileByteList = new List<byte>();
            FuturedayProfileByteList.Add(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureDays);
            FuturedayProfileByteList.Add(noofTableCounts);//DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataLength_FutureDays);          //0x18- for 24 table Number of day Profile
            byte DayIDCount = 1;
            byte countStart = 5;
            if (chkSingleTOUProfile.Checked) countStart = 2;
            for (byte i = countStart; i < gridnames.Length + 1; i++)
              {
                FuturedayProfileByteList.Add(0x02);
                FuturedayProfileByteList.Add(0x02);

                FuturedayProfileByteList.Add(0x11);
                FuturedayProfileByteList.Add(DayIDCount++);             //Day Id 

                FuturedayProfileByteList.Add(0x01);
                FuturedayProfileByteList.Add(0x0A);             //Array Of 10

                for (byte j = 1; j < 11; j++)
                {
                    FuturedayProfileByteList.Add(0x02);
                    FuturedayProfileByteList.Add(0x03);


                    FuturedayProfileByteList.Add(0x09);
                    FuturedayProfileByteList.Add(0x04);

                    FuturedayProfileByteList.Add(Convert.ToByte(gridnames[i - 1].Rows[j - 1].Cells["colStartHour"].Value));      //   Slot Start Hour
                    FuturedayProfileByteList.Add(Convert.ToByte(gridnames[i - 1].Rows[j - 1].Cells["colStartMin"].Value));       //   Slot Start min
                    FuturedayProfileByteList.Add(0x00);
                    FuturedayProfileByteList.Add(0x00);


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
                        case "T7":      //A.S. 20180603 //BRPL 7 slots                
                            FuturedayProfileByteList.Add(0x07);
                            break;
                        default:
                            FuturedayProfileByteList.Add(0x00);
                            break;
                    }


                }
            }
            return FuturedayProfileByteList;
        }

        private List<byte> GetActiveDayProfileByte()
        {
            List<byte> dayProfileByteList = new List<byte>();
            byte noofTableCounts = (byte)(gridnames.Length / 2);

            dayProfileByteList.Add(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureDays);
            dayProfileByteList.Add(noofTableCounts);//DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataLength_FutureDays);          //0x18- for 24 table Number of day Profile

            for (byte i = 1; i <= noofTableCounts; i++)
            
            {
                dayProfileByteList.Add( 0x02);
                dayProfileByteList.Add( 0x02);

                dayProfileByteList.Add( 0x11);
                dayProfileByteList.Add( i);             //Day Id 

                dayProfileByteList.Add( 0x01);
                dayProfileByteList.Add( 0x0A);             //Array Of 10

                for (byte j = 1; j < 11; j++)
                {
                    dayProfileByteList.Add( 0x02);
                    dayProfileByteList.Add( 0x03);


                    dayProfileByteList.Add( 0x09);
                    dayProfileByteList.Add( 0x04);

                    dayProfileByteList.Add( Convert.ToByte(gridnames[i - 1].Rows[j - 1].Cells["colStartHour"].Value));      //   Slot Start Hour
                    dayProfileByteList.Add( Convert.ToByte(gridnames[i - 1].Rows[j - 1].Cells["colStartMin"].Value));       //   Slot Start min
                    dayProfileByteList.Add( 0x00);
                    dayProfileByteList.Add( 0x00);


                    dayProfileByteList.Add( 0x09);
                    dayProfileByteList.Add( 0x06);

                    dayProfileByteList.Add( 0x00);
                    dayProfileByteList.Add( 0x00);
                    dayProfileByteList.Add( 0x0A);
                    dayProfileByteList.Add( 0x00);
                    dayProfileByteList.Add( 0x64);
                    dayProfileByteList.Add( 0xFF);

                    dayProfileByteList.Add( 0x12);
                    dayProfileByteList.Add( 0x00);

                    switch (Convert.ToString(gridnames[i - 1].Rows[j - 1].Cells["colTariff"].Value))
                    {
                        case "T1":
                            dayProfileByteList.Add( 0x01);
                            break;
                        case "T2":
                            dayProfileByteList.Add(0x02);
                            break;
                        case "T3":
                            dayProfileByteList.Add(0x03);
                            break;
                        case "T4":
                            dayProfileByteList.Add(0x04);
                            break;
                        case "T5":
                            dayProfileByteList.Add(0x05);
                            break;
                        case "T6":
                            dayProfileByteList.Add(0x06);
                            break;
                        case "T7":      //A.S. 20180603 //BRPL 7 slots
                            dayProfileByteList.Add(0x07);
                            break;
                        default:
                            dayProfileByteList.Add(0x00);
                            break;
                    }


                }
            }
            return dayProfileByteList;
        }

        private List<byte> GetSeasonProfileByte()
        {
            List<byte> SeasonProfileByteList = new List<byte>();
            SeasonProfileByteList.Add(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureSeason);
            SeasonProfileByteList.Add(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataLength_FutureSeason); 
            for (byte i = 1; i <= DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataLength_FutureSeason; i++)
            {
                byte strMonth ;
                byte strDay;

                SeasonProfileByteList.Add(0x02);
                SeasonProfileByteList.Add(0x03);          //structure of 3 

                SeasonProfileByteList.Add(0x09);
                SeasonProfileByteList.Add(0x01);

                SeasonProfileByteList.Add(Convert.ToByte(gridSeasonProfile.Rows[i - 1].Cells["colSeason"].Value));

                SeasonProfileByteList.Add(0x09);
                SeasonProfileByteList.Add(0x0C);

                SeasonProfileByteList.Add(0xFF);
                SeasonProfileByteList.Add(0xFF);
                // checking if month or day value is null put 255
                if(gridSeasonProfile.Rows[i - 1].Cells["colMonth"].Value == null || !Byte.TryParse(gridSeasonProfile.Rows[i - 1].Cells["colMonth"].Value.ToString(),out strMonth)) strMonth =255;
                if (gridSeasonProfile.Rows[i - 1].Cells["colDay"].Value == null || !Byte.TryParse(gridSeasonProfile.Rows[i - 1].Cells["colDay"].Value.ToString(), out strDay)) strDay = 255;

                SeasonProfileByteList.Add(Convert.ToByte(strMonth));       //   Season Start date 
                SeasonProfileByteList.Add(Convert.ToByte(strDay));
                SeasonProfileByteList.Add(0xFF);
                SeasonProfileByteList.Add(0xFF);
                SeasonProfileByteList.Add(0xFF);
                SeasonProfileByteList.Add(0xFF);
                SeasonProfileByteList.Add(0xFF);
                SeasonProfileByteList.Add(0x80);
                SeasonProfileByteList.Add(0x00);
                SeasonProfileByteList.Add(GenericRTC.SEASONPROFILEWRITE(objappSettings.GetMeterMode()).clockstatus);
                SeasonProfileByteList.Add(0x09);
                SeasonProfileByteList.Add(0x01);
                SeasonProfileByteList.Add(Convert.ToByte(gridSeasonProfile.Rows[i - 1].Cells["colSeason"].Value));
            }
            return SeasonProfileByteList;
        }

        private List<byte> GetWeekProfileByte()
        {
            List<byte> WeekProfileByteList = new List<byte>();

            WeekProfileByteList.Add(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureWeek);
            WeekProfileByteList.Add(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataLength_FutureWeek);          //Number of Week Profile
           

            for (byte i = 1; i < 5; i++)
            {
                WeekProfileByteList.Add( 0x02);
                WeekProfileByteList.Add( 0x08);

                WeekProfileByteList.Add( 0x09);
                WeekProfileByteList.Add( 0x01);
                WeekProfileByteList.Add( i);             //Number of Week profile 

                for (byte j = 1; j < 8; j++)
                {
                    WeekProfileByteList.Add( 0x11);

                    
                    string strval = "0";

                    // if null write 0 for week profile
                    if (gridWeekProfile.Rows[i - 1].Cells[j].Value != null)
                        strval = gridWeekProfile.Rows[i - 1].Cells[j].Value.ToString();

                    WeekProfileByteList.Add(Convert.ToByte(strval));      //day Id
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

            RTC_ISFormat rtc = GenericRTC.ClockWRITEBytes(objappSettings.GetMeterMode(), yearval, Convert.ToInt16(cmbMonth.Text), Convert.ToInt16(cmbDay.Text), Convert.ToInt16(cmbHrs.Text), Convert.ToInt16(cmbMin.Text));
            ActivationDateProfileByteList.Add(rtc.dayofweek);//day of week
            cmbDayOfWeek.Text = rtc.dayofweek.ToString("00");
            ActivationDateProfileByteList.Add(rtc.hour);  //hh
            ActivationDateProfileByteList.Add(rtc.minute);  //mm
            ActivationDateProfileByteList.Add(rtc.second);  //ss
            ActivationDateProfileByteList.Add(rtc.Hundreds); //hundredths

            ActivationDateProfileByteList.Add(0x80);
            ActivationDateProfileByteList.Add(0x00);
            ActivationDateProfileByteList.Add(rtc.clockstatus);//clockstatus

            return ActivationDateProfileByteList;


        }              

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblSave_Click(object sender, EventArgs e)
        {
            string touFileName = "E150DLMS_" + System.DateTime.Now.ToString("ddMMHHmmss");
            if (objappSettings.GetMeterMode() == 0) touFileName = "SM110_" + System.DateTime.Now.ToString("ddMMHHmmss");
            isDefaultClose = false;
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            try
            {
                if (!chkDay.Checked && !chkWeek.Checked && !chkSeason.Checked && !chkAct.Checked)
                {
                    MessageBox.Show("Select Atleast one Item To Save!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                if (!IsValidTOUData())
                {
                    return;
                }
                
                String strFileName;
                SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
                SaveFileDialog1.Filter = "TOU Files (*.tou)|*.tou|All Files (*.*)|*.*";
                SaveFileDialog1.FileName = touFileName;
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
                FileStream file1 = new FileStream(strFileName, FileMode.Create);
                StreamWriter wr1 = new StreamWriter(file1);

                string GetCommandValue = GetConfigurationCommandValue();
                string[] getTotalCommand = GetCommandValue.Split('\n');
                string dataValue = "<Info>," + "NV Map Code = E150-" + (getTotalCommand.Length).ToString("00") + ",</Info>";
                wr1.Write(dataValue + GetCommandValue);
                wr1.Close();
                file1.Close();
              
        }

        private string GetConfigurationCommandValue()
        {
            string CmdActiveDayProfile = "", CmdFutureDayProfile = "", CmdWeekProfile = "", CmdSeasonProfile = "", CmdFutureActivation = "";
            if (isDefaultClose || chkDay.Checked)
            {
                 CmdActiveDayProfile = "\n" + "<ActiveDayProfile>," + GetActiveDayProfileCommandValue() + ",</ActiveDayProfile>";
                 CmdFutureDayProfile = "\n" + "<FutureDayProfile>," + GetFutureDayProfileCommandValue() + ",</FutureDayProfile>";
            }
            if (isDefaultClose || chkWeek.Checked)
                if(!chkSingleTOUProfile.Checked)CmdWeekProfile = "\n" + "<WeekProfile>," + GetWeekProfileCommandValue() + ",</WeekProfile>";
            if (isDefaultClose || chkSeason.Checked)
                if (!chkSingleTOUProfile.Checked) CmdSeasonProfile = "\n" + "<SeasonProfile>," + GetSeasonProfileCommandValue() + ",</SeasonProfile>";
            if (isDefaultClose || chkAct.Checked) CmdFutureActivation = "\n" + "<FutureActivationDate>," + GetFutureActivationCommandValue() + ",</FutureActivationDate>";


            return ( CmdActiveDayProfile 
                   +  CmdFutureDayProfile 
                   + CmdWeekProfile 
                   +  CmdSeasonProfile 
                   +  CmdFutureActivation               
                   + "\n" + "</END>"
                  );
        }

        private string GetActiveDayProfileCommandValue()
        {
            string CmdDayProfile = string.Empty;
            List<byte> DayProfile = GetActiveDayProfileByte();
            int byteCnt = 0;
            while (byteCnt < DayProfile.Count)
            {
                CmdDayProfile += DayProfile[byteCnt].ToString("X").PadLeft(2, '0');
                byteCnt++;
            }
            byte noofTableCounts = (byte)(gridnames.Length / 2);

            return DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureDays)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureDays)
                + DLMSDataStracture.GetHexStringPatternByte(noofTableCounts)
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
            byte noofTableCounts = (byte)(gridnames.Length / 2);
            return DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationClassID)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationOBIS)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureDays)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureDays)
                + DLMSDataStracture.GetHexStringPatternByte(noofTableCounts)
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
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataType_FutureWeek)
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataLength_FutureWeek)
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
                + DLMSDataStracture.GetHexStringPatternByte(DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationDataLength_FutureSeason)
                + CmdSeasonProfile;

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
            if (!chkDay.Checked && !chkWeek.Checked && !chkSeason.Checked && !chkAct.Checked)
            {
                MessageBox.Show("Select Atleast one Item !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            System.DateTime tdate;
            tdate = DateTime.Now.Date.AddDays(+1);
            int gridCountStart = gridnames.Length / 2;
            //DataGridView[] gridnames = { gridTOUDay5, gridTOUDay6, gridTOUDay7, gridTOUDay8 };
            if (chkDay.Checked)
            {
                for (int gridCount = gridCountStart; gridCount <= gridnames.GetUpperBound(0); gridCount++)
                {
                    if (gridnames[gridCount].Rows[0].Cells["colTariff"].Value == null)
                    {
                        MessageBox.Show("Day Profile table can not be left blank.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        return false;
                    }

                }
            }
            if (chkSeason.Checked)
            {
                // Removed checks for null values in Season table
                // Date: 9-02-15
                // By: Mohsin Raza

                // Removed all checks associtaed with null values Season
                /*for (int rowCount = 0; rowCount < gridSeasonProfile.RowCount; rowCount++)
                {
                    if (gridSeasonProfile.Rows[rowCount].Cells["colMonth"].Value == null)
                    {
                        MessageBox.Show("Season Profile table can not be left blank.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        return false;
                    }
                }*/
            }
            if (chkWeek.Checked)
            {
                // Removed checks for null values in week table
                // Date: 9-02-15
                // By: Mohsin Raza

               /* for (int rowCount = 0; rowCount < gridWeekProfile.RowCount; rowCount++)
                {

                    for (int colCount = 1; colCount < gridWeekProfile.ColumnCount; colCount++)
                    {
                        if (gridWeekProfile.Rows[rowCount].Cells[colCount].Value == null)
                        {
                            MessageBox.Show("Week Profile table can not be left blank.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            return false;
                        }
                    }
                }*/
            }
            if (chkAct.Checked)
            {
                yearEnd = Convert.ToInt16(String.Format("{0:yyyy}", DateTime.Now)) + 10;
                yearstart = Convert.ToInt16(String.Format("{0:yyyy}", DateTime.Now)) - 4;
                if (!TextValueDataFormatCheck(cmbDay,31,1)) return false;
                if (!TextValueDataFormatCheck(cmbMonth,12,1)) return false;
                if (!TextValueDataFormatCheck(cmbYear, yearEnd, yearstart)) return false;

                var lastDayOfMonth = DateTime.DaysInMonth(Convert.ToInt16(cmbYear.Text), Convert.ToInt16(cmbMonth.Text));
                if (Convert.ToInt16(cmbDay.Text) > lastDayOfMonth)
                {
                    MessageBox.Show("Date Should be <= " + lastDayOfMonth.ToString("00")  + " For Selected Month !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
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
            string strFileName = AppDomain.CurrentDomain.BaseDirectory + "E150.tou";
            if (!IsValidTOUData())
            {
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
                INITGridStruct();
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
                if (strFileData.IndexOf("E150") <= 0)
                {
                    MessageBox.Show("Invalid File Selected! Please Select Valid E150 Meter *.tou File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                string[] dataPacket = strFileData.Split(',');
                if (dataPacket.Length <= 0)
                {
                    MessageBox.Show("Invalid/ Blank File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                if (dataPacket[1].IndexOf("E150") < 0)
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
                if (inpPra.IndexOf("<ActiveDayProfile>") >= 0) return (int)DLMSDataStracture.TOUConfigStruct.ActiveDayProfile;
                else if (inpPra.IndexOf("<FutureDayProfile>") >= 0) return (int)DLMSDataStracture.TOUConfigStruct.FutureDayProfile;
                else if (inpPra.IndexOf("<WeekProfile>") >= 0) return (int)DLMSDataStracture.TOUConfigStruct.WeekProfile;
                else if (inpPra.IndexOf("<SeasonProfile>") >= 0) return (int)DLMSDataStracture.TOUConfigStruct.SeasonProfile;
                else if (inpPra.IndexOf("<FutureActivationDate>") >= 0) return (int)DLMSDataStracture.TOUConfigStruct.FutureActivationDate;               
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
                if (paraType == 0 || paraType == 1 || paraType == 2 || paraType == 3) valdataStart = 11;
                List<byte> paradata = new List<byte>();
                paradata = DLMSDataStracture.GetByteFromHexStringPattern(ConfigData).ToList();
                int prefixByte = 0;
                DisplayParameterList objdispara = new DisplayParameterList();
                Dictionary<string, int> displayPara = objdispara.GetDisplayParameterList();
                while (prefixByte++ < valdataStart) paradata.RemoveAt(0);
                switch (paraType)
                {
                    case (int)DLMSDataStracture.TOUConfigStruct.ActiveDayProfile:
                        if (paradata[1] == 0x01) chkSingleTOUProfile.Checked = true;
                        else chkSingleTOUProfile.Checked = false;
                        FillDayProfileParameters(paradata.ToArray(), DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_ActiveDays);
                        chkDay.Checked = true;
                        break;
                    case (int)DLMSDataStracture.TOUConfigStruct.FutureDayProfile:
                        if (paradata[1] == 0x01) chkSingleTOUProfile.Checked = true;
                        else chkSingleTOUProfile.Checked = false;
                        FillDayProfileParameters(paradata.ToArray(), DLMSDataStracture.TOUConfigurationDataStracture.TOUConfigurationValueAttribute_FutureDays);
                        chkDay.Checked = true;
                        break;
                    case (int)DLMSDataStracture.TOUConfigStruct.WeekProfile:
                        if (!chkSingleTOUProfile.Checked) { FillWeekProfileParameters(paradata.ToArray()); chkWeek.Checked = true; }
                        break;
                    case (int)DLMSDataStracture.TOUConfigStruct.SeasonProfile:
                        if (!chkSingleTOUProfile.Checked){ FillSeasonProfileParameters(paradata.ToArray());chkSeason.Checked = true; }
                        break;
                    case (int)DLMSDataStracture.TOUConfigStruct.FutureActivationDate:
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

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (!chkDay.Checked && !chkWeek.Checked && !chkSeason.Checked && !chkAct.Checked)
            {
                MessageBox.Show("Select Atleast one TOU Profile To Reset !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            ResetSelectedTOUProfileScreen();
            if (rdFuture.Checked) lblWrite.Enabled = true;
            objLI.DisplayStatusMsg("Selected TOU Profile Resets Successfully !", false);


        }

        private bool ResetSelectedTOUProfileScreen()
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
                 
                if (chkDay.Checked) GetTOUGridcolumns();
                if (chkWeek.Checked) GetDayTableColumns();
                if (chkSeason.Checked) GetActivationDates();
                if (chkAct.Checked)
                {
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

      
        private void cmbDay_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void cmbMonth_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) ){ }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void cmbYear_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)){ }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void chkDay_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkSingleTOUProfile_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSingleTOUProfile.Checked) 
            {
               chkTOUAll.Checked = false; chkTOUAll.Enabled = false; chkWeek.Checked = false; chkWeek.Enabled = false; chkSeason.Checked = false; chkSeason.Enabled = false;
               gridnames = new DataGridView[] { gridTOUDay1, gridTOUDay5 };
            }
            else 
            { 
                chkTOUAll.Enabled = true; chkWeek.Enabled = true; chkSeason.Enabled = true;
                gridnames = new DataGridView[] { gridTOUDay1, gridTOUDay2, gridTOUDay3, gridTOUDay4, gridTOUDay5, gridTOUDay6, gridTOUDay7, gridTOUDay8 };
               
            }
            INITGridStruct();
            if (rdFuture.Checked) lblWrite.Enabled = true;
        }

      

    }
}
