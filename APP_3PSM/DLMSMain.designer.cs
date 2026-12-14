namespace APP_3Phase
{
    partial class DLMSMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DLMSMain));
            this.menuDisconnect = new System.Windows.Forms.Timer(this.components);
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblMeterID = new System.Windows.Forms.Label();
            this.lblMeterIDVal = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.tssAssociation = new System.Windows.Forms.ToolStripStatusLabel();
            this.tssMainsMsg = new System.Windows.Forms.ToolStripStatusLabel();
            this.tssProductDetails = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripShowAll = new System.Windows.Forms.ToolStripButton();
            this.sct_InstantReadout = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.sct_BillingReadout = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsIconTamper = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.sct_LoadSurveyReadout = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.tsIconConfig = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.tsicoTOU = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.tsicoRTC = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.tsFWUpload = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator9 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator10 = new System.Windows.Forms.ToolStripSeparator();
            this.sct_Association = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator11 = new System.Windows.Forms.ToolStripSeparator();
            this.sct_PortSettings = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator12 = new System.Windows.Forms.ToolStripSeparator();
            this.sct_Close = new System.Windows.Forms.ToolStripLabel();
            this.MainMenu_Readouts = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_readAll = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_InstantReadout = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_BillingReadout = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_TamperDataReadout = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_LoadSurveyDataReadout = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_DailySurveyDataReadout = new System.Windows.Forms.ToolStripMenuItem();
            this.nameplateDataReadoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.namePlateReadoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.genericNamePlateProfileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_LoadSwichReadout = new System.Windows.Forms.ToolStripMenuItem();
            this.captureObjectsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_captureReadoutObject = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_readScalarUnit = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_neutralCurrent = new System.Windows.Forms.ToolStripMenuItem();
            this.ts_neutralCurrentRead = new System.Windows.Forms.ToolStripMenuItem();
            this.ts_BuildVersionRead = new System.Windows.Forms.ToolStripMenuItem();
            this.disconnectControlStatusToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.readMeterRTCToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.periodicPushToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.eventPushToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.accuracyCheckToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.HRProfiletoolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.structureReadoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Instant_C_DataReadout = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Rd_tamperEventCodeReadout = new System.Windows.Forms.ToolStripMenuItem();
            this.profileGenericDataReadoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.displayAdHocReadoutsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.compartmentWiseTamperCountsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_readout_phasorReadout = new System.Windows.Forms.ToolStripMenuItem();
            this.phasorDiagramToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.phasorProfileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pCBAStatusToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ts_PCBAStatus = new System.Windows.Forms.ToolStripMenuItem();
            this.TS_anomalyStatus = new System.Windows.Forms.ToolStripMenuItem();
            this.MainMenu_Programming = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Prog_Configuration = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Prog_TOUConfiguration = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Prog_MeterRTC = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Prog_meterCalibration = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Prog_MeterSerialNumber = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Prog_MeterPassword = new System.Windows.Forms.ToolStripMenuItem();
            this.cPPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_prog_meterResets = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Prog_MeterLock = new System.Windows.Forms.ToolStripMenuItem();
            this.manufacturingDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fieldProgrammabilityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.referenceVoltageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setBaudRateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MainMenu_DataDebug = new System.Windows.Forms.ToolStripMenuItem();
            this.manualDataReadWriteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.meterRTCForcingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.productionTravellerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.readMeterSignatureInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MainMenu_Actions = new System.Windows.Forms.ToolStripMenuItem();
            this.fWUpgradeOTAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Action_disconnectControl = new System.Windows.Forms.ToolStripMenuItem();
            this.billingResetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MainMenu_Settings = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Settings_serialPort = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Settings_dLMSAssociation = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Settings_UserMgt = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Settings_getProductKey = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.meterCalibrationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.meterCalibrationPhase2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.MainMenu_File = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_File_New = new System.Windows.Forms.ToolStripMenuItem();
            this.configurationFileToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_NewTouFile = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_File_Open = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_openconfigurationFile = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_openTOUFile = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_File_Export = new System.Windows.Forms.ToolStripMenuItem();
            this.exportCSVFilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportXMLFilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_File_Import = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_ImportconfigutationFile = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_File_uploadReadoutFile = new System.Windows.Forms.ToolStripMenuItem();
            this.scheduleFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.compareCSVFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.compareCSVFileToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.compareTOUFilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.compareCFHFilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.compareOtherFilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.writeCSVToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_File_Exit = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_IrDA = new System.Windows.Forms.ToolStripMenuItem();
            this.readoutsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.programmingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contentsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.registerProductToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.meterSerialNoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.lblVersionmsg = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuDisconnect
            // 
            this.menuDisconnect.Interval = 1;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.tableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableLayoutPanel1.ColumnCount = 8;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.485785F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.87889F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 10.0346F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.61938F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.688581F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.61938F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.07266F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.609F));
            this.tableLayoutPanel1.Controls.Add(this.lblMeterID, 0, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(200, 100);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // lblMeterID
            // 
            this.lblMeterID.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMeterID.AutoSize = true;
            this.lblMeterID.Location = new System.Drawing.Point(4, 1);
            this.lblMeterID.Name = "lblMeterID";
            this.lblMeterID.Size = new System.Drawing.Size(10, 98);
            this.lblMeterID.TabIndex = 0;
            this.lblMeterID.Text = "Meter ID";
            // 
            // lblMeterIDVal
            // 
            this.lblMeterIDVal.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMeterIDVal.AutoSize = true;
            this.lblMeterIDVal.Location = new System.Drawing.Point(46, 11);
            this.lblMeterIDVal.Name = "lblMeterIDVal";
            this.lblMeterIDVal.Size = new System.Drawing.Size(49, 13);
            this.lblMeterIDVal.TabIndex = 1;
            this.lblMeterIDVal.Text = "1002001";
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tssAssociation,
            this.tssMainsMsg,
            this.tssProductDetails});
            this.statusStrip1.Location = new System.Drawing.Point(0, 1138);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(2, 0, 21, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1922, 32);
            this.statusStrip1.TabIndex = 15;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // tssAssociation
            // 
            this.tssAssociation.BackColor = System.Drawing.Color.Transparent;
            this.tssAssociation.Name = "tssAssociation";
            this.tssAssociation.Size = new System.Drawing.Size(215, 25);
            this.tssAssociation.Text = "toolStripStatusLblSettings";
            this.tssAssociation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tssMainsMsg
            // 
            this.tssMainsMsg.AutoSize = false;
            this.tssMainsMsg.BackColor = System.Drawing.Color.Transparent;
            this.tssMainsMsg.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tssMainsMsg.Name = "tssMainsMsg";
            this.tssMainsMsg.Size = new System.Drawing.Size(160, 25);
            this.tssMainsMsg.Text = "toolStripStatusLabel2";
            // 
            // tssProductDetails
            // 
            this.tssProductDetails.BackColor = System.Drawing.SystemColors.Control;
            this.tssProductDetails.Name = "tssProductDetails";
            this.tssProductDetails.Size = new System.Drawing.Size(179, 25);
            this.tssProductDetails.Text = "toolStripStatusLabel2";
            this.tssProductDetails.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 39);
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(30, 30);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripShowAll,
            this.toolStripSeparator1,
            this.sct_InstantReadout,
            this.toolStripSeparator2,
            this.sct_BillingReadout,
            this.toolStripSeparator3,
            this.tsIconTamper,
            this.toolStripSeparator4,
            this.sct_LoadSurveyReadout,
            this.toolStripSeparator5,
            this.tsIconConfig,
            this.toolStripSeparator6,
            this.tsicoTOU,
            this.toolStripSeparator7,
            this.tsicoRTC,
            this.toolStripSeparator8,
            this.tsFWUpload,
            this.toolStripSeparator9,
            this.toolStripButton2,
            this.toolStripSeparator10,
            this.sct_Association,
            this.toolStripSeparator11,
            this.sct_PortSettings,
            this.toolStripSeparator12,
            this.sct_Close});
            this.toolStrip1.Location = new System.Drawing.Point(0, 35);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.toolStrip1.Size = new System.Drawing.Size(1922, 39);
            this.toolStrip1.TabIndex = 5;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripShowAll
            // 
            this.toolStripShowAll.Image = ((System.Drawing.Image)(resources.GetObject("toolStripShowAll.Image")));
            this.toolStripShowAll.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripShowAll.Name = "toolStripShowAll";
            this.toolStripShowAll.Size = new System.Drawing.Size(34, 34);
            this.toolStripShowAll.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolStripShowAll.ToolTipText = "All Meter Data Readout";
            this.toolStripShowAll.Click += new System.EventHandler(this.toolStripShowAll_Click);
            // 
            // sct_InstantReadout
            // 
            this.sct_InstantReadout.Image = ((System.Drawing.Image)(resources.GetObject("sct_InstantReadout.Image")));
            this.sct_InstantReadout.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.sct_InstantReadout.Name = "sct_InstantReadout";
            this.sct_InstantReadout.Size = new System.Drawing.Size(34, 34);
            this.sct_InstantReadout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.sct_InstantReadout.ToolTipText = "Instanatneous Data Readout";
            this.sct_InstantReadout.Click += new System.EventHandler(this.sct_InstantReadout_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 39);
            // 
            // sct_BillingReadout
            // 
            this.sct_BillingReadout.Image = ((System.Drawing.Image)(resources.GetObject("sct_BillingReadout.Image")));
            this.sct_BillingReadout.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.sct_BillingReadout.Name = "sct_BillingReadout";
            this.sct_BillingReadout.Size = new System.Drawing.Size(34, 34);
            this.sct_BillingReadout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.sct_BillingReadout.ToolTipText = "Billing Data Readout";
            this.sct_BillingReadout.Click += new System.EventHandler(this.sct_BillingReadout_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 39);
            // 
            // tsIconTamper
            // 
            this.tsIconTamper.Image = ((System.Drawing.Image)(resources.GetObject("tsIconTamper.Image")));
            this.tsIconTamper.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsIconTamper.Name = "tsIconTamper";
            this.tsIconTamper.Size = new System.Drawing.Size(34, 34);
            this.tsIconTamper.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsIconTamper.ToolTipText = "Tamper Data Readout";
            this.tsIconTamper.Click += new System.EventHandler(this.tsIconTamper_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 39);
            // 
            // sct_LoadSurveyReadout
            // 
            this.sct_LoadSurveyReadout.Image = ((System.Drawing.Image)(resources.GetObject("sct_LoadSurveyReadout.Image")));
            this.sct_LoadSurveyReadout.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.sct_LoadSurveyReadout.Name = "sct_LoadSurveyReadout";
            this.sct_LoadSurveyReadout.Size = new System.Drawing.Size(34, 34);
            this.sct_LoadSurveyReadout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.sct_LoadSurveyReadout.ToolTipText = "Load Survey Data Readout";
            this.sct_LoadSurveyReadout.Click += new System.EventHandler(this.sct_LoadSurveyReadout_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(6, 39);
            // 
            // tsIconConfig
            // 
            this.tsIconConfig.Image = ((System.Drawing.Image)(resources.GetObject("tsIconConfig.Image")));
            this.tsIconConfig.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsIconConfig.Name = "tsIconConfig";
            this.tsIconConfig.Size = new System.Drawing.Size(34, 34);
            this.tsIconConfig.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsIconConfig.ToolTipText = "Meter Configuration";
            this.tsIconConfig.Click += new System.EventHandler(this.tsIconConfig_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(6, 39);
            // 
            // tsicoTOU
            // 
            this.tsicoTOU.Image = ((System.Drawing.Image)(resources.GetObject("tsicoTOU.Image")));
            this.tsicoTOU.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsicoTOU.Name = "tsicoTOU";
            this.tsicoTOU.Size = new System.Drawing.Size(34, 34);
            this.tsicoTOU.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsicoTOU.ToolTipText = "TOU Configuration";
            this.tsicoTOU.Click += new System.EventHandler(this.tsicoTOU_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(6, 39);
            // 
            // tsicoRTC
            // 
            this.tsicoRTC.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsicoRTC.Image = ((System.Drawing.Image)(resources.GetObject("tsicoRTC.Image")));
            this.tsicoRTC.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsicoRTC.Name = "tsicoRTC";
            this.tsicoRTC.Size = new System.Drawing.Size(34, 34);
            this.tsicoRTC.ToolTipText = "Meter RTC";
            this.tsicoRTC.Click += new System.EventHandler(this.tsicoRTC_Click);
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(6, 39);
            // 
            // tsFWUpload
            // 
            this.tsFWUpload.Image = ((System.Drawing.Image)(resources.GetObject("tsFWUpload.Image")));
            this.tsFWUpload.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsFWUpload.Name = "tsFWUpload";
            this.tsFWUpload.Size = new System.Drawing.Size(34, 34);
            this.tsFWUpload.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsFWUpload.ToolTipText = "Firmware Upgrade OTA";
            this.tsFWUpload.Click += new System.EventHandler(this.tsFWUpload_Click);
            // 
            // toolStripSeparator9
            // 
            this.toolStripSeparator9.Name = "toolStripSeparator9";
            this.toolStripSeparator9.Size = new System.Drawing.Size(6, 39);
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton2.Image")));
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(34, 34);
            this.toolStripButton2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolStripButton2.ToolTipText = "Disconnect Control";
            this.toolStripButton2.Click += new System.EventHandler(this.toolStripButton2_Click);
            // 
            // toolStripSeparator10
            // 
            this.toolStripSeparator10.Name = "toolStripSeparator10";
            this.toolStripSeparator10.Size = new System.Drawing.Size(6, 39);
            // 
            // sct_Association
            // 
            this.sct_Association.Image = ((System.Drawing.Image)(resources.GetObject("sct_Association.Image")));
            this.sct_Association.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.sct_Association.Name = "sct_Association";
            this.sct_Association.Size = new System.Drawing.Size(34, 34);
            this.sct_Association.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.sct_Association.ToolTipText = "DLMS Channel Association";
            this.sct_Association.Click += new System.EventHandler(this.sct_Association_Click);
            // 
            // toolStripSeparator11
            // 
            this.toolStripSeparator11.Name = "toolStripSeparator11";
            this.toolStripSeparator11.Size = new System.Drawing.Size(6, 39);
            // 
            // sct_PortSettings
            // 
            this.sct_PortSettings.Image = ((System.Drawing.Image)(resources.GetObject("sct_PortSettings.Image")));
            this.sct_PortSettings.ImageTransparentColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.sct_PortSettings.Name = "sct_PortSettings";
            this.sct_PortSettings.Size = new System.Drawing.Size(34, 34);
            this.sct_PortSettings.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.sct_PortSettings.ToolTipText = "COM Port Setting";
            this.sct_PortSettings.Click += new System.EventHandler(this.sct_PortSettings_Click);
            // 
            // toolStripSeparator12
            // 
            this.toolStripSeparator12.Name = "toolStripSeparator12";
            this.toolStripSeparator12.Size = new System.Drawing.Size(6, 39);
            // 
            // sct_Close
            // 
            this.sct_Close.Image = global::APP_3Phase.Properties.Resources.Closeico;
            this.sct_Close.Name = "sct_Close";
            this.sct_Close.Size = new System.Drawing.Size(30, 34);
            this.sct_Close.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.sct_Close.ToolTipText = "Exit From Application";
            this.sct_Close.Click += new System.EventHandler(this.sct_Close_Click);
            // 
            // MainMenu_Readouts
            // 
            this.MainMenu_Readouts.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsm_readAll,
            this.tsm_InstantReadout,
            this.tsm_BillingReadout,
            this.tsm_TamperDataReadout,
            this.tsm_LoadSurveyDataReadout,
            this.tsm_DailySurveyDataReadout,
            this.nameplateDataReadoutToolStripMenuItem,
            this.tsm_LoadSwichReadout,
            this.captureObjectsToolStripMenuItem,
            this.tsm_neutralCurrent,
            this.accuracyCheckToolStripMenuItem,
            this.HRProfiletoolStripMenuItem,
            this.structureReadoutToolStripMenuItem,
            this.tsm_readout_phasorReadout,
            this.pCBAStatusToolStripMenuItem});
            this.MainMenu_Readouts.Name = "MainMenu_Readouts";
            this.MainMenu_Readouts.Size = new System.Drawing.Size(102, 29);
            this.MainMenu_Readouts.Text = "&Readouts";
            // 
            // tsm_readAll
            // 
            this.tsm_readAll.Name = "tsm_readAll";
            this.tsm_readAll.Size = new System.Drawing.Size(380, 34);
            this.tsm_readAll.Text = "All Profile Readout";
            this.tsm_readAll.Click += new System.EventHandler(this.tsm_readAll_Click);
            // 
            // tsm_InstantReadout
            // 
            this.tsm_InstantReadout.Name = "tsm_InstantReadout";
            this.tsm_InstantReadout.Size = new System.Drawing.Size(380, 34);
            this.tsm_InstantReadout.Text = "&Instantaneous Profile Readout";
            this.tsm_InstantReadout.Click += new System.EventHandler(this.tsm_InstantReadout_Click);
            // 
            // tsm_BillingReadout
            // 
            this.tsm_BillingReadout.Name = "tsm_BillingReadout";
            this.tsm_BillingReadout.Size = new System.Drawing.Size(380, 34);
            this.tsm_BillingReadout.Text = "&Billing Profile Readout";
            this.tsm_BillingReadout.Click += new System.EventHandler(this.tsm_BillingReadout_Click);
            // 
            // tsm_TamperDataReadout
            // 
            this.tsm_TamperDataReadout.Name = "tsm_TamperDataReadout";
            this.tsm_TamperDataReadout.Size = new System.Drawing.Size(380, 34);
            this.tsm_TamperDataReadout.Text = "&Tamper Profile Readout";
            this.tsm_TamperDataReadout.Click += new System.EventHandler(this.tsm_TamperDataReadout_Click);
            // 
            // tsm_LoadSurveyDataReadout
            // 
            this.tsm_LoadSurveyDataReadout.Name = "tsm_LoadSurveyDataReadout";
            this.tsm_LoadSurveyDataReadout.Size = new System.Drawing.Size(380, 34);
            this.tsm_LoadSurveyDataReadout.Text = "&Load Profile Readout";
            this.tsm_LoadSurveyDataReadout.Click += new System.EventHandler(this.tsm_LoadSurveyDataReadout_Click);
            // 
            // tsm_DailySurveyDataReadout
            // 
            this.tsm_DailySurveyDataReadout.Name = "tsm_DailySurveyDataReadout";
            this.tsm_DailySurveyDataReadout.Size = new System.Drawing.Size(380, 34);
            this.tsm_DailySurveyDataReadout.Text = "Daily Profile Readout";
            this.tsm_DailySurveyDataReadout.Click += new System.EventHandler(this.DailyLogProfileToolStripMenuItem_Click);
            // 
            // nameplateDataReadoutToolStripMenuItem
            // 
            this.nameplateDataReadoutToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.namePlateReadoToolStripMenuItem,
            this.genericNamePlateProfileToolStripMenuItem});
            this.nameplateDataReadoutToolStripMenuItem.Name = "nameplateDataReadoutToolStripMenuItem";
            this.nameplateDataReadoutToolStripMenuItem.Size = new System.Drawing.Size(380, 34);
            this.nameplateDataReadoutToolStripMenuItem.Text = "&Name Plate Readout";
            // 
            // namePlateReadoToolStripMenuItem
            // 
            this.namePlateReadoToolStripMenuItem.Name = "namePlateReadoToolStripMenuItem";
            this.namePlateReadoToolStripMenuItem.Size = new System.Drawing.Size(322, 34);
            this.namePlateReadoToolStripMenuItem.Text = "Name Plate Data";
            this.namePlateReadoToolStripMenuItem.Click += new System.EventHandler(this.namePlateReadoToolStripMenuItem_Click);
            // 
            // genericNamePlateProfileToolStripMenuItem
            // 
            this.genericNamePlateProfileToolStripMenuItem.Name = "genericNamePlateProfileToolStripMenuItem";
            this.genericNamePlateProfileToolStripMenuItem.Size = new System.Drawing.Size(322, 34);
            this.genericNamePlateProfileToolStripMenuItem.Text = "Generic Name Plate Profile";
            this.genericNamePlateProfileToolStripMenuItem.Click += new System.EventHandler(this.genericNamePlateProfileToolStripMenuItem_Click);
            // 
            // tsm_LoadSwichReadout
            // 
            this.tsm_LoadSwichReadout.Name = "tsm_LoadSwichReadout";
            this.tsm_LoadSwichReadout.Size = new System.Drawing.Size(380, 34);
            this.tsm_LoadSwichReadout.Text = "Load Switch Profile Readout";
            this.tsm_LoadSwichReadout.Click += new System.EventHandler(this.scalarUnitsToolStripMenuItem_Click);
            // 
            // captureObjectsToolStripMenuItem
            // 
            this.captureObjectsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsm_captureReadoutObject,
            this.tsm_readScalarUnit});
            this.captureObjectsToolStripMenuItem.Name = "captureObjectsToolStripMenuItem";
            this.captureObjectsToolStripMenuItem.Size = new System.Drawing.Size(380, 34);
            this.captureObjectsToolStripMenuItem.Text = "Object List && Scalar Unit Readout ";
            this.captureObjectsToolStripMenuItem.Click += new System.EventHandler(this.captureObjectsToolStripMenuItem_Click);
            // 
            // tsm_captureReadoutObject
            // 
            this.tsm_captureReadoutObject.Name = "tsm_captureReadoutObject";
            this.tsm_captureReadoutObject.Size = new System.Drawing.Size(309, 34);
            this.tsm_captureReadoutObject.Text = "Capture Readout objects";
            this.tsm_captureReadoutObject.Click += new System.EventHandler(this.tsm_captureReadoutObject_Click);
            // 
            // tsm_readScalarUnit
            // 
            this.tsm_readScalarUnit.Name = "tsm_readScalarUnit";
            this.tsm_readScalarUnit.Size = new System.Drawing.Size(309, 34);
            this.tsm_readScalarUnit.Text = "Read Scalar && Units";
            this.tsm_readScalarUnit.Click += new System.EventHandler(this.tsm_readScalarUnit_Click);
            // 
            // tsm_neutralCurrent
            // 
            this.tsm_neutralCurrent.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ts_neutralCurrentRead,
            this.ts_BuildVersionRead,
            this.disconnectControlStatusToolStripMenuItem,
            this.readMeterRTCToolStripMenuItem,
            this.periodicPushToolStripMenuItem,
            this.eventPushToolStripMenuItem});
            this.tsm_neutralCurrent.Name = "tsm_neutralCurrent";
            this.tsm_neutralCurrent.Size = new System.Drawing.Size(380, 34);
            this.tsm_neutralCurrent.Text = "Miscellaneous Readouts";
            this.tsm_neutralCurrent.Click += new System.EventHandler(this.tsm_neutralCurrent_Click);
            // 
            // ts_neutralCurrentRead
            // 
            this.ts_neutralCurrentRead.Name = "ts_neutralCurrentRead";
            this.ts_neutralCurrentRead.Size = new System.Drawing.Size(318, 34);
            this.ts_neutralCurrentRead.Text = "Neutral Current";
            this.ts_neutralCurrentRead.Click += new System.EventHandler(this.ts_neutralCurrentRead_Click);
            // 
            // ts_BuildVersionRead
            // 
            this.ts_BuildVersionRead.Name = "ts_BuildVersionRead";
            this.ts_BuildVersionRead.Size = new System.Drawing.Size(318, 34);
            this.ts_BuildVersionRead.Text = "Build Version";
            this.ts_BuildVersionRead.Click += new System.EventHandler(this.ts_BuildVersionRead_Click);
            // 
            // disconnectControlStatusToolStripMenuItem
            // 
            this.disconnectControlStatusToolStripMenuItem.Name = "disconnectControlStatusToolStripMenuItem";
            this.disconnectControlStatusToolStripMenuItem.Size = new System.Drawing.Size(318, 34);
            this.disconnectControlStatusToolStripMenuItem.Text = "Disconnect Control Status";
            this.disconnectControlStatusToolStripMenuItem.Click += new System.EventHandler(this.disconnectControlStatusToolStripMenuItem_Click);
            // 
            // readMeterRTCToolStripMenuItem
            // 
            this.readMeterRTCToolStripMenuItem.Name = "readMeterRTCToolStripMenuItem";
            this.readMeterRTCToolStripMenuItem.Size = new System.Drawing.Size(318, 34);
            this.readMeterRTCToolStripMenuItem.Text = "Read Meter RTC";
            this.readMeterRTCToolStripMenuItem.Click += new System.EventHandler(this.readMeterRTCToolStripMenuItem_Click);
            // 
            // periodicPushToolStripMenuItem
            // 
            this.periodicPushToolStripMenuItem.Name = "periodicPushToolStripMenuItem";
            this.periodicPushToolStripMenuItem.Size = new System.Drawing.Size(318, 34);
            this.periodicPushToolStripMenuItem.Text = "Periodic Push Profile";
            this.periodicPushToolStripMenuItem.Click += new System.EventHandler(this.periodicPushToolStripMenuItem_Click);
            // 
            // eventPushToolStripMenuItem
            // 
            this.eventPushToolStripMenuItem.Name = "eventPushToolStripMenuItem";
            this.eventPushToolStripMenuItem.Size = new System.Drawing.Size(318, 34);
            this.eventPushToolStripMenuItem.Text = "Event Push Profile";
            this.eventPushToolStripMenuItem.Click += new System.EventHandler(this.eventPushToolStripMenuItem_Click);
            // 
            // accuracyCheckToolStripMenuItem
            // 
            this.accuracyCheckToolStripMenuItem.Name = "accuracyCheckToolStripMenuItem";
            this.accuracyCheckToolStripMenuItem.Size = new System.Drawing.Size(380, 34);
            this.accuracyCheckToolStripMenuItem.Text = "Accuracy Check";
            this.accuracyCheckToolStripMenuItem.Click += new System.EventHandler(this.accuracyCheckToolStripMenuItem_Click);
            // 
            // HRProfiletoolStripMenuItem
            // 
            this.HRProfiletoolStripMenuItem.Name = "HRProfiletoolStripMenuItem";
            this.HRProfiletoolStripMenuItem.Size = new System.Drawing.Size(380, 34);
            this.HRProfiletoolStripMenuItem.Text = "HR Profile Readout";
            this.HRProfiletoolStripMenuItem.Click += new System.EventHandler(this.HRProfiletoolStripMenuItem_Click);
            // 
            // structureReadoutToolStripMenuItem
            // 
            this.structureReadoutToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsm_Instant_C_DataReadout,
            this.tsm_Rd_tamperEventCodeReadout,
            this.profileGenericDataReadoutToolStripMenuItem,
            this.displayAdHocReadoutsToolStripMenuItem,
            this.compartmentWiseTamperCountsToolStripMenuItem});
            this.structureReadoutToolStripMenuItem.Name = "structureReadoutToolStripMenuItem";
            this.structureReadoutToolStripMenuItem.Size = new System.Drawing.Size(380, 34);
            this.structureReadoutToolStripMenuItem.Text = "Ad-Hoc Readouts";
            // 
            // tsm_Instant_C_DataReadout
            // 
            this.tsm_Instant_C_DataReadout.Name = "tsm_Instant_C_DataReadout";
            this.tsm_Instant_C_DataReadout.Size = new System.Drawing.Size(397, 34);
            this.tsm_Instant_C_DataReadout.Text = "&Instantaneous Readout";
            this.tsm_Instant_C_DataReadout.Click += new System.EventHandler(this.tsm_Instant_C_DataReadout_Click);
            // 
            // tsm_Rd_tamperEventCodeReadout
            // 
            this.tsm_Rd_tamperEventCodeReadout.Name = "tsm_Rd_tamperEventCodeReadout";
            this.tsm_Rd_tamperEventCodeReadout.Size = new System.Drawing.Size(397, 34);
            this.tsm_Rd_tamperEventCodeReadout.Text = "Tamper Event Code Readout";
            this.tsm_Rd_tamperEventCodeReadout.Click += new System.EventHandler(this.tsm_Rd_tamperEventCodeReadout_Click);
            // 
            // profileGenericDataReadoutToolStripMenuItem
            // 
            this.profileGenericDataReadoutToolStripMenuItem.Name = "profileGenericDataReadoutToolStripMenuItem";
            this.profileGenericDataReadoutToolStripMenuItem.Size = new System.Drawing.Size(397, 34);
            this.profileGenericDataReadoutToolStripMenuItem.Text = "Profile Generic Data Readout";
            this.profileGenericDataReadoutToolStripMenuItem.Click += new System.EventHandler(this.profileGenericDataReadoutToolStripMenuItem_Click);
            // 
            // displayAdHocReadoutsToolStripMenuItem
            // 
            this.displayAdHocReadoutsToolStripMenuItem.Name = "displayAdHocReadoutsToolStripMenuItem";
            this.displayAdHocReadoutsToolStripMenuItem.Size = new System.Drawing.Size(397, 34);
            this.displayAdHocReadoutsToolStripMenuItem.Text = "Display Parameters Readouts";
            this.displayAdHocReadoutsToolStripMenuItem.Click += new System.EventHandler(this.displayAdHocReadoutsToolStripMenuItem_Click);
            // 
            // compartmentWiseTamperCountsToolStripMenuItem
            // 
            this.compartmentWiseTamperCountsToolStripMenuItem.Name = "compartmentWiseTamperCountsToolStripMenuItem";
            this.compartmentWiseTamperCountsToolStripMenuItem.Size = new System.Drawing.Size(397, 34);
            this.compartmentWiseTamperCountsToolStripMenuItem.Text = "Compartment Wise Tamper Counts ";
            this.compartmentWiseTamperCountsToolStripMenuItem.Click += new System.EventHandler(this.compartmentWiseTamperCountsToolStripMenuItem_Click);
            // 
            // tsm_readout_phasorReadout
            // 
            this.tsm_readout_phasorReadout.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.phasorDiagramToolStripMenuItem,
            this.phasorProfileToolStripMenuItem});
            this.tsm_readout_phasorReadout.Name = "tsm_readout_phasorReadout";
            this.tsm_readout_phasorReadout.Size = new System.Drawing.Size(380, 34);
            this.tsm_readout_phasorReadout.Text = "Phasor Readout";
            this.tsm_readout_phasorReadout.Click += new System.EventHandler(this.tsm_readout_phasorReadout_Click);
            // 
            // phasorDiagramToolStripMenuItem
            // 
            this.phasorDiagramToolStripMenuItem.Name = "phasorDiagramToolStripMenuItem";
            this.phasorDiagramToolStripMenuItem.Size = new System.Drawing.Size(241, 34);
            this.phasorDiagramToolStripMenuItem.Text = "Phasor Diagram";
            this.phasorDiagramToolStripMenuItem.Click += new System.EventHandler(this.phasorDiagramToolStripMenuItem_Click);
            // 
            // phasorProfileToolStripMenuItem
            // 
            this.phasorProfileToolStripMenuItem.Name = "phasorProfileToolStripMenuItem";
            this.phasorProfileToolStripMenuItem.Size = new System.Drawing.Size(241, 34);
            this.phasorProfileToolStripMenuItem.Text = "Phasor Profile";
            this.phasorProfileToolStripMenuItem.Click += new System.EventHandler(this.phasorProfileToolStripMenuItem_Click);
            // 
            // pCBAStatusToolStripMenuItem
            // 
            this.pCBAStatusToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ts_PCBAStatus,
            this.TS_anomalyStatus});
            this.pCBAStatusToolStripMenuItem.Name = "pCBAStatusToolStripMenuItem";
            this.pCBAStatusToolStripMenuItem.Size = new System.Drawing.Size(380, 34);
            this.pCBAStatusToolStripMenuItem.Text = "Flag Status";
            this.pCBAStatusToolStripMenuItem.Click += new System.EventHandler(this.pCBAStatusToolStripMenuItem_Click);
            // 
            // ts_PCBAStatus
            // 
            this.ts_PCBAStatus.Name = "ts_PCBAStatus";
            this.ts_PCBAStatus.Size = new System.Drawing.Size(238, 34);
            this.ts_PCBAStatus.Text = "PCBA Status";
            this.ts_PCBAStatus.Click += new System.EventHandler(this.ts_PCBAStatus_Click);
            // 
            // TS_anomalyStatus
            // 
            this.TS_anomalyStatus.Name = "TS_anomalyStatus";
            this.TS_anomalyStatus.Size = new System.Drawing.Size(238, 34);
            this.TS_anomalyStatus.Text = "Anomaly Status";
            this.TS_anomalyStatus.Click += new System.EventHandler(this.TS_anomalyStatus_Click);
            // 
            // MainMenu_Programming
            // 
            this.MainMenu_Programming.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsm_Prog_Configuration,
            this.tsm_Prog_TOUConfiguration,
            this.tsm_Prog_MeterRTC,
            this.tsm_Prog_meterCalibration,
            this.tsm_Prog_MeterSerialNumber,
            this.tsm_Prog_MeterPassword,
            this.cPPToolStripMenuItem,
            this.tsm_prog_meterResets,
            this.tsm_Prog_MeterLock,
            this.manufacturingDataToolStripMenuItem,
            this.fieldProgrammabilityToolStripMenuItem,
            this.referenceVoltageToolStripMenuItem,
            this.setBaudRateToolStripMenuItem});
            this.MainMenu_Programming.Name = "MainMenu_Programming";
            this.MainMenu_Programming.Size = new System.Drawing.Size(138, 29);
            this.MainMenu_Programming.Text = "&Programming";
            // 
            // tsm_Prog_Configuration
            // 
            this.tsm_Prog_Configuration.Name = "tsm_Prog_Configuration";
            this.tsm_Prog_Configuration.Size = new System.Drawing.Size(287, 34);
            this.tsm_Prog_Configuration.Text = "Meter Configuration";
            this.tsm_Prog_Configuration.Click += new System.EventHandler(this.tsm_Prog_Configuration_Click);
            // 
            // tsm_Prog_TOUConfiguration
            // 
            this.tsm_Prog_TOUConfiguration.Name = "tsm_Prog_TOUConfiguration";
            this.tsm_Prog_TOUConfiguration.Size = new System.Drawing.Size(287, 34);
            this.tsm_Prog_TOUConfiguration.Text = "TOU Configuration";
            this.tsm_Prog_TOUConfiguration.Click += new System.EventHandler(this.tsm_Prog_TOUConfiguration_Click);
            // 
            // tsm_Prog_MeterRTC
            // 
            this.tsm_Prog_MeterRTC.Name = "tsm_Prog_MeterRTC";
            this.tsm_Prog_MeterRTC.Size = new System.Drawing.Size(287, 34);
            this.tsm_Prog_MeterRTC.Text = "Meter RTC";
            this.tsm_Prog_MeterRTC.Click += new System.EventHandler(this.tsm_Prog_MeterRTC_Click);
            // 
            // tsm_Prog_meterCalibration
            // 
            this.tsm_Prog_meterCalibration.Name = "tsm_Prog_meterCalibration";
            this.tsm_Prog_meterCalibration.Size = new System.Drawing.Size(287, 34);
            this.tsm_Prog_meterCalibration.Text = "Meter Calibration";
            this.tsm_Prog_meterCalibration.Click += new System.EventHandler(this.tsm_Prog_meterCalibration_Click);
            // 
            // tsm_Prog_MeterSerialNumber
            // 
            this.tsm_Prog_MeterSerialNumber.Name = "tsm_Prog_MeterSerialNumber";
            this.tsm_Prog_MeterSerialNumber.Size = new System.Drawing.Size(287, 34);
            this.tsm_Prog_MeterSerialNumber.Text = "Serial Number";
            this.tsm_Prog_MeterSerialNumber.Click += new System.EventHandler(this.tsm_Prog_MeterSerialNumber_Click);
            // 
            // tsm_Prog_MeterPassword
            // 
            this.tsm_Prog_MeterPassword.Name = "tsm_Prog_MeterPassword";
            this.tsm_Prog_MeterPassword.Size = new System.Drawing.Size(287, 34);
            this.tsm_Prog_MeterPassword.Text = "Meter Password";
            this.tsm_Prog_MeterPassword.Click += new System.EventHandler(this.tsm_Prog_MeterPassword_Click);
            // 
            // cPPToolStripMenuItem
            // 
            this.cPPToolStripMenuItem.Name = "cPPToolStripMenuItem";
            this.cPPToolStripMenuItem.Size = new System.Drawing.Size(287, 34);
            this.cPPToolStripMenuItem.Text = "Payment Mode";
            this.cPPToolStripMenuItem.Click += new System.EventHandler(this.cPPToolStripMenuItem_Click);
            // 
            // tsm_prog_meterResets
            // 
            this.tsm_prog_meterResets.Name = "tsm_prog_meterResets";
            this.tsm_prog_meterResets.Size = new System.Drawing.Size(287, 34);
            this.tsm_prog_meterResets.Text = "Meter Resets";
            this.tsm_prog_meterResets.Click += new System.EventHandler(this.tsm_prog_meterResets_Click);
            // 
            // tsm_Prog_MeterLock
            // 
            this.tsm_Prog_MeterLock.Name = "tsm_Prog_MeterLock";
            this.tsm_Prog_MeterLock.Size = new System.Drawing.Size(287, 34);
            this.tsm_Prog_MeterLock.Text = "Meter Software Locks";
            this.tsm_Prog_MeterLock.Click += new System.EventHandler(this.tsm_Prog_MeterLock_Click);
            // 
            // manufacturingDataToolStripMenuItem
            // 
            this.manufacturingDataToolStripMenuItem.Name = "manufacturingDataToolStripMenuItem";
            this.manufacturingDataToolStripMenuItem.Size = new System.Drawing.Size(287, 34);
            this.manufacturingDataToolStripMenuItem.Text = "Manufacturing Data";
            this.manufacturingDataToolStripMenuItem.Click += new System.EventHandler(this.manufacturingDataToolStripMenuItem_Click);
            // 
            // fieldProgrammabilityToolStripMenuItem
            // 
            this.fieldProgrammabilityToolStripMenuItem.Name = "fieldProgrammabilityToolStripMenuItem";
            this.fieldProgrammabilityToolStripMenuItem.Size = new System.Drawing.Size(287, 34);
            this.fieldProgrammabilityToolStripMenuItem.Text = "Misc Programmability";
            this.fieldProgrammabilityToolStripMenuItem.Click += new System.EventHandler(this.fieldProgrammabilityToolStripMenuItem_Click);
            // 
            // referenceVoltageToolStripMenuItem
            // 
            this.referenceVoltageToolStripMenuItem.Name = "referenceVoltageToolStripMenuItem";
            this.referenceVoltageToolStripMenuItem.Size = new System.Drawing.Size(287, 34);
            this.referenceVoltageToolStripMenuItem.Text = "CT/PT Ratio";
            this.referenceVoltageToolStripMenuItem.Click += new System.EventHandler(this.referenceVoltageToolStripMenuItem_Click);
            // 
            // setBaudRateToolStripMenuItem
            // 
            this.setBaudRateToolStripMenuItem.Name = "setBaudRateToolStripMenuItem";
            this.setBaudRateToolStripMenuItem.Size = new System.Drawing.Size(287, 34);
            this.setBaudRateToolStripMenuItem.Text = "Set Baud Rate";
            this.setBaudRateToolStripMenuItem.Click += new System.EventHandler(this.tsm_Prog_BaudRate_Click);
            // 
            // MainMenu_DataDebug
            // 
            this.MainMenu_DataDebug.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.manualDataReadWriteToolStripMenuItem,
            this.meterRTCForcingToolStripMenuItem,
            this.productionTravellerToolStripMenuItem,
            this.readMeterSignatureInfoToolStripMenuItem});
            this.MainMenu_DataDebug.Name = "MainMenu_DataDebug";
            this.MainMenu_DataDebug.Size = new System.Drawing.Size(149, 29);
            this.MainMenu_DataDebug.Text = "Data Debuging";
            // 
            // manualDataReadWriteToolStripMenuItem
            // 
            this.manualDataReadWriteToolStripMenuItem.Name = "manualDataReadWriteToolStripMenuItem";
            this.manualDataReadWriteToolStripMenuItem.Size = new System.Drawing.Size(321, 34);
            this.manualDataReadWriteToolStripMenuItem.Text = "Manual Data Read-Write";
            this.manualDataReadWriteToolStripMenuItem.Click += new System.EventHandler(this.manualDataReadWriteToolStripMenuItem_Click);
            // 
            // meterRTCForcingToolStripMenuItem
            // 
            this.meterRTCForcingToolStripMenuItem.Name = "meterRTCForcingToolStripMenuItem";
            this.meterRTCForcingToolStripMenuItem.Size = new System.Drawing.Size(321, 34);
            this.meterRTCForcingToolStripMenuItem.Text = "Meter RTC Forcing";
            this.meterRTCForcingToolStripMenuItem.Click += new System.EventHandler(this.meterRTCForcingToolStripMenuItem_Click);
            // 
            // productionTravellerToolStripMenuItem
            // 
            this.productionTravellerToolStripMenuItem.Name = "productionTravellerToolStripMenuItem";
            this.productionTravellerToolStripMenuItem.Size = new System.Drawing.Size(321, 34);
            this.productionTravellerToolStripMenuItem.Text = "ProductionTraveller";
            this.productionTravellerToolStripMenuItem.Click += new System.EventHandler(this.productionTravellerToolStripMenuItem_Click);
            // 
            // readMeterSignatureInfoToolStripMenuItem
            // 
            this.readMeterSignatureInfoToolStripMenuItem.Name = "readMeterSignatureInfoToolStripMenuItem";
            this.readMeterSignatureInfoToolStripMenuItem.Size = new System.Drawing.Size(321, 34);
            this.readMeterSignatureInfoToolStripMenuItem.Text = "Read Meter Signature Info";
            this.readMeterSignatureInfoToolStripMenuItem.Click += new System.EventHandler(this.readMeterSignatureInfoToolStripMenuItem_Click);
            // 
            // MainMenu_Actions
            // 
            this.MainMenu_Actions.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fWUpgradeOTAToolStripMenuItem,
            this.tsm_Action_disconnectControl,
            this.billingResetToolStripMenuItem});
            this.MainMenu_Actions.Name = "MainMenu_Actions";
            this.MainMenu_Actions.Size = new System.Drawing.Size(87, 29);
            this.MainMenu_Actions.Text = "Actions";
            // 
            // fWUpgradeOTAToolStripMenuItem
            // 
            this.fWUpgradeOTAToolStripMenuItem.Name = "fWUpgradeOTAToolStripMenuItem";
            this.fWUpgradeOTAToolStripMenuItem.Size = new System.Drawing.Size(265, 34);
            this.fWUpgradeOTAToolStripMenuItem.Text = "FW Upgrade- OTA";
            this.fWUpgradeOTAToolStripMenuItem.Click += new System.EventHandler(this.fWUpgradeOTAToolStripMenuItem_Click);
            // 
            // tsm_Action_disconnectControl
            // 
            this.tsm_Action_disconnectControl.Name = "tsm_Action_disconnectControl";
            this.tsm_Action_disconnectControl.Size = new System.Drawing.Size(265, 34);
            this.tsm_Action_disconnectControl.Text = "Disconnect Control";
            this.tsm_Action_disconnectControl.Click += new System.EventHandler(this.tsm_Action_disconnectControl_Click);
            // 
            // billingResetToolStripMenuItem
            // 
            this.billingResetToolStripMenuItem.Name = "billingResetToolStripMenuItem";
            this.billingResetToolStripMenuItem.Size = new System.Drawing.Size(265, 34);
            this.billingResetToolStripMenuItem.Text = "Billing Reset";
            this.billingResetToolStripMenuItem.Click += new System.EventHandler(this.billingResetToolStripMenuItem_Click);
            // 
            // MainMenu_Settings
            // 
            this.MainMenu_Settings.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsm_Settings_serialPort,
            this.tsm_Settings_dLMSAssociation,
            this.tsm_Settings_UserMgt,
            this.tsm_Settings_getProductKey});
            this.MainMenu_Settings.Name = "MainMenu_Settings";
            this.MainMenu_Settings.Size = new System.Drawing.Size(92, 29);
            this.MainMenu_Settings.Text = "&Settings";
            // 
            // tsm_Settings_serialPort
            // 
            this.tsm_Settings_serialPort.Name = "tsm_Settings_serialPort";
            this.tsm_Settings_serialPort.Size = new System.Drawing.Size(377, 34);
            this.tsm_Settings_serialPort.Text = "System Settings";
            this.tsm_Settings_serialPort.Click += new System.EventHandler(this.serialPortSettingsToolStripMenuItem_Click);
            // 
            // tsm_Settings_dLMSAssociation
            // 
            this.tsm_Settings_dLMSAssociation.Name = "tsm_Settings_dLMSAssociation";
            this.tsm_Settings_dLMSAssociation.Size = new System.Drawing.Size(377, 34);
            this.tsm_Settings_dLMSAssociation.Text = "Communication Channel Settings";
            this.tsm_Settings_dLMSAssociation.Click += new System.EventHandler(this.dLMSAssociationChannelToolStripMenuItem_Click);
            // 
            // tsm_Settings_UserMgt
            // 
            this.tsm_Settings_UserMgt.Name = "tsm_Settings_UserMgt";
            this.tsm_Settings_UserMgt.Size = new System.Drawing.Size(377, 34);
            this.tsm_Settings_UserMgt.Text = "User Managements";
            this.tsm_Settings_UserMgt.Visible = false;
            // 
            // tsm_Settings_getProductKey
            // 
            this.tsm_Settings_getProductKey.Name = "tsm_Settings_getProductKey";
            this.tsm_Settings_getProductKey.Size = new System.Drawing.Size(377, 34);
            this.tsm_Settings_getProductKey.Text = "Get Product Key";
            this.tsm_Settings_getProductKey.Click += new System.EventHandler(this.tsm_Settings_getProductKey_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.meterCalibrationToolStripMenuItem,
            this.meterCalibrationPhase2ToolStripMenuItem});
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(113, 29);
            this.exitToolStripMenuItem.Text = "C&alibration";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // meterCalibrationToolStripMenuItem
            // 
            this.meterCalibrationToolStripMenuItem.Name = "meterCalibrationToolStripMenuItem";
            this.meterCalibrationToolStripMenuItem.Size = new System.Drawing.Size(311, 34);
            this.meterCalibrationToolStripMenuItem.Text = "Meter Calibration";
            this.meterCalibrationToolStripMenuItem.Click += new System.EventHandler(this.meterCalibrationToolStripMenuItem_Click);
            // 
            // meterCalibrationPhase2ToolStripMenuItem
            // 
            this.meterCalibrationPhase2ToolStripMenuItem.Name = "meterCalibrationPhase2ToolStripMenuItem";
            this.meterCalibrationPhase2ToolStripMenuItem.Size = new System.Drawing.Size(311, 34);
            this.meterCalibrationPhase2ToolStripMenuItem.Text = "Meter Calibration Phase2";
            this.meterCalibrationPhase2ToolStripMenuItem.Click += new System.EventHandler(this.meterCalibrationPhase2ToolStripMenuItem_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MainMenu_File,
            this.MainMenu_Readouts,
            this.MainMenu_Programming,
            this.tsm_IrDA,
            this.MainMenu_DataDebug,
            this.MainMenu_Actions,
            this.MainMenu_Settings,
            this.helpToolStripMenuItem,
            this.exitToolStripMenuItem,
            this.meterSerialNoToolStripMenuItem,
            this.exitToolStripMenuItem1});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 3, 0, 3);
            this.menuStrip1.Size = new System.Drawing.Size(1922, 35);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // MainMenu_File
            // 
            this.MainMenu_File.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsm_File_New,
            this.tsm_File_Open,
            this.tsm_File_Export,
            this.tsm_File_Import,
            this.tsm_File_uploadReadoutFile,
            this.scheduleFileToolStripMenuItem,
            this.compareCSVFileToolStripMenuItem,
            this.writeCSVToolStripMenuItem,
            this.tsm_File_Exit});
            this.MainMenu_File.Name = "MainMenu_File";
            this.MainMenu_File.Size = new System.Drawing.Size(54, 29);
            this.MainMenu_File.Text = "&File";
            // 
            // tsm_File_New
            // 
            this.tsm_File_New.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.configurationFileToolStripMenuItem1,
            this.tsm_NewTouFile});
            this.tsm_File_New.Name = "tsm_File_New";
            this.tsm_File_New.Size = new System.Drawing.Size(274, 34);
            this.tsm_File_New.Text = "New";
            // 
            // configurationFileToolStripMenuItem1
            // 
            this.configurationFileToolStripMenuItem1.Name = "configurationFileToolStripMenuItem1";
            this.configurationFileToolStripMenuItem1.Size = new System.Drawing.Size(293, 34);
            this.configurationFileToolStripMenuItem1.Text = "Configuration File";
            this.configurationFileToolStripMenuItem1.Click += new System.EventHandler(this.configurationFileToolStripMenuItem1_Click);
            // 
            // tsm_NewTouFile
            // 
            this.tsm_NewTouFile.Name = "tsm_NewTouFile";
            this.tsm_NewTouFile.Size = new System.Drawing.Size(293, 34);
            this.tsm_NewTouFile.Text = "TOU Configuration File";
            this.tsm_NewTouFile.Click += new System.EventHandler(this.tsm_NewTouFile_Click);
            // 
            // tsm_File_Open
            // 
            this.tsm_File_Open.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsm_openconfigurationFile,
            this.tsm_openTOUFile});
            this.tsm_File_Open.Name = "tsm_File_Open";
            this.tsm_File_Open.Size = new System.Drawing.Size(274, 34);
            this.tsm_File_Open.Text = "Open";
            // 
            // tsm_openconfigurationFile
            // 
            this.tsm_openconfigurationFile.Name = "tsm_openconfigurationFile";
            this.tsm_openconfigurationFile.Size = new System.Drawing.Size(293, 34);
            this.tsm_openconfigurationFile.Text = "Configuration File";
            this.tsm_openconfigurationFile.Click += new System.EventHandler(this.tsm_openconfigurationFile_Click);
            // 
            // tsm_openTOUFile
            // 
            this.tsm_openTOUFile.Name = "tsm_openTOUFile";
            this.tsm_openTOUFile.Size = new System.Drawing.Size(293, 34);
            this.tsm_openTOUFile.Text = "TOU Configuration File";
            this.tsm_openTOUFile.Click += new System.EventHandler(this.tsm_openTOUFile_Click);
            // 
            // tsm_File_Export
            // 
            this.tsm_File_Export.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exportCSVFilesToolStripMenuItem,
            this.exportXMLFilesToolStripMenuItem});
            this.tsm_File_Export.Name = "tsm_File_Export";
            this.tsm_File_Export.Size = new System.Drawing.Size(274, 34);
            this.tsm_File_Export.Text = "&Export Files";
            // 
            // exportCSVFilesToolStripMenuItem
            // 
            this.exportCSVFilesToolStripMenuItem.Name = "exportCSVFilesToolStripMenuItem";
            this.exportCSVFilesToolStripMenuItem.Size = new System.Drawing.Size(256, 34);
            this.exportCSVFilesToolStripMenuItem.Text = "Export *.CSV Files";
            this.exportCSVFilesToolStripMenuItem.Click += new System.EventHandler(this.exportCSVFilesToolStripMenuItem_Click);
            // 
            // exportXMLFilesToolStripMenuItem
            // 
            this.exportXMLFilesToolStripMenuItem.Name = "exportXMLFilesToolStripMenuItem";
            this.exportXMLFilesToolStripMenuItem.Size = new System.Drawing.Size(256, 34);
            this.exportXMLFilesToolStripMenuItem.Text = "Export *.XML Files";
            this.exportXMLFilesToolStripMenuItem.Click += new System.EventHandler(this.exportXMLFilesToolStripMenuItem_Click);
            // 
            // tsm_File_Import
            // 
            this.tsm_File_Import.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsm_ImportconfigutationFile});
            this.tsm_File_Import.Name = "tsm_File_Import";
            this.tsm_File_Import.Size = new System.Drawing.Size(274, 34);
            this.tsm_File_Import.Text = "&Import Files";
            // 
            // tsm_ImportconfigutationFile
            // 
            this.tsm_ImportconfigutationFile.Name = "tsm_ImportconfigutationFile";
            this.tsm_ImportconfigutationFile.Size = new System.Drawing.Size(257, 34);
            this.tsm_ImportconfigutationFile.Text = "Import *.CSV Files";
            this.tsm_ImportconfigutationFile.Click += new System.EventHandler(this.tsm_ImportconfigutationFile_Click);
            // 
            // tsm_File_uploadReadoutFile
            // 
            this.tsm_File_uploadReadoutFile.Name = "tsm_File_uploadReadoutFile";
            this.tsm_File_uploadReadoutFile.Size = new System.Drawing.Size(274, 34);
            this.tsm_File_uploadReadoutFile.Text = "Upload Readout File";
            this.tsm_File_uploadReadoutFile.Click += new System.EventHandler(this.tsm_File_uploadReadoutFile_Click);
            // 
            // scheduleFileToolStripMenuItem
            // 
            this.scheduleFileToolStripMenuItem.Name = "scheduleFileToolStripMenuItem";
            this.scheduleFileToolStripMenuItem.Size = new System.Drawing.Size(274, 34);
            this.scheduleFileToolStripMenuItem.Text = "Schedule File";
            this.scheduleFileToolStripMenuItem.Click += new System.EventHandler(this.scheduleFileToolStripMenuItem_Click);
            // 
            // compareCSVFileToolStripMenuItem
            // 
            this.compareCSVFileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.compareCSVFileToolStripMenuItem1,
            this.compareTOUFilesToolStripMenuItem,
            this.compareCFHFilesToolStripMenuItem,
            this.compareOtherFilesToolStripMenuItem});
            this.compareCSVFileToolStripMenuItem.Name = "compareCSVFileToolStripMenuItem";
            this.compareCSVFileToolStripMenuItem.Size = new System.Drawing.Size(274, 34);
            this.compareCSVFileToolStripMenuItem.Text = "Compare Files";
            // 
            // compareCSVFileToolStripMenuItem1
            // 
            this.compareCSVFileToolStripMenuItem1.Name = "compareCSVFileToolStripMenuItem1";
            this.compareCSVFileToolStripMenuItem1.Size = new System.Drawing.Size(277, 34);
            this.compareCSVFileToolStripMenuItem1.Text = "Compare *.CSV Files";
            this.compareCSVFileToolStripMenuItem1.Click += new System.EventHandler(this.compareCSVFileToolStripMenuItem1_Click);
            // 
            // compareTOUFilesToolStripMenuItem
            // 
            this.compareTOUFilesToolStripMenuItem.Name = "compareTOUFilesToolStripMenuItem";
            this.compareTOUFilesToolStripMenuItem.Size = new System.Drawing.Size(277, 34);
            this.compareTOUFilesToolStripMenuItem.Text = "Compare *.TOU Files";
            this.compareTOUFilesToolStripMenuItem.Click += new System.EventHandler(this.compareTOUFilesToolStripMenuItem_Click);
            // 
            // compareCFHFilesToolStripMenuItem
            // 
            this.compareCFHFilesToolStripMenuItem.Name = "compareCFHFilesToolStripMenuItem";
            this.compareCFHFilesToolStripMenuItem.Size = new System.Drawing.Size(277, 34);
            this.compareCFHFilesToolStripMenuItem.Text = "Compare *.CFH Files";
            this.compareCFHFilesToolStripMenuItem.Click += new System.EventHandler(this.compareCFHFilesToolStripMenuItem_Click);
            // 
            // compareOtherFilesToolStripMenuItem
            // 
            this.compareOtherFilesToolStripMenuItem.Name = "compareOtherFilesToolStripMenuItem";
            this.compareOtherFilesToolStripMenuItem.Size = new System.Drawing.Size(277, 34);
            this.compareOtherFilesToolStripMenuItem.Text = "Compare other Files";
            this.compareOtherFilesToolStripMenuItem.Click += new System.EventHandler(this.compareOtherFilesToolStripMenuItem_Click);
            // 
            // writeCSVToolStripMenuItem
            // 
            this.writeCSVToolStripMenuItem.Name = "writeCSVToolStripMenuItem";
            this.writeCSVToolStripMenuItem.Size = new System.Drawing.Size(274, 34);
            this.writeCSVToolStripMenuItem.Text = "Write *.CSV";
            this.writeCSVToolStripMenuItem.Click += new System.EventHandler(this.writeCSVToolStripMenuItem_Click);
            // 
            // tsm_File_Exit
            // 
            this.tsm_File_Exit.Name = "tsm_File_Exit";
            this.tsm_File_Exit.Size = new System.Drawing.Size(274, 34);
            this.tsm_File_Exit.Text = "E&xit";
            this.tsm_File_Exit.Click += new System.EventHandler(this.tsm_File_Exit_Click);
            // 
            // tsm_IrDA
            // 
            this.tsm_IrDA.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.readoutsToolStripMenuItem,
            this.programmingToolStripMenuItem});
            this.tsm_IrDA.Name = "tsm_IrDA";
            this.tsm_IrDA.Size = new System.Drawing.Size(64, 29);
            this.tsm_IrDA.Text = "IrDA";
            // 
            // readoutsToolStripMenuItem
            // 
            this.readoutsToolStripMenuItem.Name = "readoutsToolStripMenuItem";
            this.readoutsToolStripMenuItem.Size = new System.Drawing.Size(224, 34);
            this.readoutsToolStripMenuItem.Text = "Readouts";
            this.readoutsToolStripMenuItem.Click += new System.EventHandler(this.readoutsToolStripMenuItem_Click);
            // 
            // programmingToolStripMenuItem
            // 
            this.programmingToolStripMenuItem.Name = "programmingToolStripMenuItem";
            this.programmingToolStripMenuItem.Size = new System.Drawing.Size(224, 34);
            this.programmingToolStripMenuItem.Text = "Programming";
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem,
            this.contentsToolStripMenuItem,
            this.registerProductToolStripMenuItem1});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(65, 29);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(275, 34);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // contentsToolStripMenuItem
            // 
            this.contentsToolStripMenuItem.Name = "contentsToolStripMenuItem";
            this.contentsToolStripMenuItem.Size = new System.Drawing.Size(275, 34);
            this.contentsToolStripMenuItem.Text = "Contents";
            this.contentsToolStripMenuItem.Click += new System.EventHandler(this.contentsToolStripMenuItem_Click);
            // 
            // registerProductToolStripMenuItem1
            // 
            this.registerProductToolStripMenuItem1.Name = "registerProductToolStripMenuItem1";
            this.registerProductToolStripMenuItem1.Size = new System.Drawing.Size(275, 34);
            this.registerProductToolStripMenuItem1.Text = "Product Registration";
            this.registerProductToolStripMenuItem1.Click += new System.EventHandler(this.registerProductToolStripMenuItem1_Click);
            // 
            // meterSerialNoToolStripMenuItem
            // 
            this.meterSerialNoToolStripMenuItem.Name = "meterSerialNoToolStripMenuItem";
            this.meterSerialNoToolStripMenuItem.Size = new System.Drawing.Size(145, 29);
            this.meterSerialNoToolStripMenuItem.Text = "MeterSerial No";
            this.meterSerialNoToolStripMenuItem.Click += new System.EventHandler(this.meterSerialNoToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem1
            // 
            this.exitToolStripMenuItem1.Name = "exitToolStripMenuItem1";
            this.exitToolStripMenuItem1.Size = new System.Drawing.Size(55, 29);
            this.exitToolStripMenuItem1.Text = "Exit";
            this.exitToolStripMenuItem1.Click += new System.EventHandler(this.exitToolStripMenuItem1_Click);
            // 
            // lblVersionmsg
            // 
            this.lblVersionmsg.AutoSize = true;
            this.lblVersionmsg.BackColor = System.Drawing.Color.White;
            this.lblVersionmsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVersionmsg.Location = new System.Drawing.Point(1215, 952);
            this.lblVersionmsg.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVersionmsg.Name = "lblVersionmsg";
            this.lblVersionmsg.Size = new System.Drawing.Size(255, 33);
            this.lblVersionmsg.TabIndex = 19;
            this.lblVersionmsg.Text = "Meter Read Tool ";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.lblVersionmsg);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 74);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1922, 1064);
            this.panel1.TabIndex = 21;
            // 
            // DLMSMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1922, 1170);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.statusStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "DLMSMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Meter Read Tool V 0.01";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Activated += new System.EventHandler(this.DLMSMain_Activated);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.DLMSMain_FormClosed);
            this.Load += new System.EventHandler(this.DLMSMain_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer menuDisconnect;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lblMeterID;
        public System.Windows.Forms.Label lblMeterIDVal;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tssAssociation;
        private System.Windows.Forms.ToolStripStatusLabel tssMainsMsg;
        private System.Windows.Forms.ToolStripButton toolStripShowAll;
        private System.Windows.Forms.ToolStripButton sct_InstantReadout;
        private System.Windows.Forms.ToolStripButton sct_BillingReadout;
        private System.Windows.Forms.ToolStripButton sct_Association;
        private System.Windows.Forms.ToolStripButton tsicoTOU;
        private System.Windows.Forms.ToolStripButton sct_LoadSurveyReadout;
        private System.Windows.Forms.ToolStripButton sct_PortSettings;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripLabel sct_Close;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator10;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator11;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator9;
        public System.Windows.Forms.ToolStripMenuItem MainMenu_Readouts;
        private System.Windows.Forms.ToolStripMenuItem tsm_readAll;
        private System.Windows.Forms.ToolStripMenuItem tsm_InstantReadout;
        private System.Windows.Forms.ToolStripMenuItem tsm_BillingReadout;
        private System.Windows.Forms.ToolStripMenuItem tsm_TamperDataReadout;
        private System.Windows.Forms.ToolStripMenuItem tsm_LoadSurveyDataReadout;
        private System.Windows.Forms.ToolStripMenuItem tsm_DailySurveyDataReadout;
        private System.Windows.Forms.ToolStripMenuItem tsm_LoadSwichReadout;
        private System.Windows.Forms.ToolStripMenuItem captureObjectsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pCBAStatusToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsm_neutralCurrent;
        public System.Windows.Forms.ToolStripMenuItem MainMenu_Programming;
        public System.Windows.Forms.ToolStripMenuItem tsm_Prog_Configuration;
        private System.Windows.Forms.ToolStripMenuItem tsm_Prog_TOUConfiguration;
        private System.Windows.Forms.ToolStripMenuItem tsm_Prog_MeterRTC;
        private System.Windows.Forms.ToolStripMenuItem tsm_Prog_MeterPassword;
        private System.Windows.Forms.ToolStripMenuItem tsm_Prog_MeterSerialNumber;
        private System.Windows.Forms.ToolStripMenuItem tsm_prog_meterResets;
        private System.Windows.Forms.ToolStripMenuItem tsm_Prog_MeterLock;
        private System.Windows.Forms.ToolStripMenuItem MainMenu_DataDebug;
        private System.Windows.Forms.ToolStripMenuItem manualDataReadWriteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MainMenu_Actions;
        private System.Windows.Forms.ToolStripMenuItem fWUpgradeOTAToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsm_Action_disconnectControl;
        private System.Windows.Forms.ToolStripMenuItem MainMenu_Settings;
        private System.Windows.Forms.ToolStripMenuItem tsm_Settings_serialPort;
        private System.Windows.Forms.ToolStripMenuItem tsm_Settings_dLMSAssociation;
        private System.Windows.Forms.ToolStripMenuItem tsm_Settings_UserMgt;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        public System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.Label lblVersionmsg;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.ToolStripMenuItem referenceVoltageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem registerProductToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem cPPToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsm_Prog_meterCalibration;
        private System.Windows.Forms.ToolStripMenuItem structureReadoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsm_Instant_C_DataReadout;
        private System.Windows.Forms.ToolStripMenuItem tsm_Rd_tamperEventCodeReadout;
        private System.Windows.Forms.ToolStripMenuItem profileGenericDataReadoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nameplateDataReadoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem contentsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manufacturingDataToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MainMenu_File;
        private System.Windows.Forms.ToolStripMenuItem tsm_File_New;
        private System.Windows.Forms.ToolStripMenuItem configurationFileToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem tsm_NewTouFile;
        private System.Windows.Forms.ToolStripMenuItem tsm_File_Open;
        private System.Windows.Forms.ToolStripMenuItem tsm_openconfigurationFile;
        private System.Windows.Forms.ToolStripMenuItem tsm_openTOUFile;
        private System.Windows.Forms.ToolStripMenuItem tsm_File_Export;
        private System.Windows.Forms.ToolStripMenuItem exportCSVFilesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsm_File_Import;
        private System.Windows.Forms.ToolStripMenuItem tsm_ImportconfigutationFile;
        private System.Windows.Forms.ToolStripMenuItem tsm_File_uploadReadoutFile;
        private System.Windows.Forms.ToolStripMenuItem scheduleFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem compareCSVFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem compareCSVFileToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem compareTOUFilesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem compareCFHFilesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem compareOtherFilesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsm_File_Exit;
        private System.Windows.Forms.ToolStripButton tsIconTamper;
        private System.Windows.Forms.ToolStripButton tsIconConfig;
        private System.Windows.Forms.ToolStripButton tsFWUpload;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripButton toolStripButton2;
        private System.Windows.Forms.ToolStripMenuItem tsm_Settings_getProductKey;
        private System.Windows.Forms.ToolStripStatusLabel tssProductDetails;
        private System.Windows.Forms.ToolStripMenuItem tsm_readout_phasorReadout;
        private System.Windows.Forms.ToolStripMenuItem exportXMLFilesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem meterRTCForcingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem productionTravellerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem namePlateReadoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem genericNamePlateProfileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsm_IrDA;
        private System.Windows.Forms.ToolStripMenuItem readoutsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem programmingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem writeCSVToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem accuracyCheckToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fieldProgrammabilityToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ts_PCBAStatus;
        private System.Windows.Forms.ToolStripMenuItem TS_anomalyStatus;
        private System.Windows.Forms.ToolStripMenuItem ts_neutralCurrentRead;
        private System.Windows.Forms.ToolStripMenuItem ts_BuildVersionRead;
        private System.Windows.Forms.ToolStripMenuItem tsm_captureReadoutObject;
        private System.Windows.Forms.ToolStripMenuItem tsm_readScalarUnit;
        private System.Windows.Forms.ToolStripMenuItem billingResetToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem disconnectControlStatusToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem readMeterRTCToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem phasorDiagramToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem phasorProfileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem displayAdHocReadoutsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem compartmentWiseTamperCountsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem HRProfiletoolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem setBaudRateToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator12;
        private System.Windows.Forms.ToolStripButton tsicoRTC;
        private System.Windows.Forms.ToolStripMenuItem periodicPushToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem eventPushToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem readMeterSignatureInfoToolStripMenuItem;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ToolStripMenuItem meterCalibrationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem meterCalibrationPhase2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem meterSerialNoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem1;
    }
}

