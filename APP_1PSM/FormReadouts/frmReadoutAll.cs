using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Utilities;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using System.Data.OleDb;
using ApplicationInterface;
using System.Threading;

namespace App_1Phase
{
    public partial class frmReadoutAll : Form
    {
        LayerInterface objLI = new LayerInterface();
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        byte[] HDLCCommand = new byte[200];
        
        string data = string.Empty;       
              
        DateTime StartDate = DateTime.Now;
        DateTime EndDate = DateTime.Now;
        AppSettings objappSettings = new AppSettings();
        byte Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Null_descriptor; 
        bool IsStop = false;
        List<MeterReadoutData> mreadoutdatalist = new List<MeterReadoutData>();
        List<MeterScalarData> mscalardatalist = new List<MeterScalarData>();

        List<string> taglist = new List<string>();
        List<byte[]> datalist = new List<byte[]>();
        List<byte[]> objectlist = new List<byte[]>();
        List<string> nodelist = new List<string>();

        List<byte[]> scalarobjectlist = new List<byte[]>();
        List<byte[]> scalardatalist = new List<byte[]>();
        List<string> scalarnodelist = new List<string>();

        public frmReadoutAll()
        {
            InitializeComponent();
        }
               
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
        private void fAllDataRead_Load(object sender, EventArgs e)
        {
            ResetScreen();
            for (int i = 1; i <= 100; i++)
            {
                cmbBoxLastTamper.Items.Add(i.ToString());
                cmbBoxFromTamper.Items.Add(i.ToString());
                cmbBoxToTamper.Items.Add(i.ToString());
            }
            cmbBoxLastTamper.SelectedIndex = 0;
            cmbBoxFromTamper.SelectedIndex = 0;
            cmbBoxToTamper.SelectedIndex = 0;

            cmbBoxLastBilling.SelectedIndex = 0;
            cmbBoxFromBilling.SelectedIndex = 0;
            cmbBoxToBilling.SelectedIndex = 0;

            //-----------------Load Switch Profile readouts-------------
            for (int i = 1; i <= 100; i++)
            {
                cmbLoadSwitchLast.Items.Add(i.ToString());
                cmbLoadSwitchFrom.Items.Add(i.ToString());
                cmbLoadSwitchTo.Items.Add(i.ToString());
            }
            cmbLoadSwitchLast.SelectedIndex = 0;
            cmbLoadSwitchFrom.SelectedIndex = 0;
            cmbLoadSwitchTo.SelectedIndex = 0;
            chkLoadSwitchComplete.Checked = true;
            //-------------------------------------------

            BillingDefaultOptions(); TamperDefaultOptions(); LSDefaultOptions(); LPDefaultOptions();
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    
        private void ResetScreen()
        {
                   

            TickInstant.Image = null;
            TickBilling.Image = null;
            TickTamper.Image = null;
            TickLS.Image = null;
            TickDS.Image = null;
            TickLoadSwitch.Image = null;
            TickNamePlate.Image = null;
        }

        private void chkOther_CheckedChanged(object sender, EventArgs e)
        {
            if (chkOther.Checked)
            {
                chkInsta.Checked = true;
                chkBilling.Checked = true;
                chkTamper.Checked = true;
                chkLoadSurvey.Checked = true;
                chkDailyProfile.Checked = true;
                chkLoadSwitch.Checked = true;
                chkNameplate.Checked = true;
            }
            else
            {
                chkInsta.Checked = false;
                chkBilling.Checked = false;
                chkTamper.Checked = false;
                chkLoadSurvey.Checked = false;
                chkDailyProfile.Checked = false;
                chkLoadSwitch.Checked = false;
                chkNameplate.Checked = false;
            }
            
        }

        private string  ReadMeterID()
        {            
               
           TextBox[] texboxobject = new TextBox[] {  };
           if (!objLI.ReadByteFromMeter(DLMSDataStracture.MeterIDDataStracture.MeterIDOBIS, texboxobject, "0", 1M, DLMSDataStracture.MeterIDDataStracture.MeterIDClassID, DLMSDataStracture.MeterIDDataStracture.MeterIDValueAttribute)) return "";
           string data = string.Empty;
           int len = GlobalObjects.objSerialComm.ReceiveBuffer[19];
           for (int charCnt = 20; charCnt < (20 + len); charCnt++)
            {
                char mid = Convert.ToChar(GlobalObjects.objSerialComm.ReceiveBuffer[charCnt]);
                if (mid != 0x00) data += mid.ToString();                    
            }
            return data.Trim();           

        }

        private bool ExecuteReadoutCommand(byte[] readoutOBIS, byte objectordata, string strtag)
        {
            try
            {
                objLI.DisplayStatusMsg("Data Transferring Please Wait...", false);
                Application.DoEvents();
                List<byte> DataCommandbyteList = new List<byte>();
                if (IsStop)
                {
                    objLI.DisplayStatusMsg("User Break!", true);
                    MessageBox.Show("User Break!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
                if (objectordata == 0x03) { Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Null_descriptor; DataCommandbyteList = null; }
                else DataCommandbyteList = SetReadoutVariables(readoutOBIS);
                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();
                if (!objLI.ReadBlockFromMeter(readoutOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, objectordata, Access_Selector, DataCommandbyteList))
                {
                    byte[] defaultBytes = new byte[] { 0x01, 0x00 };
                    if (strtag.Contains("Object")) objectlist.Add(defaultBytes);
                    else datalist.Add(defaultBytes);
                    return false;
                }
                int length = GlobalObjects.objCOSEMLIB.nBlockTotalByteCount;
                byte[] bdataarr = new byte[length];//GlobalObjects.objCOSEMLIB.BlockBuffer.Length];
                Array.Copy(GlobalObjects.objCOSEMLIB.BlockBuffer, bdataarr, length);//GlobalObjects.objCOSEMLIB.BlockBuffer.Length);
                
                taglist.Add(strtag);

                if (strtag.Contains("Object"))
                    objectlist.Add(bdataarr);
                else
                    datalist.Add(bdataarr);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
             
        }

         private bool ExecuteReadoutTamperCommand(byte[] readoutOBIS, byte objectordata, string strtag)
        {
            try
            {
                List<byte> DataCommandbyteList = new List<byte>();
                if (IsStop)
                {
                    objLI.DisplayStatusMsg("User Break!", true);
                    MessageBox.Show("User Break!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
                if (objectordata == 0x03) { Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Null_descriptor; DataCommandbyteList = null; }
                else DataCommandbyteList = SetReadoutVariables(readoutOBIS);
                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();
                int writeResponse = objLI.ReadAllTamperBlockFromMeter(readoutOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ReadoutDataStracture.ReadoutClassID, objectordata,Access_Selector, DataCommandbyteList);
                if (writeResponse == (int)LayerInterface.ProgrammingCode.AccessDenied) { objLI.DisplayStatusMsg("Access Denied!", true); MessageBox.Show("Access Denied!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1); return false; }
                else if (writeResponse == (int)LayerInterface.ProgrammingCode.DataUnavailable){return true;}                
                else if (writeResponse == (int)LayerInterface.ProgrammingCode.CosemConnectionFailed) { objLI.DisplayStatusMsg("Cosem Connection Failed!", true); MessageBox.Show("Cosem Connection Failed!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1); return false; }
                else if (writeResponse != (int)LayerInterface.ProgrammingCode.Success) { objLI.DisplayStatusMsg("Communication Failed!", true); return false; }

                int length = GlobalObjects.objCOSEMLIB.nBlockTotalByteCount;
                byte[] bdataarr = new byte[length];
                Array.Copy(GlobalObjects.objCOSEMLIB.BlockBuffer, bdataarr, length);
                datalist.Add(bdataarr);
                 
                return true;
            }
            catch (Exception)
            {
                return false;
            }
             
            
        }

        private bool ExecuteScalarUnitCommand(byte[]  ObjectOBIS, byte objectordata, string strtag)
        {
            try
            {
                if (IsStop)
                {
                    objLI.DisplayStatusMsg("User Break!", true);
                    MessageBox.Show("User Break!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
                TextBox[] lstboxobject = new TextBox[] { };
                Application.DoEvents();               
                if (!objLI.ReadBlockFromMeter(ObjectOBIS, lstboxobject, "0", 1M, DLMSDataStracture.ScalUnitDataStracture.ScalUnitClassID, objectordata, DLMSDataStracture.DataStractureAccessSelector.Null_descriptor, null)) return false;
                
                int length = GlobalObjects.objCOSEMLIB.nBlockTotalByteCount;
                
                byte[] bdataarr = new byte[length];
                Array.Copy(GlobalObjects.objCOSEMLIB.BlockBuffer, bdataarr, length);

                if (strtag.Contains("Object"))
                    scalarobjectlist.Add(bdataarr);
                else
                    scalardatalist.Add(bdataarr);

                scalarnodelist.Add(strtag);

                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        private bool IsValidReadoutSelection()
        {
            if (chkBilling.Checked)
            {
                if (cmbBoxFromBilling.SelectedIndex > cmbBoxToBilling.SelectedIndex)
                {
                    MessageBox.Show("Billing Profile From <= To !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            if (chkTamper.Checked)
            {
                if (rdReadRangeTamper.Checked)
                {
                    if (cmbBoxFromTamper.SelectedIndex > cmbBoxToTamper.SelectedIndex)
                    {
                        MessageBox.Show("Tamper Profile From <= To !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
                else if (rdBtnReadBwByEntry.Checked)
                {

                    if ((dtPickerTamperTo.Value - dtPickerTamperFrom.Value).TotalDays <= 0)
                    {
                        MessageBox.Show("Tamper Profile From < To !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Range_descriptor;
                }
            }
            if (chkLoadSurvey.Checked)
            {
                if (rdReadRangeLS.Checked)
                {
                    if ((dtPickerLSTo.Value - dtPickerLSFrom.Value).TotalDays < 0)
                    {
                        MessageBox.Show("Load Survey Profile From < To !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                }
            }
            if (chkDailyProfile.Checked)
            {
                if (rdReadRangeLP.Checked)
                {
                    if ((dtPickerLPTo.Value - dtPickerLPFrom.Value).TotalDays <= 0)
                    {
                        MessageBox.Show("Daily Survey Profile From < To !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                }
            }
            if (chkLoadSwitch.Checked)
            {
                int objint;
                if (chkLoadSwitchByEntry.Checked == true)
                {
                    if (!int.TryParse(cmbLoadSwitchFrom.Text, out objint))
                    {
                        MessageBox.Show("Invalid Load Switch From Entry Selected !", "PowerTool", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                        return false;
                    }
                    if (!int.TryParse(cmbLoadSwitchTo.Text, out objint))
                    {
                        MessageBox.Show("Invalid Load Switch To Entry Selected !", "PowerTool", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                        return false;
                    }
                    if (Convert.ToInt32(cmbLoadSwitchFrom.Text) > Convert.ToInt32(cmbLoadSwitchTo.Text))
                    {
                        MessageBox.Show("From Profile Should < To Profile in Load Switch", "PowerTool", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                        return false;
                    }
                }

                if (chkLoadSwitchLast.Checked == true)
                {
                    if (!int.TryParse(cmbLoadSwitchLast.Text, out objint))
                    {
                        MessageBox.Show("Invalid Load Switch Last Entry Selected !", "PowerTool", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                        return false;
                    }

                }
                else if (chkLoadSwitchByRange.Checked)
                {
                    if ((dtpLoadSwitchTo.Value - dtpLoadSwitchFrom.Value).TotalDays <= 0)
                    {
                        MessageBox.Show("From Load Switch Profile Should < To Profile", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Range_descriptor;
                }
                return true;

            }
            return true;
        }    

        private void lblReadData_Click(object sender, EventArgs e)
        {
            int taperCompartmentCount = 7;
            XMLFileHandle _xmlhandler = new XMLFileHandle();
            MeterReadoutData _objmeterreaddata = new MeterReadoutData();
            MeterScalarData _objscalardata = new MeterScalarData();
            mreadoutdatalist.Clear();
            mscalardatalist.Clear();
            scalarnodelist.Clear();
            grpReadoutSelections.Enabled = false;
            if (objappSettings.GetMeterMode() != 0) taperCompartmentCount = 6;
            
            if (!IsValidReadoutSelection()) return;
            IsStop = false;
            ResetScreen();
            String strFileName = "C:\\Landis+Gyr Files\\Readout Files" + "\\";
            if (!System.IO.Directory.Exists(strFileName)) System.IO.Directory.CreateDirectory(strFileName);
           
            // Dynamically prepare the list of read out parameters
            List<ReadoutLookup> ObjReadLookUp = new List<ReadoutLookup>()
            {   //              Patamter name               ObisCode                                        Attribute                                                          ReadoutType  Checkbox Status  Object/Scalar Tick Image   UntickImage
                new ReadoutLookup("Instant",        DLMSDataStracture.ReadoutDataStracture.InstantReadoutOBIS,              DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object,        "Object",   chkInsta.Checked,           "Object",       TickInstant,        TickInstant),
                new ReadoutLookup("Instant",        DLMSDataStracture.ReadoutDataStracture.InstantReadoutOBIS,              DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkInsta.Checked,           "Object",       TickInstant,        TickInstant),
                new ReadoutLookup("Instant",        DLMSDataStracture.ScalUnitDataStracture.InstantScalUnitOBIS,            DLMSDataStracture.ScalUnitDataStracture.ScalUnitValueAttribute_Object,      "Object",   chkInsta.Checked,           "Scalar",       TickInstant,        TickInstant),
                new ReadoutLookup("Instant",        DLMSDataStracture.ScalUnitDataStracture.InstantScalUnitOBIS,            DLMSDataStracture.ScalUnitDataStracture.ScalUnitValueAttribute_Data,       "Value",     chkInsta.Checked,           "Scalar",       TickInstant,        TickInstant),

                new ReadoutLookup("Billing",        DLMSDataStracture.ReadoutDataStracture.BillingReadoutOBIS,              DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object,        "Object",   chkBilling.Checked,         "Object",       TickBilling,        TickBilling),
                new ReadoutLookup("Billing",        DLMSDataStracture.ReadoutDataStracture.BillingReadoutOBIS,              DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkBilling.Checked,         "Object",       TickBilling,        TickBilling),
                new ReadoutLookup("Billing",        DLMSDataStracture.ScalUnitDataStracture.BillingScalUnitOBIS,            DLMSDataStracture.ScalUnitDataStracture.ScalUnitValueAttribute_Object,      "Object",   chkBilling.Checked,         "Scalar",       TickBilling,        TickBilling),
                new ReadoutLookup("Billing",        DLMSDataStracture.ScalUnitDataStracture.BillingScalUnitOBIS,            DLMSDataStracture.ScalUnitDataStracture.ScalUnitValueAttribute_Data,        "Value",    chkBilling.Checked,         "Scalar",       TickBilling,        TickBilling),

                //new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment1,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object,        "Object",   chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                //new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment1,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                //new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment2,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                //new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment3,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                //new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment4,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                //new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment5,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                //new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment6,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                //new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment7,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                //new ReadoutLookup("Tamper",         DLMSDataStracture.ScalUnitDataStracture.TamperScalUnitOBIS,             DLMSDataStracture.ScalUnitDataStracture.ScalUnitValueAttribute_Object,      "Object",   chkTamper.Checked,          "Scalar",       TickTamper,         TickTamper),
                //new ReadoutLookup("Tamper",         DLMSDataStracture.ScalUnitDataStracture.TamperScalUnitOBIS,             DLMSDataStracture.ScalUnitDataStracture.ScalUnitValueAttribute_Data,        "Value",    chkTamper.Checked,          "Scalar",       TickTamper,         TickTamper),

                new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment1,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object,        "Object",   chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment1,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment2,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object,        "Object",   chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment2,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment3,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object,        "Object",   chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment3,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment4,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object,        "Object",   chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment4,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment5,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object,        "Object",   chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment5,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment6,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object,        "Object",   chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment6,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment7,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object,        "Object",   chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment7,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment12_UtilitySpecefic,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object,        "Object",   chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
                new ReadoutLookup("Tamper",         DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment12_UtilitySpecefic,  DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkTamper.Checked,          "Object",       TickTamper,         TickTamper),
               
                new ReadoutLookup("Tamper",         DLMSDataStracture.ScalUnitDataStracture.TamperScalUnitOBIS_UtilitySpecificEvents,             DLMSDataStracture.ScalUnitDataStracture.ScalUnitValueAttribute_Object,      "Object",   chkTamper.Checked,          "Scalar",       TickTamper,         TickTamper),
                new ReadoutLookup("Tamper",         DLMSDataStracture.ScalUnitDataStracture.TamperScalUnitOBIS_UtilitySpecificEvents,             DLMSDataStracture.ScalUnitDataStracture.ScalUnitValueAttribute_Data,        "Value",    chkTamper.Checked,          "Scalar",       TickTamper,         TickTamper),

                new ReadoutLookup("Tamper",         DLMSDataStracture.ScalUnitDataStracture.TamperScalUnitOBIS,             DLMSDataStracture.ScalUnitDataStracture.ScalUnitValueAttribute_Object,      "Object",   chkTamper.Checked,          "Scalar",       TickTamper,         TickTamper),
                new ReadoutLookup("Tamper",         DLMSDataStracture.ScalUnitDataStracture.TamperScalUnitOBIS,             DLMSDataStracture.ScalUnitDataStracture.ScalUnitValueAttribute_Data,        "Value",    chkTamper.Checked,          "Scalar",       TickTamper,         TickTamper),


                new ReadoutLookup("LoadSurvey",     DLMSDataStracture.ReadoutDataStracture.LoadSurveyReadoutOBIS,           DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object,        "Object",   chkLoadSurvey.Checked,      "Object",       TickLS,             TickLS),
                new ReadoutLookup("LoadSurvey",     DLMSDataStracture.ReadoutDataStracture.LoadSurveyReadoutOBIS,           DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkLoadSurvey.Checked,      "Object",       TickLS,             TickLS),
                new ReadoutLookup("LoadSurvey",     DLMSDataStracture.ScalUnitDataStracture.LoadSurveyScalUnitOBIS,         DLMSDataStracture.ScalUnitDataStracture.ScalUnitValueAttribute_Object,      "Object",   chkLoadSurvey.Checked,      "Scalar",       TickLS,             TickLS),
                new ReadoutLookup("LoadSurvey",     DLMSDataStracture.ScalUnitDataStracture.LoadSurveyScalUnitOBIS,         DLMSDataStracture.ScalUnitDataStracture.ScalUnitValueAttribute_Data,        "Value",    chkLoadSurvey.Checked,      "Scalar",       TickLS,             TickLS),

                new ReadoutLookup("DailySurvey",    DLMSDataStracture.ReadoutDataStracture.DailySurveyReadoutOBIS,          DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object,        "Object",   chkDailyProfile.Checked,    "Object",       TickDS,             TickDS),
                new ReadoutLookup("DailySurvey",    DLMSDataStracture.ReadoutDataStracture.DailySurveyReadoutOBIS,          DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkDailyProfile.Checked,    "Object",       TickDS,             TickDS),
                new ReadoutLookup("DailySurvey",    DLMSDataStracture.ScalUnitDataStracture.DailyProfileScalUnitOBIS,       DLMSDataStracture.ScalUnitDataStracture.ScalUnitValueAttribute_Object,      "Object",   chkDailyProfile.Checked,    "Scalar",       TickDS,             TickDS),
                new ReadoutLookup("DailySurvey",    DLMSDataStracture.ScalUnitDataStracture.DailyProfileScalUnitOBIS,       DLMSDataStracture.ScalUnitDataStracture.ScalUnitValueAttribute_Data,        "Value",    chkDailyProfile.Checked,    "Scalar",       TickDS,             TickDS),

                 new ReadoutLookup("LoadSwitch",    DLMSDataStracture.ReadoutDataStracture.LoadSwitchReadoutOBIS,          DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object,        "Object",   chkLoadSwitch.Checked,    "Object",       TickLoadSwitch,             TickLoadSwitch),
                new ReadoutLookup("LoadSwitch",    DLMSDataStracture.ReadoutDataStracture.LoadSwitchReadoutOBIS,          DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkLoadSwitch.Checked,    "Object",       TickLoadSwitch,             TickLoadSwitch),
                new ReadoutLookup("LoadSwitch",    DLMSDataStracture.ScalUnitDataStracture.LoadSwitchScalUnitOBIS,       DLMSDataStracture.ScalUnitDataStracture.ScalUnitValueAttribute_Object,      "Object",   chkLoadSwitch.Checked,    "Scalar",       TickLoadSwitch,             TickLoadSwitch),
                new ReadoutLookup("LoadSwitch",    DLMSDataStracture.ScalUnitDataStracture.LoadSwitchScalUnitOBIS,       DLMSDataStracture.ScalUnitDataStracture.ScalUnitValueAttribute_Data,        "Value",    chkLoadSwitch.Checked,    "Scalar",       TickLoadSwitch,             TickLoadSwitch),


                new ReadoutLookup("NamePlate",      DLMSDataStracture.ReadoutDataStracture.NamePlateReadoutOBIS,            DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Object,        "Object",   chkNameplate.Checked,       "Object",       TickNamePlate,      TickNamePlate),
                new ReadoutLookup("NamePlate",      DLMSDataStracture.ReadoutDataStracture.NamePlateReadoutOBIS,            DLMSDataStracture.ReadoutDataStracture.ReadoutValueAttribute_Data,          "Value",    chkNameplate.Checked,       "Object",       TickNamePlate,      TickNamePlate),

            };


            int len = 0;
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                Application.DoEvents();
                if (!objLI.ConnectToMeter()) return;
                this.Cursor = Cursors.WaitCursor;

                if (!chkInsta.Checked && !chkBilling.Checked && !chkLoadSurvey.Checked && !chkDailyProfile.Checked && !chkTamper.Checked && !chkLoadSwitch.Checked && !chkNameplate.Checked)
                {
                    MessageBox.Show("Please Select Atleast one option!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                //----------------------------------------------------------Read Meter ID and Write File----------------------------------------------
                string meterIDResponse = ReadMeterID();

                if (meterIDResponse.Length <= 0)
                {
                    MessageBox.Show("Meter ID Readout Error!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                strFileName = strFileName + meterIDResponse;
                // strFileName = strFileName + "_" + String.Format("{0:0000}", DateTime.Now.Year) + String.Format("{0:00}", DateTime.Now.Month) + String.Format("{0:00}", DateTime.Now.Day) + "_" + String.Format("{0:00}", DateTime.Now.Hour) + String.Format("{0:00}", DateTime.Now.Minute) + String.Format("{0:00}", DateTime.Now.Second) + ".xml";
                _xmlhandler.FilePath = strFileName;
                _xmlhandler.MeterID = meterIDResponse;
                _xmlhandler.TimeStamp = String.Format("{0:0000}", DateTime.Now.Year) + String.Format("{0:00}", DateTime.Now.Month) + String.Format("{0:00}", DateTime.Now.Day) + String.Format("{0:00}", DateTime.Now.Hour) + String.Format("{0:00}", DateTime.Now.Minute) + String.Format("{0:00}", DateTime.Now.Second);
                _xmlhandler.MeterType = Utilities.GlobalVariable.XmlMeterType.GSDLMSE350.ToString();
                int conpartmentCount = 0;

                for (int icount = 0; icount < ObjReadLookUp.Count; icount++)
                {
                    // Initialise history count to zero
                    int ihistorycount = 0;

                    // if readout is not selected then continue
                    if (!ObjReadLookUp[icount].isread) continue;

                    // Clear data 
                    if (icount == 0 || ObjReadLookUp[icount - 1].tagname != ObjReadLookUp[icount].tagname)
                    {
                        datalist.Clear();
                        objectlist.Clear();
                        scalarobjectlist.Clear();
                        scalardatalist.Clear();
                        conpartmentCount = 0;
                    }

                    // Get selection index of Read from details
                    if (rdReadRangeBilling.Checked && ObjReadLookUp[icount].tagname.Contains("Billing")) ihistorycount = cmbBoxFromBilling.SelectedIndex;
                    if (rdReadRangeTamper.Checked && ObjReadLookUp[icount].tagname.Contains("Tamper")) ihistorycount = cmbBoxFromTamper.SelectedIndex;

                    if (ObjReadLookUp[icount].methodtype.Contains("Object"))
                    {
                        if (!ExecuteReadoutCommand(ObjReadLookUp[icount].obiscode, ObjReadLookUp[icount].attribute, ObjReadLookUp[icount].readouttype))
                        {
                            if (objLI.errormsgStstus != 3 && objLI.errormsgStstus != 2)//---Data Not Available || Not Supported (Access Denied)
                            {
                               // MessageBox.Show("Reading " + ObjReadLookUp[icount].tagname + " " + ObjReadLookUp[icount].methodtype + " Error!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                ObjReadLookUp[icount].pictick.Image = App_1Phase.Properties.Resources.Cancel_View;
                               return;
                            }
                        }

                        // Handle Tamper case separately
                        if (ObjReadLookUp[icount].tagname.Contains("Tamper") && ObjReadLookUp[icount].readouttype.Contains("Value"))
                        {

                            conpartmentCount++;
                            MeterobjectData _objmeterdata = new MeterobjectData();
                            _objmeterdata.NodeName = ObjReadLookUp[icount].tagname + " " + conpartmentCount.ToString();
                            _objmeterdata.ObjectData = objectlist.GetRange(0, objectlist.Count);
                            _objmeterdata.DataValue = datalist.GetRange(0, datalist.Count);
                            _objmeterdata.DataCount = (byte)ihistorycount;
                            _objmeterreaddata.MeterObjectData.Add(_objmeterdata);
                            datalist.Clear();
                            objectlist.Clear();
                        }
                    }
                    else if (ObjReadLookUp[icount].methodtype.Contains("Scalar"))
                    {
                        if (!ExecuteScalarUnitCommand(ObjReadLookUp[icount].obiscode, ObjReadLookUp[icount].attribute, ObjReadLookUp[icount].readouttype))
                        {
                            if (objLI.errormsgStstus != 3 && objLI.errormsgStstus != 2)//---Data Not Available || Not Supported (Access Denied)
                            {
                                //MessageBox.Show("Reading " + ObjReadLookUp[icount].tagname + " " + ObjReadLookUp[icount].readouttype + " & Unit Object Error!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                ObjReadLookUp[icount].pictick.Image = App_1Phase.Properties.Resources.Cancel_View;
                                return;
                            }
                        }

                    }
                    //else if (ObjReadLookUp[icount].methodtype.Contains("Data"))
                    //{
                    //    if (ReadNamePlateData())
                    //    {
                    //        ObjReadLookUp[icount].pictick.Visible = true;
                    //        ObjReadLookUp[icount].picuntick.Visible = false;
                    //        break;
                    //    }

                    //}
                    //if ((icount == ObjReadLookUp.Count - 1 || ObjReadLookUp[icount].tagname != ObjReadLookUp[icount + 1].tagname) && ObjReadLookUp[icount].tagname.Contains("Tamper"))
                    if (ObjReadLookUp[icount].tagname.Contains("Tamper") && ObjReadLookUp[icount].tagname != ObjReadLookUp[icount + 1].tagname)
                    {
                        // Handle Tamper case seperately
                        _objmeterreaddata.NodeName = ObjReadLookUp[icount].tagname;
                        _objscalardata.ScalarObjct = scalarobjectlist.GetRange(0, scalarobjectlist.Count);
                        _objscalardata.ScalarData = scalardatalist.GetRange(0, scalardatalist.Count);
                        _objscalardata.NodeName = scalarnodelist;
                        _objscalardata.ScalarNodeName = ObjReadLookUp[icount].tagname;
                        mreadoutdatalist.Add(_objmeterreaddata);
                        mscalardatalist.Add(_objscalardata);
                        ObjReadLookUp[icount].pictick.Image = App_1Phase.Properties.Resources.Tick_View; 
                        //ObjReadLookUp[icount].picuntick.Visible = false;
                    }
                    else if (icount == ObjReadLookUp.Count - 1 || ObjReadLookUp[icount].tagname != ObjReadLookUp[icount + 1].tagname && !ObjReadLookUp[icount].tagname.Contains("Tamper"))
                    {
                        UpdateXMLHandler(ObjReadLookUp[icount].tagname, (byte)ihistorycount);
                        ObjReadLookUp[icount].pictick.Image = App_1Phase.Properties.Resources.Tick_View;
                       // ObjReadLookUp[icount].picuntick.Visible = false;
                    }
                }

                objLI.AssociationDisconnect();
                objLI.DisplayStatusMsg("Data Successfully Saved", false);
                fAddFileName(strFileName.Substring(strFileName.Length - (24 + len)), len);

                if (mreadoutdatalist.Count < 1) return;

                _xmlhandler.MeterDataList = mreadoutdatalist;
                _xmlhandler.ScalarDataList = mscalardatalist;
                _xmlhandler.GenerateXML();

                strFileName = XMLFileHandle.UpdateChecksumFromXml(strFileName);

                if (strFileName.Length < 1)
                {
                    MessageBox.Show("Unable to create file" + strFileName, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                if (chkAutoUpload.Checked)
                {

                    Application.DoEvents();
                    UploadReadoutFile(strFileName);// { } //objLI.DisplayStatusMsg("File Uploaded Successfully!", false);


                }
                else MessageBox.Show("Data is successfully Saved in " + strFileName, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                objLI.AssociationDisconnect();
                objLI.DisplayStatusMsg("Error in File Uploading", true);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                grpReadoutSelections.Enabled = true;
            }
            //try
            //{
            //    objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            //    Application.DoEvents();
            //    if (!objLI.ConnectToMeter()) return;
            //    this.Cursor = Cursors.WaitCursor;               
               
            //    if (!chkInsta.Checked && !chkBilling.Checked && !chkLoadSurvey.Checked && !chkDailyProfile.Checked && !chkTamper.Checked && !chkNameplate.Checked)
            //    {
            //        MessageBox.Show("Please Select Atleast one option!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }  
            //    //----------------------------------------------------------Read Meter ID and Write File----------------------------------------------
            //    string meterIDResponse = ReadMeterID();

            //    if (meterIDResponse.Length<=0)
            //    {
            //        MessageBox.Show("Meter ID Readout Error!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }     
         
            //    strFileName = strFileName + meterIDResponse;
            //   // strFileName = strFileName + "_" + String.Format("{0:0000}", DateTime.Now.Year) + String.Format("{0:00}", DateTime.Now.Month) + String.Format("{0:00}", DateTime.Now.Day) + "_" + String.Format("{0:00}", DateTime.Now.Hour) + String.Format("{0:00}", DateTime.Now.Minute) + String.Format("{0:00}", DateTime.Now.Second) + ".xml";
            //    _xmlhandler.FilePath = strFileName;
            //    _xmlhandler.MeterID = meterIDResponse;
            //    _xmlhandler.TimeStamp = String.Format("{0:0000}", DateTime.Now.Year) + String.Format("{0:00}", DateTime.Now.Month) + String.Format("{0:00}", DateTime.Now.Day) + String.Format("{0:00}", DateTime.Now.Hour) + String.Format("{0:00}", DateTime.Now.Minute) + String.Format("{0:00}", DateTime.Now.Second);
            //    _xmlhandler.MeterType = Utilities.GlobalVariable.XmlMeterType.GSDLMSE350.ToString();
            //    int conpartmentCount = 0;

               
                
            //    for (int icount = 0; icount < ObjReadLookUp.Count; icount++)
            //    {
            //        // Initialise history count to zero
            //        int ihistorycount = 0;
            //        // if readout is not selected then continue
            //        if (!ObjReadLookUp[icount].isread) continue;

            //        // Clear data 
            //        if (icount == 0 || ObjReadLookUp[icount - 1].tagname != ObjReadLookUp[icount].tagname)
            //        {   
            //            datalist.Clear();
            //            objectlist.Clear();
            //            scalarobjectlist.Clear();
            //            scalardatalist.Clear();
            //            conpartmentCount = 0;
            //        }

            //        // Get selection index of Read from details
            //        if (rdReadRangeBilling.Checked && ObjReadLookUp[icount].tagname.Contains("Billing")) ihistorycount = cmbBoxFromBilling.SelectedIndex;
            //        if (rdReadRangeTamper.Checked && ObjReadLookUp[icount].tagname.Contains("Tamper")) ihistorycount = cmbBoxFromTamper.SelectedIndex;

            //        if (ObjReadLookUp[icount].methodtype.Contains("Object"))
            //        {
            //            if (!ExecuteReadoutCommand(ObjReadLookUp[icount].obiscode, ObjReadLookUp[icount].attribute, ObjReadLookUp[icount].readouttype))
            //            {
            //                if (objLI.errormsgStstus != 3 && objLI.errormsgStstus != 2)//---Data Not Available || Not Supported (Access Denied)
            //                {
            //                    MessageBox.Show("Reading " + ObjReadLookUp[icount].tagname + " " + ObjReadLookUp[icount].methodtype + " Error!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //                    ObjReadLookUp[icount].pictick.Visible = false;
            //                    ObjReadLookUp[icount].picuntick.Visible = true;
            //                    return;
            //                }
            //                //if (objLI.errormsgStstus != 3)
            //                //{
            //                //    MessageBox.Show("Reading " + ObjReadLookUp[icount].tagname + " " + ObjReadLookUp[icount].methodtype  + " Error!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //                //    ObjReadLookUp[icount].pictick.Visible = false;
            //                //    ObjReadLookUp[icount].picuntick.Visible = true;
            //                //    return;
            //                //}
            //            }

            //            // Handle Tamper case separately
            //            if (ObjReadLookUp[icount].tagname.Contains("Tamper") && ObjReadLookUp[icount].readouttype.Contains("Value"))
            //            {
            //                  conpartmentCount++;
            //                  MeterobjectData _objmeterdata = new MeterobjectData();
            //                  _objmeterdata.NodeName = ObjReadLookUp[icount].tagname + " " + conpartmentCount.ToString();
            //                  _objmeterdata.ObjectData = objectlist.GetRange(0, objectlist.Count);
            //                  _objmeterdata.DataValue = datalist.GetRange(0, datalist.Count);
            //                  _objmeterdata.DataCount = (byte)ihistorycount;
            //                  _objmeterreaddata.MeterObjectData.Add(_objmeterdata);
            //                  datalist.Clear();
            //            }
            //        }
            //        else if (ObjReadLookUp[icount].methodtype.Contains("Scalar"))
            //        {
            //            if (!ExecuteScalarUnitCommand(ObjReadLookUp[icount].obiscode, ObjReadLookUp[icount].attribute, ObjReadLookUp[icount].readouttype))
            //            {
            //                if (objLI.errormsgStstus != 3)
            //                {
            //                    MessageBox.Show("Reading " + ObjReadLookUp[icount].tagname + " " +  ObjReadLookUp[icount].readouttype + " & Unit Object Error!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //                    TickInstant.Visible = false;
            //                    UntickInstant.Visible = true;
            //                    return;
            //                }
            //            }
                    
            //        }

            //        if (icount == ObjReadLookUp.Count - 1 || ObjReadLookUp[icount].tagname != ObjReadLookUp[icount + 1].tagname && !ObjReadLookUp[icount].tagname.Contains("Tamper"))
            //        {
            //            UpdateXMLHandler(ObjReadLookUp[icount].tagname, (byte)ihistorycount);
            //            ObjReadLookUp[icount].pictick.Visible = true;
            //            ObjReadLookUp[icount].picuntick.Visible = false;
            //        }
            //        else if (icount == ObjReadLookUp.Count - 1 || ObjReadLookUp[icount].tagname != ObjReadLookUp[icount + 1].tagname && ObjReadLookUp[icount].tagname.Contains("Tamper"))
            //        {
            //            // Handle Tamper case seperately
            //            _objmeterreaddata.NodeName = ObjReadLookUp[icount].tagname;
            //            _objscalardata.ScalarObjct = scalarobjectlist.GetRange(0, scalarobjectlist.Count);
            //            _objscalardata.ScalarData = scalardatalist.GetRange(0, scalardatalist.Count);
            //            _objscalardata.NodeName = scalarnodelist;
            //            _objscalardata.ScalarNodeName = ObjReadLookUp[icount].tagname;
            //            mreadoutdatalist.Add(_objmeterreaddata);
            //            mscalardatalist.Add(_objscalardata);
            //            ObjReadLookUp[icount].pictick.Visible = true;
            //            ObjReadLookUp[icount].picuntick.Visible = false;
            //        }
            //    }

            //    objLI.DisplayStatusMsg("Data Successfully Saved", false);
            //    fAddFileName(strFileName.Substring(strFileName.Length - (24 + len)), len);

            //    if (mreadoutdatalist.Count < 1) return;

            //    _xmlhandler.MeterDataList = mreadoutdatalist;
            //    _xmlhandler.ScalarDataList = mscalardatalist;
            //    _xmlhandler.GenerateXML();
            //    strFileName = XMLFileHandle.UpdateChecksumFromXml(strFileName);

            //    if (strFileName.Length < 1)
            //    {
            //        MessageBox.Show("Unable to create file" + strFileName, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            //        return;
            //    }

            //    if (chkAutoUpload.Checked)
            //    {
            //        // objLI.DisplayStatusMsg("Uploading Readout File...", false);
            //        Application.DoEvents();
            //        UploadReadoutFile(strFileName);// { } //objLI.DisplayStatusMsg("File Uploaded Successfully!", false);
            //    }
            //    else
            //    {
            //        MessageBox.Show("Data is successfully Saved in " + strFileName, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    }
                
            //}
            //catch (Exception ex)
            //{   
            //    MessageBox.Show(ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
            //finally
            //{
            //    objLI.AssociationDisconnect();
            //    this.Cursor = Cursors.Default;
            //    objLI.DisplayStatusMsg("", false);
            //}
         
        }

        private void UpdateXMLHandler(string nodename, byte icount)
        {
            MeterReadoutData _objmeterreaddata = new MeterReadoutData();
            MeterScalarData _objscalardata = new MeterScalarData();
            MeterobjectData _objmeterdata = new MeterobjectData();

            _objmeterdata.NodeName = nodename;
            _objmeterreaddata.NodeName = nodename;
            _objmeterdata.ObjectData = objectlist.GetRange(0, objectlist.Count);
            _objmeterdata.DataValue = datalist.GetRange(0, datalist.Count);
            _objmeterdata.DataCount = icount;
            _objscalardata.ScalarObjct = scalarobjectlist.GetRange(0, scalarobjectlist.Count);
            _objscalardata.ScalarData = scalardatalist.GetRange(0, scalardatalist.Count);
            _objscalardata.NodeName = scalarnodelist;
            _objscalardata.ScalarNodeName = nodename;
            _objmeterreaddata.MeterObjectData.Add(_objmeterdata);
            _objmeterreaddata.MeterScalarData.Add(_objscalardata);

            mreadoutdatalist.Add(_objmeterreaddata);
            mscalardatalist.Add(_objscalardata);
        }

        private bool UploadReadoutFile(string fileName)
        {
            try
            {
                DLMSMain objmain = new DLMSMain();
                if (!File.Exists(fileName))
                {
                    MessageBox.Show("Unable To Upload Readout File/File Not Created !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                frmAnalysisReport obj1phAnalysisrpt = new frmAnalysisReport();
                obj1phAnalysisrpt.mFileName = fileName;
                obj1phAnalysisrpt.UpdateMsg += new frmAnalysisReport.UpdateMainMsgHandler(objmain.MainForm_UpdateMsg);
                obj1phAnalysisrpt.ShowDialog();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected Readout File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                this.Cursor = Cursors.Arrow;
            }
        }
        private void fAddFileName(String strfilename, int len)
        {

            try
            {

                //OleDbCommand Cmd;
                //String queryString;
                //objCon.OpenConn();

                //String strMeterID = strfilename.Substring(0, len);
                //String Temp = strfilename.Substring(len + 1, 2) + "/" + strfilename.Substring(len + 4, 2) + "/" + strfilename.Substring(len + 7, 4) + " " + strfilename.Substring(len + 12, 2) + ":" + strfilename.Substring(len + 15, 2) + ":" + strfilename.Substring(len + 18, 2);
                //String strArchive = "No";
                //queryString = "Insert into FileMaster values('" + strfilename + "', '" + strArchive + "' , '" + strMeterID + "','" + Temp + "')";
                //Cmd = new OleDbCommand(queryString, objCon.Connection);
                //Cmd.ExecuteNonQuery();

                //objCon.CloseConn();
            }
            catch (Exception)
            {
                //ModifiedDSet = new DataSet();
                // throw;
            }
            finally
            {
                //objCon.CloseConn();
            }
        }
        private List<byte> SetReadoutVariables(byte[] readoutObis)
        {
            List<byte> dataCommandbyteList = new List<byte>();
            if (readoutObis == DLMSDataStracture.ReadoutDataStracture.InstantReadoutOBIS) { Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Null_descriptor; }
            else if (readoutObis == DLMSDataStracture.ReadoutDataStracture.BillingReadoutOBIS)
            {
                Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Entry_descriptor;
                if (rdReadLastBilling.Checked) { dataCommandbyteList = objLI.GetByteByEntry_ValueType(1, Convert.ToByte(cmbBoxLastBilling.SelectedIndex + 1)); }
                else if (rdReadRangeBilling.Checked) { dataCommandbyteList = objLI.GetByteByEntry_ValueType(Convert.ToByte(cmbBoxFromBilling.SelectedIndex + 1), Convert.ToByte(cmbBoxToBilling.SelectedIndex + 1)); }
                else { Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Null_descriptor; dataCommandbyteList = null; }

            }
            else if (IsTamperReadout(readoutObis))
            {
                Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Entry_descriptor;
                if (rdReadLastTamper.Checked) { dataCommandbyteList = objLI.GetByteByEntry_ValueType(1, Convert.ToByte(cmbBoxLastTamper.Text));}
                else if (rdReadRangeTamper.Checked) { dataCommandbyteList = objLI.GetByteByEntry_ValueType(Convert.ToByte(cmbBoxFromTamper.Text), Convert.ToByte(cmbBoxToTamper.Text));}
                else if (rdBtnReadBwByEntry.Checked) { Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Range_descriptor; dataCommandbyteList = objLI.GetByteByEntry_DateType(dtPickerTamperFrom.Value, dtPickerTamperTo.Value); }
                else { Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Null_descriptor; dataCommandbyteList = null; }

            }
            else if (readoutObis == DLMSDataStracture.ReadoutDataStracture.LoadSurveyReadoutOBIS)
            {
                Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Entry_descriptor;
                if (rdReadRangeLS.Checked) { dataCommandbyteList = objLI.GetByteByEntry_DateType(dtPickerLSFrom.Value , dtPickerLSTo.Value);}
                else { Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Null_descriptor; dataCommandbyteList = null; }

            }
            else if (readoutObis == DLMSDataStracture.ReadoutDataStracture.DailySurveyReadoutOBIS)
            {
                Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Entry_descriptor;
                if (rdReadRangeLP.Checked) {dataCommandbyteList = objLI.GetByteByEntry_DateType(dtPickerLPFrom.Value , dtPickerLPTo.Value) ; }
                else {  Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Null_descriptor; dataCommandbyteList = null; }

            }
            else {  Access_Selector = DLMSDataStracture.DataStractureAccessSelector.Null_descriptor; dataCommandbyteList = null; }

            return dataCommandbyteList;
        }
        private bool IsTamperReadout(byte[] readoutObis)
        {
            if (readoutObis == DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment1) return true;
            if (readoutObis == DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment2) return true;
            if (readoutObis == DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment3) return true;
            if (readoutObis == DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment4) return true;
            if (readoutObis == DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment5) return true;
            if (readoutObis == DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment6) return true;
            if (readoutObis == DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment7) return true;
            if (readoutObis == DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment8) return true;
            if (readoutObis == DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment9) return true;
            if (readoutObis == DLMSDataStracture.ReadoutDataStracture.TamperReadoutOBIS_Compartment10_OTA) return true;
            return false;
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkBilling_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBilling.Checked) grpReadByRangeBilling.Enabled = true;
            else grpReadByRangeBilling.Enabled = false;
        }

        private void chkTamper_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTamper.Checked) grpReadByRangeTamper.Enabled = true;
            else grpReadByRangeTamper.Enabled = false;
        }

        private void chkLoadSurvey_CheckedChanged(object sender, EventArgs e)
        {
            if (chkLoadSurvey.Checked) grpReadByEntryLS.Enabled = true;
            else grpReadByEntryLS.Enabled = false;
        }

        private void chkDailyProfile_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDailyProfile.Checked) grpReadByEntryLP.Enabled = true;
            else grpReadByEntryLP.Enabled = false;
        }
        
        private void rdBtnReadLastBilling_CheckedChanged(object sender, EventArgs e)
        {
            BillingDefaultOptions(); 
        }

        private void rdBtnReadCompleteBilling_CheckedChanged(object sender, EventArgs e)
        {
            BillingDefaultOptions();
        }

        private void rdReadRangeBilling_CheckedChanged(object sender, EventArgs e)
        {
            BillingDefaultOptions();
        }

        private void rdReadLastTamper_CheckedChanged(object sender, EventArgs e)
        {
            TamperDefaultOptions();
        }

        private void rdReadRangeTamper_CheckedChanged(object sender, EventArgs e)
        {
            TamperDefaultOptions();
        }

        private void rdReadCompleteTamper_CheckedChanged(object sender, EventArgs e)
        {
            TamperDefaultOptions();
        }

        private void rdReadRangeLS_CheckedChanged(object sender, EventArgs e)
        {
            LSDefaultOptions();
        }

        private void rdReadCompleteLS_CheckedChanged(object sender, EventArgs e)
        {
            LSDefaultOptions();
        }

        private void rdReadCompleteLP_CheckedChanged(object sender, EventArgs e)
        {
            LPDefaultOptions();
        }

        private void rdReadRangeLP_CheckedChanged(object sender, EventArgs e)
        {
            LPDefaultOptions();
        }

        private void BillingDefaultOptions()
        {
            if (rdReadLastBilling.Checked) { cmbBoxLastBilling.Enabled = true; cmbBoxFromBilling.Enabled = false; cmbBoxToBilling.Enabled = false; }
            else if (rdReadRangeBilling.Checked) { cmbBoxLastBilling.Enabled = false; cmbBoxFromBilling.Enabled = true; cmbBoxToBilling.Enabled = true; }
            else { cmbBoxLastBilling.Enabled = false; cmbBoxFromBilling.Enabled = false; cmbBoxToBilling.Enabled = false; }
        }

        private void TamperDefaultOptions()
        {
            if (rdReadLastTamper.Checked) { cmbBoxLastTamper.Enabled = true; cmbBoxFromTamper.Enabled = false; cmbBoxToTamper.Enabled = false; dtPickerTamperFrom.Enabled = false; dtPickerTamperTo.Enabled = false; }
            else if (rdReadRangeTamper.Checked) { cmbBoxLastTamper.Enabled = false; cmbBoxFromTamper.Enabled = true; cmbBoxToTamper.Enabled = true; dtPickerTamperFrom.Enabled = false; dtPickerTamperTo.Enabled = false; }
            else if (rdBtnReadBwByEntry.Checked) { cmbBoxLastTamper.Enabled = false; cmbBoxFromTamper.Enabled = false; cmbBoxToTamper.Enabled = false; dtPickerTamperFrom.Enabled = true; dtPickerTamperTo.Enabled = true; }
            else { cmbBoxLastTamper.Enabled = false; cmbBoxFromTamper.Enabled = false; cmbBoxToTamper.Enabled = false; dtPickerTamperFrom.Enabled = false; dtPickerTamperTo.Enabled = false; }
        }

        private void LSDefaultOptions()
        {
            if (rdReadRangeLS.Checked) { dtPickerLSFrom.Enabled = true; dtPickerLSTo.Enabled = true; }
            else { dtPickerLSFrom.Enabled = false; dtPickerLSTo.Enabled = false; }
        }

        private void LPDefaultOptions()
        {
            if (rdReadRangeLP.Checked) { dtPickerLPFrom.Enabled = true; dtPickerLPTo.Enabled = true; }
            else { dtPickerLPFrom.Enabled = false; dtPickerLPTo.Enabled = false; }
        }

        private void lblStop_Click(object sender, EventArgs e)
        {
            IsStop = true;
        }

        private void lblUpload_Click(object sender, EventArgs e)
        {
            DLMSMain objmain = new DLMSMain();
            objmain.tsm_File_uploadReadoutFile_Click(this, e);
        }

        
        
        
    }

    public class ReadoutLookup
    {
        public readonly string tagname;
        public readonly byte[] obiscode;
        public readonly byte attribute;
        public readonly string readouttype;
        public readonly bool isread;
        public readonly string methodtype;
        public PictureBox pictick;
        public PictureBox picuntick;


        public ReadoutLookup(string _tagname, byte[] _obiscode, byte _attribute, string _readouttype, bool _isread, string _methodtype, PictureBox _pictick, PictureBox _unpictick)
        {
            tagname = _tagname;
            obiscode = _obiscode;
            attribute = _attribute;
            readouttype = _readouttype;
            isread = _isread;
            methodtype = _methodtype;
            pictick = _pictick;
            picuntick = _unpictick;
        }
    }
}
