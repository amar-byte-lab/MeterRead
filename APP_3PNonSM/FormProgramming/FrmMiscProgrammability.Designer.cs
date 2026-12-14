namespace APP_3Phase_NonSmartMeter
{
    partial class MiscellaneousProgrammability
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
            this.tsConfiguration = new System.Windows.Forms.ToolStrip();
            this.lblWrite = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.lblRead = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lblClose = new System.Windows.Forms.ToolStripLabel();
            this.TreeViewExplorer = new System.Windows.Forms.TreeView();
            this.tabControlWriteCommand = new System.Windows.Forms.TabControl();
            this.tabPageMisParameters = new System.Windows.Forms.TabPage();
            this.label16 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.cmbmisParameterList = new System.Windows.Forms.ComboBox();
            this.cmbMisState = new System.Windows.Forms.ComboBox();
            this.tsConfiguration.SuspendLayout();
            this.tabControlWriteCommand.SuspendLayout();
            this.tabPageMisParameters.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // tsConfiguration
            // 
            this.tsConfiguration.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.tsConfiguration.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsConfiguration.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblWrite,
            this.toolStripSeparator5,
            this.lblRead,
            this.toolStripSeparator1,
            this.lblClose});
            this.tsConfiguration.Location = new System.Drawing.Point(0, 0);
            this.tsConfiguration.Name = "tsConfiguration";
            this.tsConfiguration.Size = new System.Drawing.Size(735, 25);
            this.tsConfiguration.TabIndex = 38;
            this.tsConfiguration.Text = "toolStrip1";
            // 
            // lblWrite
            // 
            this.lblWrite.Name = "lblWrite";
            this.lblWrite.Size = new System.Drawing.Size(39, 22);
            this.lblWrite.Text = "Write";
            this.lblWrite.ToolTipText = "Write Configuration Details To Meter";
            this.lblWrite.Click += new System.EventHandler(this.lblWrite_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(6, 25);
            // 
            // lblRead
            // 
            this.lblRead.Name = "lblRead";
            this.lblRead.Size = new System.Drawing.Size(38, 22);
            this.lblRead.Text = "Read";
            this.lblRead.Click += new System.EventHandler(this.lblRead_Click);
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
            // TreeViewExplorer
            // 
            this.TreeViewExplorer.FullRowSelect = true;
            this.TreeViewExplorer.HotTracking = true;
            this.TreeViewExplorer.Location = new System.Drawing.Point(12, 28);
            this.TreeViewExplorer.Name = "TreeViewExplorer";
            this.TreeViewExplorer.Size = new System.Drawing.Size(200, 377);
            this.TreeViewExplorer.TabIndex = 39;
            this.TreeViewExplorer.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TreeViewExplorer_AfterSelect);
            // 
            // tabControlWriteCommand
            // 
            this.tabControlWriteCommand.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.tabControlWriteCommand.Controls.Add(this.tabPageMisParameters);
            this.tabControlWriteCommand.Location = new System.Drawing.Point(218, 32);
            this.tabControlWriteCommand.Name = "tabControlWriteCommand";
            this.tabControlWriteCommand.SelectedIndex = 0;
            this.tabControlWriteCommand.Size = new System.Drawing.Size(501, 373);
            this.tabControlWriteCommand.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControlWriteCommand.TabIndex = 40;
            // 
            // tabPageMisParameters
            // 
            this.tabPageMisParameters.Controls.Add(this.label16);
            this.tabPageMisParameters.Controls.Add(this.groupBox4);
            this.tabPageMisParameters.Location = new System.Drawing.Point(4, 25);
            this.tabPageMisParameters.Name = "tabPageMisParameters";
            this.tabPageMisParameters.Size = new System.Drawing.Size(493, 344);
            this.tabPageMisParameters.TabIndex = 7;
            this.tabPageMisParameters.Text = "Mis. Parameters";
            this.tabPageMisParameters.UseVisualStyleBackColor = true;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.DarkRed;
            this.label16.Location = new System.Drawing.Point(139, 10);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(226, 16);
            this.label16.TabIndex = 42;
            this.label16.Text = "Mis. Programmable Parameters";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.cmbMisState);
            this.groupBox4.Controls.Add(this.cmbmisParameterList);
            this.groupBox4.ForeColor = System.Drawing.Color.Black;
            this.groupBox4.Location = new System.Drawing.Point(61, 116);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(370, 65);
            this.groupBox4.TabIndex = 1;
            this.groupBox4.TabStop = false;
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Un-Lock",
            "Lock"});
            this.comboBox1.Location = new System.Drawing.Point(49, 28);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(198, 21);
            this.comboBox1.TabIndex = 0;
            // 
            // cmbmisParameterList
            // 
            this.cmbmisParameterList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbmisParameterList.FormattingEnabled = true;
            this.cmbmisParameterList.Items.AddRange(new object[] {
            "KVAH SELECTION",
            "MANUAL BUTTON MD RESET ",
            "AUTO BILL",
            "SOFTWARE BILLING"});
            this.cmbmisParameterList.Location = new System.Drawing.Point(15, 28);
            this.cmbmisParameterList.Name = "cmbmisParameterList";
            this.cmbmisParameterList.Size = new System.Drawing.Size(192, 21);
            this.cmbmisParameterList.TabIndex = 0;
            // 
            // cmbMisState
            // 
            this.cmbMisState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMisState.FormattingEnabled = true;
            this.cmbMisState.Items.AddRange(new object[] {
            "Disable",
            "Enable"});
            this.cmbMisState.Location = new System.Drawing.Point(227, 28);
            this.cmbMisState.Name = "cmbMisState";
            this.cmbMisState.Size = new System.Drawing.Size(121, 21);
            this.cmbMisState.TabIndex = 1;
            // 
            // MiscellaneousProgrammability
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(735, 418);
            this.Controls.Add(this.tabControlWriteCommand);
            this.Controls.Add(this.TreeViewExplorer);
            this.Controls.Add(this.tsConfiguration);
            this.Name = "MiscellaneousProgrammability";
            this.Text = "Miscellaneous Programmability";
            this.Load += new System.EventHandler(this.FrmFieldProgrammability_Load);
            this.tsConfiguration.ResumeLayout(false);
            this.tsConfiguration.PerformLayout();
            this.tabControlWriteCommand.ResumeLayout(false);
            this.tabPageMisParameters.ResumeLayout(false);
            this.tabPageMisParameters.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip tsConfiguration;
        private System.Windows.Forms.ToolStripLabel lblWrite;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripLabel lblRead;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel lblClose;
        public System.Windows.Forms.TreeView TreeViewExplorer;
        private System.Windows.Forms.TabControl tabControlWriteCommand;
        private System.Windows.Forms.TabPage tabPageMisParameters;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ComboBox cmbMisState;
        private System.Windows.Forms.ComboBox cmbmisParameterList;
    }
}