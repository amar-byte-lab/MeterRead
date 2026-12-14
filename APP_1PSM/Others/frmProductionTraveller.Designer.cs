namespace App_1Phase
{
    partial class frmProductionTraveller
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
            this.groupBox83 = new System.Windows.Forms.GroupBox();
            this.lblProductionWriteStamp = new System.Windows.Forms.Label();
            this.btnRead = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbTravellerStatus = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.cmbTravellerStage = new System.Windows.Forms.ComboBox();
            this.btnWrite = new System.Windows.Forms.Button();
            this.groupBox83.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox83
            // 
            this.groupBox83.Controls.Add(this.lblProductionWriteStamp);
            this.groupBox83.Controls.Add(this.btnRead);
            this.groupBox83.Controls.Add(this.label2);
            this.groupBox83.Controls.Add(this.cmbTravellerStatus);
            this.groupBox83.Controls.Add(this.label1);
            this.groupBox83.Controls.Add(this.btnClose);
            this.groupBox83.Controls.Add(this.cmbTravellerStage);
            this.groupBox83.Controls.Add(this.btnWrite);
            this.groupBox83.Location = new System.Drawing.Point(30, 24);
            this.groupBox83.Name = "groupBox83";
            this.groupBox83.Size = new System.Drawing.Size(447, 170);
            this.groupBox83.TabIndex = 2;
            this.groupBox83.TabStop = false;
            this.groupBox83.Text = "Forcefully Write Production Stages";
            // 
            // lblProductionWriteStamp
            // 
            this.lblProductionWriteStamp.AutoSize = true;
            this.lblProductionWriteStamp.Location = new System.Drawing.Point(187, 75);
            this.lblProductionWriteStamp.Name = "lblProductionWriteStamp";
            this.lblProductionWriteStamp.Size = new System.Drawing.Size(91, 13);
            this.lblProductionWriteStamp.TabIndex = 10;
            this.lblProductionWriteStamp.Text = "Write Date Stamp";
            // 
            // btnRead
            // 
            this.btnRead.Location = new System.Drawing.Point(116, 116);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(75, 39);
            this.btnRead.TabIndex = 9;
            this.btnRead.Text = "Read";
            this.btnRead.UseVisualStyleBackColor = true;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "Traveller Status";
            // 
            // cmbTravellerStatus
            // 
            this.cmbTravellerStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTravellerStatus.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cmbTravellerStatus.FormattingEnabled = true;
            this.cmbTravellerStatus.Items.AddRange(new object[] {
            "Fail",
            "Pass",
            "Re-Work"});
            this.cmbTravellerStatus.Location = new System.Drawing.Point(97, 72);
            this.cmbTravellerStatus.Name = "cmbTravellerStatus";
            this.cmbTravellerStatus.Size = new System.Drawing.Size(84, 21);
            this.cmbTravellerStatus.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Traveller Stage";
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(278, 116);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 39);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // cmbTravellerStage
            // 
            this.cmbTravellerStage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTravellerStage.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cmbTravellerStage.FormattingEnabled = true;
            this.cmbTravellerStage.Items.AddRange(new object[] {
            "Stage 1 (FT-EMS)",
            "Stage 1 and 2 (FT-EMS and FT-LG)",
            "Stage 1, 2 and 3 (FT-EMS, FT-LG and Calibration)",
            "Stage 1, 2, 3 and 4 (FT-EMS, FT-LG, Calibration and Serialization)"});
            this.cmbTravellerStage.Location = new System.Drawing.Point(97, 34);
            this.cmbTravellerStage.Name = "cmbTravellerStage";
            this.cmbTravellerStage.Size = new System.Drawing.Size(337, 21);
            this.cmbTravellerStage.TabIndex = 5;
            // 
            // btnWrite
            // 
            this.btnWrite.Location = new System.Drawing.Point(197, 116);
            this.btnWrite.Name = "btnWrite";
            this.btnWrite.Size = new System.Drawing.Size(75, 39);
            this.btnWrite.TabIndex = 3;
            this.btnWrite.Text = "Write";
            this.btnWrite.UseVisualStyleBackColor = true;
            this.btnWrite.Click += new System.EventHandler(this.btnWrite_Click);
            // 
            // frmProductionTraveller
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(501, 213);
            this.Controls.Add(this.groupBox83);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmProductionTraveller";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Production Traveller";
            this.Load += new System.EventHandler(this.frmProductionTraveller_Load);
            this.groupBox83.ResumeLayout(false);
            this.groupBox83.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox83;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnWrite;
        private System.Windows.Forms.ComboBox cmbTravellerStage;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbTravellerStatus;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.Label lblProductionWriteStamp;
    }
}