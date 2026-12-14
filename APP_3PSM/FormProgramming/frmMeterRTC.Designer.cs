namespace APP_3Phase
{
    partial class frmMeterRTC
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
            this.timerUpdateRTC = new System.Windows.Forms.Timer(this.components);
            this.ts_ActionControl = new System.Windows.Forms.ToolStrip();
            this.cmbReadFrequency = new System.Windows.Forms.ToolStripComboBox();
            this.lblRead = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.lblWrite = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.lblStop = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.lblClear = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.lblExport = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lblClose = new System.Windows.Forms.ToolStripLabel();
            this.dGVReadRTC = new System.Windows.Forms.DataGridView();
            this.colSNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Colsystemrtc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRTC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDiff = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpRTC = new System.Windows.Forms.GroupBox();
            this.dtpicMeterRTC = new System.Windows.Forms.DateTimePicker();
            this.ts_ActionControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGVReadRTC)).BeginInit();
            this.grpRTC.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerUpdateRTC
            // 
            this.timerUpdateRTC.Enabled = true;
            this.timerUpdateRTC.Interval = 1000;
            // 
            // ts_ActionControl
            // 
            this.ts_ActionControl.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ts_ActionControl.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ts_ActionControl.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmbReadFrequency,
            this.lblRead,
            this.toolStripSeparator7,
            this.lblWrite,
            this.toolStripSeparator8,
            this.lblStop,
            this.toolStripSeparator2,
            this.lblClear,
            this.toolStripSeparator3,
            this.lblExport,
            this.toolStripSeparator1,
            this.lblClose});
            this.ts_ActionControl.Location = new System.Drawing.Point(0, 0);
            this.ts_ActionControl.Name = "ts_ActionControl";
            this.ts_ActionControl.Size = new System.Drawing.Size(549, 25);
            this.ts_ActionControl.TabIndex = 21;
            this.ts_ActionControl.Text = "toolStrip1";
            // 
            // cmbReadFrequency
            // 
            this.cmbReadFrequency.AutoSize = false;
            this.cmbReadFrequency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReadFrequency.DropDownWidth = 80;
            this.cmbReadFrequency.Items.AddRange(new object[] {
            "Manual",
            "Auto"});
            this.cmbReadFrequency.Name = "cmbReadFrequency";
            this.cmbReadFrequency.Size = new System.Drawing.Size(121, 23);
            // 
            // lblRead
            // 
            this.lblRead.Name = "lblRead";
            this.lblRead.Size = new System.Drawing.Size(38, 22);
            this.lblRead.Text = "Read";
            this.lblRead.Click += new System.EventHandler(this.lblRead_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(6, 25);
            // 
            // lblWrite
            // 
            this.lblWrite.Name = "lblWrite";
            this.lblWrite.Size = new System.Drawing.Size(39, 22);
            this.lblWrite.Text = "Write";
            this.lblWrite.Click += new System.EventHandler(this.lblWrite_Click);
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(6, 25);
            // 
            // lblStop
            // 
            this.lblStop.Name = "lblStop";
            this.lblStop.Size = new System.Drawing.Size(35, 22);
            this.lblStop.Text = "Stop";
            this.lblStop.Click += new System.EventHandler(this.lblStop_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // lblClear
            // 
            this.lblClear.Name = "lblClear";
            this.lblClear.Size = new System.Drawing.Size(38, 22);
            this.lblClear.Text = "Clear";
            this.lblClear.Click += new System.EventHandler(this.lblClear_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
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
            // dGVReadRTC
            // 
            this.dGVReadRTC.AllowUserToAddRows = false;
            this.dGVReadRTC.AllowUserToDeleteRows = false;
            this.dGVReadRTC.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVReadRTC.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSNo,
            this.Colsystemrtc,
            this.colRTC,
            this.ColDiff});
            this.dGVReadRTC.Location = new System.Drawing.Point(12, 78);
            this.dGVReadRTC.Name = "dGVReadRTC";
            this.dGVReadRTC.ReadOnly = true;
            this.dGVReadRTC.Size = new System.Drawing.Size(525, 241);
            this.dGVReadRTC.TabIndex = 22;
            // 
            // colSNo
            // 
            this.colSNo.HeaderText = "S.No.";
            this.colSNo.Name = "colSNo";
            this.colSNo.ReadOnly = true;
            this.colSNo.Width = 40;
            // 
            // Colsystemrtc
            // 
            this.Colsystemrtc.HeaderText = "System RTC";
            this.Colsystemrtc.Name = "Colsystemrtc";
            this.Colsystemrtc.ReadOnly = true;
            this.Colsystemrtc.Width = 160;
            // 
            // colRTC
            // 
            this.colRTC.HeaderText = "Meter RTC";
            this.colRTC.Name = "colRTC";
            this.colRTC.ReadOnly = true;
            this.colRTC.Width = 160;
            // 
            // ColDiff
            // 
            this.ColDiff.HeaderText = "RTC Deviation";
            this.ColDiff.Name = "ColDiff";
            this.ColDiff.ReadOnly = true;
            // 
            // grpRTC
            // 
            this.grpRTC.Controls.Add(this.dtpicMeterRTC);
            this.grpRTC.Location = new System.Drawing.Point(12, 29);
            this.grpRTC.Name = "grpRTC";
            this.grpRTC.Size = new System.Drawing.Size(525, 43);
            this.grpRTC.TabIndex = 23;
            this.grpRTC.TabStop = false;
            this.grpRTC.Enter += new System.EventHandler(this.grpRTC_Enter);
            // 
            // dtpicMeterRTC
            // 
            this.dtpicMeterRTC.CustomFormat = "dd/MM/yy  HH:mm:ss";
            this.dtpicMeterRTC.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpicMeterRTC.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpicMeterRTC.Location = new System.Drawing.Point(163, 12);
            this.dtpicMeterRTC.Name = "dtpicMeterRTC";
            this.dtpicMeterRTC.Size = new System.Drawing.Size(185, 26);
            this.dtpicMeterRTC.TabIndex = 15;
            // 
            // frmMeterRTC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(549, 331);
            this.Controls.Add(this.grpRTC);
            this.Controls.Add(this.dGVReadRTC);
            this.Controls.Add(this.ts_ActionControl);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMeterRTC";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Meter RTC";
            this.Load += new System.EventHandler(this.frmMeterRTC_Load);
            this.ts_ActionControl.ResumeLayout(false);
            this.ts_ActionControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGVReadRTC)).EndInit();
            this.grpRTC.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timerUpdateRTC;
        private System.Windows.Forms.ToolStrip ts_ActionControl;
        private System.Windows.Forms.ToolStripComboBox cmbReadFrequency;
        private System.Windows.Forms.ToolStripLabel lblRead;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripLabel lblWrite;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripLabel lblStop;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripLabel lblClear;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripLabel lblExport;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel lblClose;
        private System.Windows.Forms.DataGridView dGVReadRTC;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Colsystemrtc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRTC;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDiff;
        private System.Windows.Forms.GroupBox grpRTC;
        private System.Windows.Forms.DateTimePicker dtpicMeterRTC;
    }
}