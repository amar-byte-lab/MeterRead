namespace App_1Phase
{
    partial class FrmMeterCalibrationPhase2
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.txtMetertemperature = new System.Windows.Forms.TextBox();
            this.txtNeuVtoICorrection = new System.Windows.Forms.TextBox();
            this.txtMeterVoltage = new System.Windows.Forms.TextBox();
            this.txtMeterNeuReactivePower = new System.Windows.Forms.TextBox();
            this.txtPhaseVtoICorrection = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.txtMeterPhaseReactivePower = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtMeterNeuCurrent = new System.Windows.Forms.TextBox();
            this.txtMeterCurrent = new System.Windows.Forms.TextBox();
            this.txtMeterNeuActivePower = new System.Windows.Forms.TextBox();
            this.txtMeterPhaseActivePower = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btncoefficient = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label23 = new System.Windows.Forms.Label();
            this.txtRefTemperature = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.txtSampleCounts = new System.Windows.Forms.TextBox();
            this.txtStdSingedPF = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtStandReactivePower = new System.Windows.Forms.TextBox();
            this.txtStandActive = new System.Windows.Forms.TextBox();
            this.txtStandCurrent = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtStandVoltage = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkLag = new System.Windows.Forms.CheckBox();
            this.rd_ActionNeutral = new System.Windows.Forms.RadioButton();
            this.rd_ActionTemprature = new System.Windows.Forms.RadioButton();
            this.rd_ActionPhase = new System.Windows.Forms.RadioButton();
            this.rd_Calibration = new System.Windows.Forms.RadioButton();
            this.rd_Resets = new System.Windows.Forms.RadioButton();
            this.btnCalibrate = new System.Windows.Forms.Button();
            this.timerSampleWait = new System.Windows.Forms.Timer(this.components);
            this.label18 = new System.Windows.Forms.Label();
            this.rdDefault = new System.Windows.Forms.RadioButton();
            this.rd_DefaultAll = new System.Windows.Forms.RadioButton();
            this.grpCal.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpCal
            // 
            this.grpCal.Controls.Add(this.tableLayoutPanel1);
            this.grpCal.Controls.Add(this.btncoefficient);
            this.grpCal.Controls.Add(this.groupBox4);
            this.grpCal.Controls.Add(this.btnClose);
            this.grpCal.Controls.Add(this.groupBox2);
            this.grpCal.Controls.Add(this.btnCalibrate);
            this.grpCal.Location = new System.Drawing.Point(7, -1);
            this.grpCal.Name = "grpCal";
            this.grpCal.Size = new System.Drawing.Size(564, 454);
            this.grpCal.TabIndex = 0;
            this.grpCal.TabStop = false;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.Controls.Add(this.txtMetertemperature, 1, 9);
            this.tableLayoutPanel1.Controls.Add(this.txtNeuVtoICorrection, 1, 8);
            this.tableLayoutPanel1.Controls.Add(this.txtMeterVoltage, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtMeterNeuReactivePower, 1, 6);
            this.tableLayoutPanel1.Controls.Add(this.txtPhaseVtoICorrection, 1, 7);
            this.tableLayoutPanel1.Controls.Add(this.label22, 0, 9);
            this.tableLayoutPanel1.Controls.Add(this.txtMeterPhaseReactivePower, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.label8, 0, 8);
            this.tableLayoutPanel1.Controls.Add(this.txtMeterNeuCurrent, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.txtMeterCurrent, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtMeterNeuActivePower, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.txtMeterPhaseActivePower, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.label7, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.label20, 0, 7);
            this.tableLayoutPanel1.Controls.Add(this.label5, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label4, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.label6, 0, 3);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(15, 186);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 10;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.Size = new System.Drawing.Size(299, 262);
            this.tableLayoutPanel1.TabIndex = 32;
            // 
            // txtMetertemperature
            // 
            this.txtMetertemperature.BackColor = System.Drawing.SystemColors.Control;
            this.txtMetertemperature.Location = new System.Drawing.Point(148, 237);
            this.txtMetertemperature.MaxLength = 5;
            this.txtMetertemperature.Name = "txtMetertemperature";
            this.txtMetertemperature.ReadOnly = true;
            this.txtMetertemperature.Size = new System.Drawing.Size(140, 20);
            this.txtMetertemperature.TabIndex = 32;
            // 
            // txtNeuVtoICorrection
            // 
            this.txtNeuVtoICorrection.BackColor = System.Drawing.SystemColors.Control;
            this.txtNeuVtoICorrection.Location = new System.Drawing.Point(148, 211);
            this.txtNeuVtoICorrection.MaxLength = 5;
            this.txtNeuVtoICorrection.Name = "txtNeuVtoICorrection";
            this.txtNeuVtoICorrection.ReadOnly = true;
            this.txtNeuVtoICorrection.Size = new System.Drawing.Size(140, 20);
            this.txtNeuVtoICorrection.TabIndex = 36;
            // 
            // txtMeterVoltage
            // 
            this.txtMeterVoltage.BackColor = System.Drawing.SystemColors.Control;
            this.txtMeterVoltage.Location = new System.Drawing.Point(148, 3);
            this.txtMeterVoltage.Name = "txtMeterVoltage";
            this.txtMeterVoltage.ReadOnly = true;
            this.txtMeterVoltage.Size = new System.Drawing.Size(140, 20);
            this.txtMeterVoltage.TabIndex = 8;
            // 
            // txtMeterNeuReactivePower
            // 
            this.txtMeterNeuReactivePower.BackColor = System.Drawing.SystemColors.Control;
            this.txtMeterNeuReactivePower.Location = new System.Drawing.Point(148, 159);
            this.txtMeterNeuReactivePower.Name = "txtMeterNeuReactivePower";
            this.txtMeterNeuReactivePower.ReadOnly = true;
            this.txtMeterNeuReactivePower.Size = new System.Drawing.Size(140, 20);
            this.txtMeterNeuReactivePower.TabIndex = 35;
            // 
            // txtPhaseVtoICorrection
            // 
            this.txtPhaseVtoICorrection.BackColor = System.Drawing.SystemColors.Control;
            this.txtPhaseVtoICorrection.Location = new System.Drawing.Point(148, 185);
            this.txtPhaseVtoICorrection.MaxLength = 5;
            this.txtPhaseVtoICorrection.Name = "txtPhaseVtoICorrection";
            this.txtPhaseVtoICorrection.ReadOnly = true;
            this.txtPhaseVtoICorrection.Size = new System.Drawing.Size(140, 20);
            this.txtPhaseVtoICorrection.TabIndex = 25;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(3, 234);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(82, 13);
            this.label22.TabIndex = 25;
            this.label22.Text = "Temperature ";
            // 
            // txtMeterPhaseReactivePower
            // 
            this.txtMeterPhaseReactivePower.BackColor = System.Drawing.SystemColors.Control;
            this.txtMeterPhaseReactivePower.Location = new System.Drawing.Point(148, 133);
            this.txtMeterPhaseReactivePower.Name = "txtMeterPhaseReactivePower";
            this.txtMeterPhaseReactivePower.ReadOnly = true;
            this.txtMeterPhaseReactivePower.Size = new System.Drawing.Size(140, 20);
            this.txtMeterPhaseReactivePower.TabIndex = 34;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(3, 208);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(131, 13);
            this.label8.TabIndex = 31;
            this.label8.Text = "Neu. V to I Correction";
            // 
            // txtMeterNeuCurrent
            // 
            this.txtMeterNeuCurrent.BackColor = System.Drawing.SystemColors.Control;
            this.txtMeterNeuCurrent.Location = new System.Drawing.Point(148, 55);
            this.txtMeterNeuCurrent.Name = "txtMeterNeuCurrent";
            this.txtMeterNeuCurrent.ReadOnly = true;
            this.txtMeterNeuCurrent.Size = new System.Drawing.Size(140, 20);
            this.txtMeterNeuCurrent.TabIndex = 33;
            // 
            // txtMeterCurrent
            // 
            this.txtMeterCurrent.BackColor = System.Drawing.SystemColors.Control;
            this.txtMeterCurrent.Location = new System.Drawing.Point(148, 29);
            this.txtMeterCurrent.Name = "txtMeterCurrent";
            this.txtMeterCurrent.ReadOnly = true;
            this.txtMeterCurrent.Size = new System.Drawing.Size(140, 20);
            this.txtMeterCurrent.TabIndex = 1;
            // 
            // txtMeterNeuActivePower
            // 
            this.txtMeterNeuActivePower.BackColor = System.Drawing.SystemColors.Control;
            this.txtMeterNeuActivePower.Location = new System.Drawing.Point(148, 107);
            this.txtMeterNeuActivePower.Name = "txtMeterNeuActivePower";
            this.txtMeterNeuActivePower.ReadOnly = true;
            this.txtMeterNeuActivePower.Size = new System.Drawing.Size(140, 20);
            this.txtMeterNeuActivePower.TabIndex = 1;
            this.txtMeterNeuActivePower.TextChanged += new System.EventHandler(this.txtCalculatedCurrentR_TextChanged);
            // 
            // txtMeterPhaseActivePower
            // 
            this.txtMeterPhaseActivePower.BackColor = System.Drawing.SystemColors.Control;
            this.txtMeterPhaseActivePower.Location = new System.Drawing.Point(148, 81);
            this.txtMeterPhaseActivePower.Name = "txtMeterPhaseActivePower";
            this.txtMeterPhaseActivePower.ReadOnly = true;
            this.txtMeterPhaseActivePower.Size = new System.Drawing.Size(140, 20);
            this.txtMeterPhaseActivePower.TabIndex = 12;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(3, 156);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(128, 13);
            this.label7.TabIndex = 30;
            this.label7.Text = "Neu. Reactive Power";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(3, 182);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(139, 13);
            this.label20.TabIndex = 24;
            this.label20.Text = "Phase V to I Correction";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(3, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Voltage";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(3, 130);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(136, 13);
            this.label3.TabIndex = 29;
            this.label3.Text = "Phase Reactive Power";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Current";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(3, 104);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 13);
            this.label4.TabIndex = 28;
            this.label4.Text = "Neu. Active Power";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 13);
            this.label2.TabIndex = 26;
            this.label2.Text = "Neu. Current";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(3, 78);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(121, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "Phase Active Power";
            // 
            // btncoefficient
            // 
            this.btncoefficient.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncoefficient.Location = new System.Drawing.Point(341, 288);
            this.btncoefficient.Name = "btncoefficient";
            this.btncoefficient.Size = new System.Drawing.Size(160, 37);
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
            this.groupBox4.Controls.Add(this.txtSampleCounts);
            this.groupBox4.Controls.Add(this.txtStdSingedPF);
            this.groupBox4.Controls.Add(this.label16);
            this.groupBox4.Controls.Add(this.txtStandReactivePower);
            this.groupBox4.Controls.Add(this.txtStandActive);
            this.groupBox4.Controls.Add(this.txtStandCurrent);
            this.groupBox4.Controls.Add(this.label9);
            this.groupBox4.Controls.Add(this.label12);
            this.groupBox4.Controls.Add(this.label10);
            this.groupBox4.Controls.Add(this.label11);
            this.groupBox4.Controls.Add(this.txtStandVoltage);
            this.groupBox4.Location = new System.Drawing.Point(6, 78);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(548, 102);
            this.groupBox4.TabIndex = 20;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Reference Standard Value Settings";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label23.Location = new System.Drawing.Point(128, 61);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(111, 13);
            this.label23.TabIndex = 28;
            this.label23.Text = "Temperature (nnn)";
            // 
            // txtRefTemperature
            // 
            this.txtRefTemperature.Location = new System.Drawing.Point(134, 77);
            this.txtRefTemperature.MaxLength = 3;
            this.txtRefTemperature.Name = "txtRefTemperature";
            this.txtRefTemperature.Size = new System.Drawing.Size(98, 20);
            this.txtRefTemperature.TabIndex = 27;
            this.txtRefTemperature.Text = "250";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label21.Location = new System.Drawing.Point(6, 61);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(116, 13);
            this.label21.TabIndex = 26;
            this.label21.Text = "sample count(Sec.)";
            // 
            // txtSampleCounts
            // 
            this.txtSampleCounts.Location = new System.Drawing.Point(9, 77);
            this.txtSampleCounts.MaxLength = 2;
            this.txtSampleCounts.Name = "txtSampleCounts";
            this.txtSampleCounts.Size = new System.Drawing.Size(72, 20);
            this.txtSampleCounts.TabIndex = 25;
            this.txtSampleCounts.Text = "10";
            // 
            // txtStdSingedPF
            // 
            this.txtStdSingedPF.Location = new System.Drawing.Point(429, 38);
            this.txtStdSingedPF.MaxLength = 5;
            this.txtStdSingedPF.Name = "txtStdSingedPF";
            this.txtStdSingedPF.Size = new System.Drawing.Size(84, 20);
            this.txtStdSingedPF.TabIndex = 22;
            this.txtStdSingedPF.Text = "1000";
            this.txtStdSingedPF.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPhaseAngle_KeyPress);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label16.Location = new System.Drawing.Point(435, 22);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(65, 13);
            this.label16.TabIndex = 21;
            this.label16.Text = "Signed PF";
            // 
            // txtStandReactivePower
            // 
            this.txtStandReactivePower.Location = new System.Drawing.Point(312, 38);
            this.txtStandReactivePower.MaxLength = 6;
            this.txtStandReactivePower.Name = "txtStandReactivePower";
            this.txtStandReactivePower.Size = new System.Drawing.Size(84, 20);
            this.txtStandReactivePower.TabIndex = 20;
            this.txtStandReactivePower.Text = "230000";
            this.txtStandReactivePower.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtStandReactive_KeyPress);
            // 
            // txtStandActive
            // 
            this.txtStandActive.Location = new System.Drawing.Point(210, 38);
            this.txtStandActive.MaxLength = 6;
            this.txtStandActive.Name = "txtStandActive";
            this.txtStandActive.Size = new System.Drawing.Size(83, 20);
            this.txtStandActive.TabIndex = 19;
            this.txtStandActive.Text = "230000";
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
            this.label9.Location = new System.Drawing.Point(309, 22);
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
            this.label12.Location = new System.Drawing.Point(207, 22);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(90, 13);
            this.label12.TabIndex = 16;
            this.label12.Text = "* Phase Power";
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
            this.txtStandVoltage.Text = "23000";
            this.txtStandVoltage.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtStandVoltage_KeyPress);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(341, 331);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(160, 37);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rdDefault);
            this.groupBox2.Controls.Add(this.groupBox1);
            this.groupBox2.Controls.Add(this.rd_Calibration);
            this.groupBox2.Controls.Add(this.rd_Resets);
            this.groupBox2.Location = new System.Drawing.Point(6, 8);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(548, 66);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rd_DefaultAll);
            this.groupBox1.Controls.Add(this.chkLag);
            this.groupBox1.Controls.Add(this.rd_ActionNeutral);
            this.groupBox1.Controls.Add(this.rd_ActionTemprature);
            this.groupBox1.Controls.Add(this.rd_ActionPhase);
            this.groupBox1.Location = new System.Drawing.Point(146, 9);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(396, 46);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Action";
            // 
            // chkLag
            // 
            this.chkLag.AutoSize = true;
            this.chkLag.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkLag.Location = new System.Drawing.Point(340, 19);
            this.chkLag.Name = "chkLag";
            this.chkLag.Size = new System.Drawing.Size(50, 20);
            this.chkLag.TabIndex = 12;
            this.chkLag.Text = "Lag";
            this.chkLag.UseVisualStyleBackColor = true;
            // 
            // rd_ActionNeutral
            // 
            this.rd_ActionNeutral.AutoSize = true;
            this.rd_ActionNeutral.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_ActionNeutral.ForeColor = System.Drawing.Color.Black;
            this.rd_ActionNeutral.Location = new System.Drawing.Point(90, 19);
            this.rd_ActionNeutral.Name = "rd_ActionNeutral";
            this.rd_ActionNeutral.Size = new System.Drawing.Size(72, 20);
            this.rd_ActionNeutral.TabIndex = 8;
            this.rd_ActionNeutral.TabStop = true;
            this.rd_ActionNeutral.Text = "Neutral ";
            this.rd_ActionNeutral.UseVisualStyleBackColor = true;
            this.rd_ActionNeutral.CheckedChanged += new System.EventHandler(this.rd_ActionNeutral_CheckedChanged);
            // 
            // rd_ActionTemprature
            // 
            this.rd_ActionTemprature.AutoSize = true;
            this.rd_ActionTemprature.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_ActionTemprature.ForeColor = System.Drawing.Color.Black;
            this.rd_ActionTemprature.Location = new System.Drawing.Point(166, 19);
            this.rd_ActionTemprature.Name = "rd_ActionTemprature";
            this.rd_ActionTemprature.Size = new System.Drawing.Size(104, 20);
            this.rd_ActionTemprature.TabIndex = 11;
            this.rd_ActionTemprature.TabStop = true;
            this.rd_ActionTemprature.Text = "Temperature";
            this.rd_ActionTemprature.UseVisualStyleBackColor = true;
            this.rd_ActionTemprature.CheckedChanged += new System.EventHandler(this.rd_ActionTemprature_CheckedChanged);
            // 
            // rd_ActionPhase
            // 
            this.rd_ActionPhase.AutoSize = true;
            this.rd_ActionPhase.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_ActionPhase.ForeColor = System.Drawing.Color.Black;
            this.rd_ActionPhase.Location = new System.Drawing.Point(24, 19);
            this.rd_ActionPhase.Name = "rd_ActionPhase";
            this.rd_ActionPhase.Size = new System.Drawing.Size(65, 20);
            this.rd_ActionPhase.TabIndex = 7;
            this.rd_ActionPhase.TabStop = true;
            this.rd_ActionPhase.Text = "Phase";
            this.rd_ActionPhase.UseVisualStyleBackColor = true;
            this.rd_ActionPhase.CheckedChanged += new System.EventHandler(this.rd_ActionPhase_CheckedChanged);
            // 
            // rd_Calibration
            // 
            this.rd_Calibration.AutoSize = true;
            this.rd_Calibration.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_Calibration.ForeColor = System.Drawing.Color.Maroon;
            this.rd_Calibration.Location = new System.Drawing.Point(55, 44);
            this.rd_Calibration.Name = "rd_Calibration";
            this.rd_Calibration.Size = new System.Drawing.Size(85, 17);
            this.rd_Calibration.TabIndex = 4;
            this.rd_Calibration.TabStop = true;
            this.rd_Calibration.Text = "Calibration";
            this.rd_Calibration.UseVisualStyleBackColor = true;
            this.rd_Calibration.CheckedChanged += new System.EventHandler(this.rd_Calibration_CheckedChanged);
            // 
            // rd_Resets
            // 
            this.rd_Resets.AutoSize = true;
            this.rd_Resets.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_Resets.ForeColor = System.Drawing.Color.Maroon;
            this.rd_Resets.Location = new System.Drawing.Point(55, 28);
            this.rd_Resets.Name = "rd_Resets";
            this.rd_Resets.Size = new System.Drawing.Size(58, 17);
            this.rd_Resets.TabIndex = 3;
            this.rd_Resets.TabStop = true;
            this.rd_Resets.Text = "Reset";
            this.rd_Resets.UseVisualStyleBackColor = true;
            this.rd_Resets.CheckedChanged += new System.EventHandler(this.rd_Resets_CheckedChanged);
            // 
            // btnCalibrate
            // 
            this.btnCalibrate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalibrate.Location = new System.Drawing.Point(343, 245);
            this.btnCalibrate.Name = "btnCalibrate";
            this.btnCalibrate.Size = new System.Drawing.Size(158, 37);
            this.btnCalibrate.TabIndex = 3;
            this.btnCalibrate.Text = "Calibrate";
            this.btnCalibrate.UseVisualStyleBackColor = true;
            this.btnCalibrate.Click += new System.EventHandler(this.btnCalibrate_Click);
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
            this.label18.Location = new System.Drawing.Point(12, 456);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(514, 15);
            this.label18.TabIndex = 24;
            this.label18.Text = "* Power Value Length Should be 6 Digit , Voltage and Current Value Length Should " +
                "be 5 Digit.";
            // 
            // rdDefault
            // 
            this.rdDefault.AutoSize = true;
            this.rdDefault.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdDefault.ForeColor = System.Drawing.Color.Maroon;
            this.rdDefault.Location = new System.Drawing.Point(55, 9);
            this.rdDefault.Name = "rdDefault";
            this.rdDefault.Size = new System.Drawing.Size(66, 17);
            this.rdDefault.TabIndex = 13;
            this.rdDefault.TabStop = true;
            this.rdDefault.Text = "Default";
            this.rdDefault.UseVisualStyleBackColor = true;
            this.rdDefault.CheckedChanged += new System.EventHandler(this.rdDefault_CheckedChanged);
            // 
            // rd_DefaultAll
            // 
            this.rd_DefaultAll.AutoSize = true;
            this.rd_DefaultAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_DefaultAll.ForeColor = System.Drawing.Color.Black;
            this.rd_DefaultAll.Location = new System.Drawing.Point(276, 19);
            this.rd_DefaultAll.Name = "rd_DefaultAll";
            this.rd_DefaultAll.Size = new System.Drawing.Size(41, 20);
            this.rd_DefaultAll.TabIndex = 13;
            this.rd_DefaultAll.TabStop = true;
            this.rd_DefaultAll.Text = "All";
            this.rd_DefaultAll.UseVisualStyleBackColor = true;
            // 
            // FrmMeterCalibrationPhase2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(580, 475);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.grpCal);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmMeterCalibrationPhase2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Smart Meter Phase2";
            this.Load += new System.EventHandler(this.FrmMeterCalibration_Load);
            this.grpCal.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpCal;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rd_Calibration;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnCalibrate;
        private System.Windows.Forms.TextBox txtMeterPhaseActivePower;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtMeterVoltage;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtMeterCurrent;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtMeterNeuActivePower;
        private System.Windows.Forms.Timer timerSampleWait;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txtStandReactivePower;
        private System.Windows.Forms.TextBox txtStandActive;
        private System.Windows.Forms.TextBox txtStandCurrent;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtStandVoltage;
        private System.Windows.Forms.TextBox txtStdSingedPF;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.RadioButton rd_ActionPhase;
        private System.Windows.Forms.Button btncoefficient;
        private System.Windows.Forms.TextBox txtPhaseVtoICorrection;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtSampleCounts;
        private System.Windows.Forms.TextBox txtMetertemperature;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.RadioButton rd_ActionTemprature;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txtRefTemperature;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rd_ActionNeutral;
        private System.Windows.Forms.RadioButton rd_Resets;
        private System.Windows.Forms.CheckBox chkLag;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMeterNeuCurrent;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtMeterNeuReactivePower;
        private System.Windows.Forms.TextBox txtMeterPhaseReactivePower;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtNeuVtoICorrection;
        private System.Windows.Forms.RadioButton rdDefault;
        private System.Windows.Forms.RadioButton rd_DefaultAll;
    }
}