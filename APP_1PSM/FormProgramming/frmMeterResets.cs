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
using ApplicationInterface;
namespace App_1Phase
{
    public partial class frmMeterResets : Form
    {
        AppSettings objappSettings = new AppSettings(); 
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        bool flgIs1Phase = false;
        public frmMeterResets(bool is1Phase)
        {
            InitializeComponent();
            flgIs1Phase = is1Phase;


            //if (objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH || objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.MicroStar_DLMS)
            //{                             
            //    chkBoxBillingData.Text = "Billing";
            //    chkBoxEnergy.Text = "Energy";
             
            //    chkSWBilling.Visible = false;
            //    SWBillingNO.Visible = false;
            //    SWBillingYES.Visible = false;

            //    chkResetBatteryCounts.Visible = false;
            //    BatteryCountNO.Visible = false;
            //    BatteryCountYES.Visible = false;
            //    if (objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.SAPPHIRE)
            //    {
            //        chkResetBatteryCounts.Visible = false;
            //        BatteryCountNO.Visible = false;
            //        BatteryCountYES.Visible = false;
            //        return;
            //    }
            //    if (objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH)
            //    { 
            //        chkResetLowBatt.Visible = false;
            //        ResetLowBattNO.Visible = false;
            //        ResetLowBattYES.Visible = false;
            //        return;
            //    }
            //    chkBoxMD.Visible = false;
            //    MDNo.Visible = false;
            //    MDYes.Visible = false;
            //}
        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void frmResets_Load(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add("Reset Energy", false, "");
            dataGridView1.Rows.Add("Reset Billing", false, "");
            dataGridView1.Rows.Add("Software Billing", false, "");
            dataGridView1.Rows.Add("Reset Demand", false, "");
            dataGridView1.Rows.Add("Reset Tamper", false, "");
            dataGridView1.Rows.Add("Reset Daily Profile", false, "");
            dataGridView1.Rows.Add("Reset Load Profile", false, "");           
            if (objappSettings.GetMeterMode() != (int)LayerInterface.MeterTypeInfo.SAPPHIRE) dataGridView1.Rows.Add("Reset Low Batt", false, "");
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE) dataGridView1.Rows.Add("Reset Battery Counters", false, "");
            dataGridView1.Rows.Add("Reset ALL", false, "");
            if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2) dataGridView1.Rows.Add("Partial Data Reset", false, "");
            ScreenReset();
        }

