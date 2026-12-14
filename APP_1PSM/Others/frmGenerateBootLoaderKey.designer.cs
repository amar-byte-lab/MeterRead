namespace App_1Phase
{
    partial class frmGenerateBootLoaderKey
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
            this.btnBrowseLicienceFile = new System.Windows.Forms.Button();
            this.txtfilename = new System.Windows.Forms.TextBox();
            this.chkPCBased = new System.Windows.Forms.CheckBox();
            this.lblKeyValid = new System.Windows.Forms.Label();
            this.dtPickerKeyValidity = new System.Windows.Forms.DateTimePicker();
            this.chkKeyValidityDate = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btn_Cancel = new System.Windows.Forms.Button();
            this.btn_OK = new System.Windows.Forms.Button();
            this.txtProductKey = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtBootloaderFile = new System.Windows.Forms.TextBox();
            this.btnBootloaderFile = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnBootloaderFile);
            this.groupBox1.Controls.Add(this.txtBootloaderFile);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.btnBrowseLicienceFile);
            this.groupBox1.Controls.Add(this.txtfilename);
            this.groupBox1.Controls.Add(this.chkPCBased);
            this.groupBox1.Controls.Add(this.lblKeyValid);
            this.groupBox1.Controls.Add(this.dtPickerKeyValidity);
            this.groupBox1.Controls.Add(this.chkKeyValidityDate);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.txtProductKey);
            this.groupBox1.Location = new System.Drawing.Point(12, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(731, 232);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Configuration Options";
            // 
            // btnBrowseLicienceFile
            // 
            this.btnBrowseLicienceFile.Location = new System.Drawing.Point(694, 90);
            this.btnBrowseLicienceFile.Name = "btnBrowseLicienceFile";
            this.btnBrowseLicienceFile.Size = new System.Drawing.Size(31, 23);
            this.btnBrowseLicienceFile.TabIndex = 26;
            this.btnBrowseLicienceFile.Text = "-----";
            this.btnBrowseLicienceFile.UseVisualStyleBackColor = true;
            this.btnBrowseLicienceFile.Click += new System.EventHandler(this.btnBrowseLicienceFile_Click);
            // 
            // txtfilename
            // 
            this.txtfilename.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtfilename.Location = new System.Drawing.Point(156, 90);
            this.txtfilename.MaxLength = 24;
            this.txtfilename.Multiline = true;
            this.txtfilename.Name = "txtfilename";
            this.txtfilename.ReadOnly = true;
            this.txtfilename.Size = new System.Drawing.Size(532, 23);
            this.txtfilename.TabIndex = 25;
            // 
            // chkPCBased
            // 
            this.chkPCBased.AutoSize = true;
            this.chkPCBased.Checked = true;
            this.chkPCBased.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPCBased.Enabled = false;
            this.chkPCBased.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkPCBased.Location = new System.Drawing.Point(198, 41);
            this.chkPCBased.Name = "chkPCBased";
            this.chkPCBased.Size = new System.Drawing.Size(81, 17);
            this.chkPCBased.TabIndex = 24;
            this.chkPCBased.Text = "PC Based";
            this.chkPCBased.UseVisualStyleBackColor = true;
            this.chkPCBased.CheckedChanged += new System.EventHandler(this.chkPCBased_CheckedChanged);
            // 
            // lblKeyValid
            // 
            this.lblKeyValid.AutoSize = true;
            this.lblKeyValid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKeyValid.ForeColor = System.Drawing.Color.Black;
            this.lblKeyValid.Location = new System.Drawing.Point(15, 69);
            this.lblKeyValid.Name = "lblKeyValid";
            this.lblKeyValid.Size = new System.Drawing.Size(124, 13);
            this.lblKeyValid.TabIndex = 20;
            this.lblKeyValid.Text = "FW Boot Loader Key";
            // 
            // dtPickerKeyValidity
            // 
            this.dtPickerKeyValidity.CustomFormat = "MMM/yyyy";
            this.dtPickerKeyValidity.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtPickerKeyValidity.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtPickerKeyValidity.Location = new System.Drawing.Point(405, 38);
            this.dtPickerKeyValidity.Name = "dtPickerKeyValidity";
            this.dtPickerKeyValidity.Size = new System.Drawing.Size(108, 20);
            this.dtPickerKeyValidity.TabIndex = 19;
            // 
            // chkKeyValidityDate
            // 
            this.chkKeyValidityDate.AutoSize = true;
            this.chkKeyValidityDate.Checked = true;
            this.chkKeyValidityDate.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkKeyValidityDate.Enabled = false;
            this.chkKeyValidityDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkKeyValidityDate.Location = new System.Drawing.Point(317, 40);
            this.chkKeyValidityDate.Name = "chkKeyValidityDate";
            this.chkKeyValidityDate.Size = new System.Drawing.Size(85, 17);
            this.chkKeyValidityDate.TabIndex = 17;
            this.chkKeyValidityDate.Text = "Valid Upto";
            this.chkKeyValidityDate.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btn_Cancel);
            this.groupBox2.Controls.Add(this.btn_OK);
            this.groupBox2.Location = new System.Drawing.Point(6, 148);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(719, 61);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.Location = new System.Drawing.Point(337, 19);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(114, 34);
            this.btn_Cancel.TabIndex = 4;
            this.btn_Cancel.Text = "Close";
            this.btn_Cancel.UseVisualStyleBackColor = true;
            this.btn_Cancel.Click += new System.EventHandler(this.btn_Cancel_Click);
            // 
            // btn_OK
            // 
            this.btn_OK.Location = new System.Drawing.Point(164, 19);
            this.btn_OK.Name = "btn_OK";
            this.btn_OK.Size = new System.Drawing.Size(167, 34);
            this.btn_OK.TabIndex = 3;
            this.btn_OK.Text = "Generate Boot Loader Key";
            this.btn_OK.UseVisualStyleBackColor = true;
            this.btn_OK.Click += new System.EventHandler(this.btn_OK_Click);
            // 
            // txtProductKey
            // 
            this.txtProductKey.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProductKey.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtProductKey.Location = new System.Drawing.Point(156, 64);
            this.txtProductKey.MaxLength = 50;
            this.txtProductKey.Multiline = true;
            this.txtProductKey.Name = "txtProductKey";
            this.txtProductKey.ReadOnly = true;
            this.txtProductKey.Size = new System.Drawing.Size(532, 20);
            this.txtProductKey.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(15, 95);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 13);
            this.label1.TabIndex = 27;
            this.label1.Text = "License File Path(*.lic)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(15, 124);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 13);
            this.label2.TabIndex = 28;
            this.label2.Text = "FW File Path (*.Bin)";
            // 
            // txtBootloaderFile
            // 
            this.txtBootloaderFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBootloaderFile.Location = new System.Drawing.Point(156, 119);
            this.txtBootloaderFile.MaxLength = 24;
            this.txtBootloaderFile.Multiline = true;
            this.txtBootloaderFile.Name = "txtBootloaderFile";
            this.txtBootloaderFile.ReadOnly = true;
            this.txtBootloaderFile.Size = new System.Drawing.Size(532, 23);
            this.txtBootloaderFile.TabIndex = 29;
            // 
            // btnBootloaderFile
            // 
            this.btnBootloaderFile.Location = new System.Drawing.Point(694, 119);
            this.btnBootloaderFile.Name = "btnBootloaderFile";
            this.btnBootloaderFile.Size = new System.Drawing.Size(31, 23);
            this.btnBootloaderFile.TabIndex = 30;
            this.btnBootloaderFile.Text = "-----";
            this.btnBootloaderFile.UseVisualStyleBackColor = true;
            this.btnBootloaderFile.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmGenerateBootLoaderKey
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(750, 241);
            this.Controls.Add(this.groupBox1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmGenerateBootLoaderKey";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Generate Boot Loader  Key";
            this.Load += new System.EventHandler(this.frmMfgCfg_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btn_Cancel;
        private System.Windows.Forms.Button btn_OK;
        private System.Windows.Forms.TextBox txtProductKey;
        private System.Windows.Forms.CheckBox chkKeyValidityDate;
        private System.Windows.Forms.DateTimePicker dtPickerKeyValidity;
        private System.Windows.Forms.Label lblKeyValid;
        private System.Windows.Forms.Button btnBrowseLicienceFile;
        private System.Windows.Forms.TextBox txtfilename;
        private System.Windows.Forms.CheckBox chkPCBased;
        private System.Windows.Forms.TextBox txtBootloaderFile;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnBootloaderFile;
    }
}