namespace APP_1PhaseNonDLMS
{
    partial class frmReadDataStructure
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
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.stslblmsg = new System.Windows.Forms.ToolStripStatusLabel();
            this.btncancel = new System.Windows.Forms.Button();
            this.btnRead = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtpresenttariff = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtdemandSlot = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtpowerfail = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtdemandreset = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtdatetime = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtEnergyIPstart = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtOnStart = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtOnSecondcnt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMAXpower = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.statusStrip1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stslblmsg});
            this.statusStrip1.Location = new System.Drawing.Point(0, 312);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(380, 22);
            this.statusStrip1.TabIndex = 7;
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
            // btncancel
            // 
            this.btncancel.Location = new System.Drawing.Point(308, 273);
            this.btncancel.Name = "btncancel";
            this.btncancel.Size = new System.Drawing.Size(59, 32);
            this.btncancel.TabIndex = 6;
            this.btncancel.Text = "Cancel";
            this.btncancel.UseVisualStyleBackColor = true;
            this.btncancel.Click += new System.EventHandler(this.btncancel_Click_1);
            // 
            // btnRead
            // 
            this.btnRead.Location = new System.Drawing.Point(243, 273);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(59, 32);
            this.btnRead.TabIndex = 5;
            this.btnRead.Text = "Read";
            this.btnRead.UseVisualStyleBackColor = true;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click_1);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtpresenttariff);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.txtdemandSlot);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.txtpowerfail);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.txtdemandreset);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.txtdatetime);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.txtEnergyIPstart);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.txtOnStart);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.txtOnSecondcnt);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Location = new System.Drawing.Point(12, 21);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(355, 246);
            this.groupBox3.TabIndex = 8;
            this.groupBox3.TabStop = false;
            // 
            // txtpresenttariff
            // 
            this.txtpresenttariff.Location = new System.Drawing.Point(219, 206);
            this.txtpresenttariff.Name = "txtpresenttariff";
            this.txtpresenttariff.ReadOnly = true;
            this.txtpresenttariff.Size = new System.Drawing.Size(90, 20);
            this.txtpresenttariff.TabIndex = 17;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(35, 209);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(101, 13);
            this.label9.TabIndex = 16;
            this.label9.Text = "Present Tariff Count";
            // 
            // txtdemandSlot
            // 
            this.txtdemandSlot.Location = new System.Drawing.Point(219, 180);
            this.txtdemandSlot.Name = "txtdemandSlot";
            this.txtdemandSlot.ReadOnly = true;
            this.txtdemandSlot.Size = new System.Drawing.Size(90, 20);
            this.txtdemandSlot.TabIndex = 15;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(35, 183);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 13);
            this.label5.TabIndex = 14;
            this.label5.Text = "Demand Slot Count";
            // 
            // txtpowerfail
            // 
            this.txtpowerfail.Location = new System.Drawing.Point(219, 154);
            this.txtpowerfail.Name = "txtpowerfail";
            this.txtpowerfail.ReadOnly = true;
            this.txtpowerfail.Size = new System.Drawing.Size(90, 20);
            this.txtpowerfail.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(35, 157);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(87, 13);
            this.label7.TabIndex = 10;
            this.label7.Text = "Power Fail Count";
            // 
            // txtdemandreset
            // 
            this.txtdemandreset.Location = new System.Drawing.Point(219, 128);
            this.txtdemandreset.Name = "txtdemandreset";
            this.txtdemandreset.ReadOnly = true;
            this.txtdemandreset.Size = new System.Drawing.Size(90, 20);
            this.txtdemandreset.TabIndex = 9;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(35, 131);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(78, 13);
            this.label8.TabIndex = 8;
            this.label8.Text = "Demand Reset";
            // 
            // txtdatetime
            // 
            this.txtdatetime.Location = new System.Drawing.Point(219, 102);
            this.txtdatetime.Name = "txtdatetime";
            this.txtdatetime.ReadOnly = true;
            this.txtdatetime.Size = new System.Drawing.Size(90, 20);
            this.txtdatetime.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(35, 105);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(151, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Date&&Time At Demands Reset";
            // 
            // txtEnergyIPstart
            // 
            this.txtEnergyIPstart.Location = new System.Drawing.Point(219, 76);
            this.txtEnergyIPstart.Name = "txtEnergyIPstart";
            this.txtEnergyIPstart.ReadOnly = true;
            this.txtEnergyIPstart.Size = new System.Drawing.Size(90, 20);
            this.txtEnergyIPstart.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(35, 79);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Energy At IP Start";
            // 
            // txtOnStart
            // 
            this.txtOnStart.Location = new System.Drawing.Point(219, 50);
            this.txtOnStart.Name = "txtOnStart";
            this.txtOnStart.ReadOnly = true;
            this.txtOnStart.Size = new System.Drawing.Size(90, 20);
            this.txtOnStart.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(35, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "On Starting";
            // 
            // txtOnSecondcnt
            // 
            this.txtOnSecondcnt.Location = new System.Drawing.Point(219, 21);
            this.txtOnSecondcnt.Name = "txtOnSecondcnt";
            this.txtOnSecondcnt.ReadOnly = true;
            this.txtOnSecondcnt.Size = new System.Drawing.Size(90, 20);
            this.txtOnSecondcnt.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(35, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "On Seconds";
            // 
            // txtMAXpower
            // 
            this.txtMAXpower.Location = new System.Drawing.Point(90, 273);
            this.txtMAXpower.Name = "txtMAXpower";
            this.txtMAXpower.ReadOnly = true;
            this.txtMAXpower.Size = new System.Drawing.Size(90, 20);
            this.txtMAXpower.TabIndex = 13;
            this.txtMAXpower.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 276);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(63, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "MAX Power";
            this.label6.Visible = false;
            // 
            // frmReadDataStructure
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(380, 334);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.btncancel);
            this.Controls.Add(this.btnRead);
            this.Controls.Add(this.txtMAXpower);
            this.Controls.Add(this.label6);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReadDataStructure";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Read Data Structure";
            this.Load += new System.EventHandler(this.frmReadDataStructure_Load);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel stslblmsg;
        private System.Windows.Forms.Button btncancel;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtpresenttariff;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtdemandSlot;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtMAXpower;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtpowerfail;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtdemandreset;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtdatetime;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtEnergyIPstart;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtOnStart;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtOnSecondcnt;
        private System.Windows.Forms.Label label1;
    }
}