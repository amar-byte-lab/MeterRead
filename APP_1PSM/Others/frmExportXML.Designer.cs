namespace App_1Phase
{
    partial class frmExportXML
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
            this.btnBrowseCFH = new System.Windows.Forms.Button();
            this.txtcfhFile = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.usrin_gb = new System.Windows.Forms.GroupBox();
            this.cmbMeterModel = new System.Windows.Forms.ComboBox();
            this.CmbCfgCategoryType = new System.Windows.Forms.ComboBox();
            this.CfgCtglbl = new System.Windows.Forms.Label();
            this.lbl_edmodel = new System.Windows.Forms.Label();
            this.lbl_fwverstr = new System.Windows.Forms.Label();
            this.textModVerNo = new System.Windows.Forms.TextBox();
            this.lbl_fwver = new System.Windows.Forms.Label();
            this.textFwVerStr = new System.Windows.Forms.TextBox();
            this.lblModelNo = new System.Windows.Forms.Label();
            this.chkselectall = new System.Windows.Forms.CheckBox();
            this.lstCategory = new System.Windows.Forms.CheckedListBox();
            this.groupBox1.SuspendLayout();
            this.usrin_gb.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnBrowseCFH);
            this.groupBox1.Controls.Add(this.txtcfhFile);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(8, 11);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(650, 43);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // btnBrowseCFH
            // 
            this.btnBrowseCFH.Location = new System.Drawing.Point(607, 16);
            this.btnBrowseCFH.Name = "btnBrowseCFH";
            this.btnBrowseCFH.Size = new System.Drawing.Size(37, 23);
            this.btnBrowseCFH.TabIndex = 6;
            this.btnBrowseCFH.Text = "...";
            this.btnBrowseCFH.UseVisualStyleBackColor = true;
            this.btnBrowseCFH.Click += new System.EventHandler(this.btnBrowseCFH_Click);
            // 
            // txtcfhFile
            // 
            this.txtcfhFile.Location = new System.Drawing.Point(103, 19);
            this.txtcfhFile.Name = "txtcfhFile";
            this.txtcfhFile.ReadOnly = true;
            this.txtcfhFile.Size = new System.Drawing.Size(498, 20);
            this.txtcfhFile.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Select *.CSV File ";
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(134, 310);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(75, 39);
            this.btnExport.TabIndex = 0;
            this.btnExport.Text = "Export";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(229, 310);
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
            // usrin_gb
            // 
            this.usrin_gb.Controls.Add(this.cmbMeterModel);
            this.usrin_gb.Controls.Add(this.CmbCfgCategoryType);
            this.usrin_gb.Controls.Add(this.CfgCtglbl);
            this.usrin_gb.Controls.Add(this.lbl_edmodel);
            this.usrin_gb.Controls.Add(this.lbl_fwverstr);
            this.usrin_gb.Controls.Add(this.lstCategory);
            this.usrin_gb.Controls.Add(this.textModVerNo);
            this.usrin_gb.Controls.Add(this.lbl_fwver);
            this.usrin_gb.Controls.Add(this.textFwVerStr);
            this.usrin_gb.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.usrin_gb.Location = new System.Drawing.Point(12, 74);
            this.usrin_gb.Name = "usrin_gb";
            this.usrin_gb.Size = new System.Drawing.Size(640, 227);
            this.usrin_gb.TabIndex = 61;
            this.usrin_gb.TabStop = false;
            this.usrin_gb.Text = "User Input";
            // 
            // cmbMeterModel
            // 
            this.cmbMeterModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMeterModel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMeterModel.FormattingEnabled = true;
            this.cmbMeterModel.Items.AddRange(new object[] {
            "MeterConfigurationCategoryA"});
            this.cmbMeterModel.Location = new System.Drawing.Point(185, 29);
            this.cmbMeterModel.Name = "cmbMeterModel";
            this.cmbMeterModel.Size = new System.Drawing.Size(133, 23);
            this.cmbMeterModel.TabIndex = 17;
            // 
            // CmbCfgCategoryType
            // 
            this.CmbCfgCategoryType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbCfgCategoryType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbCfgCategoryType.FormattingEnabled = true;
            this.CmbCfgCategoryType.Items.AddRange(new object[] {
            "MeterConfigurationCategoryA"});
            this.CmbCfgCategoryType.Location = new System.Drawing.Point(185, 141);
            this.CmbCfgCategoryType.Name = "CmbCfgCategoryType";
            this.CmbCfgCategoryType.Size = new System.Drawing.Size(219, 23);
            this.CmbCfgCategoryType.TabIndex = 16;
            this.CmbCfgCategoryType.SelectedIndexChanged += new System.EventHandler(this.CmbCfgCategory_SelectedIndexChanged);
            // 
            // CfgCtglbl
            // 
            this.CfgCtglbl.AutoSize = true;
            this.CfgCtglbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CfgCtglbl.Location = new System.Drawing.Point(3, 148);
            this.CfgCtglbl.Name = "CfgCtglbl";
            this.CfgCtglbl.Size = new System.Drawing.Size(166, 15);
            this.CfgCtglbl.TabIndex = 15;
            this.CfgCtglbl.Text = "Meter Configuration Category";
            // 
            // lbl_edmodel
            // 
            this.lbl_edmodel.AutoSize = true;
            this.lbl_edmodel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_edmodel.Location = new System.Drawing.Point(7, 34);
            this.lbl_edmodel.Name = "lbl_edmodel";
            this.lbl_edmodel.Size = new System.Drawing.Size(86, 13);
            this.lbl_edmodel.TabIndex = 0;
            this.lbl_edmodel.Text = "Meter Model No.";
            // 
            // lbl_fwverstr
            // 
            this.lbl_fwverstr.AutoSize = true;
            this.lbl_fwverstr.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_fwverstr.Location = new System.Drawing.Point(5, 72);
            this.lbl_fwverstr.Name = "lbl_fwverstr";
            this.lbl_fwverstr.Size = new System.Drawing.Size(117, 13);
            this.lbl_fwverstr.TabIndex = 1;
            this.lbl_fwverstr.Text = "Meter Firmware Version";
            // 
            // textModVerNo
            // 
            this.textModVerNo.Location = new System.Drawing.Point(185, 102);
            this.textModVerNo.Name = "textModVerNo";
            this.textModVerNo.Size = new System.Drawing.Size(134, 21);
            this.textModVerNo.TabIndex = 8;
            this.textModVerNo.Text = "09.29.G09";
            this.textModVerNo.Validating += new System.ComponentModel.CancelEventHandler(this.textModVerNo_Validating);
            // 
            // lbl_fwver
            // 
            this.lbl_fwver.AutoSize = true;
            this.lbl_fwver.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_fwver.Location = new System.Drawing.Point(3, 110);
            this.lbl_fwver.Name = "lbl_fwver";
            this.lbl_fwver.Size = new System.Drawing.Size(125, 13);
            this.lbl_fwver.TabIndex = 2;
            this.lbl_fwver.Text = "Module Firmware Version";
            // 
            // textFwVerStr
            // 
            this.textFwVerStr.Location = new System.Drawing.Point(185, 64);
            this.textFwVerStr.Name = "textFwVerStr";
            this.textFwVerStr.Size = new System.Drawing.Size(133, 21);
            this.textFwVerStr.TabIndex = 7;
            this.textFwVerStr.Text = "xxx.xxx";
            this.textFwVerStr.Validating += new System.ComponentModel.CancelEventHandler(this.textFwVerStr_Validating);
            // 
            // lblModelNo
            // 
            this.lblModelNo.AutoSize = true;
            this.lblModelNo.ForeColor = System.Drawing.Color.Red;
            this.lblModelNo.Location = new System.Drawing.Point(5, 310);
            this.lblModelNo.Name = "lblModelNo";
            this.lblModelNo.Size = new System.Drawing.Size(121, 26);
            this.lblModelNo.TabIndex = 14;
            this.lblModelNo.Text = "*E670 SM405 -->  LTCT\r\n*E350SM310  --> WCM\r\n";
            // 
            // chkselectall
            // 
            this.chkselectall.AutoSize = true;
            this.chkselectall.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkselectall.Location = new System.Drawing.Point(455, 303);
            this.chkselectall.Name = "chkselectall";
            this.chkselectall.Size = new System.Drawing.Size(80, 17);
            this.chkselectall.TabIndex = 18;
            this.chkselectall.Text = "Select All";
            this.chkselectall.UseVisualStyleBackColor = true;
            this.chkselectall.CheckedChanged += new System.EventHandler(this.chkselectall_CheckedChanged);
            // 
            // lstCategory
            // 
            this.lstCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstCategory.FormattingEnabled = true;
            this.lstCategory.Location = new System.Drawing.Point(434, 10);
            this.lstCategory.Name = "lstCategory";
            this.lstCategory.Size = new System.Drawing.Size(196, 212);
            this.lstCategory.TabIndex = 17;
            // 
            // frmExportXML
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(667, 354);
            this.Controls.Add(this.usrin_gb);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.lblModelNo);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.chkselectall);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmExportXML";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Export *.XML File";
            this.Load += new System.EventHandler(this.frmExportXML_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.usrin_gb.ResumeLayout(false);
            this.usrin_gb.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtcfhFile;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnBrowseCFH;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.GroupBox usrin_gb;
        private System.Windows.Forms.Label lblModelNo;
        private System.Windows.Forms.Label lbl_edmodel;
        private System.Windows.Forms.Label lbl_fwverstr;
        private System.Windows.Forms.TextBox textModVerNo;
        private System.Windows.Forms.Label lbl_fwver;
        private System.Windows.Forms.TextBox textFwVerStr;
        private System.Windows.Forms.Label CfgCtglbl;
        private System.Windows.Forms.ComboBox CmbCfgCategoryType;
        private System.Windows.Forms.CheckedListBox lstCategory;
        private System.Windows.Forms.CheckBox chkselectall;
        private System.Windows.Forms.ComboBox cmbMeterModel;
    }
}