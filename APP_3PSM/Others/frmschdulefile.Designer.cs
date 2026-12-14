namespace App_3Phase
{
    partial class frmschdulefile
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
            this.gpprogramming = new System.Windows.Forms.GroupBox();
            this.btndelete = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.btngenerate = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkselectall = new System.Windows.Forms.CheckBox();
            this.chktou = new System.Windows.Forms.CheckBox();
            this.chkmdreset = new System.Windows.Forms.CheckBox();
            this.chkbilldate = new System.Windows.Forms.CheckBox();
            this.chktamperthreshold = new System.Windows.Forms.CheckBox();
            this.chkdemandip = new System.Windows.Forms.CheckBox();
            this.chkrtc = new System.Windows.Forms.CheckBox();
            this.btnPushMove = new System.Windows.Forms.Button();
            this.btnPushRemove = new System.Windows.Forms.Button();
            this.btnPushRemoveAll = new System.Windows.Forms.Button();
            this.btnPushMoveAll = new System.Windows.Forms.Button();
            this.lst_selected = new System.Windows.Forms.ListBox();
            this.lst_all = new System.Windows.Forms.ListBox();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.Grp_Parameters = new System.Windows.Forms.GroupBox();
            this.btnclose = new System.Windows.Forms.Button();
            this.btnsavemeterid = new System.Windows.Forms.Button();
            this.lstMeterID = new System.Windows.Forms.ListBox();
            this.btnidgenerate = new System.Windows.Forms.Button();
            this.cmb_MeterIdDigit = new System.Windows.Forms.ComboBox();
            this.txtPrefix = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtStartFrom = new System.Windows.Forms.TextBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.chklscapper = new System.Windows.Forms.CheckBox();
            this.gpprogramming.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.Grp_Parameters.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // gpprogramming
            // 
            this.gpprogramming.Controls.Add(this.btndelete);
            this.gpprogramming.Controls.Add(this.label6);
            this.gpprogramming.Controls.Add(this.label5);
            this.gpprogramming.Controls.Add(this.button2);
            this.gpprogramming.Controls.Add(this.btngenerate);
            this.gpprogramming.Controls.Add(this.groupBox2);
            this.gpprogramming.Controls.Add(this.btnPushMove);
            this.gpprogramming.Controls.Add(this.btnPushRemove);
            this.gpprogramming.Controls.Add(this.btnPushRemoveAll);
            this.gpprogramming.Controls.Add(this.btnPushMoveAll);
            this.gpprogramming.Controls.Add(this.lst_selected);
            this.gpprogramming.Controls.Add(this.lst_all);
            this.gpprogramming.Location = new System.Drawing.Point(6, 17);
            this.gpprogramming.Name = "gpprogramming";
            this.gpprogramming.Size = new System.Drawing.Size(514, 335);
            this.gpprogramming.TabIndex = 0;
            this.gpprogramming.TabStop = false;
            this.gpprogramming.Text = "Programming";
            // 
            // btndelete
            // 
            this.btndelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndelete.Location = new System.Drawing.Point(234, 180);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(50, 28);
            this.btndelete.TabIndex = 53;
            this.btndelete.Text = "Delete";
            this.btndelete.UseVisualStyleBackColor = true;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(291, 29);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(110, 13);
            this.label6.TabIndex = 52;
            this.label6.Text = "Selected Meter ID";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(20, 26);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(112, 13);
            this.label5.TabIndex = 51;
            this.label5.Text = "Available Meter ID";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(424, 287);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 35);
            this.button2.TabIndex = 50;
            this.button2.Text = "&Close";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // btngenerate
            // 
            this.btngenerate.Location = new System.Drawing.Point(424, 230);
            this.btngenerate.Name = "btngenerate";
            this.btngenerate.Size = new System.Drawing.Size(75, 35);
            this.btngenerate.TabIndex = 6;
            this.btngenerate.Text = "&Generate";
            this.btngenerate.UseVisualStyleBackColor = true;
            this.btngenerate.Click += new System.EventHandler(this.btngenerate_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chklscapper);
            this.groupBox2.Controls.Add(this.chkselectall);
            this.groupBox2.Controls.Add(this.chktou);
            this.groupBox2.Controls.Add(this.chkmdreset);
            this.groupBox2.Controls.Add(this.chkbilldate);
            this.groupBox2.Controls.Add(this.chktamperthreshold);
            this.groupBox2.Controls.Add(this.chkdemandip);
            this.groupBox2.Controls.Add(this.chkrtc);
            this.groupBox2.Location = new System.Drawing.Point(21, 218);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(374, 104);
            this.groupBox2.TabIndex = 49;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Programming Parameters";
            // 
            // chkselectall
            // 
            this.chkselectall.AutoSize = true;
            this.chkselectall.Location = new System.Drawing.Point(147, 78);
            this.chkselectall.Name = "chkselectall";
            this.chkselectall.Size = new System.Drawing.Size(70, 17);
            this.chkselectall.TabIndex = 6;
            this.chkselectall.Text = "Select All";
            this.chkselectall.UseVisualStyleBackColor = true;
            this.chkselectall.CheckedChanged += new System.EventHandler(this.chkselectall_CheckedChanged);
            // 
            // chktou
            // 
            this.chktou.AutoSize = true;
            this.chktou.Location = new System.Drawing.Point(299, 57);
            this.chktou.Name = "chktou";
            this.chktou.Size = new System.Drawing.Size(52, 17);
            this.chktou.TabIndex = 5;
            this.chktou.Text = "TOU ";
            this.chktou.UseVisualStyleBackColor = true;
            // 
            // chkmdreset
            // 
            this.chkmdreset.AutoSize = true;
            this.chkmdreset.Location = new System.Drawing.Point(299, 30);
            this.chkmdreset.Name = "chkmdreset";
            this.chkmdreset.Size = new System.Drawing.Size(74, 17);
            this.chkmdreset.TabIndex = 4;
            this.chkmdreset.Text = "MD Reset";
            this.chkmdreset.UseVisualStyleBackColor = true;
            // 
            // chkbilldate
            // 
            this.chkbilldate.AutoSize = true;
            this.chkbilldate.Location = new System.Drawing.Point(147, 53);
            this.chkbilldate.Name = "chkbilldate";
            this.chkbilldate.Size = new System.Drawing.Size(100, 17);
            this.chkbilldate.TabIndex = 3;
            this.chkbilldate.Text = "Bill Date && Time";
            this.chkbilldate.UseVisualStyleBackColor = true;
            // 
            // chktamperthreshold
            // 
            this.chktamperthreshold.AutoSize = true;
            this.chktamperthreshold.Location = new System.Drawing.Point(147, 30);
            this.chktamperthreshold.Name = "chktamperthreshold";
            this.chktamperthreshold.Size = new System.Drawing.Size(112, 17);
            this.chktamperthreshold.TabIndex = 2;
            this.chktamperthreshold.Text = "Tamper Threshold";
            this.chktamperthreshold.UseVisualStyleBackColor = true;
            // 
            // chkdemandip
            // 
            this.chkdemandip.AutoSize = true;
            this.chkdemandip.Location = new System.Drawing.Point(23, 57);
            this.chkdemandip.Name = "chkdemandip";
            this.chkdemandip.Size = new System.Drawing.Size(79, 17);
            this.chkdemandip.TabIndex = 1;
            this.chkdemandip.Text = "Demand IP";
            this.chkdemandip.UseVisualStyleBackColor = true;
            // 
            // chkrtc
            // 
            this.chkrtc.AutoSize = true;
            this.chkrtc.Location = new System.Drawing.Point(23, 30);
            this.chkrtc.Name = "chkrtc";
            this.chkrtc.Size = new System.Drawing.Size(48, 17);
            this.chkrtc.TabIndex = 0;
            this.chkrtc.Text = "RTC";
            this.chkrtc.UseVisualStyleBackColor = true;
            // 
            // btnPushMove
            // 
            this.btnPushMove.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPushMove.Location = new System.Drawing.Point(235, 51);
            this.btnPushMove.Name = "btnPushMove";
            this.btnPushMove.Size = new System.Drawing.Size(50, 28);
            this.btnPushMove.TabIndex = 46;
            this.btnPushMove.Text = ">";
            this.btnPushMove.UseVisualStyleBackColor = true;
            this.btnPushMove.Click += new System.EventHandler(this.btnPushMove_Click);
            // 
            // btnPushRemove
            // 
            this.btnPushRemove.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPushRemove.Location = new System.Drawing.Point(235, 115);
            this.btnPushRemove.Name = "btnPushRemove";
            this.btnPushRemove.Size = new System.Drawing.Size(50, 28);
            this.btnPushRemove.TabIndex = 47;
            this.btnPushRemove.Text = "<";
            this.btnPushRemove.UseVisualStyleBackColor = true;
            this.btnPushRemove.Click += new System.EventHandler(this.btnPushRemove_Click);
            // 
            // btnPushRemoveAll
            // 
            this.btnPushRemoveAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPushRemoveAll.Location = new System.Drawing.Point(234, 147);
            this.btnPushRemoveAll.Name = "btnPushRemoveAll";
            this.btnPushRemoveAll.Size = new System.Drawing.Size(50, 28);
            this.btnPushRemoveAll.TabIndex = 48;
            this.btnPushRemoveAll.Text = "<<";
            this.btnPushRemoveAll.UseVisualStyleBackColor = true;
            this.btnPushRemoveAll.Click += new System.EventHandler(this.btnPushRemoveAll_Click);
            // 
            // btnPushMoveAll
            // 
            this.btnPushMoveAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPushMoveAll.Location = new System.Drawing.Point(235, 82);
            this.btnPushMoveAll.Name = "btnPushMoveAll";
            this.btnPushMoveAll.Size = new System.Drawing.Size(50, 28);
            this.btnPushMoveAll.TabIndex = 45;
            this.btnPushMoveAll.Text = ">>";
            this.btnPushMoveAll.UseVisualStyleBackColor = true;
            this.btnPushMoveAll.Click += new System.EventHandler(this.btnPushMoveAll_Click);
            // 
            // lst_selected
            // 
            this.lst_selected.FormattingEnabled = true;
            this.lst_selected.Location = new System.Drawing.Point(292, 47);
            this.lst_selected.Name = "lst_selected";
            this.lst_selected.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lst_selected.Size = new System.Drawing.Size(203, 160);
            this.lst_selected.TabIndex = 44;
            // 
            // lst_all
            // 
            this.lst_all.FormattingEnabled = true;
            this.lst_all.Location = new System.Drawing.Point(21, 45);
            this.lst_all.Name = "lst_all";
            this.lst_all.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lst_all.Size = new System.Drawing.Size(207, 160);
            this.lst_all.TabIndex = 43;
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // Grp_Parameters
            // 
            this.Grp_Parameters.Controls.Add(this.btnclose);
            this.Grp_Parameters.Controls.Add(this.btnsavemeterid);
            this.Grp_Parameters.Controls.Add(this.lstMeterID);
            this.Grp_Parameters.Controls.Add(this.btnidgenerate);
            this.Grp_Parameters.Controls.Add(this.cmb_MeterIdDigit);
            this.Grp_Parameters.Controls.Add(this.txtPrefix);
            this.Grp_Parameters.Controls.Add(this.label4);
            this.Grp_Parameters.Controls.Add(this.label1);
            this.Grp_Parameters.Controls.Add(this.txtTo);
            this.Grp_Parameters.Controls.Add(this.label2);
            this.Grp_Parameters.Controls.Add(this.label3);
            this.Grp_Parameters.Controls.Add(this.txtStartFrom);
            this.Grp_Parameters.Location = new System.Drawing.Point(6, 6);
            this.Grp_Parameters.Name = "Grp_Parameters";
            this.Grp_Parameters.Size = new System.Drawing.Size(325, 387);
            this.Grp_Parameters.TabIndex = 1;
            this.Grp_Parameters.TabStop = false;
            this.Grp_Parameters.Text = "MeterID Generation";
            // 
            // btnclose
            // 
            this.btnclose.Location = new System.Drawing.Point(215, 356);
            this.btnclose.Name = "btnclose";
            this.btnclose.Size = new System.Drawing.Size(75, 23);
            this.btnclose.TabIndex = 24;
            this.btnclose.Text = "Close";
            this.btnclose.UseVisualStyleBackColor = true;
            this.btnclose.Click += new System.EventHandler(this.btnclose_Click);
            // 
            // btnsavemeterid
            // 
            this.btnsavemeterid.Location = new System.Drawing.Point(123, 356);
            this.btnsavemeterid.Name = "btnsavemeterid";
            this.btnsavemeterid.Size = new System.Drawing.Size(75, 23);
            this.btnsavemeterid.TabIndex = 23;
            this.btnsavemeterid.Text = "Save";
            this.btnsavemeterid.UseVisualStyleBackColor = true;
            this.btnsavemeterid.Click += new System.EventHandler(this.btnsavemeterid_Click);
            // 
            // lstMeterID
            // 
            this.lstMeterID.FormattingEnabled = true;
            this.lstMeterID.Location = new System.Drawing.Point(32, 148);
            this.lstMeterID.Name = "lstMeterID";
            this.lstMeterID.Size = new System.Drawing.Size(258, 186);
            this.lstMeterID.TabIndex = 22;
            // 
            // btnidgenerate
            // 
            this.btnidgenerate.Location = new System.Drawing.Point(33, 356);
            this.btnidgenerate.Name = "btnidgenerate";
            this.btnidgenerate.Size = new System.Drawing.Size(75, 23);
            this.btnidgenerate.TabIndex = 21;
            this.btnidgenerate.Text = "Generate";
            this.btnidgenerate.UseVisualStyleBackColor = true;
            this.btnidgenerate.Click += new System.EventHandler(this.btnidgenerate_Click);
            // 
            // cmb_MeterIdDigit
            // 
            this.cmb_MeterIdDigit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_MeterIdDigit.FormattingEnabled = true;
            this.cmb_MeterIdDigit.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16"});
            this.cmb_MeterIdDigit.Location = new System.Drawing.Point(143, 20);
            this.cmb_MeterIdDigit.Name = "cmb_MeterIdDigit";
            this.cmb_MeterIdDigit.Size = new System.Drawing.Size(55, 21);
            this.cmb_MeterIdDigit.TabIndex = 20;
            // 
            // txtPrefix
            // 
            this.txtPrefix.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPrefix.Location = new System.Drawing.Point(140, 108);
            this.txtPrefix.MaxLength = 4;
            this.txtPrefix.Name = "txtPrefix";
            this.txtPrefix.Size = new System.Drawing.Size(83, 20);
            this.txtPrefix.TabIndex = 13;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(29, 24);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(108, 13);
            this.label4.TabIndex = 19;
            this.label4.Text = "Meter ID Digit Length";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(31, 111);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 13);
            this.label1.TabIndex = 14;
            this.label1.Text = "Meter ID Prefix";
            // 
            // txtTo
            // 
            this.txtTo.Location = new System.Drawing.Point(142, 79);
            this.txtTo.MaxLength = 16;
            this.txtTo.Name = "txtTo";
            this.txtTo.Size = new System.Drawing.Size(82, 20);
            this.txtTo.TabIndex = 16;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(29, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 13);
            this.label2.TabIndex = 17;
            this.label2.Text = "Meter ID Start Range";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(31, 82);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(105, 13);
            this.label3.TabIndex = 18;
            this.label3.Text = "Meter ID End Range";
            // 
            // txtStartFrom
            // 
            this.txtStartFrom.Location = new System.Drawing.Point(142, 51);
            this.txtStartFrom.MaxLength = 16;
            this.txtStartFrom.Name = "txtStartFrom";
            this.txtStartFrom.Size = new System.Drawing.Size(82, 20);
            this.txtStartFrom.TabIndex = 15;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(8, 8);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(643, 425);
            this.tabControl1.TabIndex = 2;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.gpprogramming);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(635, 399);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Programming";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.Grp_Parameters);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(635, 399);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Meter ID Generation";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // chklscapper
            // 
            this.chklscapper.AutoSize = true;
            this.chklscapper.Location = new System.Drawing.Point(23, 80);
            this.chklscapper.Name = "chklscapper";
            this.chklscapper.Size = new System.Drawing.Size(112, 17);
            this.chklscapper.TabIndex = 7;
            this.chklscapper.Text = "LS Capture Period";
            this.chklscapper.UseVisualStyleBackColor = true;
            // 
            // frmschdulefile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(657, 447);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmschdulefile";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Schedule File";
            this.Load += new System.EventHandler(this.frmschdulefile_Load);
            this.gpprogramming.ResumeLayout(false);
            this.gpprogramming.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.Grp_Parameters.ResumeLayout(false);
            this.Grp_Parameters.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gpprogramming;
        private System.Windows.Forms.Button btnPushMove;
        private System.Windows.Forms.Button btnPushRemove;
        private System.Windows.Forms.Button btnPushRemoveAll;
        private System.Windows.Forms.Button btnPushMoveAll;
        private System.Windows.Forms.ListBox lst_selected;
        private System.Windows.Forms.ListBox lst_all;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox chkrtc;
        private System.Windows.Forms.CheckBox chkdemandip;
        private System.Windows.Forms.CheckBox chkbilldate;
        private System.Windows.Forms.CheckBox chktamperthreshold;
        private System.Windows.Forms.CheckBox chktou;
        private System.Windows.Forms.CheckBox chkmdreset;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btngenerate;
        private System.Windows.Forms.CheckBox chkselectall;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.GroupBox Grp_Parameters;
        private System.Windows.Forms.TextBox txtPrefix;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtStartFrom;
        private System.Windows.Forms.ComboBox cmb_MeterIdDigit;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTo;
        private System.Windows.Forms.Button btnidgenerate;
        private System.Windows.Forms.ListBox lstMeterID;
        private System.Windows.Forms.Button btnsavemeterid;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnclose;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.CheckBox chklscapper;
    }
}