        private bool IsAnyOptionSelected()
        {
            //bool hasSelected = false;
            //Control.ControlCollection objselectedOption = this.grpRestoptions.Controls;
            //foreach (Control C in objselectedOption)
            //{
            //    try
            //    {
            //        if (((CheckBox)C).Checked) hasSelected = true;
            //    }
            //    catch (Exception)
            //    {
            //    }
            //}
            //return hasSelected;

            var collection = this.dataGridView1.Rows;
            int rowsIndex = 0;
            int clearRowsIndex = 0;
            foreach (DataGridViewRow row in collection)
            {
                dataGridView1.Rows[clearRowsIndex].Cells[2].Value = "";
                dataGridView1.Rows[clearRowsIndex++].Cells[2].Style.BackColor = Color.White;  
                if((bool)row.Cells[1].Value)rowsIndex++;               
                 
            }
            if (rowsIndex > 0) return true;
            return false;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkBoxResetAll_Click(object sender, EventArgs e)
        {
             
            //if (chkBoxResetAll.Checked == true)
            //{
            //    chkBoxEnergy.Checked = false;
            //    chkBoxEnergy.Enabled = false;

            //    chkBoxBillingData.Checked = false;
            //    chkBoxBillingData.Enabled = false;

            //    chkBoxLoadSurvey.Checked = false;
            //    chkBoxLoadSurvey.Enabled = false;

            //    chkResetLowBatt.Checked = false;
            //    chkResetLowBatt.Enabled = false;                

            //    chkBoxMD.Checked = false;
            //    chkBoxMD.Enabled = false;

            //    chkBoxTamper.Checked = false;
            //    chkBoxTamper.Enabled = false;

            //    chkBoxDailySurvey.Checked = false;
            //    chkBoxDailySurvey.Enabled = false;
            //}
            //else
            //{
            //    chkBoxEnergy.Enabled = true;
            //    chkBoxEnergy.Checked = false;

            //    chkBoxBillingData.Enabled = true;
            //    chkBoxBillingData.Checked = false;

            //    chkBoxLoadSurvey.Enabled = true;
            //    chkBoxLoadSurvey.Checked = false;

            //    chkResetLowBatt.Enabled = true;
            //    chkResetLowBatt.Checked = false;

            //    chkBoxMD.Enabled = true;
            //    chkBoxMD.Checked = false;

            //    chkBoxTamper.Enabled = true;
            //    chkBoxTamper.Checked = false;

            //    chkBoxDailySurvey.Checked = false;
            //    chkBoxDailySurvey.Enabled = true;
            //}
       
        }

        private void btnSoftwareResets_Click(object sender, EventArgs e)
        {
            
            try
            {
                if (!IsAnyOptionSelected())
                {
                    MessageBox.Show("Select Atleast One Option from Software Reset options To Execute!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return;
                }
                if (MessageBox.Show("Do You Want To Reset Data. ", "DLMS-PT", MessageBoxButtons.YesNo, MessageBoxIcon.Warning).Equals(DialogResult.No))
                {
                    return;
                }
                ScreenReset();                
                grpRestoptions.Enabled = false;
                btnSoftwareResets.Enabled = false;
                bool isSmartMeter=false;
                btnCancel.Enabled = false;
                dataGridView1.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                if (objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_3PH || objappSettings.GetMeterMode() == (int)LayerInterface.MeterTypeInfo.Smart_Meter_1PH) isSmartMeter = true;
                List<byte> ResetBytes = new List<byte> { 0x00 };
                byte ResetDataType = DLMSDataStracture.ResetDataStracture.ResetDataType;
                byte ResetDataLength = DLMSDataStracture.ResetDataStracture.ResetDataLength;
                if (isSmartMeter)
                {
                    ResetBytes = new List<byte> { 0x00, 0x01 };
                    ResetDataType = DLMSDataStracture.ResetDataStracture.ResetDataType_Falcon2;
                    ResetDataLength = DLMSDataStracture.ResetDataStracture.ResetDataLength_Falcon2;
                }
                Application.DoEvents();
                 if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                
                var collection = this.dataGridView1.Rows;
                int rowsIndex = 0;
                foreach (DataGridViewRow row in collection)
                {
                    rowsIndex++;
                    string Paravalue = row.Cells[0].Value.ToString();
                    bool paraStatus = (bool)row.Cells[1].Value;
                    if (!paraStatus) continue;               
                    switch (Paravalue)
                    {
                        case "Reset Energy" :
                            objLI.DisplayStatusMsg("Resetting Energy...", false);
                            dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Resetting.."; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Yellow;
                            Application.DoEvents();
                            if (!objLI.WriteDataToMeter(DLMSDataStracture.ResetDataStracture.ResetValueAttribute, DLMSDataStracture.ResetDataStracture.ResetEnergyOBIS, DLMSDataStracture.ResetDataStracture.ResetClassID, ResetDataType,ResetDataLength, ResetBytes, DLMSDataStracture.DataStractureRequest.ActionRequest_Normal)) { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Fail"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Red; }
                            else { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Pass"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Green; }
                            break;
                        case "Reset Billing":
                            objLI.DisplayStatusMsg("Resetting Billing...", false);
                            dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Resetting.."; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Yellow;
                            Application.DoEvents();
                            if (!objLI.WriteDataToMeter(DLMSDataStracture.ResetDataStracture.ResetValueAttribute, DLMSDataStracture.ResetDataStracture.ResetBillingOBIS, DLMSDataStracture.ResetDataStracture.ResetClassID, ResetDataType,ResetDataLength, ResetBytes, DLMSDataStracture.DataStractureRequest.ActionRequest_Normal)) { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Fail"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Red; }
                            else { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Pass"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Green; }
                            break;
                        case "Reset Demand":
                            objLI.DisplayStatusMsg("Resetting Demand...", false);
                            dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Resetting.."; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Yellow;
                            Application.DoEvents();
                            byte[] restOBIS= DLMSDataStracture.ResetDataStracture.ResetMDOBIS;
                            if (isSmartMeter) restOBIS = DLMSDataStracture.ResetDataStracture.MDResetsOBIS_Falcon;
                            if (!objLI.WriteDataToMeter(DLMSDataStracture.ResetDataStracture.ResetValueAttribute, restOBIS, DLMSDataStracture.ResetDataStracture.ResetClassID, ResetDataType,ResetDataLength, ResetBytes, DLMSDataStracture.DataStractureRequest.ActionRequest_Normal)) { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Fail"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Red; }
                            else { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Pass"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Green; }
                            break;
                        case "Reset Tamper":
                            objLI.DisplayStatusMsg("Resetting Tamper...", false);
                            dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Resetting.."; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Yellow;
                            Application.DoEvents();
                            if (!objLI.WriteDataToMeter(DLMSDataStracture.ResetDataStracture.ResetValueAttribute, DLMSDataStracture.ResetDataStracture.ResetTamperOBIS, DLMSDataStracture.ResetDataStracture.ResetClassID, ResetDataType,ResetDataLength, ResetBytes, DLMSDataStracture.DataStractureRequest.ActionRequest_Normal)) { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Fail"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Red; }
                            else { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Pass"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Green; }
                            break;
                        case "Reset Daily Profile":
                            objLI.DisplayStatusMsg("Resetting Daily Profile...", false);
                            dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Resetting.."; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Yellow;
                            Application.DoEvents();
                            if (!objLI.WriteDataToMeter(DLMSDataStracture.ResetDataStracture.ResetValueAttribute, DLMSDataStracture.ResetDataStracture.ResetDailySurveyOBIS, DLMSDataStracture.ResetDataStracture.ResetClassID, ResetDataType,ResetDataLength, ResetBytes, DLMSDataStracture.DataStractureRequest.ActionRequest_Normal)) { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Fail"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Red; }
                            else { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Pass"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Green; }
                            break;
                        case "Reset Load Profile":
                            objLI.DisplayStatusMsg("Resetting Load Profile...,May take long time", false);
                            dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Resetting.."; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Yellow;
                            Application.DoEvents();
                            if (!objLI.WriteDataToMeter(DLMSDataStracture.ResetDataStracture.ResetValueAttribute, DLMSDataStracture.ResetDataStracture.ResetLoadSurveyOBIS, DLMSDataStracture.ResetDataStracture.ResetClassID, ResetDataType,ResetDataLength, ResetBytes, DLMSDataStracture.DataStractureRequest.ActionRequest_Normal)) { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Fail"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Red; }
                            else { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Pass"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Green; }
                            break;
                        case "Reset Low Batt":
                            objLI.DisplayStatusMsg("Resetting Low Batt...", false);
                            dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Resetting.."; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Yellow;
                            Application.DoEvents();
                            if (!objLI.WriteDataToMeter(DLMSDataStracture.ResetDataStracture.ResetValueAttribute, DLMSDataStracture.ResetDataStracture.ResetLowBattOBIS, DLMSDataStracture.ResetDataStracture.ResetClassID, ResetDataType,ResetDataLength, ResetBytes, DLMSDataStracture.DataStractureRequest.ActionRequest_Normal)) { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Fail"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Red; }
                            else { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Pass"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Green; }
                            break;
                        case "Reset Battery Counters":
                            objLI.DisplayStatusMsg("Resetting Battery Counters...", false);
                            dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Resetting.."; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Yellow;
                            Application.DoEvents();
                            if (!objLI.WriteDataToMeter(DLMSDataStracture.ResetDataStracture.ResetValueAttribute, DLMSDataStracture.ResetDataStracture.ResetBatteryCounterResetOBIS, DLMSDataStracture.ResetDataStracture.ResetClassID, ResetDataType,ResetDataLength, ResetBytes, DLMSDataStracture.DataStractureRequest.ActionRequest_Normal)) { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Fail"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Red; }
                            else { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Pass"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Green; }
                            break;
                        case "Reset ALL":
                            objLI.DisplayStatusMsg("Resetting ALL Data..., May take long time", false);
                            dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Resetting.."; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Yellow;
                            Application.DoEvents();
                            if (!objLI.WriteDataToMeter(DLMSDataStracture.ResetDataStracture.ResetValueAttribute, DLMSDataStracture.ResetDataStracture.ResetALLOBIS, DLMSDataStracture.ResetDataStracture.ResetClassID, ResetDataType,ResetDataLength, ResetBytes, DLMSDataStracture.DataStractureRequest.ActionRequest_Normal)) { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Fail"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Red; }
                            else { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Pass"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Green; }
                            break;
                        case "Software Billing":
                            objLI.DisplayStatusMsg("Resetting Software Billing...", false);
                            dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Resetting.."; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Yellow;
                            Application.DoEvents();
                            if (!objLI.WriteDataToMeter(DLMSDataStracture.ResetDataStracture.ResetValueAttribute, DLMSDataStracture.ResetDataStracture.MDResetsOBIS, DLMSDataStracture.ResetDataStracture.ResetClassID, ResetDataType,ResetDataLength, ResetBytes, DLMSDataStracture.DataStractureRequest.ActionRequest_Normal)) { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Fail"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Red; }
                            else { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Pass"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Green; }
                            break;
                        case "Partial Data Reset":
                            ResetBytes = new List<byte> { 0x02 }; // Applicable for Sapphire S2 only
                            objLI.DisplayStatusMsg("Resetting ALL Data...", false);
                            dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Resetting.."; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Yellow;
                            Application.DoEvents();
                            if (!objLI.WriteDataToMeter(DLMSDataStracture.ResetDataStracture.ResetValueAttribute, DLMSDataStracture.ResetDataStracture.ResetALLOBIS, DLMSDataStracture.ResetDataStracture.ResetClassID, ResetDataType, ResetDataLength, ResetBytes, DLMSDataStracture.DataStractureRequest.ActionRequest_Normal)) { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Fail"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Red; }
                            else { dataGridView1.Rows[rowsIndex - 1].Cells[2].Value = "Pass"; dataGridView1.Rows[rowsIndex - 1].Cells[2].Style.BackColor = Color.Green; }
                            break;
                    }
                    Application.DoEvents();
                    Application.DoEvents();
                    Application.DoEvents();
                }
               objLI.DisplayStatusMsg("Reset Command Executed !", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpRestoptions.Enabled = true;
                btnSoftwareResets.Enabled = true;
                dataGridView1.Enabled = true;
                btnCancel.Enabled = true;
               
            }
        }

        private void ScreenReset()
        {            
 
            EnergyNo.Visible = false;
            EnergyYes.Visible = false;
            LSNO.Visible = false;
            LSYES.Visible = false;
            DSNO.Visible = false;
            DSYES.Visible = false;
            MDNo.Visible = false;
            MDYes.Visible = false;
            TamperNO.Visible = false;
            TamperYES.Visible = false;
            BillingNo.Visible = false;
            BillingYes.Visible = false;
            BatteryCountNO.Visible = false;
            BatteryCountYES.Visible = false;
            ResetAllNo.Visible = false;
            ResetAllYes.Visible = false;
            SWBillingNO.Visible = false;
            SWBillingYES.Visible = false;
            ResetLowBattNO.Visible = false;
            ResetLowBattYES.Visible = false;
        }

       
    }
}
