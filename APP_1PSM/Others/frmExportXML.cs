using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using Utilities;
using System.Xml.Serialization;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using System.Data.OleDb;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using SerialCommunication;
using ApplicationInterface;
using System.Xml.Schema;
namespace App_1Phase
{
    public partial class frmExportXML : Form
    {
        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
        public event UpdateMainMsgHandler UpdateMsg;
        UpdateEventArgs args = null;
        LayerInterface objLI = new LayerInterface();
        enum MtrCfgCtgry{CategoryA=0,CategoryB};      
        public string csvpara = string.Empty;
        string validationError = string.Empty;
        public bool IsValidXml { get; set; }
        List<string> ConfigDataList;
        AppSettings objappSettings = new AppSettings();    
        public Utilities.DLMSDataStracture.METERTYPE metertype;
        int SelectedMeterType = 0;
        public frmExportXML()
        {
            InitializeComponent();
        }
        public void AddressForm_PingLed(object sender, UpdateEventArgs e)
        {
            args = new UpdateEventArgs(e.msg, e.isError);
            UpdateMsg(this, args);
        }
       
        private void btnExport_Click(object sender, EventArgs e)
        {           
            StringWriter sww = new StringWriter();
            XmlWriter writer = XmlWriter.Create(sww);
            ModifyMeterProgramIndiaAMI objMtrPgm = new ModifyMeterProgramIndiaAMI();
            XmlSerializer xsSubmit = new XmlSerializer(typeof(ModifyMeterProgramIndiaAMI));
            objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
            objLI.DisplayStatusMsg("", false);
            try
            {
                if (!File.Exists(txtcfhFile.Text.Trim()))
                {
                    MessageBox.Show("Selected CSV File Not Found, Please Select a Valid *.CFG File To Export !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (!ValidateUIControls())
                    return;
                //-------------------------File Path to Save---------------------------------
                string tempFileName = ReturnXmlName() + ".xml";


                SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
                SaveFileDialog1.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                SaveFileDialog1.FileName = tempFileName;
                DialogResult result = SaveFileDialog1.ShowDialog();

                if (result != DialogResult.OK) return;
                string xmlFileName = SaveFileDialog1.FileName;
               

                List<string> MatcheddataList = ReturnMatchlist(ConfigDataList);

                CreateXml(MatcheddataList, xmlFileName);
                string strcrc = ComputeChecksumFromXml(xmlFileName);

                
                    var xmldocument = XDocument.Parse(strcrc);
                    xmldocument.Save(xmlFileName);                  

                    objLI.DisplayStatusMsg(" File Exported Successfully", false);
                    MessageBox.Show(" File Exported Successfully", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
            }
            catch (Exception ex)
            {
                objLI.DisplayStatusMsg("Unable To Export *.XML File !", true);
                MessageBox.Show("Unable To Export *.XML File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static string ComputeChecksumFromXml(string xml)
        {
            try
            {
                MemoryStream filestream = new MemoryStream();
                XmlSerializer xsSubmit = new XmlSerializer(typeof(ModifyMeterProgramIndiaAMI));
                StringWriter sww = new StringWriter();
                XmlWriter writer = XmlWriter.Create(sww);
                ModifyMeterProgramIndiaAMI mpr = new ModifyMeterProgramIndiaAMI();
                List<string> configDescList = new List<string>();
                int i = 0;

                var xDocument = XDocument.Load(xml);

                // convert the xml into string (did not get why do you want to do this)
                string xmldata = xDocument.ToString();

                System.Xml.XmlDocument XMLDoc = new System.Xml.XmlDocument();

                XMLDoc.LoadXml(xmldata);

                // Changes the Program CRC to 0 in the XML Document
                XmlNodeList progCRCNode = XMLDoc.GetElementsByTagName(StaticConstantsCommon.ProgramCRC);
                progCRCNode[0].InnerText = "0";

                // Removes the Optional nodes from XML Document
                XmlNodeList descNode = XMLDoc.GetElementsByTagName(StaticConstantsCommon.ProgramDescription);
                string programDescription = descNode[0].InnerText;
                descNode[0].RemoveAll();

                XmlNodeList descNodes = XMLDoc.GetElementsByTagName(StaticConstantsCommon.ConfigDescription);

                foreach (XmlNode configNode in descNodes)
                {
                    configDescList.Add(configNode.InnerText);
                    configNode.RemoveAll();
                }

                XMLDoc.Save(filestream);
                filestream.Seek(0, SeekOrigin.Begin);

                mpr = (ModifyMeterProgramIndiaAMI)xsSubmit.Deserialize(filestream);

                mpr.ProgramCRC = CRCGenerator.ComputeInt32HashCode(mpr);


                mpr.ProgramDescription = programDescription;
                foreach (var configDesc in configDescList)
                {
                    mpr.MeterOperation[i++].ConfigDescription = configDesc;
                }

                xsSubmit.Serialize(writer, mpr);

                return sww.ToString();
            }
            catch (Exception)
            {

                return "";
            }
        }

        private bool ValidateUIControls()
        {
            Control.ControlCollection objcontrol = this.usrin_gb.Controls;

            foreach (Control C in objcontrol)
            {
                try
                {
                      
                            if (C is TextBox)
                                if (((TextBox)C).Text == "")
                                {
                                    MessageBox.Show("Please Provide User Input !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return false;

                                }
                                else if (((TextBox)C).Name == StaticConstantsCommon.textFwName)
                                {

                                    if (((TextBox)C).Text.Length != StaticConstantsCommon.FwVerLen)
                                    {
                                        MessageBox.Show("Invalid fw Version length !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return false;
                                    }
                                }
                                else
                                {
                                    if (((TextBox)C).Text.Length != StaticConstantsCommon.RfModFwVerLen && ((TextBox)C).Text.Length != StaticConstantsCommon.RfModFwVerLen_ProductionRelease)
                                    {
                                        MessageBox.Show("Invalid Module Version length !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return false;
                                    }


                                }

                            if (C is CheckedListBox)
                            {
                                if (((CheckedListBox)C).CheckedItems.Count == 0)
                                {
                                    MessageBox.Show("Please Check Atleast One Item !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return false;

                                }
                                if (((CheckedListBox)C).CheckedItems.Contains("Survey IP") && ((CheckedListBox)C).CheckedItems.Contains("Pre Payment"))
                                {
                                    MessageBox.Show("Please Check Either  Survey IP OR Pre Payment From the List !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return false;

                                }
                            }
       
                      

                            
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.RetryCancel);
                    return false; 
                }

            }
            return true;
            
        }
        private List<string> ReturnMatchlist(List<string> cfglist)
        {
            try
            {
                List<string> cmblist = new List<string>();
                List<string> taglist = new List<string>();
               
                for (int i = 0; i < lstCategory.CheckedItems.Count; i++)
                {
                    taglist.Add(lstCategory.CheckedItems[i].ToString());
                }
                List<string> SelectedParaKeyList = GetConfigDisplayParaKey(taglist);
                switch (CmbCfgCategoryType.Text.ToString())
                {
                    case StaticConstantsCommon.TypeAConfigurationFile:
                        cmblist = CompareProgrammingPara(cfglist, SelectedParaKeyList, (int)MtrCfgCtgry.CategoryA);
                        break;

                    case StaticConstantsCommon.TypeBConfigurationFile:                       
                        cmblist = CompareProgrammingPara(cfglist,taglist,(int)MtrCfgCtgry.CategoryB); 
                        break;
                }


                return cmblist;
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.RetryCancel);
                return null;

            }

        }
        private string ReturnXmlName()
        {
            string xmlname = string.Empty;
            

            try
            {
                switch (metertype)
                {
                    case DLMSDataStracture.METERTYPE.SM310:
                        switch (CmbCfgCategoryType.Text.ToString())
                        {
                            case StaticConstantsCommon.TypeAConfigurationFile:
                                xmlname = StaticConstants_3Phase.Xml3pA;
                                break;

                            case StaticConstantsCommon.TypeBConfigurationFile:
                                xmlname = StaticConstants_3Phase.Xml3pB;
                                break;
                        }

                        break;
                    case DLMSDataStracture.METERTYPE.SM110:
                        switch (CmbCfgCategoryType.Text.ToString())
                        {
                            case StaticConstantsCommon.TypeAConfigurationFile:
                                xmlname = StaticConstants_1Phase.Xml1pA;
                                break;

                            case StaticConstantsCommon.TypeBConfigurationFile:
                                xmlname = StaticConstants_1Phase.Xml1pB;
                                break;
                        }
                        break;
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.RetryCancel);
                return null;

            }
            return xmlname;           

        }
     
        private List<string> GetFileContent(string srcFileName)
        {
            try
            {
                string line = "";
                List<string> ConfigparaList = new List<string>();
                System.IO.StreamReader file = new System.IO.StreamReader(srcFileName);
                while ((line = file.ReadLine()) != null)
                {
                    ConfigparaList.Add(line);                     
                }
                file.Close();
                return ConfigparaList;               
                 
            }
            catch (Exception)
            {
                 
                return null;
            }
        }
        private void btnBrowseCFH_Click(object sender, EventArgs e)
        {
            try
            {
                objLI.UpdatedLed += new LayerInterface.UpdateHandler(AddressForm_PingLed);
                objLI.DisplayStatusMsg("", false);
                openFileDialog1.Filter = "Programming Files (*.csv)|*.CSV";
                openFileDialog1.Title = "Please Select Programming Configuration File";
                openFileDialog1.FileName = "";
                if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                txtcfhFile.Text = openFileDialog1.FileName;
                ConfigDataList = GetFileContent(txtcfhFile.Text.Trim());
                if (ConfigDataList.Count <= 1)
                {
                    MessageBox.Show("Invalid/ Blank File !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtcfhFile.Text = "";
                }
                if (objappSettings.GetMeterMode() == 0)
                {
                    if (ConfigDataList[0].IndexOf("E350") < 0)
                    {
                        MessageBox.Show("Invalid I/P File, Please Select Valid 1-Phase Smart Meter *.CSV File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        txtcfhFile.Text = "";
                        lstCategory.Items.Clear();
                        return;
                    }

                }
                else if (ConfigDataList[0].IndexOf("E450") < 0)
                {
                    MessageBox.Show("Invalid I/P File, Please Select Valid 3-Phase Smart Meter *.CSV File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    txtcfhFile.Text = "";
                    lstCategory.Items.Clear();
                    return;
                }
                FillConfigurationParaList();
                

               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void FillConfigurationParaList()
        {
            try
            {
                List<string> cmblist = new List<string>();
               
                switch(CmbCfgCategoryType.Text.ToString())
                {
                    case StaticConstantsCommon.TypeAConfigurationFile:
                        cmblist = FillMatchPara((int)MtrCfgCtgry.CategoryA);                        
                        break;
                    case StaticConstantsCommon.TypeBConfigurationFile:
                        lstCategory.Items.Clear();
                        cmblist = FillMatchPara( (int)MtrCfgCtgry.CategoryB);                        
                        break;
                }
                List<string> ParaValueList = GetConfigDisplayParaLabel(cmblist);
                lstCategory.Items.Clear();
                if (cmblist.Count > 0)
                {
                    for (int i = 0; i < ParaValueList.Count; i++) lstCategory.Items.Add(ParaValueList[i]);                    
                }
                
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.RetryCancel);

            }
            
        }

        private List<string> GetConfigDisplayParaLabel(List<string> refParaList)
        {
            
            DisplayParameterList objdispara = new DisplayParameterList();
            List<string> displayParaLavel = new List<string>();
           Dictionary<string, string> displayPara = objdispara.GetXMLDisplayParaList();
            
            int stractcount = 0;
            while (stractcount < refParaList.Count)
            {
                string paraKey = refParaList[stractcount];
                if (displayPara.ContainsKey(paraKey))
                {
                    displayParaLavel.Add(displayPara[paraKey]);
                }
                stractcount++;
            }
            return displayParaLavel;
        }
        private List<string> GetConfigDisplayParaKey(List<string> refParaList)
        {
            
            DisplayParameterList objdispara = new DisplayParameterList();
            List<string> displayParaLavel = new List<string>();
            Dictionary<string, string> displayPara = objdispara.GetXMLDisplayParaList();
            int stractcount = 0;
            while (stractcount < refParaList.Count)
            {
                string paraValue = refParaList[stractcount];
                if (displayPara.ContainsValue(paraValue))
                {
                    string[] keysByValue = displayPara.Where(x => x.Value == paraValue).Select(pair => pair.Key).ToArray();
                    if (keysByValue.Length > 0)
                    {
                        displayParaLavel.Add(keysByValue[0]);
                    }
                }
                stractcount++;
            }
            return displayParaLavel;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private string GetMeterModel(string model)
        {
            string ccDefinedModel="";
            if(model == "E350SM110"){ccDefinedModel = "GSDLMSE350" ;/*1P*/}
            else if (model == "E670SM405") { ccDefinedModel = "RFE670SM405";/*LTCT*/}
            else if (model == "E350SM310") { ccDefinedModel = "RFE350SM310";/*WCM*/}
            return ccDefinedModel;


            
        }

        private bool CreateXml(List<string> configparaList,string xmlfilename)
        {
            bool isSuccess = true;
            string StrPgmDesc = string.Empty;
            try
            {
                 for (int i = 0; i < lstCategory.CheckedItems.Count; i++)
                        {

                           StrPgmDesc  += lstCategory.CheckedItems[i].ToString()+ ",";

                        }
                 if (StrPgmDesc.Contains("Pre Payment")) StrPgmDesc = StrPgmDesc.Replace("Pre Payment", "Survey IP");
                if (StrPgmDesc.IndexOf(",") >= 0) StrPgmDesc = StrPgmDesc.Substring(0, StrPgmDesc.Length - 1);

                ModifyMeterProgramIndiaAMI objxsd = new ModifyMeterProgramIndiaAMI();
                objxsd.EndpointModel = GetMeterModel(cmbMeterModel.Text.Trim());
                objxsd.MeterFirmwareVersion = textFwVerStr.Text;
                objxsd.ModuleFirmwareVersion = textModVerNo.Text;
                objxsd.ProgramName = CmbCfgCategoryType.Text;
                objxsd.ProgramDescription = StrPgmDesc;


                List<RequiredMeterOperation> meterOperationcollection = new List<RequiredMeterOperation>();
                RequiredMeterOperation ops = new RequiredMeterOperation();
                int commdCount = 0;
                while (commdCount < configparaList.Count)
                {
                    string paraContents = configparaList[commdCount];
                    string[] dataPacket = paraContents.Split(',');
                    string paralabel = dataPacket[0];
                    paralabel = paralabel.Replace("<", "");
                    paralabel = paralabel.Replace(">", "");
                    ops = new RequiredMeterOperation();
                    ops.ConfigType = paralabel;
                    ops.ConfigDescription = paralabel;
                    ops.BinaryData = DLMSDataStracture.GetByteFromHexStringPattern(dataPacket[1], paralabel);//Encoding.Unicode.GetBytes(dataPacket[1]);
                    meterOperationcollection.Add(ops);
                    commdCount++;
                }
                objxsd.MeterOperation = meterOperationcollection.ToArray();

                XmlSerializer xsSubmit = new XmlSerializer(typeof(ModifyMeterProgramIndiaAMI));
                StringWriter sww = new StringWriter();
                XmlWriter writer = XmlWriter.Create(sww);
                xsSubmit.Serialize(writer, objxsd);
                var xml = sww.ToString();
                var xmldocument = XDocument.Parse(xml);
                xmldocument.Save(xmlfilename);
                            
            }
            catch(Exception)
            {
                isSuccess = false;
            }
            return isSuccess;

        }

        private void lbc_programming_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void frmExportXML_Load(object sender, EventArgs e)
        {
            cmbMeterModel.Items.Clear();
            lblModelNo.Visible = false;
            switch (metertype)
            {
                case DLMSDataStracture.METERTYPE.SM310:
                    cmbMeterModel.Items.Add("E670SM405");//--LTCT
                    cmbMeterModel.Items.Add("E350SM310");//--WCM
                    lblModelNo.Visible = true;
                    textFwVerStr.Text = StaticConstants_3Phase.MtrFwVer3Ph;
                    break;
                case DLMSDataStracture.METERTYPE.SM110:
                    cmbMeterModel.Items.Add("E350SM110");//--1P
                    textFwVerStr.Text = StaticConstants_1Phase.MtrFwVer1Ph;
                    break;
            }
            if (cmbMeterModel.Items.Count > 0) cmbMeterModel.SelectedIndex = 0;
            CmbCfgCategoryType.Text = CmbCfgCategoryType.Items[0].ToString();
            SelectedMeterType = objappSettings.GetMeterMode();
        }

        
        
        private void CmbCfgCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillMatchPara(CmbCfgCategoryType.SelectedIndex);
        }

    
        private void chkselectall_CheckedChanged(object sender, EventArgs e)
        {

            for (int iprogcnt = 0; iprogcnt < lstCategory.Items.Count; iprogcnt++)
            {
                lstCategory.SetItemChecked(iprogcnt, chkselectall.Checked);
            }
        }

        private void textFwVerStr_Validating(object sender, CancelEventArgs e)
        {
            Regex regex = new Regex(@"^[0-9]*\.?[0-9]*\.?[0-9]*$");
            if (!regex.IsMatch(textFwVerStr.Text))
            {
                MessageBox.Show("Invalid Firmware Version Format", "PowerTool", MessageBoxButtons.OK);
            }

        }

        private void textModVerNo_Validating(object sender, CancelEventArgs e)
        {
            Regex regexdev = new Regex(@"^[0-9]*\.?[0-9]*\.?[A-Z]*[0-9]*$");
            Regex regexProduction = new Regex(@"^[0-9]*\.?[0-9]*$");
            if (regexdev.IsMatch(textModVerNo.Text)) return;
            else if (regexProduction.IsMatch(textModVerNo.Text)) return;             
            else MessageBox.Show("Invalid Module Version Format !", "PowerTool", MessageBoxButtons.OK);
            
        }
        public String ValidationError
        {
            get
            {
                return "<ValidationError>" + this.validationError + "</ValidationError>";
            }
            set
            {
                this.validationError = value;
            }
        }

        private void ValidationCallBack(object sender, ValidationEventArgs args)
        {
            IsValidXml = false;
            this.ValidationError = args.Message;
        }

        private void ValidateSchema(TextReader sr)
        {

            XmlSchemaSet schemas = new XmlSchemaSet();
            XmlDocument doc = new XmlDocument();
            Stream stream = System.Reflection.Assembly.Load("APP_1Phase").GetManifestResourceStream("APP_1Phase.Others.ModifyMeterProgramIndiaAMI.xsd");
            XmlSchema schema = XmlSchema.Read(stream, new ValidationEventHandler(ValidationCallBack));
            schemas.Add(schema);
            doc.Load(sr);
            doc.Schemas = schemas;
            doc.Validate(ValidationCallBack);
        }

        private List<string> CompareProgrammingPara(List<string> cfglist, List<string> taglist, int mtrcfgtype)
        {
            try
            {   
                  List<string> DesigerParaList = GetAllDesireParaList(taglist);
                  List<string> SortedDesigerParaList = new List<string>();  
                  int selectedParaCount=0;
                  while (selectedParaCount < DesigerParaList.Count)
                    {
                         string getmatchedPara = cfglist.Find(x => x.Contains(DesigerParaList[selectedParaCount].ToString()));
                        
                         if (getmatchedPara != null)
                         {
                             getmatchedPara = getmatchedPara.Replace("Node", "");
                             if (getmatchedPara.Contains("PrePayment")) getmatchedPara = getmatchedPara.Replace("PrePayment", "SurveyIP");
                             if (getmatchedPara != null) SortedDesigerParaList.Add(getmatchedPara);
                             
                         }
                         selectedParaCount++;
                    }


                  return SortedDesigerParaList;
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString(), "PowerTool", MessageBoxButtons.OK);
                return null;
            }

        }

        private List<string> GetAllDesireParaList(List<string> taglist)
        {
            List<string> desireparalist = new List<string>();
            
            int paraListCount = 0;
            string[] touparaList;
            string[] tamperthresholdparaList;
            if (SelectedMeterType <= 1) { touparaList = StaticConstants_1Phase.TouConfiguration; tamperthresholdparaList = StaticConstants_1Phase.TamperThreshold; }
            else { touparaList = StaticConstants_3Phase.TouConfiguration; tamperthresholdparaList = StaticConstants_3Phase.TamperThreshold; }
            while (paraListCount < taglist.Count)
            {
                if (taglist[paraListCount] == StaticConstantsCommon.TouParaName)
                {
                    for (int touParaCount = 0; touParaCount < touparaList.Length; touParaCount++) desireparalist.Add(touparaList[touParaCount]);
                }
                else if (taglist[paraListCount] == StaticConstantsCommon.TamperThresholdParaName)
                {

                    for (int tamperthreParaCount = 0; tamperthreParaCount < tamperthresholdparaList.Length; tamperthreParaCount++) desireparalist.Add(tamperthresholdparaList[tamperthreParaCount]);

                }
                else desireparalist.Add(taglist[paraListCount]);
                paraListCount++;
             }
            return desireparalist;
        }

        //-- Matching Parameter Return ----------------------------------------------------------------------------
        
        private List<string> FillMatchPara(int mtrcfgtype)
        {
            if (ConfigDataList == null) return null;
            List<string> matchpara = new List<string>();
            List<string> programmingPara = new List<string>();
            string[] categoryparaList;
            try
            {
                switch (mtrcfgtype)
                {
                    case (int)StaticConstantsCommon.MeterConfigurationType.CategoryA:
                        if (SelectedMeterType <= 1) categoryparaList = StaticConstants_1Phase.ConfigCategoryA;
                        else categoryparaList = StaticConstants_3Phase.ConfigCategoryA;

                        for (int catAParaCount = 0; catAParaCount < categoryparaList.Length; catAParaCount++)
                        {
                            programmingPara.Add(categoryparaList[catAParaCount]);
                        }
                        break;
                    case (int)StaticConstantsCommon.MeterConfigurationType.CategoryB:
                        if (SelectedMeterType <= 1) categoryparaList = StaticConstants_1Phase.ConfigCategoryB;
                        else categoryparaList = StaticConstants_3Phase.ConfigCategoryA;

                        for (int catBParaCount = 0; catBParaCount < categoryparaList.Length; catBParaCount++)
                        {
                            programmingPara.Add(categoryparaList[catBParaCount]);
                        }
                        break;
                }
                
                List<string> DesigerParaList = GetAllDesireParaList(programmingPara);
                int selectedParaCount = 0;
                string[] touparaList;
                string[] tamperthresholdparaList;
                if (SelectedMeterType <= 1) { touparaList = StaticConstants_1Phase.TouConfiguration; tamperthresholdparaList = StaticConstants_1Phase.TamperThreshold; }
                else { touparaList = StaticConstants_3Phase.TouConfiguration; tamperthresholdparaList = StaticConstants_3Phase.TamperThreshold; }
                while (selectedParaCount < DesigerParaList.Count)
                {
                    string getmatchedPara = ConfigDataList.Find(x => x.Contains(DesigerParaList[selectedParaCount].ToString()));
                    if (getmatchedPara != null)
                    {

                         string isTou = touparaList.ToList().Find(x => x.Contains(DesigerParaList[selectedParaCount].ToString()));
                         string isthreshold = tamperthresholdparaList.ToList().Find(x => x.Contains(DesigerParaList[selectedParaCount].ToString()));
                         if (isTou != null) matchpara.Add(StaticConstantsCommon.TouParaName);
                         else if (isthreshold != null) matchpara.Add(StaticConstantsCommon.TamperThresholdParaName);
                         else matchpara.Add(DesigerParaList[selectedParaCount]);
                    }
                    selectedParaCount++;
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "PowerTool", MessageBoxButtons.RetryCancel);
                return null;
            }
            List<string> distinctpataList = matchpara.Distinct().ToList();
            return distinctpataList;
        }  
    }
   
}
