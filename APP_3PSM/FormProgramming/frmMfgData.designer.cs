namespace APP_3Phase
{
    partial class frmMfgData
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
            this.grpmfgyears = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.chkCurrentRating = new System.Windows.Forms.CheckBox();
            this.chkMfgYear = new System.Windows.Forms.CheckBox();
            this.cmbImax = new System.Windows.Forms.ComboBox();
            this.cmbMin = new System.Windows.Forms.ComboBox();
            this.cmbManufactureYear = new System.Windows.Forms.ComboBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnReadRTC = new System.Windows.Forms.Button();
            this.btnWriteRTC = new System.Windows.Forms.Button();
            this.label202 = new System.Windows.Forms.Label();
            this.grpmfgyears.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpmfgyears
            // 
            this.grpmfgyears.Controls.Add(this.label3);
            this.grpmfgyears.Controls.Add(this.label1);
            this.grpmfgyears.Controls.Add(this.chkCurrentRating);
            this.grpmfgyears.Controls.Add(this.chkMfgYear);
            this.grpmfgyears.Controls.Add(this.cmbImax);
            this.grpmfgyears.Controls.Add(this.cmbMin);
            this.grpmfgyears.Controls.Add(this.cmbManufactureYear);
            this.grpmfgyears.Controls.Add(this.btnClose);
            this.grpmfgyears.Controls.Add(this.btnReadRTC);
            this.grpmfgyears.Controls.Add(this.btnWriteRTC);
            this.grpmfgyears.Controls.Add(this.label202);
            this.grpmfgyears.Location = new System.Drawing.Point(5, 6);
            this.grpmfgyears.Name = "grpmfgyears";
            this.grpmfgyears.Size = new System.Drawing.Size(333, 198);
            this.grpmfgyears.TabIndex = 3;
            this.grpmfgyears.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(301, 86);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(18, 16);
            this.label3.TabIndex = 42;
            this.label3.Text = "A";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(218, 79);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(20, 25);
            this.label1.TabIndex = 40;
            this.label1.Text = "-";
            // 
            // chkCurrentRating
            // 
            this.chkCurrentRating.AutoSize = true;
            this.chkCurrentRating.Location = new System.Drawing.Point(38, 84);
            this.chkCurrentRating.Name = "chkCurrentRating";
            this.chkCurrentRating.Size = new System.Drawing.Size(94, 17);
            this.chkCurrentRating.TabIndex = 39;
            this.chkCurrentRating.Text = "Current Rating";
            this.chkCurrentRating.UseVisualStyleBackColor = true;
            // 
            // chkMfgYear
            // 
            this.chkMfgYear.AutoSize = true;
            this.chkMfgYear.Location = new System.Drawing.Point(38, 47);
            this.chkMfgYear.Name = "chkMfgYear";
            this.chkMfgYear.Size = new System.Drawing.Size(111, 17);
            this.chkMfgYear.TabIndex = 37;
            this.chkMfgYear.Text = "Manufacture Year";
            this.chkMfgYear.UseVisualStyleBackColor = true;
            // 
            // cmbImax
            // 
            this.cmbImax.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbImax.FormattingEnabled = true;
            this.cmbImax.Items.AddRange(new object[] {
            "6",
            "10",
            "20",
            "25",
            "30",
            "35",
            "40",
            "45",
            "50",
            "55",
            "60",
            "65",
            "70",
            "75",
            "80",
            "85",
            "90",
            "95",
            "100"});
            this.cmbImax.Location = new System.Drawing.Point(244, 82);
            this.cmbImax.Name = "cmbImax";
            this.cmbImax.Size = new System.Drawing.Size(51, 21);
            this.cmbImax.TabIndex = 14;
            // 
            // cmbMin
            // 
            this.cmbMin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMin.FormattingEnabled = true;
            this.cmbMin.Items.AddRange(new object[] {
            "5",
            "10",
            "15",
            "20",
            "25",
            "30",
            "35",
            "40",
            "45",
            "50",
            "55",
            "60"});
            this.cmbMin.Location = new System.Drawing.Point(163, 82);
            this.cmbMin.Name = "cmbMin";
            this.cmbMin.Size = new System.Drawing.Size(51, 21);
            this.cmbMin.TabIndex = 13;
            // 
            // cmbManufactureYear
            // 
            this.cmbManufactureYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbManufactureYear.FormattingEnabled = true;
            this.cmbManufactureYear.Location = new System.Drawing.Point(163, 45);
            this.cmbManufactureYear.Name = "cmbManufactureYear";
            this.cmbManufactureYear.Size = new System.Drawing.Size(143, 21);
            this.cmbManufactureYear.TabIndex = 34;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(244, 126);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 37);
            this.btnClose.TabIndex = 11;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnReadRTC
            // 
            this.btnReadRTC.Location = new System.Drawing.Point(82, 126);
            this.btnReadRTC.Name = "btnReadRTC";
            this.btnReadRTC.Size = new System.Drawing.Size(75, 37);
            this.btnReadRTC.TabIndex = 10;
            this.btnReadRTC.Text = "Read";
            this.btnReadRTC.UseVisualStyleBackColor = true;
            this.btnReadRTC.Click += new System.EventHandler(this.btnReadRTC_Click);
            // 
            // btnWriteRTC
            // 
            this.btnWriteRTC.Location = new System.Drawing.Point(163, 126);
            this.btnWriteRTC.Name = "btnWriteRTC";
            this.btnWriteRTC.Size = new System.Drawing.Size(75, 37);
            this.btnWriteRTC.TabIndex = 9;
            this.btnWriteRTC.Text = "Write";
            this.btnWriteRTC.UseVisualStyleBackColor = true;
            this.btnWriteRTC.Click += new System.EventHandler(this.btnWriteRTC_Click);
            // 
            // label202
            // 
            this.label202.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label202.AutoSize = true;
            this.label202.Location = new System.Drawing.Point(278, -51);
            this.label202.Name = "label202";
            this.label202.Size = new System.Drawing.Size(0, 13);
            this.label202.TabIndex = 4;
            // 
            // frmMfgData
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(345, 216);
            this.Controls.Add(this.grpmfgyears);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMfgData";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manfacture Data";
            this.Load += new System.EventHandler(this.frmMfgYear_Load);
            this.grpmfgyears.ResumeLayout(false);
            this.grpmfgyears.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpmfgyears;
        private System.Windows.Forms.Label label202;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnReadRTC;
        private System.Windows.Forms.Button btnWriteRTC;
        private System.Windows.Forms.ComboBox cmbManufactureYear;
        private System.Windows.Forms.CheckBox chkCurrentRating;
        private System.Windows.Forms.CheckBox chkMfgYear;
        private System.Windows.Forms.ComboBox cmbImax;
        private System.Windows.Forms.ComboBox cmbMin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
    }
}