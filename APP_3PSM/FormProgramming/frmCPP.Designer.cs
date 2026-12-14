namespace APP_3Phase.FormProgramming
{
    partial class frmCPP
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCPP));
            this.gpcppduration = new System.Windows.Forms.GroupBox();
            this.btncppdurationwrite = new System.Windows.Forms.Button();
            this.btncppdurationread = new System.Windows.Forms.Button();
            this.btnreadcppsett = new System.Windows.Forms.Button();
            this.btnwritecppsett = new System.Windows.Forms.Button();
            this.txtcppduration = new System.Windows.Forms.TextBox();
            this.txtcppRate = new System.Windows.Forms.TextBox();
            this.chkRate = new System.Windows.Forms.CheckBox();
            this.chkScalarUnit = new System.Windows.Forms.CheckBox();
            this.cmbUnit = new System.Windows.Forms.ComboBox();
            this.cmbScalar = new System.Windows.Forms.ComboBox();
            this.chkstarttime = new System.Windows.Forms.CheckBox();
            this.dtstarttime = new System.Windows.Forms.DateTimePicker();
            this.piccpprate = new System.Windows.Forms.PictureBox();
            this.piccppscaler = new System.Windows.Forms.PictureBox();
            this.gpcppsett = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbdatemin = new System.Windows.Forms.ComboBox();
            this.txthr = new System.Windows.Forms.TextBox();
            this.lbmeterclock = new System.Windows.Forms.Label();
            this.chkmeterclock = new System.Windows.Forms.CheckBox();
            this.cmbstartmin = new System.Windows.Forms.ComboBox();
            this.piccppduration = new System.Windows.Forms.PictureBox();
            this.chkcppduration = new System.Windows.Forms.CheckBox();
            this.picstarttime = new System.Windows.Forms.PictureBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.lblRead = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lblWrite = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.lblClose = new System.Windows.Forms.ToolStripLabel();
            this.gpcppduration.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.piccpprate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.piccppscaler)).BeginInit();
            this.gpcppsett.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.piccppduration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picstarttime)).BeginInit();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gpcppduration
            // 
            this.gpcppduration.Controls.Add(this.btncppdurationwrite);
            this.gpcppduration.Controls.Add(this.btncppdurationread);
            this.gpcppduration.Controls.Add(this.btnreadcppsett);
            this.gpcppduration.Controls.Add(this.btnwritecppsett);
            this.gpcppduration.Location = new System.Drawing.Point(10, 38);
            this.gpcppduration.Name = "gpcppduration";
            this.gpcppduration.Size = new System.Drawing.Size(31, 10);
            this.gpcppduration.TabIndex = 1;
            this.gpcppduration.TabStop = false;
            this.gpcppduration.Text = "CPP Duration ";
            this.gpcppduration.Visible = false;
            // 
            // btncppdurationwrite
            // 
            this.btncppdurationwrite.Location = new System.Drawing.Point(118, -13);
            this.btncppdurationwrite.Name = "btncppdurationwrite";
            this.btncppdurationwrite.Size = new System.Drawing.Size(56, 23);
            this.btncppdurationwrite.TabIndex = 3;
            this.btncppdurationwrite.Text = "Write";
            this.btncppdurationwrite.UseVisualStyleBackColor = true;
            this.btncppdurationwrite.Visible = false;
            this.btncppdurationwrite.Click += new System.EventHandler(this.btncppdurationwrite_Click);
            // 
            // btncppdurationread
            // 
            this.btncppdurationread.Location = new System.Drawing.Point(56, -13);
            this.btncppdurationread.Name = "btncppdurationread";
            this.btncppdurationread.Size = new System.Drawing.Size(56, 23);
            this.btncppdurationread.TabIndex = 2;
            this.btncppdurationread.Text = "Read";
            this.btncppdurationread.UseVisualStyleBackColor = true;
            this.btncppdurationread.Visible = false;
            this.btncppdurationread.Click += new System.EventHandler(this.btncppdurationread_Click);
            // 
            // btnreadcppsett
            // 
            this.btnreadcppsett.Location = new System.Drawing.Point(99, 19);
            this.btnreadcppsett.Name = "btnreadcppsett";
            this.btnreadcppsett.Size = new System.Drawing.Size(56, 23);
            this.btnreadcppsett.TabIndex = 36;
            this.btnreadcppsett.Text = "Read";
            this.btnreadcppsett.UseVisualStyleBackColor = true;
            this.btnreadcppsett.Visible = false;
            this.btnreadcppsett.Click += new System.EventHandler(this.btnreadcppsett_Click);
            // 
            // btnwritecppsett
            // 
            this.btnwritecppsett.Location = new System.Drawing.Point(191, 19);
            this.btnwritecppsett.Name = "btnwritecppsett";
            this.btnwritecppsett.Size = new System.Drawing.Size(56, 23);
            this.btnwritecppsett.TabIndex = 37;
            this.btnwritecppsett.Text = "Write";
            this.btnwritecppsett.UseVisualStyleBackColor = true;
            this.btnwritecppsett.Visible = false;
            this.btnwritecppsett.Click += new System.EventHandler(this.btnwritecppsett_Click);
            // 
            // txtcppduration
            // 
            this.txtcppduration.Location = new System.Drawing.Point(185, 27);
            this.txtcppduration.MaxLength = 2;
            this.txtcppduration.Name = "txtcppduration";
            this.txtcppduration.Size = new System.Drawing.Size(36, 20);
            this.txtcppduration.TabIndex = 1;
            this.txtcppduration.Text = "0";
            this.txtcppduration.TextChanged += new System.EventHandler(this.txtcppduration_TextChanged);
            this.txtcppduration.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtcppduration_KeyPress);
            // 
            // txtcppRate
            // 
            this.txtcppRate.Location = new System.Drawing.Point(170, 134);
            this.txtcppRate.MaxLength = 6;
            this.txtcppRate.Name = "txtcppRate";
            this.txtcppRate.Size = new System.Drawing.Size(108, 20);
            this.txtcppRate.TabIndex = 31;
            this.txtcppRate.Text = "1";
            this.txtcppRate.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtcppRate_KeyPress);
            // 
            // chkRate
            // 
            this.chkRate.AutoSize = true;
            this.chkRate.Location = new System.Drawing.Point(14, 137);
            this.chkRate.Name = "chkRate";
            this.chkRate.Size = new System.Drawing.Size(122, 17);
            this.chkRate.TabIndex = 32;
            this.chkRate.Text = "CPP Rate  (in Paisa)";
            this.chkRate.UseVisualStyleBackColor = true;
            // 
            // chkScalarUnit
            // 
            this.chkScalarUnit.AutoSize = true;
            this.chkScalarUnit.Location = new System.Drawing.Point(14, 168);
            this.chkScalarUnit.Name = "chkScalarUnit";
            this.chkScalarUnit.Size = new System.Drawing.Size(111, 17);
            this.chkScalarUnit.TabIndex = 33;
            this.chkScalarUnit.Text = "CPP Scalar && Unit";
            this.chkScalarUnit.UseVisualStyleBackColor = true;
            // 
            // cmbUnit
            // 
            this.cmbUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple;
            this.cmbUnit.FormattingEnabled = true;
            this.cmbUnit.Items.AddRange(new object[] {
            "INR"});
            this.cmbUnit.Location = new System.Drawing.Point(227, 163);
            this.cmbUnit.Name = "cmbUnit";
            this.cmbUnit.Size = new System.Drawing.Size(51, 21);
            this.cmbUnit.TabIndex = 34;
            // 
            // cmbScalar
            // 
            this.cmbScalar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple;
            this.cmbScalar.FormattingEnabled = true;
            this.cmbScalar.Items.AddRange(new object[] {
            "-1",
            "-2",
            "-3"});
            this.cmbScalar.Location = new System.Drawing.Point(170, 164);
            this.cmbScalar.Name = "cmbScalar";
            this.cmbScalar.Size = new System.Drawing.Size(51, 21);
            this.cmbScalar.TabIndex = 35;
            // 
            // chkstarttime
            // 
            this.chkstarttime.AutoSize = true;
            this.chkstarttime.Location = new System.Drawing.Point(13, 103);
            this.chkstarttime.Name = "chkstarttime";
            this.chkstarttime.Size = new System.Drawing.Size(80, 17);
            this.chkstarttime.TabIndex = 38;
            this.chkstarttime.Text = "Start Time :";
            this.chkstarttime.UseVisualStyleBackColor = true;
            // 
            // dtstarttime
            // 
            this.dtstarttime.CustomFormat = "dd/MM/yyyy";
            this.dtstarttime.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.dtstarttime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtstarttime.Location = new System.Drawing.Point(91, 100);
            this.dtstarttime.Name = "dtstarttime";
            this.dtstarttime.Size = new System.Drawing.Size(90, 20);
            this.dtstarttime.TabIndex = 39;
            this.dtstarttime.Value = new System.DateTime(2014, 3, 19, 0, 24, 0, 0);
            // 
            // piccpprate
            // 
            this.piccpprate.Image = ((System.Drawing.Image)(resources.GetObject("piccpprate.Image")));
            this.piccpprate.Location = new System.Drawing.Point(287, 135);
            this.piccpprate.Name = "piccpprate";
            this.piccpprate.Size = new System.Drawing.Size(20, 15);
            this.piccpprate.TabIndex = 79;
            this.piccpprate.TabStop = false;
            // 
            // piccppscaler
            // 
            this.piccppscaler.Image = ((System.Drawing.Image)(resources.GetObject("piccppscaler.Image")));
            this.piccppscaler.Location = new System.Drawing.Point(287, 166);
            this.piccppscaler.Name = "piccppscaler";
            this.piccppscaler.Size = new System.Drawing.Size(20, 15);
            this.piccppscaler.TabIndex = 80;
            this.piccppscaler.TabStop = false;
            // 
            // gpcppsett
            // 
            this.gpcppsett.Controls.Add(this.label6);
            this.gpcppsett.Controls.Add(this.label5);
            this.gpcppsett.Controls.Add(this.label4);
            this.gpcppsett.Controls.Add(this.label3);
            this.gpcppsett.Controls.Add(this.label2);
            this.gpcppsett.Controls.Add(this.cmbdatemin);
            this.gpcppsett.Controls.Add(this.txthr);
            this.gpcppsett.Controls.Add(this.lbmeterclock);
            this.gpcppsett.Controls.Add(this.chkmeterclock);
            this.gpcppsett.Controls.Add(this.cmbstartmin);
            this.gpcppsett.Controls.Add(this.piccppduration);
            this.gpcppsett.Controls.Add(this.chkcppduration);
            this.gpcppsett.Controls.Add(this.piccppscaler);
            this.gpcppsett.Controls.Add(this.piccpprate);
            this.gpcppsett.Controls.Add(this.txtcppduration);
            this.gpcppsett.Controls.Add(this.picstarttime);
            this.gpcppsett.Controls.Add(this.dtstarttime);
            this.gpcppsett.Controls.Add(this.chkstarttime);
            this.gpcppsett.Controls.Add(this.cmbScalar);
            this.gpcppsett.Controls.Add(this.cmbUnit);
            this.gpcppsett.Controls.Add(this.chkScalarUnit);
            this.gpcppsett.Controls.Add(this.chkRate);
            this.gpcppsett.Controls.Add(this.txtcppRate);
            this.gpcppsett.Location = new System.Drawing.Point(4, 28);
            this.gpcppsett.Name = "gpcppsett";
            this.gpcppsett.Size = new System.Drawing.Size(324, 223);
            this.gpcppsett.TabIndex = 0;
            this.gpcppsett.TabStop = false;
            this.gpcppsett.Text = "CPP Settings";
            this.gpcppsett.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(233, 13);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(24, 13);
            this.label6.TabIndex = 91;
            this.label6.Text = "Min";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(187, 13);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(30, 13);
            this.label5.TabIndex = 90;
            this.label5.Text = "Hour";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(234, 84);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(24, 13);
            this.label4.TabIndex = 89;
            this.label4.Text = "Min";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(188, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(30, 13);
            this.label3.TabIndex = 88;
            this.label3.Text = "Hour";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(107, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(30, 13);
            this.label2.TabIndex = 87;
            this.label2.Text = "Date";
            // 
            // cmbdatemin
            // 
            this.cmbdatemin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbdatemin.FormattingEnabled = true;
            this.cmbdatemin.Location = new System.Drawing.Point(228, 101);
            this.cmbdatemin.Name = "cmbdatemin";
            this.cmbdatemin.Size = new System.Drawing.Size(51, 21);
            this.cmbdatemin.TabIndex = 86;
            this.cmbdatemin.SelectedIndexChanged += new System.EventHandler(this.cmbdatemin_SelectedIndexChanged);
            // 
            // txthr
            // 
            this.txthr.Location = new System.Drawing.Point(186, 101);
            this.txthr.MaxLength = 6;
            this.txthr.Name = "txthr";
            this.txthr.Size = new System.Drawing.Size(36, 20);
            this.txthr.TabIndex = 85;
            this.txthr.Text = "0";
            this.txthr.TextChanged += new System.EventHandler(this.txthr_TextChanged);
            // 
            // lbmeterclock
            // 
            this.lbmeterclock.Location = new System.Drawing.Point(165, 58);
            this.lbmeterclock.Name = "lbmeterclock";
            this.lbmeterclock.Size = new System.Drawing.Size(113, 23);
            this.lbmeterclock.TabIndex = 83;
            this.lbmeterclock.Text = "00/00/0000 00:00";
            this.lbmeterclock.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // chkmeterclock
            // 
            this.chkmeterclock.AutoSize = true;
            this.chkmeterclock.Location = new System.Drawing.Point(12, 65);
            this.chkmeterclock.Name = "chkmeterclock";
            this.chkmeterclock.Size = new System.Drawing.Size(83, 17);
            this.chkmeterclock.TabIndex = 82;
            this.chkmeterclock.Text = "Meter Clock";
            this.chkmeterclock.UseVisualStyleBackColor = true;
            this.chkmeterclock.CheckedChanged += new System.EventHandler(this.chkmeterclock_CheckedChanged);
            // 
            // cmbstartmin
            // 
            this.cmbstartmin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbstartmin.FormattingEnabled = true;
            this.cmbstartmin.Location = new System.Drawing.Point(227, 26);
            this.cmbstartmin.Name = "cmbstartmin";
            this.cmbstartmin.Size = new System.Drawing.Size(51, 21);
            this.cmbstartmin.TabIndex = 81;
            // 
            // piccppduration
            // 
            this.piccppduration.Image = ((System.Drawing.Image)(resources.GetObject("piccppduration.Image")));
            this.piccppduration.Location = new System.Drawing.Point(286, 31);
            this.piccppduration.Name = "piccppduration";
            this.piccppduration.Size = new System.Drawing.Size(20, 15);
            this.piccppduration.TabIndex = 78;
            this.piccppduration.TabStop = false;
            // 
            // chkcppduration
            // 
            this.chkcppduration.AutoSize = true;
            this.chkcppduration.Location = new System.Drawing.Point(12, 30);
            this.chkcppduration.Name = "chkcppduration";
            this.chkcppduration.Size = new System.Drawing.Size(100, 17);
            this.chkcppduration.TabIndex = 79;
            this.chkcppduration.Text = "Enter Duration :";
            this.chkcppduration.UseVisualStyleBackColor = true;
            this.chkcppduration.CheckedChanged += new System.EventHandler(this.chkcppduration_CheckedChanged);
            // 
            // picstarttime
            // 
            this.picstarttime.Image = ((System.Drawing.Image)(resources.GetObject("picstarttime.Image")));
            this.picstarttime.Location = new System.Drawing.Point(288, 104);
            this.picstarttime.Name = "picstarttime";
            this.picstarttime.Size = new System.Drawing.Size(20, 15);
            this.picstarttime.TabIndex = 78;
            this.picstarttime.TabStop = false;
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.toolStrip1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblRead,
            this.toolStripSeparator1,
            this.lblWrite,
            this.toolStripSeparator5,
            this.lblClose});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(340, 25);
            this.toolStrip1.TabIndex = 19;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // lblRead
            // 
            this.lblRead.Name = "lblRead";
            this.lblRead.Size = new System.Drawing.Size(38, 22);
            this.lblRead.Text = "Read";
            this.lblRead.ToolTipText = "Read CPP Details";
            this.lblRead.Click += new System.EventHandler(this.lblRead_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // lblWrite
            // 
            this.lblWrite.Name = "lblWrite";
            this.lblWrite.Size = new System.Drawing.Size(39, 22);
            this.lblWrite.Text = "Write";
            this.lblWrite.ToolTipText = "Write CPP Details";
            this.lblWrite.Click += new System.EventHandler(this.lblWrite_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(6, 25);
            // 
            // lblClose
            // 
            this.lblClose.Name = "lblClose";
            this.lblClose.Size = new System.Drawing.Size(40, 22);
            this.lblClose.Text = "Close";
            this.lblClose.Click += new System.EventHandler(this.lblClose_Click);
            // 
            // frmCPP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(340, 263);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.gpcppduration);
            this.Controls.Add(this.gpcppsett);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCPP";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Critical Peak Pricing";
            this.Load += new System.EventHandler(this.frmCPP_Load);
            this.gpcppduration.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.piccpprate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.piccppscaler)).EndInit();
            this.gpcppsett.ResumeLayout(false);
            this.gpcppsett.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.piccppduration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picstarttime)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gpcppduration;
        private System.Windows.Forms.Button btncppdurationwrite;
        private System.Windows.Forms.Button btncppdurationread;
        private System.Windows.Forms.TextBox txtcppduration;
        private System.Windows.Forms.TextBox txtcppRate;
        private System.Windows.Forms.CheckBox chkRate;
        private System.Windows.Forms.CheckBox chkScalarUnit;
        private System.Windows.Forms.ComboBox cmbUnit;
        private System.Windows.Forms.ComboBox cmbScalar;
        private System.Windows.Forms.Button btnreadcppsett;
        private System.Windows.Forms.Button btnwritecppsett;
        private System.Windows.Forms.CheckBox chkstarttime;
        private System.Windows.Forms.DateTimePicker dtstarttime;
        private System.Windows.Forms.PictureBox piccpprate;
        private System.Windows.Forms.PictureBox piccppscaler;
        private System.Windows.Forms.GroupBox gpcppsett;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripLabel lblRead;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel lblWrite;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripLabel lblClose;
        private System.Windows.Forms.CheckBox chkcppduration;
        private System.Windows.Forms.ComboBox cmbstartmin;
        private System.Windows.Forms.CheckBox chkmeterclock;
        private System.Windows.Forms.Label lbmeterclock;
        private System.Windows.Forms.TextBox txthr;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbdatemin;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.PictureBox piccppduration;
        private System.Windows.Forms.PictureBox picstarttime;
    }
}