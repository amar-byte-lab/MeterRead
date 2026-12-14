namespace APP_3Phase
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
            this.groupBox1.Controls.Add(this.btnBrowseTOU);
            this.groupBox1.Controls.Add(this.btnBrowseCFH);
            this.groupBox1.Controls.Add(this.txtTOUFile);
            this.groupBox1.Controls.Add(this.txtcfhFile);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(590, 111);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // txtMeterFwVersion
            // 
            this.txtMeterFwVersion.Location = new System.Drawing.Point(238, 75);
            this.txtMeterFwVersion.MaxLength = 10;
            this.txtMeterFwVersion.Name = "txtMeterFwVersion";
            this.txtMeterFwVersion.Size = new System.Drawing.Size(157, 20);
            this.txtMeterFwVersion.TabIndex = 10;
            this.txtMeterFwVersion.Text = "K1UC4r907";
            // 
            // btnBrowseTOU
            // 
            this.btnBrowseTOU.Location = new System.Drawing.Point(547, 45);
            this.btnBrowseTOU.Name = "btnBrowseTOU";
            this.btnBrowseTOU.Size = new System.Drawing.Size(37, 23);
            this.btnBrowseTOU.TabIndex = 7;
            this.btnBrowseTOU.Text = "...";
            this.btnBrowseTOU.UseVisualStyleBackColor = true;
            this.btnBrowseTOU.Click += new System.EventHandler(this.btnBrowseTOU_Click);
            // 
            // btnBrowseCFH
            // 
            this.btnBrowseCFH.Location = new System.Drawing.Point(547, 16);
            this.btnBrowseCFH.Name = "btnBrowseCFH";
            this.btnBrowseCFH.Size = new System.Drawing.Size(37, 23);
            this.btnBrowseCFH.TabIndex = 6;
            this.btnBrowseCFH.Text = "...";
            this.btnBrowseCFH.UseVisualStyleBackColor = true;
            this.btnBrowseCFH.Click += new System.EventHandler(this.btnBrowseCFH_Click);
            // 
            // txtTOUFile
            // 
            this.txtTOUFile.Location = new System.Drawing.Point(103, 45);
            this.txtTOUFile.Name = "txtTOUFile";
            this.txtTOUFile.ReadOnly = true;
            this.txtTOUFile.Size = new System.Drawing.Size(438, 20);
            this.txtTOUFile.TabIndex = 5;
            // 
            // txtcfhFile
            // 
            this.txtcfhFile.Location = new System.Drawing.Point(103, 19);
            this.txtcfhFile.Name = "txtcfhFile";
            this.txtcfhFile.ReadOnly = true;
            this.txtcfhFile.Size = new System.Drawing.Size(438, 20);
            this.txtcfhFile.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 45);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Select *.TOU File";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Select *.CFH File ";
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(221, 129);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(75, 39);
            this.btnExport.TabIndex = 0;
            this.btnExport.Text = "Export";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(302, 129);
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
            this.chkFWVersion.Location = new System.Drawing.Point(103, 77);
            this.chkFWVersion.Name = "chkFWVersion";
            this.chkFWVersion.Size = new System.Drawing.Size(129, 17);
            this.chkFWVersion.TabIndex = 127;
            this.chkFWVersion.Text = "#Meter Firmware ver. ";
            this.chkFWVersion.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label4.Location = new System.Drawing.Point(249, 96);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(335, 12);
            this.label4.TabIndex = 128;
            this.label4.Text = "#Meter f/w Version , Example : K1UC4r907, User Must Ensure Selection of This.";
            // 
            // frmExportCSV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(610, 178);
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
        private System.Windows.Forms.TextBox txtMeterFwVersion;
        private System.Windows.Forms.CheckBox chkFWVersion;
        private System.Windows.Forms.Label label4;
    }
}