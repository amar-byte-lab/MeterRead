namespace App_1Phase
{
    partial class frmABCDecryptionDLMS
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
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txt_EnterMID = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnRpt = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.txtCode3 = new System.Windows.Forms.TextBox();
            this.txtCode4 = new System.Windows.Forms.TextBox();
            this.txtCode2 = new System.Windows.Forms.TextBox();
            this.btnexit = new System.Windows.Forms.Button();
            this.btnDecrypt = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtmd = new System.Windows.Forms.TextBox();
            this.txtkwh = new System.Windows.Forms.TextBox();
            this.txtmid = new System.Windows.Forms.TextBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.txtnd = new System.Windows.Forms.TextBox();
            this.txtct = new System.Windows.Forms.TextBox();
            this.txtswt = new System.Windows.Forms.TextBox();
            this.txtmt = new System.Windows.Forms.TextBox();
            this.txtet = new System.Windows.Forms.TextBox();
            this.txtrt = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblbmd = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblmid = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblbkwh = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnselect = new System.Windows.Forms.Button();
            this.txtCode1 = new System.Windows.Forms.TextBox();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txt_EnterMID);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.btnRpt);
            this.groupBox3.Controls.Add(this.btnClear);
            this.groupBox3.Controls.Add(this.txtCode3);
            this.groupBox3.Controls.Add(this.txtCode4);
            this.groupBox3.Controls.Add(this.txtCode2);
            this.groupBox3.Controls.Add(this.btnexit);
            this.groupBox3.Controls.Add(this.btnDecrypt);
            this.groupBox3.Controls.Add(this.groupBox4);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.btnselect);
            this.groupBox3.Controls.Add(this.txtCode1);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(9, 15);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(586, 470);
            this.groupBox3.TabIndex = 18;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Authenticated Billing code Decryption";
            // 
            // txt_EnterMID
            // 
            this.txt_EnterMID.BackColor = System.Drawing.Color.White;
            this.txt_EnterMID.Location = new System.Drawing.Point(221, 87);
            this.txt_EnterMID.MaxLength = 8;
            this.txt_EnterMID.Name = "txt_EnterMID";
            this.txt_EnterMID.Size = new System.Drawing.Size(116, 22);
            this.txt_EnterMID.TabIndex = 4;
            this.txt_EnterMID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_EnterMID_KeyPress);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(153, 92);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 13);
            this.label5.TabIndex = 24;
            this.label5.Text = "Meter ID";
            // 
            // btnRpt
            // 
            this.btnRpt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRpt.Location = new System.Drawing.Point(174, 423);
            this.btnRpt.Name = "btnRpt";
            this.btnRpt.Size = new System.Drawing.Size(75, 35);
            this.btnRpt.TabIndex = 6;
            this.btnRpt.Text = "Report";
            this.btnRpt.UseVisualStyleBackColor = true;
            this.btnRpt.Visible = false;
            this.btnRpt.Click += new System.EventHandler(this.btnRpt_Click);
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(418, 423);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 35);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // txtCode3
            // 
            this.txtCode3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCode3.Location = new System.Drawing.Point(334, 41);
            this.txtCode3.MaxLength = 5;
            this.txtCode3.Name = "txtCode3";
            this.txtCode3.Size = new System.Drawing.Size(50, 21);
            this.txtCode3.TabIndex = 2;
            this.txtCode3.TextChanged += new System.EventHandler(this.txtCode3_TextChanged);
            this.txtCode3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCode3_KeyPress);
            // 
            // txtCode4
            // 
            this.txtCode4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCode4.Location = new System.Drawing.Point(383, 41);
            this.txtCode4.MaxLength = 5;
            this.txtCode4.Name = "txtCode4";
            this.txtCode4.Size = new System.Drawing.Size(60, 21);
            this.txtCode4.TabIndex = 3;
            this.txtCode4.TextChanged += new System.EventHandler(this.txtCode4_TextChanged);
            this.txtCode4.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCode4_KeyPress);
            // 
            // txtCode2
            // 
            this.txtCode2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCode2.Location = new System.Drawing.Point(277, 41);
            this.txtCode2.MaxLength = 5;
            this.txtCode2.Name = "txtCode2";
            this.txtCode2.Size = new System.Drawing.Size(60, 21);
            this.txtCode2.TabIndex = 1;
            this.txtCode2.TextChanged += new System.EventHandler(this.txtCode2_TextChanged);
            this.txtCode2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCode2_KeyPress);
            // 
            // btnexit
            // 
            this.btnexit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnexit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnexit.Location = new System.Drawing.Point(499, 423);
            this.btnexit.Name = "btnexit";
            this.btnexit.Size = new System.Drawing.Size(75, 35);
            this.btnexit.TabIndex = 8;
            this.btnexit.Text = "&Cancel";
            this.btnexit.UseVisualStyleBackColor = true;
            this.btnexit.Click += new System.EventHandler(this.btnexit_Click);
            // 
            // btnDecrypt
            // 
            this.btnDecrypt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDecrypt.Location = new System.Drawing.Point(337, 423);
            this.btnDecrypt.Name = "btnDecrypt";
            this.btnDecrypt.Size = new System.Drawing.Size(75, 35);
            this.btnDecrypt.TabIndex = 5;
            this.btnDecrypt.Text = "&Decrypt";
            this.btnDecrypt.UseVisualStyleBackColor = true;
            this.btnDecrypt.Click += new System.EventHandler(this.btnDecrypt_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.textBox1);
            this.groupBox4.Controls.Add(this.label3);
            this.groupBox4.Controls.Add(this.txtswt);
            this.groupBox4.Controls.Add(this.txtmd);
            this.groupBox4.Controls.Add(this.txtmt);
            this.groupBox4.Controls.Add(this.txtkwh);
            this.groupBox4.Controls.Add(this.txtmid);
            this.groupBox4.Controls.Add(this.groupBox5);
            this.groupBox4.Controls.Add(this.lblbmd);
            this.groupBox4.Controls.Add(this.label16);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Controls.Add(this.label10);
            this.groupBox4.Controls.Add(this.lblmid);
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Controls.Add(this.lblbkwh);
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(6, 142);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(573, 275);
            this.groupBox4.TabIndex = 1;
            this.groupBox4.TabStop = false;
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.White;
            this.textBox1.Location = new System.Drawing.Point(215, -21);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 25;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(54, -17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 13);
            this.label3.TabIndex = 24;
            this.label3.Text = "Meter ID";
            // 
            // txtmd
            // 
            this.txtmd.BackColor = System.Drawing.Color.White;
            this.txtmd.Location = new System.Drawing.Point(332, 54);
            this.txtmd.Name = "txtmd";
            this.txtmd.ReadOnly = true;
            this.txtmd.Size = new System.Drawing.Size(100, 20);
            this.txtmd.TabIndex = 25;
            // 
            // txtkwh
            // 
            this.txtkwh.BackColor = System.Drawing.Color.White;
            this.txtkwh.Location = new System.Drawing.Point(332, 24);
            this.txtkwh.Name = "txtkwh";
            this.txtkwh.ReadOnly = true;
            this.txtkwh.Size = new System.Drawing.Size(100, 20);
            this.txtkwh.TabIndex = 24;
            // 
            // txtmid
            // 
            this.txtmid.BackColor = System.Drawing.Color.White;
            this.txtmid.Location = new System.Drawing.Point(467, 57);
            this.txtmid.Name = "txtmid";
            this.txtmid.ReadOnly = true;
            this.txtmid.Size = new System.Drawing.Size(100, 20);
            this.txtmid.TabIndex = 23;
            this.txtmid.Visible = false;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.txtnd);
            this.groupBox5.Controls.Add(this.txtct);
            this.groupBox5.Controls.Add(this.txtet);
            this.groupBox5.Controls.Add(this.txtrt);
            this.groupBox5.Controls.Add(this.label14);
            this.groupBox5.Controls.Add(this.label15);
            this.groupBox5.Controls.Add(this.label9);
            this.groupBox5.Controls.Add(this.label8);
            this.groupBox5.Location = new System.Drawing.Point(6, 147);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(561, 112);
            this.groupBox5.TabIndex = 9;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Present Tamper Status";
            this.groupBox5.Enter += new System.EventHandler(this.groupBox5_Enter);
            // 
            // txtnd
            // 
            this.txtnd.BackColor = System.Drawing.Color.White;
            this.txtnd.Location = new System.Drawing.Point(442, 73);
            this.txtnd.Name = "txtnd";
            this.txtnd.ReadOnly = true;
            this.txtnd.Size = new System.Drawing.Size(100, 20);
            this.txtnd.TabIndex = 25;
            // 
            // txtct
            // 
            this.txtct.BackColor = System.Drawing.Color.White;
            this.txtct.Location = new System.Drawing.Point(442, 27);
            this.txtct.Name = "txtct";
            this.txtct.ReadOnly = true;
            this.txtct.Size = new System.Drawing.Size(100, 20);
            this.txtct.TabIndex = 24;
            // 
            // txtswt
            // 
            this.txtswt.BackColor = System.Drawing.Color.White;
            this.txtswt.Location = new System.Drawing.Point(332, 107);
            this.txtswt.Name = "txtswt";
            this.txtswt.ReadOnly = true;
            this.txtswt.Size = new System.Drawing.Size(100, 20);
            this.txtswt.TabIndex = 23;
            // 
            // txtmt
            // 
            this.txtmt.BackColor = System.Drawing.Color.White;
            this.txtmt.Location = new System.Drawing.Point(332, 80);
            this.txtmt.Name = "txtmt";
            this.txtmt.ReadOnly = true;
            this.txtmt.Size = new System.Drawing.Size(100, 20);
            this.txtmt.TabIndex = 22;
            // 
            // txtet
            // 
            this.txtet.BackColor = System.Drawing.Color.White;
            this.txtet.Location = new System.Drawing.Point(145, 73);
            this.txtet.Name = "txtet";
            this.txtet.ReadOnly = true;
            this.txtet.Size = new System.Drawing.Size(100, 20);
            this.txtet.TabIndex = 21;
            // 
            // txtrt
            // 
            this.txtrt.BackColor = System.Drawing.Color.White;
            this.txtrt.Location = new System.Drawing.Point(145, 27);
            this.txtrt.Name = "txtrt";
            this.txtrt.ReadOnly = true;
            this.txtrt.Size = new System.Drawing.Size(100, 20);
            this.txtrt.TabIndex = 1;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(258, 76);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(134, 13);
            this.label14.TabIndex = 20;
            this.label14.Text = "Non Rollover Compartment";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(269, 27);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(103, 13);
            this.label15.TabIndex = 19;
            this.label15.Text = "Others Compartment";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(171, 110);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(67, 13);
            this.label16.TabIndex = 18;
            this.label16.Text = "Relay Status";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(171, 83);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(70, 13);
            this.label10.TabIndex = 11;
            this.label10.Text = "Power Status";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(18, 73);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(108, 13);
            this.label9.TabIndex = 10;
            this.label9.Text = "Voltage Compartment";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(18, 27);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(106, 13);
            this.label8.TabIndex = 9;
            this.label8.Text = "Current Compartment";
            // 
            // lblbmd
            // 
            this.lblbmd.AutoSize = true;
            this.lblbmd.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblbmd.Location = new System.Drawing.Point(496, 87);
            this.lblbmd.Name = "lblbmd";
            this.lblbmd.Size = new System.Drawing.Size(30, 16);
            this.lblbmd.TabIndex = 5;
            this.lblbmd.Text = "MD";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(171, 57);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 13);
            this.label6.TabIndex = 4;
            this.label6.Text = "Billing MD (Kw)";
            // 
            // lblmid
            // 
            this.lblmid.AutoSize = true;
            this.lblmid.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmid.Location = new System.Drawing.Point(490, 71);
            this.lblmid.Name = "lblmid";
            this.lblmid.Size = new System.Drawing.Size(36, 16);
            this.lblmid.TabIndex = 3;
            this.lblmid.Text = "MID";
            this.lblmid.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(449, 41);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Meter ID";
            this.label4.Visible = false;
            // 
            // lblbkwh
            // 
            this.lblbkwh.AutoSize = true;
            this.lblbkwh.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblbkwh.Location = new System.Drawing.Point(368, 25);
            this.lblbkwh.Name = "lblbkwh";
            this.lblbkwh.Size = new System.Drawing.Size(39, 16);
            this.lblbkwh.TabIndex = 1;
            this.lblbkwh.Text = "kWh";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(171, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Billing kWh";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(78, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Enter 20 Digit ABC Code";
            // 
            // btnselect
            // 
            this.btnselect.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnselect.Location = new System.Drawing.Point(458, 41);
            this.btnselect.Name = "btnselect";
            this.btnselect.Size = new System.Drawing.Size(56, 23);
            this.btnselect.TabIndex = 6;
            this.btnselect.Text = "&Select...";
            this.btnselect.UseVisualStyleBackColor = true;
            this.btnselect.Visible = false;
            // 
            // txtCode1
            // 
            this.txtCode1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCode1.Location = new System.Drawing.Point(221, 41);
            this.txtCode1.MaxLength = 5;
            this.txtCode1.Name = "txtCode1";
            this.txtCode1.Size = new System.Drawing.Size(59, 21);
            this.txtCode1.TabIndex = 0;
            this.txtCode1.TextChanged += new System.EventHandler(this.txtCode1_TextChanged);
            this.txtCode1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCode1_KeyPress);
            // 
            // frmABCDecryption
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(606, 513);
            this.ControlBox = false;
            this.Controls.Add(this.groupBox3);
            this.Name = "frmABCDecryption";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ABC Decryption";
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.TextBox txtCode3;
        private System.Windows.Forms.TextBox txtCode4;
        private System.Windows.Forms.TextBox txtCode2;
        private System.Windows.Forms.Button btnexit;
        private System.Windows.Forms.Button btnDecrypt;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox txtnd;
        private System.Windows.Forms.TextBox txtct;
        private System.Windows.Forms.TextBox txtswt;
        private System.Windows.Forms.TextBox txtmt;
        private System.Windows.Forms.TextBox txtet;
        private System.Windows.Forms.TextBox txtrt;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblbmd;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblmid;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblbkwh;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnselect;
        private System.Windows.Forms.TextBox txtCode1;
        private System.Windows.Forms.Button btnRpt;
        public System.Windows.Forms.TextBox txtmd;
        public System.Windows.Forms.TextBox txtkwh;
        public System.Windows.Forms.TextBox txtmid;
        public System.Windows.Forms.TextBox txt_EnterMID;
        private System.Windows.Forms.Label label5;
        public System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label3;

    }
}