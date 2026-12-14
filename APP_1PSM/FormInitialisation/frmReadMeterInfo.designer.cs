namespace App_1Phase
{
    partial class frmReadMeterInfo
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
            this.btnRead = new System.Windows.Forms.Button();
            this.grpReadNeutralCurrent = new System.Windows.Forms.GroupBox();
            this.dgvMeterInfo = new System.Windows.Forms.DataGridView();
            this.colSno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colParameters = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpReadNeutralCurrent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMeterInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRead
            // 
            this.btnRead.Location = new System.Drawing.Point(158, 183);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(88, 34);
            this.btnRead.TabIndex = 1;
            this.btnRead.Text = "Read";
            this.btnRead.UseVisualStyleBackColor = true;
            this.btnRead.Click += new System.EventHandler(this.btnMeterInfoRead_Click);
            // 
            // grpReadNeutralCurrent
            // 
            this.grpReadNeutralCurrent.Controls.Add(this.dgvMeterInfo);
            this.grpReadNeutralCurrent.Location = new System.Drawing.Point(7, 2);
            this.grpReadNeutralCurrent.Name = "grpReadNeutralCurrent";
            this.grpReadNeutralCurrent.Size = new System.Drawing.Size(503, 175);
            this.grpReadNeutralCurrent.TabIndex = 3;
            this.grpReadNeutralCurrent.TabStop = false;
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
            this.dgvMeterInfo.Size = new System.Drawing.Size(497, 156);
            this.dgvMeterInfo.TabIndex = 0;
            // 
            // colSno
            // 
            this.colSno.HeaderText = "S. No.";
            this.colSno.Name = "colSno";
            this.colSno.ReadOnly = true;
            this.colSno.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSno.Width = 70;
            // 
            // colParameters
            // 
            this.colParameters.HeaderText = "Parameters";
            this.colParameters.Name = "colParameters";
            this.colParameters.ReadOnly = true;
            this.colParameters.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colParameters.Width = 240;
            // 
            // colValue
            // 
            this.colValue.HeaderText = "Value";
            this.colValue.Name = "colValue";
            this.colValue.ReadOnly = true;
            this.colValue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colValue.Width = 140;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(252, 183);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(88, 34);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmReadMeterInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(517, 223);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.grpReadNeutralCurrent);
            this.Controls.Add(this.btnRead);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReadMeterInfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Read Meter Informations";
            this.Load += new System.EventHandler(this.frmReadNeutralCurrent_Load);
            this.grpReadNeutralCurrent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMeterInfo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.GroupBox grpReadNeutralCurrent;
        private System.Windows.Forms.DataGridView dgvMeterInfo;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSno;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParameters;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValue;
    }
}