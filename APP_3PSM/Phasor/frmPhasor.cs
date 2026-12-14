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
namespace APP_3Phase.FormReadouts
{

    public partial class frmPhasor : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        AppSettings objappSettings = new AppSettings();
        SerialComm objserial = new SerialComm();
        LayerInterface objLI = new LayerInterface();
        TextBox[] lstboxobject = new TextBox[] { };
        const string dsName = "TempSU";
        const string XMLSUFileName = "\\E450_TempSU.xml";
        private DataSet phasorDataForGrid = null;
        private PhasorEntity phasorDataForDiagram = null;
        string pfdata = string.Empty;
        byte[] HDLCCommand = new byte[200];
        string data = string.Empty;         
        private bool isPhasorStopped = false;
        byte Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Null_descriptor;
        byte[] PhasorOBIS;
        byte[] PhasorScalarObis;
        StringBuilder resultData = new StringBuilder();
        public frmPhasor()
        {
            InitializeComponent();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {

            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);

        }
        private void btnReadPhasor_Click(object sender, EventArgs e)
        {           
            btnReadPhasor.Enabled = false;           
            btnCancelPhasor.Enabled = false;
            isPhasorStopped = false;    
            Captureobject();           
        }
        private void  Captureobject()
        {
            try
            {                 
               
                btnStopPhasor.Enabled = true;
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;

                //---------------------------------Get Scalar Unit--------------------------------

                if (!objLI.ReadBlockFromMeter(PhasorScalarObis, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) return;
                DataTable dt = DisplayDataInGrid(GlobalObjects.objCOSEMLIB.BlockBuffer);

                if (!objLI.ReadBlockFromMeter(PhasorScalarObis, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) return;
                DataTable dt1 = DisplayUnit(GlobalObjects.objCOSEMLIB.BlockBuffer, dt);
                GenerateobjectXML(dt1);
                //--------------------------------------Get Data-----------------------------------------
                if (!objLI.ReadBlockFromMeter(PhasorOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) return;
                if (!FillObjectInGrid(GlobalObjects.objCOSEMLIB.BlockBuffer)) { objLI.DisplayStatusMsg("Data Display Error!", true); return; }

                while (!isPhasorStopped)
                {
                    objLI.DisplayStatusMsg("Reading Phasor Data From Meter !", false);
                    if (!objLI.ReadBlockFromMeter(PhasorOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) return;
                    if (!FillDataInGrid(GlobalObjects.objCOSEMLIB.BlockBuffer)) { objLI.DisplayStatusMsg("Data Display Error!", true); return; }
                    ApplyScalarUnit(dgvPhasorProfile);
                    DisplayPhasorNormal();
                    Thread.Sleep(100);
                    objLI.DisplayStatusMsg("Updating Display !", false);
                    if (isPhasorStopped) break;
                    Application.DoEvents();
                    Thread.Sleep(300);
                    if (isPhasorStopped) break;
                    Application.DoEvents();
                    Thread.Sleep(300);
                    if (isPhasorStopped) break;
                    Application.DoEvents();
                    Thread.Sleep(300);
                    Application.DoEvents();
                    Application.DoEvents();
                   // isPhasorStopped = true;
                    if (isPhasorStopped) break;
                }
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
                btnReadPhasor.Enabled = true;
                 btnStopPhasor.Enabled = false;
                btnCancelPhasor.Enabled = true;
            }
        }

        private StringBuilder ExecuteReadoutCommand(byte[] readoutOBIS, byte objectordata, byte ReadoutClassID)
        {
            try
            {
                List<byte> DataCommandbyteList = new List<byte>();
                 
                //If Readout is For object no need to set selective action value
                if (objectordata == 0x03) { Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Null_descriptor; DataCommandbyteList = null; }
                else DataCommandbyteList = null;
                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();
                if (!objLI.ReadBlockFromMeter(readoutOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, objectordata, Access_Selector, DataCommandbyteList)) return null;
                                 
                StringBuilder hex = new StringBuilder(GlobalObjects.objCOSEMLIB.BlockBuffer.Length * 2);
                Int32 incount = 0;
                while (incount < GlobalObjects.objCOSEMLIB.BlockBuffer.Length)
                {
                    hex.AppendFormat("{0:X2}", GlobalObjects.objCOSEMLIB.BlockBuffer[incount++]);
                }
                return hex;
            }
            catch (Exception)
            {
                return null;
            }

        }
        private DataTable DisplayUnit(byte[] Blockdata,DataTable dtunit)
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
            while (i < dtunit.Rows.Count)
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


                    dtunit.Rows[nRowIndex]["Scale"] = strTemp;

                    dtunit.Rows[nRowIndex]["Unit"] = ServiceClass.ServiceInstance.GetUnitNameFromCosemEnum(Application.StartupPath + @"\Configuration\CosemEnumeratedUnits.xml", Blockdata[nByteIndex++]);
                }

                nRowIndex++;
                i++;
            }
            return dtunit;
        }
        private DataTable DisplayDataInGrid(byte[] Blockdata)
        {
            string data = string.Empty;
            int capture_object_definition;
            int attribute_index;
            int i = 0;
            int nRowIndex = 0;
            int nClassID = 0;
            int nByteIndex = 0;
            DataSet ds = new DataSet();
            System.Data.DataTable dt = new System.Data.DataTable("DLMS");
           
            dt.Columns.Add("colSNo");
            dt.Columns.Add("Class");
            dt.Columns.Add("ObisCode");
            dt.Columns.Add("Attribute");
            dt.Columns.Add("ParameterName");
            dt.Columns.Add("Scale");
            dt.Columns.Add("Unit");
 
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
                dt.Rows[nRowIndex]["Class"] = nClassID;
                dt.Rows[nRowIndex]["ObisCode"] = data;
                dt.Rows[nRowIndex]["Attribute"] = attribute_index;

                dt.Rows[nRowIndex]["ParameterName"] = ServiceClass.ServiceInstance.GetObisNameFromObisCode(nClassID, ServiceClass.ServiceInstance.ConvertObisCode(data, 10), attribute_index);

                nRowIndex++;
            }
            return dt;
        }
        private bool GenerateobjectXML( DataTable dts)
        {
            try
            {
                string datasetName = string.Empty;
                string XMLFileName = string.Empty;                
                datasetName = "PhasorScalar";
                XMLFileName = Utilities.StaticConstants_3Phase.ObjectFile_Phasor;               
                dts.WriteXml(objappSettings.GetScaleXMLPath() + XMLFileName, XmlWriteMode.IgnoreSchema);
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
              //  XMLFileName = Utilities.StaticConstants_3Phase.ObjectFile_Phasor;

                string path =objappSettings.GetScaleXMLPath()  +  Utilities.StaticConstants_3Phase.ObjectFile_Phasor;// objappSettings.GetScaleXMLPath() + XMLSUFileName;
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
                            //dv.Rows[i].Cells[j].Value += " " + resultArr[1];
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
                }
                nRowIndex++;
                i++;
            }

