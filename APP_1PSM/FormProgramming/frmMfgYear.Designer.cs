namespace App_1Phase
{
    partial class frmMfgYear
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
            this.cmbManufactureMonth = new System.Windows.Forms.ComboBox();
            this.cmbManufactureYear = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbImax = new System.Windows.Forms.ComboBox();
            this.cmbMin = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnReadRTC = new System.Windows.Forms.Button();
            this.btnWriteRTC = new System.Windows.Forms.Button();
            this.label202 = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.chkMfgMonth = new System.Windows.Forms.CheckBox();
            this.chkMfgYear = new System.Windows.Forms.CheckBox();
            this.chkCurrentRating = new System.Windows.Forms.CheckBox();
            this.grpmfgyears.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpmfgyears
            // 
            this.grpmfgyears.Controls.Add(this.chkMfgMonth);
            this.grpmfgyears.Controls.Add(this.chkMfgYear);
            this.grpmfgyears.Controls.Add(this.checkBox1);
            this.grpmfgyears.Controls.Add(this.cmbManufactureMonth);
            this.grpmfgyears.Controls.Add(this.cmbManufactureYear);
            this.grpmfgyears.Controls.Add(this.groupBox1);
            this.grpmfgyears.Controls.Add(this.btnClose);
            this.grpmfgyears.Controls.Add(this.btnReadRTC);
            this.grpmfgyears.Controls.Add(this.btnWriteRTC);
            this.grpmfgyears.Controls.Add(this.label202);
            this.grpmfgyears.Location = new System.Drawing.Point(8, 10);
            this.grpmfgyears.Name = "grpmfgyears";
            this.grpmfgyears.Size = new System.Drawing.Size(282, 195);
            this.grpmfgyears.TabIndex = 3;
            this.grpmfgyears.TabStop = false;
            // 
            // cmbManufactureMonth
            // 
            this.cmbManufactureMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbManufactureMonth.FormattingEnabled = true;
            this.cmbManufactureMonth.Items.AddRange(new object[] {
            "01 (Jan)",
            "02 (Feb)",
            "03 (Mar)",
            "04 (Apr)",
            "05 (May)",
            "06 (Jun)",
            "07 (Jul)",
            "08 (Aug)",
            "09 (Sep)",
            "10 (Oct)",
            "11 (Nov)",
            "12 (Dec)"});
            this.cmbManufactureMonth.Location = new System.Drawing.Point(135, 47);
            this.cmbManufactureMonth.Name = "cmbManufactureMonth";
            this.cmbManufactureMonth.Size = new System.Drawing.Size(101, 21);
            this.cmbManufactureMonth.TabIndex = 36;
            // 
            // cmbManufactureYear
            // 
            this.cmbManufactureYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbManufactureYear.FormattingEnabled = true;
            this.cmbManufactureYear.Location = new System.Drawing.Point(135, 16);
            this.cmbManufactureYear.Name = "cmbManufactureYear";
            this.cmbManufactureYear.Size = new System.Drawing.Size(101, 21);
            this.cmbManufactureYear.TabIndex = 34;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chkCurrentRating);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cmbImax);
            this.groupBox1.Controls.Add(this.cmbMin);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Location = new System.Drawing.Point(6, 74);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(270, 55);
            this.groupBox1.TabIndex = 33;
            this.groupBox1.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(243, 21);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(18, 16);
            this.label3.TabIndex = 44;
            this.label3.Text = "A";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(163, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(20, 25);
            this.label2.TabIndex = 43;
            this.label2.Text = "-";
            // 
            // cmbImax
            // 
            this.cmbImax.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbImax.FormattingEnabled = true;
            this.cmbImax.Items.AddRange(new object[] {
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
            "95"});
            this.cmbImax.Location = new System.Drawing.Point(184, 20);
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
            this.cmbMin.Location = new System.Drawing.Point(109, 20);
            this.cmbMin.Name = "cmbMin";
            this.cmbMin.Size = new System.Drawing.Size(51, 21);
            this.cmbMin.TabIndex = 13;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(278, -122);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 13);
            this.label4.TabIndex = 4;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(182, 147);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 37);
            this.btnClose.TabIndex = 11;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnReadRTC
            // 
            this.btnReadRTC.Location = new System.Drawing.Point(20, 147);
            this.btnReadRTC.Name = "btnReadRTC";
            this.btnReadRTC.Size = new System.Drawing.Size(75, 37);
            this.btnReadRTC.TabIndex = 10;
            this.btnReadRTC.Text = "Read";
            this.btnReadRTC.UseVisualStyleBackColor = true;
            this.btnReadRTC.Click += new System.EventHandler(this.btnReadRTC_Click);
            // 
            // btnWriteRTC
            // 
            this.btnWriteRTC.Location = new System.Drawing.Point(101, 147);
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
            this.label202.Location = new System.Drawing.Point(278, -52);
            this.label202.Name = "label202";
            this.label202.Size = new System.Drawing.Size(0, 13);
            this.label202.TabIndex = 4;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(15, 20);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(80, 17);
            this.checkBox1.TabIndex = 37;
            this.checkBox1.Text = "checkBox1";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // chkMfgMonth
            // 
            this.chkMfgMonth.AutoSize = true;
            this.chkMfgMonth.Location = new System.Drawing.Point(15, 49);
            this.chkMfgMonth.Name = "chkMfgMonth";
            this.chkMfgMonth.Size = new System.Drawing.Size(119, 17);
            this.chkMfgMonth.TabIndex = 37;
            this.chkMfgMonth.Text = "Manufacture Month";
            this.chkMfgMonth.UseVisualStyleBackColor = true;
            // 
            // chkMfgYear
            // 
            this.chkMfgYear.AutoSize = true;
            this.chkMfgYear.Location = new System.Drawing.Point(15, 20);
            this.chkMfgYear.Name = "chkMfgYear";
            this.chkMfgYear.Size = new System.Drawing.Size(111, 17);
            this.chkMfgYear.TabIndex = 37;
            this.chkMfgYear.Text = "Manufacture Year";
            this.chkMfgYear.UseVisualStyleBackColor = true;
            // 
            // chkCurrentRating
            // 
            this.chkCurrentRating.AutoSize = true;
            this.chkCurrentRating.Location = new System.Drawing.Point(9, 22);
            this.chkCurrentRating.Name = "chkCurrentRating";
            this.chkCurrentRating.Size = new System.Drawing.Size(94, 17);
            this.chkCurrentRating.TabIndex = 37;
            this.chkCurrentRating.Text = "Current Rating";
            this.chkCurrentRating.UseVisualStyleBackColor = true;
            // 
            // frmMfgYear
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(305, 217);
            this.Controls.Add(this.grpmfgyears);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMfgYear";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manfacture Data";
            this.Load += new System.EventHandler(this.frmMfgYear_Load);
            this.grpmfgyears.ResumeLayout(false);
            this.grpmfgyears.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpmfgyears;
        private System.Windows.Forms.Label label202;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnReadRTC;
        private System.Windows.Forms.Button btnWriteRTC;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cmbImax;
        private System.Windows.Forms.ComboBox cmbMin;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbManufactureYear;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbManufactureMonth;
        private System.Windows.Forms.CheckBox chkMfgMonth;
        private System.Windows.Forms.CheckBox chkMfgYear;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox chkCurrentRating;
    }
}