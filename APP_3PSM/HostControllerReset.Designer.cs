namespace APP_3Phase
{
    partial class HostControllerReset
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdReadMeterID = new System.Windows.Forms.RadioButton();
            this.rdWriteMeterID = new System.Windows.Forms.RadioButton();
            this.rdReadTamperLog = new System.Windows.Forms.RadioButton();
            this.rdReadTamperCounter = new System.Windows.Forms.RadioButton();
            this.rdResetAll = new System.Windows.Forms.RadioButton();
            this.rdReadBillingBW = new System.Windows.Forms.RadioButton();
            this.rdDoGUIBilling = new System.Windows.Forms.RadioButton();
            this.rdResetBilling = new System.Windows.Forms.RadioButton();
            this.rdResetTamper = new System.Windows.Forms.RadioButton();
            this.rdReadLPBW = new System.Windows.Forms.RadioButton();
            this.rdResetLP = new System.Windows.Forms.RadioButton();
            this.rdReadRTCForceWriteCounter = new System.Windows.Forms.RadioButton();
            this.rdDemandReset = new System.Windows.Forms.RadioButton();
            this.rdDemandRead = new System.Windows.Forms.RadioButton();
            this.rdEnergyReset = new System.Windows.Forms.RadioButton();
            this.rdEnergyRead = new System.Windows.Forms.RadioButton();
            this.richTextBoxStatus = new System.Windows.Forms.RichTextBox();
            this.btnExecuteCommand = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtEnterLPAddress = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblAddress1 = new System.Windows.Forms.Label();
            this.txtEnterLPAddress1 = new System.Windows.Forms.TextBox();
            this.btnSaveAs = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdReadMeterID);
            this.groupBox1.Controls.Add(this.rdWriteMeterID);
            this.groupBox1.Controls.Add(this.rdReadTamperLog);
            this.groupBox1.Controls.Add(this.rdReadTamperCounter);
            this.groupBox1.Controls.Add(this.rdResetAll);
            this.groupBox1.Controls.Add(this.rdReadBillingBW);
            this.groupBox1.Controls.Add(this.rdDoGUIBilling);
            this.groupBox1.Controls.Add(this.rdResetBilling);
            this.groupBox1.Controls.Add(this.rdResetTamper);
            this.groupBox1.Controls.Add(this.rdReadLPBW);
            this.groupBox1.Controls.Add(this.rdResetLP);
            this.groupBox1.Controls.Add(this.rdReadRTCForceWriteCounter);
            this.groupBox1.Controls.Add(this.rdDemandReset);
            this.groupBox1.Controls.Add(this.rdDemandRead);
            this.groupBox1.Controls.Add(this.rdEnergyReset);
            this.groupBox1.Controls.Add(this.rdEnergyRead);
            this.groupBox1.Location = new System.Drawing.Point(19, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(171, 376);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Host Controller Commands";
            // 
            // rdReadMeterID
            // 
            this.rdReadMeterID.AutoSize = true;
            this.rdReadMeterID.Location = new System.Drawing.Point(20, 350);
            this.rdReadMeterID.Name = "rdReadMeterID";
            this.rdReadMeterID.Size = new System.Drawing.Size(95, 17);
            this.rdReadMeterID.TabIndex = 15;
            this.rdReadMeterID.TabStop = true;
            this.rdReadMeterID.Text = "Read Meter ID";
            this.rdReadMeterID.UseVisualStyleBackColor = true;
            // 
            // rdWriteMeterID
            // 
            this.rdWriteMeterID.AutoSize = true;
            this.rdWriteMeterID.Location = new System.Drawing.Point(20, 328);
            this.rdWriteMeterID.Name = "rdWriteMeterID";
            this.rdWriteMeterID.Size = new System.Drawing.Size(94, 17);
            this.rdWriteMeterID.TabIndex = 14;
            this.rdWriteMeterID.TabStop = true;
            this.rdWriteMeterID.Text = "Write Meter ID";
            this.rdWriteMeterID.UseVisualStyleBackColor = true;
            this.rdWriteMeterID.CheckedChanged += new System.EventHandler(this.rdWriteMeterID_CheckedChanged);
            // 
            // rdReadTamperLog
            // 
            this.rdReadTamperLog.AutoSize = true;
            this.rdReadTamperLog.Location = new System.Drawing.Point(20, 306);
            this.rdReadTamperLog.Name = "rdReadTamperLog";
            this.rdReadTamperLog.Size = new System.Drawing.Size(111, 17);
            this.rdReadTamperLog.TabIndex = 13;
            this.rdReadTamperLog.TabStop = true;
            this.rdReadTamperLog.Text = "Read Tamper Log";
            this.rdReadTamperLog.UseVisualStyleBackColor = true;
            this.rdReadTamperLog.CheckedChanged += new System.EventHandler(this.rdReadTamperLog_CheckedChanged);
            // 
            // rdReadTamperCounter
            // 
            this.rdReadTamperCounter.AutoSize = true;
            this.rdReadTamperCounter.Location = new System.Drawing.Point(20, 284);
            this.rdReadTamperCounter.Name = "rdReadTamperCounter";
            this.rdReadTamperCounter.Size = new System.Drawing.Size(130, 17);
            this.rdReadTamperCounter.TabIndex = 12;
            this.rdReadTamperCounter.TabStop = true;
            this.rdReadTamperCounter.Text = "Read Tamper Counter";
            this.rdReadTamperCounter.UseVisualStyleBackColor = true;
            // 
            // rdResetAll
            // 
            this.rdResetAll.AutoSize = true;
            this.rdResetAll.Location = new System.Drawing.Point(20, 262);
            this.rdResetAll.Name = "rdResetAll";
            this.rdResetAll.Size = new System.Drawing.Size(67, 17);
            this.rdResetAll.TabIndex = 11;
            this.rdResetAll.TabStop = true;
            this.rdResetAll.Text = "Reset All";
            this.rdResetAll.UseVisualStyleBackColor = true;
            // 
            // rdReadBillingBW
            // 
            this.rdReadBillingBW.AutoSize = true;
            this.rdReadBillingBW.Location = new System.Drawing.Point(20, 240);
            this.rdReadBillingBW.Name = "rdReadBillingBW";
            this.rdReadBillingBW.Size = new System.Drawing.Size(102, 17);
            this.rdReadBillingBW.TabIndex = 10;
            this.rdReadBillingBW.TabStop = true;
            this.rdReadBillingBW.Text = "Read Billing BW";
            this.rdReadBillingBW.UseVisualStyleBackColor = true;
            this.rdReadBillingBW.CheckedChanged += new System.EventHandler(this.rdReadBillingBW_CheckedChanged);
            // 
            // rdDoGUIBilling
            // 
            this.rdDoGUIBilling.AutoSize = true;
            this.rdDoGUIBilling.Location = new System.Drawing.Point(20, 218);
            this.rdDoGUIBilling.Name = "rdDoGUIBilling";
            this.rdDoGUIBilling.Size = new System.Drawing.Size(91, 17);
            this.rdDoGUIBilling.TabIndex = 9;
            this.rdDoGUIBilling.TabStop = true;
            this.rdDoGUIBilling.Text = "Do GUI Billing";
            this.rdDoGUIBilling.UseVisualStyleBackColor = true;
            // 
            // rdResetBilling
            // 
            this.rdResetBilling.AutoSize = true;
            this.rdResetBilling.Location = new System.Drawing.Point(20, 196);
            this.rdResetBilling.Name = "rdResetBilling";
            this.rdResetBilling.Size = new System.Drawing.Size(83, 17);
            this.rdResetBilling.TabIndex = 8;
            this.rdResetBilling.TabStop = true;
            this.rdResetBilling.Text = "Reset Billing";
            this.rdResetBilling.UseVisualStyleBackColor = true;
            // 
            // rdResetTamper
            // 
            this.rdResetTamper.AutoSize = true;
            this.rdResetTamper.Location = new System.Drawing.Point(20, 174);
            this.rdResetTamper.Name = "rdResetTamper";
            this.rdResetTamper.Size = new System.Drawing.Size(92, 17);
            this.rdResetTamper.TabIndex = 7;
            this.rdResetTamper.TabStop = true;
            this.rdResetTamper.Text = "Reset Tamper";
            this.rdResetTamper.UseVisualStyleBackColor = true;
            // 
            // rdReadLPBW
            // 
            this.rdReadLPBW.AutoSize = true;
            this.rdReadLPBW.Location = new System.Drawing.Point(20, 152);
            this.rdReadLPBW.Name = "rdReadLPBW";
            this.rdReadLPBW.Size = new System.Drawing.Size(91, 17);
            this.rdReadLPBW.TabIndex = 6;
            this.rdReadLPBW.TabStop = true;
            this.rdReadLPBW.Text = "Read  LP BW";
            this.rdReadLPBW.UseVisualStyleBackColor = true;
            this.rdReadLPBW.CheckedChanged += new System.EventHandler(this.rdReadLPBW_CheckedChanged);
            // 
            // rdResetLP
            // 
            this.rdResetLP.AutoSize = true;
            this.rdResetLP.Location = new System.Drawing.Point(20, 130);
            this.rdResetLP.Name = "rdResetLP";
            this.rdResetLP.Size = new System.Drawing.Size(69, 17);
            this.rdResetLP.TabIndex = 5;
            this.rdResetLP.TabStop = true;
            this.rdResetLP.Text = "Reset LP";
            this.rdResetLP.UseVisualStyleBackColor = true;
            // 
            // rdReadRTCForceWriteCounter
            // 
            this.rdReadRTCForceWriteCounter.AutoSize = true;
            this.rdReadRTCForceWriteCounter.Location = new System.Drawing.Point(20, 108);
            this.rdReadRTCForceWriteCounter.Name = "rdReadRTCForceWriteCounter";
            this.rdReadRTCForceWriteCounter.Size = new System.Drawing.Size(144, 17);
            this.rdReadRTCForceWriteCounter.TabIndex = 4;
            this.rdReadRTCForceWriteCounter.TabStop = true;
            this.rdReadRTCForceWriteCounter.Text = "Read RTC Force Write C";
            this.rdReadRTCForceWriteCounter.UseVisualStyleBackColor = true;
            // 
            // rdDemandReset
            // 
            this.rdDemandReset.AutoSize = true;
            this.rdDemandReset.Location = new System.Drawing.Point(20, 86);
            this.rdDemandReset.Name = "rdDemandReset";
            this.rdDemandReset.Size = new System.Drawing.Size(96, 17);
            this.rdDemandReset.TabIndex = 3;
            this.rdDemandReset.TabStop = true;
            this.rdDemandReset.Text = "Demand Reset";
            this.rdDemandReset.UseVisualStyleBackColor = true;
            // 
            // rdDemandRead
            // 
            this.rdDemandRead.AutoSize = true;
            this.rdDemandRead.Location = new System.Drawing.Point(20, 64);
            this.rdDemandRead.Name = "rdDemandRead";
            this.rdDemandRead.Size = new System.Drawing.Size(94, 17);
            this.rdDemandRead.TabIndex = 2;
            this.rdDemandRead.TabStop = true;
            this.rdDemandRead.Text = "Demand Read";
            this.rdDemandRead.UseVisualStyleBackColor = true;
            // 
            // rdEnergyReset
            // 
            this.rdEnergyReset.AutoSize = true;
            this.rdEnergyReset.Location = new System.Drawing.Point(20, 42);
            this.rdEnergyReset.Name = "rdEnergyReset";
            this.rdEnergyReset.Size = new System.Drawing.Size(89, 17);
            this.rdEnergyReset.TabIndex = 1;
            this.rdEnergyReset.TabStop = true;
            this.rdEnergyReset.Text = "Energy Reset";
            this.rdEnergyReset.UseVisualStyleBackColor = true;
            // 
            // rdEnergyRead
            // 
            this.rdEnergyRead.AutoSize = true;
            this.rdEnergyRead.Location = new System.Drawing.Point(20, 20);
            this.rdEnergyRead.Name = "rdEnergyRead";
            this.rdEnergyRead.Size = new System.Drawing.Size(87, 17);
            this.rdEnergyRead.TabIndex = 0;
            this.rdEnergyRead.TabStop = true;
            this.rdEnergyRead.Text = "Energy Read";
            this.rdEnergyRead.UseVisualStyleBackColor = true;
            // 
            // richTextBoxStatus
            // 
            this.richTextBoxStatus.Location = new System.Drawing.Point(198, 34);
            this.richTextBoxStatus.Name = "richTextBoxStatus";
            this.richTextBoxStatus.ReadOnly = true;
            this.richTextBoxStatus.Size = new System.Drawing.Size(876, 635);
            this.richTextBoxStatus.TabIndex = 1;
            this.richTextBoxStatus.Text = "";
            // 
            // btnExecuteCommand
            // 
            this.btnExecuteCommand.Location = new System.Drawing.Point(895, 681);
            this.btnExecuteCommand.Name = "btnExecuteCommand";
            this.btnExecuteCommand.Size = new System.Drawing.Size(87, 29);
            this.btnExecuteCommand.TabIndex = 2;
            this.btnExecuteCommand.Text = "Execute";
            this.btnExecuteCommand.UseVisualStyleBackColor = true;
            this.btnExecuteCommand.Click += new System.EventHandler(this.btnExecuteCommand_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(988, 681);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(87, 29);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(196, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(131, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Response from Meter:";
            // 
            // txtEnterLPAddress
            // 
            this.txtEnterLPAddress.Enabled = false;
            this.txtEnterLPAddress.Location = new System.Drawing.Point(19, 476);
            this.txtEnterLPAddress.MaxLength = 5;
            this.txtEnterLPAddress.Name = "txtEnterLPAddress";
            this.txtEnterLPAddress.Size = new System.Drawing.Size(160, 20);
            this.txtEnterLPAddress.TabIndex = 5;
            this.txtEnterLPAddress.Visible = false;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress.Location = new System.Drawing.Point(16, 458);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(0, 13);
            this.lblAddress.TabIndex = 6;
            // 
            // lblAddress1
            // 
            this.lblAddress1.AutoSize = true;
            this.lblAddress1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress1.Location = new System.Drawing.Point(16, 522);
            this.lblAddress1.Name = "lblAddress1";
            this.lblAddress1.Size = new System.Drawing.Size(0, 13);
            this.lblAddress1.TabIndex = 8;
            // 
            // txtEnterLPAddress1
            // 
            this.txtEnterLPAddress1.Enabled = false;
            this.txtEnterLPAddress1.Location = new System.Drawing.Point(19, 541);
            this.txtEnterLPAddress1.MaxLength = 5;
            this.txtEnterLPAddress1.Name = "txtEnterLPAddress1";
            this.txtEnterLPAddress1.Size = new System.Drawing.Size(160, 20);
            this.txtEnterLPAddress1.TabIndex = 7;
            this.txtEnterLPAddress1.Visible = false;
            // 
            // btnSaveAs
            // 
            this.btnSaveAs.Enabled = false;
            this.btnSaveAs.Location = new System.Drawing.Point(802, 681);
            this.btnSaveAs.Name = "btnSaveAs";
            this.btnSaveAs.Size = new System.Drawing.Size(87, 29);
            this.btnSaveAs.TabIndex = 9;
            this.btnSaveAs.Text = "Save As";
            this.btnSaveAs.UseVisualStyleBackColor = true;
            this.btnSaveAs.Visible = false;
            this.btnSaveAs.Click += new System.EventHandler(this.btnSaveAs_Click);
            // 
            // HostControllerReset
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1106, 722);
            this.Controls.Add(this.btnSaveAs);
            this.Controls.Add(this.lblAddress1);
            this.Controls.Add(this.txtEnterLPAddress1);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtEnterLPAddress);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnExecuteCommand);
            this.Controls.Add(this.richTextBoxStatus);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "HostControllerReset";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Host Controller Commands";
            this.Load += new System.EventHandler(this.HostControllerReset_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RichTextBox richTextBoxStatus;
        private System.Windows.Forms.Button btnExecuteCommand;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rdEnergyRead;
        private System.Windows.Forms.RadioButton rdReadLPBW;
        private System.Windows.Forms.RadioButton rdResetLP;
        private System.Windows.Forms.RadioButton rdReadRTCForceWriteCounter;
        private System.Windows.Forms.RadioButton rdDemandReset;
        private System.Windows.Forms.RadioButton rdDemandRead;
        private System.Windows.Forms.RadioButton rdEnergyReset;
        private System.Windows.Forms.RadioButton rdReadTamperLog;
        private System.Windows.Forms.RadioButton rdReadTamperCounter;
        private System.Windows.Forms.RadioButton rdResetAll;
        private System.Windows.Forms.RadioButton rdReadBillingBW;
        private System.Windows.Forms.RadioButton rdDoGUIBilling;
        private System.Windows.Forms.RadioButton rdResetBilling;
        private System.Windows.Forms.RadioButton rdResetTamper;
        private System.Windows.Forms.TextBox txtEnterLPAddress;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblAddress1;
        private System.Windows.Forms.TextBox txtEnterLPAddress1;
        private System.Windows.Forms.RadioButton rdReadMeterID;
        private System.Windows.Forms.RadioButton rdWriteMeterID;
        private System.Windows.Forms.Button btnSaveAs;
    }
}