            GenerateScalarUnitXML(instantDT, 0);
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

            for (i = 0; i < dgvPhasorProfile.RowCount; i++)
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

                dgvPhasorProfile.RowCount = 0;
                dgvPhasorProfile.DataSource = null;

                nByteIndex++;       // Array 01
                capture_object_definition = Blockdata[nByteIndex];
                for (i = 0; i < capture_object_definition; i++)
                {
                    dgvPhasorProfile.Rows.Add();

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

                    dgvPhasorProfile.Rows[nRowIndex].Cells["colSNo"].Value = i + 1;
                    dgvPhasorProfile.Rows[nRowIndex].Cells["colClass"].Value = nClassID;
                    dgvPhasorProfile.Rows[nRowIndex].Cells["colObis"].Value = data;

                    dgvPhasorProfile.Rows[nRowIndex].Cells["colAttribute"].Value = attribute_index;

                    data = ServiceClass.ServiceInstance.ConvertObisCode(data, 10);
                    dgvPhasorProfile.Rows[nRowIndex].Cells["colParameter"].Value = ServiceClass.ServiceInstance.GetObisNameFromObisCode(nClassID, data, attribute_index);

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

        private bool FillDataInGrid(byte[] Blockdata)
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
                    dgvPhasorProfile.Rows[nRowIndex].Cells["colValue"].Value = data;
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
        private void btnStopPhasor_Click(object sender, EventArgs e)
        {             
            btnStopPhasor.Enabled = false;
            btnCancelPhasor.Enabled = true;
            this.Cursor = Cursors.Default;
            isPhasorStopped = true;            
            Application.DoEvents();             
        }

        private void btnCancelPhasor_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        private void GeneratePhasor()
        {
            
            string meterID = string.Empty;
            string lngFileName = string.Empty;
            string downloadedData = string.Empty;
             
            List<byte> captureObjectBuffer;
            List<byte> scalarObjectsBuffer;
            List<byte> scalarUnitAndDataBuffer;
           
            StringBuilder captureObjectString = new StringBuilder() ;
            StringBuilder scalarObjectString = new StringBuilder();
            StringBuilder scalarUnitAndDataString = new StringBuilder();

            try
            {               
 
                 objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);             
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;

                if (!objLI.ReadByteFromMeter(PhasorScalarObis, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object)) return;
                scalarObjectsBuffer = GlobalObjects.objSerialComm.ReceiveBuffer.ToList();

                if (!objLI.ReadByteFromMeter(PhasorScalarObis, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data)) return;
                scalarUnitAndDataBuffer = GlobalObjects.objSerialComm.ReceiveBuffer.ToList();

                if (!objLI.ReadByteFromMeter(PhasorOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object)) return;
                captureObjectBuffer = GlobalObjects.objSerialComm.ReceiveBuffer.ToList();
                  for (int counter = 0; counter < scalarObjectsBuffer.Count; counter++)
                    {
                        scalarObjectString.Append(String.Format("{0:X2}", scalarObjectsBuffer[counter]));
                    }

                    

                    for (int counter = 0; counter < scalarUnitAndDataBuffer.Count; counter++)
                    {
                        scalarUnitAndDataString.Append(String.Format("{0:X2}", scalarUnitAndDataBuffer[counter]));
                    }
                    for (int counter = 0; counter < captureObjectBuffer.Count; counter++)
                    {
                        captureObjectString.Append(String.Format("{0:X2}", captureObjectBuffer[counter]));
                    }                                     
               
                    ReadPhasorNormal( captureObjectString, scalarObjectString, scalarUnitAndDataString);
                              
            }
            catch (Exception)
            {
               
            }
           
        }

