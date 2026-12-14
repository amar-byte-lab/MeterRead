namespace APP_1PhaseNonDLMS
{
    partial class frmAccuracyCheck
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
            this.grp_collection = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cmb_Duration = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.FR_KVAh = new System.Windows.Forms.TextBox();
            this.FR_kVArh = new System.Windows.Forms.TextBox();
            this.FR_kWh = new System.Windows.Forms.TextBox();
            this.IR_kVAh = new System.Windows.Forms.TextBox();
            this.IR_kVArh = new System.Windows.Forms.TextBox();
            this.IR_kWh = new System.Windows.Forms.TextBox();
            this.txt_ApparentE = new System.Windows.Forms.TextBox();
            this.txt_ReactiveE = new System.Windows.Forms.TextBox();
            this.lbl_Duration = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_ActiveE = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_Cancel = new System.Windows.Forms.Button();
            this.btn_Start = new System.Windows.Forms.Button();
            this.timerCount = new System.Windows.Forms.Timer(this.components);
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.stslblmsg = new System.Windows.Forms.ToolStripStatusLabel();
            this.grp_collection.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grp_collection
            // 
            this.grp_collection.Controls.Add(this.label7);
            this.grp_collection.Controls.Add(this.cmb_Duration);
            this.grp_collection.Controls.Add(this.label6);
            this.grp_collection.Controls.Add(this.label5);
            this.grp_collection.Controls.Add(this.label4);
            this.grp_collection.Controls.Add(this.FR_KVAh);
            this.grp_collection.Controls.Add(this.FR_kVArh);
            this.grp_collection.Controls.Add(this.FR_kWh);
            this.grp_collection.Controls.Add(this.IR_kVAh);
            this.grp_collection.Controls.Add(this.IR_kVArh);
            this.grp_collection.Controls.Add(this.IR_kWh);
            this.grp_collection.Controls.Add(this.txt_ApparentE);
            this.grp_collection.Controls.Add(this.txt_ReactiveE);
            this.grp_collection.Controls.Add(this.lbl_Duration);
            this.grp_collection.Controls.Add(this.label3);
            this.grp_collection.Controls.Add(this.txt_ActiveE);
            this.grp_collection.Controls.Add(this.label2);
            this.grp_collection.Controls.Add(this.label1);
            this.grp_collection.Location = new System.Drawing.Point(12, 12);
            this.grp_collection.Name = "grp_collection";
            this.grp_collection.Size = new System.Drawing.Size(455, 197);
            this.grp_collection.TabIndex = 47;
            this.grp_collection.TabStop = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(35, 123);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(140, 13);
            this.label7.TabIndex = 30;
            this.label7.Text = "Test Duration (Minutes)";
            // 
            // cmb_Duration
            // 
            this.cmb_Duration.FormattingEnabled = true;
            this.cmb_Duration.Location = new System.Drawing.Point(181, 120);
            this.cmb_Duration.Name = "cmb_Duration";
            this.cmb_Duration.Size = new System.Drawing.Size(51, 21);
            this.cmb_Duration.TabIndex = 29;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(349, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(37, 13);
            this.label6.TabIndex = 28;
            this.label6.Text = "Delta";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(227, 16);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(85, 13);
            this.label5.TabIndex = 27;
            this.label5.Text = "Final Reading";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(104, 16);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 13);
            this.label4.TabIndex = 26;
            this.label4.Text = "Initial Reading";
            // 
            // FR_KVAh
            // 
            this.FR_KVAh.Location = new System.Drawing.Point(212, 64);
            this.FR_KVAh.Name = "FR_KVAh";
            this.FR_KVAh.ReadOnly = true;
            this.FR_KVAh.Size = new System.Drawing.Size(110, 20);
            this.FR_KVAh.TabIndex = 25;
            // 
            // FR_kVArh
            // 
            this.FR_kVArh.Location = new System.Drawing.Point(212, 89);
            this.FR_kVArh.Name = "FR_kVArh";
            this.FR_kVArh.ReadOnly = true;
            this.FR_kVArh.Size = new System.Drawing.Size(110, 20);
            this.FR_kVArh.TabIndex = 24;
            // 
            // FR_kWh
            // 
            this.FR_kWh.Location = new System.Drawing.Point(212, 37);
            this.FR_kWh.Name = "FR_kWh";
            this.FR_kWh.ReadOnly = true;
            this.FR_kWh.Size = new System.Drawing.Size(110, 20);
            this.FR_kWh.TabIndex = 23;
            // 
            // IR_kVAh
            // 
            this.IR_kVAh.Location = new System.Drawing.Point(96, 64);
            this.IR_kVAh.Name = "IR_kVAh";
            this.IR_kVAh.ReadOnly = true;
            this.IR_kVAh.Size = new System.Drawing.Size(110, 20);
            this.IR_kVAh.TabIndex = 22;
            // 
            // IR_kVArh
            // 
            this.IR_kVArh.Location = new System.Drawing.Point(96, 89);
            this.IR_kVArh.Name = "IR_kVArh";
            this.IR_kVArh.ReadOnly = true;
            this.IR_kVArh.Size = new System.Drawing.Size(110, 20);
            this.IR_kVArh.TabIndex = 21;
            // 
            // IR_kWh
            // 
            this.IR_kWh.Location = new System.Drawing.Point(96, 37);
            this.IR_kWh.Name = "IR_kWh";
            this.IR_kWh.ReadOnly = true;
            this.IR_kWh.Size = new System.Drawing.Size(110, 20);
            this.IR_kWh.TabIndex = 20;
            // 
            // txt_ApparentE
            // 
            this.txt_ApparentE.Location = new System.Drawing.Point(328, 64);
            this.txt_ApparentE.Name = "txt_ApparentE";
            this.txt_ApparentE.ReadOnly = true;
            this.txt_ApparentE.Size = new System.Drawing.Size(110, 20);
            this.txt_ApparentE.TabIndex = 19;
            // 
            // txt_ReactiveE
            // 
            this.txt_ReactiveE.Location = new System.Drawing.Point(328, 89);
            this.txt_ReactiveE.Name = "txt_ReactiveE";
            this.txt_ReactiveE.ReadOnly = true;
            this.txt_ReactiveE.Size = new System.Drawing.Size(110, 20);
            this.txt_ReactiveE.TabIndex = 18;
            // 
            // lbl_Duration
            // 
            this.lbl_Duration.AutoSize = true;
            this.lbl_Duration.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Duration.ForeColor = System.Drawing.Color.Green;
            this.lbl_Duration.Location = new System.Drawing.Point(114, 159);
            this.lbl_Duration.Name = "lbl_Duration";
            this.lbl_Duration.Size = new System.Drawing.Size(282, 24);
            this.lbl_Duration.TabIndex = 9;
            this.lbl_Duration.Text = "Duration (hh:mm:ss) 00:00:00";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(35, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "kVArh";
            // 
            // txt_ActiveE
            // 
            this.txt_ActiveE.Location = new System.Drawing.Point(328, 37);
            this.txt_ActiveE.Name = "txt_ActiveE";
            this.txt_ActiveE.ReadOnly = true;
            this.txt_ActiveE.Size = new System.Drawing.Size(110, 20);
            this.txt_ActiveE.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(35, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "kVAh";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(35, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(30, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "kwh";
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.Location = new System.Drawing.Point(391, 215);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(75, 34);
            this.btn_Cancel.TabIndex = 46;
            this.btn_Cancel.Text = "Cancel";
            this.btn_Cancel.UseVisualStyleBackColor = true;
            this.btn_Cancel.Click += new System.EventHandler(this.btn_Cancel_Click);
            // 
            // btn_Start
            // 
            this.btn_Start.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Start.Location = new System.Drawing.Point(310, 215);
            this.btn_Start.Name = "btn_Start";
            this.btn_Start.Size = new System.Drawing.Size(75, 34);
            this.btn_Start.TabIndex = 45;
            this.btn_Start.Text = "Start";
            this.btn_Start.UseVisualStyleBackColor = true;
            this.btn_Start.Click += new System.EventHandler(this.btn_Start_Click);
            // 
            // timerCount
            // 
            this.timerCount.Tick += new System.EventHandler(this.timerCount_Tick);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stslblmsg});
            this.statusStrip1.Location = new System.Drawing.Point(0, 254);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(471, 22);
            this.statusStrip1.TabIndex = 48;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // stslblmsg
            // 
            this.stslblmsg.BackColor = System.Drawing.SystemColors.Control;
            this.stslblmsg.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.stslblmsg.ForeColor = System.Drawing.Color.Green;
            this.stslblmsg.Name = "stslblmsg";
            this.stslblmsg.Size = new System.Drawing.Size(130, 17);
            this.stslblmsg.Text = "toolStripStatusLabel1";
            // 
            // frmStartStopMode
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(471, 276);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.grp_collection);
            this.Controls.Add(this.btn_Cancel);
            this.Controls.Add(this.btn_Start);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmStartStopMode";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Accuracy Check";
            this.Load += new System.EventHandler(this.frmStartStopMode_Load);
            this.grp_collection.ResumeLayout(false);
            this.grp_collection.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grp_collection;
        private System.Windows.Forms.Label lbl_Duration;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_ActiveE;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_Cancel;
        private System.Windows.Forms.Button btn_Start;
        private System.Windows.Forms.TextBox txt_ApparentE;
        private System.Windows.Forms.TextBox txt_ReactiveE;
        private System.Windows.Forms.Timer timerCount;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel stslblmsg;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmb_Duration;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox FR_KVAh;
        private System.Windows.Forms.TextBox FR_kVArh;
        private System.Windows.Forms.TextBox FR_kWh;
        private System.Windows.Forms.TextBox IR_kVAh;
        private System.Windows.Forms.TextBox IR_kVArh;
        private System.Windows.Forms.TextBox IR_kWh;
    }
}