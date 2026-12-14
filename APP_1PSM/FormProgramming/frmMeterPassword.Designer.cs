namespace App_1Phase
{
    partial class frmMeterPassword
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
            this.grpPwd = new System.Windows.Forms.GroupBox();
            this.lblMasterKey = new System.Windows.Forms.Label();
            this.txtMasterKey = new System.Windows.Forms.TextBox();
            this.chkSecurityKey = new System.Windows.Forms.RadioButton();
            this.txtSecurityKey = new System.Windows.Forms.TextBox();
            this.chkHLSKeyFU = new System.Windows.Forms.RadioButton();
            this.txtHLSKeyFU = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.chkHLSKeyUS = new System.Windows.Forms.RadioButton();
            this.chkLLSKey = new System.Windows.Forms.RadioButton();
            this.txtHLSKeyUS = new System.Windows.Forms.TextBox();
            this.btnReadMeterPassword = new System.Windows.Forms.Button();
            this.txtLLSKey = new System.Windows.Forms.TextBox();
            this.btnWriteMeterPassword = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.grpPwd.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpPwd
            // 
            this.grpPwd.Controls.Add(this.lblMasterKey);
            this.grpPwd.Controls.Add(this.txtMasterKey);
            this.grpPwd.Controls.Add(this.chkSecurityKey);
            this.grpPwd.Controls.Add(this.txtSecurityKey);
            this.grpPwd.Controls.Add(this.chkHLSKeyFU);
            this.grpPwd.Controls.Add(this.txtHLSKeyFU);
            this.grpPwd.Controls.Add(this.btnClose);
            this.grpPwd.Controls.Add(this.chkHLSKeyUS);
            this.grpPwd.Controls.Add(this.chkLLSKey);
            this.grpPwd.Controls.Add(this.txtHLSKeyUS);
            this.grpPwd.Controls.Add(this.btnReadMeterPassword);
            this.grpPwd.Controls.Add(this.txtLLSKey);
            this.grpPwd.Controls.Add(this.btnWriteMeterPassword);
            this.grpPwd.Location = new System.Drawing.Point(8, 8);
            this.grpPwd.Name = "grpPwd";
            this.grpPwd.Size = new System.Drawing.Size(492, 226);
            this.grpPwd.TabIndex = 2;
            this.grpPwd.TabStop = false;
            this.grpPwd.Text = "Change Meter Password";
            // 
            // lblMasterKey
            // 
            this.lblMasterKey.AutoSize = true;
            this.lblMasterKey.Location = new System.Drawing.Point(36, 155);
            this.lblMasterKey.Name = "lblMasterKey";
            this.lblMasterKey.Size = new System.Drawing.Size(105, 13);
            this.lblMasterKey.TabIndex = 30;
            this.lblMasterKey.Text = "Master Key (16 Byte)";
            // 
            // txtMasterKey
            // 
            this.txtMasterKey.Location = new System.Drawing.Point(176, 152);
            this.txtMasterKey.MaxLength = 32;
            this.txtMasterKey.Name = "txtMasterKey";
            this.txtMasterKey.Size = new System.Drawing.Size(240, 20);
            this.txtMasterKey.TabIndex = 29;
            this.txtMasterKey.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMasterKey_KeyPress);
            // 
            // chkSecurityKey
            // 
            this.chkSecurityKey.AutoSize = true;
            this.chkSecurityKey.Location = new System.Drawing.Point(19, 127);
            this.chkSecurityKey.Name = "chkSecurityKey";
            this.chkSecurityKey.Size = new System.Drawing.Size(148, 17);
            this.chkSecurityKey.TabIndex = 28;
            this.chkSecurityKey.TabStop = true;
            this.chkSecurityKey.Text = "Security Setup Global Key";
            this.chkSecurityKey.UseVisualStyleBackColor = true;
            this.chkSecurityKey.CheckedChanged += new System.EventHandler(this.chkSecurityKey_CheckedChanged);
            // 
            // txtSecurityKey
            // 
            this.txtSecurityKey.Location = new System.Drawing.Point(176, 126);
            this.txtSecurityKey.MaxLength = 32;
            this.txtSecurityKey.Name = "txtSecurityKey";
            this.txtSecurityKey.Size = new System.Drawing.Size(240, 20);
            this.txtSecurityKey.TabIndex = 27;
            this.txtSecurityKey.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSecurityKey_KeyPress);
            // 
            // chkHLSKeyFU
            // 
            this.chkHLSKeyFU.AutoSize = true;
            this.chkHLSKeyFU.Location = new System.Drawing.Point(19, 101);
            this.chkHLSKeyFU.Name = "chkHLSKeyFU";
            this.chkHLSKeyFU.Size = new System.Drawing.Size(150, 17);
            this.chkHLSKeyFU.TabIndex = 26;
            this.chkHLSKeyFU.TabStop = true;
            this.chkHLSKeyFU.Text = "Meter HLS Key - FU Mode";
            this.chkHLSKeyFU.UseVisualStyleBackColor = true;
            // 
            // txtHLSKeyFU
            // 
            this.txtHLSKeyFU.Location = new System.Drawing.Point(176, 100);
            this.txtHLSKeyFU.MaxLength = 32;
            this.txtHLSKeyFU.Name = "txtHLSKeyFU";
            this.txtHLSKeyFU.Size = new System.Drawing.Size(240, 20);
            this.txtHLSKeyFU.TabIndex = 25;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(341, 185);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 35);
            this.btnClose.TabIndex = 24;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // chkHLSKeyUS
            // 
            this.chkHLSKeyUS.AutoSize = true;
            this.chkHLSKeyUS.Location = new System.Drawing.Point(19, 75);
            this.chkHLSKeyUS.Name = "chkHLSKeyUS";
            this.chkHLSKeyUS.Size = new System.Drawing.Size(151, 17);
            this.chkHLSKeyUS.TabIndex = 23;
            this.chkHLSKeyUS.TabStop = true;
            this.chkHLSKeyUS.Text = "Meter HLS Key - US Mode";
            this.chkHLSKeyUS.UseVisualStyleBackColor = true;
            this.chkHLSKeyUS.CheckedChanged += new System.EventHandler(this.chkHLSKey_CheckedChanged);
            // 
            // chkLLSKey
            // 
            this.chkLLSKey.AutoSize = true;
            this.chkLLSKey.Location = new System.Drawing.Point(19, 46);
            this.chkLLSKey.Name = "chkLLSKey";
            this.chkLLSKey.Size = new System.Drawing.Size(95, 17);
            this.chkLLSKey.TabIndex = 22;
            this.chkLLSKey.TabStop = true;
            this.chkLLSKey.Text = "Meter LLS Key";
            this.chkLLSKey.UseVisualStyleBackColor = true;
            this.chkLLSKey.CheckedChanged += new System.EventHandler(this.chkLLSKey_CheckedChanged);
            // 
            // txtHLSKeyUS
            // 
            this.txtHLSKeyUS.Location = new System.Drawing.Point(176, 74);
            this.txtHLSKeyUS.MaxLength = 32;
            this.txtHLSKeyUS.Name = "txtHLSKeyUS";
            this.txtHLSKeyUS.Size = new System.Drawing.Size(240, 20);
            this.txtHLSKeyUS.TabIndex = 15;
            this.txtHLSKeyUS.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtpwdHLSMode_KeyPress);
            // 
            // btnReadMeterPassword
            // 
            this.btnReadMeterPassword.Location = new System.Drawing.Point(179, 185);
            this.btnReadMeterPassword.Name = "btnReadMeterPassword";
            this.btnReadMeterPassword.Size = new System.Drawing.Size(75, 35);
            this.btnReadMeterPassword.TabIndex = 10;
            this.btnReadMeterPassword.Text = "Read";
            this.btnReadMeterPassword.UseVisualStyleBackColor = true;
            this.btnReadMeterPassword.Click += new System.EventHandler(this.btnReadMeterPassword_Click);
            // 
            // txtLLSKey
            // 
            this.txtLLSKey.AcceptsReturn = true;
            this.txtLLSKey.Location = new System.Drawing.Point(176, 45);
            this.txtLLSKey.MaxLength = 16;
            this.txtLLSKey.Name = "txtLLSKey";
            this.txtLLSKey.Size = new System.Drawing.Size(240, 20);
            this.txtLLSKey.TabIndex = 9;
            this.txtLLSKey.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtpwdUSMode_KeyPress);
            // 
            // btnWriteMeterPassword
            // 
            this.btnWriteMeterPassword.Location = new System.Drawing.Point(260, 185);
            this.btnWriteMeterPassword.Name = "btnWriteMeterPassword";
            this.btnWriteMeterPassword.Size = new System.Drawing.Size(75, 35);
            this.btnWriteMeterPassword.TabIndex = 6;
            this.btnWriteMeterPassword.Text = "Write";
            this.btnWriteMeterPassword.UseVisualStyleBackColor = true;
            this.btnWriteMeterPassword.Click += new System.EventHandler(this.btnWriteMeterPassword_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(24, 237);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 13);
            this.label1.TabIndex = 31;
            this.label1.Text = "*Inputs must be in Hex (xx).";
            // 
            // frmMeterPassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(512, 254);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.grpPwd);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMeterPassword";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Meter Password";
            this.Load += new System.EventHandler(this.frmMeterPassword_Load);
            this.grpPwd.ResumeLayout(false);
            this.grpPwd.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpPwd;
        private System.Windows.Forms.Button btnReadMeterPassword;
        private System.Windows.Forms.TextBox txtLLSKey;
        private System.Windows.Forms.Button btnWriteMeterPassword;
        private System.Windows.Forms.TextBox txtHLSKeyUS;
        private System.Windows.Forms.RadioButton chkHLSKeyUS;
        private System.Windows.Forms.RadioButton chkLLSKey;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.RadioButton chkSecurityKey;
        private System.Windows.Forms.TextBox txtSecurityKey;
        private System.Windows.Forms.RadioButton chkHLSKeyFU;
        private System.Windows.Forms.TextBox txtHLSKeyFU;
        private System.Windows.Forms.Label lblMasterKey;
        private System.Windows.Forms.TextBox txtMasterKey;
        private System.Windows.Forms.Label label1;
    }
}