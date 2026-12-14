namespace App_1Phase
{
    partial class frmPaymentMode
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
            this.GrpCPP = new System.Windows.Forms.GroupBox();
            this.chkAll = new System.Windows.Forms.CheckBox();
            this.PBTotalRechargeAmount = new System.Windows.Forms.PictureBox();
            this.dpCurrentBalanceTime = new System.Windows.Forms.DateTimePicker();
            this.PBCurrentBalanceTime = new System.Windows.Forms.PictureBox();
            this.PBCurrentBalanceAmount = new System.Windows.Forms.PictureBox();
            this.txtCurrentBalance = new System.Windows.Forms.TextBox();
            this.PBLastRechargeTime = new System.Windows.Forms.PictureBox();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.PBLastRechargeAmount = new System.Windows.Forms.PictureBox();
            this.cmbPaymentMode = new System.Windows.Forms.ComboBox();
            this.PBPaymentMode = new System.Windows.Forms.PictureBox();
            this.dpLastRechargeTime = new System.Windows.Forms.DateTimePicker();
            this.chkTotalAmountatLastRecharge = new System.Windows.Forms.CheckBox();
            this.chkCurrentBalanceTime = new System.Windows.Forms.CheckBox();
            this.chkCurrentBalance = new System.Windows.Forms.CheckBox();
            this.chkPaymentMode = new System.Windows.Forms.CheckBox();
            this.chkLastRechargeTime = new System.Windows.Forms.CheckBox();
            this.chkLastRechargeAmount = new System.Windows.Forms.CheckBox();
            this.txtLatRechargeAmount = new System.Windows.Forms.TextBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.lblRead = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lblWrite = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.lblClose = new System.Windows.Forms.ToolStripLabel();
            this.GrpCPP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PBTotalRechargeAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBCurrentBalanceTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBCurrentBalanceAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBLastRechargeTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBLastRechargeAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBPaymentMode)).BeginInit();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // GrpCPP
            // 
            this.GrpCPP.Controls.Add(this.chkAll);
            this.GrpCPP.Controls.Add(this.PBTotalRechargeAmount);
            this.GrpCPP.Controls.Add(this.dpCurrentBalanceTime);
            this.GrpCPP.Controls.Add(this.PBCurrentBalanceTime);
            this.GrpCPP.Controls.Add(this.PBCurrentBalanceAmount);
            this.GrpCPP.Controls.Add(this.txtCurrentBalance);
            this.GrpCPP.Controls.Add(this.PBLastRechargeTime);
            this.GrpCPP.Controls.Add(this.txtTotalAmount);
            this.GrpCPP.Controls.Add(this.PBLastRechargeAmount);
            this.GrpCPP.Controls.Add(this.cmbPaymentMode);
            this.GrpCPP.Controls.Add(this.PBPaymentMode);
            this.GrpCPP.Controls.Add(this.dpLastRechargeTime);
            this.GrpCPP.Controls.Add(this.chkTotalAmountatLastRecharge);
            this.GrpCPP.Controls.Add(this.chkCurrentBalanceTime);
            this.GrpCPP.Controls.Add(this.chkCurrentBalance);
            this.GrpCPP.Controls.Add(this.chkPaymentMode);
            this.GrpCPP.Controls.Add(this.chkLastRechargeTime);
            this.GrpCPP.Controls.Add(this.chkLastRechargeAmount);
            this.GrpCPP.Controls.Add(this.txtLatRechargeAmount);
            this.GrpCPP.Location = new System.Drawing.Point(80, 68);
            this.GrpCPP.Name = "GrpCPP";
            this.GrpCPP.Size = new System.Drawing.Size(399, 191);
            this.GrpCPP.TabIndex = 0;
            this.GrpCPP.TabStop = false;
            // 
            // chkAll
            // 
            this.chkAll.AutoSize = true;
            this.chkAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAll.ForeColor = System.Drawing.Color.DarkRed;
            this.chkAll.Location = new System.Drawing.Point(53, 159);
            this.chkAll.Name = "chkAll";
            this.chkAll.Size = new System.Drawing.Size(101, 20);
            this.chkAll.TabIndex = 80;
            this.chkAll.Text = "Select ALL";
            this.chkAll.UseVisualStyleBackColor = true;
            this.chkAll.CheckedChanged += new System.EventHandler(this.chkAll_CheckedChanged);
            // 
            // PBTotalRechargeAmount
            // 
            this.PBTotalRechargeAmount.Location = new System.Drawing.Point(27, 87);
            this.PBTotalRechargeAmount.Name = "PBTotalRechargeAmount";
            this.PBTotalRechargeAmount.Size = new System.Drawing.Size(20, 15);
            this.PBTotalRechargeAmount.TabIndex = 50;
            this.PBTotalRechargeAmount.TabStop = false;
            // 
            // dpCurrentBalanceTime
            // 
            this.dpCurrentBalanceTime.CustomFormat = "dd/MM/yy  HH:mm:ss";
            this.dpCurrentBalanceTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dpCurrentBalanceTime.Location = new System.Drawing.Point(233, 138);
            this.dpCurrentBalanceTime.Name = "dpCurrentBalanceTime";
            this.dpCurrentBalanceTime.Size = new System.Drawing.Size(148, 20);
            this.dpCurrentBalanceTime.TabIndex = 20;
            // 
            // PBCurrentBalanceTime
            // 
            this.PBCurrentBalanceTime.Location = new System.Drawing.Point(27, 138);
            this.PBCurrentBalanceTime.Name = "PBCurrentBalanceTime";
            this.PBCurrentBalanceTime.Size = new System.Drawing.Size(20, 15);
            this.PBCurrentBalanceTime.TabIndex = 47;
            this.PBCurrentBalanceTime.TabStop = false;
            // 
            // PBCurrentBalanceAmount
            // 
            this.PBCurrentBalanceAmount.Location = new System.Drawing.Point(27, 113);
            this.PBCurrentBalanceAmount.Name = "PBCurrentBalanceAmount";
            this.PBCurrentBalanceAmount.Size = new System.Drawing.Size(20, 15);
            this.PBCurrentBalanceAmount.TabIndex = 46;
            this.PBCurrentBalanceAmount.TabStop = false;
            // 
            // txtCurrentBalance
            // 
            this.txtCurrentBalance.Location = new System.Drawing.Point(233, 111);
            this.txtCurrentBalance.MaxLength = 10;
            this.txtCurrentBalance.Name = "txtCurrentBalance";
            this.txtCurrentBalance.Size = new System.Drawing.Size(148, 20);
            this.txtCurrentBalance.TabIndex = 86;
            this.txtCurrentBalance.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCurrentBalance_KeyPress);
            // 
            // PBLastRechargeTime
            // 
            this.PBLastRechargeTime.Location = new System.Drawing.Point(27, 66);
            this.PBLastRechargeTime.Name = "PBLastRechargeTime";
            this.PBLastRechargeTime.Size = new System.Drawing.Size(20, 15);
            this.PBLastRechargeTime.TabIndex = 45;
            this.PBLastRechargeTime.TabStop = false;
            // 
            // txtTotalAmount
            // 
            this.txtTotalAmount.Location = new System.Drawing.Point(232, 86);
            this.txtTotalAmount.MaxLength = 10;
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.Size = new System.Drawing.Size(148, 20);
            this.txtTotalAmount.TabIndex = 85;
            this.txtTotalAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTotalAmount_KeyPress);
            // 
            // PBLastRechargeAmount
            // 
            this.PBLastRechargeAmount.Location = new System.Drawing.Point(27, 42);
            this.PBLastRechargeAmount.Name = "PBLastRechargeAmount";
            this.PBLastRechargeAmount.Size = new System.Drawing.Size(20, 15);
            this.PBLastRechargeAmount.TabIndex = 44;
            this.PBLastRechargeAmount.TabStop = false;
            // 
            // cmbPaymentMode
            // 
            this.cmbPaymentMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMode.FormattingEnabled = true;
            this.cmbPaymentMode.Items.AddRange(new object[] {
            "PostPaid Mode",
            "PrePaid Mode"});
            this.cmbPaymentMode.Location = new System.Drawing.Point(232, 14);
            this.cmbPaymentMode.Name = "cmbPaymentMode";
            this.cmbPaymentMode.Size = new System.Drawing.Size(149, 21);
            this.cmbPaymentMode.TabIndex = 84;
            // 
            // PBPaymentMode
            // 
            this.PBPaymentMode.Location = new System.Drawing.Point(27, 21);
            this.PBPaymentMode.Name = "PBPaymentMode";
            this.PBPaymentMode.Size = new System.Drawing.Size(20, 15);
            this.PBPaymentMode.TabIndex = 43;
            this.PBPaymentMode.TabStop = false;
            // 
            // dpLastRechargeTime
            // 
            this.dpLastRechargeTime.CustomFormat = "dd/MM/yy  HH:mm:ss";
            this.dpLastRechargeTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dpLastRechargeTime.Location = new System.Drawing.Point(232, 61);
            this.dpLastRechargeTime.Name = "dpLastRechargeTime";
            this.dpLastRechargeTime.Size = new System.Drawing.Size(148, 20);
            this.dpLastRechargeTime.TabIndex = 16;
            // 
            // chkTotalAmountatLastRecharge
            // 
            this.chkTotalAmountatLastRecharge.AutoSize = true;
            this.chkTotalAmountatLastRecharge.Location = new System.Drawing.Point(53, 88);
            this.chkTotalAmountatLastRecharge.Name = "chkTotalAmountatLastRecharge";
            this.chkTotalAmountatLastRecharge.Size = new System.Drawing.Size(174, 17);
            this.chkTotalAmountatLastRecharge.TabIndex = 80;
            this.chkTotalAmountatLastRecharge.Text = "Total Amount at Last Recharge";
            this.chkTotalAmountatLastRecharge.UseVisualStyleBackColor = true;
            // 
            // chkCurrentBalanceTime
            // 
            this.chkCurrentBalanceTime.AutoSize = true;
            this.chkCurrentBalanceTime.Location = new System.Drawing.Point(53, 138);
            this.chkCurrentBalanceTime.Name = "chkCurrentBalanceTime";
            this.chkCurrentBalanceTime.Size = new System.Drawing.Size(128, 17);
            this.chkCurrentBalanceTime.TabIndex = 79;
            this.chkCurrentBalanceTime.Text = "Current Balance Time";
            this.chkCurrentBalanceTime.UseVisualStyleBackColor = true;
            // 
            // chkCurrentBalance
            // 
            this.chkCurrentBalance.AutoSize = true;
            this.chkCurrentBalance.Location = new System.Drawing.Point(53, 113);
            this.chkCurrentBalance.Name = "chkCurrentBalance";
            this.chkCurrentBalance.Size = new System.Drawing.Size(141, 17);
            this.chkCurrentBalance.TabIndex = 78;
            this.chkCurrentBalance.Text = "Current Balance Amount";
            this.chkCurrentBalance.UseVisualStyleBackColor = true;
            // 
            // chkPaymentMode
            // 
            this.chkPaymentMode.AutoSize = true;
            this.chkPaymentMode.Location = new System.Drawing.Point(53, 21);
            this.chkPaymentMode.Name = "chkPaymentMode";
            this.chkPaymentMode.Size = new System.Drawing.Size(97, 17);
            this.chkPaymentMode.TabIndex = 26;
            this.chkPaymentMode.Text = "Payment Mode";
            this.chkPaymentMode.UseVisualStyleBackColor = true;
            // 
            // chkLastRechargeTime
            // 
            this.chkLastRechargeTime.AutoSize = true;
            this.chkLastRechargeTime.Location = new System.Drawing.Point(53, 66);
            this.chkLastRechargeTime.Name = "chkLastRechargeTime";
            this.chkLastRechargeTime.Size = new System.Drawing.Size(156, 17);
            this.chkLastRechargeTime.TabIndex = 24;
            this.chkLastRechargeTime.Text = "Last Token Recharge Time";
            this.chkLastRechargeTime.UseVisualStyleBackColor = true;
            // 
            // chkLastRechargeAmount
            // 
            this.chkLastRechargeAmount.AutoSize = true;
            this.chkLastRechargeAmount.Location = new System.Drawing.Point(53, 43);
            this.chkLastRechargeAmount.Name = "chkLastRechargeAmount";
            this.chkLastRechargeAmount.Size = new System.Drawing.Size(169, 17);
            this.chkLastRechargeAmount.TabIndex = 23;
            this.chkLastRechargeAmount.Text = "Last Token Recharge Amount";
            this.chkLastRechargeAmount.UseVisualStyleBackColor = true;
            // 
            // txtLatRechargeAmount
            // 
            this.txtLatRechargeAmount.Location = new System.Drawing.Point(233, 37);
            this.txtLatRechargeAmount.MaxLength = 10;
            this.txtLatRechargeAmount.Name = "txtLatRechargeAmount";
            this.txtLatRechargeAmount.Size = new System.Drawing.Size(147, 20);
            this.txtLatRechargeAmount.TabIndex = 1;
            this.txtLatRechargeAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtcppRate_KeyPress);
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
            this.toolStrip1.Size = new System.Drawing.Size(579, 25);
            this.toolStrip1.TabIndex = 18;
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
            // frmPaymentMode
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(579, 307);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.GrpCPP);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPaymentMode";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Payment Methods";
            this.Load += new System.EventHandler(this.frmPaymentMode_Load);
            this.GrpCPP.ResumeLayout(false);
            this.GrpCPP.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PBTotalRechargeAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBCurrentBalanceTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBCurrentBalanceAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBLastRechargeTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBLastRechargeAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBPaymentMode)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox GrpCPP;
        private System.Windows.Forms.TextBox txtLatRechargeAmount;
        private System.Windows.Forms.DateTimePicker dpLastRechargeTime;
        private System.Windows.Forms.CheckBox chkLastRechargeTime;
        private System.Windows.Forms.CheckBox chkLastRechargeAmount;
        private System.Windows.Forms.CheckBox chkPaymentMode;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripLabel lblRead;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel lblWrite;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripLabel lblClose;
        private System.Windows.Forms.DateTimePicker dpCurrentBalanceTime;
        private System.Windows.Forms.TextBox txtCurrentBalance;
        private System.Windows.Forms.TextBox txtTotalAmount;
        private System.Windows.Forms.ComboBox cmbPaymentMode;
        private System.Windows.Forms.CheckBox chkTotalAmountatLastRecharge;
        private System.Windows.Forms.CheckBox chkCurrentBalanceTime;
        private System.Windows.Forms.CheckBox chkCurrentBalance;
        private System.Windows.Forms.PictureBox PBTotalRechargeAmount;
        private System.Windows.Forms.PictureBox PBCurrentBalanceTime;
        private System.Windows.Forms.PictureBox PBCurrentBalanceAmount;
        private System.Windows.Forms.PictureBox PBLastRechargeTime;
        private System.Windows.Forms.PictureBox PBLastRechargeAmount;
        private System.Windows.Forms.PictureBox PBPaymentMode;
        private System.Windows.Forms.CheckBox chkAll;
    }
}