namespace APP_3Phase
{
    partial class frmMeterID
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
            this.grpMeterID = new System.Windows.Forms.GroupBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.chkPCBAID = new System.Windows.Forms.CheckBox();
            this.chkMeterID = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPCBAID = new System.Windows.Forms.TextBox();
            this.btnReadMeterID = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtBoxMeterID = new System.Windows.Forms.TextBox();
            this.btnWriteMeterSerial = new System.Windows.Forms.Button();
            this.grpMeterID.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMeterID
            // 
            this.grpMeterID.Controls.Add(this.btnClose);
            this.grpMeterID.Controls.Add(this.chkPCBAID);
            this.grpMeterID.Controls.Add(this.chkMeterID);
            this.grpMeterID.Controls.Add(this.label2);
            this.grpMeterID.Controls.Add(this.txtPCBAID);
            this.grpMeterID.Controls.Add(this.btnReadMeterID);
            this.grpMeterID.Controls.Add(this.label1);
            this.grpMeterID.Controls.Add(this.txtBoxMeterID);
            this.grpMeterID.Controls.Add(this.btnWriteMeterSerial);
            this.grpMeterID.Location = new System.Drawing.Point(12, 12);
            this.grpMeterID.Name = "grpMeterID";
            this.grpMeterID.Size = new System.Drawing.Size(337, 175);
            this.grpMeterID.TabIndex = 0;
            this.grpMeterID.TabStop = false;
            this.grpMeterID.Enter += new System.EventHandler(this.grpMeterID_Enter);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(230, 113);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(60, 32);
            this.btnClose.TabIndex = 69;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // chkPCBAID
            // 
            this.chkPCBAID.AutoSize = true;
            this.chkPCBAID.Location = new System.Drawing.Point(277, 76);
            this.chkPCBAID.Name = "chkPCBAID";
            this.chkPCBAID.Size = new System.Drawing.Size(15, 14);
            this.chkPCBAID.TabIndex = 68;
            this.chkPCBAID.UseVisualStyleBackColor = true;
            // 
            // chkMeterID
            // 
            this.chkMeterID.AutoSize = true;
            this.chkMeterID.Location = new System.Drawing.Point(277, 50);
            this.chkMeterID.Name = "chkMeterID";
            this.chkMeterID.Size = new System.Drawing.Size(15, 14);
            this.chkMeterID.TabIndex = 67;
            this.chkMeterID.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(48, 76);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 13);
            this.label2.TabIndex = 66;
            this.label2.Text = "PCBA ID";
            // 
            // txtPCBAID
            // 
            this.txtPCBAID.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtPCBAID.Location = new System.Drawing.Point(115, 73);
            this.txtPCBAID.MaxLength = 13;
            this.txtPCBAID.Name = "txtPCBAID";
            this.txtPCBAID.Size = new System.Drawing.Size(156, 20);
            this.txtPCBAID.TabIndex = 65;
            // 
            // btnReadMeterID
            // 
            this.btnReadMeterID.Location = new System.Drawing.Point(98, 113);
            this.btnReadMeterID.Name = "btnReadMeterID";
            this.btnReadMeterID.Size = new System.Drawing.Size(60, 32);
            this.btnReadMeterID.TabIndex = 64;
            this.btnReadMeterID.Text = "Read";
            this.btnReadMeterID.UseVisualStyleBackColor = true;
            this.btnReadMeterID.Click += new System.EventHandler(this.btnReadMeterID_Click);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(48, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 13);
            this.label1.TabIndex = 61;
            this.label1.Text = "Meter ID";
            // 
            // txtBoxMeterID
            // 
            this.txtBoxMeterID.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtBoxMeterID.Location = new System.Drawing.Point(115, 47);
            this.txtBoxMeterID.MaxLength = 12;
            this.txtBoxMeterID.Name = "txtBoxMeterID";
            this.txtBoxMeterID.Size = new System.Drawing.Size(156, 20);
            this.txtBoxMeterID.TabIndex = 62;
            // 
            // btnWriteMeterSerial
            // 
            this.btnWriteMeterSerial.Location = new System.Drawing.Point(164, 113);
            this.btnWriteMeterSerial.Name = "btnWriteMeterSerial";
            this.btnWriteMeterSerial.Size = new System.Drawing.Size(60, 32);
            this.btnWriteMeterSerial.TabIndex = 63;
            this.btnWriteMeterSerial.Text = "Write";
            this.btnWriteMeterSerial.UseVisualStyleBackColor = true;
            this.btnWriteMeterSerial.Click += new System.EventHandler(this.btnWriteMeterSerial_Click);
            // 
            // frmMeterID
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(361, 195);
            this.Controls.Add(this.grpMeterID);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMeterID";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Meter Serial Number";
            this.Load += new System.EventHandler(this.frmMeterID_Load);
            this.grpMeterID.ResumeLayout(false);
            this.grpMeterID.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpMeterID;
        private System.Windows.Forms.Button btnReadMeterID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtBoxMeterID;
        private System.Windows.Forms.Button btnWriteMeterSerial;
        private System.Windows.Forms.CheckBox chkPCBAID;
        private System.Windows.Forms.CheckBox chkMeterID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtPCBAID;
        private System.Windows.Forms.Button btnClose;

    }
}