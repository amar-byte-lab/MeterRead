namespace App_1Phase
{
    partial class frmLoadSwitchProfileDataReadout
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvLoadSwitchProfile = new System.Windows.Forms.DataGridView();
            this.ts_ActionControl = new System.Windows.Forms.ToolStrip();
            this.lblCaptureobject = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.lblReadData = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.lblExport = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lblClose = new System.Windows.Forms.ToolStripLabel();
            this.grpControls = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.chkLoadSwitchByRange = new System.Windows.Forms.RadioButton();
            this.dtPickerFrom = new System.Windows.Forms.DateTimePicker();
            this.dtPickerTo = new System.Windows.Forms.DateTimePicker();
            this.chkLoadSwitchComplete = new System.Windows.Forms.RadioButton();
            this.chkLoadSwitchLast = new System.Windows.Forms.RadioButton();
            this.cmbLoadSwitchFrom = new System.Windows.Forms.ComboBox();
            this.cmbLoadSwitchLast = new System.Windows.Forms.ComboBox();
            this.cmbLoadSwitchTo = new System.Windows.Forms.ComboBox();
            this.chkLoadSwitchByEntry = new System.Windows.Forms.RadioButton();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoadSwitchProfile)).BeginInit();
            this.ts_ActionControl.SuspendLayout();
            this.grpControls.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvLoadSwitchProfile
            // 
            this.dgvLoadSwitchProfile.AllowUserToAddRows = false;
            this.dgvLoadSwitchProfile.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Cornsilk;
            this.dgvLoadSwitchProfile.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvLoadSwitchProfile.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.InactiveCaption;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLoadSwitchProfile.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvLoadSwitchProfile.Location = new System.Drawing.Point(12, 98);
            this.dgvLoadSwitchProfile.Name = "dgvLoadSwitchProfile";
            this.dgvLoadSwitchProfile.ReadOnly = true;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.AliceBlue;
            this.dgvLoadSwitchProfile.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvLoadSwitchProfile.Size = new System.Drawing.Size(1237, 429);
            this.dgvLoadSwitchProfile.TabIndex = 10;
            // 
            // ts_ActionControl
            // 
            this.ts_ActionControl.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ts_ActionControl.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ts_ActionControl.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblCaptureobject,
            this.toolStripSeparator7,
            this.lblReadData,
            this.toolStripSeparator8,
            this.lblExport,
            this.toolStripSeparator1,
            this.lblClose});
            this.ts_ActionControl.Location = new System.Drawing.Point(0, 0);
            this.ts_ActionControl.Name = "ts_ActionControl";
            this.ts_ActionControl.Size = new System.Drawing.Size(1261, 25);
            this.ts_ActionControl.TabIndex = 21;
            this.ts_ActionControl.Text = "toolStrip1";
            // 
            // lblCaptureobject
            // 
            this.lblCaptureobject.Name = "lblCaptureobject";
            this.lblCaptureobject.Size = new System.Drawing.Size(96, 22);
            this.lblCaptureobject.Text = "Capture Object";
            this.lblCaptureobject.Click += new System.EventHandler(this.lblCaptureobject_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(6, 25);
            // 
            // lblReadData
            // 
            this.lblReadData.Name = "lblReadData";
            this.lblReadData.Size = new System.Drawing.Size(69, 22);
            this.lblReadData.Text = "Read Data";
            this.lblReadData.Click += new System.EventHandler(this.lblReadData_Click);
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(6, 25);
            // 
            // lblExport
            // 
            this.lblExport.Name = "lblExport";
            this.lblExport.Size = new System.Drawing.Size(46, 22);
            this.lblExport.Text = "Export";
            this.lblExport.Click += new System.EventHandler(this.lblExport_Click);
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
            // grpControls
            // 
            this.grpControls.Controls.Add(this.label2);
            this.grpControls.Controls.Add(this.label1);
            this.grpControls.Controls.Add(this.label3);
            this.grpControls.Controls.Add(this.chkLoadSwitchByRange);
            this.grpControls.Controls.Add(this.dtPickerFrom);
            this.grpControls.Controls.Add(this.dtPickerTo);
            this.grpControls.Controls.Add(this.chkLoadSwitchComplete);
            this.grpControls.Controls.Add(this.chkLoadSwitchLast);
            this.grpControls.Controls.Add(this.cmbLoadSwitchFrom);
            this.grpControls.Controls.Add(this.cmbLoadSwitchLast);
            this.grpControls.Controls.Add(this.cmbLoadSwitchTo);
            this.grpControls.Controls.Add(this.chkLoadSwitchByEntry);
            this.grpControls.Controls.Add(this.label4);
            this.grpControls.Location = new System.Drawing.Point(12, 28);
            this.grpControls.Name = "grpControls";
            this.grpControls.Size = new System.Drawing.Size(1237, 66);
            this.grpControls.TabIndex = 22;
            this.grpControls.TabStop = false;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(511, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(30, 13);
            this.label2.TabIndex = 36;
            this.label2.Text = "From";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(807, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(20, 13);
            this.label1.TabIndex = 35;
            this.label1.Text = "To";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(807, 18);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(30, 13);
            this.label3.TabIndex = 34;
            this.label3.Text = "From";
            // 
            // chkLoadSwitchByRange
            // 
            this.chkLoadSwitchByRange.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkLoadSwitchByRange.AutoSize = true;
            this.chkLoadSwitchByRange.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkLoadSwitchByRange.Location = new System.Drawing.Point(647, 27);
            this.chkLoadSwitchByRange.Name = "chkLoadSwitchByRange";
            this.chkLoadSwitchByRange.Size = new System.Drawing.Size(154, 17);
            this.chkLoadSwitchByRange.TabIndex = 33;
            this.chkLoadSwitchByRange.TabStop = true;
            this.chkLoadSwitchByRange.Text = "Read Profile By Range";
            this.chkLoadSwitchByRange.UseVisualStyleBackColor = true;
            this.chkLoadSwitchByRange.CheckedChanged += new System.EventHandler(this.rdBtnReadByRange_CheckedChanged);
            // 
            // dtPickerFrom
            // 
            this.dtPickerFrom.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            this.dtPickerFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtPickerFrom.Location = new System.Drawing.Point(843, 14);
            this.dtPickerFrom.Name = "dtPickerFrom";
            this.dtPickerFrom.Size = new System.Drawing.Size(144, 20);
            this.dtPickerFrom.TabIndex = 32;
            // 
            // dtPickerTo
            // 
            this.dtPickerTo.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            this.dtPickerTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtPickerTo.Location = new System.Drawing.Point(843, 40);
            this.dtPickerTo.Name = "dtPickerTo";
            this.dtPickerTo.Size = new System.Drawing.Size(147, 20);
            this.dtPickerTo.TabIndex = 31;
            // 
            // chkLoadSwitchComplete
            // 
            this.chkLoadSwitchComplete.AutoSize = true;
            this.chkLoadSwitchComplete.Checked = true;
            this.chkLoadSwitchComplete.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkLoadSwitchComplete.Location = new System.Drawing.Point(7, 27);
            this.chkLoadSwitchComplete.Name = "chkLoadSwitchComplete";
            this.chkLoadSwitchComplete.Size = new System.Drawing.Size(110, 17);
            this.chkLoadSwitchComplete.TabIndex = 15;
            this.chkLoadSwitchComplete.TabStop = true;
            this.chkLoadSwitchComplete.Text = "Read complete";
            this.chkLoadSwitchComplete.UseVisualStyleBackColor = true;
            this.chkLoadSwitchComplete.CheckedChanged += new System.EventHandler(this.rdBtnReadComplete_CheckedChanged);
            // 
            // chkLoadSwitchLast
            // 
            this.chkLoadSwitchLast.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkLoadSwitchLast.AutoSize = true;
            this.chkLoadSwitchLast.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkLoadSwitchLast.Location = new System.Drawing.Point(133, 27);
            this.chkLoadSwitchLast.Name = "chkLoadSwitchLast";
            this.chkLoadSwitchLast.Size = new System.Drawing.Size(122, 17);
            this.chkLoadSwitchLast.TabIndex = 16;
            this.chkLoadSwitchLast.TabStop = true;
            this.chkLoadSwitchLast.Text = "Read profile Last";
            this.chkLoadSwitchLast.UseVisualStyleBackColor = true;
            this.chkLoadSwitchLast.CheckedChanged += new System.EventHandler(this.rdBtnReadLast_CheckedChanged);
            // 
            // cmbLoadSwitchFrom
            // 
            this.cmbLoadSwitchFrom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbLoadSwitchFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoadSwitchFrom.FormattingEnabled = true;
            this.cmbLoadSwitchFrom.Location = new System.Drawing.Point(547, 12);
            this.cmbLoadSwitchFrom.Name = "cmbLoadSwitchFrom";
            this.cmbLoadSwitchFrom.Size = new System.Drawing.Size(78, 21);
            this.cmbLoadSwitchFrom.TabIndex = 20;
            // 
            // cmbLoadSwitchLast
            // 
            this.cmbLoadSwitchLast.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbLoadSwitchLast.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoadSwitchLast.FormattingEnabled = true;
            this.cmbLoadSwitchLast.Location = new System.Drawing.Point(261, 25);
            this.cmbLoadSwitchLast.Name = "cmbLoadSwitchLast";
            this.cmbLoadSwitchLast.Size = new System.Drawing.Size(72, 21);
            this.cmbLoadSwitchLast.TabIndex = 17;
            // 
            // cmbLoadSwitchTo
            // 
            this.cmbLoadSwitchTo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbLoadSwitchTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoadSwitchTo.FormattingEnabled = true;
            this.cmbLoadSwitchTo.Location = new System.Drawing.Point(547, 39);
            this.cmbLoadSwitchTo.Name = "cmbLoadSwitchTo";
            this.cmbLoadSwitchTo.Size = new System.Drawing.Size(80, 21);
            this.cmbLoadSwitchTo.TabIndex = 21;
            // 
            // chkLoadSwitchByEntry
            // 
            this.chkLoadSwitchByEntry.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkLoadSwitchByEntry.AutoSize = true;
            this.chkLoadSwitchByEntry.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkLoadSwitchByEntry.Location = new System.Drawing.Point(372, 29);
            this.chkLoadSwitchByEntry.Name = "chkLoadSwitchByEntry";
            this.chkLoadSwitchByEntry.Size = new System.Drawing.Size(145, 17);
            this.chkLoadSwitchByEntry.TabIndex = 19;
            this.chkLoadSwitchByEntry.TabStop = true;
            this.chkLoadSwitchByEntry.Text = "Read profile By Entry";
            this.chkLoadSwitchByEntry.UseVisualStyleBackColor = true;
            this.chkLoadSwitchByEntry.CheckedChanged += new System.EventHandler(this.rdBtnReadByEntry_CheckedChanged);
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(521, 42);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(20, 13);
            this.label4.TabIndex = 18;
            this.label4.Text = "To";
            // 
            // frmLoadSwitchProfileDataReadout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1261, 539);
            this.Controls.Add(this.grpControls);
            this.Controls.Add(this.ts_ActionControl);
            this.Controls.Add(this.dgvLoadSwitchProfile);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmLoadSwitchProfileDataReadout";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Load Switch Profile Readout";
            this.Load += new System.EventHandler(this.frmLoadSurvey_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoadSwitchProfile)).EndInit();
            this.ts_ActionControl.ResumeLayout(false);
            this.ts_ActionControl.PerformLayout();
            this.grpControls.ResumeLayout(false);
            this.grpControls.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvLoadSwitchProfile;
        private System.Windows.Forms.ToolStrip ts_ActionControl;
        private System.Windows.Forms.ToolStripLabel lblCaptureobject;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripLabel lblReadData;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripLabel lblExport;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel lblClose;
        private System.Windows.Forms.GroupBox grpControls;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton chkLoadSwitchByRange;
        private System.Windows.Forms.DateTimePicker dtPickerFrom;
        private System.Windows.Forms.DateTimePicker dtPickerTo;
        private System.Windows.Forms.RadioButton chkLoadSwitchComplete;
        private System.Windows.Forms.RadioButton chkLoadSwitchLast;
        private System.Windows.Forms.ComboBox cmbLoadSwitchFrom;
        private System.Windows.Forms.ComboBox cmbLoadSwitchLast;
        private System.Windows.Forms.ComboBox cmbLoadSwitchTo;
        private System.Windows.Forms.RadioButton chkLoadSwitchByEntry;
        private System.Windows.Forms.Label label4;



    }
}
