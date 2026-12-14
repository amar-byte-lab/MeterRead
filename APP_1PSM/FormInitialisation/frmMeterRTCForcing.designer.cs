namespace App_1Phase
{
    partial class frmMeterRTCForcing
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
            this.grpRTC = new System.Windows.Forms.GroupBox();
            this.dGVReadRTC = new System.Windows.Forms.DataGridView();
            this.colSNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRTC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpIP = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtWaitTimeLimit = new System.Windows.Forms.TextBox();
            this.rd1Day = new System.Windows.Forms.RadioButton();
            this.rd60Min = new System.Windows.Forms.RadioButton();
            this.rd15Min = new System.Windows.Forms.RadioButton();
            this.rd30Min = new System.Windows.Forms.RadioButton();
            this.dtpicMeterRTC = new System.Windows.Forms.DateTimePicker();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.txtBoxRTC = new System.Windows.Forms.TextBox();
            this.timerUpdateRTC = new System.Windows.Forms.Timer(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.txtOperationCounts = new System.Windows.Forms.TextBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.grpRTC.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGVReadRTC)).BeginInit();
            this.grpIP.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpRTC
            // 
            this.grpRTC.Controls.Add(this.btnClear);
            this.grpRTC.Controls.Add(this.dGVReadRTC);
            this.grpRTC.Controls.Add(this.btnClose);
            this.grpRTC.Controls.Add(this.grpIP);
            this.grpRTC.Controls.Add(this.dtpicMeterRTC);
            this.grpRTC.Controls.Add(this.btnStop);
            this.grpRTC.Controls.Add(this.btnStart);
            this.grpRTC.Location = new System.Drawing.Point(5, 5);
            this.grpRTC.Name = "grpRTC";
            this.grpRTC.Size = new System.Drawing.Size(487, 237);
            this.grpRTC.TabIndex = 12;
            this.grpRTC.TabStop = false;
            // 
            // dGVReadRTC
            // 
            this.dGVReadRTC.AllowUserToAddRows = false;
            this.dGVReadRTC.AllowUserToDeleteRows = false;
            this.dGVReadRTC.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVReadRTC.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSNo,
            this.colRTC});
            this.dGVReadRTC.Location = new System.Drawing.Point(207, 10);
            this.dGVReadRTC.Name = "dGVReadRTC";
            this.dGVReadRTC.ReadOnly = true;
            this.dGVReadRTC.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGVReadRTC.Size = new System.Drawing.Size(274, 221);
            this.dGVReadRTC.TabIndex = 19;
            // 
            // colSNo
            // 
            this.colSNo.HeaderText = "S.No.";
            this.colSNo.Name = "colSNo";
            this.colSNo.ReadOnly = true;
            this.colSNo.Width = 50;
            // 
            // colRTC
            // 
            this.colRTC.HeaderText = "Written Date & Time";
            this.colRTC.Name = "colRTC";
            this.colRTC.ReadOnly = true;
            this.colRTC.Width = 150;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(156, 190);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(48, 37);
            this.btnClose.TabIndex = 18;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // grpIP
            // 
            this.grpIP.Controls.Add(this.label2);
            this.grpIP.Controls.Add(this.txtOperationCounts);
            this.grpIP.Controls.Add(this.label1);
            this.grpIP.Controls.Add(this.txtWaitTimeLimit);
            this.grpIP.Controls.Add(this.rd1Day);
            this.grpIP.Controls.Add(this.rd60Min);
            this.grpIP.Controls.Add(this.rd15Min);
            this.grpIP.Controls.Add(this.rd30Min);
            this.grpIP.Location = new System.Drawing.Point(9, 51);
            this.grpIP.Name = "grpIP";
            this.grpIP.Size = new System.Drawing.Size(192, 133);
            this.grpIP.TabIndex = 17;
            this.grpIP.TabStop = false;
            this.grpIP.Text = "Block Period";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 84);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 13);
            this.label1.TabIndex = 20;
            this.label1.Text = "Latency (Sec.)";
            // 
            // txtWaitTimeLimit
            // 
            this.txtWaitTimeLimit.Location = new System.Drawing.Point(117, 81);
            this.txtWaitTimeLimit.MaxLength = 3;
            this.txtWaitTimeLimit.Name = "txtWaitTimeLimit";
            this.txtWaitTimeLimit.Size = new System.Drawing.Size(61, 20);
            this.txtWaitTimeLimit.TabIndex = 20;
            this.txtWaitTimeLimit.Text = "10";
            this.txtWaitTimeLimit.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtWaitTimeLimit_KeyPress);
            // 
            // rd1Day
            // 
            this.rd1Day.AutoSize = true;
            this.rd1Day.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd1Day.Location = new System.Drawing.Point(91, 44);
            this.rd1Day.Name = "rd1Day";
            this.rd1Day.Size = new System.Drawing.Size(61, 19);
            this.rd1Day.TabIndex = 17;
            this.rd1Day.TabStop = true;
            this.rd1Day.Text = "1 Day";
            this.rd1Day.UseVisualStyleBackColor = true;
            // 
            // rd60Min
            // 
            this.rd60Min.AutoSize = true;
            this.rd60Min.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd60Min.Location = new System.Drawing.Point(91, 19);
            this.rd60Min.Name = "rd60Min";
            this.rd60Min.Size = new System.Drawing.Size(73, 19);
            this.rd60Min.TabIndex = 16;
            this.rd60Min.TabStop = true;
            this.rd60Min.Text = "60 Min.";
            this.rd60Min.UseVisualStyleBackColor = true;
            this.rd60Min.CheckedChanged += new System.EventHandler(this.rd60Min_CheckedChanged);
            // 
            // rd15Min
            // 
            this.rd15Min.AutoSize = true;
            this.rd15Min.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd15Min.Location = new System.Drawing.Point(12, 19);
            this.rd15Min.Name = "rd15Min";
            this.rd15Min.Size = new System.Drawing.Size(73, 19);
            this.rd15Min.TabIndex = 13;
            this.rd15Min.TabStop = true;
            this.rd15Min.Text = "15 Min.";
            this.rd15Min.UseVisualStyleBackColor = true;
            this.rd15Min.CheckedChanged += new System.EventHandler(this.rd15Min_CheckedChanged);
            // 
            // rd30Min
            // 
            this.rd30Min.AutoSize = true;
            this.rd30Min.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd30Min.Location = new System.Drawing.Point(12, 44);
            this.rd30Min.Name = "rd30Min";
            this.rd30Min.Size = new System.Drawing.Size(73, 19);
            this.rd30Min.TabIndex = 14;
            this.rd30Min.TabStop = true;
            this.rd30Min.Text = "30 Min.";
            this.rd30Min.UseVisualStyleBackColor = true;
            this.rd30Min.CheckedChanged += new System.EventHandler(this.rd30Min_CheckedChanged);
            // 
            // dtpicMeterRTC
            // 
            this.dtpicMeterRTC.CustomFormat = "dd/MM/yy  HH:mm:ss";
            this.dtpicMeterRTC.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpicMeterRTC.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpicMeterRTC.Location = new System.Drawing.Point(9, 19);
            this.dtpicMeterRTC.Name = "dtpicMeterRTC";
            this.dtpicMeterRTC.Size = new System.Drawing.Size(188, 26);
            this.dtpicMeterRTC.TabIndex = 15;
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(53, 190);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(48, 37);
            this.btnStop.TabIndex = 8;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(2, 190);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(48, 37);
            this.btnStart.TabIndex = 6;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // txtBoxRTC
            // 
            this.txtBoxRTC.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtBoxRTC.Location = new System.Drawing.Point(24, -84);
            this.txtBoxRTC.MaxLength = 8;
            this.txtBoxRTC.Name = "txtBoxRTC";
            this.txtBoxRTC.Size = new System.Drawing.Size(156, 20);
            this.txtBoxRTC.TabIndex = 5;
            this.txtBoxRTC.Visible = false;
            // 
            // timerUpdateRTC
            // 
            this.timerUpdateRTC.Enabled = true;
            this.timerUpdateRTC.Interval = 1000;
            this.timerUpdateRTC.Tick += new System.EventHandler(this.timerUpdateRTC_Tick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 13);
            this.label2.TabIndex = 22;
            this.label2.Text = "Operation Counts";
            // 
            // txtOperationCounts
            // 
            this.txtOperationCounts.Location = new System.Drawing.Point(117, 107);
            this.txtOperationCounts.MaxLength = 6;
            this.txtOperationCounts.Name = "txtOperationCounts";
            this.txtOperationCounts.Size = new System.Drawing.Size(61, 20);
            this.txtOperationCounts.TabIndex = 21;
            this.txtOperationCounts.Text = "5";
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(105, 190);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(48, 37);
            this.btnClear.TabIndex = 20;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // frmMeterRTCForcing
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(499, 244);
            this.Controls.Add(this.grpRTC);
            this.Controls.Add(this.txtBoxRTC);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMeterRTCForcing";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Meter RTC Forcing";
            this.Load += new System.EventHandler(this.frmMeterRTCForcing_Load);
            this.grpRTC.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dGVReadRTC)).EndInit();
            this.grpIP.ResumeLayout(false);
            this.grpIP.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpRTC;
        private System.Windows.Forms.DateTimePicker dtpicMeterRTC;
        private System.Windows.Forms.RadioButton rd30Min;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.RadioButton rd15Min;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.TextBox txtBoxRTC;
        private System.Windows.Forms.Timer timerUpdateRTC;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox grpIP;
        private System.Windows.Forms.RadioButton rd60Min;
        private System.Windows.Forms.DataGridView dGVReadRTC;
        private System.Windows.Forms.RadioButton rd1Day;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRTC;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtWaitTimeLimit;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtOperationCounts;
        private System.Windows.Forms.Button btnClear;
    }
}