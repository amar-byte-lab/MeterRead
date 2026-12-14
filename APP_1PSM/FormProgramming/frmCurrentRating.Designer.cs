namespace App_1Phase
{
    partial class frmCurrentRating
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
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbImax = new System.Windows.Forms.ComboBox();
            this.cmbMin = new System.Windows.Forms.ComboBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnReadRTC = new System.Windows.Forms.Button();
            this.btnWriteRTC = new System.Windows.Forms.Button();
            this.label203 = new System.Windows.Forms.Label();
            this.label202 = new System.Windows.Forms.Label();
            this.grpmfgyears.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpmfgyears
            // 
            this.grpmfgyears.Controls.Add(this.label2);
            this.grpmfgyears.Controls.Add(this.label1);
            this.grpmfgyears.Controls.Add(this.cmbImax);
            this.grpmfgyears.Controls.Add(this.cmbMin);
            this.grpmfgyears.Controls.Add(this.label203);
            this.grpmfgyears.Controls.Add(this.label202);
            this.grpmfgyears.Location = new System.Drawing.Point(12, 12);
            this.grpmfgyears.Name = "grpmfgyears";
            this.grpmfgyears.Size = new System.Drawing.Size(276, 60);
            this.grpmfgyears.TabIndex = 4;
            this.grpmfgyears.TabStop = false;
            this.grpmfgyears.Enter += new System.EventHandler(this.grpmfgyears_Enter);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(170, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 13);
            this.label2.TabIndex = 16;
            this.label2.Text = "Imax";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(85, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(22, 13);
            this.label1.TabIndex = 15;
            this.label1.Text = "(Ib)";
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
            "95",
            "100"});
            this.cmbImax.Location = new System.Drawing.Point(205, 22);
            this.cmbImax.Name = "cmbImax";
            this.cmbImax.Size = new System.Drawing.Size(51, 21);
            this.cmbImax.TabIndex = 14;
            // 
            // cmbMin
            // 
            this.cmbMin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMin.FormattingEnabled = true;
            this.cmbMin.Items.AddRange(new object[] {
            "05",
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
            this.cmbMin.Location = new System.Drawing.Point(113, 22);
            this.cmbMin.Name = "cmbMin";
            this.cmbMin.Size = new System.Drawing.Size(51, 21);
            this.cmbMin.TabIndex = 13;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(206, 290);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 37);
            this.btnClose.TabIndex = 11;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnReadRTC
            // 
            this.btnReadRTC.Location = new System.Drawing.Point(44, 290);
            this.btnReadRTC.Name = "btnReadRTC";
            this.btnReadRTC.Size = new System.Drawing.Size(75, 37);
            this.btnReadRTC.TabIndex = 10;
            this.btnReadRTC.Text = "Read";
            this.btnReadRTC.UseVisualStyleBackColor = true;
            this.btnReadRTC.Click += new System.EventHandler(this.btnReadRTC_Click);
            // 
            // btnWriteRTC
            // 
            this.btnWriteRTC.Location = new System.Drawing.Point(125, 290);
            this.btnWriteRTC.Name = "btnWriteRTC";
            this.btnWriteRTC.Size = new System.Drawing.Size(75, 37);
            this.btnWriteRTC.TabIndex = 9;
            this.btnWriteRTC.Text = "Write";
            this.btnWriteRTC.UseVisualStyleBackColor = true;
            this.btnWriteRTC.Click += new System.EventHandler(this.btnWriteRTC_Click);
            // 
            // label203
            // 
            this.label203.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label203.AutoSize = true;
            this.label203.Location = new System.Drawing.Point(6, 25);
            this.label203.Name = "label203";
            this.label203.Size = new System.Drawing.Size(75, 13);
            this.label203.TabIndex = 6;
            this.label203.Text = "Current Rating";
            // 
            // label202
            // 
            this.label202.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label202.AutoSize = true;
            this.label202.Location = new System.Drawing.Point(278, -120);
            this.label202.Name = "label202";
            this.label202.Size = new System.Drawing.Size(0, 13);
            this.label202.TabIndex = 4;
            // 
            // frmCurrentRating
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(297, 382);
            this.Controls.Add(this.grpmfgyears);
            this.Controls.Add(this.btnWriteRTC);
            this.Controls.Add(this.btnReadRTC);
            this.Controls.Add(this.btnClose);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCurrentRating";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Current Rating";
            this.Load += new System.EventHandler(this.frmCurrentRating_Load);
            this.grpmfgyears.ResumeLayout(false);
            this.grpmfgyears.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpmfgyears;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnReadRTC;
        private System.Windows.Forms.Button btnWriteRTC;
        private System.Windows.Forms.Label label203;
        private System.Windows.Forms.Label label202;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbImax;
        private System.Windows.Forms.ComboBox cmbMin;
    }
}