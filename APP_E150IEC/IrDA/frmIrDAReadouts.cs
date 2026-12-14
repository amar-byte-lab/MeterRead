using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Collections;
using ApplicationInterface;
using SerialCommunication;
using Utilities;
namespace APP_1PhaseNonDLMS.IrDA
{
    public partial class frmIrDAReadouts : Form
    {
        IrDALayerInterface objIrDaLI = new IrDALayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        static int sno = 1;
        public frmIrDAReadouts()
        {
            InitializeComponent();
        }

        private void frmIrDAReadouts_Load(object sender, EventArgs e)
        {
            TreeViewExplorer.Nodes.Add("Meter Serial No.");
            TreeViewExplorer.Nodes.Add("Manufacturer ID");
            TreeViewExplorer.Nodes.Add("Present Cumulative Energy");
            TreeViewExplorer.Nodes.Add("Previous 6 months Tamper Status");
            TreeViewExplorer.Nodes.Add("Previous 6 months Energy Consumption");
            TreeViewExplorer.Nodes.Add("Previous 6 months Maximum Demand");
            TreeViewExplorer.Nodes.Add("Latest 5 Tamper Events-Single Wire");
            TreeViewExplorer.Nodes.Add("Latest 5 Tamper Events-Current Reversal");
            TreeViewExplorer.Nodes.Add("Latest 5 Tamper Events-Earth Loading");
            TreeViewExplorer.Nodes.Add("Latest 5 Tamper Events-Meter Cover Open");
            TreeViewExplorer.Nodes.Add("Latest 5 Tamper Events-Magnetic Tamper");
            TreeViewExplorer.Nodes.Add("Error Code");
         
            
        }

