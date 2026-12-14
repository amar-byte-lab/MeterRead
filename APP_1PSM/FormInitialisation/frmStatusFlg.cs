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
using System.Text.RegularExpressions;
using ApplicationInterface;
namespace App_1Phase.FormInitialisation
{
    public partial class frmStatusFlg : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        LayerInterface objLI = new LayerInterface();
        byte[] HDLCCommand = new byte[200];
        string data = string.Empty;
        bool isStop = false;
        public frmStatusFlg()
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
            lblClose.Enabled = false;
            lblRead.Enabled = false;
            lblExport.Enabled = false;
            isStop = false;
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                TextBox[] texobj = new TextBox[] { };


                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                while (!isStop)
                {
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.ReadStatusFlagDataStracture.ReadStatusFlagOBIS, texobj, "0", 100M, DLMSDataStracture.ReadStatusFlagDataStracture.ReadStatusFlagClassID, DLMSDataStracture.ReadStatusFlagDataStracture.ReadStatusFlagValueAttribute)) { return; }
                if(!FillDataInGrid(GlobalObjects.objSerialComm.ReceiveBuffer))break;
                    Thread.Sleep(100);
                }
                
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
                lblClose.Enabled = true;
                lblRead.Enabled = true;
                lblExport.Enabled = true;

            }
        }
        private bool FillDataInGrid(byte[] Blockdata)
        {
            try
            {
                string data = string.Empty;
                int capture_object_definition;               
                int nRowIndex = 0;
                int nByteIndex = 18;
                int byteCnt = nByteIndex + 2;
                string[] strvalue = new string[56];
                capture_object_definition = Blockdata[nByteIndex + 1];

                byte[] buffer = new byte[capture_object_definition];

                while (nRowIndex < capture_object_definition)
                {
                    buffer[nRowIndex++] = Blockdata[byteCnt++];
                }

                string response = DLMSDataStracture.GetHexStringPatternByte(buffer);
                data = response.Substring(response.IndexOf('(') + 1, 4);
                string resp1 = data.Substring(0, 2);
                string resp2 = data.Substring(2, 2);
                string[] result = new string[11];
                int colCount = dgvStatusFlag.RowCount - 1;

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

                string binresp2 = Convert.ToString(Convert.ToInt32(resp2, 16), 2);//Convert.ToString(Convert.ToInt16(resp2), 2);
                while (binresp2.Length < 8) { binresp2 = "0" + binresp2; }
                if (binresp2.Substring(7, 1) == "1") { result[2] = "Above 10 Amp"; }
                else { result[2] = "Below 10 Amp"; }
                if (binresp2.Substring(6, 1) == "1") { result[1] = "Below Creep"; }
                else { result[1] = "Above Creep"; }
                if (binresp2.Substring(5, 1) == "1") { result[0] = "Lead"; }
                else { result[0] = "Lag"; }

                colCount = 0;
                dgvStatusFlag.Rows.Add();
                dgvStatusFlag.Rows[dgvStatusFlag.RowCount - 1].Cells[colCount++].Value = dgvStatusFlag.RowCount;
                while (colCount <= 11)
                {
                    dgvStatusFlag.Rows[dgvStatusFlag.RowCount - 1].Cells[colCount].Value = result[colCount-1];
                    colCount++;
                }
                dgvStatusFlag.CurrentCell = dgvStatusFlag[0, dgvStatusFlag.RowCount - 1]; Application.DoEvents();
                Application.DoEvents();
                Application.DoEvents();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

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
                if (dgvStatusFlag.RowCount > 1)
                {
                    wr.Write("\r\n" + "         Status Flag Parameters " + "\r\n" + "\r\n");
                    for (int i = 0; i < this.dgvStatusFlag.Columns.Count; i++)
                    {
                        wr.Write(this.dgvStatusFlag.Columns[i].HeaderText.ToString().ToUpper() + "\t");
                    }
                    wr.WriteLine();

                    for (int i = 0; i < (this.dgvStatusFlag.Rows.Count - 1); i++)
                    {
                        for (int j = 0; j < this.dgvStatusFlag.Columns.Count; j++)
                        {
                            if (this.dgvStatusFlag.Rows[i].Cells[j].Value != null)
                                wr.Write(this.dgvStatusFlag.Rows[i].Cells[j].Value + "\t");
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
        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblExport_Click(object sender, EventArgs e)
        {
            DataGridToExcel();
        }

        private void lblStop_Click(object sender, EventArgs e)
        {
            isStop = true;
            Application.DoEvents();
        }

        private void frmStatusFlg_Load(object sender, EventArgs e)
        {

        }
 
    }
}
