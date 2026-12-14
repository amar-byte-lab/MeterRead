namespace APP_3Phase.FormReadouts
{
    partial class frmPhasor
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
            this.lngPhasorDiagram = new APP_3Phase.PhasorDiagram();
            this.phasorDataPacketStructure1 = new PhasorDataPacketStructure();
            this.btnStopPhasor = new System.Windows.Forms.Button();
            this.btnCancelPhasor = new System.Windows.Forms.Button();
            this.btnReadPhasor = new System.Windows.Forms.Button();
            this.lblPhasorData = new System.Windows.Forms.Label();
            this.lngPgrid = new APP_3Phase.LNGGridControl();
            this.dgvPhasorProfile = new System.Windows.Forms.DataGridView();
            this.colSNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClass = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colObis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAttribute = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colParameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.phasorDataPacketStructure1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhasorProfile)).BeginInit();
            this.SuspendLayout();
            // 
            // lngPhasorDiagram
            // 
            this.lngPhasorDiagram.BackColor = System.Drawing.Color.Transparent;
            this.lngPhasorDiagram.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lngPhasorDiagram.Location = new System.Drawing.Point(12, 51);
            this.lngPhasorDiagram.Name = "lngPhasorDiagram";
            this.lngPhasorDiagram.PhasorData = null;
            this.lngPhasorDiagram.PhasorDataset = null;
            this.lngPhasorDiagram.Size = new System.Drawing.Size(481, 375);
            this.lngPhasorDiagram.TabIndex = 0;
            // 
            // phasorDataPacketStructure1
            // 
            this.phasorDataPacketStructure1.DataSetName = "PhasorDataPacketStructure";
            this.phasorDataPacketStructure1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // btnStopPhasor
            // 
            this.btnStopPhasor.Enabled = false;
            this.btnStopPhasor.Location = new System.Drawing.Point(162, 3);
            this.btnStopPhasor.Name = "btnStopPhasor";
            this.btnStopPhasor.Size = new System.Drawing.Size(83, 29);
            this.btnStopPhasor.TabIndex = 19;
            this.btnStopPhasor.Text = "Hold";
            this.btnStopPhasor.UseVisualStyleBackColor = true;
            this.btnStopPhasor.Click += new System.EventHandler(this.btnStopPhasor_Click);
            // 
            // btnCancelPhasor
            // 
            this.btnCancelPhasor.Location = new System.Drawing.Point(251, 3);
            this.btnCancelPhasor.Name = "btnCancelPhasor";
            this.btnCancelPhasor.Size = new System.Drawing.Size(83, 29);
            this.btnCancelPhasor.TabIndex = 18;
            this.btnCancelPhasor.Text = "Cancel";
            this.btnCancelPhasor.UseVisualStyleBackColor = true;
            this.btnCancelPhasor.Click += new System.EventHandler(this.btnCancelPhasor_Click);
            // 
            // btnReadPhasor
            // 
            this.btnReadPhasor.Location = new System.Drawing.Point(73, 3);
            this.btnReadPhasor.Name = "btnReadPhasor";
            this.btnReadPhasor.Size = new System.Drawing.Size(83, 29);
            this.btnReadPhasor.TabIndex = 17;
            this.btnReadPhasor.Text = "Read Data";
            this.btnReadPhasor.UseVisualStyleBackColor = true;
            this.btnReadPhasor.Click += new System.EventHandler(this.btnReadPhasor_Click);
            // 
            // lblPhasorData
            // 
            this.lblPhasorData.AutoSize = true;
            this.lblPhasorData.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhasorData.ForeColor = System.Drawing.Color.Red;
            this.lblPhasorData.Location = new System.Drawing.Point(12, 35);
            this.lblPhasorData.Name = "lblPhasorData";
            this.lblPhasorData.Size = new System.Drawing.Size(61, 13);
            this.lblPhasorData.TabIndex = 21;
            this.lblPhasorData.Text = "NoPhasor";
            this.lblPhasorData.Visible = false;
            // 
            // lngPgrid
            // 
            this.lngPgrid.Data = null;
            this.lngPgrid.HiddenColumn = null;
            this.lngPgrid.HiddenColumns = null;
            this.lngPgrid.IsEqual = false;
            this.lngPgrid.IsFullRow = false;
            this.lngPgrid.IsSorting = false;
            this.lngPgrid.Location = new System.Drawing.Point(499, 35);
            this.lngPgrid.Name = "lngPgrid";
            this.lngPgrid.SelectedIndex = 0;
            this.lngPgrid.SelectedRowId = "";
            this.lngPgrid.Size = new System.Drawing.Size(479, 407);
            this.lngPgrid.TabIndex = 23;
            this.lngPgrid.ValueColumn = null;
            // 
            // dgvPhasorProfile
            // 
            this.dgvPhasorProfile.AllowUserToAddRows = false;
            this.dgvPhasorProfile.AllowUserToDeleteRows = false;
            this.dgvPhasorProfile.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Cornsilk;
            this.dgvPhasorProfile.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPhasorProfile.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSNo,
            this.colClass,
            this.colObis,
            this.colAttribute,
            this.colParameter,
            this.colValue});
            this.dgvPhasorProfile.Location = new System.Drawing.Point(994, 35);
            this.dgvPhasorProfile.Name = "dgvPhasorProfile";
            this.dgvPhasorProfile.ReadOnly = true;
            this.dgvPhasorProfile.Size = new System.Drawing.Size(334, 402);
            this.dgvPhasorProfile.TabIndex = 24;
            // 
            // colSNo
            // 
            this.colSNo.HeaderText = "S.No.";
            this.colSNo.Name = "colSNo";
            this.colSNo.ReadOnly = true;
            this.colSNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSNo.Width = 40;
            // 
            // colClass
            // 
            this.colClass.HeaderText = "Class ID";
            this.colClass.Name = "colClass";
            this.colClass.ReadOnly = true;
            this.colClass.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colClass.Width = 55;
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
            this.colAttribute.Width = 60;
            // 
            // colParameter
            // 
            this.colParameter.HeaderText = "Parameter Name";
            this.colParameter.Name = "colParameter";
            this.colParameter.ReadOnly = true;
            this.colParameter.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colParameter.Width = 250;
            // 
            // colValue
            // 
            this.colValue.HeaderText = "Value";
            this.colValue.Name = "colValue";
            this.colValue.ReadOnly = true;
            this.colValue.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colValue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colValue.Width = 150;
            // 
            // frmPhasor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(988, 452);
            this.Controls.Add(this.dgvPhasorProfile);
            this.Controls.Add(this.lngPgrid);
            this.Controls.Add(this.lblPhasorData);
            this.Controls.Add(this.btnStopPhasor);
            this.Controls.Add(this.btnCancelPhasor);
            this.Controls.Add(this.btnReadPhasor);
            this.Controls.Add(this.lngPhasorDiagram);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPhasor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Read Phasor";
            this.Load += new System.EventHandler(this.frmPhasor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.phasorDataPacketStructure1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhasorProfile)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private PhasorDiagram lngPhasorDiagram;
        private PhasorDataPacketStructure phasorDataPacketStructure1;
        private System.Windows.Forms.Button btnStopPhasor;
        private System.Windows.Forms.Button btnCancelPhasor;
        private System.Windows.Forms.Button btnReadPhasor;
        private System.Windows.Forms.Label lblPhasorData;
        private LNGGridControl lngPgrid;
        private System.Windows.Forms.DataGridView dgvPhasorProfile;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClass;
        private System.Windows.Forms.DataGridViewTextBoxColumn colObis;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAttribute;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParameter;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValue;
    }
}