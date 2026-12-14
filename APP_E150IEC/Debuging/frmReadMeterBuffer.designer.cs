namespace APP_1PhaseNonDLMS
{
    partial class frmReadMeterBuffer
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnsave = new System.Windows.Forms.Button();
            this.btnhold = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnRead = new System.Windows.Forms.Button();
            this.datagriddisplay = new System.Windows.Forms.DataGridView();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.stsmshreadbuffer = new System.Windows.Forms.ToolStripStatusLabel();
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
            this.Powerfactor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MagnetronStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MagnetronCounts = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DCHallSensorStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ACHallSensor1Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ACHallSensor2Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.datagriddisplay)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnsave);
            this.groupBox1.Controls.Add(this.btnhold);
            this.groupBox1.Controls.Add(this.btnCancel);
            this.groupBox1.Controls.Add(this.btnRead);
            this.groupBox1.Controls.Add(this.datagriddisplay);
            this.groupBox1.Location = new System.Drawing.Point(12, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1054, 479);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // btnsave
            // 
            this.btnsave.Location = new System.Drawing.Point(676, 443);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(60, 30);
            this.btnsave.TabIndex = 4;
            this.btnsave.Text = "Save";
            this.btnsave.UseVisualStyleBackColor = true;
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // btnhold
            // 
            this.btnhold.Location = new System.Drawing.Point(610, 443);
            this.btnhold.Name = "btnhold";
            this.btnhold.Size = new System.Drawing.Size(60, 30);
            this.btnhold.TabIndex = 3;
            this.btnhold.Text = "Hold";
            this.btnhold.UseVisualStyleBackColor = true;
            this.btnhold.Click += new System.EventHandler(this.btnhold_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(739, 443);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(60, 30);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnRead
            // 
            this.btnRead.Location = new System.Drawing.Point(544, 443);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(60, 30);
            this.btnRead.TabIndex = 1;
            this.btnRead.Text = "Read";
            this.btnRead.UseVisualStyleBackColor = true;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // datagriddisplay
            // 
            this.datagriddisplay.AllowUserToAddRows = false;
            this.datagriddisplay.AllowUserToDeleteRows = false;
            this.datagriddisplay.AllowUserToResizeColumns = false;
            this.datagriddisplay.AllowUserToResizeRows = false;
            this.datagriddisplay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.datagriddisplay.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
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
            this.Powerfactor,
            this.MagnetronStatus,
            this.MagnetronCounts,
            this.DCHallSensorStatus,
            this.ACHallSensor1Status,
            this.ACHallSensor2Status});
            this.datagriddisplay.Location = new System.Drawing.Point(4, 10);
            this.datagriddisplay.Name = "datagriddisplay";
            this.datagriddisplay.Size = new System.Drawing.Size(1044, 427);
            this.datagriddisplay.TabIndex = 0;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stsmshreadbuffer});
            this.statusStrip1.Location = new System.Drawing.Point(0, 484);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1072, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // stsmshreadbuffer
            // 
            this.stsmshreadbuffer.BackColor = System.Drawing.SystemColors.Control;
            this.stsmshreadbuffer.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.stsmshreadbuffer.ForeColor = System.Drawing.Color.Green;
            this.stsmshreadbuffer.Name = "stsmshreadbuffer";
            this.stsmshreadbuffer.Size = new System.Drawing.Size(130, 17);
            this.stsmshreadbuffer.Text = "toolStripStatusLabel1";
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
            this.ActivePhasePower.Width = 70;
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
            // Powerfactor
            // 
            this.Powerfactor.HeaderText = "Power Factor";
            this.Powerfactor.Name = "Powerfactor";
            this.Powerfactor.ReadOnly = true;
            this.Powerfactor.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Powerfactor.Width = 50;
            // 
            // MagnetronStatus
            // 
            this.MagnetronStatus.HeaderText = "Magnetron Status";
            this.MagnetronStatus.Name = "MagnetronStatus";
            this.MagnetronStatus.Width = 60;
            // 
            // MagnetronCounts
            // 
            this.MagnetronCounts.HeaderText = "Magnetron Counts";
            this.MagnetronCounts.Name = "MagnetronCounts";
            this.MagnetronCounts.Width = 60;
            // 
            // DCHallSensorStatus
            // 
            this.DCHallSensorStatus.HeaderText = "DC Hall Sensor Status";
            this.DCHallSensorStatus.Name = "DCHallSensorStatus";
            this.DCHallSensorStatus.ReadOnly = true;
            this.DCHallSensorStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.DCHallSensorStatus.Width = 60;
            // 
            // ACHallSensor1Status
            // 
            this.ACHallSensor1Status.HeaderText = "AC Hall Sensor1 Status";
            this.ACHallSensor1Status.Name = "ACHallSensor1Status";
            this.ACHallSensor1Status.ReadOnly = true;
            this.ACHallSensor1Status.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ACHallSensor1Status.Width = 60;
            // 
            // ACHallSensor2Status
            // 
            this.ACHallSensor2Status.HeaderText = "AC Hall Sensor2 Status";
            this.ACHallSensor2Status.Name = "ACHallSensor2Status";
            this.ACHallSensor2Status.Width = 60;
            // 
            // frmReadMeterBuffer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1072, 506);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReadMeterBuffer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Read Meter Buffer";
            this.Load += new System.EventHandler(this.frmReadMeterBuffer_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.datagriddisplay)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView datagriddisplay;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel stsmshreadbuffer;
        private System.Windows.Forms.Button btnhold;
        private System.Windows.Forms.Button btnsave;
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
        private System.Windows.Forms.DataGridViewTextBoxColumn Powerfactor;
        private System.Windows.Forms.DataGridViewTextBoxColumn MagnetronStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn MagnetronCounts;
        private System.Windows.Forms.DataGridViewTextBoxColumn DCHallSensorStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn ACHallSensor1Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn ACHallSensor2Status;
    }
}