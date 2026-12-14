using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.IO;
using System.Windows.Forms;
using Utilities;
using ApplicationInterface;
namespace APP_E150MicroStar
{
    public partial class frmReadCalibrationStruct_MSD : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        LayerInterface objLI = new LayerInterface();
        byte[] HDLCCommand = new byte[200];
        string data = string.Empty;

        public frmReadCalibrationStruct_MSD()
        {
            InitializeComponent();
        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {

            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void lblRead_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                TextBox[] texobj = new TextBox[] { txtFactorV, txtFactorIPhase, txtFactorINeutral, txtPhaseP1WH, txtNeutralP1WH, txtPhaseISDelay, txtNeutralICDelay, txtNeutralPMagSlopeLow, txtNeutralPMagSlopeHigh, txtNeutralPPhaseSlopeLow, txtNeutralPPhaseSlopeHigh, txtOffsetIPhase, txtOffsetINeutral };


                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (objLI.MeterInfoValue.Contains("VB")) //-------VIM 64K Specefic
                {
                    List<byte> parabyte = GetReadStructByte(0xFFFE, 49);
                    if (!objLI.ReadBlockFromMeter(DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMOBIS, texobj, "0", 1M, DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMClassID, DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMValueAttribute, DLMSDataStracture.DataStractureAccessSelector.Range_descriptor, parabyte)) return;

                }
                else
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.ReadCalibrationDataStracture.ReadCalibrationOBIS, texobj, "0", 100M, DLMSDataStracture.ReadCalibrationDataStracture.ReadCalibrationClassID, DLMSDataStracture.ReadCalibrationDataStracture.ReadCalibrationValueAttribute)) { return; }
                }
                     DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, texobj, "0.00", 100M);


                objLI.DisplayStatusMsg("Reading Data Succesfully !", false);
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString());
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;

            }
        }

        private List<byte> GetReadStructByte(int CurrentReadAddress, int BytestoRead)
        {

            int noofBytes = BytestoRead;
            string StartAddress = CurrentReadAddress.ToString("X");
            StartAddress = StartAddress.PadLeft(4, '0');

            List<byte> EEPROMbyte = new List<byte>();
            EEPROMbyte.Add(DLMSDataStracture.DataStractureAccessSelector.Range_descriptor);
            EEPROMbyte.Add(DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMDataType);
            EEPROMbyte.Add(DLMSDataStracture.ReadEEPROMDataStracture.ReadEEPROMDataLength);


            EEPROMbyte.Add(0x12);//double-long-unsigned
            EEPROMbyte.Add((byte)Convert.ToInt32(StartAddress.Substring(0, 2), 16));
            EEPROMbyte.Add((byte)Convert.ToInt32(StartAddress.Substring(2, 2), 16));

            EEPROMbyte.Add(0x12);//double-long-unsigned
            EEPROMbyte.Add(Convert.ToByte((noofBytes & 0xFF00) >> 8));
            EEPROMbyte.Add(Convert.ToByte(noofBytes & 0x00FF));

            return EEPROMbyte;


        }

        private void DisplayDatainControl(byte[] receivedData, TextBox[] txtboxobject, string displayFormat, decimal emf)
        {
            try
            {
                int startDataindx = 18;                
                string strResp = "";
                if (receivedData[startDataindx++] == 0x09) //String
                {
                    int stractcount = 0;
                    int lengthodstruct = receivedData[startDataindx++];//length of stract

                    byte[] buffer = new byte[lengthodstruct];

                    while (stractcount < lengthodstruct)
                    {
                        buffer[stractcount++] = receivedData[startDataindx++];
                    }
                    strResp = DLMSDataStracture.GetHexStringPatternByte(buffer);                   
                     
                 }
               
                txtFactorV.Text = ReverseString(strResp.Substring(0, 8), 0);
                txtFactorIPhase.Text = ReverseString(strResp.Substring(8, 8), 0);
                txtFactorINeutral.Text = ReverseString(strResp.Substring(16, 8), 0);
                txtPhaseP1WH.Text = ReverseString(strResp.Substring(24, 8), 0);
                txtNeutralP1WH.Text = ReverseString(strResp.Substring(32, 8), 0);
                txtPhaseISDelay.Text = ReverseString(strResp.Substring(40, 2), 0);
                txtNeutralICDelay.Text = ReverseString(strResp.Substring(42, 2), 0);
                txtNeutralPMagSlopeLow.Text = Convert.ToInt32(ReverseString(strResp.Substring(44, 8), 1), 16).ToString();//GetData(ReverseString(strResp.Substring(44, 4), 1));
                txtNeutralPMagSlopeHigh.Text = ReverseString(strResp.Substring(52, 8), 0); //ReverseString(strResp.Substring(48, 4), 0);
                txtNeutralPPhaseSlopeLow.Text = ReverseString(strResp.Substring(52, 4), 0);
                txtNeutralPPhaseSlopeHigh.Text = ReverseString(strResp.Substring(56, 4), 0);
                
                txtOffsetIPhase.Text = ReverseString(strResp.Substring(60, 2), 0);
                txtOffsetINeutral.Text = ReverseString(strResp.Substring(62, 2), 0);
                txtOffsetPPhase.Text = ReverseString(strResp.Substring(64, 2), 0);
                txtOffsetPNeutral.Text = ReverseString(strResp.Substring(66, 2), 0);
                txtCreepPhaseEnergy.Text = ReverseString(strResp.Substring(68, 4), 0);
                txtCreepNeutralEnergy.Text = ReverseString(strResp.Substring(72, 4), 0);
                txtMMICFGByte1.Text = "0x" + ReverseString(strResp.Substring(76, 2), 1);
                txtMMICFGByte2.Text = "0x" + ReverseString(strResp.Substring(78, 2), 1);
                txtMMICFGByte3.Text = "0x" + ReverseString(strResp.Substring(80, 2), 1);
                txtMMICFGByte4.Text = "0x" + ReverseString(strResp.Substring(82, 2), 1);
                txtMMICFGByte5.Text = "0x" + ReverseString(strResp.Substring(84, 2), 1);
                txtMMICFGByte6.Text = "0x" + ReverseString(strResp.Substring(86, 2), 1);
                txtSWTPhaseCompFactor.Text = GetData(ReverseString(strResp.Substring(88, 4), 1));
                txtSWTNeutralCompFactor.Text = GetData(ReverseString(strResp.Substring(92, 4), 1));
                txtCRCbyte.Text = "0x" + ReverseString(strResp.Substring(94, 4), 1);  //ReverseString(strResp.Substring(96, 2), 0);
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }

        }

        private string GetData(string data)
        {
            string result = "";
            string binDataValue = Convert.ToString(Convert.ToInt32(data, 16), 2);
            while (binDataValue.Length < 16) { binDataValue = "0" + binDataValue; }
            if (binDataValue.Substring(0, 1) == "1")
            {
                int decData = Convert.ToInt32(data, 16);
                decData = 0 - decData;
                result = decData.ToString("X").Substring(decData.ToString("X").Length - 4, 4);
                result = "-" + Convert.ToInt32(result, 16).ToString();
            }
            else
            {
                result = Convert.ToInt32(data, 16).ToString(); ;
            }
            return result;
        }

        private string ReverseString(string response, int format)
        {
            int count = 0;
            string revResponse = "";

            for (count = response.Length - 2; count >= 0; count -= 2)
            {
                revResponse += response.Substring(count, 2);
            }
            //return revResponse.TrimStart('0');
            if (format == 0)
            { revResponse = Convert.ToInt32(revResponse, 16).ToString(); }
            return revResponse;
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblExport_Click(object sender, EventArgs e)
        {
            DataGridToExcel();
        }
        private void SaveCalibrationData(string fileName)
        {
            StreamWriter wr = new StreamWriter(fileName);
            wr.Write("\r\n\n" + "Calibration Parameters " + "\t" + " Values \r\n" + "\r\n");
            wr.Write(lblFactorV.Text + "\t" + txtFactorV.Text + "\n");
            wr.Write(lblFactorIPhase.Text + "\t" + txtFactorIPhase.Text + "\n");
            wr.Write(lblFactorINeutral.Text + "\t" + txtFactorINeutral.Text + "\n");
            wr.Write(lblPhaseP1WH.Text + "\t" + txtPhaseP1WH.Text + "\n");
            wr.Write(lblNeutralP1WH.Text + "\t" + txtNeutralP1WH.Text + "\n");
            wr.Write(lblPhaseISDelay.Text + "\t" + txtPhaseISDelay.Text + "\n");
            wr.Write(lblNeutralICDelay.Text + "\t" + txtNeutralICDelay.Text + "\n");
            wr.Write(lblNeutralPMagSlopeLow.Text + "\t" + txtNeutralPMagSlopeLow.Text + "\n");
            wr.Write(lblNeutralPMagSlopeHigh.Text + "\t" + txtNeutralPMagSlopeHigh.Text + "\n");
            wr.Write(lblNeutralPPhaseSlopeLow.Text + "\t" + txtNeutralPPhaseSlopeLow.Text + "\n");
            wr.Write(lblNeutralPPhaseSlopeHigh.Text + "\t" + txtNeutralPPhaseSlopeHigh.Text + "\n");
            wr.Write(lblOffsetIPhase.Text + "\t" + txtOffsetIPhase.Text + "\n");
            wr.Write(lblOffsetINeutral.Text + "\t" + txtOffsetINeutral.Text + "\n");
            wr.Write(lblOffsetPPhase.Text + "\t" + txtOffsetPPhase.Text + "\n");
            wr.Write(lblOffsetPNeutral.Text + "\t" + txtOffsetPNeutral.Text + "\n");
            wr.Write(lblCreepPhaseEnergy.Text + "\t" + txtCreepPhaseEnergy.Text + "\n");
            wr.Write(lblCreepNeutralEnergy.Text + "\t" + txtCreepNeutralEnergy.Text + "\n");
            wr.Write(lblMMICFGByte1.Text + "\t" + txtMMICFGByte1.Text + "\n");
            wr.Write(lblMMICFGByte2.Text + "\t" + txtMMICFGByte2.Text + "\n");
            wr.Write(lblMMICFGByte3.Text + "\t" + txtMMICFGByte3.Text + "\n");
            wr.Write(lblMMICFGByte4.Text + "\t" + txtMMICFGByte4.Text + "\n");
            wr.Write(lblMMICFGByte5.Text + "\t" + txtMMICFGByte5.Text + "\n");
            wr.Write(lblMMICFGByte6.Text + "\t" + txtMMICFGByte6.Text + "\n");
            wr.Write(lblSWTPhaseCompFactor.Text + "\t" + txtSWTPhaseCompFactor.Text + "\n");
            wr.Write(lblSWTNeutralCompFactor.Text + "\t" + txtSWTNeutralCompFactor.Text + "\n");
            wr.Write(lblCRCbyte.Text + "\t" + txtCRCbyte.Text + "\n");
            wr.Close();
        }

        void DataGridToExcel()
        {
            try
            {
                // Create new SaveFileDialog object
                SaveFileDialog DialogSave = new SaveFileDialog();

                // Default file extension
                DialogSave.DefaultExt = "Excel Workbook";

                // Available file extensions
                DialogSave.Filter = "Excel file (*.xls)|*.xls";

                // Adds a extension if the user does not
                DialogSave.AddExtension = true;

                // Restores the selected directory, next time
                DialogSave.RestoreDirectory = true;

                ////To Set the Default FileName as the MeterID
                //DialogSave.FileName = "ReadOutData";

                // Dialog title
                DialogSave.Title = "Save Dialog";

                // Startup directory
               // DialogSave.InitialDirectory = System.Windows.Forms.Application.StartupPath;
                DialogSave.FileName = "Cal_Structure_" + String.Format("{0:ssmmHH}",DateTime.Now);
                // Show the dialog and process the result
                if (DialogSave.ShowDialog() == DialogResult.OK)
                {
                    DialogSave.FileName.Trim();
                    if (DialogSave.FileName == "")
                    {
                        return;
                    }
                }
                else
                {
                    return;
                }


                SaveCalibrationData(DialogSave.FileName);

                DialogSave.Dispose();
                DialogSave = null;
                MessageBox.Show("Data Saved Successfully", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void frmReadCalibrationStruct_Load(object sender, EventArgs e)
        {

        }

    }
}
