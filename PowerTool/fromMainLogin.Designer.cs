namespace APP_DLMSPT
{
    partial class fromMainLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fromMainLogin));
            this.txtUserPassword = new System.Windows.Forms.TextBox();
            this.txtUserID = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.cmbAppType = new System.Windows.Forms.ComboBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblLink = new System.Windows.Forms.LinkLabel();
            this.PanelLoginControl = new System.Windows.Forms.Panel();
            this.chkRememberMe = new System.Windows.Forms.CheckBox();
            this.picbxlogin = new System.Windows.Forms.PictureBox();
            this.PanelLoginControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picbxlogin)).BeginInit();
            this.SuspendLayout();
            // 
            // txtUserPassword
            // 
            this.txtUserPassword.Location = new System.Drawing.Point(146, 88);
            this.txtUserPassword.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtUserPassword.Name = "txtUserPassword";
            this.txtUserPassword.PasswordChar = '*';
            this.txtUserPassword.Size = new System.Drawing.Size(254, 26);
            this.txtUserPassword.TabIndex = 1;
            this.txtUserPassword.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtUserPassword_KeyPress);
            // 
            // txtUserID
            // 
            this.txtUserID.Location = new System.Drawing.Point(146, 48);
            this.txtUserID.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtUserID.Name = "txtUserID";
            this.txtUserID.Size = new System.Drawing.Size(254, 26);
            this.txtUserID.TabIndex = 0;
            this.txtUserID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtUserID_KeyPress);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.OrangeRed;
            this.btnClose.Location = new System.Drawing.Point(290, 128);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(112, 46);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // cmbAppType
            // 
            this.cmbAppType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAppType.FormattingEnabled = true;
            this.cmbAppType.Items.AddRange(new object[] {
            "SM110-1Phase Smart Meter",
            "SM310-3Phase Smart Meter",
            "E150-1Phase MicroStar-DLMS"});
            this.cmbAppType.Location = new System.Drawing.Point(146, 6);
            this.cmbAppType.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbAppType.Name = "cmbAppType";
            this.cmbAppType.Size = new System.Drawing.Size(254, 28);
            this.cmbAppType.TabIndex = 4;
            this.cmbAppType.SelectedIndexChanged += new System.EventHandler(this.cmbAppType_SelectedIndexChanged);
            this.cmbAppType.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbAppType_KeyPress);
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnLogin.Location = new System.Drawing.Point(168, 128);
            this.btnLogin.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(112, 46);
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 18);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 20);
            this.label1.TabIndex = 15;
            this.label1.Text = "Meter Variant :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 58);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 20);
            this.label2.TabIndex = 16;
            this.label2.Text = "User ID :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 92);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 20);
            this.label3.TabIndex = 17;
            this.label3.Text = "Password :";
            // 
            // lblLink
            // 
            this.lblLink.AutoSize = true;
            this.lblLink.BackColor = System.Drawing.Color.White;
            this.lblLink.ForeColor = System.Drawing.Color.Red;
            this.lblLink.LinkColor = System.Drawing.Color.Red;
            this.lblLink.Location = new System.Drawing.Point(18, 343);
            this.lblLink.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLink.Name = "lblLink";
            this.lblLink.Size = new System.Drawing.Size(80, 20);
            this.lblLink.TabIndex = 19;
            this.lblLink.TabStop = true;
            this.lblLink.Text = "linkLabel1";
            this.lblLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblLink_LinkClicked);
            // 
            // PanelLoginControl
            // 
            this.PanelLoginControl.BackColor = System.Drawing.Color.White;
            this.PanelLoginControl.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("PanelLoginControl.BackgroundImage")));
            this.PanelLoginControl.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.PanelLoginControl.Controls.Add(this.chkRememberMe);
            this.PanelLoginControl.Controls.Add(this.btnLogin);
            this.PanelLoginControl.Controls.Add(this.cmbAppType);
            this.PanelLoginControl.Controls.Add(this.btnClose);
            this.PanelLoginControl.Controls.Add(this.label3);
            this.PanelLoginControl.Controls.Add(this.txtUserID);
            this.PanelLoginControl.Controls.Add(this.label2);
            this.PanelLoginControl.Controls.Add(this.txtUserPassword);
            this.PanelLoginControl.Controls.Add(this.label1);
            this.PanelLoginControl.Location = new System.Drawing.Point(140, 157);
            this.PanelLoginControl.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.PanelLoginControl.Name = "PanelLoginControl";
            this.PanelLoginControl.Size = new System.Drawing.Size(420, 180);
            this.PanelLoginControl.TabIndex = 20;
            // 
            // chkRememberMe
            // 
            this.chkRememberMe.AutoSize = true;
            this.chkRememberMe.BackColor = System.Drawing.Color.Transparent;
            this.chkRememberMe.ForeColor = System.Drawing.Color.Maroon;
            this.chkRememberMe.Location = new System.Drawing.Point(16, 140);
            this.chkRememberMe.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chkRememberMe.Name = "chkRememberMe";
            this.chkRememberMe.Size = new System.Drawing.Size(140, 24);
            this.chkRememberMe.TabIndex = 22;
            this.chkRememberMe.Text = "Remember Me";
            this.chkRememberMe.UseVisualStyleBackColor = false;
            this.chkRememberMe.CheckedChanged += new System.EventHandler(this.chkRememberMe_CheckedChanged);
            // 
            // picbxlogin
            // 
            this.picbxlogin.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.picbxlogin.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.picbxlogin.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picbxlogin.BackgroundImage")));
            this.picbxlogin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.picbxlogin.Image = ((System.Drawing.Image)(resources.GetObject("picbxlogin.Image")));
            this.picbxlogin.Location = new System.Drawing.Point(56, 156);
            this.picbxlogin.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.picbxlogin.Name = "picbxlogin";
            this.picbxlogin.Size = new System.Drawing.Size(88, 181);
            this.picbxlogin.TabIndex = 21;
            this.picbxlogin.TabStop = false;
            // 
            // fromMainLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(570, 372);
            this.Controls.Add(this.picbxlogin);
            this.Controls.Add(this.PanelLoginControl);
            this.Controls.Add(this.lblLink);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "fromMainLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MeterRead Tool";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.fromMainLogin_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.fromMainLogin_FormClosed);
            this.Load += new System.EventHandler(this.fromMainLogin_Load);
            this.PanelLoginControl.ResumeLayout(false);
            this.PanelLoginControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picbxlogin)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtUserPassword;
        private System.Windows.Forms.TextBox txtUserID;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ComboBox cmbAppType;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.LinkLabel lblLink;
        private System.Windows.Forms.Panel PanelLoginControl;
        private System.Windows.Forms.PictureBox picbxlogin;
        private System.Windows.Forms.CheckBox chkRememberMe;
    }
}

