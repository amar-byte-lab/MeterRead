namespace App_1Phase.FormInitialisation
{
    partial class frmStatusFlg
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
            this.grpStatus = new System.Windows.Forms.GroupBox();
            this.dgvStatusFlag = new System.Windows.Forms.DataGridView();
            this.SNO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Lag_Lead = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ReactiveCreepStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PhaseCompensationRange = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MagneticCompensationRange = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LVDStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NeutralCreepStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PhaseCreepStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ReactiveEnergy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NeutralEnergy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PhaseActiveEnergy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Channel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ts_ActionControl = new System.Windows.Forms.ToolStrip();
            this.lblRead = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.lblStop = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.lblExport = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lblClose = new System.Windows.Forms.ToolStripLabel();
            this.grpStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatusFlag)).BeginInit();
            this.ts_ActionControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpStatus
            // 
            this.grpStatus.Controls.Add(this.dgvStatusFlag);
            this.grpStatus.Location = new System.Drawing.Point(10, 28);
            this.grpStatus.Name = "grpStatus";
            this.grpStatus.Size = new System.Drawing.Size(962, 445);
            this.grpStatus.TabIndex = 1;
            this.grpStatus.TabStop = false;
            // 
            // dgvStatusFlag
            // 
            this.dgvStatusFlag.AllowUserToAddRows = false;
            this.dgvStatusFlag.AllowUserToDeleteRows = false;
            this.dgvStatusFlag.AllowUserToResizeColumns = false;
            this.dgvStatusFlag.AllowUserToResizeRows = false;
            this.dgvStatusFlag.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStatusFlag.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SNO,
            this.Lag_Lead,
            this.ReactiveCreepStatus,
            this.PhaseCompensationRange,
            this.MagneticCompensationRange,
            this.LVDStatus,
            this.NeutralCreepStatus,
            this.PhaseCreepStatus,
            this.ReactiveEnergy,
            this.NeutralEnergy,
            this.PhaseActiveEnergy,
            this.Channel});
            this.dgvStatusFlag.Location = new System.Drawing.Point(6, 12);
            this.dgvStatusFlag.Name = "dgvStatusFlag";
            this.dgvStatusFlag.Size = new System.Drawing.Size(947, 427);
            this.dgvStatusFlag.TabIndex = 2;
            // 
            // SNO
            // 
            this.SNO.HeaderText = "S.No.";
            this.SNO.Name = "SNO";
            this.SNO.Width = 70;
            // 
            // Lag_Lead
            // 
            this.Lag_Lead.HeaderText = "Lead/Lag";
            this.Lag_Lead.Name = "Lag_Lead";
            this.Lag_Lead.ReadOnly = true;
            this.Lag_Lead.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Lag_Lead.Width = 60;
            // 
            // ReactiveCreepStatus
            // 
            this.ReactiveCreepStatus.HeaderText = "Reactive Creep Status";
            this.ReactiveCreepStatus.Name = "ReactiveCreepStatus";
            this.ReactiveCreepStatus.ReadOnly = true;
            this.ReactiveCreepStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ReactiveCreepStatus.Width = 75;
            // 
            // PhaseCompensationRange
            // 
            this.PhaseCompensationRange.HeaderText = "Phase Compensation Range";
            this.PhaseCompensationRange.Name = "PhaseCompensationRange";
            this.PhaseCompensationRange.ReadOnly = true;
            this.PhaseCompensationRange.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // MagneticCompensationRange
            // 
            this.MagneticCompensationRange.HeaderText = "Magnetic Compensation Range";
            this.MagneticCompensationRange.Name = "MagneticCompensationRange";
            this.MagneticCompensationRange.ReadOnly = true;
            this.MagneticCompensationRange.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // LVDStatus
            // 
            this.LVDStatus.HeaderText = "LVD Status";
            this.LVDStatus.Name = "LVDStatus";
            this.LVDStatus.ReadOnly = true;
            this.LVDStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.LVDStatus.Width = 75;
            // 
            // NeutralCreepStatus
            // 
            this.NeutralCreepStatus.HeaderText = "Neutral Creep Status";
            this.NeutralCreepStatus.Name = "NeutralCreepStatus";
            this.NeutralCreepStatus.ReadOnly = true;
            this.NeutralCreepStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.NeutralCreepStatus.Width = 75;
            // 
            // PhaseCreepStatus
            // 
            this.PhaseCreepStatus.HeaderText = "Phase Creep Status";
            this.PhaseCreepStatus.Name = "PhaseCreepStatus";
            this.PhaseCreepStatus.ReadOnly = true;
            this.PhaseCreepStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PhaseCreepStatus.Width = 75;
            // 
            // ReactiveEnergy
            // 
            this.ReactiveEnergy.HeaderText = "Reactive Energy";
            this.ReactiveEnergy.Name = "ReactiveEnergy";
            this.ReactiveEnergy.ReadOnly = true;
            this.ReactiveEnergy.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ReactiveEnergy.Width = 60;
            // 
            // NeutralEnergy
            // 
            this.NeutralEnergy.HeaderText = "Neutral Energy";
            this.NeutralEnergy.Name = "NeutralEnergy";
            this.NeutralEnergy.ReadOnly = true;
            this.NeutralEnergy.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.NeutralEnergy.Width = 60;
            // 
            // PhaseActiveEnergy
            // 
            this.PhaseActiveEnergy.HeaderText = "Phase Active Energy";
            this.PhaseActiveEnergy.Name = "PhaseActiveEnergy";
            this.PhaseActiveEnergy.ReadOnly = true;
            this.PhaseActiveEnergy.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PhaseActiveEnergy.Width = 60;
            // 
            // Channel
            // 
            this.Channel.HeaderText = "Channel";
            this.Channel.Name = "Channel";
            this.Channel.ReadOnly = true;
            this.Channel.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Channel.Width = 75;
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
            this.lblClose});
            this.ts_ActionControl.Location = new System.Drawing.Point(0, 0);
            this.ts_ActionControl.Name = "ts_ActionControl";
            this.ts_ActionControl.Size = new System.Drawing.Size(978, 25);
            this.ts_ActionControl.TabIndex = 19;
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
            // frmStatusFlg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(978, 478);
            this.Controls.Add(this.ts_ActionControl);
            this.Controls.Add(this.grpStatus);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmStatusFlg";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Read Status Flag";
            this.Load += new System.EventHandler(this.frmStatusFlg_Load);
            this.grpStatus.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatusFlag)).EndInit();
            this.ts_ActionControl.ResumeLayout(false);
            this.ts_ActionControl.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpStatus;
        private System.Windows.Forms.DataGridView dgvStatusFlag;
        private System.Windows.Forms.ToolStrip ts_ActionControl;
        private System.Windows.Forms.ToolStripLabel lblRead;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripLabel lblStop;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripLabel lblExport;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel lblClose;
        private System.Windows.Forms.DataGridViewTextBoxColumn SNO;
        private System.Windows.Forms.DataGridViewTextBoxColumn Lag_Lead;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReactiveCreepStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn PhaseCompensationRange;
        private System.Windows.Forms.DataGridViewTextBoxColumn MagneticCompensationRange;
        private System.Windows.Forms.DataGridViewTextBoxColumn LVDStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn NeutralCreepStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn PhaseCreepStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReactiveEnergy;
        private System.Windows.Forms.DataGridViewTextBoxColumn NeutralEnergy;
        private System.Windows.Forms.DataGridViewTextBoxColumn PhaseActiveEnergy;
        private System.Windows.Forms.DataGridViewTextBoxColumn Channel;
    }
}