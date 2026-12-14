namespace App_1Phase
{
    partial class DLMSInterfaceClass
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.dGVDLMSInterface = new System.Windows.Forms.DataGridView();
            this.SNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Class = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Attribute = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.OBISCode = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this._classID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._attributeID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._obisCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGVDLMSInterface)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 5;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 598F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 83F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanel1.Controls.Add(this.btnGenerate, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.btnCancel, 3, 2);
            this.tableLayoutPanel1.Controls.Add(this.dGVDLMSInterface, 1, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 491F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 17F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(792, 557);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // btnGenerate
            // 
            this.btnGenerate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnGenerate.Location = new System.Drawing.Point(621, 514);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(77, 29);
            this.btnGenerate.TabIndex = 0;
            this.btnGenerate.Text = "Generate";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel.Location = new System.Drawing.Point(704, 514);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(64, 29);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // dGVDLMSInterface
            // 
            this.dGVDLMSInterface.AllowUserToResizeColumns = false;
            this.dGVDLMSInterface.AllowUserToResizeRows = false;
            this.dGVDLMSInterface.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dGVDLMSInterface.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dGVDLMSInterface.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVDLMSInterface.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SNo,
            this.Class,
            this.Attribute,
            this.OBISCode,
            this._classID,
            this._attributeID,
            this._obisCode});
            this.tableLayoutPanel1.SetColumnSpan(this.dGVDLMSInterface, 3);
            this.dGVDLMSInterface.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dGVDLMSInterface.Location = new System.Drawing.Point(23, 23);
            this.dGVDLMSInterface.Name = "dGVDLMSInterface";
            this.dGVDLMSInterface.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dGVDLMSInterface.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGVDLMSInterface.Size = new System.Drawing.Size(745, 485);
            this.dGVDLMSInterface.TabIndex = 2;
            this.dGVDLMSInterface.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dGVDLMSInterface_CellBeginEdit);
            this.dGVDLMSInterface.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGVDLMSInterface_RowEnter);
            this.dGVDLMSInterface.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGVDLMSInterface_CellEndEdit);
            this.dGVDLMSInterface.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dGVDLMSInterface_DataError);
            // 
            // SNo
            // 
            this.SNo.DataPropertyName = "SNO";
            this.SNo.FillWeight = 30F;
            this.SNo.HeaderText = "S No.";
            this.SNo.Name = "SNo";
            this.SNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Class
            // 
            this.Class.DataPropertyName = "classname";
            this.Class.FillWeight = 60F;
            this.Class.HeaderText = "Class";
            this.Class.Name = "Class";
            // 
            // Attribute
            // 
            this.Attribute.DataPropertyName = "Attributename";
            this.Attribute.FillWeight = 80F;
            this.Attribute.HeaderText = "Attribute";
            this.Attribute.Name = "Attribute";
            // 
            // OBISCode
            // 
            this.OBISCode.DataPropertyName = "OBISParamName";
            this.OBISCode.FillWeight = 163.0061F;
            this.OBISCode.HeaderText = "Parameter Name";
            this.OBISCode.Name = "OBISCode";
            // 
            // _classID
            // 
            this._classID.DataPropertyName = "classID";
            this._classID.HeaderText = "_classID";
            this._classID.Name = "_classID";
            this._classID.Visible = false;
            // 
            // _attributeID
            // 
            this._attributeID.HeaderText = "_attributeID";
            this._attributeID.Name = "_attributeID";
            this._attributeID.Visible = false;
            // 
            // _obisCode
            // 
            this._obisCode.DataPropertyName = "OBISParamCode";
            this._obisCode.HeaderText = "_obisCode";
            this._obisCode.Name = "_obisCode";
            this._obisCode.Visible = false;
            // 
            // DLMSInterfaceClass
            // 
            this.AcceptButton = this.btnGenerate;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(792, 557);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "DLMSInterfaceClass";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Readout XML Configuration";
            this.Load += new System.EventHandler(this.DLMSInterfaceClass_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dGVDLMSInterface)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.DataGridView dGVDLMSInterface;
        private System.Windows.Forms.DataGridViewTextBoxColumn SNo;
        private System.Windows.Forms.DataGridViewComboBoxColumn Class;
        private System.Windows.Forms.DataGridViewComboBoxColumn Attribute;
        private System.Windows.Forms.DataGridViewComboBoxColumn OBISCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn _classID;
        private System.Windows.Forms.DataGridViewTextBoxColumn _attributeID;
        private System.Windows.Forms.DataGridViewTextBoxColumn _obisCode;



    }
}