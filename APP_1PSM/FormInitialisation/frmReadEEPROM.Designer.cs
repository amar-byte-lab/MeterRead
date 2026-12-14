namespace App_1Phase.FormInitialisation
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
            this.lstDisplay = new System.Windows.Forms.ListBox();
            this.grpconfigEEPROM = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtInputBytes = new System.Windows.Forms.TextBox();
            this.chkReadEEPROM = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNoofBytes = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtstartAdd = new System.Windows.Forms.TextBox();
            this.ts_ActionControl = new System.Windows.Forms.ToolStrip();
            this.lblRead = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.btnWrite = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.lblHold = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.lblExport = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lblClose = new System.Windows.Forms.ToolStripLabel();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblstatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.groupBox1.SuspendLayout();
            this.grpconfigEEPROM.SuspendLayout();
            this.ts_ActionControl.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lstDisplay);
            this.groupBox1.Location = new System.Drawing.Point(7, 120);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(820, 328);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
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
            this.lstDisplay.Size = new System.Drawing.Size(807, 298);
            this.lstDisplay.TabIndex = 0;
            this.lstDisplay.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lstDisplay_DrawItem);
            // 
            // grpconfigEEPROM
            // 
            this.grpconfigEEPROM.Controls.Add(this.label3);
            this.grpconfigEEPROM.Controls.Add(this.txtInputBytes);
            this.grpconfigEEPROM.Controls.Add(this.chkReadEEPROM);
            this.grpconfigEEPROM.Controls.Add(this.label2);
            this.grpconfigEEPROM.Controls.Add(this.txtNoofBytes);
            this.grpconfigEEPROM.Controls.Add(this.label1);
            this.grpconfigEEPROM.Controls.Add(this.txtstartAdd);
            this.grpconfigEEPROM.Location = new System.Drawing.Point(10, 28);
            this.grpconfigEEPROM.Name = "grpconfigEEPROM";
            this.grpconfigEEPROM.Size = new System.Drawing.Size(817, 91);
            this.grpconfigEEPROM.TabIndex = 1;
            this.grpconfigEEPROM.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 43);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Data Byte (in Hex)";
            // 
            // txtInputBytes
            // 
            this.txtInputBytes.Location = new System.Drawing.Point(6, 59);
            this.txtInputBytes.MaxLength = 132;
            this.txtInputBytes.Name = "txtInputBytes";
            this.txtInputBytes.Size = new System.Drawing.Size(804, 20);
            this.txtInputBytes.TabIndex = 6;
            this.txtInputBytes.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtInputBytes_KeyPress);
            // 
            // chkReadEEPROM
            // 
            this.chkReadEEPROM.AutoSize = true;
            this.chkReadEEPROM.Location = new System.Drawing.Point(9, 18);
            this.chkReadEEPROM.Name = "chkReadEEPROM";
            this.chkReadEEPROM.Size = new System.Drawing.Size(148, 17);
            this.chkReadEEPROM.TabIndex = 5;
            this.chkReadEEPROM.Text = "Read EEPROM Complete";
            this.chkReadEEPROM.UseVisualStyleBackColor = true;
            this.chkReadEEPROM.CheckedChanged += new System.EventHandler(this.chkReadEEPROM_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(379, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "No. of Bytes";
            // 
            // txtNoofBytes
            // 
            this.txtNoofBytes.Location = new System.Drawing.Point(450, 18);
            this.txtNoofBytes.MaxLength = 5;
            this.txtNoofBytes.Name = "txtNoofBytes";
            this.txtNoofBytes.Size = new System.Drawing.Size(71, 20);
            this.txtNoofBytes.TabIndex = 3;
            this.txtNoofBytes.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNoofBytes_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(169, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Address (in Hex) From";
            // 
            // txtstartAdd
            // 
            this.txtstartAdd.Location = new System.Drawing.Point(285, 18);
            this.txtstartAdd.MaxLength = 4;
            this.txtstartAdd.Name = "txtstartAdd";
            this.txtstartAdd.Size = new System.Drawing.Size(71, 20);
            this.txtstartAdd.TabIndex = 1;
            this.txtstartAdd.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtstartAdd_KeyPress);
            // 
            // ts_ActionControl
            // 
            this.ts_ActionControl.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ts_ActionControl.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ts_ActionControl.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblRead,
            this.toolStripSeparator7,
            this.btnWrite,
            this.toolStripSeparator3,
            this.lblHold,
            this.toolStripSeparator2,
            this.lblExport,
            this.toolStripSeparator1,
            this.lblClose});
            this.ts_ActionControl.Location = new System.Drawing.Point(0, 0);
            this.ts_ActionControl.Name = "ts_ActionControl";
            this.ts_ActionControl.Size = new System.Drawing.Size(835, 25);
            this.ts_ActionControl.TabIndex = 20;
            this.ts_ActionControl.Text = "toolStrip1";
            // 
            // lblRead
            // 
            this.lblRead.Name = "lblRead";
            this.lblRead.Size = new System.Drawing.Size(38, 22);
            this.lblRead.Text = "Read";
            this.lblRead.Click += new System.EventHandler(this.lblRead_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(6, 25);
            // 
            // btnWrite
            // 
            this.btnWrite.Name = "btnWrite";
            this.btnWrite.Size = new System.Drawing.Size(39, 22);
            this.btnWrite.Text = "Write";
            this.btnWrite.Click += new System.EventHandler(this.btnWrite_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // lblHold
            // 
            this.lblHold.Name = "lblHold";
            this.lblHold.Size = new System.Drawing.Size(36, 22);
            this.lblHold.Text = "Hold";
            this.lblHold.Click += new System.EventHandler(this.lblHold_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // lblExport
            // 
            this.lblExport.Name = "lblExport";
            this.lblExport.Size = new System.Drawing.Size(35, 22);
            this.lblExport.Text = "Save";
            this.lblExport.Click += new System.EventHandler(this.lblExport_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // lblClose
            // 
            this.lblClose.Name = "lblClose";
            this.lblClose.Size = new System.Drawing.Size(40, 22);
            this.lblClose.Text = "Close";
            this.lblClose.Click += new System.EventHandler(this.lblClose_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblstatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 456);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(835, 22);
            this.statusStrip1.TabIndex = 21;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblstatus
            // 
            this.lblstatus.Name = "lblstatus";
            this.lblstatus.Size = new System.Drawing.Size(51, 17);
            this.lblstatus.Text = "lblstatus";
            // 
            // frmReadEEPROM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(835, 478);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.ts_ActionControl);
            this.Controls.Add(this.grpconfigEEPROM);
            this.Controls.Add(this.groupBox1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReadEEPROM";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Read/Write EEPROM";
            this.Load += new System.EventHandler(this.frmReadEEPROM_Load);
            this.groupBox1.ResumeLayout(false);
            this.grpconfigEEPROM.ResumeLayout(false);
            this.grpconfigEEPROM.PerformLayout();
            this.ts_ActionControl.ResumeLayout(false);
            this.ts_ActionControl.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListBox lstDisplay;
        private System.Windows.Forms.GroupBox grpconfigEEPROM;
        private System.Windows.Forms.CheckBox chkReadEEPROM;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNoofBytes;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtstartAdd;
        private System.Windows.Forms.ToolStrip ts_ActionControl;
        private System.Windows.Forms.ToolStripLabel lblRead;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripLabel lblExport;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel lblClose;
        private System.Windows.Forms.ToolStripLabel lblHold;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblstatus;
        private System.Windows.Forms.ToolStripLabel btnWrite;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtInputBytes;
    }
}