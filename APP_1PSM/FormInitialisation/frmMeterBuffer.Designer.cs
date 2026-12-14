namespace App_1Phase.FormInitialisation
{
    partial class frmMeterBuffer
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
            this.dgvMeterBuffer = new System.Windows.Forms.DataGridView();
            this.Sno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RMSVoltage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RMSPhaseCurrent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RMSNeutralCurrent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ActivePhasePower = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ActiveNeutralPower = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ApparentPhasePower = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ApparentNeutralPower = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ReactivePhasePower = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ReactiveNeutralPower = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Frequency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Temperature = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DCFieldStrength = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PFActive = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PFReactive = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TestStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MainBatteryVoltage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RTCBatteryVoltage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColPinStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColMagnetronTampercount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PushButtonCounter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ACMagnetCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MagnetTamperCounts = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CaseTamperCounts = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CommsStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColHallSensorPinStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ts_ActionControl = new System.Windows.Forms.ToolStrip();
            this.lblRead = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.lblStop = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.lblExport = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lblClose = new System.Windows.Forms.ToolStripLabel();
            this.toolStripCmbDecimal = new System.Windows.Forms.ToolStripComboBox();
            this.cmbSensorSelection = new System.Windows.Forms.ToolStripComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMeterBuffer)).BeginInit();
            this.ts_ActionControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvMeterBuffer
            // 
            this.dgvMeterBuffer.AllowUserToAddRows = false;
            this.dgvMeterBuffer.AllowUserToDeleteRows = false;
            this.dgvMeterBuffer.AllowUserToResizeColumns = false;
            this.dgvMeterBuffer.AllowUserToResizeRows = false;
            this.dgvMeterBuffer.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMeterBuffer.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Sno,
            this.RMSVoltage,
            this.RMSPhaseCurrent,
            this.RMSNeutralCurrent,
            this.ActivePhasePower,
            this.ActiveNeutralPower,
            this.ApparentPhasePower,
            this.ApparentNeutralPower,
            this.ReactivePhasePower,
            this.ReactiveNeutralPower,
            this.Frequency,
            this.Temperature,
            this.DCFieldStrength,
            this.PFActive,
            this.PFReactive,
            this.TestStatus,
            this.MainBatteryVoltage,
            this.RTCBatteryVoltage,
            this.ColPinStatus,
            this.ColMagnetronTampercount,
            this.PushButtonCounter,
            this.ACMagnetCount,
            this.MagnetTamperCounts,
            this.CaseTamperCounts,
            this.CommsStatus,
            this.ColHallSensorPinStatus});
            this.dgvMeterBuffer.Location = new System.Drawing.Point(5, 28);
            this.dgvMeterBuffer.Name = "dgvMeterBuffer";
            this.dgvMeterBuffer.Size = new System.Drawing.Size(1144, 427);
            this.dgvMeterBuffer.TabIndex = 1;
            // 
            // Sno
            // 
            this.Sno.HeaderText = "S. No.";
            this.Sno.Name = "Sno";
            this.Sno.Width = 40;
            // 
            // RMSVoltage
            // 
            this.RMSVoltage.HeaderText = "RMS Voltage (Volt)";
            this.RMSVoltage.Name = "RMSVoltage";
            this.RMSVoltage.ReadOnly = true;
            this.RMSVoltage.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.RMSVoltage.Width = 50;
            // 
            // RMSPhaseCurrent
            // 
            this.RMSPhaseCurrent.HeaderText = "RMS Phase Current (Amp)";
            this.RMSPhaseCurrent.Name = "RMSPhaseCurrent";
            this.RMSPhaseCurrent.ReadOnly = true;
            this.RMSPhaseCurrent.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.RMSPhaseCurrent.Width = 50;
            // 
            // RMSNeutralCurrent
            // 
            this.RMSNeutralCurrent.HeaderText = "RMS Neutral Current (Amp)";
            this.RMSNeutralCurrent.Name = "RMSNeutralCurrent";
            this.RMSNeutralCurrent.ReadOnly = true;
            this.RMSNeutralCurrent.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.RMSNeutralCurrent.Width = 50;
            // 
            // ActivePhasePower
            // 
            this.ActivePhasePower.HeaderText = "Active Phase Power (KW)";
            this.ActivePhasePower.Name = "ActivePhasePower";
            this.ActivePhasePower.ReadOnly = true;
            this.ActivePhasePower.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ActivePhasePower.Width = 50;
            // 
            // ActiveNeutralPower
            // 
            this.ActiveNeutralPower.HeaderText = "Active Neutral Power (KW)";
            this.ActiveNeutralPower.Name = "ActiveNeutralPower";
            this.ActiveNeutralPower.ReadOnly = true;
            this.ActiveNeutralPower.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ActiveNeutralPower.Width = 70;
            // 
            // ApparentPhasePower
            // 
            this.ApparentPhasePower.HeaderText = "Apparent  Phase Power (kVA)";
            this.ApparentPhasePower.Name = "ApparentPhasePower";
            this.ApparentPhasePower.ReadOnly = true;
            this.ApparentPhasePower.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ApparentPhasePower.Width = 70;
            // 
            // ApparentNeutralPower
            // 
            this.ApparentNeutralPower.HeaderText = "Apparent Neutral Power (kVA)";
            this.ApparentNeutralPower.Name = "ApparentNeutralPower";
            this.ApparentNeutralPower.ReadOnly = true;
            this.ApparentNeutralPower.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ApparentNeutralPower.Width = 70;
            // 
            // ReactivePhasePower
            // 
            this.ReactivePhasePower.HeaderText = "Reactive Phase Power (kVAr)";
            this.ReactivePhasePower.Name = "ReactivePhasePower";
            this.ReactivePhasePower.ReadOnly = true;
            this.ReactivePhasePower.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ReactivePhasePower.Width = 70;
            // 
            // ReactiveNeutralPower
            // 
            this.ReactiveNeutralPower.HeaderText = "Reactive Neutral Power (kVAr)";
            this.ReactiveNeutralPower.Name = "ReactiveNeutralPower";
            this.ReactiveNeutralPower.ReadOnly = true;
            this.ReactiveNeutralPower.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ReactiveNeutralPower.Width = 70;
            // 
            // Frequency
            // 
            this.Frequency.HeaderText = "Frequency (Hz)";
            this.Frequency.Name = "Frequency";
            this.Frequency.ReadOnly = true;
            this.Frequency.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Frequency.Width = 60;
            // 
            // Temperature
            // 
            this.Temperature.HeaderText = "Temperature";
            this.Temperature.Name = "Temperature";
            this.Temperature.Width = 70;
            // 
            // DCFieldStrength
            // 
            this.DCFieldStrength.HeaderText = "DC Field Strength";
            this.DCFieldStrength.Name = "DCFieldStrength";
            this.DCFieldStrength.Width = 50;
            // 
            // PFActive
            // 
            this.PFActive.HeaderText = "PF Active";
            this.PFActive.Name = "PFActive";
            this.PFActive.Width = 50;
            // 
            // PFReactive
            // 
            this.PFReactive.HeaderText = "PF Reactive";
            this.PFReactive.Name = "PFReactive";
            this.PFReactive.ReadOnly = true;
            this.PFReactive.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PFReactive.Width = 60;
            // 
            // TestStatus
            // 
            this.TestStatus.HeaderText = "Test Status";
            this.TestStatus.Name = "TestStatus";
            this.TestStatus.Width = 40;
            // 
            // MainBatteryVoltage
            // 
            this.MainBatteryVoltage.HeaderText = "Main Battery Voltage";
            this.MainBatteryVoltage.Name = "MainBatteryVoltage";
            this.MainBatteryVoltage.Width = 50;
            // 
            // RTCBatteryVoltage
            // 
            this.RTCBatteryVoltage.HeaderText = "RTC Battery Voltage";
            this.RTCBatteryVoltage.Name = "RTCBatteryVoltage";
            this.RTCBatteryVoltage.Width = 50;
            // 
            // ColPinStatus
            // 
            this.ColPinStatus.HeaderText = "Login PIN Status";
            this.ColPinStatus.Name = "ColPinStatus";
            this.ColPinStatus.Width = 50;
            // 
            // ColMagnetronTampercount
            // 
            this.ColMagnetronTampercount.HeaderText = "Magnetron Tamper count";
            this.ColMagnetronTampercount.Name = "ColMagnetronTampercount";
            // 
            // PushButtonCounter
            // 
            this.PushButtonCounter.HeaderText = "Push Button Counter";
            this.PushButtonCounter.Name = "PushButtonCounter";
            this.PushButtonCounter.Width = 50;
            // 
            // ACMagnetCount
            // 
            this.ACMagnetCount.HeaderText = "AC Mgt Field Count";
            this.ACMagnetCount.Name = "ACMagnetCount";
            this.ACMagnetCount.Width = 40;
            // 
            // MagnetTamperCounts
            // 
            this.MagnetTamperCounts.HeaderText = "Magnet Tamper Counts";
            this.MagnetTamperCounts.Name = "MagnetTamperCounts";
            this.MagnetTamperCounts.Width = 50;
            // 
            // CaseTamperCounts
            // 
            this.CaseTamperCounts.HeaderText = "Case Tamper Counts";
            this.CaseTamperCounts.Name = "CaseTamperCounts";
            this.CaseTamperCounts.Width = 50;
            // 
            // CommsStatus
            // 
            this.CommsStatus.HeaderText = "Comms Status";
            this.CommsStatus.Name = "CommsStatus";
            this.CommsStatus.Width = 80;
            // 
            // ColHallSensorPinStatus
            // 
            this.ColHallSensorPinStatus.HeaderText = "Hall Sensor";
            this.ColHallSensorPinStatus.Name = "ColHallSensorPinStatus";
            this.ColHallSensorPinStatus.Width = 200;
            // 
            // ts_ActionControl
            // 
            this.ts_ActionControl.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ts_ActionControl.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ts_ActionControl.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblRead,
            this.toolStripSeparator7,
            this.lblStop,
            this.toolStripSeparator8,
            this.lblExport,
            this.toolStripSeparator1,
            this.lblClose,
            this.toolStripCmbDecimal,
            this.cmbSensorSelection});
            this.ts_ActionControl.Location = new System.Drawing.Point(0, 0);
            this.ts_ActionControl.Name = "ts_ActionControl";
            this.ts_ActionControl.Size = new System.Drawing.Size(1161, 25);
            this.ts_ActionControl.TabIndex = 18;
            this.ts_ActionControl.Text = "toolStrip1";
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
            // lblStop
            // 
            this.lblStop.Name = "lblStop";
            this.lblStop.Size = new System.Drawing.Size(35, 22);
            this.lblStop.Text = "Stop";
            this.lblStop.Click += new System.EventHandler(this.lblStop_Click);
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
            // toolStripCmbDecimal
            // 
            this.toolStripCmbDecimal.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripCmbDecimal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.toolStripCmbDecimal.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.toolStripCmbDecimal.Items.AddRange(new object[] {
            "3 Decimal",
            "5 Decimal"});
            this.toolStripCmbDecimal.Name = "toolStripCmbDecimal";
            this.toolStripCmbDecimal.Size = new System.Drawing.Size(121, 25);
            this.toolStripCmbDecimal.SelectedIndexChanged += new System.EventHandler(this.toolStripCmbDecimal_SelectedIndexChanged);
            // 
            // cmbSensorSelection
            // 
            this.cmbSensorSelection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSensorSelection.Items.AddRange(new object[] {
            "Hall Sensor",
            "3D Magnet Sensor "});
            this.cmbSensorSelection.Name = "cmbSensorSelection";
            this.cmbSensorSelection.Size = new System.Drawing.Size(121, 25);
            this.cmbSensorSelection.SelectedIndexChanged += new System.EventHandler(this.cmbSensorSelection_SelectedIndexChanged);
            // 
            // frmMeterBuffer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1161, 478);
            this.Controls.Add(this.ts_ActionControl);
            this.Controls.Add(this.dgvMeterBuffer);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMeterBuffer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Read Meter Buffer";
            this.Load += new System.EventHandler(this.frmMeterBuffer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMeterBuffer)).EndInit();
            this.ts_ActionControl.ResumeLayout(false);
            this.ts_ActionControl.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMeterBuffer;
        private System.Windows.Forms.ToolStrip ts_ActionControl;
        private System.Windows.Forms.ToolStripLabel lblRead;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripLabel lblStop;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripLabel lblExport;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel lblClose;
        private System.Windows.Forms.ToolStripComboBox toolStripCmbDecimal;
        private System.Windows.Forms.DataGridViewTextBoxColumn Sno;
        private System.Windows.Forms.DataGridViewTextBoxColumn RMSVoltage;
        private System.Windows.Forms.DataGridViewTextBoxColumn RMSPhaseCurrent;
        private System.Windows.Forms.DataGridViewTextBoxColumn RMSNeutralCurrent;
        private System.Windows.Forms.DataGridViewTextBoxColumn ActivePhasePower;
        private System.Windows.Forms.DataGridViewTextBoxColumn ActiveNeutralPower;
        private System.Windows.Forms.DataGridViewTextBoxColumn ApparentPhasePower;
        private System.Windows.Forms.DataGridViewTextBoxColumn ApparentNeutralPower;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReactivePhasePower;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReactiveNeutralPower;
        private System.Windows.Forms.DataGridViewTextBoxColumn Frequency;
        private System.Windows.Forms.DataGridViewTextBoxColumn Temperature;
        private System.Windows.Forms.DataGridViewTextBoxColumn DCFieldStrength;
        private System.Windows.Forms.DataGridViewTextBoxColumn PFActive;
        private System.Windows.Forms.DataGridViewTextBoxColumn PFReactive;
        private System.Windows.Forms.DataGridViewTextBoxColumn TestStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn MainBatteryVoltage;
        private System.Windows.Forms.DataGridViewTextBoxColumn RTCBatteryVoltage;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPinStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColMagnetronTampercount;
        private System.Windows.Forms.DataGridViewTextBoxColumn PushButtonCounter;
        private System.Windows.Forms.DataGridViewTextBoxColumn ACMagnetCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn MagnetTamperCounts;
        private System.Windows.Forms.DataGridViewTextBoxColumn CaseTamperCounts;
        private System.Windows.Forms.DataGridViewTextBoxColumn CommsStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColHallSensorPinStatus;
        private System.Windows.Forms.ToolStripComboBox cmbSensorSelection;
    }
}