namespace APP_1PhaseNonDLMS
{
    partial class frmReadCalibrationData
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
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.stslblReadStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.stslblmsg = new System.Windows.Forms.ToolStripStatusLabel();
            this.panelReadCalibrationdata = new System.Windows.Forms.Panel();
            this.btnReadCalibData = new System.Windows.Forms.Button();
            this.btnSaveCalibData = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpCalibrationData = new System.Windows.Forms.GroupBox();
            this.txtMMICFGByte5 = new System.Windows.Forms.TextBox();
            this.txtMMICFGByte6 = new System.Windows.Forms.TextBox();
            this.txtSWTPhaseCompFactor = new System.Windows.Forms.TextBox();
            this.txtSWTNeutralCompFactor = new System.Windows.Forms.TextBox();
            this.txtCRCbyte = new System.Windows.Forms.TextBox();
            this.txtMMICFGByte2 = new System.Windows.Forms.TextBox();
            this.txtMMICFGByte3 = new System.Windows.Forms.TextBox();
            this.txtMMICFGByte4 = new System.Windows.Forms.TextBox();
            this.txtOffsetIPhase = new System.Windows.Forms.TextBox();
            this.txtOffsetINeutral = new System.Windows.Forms.TextBox();
            this.textBox54 = new System.Windows.Forms.TextBox();
            this.textBox55 = new System.Windows.Forms.TextBox();
            this.txtOffsetPPhase = new System.Windows.Forms.TextBox();
            this.txtOffsetPNeutral = new System.Windows.Forms.TextBox();
            this.txtCreepPhaseEnergy = new System.Windows.Forms.TextBox();
            this.txtCreepNeutralEnergy = new System.Windows.Forms.TextBox();
            this.txtFactorV = new System.Windows.Forms.TextBox();
            this.txtMMICFGByte1 = new System.Windows.Forms.TextBox();
            this.txtFactorIPhase = new System.Windows.Forms.TextBox();
            this.textBox63 = new System.Windows.Forms.TextBox();
            this.txtFactorINeutral = new System.Windows.Forms.TextBox();
            this.textBox65 = new System.Windows.Forms.TextBox();
            this.txtPhaseP1WH = new System.Windows.Forms.TextBox();
            this.textBox67 = new System.Windows.Forms.TextBox();
            this.txtNeutralP1WH = new System.Windows.Forms.TextBox();
            this.textBox69 = new System.Windows.Forms.TextBox();
            this.txtPhaseISDelay = new System.Windows.Forms.TextBox();
            this.textBox71 = new System.Windows.Forms.TextBox();
            this.txtNeutralICDelay = new System.Windows.Forms.TextBox();
            this.textBox73 = new System.Windows.Forms.TextBox();
            this.txtNeutralPMagSlopeLow = new System.Windows.Forms.TextBox();
            this.textBox75 = new System.Windows.Forms.TextBox();
            this.txtNeutralPMagSlopeHigh = new System.Windows.Forms.TextBox();
            this.textBox77 = new System.Windows.Forms.TextBox();
            this.textBox78 = new System.Windows.Forms.TextBox();
            this.lblCRCbyte = new System.Windows.Forms.Label();
            this.lblSWTNeutralCompFactor = new System.Windows.Forms.Label();
            this.lblSWTPhaseCompFactor = new System.Windows.Forms.Label();
            this.lblMMICFGByte6 = new System.Windows.Forms.Label();
            this.lblMMICFGByte5 = new System.Windows.Forms.Label();
            this.lblMMICFGByte4 = new System.Windows.Forms.Label();
            this.lblMMICFGByte3 = new System.Windows.Forms.Label();
            this.lblMMICFGByte2 = new System.Windows.Forms.Label();
            this.lblMMICFGByte1 = new System.Windows.Forms.Label();
            this.lblCreepNeutralEnergy = new System.Windows.Forms.Label();
            this.lblCreepPhaseEnergy = new System.Windows.Forms.Label();
            this.lblOffsetPNeutral = new System.Windows.Forms.Label();
            this.lblOffsetINeutral = new System.Windows.Forms.Label();
            this.lblOffsetPPhase = new System.Windows.Forms.Label();
            this.lblOffsetIPhase = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.lblNeutralPMagSlopeHigh = new System.Windows.Forms.Label();
            this.lblNeutralPMagSlopeLow = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.lblNeutralICDelay = new System.Windows.Forms.Label();
            this.label40 = new System.Windows.Forms.Label();
            this.lblPhaseISDelay = new System.Windows.Forms.Label();
            this.label42 = new System.Windows.Forms.Label();
            this.lblNeutralP1WH = new System.Windows.Forms.Label();
            this.label44 = new System.Windows.Forms.Label();
            this.lblPhaseP1WH = new System.Windows.Forms.Label();
            this.label46 = new System.Windows.Forms.Label();
            this.lblFactorINeutral = new System.Windows.Forms.Label();
            this.label48 = new System.Windows.Forms.Label();
            this.lblFactorIPhase = new System.Windows.Forms.Label();
            this.label50 = new System.Windows.Forms.Label();
            this.lblFactorV = new System.Windows.Forms.Label();
            this.label52 = new System.Windows.Forms.Label();
            this.label53 = new System.Windows.Forms.Label();
            this.statusStrip1.SuspendLayout();
            this.panelReadCalibrationdata.SuspendLayout();
            this.grpCalibrationData.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stslblReadStatus,
            this.stslblmsg});
            this.statusStrip1.Location = new System.Drawing.Point(0, 448);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(661, 22);
            this.statusStrip1.TabIndex = 5;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // stslblReadStatus
            // 
            this.stslblReadStatus.BackColor = System.Drawing.SystemColors.Control;
            this.stslblReadStatus.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stslblReadStatus.Name = "stslblReadStatus";
            this.stslblReadStatus.Size = new System.Drawing.Size(0, 17);
            // 
            // stslblmsg
            // 
            this.stslblmsg.BackColor = System.Drawing.SystemColors.Control;
            this.stslblmsg.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stslblmsg.Name = "stslblmsg";
            this.stslblmsg.Size = new System.Drawing.Size(10, 17);
            this.stslblmsg.Text = " ";
            // 
            // panelReadCalibrationdata
            // 
            this.panelReadCalibrationdata.Controls.Add(this.btnReadCalibData);
            this.panelReadCalibrationdata.Controls.Add(this.btnSaveCalibData);
            this.panelReadCalibrationdata.Controls.Add(this.btnCancel);
            this.panelReadCalibrationdata.Location = new System.Drawing.Point(379, 402);
            this.panelReadCalibrationdata.Name = "panelReadCalibrationdata";
            this.panelReadCalibrationdata.Size = new System.Drawing.Size(272, 35);
            this.panelReadCalibrationdata.TabIndex = 4;
            // 
            // btnReadCalibData
            // 
            this.btnReadCalibData.Location = new System.Drawing.Point(26, 2);
            this.btnReadCalibData.Name = "btnReadCalibData";
            this.btnReadCalibData.Size = new System.Drawing.Size(78, 29);
            this.btnReadCalibData.TabIndex = 8;
            this.btnReadCalibData.Text = "Read";
            this.btnReadCalibData.UseVisualStyleBackColor = true;
            this.btnReadCalibData.Click += new System.EventHandler(this.btnReadCalibData_Click);
            // 
            // btnSaveCalibData
            // 
            this.btnSaveCalibData.Location = new System.Drawing.Point(110, 2);
            this.btnSaveCalibData.Name = "btnSaveCalibData";
            this.btnSaveCalibData.Size = new System.Drawing.Size(78, 29);
            this.btnSaveCalibData.TabIndex = 7;
            this.btnSaveCalibData.Text = "Save";
            this.btnSaveCalibData.UseVisualStyleBackColor = true;
            this.btnSaveCalibData.Click += new System.EventHandler(this.btnSaveCalibData_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(194, 2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(78, 29);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // grpCalibrationData
            // 
            this.grpCalibrationData.Controls.Add(this.txtMMICFGByte5);
            this.grpCalibrationData.Controls.Add(this.txtMMICFGByte6);
            this.grpCalibrationData.Controls.Add(this.txtSWTPhaseCompFactor);
            this.grpCalibrationData.Controls.Add(this.txtSWTNeutralCompFactor);
            this.grpCalibrationData.Controls.Add(this.txtCRCbyte);
            this.grpCalibrationData.Controls.Add(this.txtMMICFGByte2);
            this.grpCalibrationData.Controls.Add(this.txtMMICFGByte3);
            this.grpCalibrationData.Controls.Add(this.txtMMICFGByte4);
            this.grpCalibrationData.Controls.Add(this.txtOffsetIPhase);
            this.grpCalibrationData.Controls.Add(this.txtOffsetINeutral);
            this.grpCalibrationData.Controls.Add(this.textBox54);
            this.grpCalibrationData.Controls.Add(this.textBox55);
            this.grpCalibrationData.Controls.Add(this.txtOffsetPPhase);
            this.grpCalibrationData.Controls.Add(this.txtOffsetPNeutral);
            this.grpCalibrationData.Controls.Add(this.txtCreepPhaseEnergy);
            this.grpCalibrationData.Controls.Add(this.txtCreepNeutralEnergy);
            this.grpCalibrationData.Controls.Add(this.txtFactorV);
            this.grpCalibrationData.Controls.Add(this.txtMMICFGByte1);
            this.grpCalibrationData.Controls.Add(this.txtFactorIPhase);
            this.grpCalibrationData.Controls.Add(this.textBox63);
            this.grpCalibrationData.Controls.Add(this.txtFactorINeutral);
            this.grpCalibrationData.Controls.Add(this.textBox65);
            this.grpCalibrationData.Controls.Add(this.txtPhaseP1WH);
            this.grpCalibrationData.Controls.Add(this.textBox67);
            this.grpCalibrationData.Controls.Add(this.txtNeutralP1WH);
            this.grpCalibrationData.Controls.Add(this.textBox69);
            this.grpCalibrationData.Controls.Add(this.txtPhaseISDelay);
            this.grpCalibrationData.Controls.Add(this.textBox71);
            this.grpCalibrationData.Controls.Add(this.txtNeutralICDelay);
            this.grpCalibrationData.Controls.Add(this.textBox73);
            this.grpCalibrationData.Controls.Add(this.txtNeutralPMagSlopeLow);
            this.grpCalibrationData.Controls.Add(this.textBox75);
            this.grpCalibrationData.Controls.Add(this.txtNeutralPMagSlopeHigh);
            this.grpCalibrationData.Controls.Add(this.textBox77);
            this.grpCalibrationData.Controls.Add(this.textBox78);
            this.grpCalibrationData.Controls.Add(this.lblCRCbyte);
            this.grpCalibrationData.Controls.Add(this.lblSWTNeutralCompFactor);
            this.grpCalibrationData.Controls.Add(this.lblSWTPhaseCompFactor);
            this.grpCalibrationData.Controls.Add(this.lblMMICFGByte6);
            this.grpCalibrationData.Controls.Add(this.lblMMICFGByte5);
            this.grpCalibrationData.Controls.Add(this.lblMMICFGByte4);
            this.grpCalibrationData.Controls.Add(this.lblMMICFGByte3);
            this.grpCalibrationData.Controls.Add(this.lblMMICFGByte2);
            this.grpCalibrationData.Controls.Add(this.lblMMICFGByte1);
            this.grpCalibrationData.Controls.Add(this.lblCreepNeutralEnergy);
            this.grpCalibrationData.Controls.Add(this.lblCreepPhaseEnergy);
            this.grpCalibrationData.Controls.Add(this.lblOffsetPNeutral);
            this.grpCalibrationData.Controls.Add(this.lblOffsetINeutral);
            this.grpCalibrationData.Controls.Add(this.lblOffsetPPhase);
            this.grpCalibrationData.Controls.Add(this.lblOffsetIPhase);
            this.grpCalibrationData.Controls.Add(this.label30);
            this.grpCalibrationData.Controls.Add(this.label32);
            this.grpCalibrationData.Controls.Add(this.lblNeutralPMagSlopeHigh);
            this.grpCalibrationData.Controls.Add(this.lblNeutralPMagSlopeLow);
            this.grpCalibrationData.Controls.Add(this.label38);
            this.grpCalibrationData.Controls.Add(this.lblNeutralICDelay);
            this.grpCalibrationData.Controls.Add(this.label40);
            this.grpCalibrationData.Controls.Add(this.lblPhaseISDelay);
            this.grpCalibrationData.Controls.Add(this.label42);
            this.grpCalibrationData.Controls.Add(this.lblNeutralP1WH);
            this.grpCalibrationData.Controls.Add(this.label44);
            this.grpCalibrationData.Controls.Add(this.lblPhaseP1WH);
            this.grpCalibrationData.Controls.Add(this.label46);
            this.grpCalibrationData.Controls.Add(this.lblFactorINeutral);
            this.grpCalibrationData.Controls.Add(this.label48);
            this.grpCalibrationData.Controls.Add(this.lblFactorIPhase);
            this.grpCalibrationData.Controls.Add(this.label50);
            this.grpCalibrationData.Controls.Add(this.lblFactorV);
            this.grpCalibrationData.Controls.Add(this.label52);
            this.grpCalibrationData.Controls.Add(this.label53);
            this.grpCalibrationData.Location = new System.Drawing.Point(11, 5);
            this.grpCalibrationData.Name = "grpCalibrationData";
            this.grpCalibrationData.Size = new System.Drawing.Size(640, 382);
            this.grpCalibrationData.TabIndex = 3;
            this.grpCalibrationData.TabStop = false;
            // 
            // txtMMICFGByte5
            // 
            this.txtMMICFGByte5.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtMMICFGByte5.Enabled = false;
            this.txtMMICFGByte5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMMICFGByte5.Location = new System.Drawing.Point(521, 237);
            this.txtMMICFGByte5.Name = "txtMMICFGByte5";
            this.txtMMICFGByte5.ReadOnly = true;
            this.txtMMICFGByte5.Size = new System.Drawing.Size(100, 20);
            this.txtMMICFGByte5.TabIndex = 129;
            // 
            // txtMMICFGByte6
            // 
            this.txtMMICFGByte6.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtMMICFGByte6.Enabled = false;
            this.txtMMICFGByte6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMMICFGByte6.Location = new System.Drawing.Point(520, 263);
            this.txtMMICFGByte6.Name = "txtMMICFGByte6";
            this.txtMMICFGByte6.ReadOnly = true;
            this.txtMMICFGByte6.Size = new System.Drawing.Size(100, 20);
            this.txtMMICFGByte6.TabIndex = 128;
            // 
            // txtSWTPhaseCompFactor
            // 
            this.txtSWTPhaseCompFactor.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtSWTPhaseCompFactor.Enabled = false;
            this.txtSWTPhaseCompFactor.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSWTPhaseCompFactor.Location = new System.Drawing.Point(520, 289);
            this.txtSWTPhaseCompFactor.Name = "txtSWTPhaseCompFactor";
            this.txtSWTPhaseCompFactor.ReadOnly = true;
            this.txtSWTPhaseCompFactor.Size = new System.Drawing.Size(100, 20);
            this.txtSWTPhaseCompFactor.TabIndex = 127;
            // 
            // txtSWTNeutralCompFactor
            // 
            this.txtSWTNeutralCompFactor.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtSWTNeutralCompFactor.Enabled = false;
            this.txtSWTNeutralCompFactor.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSWTNeutralCompFactor.Location = new System.Drawing.Point(520, 315);
            this.txtSWTNeutralCompFactor.Name = "txtSWTNeutralCompFactor";
            this.txtSWTNeutralCompFactor.ReadOnly = true;
            this.txtSWTNeutralCompFactor.Size = new System.Drawing.Size(100, 20);
            this.txtSWTNeutralCompFactor.TabIndex = 126;
            // 
            // txtCRCbyte
            // 
            this.txtCRCbyte.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtCRCbyte.Enabled = false;
            this.txtCRCbyte.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCRCbyte.Location = new System.Drawing.Point(521, 341);
            this.txtCRCbyte.Name = "txtCRCbyte";
            this.txtCRCbyte.ReadOnly = true;
            this.txtCRCbyte.Size = new System.Drawing.Size(100, 20);
            this.txtCRCbyte.TabIndex = 125;
            // 
            // txtMMICFGByte2
            // 
            this.txtMMICFGByte2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtMMICFGByte2.Enabled = false;
            this.txtMMICFGByte2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMMICFGByte2.Location = new System.Drawing.Point(520, 159);
            this.txtMMICFGByte2.Name = "txtMMICFGByte2";
            this.txtMMICFGByte2.ReadOnly = true;
            this.txtMMICFGByte2.Size = new System.Drawing.Size(100, 20);
            this.txtMMICFGByte2.TabIndex = 124;
            // 
            // txtMMICFGByte3
            // 
            this.txtMMICFGByte3.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtMMICFGByte3.Enabled = false;
            this.txtMMICFGByte3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMMICFGByte3.Location = new System.Drawing.Point(520, 185);
            this.txtMMICFGByte3.Name = "txtMMICFGByte3";
            this.txtMMICFGByte3.ReadOnly = true;
            this.txtMMICFGByte3.Size = new System.Drawing.Size(100, 20);
            this.txtMMICFGByte3.TabIndex = 123;
            // 
            // txtMMICFGByte4
            // 
            this.txtMMICFGByte4.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtMMICFGByte4.Enabled = false;
            this.txtMMICFGByte4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMMICFGByte4.Location = new System.Drawing.Point(521, 211);
            this.txtMMICFGByte4.Name = "txtMMICFGByte4";
            this.txtMMICFGByte4.ReadOnly = true;
            this.txtMMICFGByte4.Size = new System.Drawing.Size(100, 20);
            this.txtMMICFGByte4.TabIndex = 122;
            // 
            // txtOffsetIPhase
            // 
            this.txtOffsetIPhase.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtOffsetIPhase.Enabled = false;
            this.txtOffsetIPhase.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOffsetIPhase.Location = new System.Drawing.Point(224, 315);
            this.txtOffsetIPhase.Name = "txtOffsetIPhase";
            this.txtOffsetIPhase.ReadOnly = true;
            this.txtOffsetIPhase.Size = new System.Drawing.Size(100, 20);
            this.txtOffsetIPhase.TabIndex = 116;
            // 
            // txtOffsetINeutral
            // 
            this.txtOffsetINeutral.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtOffsetINeutral.Enabled = false;
            this.txtOffsetINeutral.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOffsetINeutral.Location = new System.Drawing.Point(225, 341);
            this.txtOffsetINeutral.Name = "txtOffsetINeutral";
            this.txtOffsetINeutral.ReadOnly = true;
            this.txtOffsetINeutral.Size = new System.Drawing.Size(100, 20);
            this.txtOffsetINeutral.TabIndex = 114;
            // 
            // textBox54
            // 
            this.textBox54.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox54.Enabled = false;
            this.textBox54.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox54.Location = new System.Drawing.Point(224, 315);
            this.textBox54.Name = "textBox54";
            this.textBox54.ReadOnly = true;
            this.textBox54.Size = new System.Drawing.Size(100, 20);
            this.textBox54.TabIndex = 117;
            // 
            // textBox55
            // 
            this.textBox55.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox55.Enabled = false;
            this.textBox55.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox55.Location = new System.Drawing.Point(225, 341);
            this.textBox55.Name = "textBox55";
            this.textBox55.ReadOnly = true;
            this.textBox55.Size = new System.Drawing.Size(100, 20);
            this.textBox55.TabIndex = 115;
            // 
            // txtOffsetPPhase
            // 
            this.txtOffsetPPhase.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtOffsetPPhase.Enabled = false;
            this.txtOffsetPPhase.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOffsetPPhase.Location = new System.Drawing.Point(521, 31);
            this.txtOffsetPPhase.Name = "txtOffsetPPhase";
            this.txtOffsetPPhase.ReadOnly = true;
            this.txtOffsetPPhase.Size = new System.Drawing.Size(100, 20);
            this.txtOffsetPPhase.TabIndex = 113;
            // 
            // txtOffsetPNeutral
            // 
            this.txtOffsetPNeutral.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtOffsetPNeutral.Enabled = false;
            this.txtOffsetPNeutral.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOffsetPNeutral.Location = new System.Drawing.Point(521, 57);
            this.txtOffsetPNeutral.Name = "txtOffsetPNeutral";
            this.txtOffsetPNeutral.ReadOnly = true;
            this.txtOffsetPNeutral.Size = new System.Drawing.Size(100, 20);
            this.txtOffsetPNeutral.TabIndex = 112;
            // 
            // txtCreepPhaseEnergy
            // 
            this.txtCreepPhaseEnergy.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtCreepPhaseEnergy.Enabled = false;
            this.txtCreepPhaseEnergy.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCreepPhaseEnergy.Location = new System.Drawing.Point(521, 83);
            this.txtCreepPhaseEnergy.Name = "txtCreepPhaseEnergy";
            this.txtCreepPhaseEnergy.ReadOnly = true;
            this.txtCreepPhaseEnergy.Size = new System.Drawing.Size(100, 20);
            this.txtCreepPhaseEnergy.TabIndex = 111;
            // 
            // txtCreepNeutralEnergy
            // 
            this.txtCreepNeutralEnergy.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtCreepNeutralEnergy.Enabled = false;
            this.txtCreepNeutralEnergy.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCreepNeutralEnergy.Location = new System.Drawing.Point(521, 109);
            this.txtCreepNeutralEnergy.Name = "txtCreepNeutralEnergy";
            this.txtCreepNeutralEnergy.ReadOnly = true;
            this.txtCreepNeutralEnergy.Size = new System.Drawing.Size(100, 20);
            this.txtCreepNeutralEnergy.TabIndex = 110;
            // 
            // txtFactorV
            // 
            this.txtFactorV.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtFactorV.Enabled = false;
            this.txtFactorV.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFactorV.Location = new System.Drawing.Point(225, 31);
            this.txtFactorV.Name = "txtFactorV";
            this.txtFactorV.ReadOnly = true;
            this.txtFactorV.Size = new System.Drawing.Size(100, 20);
            this.txtFactorV.TabIndex = 107;
            // 
            // txtMMICFGByte1
            // 
            this.txtMMICFGByte1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtMMICFGByte1.Enabled = false;
            this.txtMMICFGByte1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMMICFGByte1.Location = new System.Drawing.Point(521, 135);
            this.txtMMICFGByte1.Name = "txtMMICFGByte1";
            this.txtMMICFGByte1.ReadOnly = true;
            this.txtMMICFGByte1.Size = new System.Drawing.Size(100, 20);
            this.txtMMICFGByte1.TabIndex = 109;
            // 
            // txtFactorIPhase
            // 
            this.txtFactorIPhase.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtFactorIPhase.Enabled = false;
            this.txtFactorIPhase.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFactorIPhase.Location = new System.Drawing.Point(225, 57);
            this.txtFactorIPhase.Name = "txtFactorIPhase";
            this.txtFactorIPhase.ReadOnly = true;
            this.txtFactorIPhase.Size = new System.Drawing.Size(100, 20);
            this.txtFactorIPhase.TabIndex = 105;
            // 
            // textBox63
            // 
            this.textBox63.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox63.Enabled = false;
            this.textBox63.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox63.Location = new System.Drawing.Point(225, 31);
            this.textBox63.Name = "textBox63";
            this.textBox63.ReadOnly = true;
            this.textBox63.Size = new System.Drawing.Size(100, 20);
            this.textBox63.TabIndex = 108;
            // 
            // txtFactorINeutral
            // 
            this.txtFactorINeutral.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtFactorINeutral.Enabled = false;
            this.txtFactorINeutral.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFactorINeutral.Location = new System.Drawing.Point(225, 83);
            this.txtFactorINeutral.Name = "txtFactorINeutral";
            this.txtFactorINeutral.ReadOnly = true;
            this.txtFactorINeutral.Size = new System.Drawing.Size(100, 20);
            this.txtFactorINeutral.TabIndex = 103;
            // 
            // textBox65
            // 
            this.textBox65.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox65.Enabled = false;
            this.textBox65.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox65.Location = new System.Drawing.Point(225, 57);
            this.textBox65.Name = "textBox65";
            this.textBox65.ReadOnly = true;
            this.textBox65.Size = new System.Drawing.Size(100, 20);
            this.textBox65.TabIndex = 106;
            // 
            // txtPhaseP1WH
            // 
            this.txtPhaseP1WH.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtPhaseP1WH.Enabled = false;
            this.txtPhaseP1WH.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhaseP1WH.Location = new System.Drawing.Point(225, 109);
            this.txtPhaseP1WH.Name = "txtPhaseP1WH";
            this.txtPhaseP1WH.ReadOnly = true;
            this.txtPhaseP1WH.Size = new System.Drawing.Size(100, 20);
            this.txtPhaseP1WH.TabIndex = 101;
            // 
            // textBox67
            // 
            this.textBox67.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox67.Enabled = false;
            this.textBox67.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox67.Location = new System.Drawing.Point(225, 83);
            this.textBox67.Name = "textBox67";
            this.textBox67.ReadOnly = true;
            this.textBox67.Size = new System.Drawing.Size(100, 20);
            this.textBox67.TabIndex = 104;
            // 
            // txtNeutralP1WH
            // 
            this.txtNeutralP1WH.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtNeutralP1WH.Enabled = false;
            this.txtNeutralP1WH.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNeutralP1WH.Location = new System.Drawing.Point(225, 135);
            this.txtNeutralP1WH.Name = "txtNeutralP1WH";
            this.txtNeutralP1WH.ReadOnly = true;
            this.txtNeutralP1WH.Size = new System.Drawing.Size(100, 20);
            this.txtNeutralP1WH.TabIndex = 99;
            // 
            // textBox69
            // 
            this.textBox69.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox69.Enabled = false;
            this.textBox69.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox69.Location = new System.Drawing.Point(225, 109);
            this.textBox69.Name = "textBox69";
            this.textBox69.ReadOnly = true;
            this.textBox69.Size = new System.Drawing.Size(100, 20);
            this.textBox69.TabIndex = 102;
            // 
            // txtPhaseISDelay
            // 
            this.txtPhaseISDelay.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtPhaseISDelay.Enabled = false;
            this.txtPhaseISDelay.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhaseISDelay.Location = new System.Drawing.Point(224, 159);
            this.txtPhaseISDelay.Name = "txtPhaseISDelay";
            this.txtPhaseISDelay.ReadOnly = true;
            this.txtPhaseISDelay.Size = new System.Drawing.Size(100, 20);
            this.txtPhaseISDelay.TabIndex = 97;
            // 
            // textBox71
            // 
            this.textBox71.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox71.Enabled = false;
            this.textBox71.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox71.Location = new System.Drawing.Point(225, 135);
            this.textBox71.Name = "textBox71";
            this.textBox71.ReadOnly = true;
            this.textBox71.Size = new System.Drawing.Size(100, 20);
            this.textBox71.TabIndex = 100;
            // 
            // txtNeutralICDelay
            // 
            this.txtNeutralICDelay.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtNeutralICDelay.Enabled = false;
            this.txtNeutralICDelay.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNeutralICDelay.Location = new System.Drawing.Point(224, 185);
            this.txtNeutralICDelay.Name = "txtNeutralICDelay";
            this.txtNeutralICDelay.ReadOnly = true;
            this.txtNeutralICDelay.Size = new System.Drawing.Size(100, 20);
            this.txtNeutralICDelay.TabIndex = 95;
            // 
            // textBox73
            // 
            this.textBox73.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox73.Enabled = false;
            this.textBox73.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox73.Location = new System.Drawing.Point(224, 159);
            this.textBox73.Name = "textBox73";
            this.textBox73.ReadOnly = true;
            this.textBox73.Size = new System.Drawing.Size(100, 20);
            this.textBox73.TabIndex = 98;
            // 
            // txtNeutralPMagSlopeLow
            // 
            this.txtNeutralPMagSlopeLow.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtNeutralPMagSlopeLow.Enabled = false;
            this.txtNeutralPMagSlopeLow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNeutralPMagSlopeLow.Location = new System.Drawing.Point(225, 211);
            this.txtNeutralPMagSlopeLow.Name = "txtNeutralPMagSlopeLow";
            this.txtNeutralPMagSlopeLow.ReadOnly = true;
            this.txtNeutralPMagSlopeLow.Size = new System.Drawing.Size(100, 20);
            this.txtNeutralPMagSlopeLow.TabIndex = 93;
            // 
            // textBox75
            // 
            this.textBox75.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox75.Enabled = false;
            this.textBox75.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox75.Location = new System.Drawing.Point(224, 185);
            this.textBox75.Name = "textBox75";
            this.textBox75.ReadOnly = true;
            this.textBox75.Size = new System.Drawing.Size(100, 20);
            this.textBox75.TabIndex = 96;
            // 
            // txtNeutralPMagSlopeHigh
            // 
            this.txtNeutralPMagSlopeHigh.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtNeutralPMagSlopeHigh.Enabled = false;
            this.txtNeutralPMagSlopeHigh.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNeutralPMagSlopeHigh.Location = new System.Drawing.Point(225, 238);
            this.txtNeutralPMagSlopeHigh.Name = "txtNeutralPMagSlopeHigh";
            this.txtNeutralPMagSlopeHigh.ReadOnly = true;
            this.txtNeutralPMagSlopeHigh.Size = new System.Drawing.Size(100, 20);
            this.txtNeutralPMagSlopeHigh.TabIndex = 91;
            // 
            // textBox77
            // 
            this.textBox77.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox77.Enabled = false;
            this.textBox77.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox77.Location = new System.Drawing.Point(225, 211);
            this.textBox77.Name = "textBox77";
            this.textBox77.ReadOnly = true;
            this.textBox77.Size = new System.Drawing.Size(100, 20);
            this.textBox77.TabIndex = 94;
            // 
            // textBox78
            // 
            this.textBox78.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox78.Enabled = false;
            this.textBox78.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox78.Location = new System.Drawing.Point(225, 238);
            this.textBox78.Name = "textBox78";
            this.textBox78.ReadOnly = true;
            this.textBox78.Size = new System.Drawing.Size(100, 20);
            this.textBox78.TabIndex = 92;
            // 
            // lblCRCbyte
            // 
            this.lblCRCbyte.AutoSize = true;
            this.lblCRCbyte.Location = new System.Drawing.Point(349, 345);
            this.lblCRCbyte.Name = "lblCRCbyte";
            this.lblCRCbyte.Size = new System.Drawing.Size(52, 13);
            this.lblCRCbyte.TabIndex = 90;
            this.lblCRCbyte.Text = "CRC byte";
            // 
            // lblSWTNeutralCompFactor
            // 
            this.lblSWTNeutralCompFactor.AutoSize = true;
            this.lblSWTNeutralCompFactor.Location = new System.Drawing.Point(348, 319);
            this.lblSWTNeutralCompFactor.Name = "lblSWTNeutralCompFactor";
            this.lblSWTNeutralCompFactor.Size = new System.Drawing.Size(141, 13);
            this.lblSWTNeutralCompFactor.TabIndex = 89;
            this.lblSWTNeutralCompFactor.Text = "SWT_Neutral_Comp_Factor";
            // 
            // lblSWTPhaseCompFactor
            // 
            this.lblSWTPhaseCompFactor.AutoSize = true;
            this.lblSWTPhaseCompFactor.Location = new System.Drawing.Point(348, 293);
            this.lblSWTPhaseCompFactor.Name = "lblSWTPhaseCompFactor";
            this.lblSWTPhaseCompFactor.Size = new System.Drawing.Size(137, 13);
            this.lblSWTPhaseCompFactor.TabIndex = 88;
            this.lblSWTPhaseCompFactor.Text = "SWT_Phase_Comp_Factor";
            // 
            // lblMMICFGByte6
            // 
            this.lblMMICFGByte6.AutoSize = true;
            this.lblMMICFGByte6.Location = new System.Drawing.Point(348, 267);
            this.lblMMICFGByte6.Name = "lblMMICFGByte6";
            this.lblMMICFGByte6.Size = new System.Drawing.Size(85, 13);
            this.lblMMICFGByte6.TabIndex = 87;
            this.lblMMICFGByte6.Text = "MMI CFG Byte 6";
            // 
            // lblMMICFGByte5
            // 
            this.lblMMICFGByte5.AutoSize = true;
            this.lblMMICFGByte5.Location = new System.Drawing.Point(349, 241);
            this.lblMMICFGByte5.Name = "lblMMICFGByte5";
            this.lblMMICFGByte5.Size = new System.Drawing.Size(85, 13);
            this.lblMMICFGByte5.TabIndex = 86;
            this.lblMMICFGByte5.Text = "MMI CFG Byte 5";
            // 
            // lblMMICFGByte4
            // 
            this.lblMMICFGByte4.AutoSize = true;
            this.lblMMICFGByte4.Location = new System.Drawing.Point(349, 214);
            this.lblMMICFGByte4.Name = "lblMMICFGByte4";
            this.lblMMICFGByte4.Size = new System.Drawing.Size(85, 13);
            this.lblMMICFGByte4.TabIndex = 85;
            this.lblMMICFGByte4.Text = "MMI CFG Byte 4";
            // 
            // lblMMICFGByte3
            // 
            this.lblMMICFGByte3.AutoSize = true;
            this.lblMMICFGByte3.Location = new System.Drawing.Point(348, 188);
            this.lblMMICFGByte3.Name = "lblMMICFGByte3";
            this.lblMMICFGByte3.Size = new System.Drawing.Size(85, 13);
            this.lblMMICFGByte3.TabIndex = 84;
            this.lblMMICFGByte3.Text = "MMI CFG Byte 3";
            // 
            // lblMMICFGByte2
            // 
            this.lblMMICFGByte2.AutoSize = true;
            this.lblMMICFGByte2.Location = new System.Drawing.Point(348, 162);
            this.lblMMICFGByte2.Name = "lblMMICFGByte2";
            this.lblMMICFGByte2.Size = new System.Drawing.Size(85, 13);
            this.lblMMICFGByte2.TabIndex = 83;
            this.lblMMICFGByte2.Text = "MMI CFG Byte 2";
            // 
            // lblMMICFGByte1
            // 
            this.lblMMICFGByte1.AutoSize = true;
            this.lblMMICFGByte1.Location = new System.Drawing.Point(349, 138);
            this.lblMMICFGByte1.Name = "lblMMICFGByte1";
            this.lblMMICFGByte1.Size = new System.Drawing.Size(85, 13);
            this.lblMMICFGByte1.TabIndex = 82;
            this.lblMMICFGByte1.Text = "MMI CFG Byte 1";
            // 
            // lblCreepNeutralEnergy
            // 
            this.lblCreepNeutralEnergy.AutoSize = true;
            this.lblCreepNeutralEnergy.Location = new System.Drawing.Point(349, 112);
            this.lblCreepNeutralEnergy.Name = "lblCreepNeutralEnergy";
            this.lblCreepNeutralEnergy.Size = new System.Drawing.Size(114, 13);
            this.lblCreepNeutralEnergy.TabIndex = 81;
            this.lblCreepNeutralEnergy.Text = "Creep_Neutral_Energy";
            // 
            // lblCreepPhaseEnergy
            // 
            this.lblCreepPhaseEnergy.AutoSize = true;
            this.lblCreepPhaseEnergy.Location = new System.Drawing.Point(349, 86);
            this.lblCreepPhaseEnergy.Name = "lblCreepPhaseEnergy";
            this.lblCreepPhaseEnergy.Size = new System.Drawing.Size(110, 13);
            this.lblCreepPhaseEnergy.TabIndex = 80;
            this.lblCreepPhaseEnergy.Text = "Creep_Phase_Energy";
            // 
            // lblOffsetPNeutral
            // 
            this.lblOffsetPNeutral.AutoSize = true;
            this.lblOffsetPNeutral.Location = new System.Drawing.Point(349, 60);
            this.lblOffsetPNeutral.Name = "lblOffsetPNeutral";
            this.lblOffsetPNeutral.Size = new System.Drawing.Size(88, 13);
            this.lblOffsetPNeutral.TabIndex = 79;
            this.lblOffsetPNeutral.Text = "Offset_P_Neutral";
            // 
            // lblOffsetINeutral
            // 
            this.lblOffsetINeutral.AutoSize = true;
            this.lblOffsetINeutral.Location = new System.Drawing.Point(53, 344);
            this.lblOffsetINeutral.Name = "lblOffsetINeutral";
            this.lblOffsetINeutral.Size = new System.Drawing.Size(84, 13);
            this.lblOffsetINeutral.TabIndex = 76;
            this.lblOffsetINeutral.Text = "Offset_I_Neutral";
            // 
            // lblOffsetPPhase
            // 
            this.lblOffsetPPhase.AutoSize = true;
            this.lblOffsetPPhase.Location = new System.Drawing.Point(349, 34);
            this.lblOffsetPPhase.Name = "lblOffsetPPhase";
            this.lblOffsetPPhase.Size = new System.Drawing.Size(84, 13);
            this.lblOffsetPPhase.TabIndex = 78;
            this.lblOffsetPPhase.Text = "Offset_P_Phase";
            // 
            // lblOffsetIPhase
            // 
            this.lblOffsetIPhase.AutoSize = true;
            this.lblOffsetIPhase.Location = new System.Drawing.Point(52, 318);
            this.lblOffsetIPhase.Name = "lblOffsetIPhase";
            this.lblOffsetIPhase.Size = new System.Drawing.Size(80, 13);
            this.lblOffsetIPhase.TabIndex = 74;
            this.lblOffsetIPhase.Text = "Offset_I_Phase";
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Location = new System.Drawing.Point(53, 344);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(84, 13);
            this.label30.TabIndex = 77;
            this.label30.Text = "Offset_I_Neutral";
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(52, 318);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(80, 13);
            this.label32.TabIndex = 75;
            this.label32.Text = "Offset_I_Phase";
            // 
            // lblNeutralPMagSlopeHigh
            // 
            this.lblNeutralPMagSlopeHigh.AutoSize = true;
            this.lblNeutralPMagSlopeHigh.Location = new System.Drawing.Point(55, 241);
            this.lblNeutralPMagSlopeHigh.Name = "lblNeutralPMagSlopeHigh";
            this.lblNeutralPMagSlopeHigh.Size = new System.Drawing.Size(82, 13);
            this.lblNeutralPMagSlopeHigh.TabIndex = 68;
            this.lblNeutralPMagSlopeHigh.Text = "Neutral_P_1Var";
            // 
            // lblNeutralPMagSlopeLow
            // 
            this.lblNeutralPMagSlopeLow.AutoSize = true;
            this.lblNeutralPMagSlopeLow.Location = new System.Drawing.Point(55, 218);
            this.lblNeutralPMagSlopeLow.Name = "lblNeutralPMagSlopeLow";
            this.lblNeutralPMagSlopeLow.Size = new System.Drawing.Size(78, 13);
            this.lblNeutralPMagSlopeLow.TabIndex = 66;
            this.lblNeutralPMagSlopeLow.Text = "Phase_P_1Var";
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.Location = new System.Drawing.Point(55, 241);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(78, 13);
            this.label38.TabIndex = 69;
            this.label38.Text = "Phase_P_1Var";
            // 
            // lblNeutralICDelay
            // 
            this.lblNeutralICDelay.AutoSize = true;
            this.lblNeutralICDelay.Location = new System.Drawing.Point(54, 188);
            this.lblNeutralICDelay.Name = "lblNeutralICDelay";
            this.lblNeutralICDelay.Size = new System.Drawing.Size(90, 13);
            this.lblNeutralICDelay.TabIndex = 64;
            this.lblNeutralICDelay.Text = "Neutral_IC_Delay";
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.Location = new System.Drawing.Point(57, 218);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(78, 13);
            this.label40.TabIndex = 67;
            this.label40.Text = "Phase_P_1Var";
            // 
            // lblPhaseISDelay
            // 
            this.lblPhaseISDelay.AutoSize = true;
            this.lblPhaseISDelay.Location = new System.Drawing.Point(54, 162);
            this.lblPhaseISDelay.Name = "lblPhaseISDelay";
            this.lblPhaseISDelay.Size = new System.Drawing.Size(86, 13);
            this.lblPhaseISDelay.TabIndex = 62;
            this.lblPhaseISDelay.Text = "Phase_IS_Delay";
            // 
            // label42
            // 
            this.label42.AutoSize = true;
            this.label42.Location = new System.Drawing.Point(54, 188);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(90, 13);
            this.label42.TabIndex = 65;
            this.label42.Text = "Neutral_IC_Delay";
            // 
            // lblNeutralP1WH
            // 
            this.lblNeutralP1WH.AutoSize = true;
            this.lblNeutralP1WH.Location = new System.Drawing.Point(55, 138);
            this.lblNeutralP1WH.Name = "lblNeutralP1WH";
            this.lblNeutralP1WH.Size = new System.Drawing.Size(85, 13);
            this.lblNeutralP1WH.TabIndex = 60;
            this.lblNeutralP1WH.Text = "Neutral_P_1WH";
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.Location = new System.Drawing.Point(54, 162);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(86, 13);
            this.label44.TabIndex = 63;
            this.label44.Text = "Phase_IS_Delay";
            // 
            // lblPhaseP1WH
            // 
            this.lblPhaseP1WH.AutoSize = true;
            this.lblPhaseP1WH.Location = new System.Drawing.Point(54, 112);
            this.lblPhaseP1WH.Name = "lblPhaseP1WH";
            this.lblPhaseP1WH.Size = new System.Drawing.Size(81, 13);
            this.lblPhaseP1WH.TabIndex = 58;
            this.lblPhaseP1WH.Text = "Phase_P_1WH";
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.Location = new System.Drawing.Point(55, 138);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(85, 13);
            this.label46.TabIndex = 61;
            this.label46.Text = "Neutral_P_1WH";
            // 
            // lblFactorINeutral
            // 
            this.lblFactorINeutral.AutoSize = true;
            this.lblFactorINeutral.Location = new System.Drawing.Point(54, 86);
            this.lblFactorINeutral.Name = "lblFactorINeutral";
            this.lblFactorINeutral.Size = new System.Drawing.Size(86, 13);
            this.lblFactorINeutral.TabIndex = 56;
            this.lblFactorINeutral.Text = "Factor_I_Neutral";
            // 
            // label48
            // 
            this.label48.AutoSize = true;
            this.label48.Location = new System.Drawing.Point(54, 112);
            this.label48.Name = "label48";
            this.label48.Size = new System.Drawing.Size(81, 13);
            this.label48.TabIndex = 59;
            this.label48.Text = "Phase_P_1WH";
            // 
            // lblFactorIPhase
            // 
            this.lblFactorIPhase.AutoSize = true;
            this.lblFactorIPhase.Location = new System.Drawing.Point(55, 60);
            this.lblFactorIPhase.Name = "lblFactorIPhase";
            this.lblFactorIPhase.Size = new System.Drawing.Size(82, 13);
            this.lblFactorIPhase.TabIndex = 54;
            this.lblFactorIPhase.Text = "Factor_I_Phase";
            // 
            // label50
            // 
            this.label50.AutoSize = true;
            this.label50.Location = new System.Drawing.Point(54, 86);
            this.label50.Name = "label50";
            this.label50.Size = new System.Drawing.Size(86, 13);
            this.label50.TabIndex = 57;
            this.label50.Text = "Factor_I_Neutral";
            // 
            // lblFactorV
            // 
            this.lblFactorV.AutoSize = true;
            this.lblFactorV.Location = new System.Drawing.Point(54, 35);
            this.lblFactorV.Name = "lblFactorV";
            this.lblFactorV.Size = new System.Drawing.Size(50, 13);
            this.lblFactorV.TabIndex = 52;
            this.lblFactorV.Text = "Factor_V";
            // 
            // label52
            // 
            this.label52.AutoSize = true;
            this.label52.Location = new System.Drawing.Point(53, 60);
            this.label52.Name = "label52";
            this.label52.Size = new System.Drawing.Size(82, 13);
            this.label52.TabIndex = 55;
            this.label52.Text = "Factor_I_Phase";
            // 
            // label53
            // 
            this.label53.AutoSize = true;
            this.label53.Location = new System.Drawing.Point(54, 35);
            this.label53.Name = "label53";
            this.label53.Size = new System.Drawing.Size(50, 13);
            this.label53.TabIndex = 53;
            this.label53.Text = "Factor_V";
            // 
            // frmReadCalibrationData
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(661, 470);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.panelReadCalibrationdata);
            this.Controls.Add(this.grpCalibrationData);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReadCalibrationData";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Read Calibration Data";
            this.Load += new System.EventHandler(this.frmReadCalibrationData_Load);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.panelReadCalibrationdata.ResumeLayout(false);
            this.grpCalibrationData.ResumeLayout(false);
            this.grpCalibrationData.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel stslblReadStatus;
        private System.Windows.Forms.ToolStripStatusLabel stslblmsg;
        private System.Windows.Forms.Panel panelReadCalibrationdata;
        private System.Windows.Forms.Button btnReadCalibData;
        private System.Windows.Forms.Button btnSaveCalibData;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox grpCalibrationData;
        private System.Windows.Forms.TextBox txtMMICFGByte5;
        private System.Windows.Forms.TextBox txtMMICFGByte6;
        private System.Windows.Forms.TextBox txtSWTPhaseCompFactor;
        private System.Windows.Forms.TextBox txtSWTNeutralCompFactor;
        private System.Windows.Forms.TextBox txtCRCbyte;
        private System.Windows.Forms.TextBox txtMMICFGByte2;
        private System.Windows.Forms.TextBox txtMMICFGByte3;
        private System.Windows.Forms.TextBox txtMMICFGByte4;
        private System.Windows.Forms.TextBox txtOffsetIPhase;
        private System.Windows.Forms.TextBox txtOffsetINeutral;
        private System.Windows.Forms.TextBox textBox54;
        private System.Windows.Forms.TextBox textBox55;
        private System.Windows.Forms.TextBox txtOffsetPPhase;
        private System.Windows.Forms.TextBox txtOffsetPNeutral;
        private System.Windows.Forms.TextBox txtCreepPhaseEnergy;
        private System.Windows.Forms.TextBox txtCreepNeutralEnergy;
        private System.Windows.Forms.TextBox txtFactorV;
        private System.Windows.Forms.TextBox txtMMICFGByte1;
        private System.Windows.Forms.TextBox txtFactorIPhase;
        private System.Windows.Forms.TextBox textBox63;
        private System.Windows.Forms.TextBox txtFactorINeutral;
        private System.Windows.Forms.TextBox textBox65;
        private System.Windows.Forms.TextBox txtPhaseP1WH;
        private System.Windows.Forms.TextBox textBox67;
        private System.Windows.Forms.TextBox txtNeutralP1WH;
        private System.Windows.Forms.TextBox textBox69;
        private System.Windows.Forms.TextBox txtPhaseISDelay;
        private System.Windows.Forms.TextBox textBox71;
        private System.Windows.Forms.TextBox txtNeutralICDelay;
        private System.Windows.Forms.TextBox textBox73;
        private System.Windows.Forms.TextBox txtNeutralPMagSlopeLow;
        private System.Windows.Forms.TextBox textBox75;
        private System.Windows.Forms.TextBox textBox77;
        private System.Windows.Forms.Label lblCRCbyte;
        private System.Windows.Forms.Label lblSWTNeutralCompFactor;
        private System.Windows.Forms.Label lblSWTPhaseCompFactor;
        private System.Windows.Forms.Label lblMMICFGByte6;
        private System.Windows.Forms.Label lblMMICFGByte5;
        private System.Windows.Forms.Label lblMMICFGByte4;
        private System.Windows.Forms.Label lblMMICFGByte3;
        private System.Windows.Forms.Label lblMMICFGByte2;
        private System.Windows.Forms.Label lblMMICFGByte1;
        private System.Windows.Forms.Label lblCreepNeutralEnergy;
        private System.Windows.Forms.Label lblCreepPhaseEnergy;
        private System.Windows.Forms.Label lblOffsetPNeutral;
        private System.Windows.Forms.Label lblOffsetINeutral;
        private System.Windows.Forms.Label lblOffsetPPhase;
        private System.Windows.Forms.Label lblOffsetIPhase;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label lblNeutralPMagSlopeLow;
        private System.Windows.Forms.Label lblNeutralICDelay;
        private System.Windows.Forms.Label label40;
        private System.Windows.Forms.Label lblPhaseISDelay;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.Label lblNeutralP1WH;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.Label lblPhaseP1WH;
        private System.Windows.Forms.Label label46;
        private System.Windows.Forms.Label lblFactorINeutral;
        private System.Windows.Forms.Label label48;
        private System.Windows.Forms.Label lblFactorIPhase;
        private System.Windows.Forms.Label label50;
        private System.Windows.Forms.Label lblFactorV;
        private System.Windows.Forms.Label label52;
        private System.Windows.Forms.Label label53;
        private System.Windows.Forms.TextBox txtNeutralPMagSlopeHigh;
        private System.Windows.Forms.TextBox textBox78;
        private System.Windows.Forms.Label lblNeutralPMagSlopeHigh;
        private System.Windows.Forms.Label label38;
    }
}