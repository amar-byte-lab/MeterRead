namespace APP_1PhaseNonDLMS
{
    partial class frmIECMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmIECMain));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.MainMenu_File = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_File_New = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_New_configurationFile = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_New_TOUFile = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_File_Open = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_openconfigurationFile = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_openTOUFile = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_File_Export = new System.Windows.Forms.ToolStripMenuItem();
            this.exportCSVFilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_File_Import = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_ImportconfigutationFile = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_File_uploadReadoutFile = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.compareTwoCSVFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.compareCSVFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.compareTOUFilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.compareCFGFilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.compareOtherFilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.writeCSVToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_File_Exit = new System.Windows.Forms.ToolStripMenuItem();
            this.MainMenu_Readouts = new System.Windows.Forms.ToolStripMenuItem();
            this.meterReadoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MainMenu_Programming = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Prog_configuration = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Prog_TOUConfiguration = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Prog_MagnetCalibration = new System.Windows.Forms.ToolStripMenuItem();
            this.meterCalibrationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.irDAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.readoutsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MainMenu_DataDebug = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Init_ReadMeterBuffer = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Init_readStatusFlag = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Init_readCalibrationStruct = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Init_readMemoryLocation = new System.Windows.Forms.ToolStripMenuItem();
            this.meterRTCForcingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_init_ReadFraudStatus = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_init_ReadDataStructure = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_init_EnergyRegister = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_init_AccuracyCheck = new System.Windows.Forms.ToolStripMenuItem();
            this.MainMenu_ABCDecryptions = new System.Windows.Forms.ToolStripMenuItem();
            this.digitDecriptionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.digitDecriptionType2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MainMenu_Settings = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Settings_serialPort = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator10 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Settings_UserMgt = new System.Windows.Forms.ToolStripMenuItem();
            this.tsm_Settings_getProductKey = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.registerProductToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDisconnect = new System.Windows.Forms.Timer(this.components);
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripShowAll = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsIconConfig = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsIconTOUConfig = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.sct_Association = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripExit = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblMeterID = new System.Windows.Forms.Label();
            this.lblMeterIDVal = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.tssAssociation = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tssMainsMsg = new System.Windows.Forms.ToolStripStatusLabel();
            this.tssProductDetails = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.lblVersionmsg = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.Control;
            this.menuStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MainMenu_File,
            this.MainMenu_Readouts,
            this.MainMenu_Programming,
            this.irDAToolStripMenuItem,
            this.MainMenu_DataDebug,
            this.MainMenu_ABCDecryptions,
            this.MainMenu_Settings,
            this.helpToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1087, 24);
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
            this.toolStripMenuItem2,
            this.compareTwoCSVFileToolStripMenuItem,
            this.writeCSVToolStripMenuItem,
            this.tsm_File_Exit});
            this.MainMenu_File.Name = "MainMenu_File";
            this.MainMenu_File.Size = new System.Drawing.Size(37, 20);
            this.MainMenu_File.Text = "&File";
            // 
            // tsm_File_New
            // 
            this.tsm_File_New.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsm_New_configurationFile,
            this.tsm_New_TOUFile});
            this.tsm_File_New.Name = "tsm_File_New";
            this.tsm_File_New.Size = new System.Drawing.Size(180, 22);
            this.tsm_File_New.Text = "New";
            // 
            // tsm_New_configurationFile
            // 
            this.tsm_New_configurationFile.Name = "tsm_New_configurationFile";
            this.tsm_New_configurationFile.Size = new System.Drawing.Size(195, 22);
            this.tsm_New_configurationFile.Text = "Configuration File";
            this.tsm_New_configurationFile.Click += new System.EventHandler(this.tsm_New_configurationFile_Click);
            // 
            // tsm_New_TOUFile
            // 
            this.tsm_New_TOUFile.Name = "tsm_New_TOUFile";
            this.tsm_New_TOUFile.Size = new System.Drawing.Size(195, 22);
            this.tsm_New_TOUFile.Text = "TOU Configuration File";
            this.tsm_New_TOUFile.Click += new System.EventHandler(this.tsm_New_TOUFile_Click);
            // 
            // tsm_File_Open
            // 
            this.tsm_File_Open.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsm_openconfigurationFile,
            this.tsm_openTOUFile});
            this.tsm_File_Open.Name = "tsm_File_Open";
            this.tsm_File_Open.Size = new System.Drawing.Size(180, 22);
            this.tsm_File_Open.Text = "Open";
            // 
            // tsm_openconfigurationFile
            // 
            this.tsm_openconfigurationFile.Name = "tsm_openconfigurationFile";
            this.tsm_openconfigurationFile.Size = new System.Drawing.Size(195, 22);
            this.tsm_openconfigurationFile.Text = "Configuration File";
            this.tsm_openconfigurationFile.Click += new System.EventHandler(this.tsm_openconfigurationFile_Click);
            // 
            // tsm_openTOUFile
            // 
            this.tsm_openTOUFile.Name = "tsm_openTOUFile";
            this.tsm_openTOUFile.Size = new System.Drawing.Size(195, 22);
            this.tsm_openTOUFile.Text = "TOU Configuration File";
            this.tsm_openTOUFile.Click += new System.EventHandler(this.tsm_openTOUFile_Click);
            // 
            // tsm_File_Export
            // 
            this.tsm_File_Export.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exportCSVFilesToolStripMenuItem});
            this.tsm_File_Export.Name = "tsm_File_Export";
            this.tsm_File_Export.Size = new System.Drawing.Size(180, 22);
            this.tsm_File_Export.Text = "&Export Files";
            // 
            // exportCSVFilesToolStripMenuItem
            // 
            this.exportCSVFilesToolStripMenuItem.Name = "exportCSVFilesToolStripMenuItem";
            this.exportCSVFilesToolStripMenuItem.Size = new System.Drawing.Size(165, 22);
            this.exportCSVFilesToolStripMenuItem.Text = "Export *.CSV Files";
            this.exportCSVFilesToolStripMenuItem.Click += new System.EventHandler(this.exportCSVFilesToolStripMenuItem_Click);
            // 
            // tsm_File_Import
            // 
            this.tsm_File_Import.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsm_ImportconfigutationFile});
            this.tsm_File_Import.Name = "tsm_File_Import";
            this.tsm_File_Import.Size = new System.Drawing.Size(180, 22);
            this.tsm_File_Import.Text = "&Import Files";
            // 
            // tsm_ImportconfigutationFile
            // 
            this.tsm_ImportconfigutationFile.Name = "tsm_ImportconfigutationFile";
            this.tsm_ImportconfigutationFile.Size = new System.Drawing.Size(168, 22);
            this.tsm_ImportconfigutationFile.Text = "Import *.CSV Files";
            this.tsm_ImportconfigutationFile.Click += new System.EventHandler(this.tsm_ImportconfigutationFile_Click);
            // 
            // tsm_File_uploadReadoutFile
            // 
            this.tsm_File_uploadReadoutFile.Name = "tsm_File_uploadReadoutFile";
            this.tsm_File_uploadReadoutFile.Size = new System.Drawing.Size(180, 22);
            this.tsm_File_uploadReadoutFile.Text = "Upload Readout File";
            this.tsm_File_uploadReadoutFile.Click += new System.EventHandler(this.tsm_File_uploadReadoutFile_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(180, 22);
            this.toolStripMenuItem2.Text = "Schedule File";
            // 
            // compareTwoCSVFileToolStripMenuItem
            // 
            this.compareTwoCSVFileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.compareCSVFileToolStripMenuItem,
            this.compareTOUFilesToolStripMenuItem,
            this.compareCFGFilesToolStripMenuItem,
            this.compareOtherFilesToolStripMenuItem});
            this.compareTwoCSVFileToolStripMenuItem.Name = "compareTwoCSVFileToolStripMenuItem";
            this.compareTwoCSVFileToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.compareTwoCSVFileToolStripMenuItem.Text = "Compare Files";
            // 
            // compareCSVFileToolStripMenuItem
            // 
            this.compareCSVFileToolStripMenuItem.Name = "compareCSVFileToolStripMenuItem";
            this.compareCSVFileToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.compareCSVFileToolStripMenuItem.Text = "Compare *.CSV Files";
            this.compareCSVFileToolStripMenuItem.Click += new System.EventHandler(this.compareCSVFileToolStripMenuItem_Click);
            // 
            // compareTOUFilesToolStripMenuItem
            // 
            this.compareTOUFilesToolStripMenuItem.Name = "compareTOUFilesToolStripMenuItem";
            this.compareTOUFilesToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.compareTOUFilesToolStripMenuItem.Text = "Compare *.TOU Files";
            this.compareTOUFilesToolStripMenuItem.Click += new System.EventHandler(this.compareTOUFilesToolStripMenuItem_Click);
            // 
            // compareCFGFilesToolStripMenuItem
            // 
            this.compareCFGFilesToolStripMenuItem.Name = "compareCFGFilesToolStripMenuItem";
            this.compareCFGFilesToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.compareCFGFilesToolStripMenuItem.Text = "Compare *.CFG Files";
            this.compareCFGFilesToolStripMenuItem.Click += new System.EventHandler(this.compareCFGFilesToolStripMenuItem_Click);
            // 
            // compareOtherFilesToolStripMenuItem
            // 
            this.compareOtherFilesToolStripMenuItem.Name = "compareOtherFilesToolStripMenuItem";
            this.compareOtherFilesToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.compareOtherFilesToolStripMenuItem.Text = "Compare other Files";
            this.compareOtherFilesToolStripMenuItem.Click += new System.EventHandler(this.compareOtherFilesToolStripMenuItem_Click);
            // 
            // writeCSVToolStripMenuItem
            // 
            this.writeCSVToolStripMenuItem.Name = "writeCSVToolStripMenuItem";
            this.writeCSVToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.writeCSVToolStripMenuItem.Text = "Write *.CSV";
            this.writeCSVToolStripMenuItem.Click += new System.EventHandler(this.writeCSVToolStripMenuItem_Click);
            // 
            // tsm_File_Exit
            // 
            this.tsm_File_Exit.Name = "tsm_File_Exit";
            this.tsm_File_Exit.Size = new System.Drawing.Size(180, 22);
            this.tsm_File_Exit.Text = "E&xit";
            // 
            // MainMenu_Readouts
            // 
            this.MainMenu_Readouts.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.meterReadoutToolStripMenuItem});
            this.MainMenu_Readouts.Name = "MainMenu_Readouts";
            this.MainMenu_Readouts.Size = new System.Drawing.Size(68, 20);
            this.MainMenu_Readouts.Text = "&Readouts";
            // 
            // meterReadoutToolStripMenuItem
            // 
            this.meterReadoutToolStripMenuItem.Name = "meterReadoutToolStripMenuItem";
            this.meterReadoutToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.meterReadoutToolStripMenuItem.Text = "Meter Readout";
            this.meterReadoutToolStripMenuItem.Click += new System.EventHandler(this.meterReadoutToolStripMenuItem_Click);
            // 
            // MainMenu_Programming
            // 
            this.MainMenu_Programming.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsm_Prog_configuration,
            this.tsm_Prog_TOUConfiguration,
            this.tsm_Prog_MagnetCalibration,
            this.meterCalibrationToolStripMenuItem});
            this.MainMenu_Programming.Name = "MainMenu_Programming";
            this.MainMenu_Programming.Size = new System.Drawing.Size(93, 20);
            this.MainMenu_Programming.Text = "&Programming";
            // 
            // tsm_Prog_configuration
            // 
            this.tsm_Prog_configuration.Name = "tsm_Prog_configuration";
            this.tsm_Prog_configuration.Size = new System.Drawing.Size(213, 22);
            this.tsm_Prog_configuration.Text = "Meter Configuration";
            this.tsm_Prog_configuration.Click += new System.EventHandler(this.tsm_Prog_configuration_Click);
            // 
            // tsm_Prog_TOUConfiguration
            // 
            this.tsm_Prog_TOUConfiguration.Name = "tsm_Prog_TOUConfiguration";
            this.tsm_Prog_TOUConfiguration.Size = new System.Drawing.Size(213, 22);
            this.tsm_Prog_TOUConfiguration.Text = "TOU Configuration";
            this.tsm_Prog_TOUConfiguration.Click += new System.EventHandler(this.tsm_Prog_TOUConfiguration_Click);
            // 
            // tsm_Prog_MagnetCalibration
            // 
            this.tsm_Prog_MagnetCalibration.Name = "tsm_Prog_MagnetCalibration";
            this.tsm_Prog_MagnetCalibration.Size = new System.Drawing.Size(213, 22);
            this.tsm_Prog_MagnetCalibration.Text = "Programming Commands";
            this.tsm_Prog_MagnetCalibration.Click += new System.EventHandler(this.tsm_Prog_MagnetCalibration_Click);
            // 
            // meterCalibrationToolStripMenuItem
            // 
            this.meterCalibrationToolStripMenuItem.Name = "meterCalibrationToolStripMenuItem";
            this.meterCalibrationToolStripMenuItem.Size = new System.Drawing.Size(213, 22);
            this.meterCalibrationToolStripMenuItem.Text = "Meter Calibration";
            this.meterCalibrationToolStripMenuItem.Click += new System.EventHandler(this.meterCalibrationToolStripMenuItem_Click);
            // 
            // irDAToolStripMenuItem
            // 
            this.irDAToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.readoutsToolStripMenuItem});
            this.irDAToolStripMenuItem.Name = "irDAToolStripMenuItem";
            this.irDAToolStripMenuItem.Size = new System.Drawing.Size(42, 20);
            this.irDAToolStripMenuItem.Text = "IrDA";
            // 
            // readoutsToolStripMenuItem
            // 
            this.readoutsToolStripMenuItem.Name = "readoutsToolStripMenuItem";
            this.readoutsToolStripMenuItem.Size = new System.Drawing.Size(123, 22);
            this.readoutsToolStripMenuItem.Text = "Readouts";
            // 
            // MainMenu_DataDebug
            // 
            this.MainMenu_DataDebug.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsm_Init_ReadMeterBuffer,
            this.tsm_Init_readStatusFlag,
            this.tsm_Init_readCalibrationStruct,
            this.tsm_Init_readMemoryLocation,
            this.meterRTCForcingToolStripMenuItem,
            this.tsm_init_ReadFraudStatus,
            this.tsm_init_ReadDataStructure,
            this.tsm_init_EnergyRegister,
            this.tsm_init_AccuracyCheck});
            this.MainMenu_DataDebug.Name = "MainMenu_DataDebug";
            this.MainMenu_DataDebug.Size = new System.Drawing.Size(98, 20);
            this.MainMenu_DataDebug.Text = "Data Debuging";
            // 
            // tsm_Init_ReadMeterBuffer
            // 
            this.tsm_Init_ReadMeterBuffer.Name = "tsm_Init_ReadMeterBuffer";
            this.tsm_Init_ReadMeterBuffer.Size = new System.Drawing.Size(195, 22);
            this.tsm_Init_ReadMeterBuffer.Text = "Read Meter Buffer";
            this.tsm_Init_ReadMeterBuffer.Click += new System.EventHandler(this.tsm_Init_ReadMeterBuffer_Click);
            // 
            // tsm_Init_readStatusFlag
            // 
            this.tsm_Init_readStatusFlag.Name = "tsm_Init_readStatusFlag";
            this.tsm_Init_readStatusFlag.Size = new System.Drawing.Size(195, 22);
            this.tsm_Init_readStatusFlag.Text = "Read Status Flag";
            this.tsm_Init_readStatusFlag.Click += new System.EventHandler(this.tsm_Init_readStatusFlag_Click);
            // 
            // tsm_Init_readCalibrationStruct
            // 
            this.tsm_Init_readCalibrationStruct.Name = "tsm_Init_readCalibrationStruct";
            this.tsm_Init_readCalibrationStruct.Size = new System.Drawing.Size(195, 22);
            this.tsm_Init_readCalibrationStruct.Text = "Read Calibration Struct";
            this.tsm_Init_readCalibrationStruct.Click += new System.EventHandler(this.tsm_Init_readCalibrationStruct_Click);
            // 
            // tsm_Init_readMemoryLocation
            // 
            this.tsm_Init_readMemoryLocation.Name = "tsm_Init_readMemoryLocation";
            this.tsm_Init_readMemoryLocation.Size = new System.Drawing.Size(195, 22);
            this.tsm_Init_readMemoryLocation.Text = "Read EEPROM";
            this.tsm_Init_readMemoryLocation.Click += new System.EventHandler(this.tsm_Init_readMemoryLocation_Click);
            // 
            // meterRTCForcingToolStripMenuItem
            // 
            this.meterRTCForcingToolStripMenuItem.Name = "meterRTCForcingToolStripMenuItem";
            this.meterRTCForcingToolStripMenuItem.Size = new System.Drawing.Size(195, 22);
            this.meterRTCForcingToolStripMenuItem.Text = "Meter RTC Forcing";
            this.meterRTCForcingToolStripMenuItem.Click += new System.EventHandler(this.meterRTCForcingToolStripMenuItem_Click);
            // 
            // tsm_init_ReadFraudStatus
            // 
            this.tsm_init_ReadFraudStatus.Name = "tsm_init_ReadFraudStatus";
            this.tsm_init_ReadFraudStatus.Size = new System.Drawing.Size(195, 22);
            this.tsm_init_ReadFraudStatus.Text = "Read Fraud Structure";
            this.tsm_init_ReadFraudStatus.Click += new System.EventHandler(this.tsm_init_ReadFraudStatus_Click);
            // 
            // tsm_init_ReadDataStructure
            // 
            this.tsm_init_ReadDataStructure.Name = "tsm_init_ReadDataStructure";
            this.tsm_init_ReadDataStructure.Size = new System.Drawing.Size(195, 22);
            this.tsm_init_ReadDataStructure.Text = "Read Data Structure";
            this.tsm_init_ReadDataStructure.Click += new System.EventHandler(this.tsm_init_ReadDataStructure_Click);
            // 
            // tsm_init_EnergyRegister
            // 
            this.tsm_init_EnergyRegister.Name = "tsm_init_EnergyRegister";
            this.tsm_init_EnergyRegister.Size = new System.Drawing.Size(195, 22);
            this.tsm_init_EnergyRegister.Text = "Read Energy Registers";
            this.tsm_init_EnergyRegister.Click += new System.EventHandler(this.tsm_init_EnergyRegister_Click);
            // 
            // tsm_init_AccuracyCheck
            // 
            this.tsm_init_AccuracyCheck.Name = "tsm_init_AccuracyCheck";
            this.tsm_init_AccuracyCheck.Size = new System.Drawing.Size(195, 22);
            this.tsm_init_AccuracyCheck.Text = "Accuracy Check";
            this.tsm_init_AccuracyCheck.Click += new System.EventHandler(this.tsm_init_AccuracyCheck_Click);
            // 
            // MainMenu_ABCDecryptions
            // 
            this.MainMenu_ABCDecryptions.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.digitDecriptionToolStripMenuItem,
            this.digitDecriptionType2ToolStripMenuItem});
            this.MainMenu_ABCDecryptions.Name = "MainMenu_ABCDecryptions";
            this.MainMenu_ABCDecryptions.Size = new System.Drawing.Size(103, 20);
            this.MainMenu_ABCDecryptions.Text = "ABC Decryption";
            // 
            // digitDecriptionToolStripMenuItem
            // 
            this.digitDecriptionToolStripMenuItem.Name = "digitDecriptionToolStripMenuItem";
            this.digitDecriptionToolStripMenuItem.Size = new System.Drawing.Size(217, 22);
            this.digitDecriptionToolStripMenuItem.Text = "20 Digit Decription - Type 1";
            this.digitDecriptionToolStripMenuItem.Click += new System.EventHandler(this.digitDecriptionToolStripMenuItem_Click);
            // 
            // digitDecriptionType2ToolStripMenuItem
            // 
            this.digitDecriptionType2ToolStripMenuItem.Name = "digitDecriptionType2ToolStripMenuItem";
            this.digitDecriptionType2ToolStripMenuItem.Size = new System.Drawing.Size(217, 22);
            this.digitDecriptionType2ToolStripMenuItem.Text = "20 Digit Decription - Type 2";
            this.digitDecriptionType2ToolStripMenuItem.Click += new System.EventHandler(this.digitDecriptionType2ToolStripMenuItem_Click);
            // 
            // MainMenu_Settings
            // 
            this.MainMenu_Settings.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsm_Settings_serialPort,
            this.toolStripSeparator10,
            this.tsm_Settings_UserMgt,
            this.tsm_Settings_getProductKey});
            this.MainMenu_Settings.Name = "MainMenu_Settings";
            this.MainMenu_Settings.Size = new System.Drawing.Size(61, 20);
            this.MainMenu_Settings.Text = "&Settings";
            // 
            // tsm_Settings_serialPort
            // 
            this.tsm_Settings_serialPort.Name = "tsm_Settings_serialPort";
            this.tsm_Settings_serialPort.Size = new System.Drawing.Size(216, 22);
            this.tsm_Settings_serialPort.Text = "&Com Port Settings";
            this.tsm_Settings_serialPort.Click += new System.EventHandler(this.tsm_Settings_serialPort_Click);
            // 
            // toolStripSeparator10
            // 
            this.toolStripSeparator10.Name = "toolStripSeparator10";
            this.toolStripSeparator10.Size = new System.Drawing.Size(216, 22);
            this.toolStripSeparator10.Text = "&DLMS Channel Association";
            this.toolStripSeparator10.Click += new System.EventHandler(this.tsm_Settings_dLMSAssociation_Click);
            // 
            // tsm_Settings_UserMgt
            // 
            this.tsm_Settings_UserMgt.Name = "tsm_Settings_UserMgt";
            this.tsm_Settings_UserMgt.Size = new System.Drawing.Size(216, 22);
            this.tsm_Settings_UserMgt.Text = "User Managements";
            this.tsm_Settings_UserMgt.Visible = false;
            // 
            // tsm_Settings_getProductKey
            // 
            this.tsm_Settings_getProductKey.Name = "tsm_Settings_getProductKey";
            this.tsm_Settings_getProductKey.Size = new System.Drawing.Size(216, 22);
            this.tsm_Settings_getProductKey.Text = "Get Product Key";
            this.tsm_Settings_getProductKey.Click += new System.EventHandler(this.tsm_Settings_getProductKey_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem,
            this.contentToolStripMenuItem,
            this.registerProductToolStripMenuItem1});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // contentToolStripMenuItem
            // 
            this.contentToolStripMenuItem.Name = "contentToolStripMenuItem";
            this.contentToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
            this.contentToolStripMenuItem.Text = "Contents";
            this.contentToolStripMenuItem.Click += new System.EventHandler(this.contentToolStripMenuItem_Click);
            // 
            // registerProductToolStripMenuItem1
            // 
            this.registerProductToolStripMenuItem1.Name = "registerProductToolStripMenuItem1";
            this.registerProductToolStripMenuItem1.Size = new System.Drawing.Size(182, 22);
            this.registerProductToolStripMenuItem1.Text = "Product Registration";
            this.registerProductToolStripMenuItem1.Click += new System.EventHandler(this.registerProductToolStripMenuItem1_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.exitToolStripMenuItem.Text = "E&xit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // menuDisconnect
            // 
            this.menuDisconnect.Interval = 1;
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(30, 30);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripShowAll,
            this.toolStripSeparator1,
            this.tsIconConfig,
            this.toolStripSeparator2,
            this.tsIconTOUConfig,
            this.toolStripSeparator3,
            this.sct_Association,
            this.toolStripSeparator4,
            this.toolStripButton4,
            this.toolStripSeparator5,
            this.toolStripExit,
            this.toolStripSeparator6});
            this.toolStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1087, 37);
            this.toolStrip1.TabIndex = 5;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripShowAll
            // 
            this.toolStripShowAll.Image = ((System.Drawing.Image)(resources.GetObject("toolStripShowAll.Image")));
            this.toolStripShowAll.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripShowAll.Name = "toolStripShowAll";
            this.toolStripShowAll.Size = new System.Drawing.Size(34, 34);
            this.toolStripShowAll.TextDirection = System.Windows.Forms.ToolStripTextDirection.Horizontal;
            this.toolStripShowAll.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolStripShowAll.ToolTipText = "All Data Readout";
            this.toolStripShowAll.Click += new System.EventHandler(this.toolStripShowAll_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 37);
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
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 37);
            // 
            // tsIconTOUConfig
            // 
            this.tsIconTOUConfig.Image = ((System.Drawing.Image)(resources.GetObject("tsIconTOUConfig.Image")));
            this.tsIconTOUConfig.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsIconTOUConfig.Name = "tsIconTOUConfig";
            this.tsIconTOUConfig.Size = new System.Drawing.Size(34, 34);
            this.tsIconTOUConfig.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsIconTOUConfig.ToolTipText = "TOU Configuration";
            this.tsIconTOUConfig.Click += new System.EventHandler(this.tsIconTOUConfig_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 37);
            // 
            // sct_Association
            // 
            this.sct_Association.Image = ((System.Drawing.Image)(resources.GetObject("sct_Association.Image")));
            this.sct_Association.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.sct_Association.Name = "sct_Association";
            this.sct_Association.Size = new System.Drawing.Size(34, 34);
            this.sct_Association.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.sct_Association.ToolTipText = "DLMS Channel Association";
            this.sct_Association.Click += new System.EventHandler(this.tsIconAssociation_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 37);
            // 
            // toolStripButton4
            // 
            this.toolStripButton4.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton4.Image")));
            this.toolStripButton4.ImageTransparentColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Size = new System.Drawing.Size(34, 34);
            this.toolStripButton4.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolStripButton4.ToolTipText = "COM Port Setting";
            this.toolStripButton4.Click += new System.EventHandler(this.toolStripButton4_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(6, 37);
            // 
            // toolStripExit
            // 
            this.toolStripExit.Image = ((System.Drawing.Image)(resources.GetObject("toolStripExit.Image")));
            this.toolStripExit.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripExit.Name = "toolStripExit";
            this.toolStripExit.Size = new System.Drawing.Size(34, 34);
            this.toolStripExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolStripExit.Click += new System.EventHandler(this.toolStripExit_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(6, 37);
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
            this.lblMeterID.Location = new System.Drawing.Point(4, 17);
            this.lblMeterID.Name = "lblMeterID";
            this.lblMeterID.Size = new System.Drawing.Size(10, 65);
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
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tssAssociation,
            this.toolStripStatusLabel2,
            this.tssMainsMsg,
            this.tssProductDetails});
            this.statusStrip1.Location = new System.Drawing.Point(0, 685);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1087, 26);
            this.statusStrip1.TabIndex = 15;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // tssAssociation
            // 
            this.tssAssociation.BackColor = System.Drawing.Color.Transparent;
            this.tssAssociation.Name = "tssAssociation";
            this.tssAssociation.Size = new System.Drawing.Size(142, 21);
            this.tssAssociation.Text = "toolStripStatusLblSettings";
            this.tssAssociation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.BackColor = System.Drawing.SystemColors.Control;
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(16, 21);
            this.toolStripStatusLabel2.Text = "   ";
            // 
            // tssMainsMsg
            // 
            this.tssMainsMsg.AutoSize = false;
            this.tssMainsMsg.BackColor = System.Drawing.SystemColors.Control;
            this.tssMainsMsg.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tssMainsMsg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.tssMainsMsg.Name = "tssMainsMsg";
            this.tssMainsMsg.Size = new System.Drawing.Size(127, 21);
            this.tssMainsMsg.Text = "Message Status";
            // 
            // tssProductDetails
            // 
            this.tssProductDetails.BackColor = System.Drawing.SystemColors.Control;
            this.tssProductDetails.Name = "tssProductDetails";
            this.tssProductDetails.Size = new System.Drawing.Size(199, 21);
            this.tssProductDetails.Text = "Build                                                       ";
            this.tssProductDetails.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(207, 22);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // lblVersionmsg
            // 
            this.lblVersionmsg.AutoSize = true;
            this.lblVersionmsg.BackColor = System.Drawing.Color.White;
            this.lblVersionmsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVersionmsg.Location = new System.Drawing.Point(348, 414);
            this.lblVersionmsg.Name = "lblVersionmsg";
            this.lblVersionmsg.Size = new System.Drawing.Size(232, 24);
            this.lblVersionmsg.TabIndex = 18;
            this.lblVersionmsg.Text = "dlms Power Tool [E150]";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Location = new System.Drawing.Point(0, 61);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1087, 624);
            this.pictureBox1.TabIndex = 17;
            this.pictureBox1.TabStop = false;
            // 
            // frmIECMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1087, 711);
            this.Controls.Add(this.lblVersionmsg);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmIECMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Power Tool";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Activated += new System.EventHandler(this.frmIECMain_Activated);
            this.Load += new System.EventHandler(this.DLMSMain_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStripMenuItem MainMenu_Settings;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsm_Settings_serialPort;
        private System.Windows.Forms.ToolStripMenuItem toolStripSeparator10;
        public System.Windows.Forms.ToolStripMenuItem MainMenu_Programming;
        public System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.Timer menuDisconnect;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripButton4;
        private System.Windows.Forms.ToolStripButton tsIconConfig;
        private System.Windows.Forms.ToolStripButton sct_Association;
        private System.Windows.Forms.ToolStripButton toolStripShowAll;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lblMeterID;
        public System.Windows.Forms.Label lblMeterIDVal;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tssAssociation;
        private System.Windows.Forms.ToolStripMenuItem MainMenu_File;
        private System.Windows.Forms.ToolStripMenuItem tsm_File_Export;
        private System.Windows.Forms.ToolStripMenuItem tsm_File_Import;
        private System.Windows.Forms.ToolStripMenuItem tsm_Settings_UserMgt;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem tsm_File_Open;
        private System.Windows.Forms.ToolStripMenuItem tsm_openconfigurationFile;
        private System.Windows.Forms.ToolStripMenuItem tsm_openTOUFile;
        private System.Windows.Forms.ToolStripMenuItem tsm_File_Exit;
        public System.Windows.Forms.ToolStripStatusLabel tssMainsMsg;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton toolStripExit;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.ToolStripMenuItem tsm_ImportconfigutationFile;
        private System.Windows.Forms.ToolStripMenuItem exportCSVFilesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsm_Prog_TOUConfiguration;
        private System.Windows.Forms.ToolStripMenuItem MainMenu_DataDebug;
        private System.Windows.Forms.ToolStripMenuItem tsm_Init_ReadMeterBuffer;
        private System.Windows.Forms.ToolStripMenuItem tsm_Init_readStatusFlag;
        private System.Windows.Forms.ToolStripMenuItem tsm_Init_readCalibrationStruct;
        private System.Windows.Forms.ToolStripMenuItem tsm_Init_readMemoryLocation;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblVersionmsg;
        private System.Windows.Forms.ToolStripMenuItem tsm_File_uploadReadoutFile;
        private System.Windows.Forms.ToolStripMenuItem tsm_Prog_configuration;
        private System.Windows.Forms.ToolStripMenuItem MainMenu_ABCDecryptions;
        private System.Windows.Forms.ToolStripMenuItem meterRTCForcingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsm_Settings_getProductKey;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem registerProductToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem tsm_File_New;
        private System.Windows.Forms.ToolStripMenuItem compareTwoCSVFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem compareCSVFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem compareTOUFilesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem compareCFGFilesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem compareOtherFilesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsm_New_configurationFile;
        private System.Windows.Forms.ToolStripMenuItem tsm_New_TOUFile;
        private System.Windows.Forms.ToolStripMenuItem contentToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripButton tsIconTOUConfig;
        private System.Windows.Forms.ToolStripStatusLabel tssProductDetails;
        private System.Windows.Forms.ToolStripMenuItem tsm_Prog_MagnetCalibration;
        private System.Windows.Forms.ToolStripMenuItem tsm_init_ReadFraudStatus;
        private System.Windows.Forms.ToolStripMenuItem tsm_init_EnergyRegister;
        private System.Windows.Forms.ToolStripMenuItem tsm_init_ReadDataStructure;
        private System.Windows.Forms.ToolStripMenuItem tsm_init_AccuracyCheck;
        private System.Windows.Forms.ToolStripMenuItem digitDecriptionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem meterCalibrationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem digitDecriptionType2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem writeCSVToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem irDAToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem readoutsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MainMenu_Readouts;
        private System.Windows.Forms.ToolStripMenuItem meterReadoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
    }
}

