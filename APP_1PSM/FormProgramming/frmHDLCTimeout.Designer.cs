namespace App_1Phase
{
    partial class frmHDLCTimeout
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
            this.grphdlcTimeout = new System.Windows.Forms.GroupBox();
            this.chkInactivityTimeout = new System.Windows.Forms.CheckBox();
            this.chkInterFrametimeout = new System.Windows.Forms.CheckBox();
            this.txtInactivityTimeout = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtInterFrameTimeout = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnReadHDLC = new System.Windows.Forms.Button();
            this.btnWriteHDLC = new System.Windows.Forms.Button();
            this.grpPwd = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.chkHLSKey = new System.Windows.Forms.CheckBox();
            this.chkLLSKey = new System.Windows.Forms.CheckBox();
            this.txtHLSKey = new System.Windows.Forms.TextBox();
            this.txtLLSKey = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.grphdlcTimeout.SuspendLayout();
            this.grpPwd.SuspendLayout();
            this.SuspendLayout();
            // 
            // grphdlcTimeout
            // 
            this.grphdlcTimeout.Controls.Add(this.label4);
            this.grphdlcTimeout.Controls.Add(this.label3);
            this.grphdlcTimeout.Controls.Add(this.chkInactivityTimeout);
            this.grphdlcTimeout.Controls.Add(this.chkInterFrametimeout);
            this.grphdlcTimeout.Controls.Add(this.txtInactivityTimeout);
            this.grphdlcTimeout.Controls.Add(this.label10);
            this.grphdlcTimeout.Controls.Add(this.label9);
            this.grphdlcTimeout.Controls.Add(this.txtInterFrameTimeout);
            this.grphdlcTimeout.Location = new System.Drawing.Point(12, 12);
            this.grphdlcTimeout.Name = "grphdlcTimeout";
            this.grphdlcTimeout.Size = new System.Drawing.Size(386, 103);
            this.grphdlcTimeout.TabIndex = 3;
            this.grphdlcTimeout.TabStop = false;
            this.grphdlcTimeout.Text = "HDLC Timeout";
            // 
            // chkInactivityTimeout
            // 
            this.chkInactivityTimeout.AutoSize = true;
            this.chkInactivityTimeout.Location = new System.Drawing.Point(22, 53);
            this.chkInactivityTimeout.Name = "chkInactivityTimeout";
            this.chkInactivityTimeout.Size = new System.Drawing.Size(140, 17);
            this.chkInactivityTimeout.TabIndex = 24;
            this.chkInactivityTimeout.Text = "Inactivity Timeout (Sec.)";
            this.chkInactivityTimeout.UseVisualStyleBackColor = true;
            // 
            // chkInterFrametimeout
            // 
            this.chkInterFrametimeout.AutoSize = true;
            this.chkInterFrametimeout.Location = new System.Drawing.Point(22, 27);
            this.chkInterFrametimeout.Name = "chkInterFrametimeout";
            this.chkInterFrametimeout.Size = new System.Drawing.Size(145, 17);
            this.chkInterFrametimeout.TabIndex = 23;
            this.chkInterFrametimeout.Text = "Inter Frame Timeout (ms.)";
            this.chkInterFrametimeout.UseVisualStyleBackColor = true;
            // 
            // txtInactivityTimeout
            // 
            this.txtInactivityTimeout.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtInactivityTimeout.Location = new System.Drawing.Point(168, 56);
            this.txtInactivityTimeout.MaxLength = 2;
            this.txtInactivityTimeout.Name = "txtInactivityTimeout";
            this.txtInactivityTimeout.Size = new System.Drawing.Size(108, 20);
            this.txtInactivityTimeout.TabIndex = 19;
            this.txtInactivityTimeout.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtInactivityTimeout_KeyPress);
            // 
            // label10
            // 
            this.label10.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(282, 59);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(84, 13);
            this.label10.TabIndex = 17;
            this.label10.Text = "(Range 10 - 60 )";
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // label9
            // 
            this.label9.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(282, 30);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(90, 13);
            this.label9.TabIndex = 14;
            this.label9.Text = "(Range 50 - 900 )";
            // 
            // txtInterFrameTimeout
            // 
            this.txtInterFrameTimeout.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtInterFrameTimeout.Location = new System.Drawing.Point(168, 27);
            this.txtInterFrameTimeout.MaxLength = 3;
            this.txtInterFrameTimeout.Name = "txtInterFrameTimeout";
            this.txtInterFrameTimeout.Size = new System.Drawing.Size(108, 20);
            this.txtInterFrameTimeout.TabIndex = 18;
            this.txtInterFrameTimeout.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtInterFrameTimeout_KeyPress);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(252, 207);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 37);
            this.btnClose.TabIndex = 22;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnReadHDLC
            // 
            this.btnReadHDLC.Location = new System.Drawing.Point(90, 207);
            this.btnReadHDLC.Name = "btnReadHDLC";
            this.btnReadHDLC.Size = new System.Drawing.Size(75, 37);
            this.btnReadHDLC.TabIndex = 21;
            this.btnReadHDLC.Text = "Read";
            this.btnReadHDLC.UseVisualStyleBackColor = true;
            this.btnReadHDLC.Click += new System.EventHandler(this.btnReadHDLC_Click);
            // 
            // btnWriteHDLC
            // 
            this.btnWriteHDLC.Location = new System.Drawing.Point(171, 207);
            this.btnWriteHDLC.Name = "btnWriteHDLC";
            this.btnWriteHDLC.Size = new System.Drawing.Size(75, 37);
            this.btnWriteHDLC.TabIndex = 20;
            this.btnWriteHDLC.Text = "Write";
            this.btnWriteHDLC.UseVisualStyleBackColor = true;
            this.btnWriteHDLC.Click += new System.EventHandler(this.btnWriteHDLC_Click);
            // 
            // grpPwd
            // 
            this.grpPwd.Controls.Add(this.label1);
            this.grpPwd.Controls.Add(this.chkHLSKey);
            this.grpPwd.Controls.Add(this.chkLLSKey);
            this.grpPwd.Controls.Add(this.txtHLSKey);
            this.grpPwd.Controls.Add(this.txtLLSKey);
            this.grpPwd.Location = new System.Drawing.Point(12, 121);
            this.grpPwd.Name = "grpPwd";
            this.grpPwd.Size = new System.Drawing.Size(386, 79);
            this.grpPwd.TabIndex = 23;
            this.grpPwd.TabStop = false;
            this.grpPwd.Text = "Meter Password";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(6, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(16, 20);
            this.label1.TabIndex = 24;
            this.label1.Text = "*";
            // 
            // chkHLSKey
            // 
            this.chkHLSKey.AutoSize = true;
            this.chkHLSKey.Location = new System.Drawing.Point(22, 43);
            this.chkHLSKey.Name = "chkHLSKey";
            this.chkHLSKey.Size = new System.Drawing.Size(143, 17);
            this.chkHLSKey.TabIndex = 25;
            this.chkHLSKey.Text = "Meter HLS Key (16 Digit)";
            this.chkHLSKey.UseVisualStyleBackColor = true;
            // 
            // chkLLSKey
            // 
            this.chkLLSKey.AutoSize = true;
            this.chkLLSKey.Location = new System.Drawing.Point(22, 19);
            this.chkLLSKey.Name = "chkLLSKey";
            this.chkLLSKey.Size = new System.Drawing.Size(135, 17);
            this.chkLLSKey.TabIndex = 24;
            this.chkLLSKey.Text = "Meter LLS Key (8 Digit)";
            this.chkLLSKey.UseVisualStyleBackColor = true;
            // 
            // txtHLSKey
            // 
            this.txtHLSKey.Location = new System.Drawing.Point(168, 45);
            this.txtHLSKey.MaxLength = 16;
            this.txtHLSKey.Name = "txtHLSKey";
            this.txtHLSKey.Size = new System.Drawing.Size(137, 20);
            this.txtHLSKey.TabIndex = 15;
            this.txtHLSKey.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtHLSKey_KeyPress);
            // 
            // txtLLSKey
            // 
            this.txtLLSKey.AcceptsReturn = true;
            this.txtLLSKey.Location = new System.Drawing.Point(168, 16);
            this.txtLLSKey.MaxLength = 8;
            this.txtLLSKey.Name = "txtLLSKey";
            this.txtLLSKey.Size = new System.Drawing.Size(137, 20);
            this.txtLLSKey.TabIndex = 9;
            this.txtLLSKey.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtLLSKey_KeyPress);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(9, 218);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 13);
            this.label2.TabIndex = 25;
            this.label2.Text = "* For Write only.";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Green;
            this.label3.Location = new System.Drawing.Point(6, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(16, 20);
            this.label3.TabIndex = 26;
            this.label3.Text = "*";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Green;
            this.label4.Location = new System.Drawing.Point(8, 81);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(325, 13);
            this.label4.TabIndex = 27;
            this.label4.Text = "* Inter Frame Timeout > 100 only for GPRS/GSM compatible meters";
            // 
            // frmHDLCTimeout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(411, 256);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.grpPwd);
            this.Controls.Add(this.grphdlcTimeout);
            this.Controls.Add(this.btnReadHDLC);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnWriteHDLC);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmHDLCTimeout";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HDLC Settings";
            this.grphdlcTimeout.ResumeLayout(false);
            this.grphdlcTimeout.PerformLayout();
            this.grpPwd.ResumeLayout(false);
            this.grpPwd.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grphdlcTimeout;
        private System.Windows.Forms.TextBox txtInactivityTimeout;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtInterFrameTimeout;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnReadHDLC;
        private System.Windows.Forms.Button btnWriteHDLC;
        private System.Windows.Forms.CheckBox chkInactivityTimeout;
        private System.Windows.Forms.CheckBox chkInterFrametimeout;
        private System.Windows.Forms.GroupBox grpPwd;
        private System.Windows.Forms.TextBox txtHLSKey;
        private System.Windows.Forms.TextBox txtLLSKey;
        private System.Windows.Forms.CheckBox chkHLSKey;
        private System.Windows.Forms.CheckBox chkLLSKey;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
    }
}