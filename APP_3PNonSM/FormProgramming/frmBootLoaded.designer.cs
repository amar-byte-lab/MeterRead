namespace APP_3Phase_NonSmartMeter
{
    partial class frmBootLoaded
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
            this.panelBootLoader = new System.Windows.Forms.Panel();
            this.chkbslFastUpgrade = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblElapsedTime = new System.Windows.Forms.Label();
            this.chkActivateBSLMode = new System.Windows.Forms.CheckBox();
            this.txtBlockSize = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtBSLPassword = new System.Windows.Forms.TextBox();
            this.lblValidateKey = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtFWUploadKey = new System.Windows.Forms.TextBox();
            this.txtfilepath = new System.Windows.Forms.TextBox();
            this.btnselection = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAbort = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnstart = new System.Windows.Forms.Button();
            this.panelBootLoader.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBootLoader
            // 
            this.panelBootLoader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelBootLoader.Controls.Add(this.chkbslFastUpgrade);
            this.panelBootLoader.Controls.Add(this.label3);
            this.panelBootLoader.Controls.Add(this.lblElapsedTime);
            this.panelBootLoader.Controls.Add(this.chkActivateBSLMode);
            this.panelBootLoader.Controls.Add(this.txtBlockSize);
            this.panelBootLoader.Controls.Add(this.label2);
            this.panelBootLoader.Controls.Add(this.txtBSLPassword);
            this.panelBootLoader.Controls.Add(this.lblValidateKey);
            this.panelBootLoader.Controls.Add(this.label5);
            this.panelBootLoader.Controls.Add(this.txtFWUploadKey);
            this.panelBootLoader.Controls.Add(this.txtfilepath);
            this.panelBootLoader.Controls.Add(this.btnselection);
            this.panelBootLoader.Controls.Add(this.label1);
            this.panelBootLoader.Location = new System.Drawing.Point(7, 6);
            this.panelBootLoader.Name = "panelBootLoader";
            this.panelBootLoader.Size = new System.Drawing.Size(681, 146);
            this.panelBootLoader.TabIndex = 1;
            // 
            // chkbslFastUpgrade
            // 
            this.chkbslFastUpgrade.AutoSize = true;
            this.chkbslFastUpgrade.Enabled = false;
            this.chkbslFastUpgrade.Location = new System.Drawing.Point(262, 126);
            this.chkbslFastUpgrade.Name = "chkbslFastUpgrade";
            this.chkbslFastUpgrade.Size = new System.Drawing.Size(113, 17);
            this.chkbslFastUpgrade.TabIndex = 70;
            this.chkbslFastUpgrade.Text = "BSL Fast Upgrade";
            this.chkbslFastUpgrade.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(4, 114);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(152, 13);
            this.label3.TabIndex = 69;
            this.label3.Text = "BSL Command Size (max. 256)";
            // 
            // lblElapsedTime
            // 
            this.lblElapsedTime.AutoSize = true;
            this.lblElapsedTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblElapsedTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblElapsedTime.Location = new System.Drawing.Point(458, 113);
            this.lblElapsedTime.Name = "lblElapsedTime";
            this.lblElapsedTime.Size = new System.Drawing.Size(159, 13);
            this.lblElapsedTime.TabIndex = 67;
            this.lblElapsedTime.Text = "FW Upload Time: 00:00:00";
            // 
            // chkActivateBSLMode
            // 
            this.chkActivateBSLMode.AutoSize = true;
            this.chkActivateBSLMode.Location = new System.Drawing.Point(262, 109);
            this.chkActivateBSLMode.Name = "chkActivateBSLMode";
            this.chkActivateBSLMode.Size = new System.Drawing.Size(186, 17);
            this.chkActivateBSLMode.TabIndex = 66;
            this.chkActivateBSLMode.Text = "Don\'t Send BSL Initiate Command";
            this.chkActivateBSLMode.UseVisualStyleBackColor = true;
            // 
            // txtBlockSize
            // 
            this.txtBlockSize.Location = new System.Drawing.Point(162, 112);
            this.txtBlockSize.MaxLength = 4;
            this.txtBlockSize.Name = "txtBlockSize";
            this.txtBlockSize.Size = new System.Drawing.Size(63, 20);
            this.txtBlockSize.TabIndex = 68;
            this.txtBlockSize.Text = "256";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(4, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 17;
            this.label2.Text = "Password";
            // 
            // txtBSLPassword
            // 
            this.txtBSLPassword.Location = new System.Drawing.Point(65, 83);
            this.txtBSLPassword.MaxLength = 70;
            this.txtBSLPassword.Name = "txtBSLPassword";
            this.txtBSLPassword.Size = new System.Drawing.Size(552, 20);
            this.txtBSLPassword.TabIndex = 64;
            this.txtBSLPassword.Text = "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF";
            // 
            // lblValidateKey
            // 
            this.lblValidateKey.Image = global::APP_3Phase_NonSmartMeter.Properties.Resources.Tick_View;
            this.lblValidateKey.Location = new System.Drawing.Point(618, 52);
            this.lblValidateKey.Name = "lblValidateKey";
            this.lblValidateKey.Size = new System.Drawing.Size(21, 27);
            this.lblValidateKey.TabIndex = 15;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(4, 60);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(25, 13);
            this.label5.TabIndex = 14;
            this.label5.Text = "Key";
            // 
            // txtFWUploadKey
            // 
            this.txtFWUploadKey.Location = new System.Drawing.Point(65, 57);
            this.txtFWUploadKey.MaxLength = 70;
            this.txtFWUploadKey.Name = "txtFWUploadKey";
            this.txtFWUploadKey.Size = new System.Drawing.Size(552, 20);
            this.txtFWUploadKey.TabIndex = 13;
            // 
            // txtfilepath
            // 
            this.txtfilepath.Location = new System.Drawing.Point(65, 17);
            this.txtfilepath.Multiline = true;
            this.txtfilepath.Name = "txtfilepath";
            this.txtfilepath.ReadOnly = true;
            this.txtfilepath.Size = new System.Drawing.Size(552, 34);
            this.txtfilepath.TabIndex = 2;
            // 
            // btnselection
            // 
            this.btnselection.Location = new System.Drawing.Point(621, 17);
            this.btnselection.Name = "btnselection";
            this.btnselection.Size = new System.Drawing.Size(55, 32);
            this.btnselection.TabIndex = 1;
            this.btnselection.Text = " - - - -";
            this.btnselection.UseVisualStyleBackColor = true;
            this.btnselection.Click += new System.EventHandler(this.btnselection_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Select File";
            // 
            // btnAbort
            // 
            this.btnAbort.Location = new System.Drawing.Point(290, 158);
            this.btnAbort.Name = "btnAbort";
            this.btnAbort.Size = new System.Drawing.Size(80, 40);
            this.btnAbort.TabIndex = 65;
            this.btnAbort.Text = "Abort";
            this.btnAbort.UseVisualStyleBackColor = true;
            this.btnAbort.Click += new System.EventHandler(this.btnAbort_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(376, 158);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 40);
            this.btnClose.TabIndex = 7;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnstop_Click);
            // 
            // btnstart
            // 
            this.btnstart.Location = new System.Drawing.Point(204, 158);
            this.btnstart.Name = "btnstart";
            this.btnstart.Size = new System.Drawing.Size(80, 40);
            this.btnstart.TabIndex = 5;
            this.btnstart.Text = "Start";
            this.btnstart.UseVisualStyleBackColor = true;
            this.btnstart.Click += new System.EventHandler(this.btnstart_Click);
            // 
            // frmBootLoaded
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 215);
            this.Controls.Add(this.btnAbort);
            this.Controls.Add(this.panelBootLoader);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnstart);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBootLoaded";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Boot Loaded";
            this.Load += new System.EventHandler(this.frmbootfiletransfer_Load);
            this.panelBootLoader.ResumeLayout(false);
            this.panelBootLoader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelBootLoader;
        private System.Windows.Forms.TextBox txtfilepath;
        private System.Windows.Forms.Button btnselection;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnstart;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtFWUploadKey;
        private System.Windows.Forms.Label lblValidateKey;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtBSLPassword;
        private System.Windows.Forms.Button btnAbort;
        private System.Windows.Forms.CheckBox chkActivateBSLMode;
        private System.Windows.Forms.Label lblElapsedTime;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtBlockSize;
        private System.Windows.Forms.CheckBox chkbslFastUpgrade;
    }
}