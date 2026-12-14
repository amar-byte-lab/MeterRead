namespace APP_3Phase
{
    partial class frmBillingDataReadout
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ts_ActionControl = new System.Windows.Forms.ToolStrip();
            this.lblCaptureobject = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.lblReadData = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.lblExport = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lblClose = new System.Windows.Forms.ToolStripLabel();
            this.dgvBillingProfile = new System.Windows.Forms.DataGridView();
            this.SNO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ClassID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OBISCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Attribute = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ParameterName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpcontrol = new System.Windows.Forms.GroupBox();
            this.rdBtnReadComplete = new System.Windows.Forms.RadioButton();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbBoxFrom = new System.Windows.Forms.ComboBox();
            this.rdBtnReadLast = new System.Windows.Forms.RadioButton();
            this.cmbBoxTo = new System.Windows.Forms.ComboBox();
            this.cmbBoxLastFrom = new System.Windows.Forms.ComboBox();
            this.rdBtnReadBetween = new System.Windows.Forms.RadioButton();
            this.ts_ActionControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBillingProfile)).BeginInit();
            this.grpcontrol.SuspendLayout();
            this.SuspendLayout();
            // 
            // ts_ActionControl
            // 
            this.ts_ActionControl.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ts_ActionControl.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ts_ActionControl.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblCaptureobject,
            this.toolStripSeparator7,
            this.lblReadData,
            this.toolStripSeparator8,
            this.lblExport,
            this.toolStripSeparator1,
            this.lblClose});
            this.ts_ActionControl.Location = new System.Drawing.Point(0, 0);
            this.ts_ActionControl.Name = "ts_ActionControl";
            this.ts_ActionControl.Size = new System.Drawing.Size(939, 25);
            this.ts_ActionControl.TabIndex = 17;
            this.ts_ActionControl.Text = "toolStrip1";
            // 
            // lblCaptureobject
            // 
            this.lblCaptureobject.Name = "lblCaptureobject";
            this.lblCaptureobject.Size = new System.Drawing.Size(96, 22);
            this.lblCaptureobject.Text = "Capture Object";
            this.lblCaptureobject.Click += new System.EventHandler(this.lblCaptureobject_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(6, 25);
            // 
            // lblReadData
            // 
            this.lblReadData.Name = "lblReadData";
            this.lblReadData.Size = new System.Drawing.Size(69, 22);
            this.lblReadData.Text = "Read Data";
            this.lblReadData.Click += new System.EventHandler(this.lblReadData_Click);
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(6, 25);
            // 
            // lblExport
            // 
            this.lblExport.Name = "lblExport";
            this.lblExport.Size = new System.Drawing.Size(46, 22);
            this.lblExport.Text = "Export";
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
            // dgvBillingProfile
            // 
            this.dgvBillingProfile.AllowUserToAddRows = false;
            this.dgvBillingProfile.AllowUserToDeleteRows = false;
            this.dgvBillingProfile.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Cornsilk;
            this.dgvBillingProfile.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvBillingProfile.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvBillingProfile.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBillingProfile.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SNO,
            this.ClassID,
            this.OBISCode,
            this.Attribute,
            this.ParameterName});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.InactiveCaption;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBillingProfile.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvBillingProfile.Location = new System.Drawing.Point(12, 93);
            this.dgvBillingProfile.Name = "dgvBillingProfile";
            this.dgvBillingProfile.ReadOnly = true;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.AliceBlue;
            this.dgvBillingProfile.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvBillingProfile.Size = new System.Drawing.Size(919, 421);
            this.dgvBillingProfile.TabIndex = 19;
            // 
            // SNO
            // 
            this.SNO.HeaderText = "S.No.";
            this.SNO.Name = "SNO";
            this.SNO.ReadOnly = true;
            this.SNO.Width = 59;
            // 
            // ClassID
            // 
            this.ClassID.HeaderText = "Class ID";
            this.ClassID.Name = "ClassID";
            this.ClassID.ReadOnly = true;
            this.ClassID.Width = 66;
            // 
            // OBISCode
            // 
            this.OBISCode.HeaderText = "OBIS Code";
            this.OBISCode.Name = "OBISCode";
            this.OBISCode.ReadOnly = true;
            this.OBISCode.Width = 79;
            // 
            // Attribute
            // 
            this.Attribute.HeaderText = "Attribute";
            this.Attribute.Name = "Attribute";
            this.Attribute.ReadOnly = true;
            this.Attribute.Width = 71;
            // 
            // ParameterName
            // 
            this.ParameterName.HeaderText = "Parameter Name";
            this.ParameterName.Name = "ParameterName";
            this.ParameterName.ReadOnly = true;
            this.ParameterName.Width = 102;
            // 
            // grpcontrol
            // 
            this.grpcontrol.Controls.Add(this.rdBtnReadComplete);
            this.grpcontrol.Controls.Add(this.label4);
            this.grpcontrol.Controls.Add(this.cmbBoxFrom);
            this.grpcontrol.Controls.Add(this.rdBtnReadLast);
            this.grpcontrol.Controls.Add(this.cmbBoxTo);
            this.grpcontrol.Controls.Add(this.cmbBoxLastFrom);
            this.grpcontrol.Controls.Add(this.rdBtnReadBetween);
            this.grpcontrol.Location = new System.Drawing.Point(12, 28);
            this.grpcontrol.Name = "grpcontrol";
            this.grpcontrol.Size = new System.Drawing.Size(919, 59);
            this.grpcontrol.TabIndex = 18;
            this.grpcontrol.TabStop = false;
            // 
            // rdBtnReadComplete
            // 
            this.rdBtnReadComplete.AutoSize = true;
            this.rdBtnReadComplete.Checked = true;
            this.rdBtnReadComplete.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdBtnReadComplete.Location = new System.Drawing.Point(86, 21);
            this.rdBtnReadComplete.Name = "rdBtnReadComplete";
            this.rdBtnReadComplete.Size = new System.Drawing.Size(110, 17);
            this.rdBtnReadComplete.TabIndex = 9;
            this.rdBtnReadComplete.TabStop = true;
            this.rdBtnReadComplete.Text = "Read complete";
            this.rdBtnReadComplete.UseVisualStyleBackColor = true;
            this.rdBtnReadComplete.Click += new System.EventHandler(this.rdBtnReadComplete_Click);
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(706, 21);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(20, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "To";
            // 
            // cmbBoxFrom
            // 
            this.cmbBoxFrom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbBoxFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBoxFrom.FormattingEnabled = true;
            this.cmbBoxFrom.Items.AddRange(new object[] {
            "Oldest",
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12"});
            this.cmbBoxFrom.Location = new System.Drawing.Point(633, 19);
            this.cmbBoxFrom.Name = "cmbBoxFrom";
            this.cmbBoxFrom.Size = new System.Drawing.Size(71, 21);
            this.cmbBoxFrom.TabIndex = 13;
            // 
            // rdBtnReadLast
            // 
            this.rdBtnReadLast.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdBtnReadLast.AutoSize = true;
            this.rdBtnReadLast.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdBtnReadLast.Location = new System.Drawing.Point(221, 19);
            this.rdBtnReadLast.Name = "rdBtnReadLast";
            this.rdBtnReadLast.Size = new System.Drawing.Size(123, 17);
            this.rdBtnReadLast.TabIndex = 10;
            this.rdBtnReadLast.TabStop = true;
            this.rdBtnReadLast.Text = "Read Profile Last";
            this.rdBtnReadLast.UseVisualStyleBackColor = true;
            this.rdBtnReadLast.Click += new System.EventHandler(this.rdBtnReadLast_Click);
            // 
            // cmbBoxTo
            // 
            this.cmbBoxTo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbBoxTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBoxTo.FormattingEnabled = true;
            this.cmbBoxTo.Items.AddRange(new object[] {
            "Oldest",
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12"});
            this.cmbBoxTo.Location = new System.Drawing.Point(732, 19);
            this.cmbBoxTo.Name = "cmbBoxTo";
            this.cmbBoxTo.Size = new System.Drawing.Size(71, 21);
            this.cmbBoxTo.TabIndex = 15;
            // 
            // cmbBoxLastFrom
            // 
            this.cmbBoxLastFrom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbBoxLastFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBoxLastFrom.FormattingEnabled = true;
            this.cmbBoxLastFrom.Items.AddRange(new object[] {
            "Oldest",
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12"});
            this.cmbBoxLastFrom.Location = new System.Drawing.Point(381, 18);
            this.cmbBoxLastFrom.Name = "cmbBoxLastFrom";
            this.cmbBoxLastFrom.Size = new System.Drawing.Size(73, 21);
            this.cmbBoxLastFrom.TabIndex = 14;
            // 
            // rdBtnReadBetween
            // 
            this.rdBtnReadBetween.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdBtnReadBetween.AutoSize = true;
            this.rdBtnReadBetween.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdBtnReadBetween.Location = new System.Drawing.Point(481, 19);
            this.rdBtnReadBetween.Name = "rdBtnReadBetween";
            this.rdBtnReadBetween.Size = new System.Drawing.Size(146, 17);
            this.rdBtnReadBetween.TabIndex = 12;
            this.rdBtnReadBetween.TabStop = true;
            this.rdBtnReadBetween.Text = "Read Profile By Entry";
            this.rdBtnReadBetween.UseVisualStyleBackColor = true;
            this.rdBtnReadBetween.Click += new System.EventHandler(this.rdBtnReadBetween_Click);
            // 
            // frmBillingDataReadout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(939, 525);
            this.Controls.Add(this.dgvBillingProfile);
            this.Controls.Add(this.grpcontrol);
            this.Controls.Add(this.ts_ActionControl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBillingDataReadout";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Billing Data Readout";
            this.Load += new System.EventHandler(this.BillingProfileReadout_Load);
            this.ts_ActionControl.ResumeLayout(false);
            this.ts_ActionControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBillingProfile)).EndInit();
            this.grpcontrol.ResumeLayout(false);
            this.grpcontrol.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip ts_ActionControl;
        private System.Windows.Forms.ToolStripLabel lblCaptureobject;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripLabel lblReadData;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripLabel lblExport;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel lblClose;
        private System.Windows.Forms.DataGridView dgvBillingProfile;
        private System.Windows.Forms.DataGridViewTextBoxColumn SNO;
        private System.Windows.Forms.DataGridViewTextBoxColumn ClassID;
        private System.Windows.Forms.DataGridViewTextBoxColumn OBISCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn Attribute;
        private System.Windows.Forms.DataGridViewTextBoxColumn ParameterName;
        private System.Windows.Forms.GroupBox grpcontrol;
        private System.Windows.Forms.RadioButton rdBtnReadComplete;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbBoxFrom;
        private System.Windows.Forms.RadioButton rdBtnReadLast;
        private System.Windows.Forms.ComboBox cmbBoxTo;
        private System.Windows.Forms.ComboBox cmbBoxLastFrom;
        private System.Windows.Forms.RadioButton rdBtnReadBetween;


    }
}