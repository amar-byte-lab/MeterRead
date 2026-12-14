namespace App_1Phase
{
    partial class frmBaudRate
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
            this.grpBaud = new System.Windows.Forms.GroupBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.cmbBaudRate = new System.Windows.Forms.ComboBox();
            this.btnReadBaudRate = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnWriteBaudRate = new System.Windows.Forms.Button();
            this.grpBaud.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpBaud
            // 
            this.grpBaud.Controls.Add(this.btnClose);
            this.grpBaud.Controls.Add(this.cmbBaudRate);
            this.grpBaud.Controls.Add(this.btnReadBaudRate);
            this.grpBaud.Controls.Add(this.label8);
            this.grpBaud.Controls.Add(this.label4);
            this.grpBaud.Controls.Add(this.btnWriteBaudRate);
            this.grpBaud.Location = new System.Drawing.Point(12, 8);
            this.grpBaud.Name = "grpBaud";
            this.grpBaud.Size = new System.Drawing.Size(264, 129);
            this.grpBaud.TabIndex = 2;
            this.grpBaud.TabStop = false;
            this.grpBaud.Text = "Baud Rate";
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(181, 78);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 35);
            this.btnClose.TabIndex = 9;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // cmbBaudRate
            // 
            this.cmbBaudRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBaudRate.FormattingEnabled = true;
            this.cmbBaudRate.Items.AddRange(new object[] {
            "300",
            "600",
            "1200",
            "2400",
            "4800",
            "9600",
            "19200"});
            this.cmbBaudRate.Location = new System.Drawing.Point(100, 40);
            this.cmbBaudRate.Name = "cmbBaudRate";
            this.cmbBaudRate.Size = new System.Drawing.Size(121, 21);
            this.cmbBaudRate.TabIndex = 8;
            // 
            // btnReadBaudRate
            // 
            this.btnReadBaudRate.Location = new System.Drawing.Point(19, 78);
            this.btnReadBaudRate.Name = "btnReadBaudRate";
            this.btnReadBaudRate.Size = new System.Drawing.Size(75, 35);
            this.btnReadBaudRate.TabIndex = 2;
            this.btnReadBaudRate.Text = "Read";
            this.btnReadBaudRate.UseVisualStyleBackColor = true;
            this.btnReadBaudRate.Click += new System.EventHandler(this.btnReadBaudRate_Click);
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(281, -72);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(30, 13);
            this.label8.TabIndex = 4;
            this.label8.Text = "(bps)";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(36, 43);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Baud Rate";
            // 
            // btnWriteBaudRate
            // 
            this.btnWriteBaudRate.Location = new System.Drawing.Point(100, 78);
            this.btnWriteBaudRate.Name = "btnWriteBaudRate";
            this.btnWriteBaudRate.Size = new System.Drawing.Size(75, 35);
            this.btnWriteBaudRate.TabIndex = 1;
            this.btnWriteBaudRate.Text = "Write";
            this.btnWriteBaudRate.UseVisualStyleBackColor = true;
            this.btnWriteBaudRate.Click += new System.EventHandler(this.btnWriteBaudRate_Click);
            // 
            // frmBaudRate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(280, 149);
            this.Controls.Add(this.grpBaud);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBaudRate";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Baud Rate";
            this.Load += new System.EventHandler(this.frmBaudRate_Load);
            this.grpBaud.ResumeLayout(false);
            this.grpBaud.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpBaud;
        private System.Windows.Forms.Button btnReadBaudRate;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnWriteBaudRate;
        private System.Windows.Forms.ComboBox cmbBaudRate;
        private System.Windows.Forms.Button btnClose;
    }
}