        private void DisplayPhasorNormal()
        {
             
            try
            {
                    const string Lag = "Lag";
                    const string Lead = "Lead";
                    const string Import = "Import";
                    const string Export = "Export";
                    const string Present = "Present";
                    const string Absent = "Absent";
                    const string Incorrect = "Incorrect";
                    const string Correct = "Correct";
                    const string Reverse = "Reverse";

                    decimal voltageValue = 0.00M;
                    PhasorEntity phasorEntity = new PhasorEntity();// mapperPhasor.GetMappedEntity(phasorData, "0.00");
                     
                     phasorEntity.RPhaseCurrent = dgvPhasorProfile.Rows[1].Cells[5].Value.ToString();
                     phasorEntity.YPhaseCurrent = dgvPhasorProfile.Rows[2].Cells[5].Value.ToString();
                     phasorEntity.BPhaseCurrent = dgvPhasorProfile.Rows[3].Cells[5].Value.ToString();

                     phasorEntity.RPhaseVoltage = dgvPhasorProfile.Rows[4].Cells[5].Value.ToString();
                     phasorEntity.YPhaseVoltage = dgvPhasorProfile.Rows[5].Cells[5].Value.ToString();
                     phasorEntity.BPhaseVoltage = dgvPhasorProfile.Rows[6].Cells[5].Value.ToString();

                     phasorEntity.RPhasePowerFactor = dgvPhasorProfile.Rows[7].Cells[5].Value.ToString();
                     phasorEntity.YPhasePowerFactor = dgvPhasorProfile.Rows[8].Cells[5].Value.ToString();
                     phasorEntity.BPhasePowerFactor = dgvPhasorProfile.Rows[9].Cells[5].Value.ToString();

                     phasorEntity.TotalPhasePowerFactor = dgvPhasorProfile.Rows[10].Cells[5].Value.ToString();//-----Signed PF

                     phasorEntity.Frequency = dgvPhasorProfile.Rows[11].Cells[5].Value.ToString();

                     phasorEntity.ApparentPower = dgvPhasorProfile.Rows[12].Cells[5].Value.ToString();
                     phasorEntity.ActivePower = dgvPhasorProfile.Rows[13].Cells[5].Value.ToString();
                     phasorEntity.ReActivePower = dgvPhasorProfile.Rows[14].Cells[5].Value.ToString();


                     phasorEntity.RPhaseNegativePowerFlag = dgvPhasorProfile.Rows[15].Cells[5].Value.ToString();
                     phasorEntity.YPhaseNegativePowerFlag = dgvPhasorProfile.Rows[16].Cells[5].Value.ToString();
                     phasorEntity.BPhaseNegativePowerFlag = dgvPhasorProfile.Rows[17].Cells[5].Value.ToString();

                     phasorEntity.RPhaseNegativePowerFlag = phasorEntity.RPhaseNegativePowerFlag.Contains("-") ? Export : Import;
                     phasorEntity.YPhaseNegativePowerFlag = phasorEntity.YPhaseNegativePowerFlag.Contains("-") ? Export : Import;
                     phasorEntity.BPhaseNegativePowerFlag = phasorEntity.BPhaseNegativePowerFlag.Contains("-") ? Export : Import;


                     phasorEntity.AngleYR = dgvPhasorProfile.Rows[18].Cells[5].Value.ToString();
                     phasorEntity.AngleBR = dgvPhasorProfile.Rows[19].Cells[5].Value.ToString();
                     phasorEntity.AngleBetweenTwo = dgvPhasorProfile.Rows[20].Cells[5].Value.ToString();


                     phasorEntity.PhaseSequence = dgvPhasorProfile.Rows[21].Cells[5].Value.ToString();
                //---------------------------------------------
                     //int phasorenitiyCnt = 0;
                     //while (phasorenitiyCnt < dgvPhasorProfile.RowCount)
                     //{

                     string dataElement = phasorEntity.ReActivePower.ToString();

                     if (dataElement.Contains("-"))
                     {
                         phasorEntity.TotalInductivePower = "0.000";
                         phasorEntity.TotalCapacitivePower = dataElement.Substring(1);
                         phasorEntity.Total = "Lead"; // total Laglead
                     }
                     else
                     {
                         phasorEntity.TotalCapacitivePower = "0.000";
                         phasorEntity.TotalInductivePower = dataElement;
                         phasorEntity.Total = "Lag";  // total Laglead
                     }

                     dataElement = phasorEntity.PhaseSequence.ToString();
                     if (dataElement == "0") phasorEntity.PhaseSequence = Correct;
                     else if (dataElement == "1") phasorEntity.PhaseSequence = Reverse;
                     else if (dataElement == "2") phasorEntity.PhaseSequence = Incorrect;
                     else phasorEntity.PhaseSequence = "Invalid Response";

                      //dataElement = phasorEntity.PhaseSequence.ToString();
                      //if (dataElement == "132" || dataElement == "1") phasorEntity.PhaseSequence = Incorrect;
                      //else phasorEntity.PhaseSequence = Correct;
                       
                     //    //Export Import


                      phasorEntity.RPhaseCapacitiveInductiveFlag = phasorEntity.RPhasePowerFactor.Contains("-") ? Lead : Lag;
                      phasorEntity.YPhaseCapacitiveInductiveFlag = phasorEntity.YPhasePowerFactor.Contains("-") ? Lead : Lag;
                      phasorEntity.BPhaseCapacitiveInductiveFlag = phasorEntity.BPhasePowerFactor.Contains("-") ? Lead : Lag;


                     // phasorEntity.Total = phasorEntity.TotalPhasePowerFactor.Contains("-") ? Lead : Lag;
                        phasorEntity.Total = "-----";


                     //    //Chaneel Missing R y  b  Phase
                        phasorEntity.RPhaseChannel = Convert.ToDecimal(phasorEntity.RPhaseVoltage) == voltageValue ? Absent : Present;
                        phasorEntity.YPhaseChannel = Convert.ToDecimal(phasorEntity.YPhaseVoltage) == voltageValue ? Absent : Present;
                        phasorEntity.BPhaseChannel = Convert.ToDecimal(phasorEntity.BPhaseVoltage) == voltageValue ? Absent : Present;

                     //}
                //----------------------------------------------

                    if (!isPhasorStopped)
                    {
                        UpdatePhasor(phasorEntity);
                        EnableStopPhasorControl();

                    }
                    else
                    {
                        //this.StatusMessageAsync = "Phasor readout stopped.";
                    }
                    

                }

                catch (Exception)
                {
 
                    //MessageBox.Show(result.ErrorCode.ToString(), "BCS");
                }
                finally
                {

                }
            }
 

