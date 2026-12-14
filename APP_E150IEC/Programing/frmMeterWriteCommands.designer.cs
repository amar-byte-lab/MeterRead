namespace APP_1PhaseNonDLMS
{
    partial class frmMeterWriteCommands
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMeterWriteCommands));
            this.grpMagneticFraud = new System.Windows.Forms.GroupBox();
            this.chkMagnetCalibration = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tabControlWriteCommand = new System.Windows.Forms.TabControl();
            this.tabPageMeterID = new System.Windows.Forms.TabPage();
            this.label6 = new System.Windows.Forms.Label();
            this.grpSerialNumber = new System.Windows.Forms.GroupBox();
            this.txtMeterSerialNo = new System.Windows.Forms.TextBox();
            this.lblMeterSNo = new System.Windows.Forms.Label();
            this.tabPagePCBAID = new System.Windows.Forms.TabPage();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtPCBSNo = new System.Windows.Forms.TextBox();
            this.lblPCBSNo = new System.Windows.Forms.Label();
            this.tabPageMeterPassword = new System.Windows.Forms.TabPage();
            this.label8 = new System.Windows.Forms.Label();
            this.grpMeterPassword = new System.Windows.Forms.GroupBox();
            this.txtMeterPassword = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.tabPageMeterRTC = new System.Windows.Forms.TabPage();
            this.label10 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.rdManualRTC = new System.Windows.Forms.RadioButton();
            this.dGVReadRTC = new System.Windows.Forms.DataGridView();
            this.colSNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRTC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dtpicMeterRTC = new System.Windows.Forms.DateTimePicker();
            this.rdAutoRTC = new System.Windows.Forms.RadioButton();
            this.tabPageResetFrauds = new System.Windows.Forms.TabPage();
            this.label14 = new System.Windows.Forms.Label();
            this.chk_ResetFraudsAll = new System.Windows.Forms.CheckBox();
            this.grpResetFraud = new System.Windows.Forms.GroupBox();
            this.chk_TransLog = new System.Windows.Forms.CheckBox();
            this.chk_reversefraud = new System.Windows.Forms.CheckBox();
            this.chk_SingleWire = new System.Windows.Forms.CheckBox();
            this.chk_earthfraud = new System.Windows.Forms.CheckBox();
            this.chk_magnetfraud = new System.Windows.Forms.CheckBox();
            this.chk_powerFail = new System.Windows.Forms.CheckBox();
            this.chk_NeuDisturb = new System.Windows.Forms.CheckBox();
            this.chk_Casetamper = new System.Windows.Forms.CheckBox();
            this.tabPageResetStoredValue = new System.Windows.Forms.TabPage();
            this.label15 = new System.Windows.Forms.Label();
            this.chkResetStoredValueALL = new System.Windows.Forms.CheckBox();
            this.grpResetStoredValue = new System.Windows.Forms.GroupBox();
            this.chkresetlobatt = new System.Windows.Forms.CheckBox();
            this.chk_DailyProfile = new System.Windows.Forms.CheckBox();
            this.chkLoadSurvey = new System.Windows.Forms.CheckBox();
            this.chk_StoredValue = new System.Windows.Forms.CheckBox();
            this.tabPageResetMDBilling = new System.Windows.Forms.TabPage();
            this.label16 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.chkResetMDBilling = new System.Windows.Forms.CheckBox();
            this.tabPageSetDemandID = new System.Windows.Forms.TabPage();
            this.label17 = new System.Windows.Forms.Label();
            this.grpIntegration = new System.Windows.Forms.GroupBox();
            this.cmbStoredMDValues = new System.Windows.Forms.ComboBox();
            this.lblStoredValues = new System.Windows.Forms.Label();
            this.rdInterval60 = new System.Windows.Forms.RadioButton();
            this.rdInterval30 = new System.Windows.Forms.RadioButton();
            this.rdInterval15 = new System.Windows.Forms.RadioButton();
            this.tabPageSetBillingDateTime = new System.Windows.Forms.TabPage();
            this.label18 = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.rd_everyMonth = new System.Windows.Forms.RadioButton();
            this.rd_oddMonth = new System.Windows.Forms.RadioButton();
            this.rd_EvenMonth = new System.Windows.Forms.RadioButton();
            this.pnProgrammableBilling = new System.Windows.Forms.Panel();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.cmbBillHour = new System.Windows.Forms.ComboBox();
            this.cmbBillMin = new System.Windows.Forms.ComboBox();
            this.cmbBillDate = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.rdProgBilling = new System.Windows.Forms.RadioButton();
            this.rdAutoBilling = new System.Windows.Forms.RadioButton();
            this.tabPageWriteManufacturingdata = new System.Windows.Forms.TabPage();
            this.label19 = new System.Windows.Forms.Label();
            this.grp_collection = new System.Windows.Forms.GroupBox();
            this.cmb_Vref = new System.Windows.Forms.ComboBox();
            this.cmb_Imax = new System.Windows.Forms.ComboBox();
            this.cmb_Ib = new System.Windows.Forms.ComboBox();
            this.chk_WriteMfgDate = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmb_MeterType = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_MfgDate = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPageSoftwareLocks = new System.Windows.Forms.TabPage();
            this.label20 = new System.Windows.Forms.Label();
            this.cmbSoftwareLocktypeSelection = new System.Windows.Forms.ComboBox();
            this.grpSoftwareLocks = new System.Windows.Forms.GroupBox();
            this.chkLockTables = new System.Windows.Forms.CheckBox();
            this.chkLockTamper = new System.Windows.Forms.CheckBox();
            this.chkLockRegister = new System.Windows.Forms.CheckBox();
            this.chkLockMeterID = new System.Windows.Forms.CheckBox();
            this.chkLockCaliberation = new System.Windows.Forms.CheckBox();
            this.chkLockReadout = new System.Windows.Forms.CheckBox();
            this.chkLockdisplay = new System.Windows.Forms.CheckBox();
            this.chkLockGeneral = new System.Windows.Forms.CheckBox();
            this.tabPageMagnetCalibration = new System.Windows.Forms.TabPage();
            this.label21 = new System.Windows.Forms.Label();
            this.tsConfiguration = new System.Windows.Forms.ToolStrip();
            this.lblWrite = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.lblRead = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lblClose = new System.Windows.Forms.ToolStripLabel();
            this.TreeViewExplorer = new System.Windows.Forms.TreeView();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.timerRTC = new System.Windows.Forms.Timer(this.components);
            this.grpMagneticFraud.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabControlWriteCommand.SuspendLayout();
            this.tabPageMeterID.SuspendLayout();
            this.grpSerialNumber.SuspendLayout();
            this.tabPagePCBAID.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tabPageMeterPassword.SuspendLayout();
            this.grpMeterPassword.SuspendLayout();
            this.tabPageMeterRTC.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGVReadRTC)).BeginInit();
            this.tabPageResetFrauds.SuspendLayout();
            this.grpResetFraud.SuspendLayout();
            this.tabPageResetStoredValue.SuspendLayout();
            this.grpResetStoredValue.SuspendLayout();
            this.tabPageResetMDBilling.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.tabPageSetDemandID.SuspendLayout();
            this.grpIntegration.SuspendLayout();
            this.tabPageSetBillingDateTime.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.pnProgrammableBilling.SuspendLayout();
            this.tabPageWriteManufacturingdata.SuspendLayout();
            this.grp_collection.SuspendLayout();
            this.tabPageSoftwareLocks.SuspendLayout();
            this.grpSoftwareLocks.SuspendLayout();
            this.tabPageMagnetCalibration.SuspendLayout();
            this.tsConfiguration.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMagneticFraud
            // 
            this.grpMagneticFraud.Controls.Add(this.chkMagnetCalibration);
            this.grpMagneticFraud.ForeColor = System.Drawing.Color.Black;
            this.grpMagneticFraud.Location = new System.Drawing.Point(54, 110);
            this.grpMagneticFraud.Name = "grpMagneticFraud";
            this.grpMagneticFraud.Size = new System.Drawing.Size(390, 61);
            this.grpMagneticFraud.TabIndex = 0;
            this.grpMagneticFraud.TabStop = false;
            // 
            // chkMagnetCalibration
            // 
            this.chkMagnetCalibration.AutoSize = true;
            this.chkMagnetCalibration.Checked = true;
            this.chkMagnetCalibration.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMagnetCalibration.Enabled = false;
            this.chkMagnetCalibration.Location = new System.Drawing.Point(85, 27);
            this.chkMagnetCalibration.Name = "chkMagnetCalibration";
            this.chkMagnetCalibration.Size = new System.Drawing.Size(151, 17);
            this.chkMagnetCalibration.TabIndex = 28;
            this.chkMagnetCalibration.Text = "AC/DC Magnet Calibration";
            this.chkMagnetCalibration.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tabControlWriteCommand);
            this.groupBox1.Location = new System.Drawing.Point(207, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(508, 393);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            // 
            // tabControlWriteCommand
            // 
            this.tabControlWriteCommand.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.tabControlWriteCommand.Controls.Add(this.tabPageMeterID);
            this.tabControlWriteCommand.Controls.Add(this.tabPagePCBAID);
            this.tabControlWriteCommand.Controls.Add(this.tabPageMeterPassword);
            this.tabControlWriteCommand.Controls.Add(this.tabPageMeterRTC);
            this.tabControlWriteCommand.Controls.Add(this.tabPageResetFrauds);
            this.tabControlWriteCommand.Controls.Add(this.tabPageResetStoredValue);
            this.tabControlWriteCommand.Controls.Add(this.tabPageResetMDBilling);
            this.tabControlWriteCommand.Controls.Add(this.tabPageSetDemandID);
            this.tabControlWriteCommand.Controls.Add(this.tabPageSetBillingDateTime);
            this.tabControlWriteCommand.Controls.Add(this.tabPageWriteManufacturingdata);
            this.tabControlWriteCommand.Controls.Add(this.tabPageSoftwareLocks);
            this.tabControlWriteCommand.Controls.Add(this.tabPageMagnetCalibration);
            this.tabControlWriteCommand.Location = new System.Drawing.Point(3, 16);
            this.tabControlWriteCommand.Name = "tabControlWriteCommand";
            this.tabControlWriteCommand.SelectedIndex = 0;
            this.tabControlWriteCommand.Size = new System.Drawing.Size(501, 373);
            this.tabControlWriteCommand.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControlWriteCommand.TabIndex = 0;
            // 
            // tabPageMeterID
            // 
            this.tabPageMeterID.Controls.Add(this.label6);
            this.tabPageMeterID.Controls.Add(this.grpSerialNumber);
            this.tabPageMeterID.Location = new System.Drawing.Point(4, 25);
            this.tabPageMeterID.Name = "tabPageMeterID";
            this.tabPageMeterID.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageMeterID.Size = new System.Drawing.Size(493, 344);
            this.tabPageMeterID.TabIndex = 1;
            this.tabPageMeterID.Text = "Meter ID";
            this.tabPageMeterID.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DarkRed;
            this.label6.Location = new System.Drawing.Point(154, 10);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(175, 16);
            this.label6.TabIndex = 41;
            this.label6.Text = "Meter ID Communication";
            // 
            // grpSerialNumber
            // 
            this.grpSerialNumber.Controls.Add(this.txtMeterSerialNo);
            this.grpSerialNumber.Controls.Add(this.lblMeterSNo);
            this.grpSerialNumber.ForeColor = System.Drawing.Color.Black;
            this.grpSerialNumber.Location = new System.Drawing.Point(90, 106);
            this.grpSerialNumber.Name = "grpSerialNumber";
            this.grpSerialNumber.Size = new System.Drawing.Size(291, 65);
            this.grpSerialNumber.TabIndex = 40;
            this.grpSerialNumber.TabStop = false;
            this.grpSerialNumber.Text = "Meter ID";
            // 
            // txtMeterSerialNo
            // 
            this.txtMeterSerialNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMeterSerialNo.Location = new System.Drawing.Point(116, 26);
            this.txtMeterSerialNo.MaxLength = 16;
            this.txtMeterSerialNo.Name = "txtMeterSerialNo";
            this.txtMeterSerialNo.Size = new System.Drawing.Size(154, 20);
            this.txtMeterSerialNo.TabIndex = 2;
            this.txtMeterSerialNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMeterSerialNo_KeyPress);
            // 
            // lblMeterSNo
            // 
            this.lblMeterSNo.AutoSize = true;
            this.lblMeterSNo.Location = new System.Drawing.Point(27, 29);
            this.lblMeterSNo.Name = "lblMeterSNo";
            this.lblMeterSNo.Size = new System.Drawing.Size(48, 13);
            this.lblMeterSNo.TabIndex = 0;
            this.lblMeterSNo.Text = "Meter ID";
            // 
            // tabPagePCBAID
            // 
            this.tabPagePCBAID.Controls.Add(this.label7);
            this.tabPagePCBAID.Controls.Add(this.groupBox2);
            this.tabPagePCBAID.Location = new System.Drawing.Point(4, 25);
            this.tabPagePCBAID.Name = "tabPagePCBAID";
            this.tabPagePCBAID.Size = new System.Drawing.Size(493, 344);
            this.tabPagePCBAID.TabIndex = 2;
            this.tabPagePCBAID.Text = "Meter PCBA ID";
            this.tabPagePCBAID.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.DarkRed;
            this.label7.Location = new System.Drawing.Point(154, 10);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(219, 16);
            this.label7.TabIndex = 42;
            this.label7.Text = "Meter PCBA ID Communication";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtPCBSNo);
            this.groupBox2.Controls.Add(this.lblPCBSNo);
            this.groupBox2.ForeColor = System.Drawing.Color.Black;
            this.groupBox2.Location = new System.Drawing.Point(90, 106);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(291, 65);
            this.groupBox2.TabIndex = 40;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "PCBA ID";
            // 
            // txtPCBSNo
            // 
            this.txtPCBSNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPCBSNo.Location = new System.Drawing.Point(116, 26);
            this.txtPCBSNo.MaxLength = 10;
            this.txtPCBSNo.Name = "txtPCBSNo";
            this.txtPCBSNo.Size = new System.Drawing.Size(154, 20);
            this.txtPCBSNo.TabIndex = 3;
            this.txtPCBSNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPCBSNo_KeyPress);
            // 
            // lblPCBSNo
            // 
            this.lblPCBSNo.AutoSize = true;
            this.lblPCBSNo.Location = new System.Drawing.Point(27, 29);
            this.lblPCBSNo.Name = "lblPCBSNo";
            this.lblPCBSNo.Size = new System.Drawing.Size(49, 13);
            this.lblPCBSNo.TabIndex = 1;
            this.lblPCBSNo.Text = "PCBA ID";
            // 
            // tabPageMeterPassword
            // 
            this.tabPageMeterPassword.Controls.Add(this.label8);
            this.tabPageMeterPassword.Controls.Add(this.grpMeterPassword);
            this.tabPageMeterPassword.Location = new System.Drawing.Point(4, 25);
            this.tabPageMeterPassword.Name = "tabPageMeterPassword";
            this.tabPageMeterPassword.Size = new System.Drawing.Size(493, 344);
            this.tabPageMeterPassword.TabIndex = 3;
            this.tabPageMeterPassword.Text = "Meter Password";
            this.tabPageMeterPassword.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.DarkRed;
            this.label8.Location = new System.Drawing.Point(154, 10);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(228, 16);
            this.label8.TabIndex = 42;
            this.label8.Text = "Meter Password Communication";
            // 
            // grpMeterPassword
            // 
            this.grpMeterPassword.Controls.Add(this.txtMeterPassword);
            this.grpMeterPassword.Controls.Add(this.lblPassword);
            this.grpMeterPassword.Location = new System.Drawing.Point(90, 106);
            this.grpMeterPassword.Name = "grpMeterPassword";
            this.grpMeterPassword.Size = new System.Drawing.Size(291, 65);
            this.grpMeterPassword.TabIndex = 2;
            this.grpMeterPassword.TabStop = false;
            this.grpMeterPassword.Text = "Meter Password";
            // 
            // txtMeterPassword
            // 
            this.txtMeterPassword.Location = new System.Drawing.Point(116, 26);
            this.txtMeterPassword.MaxLength = 8;
            this.txtMeterPassword.Name = "txtMeterPassword";
            this.txtMeterPassword.Size = new System.Drawing.Size(154, 20);
            this.txtMeterPassword.TabIndex = 8;
            this.txtMeterPassword.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMeterPassword_KeyPress);
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblPassword.Location = new System.Drawing.Point(27, 29);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(83, 13);
            this.lblPassword.TabIndex = 9;
            this.lblPassword.Text = "Meter Password";
            // 
            // tabPageMeterRTC
            // 
            this.tabPageMeterRTC.Controls.Add(this.label10);
            this.tabPageMeterRTC.Controls.Add(this.groupBox3);
            this.tabPageMeterRTC.Location = new System.Drawing.Point(4, 25);
            this.tabPageMeterRTC.Name = "tabPageMeterRTC";
            this.tabPageMeterRTC.Size = new System.Drawing.Size(493, 344);
            this.tabPageMeterRTC.TabIndex = 4;
            this.tabPageMeterRTC.Text = "Meter RTC";
            this.tabPageMeterRTC.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.DarkRed;
            this.label10.Location = new System.Drawing.Point(154, 10);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(191, 16);
            this.label10.TabIndex = 42;
            this.label10.Text = "Meter RTC Communication";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.rdManualRTC);
            this.groupBox3.Controls.Add(this.dGVReadRTC);
            this.groupBox3.Controls.Add(this.dtpicMeterRTC);
            this.groupBox3.Controls.Add(this.rdAutoRTC);
            this.groupBox3.Location = new System.Drawing.Point(87, 29);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(332, 288);
            this.groupBox3.TabIndex = 15;
            this.groupBox3.TabStop = false;
            // 
            // rdManualRTC
            // 
            this.rdManualRTC.AutoSize = true;
            this.rdManualRTC.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdManualRTC.Location = new System.Drawing.Point(234, 19);
            this.rdManualRTC.Name = "rdManualRTC";
            this.rdManualRTC.Size = new System.Drawing.Size(73, 19);
            this.rdManualRTC.TabIndex = 14;
            this.rdManualRTC.TabStop = true;
            this.rdManualRTC.Text = "Manual";
            this.rdManualRTC.UseVisualStyleBackColor = true;
            this.rdManualRTC.CheckedChanged += new System.EventHandler(this.rdManualRTC_CheckedChanged);
            // 
            // dGVReadRTC
            // 
            this.dGVReadRTC.AllowUserToAddRows = false;
            this.dGVReadRTC.AllowUserToDeleteRows = false;
            this.dGVReadRTC.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVReadRTC.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSNo,
            this.colRTC});
            this.dGVReadRTC.Location = new System.Drawing.Point(15, 44);
            this.dGVReadRTC.Name = "dGVReadRTC";
            this.dGVReadRTC.ReadOnly = true;
            this.dGVReadRTC.Size = new System.Drawing.Size(305, 238);
            this.dGVReadRTC.TabIndex = 13;
            // 
            // colSNo
            // 
            this.colSNo.HeaderText = "S.No.";
            this.colSNo.Name = "colSNo";
            this.colSNo.ReadOnly = true;
            this.colSNo.Width = 80;
            // 
            // colRTC
            // 
            this.colRTC.HeaderText = "Real Time Clock";
            this.colRTC.Name = "colRTC";
            this.colRTC.ReadOnly = true;
            this.colRTC.Width = 175;
            // 
            // dtpicMeterRTC
            // 
            this.dtpicMeterRTC.CustomFormat = "dd/MM/yy  HH:mm:ss";
            this.dtpicMeterRTC.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpicMeterRTC.Location = new System.Drawing.Point(15, 17);
            this.dtpicMeterRTC.Name = "dtpicMeterRTC";
            this.dtpicMeterRTC.Size = new System.Drawing.Size(131, 20);
            this.dtpicMeterRTC.TabIndex = 15;
            // 
            // rdAutoRTC
            // 
            this.rdAutoRTC.AutoSize = true;
            this.rdAutoRTC.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdAutoRTC.Location = new System.Drawing.Point(161, 18);
            this.rdAutoRTC.Name = "rdAutoRTC";
            this.rdAutoRTC.Size = new System.Drawing.Size(53, 19);
            this.rdAutoRTC.TabIndex = 13;
            this.rdAutoRTC.TabStop = true;
            this.rdAutoRTC.Text = "Auto";
            this.rdAutoRTC.UseVisualStyleBackColor = true;
            this.rdAutoRTC.CheckedChanged += new System.EventHandler(this.rdAutoRTC_CheckedChanged);
            // 
            // tabPageResetFrauds
            // 
            this.tabPageResetFrauds.Controls.Add(this.label14);
            this.tabPageResetFrauds.Controls.Add(this.chk_ResetFraudsAll);
            this.tabPageResetFrauds.Controls.Add(this.grpResetFraud);
            this.tabPageResetFrauds.Location = new System.Drawing.Point(4, 25);
            this.tabPageResetFrauds.Name = "tabPageResetFrauds";
            this.tabPageResetFrauds.Size = new System.Drawing.Size(493, 344);
            this.tabPageResetFrauds.TabIndex = 5;
            this.tabPageResetFrauds.Text = "Reset Frauds";
            this.tabPageResetFrauds.UseVisualStyleBackColor = true;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.DarkRed;
            this.label14.Location = new System.Drawing.Point(154, 10);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(101, 16);
            this.label14.TabIndex = 42;
            this.label14.Text = "Reset Frauds";
            // 
            // chk_ResetFraudsAll
            // 
            this.chk_ResetFraudsAll.AutoSize = true;
            this.chk_ResetFraudsAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_ResetFraudsAll.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.chk_ResetFraudsAll.Location = new System.Drawing.Point(173, 44);
            this.chk_ResetFraudsAll.Name = "chk_ResetFraudsAll";
            this.chk_ResetFraudsAll.Size = new System.Drawing.Size(86, 19);
            this.chk_ResetFraudsAll.TabIndex = 31;
            this.chk_ResetFraudsAll.Text = "Select All";
            this.chk_ResetFraudsAll.UseVisualStyleBackColor = true;
            this.chk_ResetFraudsAll.CheckedChanged += new System.EventHandler(this.chk_ResetFraudsAll_CheckedChanged);
            // 
            // grpResetFraud
            // 
            this.grpResetFraud.Controls.Add(this.chk_TransLog);
            this.grpResetFraud.Controls.Add(this.chk_reversefraud);
            this.grpResetFraud.Controls.Add(this.chk_SingleWire);
            this.grpResetFraud.Controls.Add(this.chk_earthfraud);
            this.grpResetFraud.Controls.Add(this.chk_magnetfraud);
            this.grpResetFraud.Controls.Add(this.chk_powerFail);
            this.grpResetFraud.Controls.Add(this.chk_NeuDisturb);
            this.grpResetFraud.Controls.Add(this.chk_Casetamper);
            this.grpResetFraud.Location = new System.Drawing.Point(28, 59);
            this.grpResetFraud.Name = "grpResetFraud";
            this.grpResetFraud.Size = new System.Drawing.Size(432, 134);
            this.grpResetFraud.TabIndex = 16;
            this.grpResetFraud.TabStop = false;
            // 
            // chk_TransLog
            // 
            this.chk_TransLog.AutoSize = true;
            this.chk_TransLog.Location = new System.Drawing.Point(226, 96);
            this.chk_TransLog.Name = "chk_TransLog";
            this.chk_TransLog.Size = new System.Drawing.Size(134, 17);
            this.chk_TransLog.TabIndex = 28;
            this.chk_TransLog.Text = "Reset Transaction Log";
            this.chk_TransLog.UseVisualStyleBackColor = true;
            // 
            // chk_reversefraud
            // 
            this.chk_reversefraud.AutoSize = true;
            this.chk_reversefraud.Location = new System.Drawing.Point(226, 73);
            this.chk_reversefraud.Name = "chk_reversefraud";
            this.chk_reversefraud.Size = new System.Drawing.Size(127, 17);
            this.chk_reversefraud.TabIndex = 25;
            this.chk_reversefraud.Text = "Reset Reverse Fraud";
            this.chk_reversefraud.UseVisualStyleBackColor = true;
            // 
            // chk_SingleWire
            // 
            this.chk_SingleWire.AutoSize = true;
            this.chk_SingleWire.Location = new System.Drawing.Point(25, 73);
            this.chk_SingleWire.Name = "chk_SingleWire";
            this.chk_SingleWire.Size = new System.Drawing.Size(138, 17);
            this.chk_SingleWire.TabIndex = 17;
            this.chk_SingleWire.Text = "Reset Single Wire fraud";
            this.chk_SingleWire.UseVisualStyleBackColor = true;
            // 
            // chk_earthfraud
            // 
            this.chk_earthfraud.AutoSize = true;
            this.chk_earthfraud.Location = new System.Drawing.Point(226, 50);
            this.chk_earthfraud.Name = "chk_earthfraud";
            this.chk_earthfraud.Size = new System.Drawing.Size(112, 17);
            this.chk_earthfraud.TabIndex = 16;
            this.chk_earthfraud.Text = "Reset Earth Fraud";
            this.chk_earthfraud.UseVisualStyleBackColor = true;
            // 
            // chk_magnetfraud
            // 
            this.chk_magnetfraud.AutoSize = true;
            this.chk_magnetfraud.Location = new System.Drawing.Point(226, 26);
            this.chk_magnetfraud.Name = "chk_magnetfraud";
            this.chk_magnetfraud.Size = new System.Drawing.Size(134, 17);
            this.chk_magnetfraud.TabIndex = 15;
            this.chk_magnetfraud.Text = "Reset Magnetic Fraud ";
            this.chk_magnetfraud.UseVisualStyleBackColor = true;
            // 
            // chk_powerFail
            // 
            this.chk_powerFail.AutoSize = true;
            this.chk_powerFail.Location = new System.Drawing.Point(25, 97);
            this.chk_powerFail.Name = "chk_powerFail";
            this.chk_powerFail.Size = new System.Drawing.Size(142, 17);
            this.chk_powerFail.TabIndex = 14;
            this.chk_powerFail.Text = "Reset Power Fail Counts";
            this.chk_powerFail.UseVisualStyleBackColor = true;
            // 
            // chk_NeuDisturb
            // 
            this.chk_NeuDisturb.AutoSize = true;
            this.chk_NeuDisturb.Location = new System.Drawing.Point(25, 50);
            this.chk_NeuDisturb.Name = "chk_NeuDisturb";
            this.chk_NeuDisturb.Size = new System.Drawing.Size(127, 17);
            this.chk_NeuDisturb.TabIndex = 13;
            this.chk_NeuDisturb.Text = "Reset Neutral Disturb";
            this.chk_NeuDisturb.UseVisualStyleBackColor = true;
            // 
            // chk_Casetamper
            // 
            this.chk_Casetamper.AutoSize = true;
            this.chk_Casetamper.Location = new System.Drawing.Point(25, 26);
            this.chk_Casetamper.Name = "chk_Casetamper";
            this.chk_Casetamper.Size = new System.Drawing.Size(120, 17);
            this.chk_Casetamper.TabIndex = 12;
            this.chk_Casetamper.Text = "Reset Case Tamper";
            this.chk_Casetamper.UseVisualStyleBackColor = true;
            // 
            // tabPageResetStoredValue
            // 
            this.tabPageResetStoredValue.Controls.Add(this.label15);
            this.tabPageResetStoredValue.Controls.Add(this.chkResetStoredValueALL);
            this.tabPageResetStoredValue.Controls.Add(this.grpResetStoredValue);
            this.tabPageResetStoredValue.Location = new System.Drawing.Point(4, 25);
            this.tabPageResetStoredValue.Name = "tabPageResetStoredValue";
            this.tabPageResetStoredValue.Size = new System.Drawing.Size(493, 344);
            this.tabPageResetStoredValue.TabIndex = 6;
            this.tabPageResetStoredValue.Text = "Reset Stored Value";
            this.tabPageResetStoredValue.UseVisualStyleBackColor = true;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.DarkRed;
            this.label15.Location = new System.Drawing.Point(154, 10);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(151, 16);
            this.label15.TabIndex = 42;
            this.label15.Text = "Resets Stored Value";
            // 
            // chkResetStoredValueALL
            // 
            this.chkResetStoredValueALL.AutoSize = true;
            this.chkResetStoredValueALL.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkResetStoredValueALL.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.chkResetStoredValueALL.Location = new System.Drawing.Point(173, 44);
            this.chkResetStoredValueALL.Name = "chkResetStoredValueALL";
            this.chkResetStoredValueALL.Size = new System.Drawing.Size(86, 19);
            this.chkResetStoredValueALL.TabIndex = 35;
            this.chkResetStoredValueALL.Text = "Select All";
            this.chkResetStoredValueALL.UseVisualStyleBackColor = true;
            this.chkResetStoredValueALL.CheckedChanged += new System.EventHandler(this.chkResetStoredValueALL_CheckedChanged);
            // 
            // grpResetStoredValue
            // 
            this.grpResetStoredValue.Controls.Add(this.chkresetlobatt);
            this.grpResetStoredValue.Controls.Add(this.chk_DailyProfile);
            this.grpResetStoredValue.Controls.Add(this.chkLoadSurvey);
            this.grpResetStoredValue.Controls.Add(this.chk_StoredValue);
            this.grpResetStoredValue.Location = new System.Drawing.Point(28, 59);
            this.grpResetStoredValue.Name = "grpResetStoredValue";
            this.grpResetStoredValue.Size = new System.Drawing.Size(432, 134);
            this.grpResetStoredValue.TabIndex = 34;
            this.grpResetStoredValue.TabStop = false;
            // 
            // chkresetlobatt
            // 
            this.chkresetlobatt.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.chkresetlobatt.AutoSize = true;
            this.chkresetlobatt.Location = new System.Drawing.Point(226, 50);
            this.chkresetlobatt.Name = "chkresetlobatt";
            this.chkresetlobatt.Size = new System.Drawing.Size(99, 17);
            this.chkresetlobatt.TabIndex = 29;
            this.chkresetlobatt.Text = "Reset Low Batt";
            this.chkresetlobatt.UseVisualStyleBackColor = true;
            // 
            // chk_DailyProfile
            // 
            this.chk_DailyProfile.AutoSize = true;
            this.chk_DailyProfile.Location = new System.Drawing.Point(226, 26);
            this.chk_DailyProfile.Name = "chk_DailyProfile";
            this.chk_DailyProfile.Size = new System.Drawing.Size(116, 17);
            this.chk_DailyProfile.TabIndex = 28;
            this.chk_DailyProfile.Text = "Reset Daily Survey";
            this.chk_DailyProfile.UseVisualStyleBackColor = true;
            // 
            // chkLoadSurvey
            // 
            this.chkLoadSurvey.AutoSize = true;
            this.chkLoadSurvey.Location = new System.Drawing.Point(25, 50);
            this.chkLoadSurvey.Name = "chkLoadSurvey";
            this.chkLoadSurvey.Size = new System.Drawing.Size(117, 17);
            this.chkLoadSurvey.TabIndex = 27;
            this.chkLoadSurvey.Text = "Reset Load Survey";
            this.chkLoadSurvey.UseVisualStyleBackColor = true;
            // 
            // chk_StoredValue
            // 
            this.chk_StoredValue.AutoSize = true;
            this.chk_StoredValue.Location = new System.Drawing.Point(25, 26);
            this.chk_StoredValue.Name = "chk_StoredValue";
            this.chk_StoredValue.Size = new System.Drawing.Size(167, 17);
            this.chk_StoredValue.TabIndex = 26;
            this.chk_StoredValue.Text = "Reset Energy and Billing Data";
            this.chk_StoredValue.UseVisualStyleBackColor = true;
            // 
            // tabPageResetMDBilling
            // 
            this.tabPageResetMDBilling.Controls.Add(this.label16);
            this.tabPageResetMDBilling.Controls.Add(this.groupBox4);
            this.tabPageResetMDBilling.Location = new System.Drawing.Point(4, 25);
            this.tabPageResetMDBilling.Name = "tabPageResetMDBilling";
            this.tabPageResetMDBilling.Size = new System.Drawing.Size(493, 344);
            this.tabPageResetMDBilling.TabIndex = 7;
            this.tabPageResetMDBilling.Text = "Reset MD/Billing";
            this.tabPageResetMDBilling.UseVisualStyleBackColor = true;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.DarkRed;
            this.label16.Location = new System.Drawing.Point(154, 10);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(128, 16);
            this.label16.TabIndex = 42;
            this.label16.Text = "Reset MD/ Billing";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.chkResetMDBilling);
            this.groupBox4.ForeColor = System.Drawing.Color.Black;
            this.groupBox4.Location = new System.Drawing.Point(54, 110);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(390, 61);
            this.groupBox4.TabIndex = 1;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Reset MD/Billing";
            // 
            // chkResetMDBilling
            // 
            this.chkResetMDBilling.AutoSize = true;
            this.chkResetMDBilling.Checked = true;
            this.chkResetMDBilling.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkResetMDBilling.Enabled = false;
            this.chkResetMDBilling.Location = new System.Drawing.Point(85, 27);
            this.chkResetMDBilling.Name = "chkResetMDBilling";
            this.chkResetMDBilling.Size = new System.Drawing.Size(109, 17);
            this.chkResetMDBilling.TabIndex = 28;
            this.chkResetMDBilling.Text = "Reset MD/ Billing";
            this.chkResetMDBilling.UseVisualStyleBackColor = true;
            // 
            // tabPageSetDemandID
            // 
            this.tabPageSetDemandID.Controls.Add(this.label17);
            this.tabPageSetDemandID.Controls.Add(this.grpIntegration);
            this.tabPageSetDemandID.Location = new System.Drawing.Point(4, 25);
            this.tabPageSetDemandID.Name = "tabPageSetDemandID";
            this.tabPageSetDemandID.Size = new System.Drawing.Size(493, 344);
            this.tabPageSetDemandID.TabIndex = 10;
            this.tabPageSetDemandID.Text = "Set Demand IP";
            this.tabPageSetDemandID.UseVisualStyleBackColor = true;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.DarkRed;
            this.label17.Location = new System.Drawing.Point(154, 10);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(111, 16);
            this.label17.TabIndex = 42;
            this.label17.Text = "Set Demand IP";
            // 
            // grpIntegration
            // 
            this.grpIntegration.Controls.Add(this.cmbStoredMDValues);
            this.grpIntegration.Controls.Add(this.lblStoredValues);
            this.grpIntegration.Controls.Add(this.rdInterval60);
            this.grpIntegration.Controls.Add(this.rdInterval30);
            this.grpIntegration.Controls.Add(this.rdInterval15);
            this.grpIntegration.ForeColor = System.Drawing.Color.Black;
            this.grpIntegration.Location = new System.Drawing.Point(54, 110);
            this.grpIntegration.Name = "grpIntegration";
            this.grpIntegration.Size = new System.Drawing.Size(390, 61);
            this.grpIntegration.TabIndex = 25;
            this.grpIntegration.TabStop = false;
            this.grpIntegration.Text = "Integration Period";
            // 
            // cmbStoredMDValues
            // 
            this.cmbStoredMDValues.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStoredMDValues.FormattingEnabled = true;
            this.cmbStoredMDValues.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12"});
            this.cmbStoredMDValues.Location = new System.Drawing.Point(185, 75);
            this.cmbStoredMDValues.Name = "cmbStoredMDValues";
            this.cmbStoredMDValues.Size = new System.Drawing.Size(64, 21);
            this.cmbStoredMDValues.TabIndex = 26;
            this.cmbStoredMDValues.Visible = false;
            // 
            // lblStoredValues
            // 
            this.lblStoredValues.AutoSize = true;
            this.lblStoredValues.Location = new System.Drawing.Point(30, 78);
            this.lblStoredValues.Name = "lblStoredValues";
            this.lblStoredValues.Size = new System.Drawing.Size(122, 13);
            this.lblStoredValues.TabIndex = 25;
            this.lblStoredValues.Text = "Number of stored values";
            this.lblStoredValues.Visible = false;
            // 
            // rdInterval60
            // 
            this.rdInterval60.AutoSize = true;
            this.rdInterval60.Enabled = false;
            this.rdInterval60.Location = new System.Drawing.Point(228, 29);
            this.rdInterval60.Name = "rdInterval60";
            this.rdInterval60.Size = new System.Drawing.Size(76, 17);
            this.rdInterval60.TabIndex = 2;
            this.rdInterval60.Text = "60 minutes";
            this.rdInterval60.UseVisualStyleBackColor = true;
            // 
            // rdInterval30
            // 
            this.rdInterval30.AutoSize = true;
            this.rdInterval30.Location = new System.Drawing.Point(137, 29);
            this.rdInterval30.Name = "rdInterval30";
            this.rdInterval30.Size = new System.Drawing.Size(76, 17);
            this.rdInterval30.TabIndex = 1;
            this.rdInterval30.Text = "30 minutes";
            this.rdInterval30.UseVisualStyleBackColor = true;
            // 
            // rdInterval15
            // 
            this.rdInterval15.AutoSize = true;
            this.rdInterval15.Location = new System.Drawing.Point(44, 29);
            this.rdInterval15.Name = "rdInterval15";
            this.rdInterval15.Size = new System.Drawing.Size(76, 17);
            this.rdInterval15.TabIndex = 0;
            this.rdInterval15.Text = "15 minutes";
            this.rdInterval15.UseVisualStyleBackColor = true;
            // 
            // tabPageSetBillingDateTime
            // 
            this.tabPageSetBillingDateTime.Controls.Add(this.label18);
            this.tabPageSetBillingDateTime.Controls.Add(this.groupBox5);
            this.tabPageSetBillingDateTime.Location = new System.Drawing.Point(4, 25);
            this.tabPageSetBillingDateTime.Name = "tabPageSetBillingDateTime";
            this.tabPageSetBillingDateTime.Size = new System.Drawing.Size(493, 344);
            this.tabPageSetBillingDateTime.TabIndex = 11;
            this.tabPageSetBillingDateTime.Text = "Set Billing Date && Time";
            this.tabPageSetBillingDateTime.UseVisualStyleBackColor = true;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.DarkRed;
            this.label18.Location = new System.Drawing.Point(154, 10);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(211, 16);
            this.label18.TabIndex = 42;
            this.label18.Text = "Set Billing Date Time && Cycle";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.groupBox6);
            this.groupBox5.Controls.Add(this.pnProgrammableBilling);
            this.groupBox5.Controls.Add(this.label9);
            this.groupBox5.Controls.Add(this.rdProgBilling);
            this.groupBox5.Controls.Add(this.rdAutoBilling);
            this.groupBox5.ForeColor = System.Drawing.Color.Black;
            this.groupBox5.Location = new System.Drawing.Point(47, 65);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(398, 190);
            this.groupBox5.TabIndex = 29;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Billing Type";
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.rd_everyMonth);
            this.groupBox6.Controls.Add(this.rd_oddMonth);
            this.groupBox6.Controls.Add(this.rd_EvenMonth);
            this.groupBox6.Location = new System.Drawing.Point(13, 131);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(363, 47);
            this.groupBox6.TabIndex = 32;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Bill Cycle";
            // 
            // rd_everyMonth
            // 
            this.rd_everyMonth.AutoSize = true;
            this.rd_everyMonth.Location = new System.Drawing.Point(264, 19);
            this.rd_everyMonth.Name = "rd_everyMonth";
            this.rd_everyMonth.Size = new System.Drawing.Size(84, 17);
            this.rd_everyMonth.TabIndex = 37;
            this.rd_everyMonth.Text = "Every month";
            this.rd_everyMonth.UseVisualStyleBackColor = true;
            // 
            // rd_oddMonth
            // 
            this.rd_oddMonth.AutoSize = true;
            this.rd_oddMonth.Location = new System.Drawing.Point(151, 19);
            this.rd_oddMonth.Name = "rd_oddMonth";
            this.rd_oddMonth.Size = new System.Drawing.Size(103, 17);
            this.rd_oddMonth.TabIndex = 36;
            this.rd_oddMonth.Text = "Bi Monthly - Odd";
            this.rd_oddMonth.UseVisualStyleBackColor = true;
            // 
            // rd_EvenMonth
            // 
            this.rd_EvenMonth.AutoSize = true;
            this.rd_EvenMonth.Location = new System.Drawing.Point(37, 19);
            this.rd_EvenMonth.Name = "rd_EvenMonth";
            this.rd_EvenMonth.Size = new System.Drawing.Size(108, 17);
            this.rd_EvenMonth.TabIndex = 35;
            this.rd_EvenMonth.Text = "Bi Monthly - Even";
            this.rd_EvenMonth.UseVisualStyleBackColor = true;
            // 
            // pnProgrammableBilling
            // 
            this.pnProgrammableBilling.Controls.Add(this.label12);
            this.pnProgrammableBilling.Controls.Add(this.label13);
            this.pnProgrammableBilling.Controls.Add(this.label11);
            this.pnProgrammableBilling.Controls.Add(this.cmbBillHour);
            this.pnProgrammableBilling.Controls.Add(this.cmbBillMin);
            this.pnProgrammableBilling.Controls.Add(this.cmbBillDate);
            this.pnProgrammableBilling.Location = new System.Drawing.Point(42, 61);
            this.pnProgrammableBilling.Name = "pnProgrammableBilling";
            this.pnProgrammableBilling.Size = new System.Drawing.Size(319, 64);
            this.pnProgrammableBilling.TabIndex = 31;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(133, 7);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(30, 13);
            this.label12.TabIndex = 34;
            this.label12.Text = "Hour";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(204, 7);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(39, 13);
            this.label13.TabIndex = 36;
            this.label13.Text = "Minute";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(59, 7);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(30, 13);
            this.label11.TabIndex = 32;
            this.label11.Text = "Date";
            // 
            // cmbBillHour
            // 
            this.cmbBillHour.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBillHour.FormattingEnabled = true;
            this.cmbBillHour.Items.AddRange(new object[] {
            "00",
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23"});
            this.cmbBillHour.Location = new System.Drawing.Point(116, 23);
            this.cmbBillHour.Name = "cmbBillHour";
            this.cmbBillHour.Size = new System.Drawing.Size(62, 21);
            this.cmbBillHour.TabIndex = 35;
            // 
            // cmbBillMin
            // 
            this.cmbBillMin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBillMin.FormattingEnabled = true;
            this.cmbBillMin.Items.AddRange(new object[] {
            "00",
            "05",
            "10",
            "15",
            "20",
            "25",
            "30",
            "35",
            "40",
            "45",
            "50",
            "55"});
            this.cmbBillMin.Location = new System.Drawing.Point(191, 23);
            this.cmbBillMin.Name = "cmbBillMin";
            this.cmbBillMin.Size = new System.Drawing.Size(62, 21);
            this.cmbBillMin.TabIndex = 37;
            // 
            // cmbBillDate
            // 
            this.cmbBillDate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBillDate.FormattingEnabled = true;
            this.cmbBillDate.Items.AddRange(new object[] {
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23",
            "24",
            "25",
            "26",
            "27",
            "28"});
            this.cmbBillDate.Location = new System.Drawing.Point(42, 23);
            this.cmbBillDate.Name = "cmbBillDate";
            this.cmbBillDate.Size = new System.Drawing.Size(62, 21);
            this.cmbBillDate.TabIndex = 33;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(39, 31);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(73, 26);
            this.label9.TabIndex = 27;
            this.label9.Text = "Type of Billing\r\n\r\n";
            // 
            // rdProgBilling
            // 
            this.rdProgBilling.AutoSize = true;
            this.rdProgBilling.Location = new System.Drawing.Point(266, 29);
            this.rdProgBilling.Name = "rdProgBilling";
            this.rdProgBilling.Size = new System.Drawing.Size(95, 17);
            this.rdProgBilling.TabIndex = 27;
            this.rdProgBilling.Text = "Programmable ";
            this.rdProgBilling.UseVisualStyleBackColor = true;
            this.rdProgBilling.CheckedChanged += new System.EventHandler(this.rdProgBilling_CheckedChanged);
            // 
            // rdAutoBilling
            // 
            this.rdAutoBilling.AutoSize = true;
            this.rdAutoBilling.Location = new System.Drawing.Point(117, 29);
            this.rdAutoBilling.Name = "rdAutoBilling";
            this.rdAutoBilling.Size = new System.Drawing.Size(143, 17);
            this.rdAutoBilling.TabIndex = 1;
            this.rdAutoBilling.Text = "Automatic (at month end)";
            this.rdAutoBilling.UseVisualStyleBackColor = true;
            this.rdAutoBilling.CheckedChanged += new System.EventHandler(this.rdAutoBilling_CheckedChanged);
            // 
            // tabPageWriteManufacturingdata
            // 
            this.tabPageWriteManufacturingdata.Controls.Add(this.label19);
            this.tabPageWriteManufacturingdata.Controls.Add(this.grp_collection);
            this.tabPageWriteManufacturingdata.Location = new System.Drawing.Point(4, 25);
            this.tabPageWriteManufacturingdata.Name = "tabPageWriteManufacturingdata";
            this.tabPageWriteManufacturingdata.Size = new System.Drawing.Size(493, 344);
            this.tabPageWriteManufacturingdata.TabIndex = 8;
            this.tabPageWriteManufacturingdata.Text = "Write Manufacturing data";
            this.tabPageWriteManufacturingdata.UseVisualStyleBackColor = true;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.Color.DarkRed;
            this.label19.Location = new System.Drawing.Point(154, 10);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(141, 16);
            this.label19.TabIndex = 45;
            this.label19.Text = "Manufacturing Data";
            // 
            // grp_collection
            // 
            this.grp_collection.Controls.Add(this.cmb_Vref);
            this.grp_collection.Controls.Add(this.cmb_Imax);
            this.grp_collection.Controls.Add(this.cmb_Ib);
            this.grp_collection.Controls.Add(this.chk_WriteMfgDate);
            this.grp_collection.Controls.Add(this.label5);
            this.grp_collection.Controls.Add(this.cmb_MeterType);
            this.grp_collection.Controls.Add(this.label4);
            this.grp_collection.Controls.Add(this.label3);
            this.grp_collection.Controls.Add(this.txt_MfgDate);
            this.grp_collection.Controls.Add(this.label2);
            this.grp_collection.Controls.Add(this.label1);
            this.grp_collection.Location = new System.Drawing.Point(50, 39);
            this.grp_collection.Name = "grp_collection";
            this.grp_collection.Size = new System.Drawing.Size(380, 216);
            this.grp_collection.TabIndex = 44;
            this.grp_collection.TabStop = false;
            this.grp_collection.Text = "Meter Details";
            // 
            // cmb_Vref
            // 
            this.cmb_Vref.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Vref.FormattingEnabled = true;
            this.cmb_Vref.Items.AddRange(new object[] {
            "230",
            "240"});
            this.cmb_Vref.Location = new System.Drawing.Point(208, 112);
            this.cmb_Vref.Name = "cmb_Vref";
            this.cmb_Vref.Size = new System.Drawing.Size(110, 21);
            this.cmb_Vref.TabIndex = 13;
            // 
            // cmb_Imax
            // 
            this.cmb_Imax.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Imax.FormattingEnabled = true;
            this.cmb_Imax.Items.AddRange(new object[] {
            "20",
            "30",
            "40",
            "60"});
            this.cmb_Imax.Location = new System.Drawing.Point(208, 85);
            this.cmb_Imax.Name = "cmb_Imax";
            this.cmb_Imax.Size = new System.Drawing.Size(110, 21);
            this.cmb_Imax.TabIndex = 12;
            // 
            // cmb_Ib
            // 
            this.cmb_Ib.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Ib.FormattingEnabled = true;
            this.cmb_Ib.Items.AddRange(new object[] {
            "5",
            "10"});
            this.cmb_Ib.Location = new System.Drawing.Point(208, 58);
            this.cmb_Ib.Name = "cmb_Ib";
            this.cmb_Ib.Size = new System.Drawing.Size(110, 21);
            this.cmb_Ib.TabIndex = 11;
            // 
            // chk_WriteMfgDate
            // 
            this.chk_WriteMfgDate.AutoSize = true;
            this.chk_WriteMfgDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_WriteMfgDate.Location = new System.Drawing.Point(143, 181);
            this.chk_WriteMfgDate.Name = "chk_WriteMfgDate";
            this.chk_WriteMfgDate.Size = new System.Drawing.Size(199, 17);
            this.chk_WriteMfgDate.TabIndex = 10;
            this.chk_WriteMfgDate.Text = "Write only Manufacturing Date";
            this.chk_WriteMfgDate.UseVisualStyleBackColor = true;
            this.chk_WriteMfgDate.CheckedChanged += new System.EventHandler(this.chk_WriteMfgDate_CheckedChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(55, 142);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(131, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "Meter Manufacturing Date";
            // 
            // cmb_MeterType
            // 
            this.cmb_MeterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_MeterType.FormattingEnabled = true;
            this.cmb_MeterType.Items.AddRange(new object[] {
            "E150 - Starlight",
            "Others"});
            this.cmb_MeterType.Location = new System.Drawing.Point(208, 29);
            this.cmb_MeterType.Name = "cmb_MeterType";
            this.cmb_MeterType.Size = new System.Drawing.Size(110, 21);
            this.cmb_MeterType.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(55, 115);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(26, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Vref";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(55, 88);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Meter Imax";
            // 
            // txt_MfgDate
            // 
            this.txt_MfgDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txt_MfgDate.Location = new System.Drawing.Point(208, 139);
            this.txt_MfgDate.Name = "txt_MfgDate";
            this.txt_MfgDate.ReadOnly = true;
            this.txt_MfgDate.Size = new System.Drawing.Size(110, 20);
            this.txt_MfgDate.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(55, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(16, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Ib";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(55, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Meter Type";
            // 
            // tabPageSoftwareLocks
            // 
            this.tabPageSoftwareLocks.Controls.Add(this.label20);
            this.tabPageSoftwareLocks.Controls.Add(this.cmbSoftwareLocktypeSelection);
            this.tabPageSoftwareLocks.Controls.Add(this.grpSoftwareLocks);
            this.tabPageSoftwareLocks.Location = new System.Drawing.Point(4, 25);
            this.tabPageSoftwareLocks.Name = "tabPageSoftwareLocks";
            this.tabPageSoftwareLocks.Size = new System.Drawing.Size(493, 344);
            this.tabPageSoftwareLocks.TabIndex = 9;
            this.tabPageSoftwareLocks.Text = "Software Locks";
            this.tabPageSoftwareLocks.UseVisualStyleBackColor = true;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.ForeColor = System.Drawing.Color.DarkRed;
            this.label20.Location = new System.Drawing.Point(154, 10);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(113, 16);
            this.label20.TabIndex = 42;
            this.label20.Text = "Software Locks";
            // 
            // cmbSoftwareLocktypeSelection
            // 
            this.cmbSoftwareLocktypeSelection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSoftwareLocktypeSelection.FormattingEnabled = true;
            this.cmbSoftwareLocktypeSelection.Items.AddRange(new object[] {
            "Lock All Parameters",
            "Lock Without Table",
            "Lock Without Table & Display",
            "Unlock"});
            this.cmbSoftwareLocktypeSelection.Location = new System.Drawing.Point(147, 45);
            this.cmbSoftwareLocktypeSelection.Name = "cmbSoftwareLocktypeSelection";
            this.cmbSoftwareLocktypeSelection.Size = new System.Drawing.Size(164, 21);
            this.cmbSoftwareLocktypeSelection.TabIndex = 33;
            this.cmbSoftwareLocktypeSelection.SelectedIndexChanged += new System.EventHandler(this.cmbSoftwareLocktypeSelection_SelectedIndexChanged);
            // 
            // grpSoftwareLocks
            // 
            this.grpSoftwareLocks.Controls.Add(this.chkLockTables);
            this.grpSoftwareLocks.Controls.Add(this.chkLockTamper);
            this.grpSoftwareLocks.Controls.Add(this.chkLockRegister);
            this.grpSoftwareLocks.Controls.Add(this.chkLockMeterID);
            this.grpSoftwareLocks.Controls.Add(this.chkLockCaliberation);
            this.grpSoftwareLocks.Controls.Add(this.chkLockReadout);
            this.grpSoftwareLocks.Controls.Add(this.chkLockdisplay);
            this.grpSoftwareLocks.Controls.Add(this.chkLockGeneral);
            this.grpSoftwareLocks.ForeColor = System.Drawing.Color.Black;
            this.grpSoftwareLocks.Location = new System.Drawing.Point(91, 72);
            this.grpSoftwareLocks.Name = "grpSoftwareLocks";
            this.grpSoftwareLocks.Size = new System.Drawing.Size(260, 136);
            this.grpSoftwareLocks.TabIndex = 32;
            this.grpSoftwareLocks.TabStop = false;
            this.grpSoftwareLocks.Text = "Read/Modify Locks";
            // 
            // chkLockTables
            // 
            this.chkLockTables.AutoSize = true;
            this.chkLockTables.Location = new System.Drawing.Point(162, 74);
            this.chkLockTables.Name = "chkLockTables";
            this.chkLockTables.Size = new System.Drawing.Size(58, 17);
            this.chkLockTables.TabIndex = 7;
            this.chkLockTables.Text = "Tables";
            this.chkLockTables.UseVisualStyleBackColor = true;
            // 
            // chkLockTamper
            // 
            this.chkLockTamper.AutoSize = true;
            this.chkLockTamper.Location = new System.Drawing.Point(162, 97);
            this.chkLockTamper.Name = "chkLockTamper";
            this.chkLockTamper.Size = new System.Drawing.Size(67, 17);
            this.chkLockTamper.TabIndex = 6;
            this.chkLockTamper.Text = "Tampers";
            this.chkLockTamper.UseVisualStyleBackColor = true;
            // 
            // chkLockRegister
            // 
            this.chkLockRegister.AutoSize = true;
            this.chkLockRegister.Location = new System.Drawing.Point(162, 51);
            this.chkLockRegister.Name = "chkLockRegister";
            this.chkLockRegister.Size = new System.Drawing.Size(65, 17);
            this.chkLockRegister.TabIndex = 5;
            this.chkLockRegister.Text = "Register";
            this.chkLockRegister.UseVisualStyleBackColor = true;
            // 
            // chkLockMeterID
            // 
            this.chkLockMeterID.AutoSize = true;
            this.chkLockMeterID.Location = new System.Drawing.Point(162, 28);
            this.chkLockMeterID.Name = "chkLockMeterID";
            this.chkLockMeterID.Size = new System.Drawing.Size(67, 17);
            this.chkLockMeterID.TabIndex = 4;
            this.chkLockMeterID.Text = "Meter ID";
            this.chkLockMeterID.UseVisualStyleBackColor = true;
            // 
            // chkLockCaliberation
            // 
            this.chkLockCaliberation.AutoSize = true;
            this.chkLockCaliberation.Location = new System.Drawing.Point(41, 97);
            this.chkLockCaliberation.Name = "chkLockCaliberation";
            this.chkLockCaliberation.Size = new System.Drawing.Size(75, 17);
            this.chkLockCaliberation.TabIndex = 3;
            this.chkLockCaliberation.Text = "Calibration";
            this.chkLockCaliberation.UseVisualStyleBackColor = true;
            // 
            // chkLockReadout
            // 
            this.chkLockReadout.AutoSize = true;
            this.chkLockReadout.Location = new System.Drawing.Point(41, 74);
            this.chkLockReadout.Name = "chkLockReadout";
            this.chkLockReadout.Size = new System.Drawing.Size(67, 17);
            this.chkLockReadout.TabIndex = 2;
            this.chkLockReadout.Text = "Readout";
            this.chkLockReadout.UseVisualStyleBackColor = true;
            // 
            // chkLockdisplay
            // 
            this.chkLockdisplay.AutoSize = true;
            this.chkLockdisplay.Location = new System.Drawing.Point(41, 51);
            this.chkLockdisplay.Name = "chkLockdisplay";
            this.chkLockdisplay.Size = new System.Drawing.Size(60, 17);
            this.chkLockdisplay.TabIndex = 1;
            this.chkLockdisplay.Text = "Display";
            this.chkLockdisplay.UseVisualStyleBackColor = true;
            // 
            // chkLockGeneral
            // 
            this.chkLockGeneral.AutoSize = true;
            this.chkLockGeneral.Location = new System.Drawing.Point(41, 28);
            this.chkLockGeneral.Name = "chkLockGeneral";
            this.chkLockGeneral.Size = new System.Drawing.Size(63, 17);
            this.chkLockGeneral.TabIndex = 0;
            this.chkLockGeneral.Text = "General";
            this.chkLockGeneral.UseVisualStyleBackColor = true;
            // 
            // tabPageMagnetCalibration
            // 
            this.tabPageMagnetCalibration.Controls.Add(this.label21);
            this.tabPageMagnetCalibration.Controls.Add(this.grpMagneticFraud);
            this.tabPageMagnetCalibration.Location = new System.Drawing.Point(4, 25);
            this.tabPageMagnetCalibration.Name = "tabPageMagnetCalibration";
            this.tabPageMagnetCalibration.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageMagnetCalibration.Size = new System.Drawing.Size(493, 344);
            this.tabPageMagnetCalibration.TabIndex = 0;
            this.tabPageMagnetCalibration.Text = "Magnet Calibration";
            this.tabPageMagnetCalibration.UseVisualStyleBackColor = true;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.ForeColor = System.Drawing.Color.DarkRed;
            this.label21.Location = new System.Drawing.Point(154, 10);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(138, 16);
            this.label21.TabIndex = 42;
            this.label21.Text = "Magnet Calibration";
            // 
            // tsConfiguration
            // 
            this.tsConfiguration.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.tsConfiguration.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsConfiguration.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblWrite,
            this.toolStripSeparator5,
            this.lblRead,
            this.toolStripSeparator1,
            this.lblClose});
            this.tsConfiguration.Location = new System.Drawing.Point(0, 0);
            this.tsConfiguration.Name = "tsConfiguration";
            this.tsConfiguration.Size = new System.Drawing.Size(723, 25);
            this.tsConfiguration.TabIndex = 37;
            this.tsConfiguration.Text = "toolStrip1";
            // 
            // lblWrite
            // 
            this.lblWrite.Name = "lblWrite";
            this.lblWrite.Size = new System.Drawing.Size(39, 22);
            this.lblWrite.Text = "Write";
            this.lblWrite.ToolTipText = "Write Configuration Details To Meter";
            this.lblWrite.Click += new System.EventHandler(this.lblWrite_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(6, 25);
            // 
            // lblRead
            // 
            this.lblRead.Name = "lblRead";
            this.lblRead.Size = new System.Drawing.Size(38, 22);
            this.lblRead.Text = "Read";
            this.lblRead.Click += new System.EventHandler(this.lblRead_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // lblClose
            // 
            this.lblClose.Name = "lblClose";
            this.lblClose.Size = new System.Drawing.Size(40, 22);
            this.lblClose.Text = "Close";
            this.lblClose.Click += new System.EventHandler(this.lblClose_Click);
            // 
            // TreeViewExplorer
            // 
            this.TreeViewExplorer.FullRowSelect = true;
            this.TreeViewExplorer.HotTracking = true;
            this.TreeViewExplorer.ImageIndex = 2;
            this.TreeViewExplorer.ImageList = this.imageList1;
            this.TreeViewExplorer.Location = new System.Drawing.Point(8, 28);
            this.TreeViewExplorer.Name = "TreeViewExplorer";
            this.TreeViewExplorer.SelectedImageIndex = 1;
            this.TreeViewExplorer.Size = new System.Drawing.Size(200, 377);
            this.TreeViewExplorer.TabIndex = 38;
            this.TreeViewExplorer.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TreeViewExplorer_AfterSelect);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "Cancel_View.gif");
            this.imageList1.Images.SetKeyName(1, "Tick_View.gif");
            this.imageList1.Images.SetKeyName(2, "Ideal.gif");
            // 
            // timerRTC
            // 
            this.timerRTC.Enabled = true;
            this.timerRTC.Interval = 1000;
            this.timerRTC.Tick += new System.EventHandler(this.timerRTC_Tick);
            // 
            // frmMeterWriteCommands
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(723, 412);
            this.Controls.Add(this.TreeViewExplorer);
            this.Controls.Add(this.tsConfiguration);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMeterWriteCommands";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Programming Commands";
            this.Load += new System.EventHandler(this.frmMagneticFraud_Load);
            this.grpMagneticFraud.ResumeLayout(false);
            this.grpMagneticFraud.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.tabControlWriteCommand.ResumeLayout(false);
            this.tabPageMeterID.ResumeLayout(false);
            this.tabPageMeterID.PerformLayout();
            this.grpSerialNumber.ResumeLayout(false);
            this.grpSerialNumber.PerformLayout();
            this.tabPagePCBAID.ResumeLayout(false);
            this.tabPagePCBAID.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.tabPageMeterPassword.ResumeLayout(false);
            this.tabPageMeterPassword.PerformLayout();
            this.grpMeterPassword.ResumeLayout(false);
            this.grpMeterPassword.PerformLayout();
            this.tabPageMeterRTC.ResumeLayout(false);
            this.tabPageMeterRTC.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGVReadRTC)).EndInit();
            this.tabPageResetFrauds.ResumeLayout(false);
            this.tabPageResetFrauds.PerformLayout();
            this.grpResetFraud.ResumeLayout(false);
            this.grpResetFraud.PerformLayout();
            this.tabPageResetStoredValue.ResumeLayout(false);
            this.tabPageResetStoredValue.PerformLayout();
            this.grpResetStoredValue.ResumeLayout(false);
            this.grpResetStoredValue.PerformLayout();
            this.tabPageResetMDBilling.ResumeLayout(false);
            this.tabPageResetMDBilling.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.tabPageSetDemandID.ResumeLayout(false);
            this.tabPageSetDemandID.PerformLayout();
            this.grpIntegration.ResumeLayout(false);
            this.grpIntegration.PerformLayout();
            this.tabPageSetBillingDateTime.ResumeLayout(false);
            this.tabPageSetBillingDateTime.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.pnProgrammableBilling.ResumeLayout(false);
            this.pnProgrammableBilling.PerformLayout();
            this.tabPageWriteManufacturingdata.ResumeLayout(false);
            this.tabPageWriteManufacturingdata.PerformLayout();
            this.grp_collection.ResumeLayout(false);
            this.grp_collection.PerformLayout();
            this.tabPageSoftwareLocks.ResumeLayout(false);
            this.tabPageSoftwareLocks.PerformLayout();
            this.grpSoftwareLocks.ResumeLayout(false);
            this.grpSoftwareLocks.PerformLayout();
            this.tabPageMagnetCalibration.ResumeLayout(false);
            this.tabPageMagnetCalibration.PerformLayout();
            this.tsConfiguration.ResumeLayout(false);
            this.tsConfiguration.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpMagneticFraud;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TabControl tabControlWriteCommand;
        private System.Windows.Forms.TabPage tabPageMagnetCalibration;
        private System.Windows.Forms.TabPage tabPageMeterID;
        private System.Windows.Forms.TabPage tabPagePCBAID;
        private System.Windows.Forms.TabPage tabPageMeterPassword;
        private System.Windows.Forms.CheckBox chkMagnetCalibration;
        private System.Windows.Forms.ToolStrip tsConfiguration;
        private System.Windows.Forms.ToolStripLabel lblWrite;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripLabel lblClose;
        public System.Windows.Forms.TreeView TreeViewExplorer;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.GroupBox grpSerialNumber;
        private System.Windows.Forms.TextBox txtMeterSerialNo;
        private System.Windows.Forms.Label lblMeterSNo;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtPCBSNo;
        private System.Windows.Forms.Label lblPCBSNo;
        private System.Windows.Forms.GroupBox grpMeterPassword;
        public System.Windows.Forms.TextBox txtMeterPassword;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TabPage tabPageMeterRTC;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RadioButton rdManualRTC;
        private System.Windows.Forms.DataGridView dGVReadRTC;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRTC;
        private System.Windows.Forms.DateTimePicker dtpicMeterRTC;
        private System.Windows.Forms.RadioButton rdAutoRTC;
        private System.Windows.Forms.Timer timerRTC;
        private System.Windows.Forms.TabPage tabPageResetFrauds;
        private System.Windows.Forms.GroupBox grpResetFraud;
        private System.Windows.Forms.CheckBox chk_ResetFraudsAll;
        private System.Windows.Forms.CheckBox chk_TransLog;
        private System.Windows.Forms.CheckBox chk_reversefraud;
        private System.Windows.Forms.CheckBox chk_SingleWire;
        private System.Windows.Forms.CheckBox chk_earthfraud;
        private System.Windows.Forms.CheckBox chk_magnetfraud;
        private System.Windows.Forms.CheckBox chk_powerFail;
        private System.Windows.Forms.CheckBox chk_NeuDisturb;
        private System.Windows.Forms.CheckBox chk_Casetamper;
        private System.Windows.Forms.TabPage tabPageResetStoredValue;
        private System.Windows.Forms.GroupBox grpResetStoredValue;
        private System.Windows.Forms.CheckBox chkresetlobatt;
        private System.Windows.Forms.CheckBox chk_DailyProfile;
        private System.Windows.Forms.CheckBox chkLoadSurvey;
        private System.Windows.Forms.CheckBox chk_StoredValue;
        private System.Windows.Forms.CheckBox chkResetStoredValueALL;
        private System.Windows.Forms.TabPage tabPageResetMDBilling;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.CheckBox chkResetMDBilling;
        private System.Windows.Forms.TabPage tabPageWriteManufacturingdata;
        private System.Windows.Forms.TabPage tabPageSetDemandID;
        private System.Windows.Forms.TabPage tabPageSetBillingDateTime;
        private System.Windows.Forms.TabPage tabPageSoftwareLocks;
        private System.Windows.Forms.GroupBox grpIntegration;
        private System.Windows.Forms.ComboBox cmbStoredMDValues;
        private System.Windows.Forms.Label lblStoredValues;
        private System.Windows.Forms.RadioButton rdInterval60;
        private System.Windows.Forms.RadioButton rdInterval30;
        private System.Windows.Forms.RadioButton rdInterval15;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.RadioButton rd_everyMonth;
        private System.Windows.Forms.RadioButton rd_oddMonth;
        private System.Windows.Forms.RadioButton rd_EvenMonth;
        private System.Windows.Forms.Panel pnProgrammableBilling;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cmbBillHour;
        private System.Windows.Forms.ComboBox cmbBillMin;
        private System.Windows.Forms.ComboBox cmbBillDate;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.RadioButton rdProgBilling;
        private System.Windows.Forms.RadioButton rdAutoBilling;
        private System.Windows.Forms.GroupBox grp_collection;
        private System.Windows.Forms.ComboBox cmb_Vref;
        private System.Windows.Forms.ComboBox cmb_Imax;
        private System.Windows.Forms.ComboBox cmb_Ib;
        private System.Windows.Forms.CheckBox chk_WriteMfgDate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmb_MeterType;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_MfgDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpSoftwareLocks;
        private System.Windows.Forms.CheckBox chkLockTables;
        private System.Windows.Forms.CheckBox chkLockTamper;
        private System.Windows.Forms.CheckBox chkLockRegister;
        private System.Windows.Forms.CheckBox chkLockMeterID;
        private System.Windows.Forms.CheckBox chkLockCaliberation;
        private System.Windows.Forms.CheckBox chkLockReadout;
        private System.Windows.Forms.CheckBox chkLockdisplay;
        private System.Windows.Forms.CheckBox chkLockGeneral;
        private System.Windows.Forms.ComboBox cmbSoftwareLocktypeSelection;
        private System.Windows.Forms.ToolStripLabel lblRead;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
    }
}