namespace APP_3Phase
{
    partial class frmNominalVoltage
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
            this.gpnominalvoltage = new System.Windows.Forms.GroupBox();
            this.btnwrite = new System.Windows.Forms.Button();
            this.btnread = new System.Windows.Forms.Button();
            this.cmbnomvoltage = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.gpnominalvoltage.SuspendLayout();
            this.SuspendLayout();
            // 
            // gpnominalvoltage
            // 
            this.gpnominalvoltage.Controls.Add(this.btnClose);
            this.gpnominalvoltage.Controls.Add(this.btnwrite);
            this.gpnominalvoltage.Controls.Add(this.btnread);
            this.gpnominalvoltage.Controls.Add(this.cmbnomvoltage);
            this.gpnominalvoltage.Controls.Add(this.label1);
            this.gpnominalvoltage.Location = new System.Drawing.Point(10, 12);
            this.gpnominalvoltage.Name = "gpnominalvoltage";
            this.gpnominalvoltage.Size = new System.Drawing.Size(262, 158);
            this.gpnominalvoltage.TabIndex = 0;
            this.gpnominalvoltage.TabStop = false;
            // 
            // btnwrite
            // 
            this.btnwrite.Location = new System.Drawing.Point(92, 108);
            this.btnwrite.Name = "btnwrite";
            this.btnwrite.Size = new System.Drawing.Size(75, 36);
            this.btnwrite.TabIndex = 3;
            this.btnwrite.Text = "&Write";
            this.btnwrite.UseVisualStyleBackColor = true;
            this.btnwrite.Click += new System.EventHandler(this.btnwrite_Click);
            // 
            // btnread
            // 
            this.btnread.Location = new System.Drawing.Point(12, 108);
            this.btnread.Name = "btnread";
            this.btnread.Size = new System.Drawing.Size(75, 36);
            this.btnread.TabIndex = 2;
            this.btnread.Text = "&Read";
            this.btnread.UseVisualStyleBackColor = true;
            this.btnread.Click += new System.EventHandler(this.btnread_Click);
            // 
            // cmbnomvoltage
            // 
            this.cmbnomvoltage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbnomvoltage.FormattingEnabled = true;
            this.cmbnomvoltage.Items.AddRange(new object[] {
            "230",
            "240"});
            this.cmbnomvoltage.Location = new System.Drawing.Point(128, 53);
            this.cmbnomvoltage.Name = "cmbnomvoltage";
            this.cmbnomvoltage.Size = new System.Drawing.Size(88, 21);
            this.cmbnomvoltage.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Reference Voltage : ";
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(173, 108);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 36);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "&Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmNominalVoltage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(289, 189);
            this.Controls.Add(this.gpnominalvoltage);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmNominalVoltage";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reference Voltage";
            this.Load += new System.EventHandler(this.frmNominalVoltage_Load);
            this.gpnominalvoltage.ResumeLayout(false);
            this.gpnominalvoltage.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gpnominalvoltage;
        private System.Windows.Forms.ComboBox cmbnomvoltage;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnwrite;
        private System.Windows.Forms.Button btnread;
        private System.Windows.Forms.Button btnClose;
    }
}