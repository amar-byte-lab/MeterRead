namespace App_1Phase.FormInitialisation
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
            this.label6 = new System.Windows.Forms.Label();
            this.lblValidateKey = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtFWUploadKey = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.fwtxtbox1 = new System.Windows.Forms.TextBox();
            this.fwtxtbox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.chkEnablebootloader = new System.Windows.Forms.CheckBox();
            this.btnstop = new System.Windows.Forms.Button();
            this.btnstart = new System.Windows.Forms.Button();
            this.txtsize = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtfilepath = new System.Windows.Forms.TextBox();
            this.btnselection = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panelBootLoader.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBootLoader
            // 
            this.panelBootLoader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelBootLoader.Controls.Add(this.label6);
            this.panelBootLoader.Controls.Add(this.lblValidateKey);
            this.panelBootLoader.Controls.Add(this.label5);
            this.panelBootLoader.Controls.Add(this.txtFWUploadKey);
            this.panelBootLoader.Controls.Add(this.label4);
            this.panelBootLoader.Controls.Add(this.fwtxtbox1);
            this.panelBootLoader.Controls.Add(this.fwtxtbox);
            this.panelBootLoader.Controls.Add(this.label3);
            this.panelBootLoader.Controls.Add(this.chkEnablebootloader);
            this.panelBootLoader.Controls.Add(this.btnstop);
            this.panelBootLoader.Controls.Add(this.btnstart);
            this.panelBootLoader.Controls.Add(this.txtsize);
            this.panelBootLoader.Controls.Add(this.label2);
            this.panelBootLoader.Controls.Add(this.txtfilepath);
            this.panelBootLoader.Controls.Add(this.btnselection);
            this.panelBootLoader.Controls.Add(this.label1);
            this.panelBootLoader.Location = new System.Drawing.Point(7, 6);
            this.panelBootLoader.Name = "panelBootLoader";
            this.panelBootLoader.Size = new System.Drawing.Size(681, 201);
            this.panelBootLoader.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.DarkRed;
            this.label6.Location = new System.Drawing.Point(444, 93);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(154, 26);
            this.label6.TabIndex = 16;
            this.label6.Text = "Note: Should be Unchecked if \r\nMeter is already in Boot Mode.";
            // 
            // lblValidateKey
            // 
            this.lblValidateKey.Image = global::App_1Phase.Properties.Resources.Tick_View;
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
            this.txtFWUploadKey.TextChanged += new System.EventHandler(this.txtFWUploadKey_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 179);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 13);
            this.label4.TabIndex = 12;
            this.label4.Text = "label4";
            this.label4.Visible = false;
            // 
            // fwtxtbox1
            // 
            this.fwtxtbox1.Location = new System.Drawing.Point(53, 176);
            this.fwtxtbox1.Name = "fwtxtbox1";
            this.fwtxtbox1.Size = new System.Drawing.Size(91, 20);
            this.fwtxtbox1.TabIndex = 11;
            this.fwtxtbox1.Visible = false;
            // 
            // fwtxtbox
            // 
            this.fwtxtbox.Location = new System.Drawing.Point(74, 147);
            this.fwtxtbox.MaxLength = 7;
            this.fwtxtbox.Name = "fwtxtbox";
            this.fwtxtbox.Size = new System.Drawing.Size(80, 20);
            this.fwtxtbox.TabIndex = 10;
            this.fwtxtbox.Text = "0000000";
            this.fwtxtbox.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(4, 150);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "Enter FW Ver:";
            this.label3.Visible = false;
            // 
            // chkEnablebootloader
            // 
            this.chkEnablebootloader.AutoSize = true;
            this.chkEnablebootloader.Checked = true;
            this.chkEnablebootloader.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkEnablebootloader.Location = new System.Drawing.Point(326, 92);
            this.chkEnablebootloader.Name = "chkEnablebootloader";
            this.chkEnablebootloader.Size = new System.Drawing.Size(112, 17);
            this.chkEnablebootloader.TabIndex = 8;
            this.chkEnablebootloader.Text = "Enable bootloader";
            this.chkEnablebootloader.UseVisualStyleBackColor = true;
            // 
            // btnstop
            // 
            this.btnstop.Location = new System.Drawing.Point(338, 136);
            this.btnstop.Name = "btnstop";
            this.btnstop.Size = new System.Drawing.Size(80, 40);
            this.btnstop.TabIndex = 7;
            this.btnstop.Text = "Close";
            this.btnstop.UseVisualStyleBackColor = true;
            this.btnstop.Click += new System.EventHandler(this.btnstop_Click);
            // 
            // btnstart
            // 
            this.btnstart.Location = new System.Drawing.Point(243, 136);
            this.btnstart.Name = "btnstart";
            this.btnstart.Size = new System.Drawing.Size(80, 40);
            this.btnstart.TabIndex = 5;
            this.btnstart.Text = "Start";
            this.btnstart.UseVisualStyleBackColor = true;
            this.btnstart.Click += new System.EventHandler(this.btnstart_Click);
            // 
            // txtsize
            // 
            this.txtsize.Enabled = false;
            this.txtsize.Location = new System.Drawing.Point(262, 90);
            this.txtsize.Name = "txtsize";
            this.txtsize.ReadOnly = true;
            this.txtsize.Size = new System.Drawing.Size(58, 20);
            this.txtsize.TabIndex = 4;
            this.txtsize.Text = "1024";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(189, 93);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Packet Size:";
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
            // frmBootLoaded
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 215);
            this.Controls.Add(this.panelBootLoader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBootLoaded";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Boot Loaded";
            this.Load += new System.EventHandler(this.frmbootfiletransfer_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmbootfiletransfer_FormClosing);
            this.panelBootLoader.ResumeLayout(false);
            this.panelBootLoader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelBootLoader;
        private System.Windows.Forms.TextBox txtfilepath;
        private System.Windows.Forms.Button btnselection;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtsize;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnstart;
        private System.Windows.Forms.Button btnstop;
        private System.Windows.Forms.CheckBox chkEnablebootloader;
        private System.Windows.Forms.TextBox fwtxtbox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox fwtxtbox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtFWUploadKey;
        private System.Windows.Forms.Label lblValidateKey;
        private System.Windows.Forms.Label label6;
    }
}