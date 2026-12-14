using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.IO;
using System.Collections;
using ApplicationInterface;
using SerialCommunication;
namespace APP_1PhaseNonDLMS
{
    public partial class frmReadCalibrationData : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        IECSerialComm objIECSerial = new IECSerialComm();
        IECLayerInterface objIECLI = new IECLayerInterface();
        IECCommonMethods objiecCmmmethod = new IECCommonMethods();
        
        public frmReadCalibrationData()
        {
           
           
            InitializeComponent();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
             

        private string ReverseString(string response, int format)
        {
            int count = 0;
            string revResponse="";

            for (count = response.Length - 2; count >= 0; count-=2)
            {
                revResponse += response.Substring(count, 2);
            }
            //return revResponse.TrimStart('0');
            if (format == 0)
            { revResponse= Convert.ToInt32(revResponse, 16).ToString(); }
            return revResponse;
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
                result ="-" +  Convert.ToInt32(result, 16).ToString();
            }
            else
            {
                result = Convert.ToInt32(data, 16).ToString(); ;
            }
            return result;
        }

        private void DisplayCalibrationData(string[] response)
        {
            string strResp = response[0];
            txtFactorV.Text = ReverseString(strResp.Substring(0, 8),0);
            txtFactorIPhase.Text = ReverseString(strResp.Substring(8, 8), 0);
            txtFactorINeutral.Text = ReverseString(strResp.Substring(16, 8), 0);
            txtPhaseP1WH.Text = ReverseString(strResp.Substring(24, 8), 0);
            txtNeutralP1WH.Text = ReverseString(strResp.Substring(32, 8), 0);
            txtPhaseISDelay.Text = ReverseString(strResp.Substring(40, 2), 0);
            txtNeutralICDelay.Text = ReverseString(strResp.Substring(42, 2), 0);
            
//            txtNeutralPMagSlopeLow.Text = GetData(ReverseString(strResp.Substring(44, 8), 0));
            txtNeutralPMagSlopeLow.Text = ReverseString(strResp.Substring(44, 8), 0);
            txtNeutralPMagSlopeHigh.Text = ReverseString(strResp.Substring(52, 8), 0);
 //           txtNeutralPPhaseSlopeLow.Text = ReverseString(strResp.Substring(52, 4), 0);
 //           txtNeutralPPhaseSlopeHigh.Text = ReverseString(strResp.Substring(56, 4), 0);

            strResp = response[1];
            txtOffsetIPhase.Text = ReverseString(strResp.Substring(0, 2), 0);
            txtOffsetINeutral.Text = ReverseString(strResp.Substring(2, 2), 0);
            txtOffsetPPhase.Text = ReverseString(strResp.Substring(4, 2), 0);
            txtOffsetPNeutral.Text = ReverseString(strResp.Substring(6, 2), 0);
            txtCreepPhaseEnergy.Text = ReverseString(strResp.Substring(8, 4), 0);
            txtCreepNeutralEnergy.Text = ReverseString(strResp.Substring(12, 4), 0);
            txtMMICFGByte1.Text = "0x" + ReverseString(strResp.Substring(16, 2), 1);
            txtMMICFGByte2.Text = "0x" + ReverseString(strResp.Substring(18, 2), 1);
            txtMMICFGByte3.Text = "0x" + ReverseString(strResp.Substring(20, 2), 1);
            txtMMICFGByte4.Text = "0x" + ReverseString(strResp.Substring(22, 2), 1);
            txtMMICFGByte5.Text = "0x" + ReverseString(strResp.Substring(24, 2), 1);
            txtMMICFGByte6.Text = "0x" + ReverseString(strResp.Substring(26, 2), 1);
            txtSWTPhaseCompFactor.Text = GetData(ReverseString(strResp.Substring(28, 4), 1));
            txtSWTNeutralCompFactor.Text = GetData(ReverseString(strResp.Substring(32, 4), 1));
            txtCRCbyte.Text = ReverseString(strResp.Substring(36, 2), 0);

        }
 