        private void lblRead_Click(object sender, EventArgs e)
         {
            try
            {
               
                if (!IsValidSelection()) return;
                //txtIrDAData.Text = "";
                Application.DoEvents();
                objIrDaLI.UpdatedLed += new IrDALayerInterface.UpdateHandler(AddressForm_PingLed);
                this.Cursor = Cursors.WaitCursor;
                txtIrDAData.Text += "\r\n=============================New Session --> " + string.Format("{0:dd/MM/yyyy hh:mm:ss}",DateTime.Now) + " =====================================";
                txtIrDAData.Text += "\r\n--> Connecting To Meter ...";
                if (!objIrDaLI.ConnectToIrDAMeters()) return;
                
                byte[] Commandlist;
                switch (TreeViewExplorer.SelectedNode.Text)
                {
                    case "Meter Serial No.":
                        txtIrDAData.Text += "\r\n" + "--> " + TreeViewExplorer.SelectedNode.Text + "...";
                        Commandlist = new byte[] { 0x3A, 0x30, 0x30, 0x34, 0x31, 0x33, 0x42, 0x43, 0x34, 0x0D, 0x0A};
                        if (!objIrDaLI.Read1P_IrDAByteFromMeter(Commandlist)) return;
                        break;
                    case "Manufacturer ID":
                        txtIrDAData.Text += "\r\n" + "--> " + TreeViewExplorer.SelectedNode.Text + "...";
                        Commandlist = new byte[] { 0x3A, 0x30, 0x30, 0x34, 0x32, 0x33, 0x41, 0x43, 0x35, 0x0D, 0x0A };
                        if (!objIrDaLI.Read1P_IrDAByteFromMeter(Commandlist)) return;
                        break;
                    case "Present Cumulative Energy":
                        txtIrDAData.Text += "\r\n" + "--> " + TreeViewExplorer.SelectedNode.Text + "...";
                        Commandlist = new byte[] { 0x3A,0x30,0x30,0x34,0x33,0x33,0x39,0x43,0x36,0x0D,0x0A };
                        if (!objIrDaLI.Read1P_IrDAByteFromMeter(Commandlist)) return;
                        break;
                    case "Previous 6 months Tamper Status":
                        txtIrDAData.Text += "\r\n" + "--> " + TreeViewExplorer.SelectedNode.Text + "...";
                        Commandlist = new byte[] { 0x3A,0x30,0x30,0x34,0x34,0x33,0x38,0x43,0x37,0x0D,0x0A };
                        if (!objIrDaLI.Read1P_IrDAByteFromMeter(Commandlist)) return;
                        break;
                    case "Previous 6 months Energy Consumption":
                        txtIrDAData.Text += "\r\n" + "--> " + TreeViewExplorer.SelectedNode.Text + "...";
                        Commandlist = new byte[] { 0x3A,0x30,0x30,0x34,0x35,0x33,0x37,0x43,0x38,0x0D,0x0A };
                        if (!objIrDaLI.Read1P_IrDAByteFromMeter(Commandlist)) return;
                        break;
                    case "Previous 6 months Maximum Demand":
                        txtIrDAData.Text += "\r\n" + "--> " + TreeViewExplorer.SelectedNode.Text + "...";
                        Commandlist = new byte[] {0x3A,0x30,0x30,0x34,0x36,0x33,0x36,0x43,0x39,0x0D,0x0A };
                        if (!objIrDaLI.Read1P_IrDAByteFromMeter(Commandlist)) return;
                        break;
                    case "Latest 5 Tamper Events-Single Wire":
                        txtIrDAData.Text += "\r\n" + "--> " + TreeViewExplorer.SelectedNode.Text + "...";
                        Commandlist = new byte[] {0x3A,0x30,0x30,0x34,0x37,0x33,0x35,0x43,0x41,0x0D,0x0A };
                        if (!objIrDaLI.Read1P_IrDAByteFromMeter(Commandlist)) return;
                        break;
                    case "Latest 5 Tamper Events-Current Reversal":
                        txtIrDAData.Text += "\r\n" + "--> " + TreeViewExplorer.SelectedNode.Text + "...";
                        Commandlist = new byte[] {0x3A,0x30,0x30,0x34,0x38,0x33,0x34,0x43,0x42,0x0D,0x0A };
                        if (!objIrDaLI.Read1P_IrDAByteFromMeter(Commandlist)) return;
                        break;
                    case "Latest 5 Tamper Events-Earth Loading":
                        txtIrDAData.Text += "\r\n" + "--> " + TreeViewExplorer.SelectedNode.Text + "...";
                        Commandlist = new byte[] {0x3A,0x30,0x30,0x34,0x39,0x33,0x33,0x43,0x43,0x0D,0x0A };
                        if (!objIrDaLI.Read1P_IrDAByteFromMeter(Commandlist)) return;
                        break;
                    case "Latest 5 Tamper Events-Meter Cover Open":
                        txtIrDAData.Text += "\r\n" + "--> " + TreeViewExplorer.SelectedNode.Text + "...";
                        Commandlist = new byte[] {0x3A,0x30,0x30,0x34,0x41,0x32,0x42,0x44,0x34,0x0D,0x0A };
                        if (!objIrDaLI.Read1P_IrDAByteFromMeter(Commandlist)) return;
                        break;
                    case "Latest 5 Tamper Events-Magnetic Tamper":
                        txtIrDAData.Text += "\r\n" + "--> " + TreeViewExplorer.SelectedNode.Text + "...";
                        Commandlist = new byte[] {0x3A,0x30,0x30,0x34,0x42,0x32,0x41,0x44,0x35,0x0D,0x0A };
                        if (!objIrDaLI.Read1P_IrDAByteFromMeter(Commandlist)) return;
                        break;
                    case "Error Code":
                        txtIrDAData.Text += "\r\n" + "--> " + TreeViewExplorer.SelectedNode.Text + "...";
                        Commandlist = new byte[] {0x3A,0x30,0x30,0x34,0x43,0x32,0x39,0x44,0x36,0x0D,0x0A };
                        if (!objIrDaLI.Read1P_IrDAByteFromMeter(Commandlist)) return;
                        break;
                    //0x3A,0x30,0x30,0x34,0x33,0x33,0x39,0x43,0x36,0x0D,0x0A,	//Present Cumulative Energy (kWh) of the Meter (6+2 Digits Numeric)
                    //0x3A,0x30,0x30,34,0x34,0x33,0x38,0x43,0x37,0x0D,0x0A,0x //Previous 6 months Tamper Status of the Meter
                    //3A,0x30,0x30,0x34,0x35,0x33,0x37,0x43,0x38,0x0D,0x0A,0x //Previous 6 months Energy Consumption (kWh) (4+2 Digits Numeric)
                   // 3A,0x30,0x30,0x34,0x36,0x33,0x36,0x43,0x39,0x0D,0x0A,0x //Previous 6 months Maximum Demand (kW) (2+2 Digits Numeric)
                   // 3A,0x30,0x30,0x34,0x37,0x33,0x35,0x43,0x41,0x0D,0x0A,0x //Latest 5 Tamper Events-Single Wire
                    //3A,0x30,0x30,0x34,0x38,0x33,0x34,0x43,0x42,0x0D,0x0A,0x //Latest 5 Tamper Events-Current Reversal
                    //3A,0x30,0x30,0x34,0x39,0x33,0x33,0x43,0x43,0x0D,0x0A,0x //Latest 5 Tamper Events-Earth Loading
                   // 3A,0x30,0x30,0x34,0x41,0x32,0x42,0x44,0x34,0x0D,0x0A,0x //Latest 5 Tamper Events-Meter Cover Open
                    //3A,0x30,0x30,0x34,0x42,0x32,0x41,0x44,0x35,0x0D,0x0A,0x //Latest 5 Tamper Events-Magnetic Tamper
                   // 3A,0x30,0x30,0x34,0x43,0x32,0x39,0x44,0x36,0x0D,0x0A, //Error Code
                        
                }
                DisplayData(GlobalObjects.objSerialComm.ReceiveBuffer);
                dataGridView1.Rows.Clear();
                //display in Grid
                DisplayGridData(GlobalObjects.objSerialComm.ReceiveBuffer, TreeViewExplorer.SelectedNode.Text);              

                txtIrDAData.Text += "\r\n" + "---------Reading Completed !-----------";
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objIrDaLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
            }
        }

