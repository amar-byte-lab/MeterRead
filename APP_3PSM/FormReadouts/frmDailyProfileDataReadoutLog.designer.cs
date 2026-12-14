namespace APP_3Phase
{
    partial class frmDailyProfileDataReadoutLog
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
            this.grpcontrol = new System.Windows.Forms.GroupBox();
            this.dtPickerFrom = new System.Windows.Forms.DateTimePicker();
            this.rdBtnReadComplete = new System.Windows.Forms.RadioButton();
            this.label4 = new System.Windows.Forms.Label();
            this.dtPickerTo = new System.Windows.Forms.DateTimePicker();
            this.rdBtnReadBetween = new System.Windows.Forms.RadioButton();
            this.dgvDSProfile = new System.Windows.Forms.DataGridView();
            this.ts_ActionControl = new System.Windows.Forms.ToolStrip();
            this.lblCaptureobject = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.lblReadData = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.lblExport = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lblClose = new System.Windows.Forms.ToolStripLabel();
            this.grpcontrol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSProfile)).BeginInit();
            this.ts_ActionControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpcontrol
            // 
            this.grpcontrol.Controls.Add(this.dtPickerFrom);
            this.grpcontrol.Controls.Add(this.rdBtnReadComplete);
            this.grpcontrol.Controls.Add(this.label4);
            this.grpcontrol.Controls.Add(this.dtPickerTo);
            this.grpcontrol.Controls.Add(this.rdBtnReadBetween);
            this.grpcontrol.Location = new System.Drawing.Point(12, 28);
            this.grpcontrol.Name = "grpcontrol";
            this.grpcontrol.Size = new System.Drawing.Size(915, 54);
            this.grpcontrol.TabIndex = 1;
            this.grpcontrol.TabStop = false;
            // 
            // dtPickerFrom
            // 
            this.dtPickerFrom.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            this.dtPickerFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtPickerFrom.Location = new System.Drawing.Point(426, 20);
            this.dtPickerFrom.Name = "dtPickerFrom";
            this.dtPickerFrom.Size = new System.Drawing.Size(151, 20);
            this.dtPickerFrom.TabIndex = 19;
            // 
            // rdBtnReadComplete
            // 
            this.rdBtnReadComplete.AutoSize = true;
            this.rdBtnReadComplete.Checked = true;
            this.rdBtnReadComplete.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdBtnReadComplete.Location = new System.Drawing.Point(121, 22);
            this.rdBtnReadComplete.Name = "rdBtnReadComplete";
            this.rdBtnReadComplete.Size = new System.Drawing.Size(110, 17);
            this.rdBtnReadComplete.TabIndex = 14;
            this.rdBtnReadComplete.TabStop = true;
            this.rdBtnReadComplete.Text = "Read complete";
            this.rdBtnReadComplete.UseVisualStyleBackColor = true;
            this.rdBtnReadComplete.Click += new System.EventHandler(this.rdBtnReadComplete_Click);
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(583, 26);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(20, 13);
            this.label4.TabIndex = 15;
            this.label4.Text = "To";
            // 
            // dtPickerTo
            // 
            this.dtPickerTo.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            this.dtPickerTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtPickerTo.Location = new System.Drawing.Point(609, 19);
            this.dtPickerTo.Name = "dtPickerTo";
            this.dtPickerTo.Size = new System.Drawing.Size(151, 20);
            this.dtPickerTo.TabIndex = 18;
            // 
            // rdBtnReadBetween
            // 
            this.rdBtnReadBetween.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdBtnReadBetween.AutoSize = true;
            this.rdBtnReadBetween.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdBtnReadBetween.Location = new System.Drawing.Point(264, 22);
            this.rdBtnReadBetween.Name = "rdBtnReadBetween";
            this.rdBtnReadBetween.Size = new System.Drawing.Size(154, 17);
            this.rdBtnReadBetween.TabIndex = 16;
            this.rdBtnReadBetween.TabStop = true;
            this.rdBtnReadBetween.Text = "Read Profile By Range";
            this.rdBtnReadBetween.UseVisualStyleBackColor = true;
            this.rdBtnReadBetween.Click += new System.EventHandler(this.rdBtnReadBetween_Click);
            // 
            // dgvDSProfile
            // 
            this.dgvDSProfile.AllowUserToAddRows = false;
            this.dgvDSProfile.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Cornsilk;
            this.dgvDSProfile.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDSProfile.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.InactiveCaption;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDSProfile.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDSProfile.Location = new System.Drawing.Point(12, 88);
            this.dgvDSProfile.Name = "dgvDSProfile";
            this.dgvDSProfile.ReadOnly = true;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.AliceBlue;
            this.dgvDSProfile.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDSProfile.Size = new System.Drawing.Size(919, 429);
            this.dgvDSProfile.TabIndex = 10;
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
            this.ts_ActionControl.Size = new System.Drawing.Size(939, 25);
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
            // frmDailyProfileDataReadoutLog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(939, 525);
            this.Controls.Add(this.ts_ActionControl);
            this.Controls.Add(this.grpcontrol);
            this.Controls.Add(this.dgvDSProfile);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDailyProfileDataReadoutLog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Daily Profile Data Readout";
            this.Load += new System.EventHandler(this.frmLoadSurvey_Load);
            this.grpcontrol.ResumeLayout(false);
            this.grpcontrol.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSProfile)).EndInit();
            this.ts_ActionControl.ResumeLayout(false);
            this.ts_ActionControl.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpcontrol;
        private System.Windows.Forms.RadioButton rdBtnReadComplete;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtPickerTo;
        private System.Windows.Forms.RadioButton rdBtnReadBetween;
        private System.Windows.Forms.DataGridView dgvDSProfile;
        private System.Windows.Forms.ToolStrip ts_ActionControl;
        private System.Windows.Forms.ToolStripLabel lblCaptureobject;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripLabel lblReadData;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripLabel lblExport;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel lblClose;
        private System.Windows.Forms.DateTimePicker dtPickerFrom;



    }
}
