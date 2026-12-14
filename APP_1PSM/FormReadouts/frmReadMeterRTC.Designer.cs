namespace App_1Phase
{
    partial class frmReadMeterRTC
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
            this.btnReadRTC = new System.Windows.Forms.Button();
            this.txtBoxRTC = new System.Windows.Forms.TextBox();
            this.dGVReadRTC = new System.Windows.Forms.DataGridView();
            this.timerUpdateRTC = new System.Windows.Forms.Timer(this.components);
            this.btnClose = new System.Windows.Forms.Button();
            this.colSNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRTC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOBIS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAttr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClassid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dGVReadRTC)).BeginInit();
            this.SuspendLayout();
            // 
            // btnReadRTC
            // 
            this.btnReadRTC.Location = new System.Drawing.Point(419, 253);
            this.btnReadRTC.Name = "btnReadRTC";
            this.btnReadRTC.Size = new System.Drawing.Size(75, 37);
            this.btnReadRTC.TabIndex = 8;
            this.btnReadRTC.Text = "Read";
            this.btnReadRTC.UseVisualStyleBackColor = true;
            this.btnReadRTC.Click += new System.EventHandler(this.btnReadRTC_Click);
            // 
            // txtBoxRTC
            // 
            this.txtBoxRTC.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtBoxRTC.Location = new System.Drawing.Point(24, -55);
            this.txtBoxRTC.MaxLength = 8;
            this.txtBoxRTC.Name = "txtBoxRTC";
            this.txtBoxRTC.Size = new System.Drawing.Size(156, 20);
            this.txtBoxRTC.TabIndex = 5;
            this.txtBoxRTC.Visible = false;
            // 
            // dGVReadRTC
            // 
            this.dGVReadRTC.AllowUserToAddRows = false;
            this.dGVReadRTC.AllowUserToDeleteRows = false;
            this.dGVReadRTC.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVReadRTC.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSNo,
            this.colRTC,
            this.colOBIS,
            this.colAttr,
            this.colClassid});
            this.dGVReadRTC.Location = new System.Drawing.Point(12, 12);
            this.dGVReadRTC.Name = "dGVReadRTC";
            this.dGVReadRTC.ReadOnly = true;
            this.dGVReadRTC.Size = new System.Drawing.Size(563, 235);
            this.dGVReadRTC.TabIndex = 11;
            // 
            // timerUpdateRTC
            // 
            this.timerUpdateRTC.Enabled = true;
            this.timerUpdateRTC.Interval = 1000;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(500, 253);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 37);
            this.btnClose.TabIndex = 12;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // colSNo
            // 
            this.colSNo.HeaderText = "S.No.";
            this.colSNo.Name = "colSNo";
            this.colSNo.ReadOnly = true;
            this.colSNo.Width = 80;
            // 
            // colRTC
            // 
            this.colRTC.HeaderText = "Real Time Clock";
            this.colRTC.Name = "colRTC";
            this.colRTC.ReadOnly = true;
            this.colRTC.Width = 175;
            // 
            // colOBIS
            // 
            this.colOBIS.HeaderText = "OBIS";
            this.colOBIS.Name = "colOBIS";
            this.colOBIS.ReadOnly = true;
            // 
            // colAttr
            // 
            this.colAttr.HeaderText = "Attribute";
            this.colAttr.Name = "colAttr";
            this.colAttr.ReadOnly = true;
            // 
            // colClassid
            // 
            this.colClassid.HeaderText = "ClassID";
            this.colClassid.Name = "colClassid";
            this.colClassid.ReadOnly = true;
            // 
            // frmReadMeterRTC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(587, 303);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.dGVReadRTC);
            this.Controls.Add(this.txtBoxRTC);
            this.Controls.Add(this.btnReadRTC);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReadMeterRTC";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Meter RTC";
            this.Load += new System.EventHandler(this.frmMeterRTC_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGVReadRTC)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnReadRTC;
        private System.Windows.Forms.TextBox txtBoxRTC;
        private System.Windows.Forms.DataGridView dGVReadRTC;
        private System.Windows.Forms.Timer timerUpdateRTC;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRTC;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOBIS;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAttr;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClassid;
    }
}