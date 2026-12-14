namespace APP_1PhaseNonDLMS.IrDA
{
    partial class frmIrDAReadouts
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmIrDAReadouts));
            this.tsConfiguration = new System.Windows.Forms.ToolStrip();
            this.lblWrite = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.lblRead = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lblClose = new System.Windows.Forms.ToolStripLabel();
            this.txtIrDAData = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.TreeViewExplorer = new System.Windows.Forms.TreeView();
            this.slno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Param = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.value = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tsConfiguration.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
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
            this.tsConfiguration.Size = new System.Drawing.Size(800, 25);
            this.tsConfiguration.TabIndex = 38;
            this.tsConfiguration.Text = "toolStrip1";
            // 
            // lblWrite
            // 
            this.lblWrite.Enabled = false;
            this.lblWrite.Name = "lblWrite";
            this.lblWrite.Size = new System.Drawing.Size(39, 22);
            this.lblWrite.Text = "Write";
            this.lblWrite.ToolTipText = "Write Configuration Details To Meter";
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
            // txtIrDAData
            // 
            this.txtIrDAData.Location = new System.Drawing.Point(12, 275);
            this.txtIrDAData.Multiline = true;
            this.txtIrDAData.Name = "txtIrDAData";
            this.txtIrDAData.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtIrDAData.Size = new System.Drawing.Size(778, 135);
            this.txtIrDAData.TabIndex = 40;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.slno,
            this.Param,
            this.value});
            this.dataGridView1.Location = new System.Drawing.Point(271, 28);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(519, 241);
            this.dataGridView1.TabIndex = 41;
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "Cancel_View.gif");
            this.imageList1.Images.SetKeyName(1, "Tick_View.gif");
            this.imageList1.Images.SetKeyName(2, "Ideal.gif");
            // 
            // TreeViewExplorer
            // 
            this.TreeViewExplorer.FullRowSelect = true;
            this.TreeViewExplorer.HotTracking = true;
            this.TreeViewExplorer.ImageIndex = 2;
            this.TreeViewExplorer.ImageList = this.imageList1;
            this.TreeViewExplorer.Location = new System.Drawing.Point(10, 28);
            this.TreeViewExplorer.Name = "TreeViewExplorer";
            this.TreeViewExplorer.SelectedImageIndex = 1;
            this.TreeViewExplorer.Size = new System.Drawing.Size(255, 241);
            this.TreeViewExplorer.TabIndex = 42;
            // 
            // slno
            // 
            this.slno.HeaderText = "S.No";
            this.slno.Name = "slno";
            this.slno.Width = 50;
            // 
            // Param
            // 
            this.Param.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Param.HeaderText = "Parameter";
            this.Param.Name = "Param";
            // 
            // value
            // 
            this.value.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.value.HeaderText = "Value";
            this.value.Name = "value";
            // 
            // frmIrDAReadouts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 416);
            this.Controls.Add(this.TreeViewExplorer);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.txtIrDAData);
            this.Controls.Add(this.tsConfiguration);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmIrDAReadouts";
            this.Text = "IrDA Readouts";
            this.Load += new System.EventHandler(this.frmIrDAReadouts_Load);
            this.tsConfiguration.ResumeLayout(false);
            this.tsConfiguration.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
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
        private System.Windows.Forms.TextBox txtIrDAData;
        private System.Windows.Forms.DataGridView dataGridView1;
        public System.Windows.Forms.ImageList imageList1;
        public System.Windows.Forms.TreeView TreeViewExplorer;
        private System.Windows.Forms.DataGridViewTextBoxColumn slno;
        private System.Windows.Forms.DataGridViewTextBoxColumn Param;
        private System.Windows.Forms.DataGridViewTextBoxColumn value;
    }
}