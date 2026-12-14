namespace APP_1PhaseNonDLMS
{
    partial class frmMeterCalibration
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
            this.grpCalibrationAll = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.grpReset = new System.Windows.Forms.GroupBox();
            this.grpParameters = new System.Windows.Forms.GroupBox();
            this.chkAll = new System.Windows.Forms.CheckBox();
            this.chkVoltageCalib = new System.Windows.Forms.CheckBox();
            this.chkPhaseCalib = new System.Windows.Forms.CheckBox();
            this.chkNeutralCalib = new System.Windows.Forms.CheckBox();
            this.btnReset = new System.Windows.Forms.Button();
            this.grpResetParam = new System.Windows.Forms.GroupBox();
            this.Option_Neutral = new System.Windows.Forms.RadioButton();
            this.option_Phase = new System.Windows.Forms.RadioButton();
            this.Option_NeutralCurrent = new System.Windows.Forms.RadioButton();
            this.Option_Phasecurrent = new System.Windows.Forms.RadioButton();
            this.Option_voltage = new System.Windows.Forms.RadioButton();
            this.txt_NeutralCurrent = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_Neutral = new System.Windows.Forms.TextBox();
            this.txt_phaseCurrent = new System.Windows.Forms.TextBox();
            this.txt_Voltage = new System.Windows.Forms.TextBox();
            this.txt_Phase = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txt_calPC = new System.Windows.Forms.TextBox();
            this.txt_calNC = new System.Windows.Forms.TextBox();
            this.txt_calvoltage = new System.Windows.Forms.TextBox();
            this.txt_calNeutral = new System.Windows.Forms.TextBox();
            this.txt_calPhase = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnread = new System.Windows.Forms.Button();
            this.btncalibrate = new System.Windows.Forms.Button();
            this.grpPmax = new System.Windows.Forms.GroupBox();
            this.grpTemerature = new System.Windows.Forms.GroupBox();
            this.txtMeterTemerature = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tb_temperature = new System.Windows.Forms.TextBox();
            this.cmbCommandType = new System.Windows.Forms.ComboBox();
            this.btnReadPmax = new System.Windows.Forms.Button();
            this.cmdWrite = new System.Windows.Forms.Button();
            this.grpPmaxValue = new System.Windows.Forms.GroupBox();
            this.cmbPmax = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.grpMgThreshold = new System.Windows.Forms.GroupBox();
            this.rd1060 = new System.Windows.Forms.RadioButton();
            this.rd530 = new System.Windows.Forms.RadioButton();
            this.txtMgThreshold1060 = new System.Windows.Forms.TextBox();
            this.txtMgThreshold530 = new System.Windows.Forms.TextBox();
            this.btncalculate = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.stsMeterCalibration = new System.Windows.Forms.StatusStrip();
            this.stslblmsg = new System.Windows.Forms.ToolStripStatusLabel();
            this.grpCalibrationAll.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.grpReset.SuspendLayout();
            this.grpParameters.SuspendLayout();
            this.grpResetParam.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.grpPmax.SuspendLayout();
            this.grpTemerature.SuspendLayout();
            this.grpPmaxValue.SuspendLayout();
            this.grpMgThreshold.SuspendLayout();
            this.stsMeterCalibration.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpCalibrationAll
            // 
            this.grpCalibrationAll.Controls.Add(this.groupBox4);
            this.grpCalibrationAll.Controls.Add(this.grpPmax);
            this.grpCalibrationAll.Controls.Add(this.btncalculate);
            this.grpCalibrationAll.Controls.Add(this.btnCancel);
            this.grpCalibrationAll.ForeColor = System.Drawing.Color.Black;
            this.grpCalibrationAll.Location = new System.Drawing.Point(12, 5);
            this.grpCalibrationAll.Name = "grpCalibrationAll";
            this.grpCalibrationAll.Size = new System.Drawing.Size(629, 461);
            this.grpCalibrationAll.TabIndex = 30;
            this.grpCalibrationAll.TabStop = false;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.grpReset);
            this.groupBox4.Controls.Add(this.grpResetParam);
            this.groupBox4.Controls.Add(this.groupBox1);
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Controls.Add(this.btnread);
            this.groupBox4.Controls.Add(this.btncalibrate);
            this.groupBox4.Location = new System.Drawing.Point(16, 11);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(599, 273);
            this.groupBox4.TabIndex = 70;
            this.groupBox4.TabStop = false;
            // 
            // grpReset
            // 
            this.grpReset.Controls.Add(this.grpParameters);
            this.grpReset.Controls.Add(this.btnReset);
            this.grpReset.Location = new System.Drawing.Point(407, 18);
            this.grpReset.Name = "grpReset";
            this.grpReset.Size = new System.Drawing.Size(179, 232);
            this.grpReset.TabIndex = 106;
            this.grpReset.TabStop = false;
            this.grpReset.Text = "Reset Parameters";
            // 
            // grpParameters
            // 
            this.grpParameters.Controls.Add(this.chkAll);
            this.grpParameters.Controls.Add(this.chkVoltageCalib);
            this.grpParameters.Controls.Add(this.chkPhaseCalib);
            this.grpParameters.Controls.Add(this.chkNeutralCalib);
            this.grpParameters.Location = new System.Drawing.Point(17, 16);
            this.grpParameters.Name = "grpParameters";
            this.grpParameters.Size = new System.Drawing.Size(147, 171);
            this.grpParameters.TabIndex = 102;
            this.grpParameters.TabStop = false;
            // 
            // chkAll
            // 
            this.chkAll.AutoSize = true;
            this.chkAll.Location = new System.Drawing.Point(11, 133);
            this.chkAll.Name = "chkAll";
            this.chkAll.Size = new System.Drawing.Size(37, 17);
            this.chkAll.TabIndex = 3;
            this.chkAll.Text = "All";
            this.chkAll.UseVisualStyleBackColor = true;
            this.chkAll.CheckedChanged += new System.EventHandler(this.chkAll_CheckedChanged);
            // 
            // chkVoltageCalib
            // 
            this.chkVoltageCalib.AutoSize = true;
            this.chkVoltageCalib.Location = new System.Drawing.Point(11, 96);
            this.chkVoltageCalib.Name = "chkVoltageCalib";
            this.chkVoltageCalib.Size = new System.Drawing.Size(91, 17);
            this.chkVoltageCalib.TabIndex = 2;
            this.chkVoltageCalib.Text = "Voltage Read";
            this.chkVoltageCalib.UseVisualStyleBackColor = true;
            this.chkVoltageCalib.CheckedChanged += new System.EventHandler(this.chkVoltageCalib_CheckedChanged);
            // 
            // chkPhaseCalib
            // 
            this.chkPhaseCalib.AutoSize = true;
            this.chkPhaseCalib.Location = new System.Drawing.Point(11, 59);
            this.chkPhaseCalib.Name = "chkPhaseCalib";
            this.chkPhaseCalib.Size = new System.Drawing.Size(108, 17);
            this.chkPhaseCalib.TabIndex = 1;
            this.chkPhaseCalib.Text = "Phase Calibration";
            this.chkPhaseCalib.UseVisualStyleBackColor = true;
            this.chkPhaseCalib.CheckedChanged += new System.EventHandler(this.chkPhaseCalib_CheckedChanged);
            // 
            // chkNeutralCalib
            // 
            this.chkNeutralCalib.AutoSize = true;
            this.chkNeutralCalib.Location = new System.Drawing.Point(11, 22);
            this.chkNeutralCalib.Name = "chkNeutralCalib";
            this.chkNeutralCalib.Size = new System.Drawing.Size(112, 17);
            this.chkNeutralCalib.TabIndex = 0;
            this.chkNeutralCalib.Text = "Neutral Calibration";
            this.chkNeutralCalib.UseVisualStyleBackColor = true;
            this.chkNeutralCalib.CheckedChanged += new System.EventHandler(this.chkNeutralCalib_CheckedChanged);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(69, 193);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(95, 29);
            this.btnReset.TabIndex = 101;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // grpResetParam
            // 
            this.grpResetParam.Controls.Add(this.Option_Neutral);
            this.grpResetParam.Controls.Add(this.option_Phase);
            this.grpResetParam.Controls.Add(this.Option_NeutralCurrent);
            this.grpResetParam.Controls.Add(this.Option_Phasecurrent);
            this.grpResetParam.Controls.Add(this.Option_voltage);
            this.grpResetParam.Controls.Add(this.txt_NeutralCurrent);
            this.grpResetParam.Controls.Add(this.label3);
            this.grpResetParam.Controls.Add(this.txt_Neutral);
            this.grpResetParam.Controls.Add(this.txt_phaseCurrent);
            this.grpResetParam.Controls.Add(this.txt_Voltage);
            this.grpResetParam.Controls.Add(this.txt_Phase);
            this.grpResetParam.Location = new System.Drawing.Point(12, 15);
            this.grpResetParam.Name = "grpResetParam";
            this.grpResetParam.Size = new System.Drawing.Size(237, 187);
            this.grpResetParam.TabIndex = 103;
            this.grpResetParam.TabStop = false;
            this.grpResetParam.Text = "Parameters";
            // 
            // Option_Neutral
            // 
            this.Option_Neutral.AutoSize = true;
            this.Option_Neutral.Location = new System.Drawing.Point(14, 56);
            this.Option_Neutral.Name = "Option_Neutral";
            this.Option_Neutral.Size = new System.Drawing.Size(135, 17);
            this.Option_Neutral.TabIndex = 102;
            this.Option_Neutral.TabStop = true;
            this.Option_Neutral.Text = "Neutral UPF Calibration";
            this.Option_Neutral.UseVisualStyleBackColor = true;
            this.Option_Neutral.CheckedChanged += new System.EventHandler(this.Option_Neutral_CheckedChanged);
            // 
            // option_Phase
            // 
            this.option_Phase.AutoSize = true;
            this.option_Phase.Location = new System.Drawing.Point(14, 27);
            this.option_Phase.Name = "option_Phase";
            this.option_Phase.Size = new System.Drawing.Size(131, 17);
            this.option_Phase.TabIndex = 101;
            this.option_Phase.TabStop = true;
            this.option_Phase.Text = "Phase UPF Calibration";
            this.option_Phase.UseVisualStyleBackColor = true;
            this.option_Phase.CheckedChanged += new System.EventHandler(this.option_Phase_CheckedChanged);
            // 
            // Option_NeutralCurrent
            // 
            this.Option_NeutralCurrent.AutoSize = true;
            this.Option_NeutralCurrent.Location = new System.Drawing.Point(9, 155);
            this.Option_NeutralCurrent.Name = "Option_NeutralCurrent";
            this.Option_NeutralCurrent.Size = new System.Drawing.Size(139, 17);
            this.Option_NeutralCurrent.TabIndex = 100;
            this.Option_NeutralCurrent.TabStop = true;
            this.Option_NeutralCurrent.Text = "Neutral Lag Calibration *";
            this.Option_NeutralCurrent.UseVisualStyleBackColor = true;
            this.Option_NeutralCurrent.CheckedChanged += new System.EventHandler(this.Option_NeutralCurrent_CheckedChanged);
            // 
            // Option_Phasecurrent
            // 
            this.Option_Phasecurrent.AutoSize = true;
            this.Option_Phasecurrent.Location = new System.Drawing.Point(9, 127);
            this.Option_Phasecurrent.Name = "Option_Phasecurrent";
            this.Option_Phasecurrent.Size = new System.Drawing.Size(135, 17);
            this.Option_Phasecurrent.TabIndex = 99;
            this.Option_Phasecurrent.TabStop = true;
            this.Option_Phasecurrent.Text = "Phase Lag Calibration *";
            this.Option_Phasecurrent.UseVisualStyleBackColor = true;
            this.Option_Phasecurrent.CheckedChanged += new System.EventHandler(this.Option_Phasecurrent_CheckedChanged);
            // 
            // Option_voltage
            // 
            this.Option_voltage.AutoSize = true;
            this.Option_voltage.Enabled = false;
            this.Option_voltage.Location = new System.Drawing.Point(9, 99);
            this.Option_voltage.Name = "Option_voltage";
            this.Option_voltage.Size = new System.Drawing.Size(61, 17);
            this.Option_voltage.TabIndex = 98;
            this.Option_voltage.TabStop = true;
            this.Option_voltage.Text = "Voltage";
            this.Option_voltage.UseVisualStyleBackColor = true;
            this.Option_voltage.CheckedChanged += new System.EventHandler(this.Option_voltage_CheckedChanged);
            // 
            // txt_NeutralCurrent
            // 
            this.txt_NeutralCurrent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_NeutralCurrent.Location = new System.Drawing.Point(159, 153);
            this.txt_NeutralCurrent.MaxLength = 6;
            this.txt_NeutralCurrent.Name = "txt_NeutralCurrent";
            this.txt_NeutralCurrent.ReadOnly = true;
            this.txt_NeutralCurrent.Size = new System.Drawing.Size(60, 22);
            this.txt_NeutralCurrent.TabIndex = 97;
            this.txt_NeutralCurrent.Text = "00.00";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(113, 151);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(18, 24);
            this.label3.TabIndex = 92;
            this.label3.Text = "*";
            // 
            // txt_Neutral
            // 
            this.txt_Neutral.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Neutral.Location = new System.Drawing.Point(159, 53);
            this.txt_Neutral.MaxLength = 6;
            this.txt_Neutral.Name = "txt_Neutral";
            this.txt_Neutral.Size = new System.Drawing.Size(60, 22);
            this.txt_Neutral.TabIndex = 72;
            this.txt_Neutral.Text = "+00.00";
            this.txt_Neutral.Visible = false;
            // 
            // txt_phaseCurrent
            // 
            this.txt_phaseCurrent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_phaseCurrent.Location = new System.Drawing.Point(159, 124);
            this.txt_phaseCurrent.MaxLength = 6;
            this.txt_phaseCurrent.Name = "txt_phaseCurrent";
            this.txt_phaseCurrent.ReadOnly = true;
            this.txt_phaseCurrent.Size = new System.Drawing.Size(60, 22);
            this.txt_phaseCurrent.TabIndex = 75;
            this.txt_phaseCurrent.Text = "00.00";
            // 
            // txt_Voltage
            // 
            this.txt_Voltage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Voltage.Location = new System.Drawing.Point(159, 96);
            this.txt_Voltage.MaxLength = 6;
            this.txt_Voltage.Name = "txt_Voltage";
            this.txt_Voltage.ReadOnly = true;
            this.txt_Voltage.Size = new System.Drawing.Size(60, 22);
            this.txt_Voltage.TabIndex = 74;
            this.txt_Voltage.Text = "000";
            // 
            // txt_Phase
            // 
            this.txt_Phase.AcceptsReturn = true;
            this.txt_Phase.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Phase.Location = new System.Drawing.Point(159, 22);
            this.txt_Phase.MaxLength = 6;
            this.txt_Phase.Name = "txt_Phase";
            this.txt_Phase.Size = new System.Drawing.Size(60, 22);
            this.txt_Phase.TabIndex = 70;
            this.txt_Phase.Text = "+00.00";
            this.txt_Phase.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txt_calPC);
            this.groupBox1.Controls.Add(this.txt_calNC);
            this.groupBox1.Controls.Add(this.txt_calvoltage);
            this.groupBox1.Controls.Add(this.txt_calNeutral);
            this.groupBox1.Controls.Add(this.txt_calPhase);
            this.groupBox1.Location = new System.Drawing.Point(270, 17);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(117, 185);
            this.groupBox1.TabIndex = 102;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Calculated Factors";
            // 
            // txt_calPC
            // 
            this.txt_calPC.Location = new System.Drawing.Point(17, 122);
            this.txt_calPC.MaxLength = 6;
            this.txt_calPC.Name = "txt_calPC";
            this.txt_calPC.ReadOnly = true;
            this.txt_calPC.Size = new System.Drawing.Size(90, 20);
            this.txt_calPC.TabIndex = 67;
            // 
            // txt_calNC
            // 
            this.txt_calNC.Location = new System.Drawing.Point(17, 152);
            this.txt_calNC.MaxLength = 6;
            this.txt_calNC.Name = "txt_calNC";
            this.txt_calNC.ReadOnly = true;
            this.txt_calNC.Size = new System.Drawing.Size(90, 20);
            this.txt_calNC.TabIndex = 96;
            // 
            // txt_calvoltage
            // 
            this.txt_calvoltage.Location = new System.Drawing.Point(17, 94);
            this.txt_calvoltage.MaxLength = 6;
            this.txt_calvoltage.Name = "txt_calvoltage";
            this.txt_calvoltage.ReadOnly = true;
            this.txt_calvoltage.Size = new System.Drawing.Size(90, 20);
            this.txt_calvoltage.TabIndex = 66;
            // 
            // txt_calNeutral
            // 
            this.txt_calNeutral.Location = new System.Drawing.Point(17, 53);
            this.txt_calNeutral.MaxLength = 6;
            this.txt_calNeutral.Name = "txt_calNeutral";
            this.txt_calNeutral.ReadOnly = true;
            this.txt_calNeutral.Size = new System.Drawing.Size(90, 20);
            this.txt_calNeutral.TabIndex = 63;
            // 
            // txt_calPhase
            // 
            this.txt_calPhase.Location = new System.Drawing.Point(17, 19);
            this.txt_calPhase.MaxLength = 6;
            this.txt_calPhase.Name = "txt_calPhase";
            this.txt_calPhase.ReadOnly = true;
            this.txt_calPhase.Size = new System.Drawing.Size(90, 20);
            this.txt_calPhase.TabIndex = 62;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Blue;
            this.label7.Location = new System.Drawing.Point(37, 211);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(85, 13);
            this.label7.TabIndex = 105;
            this.label7.Text = "Optional Feature";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(21, 211);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(18, 24);
            this.label6.TabIndex = 104;
            this.label6.Text = "*";
            // 
            // btnread
            // 
            this.btnread.Location = new System.Drawing.Point(208, 221);
            this.btnread.Name = "btnread";
            this.btnread.Size = new System.Drawing.Size(95, 29);
            this.btnread.TabIndex = 100;
            this.btnread.Text = "Read";
            this.btnread.UseVisualStyleBackColor = true;
            this.btnread.Click += new System.EventHandler(this.btnread_Click);
            // 
            // btncalibrate
            // 
            this.btncalibrate.Location = new System.Drawing.Point(310, 221);
            this.btncalibrate.Name = "btncalibrate";
            this.btncalibrate.Size = new System.Drawing.Size(95, 29);
            this.btncalibrate.TabIndex = 99;
            this.btncalibrate.Text = "Calibrate";
            this.btncalibrate.UseVisualStyleBackColor = true;
            this.btncalibrate.Click += new System.EventHandler(this.btncalibrate_Click);
            // 
            // grpPmax
            // 
            this.grpPmax.Controls.Add(this.grpTemerature);
            this.grpPmax.Controls.Add(this.cmbCommandType);
            this.grpPmax.Controls.Add(this.btnReadPmax);
            this.grpPmax.Controls.Add(this.cmdWrite);
            this.grpPmax.Controls.Add(this.grpPmaxValue);
            this.grpPmax.Controls.Add(this.grpMgThreshold);
            this.grpPmax.Location = new System.Drawing.Point(16, 291);
            this.grpPmax.Name = "grpPmax";
            this.grpPmax.Size = new System.Drawing.Size(599, 123);
            this.grpPmax.TabIndex = 99;
            this.grpPmax.TabStop = false;
            // 
            // grpTemerature
            // 
            this.grpTemerature.BackColor = System.Drawing.SystemColors.ControlLight;
            this.grpTemerature.Controls.Add(this.txtMeterTemerature);
            this.grpTemerature.Controls.Add(this.label4);
            this.grpTemerature.Controls.Add(this.label2);
            this.grpTemerature.Controls.Add(this.tb_temperature);
            this.grpTemerature.Location = new System.Drawing.Point(393, 45);
            this.grpTemerature.Name = "grpTemerature";
            this.grpTemerature.Size = new System.Drawing.Size(192, 73);
            this.grpTemerature.TabIndex = 107;
            this.grpTemerature.TabStop = false;
            this.grpTemerature.Text = "Temperature Calibration celcius";
            // 
            // txtMeterTemerature
            // 
            this.txtMeterTemerature.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMeterTemerature.Location = new System.Drawing.Point(79, 42);
            this.txtMeterTemerature.MaxLength = 4;
            this.txtMeterTemerature.Name = "txtMeterTemerature";
            this.txtMeterTemerature.ReadOnly = true;
            this.txtMeterTemerature.Size = new System.Drawing.Size(75, 20);
            this.txtMeterTemerature.TabIndex = 116;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 45);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 13);
            this.label4.TabIndex = 115;
            this.label4.Text = "Meter Value";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(5, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 13);
            this.label2.TabIndex = 114;
            this.label2.Text = "User Input";
            // 
            // tb_temperature
            // 
            this.tb_temperature.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_temperature.Location = new System.Drawing.Point(79, 19);
            this.tb_temperature.MaxLength = 4;
            this.tb_temperature.Name = "tb_temperature";
            this.tb_temperature.Size = new System.Drawing.Size(75, 20);
            this.tb_temperature.TabIndex = 108;
            this.tb_temperature.Text = "00.0";
            // 
            // cmbCommandType
            // 
            this.cmbCommandType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCommandType.FormattingEnabled = true;
            this.cmbCommandType.Items.AddRange(new object[] {
            "Full Load Current Value ( Pmax)",
            "Magnetic Threshold Values",
            "TemperatureCalibration - VIM",
            "TemperatureCalibration - EVI"});
            this.cmbCommandType.Location = new System.Drawing.Point(31, 15);
            this.cmbCommandType.Name = "cmbCommandType";
            this.cmbCommandType.Size = new System.Drawing.Size(191, 21);
            this.cmbCommandType.TabIndex = 112;
            this.cmbCommandType.SelectedIndexChanged += new System.EventHandler(this.cmbCommandType_SelectedIndexChanged);
            // 
            // btnReadPmax
            // 
            this.btnReadPmax.Location = new System.Drawing.Point(309, 10);
            this.btnReadPmax.Name = "btnReadPmax";
            this.btnReadPmax.Size = new System.Drawing.Size(136, 29);
            this.btnReadPmax.TabIndex = 35;
            this.btnReadPmax.Text = "Read";
            this.btnReadPmax.UseVisualStyleBackColor = true;
            this.btnReadPmax.Click += new System.EventHandler(this.btnReadPmax_Click);
            // 
            // cmdWrite
            // 
            this.cmdWrite.Location = new System.Drawing.Point(450, 10);
            this.cmdWrite.Name = "cmdWrite";
            this.cmdWrite.Size = new System.Drawing.Size(136, 29);
            this.cmdWrite.TabIndex = 34;
            this.cmdWrite.Text = "Write";
            this.cmdWrite.UseVisualStyleBackColor = true;
            this.cmdWrite.Click += new System.EventHandler(this.cmdWrite_Click);
            // 
            // grpPmaxValue
            // 
            this.grpPmaxValue.BackColor = System.Drawing.SystemColors.ControlLight;
            this.grpPmaxValue.Controls.Add(this.cmbPmax);
            this.grpPmaxValue.Controls.Add(this.label1);
            this.grpPmaxValue.Location = new System.Drawing.Point(31, 42);
            this.grpPmaxValue.Name = "grpPmaxValue";
            this.grpPmaxValue.Size = new System.Drawing.Size(151, 73);
            this.grpPmaxValue.TabIndex = 114;
            this.grpPmaxValue.TabStop = false;
            this.grpPmaxValue.Text = "Pmax";
            // 
            // cmbPmax
            // 
            this.cmbPmax.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPmax.FormattingEnabled = true;
            this.cmbPmax.Items.AddRange(new object[] {
            "20",
            "30",
            "45",
            "60",
            "75",
            "90"});
            this.cmbPmax.Location = new System.Drawing.Point(20, 22);
            this.cmbPmax.Name = "cmbPmax";
            this.cmbPmax.Size = new System.Drawing.Size(83, 21);
            this.cmbPmax.TabIndex = 111;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(109, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(28, 13);
            this.label1.TabIndex = 113;
            this.label1.Text = "Amp";
            // 
            // grpMgThreshold
            // 
            this.grpMgThreshold.BackColor = System.Drawing.SystemColors.ControlLight;
            this.grpMgThreshold.Controls.Add(this.rd1060);
            this.grpMgThreshold.Controls.Add(this.rd530);
            this.grpMgThreshold.Controls.Add(this.txtMgThreshold1060);
            this.grpMgThreshold.Controls.Add(this.txtMgThreshold530);
            this.grpMgThreshold.Location = new System.Drawing.Point(188, 42);
            this.grpMgThreshold.Name = "grpMgThreshold";
            this.grpMgThreshold.Size = new System.Drawing.Size(199, 73);
            this.grpMgThreshold.TabIndex = 112;
            this.grpMgThreshold.TabStop = false;
            this.grpMgThreshold.Text = "Mgt. Threshold";
            // 
            // rd1060
            // 
            this.rd1060.AutoSize = true;
            this.rd1060.Location = new System.Drawing.Point(28, 42);
            this.rd1060.Name = "rd1060";
            this.rd1060.Size = new System.Drawing.Size(52, 17);
            this.rd1060.TabIndex = 119;
            this.rd1060.TabStop = true;
            this.rd1060.Text = "10-60";
            this.rd1060.UseVisualStyleBackColor = true;
            this.rd1060.CheckedChanged += new System.EventHandler(this.rd1060_CheckedChanged);
            // 
            // rd530
            // 
            this.rd530.AutoSize = true;
            this.rd530.Location = new System.Drawing.Point(29, 14);
            this.rd530.Name = "rd530";
            this.rd530.Size = new System.Drawing.Size(46, 17);
            this.rd530.TabIndex = 118;
            this.rd530.TabStop = true;
            this.rd530.Text = "5-30";
            this.rd530.UseVisualStyleBackColor = true;
            this.rd530.CheckedChanged += new System.EventHandler(this.rd530_CheckedChanged);
            // 
            // txtMgThreshold1060
            // 
            this.txtMgThreshold1060.Location = new System.Drawing.Point(104, 39);
            this.txtMgThreshold1060.MaxLength = 2;
            this.txtMgThreshold1060.Name = "txtMgThreshold1060";
            this.txtMgThreshold1060.Size = new System.Drawing.Size(69, 20);
            this.txtMgThreshold1060.TabIndex = 117;
            this.txtMgThreshold1060.Text = "8";
            // 
            // txtMgThreshold530
            // 
            this.txtMgThreshold530.Location = new System.Drawing.Point(104, 12);
            this.txtMgThreshold530.MaxLength = 2;
            this.txtMgThreshold530.Name = "txtMgThreshold530";
            this.txtMgThreshold530.Size = new System.Drawing.Size(69, 20);
            this.txtMgThreshold530.TabIndex = 116;
            this.txtMgThreshold530.Text = "5";
            // 
            // btncalculate
            // 
            this.btncalculate.Location = new System.Drawing.Point(28, 420);
            this.btncalculate.Name = "btncalculate";
            this.btncalculate.Size = new System.Drawing.Size(69, 29);
            this.btncalculate.TabIndex = 33;
            this.btncalculate.Text = "Calculate";
            this.btncalculate.UseVisualStyleBackColor = true;
            this.btncalculate.Visible = false;
            this.btncalculate.Click += new System.EventHandler(this.btncalculate_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(507, 420);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(95, 29);
            this.btnCancel.TabIndex = 31;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click_1);
            // 
            // stsMeterCalibration
            // 
            this.stsMeterCalibration.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stslblmsg});
            this.stsMeterCalibration.Location = new System.Drawing.Point(0, 476);
            this.stsMeterCalibration.Name = "stsMeterCalibration";
            this.stsMeterCalibration.Size = new System.Drawing.Size(652, 22);
            this.stsMeterCalibration.TabIndex = 31;
            this.stsMeterCalibration.Text = "statusStrip1";
            // 
            // stslblmsg
            // 
            this.stslblmsg.BackColor = System.Drawing.SystemColors.Control;
            this.stslblmsg.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.stslblmsg.ForeColor = System.Drawing.Color.Green;
            this.stslblmsg.Name = "stslblmsg";
            this.stslblmsg.Size = new System.Drawing.Size(10, 17);
            this.stslblmsg.Text = " ";
            // 
            // frmMeterCalibration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(652, 498);
            this.Controls.Add(this.stsMeterCalibration);
            this.Controls.Add(this.grpCalibrationAll);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMeterCalibration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Meter Calibration";
            this.Load += new System.EventHandler(this.frmCalibrationDetails_Load);
            this.grpCalibrationAll.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.grpReset.ResumeLayout(false);
            this.grpParameters.ResumeLayout(false);
            this.grpParameters.PerformLayout();
            this.grpResetParam.ResumeLayout(false);
            this.grpResetParam.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grpPmax.ResumeLayout(false);
            this.grpTemerature.ResumeLayout(false);
            this.grpTemerature.PerformLayout();
            this.grpPmaxValue.ResumeLayout(false);
            this.grpPmaxValue.PerformLayout();
            this.grpMgThreshold.ResumeLayout(false);
            this.grpMgThreshold.PerformLayout();
            this.stsMeterCalibration.ResumeLayout(false);
            this.stsMeterCalibration.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpCalibrationAll;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.StatusStrip stsMeterCalibration;
        private System.Windows.Forms.ToolStripStatusLabel stslblmsg;
        private System.Windows.Forms.Button btncalculate;
        private System.Windows.Forms.GroupBox grpPmax;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox grpResetParam;
        private System.Windows.Forms.RadioButton Option_Neutral;
        private System.Windows.Forms.RadioButton option_Phase;
        private System.Windows.Forms.RadioButton Option_NeutralCurrent;
        private System.Windows.Forms.RadioButton Option_Phasecurrent;
        private System.Windows.Forms.RadioButton Option_voltage;
        private System.Windows.Forms.TextBox txt_NeutralCurrent;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_phaseCurrent;
        private System.Windows.Forms.TextBox txt_Voltage;
        private System.Windows.Forms.TextBox txt_Neutral;
        private System.Windows.Forms.TextBox txt_Phase;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txt_calPC;
        private System.Windows.Forms.TextBox txt_calNC;
        private System.Windows.Forms.TextBox txt_calvoltage;
        private System.Windows.Forms.TextBox txt_calNeutral;
        private System.Windows.Forms.TextBox txt_calPhase;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnread;
        private System.Windows.Forms.Button btncalibrate;
        private System.Windows.Forms.Button cmdWrite;
        private System.Windows.Forms.Button btnReadPmax;
        private System.Windows.Forms.GroupBox grpReset;
        private System.Windows.Forms.GroupBox grpParameters;
        private System.Windows.Forms.CheckBox chkAll;
        private System.Windows.Forms.CheckBox chkVoltageCalib;
        private System.Windows.Forms.CheckBox chkPhaseCalib;
        private System.Windows.Forms.CheckBox chkNeutralCalib;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpMgThreshold;
        private System.Windows.Forms.RadioButton rd1060;
        private System.Windows.Forms.RadioButton rd530;
        private System.Windows.Forms.TextBox txtMgThreshold1060;
        private System.Windows.Forms.TextBox txtMgThreshold530;
        private System.Windows.Forms.ComboBox cmbPmax;
        private System.Windows.Forms.GroupBox grpPmaxValue;
        private System.Windows.Forms.GroupBox grpTemerature;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tb_temperature;
        private System.Windows.Forms.ComboBox cmbCommandType;
        private System.Windows.Forms.TextBox txtMeterTemerature;
        private System.Windows.Forms.Label label4;


    }
}