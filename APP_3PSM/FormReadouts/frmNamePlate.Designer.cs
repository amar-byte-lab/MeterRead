namespace APP_3Phase
{
    partial class frmNamePlate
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
            this.ts_ActionControl = new System.Windows.Forms.ToolStrip();
            this.lblReadData = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.lblExport = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lblClose = new System.Windows.Forms.ToolStripLabel();
            this.dgvNamePlateProfile = new System.Windows.Forms.DataGridView();
            this.colSNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClass = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colObis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAttribute = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colParameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.scale = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.unit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ts_ActionControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNamePlateProfile)).BeginInit();
            this.SuspendLayout();
            // 
            // ts_ActionControl
            // 
            this.ts_ActionControl.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ts_ActionControl.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ts_ActionControl.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblReadData,
            this.toolStripSeparator8,
            this.lblExport,
            this.toolStripSeparator1,
            this.lblClose});
            this.ts_ActionControl.Location = new System.Drawing.Point(0, 0);
            this.ts_ActionControl.Name = "ts_ActionControl";
            this.ts_ActionControl.Size = new System.Drawing.Size(920, 25);
            this.ts_ActionControl.TabIndex = 20;
            this.ts_ActionControl.Text = "toolStrip1";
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
            // dgvNamePlateProfile
            // 
            this.dgvNamePlateProfile.AllowUserToAddRows = false;
            this.dgvNamePlateProfile.AllowUserToDeleteRows = false;
            this.dgvNamePlateProfile.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Cornsilk;
            this.dgvNamePlateProfile.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvNamePlateProfile.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSNo,
            this.colClass,
            this.colObis,
            this.colAttribute,
            this.colParameter,
            this.colValue,
            this.scale,
            this.unit});
            this.dgvNamePlateProfile.Location = new System.Drawing.Point(12, 28);
            this.dgvNamePlateProfile.Name = "dgvNamePlateProfile";
            this.dgvNamePlateProfile.ReadOnly = true;
            this.dgvNamePlateProfile.Size = new System.Drawing.Size(899, 488);
            this.dgvNamePlateProfile.TabIndex = 21;
            // 
            // colSNo
            // 
            this.colSNo.HeaderText = "S.No.";
            this.colSNo.Name = "colSNo";
            this.colSNo.ReadOnly = true;
            this.colSNo.Width = 40;
            // 
            // colClass
            // 
            this.colClass.HeaderText = "Class ID";
            this.colClass.Name = "colClass";
            this.colClass.ReadOnly = true;
            this.colClass.Width = 55;
            // 
            // colObis
            // 
            this.colObis.HeaderText = "OBIS Code";
            this.colObis.Name = "colObis";
            this.colObis.ReadOnly = true;
            this.colObis.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colObis.Width = 120;
            // 
            // colAttribute
            // 
            this.colAttribute.HeaderText = "Attribute";
            this.colAttribute.Name = "colAttribute";
            this.colAttribute.ReadOnly = true;
            this.colAttribute.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colAttribute.Width = 60;
            // 
            // colParameter
            // 
            this.colParameter.HeaderText = "Parameter Name";
            this.colParameter.Name = "colParameter";
            this.colParameter.ReadOnly = true;
            this.colParameter.Width = 400;
            // 
            // colValue
            // 
            this.colValue.HeaderText = "Value";
            this.colValue.Name = "colValue";
            this.colValue.ReadOnly = true;
            this.colValue.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colValue.Width = 150;
            // 
            // scale
            // 
            this.scale.HeaderText = "Scale";
            this.scale.Name = "scale";
            this.scale.ReadOnly = true;
            this.scale.Visible = false;
            // 
            // unit
            // 
            this.unit.HeaderText = "Unit";
            this.unit.Name = "unit";
            this.unit.ReadOnly = true;
            this.unit.Visible = false;
            // 
            // frmNamePlate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 529);
            this.Controls.Add(this.dgvNamePlateProfile);
            this.Controls.Add(this.ts_ActionControl);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmNamePlate";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Name Plate";
            this.Load += new System.EventHandler(this.frmNamePlate_Load);
            this.ts_ActionControl.ResumeLayout(false);
            this.ts_ActionControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNamePlateProfile)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip ts_ActionControl;
        private System.Windows.Forms.ToolStripLabel lblReadData;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripLabel lblExport;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel lblClose;
        private System.Windows.Forms.DataGridView dgvNamePlateProfile;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClass;
        private System.Windows.Forms.DataGridViewTextBoxColumn colObis;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAttribute;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParameter;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn scale;
        private System.Windows.Forms.DataGridViewTextBoxColumn unit;
    }
}