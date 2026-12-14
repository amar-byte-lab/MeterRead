using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Utilities;
using SerialCommunication;
using System.Threading;

namespace DLMS_Final
{
    public partial class HostControllerReset : Form
    {
        byte[] HOSTCommand = new byte[200];
        byte HOSTIndex = 0;

        public HostControllerReset()
        {
            InitializeComponent();
        }

        #region Enums

        private enum HostCode
        {
            Fail,
            Success,            
        }

        #endregion

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to reset data. ", "Reset data", MessageBoxButtons.YesNo).Equals(DialogResult.No))
            {
                return;
            }
            btnReset.Enabled = false;
            btnCancel.Enabled = false;
            this.Cursor = Cursors.WaitCursor;
            Application.DoEvents();

            int returnCode = 0;
            try
            {
                richTextBoxStatus.Text = "";
                GlobalObjects.objSerialComm.SetSerialPortSettings(SerialPortSettings.Default.SerialPort, "9600", "None", "8", "1", SerialPortSettings.Default.CommandTimeOut, SerialPortSettings.Default.IntercharacterDelay);
                GlobalObjects.objSerialComm.OpenPort();

                if (checkBox1.Checked == true)
                {
                    GlobalObjects.objSerialComm.CommandTimeout = SerialPortSettings.Default.CommandTimeOut;
                    returnCode = Host_ResetEnergy();

                    if (returnCode == (int)HostCode.Success)
                    {
                        richTextBoxStatus.Text += "Energy Reset Successful.\n";
                        Application.DoEvents();
                    }
                    else //if (returnCode == (int)HostCode.Fail)
                    {
                        MessageBox.Show("Energy Reset Failed.", "Landis+Gyr", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        return;
                    }
                    
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Landis+Gyr", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
               // fButtonMode(SerialPortSettings.Default.ClientSAP);
                Thread.Sleep(1000);
               // DLMSMain.fDLMSDisconnect();
                this.Cursor = Cursors.Default;
                btnCancel.Enabled = true;
                btnReset.Enabled = true;
                GlobalObjects.objSerialComm.CommandTimeout = SerialPortSettings.Default.CommandTimeOut;
            }
        }

        private int Host_ResetEnergy()
        {
            try
            {

                HOSTIndex = 0;
                HOSTCommand[HOSTIndex++] = 0xEE;
                HOSTCommand[HOSTIndex++] = 0xAB;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x00;
                HOSTCommand[HOSTIndex++] = 0x32;



                if (GlobalObjects.objSerialComm.fSendDataToPort(HOSTCommand, HOSTIndex) == false)
                {
                    return (int)HostCode.Fail;
                }
                else
                {
                    //////Application.DoEvents();
                   // GlobalObjects.objHDLCLIB.fIncRecieve();//Setting Response Command type
                    int ret = GlobalObjects.objCOSEMLIB.fHostResponse(GlobalObjects.objSerialComm.ReceiveBuffer);
                        if (ret == 0x01)
                        {
                            return (int)HostCode.Success;
                        }
                        else 
                        {
                            return (int)HostCode.Fail;
                        }
                        
                    
                }
            }
            catch (Exception ex)
            {
                return (int)HostCode.Fail;
            }

        }

        



    }

       
    
}
