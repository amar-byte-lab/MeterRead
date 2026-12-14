namespace App_1Phase
{
    partial class frmAccuracyCheck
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvAccuracyCheckProfile = new System.Windows.Forms.DataGridView();
            this.grpAccuracyCheck = new System.Windows.Forms.GroupBox();
            this.btnAbort = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.cmbTestDuration = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.colOBIS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colParameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInitialReading = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFinalReading = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeltaValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccuracyCheckProfile)).BeginInit();
            this.grpAccuracyCheck.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvAccuracyCheckProfile
            // 
            this.dgvAccuracyCheckProfile.AllowUserToAddRows = false;
            this.dgvAccuracyCheckProfile.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Cornsilk;
            this.dgvAccuracyCheckProfile.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvAccuracyCheckProfile.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colOBIS,
            this.colParameter,
            this.colInitialReading,
            this.colFinalReading,
            this.colDeltaValue});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAccuracyCheckProfile.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvAccuracyCheckProfile.Location = new System.Drawing.Point(10, 12);
            this.dgvAccuracyCheckProfile.Name = "dgvAccuracyCheckProfile";
            this.dgvAccuracyCheckProfile.ReadOnly = true;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.AliceBlue;
            this.dgvAccuracyCheckProfile.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvAccuracyCheckProfile.Size = new System.Drawing.Size(692, 252);
            this.dgvAccuracyCheckProfile.TabIndex = 21;
            // 
            // grpAccuracyCheck
            // 
            this.grpAccuracyCheck.Controls.Add(this.btnAbort);
            this.grpAccuracyCheck.Controls.Add(this.btnClose);
            this.grpAccuracyCheck.Controls.Add(this.btnStart);
            this.grpAccuracyCheck.Controls.Add(this.cmbTestDuration);
            this.grpAccuracyCheck.Controls.Add(this.label1);
            this.grpAccuracyCheck.Location = new System.Drawing.Point(84, 270);
            this.grpAccuracyCheck.Name = "grpAccuracyCheck";
            this.grpAccuracyCheck.Size = new System.Drawing.Size(562, 52);
            this.grpAccuracyCheck.TabIndex = 22;
            this.grpAccuracyCheck.TabStop = false;
            // 
            // btnAbort
            // 
            this.btnAbort.Location = new System.Drawing.Point(330, 16);
            this.btnAbort.Name = "btnAbort";
            this.btnAbort.Size = new System.Drawing.Size(91, 32);
            this.btnAbort.TabIndex = 4;
            this.btnAbort.Text = "Abort";
            this.btnAbort.UseVisualStyleBackColor = true;
            this.btnAbort.Click += new System.EventHandler(this.btnAbort_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(427, 16);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(91, 32);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(233, 16);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(91, 32);
            this.btnStart.TabIndex = 2;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // cmbTestDuration
            // 
            this.cmbTestDuration.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTestDuration.FormattingEnabled = true;
            this.cmbTestDuration.Location = new System.Drawing.Point(112, 20);
            this.cmbTestDuration.Name = "cmbTestDuration";
            this.cmbTestDuration.Size = new System.Drawing.Size(99, 21);
            this.cmbTestDuration.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Test Duration (Min.)";
            // 
            // colOBIS
            // 
            this.colOBIS.HeaderText = "OBIS";
            this.colOBIS.Name = "colOBIS";
            this.colOBIS.ReadOnly = true;
            this.colOBIS.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colParameter
            // 
            this.colParameter.HeaderText = "Parameter Name";
            this.colParameter.Name = "colParameter";
            this.colParameter.ReadOnly = true;
            this.colParameter.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colParameter.Width = 200;
            // 
            // colInitialReading
            // 
            this.colInitialReading.HeaderText = "Initial Reading";
            this.colInitialReading.Name = "colInitialReading";
            this.colInitialReading.ReadOnly = true;
            this.colInitialReading.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colInitialReading.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colInitialReading.Width = 120;
            // 
            // colFinalReading
            // 
            this.colFinalReading.HeaderText = "Final Reading";
            this.colFinalReading.Name = "colFinalReading";
            this.colFinalReading.ReadOnly = true;
            this.colFinalReading.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colFinalReading.Width = 120;
            // 
            // colDeltaValue
            // 
            this.colDeltaValue.HeaderText = "Delta Value";
            this.colDeltaValue.Name = "colDeltaValue";
            this.colDeltaValue.ReadOnly = true;
            this.colDeltaValue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // frmAccuracyCheck
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(711, 332);
            this.Controls.Add(this.grpAccuracyCheck);
            this.Controls.Add(this.dgvAccuracyCheckProfile);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAccuracyCheck";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Accuracy Check";
            this.Load += new System.EventHandler(this.frmAccuracyCheck_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccuracyCheckProfile)).EndInit();
            this.grpAccuracyCheck.ResumeLayout(false);
            this.grpAccuracyCheck.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAccuracyCheckProfile;
        private System.Windows.Forms.GroupBox grpAccuracyCheck;
        private System.Windows.Forms.Button btnAbort;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.ComboBox cmbTestDuration;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOBIS;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParameter;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInitialReading;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFinalReading;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeltaValue;
    }
}