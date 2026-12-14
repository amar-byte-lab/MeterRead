namespace APP_1PhaseNonDLMS
{
    partial class frmReadStatus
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReadStatus));
            this.grpStatus = new System.Windows.Forms.GroupBox();
            this.btnHold = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnReadStatus = new System.Windows.Forms.Button();
            this.gridReadStatusFlag = new System.Windows.Forms.DataGridView();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.stslblReadStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.btnSave = new System.Windows.Forms.Button();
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
            this.grpStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridReadStatusFlag)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpStatus
            // 
            this.grpStatus.Controls.Add(this.btnSave);
            this.grpStatus.Controls.Add(this.btnHold);
            this.grpStatus.Controls.Add(this.btnCancel);
            this.grpStatus.Controls.Add(this.btnReadStatus);
            this.grpStatus.Controls.Add(this.gridReadStatusFlag);
            this.grpStatus.Location = new System.Drawing.Point(12, 4);
            this.grpStatus.Name = "grpStatus";
            this.grpStatus.Size = new System.Drawing.Size(824, 515);
            this.grpStatus.TabIndex = 0;
            this.grpStatus.TabStop = false;
            // 
            // btnHold
            // 
            this.btnHold.Location = new System.Drawing.Point(626, 465);
            this.btnHold.Name = "btnHold";
            this.btnHold.Size = new System.Drawing.Size(60, 30);
            this.btnHold.TabIndex = 6;
            this.btnHold.Text = "Hold";
            this.btnHold.UseVisualStyleBackColor = true;
            this.btnHold.Click += new System.EventHandler(this.btnHold_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(758, 465);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(60, 30);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnReadStatus
            // 
            this.btnReadStatus.Location = new System.Drawing.Point(560, 465);
            this.btnReadStatus.Name = "btnReadStatus";
            this.btnReadStatus.Size = new System.Drawing.Size(60, 30);
            this.btnReadStatus.TabIndex = 4;
            this.btnReadStatus.Text = "Read";
            this.btnReadStatus.UseVisualStyleBackColor = true;
            this.btnReadStatus.Click += new System.EventHandler(this.btnReadStatus_Click);
            // 
            // gridReadStatusFlag
            // 
            this.gridReadStatusFlag.AllowUserToAddRows = false;
            this.gridReadStatusFlag.AllowUserToDeleteRows = false;
            this.gridReadStatusFlag.AllowUserToResizeColumns = false;
            this.gridReadStatusFlag.AllowUserToResizeRows = false;
            this.gridReadStatusFlag.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridReadStatusFlag.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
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
            this.gridReadStatusFlag.Location = new System.Drawing.Point(6, 23);
            this.gridReadStatusFlag.Name = "gridReadStatusFlag";
            this.gridReadStatusFlag.Size = new System.Drawing.Size(812, 427);
            this.gridReadStatusFlag.TabIndex = 2;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stslblReadStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 520);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(848, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // stslblReadStatus
            // 
            this.stslblReadStatus.BackColor = System.Drawing.SystemColors.Control;
            this.stslblReadStatus.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stslblReadStatus.Name = "stslblReadStatus";
            this.stslblReadStatus.Size = new System.Drawing.Size(0, 17);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(692, 465);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(60, 30);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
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
            this.PhaseCompensationRange.Width = 77;
            // 
            // MagneticCompensationRange
            // 
            this.MagneticCompensationRange.HeaderText = "Magnetic Compensation Range";
            this.MagneticCompensationRange.Name = "MagneticCompensationRange";
            this.MagneticCompensationRange.ReadOnly = true;
            this.MagneticCompensationRange.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.MagneticCompensationRange.Width = 77;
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
            // frmReadStatus
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(848, 542);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.grpStatus);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReadStatus";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Read Status";
            this.Load += new System.EventHandler(this.frmReadStatus_Load);
            this.grpStatus.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridReadStatusFlag)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpStatus;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel stslblReadStatus;
        private System.Windows.Forms.DataGridView gridReadStatusFlag;
        private System.Windows.Forms.Button btnHold;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnReadStatus;
        private System.Windows.Forms.Button btnSave;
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