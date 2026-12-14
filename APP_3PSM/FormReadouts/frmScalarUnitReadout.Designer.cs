namespace APP_3Phase
{
    partial class frmScalarUnitReadout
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ts_ActionControl = new System.Windows.Forms.ToolStrip();
            this.cmbBoxScalarUnit = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lblCaptureobject = new System.Windows.Forms.ToolStripLabel();
            this.tssReadScalar = new System.Windows.Forms.ToolStripSeparator();
            this.lblReadData = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.lblClose = new System.Windows.Forms.ToolStripLabel();
            this.dgvInstantScalar = new System.Windows.Forms.DataGridView();
            this.colSNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClass = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colObis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAttribute = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colParameterName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colScale = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ts_ActionControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInstantScalar)).BeginInit();
            this.SuspendLayout();
            // 
            // ts_ActionControl
            // 
            this.ts_ActionControl.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ts_ActionControl.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ts_ActionControl.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmbBoxScalarUnit,
            this.toolStripSeparator1,
            this.lblCaptureobject,
            this.tssReadScalar,
            this.lblReadData,
            this.toolStripSeparator8,
            this.lblClose});
            this.ts_ActionControl.Location = new System.Drawing.Point(0, 0);
            this.ts_ActionControl.Name = "ts_ActionControl";
            this.ts_ActionControl.Size = new System.Drawing.Size(947, 25);
            this.ts_ActionControl.TabIndex = 18;
            this.ts_ActionControl.Text = "toolStrip1";
            // 
            // cmbBoxScalarUnit
            // 
            this.cmbBoxScalarUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBoxScalarUnit.Items.AddRange(new object[] {
            "Instantaneous Profile",
            "Billing Profile",
            "Tamper Profile",
            "Load Survey Profile",
            "Daily Profile",
            "Load Switch Profile",
            "Utility Specific Events",
            "Accuracy Check",
            "Phasor Profile",
            "HR Profile"});
            this.cmbBoxScalarUnit.Name = "cmbBoxScalarUnit";
            this.cmbBoxScalarUnit.Size = new System.Drawing.Size(160, 25);
            this.cmbBoxScalarUnit.SelectedIndexChanged += new System.EventHandler(this.cmbBoxScalarUnit_SelectedIndexChanged);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // lblCaptureobject
            // 
            this.lblCaptureobject.Name = "lblCaptureobject";
            this.lblCaptureobject.Size = new System.Drawing.Size(96, 22);
            this.lblCaptureobject.Text = "Capture Object";
            this.lblCaptureobject.Click += new System.EventHandler(this.lblCaptureobject_Click);
            // 
            // tssReadScalar
            // 
            this.tssReadScalar.Name = "tssReadScalar";
            this.tssReadScalar.Size = new System.Drawing.Size(6, 25);
            // 
            // lblReadData
            // 
            this.lblReadData.Name = "lblReadData";
            this.lblReadData.Size = new System.Drawing.Size(118, 22);
            this.lblReadData.Text = "Read Scalar && Unit";
            this.lblReadData.Click += new System.EventHandler(this.lblReadData_Click);
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(6, 25);
            // 
            // lblClose
            // 
            this.lblClose.Name = "lblClose";
            this.lblClose.Size = new System.Drawing.Size(40, 22);
            this.lblClose.Text = "Close";
            this.lblClose.Click += new System.EventHandler(this.lblClose_Click);
            // 
            // dgvInstantScalar
            // 
            this.dgvInstantScalar.AllowUserToAddRows = false;
            this.dgvInstantScalar.AllowUserToDeleteRows = false;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.Cornsilk;
            this.dgvInstantScalar.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvInstantScalar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSNo,
            this.colClass,
            this.colObis,
            this.colAttribute,
            this.colParameterName,
            this.colScale,
            this.colUnit});
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvInstantScalar.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgvInstantScalar.Location = new System.Drawing.Point(12, 34);
            this.dgvInstantScalar.Name = "dgvInstantScalar";
            this.dgvInstantScalar.ReadOnly = true;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.AliceBlue;
            this.dgvInstantScalar.RowsDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvInstantScalar.Size = new System.Drawing.Size(925, 481);
            this.dgvInstantScalar.TabIndex = 19;
            // 
            // colSNo
            // 
            this.colSNo.HeaderText = "S.No.";
            this.colSNo.Name = "colSNo";
            this.colSNo.ReadOnly = true;
            this.colSNo.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colSNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSNo.Width = 70;
            // 
            // colClass
            // 
            this.colClass.HeaderText = "Class ID";
            this.colClass.Name = "colClass";
            this.colClass.ReadOnly = true;
            this.colClass.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colClass.Width = 75;
            // 
            // colObis
            // 
            this.colObis.HeaderText = "OBIS Code";
            this.colObis.Name = "colObis";
            this.colObis.ReadOnly = true;
            this.colObis.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colObis.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colObis.Width = 120;
            // 
            // colAttribute
            // 
            this.colAttribute.HeaderText = "Attribute";
            this.colAttribute.Name = "colAttribute";
            this.colAttribute.ReadOnly = true;
            this.colAttribute.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colAttribute.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colAttribute.Width = 80;
            // 
            // colParameterName
            // 
            this.colParameterName.HeaderText = "Parameter Name";
            this.colParameterName.Name = "colParameterName";
            this.colParameterName.ReadOnly = true;
            this.colParameterName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colParameterName.Width = 360;
            // 
            // colScale
            // 
            this.colScale.HeaderText = "Scale";
            this.colScale.Name = "colScale";
            this.colScale.ReadOnly = true;
            this.colScale.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colScale.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colScale.Width = 65;
            // 
            // colUnit
            // 
            this.colUnit.HeaderText = "Unit";
            this.colUnit.Name = "colUnit";
            this.colUnit.ReadOnly = true;
            this.colUnit.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colUnit.Width = 80;
            // 
            // frmScalarUnitReadout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(947, 525);
            this.Controls.Add(this.dgvInstantScalar);
            this.Controls.Add(this.ts_ActionControl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmScalarUnitReadout";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Read Scalar & Unit";
            this.Load += new System.EventHandler(this.ScalarUnitReadOut_Load);
            this.ts_ActionControl.ResumeLayout(false);
            this.ts_ActionControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInstantScalar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip ts_ActionControl;
        private System.Windows.Forms.ToolStripComboBox cmbBoxScalarUnit;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel lblCaptureobject;
        private System.Windows.Forms.ToolStripSeparator tssReadScalar;
        private System.Windows.Forms.ToolStripLabel lblReadData;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripLabel lblClose;
        private System.Windows.Forms.DataGridView dgvInstantScalar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClass;
        private System.Windows.Forms.DataGridViewTextBoxColumn colObis;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAttribute;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParameterName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScale;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit;
    }
}