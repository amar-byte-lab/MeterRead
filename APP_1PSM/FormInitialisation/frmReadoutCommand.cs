using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using Utilities;
using System.Threading;
using System.IO;
using System.Text.RegularExpressions;
using ApplicationInterface;
namespace App_1Phase
{
    public partial class frmReadoutCommand : Form
    {

        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        AppSettings objaps = new AppSettings();
        TextBox[] texboxobject;
        public frmReadoutCommand()
        {
            InitializeComponent();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void frmReadoutCommand_Load(object sender, EventArgs e)
        {
            try
            {
            txtClassID.Focus();
            cmbSelectpr.SelectedIndex = 0;
            cmbCmdType.SelectedIndex = 1;
            texboxobject = new TextBox[] { txtAttributeID };
            string[] readoutCmd = objaps.GetReadoutCommandStracure();
            txtClassID.Text = readoutCmd[0];
            string obisList = readoutCmd[1];
            txtOBIS1.Text = obisList.Substring(0, 2);
            txtOBIS2.Text = obisList.Substring(2, 2);
            txtOBIS3.Text = obisList.Substring(4, 2);
            txtOBIS4.Text = obisList.Substring(6, 2);
            txtOBIS5.Text = obisList.Substring(8, 2);
            txtOBIS6.Text = obisList.Substring(10, 2);
            txtAttributeID.Text = readoutCmd[2];
            txtDataType.Text = readoutCmd[3];
            txtParaLength.Text = readoutCmd[4];
            cmbSelectpr.SelectedIndex = Convert.ToInt16(readoutCmd[5]);
            cmbCmdType.SelectedIndex = Convert.ToInt16(readoutCmd[6]);
            txtRangeorEntryCommandBytes.Text = readoutCmd[7];
            
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReadCommand()
        {
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            int writeResponse = 0;
            try
            {
                byte Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Null_descriptor;   
                //txtDataValue.Text = "";
                if (!IsValidDataFields()) return;
                grpReadoutCommand.Enabled = false;
                byte[] MeterIDOBIS = new byte[] { Convert.ToByte(txtOBIS1.Text.Trim(), 16), Convert.ToByte(txtOBIS2.Text.Trim(), 16), Convert.ToByte(txtOBIS3.Text.Trim(), 16), Convert.ToByte(txtOBIS4.Text.Trim(), 16), Convert.ToByte(txtOBIS5.Text.Trim(), 16), Convert.ToByte(txtOBIS6.Text.Trim(), 16) };
              
               
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (cmbSelectpr.SelectedIndex == 1) Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Range_descriptor;
                else if (cmbSelectpr.SelectedIndex == 2) Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Entry_descriptor;
                else Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Null_descriptor;


                if (objLI.AESstr == "Cyphering")
                {
                    if (cmbCmdType.SelectedIndex <=1) writeResponse = objLI.ReadDataCommand_Cyphered(MeterIDOBIS, Convert.ToByte(txtClassID.Text.Trim(), 16), Convert.ToByte(txtAttributeID.Text.Trim()));
                    else writeResponse = objLI.ReadDataBlockCommand_Cyphered(MeterIDOBIS, Convert.ToByte(txtClassID.Text.Trim(), 16), Convert.ToByte(txtAttributeID.Text.Trim()), Access_Selector, GetMeterIDByte(txtRangeorEntryCommandBytes.Text.Trim(), false));
                }
                 else
                {
                    if (cmbCmdType.SelectedIndex <= 1) writeResponse = objLI.ReadDataCommand(MeterIDOBIS, Convert.ToByte(txtClassID.Text.Trim(), 16), Convert.ToByte(txtAttributeID.Text.Trim()));
                    else writeResponse = objLI.ReadDataBlockCommand(MeterIDOBIS, Convert.ToByte(txtClassID.Text.Trim(), 16), Convert.ToByte(txtAttributeID.Text.Trim()), Access_Selector, GetMeterIDByte(txtRangeorEntryCommandBytes.Text.Trim(), false));
                }
               

                if (writeResponse == (int)LayerInterface.ProgrammingCode.Success) { }
                else if (writeResponse == (int)LayerInterface.ProgrammingCode.AccessDenied) { objLI.DisplayStatusMsg("Access Denied!", true); MessageBox.Show("Access Denied!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1); return ; }
                else if (writeResponse == (int)LayerInterface.ProgrammingCode.DataUnavailable) { objLI.DisplayStatusMsg("Data Not Available!", true); MessageBox.Show("Data Not Available!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1); return ; }
                else if (writeResponse == (int)LayerInterface.ProgrammingCode.CosemConnectionFailed) { objLI.DisplayStatusMsg("Cosem Connection Failed!", true); MessageBox.Show("Cosem Connection Failed!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1); return ; }
                else { objLI.DisplayStatusMsg("Communication Failed!", true); return; }

                if (texboxobject.Length <= 0) { objLI.DisplayStatusMsg("Reading Successfull!", false); return; }
                DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, texboxobject, "0", 1M,false);
                objLI.DisplayStatusMsg("Reading Successfull!", false);


                 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpReadoutCommand.Enabled = true;
            }
        }


        private bool IsValidDataFields()
        {
            try
            {
            
            byte  classID = Convert.ToByte(txtClassID.Text,16);
            byte attributeID = Convert.ToByte(txtAttributeID.Text, 16);
           

            byte OBISCode1 = Convert.ToByte(txtOBIS1.Text, 16);
            byte OBISCode2 = Convert.ToByte(txtOBIS2.Text, 16);
            byte OBISCode3 = Convert.ToByte(txtOBIS3.Text, 16);
            byte OBISCode4 = Convert.ToByte(txtOBIS4.Text, 16);
            byte OBISCode5 = Convert.ToByte(txtOBIS5.Text, 16);
            byte OBISCode6 = Convert.ToByte(txtOBIS6.Text, 16);
            return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void DisplayDatainControl(byte[] receivedData, TextBox[] txtboxobject, string displayFormat, decimal emf,bool isWrite)
        {
            try
            {
                    int startDataindx = 0;
                    string MeterIDReadbuff = ""; 
                    string datava="";
                    int stractcount = 0;                     
                    int lengthodstruct = GlobalObjects.objSerialComm.bufferIndex;    
                    while (stractcount < lengthodstruct)
                    {
                        MeterIDReadbuff = receivedData[startDataindx++].ToString("X");
                        while (MeterIDReadbuff.Length < 2) MeterIDReadbuff = "0" + MeterIDReadbuff;
                        datava += " " + MeterIDReadbuff ;
                        stractcount++;
                    }
                    if (isWrite) lstDataValue.Items.Add(String.Format("{0:dd/MM/yyyy HH:mm:ss}", DateTime.Now) + "<<--" + datava);
                    else lstDataValue.Items.Add(String.Format("{0:dd/MM/yyyy HH:mm:ss}", DateTime.Now) + "-->>" + datava);
                
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("", false);
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

            }

        }

        public List<byte> GetMeterIDByte(string meterID,bool idWrite)
        {
            meterID = meterID.Replace("\r\n","");

            List<byte> MeterID = new List<byte>();
            if (!idWrite)
            {
                if (cmbSelectpr.SelectedIndex == 1) MeterID.Add(DLMSDataStracture.DataStractureAccessSelector.Range_descriptor);
                else if (cmbSelectpr.SelectedIndex == 2) MeterID.Add(DLMSDataStracture.DataStractureAccessSelector.Entry_descriptor);
                else MeterID.Add(DLMSDataStracture.DataStractureAccessSelector.Null_descriptor);
            }
            byte len = Convert.ToByte(meterID.Length);
            int countchar = 0;
            while (countchar < meterID.Length)
            {
                MeterID.Add(Convert.ToByte(meterID.Substring(countchar, 2), 16));
                countchar += 2;
            }
           
            return MeterID;
        }
             

        private void WriteCommand()
        {
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            try
            {
                if (!IsValidDataFields()) return;
                if (txtRangeorEntryCommandBytes.Text.Trim().Length < 2)
                {
                    MessageBox.Show("Please Enter Valid Parameter Value In 2 Digit Hex Format only !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    txtRangeorEntryCommandBytes.Focus();
                    return;
                }
                if (txtRangeorEntryCommandBytes.Text.Trim().Length % 2 != 0)
                {
                    MessageBox.Show("Please Enter Valid Parameter Value In 2 Digit Hex Format only !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    txtRangeorEntryCommandBytes.Focus();
                    return;
                }
                byte[] commandTypeList = Utilities.DLMSDataStracture.DataStractureRequest.SetRequest_Normal;
                if (cmbCmdType.SelectedIndex == 0) commandTypeList = Utilities.DLMSDataStracture.DataStractureRequest.GetRequest_Normal;
                else if (cmbCmdType.SelectedIndex == 1) commandTypeList = Utilities.DLMSDataStracture.DataStractureRequest.SetRequest_Normal;
                else if (cmbCmdType.SelectedIndex == 2) commandTypeList = Utilities.DLMSDataStracture.DataStractureRequest.GetRequest_Block;
                else if (cmbCmdType.SelectedIndex == 3) commandTypeList = Utilities.DLMSDataStracture.DataStractureRequest.SetRequest_Block;              
                else if (cmbCmdType.SelectedIndex == 4) commandTypeList = Utilities.DLMSDataStracture.DataStractureRequest.ActionRequest_Normal;
                else if (cmbCmdType.SelectedIndex == 5) commandTypeList = Utilities.DLMSDataStracture.DataStractureRequest.ActionRequest_FirstBlock;
                else if (cmbCmdType.SelectedIndex == 6) commandTypeList = Utilities.DLMSDataStracture.DataStractureRequest.ActionRequest_pBlock;
                else commandTypeList = Utilities.DLMSDataStracture.DataStractureRequest.SetRequest_Normal;

                byte[] MeterIDOBIS = new byte[] { Convert.ToByte(txtOBIS1.Text.Trim(), 16), Convert.ToByte(txtOBIS2.Text.Trim(), 16), Convert.ToByte(txtOBIS3.Text.Trim(), 16), Convert.ToByte(txtOBIS4.Text.Trim(), 16), Convert.ToByte(txtOBIS5.Text.Trim(), 16), Convert.ToByte(txtOBIS6.Text.Trim(), 16) };
                
                 grpReadoutCommand.Enabled = false;
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (!objLI.WriteDataToMeter(Convert.ToByte(txtAttributeID.Text.Trim(), 16), MeterIDOBIS, Convert.ToByte(txtClassID.Text.Trim(), 16), Convert.ToByte(txtDataType.Text.Trim(), 16), Convert.ToByte(txtParaLength.Text.Trim(), 16), GetMeterIDByte(txtRangeorEntryCommandBytes.Text.Trim(), true), commandTypeList)) return;
                DisplayDatainControl(GlobalObjects.objSerialComm.ReceiveBuffer, texboxobject, "0", 1M,true);
                objLI.DisplayStatusMsg("Writting Successfull!", false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                objLI.AssociationDisconnect();

                this.Cursor = Cursors.Default;
                grpReadoutCommand.Enabled = true;
            }     
        }

        private void txtClassID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 'a') { e.KeyChar = 'A'; }
            if (e.KeyChar == 'b') { e.KeyChar = 'B'; }
            if (e.KeyChar == 'c') { e.KeyChar = 'C'; }
            if (e.KeyChar == 'd') { e.KeyChar = 'D'; }
            if (e.KeyChar == 'e') { e.KeyChar = 'E'; }
            if (e.KeyChar == 'f') { e.KeyChar = 'F'; }
            if (char.IsNumber(e.KeyChar)) { }
            else if (e.KeyChar == (char)Keys.A || e.KeyChar == (char)Keys.B || e.KeyChar == (char)Keys.C || e.KeyChar == (char)Keys.D || e.KeyChar == (char)Keys.E || e.KeyChar == (char)Keys.F) { }
            else if (e.KeyChar == (char)Keys.Enter) txtAttributeID.Focus();
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtAttributeID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 'a') { e.KeyChar = 'A'; }
            if (e.KeyChar == 'b') { e.KeyChar = 'B'; }
            if (e.KeyChar == 'c') { e.KeyChar = 'C'; }
            if (e.KeyChar == 'd') { e.KeyChar = 'D'; }
            if (e.KeyChar == 'e') { e.KeyChar = 'E'; }
            if (e.KeyChar == 'f') { e.KeyChar = 'F'; }
            if (char.IsNumber(e.KeyChar)) { }
            else if (e.KeyChar == (char)Keys.A || e.KeyChar == (char)Keys.B || e.KeyChar == (char)Keys.C || e.KeyChar == (char)Keys.D || e.KeyChar == (char)Keys.E || e.KeyChar == (char)Keys.F) { }
            else if (e.KeyChar == (char)Keys.Enter) txtOBIS1.Focus();
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtOBIS1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 'a') { e.KeyChar = 'A'; }
            if (e.KeyChar == 'b') { e.KeyChar = 'B'; }
            if (e.KeyChar == 'c') { e.KeyChar = 'C'; }
            if (e.KeyChar == 'd') { e.KeyChar = 'D'; }
            if (e.KeyChar == 'e') { e.KeyChar = 'E'; }
            if (e.KeyChar == 'f') { e.KeyChar = 'F'; }
            if (char.IsNumber(e.KeyChar)) { }
            else if (e.KeyChar == (char)Keys.A || e.KeyChar == (char)Keys.B || e.KeyChar == (char)Keys.C || e.KeyChar == (char)Keys.D || e.KeyChar == (char)Keys.E || e.KeyChar == (char)Keys.F) { }
            else if (e.KeyChar == (char)Keys.Enter) txtOBIS2.Focus();
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtOBIS2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 'a') { e.KeyChar = 'A'; }
            if (e.KeyChar == 'b') { e.KeyChar = 'B'; }
            if (e.KeyChar == 'c') { e.KeyChar = 'C'; }
            if (e.KeyChar == 'd') { e.KeyChar = 'D'; }
            if (e.KeyChar == 'e') { e.KeyChar = 'E'; }
            if (e.KeyChar == 'f') { e.KeyChar = 'F'; }
            if (char.IsNumber(e.KeyChar)) { }
            else if (e.KeyChar == (char)Keys.A || e.KeyChar == (char)Keys.B || e.KeyChar == (char)Keys.C || e.KeyChar == (char)Keys.D || e.KeyChar == (char)Keys.E || e.KeyChar == (char)Keys.F) { }
            else if (e.KeyChar == (char)Keys.Enter) txtOBIS3.Focus();
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtOBIS3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 'a') { e.KeyChar = 'A'; }
            if (e.KeyChar == 'b') { e.KeyChar = 'B'; }
            if (e.KeyChar == 'c') { e.KeyChar = 'C'; }
            if (e.KeyChar == 'd') { e.KeyChar = 'D'; }
            if (e.KeyChar == 'e') { e.KeyChar = 'E'; }
            if (e.KeyChar == 'f') { e.KeyChar = 'F'; }
            if (char.IsNumber(e.KeyChar)) { }
            else if (e.KeyChar == (char)Keys.A || e.KeyChar == (char)Keys.B || e.KeyChar == (char)Keys.C || e.KeyChar == (char)Keys.D || e.KeyChar == (char)Keys.E || e.KeyChar == (char)Keys.F) { }
            else if (e.KeyChar == (char)Keys.Enter) txtOBIS4.Focus();
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtOBIS4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 'a') { e.KeyChar = 'A'; }
            if (e.KeyChar == 'b') { e.KeyChar = 'B'; }
            if (e.KeyChar == 'c') { e.KeyChar = 'C'; }
            if (e.KeyChar == 'd') { e.KeyChar = 'D'; }
            if (e.KeyChar == 'e') { e.KeyChar = 'E'; }
            if (e.KeyChar == 'f') { e.KeyChar = 'F'; }
            if (char.IsNumber(e.KeyChar)) { }
            else if (e.KeyChar == (char)Keys.A || e.KeyChar == (char)Keys.B || e.KeyChar == (char)Keys.C || e.KeyChar == (char)Keys.D || e.KeyChar == (char)Keys.E || e.KeyChar == (char)Keys.F) { }
            else if (e.KeyChar == (char)Keys.Enter) txtOBIS5.Focus();
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtOBIS5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 'a') { e.KeyChar = 'A'; }
            if (e.KeyChar == 'b') { e.KeyChar = 'B'; }
            if (e.KeyChar == 'c') { e.KeyChar = 'C'; }
            if (e.KeyChar == 'd') { e.KeyChar = 'D'; }
            if (e.KeyChar == 'e') { e.KeyChar = 'E'; }
            if (e.KeyChar == 'f') { e.KeyChar = 'F'; }
            if (char.IsNumber(e.KeyChar)) { }
            else if (e.KeyChar == (char)Keys.A || e.KeyChar == (char)Keys.B || e.KeyChar == (char)Keys.C || e.KeyChar == (char)Keys.D || e.KeyChar == (char)Keys.E || e.KeyChar == (char)Keys.F) { }
            else if (e.KeyChar == (char)Keys.Enter) txtOBIS6.Focus();
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtOBIS6_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 'a') { e.KeyChar = 'A'; }
            if (e.KeyChar == 'b') { e.KeyChar = 'B'; }
            if (e.KeyChar == 'c') { e.KeyChar = 'C'; }
            if (e.KeyChar == 'd') { e.KeyChar = 'D'; }
            if (e.KeyChar == 'e') { e.KeyChar = 'E'; }
            if (e.KeyChar == 'f') { e.KeyChar = 'F'; }
            if (char.IsNumber(e.KeyChar)) { }
            else if (e.KeyChar == (char)Keys.A || e.KeyChar == (char)Keys.B || e.KeyChar == (char)Keys.C || e.KeyChar == (char)Keys.D || e.KeyChar == (char)Keys.E || e.KeyChar == (char)Keys.F) { }
            else if (e.KeyChar == (char)Keys.Enter) txtRangeorEntryCommandBytes.Focus();
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtDataValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 'a') { e.KeyChar = 'A'; }
            if (e.KeyChar == 'b') { e.KeyChar = 'B'; }
            if (e.KeyChar == 'c') { e.KeyChar = 'C'; }
            if (e.KeyChar == 'd') { e.KeyChar = 'D'; }
            if (e.KeyChar == 'e') { e.KeyChar = 'E'; }
            if (e.KeyChar == 'f') { e.KeyChar = 'F'; }
            if (char.IsNumber(e.KeyChar)) { }
            else if (e.KeyChar == (char)Keys.A || e.KeyChar == (char)Keys.B || e.KeyChar == (char)Keys.C || e.KeyChar == (char)Keys.D || e.KeyChar == (char)Keys.E || e.KeyChar == (char)Keys.F) { }
            else if (e.KeyChar == (char)Keys.Enter) txtRangeorEntryCommandBytes.Focus();
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtDataType_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 'a') { e.KeyChar = 'A'; }
            if (e.KeyChar == 'b') { e.KeyChar = 'B'; }
            if (e.KeyChar == 'c') { e.KeyChar = 'C'; }
            if (e.KeyChar == 'd') { e.KeyChar = 'D'; }
            if (e.KeyChar == 'e') { e.KeyChar = 'E'; }
            if (e.KeyChar == 'f') { e.KeyChar = 'F'; }
            if (char.IsNumber(e.KeyChar)) { }
            else if (e.KeyChar == (char)Keys.A || e.KeyChar == (char)Keys.B || e.KeyChar == (char)Keys.C || e.KeyChar == (char)Keys.D || e.KeyChar == (char)Keys.E || e.KeyChar == (char)Keys.F) { }
            else if (e.KeyChar == (char)Keys.Enter) txtParaLength.Focus();
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtParaLength_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 'a') { e.KeyChar = 'A'; }
            if (e.KeyChar == 'b') { e.KeyChar = 'B'; }
            if (e.KeyChar == 'c') { e.KeyChar = 'C'; }
            if (e.KeyChar == 'd') { e.KeyChar = 'D'; }
            if (e.KeyChar == 'e') { e.KeyChar = 'E'; }
            if (e.KeyChar == 'f') { e.KeyChar = 'F'; }
            if (char.IsNumber(e.KeyChar)) { }
            else if (e.KeyChar == (char)Keys.A || e.KeyChar == (char)Keys.B || e.KeyChar == (char)Keys.C || e.KeyChar == (char)Keys.D || e.KeyChar == (char)Keys.E || e.KeyChar == (char)Keys.F) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbSelectpr_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSelectpr.SelectedIndex == 0) { txtDataType.Enabled = true; txtParaLength.Enabled = true; txtRangeorEntryCommandBytes.Enabled = false; }
            else { txtDataType.Enabled = false; txtParaLength.Enabled = false; txtRangeorEntryCommandBytes.Enabled = true; }
        }

        private void frmReadoutCommand_FormClosing(object sender, FormClosingEventArgs e)
        {
            try 
            {
            string[] readoutCmd = objaps.GetReadoutCommandStracure();
            readoutCmd[0] = txtClassID.Text;
            readoutCmd[1] = txtOBIS1.Text + txtOBIS2.Text + txtOBIS3.Text + txtOBIS4.Text + txtOBIS5.Text + txtOBIS6.Text;
            readoutCmd[2] = txtAttributeID.Text;
            readoutCmd[3] = txtDataType.Text;
            readoutCmd[4] = txtParaLength.Text;
            readoutCmd[5] = cmbSelectpr.SelectedIndex.ToString();
            readoutCmd[6] = cmbCmdType.SelectedIndex.ToString();
            readoutCmd[7] = txtRangeorEntryCommandBytes.Text;
            readoutCmd[8] = "";
            objaps.SetReadoutCommandStracure(readoutCmd);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        

        private void btnReadCommand_Click(object sender, EventArgs e)
        {
            ReadCommand();
        }

        private void btnWriteCommand_Click(object sender, EventArgs e)
        {
            WriteCommand();
        }

        private void BtnClearOP_Click(object sender, EventArgs e)
        {
            lstDataValue.Items.Clear();
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
