using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Utilities;
using ApplicationInterface;
namespace App_1Phase
{
    public partial class frmScalarUnitReadout : Form
    {

        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        AppSettings objappSettings = new AppSettings();
        LayerInterface objLI = new LayerInterface();
        byte[] HDLCCommand = new byte[200];        
        string data = string.Empty;
        string recreadoptions = string.Empty;
        string selectedProfile = string.Empty;

        public frmScalarUnitReadout(string readoptions)
        {
            InitializeComponent();
            recreadoptions = readoptions;
            this.Text = recreadoptions;
        }

        private void ScalarUnitReadOut_Load(object sender, EventArgs e)
        {
            cmbBoxScalarUnit.SelectedIndex = 0;
            if (recreadoptions == "Capture objects") { dgvInstantScalar.ColumnCount = 5; lblReadData.Visible = false; tssReadScalar.Visible = false; cmbBoxScalarUnit.Items.Add("Name Plate"); }
             FillDefaultScalarObject(cmbBoxScalarUnit.SelectedIndex);
        } 

        private void ReadScalarObject()
        {
           dgvInstantScalar.Rows.Clear();
            try
            {
                ts_ActionControl.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                if (!objLI.ReadBlockFromMeter(GetSelectedScalarObjectOBIS(), lstboxobject, "0", 1M, DLMSDataStracture.ScalUnitDataStracture.ScalUnitClassID, DLMSDataStracture.ScalUnitDataStracture.ScalUnitValueAttribute_Object, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) return;
                DisplayDataInGrid(GlobalObjects.objCOSEMLIB.BlockBuffer);
                objLI.DisplayStatusMsg("Reading Object Completed !", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                ts_ActionControl.Enabled = true;
            }
        }

        private void ReadReadoutObject()
        {
            dgvInstantScalar.Rows.Clear();
            try
            {
                ts_ActionControl.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                if (!objLI.ReadBlockFromMeter(GetSelectedReadoutObjectOBIS(), lstboxobject, "0", 1M, DLMSDataStracture.ScalUnitDataStracture.ScalUnitClassID, DLMSDataStracture.ScalUnitDataStracture.ScalUnitValueAttribute_Object, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) return;
                DisplayDataInGrid(GlobalObjects.objCOSEMLIB.BlockBuffer);
                GenerateobjectXML();
                objLI.DisplayStatusMsg("Reading Completed !", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                ts_ActionControl.Enabled = true;
            }
        }

        private void ReadScalarUnitData()
        {
            
            try
            {
                ts_ActionControl.Enabled = false;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                if (!objLI.ReadBlockFromMeter(GetSelectedScalarObjectOBIS(), lstboxobject, "0", 1M, DLMSDataStracture.ScalUnitDataStracture.ScalUnitClassID, DLMSDataStracture.ScalUnitDataStracture.ScalUnitValueAttribute_Data, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) return;
                DisplayUnit(GlobalObjects.objCOSEMLIB.BlockBuffer);
                GenerateScalarUnitXML();
                objLI.DisplayStatusMsg("Reading Completed !", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                ts_ActionControl.Enabled = true;
            }

        }

        private byte[] GetSelectedScalarObjectOBIS()
        {
            byte[] selectedOBIS = new byte[6];
            switch(cmbBoxScalarUnit.SelectedIndex)
            {
                case 0: 
                    selectedOBIS=DLMSDataStracture.ScalUnitDataStracture.InstantScalUnitOBIS;
                    break;
                case 1:
                    selectedOBIS = DLMSDataStracture.ScalUnitDataStracture.BillingScalUnitOBIS;
                    break;
                case 2:
                    selectedOBIS = DLMSDataStracture.ScalUnitDataStracture.TamperScalUnitOBIS;
                    break;
                case 3:
                    selectedOBIS = DLMSDataStracture.ScalUnitDataStracture.LoadSurveyScalUnitOBIS;
                    break;
                case 4:
                    selectedOBIS = DLMSDataStracture.ScalUnitDataStracture.DailyProfileScalUnitOBIS;
                    break;
                case 5:
                    selectedOBIS = DLMSDataStracture.ScalUnitDataStracture.LoadSwitchScalUnitOBIS;
                    break;
                case 6:
                    selectedOBIS = DLMSDataStracture.ScalUnitDataStracture.TamperScalUnitOBIS_UtilitySpecificEvents;
                    break;
                case 7:
                    int meterModelType = objappSettings.GetMeterMode();
                    if (meterModelType == 1 || meterModelType == 4) selectedOBIS = DLMSDataStracture.ScalUnitDataStracture.MeterAccuracyCheckOBIS_NONAMI;
                    else selectedOBIS = DLMSDataStracture.ScalUnitDataStracture.MeterAccuracyCheckOBIS;
                    break;
            }
            return selectedOBIS;
        }

        private byte[] GetSelectedReadoutObjectOBIS()
        {
            byte[] selectedOBIS = new byte[6];
            switch (cmbBoxScalarUnit.SelectedIndex)
            {
                case 0:
                    selectedOBIS = DLMSDataStracture.ReadoutDataStracture.InstantReadoutOBIS;
                    break;
                case 1:
                    selectedOBIS = DLMSDataStracture.ReadoutDataStracture.BillingReadoutOBIS;
                    break;
                case 2:
                    selectedOBIS = DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment2;
                    break;
                case 3:
                    selectedOBIS = DLMSDataStracture.ReadoutDataStracture.LoadSurveyReadoutOBIS;
                    break;
                case 4:
                    selectedOBIS = DLMSDataStracture.ReadoutDataStracture.DailySurveyReadoutOBIS;
                    break;
                case 5:
                    selectedOBIS = DLMSDataStracture.ReadoutDataStracture.LoadSwitchReadoutOBIS;
                    break;
                case 6:
                    selectedOBIS = DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment12_UtilitySpecefic;
                    break;
                case 7:
                    int meterModelType = objappSettings.GetMeterMode();
                    if (meterModelType == 1 || meterModelType == 4) selectedOBIS = DLMSDataStracture.ReadoutDataStracture.MeterAccuracyCheckOBIS_Value_NONAMI;
                    else selectedOBIS = DLMSDataStracture.ReadoutDataStracture.MeterAccuracyCheckOBIS_Value;
                    break;
                case 8:
                    selectedOBIS = DLMSDataStracture.ReadoutDataStracture.NamePlateReadoutOBIS;
                    break;
                
            }
            return selectedOBIS;
        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void DisplayDataInGrid(byte[] Blockdata)
        {
            string data = string.Empty;
            int capture_object_definition;
            int attribute_index;
            int i = 0;
            int nRowIndex = 0;
            int nClassID = 0;
            int nByteIndex = 0;

            nByteIndex++;       // Array 01
            capture_object_definition = Blockdata[nByteIndex];

            for (i = 0; i < capture_object_definition; i++)
            {
                dgvInstantScalar.Rows.Add();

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

                dgvInstantScalar.Rows[nRowIndex].Cells["colSNo"].Value = i + 1;
                dgvInstantScalar.Rows[nRowIndex].Cells["colClass"].Value = nClassID;
                dgvInstantScalar.Rows[nRowIndex].Cells["colObis"].Value = data;
                dgvInstantScalar.Rows[nRowIndex].Cells["colAttribute"].Value = attribute_index;

                dgvInstantScalar.Rows[nRowIndex].Cells["colParameterName"].Value = ServiceClass.ServiceInstance.GetObisNameFromObisCode(nClassID, ServiceClass.ServiceInstance.ConvertObisCode(data, 10), attribute_index);

                nRowIndex++;
            }
        }

        private void DisplayUnit(byte[] Blockdata)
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
            while (i < dgvInstantScalar.RowCount)
            {
                nByteIndex++;
                if (Blockdata[nByteIndex] == 0x02)
                {
                    nByteIndex++;
                    nByteIndex++;
                    int bScale= Blockdata[nByteIndex++];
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
                    dgvInstantScalar.Rows[nRowIndex].Cells["colScale"].Value = strTemp;                    
                    dgvInstantScalar.Rows[nRowIndex].Cells["colUnit"].Value = ServiceClass.ServiceInstance.GetUnitNameFromCosemEnum(Application.StartupPath + @"\Configuration\CosemEnumeratedUnits.xml", Blockdata[nByteIndex++]);
                }
               
                nRowIndex++;
                i++;
            }
        }

        private bool GenerateScalarUnitXML()
        {
            try
            {
                string datasetName = string.Empty;
                string XMLFileName = string.Empty;

                if (cmbBoxScalarUnit.SelectedIndex == 0)
                {
                    datasetName = "InstantScalar";
                    XMLFileName = Utilities.StaticConstants_1Phase.ScalarFile_Instant; 
                }
                else if (cmbBoxScalarUnit.SelectedIndex == 1)
                {
                    datasetName = "BillingScalar";
                    XMLFileName = Utilities.StaticConstants_1Phase.ScalarFile_Billing; 
                }               
                else if(cmbBoxScalarUnit.SelectedIndex == 2)
                {
                    datasetName = "TamperScalar";
                    XMLFileName = Utilities.StaticConstants_1Phase.ScalarFile_Tamper; 
                }
                else if (cmbBoxScalarUnit.SelectedIndex == 3)
                {
                    datasetName = "LoadSurveyScalar";
                    XMLFileName = Utilities.StaticConstants_1Phase.ScalarFile_LoadSurvey; 
                }
                else if(cmbBoxScalarUnit.SelectedIndex == 4)
                {
                    datasetName = "DailySurveyScalar";
                    XMLFileName = Utilities.StaticConstants_1Phase.ScalarFile_DailySurvey; 
                }
                else if (cmbBoxScalarUnit.SelectedIndex == 5)
                {
                    datasetName = "LoadSwitchScalar";
                    XMLFileName = Utilities.StaticConstants_3Phase.ScalarFile_LoadSwitch;
                }
                else if (cmbBoxScalarUnit.SelectedIndex == 6)
                {
                    datasetName = "UtilitySpeceficEvent";
                    XMLFileName = Utilities.StaticConstants_3Phase.ScalarFile_UtilitySpeceficEvent;
                }
                else if (cmbBoxScalarUnit.SelectedIndex == 7)
                {
                    datasetName = "AccuracyCheckScalar";
                    XMLFileName = Utilities.StaticConstants_3Phase.ScalarFile_AccuracyCheck;
                }
                DataSet ds = new DataSet(datasetName);
                DataTable dt = new DataTable("DLMS");
                dt.Columns.Add("Class");
                dt.Columns.Add("ObisCode");
                dt.Columns.Add("Attribute");
                dt.Columns.Add("ParameterName"); 
                dt.Columns.Add("Scale");
                dt.Columns.Add("Unit");
                

                ds.Tables.Add(dt);
                DataRow row;

                foreach(DataGridViewRow  rowDGV in dgvInstantScalar.Rows)
                {
                    row = dt.NewRow();
                    row["Class"] = rowDGV.Cells["colClass"].Value;
                    row["ObisCode"] = rowDGV.Cells["colObis"].Value;
                    row["Attribute"] = rowDGV.Cells["colAttribute"].Value;
                    row["ParameterName"] = rowDGV.Cells["colParameterName"].Value;     
                    row["Scale"] = rowDGV.Cells["colScale"].Value;
                    row["Unit"] = rowDGV.Cells["colUnit"].Value;                   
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

        private bool GenerateobjectXML()
        {
            try
            {
                string datasetName = string.Empty;
                string XMLFileName = string.Empty;

                if (cmbBoxScalarUnit.SelectedIndex == 0)
                {
                    datasetName = "InstantScalar";
                    XMLFileName = Utilities.StaticConstants_1Phase.ObjectFile_Instant; 
                }
                else if (cmbBoxScalarUnit.SelectedIndex == 1)
                {
                    datasetName = "BillingScalar";
                    XMLFileName = Utilities.StaticConstants_1Phase.ObjectFile_Billing; 
                }
                else if (cmbBoxScalarUnit.SelectedIndex == 2)
                {
                    datasetName = "TamperScalar";
                    XMLFileName = Utilities.StaticConstants_1Phase.ObjectFile_Tamper; 
                }
                else if (cmbBoxScalarUnit.SelectedIndex == 3)
                {
                    datasetName = "LoadSurveyScalar";
                    XMLFileName = Utilities.StaticConstants_1Phase.ObjectFile_LoadSurvey; 
                }
                else if (cmbBoxScalarUnit.SelectedIndex == 4)
                {
                    datasetName = "DailySurveyScalar";
                    XMLFileName = Utilities.StaticConstants_1Phase.ObjectFile_DailySurvey; 
                }
                else if (cmbBoxScalarUnit.SelectedIndex == 5)
                {
                    datasetName = "LoadSwitchScalar";
                    XMLFileName = Utilities.StaticConstants_3Phase.ObjectFile_LoadSwitchProfile; 
                }
                else if (cmbBoxScalarUnit.SelectedIndex == 6)
                {
                    datasetName = "UtilitySpeceficEvent";
                    XMLFileName = Utilities.StaticConstants_3Phase.ObjectFile_UtilitySpeceficEvent;
                }
                else if (cmbBoxScalarUnit.SelectedIndex == 7)
                {
                    datasetName = "AccuracyCheck";
                    XMLFileName = Utilities.StaticConstants_3Phase.ObjectFile_AccuracyCheck;
                }
                else if (cmbBoxScalarUnit.SelectedIndex == 8)
                {
                    datasetName = "NamePlate";
                    XMLFileName = Utilities.StaticConstants_1Phase.ObjectFile_NamePlate;
                }

                DataSet ds = new DataSet(datasetName);
                DataTable dt = new DataTable("DLMS");
                dt.Columns.Add("Class");
                dt.Columns.Add("ObisCode");
                dt.Columns.Add("Attribute");
                dt.Columns.Add("ParameterName");
                ds.Tables.Add(dt);
                DataRow row;

                foreach (DataGridViewRow rowDGV in dgvInstantScalar.Rows)
                {
                    row = dt.NewRow();
                    row["Class"] = rowDGV.Cells["colClass"].Value;
                    row["ObisCode"] = rowDGV.Cells["colObis"].Value;
                    row["Attribute"] = rowDGV.Cells["colAttribute"].Value;
                    row["ParameterName"] = rowDGV.Cells["colParameterName"].Value;                    
                    dt.Rows.Add(row);
                }
                ds.Tables[0].WriteXml(objappSettings.GetScaleXMLPath() + XMLFileName, XmlWriteMode.IgnoreSchema);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void lblCaptureobject_Click(object sender, EventArgs e)
        {
            if (cmbBoxScalarUnit.SelectedIndex < 0)
            {
                MessageBox.Show("Please Select Atleast one profile from List.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }

            if (recreadoptions == "Capture objects") ReadReadoutObject();
            else ReadScalarObject();
        }

        private void lblReadData_Click(object sender, EventArgs e)
        {
            if (dgvInstantScalar.Rows.Count <= 0)
            {
                MessageBox.Show("Please read capture object.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }


            foreach (DataGridViewRow row in dgvInstantScalar.Rows)
            {
                row.Cells["colScale"].Value = null;
                row.Cells["colUnit"].Value = null;
            }

            ReadScalarUnitData();
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FillDefaultScalarObject(int parametersIndex)
        {
            dgvInstantScalar.RowCount = 0;
            dgvInstantScalar.DataSource = null;
            string path = "";
            try
            {
                if (parametersIndex == 0)
                {
                    if (recreadoptions == "Capture objects") path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ObjectFile_Instant;
                    else path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ScalarFile_Instant;
                }
                else if (parametersIndex == 1)
                {
                    if (recreadoptions == "Capture objects") path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ObjectFile_Billing;
                    else path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ScalarFile_Billing;
                }
                else if (parametersIndex == 2)
                {
                    if (recreadoptions == "Capture objects") path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ObjectFile_Tamper;
                    else path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ScalarFile_Tamper;
                }
                else if (parametersIndex == 3)
                {
                    if (recreadoptions == "Capture objects") path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ObjectFile_LoadSurvey;
                    else path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ScalarFile_LoadSurvey;
                }
                else if (parametersIndex == 4)
                {
                    if (recreadoptions == "Capture objects") path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ObjectFile_DailySurvey;
                    else path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ScalarFile_DailySurvey;
                }
                else if (parametersIndex == 5)
                {
                    if (recreadoptions == "Capture objects") path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ObjectFile_LoadSwitchProfile;
                    else path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ScalarFile_LoadSwitch;
                }
                else if (parametersIndex == 6)
                {
                    if (recreadoptions == "Capture objects") path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ObjectFile_UtilitySpeceficEvent;
                    else path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ScalarFile_UtilitySpeceficEvent;
                }
                else if (parametersIndex == 7)
                {
                    if (recreadoptions == "Capture objects") path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ObjectFile_AccuracyCheck;
                    else path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_3Phase.ScalarFile_AccuracyCheck;
                }
                else if (parametersIndex == 8)
                {
                    if (recreadoptions == "Capture objects") path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ObjectFile_NamePlate;
                    else path = objappSettings.GetScaleXMLPath() + Utilities.StaticConstants_1Phase.ObjectFile_NamePlate;
                }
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
                        dgvInstantScalar.Rows.Add();                       
                        int colCnt=0;
                        dgvInstantScalar.Rows[i].Cells[0].Value = i + 1;
                        while (colCnt < dataSet.Tables[0].Columns.Count)
                        {
                            dgvInstantScalar.Rows[i].Cells[colCnt+1].Value = dataSet.Tables[0].Rows[i][colCnt++].ToString();
                        }
                        
                    }
                }
            }
            catch (Exception)
            {
                return;
            }
        }

        private void cmbBoxScalarUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
             FillDefaultScalarObject(cmbBoxScalarUnit.SelectedIndex);
        }

       
    }
}
