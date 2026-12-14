namespace APP_1PhaseNonDLMS
{
    partial class frmFraudStrcture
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
            this.btnRead = new System.Windows.Forms.Button();
            this.btncancel = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.stslblmsg = new System.Windows.Forms.ToolStripStatusLabel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtResetcnt = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtDCmagnetcnt = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtcasetamper = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtNDcnt = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtsinglewiercnt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtrevcnt = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtearthcnt = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtmgtcnt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chknewcasetamper = new System.Windows.Forms.CheckBox();
            this.chkcasetamper = new System.Windows.Forms.CheckBox();
            this.chkrestoreND = new System.Windows.Forms.CheckBox();
            this.chknewND = new System.Windows.Forms.CheckBox();
            this.chkND = new System.Windows.Forms.CheckBox();
            this.chkrestoresingle = new System.Windows.Forms.CheckBox();
            this.chknewsingle = new System.Windows.Forms.CheckBox();
            this.chksingle = new System.Windows.Forms.CheckBox();
            this.chkrestorereverse = new System.Windows.Forms.CheckBox();
            this.chknewreverse = new System.Windows.Forms.CheckBox();
            this.chkreverse = new System.Windows.Forms.CheckBox();
            this.chkrestoreearth = new System.Windows.Forms.CheckBox();
            this.chknewearth = new System.Windows.Forms.CheckBox();
            this.chkearth = new System.Windows.Forms.CheckBox();
            this.chkrestoremgt = new System.Windows.Forms.CheckBox();
            this.chknewmgt = new System.Windows.Forms.CheckBox();
            this.chkmagnet = new System.Windows.Forms.CheckBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.rtcbattery_cb = new System.Windows.Forms.CheckBox();
            this.mainbattery_cb = new System.Windows.Forms.CheckBox();
            this.statusStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnRead
            // 
            this.btnRead.Location = new System.Drawing.Point(294, 408);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(57, 32);
            this.btnRead.TabIndex = 1;
            this.btnRead.Text = "Read";
            this.btnRead.UseVisualStyleBackColor = true;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // btncancel
            // 
            this.btncancel.Location = new System.Drawing.Point(361, 408);
            this.btncancel.Name = "btncancel";
            this.btncancel.Size = new System.Drawing.Size(57, 32);
            this.btncancel.TabIndex = 2;
            this.btncancel.Text = "Cancel";
            this.btncancel.UseVisualStyleBackColor = true;
            this.btncancel.Click += new System.EventHandler(this.btncancel_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stslblmsg});
            this.statusStrip1.Location = new System.Drawing.Point(0, 453);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(430, 22);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // stslblmsg
            // 
            this.stslblmsg.BackColor = System.Drawing.SystemColors.Control;
            this.stslblmsg.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.stslblmsg.ForeColor = System.Drawing.Color.Green;
            this.stslblmsg.Name = "stslblmsg";
            this.stslblmsg.Size = new System.Drawing.Size(130, 17);
            this.stslblmsg.Text = "toolStripStatusLabel1";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Location = new System.Drawing.Point(12, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(407, 373);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtResetcnt);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.txtDCmagnetcnt);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.txtcasetamper);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.txtNDcnt);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.txtsinglewiercnt);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.txtrevcnt);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.txtearthcnt);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.txtmgtcnt);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Location = new System.Drawing.Point(6, 249);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(395, 117);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Counters";
            // 
            // txtResetcnt
            // 
            this.txtResetcnt.Location = new System.Drawing.Point(319, 91);
            this.txtResetcnt.Name = "txtResetcnt";
            this.txtResetcnt.ReadOnly = true;
            this.txtResetcnt.Size = new System.Drawing.Size(57, 20);
            this.txtResetcnt.TabIndex = 15;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(224, 94);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(66, 13);
            this.label5.TabIndex = 14;
            this.label5.Text = "Reset Count";
            // 
            // txtDCmagnetcnt
            // 
            this.txtDCmagnetcnt.Location = new System.Drawing.Point(319, 65);
            this.txtDCmagnetcnt.Name = "txtDCmagnetcnt";
            this.txtDCmagnetcnt.ReadOnly = true;
            this.txtDCmagnetcnt.Size = new System.Drawing.Size(57, 20);
            this.txtDCmagnetcnt.TabIndex = 13;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(224, 68);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(72, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "D C Magnetic";
            // 
            // txtcasetamper
            // 
            this.txtcasetamper.Location = new System.Drawing.Point(319, 39);
            this.txtcasetamper.Name = "txtcasetamper";
            this.txtcasetamper.ReadOnly = true;
            this.txtcasetamper.Size = new System.Drawing.Size(57, 20);
            this.txtcasetamper.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(224, 42);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 13);
            this.label7.TabIndex = 10;
            this.label7.Text = "Case Tamper";
            // 
            // txtNDcnt
            // 
            this.txtNDcnt.Location = new System.Drawing.Point(319, 13);
            this.txtNDcnt.Name = "txtNDcnt";
            this.txtNDcnt.ReadOnly = true;
            this.txtNDcnt.Size = new System.Drawing.Size(57, 20);
            this.txtNDcnt.TabIndex = 9;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(224, 16);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(77, 13);
            this.label8.TabIndex = 8;
            this.label8.Text = "Neutral Disturb";
            // 
            // txtsinglewiercnt
            // 
            this.txtsinglewiercnt.Location = new System.Drawing.Point(132, 91);
            this.txtsinglewiercnt.Name = "txtsinglewiercnt";
            this.txtsinglewiercnt.ReadOnly = true;
            this.txtsinglewiercnt.Size = new System.Drawing.Size(62, 20);
            this.txtsinglewiercnt.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(27, 94);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Single Wire Count";
            // 
            // txtrevcnt
            // 
            this.txtrevcnt.Location = new System.Drawing.Point(132, 65);
            this.txtrevcnt.Name = "txtrevcnt";
            this.txtrevcnt.ReadOnly = true;
            this.txtrevcnt.Size = new System.Drawing.Size(62, 20);
            this.txtrevcnt.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(27, 68);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Reverse Count";
            // 
            // txtearthcnt
            // 
            this.txtearthcnt.Location = new System.Drawing.Point(132, 39);
            this.txtearthcnt.Name = "txtearthcnt";
            this.txtearthcnt.ReadOnly = true;
            this.txtearthcnt.Size = new System.Drawing.Size(62, 20);
            this.txtearthcnt.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Earth Count";
            // 
            // txtmgtcnt
            // 
            this.txtmgtcnt.Location = new System.Drawing.Point(132, 16);
            this.txtmgtcnt.Name = "txtmgtcnt";
            this.txtmgtcnt.ReadOnly = true;
            this.txtmgtcnt.Size = new System.Drawing.Size(62, 20);
            this.txtmgtcnt.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Magnetic Count";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chknewcasetamper);
            this.groupBox2.Controls.Add(this.chkcasetamper);
            this.groupBox2.Controls.Add(this.chkrestoreND);
            this.groupBox2.Controls.Add(this.chknewND);
            this.groupBox2.Controls.Add(this.chkND);
            this.groupBox2.Controls.Add(this.chkrestoresingle);
            this.groupBox2.Controls.Add(this.chknewsingle);
            this.groupBox2.Controls.Add(this.chksingle);
            this.groupBox2.Controls.Add(this.chkrestorereverse);
            this.groupBox2.Controls.Add(this.chknewreverse);
            this.groupBox2.Controls.Add(this.chkreverse);
            this.groupBox2.Controls.Add(this.chkrestoreearth);
            this.groupBox2.Controls.Add(this.chknewearth);
            this.groupBox2.Controls.Add(this.chkearth);
            this.groupBox2.Controls.Add(this.chkrestoremgt);
            this.groupBox2.Controls.Add(this.chknewmgt);
            this.groupBox2.Controls.Add(this.chkmagnet);
            this.groupBox2.Location = new System.Drawing.Point(6, 10);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(395, 233);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            // 
            // chknewcasetamper
            // 
            this.chknewcasetamper.AutoSize = true;
            this.chknewcasetamper.Location = new System.Drawing.Point(228, 181);
            this.chknewcasetamper.Name = "chknewcasetamper";
            this.chknewcasetamper.Size = new System.Drawing.Size(114, 17);
            this.chknewcasetamper.TabIndex = 34;
            this.chknewcasetamper.Text = "New Case Tamper";
            this.chknewcasetamper.UseVisualStyleBackColor = true;
            // 
            // chkcasetamper
            // 
            this.chkcasetamper.AutoSize = true;
            this.chkcasetamper.Location = new System.Drawing.Point(228, 158);
            this.chkcasetamper.Name = "chkcasetamper";
            this.chkcasetamper.Size = new System.Drawing.Size(89, 17);
            this.chkcasetamper.TabIndex = 33;
            this.chkcasetamper.Text = "Case Tamper";
            this.chkcasetamper.UseVisualStyleBackColor = true;
            // 
            // chkrestoreND
            // 
            this.chkrestoreND.AutoSize = true;
            this.chkrestoreND.Location = new System.Drawing.Point(228, 135);
            this.chkrestoreND.Name = "chkrestoreND";
            this.chkrestoreND.Size = new System.Drawing.Size(136, 17);
            this.chkrestoreND.TabIndex = 32;
            this.chkrestoreND.Text = "Restore Neutral Disturb";
            this.chkrestoreND.UseVisualStyleBackColor = true;
            // 
            // chknewND
            // 
            this.chknewND.AutoSize = true;
            this.chknewND.Location = new System.Drawing.Point(228, 112);
            this.chknewND.Name = "chknewND";
            this.chknewND.Size = new System.Drawing.Size(121, 17);
            this.chknewND.TabIndex = 31;
            this.chknewND.Text = "New Neutral Disturb";
            this.chknewND.UseVisualStyleBackColor = true;
            // 
            // chkND
            // 
            this.chkND.AutoSize = true;
            this.chkND.Location = new System.Drawing.Point(228, 88);
            this.chkND.Name = "chkND";
            this.chkND.Size = new System.Drawing.Size(96, 17);
            this.chkND.TabIndex = 30;
            this.chkND.Text = "Neutral Disturb";
            this.chkND.UseVisualStyleBackColor = true;
            // 
            // chkrestoresingle
            // 
            this.chkrestoresingle.AutoSize = true;
            this.chkrestoresingle.Location = new System.Drawing.Point(228, 65);
            this.chkrestoresingle.Name = "chkrestoresingle";
            this.chkrestoresingle.Size = new System.Drawing.Size(120, 17);
            this.chkrestoresingle.TabIndex = 29;
            this.chkrestoresingle.Text = "Restore Single Wire";
            this.chkrestoresingle.UseVisualStyleBackColor = true;
            // 
            // chknewsingle
            // 
            this.chknewsingle.AutoSize = true;
            this.chknewsingle.Location = new System.Drawing.Point(228, 42);
            this.chknewsingle.Name = "chknewsingle";
            this.chknewsingle.Size = new System.Drawing.Size(105, 17);
            this.chknewsingle.TabIndex = 28;
            this.chknewsingle.Text = "New Single Wire";
            this.chknewsingle.UseVisualStyleBackColor = true;
            // 
            // chksingle
            // 
            this.chksingle.AutoSize = true;
            this.chksingle.Location = new System.Drawing.Point(228, 19);
            this.chksingle.Name = "chksingle";
            this.chksingle.Size = new System.Drawing.Size(80, 17);
            this.chksingle.TabIndex = 27;
            this.chksingle.Text = "Single Wire";
            this.chksingle.UseVisualStyleBackColor = true;
            // 
            // chkrestorereverse
            // 
            this.chkrestorereverse.AutoSize = true;
            this.chkrestorereverse.Location = new System.Drawing.Point(18, 204);
            this.chkrestorereverse.Name = "chkrestorereverse";
            this.chkrestorereverse.Size = new System.Drawing.Size(106, 17);
            this.chkrestorereverse.TabIndex = 26;
            this.chkrestorereverse.Text = "Restore Reverse";
            this.chkrestorereverse.UseVisualStyleBackColor = true;
            // 
            // chknewreverse
            // 
            this.chknewreverse.AutoSize = true;
            this.chknewreverse.Location = new System.Drawing.Point(18, 181);
            this.chknewreverse.Name = "chknewreverse";
            this.chknewreverse.Size = new System.Drawing.Size(91, 17);
            this.chknewreverse.TabIndex = 25;
            this.chknewreverse.Text = "New Reverse";
            this.chknewreverse.UseVisualStyleBackColor = true;
            // 
            // chkreverse
            // 
            this.chkreverse.AutoSize = true;
            this.chkreverse.Location = new System.Drawing.Point(18, 158);
            this.chkreverse.Name = "chkreverse";
            this.chkreverse.Size = new System.Drawing.Size(66, 17);
            this.chkreverse.TabIndex = 24;
            this.chkreverse.Text = "Reverse";
            this.chkreverse.UseVisualStyleBackColor = true;
            // 
            // chkrestoreearth
            // 
            this.chkrestoreearth.AutoSize = true;
            this.chkrestoreearth.Location = new System.Drawing.Point(18, 135);
            this.chkrestoreearth.Name = "chkrestoreearth";
            this.chkrestoreearth.Size = new System.Drawing.Size(91, 17);
            this.chkrestoreearth.TabIndex = 23;
            this.chkrestoreearth.Text = "Restore Earth";
            this.chkrestoreearth.UseVisualStyleBackColor = true;
            // 
            // chknewearth
            // 
            this.chknewearth.AutoSize = true;
            this.chknewearth.Location = new System.Drawing.Point(18, 112);
            this.chknewearth.Name = "chknewearth";
            this.chknewearth.Size = new System.Drawing.Size(76, 17);
            this.chknewearth.TabIndex = 22;
            this.chknewearth.Text = "New Earth";
            this.chknewearth.UseVisualStyleBackColor = true;
            // 
            // chkearth
            // 
            this.chkearth.AutoSize = true;
            this.chkearth.Location = new System.Drawing.Point(18, 89);
            this.chkearth.Name = "chkearth";
            this.chkearth.Size = new System.Drawing.Size(51, 17);
            this.chkearth.TabIndex = 21;
            this.chkearth.Text = "Earth";
            this.chkearth.UseVisualStyleBackColor = true;
            // 
            // chkrestoremgt
            // 
            this.chkrestoremgt.AutoSize = true;
            this.chkrestoremgt.Location = new System.Drawing.Point(18, 65);
            this.chkrestoremgt.Name = "chkrestoremgt";
            this.chkrestoremgt.Size = new System.Drawing.Size(110, 17);
            this.chkrestoremgt.TabIndex = 20;
            this.chkrestoremgt.Text = "Restore Magnetic";
            this.chkrestoremgt.UseVisualStyleBackColor = true;
            // 
            // chknewmgt
            // 
            this.chknewmgt.AutoSize = true;
            this.chknewmgt.Location = new System.Drawing.Point(18, 42);
            this.chknewmgt.Name = "chknewmgt";
            this.chknewmgt.Size = new System.Drawing.Size(95, 17);
            this.chknewmgt.TabIndex = 19;
            this.chknewmgt.Text = "New Magnetic";
            this.chknewmgt.UseVisualStyleBackColor = true;
            // 
            // chkmagnet
            // 
            this.chkmagnet.AutoSize = true;
            this.chkmagnet.Location = new System.Drawing.Point(18, 19);
            this.chkmagnet.Name = "chkmagnet";
            this.chkmagnet.Size = new System.Drawing.Size(70, 17);
            this.chkmagnet.TabIndex = 18;
            this.chkmagnet.Text = "Magnetic";
            this.chkmagnet.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.mainbattery_cb);
            this.groupBox4.Controls.Add(this.rtcbattery_cb);
            this.groupBox4.Location = new System.Drawing.Point(12, 383);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(270, 57);
            this.groupBox4.TabIndex = 5;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Battery Status";
            // 
            // rtcbattery_cb
            // 
            this.rtcbattery_cb.AutoSize = true;
            this.rtcbattery_cb.Location = new System.Drawing.Point(16, 25);
            this.rtcbattery_cb.Name = "rtcbattery_cb";
            this.rtcbattery_cb.Size = new System.Drawing.Size(103, 17);
            this.rtcbattery_cb.TabIndex = 0;
            this.rtcbattery_cb.Text = "RTC Battery Fail";
            this.rtcbattery_cb.UseVisualStyleBackColor = true;
            // 
            // mainbattery_cb
            // 
            this.mainbattery_cb.AutoSize = true;
            this.mainbattery_cb.Location = new System.Drawing.Point(138, 25);
            this.mainbattery_cb.Name = "mainbattery_cb";
            this.mainbattery_cb.Size = new System.Drawing.Size(109, 17);
            this.mainbattery_cb.TabIndex = 1;
            this.mainbattery_cb.Text = "Mains Battery Fail";
            this.mainbattery_cb.UseVisualStyleBackColor = true;
            // 
            // frmFraudStrcture
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(430, 475);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.btncancel);
            this.Controls.Add(this.btnRead);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmFraudStrcture";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fraud Structure";
            this.Load += new System.EventHandler(this.frmFraudStrcture_Load);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.Button btncancel;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel stslblmsg;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox chknewcasetamper;
        private System.Windows.Forms.CheckBox chkcasetamper;
        private System.Windows.Forms.CheckBox chkrestoreND;
        private System.Windows.Forms.CheckBox chknewND;
        private System.Windows.Forms.CheckBox chkND;
        private System.Windows.Forms.CheckBox chkrestoresingle;
        private System.Windows.Forms.CheckBox chknewsingle;
        private System.Windows.Forms.CheckBox chksingle;
        private System.Windows.Forms.CheckBox chkrestorereverse;
        private System.Windows.Forms.CheckBox chknewreverse;
        private System.Windows.Forms.CheckBox chkreverse;
        private System.Windows.Forms.CheckBox chkrestoreearth;
        private System.Windows.Forms.CheckBox chknewearth;
        private System.Windows.Forms.CheckBox chkearth;
        private System.Windows.Forms.CheckBox chkrestoremgt;
        private System.Windows.Forms.CheckBox chknewmgt;
        private System.Windows.Forms.CheckBox chkmagnet;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtResetcnt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtDCmagnetcnt;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtcasetamper;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtNDcnt;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtsinglewiercnt;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtrevcnt;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtearthcnt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtmgtcnt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.CheckBox mainbattery_cb;
        private System.Windows.Forms.CheckBox rtcbattery_cb;
    }
}