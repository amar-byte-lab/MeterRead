using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Utilities;
using System.Threading;
using ApplicationInterface;
namespace APP_3Phase_NonSmartMeter
{
    public partial class MiscellaneousProgrammability : Form
    {
        AppSettings objappSettings = new AppSettings();
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;

        public MiscellaneousProgrammability()
        {
            InitializeComponent();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void TreeViewExplorer_AfterSelect(object sender, TreeViewEventArgs e)
        {
            this.tabControlWriteCommand.SelectedTab = tabControlWriteCommand.TabPages[TreeViewExplorer.SelectedNode.Index];
        }

        private void FrmFieldProgrammability_Load(object sender, EventArgs e)
        {
            //MyCrypro objCrypto = new MyCrypro();
            //List<bool[]> permissionBitArrayList = objCrypto.GetAccessPermistionList("");
            //char[] ProgrammBits = permissionBitArrayList[2];
            //Array.Reverse(ProgrammBits);
            cmbMisState.SelectedIndex = 0;
            cmbmisParameterList.SelectedIndex = 0;
            TreeViewExplorer.Nodes.Add("Mis. Parameters");
            if (TreeViewExplorer.Nodes.Count <= 0) { lblWrite.Enabled = false; lblRead.Enabled = false; }
        }

        private void lblRead_Click(object sender, EventArgs e)
        {

            
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();
            TextBox[] texboxobject = new TextBox[] { };
            this.Cursor = Cursors.WaitCursor;
            List<string> getCommandByte = new List<string>();
            string readresponse = "";
            
            try
            {
                tabControlWriteCommand.Enabled = false;
                TreeViewExplorer.Enabled = false;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.ConnectToMeter()) return;
                switch (TreeViewExplorer.SelectedNode.Text)
                {
                    case "Mis. Parameters":
                        if (!objLI.ReadByteFromMeter(DLMSDataStracture.CombinedProgrammableParameterCommandDataStracture.OBIS, texboxobject, "0", 1M, DLMSDataStracture.CombinedProgrammableParameterCommandDataStracture.ClassID, DLMSDataStracture.CombinedProgrammableParameterCommandDataStracture.Attribute)) return;
                        DisplayMisParameter(GlobalObjects.objSerialComm.ReceiveBuffer);
                        break;
                }
                if (readresponse.IndexOf("Error") >= 0)
                {
                    MessageBox.Show("Meter Response :" + readresponse, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    objLI.DisplayStatusMsg("Invalid Meter Response !", true);
                    return;
                }
                objLI.DisplayStatusMsg("Command Executed !", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                tabControlWriteCommand.Enabled = true;
                TreeViewExplorer.Enabled = true;
                this.Cursor = Cursors.Default;
            }

        
        }

        private void lblWrite_Click(object sender, EventArgs e)
        {

            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            Application.DoEvents();
            TextBox[] texboxobject = new TextBox[] { };
            this.Cursor = Cursors.WaitCursor;
            List<byte> CommandByte = new List<byte>();
            try
            {
                tabControlWriteCommand.Enabled = false;
                TreeViewExplorer.Enabled = false;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.ConnectToMeter())  return;
                switch (TreeViewExplorer.SelectedNode.Text)
                {
                    case "Mis. Parameters":
                        if (!objLI.WriteDataToMeter(DLMSDataStracture.CombinedProgrammableParameterCommandDataStracture.Attribute, DLMSDataStracture.CombinedProgrammableParameterCommandDataStracture.OBIS, DLMSDataStracture.CombinedProgrammableParameterCommandDataStracture.ClassID, DLMSDataStracture.CombinedProgrammableParameterCommandDataStracture.DataType, DLMSDataStracture.CombinedProgrammableParameterCommandDataStracture.DataLength, GetMisCommandBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return ;
                        break;
                }

                objLI.DisplayStatusMsg("Command Executed !", false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                tabControlWriteCommand.Enabled = true;
                TreeViewExplorer.Enabled = true;
                this.Cursor = Cursors.Default;
            }

        }
        /// <summary>
        /// structure(0x02) of 2 elements
        /// unsigned Char(0x11) Parameter Code 1/2/3/4
        /// unsigned Char(0x11) Parameter Status Enable/Disable
        /// </summary>
        /// <returns></returns>
        private List<byte> GetMisCommandBytes()
        {
            List<byte> IPbyte = new List<byte>();
            IPbyte.Add(0x02);
            IPbyte.Add(0x02);
            IPbyte.Add(0x11);
            IPbyte.Add(Convert.ToByte(cmbmisParameterList.SelectedIndex + 1));
            IPbyte.Add(0x11);
            IPbyte.Add(Convert.ToByte(cmbMisState.SelectedIndex)); //---Enable 0x01   , Disable 0x00
            return IPbyte;
        }
        private void DisplayMisParameter(byte[] receivedData)
        {
            try
            {
                //receivedData = DLMSDataStracture.GetByteFromHexStringPattern("7ea02d81000204017448c4e6e700c401c1000104020211011101020211021100020211031101020211041100b9647e");
                int startDataindx = 18;
                List<List<string>> profileDataList = DLMSDataStracture.GetProfileData(receivedData, startDataindx);
                if (profileDataList == null || profileDataList.Count <= 0)
                {
                    MessageBox.Show("Invalid Response, Unable To Parse Received Packet !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }

                if (profileDataList.Count >= cmbmisParameterList.SelectedIndex)
                {
                    List<string> meterData = profileDataList[cmbmisParameterList.SelectedIndex];
                    if (meterData.Count > 1) cmbMisState.SelectedIndex = Convert.ToInt32(meterData[1]);
                    else
                    {
                        MessageBox.Show("Invalid Response, Unable To Parse Received Packet !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        return;
                    }
                }

            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }
        }
        private void DisplayMisParameters(byte[] ReceivedBuffer)
        {
            try
            {
            
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }
        }   
   
        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
