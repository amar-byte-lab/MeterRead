namespace APP_1PhaseNonDLMS
{
    partial class frmExportCSV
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
            this.txtMeterFwVersion = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtmgtThreshold = new System.Windows.Forms.TextBox();
            this.btnBrowseTOU = new System.Windows.Forms.Button();
            this.btnBrowseCFH = new System.Windows.Forms.Button();
            this.txtTOUFile = new System.Windows.Forms.TextBox();
            this.txtcfhFile = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.chkFWVersion = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.chkFWVersion);
            this.groupBox1.Controls.Add(this.txtMeterFwVersion);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtmgtThreshold);
            this.groupBox1.Controls.Add(this.btnBrowseTOU);
            this.groupBox1.Controls.Add(this.btnBrowseCFH);
            this.groupBox1.Controls.Add(this.txtTOUFile);
            this.groupBox1.Controls.Add(this.txtcfhFile);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(590, 133);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // txtMeterFwVersion
            // 
            this.txtMeterFwVersion.Location = new System.Drawing.Point(232, 89);
            this.txtMeterFwVersion.MaxLength = 6;
            this.txtMeterFwVersion.Name = "txtMeterFwVersion";
            this.txtMeterFwVersion.Size = new System.Drawing.Size(74, 20);
            this.txtMeterFwVersion.TabIndex = 123;
            this.txtMeterFwVersion.Text = "27.51D";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(312, 92);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(146, 13);
            this.label1.TabIndex = 120;
            this.label1.Text = "D/C Magnetic Threshold";
            this.label1.Visible = false;
            // 
            // txtmgtThreshold
            // 
            this.txtmgtThreshold.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtmgtThreshold.Location = new System.Drawing.Point(464, 89);
            this.txtmgtThreshold.MaxLength = 2;
            this.txtmgtThreshold.Name = "txtmgtThreshold";
            this.txtmgtThreshold.Size = new System.Drawing.Size(74, 20);
            this.txtmgtThreshold.TabIndex = 119;
            this.txtmgtThreshold.Text = "5";
            this.txtmgtThreshold.Visible = false;
            this.txtmgtThreshold.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtmgtThreshold_KeyPress);
            // 
            // btnBrowseTOU
            // 
            this.btnBrowseTOU.Location = new System.Drawing.Point(546, 61);
            this.btnBrowseTOU.Name = "btnBrowseTOU";
            this.btnBrowseTOU.Size = new System.Drawing.Size(37, 23);
            this.btnBrowseTOU.TabIndex = 7;
            this.btnBrowseTOU.Text = "...";
            this.btnBrowseTOU.UseVisualStyleBackColor = true;
            this.btnBrowseTOU.Click += new System.EventHandler(this.btnBrowseTOU_Click);
            // 
            // btnBrowseCFH
            // 
            this.btnBrowseCFH.Location = new System.Drawing.Point(546, 32);
            this.btnBrowseCFH.Name = "btnBrowseCFH";
            this.btnBrowseCFH.Size = new System.Drawing.Size(37, 23);
            this.btnBrowseCFH.TabIndex = 6;
            this.btnBrowseCFH.Text = "...";
            this.btnBrowseCFH.UseVisualStyleBackColor = true;
            this.btnBrowseCFH.Click += new System.EventHandler(this.btnBrowseCFH_Click);
            // 
            // txtTOUFile
            // 
            this.txtTOUFile.Location = new System.Drawing.Point(102, 60);
            this.txtTOUFile.Name = "txtTOUFile";
            this.txtTOUFile.ReadOnly = true;
            this.txtTOUFile.Size = new System.Drawing.Size(438, 20);
            this.txtTOUFile.TabIndex = 5;
            // 
            // txtcfhFile
            // 
            this.txtcfhFile.Location = new System.Drawing.Point(102, 34);
            this.txtcfhFile.Name = "txtcfhFile";
            this.txtcfhFile.ReadOnly = true;
            this.txtcfhFile.Size = new System.Drawing.Size(438, 20);
            this.txtcfhFile.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 61);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Select *.TOU File";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Select *.CFG File ";
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(227, 151);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(75, 39);
            this.btnExport.TabIndex = 0;
            this.btnExport.Text = "Export";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(308, 151);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 39);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // chkFWVersion
            // 
            this.chkFWVersion.AutoSize = true;
            this.chkFWVersion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.chkFWVersion.Location = new System.Drawing.Point(102, 91);
            this.chkFWVersion.Name = "chkFWVersion";
            this.chkFWVersion.Size = new System.Drawing.Size(129, 17);
            this.chkFWVersion.TabIndex = 126;
            this.chkFWVersion.Text = "#Meter Firmware ver. ";
            this.chkFWVersion.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label4.Location = new System.Drawing.Point(266, 118);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(317, 12);
            this.label4.TabIndex = 127;
            this.label4.Text = "#Meter f/w Version , Example : 99.07D, User Must Ensure Selection of This.";
            // 
            // frmExportCSV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(610, 197);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmExportCSV";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Export *.CSV File";
            this.Load += new System.EventHandler(this.frmExportCSV_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtTOUFile;
        private System.Windows.Forms.TextBox txtcfhFile;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnBrowseTOU;
        private System.Windows.Forms.Button btnBrowseCFH;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtmgtThreshold;
        private System.Windows.Forms.TextBox txtMeterFwVersion;
        private System.Windows.Forms.CheckBox chkFWVersion;
        private System.Windows.Forms.Label label4;
    }
}