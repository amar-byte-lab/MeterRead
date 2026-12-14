namespace APP_3Phase_NonSmartMeter
{
    partial class frmTOUConfiguration3PNonSmart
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
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.lblNew = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.lblOpen = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.lblRead = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lblWrite = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.lblReset = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.lblAutoFill = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.btnRefresh = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.lblSave = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.lblClose = new System.Windows.Forms.ToolStripLabel();
            this.tableLayoutPanel16 = new System.Windows.Forms.TableLayoutPanel();
            this.grpDayTables = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.gridTOUDay4 = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.gridTOUDay3 = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.gridTOUDay2 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label50 = new System.Windows.Forms.Label();
            this.gridTOUDay1 = new System.Windows.Forms.DataGridView();
            this.groupBox25 = new System.Windows.Forms.GroupBox();
            this.lblActivation = new System.Windows.Forms.Label();
            this.gridSeasonProfile = new System.Windows.Forms.DataGridView();
            this.lblDayTable = new System.Windows.Forms.Label();
            this.gridWeekProfile = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbTOUSeasonType = new System.Windows.Forms.ComboBox();
            this.chkSeasontype2 = new System.Windows.Forms.CheckBox();
            this.panelActivationDate = new System.Windows.Forms.Panel();
            this.cmbDayOfWeek = new System.Windows.Forms.ComboBox();
            this.cmbMin = new System.Windows.Forms.ComboBox();
            this.cmbHrs = new System.Windows.Forms.ComboBox();
            this.cmbYear = new System.Windows.Forms.ComboBox();
            this.cmbDay = new System.Windows.Forms.ComboBox();
            this.cmbMonth = new System.Windows.Forms.ComboBox();
            this.chkTOUAll = new System.Windows.Forms.CheckBox();
            this.rdFuture = new System.Windows.Forms.RadioButton();
            this.rdActive = new System.Windows.Forms.RadioButton();
            this.chkAct = new System.Windows.Forms.CheckBox();
            this.chkWeek = new System.Windows.Forms.CheckBox();
            this.chkSeason = new System.Windows.Forms.CheckBox();
            this.chkDay = new System.Windows.Forms.CheckBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.toolStrip1.SuspendLayout();
            this.tableLayoutPanel16.SuspendLayout();
            this.grpDayTables.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridTOUDay4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridTOUDay3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridTOUDay2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridTOUDay1)).BeginInit();
            this.groupBox25.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSeasonProfile)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridWeekProfile)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.panelActivationDate.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.toolStrip1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblNew,
            this.toolStripSeparator7,
            this.lblOpen,
            this.toolStripSeparator8,
            this.lblRead,
            this.toolStripSeparator1,
            this.lblWrite,
            this.toolStripSeparator5,
            this.lblReset,
            this.toolStripSeparator3,
            this.lblAutoFill,
            this.toolStripSeparator2,
            this.btnRefresh,
            this.toolStripSeparator6,
            this.lblSave,
            this.toolStripSeparator4,
            this.lblClose});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(717, 25);
            this.toolStrip1.TabIndex = 17;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // lblNew
            // 
            this.lblNew.Name = "lblNew";
            this.lblNew.Size = new System.Drawing.Size(34, 22);
            this.lblNew.Text = "New";
            this.lblNew.ToolTipText = "Create New TOU Configuration Details";
            this.lblNew.Click += new System.EventHandler(this.lblNew_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(6, 25);
            // 
            // lblOpen
            // 
            this.lblOpen.Name = "lblOpen";
            this.lblOpen.Size = new System.Drawing.Size(40, 22);
            this.lblOpen.Text = "Open";
            this.lblOpen.ToolTipText = "Open TOU Configuration File *.tou";
            this.lblOpen.Click += new System.EventHandler(this.lblOpen_Click);
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(6, 25);
            // 
            // lblRead
            // 
            this.lblRead.Name = "lblRead";
            this.lblRead.Size = new System.Drawing.Size(38, 22);
            this.lblRead.Text = "Read";
            this.lblRead.ToolTipText = "Read TOU Configuration Details From Meter";
            this.lblRead.Click += new System.EventHandler(this.lblRead_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // lblWrite
            // 
            this.lblWrite.Name = "lblWrite";
            this.lblWrite.Size = new System.Drawing.Size(39, 22);
            this.lblWrite.Text = "Write";
            this.lblWrite.ToolTipText = "Write Future TOU Configuration Details To Meter";
            this.lblWrite.Click += new System.EventHandler(this.lblWrite_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(6, 25);
            // 
            // lblReset
            // 
            this.lblReset.Name = "lblReset";
            this.lblReset.Size = new System.Drawing.Size(49, 22);
            this.lblReset.Text = "Default";
            this.lblReset.ToolTipText = "Fill Default TOU Configuration";
            this.lblReset.Click += new System.EventHandler(this.lblReset_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // lblAutoFill
            // 
            this.lblAutoFill.Name = "lblAutoFill";
            this.lblAutoFill.Size = new System.Drawing.Size(54, 22);
            this.lblAutoFill.Text = "Auto Fill";
            this.lblAutoFill.ToolTipText = "Auto Copy 1st Day Profile To All";
            this.lblAutoFill.Click += new System.EventHandler(this.lblAutoFill_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(40, 22);
            this.btnRefresh.Text = "Reset";
            this.btnRefresh.ToolTipText = "Resets Selected option Screen";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(6, 25);
            // 
            // lblSave
            // 
            this.lblSave.Name = "lblSave";
            this.lblSave.Size = new System.Drawing.Size(35, 22);
            this.lblSave.Text = "Save";
            this.lblSave.ToolTipText = "Save Configuration File As *.tou";
            this.lblSave.Click += new System.EventHandler(this.lblSave_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 25);
            // 
            // lblClose
            // 
            this.lblClose.Name = "lblClose";
            this.lblClose.Size = new System.Drawing.Size(40, 22);
            this.lblClose.Text = "Close";
            this.lblClose.Click += new System.EventHandler(this.lblClose_Click);
            // 
            // tableLayoutPanel16
            // 
            this.tableLayoutPanel16.ColumnCount = 1;
            this.tableLayoutPanel16.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel16.Controls.Add(this.grpDayTables, 0, 1);
            this.tableLayoutPanel16.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel16.Location = new System.Drawing.Point(0, 25);
            this.tableLayoutPanel16.Name = "tableLayoutPanel16";
            this.tableLayoutPanel16.RowCount = 2;
            this.tableLayoutPanel16.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.tableLayoutPanel16.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel16.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel16.Size = new System.Drawing.Size(717, 544);
            this.tableLayoutPanel16.TabIndex = 18;
            // 
            // grpDayTables
            // 
            this.grpDayTables.Controls.Add(this.label5);
            this.grpDayTables.Controls.Add(this.gridTOUDay4);
            this.grpDayTables.Controls.Add(this.label3);
            this.grpDayTables.Controls.Add(this.gridTOUDay3);
            this.grpDayTables.Controls.Add(this.label2);
            this.grpDayTables.Controls.Add(this.gridTOUDay2);
            this.grpDayTables.Controls.Add(this.label1);
            this.grpDayTables.Controls.Add(this.label50);
            this.grpDayTables.Controls.Add(this.gridTOUDay1);
            this.grpDayTables.Controls.Add(this.groupBox25);
            this.grpDayTables.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDayTables.ForeColor = System.Drawing.Color.Black;
            this.grpDayTables.Location = new System.Drawing.Point(3, 71);
            this.grpDayTables.Name = "grpDayTables";
            this.grpDayTables.Size = new System.Drawing.Size(711, 470);
            this.grpDayTables.TabIndex = 24;
            this.grpDayTables.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Location = new System.Drawing.Point(9, 454);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(478, 13);
            this.label5.TabIndex = 31;
            this.label5.Text = "** Minutes Value of Activation DateTime must be: 0,15,30,45 for 15 min DIP and 0," +
                "30 for 30 min DIP";
            // 
            // gridTOUDay4
            // 
            this.gridTOUDay4.AllowUserToAddRows = false;
            this.gridTOUDay4.AllowUserToDeleteRows = false;
            this.gridTOUDay4.AllowUserToResizeColumns = false;
            this.gridTOUDay4.AllowUserToResizeRows = false;
            this.gridTOUDay4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridTOUDay4.Location = new System.Drawing.Point(537, 31);
            this.gridTOUDay4.Name = "gridTOUDay4";
            this.gridTOUDay4.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.gridTOUDay4.Size = new System.Drawing.Size(159, 261);
            this.gridTOUDay4.TabIndex = 30;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Maroon;
            this.label3.Location = new System.Drawing.Point(555, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(128, 13);
            this.label3.TabIndex = 29;
            this.label3.Text = "Season-4:  Day Profile #1";
            // 
            // gridTOUDay3
            // 
            this.gridTOUDay3.AllowUserToAddRows = false;
            this.gridTOUDay3.AllowUserToDeleteRows = false;
            this.gridTOUDay3.AllowUserToResizeColumns = false;
            this.gridTOUDay3.AllowUserToResizeRows = false;
            this.gridTOUDay3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridTOUDay3.Location = new System.Drawing.Point(362, 31);
            this.gridTOUDay3.Name = "gridTOUDay3";
            this.gridTOUDay3.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.gridTOUDay3.Size = new System.Drawing.Size(159, 261);
            this.gridTOUDay3.TabIndex = 28;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Maroon;
            this.label2.Location = new System.Drawing.Point(380, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(128, 13);
            this.label2.TabIndex = 27;
            this.label2.Text = "Season-3:  Day Profile #1";
            // 
            // gridTOUDay2
            // 
            this.gridTOUDay2.AllowUserToAddRows = false;
            this.gridTOUDay2.AllowUserToDeleteRows = false;
            this.gridTOUDay2.AllowUserToResizeColumns = false;
            this.gridTOUDay2.AllowUserToResizeRows = false;
            this.gridTOUDay2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridTOUDay2.Location = new System.Drawing.Point(187, 31);
            this.gridTOUDay2.Name = "gridTOUDay2";
            this.gridTOUDay2.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.gridTOUDay2.Size = new System.Drawing.Size(159, 261);
            this.gridTOUDay2.TabIndex = 26;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Maroon;
            this.label1.Location = new System.Drawing.Point(205, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 13);
            this.label1.TabIndex = 25;
            this.label1.Text = "Season-2:  Day Profile #1";
            // 
            // label50
            // 
            this.label50.AutoSize = true;
            this.label50.ForeColor = System.Drawing.Color.Maroon;
            this.label50.Location = new System.Drawing.Point(27, 12);
            this.label50.Name = "label50";
            this.label50.Size = new System.Drawing.Size(128, 13);
            this.label50.TabIndex = 10;
            this.label50.Text = "Season-1:  Day Profile #1";
            // 
            // gridTOUDay1
            // 
            this.gridTOUDay1.AllowUserToAddRows = false;
            this.gridTOUDay1.AllowUserToDeleteRows = false;
            this.gridTOUDay1.AllowUserToResizeColumns = false;
            this.gridTOUDay1.AllowUserToResizeRows = false;
            this.gridTOUDay1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridTOUDay1.Location = new System.Drawing.Point(9, 31);
            this.gridTOUDay1.Name = "gridTOUDay1";
            this.gridTOUDay1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.gridTOUDay1.Size = new System.Drawing.Size(159, 261);
            this.gridTOUDay1.TabIndex = 3;
            // 
            // groupBox25
            // 
            this.groupBox25.Controls.Add(this.lblActivation);
            this.groupBox25.Controls.Add(this.gridSeasonProfile);
            this.groupBox25.Controls.Add(this.lblDayTable);
            this.groupBox25.Controls.Add(this.gridWeekProfile);
            this.groupBox25.Location = new System.Drawing.Point(9, 296);
            this.groupBox25.Name = "groupBox25";
            this.groupBox25.Size = new System.Drawing.Size(687, 157);
            this.groupBox25.TabIndex = 23;
            this.groupBox25.TabStop = false;
            // 
            // lblActivation
            // 
            this.lblActivation.AutoSize = true;
            this.lblActivation.ForeColor = System.Drawing.Color.Maroon;
            this.lblActivation.Location = new System.Drawing.Point(477, 17);
            this.lblActivation.Name = "lblActivation";
            this.lblActivation.Size = new System.Drawing.Size(85, 13);
            this.lblActivation.TabIndex = 57;
            this.lblActivation.Text = "# Season Profile";
            // 
            // gridSeasonProfile
            // 
            this.gridSeasonProfile.AllowDrop = true;
            this.gridSeasonProfile.AllowUserToAddRows = false;
            this.gridSeasonProfile.AllowUserToDeleteRows = false;
            this.gridSeasonProfile.AllowUserToResizeColumns = false;
            this.gridSeasonProfile.AllowUserToResizeRows = false;
            this.gridSeasonProfile.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridSeasonProfile.Location = new System.Drawing.Point(424, 35);
            this.gridSeasonProfile.Name = "gridSeasonProfile";
            this.gridSeasonProfile.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
            this.gridSeasonProfile.Size = new System.Drawing.Size(191, 113);
            this.gridSeasonProfile.TabIndex = 56;
            // 
            // lblDayTable
            // 
            this.lblDayTable.AutoSize = true;
            this.lblDayTable.ForeColor = System.Drawing.Color.Maroon;
            this.lblDayTable.Location = new System.Drawing.Point(190, 17);
            this.lblDayTable.Name = "lblDayTable";
            this.lblDayTable.Size = new System.Drawing.Size(78, 13);
            this.lblDayTable.TabIndex = 55;
            this.lblDayTable.Text = "# Week Profile";
            // 
            // gridWeekProfile
            // 
            this.gridWeekProfile.AllowUserToAddRows = false;
            this.gridWeekProfile.AllowUserToDeleteRows = false;
            this.gridWeekProfile.AllowUserToResizeColumns = false;
            this.gridWeekProfile.AllowUserToResizeRows = false;
            this.gridWeekProfile.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridWeekProfile.Location = new System.Drawing.Point(77, 35);
            this.gridWeekProfile.Name = "gridWeekProfile";
            this.gridWeekProfile.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.gridWeekProfile.Size = new System.Drawing.Size(301, 113);
            this.gridWeekProfile.TabIndex = 54;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.cmbTOUSeasonType);
            this.groupBox1.Controls.Add(this.chkSeasontype2);
            this.groupBox1.Controls.Add(this.panelActivationDate);
            this.groupBox1.Controls.Add(this.chkTOUAll);
            this.groupBox1.Controls.Add(this.rdFuture);
            this.groupBox1.Controls.Add(this.rdActive);
            this.groupBox1.Controls.Add(this.chkAct);
            this.groupBox1.Controls.Add(this.chkWeek);
            this.groupBox1.Controls.Add(this.chkSeason);
            this.groupBox1.Controls.Add(this.chkDay);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(711, 62);
            this.groupBox1.TabIndex = 19;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "TOU Profile options";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(344, 21);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(251, 12);
            this.label4.TabIndex = 74;
            this.label4.Text = "   Day       Month        Year                 Hrs.       Min.      DayOfWeek";
            // 
            // cmbTOUSeasonType
            // 
            this.cmbTOUSeasonType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTOUSeasonType.FormattingEnabled = true;
            this.cmbTOUSeasonType.Items.AddRange(new object[] {
            "Season Type - 1",
            "Season Type - 2",
            "Season Type - 3",
            "Season Type - 4"});
            this.cmbTOUSeasonType.Location = new System.Drawing.Point(604, 12);
            this.cmbTOUSeasonType.Name = "cmbTOUSeasonType";
            this.cmbTOUSeasonType.Size = new System.Drawing.Size(101, 21);
            this.cmbTOUSeasonType.TabIndex = 73;
            this.cmbTOUSeasonType.SelectedIndexChanged += new System.EventHandler(this.cmbTOUSeasonType_SelectedIndexChanged);
            // 
            // chkSeasontype2
            // 
            this.chkSeasontype2.AutoSize = true;
            this.chkSeasontype2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkSeasontype2.ForeColor = System.Drawing.Color.Maroon;
            this.chkSeasontype2.Location = new System.Drawing.Point(379, 1);
            this.chkSeasontype2.Name = "chkSeasontype2";
            this.chkSeasontype2.Size = new System.Drawing.Size(119, 17);
            this.chkSeasontype2.TabIndex = 72;
            this.chkSeasontype2.Text = "Season Type - 2";
            this.chkSeasontype2.UseVisualStyleBackColor = true;
            this.chkSeasontype2.Visible = false;
            this.chkSeasontype2.CheckedChanged += new System.EventHandler(this.chkSeasontype2_CheckedChanged);
            // 
            // panelActivationDate
            // 
            this.panelActivationDate.Controls.Add(this.cmbDayOfWeek);
            this.panelActivationDate.Controls.Add(this.cmbMin);
            this.panelActivationDate.Controls.Add(this.cmbHrs);
            this.panelActivationDate.Controls.Add(this.cmbYear);
            this.panelActivationDate.Controls.Add(this.cmbDay);
            this.panelActivationDate.Controls.Add(this.cmbMonth);
            this.panelActivationDate.Location = new System.Drawing.Point(339, 34);
            this.panelActivationDate.Name = "panelActivationDate";
            this.panelActivationDate.Size = new System.Drawing.Size(256, 22);
            this.panelActivationDate.TabIndex = 71;
            // 
            // cmbDayOfWeek
            // 
            this.cmbDayOfWeek.AutoCompleteCustomSource.AddRange(new string[] {
            "0",
            "15",
            "30",
            "45"});
            this.cmbDayOfWeek.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDayOfWeek.FormattingEnabled = true;
            this.cmbDayOfWeek.Items.AddRange(new object[] {
            "00",
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "255"});
            this.cmbDayOfWeek.Location = new System.Drawing.Point(211, 0);
            this.cmbDayOfWeek.MaxLength = 2;
            this.cmbDayOfWeek.Name = "cmbDayOfWeek";
            this.cmbDayOfWeek.Size = new System.Drawing.Size(43, 21);
            this.cmbDayOfWeek.TabIndex = 73;
            // 
            // cmbMin
            // 
            this.cmbMin.AutoCompleteCustomSource.AddRange(new string[] {
            "0",
            "15",
            "30",
            "45"});
            this.cmbMin.FormattingEnabled = true;
            this.cmbMin.Location = new System.Drawing.Point(169, 0);
            this.cmbMin.MaxLength = 2;
            this.cmbMin.Name = "cmbMin";
            this.cmbMin.Size = new System.Drawing.Size(42, 21);
            this.cmbMin.TabIndex = 72;
            // 
            // cmbHrs
            // 
            this.cmbHrs.AutoCompleteCustomSource.AddRange(new string[] {
            "0",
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
            this.cmbHrs.FormattingEnabled = true;
            this.cmbHrs.Location = new System.Drawing.Point(128, 0);
            this.cmbHrs.MaxLength = 2;
            this.cmbHrs.Name = "cmbHrs";
            this.cmbHrs.Size = new System.Drawing.Size(41, 21);
            this.cmbHrs.TabIndex = 71;
            // 
            // cmbYear
            // 
            this.cmbYear.FormattingEnabled = true;
            this.cmbYear.Location = new System.Drawing.Point(78, 0);
            this.cmbYear.MaxLength = 4;
            this.cmbYear.Name = "cmbYear";
            this.cmbYear.Size = new System.Drawing.Size(50, 21);
            this.cmbYear.TabIndex = 70;
            this.cmbYear.SelectedIndexChanged += new System.EventHandler(this.cmbYear_SelectedIndexChanged);
            this.cmbYear.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbYear_KeyPress);
            // 
            // cmbDay
            // 
            this.cmbDay.FormattingEnabled = true;
            this.cmbDay.Location = new System.Drawing.Point(3, 0);
            this.cmbDay.MaxLength = 2;
            this.cmbDay.Name = "cmbDay";
            this.cmbDay.Size = new System.Drawing.Size(38, 21);
            this.cmbDay.TabIndex = 68;
            this.cmbDay.SelectedIndexChanged += new System.EventHandler(this.cmbDay_SelectedIndexChanged);
            this.cmbDay.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbDay_KeyPress);
            // 
            // cmbMonth
            // 
            this.cmbMonth.FormattingEnabled = true;
            this.cmbMonth.Location = new System.Drawing.Point(41, 0);
            this.cmbMonth.MaxLength = 2;
            this.cmbMonth.Name = "cmbMonth";
            this.cmbMonth.Size = new System.Drawing.Size(37, 21);
            this.cmbMonth.TabIndex = 69;
            this.cmbMonth.SelectedIndexChanged += new System.EventHandler(this.cmbMonth_SelectedIndexChanged);
            this.cmbMonth.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbMonth_KeyPress);
            // 
            // chkTOUAll
            // 
            this.chkTOUAll.AutoSize = true;
            this.chkTOUAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkTOUAll.ForeColor = System.Drawing.Color.Maroon;
            this.chkTOUAll.Location = new System.Drawing.Point(619, 34);
            this.chkTOUAll.Name = "chkTOUAll";
            this.chkTOUAll.Size = new System.Drawing.Size(86, 19);
            this.chkTOUAll.TabIndex = 65;
            this.chkTOUAll.Text = "Select All";
            this.chkTOUAll.UseVisualStyleBackColor = true;
            this.chkTOUAll.CheckedChanged += new System.EventHandler(this.chkTOUAll_CheckedChanged);
            // 
            // rdFuture
            // 
            this.rdFuture.AutoSize = true;
            this.rdFuture.Checked = true;
            this.rdFuture.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdFuture.ForeColor = System.Drawing.Color.Maroon;
            this.rdFuture.Location = new System.Drawing.Point(6, 38);
            this.rdFuture.Name = "rdFuture";
            this.rdFuture.Size = new System.Drawing.Size(91, 17);
            this.rdFuture.TabIndex = 67;
            this.rdFuture.TabStop = true;
            this.rdFuture.Text = "Future TOU";
            this.rdFuture.UseVisualStyleBackColor = true;
            // 
            // rdActive
            // 
            this.rdActive.AutoSize = true;
            this.rdActive.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdActive.ForeColor = System.Drawing.Color.Maroon;
            this.rdActive.Location = new System.Drawing.Point(6, 16);
            this.rdActive.Name = "rdActive";
            this.rdActive.Size = new System.Drawing.Size(91, 17);
            this.rdActive.TabIndex = 66;
            this.rdActive.Text = "Active TOU";
            this.rdActive.UseVisualStyleBackColor = true;
            this.rdActive.CheckedChanged += new System.EventHandler(this.rdActive_CheckedChanged);
            // 
            // chkAct
            // 
            this.chkAct.AutoSize = true;
            this.chkAct.Location = new System.Drawing.Point(201, 36);
            this.chkAct.Name = "chkAct";
            this.chkAct.Size = new System.Drawing.Size(140, 17);
            this.chkAct.TabIndex = 63;
            this.chkAct.Text = "Future Activation Date**";
            this.chkAct.UseVisualStyleBackColor = true;
            this.chkAct.CheckedChanged += new System.EventHandler(this.chkAct_CheckedChanged);
            // 
            // chkWeek
            // 
            this.chkWeek.AutoSize = true;
            this.chkWeek.Location = new System.Drawing.Point(201, 15);
            this.chkWeek.Name = "chkWeek";
            this.chkWeek.Size = new System.Drawing.Size(87, 17);
            this.chkWeek.TabIndex = 61;
            this.chkWeek.Text = "Week Profile";
            this.chkWeek.UseVisualStyleBackColor = true;
            // 
            // chkSeason
            // 
            this.chkSeason.AutoSize = true;
            this.chkSeason.Location = new System.Drawing.Point(103, 36);
            this.chkSeason.Name = "chkSeason";
            this.chkSeason.Size = new System.Drawing.Size(94, 17);
            this.chkSeason.TabIndex = 62;
            this.chkSeason.Text = "Season Profile";
            this.chkSeason.UseVisualStyleBackColor = true;
            // 
            // chkDay
            // 
            this.chkDay.AutoSize = true;
            this.chkDay.Location = new System.Drawing.Point(103, 16);
            this.chkDay.Name = "chkDay";
            this.chkDay.Size = new System.Drawing.Size(77, 17);
            this.chkDay.TabIndex = 60;
            this.chkDay.Text = "Day Profile";
            this.chkDay.UseVisualStyleBackColor = true;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // frmTOUConfiguration3PNonSmart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(717, 569);
            this.Controls.Add(this.tableLayoutPanel16);
            this.Controls.Add(this.toolStrip1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmTOUConfiguration3PNonSmart";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TOU Configuration";
            this.Load += new System.EventHandler(this.frmTOUConfiguration_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmTOUConfiguration_FormClosing);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.tableLayoutPanel16.ResumeLayout(false);
            this.grpDayTables.ResumeLayout(false);
            this.grpDayTables.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridTOUDay4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridTOUDay3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridTOUDay2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridTOUDay1)).EndInit();
            this.groupBox25.ResumeLayout(false);
            this.groupBox25.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSeasonProfile)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridWeekProfile)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panelActivationDate.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripLabel lblNew;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripLabel lblOpen;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripLabel lblRead;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel lblWrite;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripLabel lblReset;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripLabel lblSave;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripLabel lblClose;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel16;
        private System.Windows.Forms.RadioButton rdFuture;
        private System.Windows.Forms.RadioButton rdActive;
        private System.Windows.Forms.CheckBox chkTOUAll;
        private System.Windows.Forms.CheckBox chkAct;
        private System.Windows.Forms.CheckBox chkSeason;
        private System.Windows.Forms.CheckBox chkWeek;
        private System.Windows.Forms.CheckBox chkDay;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.GroupBox groupBox25;
        private System.Windows.Forms.Label lblActivation;
        private System.Windows.Forms.DataGridView gridSeasonProfile;
        private System.Windows.Forms.Label lblDayTable;
        private System.Windows.Forms.DataGridView gridWeekProfile;
        private System.Windows.Forms.ToolStripLabel lblAutoFill;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripLabel btnRefresh;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.GroupBox grpDayTables;
        private System.Windows.Forms.Label label50;
        private System.Windows.Forms.DataGridView gridTOUDay1;
        private System.Windows.Forms.Panel panelActivationDate;
        private System.Windows.Forms.ComboBox cmbYear;
        private System.Windows.Forms.ComboBox cmbDay;
        private System.Windows.Forms.ComboBox cmbMonth;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView gridTOUDay2;
        private System.Windows.Forms.CheckBox chkSeasontype2;
        private System.Windows.Forms.DataGridView gridTOUDay4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView gridTOUDay3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbTOUSeasonType;
        private System.Windows.Forms.ComboBox cmbMin;
        private System.Windows.Forms.ComboBox cmbHrs;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbDayOfWeek;
        private System.Windows.Forms.Label label5;
    }
}