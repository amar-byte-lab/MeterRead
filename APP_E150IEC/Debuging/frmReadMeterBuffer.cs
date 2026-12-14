using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Collections;
using ApplicationInterface;
using SerialCommunication;
namespace APP_1PhaseNonDLMS
{
    public partial class frmReadMeterBuffer : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        IECSerialComm objIECSerial = new IECSerialComm();
        IECLayerInterface objIECLI = new IECLayerInterface();
        IECCommonMethods objiecCmmmethod = new IECCommonMethods();
        bool flgread = false; 
        public frmReadMeterBuffer()
        {
            InitializeComponent();
        }

        private void frmReadMeterBuffer_Load(object sender, EventArgs e)
        {
            stsmshreadbuffer.Text = "";
            datagriddisplay.RowCount = 1;
            btnhold.Enabled = false;
            btnsave.Enabled = false;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            btnhold.Enabled = true;
            btnRead.Enabled = false;
            btnsave.Enabled = false;
            btnCancel.Enabled = false;
            flgread = false;
            datagriddisplay.RowCount = 1;
           
            ReadMeterBuffer();
            btnsave.Enabled = true;
            btnCancel.Enabled = true;
            btnRead.Enabled = true;
        }
 
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void ReadMeterBuffer()
        {
                
            objIECLI.UpdatedLed += new IECLayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();              
            string readresponse = "";
            int cmdCnt = 0;
            try
            {                
                this.Cursor = Cursors.WaitCursor;
                if (!objIECLI.ConnectToIECMeter((int)IECLayerInterface.IECSignOnMode._IEC_MANUFACURER)) return;
                do
                {
                    readresponse = objIECLI.ReadDataBuffer("MeterBuffer_RCommand1");
                    if (readresponse.IndexOf("Error") < 0)
                    {
                        readresponse += objIECLI.ReadDataBuffer("MeterBuffer_RCommand2");
                        if (readresponse.IndexOf("Error") < 0) DisplayReadBuffer(readresponse);
                    }
                    else
                    {
                        MessageBox.Show("Meter Response :" + readresponse, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        objIECLI.DisplayStatusMsg("Invalid Meter Response !", true);
                        return;
                    }                   
                    if (cmdCnt >= 65535) cmdCnt = 1;
                    if (flgread) break;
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
                flgread = false;
                this.Cursor = Cursors.Default;               
            }       
      
      

        }

     /// <summary>
     /// Data Index	Parameter byte struct are as below received from fw team @ 20th Aug 2019
        //0-1	Inst Voltage
        //2-5	Current Phase
        //6-9	Current Neutral
        //10-13	Active Power Phase
        //14-17	Active Power Neutral
        //18-21	Apparent Power Phase
        //22-25	Apparent Power Neutral
        //26-29	Reactive power Phase
        //30-33	Reactive power Neutral
        //34-35	Frequency
        //36-37	Power factor
        //38	Magnetron Data (MSB bit Magnetron pin status, 7 LBS bits Magnetron tamper count)
        //39	DC HALL SENDOR STATUS
        //40	AC HALL SENSOR 1 STATUS
        //41	AC HALL SENSOR 2 STATUS

     /// </summary>
     /// <param name="strcmdresponse"></param>
        private void DisplayReadBuffer(string strcmdresponse)
        {
            try
            {
                decimal number = 0;

                strcmdresponse = objiecCmmmethod.GetMattachedRecords(strcmdresponse);
                string []strvalue=new string[512];
                if (strcmdresponse.Length >= 80)
                {
                    string StrData = objIECSerial.HexToDecimalConversion(strcmdresponse.Substring(0, 4));
                    if (Decimal.TryParse(StrData, out number)) { strvalue[0] = (Convert.ToDecimal(StrData)/100).ToString("0.00"); }
                    else strvalue[0] = StrData;
                    StrData = objIECSerial.HexToDecimalConversion(strcmdresponse.Substring(4, 8));
                    if (Decimal.TryParse(StrData, out number)) { strvalue[1] = (Convert.ToDecimal(StrData)/1000).ToString("0.000"); }
                    else strvalue[1] = StrData;
                    StrData = objIECSerial.HexToDecimalConversion(strcmdresponse.Substring(12, 8));
                    if (Decimal.TryParse(StrData, out number)) { strvalue[2] = (Convert.ToDecimal(StrData)/1000).ToString("0.000"); }
                    else strvalue[2] = StrData;
                    StrData = objIECSerial.HexToDecimalConversion(strcmdresponse.Substring(20, 8));
                    if (Decimal.TryParse(StrData, out number)) { strvalue[3] = (Convert.ToDecimal((Int32)Convert.ToInt64(StrData)) / 100000).ToString("0.00000"); }
                    else strvalue[3] = StrData;
                    StrData = objIECSerial.HexToDecimalConversion(strcmdresponse.Substring(28, 8));
                    if (Decimal.TryParse(StrData, out number)) { strvalue[4] = (Convert.ToDecimal((Int32)Convert.ToInt64(StrData)) / 100000).ToString("0.00000"); }
                    else strvalue[4] = StrData;
                    StrData = objIECSerial.HexToDecimalConversion(strcmdresponse.Substring(36, 8));
                    if (Decimal.TryParse(StrData, out number)) { strvalue[5] = (Convert.ToDecimal((Int32)Convert.ToInt64(StrData)) / 100000).ToString("0.00000"); }
                    else strvalue[5] = StrData;
                    StrData = objIECSerial.HexToDecimalConversion(strcmdresponse.Substring(44, 8));
                    if (Decimal.TryParse(StrData, out number)) { strvalue[6] = (Convert.ToDecimal((Int32)Convert.ToInt64(StrData)) / 100000).ToString("0.00000"); }
                    else strvalue[6] = StrData;
                    StrData = objIECSerial.HexToDecimalConversion(strcmdresponse.Substring(52, 8));
                    if (Decimal.TryParse(StrData, out number)) { strvalue[7] = (Convert.ToDecimal((Int32)Convert.ToInt64(StrData)) / 100000).ToString("0.00000"); }
                    else strvalue[7] = StrData;
                    StrData = objIECSerial.HexToDecimalConversion(strcmdresponse.Substring(60, 8));
                    if (Decimal.TryParse(StrData, out number)) { strvalue[8] = (Convert.ToDecimal((Int32)Convert.ToInt64(StrData)) / 100000).ToString("0.00000"); }
                    else strvalue[8] = StrData;
                    StrData = objIECSerial.HexToDecimalConversion(strcmdresponse.Substring(68, 4));
                    if (Decimal.TryParse(StrData, out number)) { strvalue[9] = (Convert.ToDecimal(StrData)/100).ToString("0.00"); }
                    else strvalue[9] = StrData;
                    StrData = objIECSerial.HexToDecimalConversion(strcmdresponse.Substring(72, 4));
                    if (Decimal.TryParse(StrData, out number)) { strvalue[10] = (Convert.ToDecimal((Int16)Convert.ToInt32(StrData)) / 1000).ToString("0.000"); }
                    else strvalue[10] = StrData;
                    //-------------------New Implementation, Parsing instuction are with this method comments---------------
                    string tempValue = strcmdresponse.Substring(76, 2);
                    string binaryValue = Convert.ToString(Convert.ToInt64(tempValue, 16), 2).PadLeft(8, '0');
                    
                    strvalue[11] = binaryValue.Substring(0,1);
                    strvalue[12] = Convert.ToInt32(binaryValue.Substring(1, 7),2).ToString();


                    StrData = objIECSerial.HexToDecimalConversion(strcmdresponse.Substring(78, 2));
                    if (Decimal.TryParse(StrData, out number)) { strvalue[13] = Convert.ToDecimal(StrData).ToString("0"); }
                    else strvalue[13] = StrData;

                    StrData = objIECSerial.HexToDecimalConversion(strcmdresponse.Substring(80, 2));
                    if (Decimal.TryParse(StrData, out number)) { strvalue[14] = Convert.ToDecimal(StrData).ToString("0"); }
                    else strvalue[14] = StrData;

                    StrData = objIECSerial.HexToDecimalConversion(strcmdresponse.Substring(82, 2));
                    if (Decimal.TryParse(StrData, out number)) { strvalue[15] = Convert.ToDecimal(StrData).ToString("0"); }
                    else strvalue[15] = StrData;
                    //--------------------Old Implementation commented after receive of new updated struct as in this method comment--------------
                    //StrData = objIECSerial.HexToDecimalConversion(strcmdresponse.Substring(76, 4));
                    //if (Decimal.TryParse(StrData, out number)) { strvalue[12] = Convert.ToDecimal(StrData).ToString("0"); }
                    //else strvalue[12] = StrData;
                    //StrData = objIECSerial.HexToDecimalConversion(strcmdresponse.Substring(80, 4));
                    //if (Decimal.TryParse(StrData, out number)) { strvalue[11] = Convert.ToDecimal(StrData).ToString("0"); }
                    //else strvalue[11] = StrData;
                   
                }
                int rcnt = 0;
                    datagriddisplay.RowCount += 1;
                    while (rcnt <= 15)
                    {
                        datagriddisplay.Rows[datagriddisplay.RowCount-2].Cells[rcnt].Value = strvalue[rcnt];
                        rcnt++;
                    }

                    datagriddisplay.CurrentCell = datagriddisplay[0, datagriddisplay.RowCount - 2];
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                               
            }
        }

        private void btnhold_Click(object sender, EventArgs e)
        {
            flgread = true;
            btnRead.Enabled = true;
            btnsave.Enabled = true;
            btnCancel.Enabled = true;
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            DataGridToExcel();
        }

        /// <summary>
        /// *************************************************************************
        /// Function Name   : DataGridToExcel
        /// Description     : Opens up a Save dialog box and saves the data present  
        ///                   in the respective grid in Excel format.
        /// *************************************************************************
        /// </summary>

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
                DialogSave.FileName = "ReadBufferData";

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
                if (datagriddisplay.RowCount > 1)
                {
                    wr.Write("\r\n" + "         ReadOut Buffer Parameters " + "\r\n" + "\r\n");
                    for (int i = 0; i < this.datagriddisplay.Columns.Count; i++)
                    {
                        wr.Write(this.datagriddisplay.Columns[i].Name.ToString().ToUpper() + "\t");
                    }
                    wr.WriteLine();

                    for (int i = 0; i < (this.datagriddisplay.Rows.Count - 1); i++)
                    {
                        for (int j = 0; j < this.datagriddisplay.Columns.Count; j++)
                        {
                            if (this.datagriddisplay.Rows[i].Cells[j].Value != null)
                                wr.Write(this.datagriddisplay.Rows[i].Cells[j].Value + "\t");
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
    }
}
