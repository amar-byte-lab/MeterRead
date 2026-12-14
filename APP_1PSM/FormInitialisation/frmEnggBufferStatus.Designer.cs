namespace App_1Phase
{
    partial class frmEnggBufferStatus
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
            this.dgvengbufferstatus = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnRead = new System.Windows.Forms.Button();
            this.colSNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colParameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvengbufferstatus)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvengbufferstatus
            // 
            this.dgvengbufferstatus.AllowUserToAddRows = false;
            this.dgvengbufferstatus.AllowUserToDeleteRows = false;
            this.dgvengbufferstatus.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Cornsilk;
            this.dgvengbufferstatus.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvengbufferstatus.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSNo,
            this.colParameter,
            this.colValue});
            this.dgvengbufferstatus.Location = new System.Drawing.Point(12, 12);
            this.dgvengbufferstatus.Name = "dgvengbufferstatus";
            this.dgvengbufferstatus.ReadOnly = true;
            this.dgvengbufferstatus.Size = new System.Drawing.Size(499, 436);
            this.dgvengbufferstatus.TabIndex = 25;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(266, 468);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(74, 32);
            this.btnClose.TabIndex = 71;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnRead
            // 
            this.btnRead.Location = new System.Drawing.Point(178, 468);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(74, 32);
            this.btnRead.TabIndex = 70;
            this.btnRead.Text = "Read";
            this.btnRead.UseVisualStyleBackColor = true;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // colSNo
            // 
            this.colSNo.HeaderText = "S.No.";
            this.colSNo.Name = "colSNo";
            this.colSNo.ReadOnly = true;
            this.colSNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSNo.Width = 40;
            // 
            // colParameter
            // 
            this.colParameter.HeaderText = "Parameters";
            this.colParameter.Name = "colParameter";
            this.colParameter.ReadOnly = true;
            this.colParameter.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colParameter.Width = 220;
            // 
            // colValue
            // 
            this.colValue.HeaderText = "Status";
            this.colValue.Name = "colValue";
            this.colValue.ReadOnly = true;
            this.colValue.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colValue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colValue.Width = 150;
            // 
            // frmEnggBufferStatus
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(523, 512);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRead);
            this.Controls.Add(this.dgvengbufferstatus);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmEnggBufferStatus";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Engineering Buffer Status";
            this.Load += new System.EventHandler(this.frmEnggBufferStatus_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvengbufferstatus)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvengbufferstatus;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParameter;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValue;
    }
}