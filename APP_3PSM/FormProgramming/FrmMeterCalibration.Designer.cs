namespace APP_3Phase
{
    partial class FrmMeterCalibration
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
            this.grpCal = new System.Windows.Forms.GroupBox();
            this.label22 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.btncoefficient = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label23 = new System.Windows.Forms.Label();
            this.txtRefTemperature = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.txtStandneutal = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.txtSampleCounts = new System.Windows.Forms.TextBox();
            this.txtStdPhaseAngle = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtStandReactive = new System.Windows.Forms.TextBox();
            this.txtStandActive = new System.Windows.Forms.TextBox();
            this.txtStandCurrent = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtStandVoltage = new System.Windows.Forms.TextBox();
            this.grpCalculated = new System.Windows.Forms.GroupBox();
            this.txtCalculatedtemperature = new System.Windows.Forms.TextBox();
            this.txtCalculatedNeutralCoef = new System.Windows.Forms.TextBox();
            this.txtCalculatedCurrTHDB = new System.Windows.Forms.TextBox();
            this.txtCalculatedCurrTHDY = new System.Windows.Forms.TextBox();
            this.txtCalculatedCurrTHDR = new System.Windows.Forms.TextBox();
            this.txtCalculatedVolTHDB = new System.Windows.Forms.TextBox();
            this.txtCalculatedVolTHDY = new System.Windows.Forms.TextBox();
            this.txtCalculatedVolTHDR = new System.Windows.Forms.TextBox();
            this.txtCalculatedRectivePowerB = new System.Windows.Forms.TextBox();
            this.txtCalculatedRectivePowerY = new System.Windows.Forms.TextBox();
            this.txtCalculatedRectivePowerR = new System.Windows.Forms.TextBox();
            this.txtCalculatedActivePowerB = new System.Windows.Forms.TextBox();
            this.txtCalculatedActivePowerY = new System.Windows.Forms.TextBox();
            this.txtCalculatedActivePowerR = new System.Windows.Forms.TextBox();
            this.txtCalculatedVoltageB = new System.Windows.Forms.TextBox();
            this.txtCalculatedVoltageY = new System.Windows.Forms.TextBox();
            this.txtCalculatedVoltageR = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.txtCalculatedCurrentB = new System.Windows.Forms.TextBox();
            this.txtCalculatedCurrentY = new System.Windows.Forms.TextBox();
            this.txtCalculatedCurrentR = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtMetertemperature = new System.Windows.Forms.TextBox();
            this.txtMeterCurrTHDB = new System.Windows.Forms.TextBox();
            this.txtMeterCurrTHDY = new System.Windows.Forms.TextBox();
            this.txtMeterCurrTHDR = new System.Windows.Forms.TextBox();
            this.txtMeterVolTHDB = new System.Windows.Forms.TextBox();
            this.txtMeterVolTHDY = new System.Windows.Forms.TextBox();
            this.txtMeterVolTHDR = new System.Windows.Forms.TextBox();
            this.txtMeterNeutral = new System.Windows.Forms.TextBox();
            this.txtMeterReactivePowerB = new System.Windows.Forms.TextBox();
            this.txtMeterReactivePowerY = new System.Windows.Forms.TextBox();
            this.txtMeterReactivePowerR = new System.Windows.Forms.TextBox();
            this.txtMeterActivePowerB = new System.Windows.Forms.TextBox();
            this.txtMeterActivePowerY = new System.Windows.Forms.TextBox();
            this.txtMeterActivePowerR = new System.Windows.Forms.TextBox();
            this.txtMeterVoltageB = new System.Windows.Forms.TextBox();
            this.txtMeterVoltageY = new System.Windows.Forms.TextBox();
            this.txtMeterVoltageR = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMeterCurrentB = new System.Windows.Forms.TextBox();
            this.txtMeterCurrentY = new System.Windows.Forms.TextBox();
            this.txtMeterCurrentR = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rd_temperature = new System.Windows.Forms.RadioButton();
            this.rd_CurrentTHD = new System.Windows.Forms.RadioButton();
            this.rd_FundamentalTHD = new System.Windows.Forms.RadioButton();
            this.rd_NuetralCalibration = new System.Windows.Forms.RadioButton();
            this.rd_Reset = new System.Windows.Forms.RadioButton();
            this.rd_CToffsetandReactive = new System.Windows.Forms.RadioButton();
            this.rd_CToffsetCalibration = new System.Windows.Forms.RadioButton();
            this.rd_ReactiveCalibration = new System.Windows.Forms.RadioButton();
            this.rd_ActiveCalibration = new System.Windows.Forms.RadioButton();
            this.btnCalibrate = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.timerSampleWait = new System.Windows.Forms.Timer(this.components);
            this.label18 = new System.Windows.Forms.Label();
            this.grpCal.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.grpCalculated.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpCal
            // 
            this.grpCal.Controls.Add(this.label22);
            this.grpCal.Controls.Add(this.label20);
            this.grpCal.Controls.Add(this.label17);
            this.grpCal.Controls.Add(this.btncoefficient);
            this.grpCal.Controls.Add(this.groupBox4);
            this.grpCal.Controls.Add(this.grpCalculated);
            this.grpCal.Controls.Add(this.btnClose);
            this.grpCal.Controls.Add(this.groupBox3);
            this.grpCal.Controls.Add(this.label8);
            this.grpCal.Controls.Add(this.groupBox2);
            this.grpCal.Controls.Add(this.btnCalibrate);
            this.grpCal.Controls.Add(this.label1);
            this.grpCal.Controls.Add(this.label5);
            this.grpCal.Controls.Add(this.label7);
            this.grpCal.Controls.Add(this.label6);
            this.grpCal.Location = new System.Drawing.Point(7, -1);
            this.grpCal.Name = "grpCal";
            this.grpCal.Size = new System.Drawing.Size(642, 466);
            this.grpCal.TabIndex = 0;
            this.grpCal.TabStop = false;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(8, 383);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(82, 13);
            this.label22.TabIndex = 25;
            this.label22.Text = "Temperature ";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(8, 357);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(52, 13);
            this.label20.TabIndex = 24;
            this.label20.Text = "Neutral ";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(4, 332);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(108, 13);
            this.label17.TabIndex = 22;
            this.label17.Text = "Fd. Current (THD)";
            // 
            // btncoefficient
            // 
            this.btncoefficient.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncoefficient.Location = new System.Drawing.Point(367, 423);
            this.btncoefficient.Name = "btncoefficient";
            this.btncoefficient.Size = new System.Drawing.Size(148, 37);
            this.btncoefficient.TabIndex = 21;
            this.btncoefficient.Text = "Read Coefficients";
            this.btncoefficient.UseVisualStyleBackColor = true;
            this.btncoefficient.Click += new System.EventHandler(this.btncoefficient_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label23);
            this.groupBox4.Controls.Add(this.txtRefTemperature);
            this.groupBox4.Controls.Add(this.label21);
            this.groupBox4.Controls.Add(this.txtStandneutal);
            this.groupBox4.Controls.Add(this.label19);
            this.groupBox4.Controls.Add(this.txtSampleCounts);
            this.groupBox4.Controls.Add(this.txtStdPhaseAngle);
            this.groupBox4.Controls.Add(this.label16);
            this.groupBox4.Controls.Add(this.txtStandReactive);
            this.groupBox4.Controls.Add(this.txtStandActive);
            this.groupBox4.Controls.Add(this.txtStandCurrent);
            this.groupBox4.Controls.Add(this.label9);
            this.groupBox4.Controls.Add(this.label12);
            this.groupBox4.Controls.Add(this.label10);
            this.groupBox4.Controls.Add(this.label11);
            this.groupBox4.Controls.Add(this.txtStandVoltage);
            this.groupBox4.Location = new System.Drawing.Point(6, 73);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(630, 102);
            this.groupBox4.TabIndex = 20;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Reference Standard Value Settings";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label23.Location = new System.Drawing.Point(178, 61);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(143, 13);
            this.label23.TabIndex = 28;
            this.label23.Text = "Ref. Temperature (nn.n)";
            // 
            // txtRefTemperature
            // 
            this.txtRefTemperature.Location = new System.Drawing.Point(195, 77);
            this.txtRefTemperature.MaxLength = 4;
            this.txtRefTemperature.Name = "txtRefTemperature";
            this.txtRefTemperature.Size = new System.Drawing.Size(98, 20);
            this.txtRefTemperature.TabIndex = 27;
            this.txtRefTemperature.Text = "20.5";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label21.Location = new System.Drawing.Point(6, 61);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(155, 13);
            this.label21.TabIndex = 26;
            this.label21.Text = "No. of sample count(Sec.)";
            // 
            // txtStandneutal
            // 
            this.txtStandneutal.Location = new System.Drawing.Point(529, 38);
            this.txtStandneutal.MaxLength = 5;
            this.txtStandneutal.Name = "txtStandneutal";
            this.txtStandneutal.Size = new System.Drawing.Size(90, 20);
            this.txtStandneutal.TabIndex = 24;
            this.txtStandneutal.Text = "2000";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label19.Location = new System.Drawing.Point(526, 22);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(98, 13);
            this.label19.TabIndex = 23;
            this.label19.Text = "*Neutral (mAmp)";
            // 
            // txtSampleCounts
            // 
            this.txtSampleCounts.Location = new System.Drawing.Point(45, 77);
            this.txtSampleCounts.MaxLength = 2;
            this.txtSampleCounts.Name = "txtSampleCounts";
            this.txtSampleCounts.Size = new System.Drawing.Size(72, 20);
            this.txtSampleCounts.TabIndex = 25;
            this.txtSampleCounts.Text = "10";
            // 
            // txtStdPhaseAngle
            // 
            this.txtStdPhaseAngle.Location = new System.Drawing.Point(434, 38);
            this.txtStdPhaseAngle.MaxLength = 4;
            this.txtStdPhaseAngle.Name = "txtStdPhaseAngle";
            this.txtStdPhaseAngle.Size = new System.Drawing.Size(84, 20);
            this.txtStdPhaseAngle.TabIndex = 22;
            this.txtStdPhaseAngle.Text = "-60";
            this.txtStdPhaseAngle.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPhaseAngle_KeyPress);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label16.Location = new System.Drawing.Point(431, 22);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(92, 13);
            this.label16.TabIndex = 21;
            this.label16.Text = "Angle (Degree)";
            // 
            // txtStandReactive
            // 
            this.txtStandReactive.Location = new System.Drawing.Point(315, 38);
            this.txtStandReactive.MaxLength = 6;
            this.txtStandReactive.Name = "txtStandReactive";
            this.txtStandReactive.Size = new System.Drawing.Size(84, 20);
            this.txtStandReactive.TabIndex = 20;
            this.txtStandReactive.Text = "207846";
            this.txtStandReactive.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtStandReactive_KeyPress);
            // 
            // txtStandActive
            // 
            this.txtStandActive.Location = new System.Drawing.Point(210, 38);
            this.txtStandActive.MaxLength = 6;
            this.txtStandActive.Name = "txtStandActive";
            this.txtStandActive.Size = new System.Drawing.Size(83, 20);
            this.txtStandActive.TabIndex = 19;
            this.txtStandActive.Text = "240000";
            this.txtStandActive.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtStandActive_KeyPress);
            // 
            // txtStandCurrent
            // 
            this.txtStandCurrent.Location = new System.Drawing.Point(100, 38);
            this.txtStandCurrent.MaxLength = 5;
            this.txtStandCurrent.Name = "txtStandCurrent";
            this.txtStandCurrent.Size = new System.Drawing.Size(90, 20);
            this.txtStandCurrent.TabIndex = 18;
            this.txtStandCurrent.Text = "10000";
            this.txtStandCurrent.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtStandCurrent_KeyPress);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label9.Location = new System.Drawing.Point(312, 22);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(106, 13);
            this.label9.TabIndex = 17;
            this.label9.Text = "* Reactive Power";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label12.Location = new System.Drawing.Point(211, 22);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(91, 13);
            this.label12.TabIndex = 16;
            this.label12.Text = "* Active Power";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label10.Location = new System.Drawing.Point(97, 22);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(98, 13);
            this.label10.TabIndex = 8;
            this.label10.Text = "*Current (mAmp)";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label11.Location = new System.Drawing.Point(4, 22);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(84, 13);
            this.label11.TabIndex = 9;
            this.label11.Text = "*Voltage (mV)";
            // 
            // txtStandVoltage
            // 
            this.txtStandVoltage.Location = new System.Drawing.Point(8, 38);
            this.txtStandVoltage.MaxLength = 5;
            this.txtStandVoltage.Name = "txtStandVoltage";
            this.txtStandVoltage.Size = new System.Drawing.Size(73, 20);
            this.txtStandVoltage.TabIndex = 1;
            this.txtStandVoltage.Text = "24000";
            this.txtStandVoltage.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtStandVoltage_KeyPress);
            // 
            // grpCalculated
            // 
            this.grpCalculated.Controls.Add(this.txtCalculatedtemperature);
            this.grpCalculated.Controls.Add(this.txtCalculatedNeutralCoef);
            this.grpCalculated.Controls.Add(this.txtCalculatedCurrTHDB);
            this.grpCalculated.Controls.Add(this.txtCalculatedCurrTHDY);
            this.grpCalculated.Controls.Add(this.txtCalculatedCurrTHDR);
            this.grpCalculated.Controls.Add(this.txtCalculatedVolTHDB);
            this.grpCalculated.Controls.Add(this.txtCalculatedVolTHDY);
            this.grpCalculated.Controls.Add(this.txtCalculatedVolTHDR);
            this.grpCalculated.Controls.Add(this.txtCalculatedRectivePowerB);
            this.grpCalculated.Controls.Add(this.txtCalculatedRectivePowerY);
            this.grpCalculated.Controls.Add(this.txtCalculatedRectivePowerR);
            this.grpCalculated.Controls.Add(this.txtCalculatedActivePowerB);
            this.grpCalculated.Controls.Add(this.txtCalculatedActivePowerY);
            this.grpCalculated.Controls.Add(this.txtCalculatedActivePowerR);
            this.grpCalculated.Controls.Add(this.txtCalculatedVoltageB);
            this.grpCalculated.Controls.Add(this.txtCalculatedVoltageY);
            this.grpCalculated.Controls.Add(this.txtCalculatedVoltageR);
            this.grpCalculated.Controls.Add(this.label13);
            this.grpCalculated.Controls.Add(this.label14);
            this.grpCalculated.Controls.Add(this.label15);
            this.grpCalculated.Controls.Add(this.txtCalculatedCurrentB);
            this.grpCalculated.Controls.Add(this.txtCalculatedCurrentY);
            this.grpCalculated.Controls.Add(this.txtCalculatedCurrentR);
            this.grpCalculated.Location = new System.Drawing.Point(371, 177);
            this.grpCalculated.Name = "grpCalculated";
            this.grpCalculated.Size = new System.Drawing.Size(255, 233);
            this.grpCalculated.TabIndex = 5;
            this.grpCalculated.TabStop = false;
            this.grpCalculated.Text = "Calculated  Coefficient\'s";
            // 
            // txtCalculatedtemperature
            // 
            this.txtCalculatedtemperature.Location = new System.Drawing.Point(6, 203);
            this.txtCalculatedtemperature.MaxLength = 5;
            this.txtCalculatedtemperature.Name = "txtCalculatedtemperature";
            this.txtCalculatedtemperature.Size = new System.Drawing.Size(73, 20);
            this.txtCalculatedtemperature.TabIndex = 27;
            // 
            // txtCalculatedNeutralCoef
            // 
            this.txtCalculatedNeutralCoef.Location = new System.Drawing.Point(6, 179);
            this.txtCalculatedNeutralCoef.MaxLength = 5;
            this.txtCalculatedNeutralCoef.Name = "txtCalculatedNeutralCoef";
            this.txtCalculatedNeutralCoef.Size = new System.Drawing.Size(73, 20);
            this.txtCalculatedNeutralCoef.TabIndex = 26;
            // 
            // txtCalculatedCurrTHDB
            // 
            this.txtCalculatedCurrTHDB.BackColor = System.Drawing.Color.White;
            this.txtCalculatedCurrTHDB.Location = new System.Drawing.Point(169, 153);
            this.txtCalculatedCurrTHDB.Name = "txtCalculatedCurrTHDB";
            this.txtCalculatedCurrTHDB.ReadOnly = true;
            this.txtCalculatedCurrTHDB.Size = new System.Drawing.Size(74, 20);
            this.txtCalculatedCurrTHDB.TabIndex = 25;
            this.txtCalculatedCurrTHDB.TextChanged += new System.EventHandler(this.txtCalculatedCurrTHDB_TextChanged);
            // 
            // txtCalculatedCurrTHDY
            // 
            this.txtCalculatedCurrTHDY.BackColor = System.Drawing.Color.White;
            this.txtCalculatedCurrTHDY.Location = new System.Drawing.Point(88, 153);
            this.txtCalculatedCurrTHDY.Name = "txtCalculatedCurrTHDY";
            this.txtCalculatedCurrTHDY.ReadOnly = true;
            this.txtCalculatedCurrTHDY.Size = new System.Drawing.Size(74, 20);
            this.txtCalculatedCurrTHDY.TabIndex = 24;
            this.txtCalculatedCurrTHDY.TextChanged += new System.EventHandler(this.txtCalculatedCurrTHDY_TextChanged);
            // 
            // txtCalculatedCurrTHDR
            // 
            this.txtCalculatedCurrTHDR.BackColor = System.Drawing.Color.White;
            this.txtCalculatedCurrTHDR.Location = new System.Drawing.Point(7, 153);
            this.txtCalculatedCurrTHDR.Name = "txtCalculatedCurrTHDR";
            this.txtCalculatedCurrTHDR.ReadOnly = true;
            this.txtCalculatedCurrTHDR.Size = new System.Drawing.Size(74, 20);
            this.txtCalculatedCurrTHDR.TabIndex = 23;
            this.txtCalculatedCurrTHDR.TextChanged += new System.EventHandler(this.txtCalculatedCurrTHDR_TextChanged);
            // 
            // txtCalculatedVolTHDB
            // 
            this.txtCalculatedVolTHDB.BackColor = System.Drawing.Color.White;
            this.txtCalculatedVolTHDB.Location = new System.Drawing.Point(168, 130);
            this.txtCalculatedVolTHDB.Name = "txtCalculatedVolTHDB";
            this.txtCalculatedVolTHDB.ReadOnly = true;
            this.txtCalculatedVolTHDB.Size = new System.Drawing.Size(74, 20);
            this.txtCalculatedVolTHDB.TabIndex = 22;
            this.txtCalculatedVolTHDB.TextChanged += new System.EventHandler(this.txtCalculatedVolTHDB_TextChanged);
            // 
            // txtCalculatedVolTHDY
            // 
            this.txtCalculatedVolTHDY.BackColor = System.Drawing.Color.White;
            this.txtCalculatedVolTHDY.Location = new System.Drawing.Point(87, 130);
            this.txtCalculatedVolTHDY.Name = "txtCalculatedVolTHDY";
            this.txtCalculatedVolTHDY.ReadOnly = true;
            this.txtCalculatedVolTHDY.Size = new System.Drawing.Size(74, 20);
            this.txtCalculatedVolTHDY.TabIndex = 21;
            this.txtCalculatedVolTHDY.TextChanged += new System.EventHandler(this.txtCalculatedVolTHDY_TextChanged);
            // 
            // txtCalculatedVolTHDR
            // 
            this.txtCalculatedVolTHDR.BackColor = System.Drawing.Color.White;
            this.txtCalculatedVolTHDR.Location = new System.Drawing.Point(6, 130);
            this.txtCalculatedVolTHDR.Name = "txtCalculatedVolTHDR";
            this.txtCalculatedVolTHDR.ReadOnly = true;
            this.txtCalculatedVolTHDR.Size = new System.Drawing.Size(74, 20);
            this.txtCalculatedVolTHDR.TabIndex = 20;
            this.txtCalculatedVolTHDR.TextChanged += new System.EventHandler(this.txtCalculatedVolTHDR_TextChanged);
            // 
            // txtCalculatedRectivePowerB
            // 
            this.txtCalculatedRectivePowerB.BackColor = System.Drawing.Color.White;
            this.txtCalculatedRectivePowerB.Location = new System.Drawing.Point(168, 106);
            this.txtCalculatedRectivePowerB.Name = "txtCalculatedRectivePowerB";
            this.txtCalculatedRectivePowerB.ReadOnly = true;
            this.txtCalculatedRectivePowerB.Size = new System.Drawing.Size(74, 20);
            this.txtCalculatedRectivePowerB.TabIndex = 18;
            this.txtCalculatedRectivePowerB.TextChanged += new System.EventHandler(this.txtCalculatedRectivePowerB_TextChanged);
            // 
            // txtCalculatedRectivePowerY
            // 
            this.txtCalculatedRectivePowerY.BackColor = System.Drawing.Color.White;
            this.txtCalculatedRectivePowerY.Location = new System.Drawing.Point(87, 106);
            this.txtCalculatedRectivePowerY.Name = "txtCalculatedRectivePowerY";
            this.txtCalculatedRectivePowerY.ReadOnly = true;
            this.txtCalculatedRectivePowerY.Size = new System.Drawing.Size(74, 20);
            this.txtCalculatedRectivePowerY.TabIndex = 17;
            this.txtCalculatedRectivePowerY.TextChanged += new System.EventHandler(this.txtCalculatedRectivePowerY_TextChanged);
            // 
            // txtCalculatedRectivePowerR
            // 
            this.txtCalculatedRectivePowerR.BackColor = System.Drawing.Color.White;
            this.txtCalculatedRectivePowerR.Location = new System.Drawing.Point(6, 106);
            this.txtCalculatedRectivePowerR.Name = "txtCalculatedRectivePowerR";
            this.txtCalculatedRectivePowerR.ReadOnly = true;
            this.txtCalculatedRectivePowerR.Size = new System.Drawing.Size(74, 20);
            this.txtCalculatedRectivePowerR.TabIndex = 16;
            this.txtCalculatedRectivePowerR.TextChanged += new System.EventHandler(this.txtCalculatedRectivePowerR_TextChanged);
            // 
            // txtCalculatedActivePowerB
            // 
            this.txtCalculatedActivePowerB.BackColor = System.Drawing.Color.White;
            this.txtCalculatedActivePowerB.Location = new System.Drawing.Point(168, 84);
            this.txtCalculatedActivePowerB.Name = "txtCalculatedActivePowerB";
            this.txtCalculatedActivePowerB.ReadOnly = true;
            this.txtCalculatedActivePowerB.Size = new System.Drawing.Size(74, 20);
            this.txtCalculatedActivePowerB.TabIndex = 14;
            this.txtCalculatedActivePowerB.TextChanged += new System.EventHandler(this.txtCalculatedActivePowerB_TextChanged);
            // 
            // txtCalculatedActivePowerY
            // 
            this.txtCalculatedActivePowerY.BackColor = System.Drawing.Color.White;
            this.txtCalculatedActivePowerY.Location = new System.Drawing.Point(87, 84);
            this.txtCalculatedActivePowerY.Name = "txtCalculatedActivePowerY";
            this.txtCalculatedActivePowerY.ReadOnly = true;
            this.txtCalculatedActivePowerY.Size = new System.Drawing.Size(74, 20);
            this.txtCalculatedActivePowerY.TabIndex = 13;
            this.txtCalculatedActivePowerY.TextChanged += new System.EventHandler(this.txtCalculatedActivePowerY_TextChanged);
            // 
            // txtCalculatedActivePowerR
            // 
            this.txtCalculatedActivePowerR.BackColor = System.Drawing.Color.White;
            this.txtCalculatedActivePowerR.Location = new System.Drawing.Point(6, 84);
            this.txtCalculatedActivePowerR.Name = "txtCalculatedActivePowerR";
            this.txtCalculatedActivePowerR.ReadOnly = true;
            this.txtCalculatedActivePowerR.Size = new System.Drawing.Size(74, 20);
            this.txtCalculatedActivePowerR.TabIndex = 12;
            this.txtCalculatedActivePowerR.TextChanged += new System.EventHandler(this.txtCalculatedActivePowerR_TextChanged);
            // 
            // txtCalculatedVoltageB
            // 
            this.txtCalculatedVoltageB.BackColor = System.Drawing.Color.White;
            this.txtCalculatedVoltageB.Location = new System.Drawing.Point(168, 38);
            this.txtCalculatedVoltageB.Name = "txtCalculatedVoltageB";
            this.txtCalculatedVoltageB.ReadOnly = true;
            this.txtCalculatedVoltageB.Size = new System.Drawing.Size(74, 20);
            this.txtCalculatedVoltageB.TabIndex = 10;
            this.txtCalculatedVoltageB.TextChanged += new System.EventHandler(this.txtCalculatedVoltageB_TextChanged);
            // 
            // txtCalculatedVoltageY
            // 
            this.txtCalculatedVoltageY.BackColor = System.Drawing.Color.White;
            this.txtCalculatedVoltageY.Location = new System.Drawing.Point(87, 38);
            this.txtCalculatedVoltageY.Name = "txtCalculatedVoltageY";
            this.txtCalculatedVoltageY.ReadOnly = true;
            this.txtCalculatedVoltageY.Size = new System.Drawing.Size(74, 20);
            this.txtCalculatedVoltageY.TabIndex = 9;
            this.txtCalculatedVoltageY.TextChanged += new System.EventHandler(this.txtCalculatedVoltageY_TextChanged);
            // 
            // txtCalculatedVoltageR
            // 
            this.txtCalculatedVoltageR.BackColor = System.Drawing.Color.White;
            this.txtCalculatedVoltageR.Location = new System.Drawing.Point(6, 38);
            this.txtCalculatedVoltageR.Name = "txtCalculatedVoltageR";
            this.txtCalculatedVoltageR.ReadOnly = true;
            this.txtCalculatedVoltageR.Size = new System.Drawing.Size(74, 20);
            this.txtCalculatedVoltageR.TabIndex = 8;
            this.txtCalculatedVoltageR.TextChanged += new System.EventHandler(this.txtCalculatedVoltageR_TextChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(180, 19);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(54, 13);
            this.label13.TabIndex = 6;
            this.label13.Text = "B Phase";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(108, 19);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(54, 13);
            this.label14.TabIndex = 5;
            this.label14.Text = "Y Phase";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(35, 19);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(55, 13);
            this.label15.TabIndex = 4;
            this.label15.Text = "R Phase";
            // 
            // txtCalculatedCurrentB
            // 
            this.txtCalculatedCurrentB.BackColor = System.Drawing.Color.White;
            this.txtCalculatedCurrentB.Location = new System.Drawing.Point(168, 61);
            this.txtCalculatedCurrentB.Name = "txtCalculatedCurrentB";
            this.txtCalculatedCurrentB.ReadOnly = true;
            this.txtCalculatedCurrentB.Size = new System.Drawing.Size(74, 20);
            this.txtCalculatedCurrentB.TabIndex = 3;
            this.txtCalculatedCurrentB.TextChanged += new System.EventHandler(this.txtCalculatedCurrentB_TextChanged);
            // 
            // txtCalculatedCurrentY
            // 
            this.txtCalculatedCurrentY.BackColor = System.Drawing.Color.White;
            this.txtCalculatedCurrentY.Location = new System.Drawing.Point(87, 61);
            this.txtCalculatedCurrentY.Name = "txtCalculatedCurrentY";
            this.txtCalculatedCurrentY.ReadOnly = true;
            this.txtCalculatedCurrentY.Size = new System.Drawing.Size(74, 20);
            this.txtCalculatedCurrentY.TabIndex = 2;
            this.txtCalculatedCurrentY.TextChanged += new System.EventHandler(this.txtCalculatedCurrentY_TextChanged);
            // 
            // txtCalculatedCurrentR
            // 
            this.txtCalculatedCurrentR.BackColor = System.Drawing.Color.White;
            this.txtCalculatedCurrentR.Location = new System.Drawing.Point(6, 61);
            this.txtCalculatedCurrentR.Name = "txtCalculatedCurrentR";
            this.txtCalculatedCurrentR.ReadOnly = true;
            this.txtCalculatedCurrentR.Size = new System.Drawing.Size(74, 20);
            this.txtCalculatedCurrentR.TabIndex = 1;
            this.txtCalculatedCurrentR.TextChanged += new System.EventHandler(this.txtCalculatedCurrentR_TextChanged);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(528, 423);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(97, 37);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtMetertemperature);
            this.groupBox3.Controls.Add(this.txtMeterCurrTHDB);
            this.groupBox3.Controls.Add(this.txtMeterCurrTHDY);
            this.groupBox3.Controls.Add(this.txtMeterCurrTHDR);
            this.groupBox3.Controls.Add(this.txtMeterVolTHDB);
            this.groupBox3.Controls.Add(this.txtMeterVolTHDY);
            this.groupBox3.Controls.Add(this.txtMeterVolTHDR);
            this.groupBox3.Controls.Add(this.txtMeterNeutral);
            this.groupBox3.Controls.Add(this.txtMeterReactivePowerB);
            this.groupBox3.Controls.Add(this.txtMeterReactivePowerY);
            this.groupBox3.Controls.Add(this.txtMeterReactivePowerR);
            this.groupBox3.Controls.Add(this.txtMeterActivePowerB);
            this.groupBox3.Controls.Add(this.txtMeterActivePowerY);
            this.groupBox3.Controls.Add(this.txtMeterActivePowerR);
            this.groupBox3.Controls.Add(this.txtMeterVoltageB);
            this.groupBox3.Controls.Add(this.txtMeterVoltageY);
            this.groupBox3.Controls.Add(this.txtMeterVoltageR);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.txtMeterCurrentB);
            this.groupBox3.Controls.Add(this.txtMeterCurrentY);
            this.groupBox3.Controls.Add(this.txtMeterCurrentR);
            this.groupBox3.Enabled = false;
            this.groupBox3.Location = new System.Drawing.Point(122, 176);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(248, 235);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Meter Constant\'s";
            // 
            // txtMetertemperature
            // 
            this.txtMetertemperature.Location = new System.Drawing.Point(9, 207);
            this.txtMetertemperature.MaxLength = 5;
            this.txtMetertemperature.Name = "txtMetertemperature";
            this.txtMetertemperature.Size = new System.Drawing.Size(73, 20);
            this.txtMetertemperature.TabIndex = 32;
            // 
            // txtMeterCurrTHDB
            // 
            this.txtMeterCurrTHDB.BackColor = System.Drawing.Color.White;
            this.txtMeterCurrTHDB.Location = new System.Drawing.Point(171, 155);
            this.txtMeterCurrTHDB.Name = "txtMeterCurrTHDB";
            this.txtMeterCurrTHDB.ReadOnly = true;
            this.txtMeterCurrTHDB.Size = new System.Drawing.Size(74, 20);
            this.txtMeterCurrTHDB.TabIndex = 31;
            // 
            // txtMeterCurrTHDY
            // 
            this.txtMeterCurrTHDY.BackColor = System.Drawing.Color.White;
            this.txtMeterCurrTHDY.Location = new System.Drawing.Point(90, 155);
            this.txtMeterCurrTHDY.Name = "txtMeterCurrTHDY";
            this.txtMeterCurrTHDY.ReadOnly = true;
            this.txtMeterCurrTHDY.Size = new System.Drawing.Size(74, 20);
            this.txtMeterCurrTHDY.TabIndex = 30;
            // 
            // txtMeterCurrTHDR
            // 
            this.txtMeterCurrTHDR.BackColor = System.Drawing.Color.White;
            this.txtMeterCurrTHDR.Location = new System.Drawing.Point(9, 155);
            this.txtMeterCurrTHDR.Name = "txtMeterCurrTHDR";
            this.txtMeterCurrTHDR.ReadOnly = true;
            this.txtMeterCurrTHDR.Size = new System.Drawing.Size(74, 20);
            this.txtMeterCurrTHDR.TabIndex = 29;
            // 
            // txtMeterVolTHDB
            // 
            this.txtMeterVolTHDB.BackColor = System.Drawing.Color.White;
            this.txtMeterVolTHDB.Location = new System.Drawing.Point(171, 130);
            this.txtMeterVolTHDB.Name = "txtMeterVolTHDB";
            this.txtMeterVolTHDB.ReadOnly = true;
            this.txtMeterVolTHDB.Size = new System.Drawing.Size(74, 20);
            this.txtMeterVolTHDB.TabIndex = 28;
            // 
            // txtMeterVolTHDY
            // 
            this.txtMeterVolTHDY.BackColor = System.Drawing.Color.White;
            this.txtMeterVolTHDY.Location = new System.Drawing.Point(90, 130);
            this.txtMeterVolTHDY.Name = "txtMeterVolTHDY";
            this.txtMeterVolTHDY.ReadOnly = true;
            this.txtMeterVolTHDY.Size = new System.Drawing.Size(74, 20);
            this.txtMeterVolTHDY.TabIndex = 27;
            // 
            // txtMeterVolTHDR
            // 
            this.txtMeterVolTHDR.BackColor = System.Drawing.Color.White;
            this.txtMeterVolTHDR.Location = new System.Drawing.Point(9, 130);
            this.txtMeterVolTHDR.Name = "txtMeterVolTHDR";
            this.txtMeterVolTHDR.ReadOnly = true;
            this.txtMeterVolTHDR.Size = new System.Drawing.Size(74, 20);
            this.txtMeterVolTHDR.TabIndex = 26;
            // 
            // txtMeterNeutral
            // 
            this.txtMeterNeutral.Location = new System.Drawing.Point(9, 181);
            this.txtMeterNeutral.MaxLength = 5;
            this.txtMeterNeutral.Name = "txtMeterNeutral";
            this.txtMeterNeutral.Size = new System.Drawing.Size(73, 20);
            this.txtMeterNeutral.TabIndex = 25;
            // 
            // txtMeterReactivePowerB
            // 
            this.txtMeterReactivePowerB.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtMeterReactivePowerB.Location = new System.Drawing.Point(170, 106);
            this.txtMeterReactivePowerB.Name = "txtMeterReactivePowerB";
            this.txtMeterReactivePowerB.ReadOnly = true;
            this.txtMeterReactivePowerB.Size = new System.Drawing.Size(74, 20);
            this.txtMeterReactivePowerB.TabIndex = 18;
            // 
            // txtMeterReactivePowerY
            // 
            this.txtMeterReactivePowerY.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtMeterReactivePowerY.Location = new System.Drawing.Point(90, 106);
            this.txtMeterReactivePowerY.Name = "txtMeterReactivePowerY";
            this.txtMeterReactivePowerY.ReadOnly = true;
            this.txtMeterReactivePowerY.Size = new System.Drawing.Size(74, 20);
            this.txtMeterReactivePowerY.TabIndex = 17;
            // 
            // txtMeterReactivePowerR
            // 
            this.txtMeterReactivePowerR.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtMeterReactivePowerR.Location = new System.Drawing.Point(10, 106);
            this.txtMeterReactivePowerR.Name = "txtMeterReactivePowerR";
            this.txtMeterReactivePowerR.ReadOnly = true;
            this.txtMeterReactivePowerR.Size = new System.Drawing.Size(74, 20);
            this.txtMeterReactivePowerR.TabIndex = 16;
            // 
            // txtMeterActivePowerB
            // 
            this.txtMeterActivePowerB.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtMeterActivePowerB.Location = new System.Drawing.Point(170, 84);
            this.txtMeterActivePowerB.Name = "txtMeterActivePowerB";
            this.txtMeterActivePowerB.ReadOnly = true;
            this.txtMeterActivePowerB.Size = new System.Drawing.Size(74, 20);
            this.txtMeterActivePowerB.TabIndex = 14;
            // 
            // txtMeterActivePowerY
            // 
            this.txtMeterActivePowerY.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtMeterActivePowerY.Location = new System.Drawing.Point(90, 84);
            this.txtMeterActivePowerY.Name = "txtMeterActivePowerY";
            this.txtMeterActivePowerY.ReadOnly = true;
            this.txtMeterActivePowerY.Size = new System.Drawing.Size(74, 20);
            this.txtMeterActivePowerY.TabIndex = 13;
            // 
            // txtMeterActivePowerR
            // 
            this.txtMeterActivePowerR.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtMeterActivePowerR.Location = new System.Drawing.Point(10, 84);
            this.txtMeterActivePowerR.Name = "txtMeterActivePowerR";
            this.txtMeterActivePowerR.ReadOnly = true;
            this.txtMeterActivePowerR.Size = new System.Drawing.Size(74, 20);
            this.txtMeterActivePowerR.TabIndex = 12;
            // 
            // txtMeterVoltageB
            // 
            this.txtMeterVoltageB.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtMeterVoltageB.Location = new System.Drawing.Point(171, 38);
            this.txtMeterVoltageB.Name = "txtMeterVoltageB";
            this.txtMeterVoltageB.ReadOnly = true;
            this.txtMeterVoltageB.Size = new System.Drawing.Size(74, 20);
            this.txtMeterVoltageB.TabIndex = 10;
            // 
            // txtMeterVoltageY
            // 
            this.txtMeterVoltageY.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtMeterVoltageY.Location = new System.Drawing.Point(91, 38);
            this.txtMeterVoltageY.Name = "txtMeterVoltageY";
            this.txtMeterVoltageY.ReadOnly = true;
            this.txtMeterVoltageY.Size = new System.Drawing.Size(74, 20);
            this.txtMeterVoltageY.TabIndex = 9;
            // 
            // txtMeterVoltageR
            // 
            this.txtMeterVoltageR.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtMeterVoltageR.Location = new System.Drawing.Point(11, 38);
            this.txtMeterVoltageR.Name = "txtMeterVoltageR";
            this.txtMeterVoltageR.ReadOnly = true;
            this.txtMeterVoltageR.Size = new System.Drawing.Size(74, 20);
            this.txtMeterVoltageR.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(182, 16);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "B Phase";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(99, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Y Phase";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(27, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "R Phase";
            // 
            // txtMeterCurrentB
            // 
            this.txtMeterCurrentB.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtMeterCurrentB.Location = new System.Drawing.Point(171, 61);
            this.txtMeterCurrentB.Name = "txtMeterCurrentB";
            this.txtMeterCurrentB.ReadOnly = true;
            this.txtMeterCurrentB.Size = new System.Drawing.Size(74, 20);
            this.txtMeterCurrentB.TabIndex = 3;
            // 
            // txtMeterCurrentY
            // 
            this.txtMeterCurrentY.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtMeterCurrentY.Location = new System.Drawing.Point(91, 61);
            this.txtMeterCurrentY.Name = "txtMeterCurrentY";
            this.txtMeterCurrentY.ReadOnly = true;
            this.txtMeterCurrentY.Size = new System.Drawing.Size(74, 20);
            this.txtMeterCurrentY.TabIndex = 2;
            // 
            // txtMeterCurrentR
            // 
            this.txtMeterCurrentR.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtMeterCurrentR.Location = new System.Drawing.Point(11, 61);
            this.txtMeterCurrentR.Name = "txtMeterCurrentR";
            this.txtMeterCurrentR.ReadOnly = true;
            this.txtMeterCurrentR.Size = new System.Drawing.Size(74, 20);
            this.txtMeterCurrentR.TabIndex = 1;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(4, 307);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(110, 13);
            this.label8.TabIndex = 19;
            this.label8.Text = "Fd. Voltage (THD)";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rd_temperature);
            this.groupBox2.Controls.Add(this.rd_CurrentTHD);
            this.groupBox2.Controls.Add(this.rd_FundamentalTHD);
            this.groupBox2.Controls.Add(this.rd_NuetralCalibration);
            this.groupBox2.Controls.Add(this.rd_Reset);
            this.groupBox2.Controls.Add(this.rd_CToffsetandReactive);
            this.groupBox2.Controls.Add(this.rd_CToffsetCalibration);
            this.groupBox2.Controls.Add(this.rd_ReactiveCalibration);
            this.groupBox2.Controls.Add(this.rd_ActiveCalibration);
            this.groupBox2.Location = new System.Drawing.Point(6, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(630, 59);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Calibration options";
            // 
            // rd_temperature
            // 
            this.rd_temperature.AutoSize = true;
            this.rd_temperature.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_temperature.ForeColor = System.Drawing.Color.Maroon;
            this.rd_temperature.Location = new System.Drawing.Point(139, 40);
            this.rd_temperature.Name = "rd_temperature";
            this.rd_temperature.Size = new System.Drawing.Size(96, 17);
            this.rd_temperature.TabIndex = 11;
            this.rd_temperature.TabStop = true;
            this.rd_temperature.Text = "Temperature";
            this.rd_temperature.UseVisualStyleBackColor = true;
            // 
            // rd_CurrentTHD
            // 
            this.rd_CurrentTHD.AutoSize = true;
            this.rd_CurrentTHD.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_CurrentTHD.ForeColor = System.Drawing.Color.Maroon;
            this.rd_CurrentTHD.Location = new System.Drawing.Point(514, 40);
            this.rd_CurrentTHD.Name = "rd_CurrentTHD";
            this.rd_CurrentTHD.Size = new System.Drawing.Size(119, 17);
            this.rd_CurrentTHD.TabIndex = 10;
            this.rd_CurrentTHD.TabStop = true;
            this.rd_CurrentTHD.Text = "Current THD Set";
            this.rd_CurrentTHD.UseVisualStyleBackColor = true;
            this.rd_CurrentTHD.Visible = false;
            this.rd_CurrentTHD.CheckedChanged += new System.EventHandler(this.rd_CurrentTHD_CheckedChanged);
            // 
            // rd_FundamentalTHD
            // 
            this.rd_FundamentalTHD.AutoSize = true;
            this.rd_FundamentalTHD.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_FundamentalTHD.ForeColor = System.Drawing.Color.Maroon;
            this.rd_FundamentalTHD.Location = new System.Drawing.Point(425, 20);
            this.rd_FundamentalTHD.Name = "rd_FundamentalTHD";
            this.rd_FundamentalTHD.Size = new System.Drawing.Size(199, 17);
            this.rd_FundamentalTHD.TabIndex = 9;
            this.rd_FundamentalTHD.TabStop = true;
            this.rd_FundamentalTHD.Text = "Fundamental Calibration (THD)";
            this.rd_FundamentalTHD.UseVisualStyleBackColor = true;
            this.rd_FundamentalTHD.CheckedChanged += new System.EventHandler(this.rd_VoltageTHD_CheckedChanged);
            // 
            // rd_NuetralCalibration
            // 
            this.rd_NuetralCalibration.AutoSize = true;
            this.rd_NuetralCalibration.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_NuetralCalibration.ForeColor = System.Drawing.Color.Maroon;
            this.rd_NuetralCalibration.Location = new System.Drawing.Point(18, 40);
            this.rd_NuetralCalibration.Name = "rd_NuetralCalibration";
            this.rd_NuetralCalibration.Size = new System.Drawing.Size(66, 17);
            this.rd_NuetralCalibration.TabIndex = 8;
            this.rd_NuetralCalibration.TabStop = true;
            this.rd_NuetralCalibration.Text = "Neutral";
            this.rd_NuetralCalibration.UseVisualStyleBackColor = true;
            this.rd_NuetralCalibration.CheckedChanged += new System.EventHandler(this.rd_NuetralCalibration_CheckedChanged);
            // 
            // rd_Reset
            // 
            this.rd_Reset.AutoSize = true;
            this.rd_Reset.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_Reset.ForeColor = System.Drawing.Color.Maroon;
            this.rd_Reset.Location = new System.Drawing.Point(18, 22);
            this.rd_Reset.Name = "rd_Reset";
            this.rd_Reset.Size = new System.Drawing.Size(115, 17);
            this.rd_Reset.TabIndex = 7;
            this.rd_Reset.TabStop = true;
            this.rd_Reset.Text = "Rest Calibration";
            this.rd_Reset.UseVisualStyleBackColor = true;
            this.rd_Reset.CheckedChanged += new System.EventHandler(this.rd_Reset_CheckedChanged);
            // 
            // rd_CToffsetandReactive
            // 
            this.rd_CToffsetandReactive.AutoSize = true;
            this.rd_CToffsetandReactive.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_CToffsetandReactive.ForeColor = System.Drawing.Color.Maroon;
            this.rd_CToffsetandReactive.Location = new System.Drawing.Point(365, 38);
            this.rd_CToffsetandReactive.Name = "rd_CToffsetandReactive";
            this.rd_CToffsetandReactive.Size = new System.Drawing.Size(207, 17);
            this.rd_CToffsetandReactive.TabIndex = 6;
            this.rd_CToffsetandReactive.TabStop = true;
            this.rd_CToffsetandReactive.Text = "Reactive + CT offset Calibration";
            this.rd_CToffsetandReactive.UseVisualStyleBackColor = true;
            this.rd_CToffsetandReactive.Visible = false;
            this.rd_CToffsetandReactive.CheckedChanged += new System.EventHandler(this.rd_CToffsetandReactive_CheckedChanged);
            // 
            // rd_CToffsetCalibration
            // 
            this.rd_CToffsetCalibration.AutoSize = true;
            this.rd_CToffsetCalibration.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_CToffsetCalibration.ForeColor = System.Drawing.Color.Maroon;
            this.rd_CToffsetCalibration.Location = new System.Drawing.Point(314, 36);
            this.rd_CToffsetCalibration.Name = "rd_CToffsetCalibration";
            this.rd_CToffsetCalibration.Size = new System.Drawing.Size(141, 17);
            this.rd_CToffsetCalibration.TabIndex = 5;
            this.rd_CToffsetCalibration.TabStop = true;
            this.rd_CToffsetCalibration.Text = "CT offset Calibration";
            this.rd_CToffsetCalibration.UseVisualStyleBackColor = true;
            this.rd_CToffsetCalibration.Visible = false;
            this.rd_CToffsetCalibration.CheckedChanged += new System.EventHandler(this.rd_CToffsetCalibration_CheckedChanged);
            // 
            // rd_ReactiveCalibration
            // 
            this.rd_ReactiveCalibration.AutoSize = true;
            this.rd_ReactiveCalibration.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_ReactiveCalibration.ForeColor = System.Drawing.Color.Maroon;
            this.rd_ReactiveCalibration.Location = new System.Drawing.Point(285, 20);
            this.rd_ReactiveCalibration.Name = "rd_ReactiveCalibration";
            this.rd_ReactiveCalibration.Size = new System.Drawing.Size(140, 17);
            this.rd_ReactiveCalibration.TabIndex = 4;
            this.rd_ReactiveCalibration.TabStop = true;
            this.rd_ReactiveCalibration.Text = "Reactive Calibration";
            this.rd_ReactiveCalibration.UseVisualStyleBackColor = true;
            this.rd_ReactiveCalibration.CheckedChanged += new System.EventHandler(this.rd_ReactiveCalibration_CheckedChanged);
            // 
            // rd_ActiveCalibration
            // 
            this.rd_ActiveCalibration.AutoSize = true;
            this.rd_ActiveCalibration.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_ActiveCalibration.ForeColor = System.Drawing.Color.Maroon;
            this.rd_ActiveCalibration.Location = new System.Drawing.Point(139, 19);
            this.rd_ActiveCalibration.Name = "rd_ActiveCalibration";
            this.rd_ActiveCalibration.Size = new System.Drawing.Size(125, 17);
            this.rd_ActiveCalibration.TabIndex = 3;
            this.rd_ActiveCalibration.TabStop = true;
            this.rd_ActiveCalibration.Text = "Active Calibration";
            this.rd_ActiveCalibration.UseVisualStyleBackColor = true;
            this.rd_ActiveCalibration.CheckedChanged += new System.EventHandler(this.rd_ActiveCalibration_CheckedChanged);
            // 
            // btnCalibrate
            // 
            this.btnCalibrate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalibrate.Location = new System.Drawing.Point(258, 423);
            this.btnCalibrate.Name = "btnCalibrate";
            this.btnCalibrate.Size = new System.Drawing.Size(94, 37);
            this.btnCalibrate.TabIndex = 3;
            this.btnCalibrate.Text = "Calibrate";
            this.btnCalibrate.UseVisualStyleBackColor = true;
            this.btnCalibrate.Click += new System.EventHandler(this.btnCalibrate_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(8, 238);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Current";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 214);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Voltage";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(4, 283);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 13);
            this.label7.TabIndex = 15;
            this.label7.Text = "Reactive Power";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(4, 261);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(82, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "Active Power";
            // 
            // timerSampleWait
            // 
            this.timerSampleWait.Interval = 1000;
            this.timerSampleWait.Tick += new System.EventHandler(this.timerSampleWait_Tick);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.Red;
            this.label18.Location = new System.Drawing.Point(13, 468);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(514, 15);
            this.label18.TabIndex = 24;
            this.label18.Text = "* Power Value Length Should be 6 Digit , Voltage and Current Value Length Should " +
                "be 5 Digit.";
            // 
            // FrmMeterCalibration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(658, 494);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.grpCal);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmMeterCalibration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Meter Calibration: SM310";
            this.Load += new System.EventHandler(this.FrmMeterCalibration_Load);
            this.grpCal.ResumeLayout(false);
            this.grpCal.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.grpCalculated.ResumeLayout(false);
            this.grpCalculated.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpCal;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rd_CToffsetandReactive;
        private System.Windows.Forms.RadioButton rd_CToffsetCalibration;
        private System.Windows.Forms.RadioButton rd_ReactiveCalibration;
        private System.Windows.Forms.RadioButton rd_ActiveCalibration;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnCalibrate;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtMeterReactivePowerB;
        private System.Windows.Forms.TextBox txtMeterReactivePowerY;
        private System.Windows.Forms.TextBox txtMeterReactivePowerR;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtMeterActivePowerB;
        private System.Windows.Forms.TextBox txtMeterActivePowerY;
        private System.Windows.Forms.TextBox txtMeterActivePowerR;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtMeterVoltageB;
        private System.Windows.Forms.TextBox txtMeterVoltageY;
        private System.Windows.Forms.TextBox txtMeterVoltageR;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMeterCurrentB;
        private System.Windows.Forms.TextBox txtMeterCurrentY;
        private System.Windows.Forms.TextBox txtMeterCurrentR;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpCalculated;
        private System.Windows.Forms.TextBox txtCalculatedVolTHDB;
        private System.Windows.Forms.TextBox txtCalculatedVolTHDY;
        private System.Windows.Forms.TextBox txtCalculatedVolTHDR;
        private System.Windows.Forms.TextBox txtCalculatedRectivePowerB;
        private System.Windows.Forms.TextBox txtCalculatedRectivePowerY;
        private System.Windows.Forms.TextBox txtCalculatedRectivePowerR;
        private System.Windows.Forms.TextBox txtCalculatedActivePowerB;
        private System.Windows.Forms.TextBox txtCalculatedActivePowerY;
        private System.Windows.Forms.TextBox txtCalculatedActivePowerR;
        private System.Windows.Forms.TextBox txtCalculatedVoltageB;
        private System.Windows.Forms.TextBox txtCalculatedVoltageY;
        private System.Windows.Forms.TextBox txtCalculatedVoltageR;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtCalculatedCurrentB;
        private System.Windows.Forms.TextBox txtCalculatedCurrentY;
        private System.Windows.Forms.TextBox txtCalculatedCurrentR;
        private System.Windows.Forms.Timer timerSampleWait;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txtStandReactive;
        private System.Windows.Forms.TextBox txtStandActive;
        private System.Windows.Forms.TextBox txtStandCurrent;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtStandVoltage;
        private System.Windows.Forms.TextBox txtStdPhaseAngle;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.RadioButton rd_Reset;
        private System.Windows.Forms.Button btncoefficient;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtCalculatedCurrTHDB;
        private System.Windows.Forms.TextBox txtCalculatedCurrTHDY;
        private System.Windows.Forms.TextBox txtCalculatedCurrTHDR;
        private System.Windows.Forms.TextBox txtCalculatedNeutralCoef;
        private System.Windows.Forms.TextBox txtMeterNeutral;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.RadioButton rd_NuetralCalibration;
        private System.Windows.Forms.TextBox txtStandneutal;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.RadioButton rd_CurrentTHD;
        private System.Windows.Forms.RadioButton rd_FundamentalTHD;
        private System.Windows.Forms.TextBox txtMeterCurrTHDB;
        private System.Windows.Forms.TextBox txtMeterCurrTHDY;
        private System.Windows.Forms.TextBox txtMeterCurrTHDR;
        private System.Windows.Forms.TextBox txtMeterVolTHDB;
        private System.Windows.Forms.TextBox txtMeterVolTHDY;
        private System.Windows.Forms.TextBox txtMeterVolTHDR;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtSampleCounts;
        private System.Windows.Forms.TextBox txtCalculatedtemperature;
        private System.Windows.Forms.TextBox txtMetertemperature;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.RadioButton rd_temperature;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txtRefTemperature;
    }
}