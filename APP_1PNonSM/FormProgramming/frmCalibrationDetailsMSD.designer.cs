namespace APP_E150MicroStar
{
    partial class frmCalibrationDetailsMSD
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
            this.grpCalibrationDetails = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.tabControlCalibration = new System.Windows.Forms.TabControl();
            this.tabPageDefault = new System.Windows.Forms.TabPage();
            this.cmbCommandType = new System.Windows.Forms.ComboBox();
            this.grpTemerature = new System.Windows.Forms.GroupBox();
            this.txtMeterTemerature = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.tb_temperature = new System.Windows.Forms.TextBox();
            this.txt_NeutralCurrent = new System.Windows.Forms.TextBox();
            this.grpParameters = new System.Windows.Forms.GroupBox();
            this.chkAll = new System.Windows.Forms.CheckBox();
            this.chkVoltageCalib = new System.Windows.Forms.CheckBox();
            this.chkPhaseCalib = new System.Windows.Forms.CheckBox();
            this.chkNeutralCalib = new System.Windows.Forms.CheckBox();
            this.btnReset = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txt_calPC = new System.Windows.Forms.TextBox();
            this.txt_calNC = new System.Windows.Forms.TextBox();
            this.txt_calvoltage = new System.Windows.Forms.TextBox();
            this.txt_calNeutral = new System.Windows.Forms.TextBox();
            this.txt_calPhase = new System.Windows.Forms.TextBox();
            this.lblLine = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btncalculate = new System.Windows.Forms.Button();
            this.rdMagnetCalibration = new System.Windows.Forms.RadioButton();
            this.txtmgtThreshold = new System.Windows.Forms.TextBox();
            this.btnread = new System.Windows.Forms.Button();
            this.Option_voltage = new System.Windows.Forms.RadioButton();
            this.btncalibrate = new System.Windows.Forms.Button();
            this.txt_Phase = new System.Windows.Forms.TextBox();
            this.cmbPmax = new System.Windows.Forms.ComboBox();
            this.option_Phase = new System.Windows.Forms.RadioButton();
            this.Option_Phasecurrent = new System.Windows.Forms.RadioButton();
            this.txt_phaseCurrent = new System.Windows.Forms.TextBox();
            this.Option_NeutralCurrent = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_Neutral = new System.Windows.Forms.TextBox();
            this.txt_Voltage = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Option_Neutral = new System.Windows.Forms.RadioButton();
            this.tabPagesinglePointCalibration = new System.Windows.Forms.TabPage();
            this.btnCancleSinglepoint = new System.Windows.Forms.Button();
            this.btnCalibrateSinglePoint = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.panelCalibration = new System.Windows.Forms.Panel();
            this.rdNeutralUPFCalibration = new System.Windows.Forms.RadioButton();
            this.rdNeutralLagCalibration = new System.Windows.Forms.RadioButton();
            this.rdPhaseUPFCalibration = new System.Windows.Forms.RadioButton();
            this.rdPhaseLagCalibration = new System.Windows.Forms.RadioButton();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtRefActivePower = new System.Windows.Forms.TextBox();
            this.txtRefReactivePower = new System.Windows.Forms.TextBox();
            this.txtRefVoltage = new System.Windows.Forms.TextBox();
            this.txtRefCurrent = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.grpPmax = new System.Windows.Forms.GroupBox();
            this.grpmgtThreshold = new System.Windows.Forms.GroupBox();
            this.grpCalibrationDetails.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.tabControlCalibration.SuspendLayout();
            this.tabPageDefault.SuspendLayout();
            this.grpTemerature.SuspendLayout();
            this.grpParameters.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabPagesinglePointCalibration.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panelCalibration.SuspendLayout();
            this.grpPmax.SuspendLayout();
            this.grpmgtThreshold.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpCalibrationDetails
            // 
            this.grpCalibrationDetails.Controls.Add(this.groupBox4);
            this.grpCalibrationDetails.Controls.Add(this.label6);
            this.grpCalibrationDetails.Controls.Add(this.label7);
            this.grpCalibrationDetails.ForeColor = System.Drawing.Color.Black;
            this.grpCalibrationDetails.Location = new System.Drawing.Point(12, 5);
            this.grpCalibrationDetails.Name = "grpCalibrationDetails";
            this.grpCalibrationDetails.Size = new System.Drawing.Size(508, 418);
            this.grpCalibrationDetails.TabIndex = 30;
            this.grpCalibrationDetails.TabStop = false;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.tabControlCalibration);
            this.groupBox4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox4.Location = new System.Drawing.Point(6, 7);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(496, 392);
            this.groupBox4.TabIndex = 70;
            this.groupBox4.TabStop = false;
            // 
            // tabControlCalibration
            // 
            this.tabControlCalibration.Controls.Add(this.tabPageDefault);
            this.tabControlCalibration.Controls.Add(this.tabPagesinglePointCalibration);
            this.tabControlCalibration.Location = new System.Drawing.Point(7, 12);
            this.tabControlCalibration.Name = "tabControlCalibration";
            this.tabControlCalibration.SelectedIndex = 0;
            this.tabControlCalibration.Size = new System.Drawing.Size(483, 380);
            this.tabControlCalibration.TabIndex = 119;
            // 
            // tabPageDefault
            // 
            this.tabPageDefault.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabPageDefault.Controls.Add(this.grpmgtThreshold);
            this.tabPageDefault.Controls.Add(this.grpPmax);
            this.tabPageDefault.Controls.Add(this.cmbCommandType);
            this.tabPageDefault.Controls.Add(this.grpTemerature);
            this.tabPageDefault.Controls.Add(this.txt_NeutralCurrent);
            this.tabPageDefault.Controls.Add(this.grpParameters);
            this.tabPageDefault.Controls.Add(this.groupBox1);
            this.tabPageDefault.Controls.Add(this.lblLine);
            this.tabPageDefault.Controls.Add(this.btnCancel);
            this.tabPageDefault.Controls.Add(this.btncalculate);
            this.tabPageDefault.Controls.Add(this.rdMagnetCalibration);
            this.tabPageDefault.Controls.Add(this.btnread);
            this.tabPageDefault.Controls.Add(this.Option_voltage);
            this.tabPageDefault.Controls.Add(this.btncalibrate);
            this.tabPageDefault.Controls.Add(this.txt_Phase);
            this.tabPageDefault.Controls.Add(this.option_Phase);
            this.tabPageDefault.Controls.Add(this.Option_Phasecurrent);
            this.tabPageDefault.Controls.Add(this.txt_phaseCurrent);
            this.tabPageDefault.Controls.Add(this.Option_NeutralCurrent);
            this.tabPageDefault.Controls.Add(this.label2);
            this.tabPageDefault.Controls.Add(this.txt_Neutral);
            this.tabPageDefault.Controls.Add(this.txt_Voltage);
            this.tabPageDefault.Controls.Add(this.label3);
            this.tabPageDefault.Controls.Add(this.Option_Neutral);
            this.tabPageDefault.Location = new System.Drawing.Point(4, 22);
            this.tabPageDefault.Name = "tabPageDefault";
            this.tabPageDefault.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageDefault.Size = new System.Drawing.Size(475, 354);
            this.tabPageDefault.TabIndex = 0;
            this.tabPageDefault.Text = "Default Calibration";
            // 
            // cmbCommandType
            // 
            this.cmbCommandType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCommandType.FormattingEnabled = true;
            this.cmbCommandType.Items.AddRange(new object[] {
            "Full Load Current Value ( Pmax)",
            "Magnetic Threshold Values",
            "TemperatureCalibration"});
            this.cmbCommandType.Location = new System.Drawing.Point(63, 201);
            this.cmbCommandType.Name = "cmbCommandType";
            this.cmbCommandType.Size = new System.Drawing.Size(182, 21);
            this.cmbCommandType.TabIndex = 120;
            this.cmbCommandType.SelectedIndexChanged += new System.EventHandler(this.cmbCommandType_SelectedIndexChanged);
            // 
            // grpTemerature
            // 
            this.grpTemerature.BackColor = System.Drawing.SystemColors.ControlLight;
            this.grpTemerature.Controls.Add(this.txtMeterTemerature);
            this.grpTemerature.Controls.Add(this.label10);
            this.grpTemerature.Controls.Add(this.label11);
            this.grpTemerature.Controls.Add(this.tb_temperature);
            this.grpTemerature.Location = new System.Drawing.Point(269, 240);
            this.grpTemerature.Name = "grpTemerature";
            this.grpTemerature.Size = new System.Drawing.Size(193, 73);
            this.grpTemerature.TabIndex = 119;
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
            this.txtMeterTemerature.Size = new System.Drawing.Size(99, 20);
            this.txtMeterTemerature.TabIndex = 116;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 45);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(64, 13);
            this.label10.TabIndex = 115;
            this.label10.Text = "Meter Value";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(5, 19);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(56, 13);
            this.label11.TabIndex = 114;
            this.label11.Text = "User Input";
            // 
            // tb_temperature
            // 
            this.tb_temperature.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_temperature.Location = new System.Drawing.Point(79, 19);
            this.tb_temperature.MaxLength = 4;
            this.tb_temperature.Name = "tb_temperature";
            this.tb_temperature.Size = new System.Drawing.Size(99, 20);
            this.tb_temperature.TabIndex = 108;
            this.tb_temperature.Text = "00.0";
            // 
            // txt_NeutralCurrent
            // 
            this.txt_NeutralCurrent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_NeutralCurrent.Location = new System.Drawing.Point(154, 153);
            this.txt_NeutralCurrent.MaxLength = 6;
            this.txt_NeutralCurrent.Name = "txt_NeutralCurrent";
            this.txt_NeutralCurrent.ReadOnly = true;
            this.txt_NeutralCurrent.Size = new System.Drawing.Size(60, 22);
            this.txt_NeutralCurrent.TabIndex = 97;
            this.txt_NeutralCurrent.Text = "00.00";
            // 
            // grpParameters
            // 
            this.grpParameters.Controls.Add(this.chkAll);
            this.grpParameters.Controls.Add(this.chkVoltageCalib);
            this.grpParameters.Controls.Add(this.chkPhaseCalib);
            this.grpParameters.Controls.Add(this.chkNeutralCalib);
            this.grpParameters.Controls.Add(this.btnReset);
            this.grpParameters.Location = new System.Drawing.Point(343, 7);
            this.grpParameters.Name = "grpParameters";
            this.grpParameters.Size = new System.Drawing.Size(126, 176);
            this.grpParameters.TabIndex = 102;
            this.grpParameters.TabStop = false;
            this.grpParameters.Text = "Reset Parameters";
            // 
            // chkAll
            // 
            this.chkAll.AutoSize = true;
            this.chkAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAll.Location = new System.Drawing.Point(13, 117);
            this.chkAll.Name = "chkAll";
            this.chkAll.Size = new System.Drawing.Size(77, 17);
            this.chkAll.TabIndex = 3;
            this.chkAll.Text = "Reset All";
            this.chkAll.UseVisualStyleBackColor = true;
            this.chkAll.CheckedChanged += new System.EventHandler(this.chkAll_CheckedChanged);
            // 
            // chkVoltageCalib
            // 
            this.chkVoltageCalib.AutoSize = true;
            this.chkVoltageCalib.Location = new System.Drawing.Point(11, 25);
            this.chkVoltageCalib.Name = "chkVoltageCalib";
            this.chkVoltageCalib.Size = new System.Drawing.Size(114, 17);
            this.chkVoltageCalib.TabIndex = 2;
            this.chkVoltageCalib.Text = "Voltage Calibration";
            this.chkVoltageCalib.UseVisualStyleBackColor = true;
            this.chkVoltageCalib.CheckedChanged += new System.EventHandler(this.chkVoltageCalib_CheckedChanged);
            // 
            // chkPhaseCalib
            // 
            this.chkPhaseCalib.AutoSize = true;
            this.chkPhaseCalib.Location = new System.Drawing.Point(11, 55);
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
            this.chkNeutralCalib.Location = new System.Drawing.Point(11, 86);
            this.chkNeutralCalib.Name = "chkNeutralCalib";
            this.chkNeutralCalib.Size = new System.Drawing.Size(112, 17);
            this.chkNeutralCalib.TabIndex = 0;
            this.chkNeutralCalib.Text = "Neutral Calibration";
            this.chkNeutralCalib.UseVisualStyleBackColor = true;
            this.chkNeutralCalib.CheckedChanged += new System.EventHandler(this.chkNeutralCalib_CheckedChanged);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(11, 137);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(108, 32);
            this.btnReset.TabIndex = 101;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txt_calPC);
            this.groupBox1.Controls.Add(this.txt_calNC);
            this.groupBox1.Controls.Add(this.txt_calvoltage);
            this.groupBox1.Controls.Add(this.txt_calNeutral);
            this.groupBox1.Controls.Add(this.txt_calPhase);
            this.groupBox1.Location = new System.Drawing.Point(220, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(117, 177);
            this.groupBox1.TabIndex = 102;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Calculated Factors";
            // 
            // txt_calPC
            // 
            this.txt_calPC.Location = new System.Drawing.Point(17, 124);
            this.txt_calPC.MaxLength = 6;
            this.txt_calPC.Name = "txt_calPC";
            this.txt_calPC.ReadOnly = true;
            this.txt_calPC.Size = new System.Drawing.Size(90, 20);
            this.txt_calPC.TabIndex = 67;
            // 
            // txt_calNC
            // 
            this.txt_calNC.Location = new System.Drawing.Point(17, 150);
            this.txt_calNC.MaxLength = 6;
            this.txt_calNC.Name = "txt_calNC";
            this.txt_calNC.ReadOnly = true;
            this.txt_calNC.Size = new System.Drawing.Size(90, 20);
            this.txt_calNC.TabIndex = 96;
            // 
            // txt_calvoltage
            // 
            this.txt_calvoltage.Location = new System.Drawing.Point(17, 93);
            this.txt_calvoltage.MaxLength = 6;
            this.txt_calvoltage.Name = "txt_calvoltage";
            this.txt_calvoltage.ReadOnly = true;
            this.txt_calvoltage.Size = new System.Drawing.Size(90, 20);
            this.txt_calvoltage.TabIndex = 66;
            // 
            // txt_calNeutral
            // 
            this.txt_calNeutral.Location = new System.Drawing.Point(17, 48);
            this.txt_calNeutral.MaxLength = 6;
            this.txt_calNeutral.Name = "txt_calNeutral";
            this.txt_calNeutral.ReadOnly = true;
            this.txt_calNeutral.Size = new System.Drawing.Size(90, 20);
            this.txt_calNeutral.TabIndex = 63;
            // 
            // txt_calPhase
            // 
            this.txt_calPhase.Location = new System.Drawing.Point(17, 18);
            this.txt_calPhase.MaxLength = 6;
            this.txt_calPhase.Name = "txt_calPhase";
            this.txt_calPhase.ReadOnly = true;
            this.txt_calPhase.Size = new System.Drawing.Size(90, 20);
            this.txt_calPhase.TabIndex = 62;
            // 
            // lblLine
            // 
            this.lblLine.AutoSize = true;
            this.lblLine.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLine.ForeColor = System.Drawing.Color.DarkGray;
            this.lblLine.Location = new System.Drawing.Point(6, 186);
            this.lblLine.Name = "lblLine";
            this.lblLine.Size = new System.Drawing.Size(464, 12);
            this.lblLine.TabIndex = 118;
            this.lblLine.Text = "---------------------------------------------------------------------------------" +
                "------------------------------------------------------------------------";
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(375, 313);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(87, 32);
            this.btnCancel.TabIndex = 31;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click_1);
            // 
            // btncalculate
            // 
            this.btncalculate.Location = new System.Drawing.Point(17, 319);
            this.btncalculate.Name = "btncalculate";
            this.btncalculate.Size = new System.Drawing.Size(69, 29);
            this.btncalculate.TabIndex = 33;
            this.btncalculate.Text = "Calculate";
            this.btncalculate.UseVisualStyleBackColor = true;
            this.btncalculate.Visible = false;
            this.btncalculate.Click += new System.EventHandler(this.btncalculate_Click);
            // 
            // rdMagnetCalibration
            // 
            this.rdMagnetCalibration.AutoSize = true;
            this.rdMagnetCalibration.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdMagnetCalibration.Location = new System.Drawing.Point(126, 325);
            this.rdMagnetCalibration.Name = "rdMagnetCalibration";
            this.rdMagnetCalibration.Size = new System.Drawing.Size(131, 17);
            this.rdMagnetCalibration.TabIndex = 114;
            this.rdMagnetCalibration.TabStop = true;
            this.rdMagnetCalibration.Text = "Magnet Calibration";
            this.rdMagnetCalibration.UseVisualStyleBackColor = true;
            this.rdMagnetCalibration.Visible = false;
            // 
            // txtmgtThreshold
            // 
            this.txtmgtThreshold.Location = new System.Drawing.Point(10, 29);
            this.txtmgtThreshold.MaxLength = 2;
            this.txtmgtThreshold.Name = "txtmgtThreshold";
            this.txtmgtThreshold.Size = new System.Drawing.Size(101, 20);
            this.txtmgtThreshold.TabIndex = 117;
            this.txtmgtThreshold.Text = "5";
            this.txtmgtThreshold.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtmgtThreshold_KeyPress);
            // 
            // btnread
            // 
            this.btnread.Location = new System.Drawing.Point(284, 201);
            this.btnread.Name = "btnread";
            this.btnread.Size = new System.Drawing.Size(87, 33);
            this.btnread.TabIndex = 100;
            this.btnread.Text = "Read";
            this.btnread.UseVisualStyleBackColor = true;
            this.btnread.Click += new System.EventHandler(this.btnread_Click);
            // 
            // Option_voltage
            // 
            this.Option_voltage.AutoSize = true;
            this.Option_voltage.Location = new System.Drawing.Point(8, 100);
            this.Option_voltage.Name = "Option_voltage";
            this.Option_voltage.Size = new System.Drawing.Size(61, 17);
            this.Option_voltage.TabIndex = 98;
            this.Option_voltage.TabStop = true;
            this.Option_voltage.Text = "Voltage";
            this.Option_voltage.UseVisualStyleBackColor = true;
            this.Option_voltage.CheckedChanged += new System.EventHandler(this.Option_voltage_CheckedChanged);
            // 
            // btncalibrate
            // 
            this.btncalibrate.Location = new System.Drawing.Point(375, 201);
            this.btncalibrate.Name = "btncalibrate";
            this.btncalibrate.Size = new System.Drawing.Size(87, 33);
            this.btncalibrate.TabIndex = 99;
            this.btncalibrate.Text = "Calibrate";
            this.btncalibrate.UseVisualStyleBackColor = true;
            this.btncalibrate.Click += new System.EventHandler(this.btncalibrate_Click);
            // 
            // txt_Phase
            // 
            this.txt_Phase.AcceptsReturn = true;
            this.txt_Phase.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Phase.Location = new System.Drawing.Point(154, 19);
            this.txt_Phase.MaxLength = 6;
            this.txt_Phase.Name = "txt_Phase";
            this.txt_Phase.Size = new System.Drawing.Size(60, 22);
            this.txt_Phase.TabIndex = 70;
            this.txt_Phase.Text = "+00.00";
            this.txt_Phase.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_Phase_KeyPress_1);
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
            this.cmbPmax.Location = new System.Drawing.Point(6, 32);
            this.cmbPmax.Name = "cmbPmax";
            this.cmbPmax.Size = new System.Drawing.Size(98, 21);
            this.cmbPmax.TabIndex = 111;
            // 
            // option_Phase
            // 
            this.option_Phase.AutoSize = true;
            this.option_Phase.Location = new System.Drawing.Point(7, 22);
            this.option_Phase.Name = "option_Phase";
            this.option_Phase.Size = new System.Drawing.Size(131, 17);
            this.option_Phase.TabIndex = 101;
            this.option_Phase.TabStop = true;
            this.option_Phase.Text = "Phase UPF Calibration";
            this.option_Phase.UseVisualStyleBackColor = true;
            this.option_Phase.CheckedChanged += new System.EventHandler(this.option_Phase_CheckedChanged);
            // 
            // Option_Phasecurrent
            // 
            this.Option_Phasecurrent.AutoSize = true;
            this.Option_Phasecurrent.Location = new System.Drawing.Point(8, 128);
            this.Option_Phasecurrent.Name = "Option_Phasecurrent";
            this.Option_Phasecurrent.Size = new System.Drawing.Size(128, 17);
            this.Option_Phasecurrent.TabIndex = 99;
            this.Option_Phasecurrent.TabStop = true;
            this.Option_Phasecurrent.Text = "Phase Lag Calibration";
            this.Option_Phasecurrent.UseVisualStyleBackColor = true;
            this.Option_Phasecurrent.CheckedChanged += new System.EventHandler(this.Option_Phasecurrent_CheckedChanged);
            // 
            // txt_phaseCurrent
            // 
            this.txt_phaseCurrent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_phaseCurrent.Location = new System.Drawing.Point(154, 125);
            this.txt_phaseCurrent.MaxLength = 6;
            this.txt_phaseCurrent.Name = "txt_phaseCurrent";
            this.txt_phaseCurrent.ReadOnly = true;
            this.txt_phaseCurrent.Size = new System.Drawing.Size(60, 22);
            this.txt_phaseCurrent.TabIndex = 75;
            this.txt_phaseCurrent.Text = "00.00";
            // 
            // Option_NeutralCurrent
            // 
            this.Option_NeutralCurrent.AutoSize = true;
            this.Option_NeutralCurrent.Location = new System.Drawing.Point(7, 156);
            this.Option_NeutralCurrent.Name = "Option_NeutralCurrent";
            this.Option_NeutralCurrent.Size = new System.Drawing.Size(132, 17);
            this.Option_NeutralCurrent.TabIndex = 100;
            this.Option_NeutralCurrent.TabStop = true;
            this.Option_NeutralCurrent.Text = "Neutral Lag Calibration";
            this.Option_NeutralCurrent.UseVisualStyleBackColor = true;
            this.Option_NeutralCurrent.CheckedChanged += new System.EventHandler(this.Option_NeutralCurrent_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(133, 127);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(18, 24);
            this.label2.TabIndex = 90;
            this.label2.Text = "*";
            // 
            // txt_Neutral
            // 
            this.txt_Neutral.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Neutral.Location = new System.Drawing.Point(154, 50);
            this.txt_Neutral.MaxLength = 6;
            this.txt_Neutral.Name = "txt_Neutral";
            this.txt_Neutral.Size = new System.Drawing.Size(60, 22);
            this.txt_Neutral.TabIndex = 72;
            this.txt_Neutral.Text = "+00.00";
            this.txt_Neutral.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_Neutral_KeyPress_1);
            // 
            // txt_Voltage
            // 
            this.txt_Voltage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Voltage.Location = new System.Drawing.Point(154, 94);
            this.txt_Voltage.MaxLength = 6;
            this.txt_Voltage.Name = "txt_Voltage";
            this.txt_Voltage.ReadOnly = true;
            this.txt_Voltage.Size = new System.Drawing.Size(60, 22);
            this.txt_Voltage.TabIndex = 74;
            this.txt_Voltage.Text = "000";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(133, 158);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(18, 24);
            this.label3.TabIndex = 92;
            this.label3.Text = "*";
            // 
            // Option_Neutral
            // 
            this.Option_Neutral.AutoSize = true;
            this.Option_Neutral.Location = new System.Drawing.Point(6, 53);
            this.Option_Neutral.Name = "Option_Neutral";
            this.Option_Neutral.Size = new System.Drawing.Size(135, 17);
            this.Option_Neutral.TabIndex = 102;
            this.Option_Neutral.TabStop = true;
            this.Option_Neutral.Text = "Neutral UPF Calibration";
            this.Option_Neutral.UseVisualStyleBackColor = true;
            this.Option_Neutral.CheckedChanged += new System.EventHandler(this.Option_Neutral_CheckedChanged);
            // 
            // tabPagesinglePointCalibration
            // 
            this.tabPagesinglePointCalibration.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabPagesinglePointCalibration.Controls.Add(this.btnCancleSinglepoint);
            this.tabPagesinglePointCalibration.Controls.Add(this.btnCalibrateSinglePoint);
            this.tabPagesinglePointCalibration.Controls.Add(this.groupBox2);
            this.tabPagesinglePointCalibration.Location = new System.Drawing.Point(4, 22);
            this.tabPagesinglePointCalibration.Name = "tabPagesinglePointCalibration";
            this.tabPagesinglePointCalibration.Padding = new System.Windows.Forms.Padding(3);
            this.tabPagesinglePointCalibration.Size = new System.Drawing.Size(475, 313);
            this.tabPagesinglePointCalibration.TabIndex = 1;
            this.tabPagesinglePointCalibration.Text = "Single Point Calibration";
            // 
            // btnCancleSinglepoint
            // 
            this.btnCancleSinglepoint.Location = new System.Drawing.Point(230, 206);
            this.btnCancleSinglepoint.Name = "btnCancleSinglepoint";
            this.btnCancleSinglepoint.Size = new System.Drawing.Size(80, 39);
            this.btnCancleSinglepoint.TabIndex = 104;
            this.btnCancleSinglepoint.Text = "Cancel";
            this.btnCancleSinglepoint.UseVisualStyleBackColor = true;
            this.btnCancleSinglepoint.Click += new System.EventHandler(this.btnCancleSinglepoint_Click);
            // 
            // btnCalibrateSinglePoint
            // 
            this.btnCalibrateSinglePoint.Location = new System.Drawing.Point(140, 206);
            this.btnCalibrateSinglePoint.Name = "btnCalibrateSinglePoint";
            this.btnCalibrateSinglePoint.Size = new System.Drawing.Size(80, 39);
            this.btnCalibrateSinglePoint.TabIndex = 105;
            this.btnCalibrateSinglePoint.Text = "Calibrate";
            this.btnCalibrateSinglePoint.UseVisualStyleBackColor = true;
            this.btnCalibrateSinglePoint.Click += new System.EventHandler(this.btnCalibrateSinglePoint_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.panelCalibration);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txtRefActivePower);
            this.groupBox2.Controls.Add(this.txtRefReactivePower);
            this.groupBox2.Controls.Add(this.txtRefVoltage);
            this.groupBox2.Controls.Add(this.txtRefCurrent);
            this.groupBox2.Location = new System.Drawing.Point(8, 22);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(461, 163);
            this.groupBox2.TabIndex = 103;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Reset Parameters";
            // 
            // panelCalibration
            // 
            this.panelCalibration.Controls.Add(this.rdNeutralUPFCalibration);
            this.panelCalibration.Controls.Add(this.rdNeutralLagCalibration);
            this.panelCalibration.Controls.Add(this.rdPhaseUPFCalibration);
            this.panelCalibration.Controls.Add(this.rdPhaseLagCalibration);
            this.panelCalibration.Location = new System.Drawing.Point(287, 19);
            this.panelCalibration.Name = "panelCalibration";
            this.panelCalibration.Size = new System.Drawing.Size(168, 138);
            this.panelCalibration.TabIndex = 81;
            // 
            // rdNeutralUPFCalibration
            // 
            this.rdNeutralUPFCalibration.AutoSize = true;
            this.rdNeutralUPFCalibration.Location = new System.Drawing.Point(12, 71);
            this.rdNeutralUPFCalibration.Name = "rdNeutralUPFCalibration";
            this.rdNeutralUPFCalibration.Size = new System.Drawing.Size(135, 17);
            this.rdNeutralUPFCalibration.TabIndex = 85;
            this.rdNeutralUPFCalibration.TabStop = true;
            this.rdNeutralUPFCalibration.Text = "Neutral UPF Calibration";
            this.rdNeutralUPFCalibration.UseVisualStyleBackColor = true;
            // 
            // rdNeutralLagCalibration
            // 
            this.rdNeutralLagCalibration.AutoSize = true;
            this.rdNeutralLagCalibration.Location = new System.Drawing.Point(12, 100);
            this.rdNeutralLagCalibration.Name = "rdNeutralLagCalibration";
            this.rdNeutralLagCalibration.Size = new System.Drawing.Size(132, 17);
            this.rdNeutralLagCalibration.TabIndex = 84;
            this.rdNeutralLagCalibration.TabStop = true;
            this.rdNeutralLagCalibration.Text = "Neutral Lag Calibration";
            this.rdNeutralLagCalibration.UseVisualStyleBackColor = true;
            // 
            // rdPhaseUPFCalibration
            // 
            this.rdPhaseUPFCalibration.AutoSize = true;
            this.rdPhaseUPFCalibration.Location = new System.Drawing.Point(12, 15);
            this.rdPhaseUPFCalibration.Name = "rdPhaseUPFCalibration";
            this.rdPhaseUPFCalibration.Size = new System.Drawing.Size(131, 17);
            this.rdPhaseUPFCalibration.TabIndex = 82;
            this.rdPhaseUPFCalibration.TabStop = true;
            this.rdPhaseUPFCalibration.Text = "Phase UPF Calibration";
            this.rdPhaseUPFCalibration.UseVisualStyleBackColor = true;
            // 
            // rdPhaseLagCalibration
            // 
            this.rdPhaseLagCalibration.AutoSize = true;
            this.rdPhaseLagCalibration.Location = new System.Drawing.Point(12, 43);
            this.rdPhaseLagCalibration.Name = "rdPhaseLagCalibration";
            this.rdPhaseLagCalibration.Size = new System.Drawing.Size(128, 17);
            this.rdPhaseLagCalibration.TabIndex = 83;
            this.rdPhaseLagCalibration.TabStop = true;
            this.rdPhaseLagCalibration.Text = "Phase Lag Calibration";
            this.rdPhaseLagCalibration.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(10, 121);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(86, 13);
            this.label9.TabIndex = 80;
            this.label9.Text = "Re-Active power";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(10, 90);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(70, 13);
            this.label8.TabIndex = 79;
            this.label8.Text = "Active Power";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 61);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(94, 13);
            this.label5.TabIndex = 78;
            this.label5.Text = "Reference Current";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 31);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(96, 13);
            this.label4.TabIndex = 77;
            this.label4.Text = "Reference Voltage";
            // 
            // txtRefActivePower
            // 
            this.txtRefActivePower.AcceptsReturn = true;
            this.txtRefActivePower.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRefActivePower.Location = new System.Drawing.Point(123, 85);
            this.txtRefActivePower.MaxLength = 6;
            this.txtRefActivePower.Name = "txtRefActivePower";
            this.txtRefActivePower.Size = new System.Drawing.Size(113, 22);
            this.txtRefActivePower.TabIndex = 75;
            this.txtRefActivePower.Text = "230000";
            this.txtRefActivePower.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtRefActivePower_KeyPress);
            // 
            // txtRefReactivePower
            // 
            this.txtRefReactivePower.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRefReactivePower.Location = new System.Drawing.Point(123, 116);
            this.txtRefReactivePower.MaxLength = 6;
            this.txtRefReactivePower.Name = "txtRefReactivePower";
            this.txtRefReactivePower.Size = new System.Drawing.Size(113, 22);
            this.txtRefReactivePower.TabIndex = 76;
            this.txtRefReactivePower.Text = "199186";
            this.txtRefReactivePower.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtRefReactivePower_KeyPress);
            // 
            // txtRefVoltage
            // 
            this.txtRefVoltage.AcceptsReturn = true;
            this.txtRefVoltage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRefVoltage.Location = new System.Drawing.Point(123, 26);
            this.txtRefVoltage.MaxLength = 5;
            this.txtRefVoltage.Name = "txtRefVoltage";
            this.txtRefVoltage.Size = new System.Drawing.Size(113, 22);
            this.txtRefVoltage.TabIndex = 73;
            this.txtRefVoltage.Text = "23000";
            this.txtRefVoltage.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtRefVoltage_KeyPress);
            // 
            // txtRefCurrent
            // 
            this.txtRefCurrent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRefCurrent.Location = new System.Drawing.Point(123, 57);
            this.txtRefCurrent.MaxLength = 5;
            this.txtRefCurrent.Name = "txtRefCurrent";
            this.txtRefCurrent.Size = new System.Drawing.Size(113, 22);
            this.txtRefCurrent.TabIndex = 74;
            this.txtRefCurrent.Text = "10000";
            this.txtRefCurrent.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtRefCurrent_KeyPress);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(6, 402);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(18, 24);
            this.label6.TabIndex = 104;
            this.label6.Text = "*";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Blue;
            this.label7.Location = new System.Drawing.Point(22, 402);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(106, 13);
            this.label7.TabIndex = 105;
            this.label7.Text = "Enter Value with sign";
            // 
            // grpPmax
            // 
            this.grpPmax.BackColor = System.Drawing.SystemColors.ControlLight;
            this.grpPmax.Controls.Add(this.cmbPmax);
            this.grpPmax.Location = new System.Drawing.Point(20, 236);
            this.grpPmax.Name = "grpPmax";
            this.grpPmax.Size = new System.Drawing.Size(110, 77);
            this.grpPmax.TabIndex = 121;
            this.grpPmax.TabStop = false;
            this.grpPmax.Text = "Pmax (Amp.)";
            // 
            // grpmgtThreshold
            // 
            this.grpmgtThreshold.BackColor = System.Drawing.SystemColors.ControlLight;
            this.grpmgtThreshold.Controls.Add(this.txtmgtThreshold);
            this.grpmgtThreshold.Location = new System.Drawing.Point(146, 240);
            this.grpmgtThreshold.Name = "grpmgtThreshold";
            this.grpmgtThreshold.Size = new System.Drawing.Size(117, 73);
            this.grpmgtThreshold.TabIndex = 122;
            this.grpmgtThreshold.TabStop = false;
            this.grpmgtThreshold.Text = "Mgt. Threshold";
            // 
            // frmCalibrationDetailsMSD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(529, 435);
            this.Controls.Add(this.grpCalibrationDetails);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCalibrationDetailsMSD";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Meter Calibration (Microstar DLMS)";
            this.Load += new System.EventHandler(this.frmCalibrationDetails_Load);
            this.grpCalibrationDetails.ResumeLayout(false);
            this.grpCalibrationDetails.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.tabControlCalibration.ResumeLayout(false);
            this.tabPageDefault.ResumeLayout(false);
            this.tabPageDefault.PerformLayout();
            this.grpTemerature.ResumeLayout(false);
            this.grpTemerature.PerformLayout();
            this.grpParameters.ResumeLayout(false);
            this.grpParameters.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabPagesinglePointCalibration.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panelCalibration.ResumeLayout(false);
            this.panelCalibration.PerformLayout();
            this.grpPmax.ResumeLayout(false);
            this.grpmgtThreshold.ResumeLayout(false);
            this.grpmgtThreshold.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpCalibrationDetails;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btncalculate;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.RadioButton Option_Neutral;
        private System.Windows.Forms.RadioButton option_Phase;
        private System.Windows.Forms.RadioButton Option_NeutralCurrent;
        private System.Windows.Forms.RadioButton Option_Phasecurrent;
        private System.Windows.Forms.RadioButton Option_voltage;
        private System.Windows.Forms.TextBox txt_NeutralCurrent;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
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
        private System.Windows.Forms.GroupBox grpParameters;
        private System.Windows.Forms.CheckBox chkAll;
        private System.Windows.Forms.CheckBox chkVoltageCalib;
        private System.Windows.Forms.CheckBox chkPhaseCalib;
        private System.Windows.Forms.CheckBox chkNeutralCalib;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.ComboBox cmbPmax;
        private System.Windows.Forms.RadioButton rdMagnetCalibration;
        private System.Windows.Forms.TextBox txtmgtThreshold;
        private System.Windows.Forms.Label lblLine;
        private System.Windows.Forms.TabControl tabControlCalibration;
        private System.Windows.Forms.TabPage tabPageDefault;
        private System.Windows.Forms.TabPage tabPagesinglePointCalibration;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtRefActivePower;
        private System.Windows.Forms.TextBox txtRefReactivePower;
        private System.Windows.Forms.TextBox txtRefVoltage;
        private System.Windows.Forms.TextBox txtRefCurrent;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panelCalibration;
        private System.Windows.Forms.Button btnCancleSinglepoint;
        private System.Windows.Forms.Button btnCalibrateSinglePoint;
        private System.Windows.Forms.RadioButton rdPhaseUPFCalibration;
        private System.Windows.Forms.RadioButton rdPhaseLagCalibration;
        private System.Windows.Forms.RadioButton rdNeutralUPFCalibration;
        private System.Windows.Forms.RadioButton rdNeutralLagCalibration;
        private System.Windows.Forms.GroupBox grpTemerature;
        private System.Windows.Forms.TextBox txtMeterTemerature;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox tb_temperature;
        private System.Windows.Forms.ComboBox cmbCommandType;
        private System.Windows.Forms.GroupBox grpmgtThreshold;
        private System.Windows.Forms.GroupBox grpPmax;


    }
}