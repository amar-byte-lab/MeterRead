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

namespace APP_E150MicroStar
{
    public partial class frmMeterSignature : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        public frmMeterSignature()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {

        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox[] txtboxobject = new TextBox[] { };
               
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                int rcnt = dataGridView1.RowCount - 1;
                while (rcnt >= 0) { dataGridView1.Rows[rcnt--].Cells[2].Value = ""; }

                this.Enabled = false;
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.ReadByteFromMeter(DLMSDataStracture.ReadMeterInfoDataStracture.ReadMeterInfoOBIS_3PHDLMS, txtboxobject, "0", 100M, DLMSDataStracture.ReadMeterInfoDataStracture.ReadMeterInfoClassID, DLMSDataStracture.ReadMeterInfoDataStracture.ReadMeterInfoValueAttribute)) { return; }
                if (!FillDataInGrid(GlobalObjects.objSerialComm.ReceiveBuffer))
                    objLI.DisplayStatusMsg("Reading Successfull!", false);
                Application.DoEvents();
                Application.DoEvents();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                
                this.Enabled = true;
            }
        }
        private bool FillDataInGrid(byte[] Blockdata)
        {
            try
            {
                if (Blockdata.Length != 0)
                {
                    int startDataindx = 18;
                    int startIDX = 15;
                    int EndIDX = 2;
                    string infodata = string.Empty;
                    if (Blockdata[startDataindx + 1] >= 0x3F)
                    {
                        startIDX = 17;
                        EndIDX = 2;
                        string[] dataval = DLMSDataStracture.DLMSDataFormator(Blockdata, startDataindx, true);
                        if (dataval.Length >= 1)
                        {
                            infodata = dataval[0];

                            dataGridView1.Rows[0].Cells[2].Value = infodata.Substring(0, 6).Replace("-", "");
                            dataGridView1.Rows[1].Cells[2].Value = infodata.Substring(6, 5);
                            dataGridView1.Rows[2].Cells[2].Value = infodata.Substring(11, 3);
                            dataGridView1.Rows[3].Cells[2].Value = infodata.Substring(14, 3);
                            dataGridView1.Rows[4].Cells[2].Value = infodata.Substring(17, 2);
                            //net meter id
                            char[] netid = (infodata.Substring(22, 1)).ToCharArray();
                            int netid1 = Convert.ToInt32(netid[0]);
                            dataGridView1.Rows[5].Cells[2].Value = netid1;
                            //NO. LS Days
                            char[] lsdays = (infodata.Substring(23, 1)).ToCharArray();
                            int lsdays1 = Convert.ToInt32(lsdays[0]);
                            dataGridView1.Rows[6].Cells[2].Value = lsdays1;
                            //EEprom Size
                            if (infodata.Substring(2,1).Contains("3") || infodata.Substring(2,1).Contains("9"))
                            {
                                dataGridView1.Rows[7].Cells[2].Value = "512k  ( 64K )";
                            }
                            if (infodata.Substring(2,1).Contains("2") || infodata.Substring(2,1).Contains("8"))
                            {
                                dataGridView1.Rows[7].Cells[2].Value = "256k  ( 32K )";
                            }
                            if (!infodata.Substring(2,1).Contains("3") && !infodata.Substring(2,1).Contains("9") && !infodata.Substring(2,1).Contains("2") && !infodata.Substring(2,1).Contains("8"))
                            {
                                dataGridView1.Rows[7].Cells[2].Value = "Undefined Memory";
                            }
                            


                        }
                    }//--------For Meters like Net Metering having 64 Byte Signature Info
                        else if (Blockdata[startDataindx + 1] >= 0x14)
                        {
                            startIDX = 16;
                            EndIDX = 2;
                            string[] dataval = DLMSDataStracture.DLMSDataFormator(Blockdata, startDataindx, true);
                            if (dataval.Length >= 1)
                            {
                                infodata = dataval[0];
                                dataGridView1.Rows[0].Cells[2].Value = infodata.Substring(0, 6).Replace("-", "");
                                dataGridView1.Rows[1].Cells[2].Value = infodata.Substring(6, 3);
                                dataGridView1.Rows[2].Cells[2].Value = infodata.Substring(9, 3);
                                dataGridView1.Rows[3].Cells[2].Value = infodata.Substring(12, 3);
                                dataGridView1.Rows[4].Cells[2].Value = infodata.Substring(15, 2);
                                dataGridView1.Rows[5].Cells[2].Value = "NA";
                                dataGridView1.Rows[6].Cells[2].Value = "NA";

                            } //--------For Meters like HTCT Variants with voltage 63.5V having 30 Byte Signature Info

                        }


                    }
                    else
                    {
                        MessageBox.Show("Invalid Data !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }


                    Application.DoEvents();
                    return true;
                }
            


            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void frmMeterInfo_Load(object sender, EventArgs e)
        {
            int nRowIndex = 0;
            dataGridView1.Rows.Add();
            dataGridView1.Rows[nRowIndex].Cells[0].Value = (nRowIndex + 1).ToString();
            dataGridView1.Rows[nRowIndex].Cells[1].Value = "Firmware Version";
            dataGridView1.Rows[nRowIndex].Cells[2].Value = "";
            nRowIndex++;
            dataGridView1.Rows.Add();
            dataGridView1.Rows[nRowIndex].Cells[0].Value = (nRowIndex + 1).ToString();
            dataGridView1.Rows[nRowIndex].Cells[1].Value = "Voltage Rating";
            dataGridView1.Rows[nRowIndex].Cells[2].Value = "";
            nRowIndex++;
            dataGridView1.Rows.Add();
            dataGridView1.Rows[nRowIndex].Cells[0].Value = (nRowIndex + 1).ToString();
            dataGridView1.Rows[nRowIndex].Cells[1].Value = "Basic Current";
            dataGridView1.Rows[nRowIndex].Cells[2].Value = "";
            nRowIndex++;
            dataGridView1.Rows.Add();
            dataGridView1.Rows[nRowIndex].Cells[0].Value = (nRowIndex + 1).ToString();
            dataGridView1.Rows[nRowIndex].Cells[1].Value = "Max Current";
            dataGridView1.Rows[nRowIndex].Cells[2].Value = "";
            nRowIndex++;
            dataGridView1.Rows.Add();
            dataGridView1.Rows[nRowIndex].Cells[0].Value = (nRowIndex + 1).ToString();
            dataGridView1.Rows[nRowIndex].Cells[1].Value = "Meter Type";
            dataGridView1.Rows[nRowIndex].Cells[2].Value = "";
            nRowIndex++;
            dataGridView1.Rows.Add();
            dataGridView1.Rows[nRowIndex].Cells[0].Value = (nRowIndex + 1).ToString();
            dataGridView1.Rows[nRowIndex].Cells[1].Value = "Net Meter ID";
            dataGridView1.Rows[nRowIndex].Cells[2].Value = "";
            nRowIndex++;
            dataGridView1.Rows.Add();
            dataGridView1.Rows[nRowIndex].Cells[0].Value = (nRowIndex + 1).ToString();
            dataGridView1.Rows[nRowIndex].Cells[1].Value = "No.Of LS Days(As Per 30 min IP)";
            dataGridView1.Rows[nRowIndex].Cells[2].Value = "";
            nRowIndex++;
            dataGridView1.Rows.Add();
            dataGridView1.Rows[nRowIndex].Cells[0].Value = (nRowIndex + 1).ToString();
            dataGridView1.Rows[nRowIndex].Cells[1].Value = "EEPROM Size";
            dataGridView1.Rows[nRowIndex].Cells[2].Value = "";

            

            Application.DoEvents();
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

       
        
    }
}
