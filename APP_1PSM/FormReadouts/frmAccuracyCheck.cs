using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using Utilities;
using System.Xml.Linq;
using System.Xml.XPath;
using SerialCommunication;
using ApplicationInterface;
namespace App_1Phase
{
    public partial class frmAccuracyCheck : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        AppSettings objappSettings = new AppSettings();
        SerialComm objserial = new SerialComm();
        LayerInterface objLI = new LayerInterface();
        bool IsTestAborted= false;
        DateTime testStartstamp;
        byte[] AccuCHeckOBIS;
        public frmAccuracyCheck()
        {
            InitializeComponent();
            AccuCHeckOBIS = DLMSDataStracture.ReadoutDataStracture.MeterAccuracyCheckOBIS_Value;
            int meterModelType = objappSettings.GetMeterMode();
            if (meterModelType == (int)LayerInterface.MeterTypeInfo.MicroStar_DLMS || meterModelType == (int)LayerInterface.MeterTypeInfo.SAPPHIRE || meterModelType == (int)LayerInterface.MeterTypeInfo.SAPPHIRE_S2) AccuCHeckOBIS = DLMSDataStracture.ReadoutDataStracture.MeterAccuracyCheckOBIS_Value_NONAMI; //1P & 3P Non AMI
        }

        private void frmAccuracyCheck_Load(object sender, EventArgs e)
        {
            for (int testcount = 0; testcount < 60; testcount++)
            {
                cmbTestDuration.Items.Add(testcount+1);
            }
            cmbTestDuration.SelectedIndex = 0;
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {

            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                IsTestAborted = false;
                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();
                btnStart.Enabled = false;
                btnClose.Enabled = false;
                btnAbort.Enabled = true;
                cmbTestDuration.Enabled = false;
                if (!objLI.ConnectToMeter()) return;
                //-----------------Capture Object-------------------
                if (!objLI.ReadBlockFromMeter(AccuCHeckOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) return;
                if (!FillObjectInGrid(GlobalObjects.objCOSEMLIB.BlockBuffer)) { objLI.DisplayStatusMsg("Data Display Error!", true); return; }
                //--------------------Read Data------------------------------
                if (!objLI.ReadBlockFromMeter(AccuCHeckOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) return;
                if (!FillDataInGrid(GlobalObjects.objCOSEMLIB.BlockBuffer,0)) { objLI.DisplayStatusMsg("Data Display Error!", true); return; }
                if (!ApplyInstanatScalarUnit(0)) return;
                objLI.AssociationDisconnect();
                testStartstamp = DateTime.Now;
                while (true)
                {
                    TimeSpan ts = testStartstamp.AddMinutes(Convert.ToInt32(cmbTestDuration.Text)) - DateTime.Now;
                    if (ts.TotalSeconds <= 1) { break; }
                    else objLI.DisplayStatusMsg("Elapsed Time : " + Convert.ToInt32(ts.TotalSeconds).ToString() + " Seconds...", false);
                    Application.DoEvents();
                    Thread.Sleep(500);
                    Application.DoEvents();
                    if (IsTestAborted) { objLI.DisplayStatusMsg("Test Aborted !", true); break; }
                    Application.DoEvents();
                }
                if (!IsTestAborted)
                {
                    //--------------------Read Data------------------------------
                    if (!objLI.ConnectToMeter()) return;
                if (!objLI.ReadBlockFromMeter(AccuCHeckOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) return;
                if (!FillDataInGrid(GlobalObjects.objCOSEMLIB.BlockBuffer,1)) { objLI.DisplayStatusMsg("Data Display Error!", true); return; }
                if (!ApplyInstanatScalarUnit(1)) return;
                GetDeltaValue();
                }
                //objLI.DisplayStatusMsg("Reading Completed !", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                btnStart.Enabled = true;
                btnClose.Enabled = true;
                cmbTestDuration.Enabled = true;
                 btnAbort.Enabled = true;
            }
        }
        private void GetDeltaValue()
        {
            try
            {
                Decimal initiareading, finalreading;
                for (int rcnt = 0; rcnt < dgvAccuracyCheckProfile.Rows.Count; rcnt++)
                {
                    if (decimal.TryParse(dgvAccuracyCheckProfile.Rows[rcnt].Cells["colInitialReading"].Value.ToString(), out initiareading))
                    {
                        if (decimal.TryParse(dgvAccuracyCheckProfile.Rows[rcnt].Cells["colFinalReading"].Value.ToString(), out finalreading))
                        {
                            dgvAccuracyCheckProfile.Rows[rcnt].Cells["colDeltaValue"].Value = (finalreading - initiareading).ToString();
                        }
                    
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
             
         
        }
        private bool FillObjectInGrid(byte[] Blockdata)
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

                dgvAccuracyCheckProfile.RowCount = 0;
                dgvAccuracyCheckProfile.DataSource = null;

                nByteIndex++;       // Array 01
                capture_object_definition = Blockdata[nByteIndex];
                for (i = 0; i < capture_object_definition; i++)
                {
                    dgvAccuracyCheckProfile.Rows.Add();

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

                    //dgvAccuracyCheckProfile.Rows[nRowIndex].Cells["colSNo"].Value = i + 1;
                    //dgvAccuracyCheckProfile.Rows[nRowIndex].Cells["colClass"].Value = nClassID;
                    //dgvAccuracyCheckProfile.Rows[nRowIndex].Cells["colObis"].Value = data;

                    //dgvAccuracyCheckProfile.Rows[nRowIndex].Cells["colAttribute"].Value = attribute_index;
                    dgvAccuracyCheckProfile.Rows[nRowIndex].Cells["colOBIS"].Value = data;
                    data = ServiceClass.ServiceInstance.ConvertObisCode(data, 10);
                    dgvAccuracyCheckProfile.Rows[nRowIndex].Cells["colParameter"].Value = ServiceClass.ServiceInstance.GetObisNameFromObisCode(nClassID, data, attribute_index);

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

        private bool FillDataInGrid(byte[] Blockdata,int ValuePhase)
        {
            try
            {
                string data = string.Empty;
                int capture_object_definition;
                string[] datavalue = new string[2];
                //int attribute_index;
                int i = 0;
                int nRowIndex = 0;
                //int nClassID = 0;
                int nByteIndex = 0;
                nByteIndex++;       // Array 01
                nByteIndex++;       // Array 01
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
                    if (ValuePhase == 0) dgvAccuracyCheckProfile.Rows[nRowIndex].Cells["colInitialReading"].Value = data;
                    else dgvAccuracyCheckProfile.Rows[nRowIndex].Cells["colFinalReading"].Value = data;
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

        private bool ApplyInstanatScalarUnit(int ValuePhase)
        {
            string valueStage = "colInitialReading";
            try
            {
                if (dgvAccuracyCheckProfile.RowCount == 0 || dgvAccuracyCheckProfile.Rows[0].Cells[valueStage].Value == null)
                {
                    MessageBox.Show("No data Available.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                string[] resultArr = new string[2];
                string path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ScalarFile_AccuracyCheck;
                if (System.IO.File.Exists(path) == false)
                {
                    MessageBox.Show("Please First Read Scaler Profile.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
                if (ValuePhase == 0) valueStage = "colInitialReading";
                else valueStage = "colFinalReading";
                for (int i = 0; i < dgvAccuracyCheckProfile.RowCount; i++)
                {
                   
                    resultArr = ServiceClass.ServiceInstance.GetScaleAndUnitsFromXMLFile("3", dgvAccuracyCheckProfile.Rows[i].Cells["colOBIS"].Value.ToString(), "3", path);

                    //if (resultArr[0].Length >= 10) continue;
                    // As discussed on 04-12-2014 

                    dgvAccuracyCheckProfile.Rows[i].Cells[valueStage].Value = ServiceClass.ServiceInstance.AllignData(dgvAccuracyCheckProfile.Rows[i].Cells[valueStage].Value.ToString(), Convert.ToInt32(resultArr[0]));
                   // dgvAccuracyCheckProfile.Rows[i].Cells[valueStage].Value += " " + resultArr[1];
                }
                return true;
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message + "\n\n" + "Applying Scalar & Unit Error !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
        }       

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAbort_Click(object sender, EventArgs e)
        {
            IsTestAborted = true;
            Application.DoEvents();
            btnAbort.Enabled = false;
        }
    }
}
