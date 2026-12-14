namespace App_1Phase
{
    partial class MiscellaneousProgrammability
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
            this.tsConfiguration = new System.Windows.Forms.ToolStrip();
            this.lblWrite = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.lblRead = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lblClose = new System.Windows.Forms.ToolStripLabel();
            this.TreeViewExplorer = new System.Windows.Forms.TreeView();
            this.tabControlWriteCommand = new System.Windows.Forms.TabControl();
            this.tabPageImageActivation = new System.Windows.Forms.TabPage();
            this.grpBillingDate = new System.Windows.Forms.GroupBox();
            this.dGVReadRTC = new System.Windows.Forms.DataGridView();
            this.colSNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRTC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dtpicImageActivation = new System.Windows.Forms.DateTimePicker();
            this.label26 = new System.Windows.Forms.Label();
            this.tabPageResetMDBilling = new System.Windows.Forms.TabPage();
            this.label16 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.chkResetMDBilling = new System.Windows.Forms.CheckBox();
            this.tabPageDigitalOutput = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkDigitalIOConfiguration = new System.Windows.Forms.CheckBox();
            this.label8 = new System.Windows.Forms.Label();
            this.tabPageBaudRate = new System.Windows.Forms.TabPage();
            this.grpBaud = new System.Windows.Forms.GroupBox();
            this.cmbBaudRate = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPageFSModeLocking = new System.Windows.Forms.TabPage();
            this.groupBox13 = new System.Windows.Forms.GroupBox();
            this.cmbFSModeLocking = new System.Windows.Forms.ComboBox();
            this.tabPageJTAGLocking = new System.Windows.Forms.TabPage();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cmbJTAGLocking = new System.Windows.Forms.ComboBox();
            this.tabPageLANID = new System.Windows.Forms.TabPage();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtLanID = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.tsConfiguration.SuspendLayout();
            this.tabControlWriteCommand.SuspendLayout();
            this.tabPageImageActivation.SuspendLayout();
            this.grpBillingDate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGVReadRTC)).BeginInit();
            this.tabPageResetMDBilling.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.tabPageDigitalOutput.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabPageBaudRate.SuspendLayout();
            this.grpBaud.SuspendLayout();
            this.tabPageFSModeLocking.SuspendLayout();
            this.groupBox13.SuspendLayout();
            this.tabPageJTAGLocking.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tabPageLANID.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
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
            this.tsConfiguration.Size = new System.Drawing.Size(735, 25);
            this.tsConfiguration.TabIndex = 38;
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
            this.TreeViewExplorer.Location = new System.Drawing.Point(12, 28);
            this.TreeViewExplorer.Name = "TreeViewExplorer";
            this.TreeViewExplorer.Size = new System.Drawing.Size(200, 377);
            this.TreeViewExplorer.TabIndex = 39;
            this.TreeViewExplorer.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TreeViewExplorer_AfterSelect);
            // 
            // tabControlWriteCommand
            // 
            this.tabControlWriteCommand.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.tabControlWriteCommand.Controls.Add(this.tabPageImageActivation);
            this.tabControlWriteCommand.Controls.Add(this.tabPageResetMDBilling);
            this.tabControlWriteCommand.Controls.Add(this.tabPageDigitalOutput);
            this.tabControlWriteCommand.Controls.Add(this.tabPageBaudRate);
            this.tabControlWriteCommand.Controls.Add(this.tabPageFSModeLocking);
            this.tabControlWriteCommand.Controls.Add(this.tabPageJTAGLocking);
            this.tabControlWriteCommand.Controls.Add(this.tabPageLANID);
            this.tabControlWriteCommand.Location = new System.Drawing.Point(218, 32);
            this.tabControlWriteCommand.Name = "tabControlWriteCommand";
            this.tabControlWriteCommand.SelectedIndex = 0;
            this.tabControlWriteCommand.Size = new System.Drawing.Size(501, 373);
            this.tabControlWriteCommand.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControlWriteCommand.TabIndex = 40;
            // 
            // tabPageImageActivation
            // 
            this.tabPageImageActivation.Controls.Add(this.grpBillingDate);
            this.tabPageImageActivation.Location = new System.Drawing.Point(4, 25);
            this.tabPageImageActivation.Name = "tabPageImageActivation";
            this.tabPageImageActivation.Size = new System.Drawing.Size(493, 344);
            this.tabPageImageActivation.TabIndex = 13;
            this.tabPageImageActivation.Text = "Image Activation";
            this.tabPageImageActivation.UseVisualStyleBackColor = true;
            // 
            // grpBillingDate
            // 
            this.grpBillingDate.Controls.Add(this.dGVReadRTC);
            this.grpBillingDate.Controls.Add(this.dtpicImageActivation);
            this.grpBillingDate.Controls.Add(this.label26);
            this.grpBillingDate.Location = new System.Drawing.Point(41, 49);
            this.grpBillingDate.Name = "grpBillingDate";
            this.grpBillingDate.Size = new System.Drawing.Size(347, 239);
            this.grpBillingDate.TabIndex = 40;
            this.grpBillingDate.TabStop = false;
            // 
            // dGVReadRTC
            // 
            this.dGVReadRTC.AllowUserToAddRows = false;
            this.dGVReadRTC.AllowUserToDeleteRows = false;
            this.dGVReadRTC.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVReadRTC.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSNo,
            this.colRTC});
            this.dGVReadRTC.Location = new System.Drawing.Point(19, 42);
            this.dGVReadRTC.Name = "dGVReadRTC";
            this.dGVReadRTC.ReadOnly = true;
            this.dGVReadRTC.Size = new System.Drawing.Size(311, 174);
            this.dGVReadRTC.TabIndex = 17;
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
            this.colRTC.HeaderText = "Activation Schedule";
            this.colRTC.Name = "colRTC";
            this.colRTC.ReadOnly = true;
            this.colRTC.Width = 150;
            // 
            // dtpicImageActivation
            // 
            this.dtpicImageActivation.CustomFormat = "dd/MM/yyyy  HH:mm";
            this.dtpicImageActivation.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpicImageActivation.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpicImageActivation.Location = new System.Drawing.Point(153, 13);
            this.dtpicImageActivation.Name = "dtpicImageActivation";
            this.dtpicImageActivation.Size = new System.Drawing.Size(147, 20);
            this.dtpicImageActivation.TabIndex = 16;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.Location = new System.Drawing.Point(26, 16);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(121, 13);
            this.label26.TabIndex = 10;
            this.label26.Text = "Activation Schedule";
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
            this.groupBox4.Location = new System.Drawing.Point(103, 102);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(291, 65);
            this.groupBox4.TabIndex = 1;
            this.groupBox4.TabStop = false;
            // 
            // chkResetMDBilling
            // 
            this.chkResetMDBilling.AutoSize = true;
            this.chkResetMDBilling.Checked = true;
            this.chkResetMDBilling.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkResetMDBilling.Enabled = false;
            this.chkResetMDBilling.Location = new System.Drawing.Point(49, 28);
            this.chkResetMDBilling.Name = "chkResetMDBilling";
            this.chkResetMDBilling.Size = new System.Drawing.Size(109, 17);
            this.chkResetMDBilling.TabIndex = 28;
            this.chkResetMDBilling.Text = "Reset MD/ Billing";
            this.chkResetMDBilling.UseVisualStyleBackColor = true;
            // 
            // tabPageDigitalOutput
            // 
            this.tabPageDigitalOutput.Controls.Add(this.groupBox1);
            this.tabPageDigitalOutput.Controls.Add(this.label8);
            this.tabPageDigitalOutput.Location = new System.Drawing.Point(4, 25);
            this.tabPageDigitalOutput.Name = "tabPageDigitalOutput";
            this.tabPageDigitalOutput.Size = new System.Drawing.Size(493, 344);
            this.tabPageDigitalOutput.TabIndex = 3;
            this.tabPageDigitalOutput.Text = "Digital O/P Config.";
            this.tabPageDigitalOutput.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chkDigitalIOConfiguration);
            this.groupBox1.ForeColor = System.Drawing.Color.Black;
            this.groupBox1.Location = new System.Drawing.Point(103, 102);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(291, 65);
            this.groupBox1.TabIndex = 43;
            this.groupBox1.TabStop = false;
            // 
            // chkDigitalIOConfiguration
            // 
            this.chkDigitalIOConfiguration.AutoSize = true;
            this.chkDigitalIOConfiguration.Checked = true;
            this.chkDigitalIOConfiguration.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDigitalIOConfiguration.Enabled = false;
            this.chkDigitalIOConfiguration.Location = new System.Drawing.Point(49, 28);
            this.chkDigitalIOConfiguration.Name = "chkDigitalIOConfiguration";
            this.chkDigitalIOConfiguration.Size = new System.Drawing.Size(155, 17);
            this.chkDigitalIOConfiguration.TabIndex = 28;
            this.chkDigitalIOConfiguration.Text = "Digital Output Configuration";
            this.chkDigitalIOConfiguration.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.DarkRed;
            this.label8.Location = new System.Drawing.Point(154, 10);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(210, 16);
            this.label8.TabIndex = 42;
            this.label8.Text = "Digital Output Communication";
            // 
            // tabPageBaudRate
            // 
            this.tabPageBaudRate.Controls.Add(this.grpBaud);
            this.tabPageBaudRate.Location = new System.Drawing.Point(4, 25);
            this.tabPageBaudRate.Name = "tabPageBaudRate";
            this.tabPageBaudRate.Size = new System.Drawing.Size(493, 344);
            this.tabPageBaudRate.TabIndex = 14;
            this.tabPageBaudRate.Text = "Baud rate";
            this.tabPageBaudRate.UseVisualStyleBackColor = true;
            // 
            // grpBaud
            // 
            this.grpBaud.Controls.Add(this.cmbBaudRate);
            this.grpBaud.Controls.Add(this.label1);
            this.grpBaud.Location = new System.Drawing.Point(103, 102);
            this.grpBaud.Name = "grpBaud";
            this.grpBaud.Size = new System.Drawing.Size(291, 65);
            this.grpBaud.TabIndex = 3;
            this.grpBaud.TabStop = false;
            this.grpBaud.Text = "Baud Rate";
            // 
            // cmbBaudRate
            // 
            this.cmbBaudRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBaudRate.FormattingEnabled = true;
            this.cmbBaudRate.Items.AddRange(new object[] {
            "300",
            "600",
            "1200",
            "2400",
            "4800",
            "9600",
            "19200"});
            this.cmbBaudRate.Location = new System.Drawing.Point(49, 28);
            this.cmbBaudRate.Name = "cmbBaudRate";
            this.cmbBaudRate.Size = new System.Drawing.Size(198, 21);
            this.cmbBaudRate.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(281, -104);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(30, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "(bps)";
            // 
            // tabPageFSModeLocking
            // 
            this.tabPageFSModeLocking.Controls.Add(this.groupBox13);
            this.tabPageFSModeLocking.Location = new System.Drawing.Point(4, 25);
            this.tabPageFSModeLocking.Name = "tabPageFSModeLocking";
            this.tabPageFSModeLocking.Size = new System.Drawing.Size(493, 344);
            this.tabPageFSModeLocking.TabIndex = 15;
            this.tabPageFSModeLocking.Text = "FS Mode Locking";
            this.tabPageFSModeLocking.UseVisualStyleBackColor = true;
            // 
            // groupBox13
            // 
            this.groupBox13.Controls.Add(this.cmbFSModeLocking);
            this.groupBox13.ForeColor = System.Drawing.Color.Black;
            this.groupBox13.Location = new System.Drawing.Point(103, 102);
            this.groupBox13.Name = "groupBox13";
            this.groupBox13.Size = new System.Drawing.Size(291, 65);
            this.groupBox13.TabIndex = 45;
            this.groupBox13.TabStop = false;
            this.groupBox13.Text = "FS Mode Locking";
            // 
            // cmbFSModeLocking
            // 
            this.cmbFSModeLocking.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFSModeLocking.FormattingEnabled = true;
            this.cmbFSModeLocking.Items.AddRange(new object[] {
            "Un-Lock",
            "Lock"});
            this.cmbFSModeLocking.Location = new System.Drawing.Point(49, 28);
            this.cmbFSModeLocking.Name = "cmbFSModeLocking";
            this.cmbFSModeLocking.Size = new System.Drawing.Size(198, 21);
            this.cmbFSModeLocking.TabIndex = 0;
            // 
            // tabPageJTAGLocking
            // 
            this.tabPageJTAGLocking.Controls.Add(this.groupBox2);
            this.tabPageJTAGLocking.Location = new System.Drawing.Point(4, 25);
            this.tabPageJTAGLocking.Name = "tabPageJTAGLocking";
            this.tabPageJTAGLocking.Size = new System.Drawing.Size(493, 344);
            this.tabPageJTAGLocking.TabIndex = 16;
            this.tabPageJTAGLocking.Text = "JTAG Locking";
            this.tabPageJTAGLocking.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cmbJTAGLocking);
            this.groupBox2.ForeColor = System.Drawing.Color.Black;
            this.groupBox2.Location = new System.Drawing.Point(103, 102);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(291, 65);
            this.groupBox2.TabIndex = 46;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "JTAG Locking";
            // 
            // cmbJTAGLocking
            // 
            this.cmbJTAGLocking.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbJTAGLocking.FormattingEnabled = true;
            this.cmbJTAGLocking.Items.AddRange(new object[] {
            "Un-Lock",
            "Lock"});
            this.cmbJTAGLocking.Location = new System.Drawing.Point(49, 28);
            this.cmbJTAGLocking.Name = "cmbJTAGLocking";
            this.cmbJTAGLocking.Size = new System.Drawing.Size(198, 21);
            this.cmbJTAGLocking.TabIndex = 0;
            // 
            // tabPageLANID
            // 
            this.tabPageLANID.Controls.Add(this.label2);
            this.tabPageLANID.Controls.Add(this.groupBox3);
            this.tabPageLANID.Location = new System.Drawing.Point(4, 25);
            this.tabPageLANID.Name = "tabPageLANID";
            this.tabPageLANID.Size = new System.Drawing.Size(493, 344);
            this.tabPageLANID.TabIndex = 17;
            this.tabPageLANID.Text = "LAN ID";
            this.tabPageLANID.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(203, 181);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 13);
            this.label2.TabIndex = 48;
            this.label2.Text = "*Hex (XXXXXXXX)";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtLanID);
            this.groupBox3.ForeColor = System.Drawing.Color.Black;
            this.groupBox3.Location = new System.Drawing.Point(103, 102);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(291, 65);
            this.groupBox3.TabIndex = 47;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "LAN ID";
            // 
            // txtLanID
            // 
            this.txtLanID.Location = new System.Drawing.Point(49, 28);
            this.txtLanID.MaxLength = 8;
            this.txtLanID.Name = "txtLanID";
            this.txtLanID.Size = new System.Drawing.Size(198, 20);
            this.txtLanID.TabIndex = 48;
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Un-Lock",
            "Lock"});
            this.comboBox1.Location = new System.Drawing.Point(49, 28);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(198, 21);
            this.comboBox1.TabIndex = 0;
            // 
            // MiscellaneousProgrammability
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(735, 418);
            this.Controls.Add(this.tabControlWriteCommand);
            this.Controls.Add(this.TreeViewExplorer);
            this.Controls.Add(this.tsConfiguration);
            this.Name = "MiscellaneousProgrammability";
            this.Text = "Miscellaneous Programmability";
            this.Load += new System.EventHandler(this.FrmFieldProgrammability_Load);
            this.tsConfiguration.ResumeLayout(false);
            this.tsConfiguration.PerformLayout();
            this.tabControlWriteCommand.ResumeLayout(false);
            this.tabPageImageActivation.ResumeLayout(false);
            this.grpBillingDate.ResumeLayout(false);
            this.grpBillingDate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGVReadRTC)).EndInit();
            this.tabPageResetMDBilling.ResumeLayout(false);
            this.tabPageResetMDBilling.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.tabPageDigitalOutput.ResumeLayout(false);
            this.tabPageDigitalOutput.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabPageBaudRate.ResumeLayout(false);
            this.grpBaud.ResumeLayout(false);
            this.grpBaud.PerformLayout();
            this.tabPageFSModeLocking.ResumeLayout(false);
            this.groupBox13.ResumeLayout(false);
            this.tabPageJTAGLocking.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.tabPageLANID.ResumeLayout(false);
            this.tabPageLANID.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip tsConfiguration;
        private System.Windows.Forms.ToolStripLabel lblWrite;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripLabel lblRead;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel lblClose;
        public System.Windows.Forms.TreeView TreeViewExplorer;
        private System.Windows.Forms.TabControl tabControlWriteCommand;
        private System.Windows.Forms.TabPage tabPageDigitalOutput;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TabPage tabPageResetMDBilling;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.CheckBox chkResetMDBilling;
        private System.Windows.Forms.TabPage tabPageImageActivation;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chkDigitalIOConfiguration;
        private System.Windows.Forms.TabPage tabPageBaudRate;
        private System.Windows.Forms.GroupBox grpBaud;
        private System.Windows.Forms.ComboBox cmbBaudRate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPageFSModeLocking;
        private System.Windows.Forms.GroupBox groupBox13;
        private System.Windows.Forms.ComboBox cmbFSModeLocking;
        private System.Windows.Forms.GroupBox grpBillingDate;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.DateTimePicker dtpicImageActivation;
        private System.Windows.Forms.DataGridView dGVReadRTC;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRTC;
        private System.Windows.Forms.TabPage tabPageJTAGLocking;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox cmbJTAGLocking;
        private System.Windows.Forms.TabPage tabPageLANID;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtLanID;
        private System.Windows.Forms.Label label2;
    }
}