        private void DisplayGridData(byte[] receivedData, string parameterlabel)
        {
            int recPayloadLen = (receivedData[1] - 48) * 16 + (receivedData[2] - 48);
            string payloaddata = "";
            int startindex = 3;
            int endindex = recPayloadLen + startindex;
            while (startindex <= endindex)
            {
                payloaddata +=  receivedData[startindex++].ToString("X2");
            }
            string[] parsedData = IrDAParsor(receivedData).Split(',');
            startindex =0;
            while (startindex < parsedData.Length)
            {
                string tempformattedval = "";
                if (parsedData.Length == 1) { dataGridView1.Rows.Add(new object[] { (startindex + 1).ToString(), parameterlabel, parsedData[startindex] }); break; }
                if (parameterlabel.Contains("Maximum Demand") || parameterlabel.Contains("Tamper Events"))
                {
                    string[] temval = parsedData[startindex].Split(' ');
                    if (temval.Length == 2)
                    {
                        tempformattedval = temval[0].Substring(0, 2) + "/" + temval[0].Substring(2, 2) + "/" + temval[0].Substring(4, 2);
                        tempformattedval += " " + temval[1].Substring(0, 2) + ":" + temval[1].Substring(2, 2);

                    }
                    else if (temval.Length == 3)
                    {
                        tempformattedval = temval[0];
                        tempformattedval += " - " + temval[1].Substring(0, 2) + "/" + temval[1].Substring(2, 2) + "/" + temval[1].Substring(4, 2);
                        tempformattedval += " " + temval[2].Substring(0, 2) + ":" + temval[2].Substring(2, 2);
                    }
                }
                else tempformattedval = parsedData[startindex];

                dataGridView1.Rows.Add(new object[] { (startindex + 1).ToString(), parameterlabel + "-" + (startindex + 1).ToString(), tempformattedval });
                startindex++;
            }
        }