        private void ReadPhasorNormal( StringBuilder captureObject, StringBuilder scalarObject, StringBuilder scalarUnitAndDataObject)
        {
            
            Phasor mapperPhasor = new Phasor();
            while (true)
            {
                try
                {
                     if (isPhasorStopped) break;                    
                     StringBuilder resultData = new StringBuilder();
                     StringBuilder capturedataString = ExecuteReadoutCommand(PhasorOBIS, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID);
                     resultData.Append(captureObject);
                     resultData.AppendLine(""); 
                     resultData.Append(capturedataString);
                     resultData.AppendLine("");

                    resultData.Append(scalarObject);
                    resultData.AppendLine("");

                    resultData.Append(scalarUnitAndDataObject);
                    resultData.AppendLine("");
                    resultData.AppendLine(" ");
                    GenerateEntity obje = new GenerateEntity();
                    List<ProfileData> phasorData = obje.GetProfileWiseEntityList(resultData.ToString(), false);
                    PhasorEntity phasorEntity = mapperPhasor.GetMappedEntity(phasorData,"0.00");
                    Application.DoEvents();
                    if (!isPhasorStopped)
                    {
                        UpdatePhasor(phasorEntity);
                        EnableStopPhasorControl();

                    }
                     
                    break;

                }

                catch (Exception)
                {
                    break;
                   
                }
                finally
                {

                }
            }

        }
        private void PhaseSequenceIncorrectMesage()
        {
            if (lblPhasorData.InvokeRequired)
            {
                lblPhasorData.Invoke(new MethodInvoker(PhaseSequenceIncorrectMesage));
            }
            else
            {
                lblPhasorData.Text = "Phase sequence is not correct. Phasor can not be drawn.";
                lblPhasorData.Visible = true;
            }
            if (lngPhasorDiagram.InvokeRequired)
            {
                lngPhasorDiagram.Invoke(new MethodInvoker(PhaseSequenceIncorrectMesage));
            }
            else
            {
                lngPhasorDiagram.Visible = false;
            }
        }
       
