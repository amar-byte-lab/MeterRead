using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ApplicationInterface;
using Utilities;

namespace APP_3Phase
{
    public partial class frmCTPT : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        public frmCTPT()
        {
            InitializeComponent();
        }

        private void frmCTPT_Load(object sender, EventArgs e)
        {
            chkCTRation.Checked = true;
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
       
        private void btnread_Click(object sender, EventArgs e)
        {
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            try
            {
                if (!chkCTRation.Checked && !chkPTRatio.Checked)
                {
                    MessageBox.Show("Select Atleast One Option To Execute!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                TextBox[] txtboxobject = new TextBox[] { };
                grpCT.Enabled = false;
               
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;

                 
                if (chkCTRation.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.CTRatioDataStracture.CTRatioOBIS, txtboxobject, "0", 1M, DLMSDataStracture.CTRatioDataStracture.CTRatioClassID, DLMSDataStracture.CTRatioDataStracture.CTRatioValueAttribute)) return ;
                    DisplayCTRatio(GlobalObjects.objSerialComm.ReceiveBuffer);
                }
                if (chkPTRatio.Checked)
                {
                    if (!objLI.ReadByteFromMeter(DLMSDataStracture.PTRatioDataStracture.PTRatioOBIS, txtboxobject, "0", 1M, DLMSDataStracture.PTRatioDataStracture.PTRatioClassID, DLMSDataStracture.PTRatioDataStracture.PTRatioValueAttribute)) return ;
                    DisplayPTRatio(GlobalObjects.objSerialComm.ReceiveBuffer);
                }
                objLI.DisplayStatusMsg("Reading Successfull!", false);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return ;
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpCT.Enabled = true;
            }
        }

        private void btnwrite_Click(object sender, EventArgs e)
        {
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                if (!chkCTRation.Checked && !chkPTRatio.Checked)
                {
                    MessageBox.Show("Select Atleast One Option To Execute!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                if (!IsValidCTPTRatio())
                {
                    objLI.DisplayStatusMsg("Please Eneter Valid CT/PT Ratio !", true);
                    MessageBox.Show("Please Eneter Valid CT/PT Ratio !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.DoEvents();
                    return ;
                }
                grpCT.Enabled = false;
               
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;
                if (chkCTRation.Checked)
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.CTRatioDataStracture.CTRatioValueAttribute, DLMSDataStracture.CTRatioDataStracture.CTRatioOBIS, DLMSDataStracture.CTRatioDataStracture.CTRatioClassID, DLMSDataStracture.CTRatioDataStracture.CTRatioDataType, DLMSDataStracture.CTRatioDataStracture.CTRatioDataLength, GetCTRatioBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return ;
                if (chkPTRatio.Checked)
                    if (!objLI.WriteDataToMeter(DLMSDataStracture.PTRatioDataStracture.PTRatioValueAttribute, DLMSDataStracture.PTRatioDataStracture.PTRatioOBIS, DLMSDataStracture.PTRatioDataStracture.PTRatioClassID, DLMSDataStracture.PTRatioDataStracture.PTRatioDataType, DLMSDataStracture.PTRatioDataStracture.PTRatioDataLength, GetPTRatioBytes(), DLMSDataStracture.DataStractureRequest.SetRequest_Normal)) return ;
                
                objLI.DisplayStatusMsg("Writting Successfull!", false);
                return;
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return ;
            }
            finally
            {
                objLI.AssociationDisconnect();
                this.Cursor = Cursors.Default;
                grpCT.Enabled = true;
            }
        }
        private List<byte> GetCTRatioBytes()
        {
            int CTRatio = Convert.ToInt32(txtCTRatio.Text);
            List<byte> CTRatiobyte = new List<byte>();
            CTRatiobyte.Add(Convert.ToByte((CTRatio & 0xFF00) >> 8));
            CTRatiobyte.Add(Convert.ToByte(CTRatio & 0x00FF));
            return CTRatiobyte;
        }

        private List<byte> GetPTRatioBytes()
        {
            int PTRatio = Convert.ToInt32(txtPTRatio.Text);
            List<byte> PTRatiobyte = new List<byte>();
            PTRatiobyte.Add(Convert.ToByte((PTRatio & 0xFF00) >> 8));
            PTRatiobyte.Add(Convert.ToByte(PTRatio & 0x00FF));
            return PTRatiobyte;
        }
        
        private void DisplayCTRatio(byte[] receivedData)
        {
            //int compValue = 0;
            //compValue = (compValue | (int)receivedData[19]) << 8;
            //compValue = (compValue | (int)receivedData[20]);
            //txtCTRatio.Text = Convert.ToString(compValue);

            string[] dataValue = DLMSDataStracture.DLMSDataFormator(receivedData, 18, false);
            if (dataValue != null) txtCTRatio.Text = dataValue[0];
        }

        private void DisplayPTRatio(byte[] receivedData)
        {
            //int compValue = 0;
            //compValue = (compValue | (int)receivedData[19]) << 8;
            //compValue = (compValue | (int)receivedData[20]);
            //txtPTRatio.Text = Convert.ToString(compValue);

            string[] dataValue = DLMSDataStracture.DLMSDataFormator(receivedData, 18, false);
            if (dataValue != null) txtPTRatio.Text = dataValue[0];
        }
        private bool IsValidCTPTRatio()
        {
            //if (!chkCTRation.Checked && !chkPTRatio.Checked) return false;
            int objint;
            if (chkCTRation.Checked)
            {
                if (!int.TryParse(txtCTRatio.Text, out objint)) return false;
                int CTRatio = Convert.ToInt32(txtCTRatio.Text);
                if (CTRatio < 1 || CTRatio > 320) return false;
            }
            if (chkPTRatio.Checked)
            {
                if (!int.TryParse(txtPTRatio.Text, out objint)) return false;
                int PTRatio = Convert.ToInt32(txtPTRatio.Text);
                if (PTRatio < 1 || PTRatio > 300) return false;
            }
            return true;
        }

        

        private void txtCTRatio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtPTRatio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar)) { }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

       

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkCTRation_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCTRation.Checked) grpCTRatio.Enabled = true;
            else grpCTRatio.Enabled = false;
        }

        private void chkPTRatio_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPTRatio.Checked) grpPTRatio.Enabled = true;
            else grpPTRatio.Enabled = false;
        }
         
    }
}
