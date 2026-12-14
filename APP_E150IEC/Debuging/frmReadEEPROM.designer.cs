namespace APP_1PhaseNonDLMS
{
    partial class frmReadEEPROM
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnhold = new System.Windows.Forms.Button();
            this.btnRead = new System.Windows.Forms.Button();
            this.btncancel = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkReadEEPROM = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtEndAdd = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtstartAdd = new System.Windows.Forms.TextBox();
            this.lstDisplay = new System.Windows.Forms.ListBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.stslblmsg = new System.Windows.Forms.ToolStripStatusLabel();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnhold);
            this.groupBox1.Controls.Add(this.btnRead);
            this.groupBox1.Controls.Add(this.btncancel);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.lstDisplay);
            this.groupBox1.Location = new System.Drawing.Point(12, 9);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(708, 520);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // btnhold
            // 
            this.btnhold.Location = new System.Drawing.Point(475, 484);
            this.btnhold.Name = "btnhold";
            this.btnhold.Size = new System.Drawing.Size(70, 30);
            this.btnhold.TabIndex = 9;
            this.btnhold.Text = "Hold";
            this.btnhold.UseVisualStyleBackColor = true;
            this.btnhold.Click += new System.EventHandler(this.btnhold_Click);
            // 
            // btnRead
            // 
            this.btnRead.Location = new System.Drawing.Point(399, 484);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(70, 30);
            this.btnRead.TabIndex = 8;
            this.btnRead.Text = "Read";
            this.btnRead.UseVisualStyleBackColor = true;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // btncancel
            // 
            this.btncancel.Location = new System.Drawing.Point(551, 484);
            this.btncancel.Name = "btncancel";
            this.btncancel.Size = new System.Drawing.Size(70, 30);
            this.btncancel.TabIndex = 7;
            this.btncancel.Text = "Cancel";
            this.btncancel.UseVisualStyleBackColor = true;
            this.btncancel.Click += new System.EventHandler(this.btncancel_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chkReadEEPROM);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.txtEndAdd);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.txtstartAdd);
            this.groupBox2.Location = new System.Drawing.Point(134, 393);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(415, 70);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // chkReadEEPROM
            // 
            this.chkReadEEPROM.AutoSize = true;
            this.chkReadEEPROM.Location = new System.Drawing.Point(47, 19);
            this.chkReadEEPROM.Name = "chkReadEEPROM";
            this.chkReadEEPROM.Size = new System.Drawing.Size(148, 17);
            this.chkReadEEPROM.TabIndex = 5;
            this.chkReadEEPROM.Text = "Read EEPROM Complete";
            this.chkReadEEPROM.UseVisualStyleBackColor = true;
            this.chkReadEEPROM.CheckedChanged += new System.EventHandler(this.optionReadEEPROM_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(231, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "End Address (Hex)";
            // 
            // txtEndAdd
            // 
            this.txtEndAdd.Location = new System.Drawing.Point(332, 42);
            this.txtEndAdd.MaxLength = 4;
            this.txtEndAdd.Name = "txtEndAdd";
            this.txtEndAdd.Size = new System.Drawing.Size(71, 20);
            this.txtEndAdd.TabIndex = 3;
            this.txtEndAdd.Leave += new System.EventHandler(this.txtEndAdd_Leave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(228, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Start Address (Hex)";
            // 
            // txtstartAdd
            // 
            this.txtstartAdd.Location = new System.Drawing.Point(332, 16);
            this.txtstartAdd.MaxLength = 4;
            this.txtstartAdd.Name = "txtstartAdd";
            this.txtstartAdd.Size = new System.Drawing.Size(71, 20);
            this.txtstartAdd.TabIndex = 1;
            this.txtstartAdd.Leave += new System.EventHandler(this.txtstartAdd_Leave);
            // 
            // lstDisplay
            // 
            this.lstDisplay.BackColor = System.Drawing.Color.White;
            this.lstDisplay.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstDisplay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lstDisplay.FormattingEnabled = true;
            this.lstDisplay.ItemHeight = 14;
            this.lstDisplay.Location = new System.Drawing.Point(6, 19);
            this.lstDisplay.Name = "lstDisplay";
            this.lstDisplay.Size = new System.Drawing.Size(696, 368);
            this.lstDisplay.TabIndex = 0;
            this.lstDisplay.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lstDisplay_DrawItem);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stslblmsg});
            this.statusStrip1.Location = new System.Drawing.Point(0, 532);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(732, 22);
            this.statusStrip1.TabIndex = 1;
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
            // frmEEPROMread
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(732, 554);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmEEPROMread";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Read EEPROM";
            this.Load += new System.EventHandler(this.frmEEPROMread_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtstartAdd;
        private System.Windows.Forms.ListBox lstDisplay;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtEndAdd;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.Button btncancel;
        private System.Windows.Forms.CheckBox chkReadEEPROM;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel stslblmsg;
        private System.Windows.Forms.Button btnhold;
    }
}