namespace MSE150.FormInitialisation
{
    partial class frmFirmwarelog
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
            this.dgvMeterInfo = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpReadNeutralCurrent = new System.Windows.Forms.GroupBox();
            this.btnRead = new System.Windows.Forms.Button();
            this.colSno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colParameters = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMeterInfo)).BeginInit();
            this.grpReadNeutralCurrent.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvMeterInfo
            // 
            this.dgvMeterInfo.AllowUserToAddRows = false;
            this.dgvMeterInfo.AllowUserToDeleteRows = false;
            this.dgvMeterInfo.AllowUserToResizeColumns = false;
            this.dgvMeterInfo.AllowUserToResizeRows = false;
            this.dgvMeterInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMeterInfo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSno,
            this.colParameters,
            this.colValue});
            this.dgvMeterInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMeterInfo.Location = new System.Drawing.Point(3, 16);
            this.dgvMeterInfo.Name = "dgvMeterInfo";
            this.dgvMeterInfo.ReadOnly = true;
            this.dgvMeterInfo.Size = new System.Drawing.Size(616, 156);
            this.dgvMeterInfo.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(351, 206);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(88, 34);
            this.btnClose.TabIndex = 7;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // grpReadNeutralCurrent
            // 
            this.grpReadNeutralCurrent.Controls.Add(this.dgvMeterInfo);
            this.grpReadNeutralCurrent.Location = new System.Drawing.Point(16, 12);
            this.grpReadNeutralCurrent.Name = "grpReadNeutralCurrent";
            this.grpReadNeutralCurrent.Size = new System.Drawing.Size(622, 175);
            this.grpReadNeutralCurrent.TabIndex = 6;
            this.grpReadNeutralCurrent.TabStop = false;
            // 
            // btnRead
            // 
            this.btnRead.Location = new System.Drawing.Point(239, 206);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(88, 34);
            this.btnRead.TabIndex = 5;
            this.btnRead.Text = "Read";
            this.btnRead.UseVisualStyleBackColor = true;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // colSno
            // 
            this.colSno.HeaderText = "S. No.";
            this.colSno.Name = "colSno";
            this.colSno.ReadOnly = true;
            this.colSno.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSno.Width = 40;
            // 
            // colParameters
            // 
            this.colParameters.HeaderText = "Parameters";
            this.colParameters.Name = "colParameters";
            this.colParameters.ReadOnly = true;
            this.colParameters.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colValue
            // 
            this.colValue.HeaderText = "Value";
            this.colValue.Name = "colValue";
            this.colValue.ReadOnly = true;
            this.colValue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colValue.Width = 400;
            // 
            // frmFirmwarelog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(650, 262);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.grpReadNeutralCurrent);
            this.Controls.Add(this.btnRead);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmFirmwarelog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Firmware Log";
            this.Load += new System.EventHandler(this.frmFirmwarelog_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMeterInfo)).EndInit();
            this.grpReadNeutralCurrent.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMeterInfo;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox grpReadNeutralCurrent;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSno;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParameters;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValue;

    }
}