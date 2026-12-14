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
    public partial class frmReadStatus : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        IECSerialComm objIECSerial = new IECSerialComm();
        IECLayerInterface objIECLI = new IECLayerInterface();
        IECCommonMethods objiecCmmmethod = new IECCommonMethods();
        bool flgRead = false; 
        public frmReadStatus()
        {
            InitializeComponent();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void DisplayStatus(string response)
        {
            try
            {
                string data = response.Substring(response.IndexOf('(') + 1, 4);
                string resp1 = data.Substring(0, 2);
                string resp2 = data.Substring(2, 2);
                string[] result=new string[11];
                int colCount = gridReadStatusFlag.RowCount-1;

                string binresp1 = Convert.ToString(Convert.ToInt32(resp1, 16), 2);//Convert.ToString(Convert.ToInt16(resp1), 2);
                while (binresp1.Length < 8) { binresp1 = "0" + binresp1; }
                if (binresp1.Substring(7, 1) == "1") { result[10] = "Neutral"; }
                else { result[10] = "Phase"; }
                if (binresp1.Substring(6, 1) == "1") { result[9] = "Export"; }
                else { result[9] = "Import"; }
                if (binresp1.Substring(5, 1) == "1") { result[8] = "Export"; }
                else { result[8] = "Import"; }
                if (binresp1.Substring(4, 1) == "1") { result[7] = "Export"; }
                else { result[7] = "Import"; }
                if (binresp1.Substring(3, 1) == "1") { result[6] = "Below Creep"; }
                else { result[6] = "Above Creep"; }
                if (binresp1.Substring(2, 1) == "1") { result[5] = "Below Creep"; }
                else { result[5] = "Above Creep"; }
                if (binresp1.Substring(1, 1) == "1") { result[4] = "Detected"; }
                else { result[4] = "Not Detected"; }
                if (binresp1.Substring(0, 1) == "1") { result[3] = "Above 10 Amp"; }
                else { result[3] = "Below 10 Amp"; }

                string binresp2 = Convert.ToString(Convert.ToInt32(resp2, 16),2);//Convert.ToString(Convert.ToInt16(resp2), 2);
                while (binresp2.Length < 8) { binresp2 = "0" + binresp2; }
                if (binresp2.Substring(7, 1) == "1") { result[2] = "Above 10 Amp"; }
                else { result[2] = "Below 10 Amp"; }
                if (binresp2.Substring(6, 1) == "1") { result[1] = "Below Creep"; }
                else { result[1] = "Above Creep"; }
                if (binresp2.Substring(5, 1) == "1") { result[0] = "Lead"; }
                else { result[0] = "Lag"; }

                colCount = 0;
                gridReadStatusFlag.RowCount ++;
                while (colCount <= 10)
                {
                    gridReadStatusFlag.Rows[gridReadStatusFlag.RowCount - 2].Cells[colCount].Value = result[colCount];
                    colCount++;
                }
                gridReadStatusFlag.CurrentCell = gridReadStatusFlag[0, gridReadStatusFlag.RowCount - 2];
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

       

        private void frmReadStatus_Load(object sender, EventArgs e)
        {
            gridReadStatusFlag.RowCount = 1;
        }

        private void btnReadStatus_Click(object sender, EventArgs e)
        {
            objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();
            string readresponse = "";
            int cmdCnt = 0;
            try
            {
                btnHold.Enabled = true;
                btnReadStatus.Enabled = false;
                btnCancel.Enabled = false;
                btnSave.Enabled = false;
                this.Cursor = Cursors.WaitCursor;
                if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return;
                do
                {
                    readresponse = objIECLI.ReadDataBuffer("StatusFlag_RCommand");
                    if (readresponse.IndexOf("Error") >= 0)
                    {
                        MessageBox.Show("Meter Response :" + readresponse, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        objIECLI.DisplayStatusMsg("Invalid Meter Response !", true);
                        return;
                    }
                    DisplayStatus(readresponse);
                    if (cmdCnt >= 65535) cmdCnt = 1;
                    if (flgRead) break;
                    Application.DoEvents();
                    Application.DoEvents();
                    Application.DoEvents();
                } while (readresponse.IndexOf("Error") < 0);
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
                stslblReadStatus.Text = "";
                btnHold.Enabled = true;
                btnReadStatus.Enabled = true;
                btnCancel.Enabled = true;
                btnSave.Enabled = true;
                flgRead = false;
            }

        }
         
        private void btnHold_Click(object sender, EventArgs e)
        {
            flgRead = true;
            btnReadStatus.Enabled = true;
            btnCancel.Enabled = true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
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
                //DialogSave.Filter = "Excel file (*.xls)|*.xls|All files (*.*)|*.*";
                DialogSave.Filter = "Excel file (*.xls)|*.xls";
                // Adds a extension if the user does not
                DialogSave.AddExtension = true;

                // Restores the selected directory, next time
                DialogSave.RestoreDirectory = true;

                //To Set the Default FileName as the MeterID
                DialogSave.FileName = "StatusFlags";

                // Dialog title
                DialogSave.Title = "Save Dialog";

                // Startup directory
                //DialogSave.InitialDirectory = System.Windows.Forms.Application.StartupPath;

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
                StreamWriter wr = new StreamWriter(DialogSave.FileName);
                /*For General ReadOut*/
                if (gridReadStatusFlag.RowCount > 1)
                {
                    wr.Write("\r\n" + "         Status Flag Parameters " + "\r\n" + "\r\n");
                    for (int i = 0; i < this.gridReadStatusFlag.Columns.Count; i++)
                    {
                        wr.Write(this.gridReadStatusFlag.Columns[i].HeaderText.ToString().ToUpper() + "\t");
                    }
                    wr.WriteLine();

                    for (int i = 0; i < (this.gridReadStatusFlag.Rows.Count - 1); i++)
                    {
                        for (int j = 0; j < this.gridReadStatusFlag.Columns.Count; j++)
                        {
                            if (this.gridReadStatusFlag.Rows[i].Cells[j].Value != null)
                                wr.Write(this.gridReadStatusFlag.Rows[i].Cells[j].Value + "\t");
                            else
                            {
                                wr.Write("\t");
                            }
                        }
                        wr.WriteLine();
                    }
                }
                wr.Close();
                DialogSave.Dispose();
                DialogSave = null;
                MessageBox.Show("Data Saved Successfully", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DataGridToExcel();
        }
    }
}