        // Parse method
        private string IrDAParsor(byte[] receivedData)
        {
            string nonformateddata = "";          
            int len = GlobalObjects.objSerialComm.ASCIIHexToDecimalConversion(receivedData, 1, 2) + 5;
            for (int i = 5; i < len; i++)
            {
                if (receivedData[i] == 0x1E) nonformateddata += ",";
                else if (receivedData[i] == 0x1F) nonformateddata += " ";
                else
                {
                    char AsciiCh = Convert.ToChar(receivedData[i]);
                    if ((AsciiCh >= 48) && AsciiCh <= 57) nonformateddata += (Convert.ToInt16(AsciiCh) - 48).ToString();
                    else nonformateddata += (AsciiCh).ToString();
                }

               // nonformateddata += receivedData[i].ToString("X2");        
            }

           // formateddata = DLMSDataStracture.HexToDecimalConversion(nonformateddata);

            return nonformateddata;

        }

      
        private void DisplayData(byte[] receivedData)
        {
            int countIndex = 0;
            txtIrDAData.Text += "<--";
            while (countIndex < GlobalObjects.objSerialComm.ASCIIHexToDecimalConversion(receivedData,1,2) + 11)
            {
                txtIrDAData.Text += GlobalObjects.objSerialComm.ReceiveBuffer[countIndex].ToString("X2") + " ";
                countIndex++;
            }
            txtIrDAData.Text += "\r\n";
            
        }


        string SelectedMterType(string phse)
        {
            if (phse == "0") return "Single Phase";
            else if (phse == "3") return "Three Phase";
            else return ""; 
        }

        private bool IsValidSelection()
        {
            bool isSelected = false;
            if (txtIrDAData.Text.Length + 200 >= txtIrDAData.MaxLength) txtIrDAData.Text = "";
            if (TreeViewExplorer.SelectedNode != null)
            {
                switch (TreeViewExplorer.SelectedNode.Text)
                {
                    case "Billing Data":
                        isSelected = true;
                        break;

                        case "Meter Serial No.":
                        isSelected = true;
                        break;
                        case "Manufacturer ID":
                        isSelected = true;
                        break;
                        case "Present Cumulative Energy":
                        isSelected = true;
                        break;
                        case "Previous 6 months Tamper Status":
                        isSelected = true;
                        break;
                        case "Previous 6 months Energy Consumption":
                        isSelected = true;
                        break;
                        case "Previous 6 months Maximum Demand":
                        isSelected = true;
                        break;
                        case "Latest 5 Tamper Events-Single Wire":
                        isSelected = true;
                        break;
                        case "Latest 5 Tamper Events-Current Reversal":
                        isSelected = true;
                        break;
                        case "Latest 5 Tamper Events-Earth Loading":
                        isSelected = true;
                        break;
                        case "Latest 5 Tamper Events-Meter Cover Open":
                        isSelected = true;
                        break;
                        case "Latest 5 Tamper Events-Magnetic Tamper":
                        isSelected = true;
                        break;
                        case "Error Code":
                        isSelected = true;
                        break;
                }
            }
            if (isSelected) return isSelected;
            MessageBox.Show("Please Select atleast one option from List !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
            return isSelected;
        }

       public string monthnme(string mnth)
        {
            string m_name;
            switch (mnth)
            {
                case "1": m_name = "January"; break;
                case "2": m_name = "February"; break;
                case "3": m_name = "March"; break;
                case "4": m_name = "April"; break;
                case "5": m_name = "May"; break;
                case "6": m_name = "June"; break;
                case "7": m_name = "July"; break;
                case "8": m_name = "August"; break;
                case "9": m_name = "September"; break;
                case "10": m_name = "October"; break;
                case "11": m_name = "November"; break;
                case "12": m_name = "December"; break;
                default: m_name = ""; break;
            }
            return m_name;

        }

        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {

            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TreeViewExplorer_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

      
    }
}