        private void UpdatePhasor(PhasorEntity phasorData)
        {
            
            //if (phasorData.PhaseSequence.ToUpper() == "CORRECT")
            //{
                phasorDataForDiagram = phasorData;
                UpdatePhasorDiagram();
            //}
            //else
            //{
            // if(phasorData.PhaseSequence.ToUpper() == "INCORRECT")    PhaseSequenceIncorrectMesage();
            //}

            if (phasorData != null)
            {
                DataTable table = new DataTable();
                int col = 0;
                string[] phasorRow = PhasorRow();
                string[] phasorColumn = PhasorColumnValues();

                for (col = 0; col < phasorRow.Length; col++)
                {
                    table.Columns.Add(new DataColumn(phasorRow[col], typeof(System.String)));
                }

                for (int counter = 0; counter < 15; counter++)
                {
                    DataRow dataRow = table.NewRow();
                    for (col = 0; col < phasorRow.Length; col++)
                    {
                        if (col == 0)
                        {
                            dataRow[col] = phasorColumn[counter];
                        }
                        if (col == 2)
                        {
                            dataRow[col] = phasorColumn[counter + 15];
                        }

                    }
                    table.Rows.Add(dataRow);
                }


                /*Voltage R y  b  Phase*/
                table.Rows[0][1] = phasorData.RPhaseVoltage;
                table.Rows[1][1] = phasorData.YPhaseVoltage;
                table.Rows[2][1] = phasorData.BPhaseVoltage;

                /*Current R y  b  Phase*/
                table.Rows[3][1] = phasorData.RPhaseCurrent;
                table.Rows[4][1] = phasorData.YPhaseCurrent;
                table.Rows[5][1] = phasorData.BPhaseCurrent;

                ///*Resolution*/
                //table.Rows[6][1] = PhasorFilterData(PhasorPara, 37, 1);

                /*Total Active, Inductive, Capacitive and Apparent Power*/
                table.Rows[6][1] = phasorData.ActivePower;
                table.Rows[7][1] = phasorData.TotalInductivePower;
                table.Rows[8][1] = phasorData.TotalCapacitivePower;
                table.Rows[9][1] = phasorData.ApparentPower;


                /*PF R y  b  Phase*/
                table.Rows[10][1] = phasorData.RPhasePowerFactor;
                table.Rows[11][1] = phasorData.YPhasePowerFactor;
                table.Rows[12][1] = phasorData.BPhasePowerFactor;
                /*Net PF */
                table.Rows[13][1] = phasorData.TotalPhasePowerFactor;
                /*Frequency */
                table.Rows[14][1] = phasorData.Frequency;

                table.Rows[0][3] = phasorData.PhaseSequence;


                /*Total */
                table.Rows[1][3] = phasorData.ActivePower.Contains("-") ? "Export" : "Import";

                ///*Import/Export R y  b  Phase*/
                table.Rows[2][3] = phasorData.RPhaseNegativePowerFlag;
                table.Rows[3][3] = phasorData.YPhaseNegativePowerFlag;
                table.Rows[4][3] = phasorData.BPhaseNegativePowerFlag;

                ///*Chaneel Missing R y  b  Phase*/
                table.Rows[5][3] = phasorData.RPhaseChannel;
                table.Rows[6][3] = phasorData.YPhaseChannel;
                table.Rows[7][3] = phasorData.BPhaseChannel;



                table.Rows[8][3] = phasorData.RPhaseCapacitiveInductiveFlag;
                table.Rows[9][3] = phasorData.YPhaseCapacitiveInductiveFlag;
                table.Rows[10][3] = phasorData.BPhaseCapacitiveInductiveFlag;

                //*Lag/ Lead Total*/
                table.Rows[11][3] = phasorData.Total;


                /* Y B Phase Angle with respect to R Phase*/
                table.Rows[12][3] = phasorData.AngleYR;
                table.Rows[13][3] = phasorData.AngleBR;
                table.Rows[14][3] = phasorData.AngleBetweenTwo;
                phasorDataForGrid = new DataSet();
                phasorDataForGrid.Tables.Add(table);
                UpdatePhasorGrid();
            }
            //this.UseWaitCursor = false;
        }
        private void UpdatePhasorDiagram()
        {

            if (lngPhasorDiagram.InvokeRequired)
            {
                lngPhasorDiagram.Invoke(new MethodInvoker(UpdatePhasorDiagram));
            }
            else
            {
                lngPhasorDiagram.PhasorData = phasorDataForDiagram;
                lngPhasorDiagram.Refresh();
                lngPhasorDiagram.Show();
            }
        }
        private void UpdatePhasorGrid()
        {

            if (lngPgrid.InvokeRequired)
            {
                lngPgrid.Invoke(new MethodInvoker(UpdatePhasorGrid));
            }
            else
            {

                lngPgrid.Data = phasorDataForGrid;
                lngPgrid.SetWidth(0, 130);
                lngPgrid.SetWidth(1, 60);
                lngPgrid.SetWidth(2, 168);
                lngPgrid.SetWidth(3, 55);
                lngPgrid.SetHeaderText(0, "Parameters");
                lngPgrid.SetHeaderText(1, "Values");
                lngPgrid.SetHeaderText(2, "Parameters");
                lngPgrid.SetHeaderText(3, "Values");
                lngPgrid.ResizeColumn(false);
                lngPgrid.IsSorting = false;
            }
        }
        private void EnableStopPhasorControl()
        {
            if (btnStopPhasor.InvokeRequired)
            {
                btnStopPhasor.Invoke(new MethodInvoker(EnableStopPhasorControl));
            }
            else
            {
                btnStopPhasor.Enabled = true;
            }
        }
        private static string[] PhasorRow()
        {
            string[] array = new string[4];
            array[0] = "Parameter1";
            array[1] = "Value1";
            array[2] = "Parameter2";
            array[3] = "Value2";
            return array;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private static string[] PhasorColumnValues()
        {
            string[] array = new string[30];
            array[0] = "R Phase Voltage";
            array[1] = "Y Phase Voltage";
            array[2] = "B Phase Voltage";
            array[3] = "R Phase Current";
            array[4] = "Y Phase Current";
            array[5] = "B Phase Current";
            array[6] = "Total Active Power";
            array[7] = "Total Inductive Power";
            array[8] = "Total Capacitive Power";
            array[9] = "Total Apparent Power";
            array[10] = "R Phase PF";
            array[11] = "Y Phase PF";
            array[12] = "B Phase PF";
            array[13] = "Total Instantaneous PF";
            array[14] = "Frequency";
            array[15] = "Phase Sequence";
            array[16] = "Total kW Direction";
            array[17] = "R Phase kW Direction";
            array[18] = "Y Phase kW Direction";
            array[19] = "B Phase kW Direction";
            array[20] = "R Phase Channel";
            array[21] = "Y Phase Channel";
            array[22] = "B Phase Channel";
            array[23] = "R Phase Lag/Lead";
            array[24] = "Y Phase Lag/Lead";
            array[25] = "B Phase Lag/Lead";
            array[26] = "Total";
            array[27] = "Y Phase Angle With R Phase";
            array[28] = "B Phase Angle With R Phase";
            array[29] = "Angle B/W Any 2 Phase Present";
            return array;
        }


        private void GetPhasorObject(object sender, EventArgs e)
        {
            try
            {
                 
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.ReadoutDataStracture.InstantReadoutOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) return;
                //if (!FillObjectInGrid(GlobalObjects.objCOSEMLIB.BlockBuffer)) { objLI.DisplayStatusMsg("Data Display Error!", true); return; }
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
                //ts_ActionControl.Enabled = true;
            }
        }

        private void GetPhasorData()
        {
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
               
                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                if (!objLI.ReadBlockFromMeter(DLMSDataStracture.ReadoutDataStracture.InstantReadoutOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) return;
                //if (!FillDataInGrid(GlobalObjects.objCOSEMLIB.BlockBuffer)) { objLI.DisplayStatusMsg("Data Display Error!", true); return; }
                //if (!ApplyInstanatScalarUnit()) return;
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
                //ts_ActionControl.Enabled = true;
            }
        }

        private void frmPhasor_Load(object sender, EventArgs e)
        {
            PhasorOBIS = DLMSDataStracture.ReadoutDataStracture.PhasorProfileOBIS;
            PhasorScalarObis = DLMSDataStracture.ReadoutDataStracture.PhasorScalarOBIS;
            if (objappSettings.GetMeterMode() == 2)//---Falcon 3Phase
            {
                PhasorOBIS = DLMSDataStracture.ReadoutDataStracture.PhasorProfileOBIS_Falcon2;
                PhasorScalarObis = DLMSDataStracture.ReadoutDataStracture.PhasorScalarProfileOBIS_Falcon2;
                
            }
        }

        
    }
}