        private void btnReadCalibData_Click(object sender, EventArgs e)
        {
              
            objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();              
            string readresponse = "";
            List<string> commandList = new List<string>() { "CalibrationStructure_RCommand1", "CalibrationStructure_RCommand2", "CalibrationStructure_RCommand3" };
            string[] readdata = new string[commandList.Count];
           
            try
            {
                panelReadCalibrationdata.Enabled = false;      
                this.Cursor = Cursors.WaitCursor;
                if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return;
                int commandCount = 0;
                while (commandCount < commandList.Count)
                {                 
                     readresponse = objIECLI.ReadDataBuffer(commandList[commandCount]);
                     readdata[commandCount++] = objiecCmmmethod.GetMattachedRecords(readresponse);
                    if (readresponse.IndexOf("Error") >= 0)                     
                    {
                        MessageBox.Show("Meter Response :" + readresponse, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        objIECLI.DisplayStatusMsg("Invalid Meter Response !", true);
                        return;
                    }                  
                        Application.DoEvents();
                }
                if (readresponse.IndexOf("Error") < 0) DisplayCalibrationData(readdata);
                objIECLI.DisplayStatusMsg("Command Executed !", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objIECLI.IECAssociationDisconnect();
                this.Cursor = Cursors.Default;
                panelReadCalibrationdata.Enabled = true;
            }       
     
        }

       

        private void SaveCalibrationData(string fileName)
        {
            StreamWriter wr = new StreamWriter(fileName);
            wr.Write("\r\n\n" + "Calibration Parameters " + "\t" + " Values \r\n" + "\r\n");
            wr.Write(lblFactorV.Text  + "\t" + txtFactorV.Text +"\n");
            wr.Write (lblFactorIPhase.Text + "\t" + txtFactorIPhase.Text +"\n");
            wr.Write(lblFactorINeutral.Text + "\t" + txtFactorINeutral.Text + "\n");
            wr.Write(lblPhaseP1WH.Text + "\t" + txtPhaseP1WH.Text + "\n");
            wr.Write(lblNeutralP1WH.Text + "\t" + txtNeutralP1WH.Text + "\n");
            wr.Write(lblPhaseISDelay.Text + "\t" + txtPhaseISDelay.Text + "\n");
            wr.Write(lblNeutralICDelay.Text + "\t" + txtNeutralICDelay.Text + "\n");
            wr.Write(lblNeutralPMagSlopeLow.Text + "\t" + txtNeutralPMagSlopeLow.Text + "\n");
            wr.Write(lblNeutralPMagSlopeHigh.Text + "\t" + txtNeutralPMagSlopeHigh.Text + "\n");
    //        wr.Write(lblNeutralPPhaseSlopeLow.Text + "\t" + txtNeutralPPhaseSlopeLow.Text + "\n");
    //        wr.Write(lblNeutralPPhaseSlopeHigh.Text + "\t" + txtNeutralPPhaseSlopeHigh.Text + "\n");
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
                DialogSave.InitialDirectory = System.Windows.Forms.Application.StartupPath;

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

        private void btnSaveCalibData_Click(object sender, EventArgs e)
        {
            DataGridToExcel();
        }

        private void Reset()
        {
            txtFactorV.Text = "";
            txtFactorIPhase.Text = "";
            txtFactorINeutral.Text = "";
            txtPhaseP1WH.Text = "";
            txtNeutralP1WH.Text = "";
            txtPhaseISDelay.Text = "";
            txtNeutralICDelay.Text = "";
            txtNeutralPMagSlopeLow.Text = "";
            txtNeutralPMagSlopeHigh.Text = "";
      //      txtNeutralPPhaseSlopeLow.Text = "";
     //       txtNeutralPPhaseSlopeHigh.Text = "";
            txtOffsetIPhase.Text = "";
            txtOffsetINeutral.Text = "";
            txtOffsetPPhase.Text = "";
            txtOffsetPNeutral.Text = "";
            txtCreepPhaseEnergy.Text = "";
            txtCreepNeutralEnergy.Text = "";
            txtMMICFGByte1.Text = "";
            txtMMICFGByte2.Text = "";
            txtMMICFGByte3.Text = "";
            txtMMICFGByte4.Text = "";
            txtMMICFGByte5.Text = "";
            txtMMICFGByte6.Text = "";
            txtSWTPhaseCompFactor.Text = "";
            txtSWTNeutralCompFactor.Text = "";
            txtCRCbyte.Text = "";

        }

        private void frmReadCalibrationData_Load(object sender, EventArgs e)
        {
            Reset();
        }


    }
}
