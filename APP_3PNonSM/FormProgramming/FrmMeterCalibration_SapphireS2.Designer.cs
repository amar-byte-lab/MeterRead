namespace APP_3Phase_NonSmartMeter
{
    partial class FrmMeterCalibration_SapphireS2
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
            this.btncoefficient = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label22 = new System.Windows.Forms.Label();
            this.txtSampleCounts = new System.Windows.Forms.TextBox();
            this.txtStdTemprature = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.txtStandneutal = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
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
            this.btnClose = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rd_NuetralCalibration = new System.Windows.Forms.RadioButton();
            this.rd_Reset = new System.Windows.Forms.RadioButton();
            this.rd_ReactiveCalibration = new System.Windows.Forms.RadioButton();
            this.rd_ActiveCalibration = new System.Windows.Forms.RadioButton();
            this.btnCalibrate = new System.Windows.Forms.Button();
            this.timerSampleWait = new System.Windows.Forms.Timer(this.components);
            this.label18 = new System.Windows.Forms.Label();
            this.colParameters = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColVoltage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColCurrent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColActivePower = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpCal.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpCal
            // 
            this.grpCal.Controls.Add(this.btncoefficient);
            this.grpCal.Controls.Add(this.groupBox4);
            this.grpCal.Controls.Add(this.btnClose);
            this.grpCal.Controls.Add(this.groupBox3);
            this.grpCal.Controls.Add(this.groupBox2);
            this.grpCal.Controls.Add(this.btnCalibrate);
            this.grpCal.Location = new System.Drawing.Point(7, 0);
            this.grpCal.Name = "grpCal";
            this.grpCal.Size = new System.Drawing.Size(748, 468);
            this.grpCal.TabIndex = 0;
            this.grpCal.TabStop = false;
            // 
            // btncoefficient
            // 
            this.btncoefficient.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncoefficient.Location = new System.Drawing.Point(585, 253);
            this.btncoefficient.Name = "btncoefficient";
            this.btncoefficient.Size = new System.Drawing.Size(148, 37);
            this.btncoefficient.TabIndex = 21;
            this.btncoefficient.Text = "Read Coefficients";
            this.btncoefficient.UseVisualStyleBackColor = true;
            this.btncoefficient.Click += new System.EventHandler(this.btncoefficient_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label22);
            this.groupBox4.Controls.Add(this.txtSampleCounts);
            this.groupBox4.Controls.Add(this.txtStdTemprature);
            this.groupBox4.Controls.Add(this.label21);
            this.groupBox4.Controls.Add(this.txtStandneutal);
            this.groupBox4.Controls.Add(this.label19);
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
            this.groupBox4.Location = new System.Drawing.Point(5, 12);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(737, 70);
            this.groupBox4.TabIndex = 20;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Reference Standard Value Settings";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(662, 22);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(54, 13);
            this.label22.TabIndex = 28;
            this.label22.Text = "Samples";
            // 
            // txtSampleCounts
            // 
            this.txtSampleCounts.Location = new System.Drawing.Point(668, 38);
            this.txtSampleCounts.MaxLength = 2;
            this.txtSampleCounts.Name = "txtSampleCounts";
            this.txtSampleCounts.Size = new System.Drawing.Size(48, 20);
            this.txtSampleCounts.TabIndex = 27;
            this.txtSampleCounts.Text = "10";
            // 
            // txtStdTemprature
            // 
            this.txtStdTemprature.Location = new System.Drawing.Point(554, 38);
            this.txtStdTemprature.MaxLength = 4;
            this.txtStdTemprature.Name = "txtStdTemprature";
            this.txtStdTemprature.Size = new System.Drawing.Size(98, 20);
            this.txtStdTemprature.TabIndex = 26;
            this.txtStdTemprature.Text = "25";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(551, 22);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(95, 13);
            this.label21.TabIndex = 25;
            this.label21.Text = "Temperature °C";
            // 
            // txtStandneutal
            // 
            this.txtStandneutal.Location = new System.Drawing.Point(452, 38);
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
            this.label19.Location = new System.Drawing.Point(449, 22);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(98, 13);
            this.label19.TabIndex = 23;
            this.label19.Text = "*Neutral (mAmp)";
            // 
            // txtStdPhaseAngle
            // 
            this.txtStdPhaseAngle.Location = new System.Drawing.Point(357, 38);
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
            this.label16.Location = new System.Drawing.Point(354, 22);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(92, 13);
            this.label16.TabIndex = 21;
            this.label16.Text = "Angle (Degree)";
            // 
            // txtStandReactive
            // 
            this.txtStandReactive.Location = new System.Drawing.Point(275, 38);
            this.txtStandReactive.MaxLength = 6;
            this.txtStandReactive.Name = "txtStandReactive";
            this.txtStandReactive.Size = new System.Drawing.Size(76, 20);
            this.txtStandReactive.TabIndex = 20;
            this.txtStandReactive.Text = "207846";
            this.txtStandReactive.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtStandReactive_KeyPress);
            // 
            // txtStandActive
            // 
            this.txtStandActive.Location = new System.Drawing.Point(205, 38);
            this.txtStandActive.MaxLength = 6;
            this.txtStandActive.Name = "txtStandActive";
            this.txtStandActive.Size = new System.Drawing.Size(64, 20);
            this.txtStandActive.TabIndex = 19;
            this.txtStandActive.Text = "240000";
            this.txtStandActive.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtStandActive_KeyPress);
            // 
            // txtStandCurrent
            // 
            this.txtStandCurrent.Location = new System.Drawing.Point(105, 38);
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
            this.label9.Location = new System.Drawing.Point(272, 22);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(79, 13);
            this.label9.TabIndex = 17;
            this.label9.Text = "* P-Reactive";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(205, 22);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(64, 13);
            this.label12.TabIndex = 16;
            this.label12.Text = "* P-Active";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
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
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(585, 296);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(148, 37);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.dataGridView1);
            this.groupBox3.Enabled = false;
            this.groupBox3.Location = new System.Drawing.Point(5, 84);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(570, 378);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Meter Coefficients";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colParameters,
            this.ColVoltage,
            this.ColCurrent,
            this.ColActivePower});
            this.dataGridView1.Location = new System.Drawing.Point(7, 19);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(557, 350);
            this.dataGridView1.TabIndex = 31;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rd_NuetralCalibration);
            this.groupBox2.Controls.Add(this.rd_Reset);
            this.groupBox2.Controls.Add(this.rd_ReactiveCalibration);
            this.groupBox2.Controls.Add(this.rd_ActiveCalibration);
            this.groupBox2.Location = new System.Drawing.Point(581, 88);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(161, 116);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Calibration options";
            // 
            // rd_NuetralCalibration
            // 
            this.rd_NuetralCalibration.AutoSize = true;
            this.rd_NuetralCalibration.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_NuetralCalibration.ForeColor = System.Drawing.Color.Maroon;
            this.rd_NuetralCalibration.Location = new System.Drawing.Point(18, 91);
            this.rd_NuetralCalibration.Name = "rd_NuetralCalibration";
            this.rd_NuetralCalibration.Size = new System.Drawing.Size(66, 17);
            this.rd_NuetralCalibration.TabIndex = 8;
            this.rd_NuetralCalibration.TabStop = true;
            this.rd_NuetralCalibration.Text = "Neutral";
            this.rd_NuetralCalibration.UseVisualStyleBackColor = true;
            // 
            // rd_Reset
            // 
            this.rd_Reset.AutoSize = true;
            this.rd_Reset.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_Reset.ForeColor = System.Drawing.Color.Maroon;
            this.rd_Reset.Location = new System.Drawing.Point(18, 22);
            this.rd_Reset.Name = "rd_Reset";
            this.rd_Reset.Size = new System.Drawing.Size(122, 17);
            this.rd_Reset.TabIndex = 7;
            this.rd_Reset.TabStop = true;
            this.rd_Reset.Text = "Reset Calibration";
            this.rd_Reset.UseVisualStyleBackColor = true;
            this.rd_Reset.CheckedChanged += new System.EventHandler(this.rd_Reset_CheckedChanged);
            // 
            // rd_ReactiveCalibration
            // 
            this.rd_ReactiveCalibration.AutoSize = true;
            this.rd_ReactiveCalibration.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rd_ReactiveCalibration.ForeColor = System.Drawing.Color.Maroon;
            this.rd_ReactiveCalibration.Location = new System.Drawing.Point(18, 68);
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
            this.rd_ActiveCalibration.Location = new System.Drawing.Point(18, 45);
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
            this.btnCalibrate.Location = new System.Drawing.Point(585, 210);
            this.btnCalibrate.Name = "btnCalibrate";
            this.btnCalibrate.Size = new System.Drawing.Size(148, 37);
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
            this.label18.Location = new System.Drawing.Point(9, 473);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(514, 15);
            this.label18.TabIndex = 24;
            this.label18.Text = "* Power Value Length Should be 6 Digit , Voltage and Current Value Length Should " +
                "be 5 Digit.";
            // 
            // colParameters
            // 
            this.colParameters.HeaderText = "Code - Parameters";
            this.colParameters.Name = "colParameters";
            this.colParameters.Width = 200;
            // 
            // ColVoltage
            // 
            this.ColVoltage.HeaderText = "R-Phase";
            this.ColVoltage.Name = "ColVoltage";
            // 
            // ColCurrent
            // 
            this.ColCurrent.HeaderText = "Y-Phase";
            this.ColCurrent.Name = "ColCurrent";
            // 
            // ColActivePower
            // 
            this.ColActivePower.HeaderText = "B-Phase";
            this.ColActivePower.Name = "ColActivePower";
            // 
            // FrmMeterCalibration_SapphireS2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(763, 497);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.grpCal);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmMeterCalibration_SapphireS2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Meter Calibration : SapphireS2";
            this.Load += new System.EventHandler(this.FrmMeterCalibration_SapphireS2_Load);
            this.grpCal.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpCal;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rd_ReactiveCalibration;
        private System.Windows.Forms.RadioButton rd_ActiveCalibration;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnCalibrate;
        private System.Windows.Forms.GroupBox groupBox3;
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
        private System.Windows.Forms.RadioButton rd_NuetralCalibration;
        private System.Windows.Forms.TextBox txtStandneutal;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox txtSampleCounts;
        private System.Windows.Forms.TextBox txtStdTemprature;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParameters;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColVoltage;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColCurrent;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColActivePower;
    }
        
}
 