namespace App_1Phase
{
    partial class frmReadoutCommand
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
            this.grpReadoutCommand = new System.Windows.Forms.GroupBox();
            this.lstDataValue = new System.Windows.Forms.ListBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cmbCmdType = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtRangeorEntryCommandBytes = new System.Windows.Forms.TextBox();
            this.cmbSelectpr = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtParaLength = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtDataType = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtAttributeID = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtOBIS6 = new System.Windows.Forms.TextBox();
            this.txtOBIS5 = new System.Windows.Forms.TextBox();
            this.txtOBIS4 = new System.Windows.Forms.TextBox();
            this.txtOBIS3 = new System.Windows.Forms.TextBox();
            this.txtOBIS2 = new System.Windows.Forms.TextBox();
            this.txtOBIS1 = new System.Windows.Forms.TextBox();
            this.txtClassID = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.ts_ActionControl = new System.Windows.Forms.ToolStrip();
            this.btnReadCommand = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.btnWriteCommand = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.BtnClearOP = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lblClose = new System.Windows.Forms.ToolStripLabel();
            this.grpReadoutCommand.SuspendLayout();
            this.panel1.SuspendLayout();
            this.ts_ActionControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpReadoutCommand
            // 
            this.grpReadoutCommand.Controls.Add(this.lstDataValue);
            this.grpReadoutCommand.Controls.Add(this.label9);
            this.grpReadoutCommand.Controls.Add(this.cmbCmdType);
            this.grpReadoutCommand.Controls.Add(this.label8);
            this.grpReadoutCommand.Controls.Add(this.label7);
            this.grpReadoutCommand.Controls.Add(this.txtRangeorEntryCommandBytes);
            this.grpReadoutCommand.Controls.Add(this.cmbSelectpr);
            this.grpReadoutCommand.Controls.Add(this.label4);
            this.grpReadoutCommand.Controls.Add(this.txtParaLength);
            this.grpReadoutCommand.Controls.Add(this.label6);
            this.grpReadoutCommand.Controls.Add(this.txtDataType);
            this.grpReadoutCommand.Controls.Add(this.label5);
            this.grpReadoutCommand.Controls.Add(this.txtAttributeID);
            this.grpReadoutCommand.Controls.Add(this.panel1);
            this.grpReadoutCommand.Controls.Add(this.txtClassID);
            this.grpReadoutCommand.Controls.Add(this.label3);
            this.grpReadoutCommand.Controls.Add(this.label2);
            this.grpReadoutCommand.Controls.Add(this.label1);
            this.grpReadoutCommand.Location = new System.Drawing.Point(1, 28);
            this.grpReadoutCommand.Name = "grpReadoutCommand";
            this.grpReadoutCommand.Size = new System.Drawing.Size(728, 414);
            this.grpReadoutCommand.TabIndex = 11;
            this.grpReadoutCommand.TabStop = false;
            this.grpReadoutCommand.Text = "All Inputs in 2 Digit HEX format only";
            // 
            // lstDataValue
            // 
            this.lstDataValue.ForeColor = System.Drawing.Color.Maroon;
            this.lstDataValue.FormattingEnabled = true;
            this.lstDataValue.HorizontalScrollbar = true;
            this.lstDataValue.Location = new System.Drawing.Point(5, 140);
            this.lstDataValue.Name = "lstDataValue";
            this.lstDataValue.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lstDataValue.Size = new System.Drawing.Size(714, 264);
            this.lstDataValue.TabIndex = 30;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(6, 124);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(68, 13);
            this.label9.TabIndex = 29;
            this.label9.Text = "Output Bytes";
            // 
            // cmbCmdType
            // 
            this.cmbCmdType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCmdType.FormattingEnabled = true;
            this.cmbCmdType.Items.AddRange(new object[] {
            "Get Request Normal",
            "Set Request Normal",
            "Get Request Block",
            "Set Request Block",
            "Action Request Normal",
            "Action Request FirstBlock",
            "Action Request pBlock"});
            this.cmbCmdType.Location = new System.Drawing.Point(400, 37);
            this.cmbCmdType.Name = "cmbCmdType";
            this.cmbCmdType.Size = new System.Drawing.Size(150, 21);
            this.cmbCmdType.TabIndex = 28;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(425, 17);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(109, 13);
            this.label8.TabIndex = 27;
            this.label8.Text = "Write Command Type";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 66);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(182, 13);
            this.label7.TabIndex = 26;
            this.label7.Text = "Input Command Bytes (in 2 Digit Hex)";
            // 
            // txtRangeorEntryCommandBytes
            // 
            this.txtRangeorEntryCommandBytes.Location = new System.Drawing.Point(9, 82);
            this.txtRangeorEntryCommandBytes.Multiline = true;
            this.txtRangeorEntryCommandBytes.Name = "txtRangeorEntryCommandBytes";
            this.txtRangeorEntryCommandBytes.Size = new System.Drawing.Size(710, 39);
            this.txtRangeorEntryCommandBytes.TabIndex = 25;
            // 
            // cmbSelectpr
            // 
            this.cmbSelectpr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSelectpr.FormattingEnabled = true;
            this.cmbSelectpr.Items.AddRange(new object[] {
            "Null_descriptor",
            "Range_descriptor",
            "Entry_descriptor"});
            this.cmbSelectpr.Location = new System.Drawing.Point(556, 37);
            this.cmbSelectpr.Name = "cmbSelectpr";
            this.cmbSelectpr.Size = new System.Drawing.Size(150, 21);
            this.cmbSelectpr.TabIndex = 24;
            this.cmbSelectpr.SelectedIndexChanged += new System.EventHandler(this.cmbSelectpr_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(579, 16);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 13);
            this.label4.TabIndex = 22;
            this.label4.Text = "Access Selector";
            // 
            // txtParaLength
            // 
            this.txtParaLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtParaLength.Location = new System.Drawing.Point(350, 37);
            this.txtParaLength.MaxLength = 2;
            this.txtParaLength.Name = "txtParaLength";
            this.txtParaLength.Size = new System.Drawing.Size(44, 22);
            this.txtParaLength.TabIndex = 21;
            this.txtParaLength.Text = "0C";
            this.txtParaLength.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtParaLength_KeyPress);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(355, 17);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(40, 13);
            this.label6.TabIndex = 20;
            this.label6.Text = "Length";
            // 
            // txtDataType
            // 
            this.txtDataType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDataType.Location = new System.Drawing.Point(300, 37);
            this.txtDataType.MaxLength = 2;
            this.txtDataType.Name = "txtDataType";
            this.txtDataType.Size = new System.Drawing.Size(44, 22);
            this.txtDataType.TabIndex = 19;
            this.txtDataType.Text = "09";
            this.txtDataType.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDataType_KeyPress);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(292, 17);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(57, 13);
            this.label5.TabIndex = 18;
            this.label5.Text = "Data Type";
            // 
            // txtAttributeID
            // 
            this.txtAttributeID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAttributeID.Location = new System.Drawing.Point(250, 37);
            this.txtAttributeID.MaxLength = 2;
            this.txtAttributeID.Name = "txtAttributeID";
            this.txtAttributeID.Size = new System.Drawing.Size(44, 22);
            this.txtAttributeID.TabIndex = 1;
            this.txtAttributeID.Text = "02";
            this.txtAttributeID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAttributeID_KeyPress);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.txtOBIS6);
            this.panel1.Controls.Add(this.txtOBIS5);
            this.panel1.Controls.Add(this.txtOBIS4);
            this.panel1.Controls.Add(this.txtOBIS3);
            this.panel1.Controls.Add(this.txtOBIS2);
            this.panel1.Controls.Add(this.txtOBIS1);
            this.panel1.Location = new System.Drawing.Point(54, 32);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(187, 31);
            this.panel1.TabIndex = 12;
            // 
            // txtOBIS6
            // 
            this.txtOBIS6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOBIS6.Location = new System.Drawing.Point(151, 3);
            this.txtOBIS6.MaxLength = 2;
            this.txtOBIS6.Name = "txtOBIS6";
            this.txtOBIS6.Size = new System.Drawing.Size(33, 24);
            this.txtOBIS6.TabIndex = 7;
            this.txtOBIS6.Text = "FF";
            this.txtOBIS6.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtOBIS6_KeyPress);
            // 
            // txtOBIS5
            // 
            this.txtOBIS5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOBIS5.Location = new System.Drawing.Point(122, 3);
            this.txtOBIS5.MaxLength = 2;
            this.txtOBIS5.Name = "txtOBIS5";
            this.txtOBIS5.Size = new System.Drawing.Size(33, 24);
            this.txtOBIS5.TabIndex = 6;
            this.txtOBIS5.Text = "00";
            this.txtOBIS5.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtOBIS5_KeyPress);
            // 
            // txtOBIS4
            // 
            this.txtOBIS4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOBIS4.Location = new System.Drawing.Point(93, 3);
            this.txtOBIS4.MaxLength = 2;
            this.txtOBIS4.Name = "txtOBIS4";
            this.txtOBIS4.Size = new System.Drawing.Size(33, 24);
            this.txtOBIS4.TabIndex = 5;
            this.txtOBIS4.Text = "00";
            this.txtOBIS4.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtOBIS4_KeyPress);
            // 
            // txtOBIS3
            // 
            this.txtOBIS3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOBIS3.Location = new System.Drawing.Point(64, 3);
            this.txtOBIS3.MaxLength = 2;
            this.txtOBIS3.Name = "txtOBIS3";
            this.txtOBIS3.Size = new System.Drawing.Size(33, 24);
            this.txtOBIS3.TabIndex = 4;
            this.txtOBIS3.Text = "01";
            this.txtOBIS3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtOBIS3_KeyPress);
            // 
            // txtOBIS2
            // 
            this.txtOBIS2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOBIS2.Location = new System.Drawing.Point(38, 3);
            this.txtOBIS2.MaxLength = 2;
            this.txtOBIS2.Name = "txtOBIS2";
            this.txtOBIS2.Size = new System.Drawing.Size(33, 24);
            this.txtOBIS2.TabIndex = 3;
            this.txtOBIS2.Text = "00";
            this.txtOBIS2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtOBIS2_KeyPress);
            // 
            // txtOBIS1
            // 
            this.txtOBIS1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOBIS1.Location = new System.Drawing.Point(9, 3);
            this.txtOBIS1.MaxLength = 2;
            this.txtOBIS1.Name = "txtOBIS1";
            this.txtOBIS1.Size = new System.Drawing.Size(33, 24);
            this.txtOBIS1.TabIndex = 2;
            this.txtOBIS1.Text = "00";
            this.txtOBIS1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtOBIS1_KeyPress);
            // 
            // txtClassID
            // 
            this.txtClassID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtClassID.Location = new System.Drawing.Point(9, 35);
            this.txtClassID.MaxLength = 2;
            this.txtClassID.Name = "txtClassID";
            this.txtClassID.Size = new System.Drawing.Size(44, 22);
            this.txtClassID.TabIndex = 0;
            this.txtClassID.Text = "08";
            this.txtClassID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtClassID_KeyPress);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(115, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "OBIS Code";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(245, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Attribute";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Class ID";
            // 
            // ts_ActionControl
            // 
            this.ts_ActionControl.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ts_ActionControl.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ts_ActionControl.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnReadCommand,
            this.toolStripSeparator7,
            this.btnWriteCommand,
            this.toolStripSeparator8,
            this.BtnClearOP,
            this.toolStripSeparator1,
            this.lblClose});
            this.ts_ActionControl.Location = new System.Drawing.Point(0, 0);
            this.ts_ActionControl.Name = "ts_ActionControl";
            this.ts_ActionControl.Size = new System.Drawing.Size(741, 25);
            this.ts_ActionControl.TabIndex = 20;
            this.ts_ActionControl.Text = "toolStrip1";
            // 
            // btnReadCommand
            // 
            this.btnReadCommand.Name = "btnReadCommand";
            this.btnReadCommand.Size = new System.Drawing.Size(38, 22);
            this.btnReadCommand.Text = "Read";
            this.btnReadCommand.ToolTipText = "Read Command";
            this.btnReadCommand.Click += new System.EventHandler(this.btnReadCommand_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(6, 25);
            // 
            // btnWriteCommand
            // 
            this.btnWriteCommand.Name = "btnWriteCommand";
            this.btnWriteCommand.Size = new System.Drawing.Size(39, 22);
            this.btnWriteCommand.Text = "Write";
            this.btnWriteCommand.ToolTipText = "Write Command";
            this.btnWriteCommand.Click += new System.EventHandler(this.btnWriteCommand_Click);
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(6, 25);
            // 
            // BtnClearOP
            // 
            this.BtnClearOP.Name = "BtnClearOP";
            this.BtnClearOP.Size = new System.Drawing.Size(38, 22);
            this.BtnClearOP.Text = "Clear";
            this.BtnClearOP.ToolTipText = "Clear Output Window";
            this.BtnClearOP.Click += new System.EventHandler(this.BtnClearOP_Click);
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
            // frmReadoutCommand
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(741, 448);
            this.Controls.Add(this.ts_ActionControl);
            this.Controls.Add(this.grpReadoutCommand);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReadoutCommand";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manual Data Read-Write Command";
            this.Load += new System.EventHandler(this.frmReadoutCommand_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmReadoutCommand_FormClosing);
            this.grpReadoutCommand.ResumeLayout(false);
            this.grpReadoutCommand.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ts_ActionControl.ResumeLayout(false);
            this.ts_ActionControl.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpReadoutCommand;
        private System.Windows.Forms.TextBox txtClassID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtOBIS1;
        private System.Windows.Forms.TextBox txtOBIS6;
        private System.Windows.Forms.TextBox txtOBIS5;
        private System.Windows.Forms.TextBox txtOBIS4;
        private System.Windows.Forms.TextBox txtOBIS3;
        private System.Windows.Forms.TextBox txtOBIS2;
        private System.Windows.Forms.TextBox txtAttributeID;
        private System.Windows.Forms.TextBox txtParaLength;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtDataType;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbSelectpr;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtRangeorEntryCommandBytes;
        private System.Windows.Forms.ComboBox cmbCmdType;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ListBox lstDataValue;
        private System.Windows.Forms.ToolStrip ts_ActionControl;
        private System.Windows.Forms.ToolStripLabel btnReadCommand;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripLabel btnWriteCommand;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripLabel BtnClearOP;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel lblClose;
    }
}