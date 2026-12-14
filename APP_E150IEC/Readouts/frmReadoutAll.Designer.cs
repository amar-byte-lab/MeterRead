namespace APP_1PhaseNonDLMS
{
    partial class frmReadoutAll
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReadoutAll));
            this.grpReadoutSelection = new System.Windows.Forms.GroupBox();
            this.chkAutoUpload = new System.Windows.Forms.CheckBox();
            this.TickDS = new System.Windows.Forms.PictureBox();
            this.TickLS = new System.Windows.Forms.PictureBox();
            this.TickTamper = new System.Windows.Forms.PictureBox();
            this.TickBilling = new System.Windows.Forms.PictureBox();
            this.chkDailyProfile = new System.Windows.Forms.CheckBox();
            this.chkTamper = new System.Windows.Forms.CheckBox();
            this.chkLoadSurvey = new System.Windows.Forms.CheckBox();
            this.chkBilling = new System.Windows.Forms.CheckBox();
            this.ts_ActionControl = new System.Windows.Forms.ToolStrip();
            this.lblReadConfig = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.lblReadData = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.lblUpload = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.lblClose = new System.Windows.Forms.ToolStripLabel();
            this.grpcontrol = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbDPdays = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbLPDays = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbTamperCounts = new System.Windows.Forms.ComboBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.chkSelectAll = new System.Windows.Forms.CheckBox();
            this.grpReadoutSelection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TickDS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TickLS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TickTamper)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TickBilling)).BeginInit();
            this.ts_ActionControl.SuspendLayout();
            this.grpcontrol.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpReadoutSelection
            // 
            this.grpReadoutSelection.Controls.Add(this.chkSelectAll);
            this.grpReadoutSelection.Controls.Add(this.chkAutoUpload);
            this.grpReadoutSelection.Controls.Add(this.TickDS);
            this.grpReadoutSelection.Controls.Add(this.TickLS);
            this.grpReadoutSelection.Controls.Add(this.TickTamper);
            this.grpReadoutSelection.Controls.Add(this.TickBilling);
            this.grpReadoutSelection.Controls.Add(this.chkDailyProfile);
            this.grpReadoutSelection.Controls.Add(this.chkTamper);
            this.grpReadoutSelection.Controls.Add(this.chkLoadSurvey);
            this.grpReadoutSelection.Controls.Add(this.chkBilling);
            this.grpReadoutSelection.Location = new System.Drawing.Point(17, 19);
            this.grpReadoutSelection.Name = "grpReadoutSelection";
            this.grpReadoutSelection.Size = new System.Drawing.Size(190, 156);
            this.grpReadoutSelection.TabIndex = 18;
            this.grpReadoutSelection.TabStop = false;
            this.grpReadoutSelection.Text = "Readout Selections";
            // 
            // chkAutoUpload
            // 
            this.chkAutoUpload.AutoSize = true;
            this.chkAutoUpload.Checked = true;
            this.chkAutoUpload.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoUpload.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAutoUpload.Location = new System.Drawing.Point(88, 134);
            this.chkAutoUpload.Name = "chkAutoUpload";
            this.chkAutoUpload.Size = new System.Drawing.Size(96, 17);
            this.chkAutoUpload.TabIndex = 51;
            this.chkAutoUpload.Text = "Auto Upload";
            this.chkAutoUpload.UseVisualStyleBackColor = true;
            // 
            // TickDS
            // 
            this.TickDS.Image = ((System.Drawing.Image)(resources.GetObject("TickDS.Image")));
            this.TickDS.Location = new System.Drawing.Point(162, 77);
            this.TickDS.Name = "TickDS";
            this.TickDS.Size = new System.Drawing.Size(12, 17);
            this.TickDS.TabIndex = 47;
            this.TickDS.TabStop = false;
            // 
            // TickLS
            // 
            this.TickLS.Image = ((System.Drawing.Image)(resources.GetObject("TickLS.Image")));
            this.TickLS.Location = new System.Drawing.Point(162, 100);
            this.TickLS.Name = "TickLS";
            this.TickLS.Size = new System.Drawing.Size(12, 17);
            this.TickLS.TabIndex = 45;
            this.TickLS.TabStop = false;
            // 
            // TickTamper
            // 
            this.TickTamper.Image = ((System.Drawing.Image)(resources.GetObject("TickTamper.Image")));
            this.TickTamper.Location = new System.Drawing.Point(162, 52);
            this.TickTamper.Name = "TickTamper";
            this.TickTamper.Size = new System.Drawing.Size(12, 17);
            this.TickTamper.TabIndex = 43;
            this.TickTamper.TabStop = false;
            // 
            // TickBilling
            // 
            this.TickBilling.Image = ((System.Drawing.Image)(resources.GetObject("TickBilling.Image")));
            this.TickBilling.Location = new System.Drawing.Point(162, 27);
            this.TickBilling.Name = "TickBilling";
            this.TickBilling.Size = new System.Drawing.Size(12, 17);
            this.TickBilling.TabIndex = 41;
            this.TickBilling.TabStop = false;
            // 
            // chkDailyProfile
            // 
            this.chkDailyProfile.AutoSize = true;
            this.chkDailyProfile.Checked = true;
            this.chkDailyProfile.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDailyProfile.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDailyProfile.Location = new System.Drawing.Point(7, 77);
            this.chkDailyProfile.Name = "chkDailyProfile";
            this.chkDailyProfile.Size = new System.Drawing.Size(125, 17);
            this.chkDailyProfile.TabIndex = 38;
            this.chkDailyProfile.Text = "Daily Profile Readout";
            this.chkDailyProfile.UseVisualStyleBackColor = true;
            // 
            // chkTamper
            // 
            this.chkTamper.AutoSize = true;
            this.chkTamper.Checked = true;
            this.chkTamper.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkTamper.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkTamper.Location = new System.Drawing.Point(6, 53);
            this.chkTamper.Name = "chkTamper";
            this.chkTamper.Size = new System.Drawing.Size(138, 17);
            this.chkTamper.TabIndex = 35;
            this.chkTamper.Text = "Tamper Profile Readout";
            this.chkTamper.UseVisualStyleBackColor = true;
            this.chkTamper.CheckedChanged += new System.EventHandler(this.chkTamper_CheckedChanged);
            // 
            // chkLoadSurvey
            // 
            this.chkLoadSurvey.AutoSize = true;
            this.chkLoadSurvey.Checked = true;
            this.chkLoadSurvey.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkLoadSurvey.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkLoadSurvey.Location = new System.Drawing.Point(6, 100);
            this.chkLoadSurvey.Name = "chkLoadSurvey";
            this.chkLoadSurvey.Size = new System.Drawing.Size(126, 17);
            this.chkLoadSurvey.TabIndex = 34;
            this.chkLoadSurvey.Text = "Load Profile Readout";
            this.chkLoadSurvey.UseVisualStyleBackColor = true;
            // 
            // chkBilling
            // 
            this.chkBilling.AutoSize = true;
            this.chkBilling.Checked = true;
            this.chkBilling.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkBilling.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkBilling.Location = new System.Drawing.Point(6, 28);
            this.chkBilling.Name = "chkBilling";
            this.chkBilling.Size = new System.Drawing.Size(146, 17);
            this.chkBilling.TabIndex = 33;
            this.chkBilling.Text = "General && Billing Readout";
            this.chkBilling.UseVisualStyleBackColor = true;
            // 
            // ts_ActionControl
            // 
            this.ts_ActionControl.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ts_ActionControl.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ts_ActionControl.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblReadConfig,
            this.toolStripSeparator3,
            this.lblReadData,
            this.toolStripSeparator8,
            this.lblUpload,
            this.toolStripSeparator2,
            this.lblClose});
            this.ts_ActionControl.Location = new System.Drawing.Point(0, 0);
            this.ts_ActionControl.Name = "ts_ActionControl";
            this.ts_ActionControl.Size = new System.Drawing.Size(464, 25);
            this.ts_ActionControl.TabIndex = 32;
            this.ts_ActionControl.Text = "toolStrip1";
            // 
            // lblReadConfig
            // 
            this.lblReadConfig.Name = "lblReadConfig";
            this.lblReadConfig.Size = new System.Drawing.Size(121, 22);
            this.lblReadConfig.Text = "Read Configuration";
            this.lblReadConfig.Click += new System.EventHandler(this.lblReadConfig_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // lblReadData
            // 
            this.lblReadData.Name = "lblReadData";
            this.lblReadData.Size = new System.Drawing.Size(69, 22);
            this.lblReadData.Text = "Read Data";
            this.lblReadData.ToolTipText = "Read Meter Data";
            this.lblReadData.Click += new System.EventHandler(this.lblReadData_Click);
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(6, 25);
            // 
            // lblUpload
            // 
            this.lblUpload.Name = "lblUpload";
            this.lblUpload.Size = new System.Drawing.Size(51, 22);
            this.lblUpload.Text = "Upload";
            this.lblUpload.ToolTipText = "Upload Readout File";
            this.lblUpload.Click += new System.EventHandler(this.lblUpload_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // lblClose
            // 
            this.lblClose.Name = "lblClose";
            this.lblClose.Size = new System.Drawing.Size(40, 22);
            this.lblClose.Text = "Close";
            this.lblClose.Click += new System.EventHandler(this.lblClose_Click);
            // 
            // grpcontrol
            // 
            this.grpcontrol.Controls.Add(this.groupBox1);
            this.grpcontrol.Controls.Add(this.grpReadoutSelection);
            this.grpcontrol.Location = new System.Drawing.Point(5, 26);
            this.grpcontrol.Name = "grpcontrol";
            this.grpcontrol.Size = new System.Drawing.Size(448, 192);
            this.grpcontrol.TabIndex = 34;
            this.grpcontrol.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.cmbDPdays);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cmbLPDays);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.cmbTamperCounts);
            this.groupBox1.Location = new System.Drawing.Point(213, 19);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(220, 156);
            this.groupBox1.TabIndex = 19;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Readout Configurations";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(19, 69);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Daily Profile Days";
            // 
            // cmbDPdays
            // 
            this.cmbDPdays.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDPdays.FormattingEnabled = true;
            this.cmbDPdays.Location = new System.Drawing.Point(114, 66);
            this.cmbDPdays.Name = "cmbDPdays";
            this.cmbDPdays.Size = new System.Drawing.Size(82, 21);
            this.cmbDPdays.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 105);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Load Profile Days";
            // 
            // cmbLPDays
            // 
            this.cmbLPDays.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLPDays.FormattingEnabled = true;
            this.cmbLPDays.Location = new System.Drawing.Point(114, 102);
            this.cmbLPDays.Name = "cmbLPDays";
            this.cmbLPDays.Size = new System.Drawing.Size(82, 21);
            this.cmbLPDays.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Tamper Counts";
            // 
            // cmbTamperCounts
            // 
            this.cmbTamperCounts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTamperCounts.FormattingEnabled = true;
            this.cmbTamperCounts.Location = new System.Drawing.Point(114, 25);
            this.cmbTamperCounts.Name = "cmbTamperCounts";
            this.cmbTamperCounts.Size = new System.Drawing.Size(82, 21);
            this.cmbTamperCounts.TabIndex = 0;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // chkSelectAll
            // 
            this.chkSelectAll.AutoSize = true;
            this.chkSelectAll.Checked = true;
            this.chkSelectAll.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSelectAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkSelectAll.Location = new System.Drawing.Point(6, 134);
            this.chkSelectAll.Name = "chkSelectAll";
            this.chkSelectAll.Size = new System.Drawing.Size(80, 17);
            this.chkSelectAll.TabIndex = 52;
            this.chkSelectAll.Text = "Select All";
            this.chkSelectAll.UseVisualStyleBackColor = true;
            this.chkSelectAll.CheckedChanged += new System.EventHandler(this.chkSelectAll_CheckedChanged);
            // 
            // frmReadoutAll
            // 
            this.ClientSize = new System.Drawing.Size(464, 225);
            this.Controls.Add(this.grpcontrol);
            this.Controls.Add(this.ts_ActionControl);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReadoutAll";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "All Data Readout";
            this.Load += new System.EventHandler(this.fAllDataRead_Load);
            this.grpReadoutSelection.ResumeLayout(false);
            this.grpReadoutSelection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TickDS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TickLS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TickTamper)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TickBilling)).EndInit();
            this.ts_ActionControl.ResumeLayout(false);
            this.ts_ActionControl.PerformLayout();
            this.grpcontrol.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpReadoutSelection;
        private System.Windows.Forms.CheckBox chkTamper;
        private System.Windows.Forms.CheckBox chkLoadSurvey;
        private System.Windows.Forms.CheckBox chkBilling;
        private System.Windows.Forms.CheckBox chkDailyProfile;
        private System.Windows.Forms.ToolStrip ts_ActionControl;
        private System.Windows.Forms.ToolStripLabel lblReadData;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripLabel lblClose;
        private System.Windows.Forms.GroupBox grpcontrol;
        private System.Windows.Forms.PictureBox TickBilling;
        private System.Windows.Forms.PictureBox TickTamper;
        private System.Windows.Forms.PictureBox TickLS;
        private System.Windows.Forms.PictureBox TickDS;
        private System.Windows.Forms.ToolStripLabel lblUpload;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.CheckBox chkAutoUpload;
        private System.Windows.Forms.ToolStripLabel lblReadConfig;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbDPdays;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbLPDays;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbTamperCounts;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.CheckBox chkSelectAll;


    }
}