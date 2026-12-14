namespace App_1Phase
{
    partial class frmABCDecryption1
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
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.GVABC = new System.Windows.Forms.DataGridView();
            this.ColParameters = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnClear = new System.Windows.Forms.Button();
            this.txtCode3 = new System.Windows.Forms.TextBox();
            this.txtCode4 = new System.Windows.Forms.TextBox();
            this.txtCode2 = new System.Windows.Forms.TextBox();
            this.btnexit = new System.Windows.Forms.Button();
            this.btnDecrypt = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnselect = new System.Windows.Forms.Button();
            this.txtCode1 = new System.Windows.Forms.TextBox();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVABC)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.GVABC);
            this.groupBox3.Controls.Add(this.btnClear);
            this.groupBox3.Controls.Add(this.txtCode3);
            this.groupBox3.Controls.Add(this.txtCode4);
            this.groupBox3.Controls.Add(this.txtCode2);
            this.groupBox3.Controls.Add(this.btnexit);
            this.groupBox3.Controls.Add(this.btnDecrypt);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.btnselect);
            this.groupBox3.Controls.Add(this.txtCode1);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(9, 15);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(586, 316);
            this.groupBox3.TabIndex = 18;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Authenticated Billing code Decryption";
            // 
            // GVABC
            // 
            this.GVABC.AllowUserToAddRows = false;
            this.GVABC.AllowUserToDeleteRows = false;
            this.GVABC.AllowUserToResizeColumns = false;
            this.GVABC.AllowUserToResizeRows = false;
            this.GVABC.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVABC.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColParameters,
            this.ColValue});
            this.GVABC.Location = new System.Drawing.Point(21, 80);
            this.GVABC.Name = "GVABC";
            this.GVABC.RowHeadersVisible = false;
            this.GVABC.Size = new System.Drawing.Size(463, 215);
            this.GVABC.TabIndex = 9;
            // 
            // ColParameters
            // 
            this.ColParameters.HeaderText = "Parameters";
            this.ColParameters.Name = "ColParameters";
            this.ColParameters.ReadOnly = true;
            this.ColParameters.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColParameters.Width = 300;
            // 
            // ColValue
            // 
            this.ColValue.HeaderText = "Value";
            this.ColValue.Name = "ColValue";
            this.ColValue.ReadOnly = true;
            this.ColValue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColValue.Width = 150;
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(490, 156);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 39);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // txtCode3
            // 
            this.txtCode3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCode3.Location = new System.Drawing.Point(304, 40);
            this.txtCode3.MaxLength = 5;
            this.txtCode3.Name = "txtCode3";
            this.txtCode3.Size = new System.Drawing.Size(50, 21);
            this.txtCode3.TabIndex = 2;
            this.txtCode3.Text = "AF90D";
            this.txtCode3.TextChanged += new System.EventHandler(this.txtCode3_TextChanged);
            this.txtCode3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCode3_KeyPress);
            // 
            // txtCode4
            // 
            this.txtCode4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCode4.Location = new System.Drawing.Point(353, 40);
            this.txtCode4.MaxLength = 5;
            this.txtCode4.Name = "txtCode4";
            this.txtCode4.Size = new System.Drawing.Size(60, 21);
            this.txtCode4.TabIndex = 3;
            this.txtCode4.Text = "J19A6";
            this.txtCode4.TextChanged += new System.EventHandler(this.txtCode4_TextChanged);
            this.txtCode4.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCode4_KeyPress);
            // 
            // txtCode2
            // 
            this.txtCode2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCode2.Location = new System.Drawing.Point(247, 40);
            this.txtCode2.MaxLength = 5;
            this.txtCode2.Name = "txtCode2";
            this.txtCode2.Size = new System.Drawing.Size(60, 21);
            this.txtCode2.TabIndex = 1;
            this.txtCode2.Text = "A3N6J";
            this.txtCode2.TextChanged += new System.EventHandler(this.txtCode2_TextChanged);
            this.txtCode2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCode2_KeyPress);
            // 
            // btnexit
            // 
            this.btnexit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnexit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnexit.Location = new System.Drawing.Point(490, 197);
            this.btnexit.Name = "btnexit";
            this.btnexit.Size = new System.Drawing.Size(75, 39);
            this.btnexit.TabIndex = 8;
            this.btnexit.Text = "&Cancel";
            this.btnexit.UseVisualStyleBackColor = true;
            this.btnexit.Click += new System.EventHandler(this.btnexit_Click);
            // 
            // btnDecrypt
            // 
            this.btnDecrypt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDecrypt.Location = new System.Drawing.Point(490, 115);
            this.btnDecrypt.Name = "btnDecrypt";
            this.btnDecrypt.Size = new System.Drawing.Size(75, 39);
            this.btnDecrypt.TabIndex = 5;
            this.btnDecrypt.Text = "&Decrypt";
            this.btnDecrypt.UseVisualStyleBackColor = true;
            this.btnDecrypt.Click += new System.EventHandler(this.btnDecrypt_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(27, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Enter 20 Digit ABC Code";
            // 
            // btnselect
            // 
            this.btnselect.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnselect.Location = new System.Drawing.Point(428, 35);
            this.btnselect.Name = "btnselect";
            this.btnselect.Size = new System.Drawing.Size(56, 33);
            this.btnselect.TabIndex = 6;
            this.btnselect.Text = "&Select...";
            this.btnselect.UseVisualStyleBackColor = true;
            this.btnselect.Visible = false;
            // 
            // txtCode1
            // 
            this.txtCode1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCode1.Location = new System.Drawing.Point(191, 40);
            this.txtCode1.MaxLength = 5;
            this.txtCode1.Name = "txtCode1";
            this.txtCode1.Size = new System.Drawing.Size(59, 21);
            this.txtCode1.TabIndex = 0;
            this.txtCode1.Text = "59J7D";
            this.txtCode1.TextChanged += new System.EventHandler(this.txtCode1_TextChanged);
            this.txtCode1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCode1_KeyPress);
            // 
            // frmABCDecryption1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(606, 341);
            this.ControlBox = false;
            this.Controls.Add(this.groupBox3);
            this.Name = "frmABCDecryption1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ABC Decryption - Type 2";
            this.Load += new System.EventHandler(this.frmABCDecryption1_Load);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVABC)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.TextBox txtCode3;
        private System.Windows.Forms.TextBox txtCode4;
        private System.Windows.Forms.TextBox txtCode2;
        private System.Windows.Forms.Button btnexit;
        private System.Windows.Forms.Button btnDecrypt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnselect;
        private System.Windows.Forms.TextBox txtCode1;
        private System.Windows.Forms.DataGridView GVABC;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColParameters;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColValue;

    }
}