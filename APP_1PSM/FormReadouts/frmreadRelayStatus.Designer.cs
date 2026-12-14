namespace App_1Phase
{
    partial class frmreadRelayStatus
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
            this.grpReadNeutralCurrent = new System.Windows.Forms.GroupBox();
            this.lblRelayStatus = new System.Windows.Forms.Label();
            this.btnNeutralRead = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblOBIS = new System.Windows.Forms.Label();
            this.txtobis = new System.Windows.Forms.TextBox();
            this.txtattr = new System.Windows.Forms.TextBox();
            this.lblattri = new System.Windows.Forms.Label();
            this.txtclassid = new System.Windows.Forms.TextBox();
            this.lblclassid = new System.Windows.Forms.Label();
            this.grpReadNeutralCurrent.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpReadNeutralCurrent
            // 
            this.grpReadNeutralCurrent.Controls.Add(this.lblRelayStatus);
            this.grpReadNeutralCurrent.Location = new System.Drawing.Point(22, 67);
            this.grpReadNeutralCurrent.Name = "grpReadNeutralCurrent";
            this.grpReadNeutralCurrent.Size = new System.Drawing.Size(478, 48);
            this.grpReadNeutralCurrent.TabIndex = 3;
            this.grpReadNeutralCurrent.TabStop = false;
            // 
            // lblRelayStatus
            // 
            this.lblRelayStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblRelayStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRelayStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRelayStatus.ForeColor = System.Drawing.Color.Black;
            this.lblRelayStatus.Location = new System.Drawing.Point(3, 16);
            this.lblRelayStatus.Name = "lblRelayStatus";
            this.lblRelayStatus.Size = new System.Drawing.Size(472, 29);
            this.lblRelayStatus.TabIndex = 10;
            this.lblRelayStatus.Text = "Status: ";
            this.lblRelayStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnNeutralRead
            // 
            this.btnNeutralRead.Location = new System.Drawing.Point(352, 121);
            this.btnNeutralRead.Name = "btnNeutralRead";
            this.btnNeutralRead.Size = new System.Drawing.Size(71, 40);
            this.btnNeutralRead.TabIndex = 1;
            this.btnNeutralRead.Text = "Read";
            this.btnNeutralRead.UseVisualStyleBackColor = true;
            this.btnNeutralRead.Click += new System.EventHandler(this.btnNeutralRead_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(429, 121);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(71, 40);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.txtclassid);
            this.panel1.Controls.Add(this.lblclassid);
            this.panel1.Controls.Add(this.txtattr);
            this.panel1.Controls.Add(this.lblattri);
            this.panel1.Controls.Add(this.txtobis);
            this.panel1.Controls.Add(this.lblOBIS);
            this.panel1.Location = new System.Drawing.Point(22, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(478, 52);
            this.panel1.TabIndex = 5;
            // 
            // lblOBIS
            // 
            this.lblOBIS.AutoSize = true;
            this.lblOBIS.Location = new System.Drawing.Point(9, 15);
            this.lblOBIS.Name = "lblOBIS";
            this.lblOBIS.Size = new System.Drawing.Size(35, 13);
            this.lblOBIS.TabIndex = 0;
            this.lblOBIS.Text = "OBIS:";
            // 
            // txtobis
            // 
            this.txtobis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtobis.Location = new System.Drawing.Point(42, 12);
            this.txtobis.Name = "txtobis";
            this.txtobis.Size = new System.Drawing.Size(147, 20);
            this.txtobis.TabIndex = 1;
            this.txtobis.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtattr
            // 
            this.txtattr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtattr.Location = new System.Drawing.Point(240, 12);
            this.txtattr.Name = "txtattr";
            this.txtattr.Size = new System.Drawing.Size(64, 20);
            this.txtattr.TabIndex = 3;
            this.txtattr.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblattri
            // 
            this.lblattri.AutoSize = true;
            this.lblattri.Location = new System.Drawing.Point(195, 14);
            this.lblattri.Name = "lblattri";
            this.lblattri.Size = new System.Drawing.Size(49, 13);
            this.lblattri.TabIndex = 2;
            this.lblattri.Text = "Attribute:";
            // 
            // txtclassid
            // 
            this.txtclassid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtclassid.Location = new System.Drawing.Point(362, 12);
            this.txtclassid.Name = "txtclassid";
            this.txtclassid.Size = new System.Drawing.Size(103, 20);
            this.txtclassid.TabIndex = 5;
            this.txtclassid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblclassid
            // 
            this.lblclassid.AutoSize = true;
            this.lblclassid.Location = new System.Drawing.Point(310, 15);
            this.lblclassid.Name = "lblclassid";
            this.lblclassid.Size = new System.Drawing.Size(46, 13);
            this.lblclassid.TabIndex = 4;
            this.lblclassid.Text = "ClassID:";
            // 
            // frmreadRelayStatus
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(529, 173);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnNeutralRead);
            this.Controls.Add(this.grpReadNeutralCurrent);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmreadRelayStatus";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Disconnect Control Status";
            this.Load += new System.EventHandler(this.frmReadNeutralCurrent_Load);
            this.grpReadNeutralCurrent.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpReadNeutralCurrent;
        private System.Windows.Forms.Button btnNeutralRead;
        private System.Windows.Forms.Label lblRelayStatus;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtclassid;
        private System.Windows.Forms.Label lblclassid;
        private System.Windows.Forms.TextBox txtattr;
        private System.Windows.Forms.Label lblattri;
        private System.Windows.Forms.TextBox txtobis;
        private System.Windows.Forms.Label lblOBIS;
    }
}