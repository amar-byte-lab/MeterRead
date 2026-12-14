namespace App_1Phase.FormActions
{
    partial class frmimagetransfer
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnblocktxstatus = new System.Windows.Forms.Button();
            this.btnimgactivate = new System.Windows.Forms.Button();
            this.btnimgverification = new System.Windows.Forms.Button();
            this.btnimgactivation = new System.Windows.Forms.Button();
            this.txtcrc = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtpktsize = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtimageidentifier = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbstatus = new System.Windows.Forms.Label();
            this.btnimageactivationstatus = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.openImageFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.btnimageblocksize = new System.Windows.Forms.Button();
            this.lbimageblocksize = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.btnbrowse = new System.Windows.Forms.Button();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.gpimgcontrol12 = new System.Windows.Forms.GroupBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnimgcorrection = new System.Windows.Forms.Button();
            this.monitortimer = new System.Windows.Forms.Timer(this.components);
            this.lboptional = new System.Windows.Forms.Label();
            this.gpoptional = new System.Windows.Forms.GroupBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.lbfilesize = new System.Windows.Forms.TextBox();
            this.timerimagetrasfer = new System.Windows.Forms.Timer(this.components);
            this.gpimgcontrol = new System.Windows.Forms.GroupBox();
            this.rdInitiateTransfer = new System.Windows.Forms.RadioButton();
            this.btnexecute = new System.Windows.Forms.Button();
            this.rdgettxblockstatus = new System.Windows.Forms.RadioButton();
            this.rdactivateimage = new System.Windows.Forms.RadioButton();
            this.rdgetimgtoactivateinfo = new System.Windows.Forms.RadioButton();
            this.rdverifyimage = new System.Windows.Forms.RadioButton();
            this.rdimgfirstnottxblockno = new System.Windows.Forms.RadioButton();
            this.rdgetimgtxstatus = new System.Windows.Forms.RadioButton();
            this.rdstartfmselected = new System.Windows.Forms.RadioButton();
            this.rdstarttrasfer = new System.Windows.Forms.RadioButton();
            this.btnStoptn = new System.Windows.Forms.Button();
            this.btnexport = new System.Windows.Forms.Button();
            this.btnWoExport = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.gpimgcontrol12.SuspendLayout();
            this.gpoptional.SuspendLayout();
            this.gpimgcontrol.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnblocktxstatus
            // 
            this.btnblocktxstatus.Location = new System.Drawing.Point(6, 99);
            this.btnblocktxstatus.Name = "btnblocktxstatus";
            this.btnblocktxstatus.Size = new System.Drawing.Size(117, 38);
            this.btnblocktxstatus.TabIndex = 43;
            this.btnblocktxstatus.Text = "Get Transfered Block Status";
            this.btnblocktxstatus.UseVisualStyleBackColor = true;
            this.btnblocktxstatus.Click += new System.EventHandler(this.btnblocktxstatus_Click);
            // 
            // btnimgactivate
            // 
            this.btnimgactivate.Location = new System.Drawing.Point(6, 219);
            this.btnimgactivate.Name = "btnimgactivate";
            this.btnimgactivate.Size = new System.Drawing.Size(117, 38);
            this.btnimgactivate.TabIndex = 42;
            this.btnimgactivate.Text = "Activate Image";
            this.btnimgactivate.UseVisualStyleBackColor = true;
            this.btnimgactivate.Click += new System.EventHandler(this.btnimgactivate_Click);
            // 
            // btnimgverification
            // 
            this.btnimgverification.Location = new System.Drawing.Point(6, 139);
            this.btnimgverification.Name = "btnimgverification";
            this.btnimgverification.Size = new System.Drawing.Size(117, 38);
            this.btnimgverification.TabIndex = 41;
            this.btnimgverification.Text = "Verify Image ";
            this.btnimgverification.UseVisualStyleBackColor = true;
            this.btnimgverification.Click += new System.EventHandler(this.btnimgverification_Click);
            // 
            // btnimgactivation
            // 
            this.btnimgactivation.Location = new System.Drawing.Point(6, 179);
            this.btnimgactivation.Name = "btnimgactivation";
            this.btnimgactivation.Size = new System.Drawing.Size(117, 38);
            this.btnimgactivation.TabIndex = 40;
            this.btnimgactivation.Text = "Image To Activate";
            this.btnimgactivation.UseVisualStyleBackColor = true;
            this.btnimgactivation.Click += new System.EventHandler(this.btnimgactivation_Click);
            // 
            // txtcrc
            // 
            this.txtcrc.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtcrc.Location = new System.Drawing.Point(427, 73);
            this.txtcrc.MaxLength = 3;
            this.txtcrc.Name = "txtcrc";
            this.txtcrc.ReadOnly = true;
            this.txtcrc.Size = new System.Drawing.Size(62, 20);
            this.txtcrc.TabIndex = 39;
            this.txtcrc.Text = "FFFFFFFF";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(393, 76);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(32, 13);
            this.label7.TabIndex = 38;
            this.label7.Text = "CRC:";
            // 
            // txtpktsize
            // 
            this.txtpktsize.Enabled = false;
            this.txtpktsize.Location = new System.Drawing.Point(364, 73);
            this.txtpktsize.MaxLength = 3;
            this.txtpktsize.Name = "txtpktsize";
            this.txtpktsize.Size = new System.Drawing.Size(28, 20);
            this.txtpktsize.TabIndex = 37;
            this.txtpktsize.Text = "64";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(304, 76);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 13);
            this.label6.TabIndex = 36;
            this.label6.Text = "Block Size";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.AntiqueWhite;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.NullValue = null;
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(7, 105);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.ShowEditingIcon = false;
            this.dataGridView1.Size = new System.Drawing.Size(977, 402);
            this.dataGridView1.TabIndex = 35;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // txtimageidentifier
            // 
            this.txtimageidentifier.Location = new System.Drawing.Point(87, 73);
            this.txtimageidentifier.MaxLength = 8;
            this.txtimageidentifier.Name = "txtimageidentifier";
            this.txtimageidentifier.Size = new System.Drawing.Size(211, 20);
            this.txtimageidentifier.TabIndex = 34;
            this.txtimageidentifier.Text = "12345678";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 76);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(85, 13);
            this.label5.TabIndex = 33;
            this.label5.Text = "Image Identifier :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 13);
            this.label1.TabIndex = 23;
            this.label1.Text = "Image File :";
            // 
            // lbstatus
            // 
            this.lbstatus.AutoSize = true;
            this.lbstatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbstatus.ForeColor = System.Drawing.Color.Black;
            this.lbstatus.Location = new System.Drawing.Point(2, 3);
            this.lbstatus.Name = "lbstatus";
            this.lbstatus.Size = new System.Drawing.Size(0, 15);
            this.lbstatus.TabIndex = 0;
            // 
            // btnimageactivationstatus
            // 
            this.btnimageactivationstatus.Location = new System.Drawing.Point(6, 59);
            this.btnimageactivationstatus.Name = "btnimageactivationstatus";
            this.btnimageactivationstatus.Size = new System.Drawing.Size(117, 38);
            this.btnimageactivationstatus.TabIndex = 44;
            this.btnimageactivationstatus.Text = "Get Image Tranfered Status";
            this.btnimageactivationstatus.UseVisualStyleBackColor = true;
            this.btnimageactivationstatus.Click += new System.EventHandler(this.btnimageactivationstatus_Click);
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(212)))), ((int)(((byte)(13)))));
            this.panel2.Controls.Add(this.lbstatus);
            this.panel2.Location = new System.Drawing.Point(4, 606);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(981, 21);
            this.panel2.TabIndex = 32;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(268, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(131, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "Image Transfer";
            // 
            // openImageFileDialog
            // 
            this.openImageFileDialog.Filter = "HEX/MOT/TEXT/BIN|*.hex; *.mot; *.txt; *.bin;";
            // 
            // btnimageblocksize
            // 
            this.btnimageblocksize.Location = new System.Drawing.Point(6, 19);
            this.btnimageblocksize.Name = "btnimageblocksize";
            this.btnimageblocksize.Size = new System.Drawing.Size(117, 36);
            this.btnimageblocksize.TabIndex = 31;
            this.btnimageblocksize.Text = "Start Transfer";
            this.btnimageblocksize.UseVisualStyleBackColor = true;
            this.btnimageblocksize.Click += new System.EventHandler(this.btnimageblocksize_Click);
            // 
            // lbimageblocksize
            // 
            this.lbimageblocksize.AutoSize = true;
            this.lbimageblocksize.Location = new System.Drawing.Point(181, 154);
            this.lbimageblocksize.Name = "lbimageblocksize";
            this.lbimageblocksize.Size = new System.Drawing.Size(0, 13);
            this.lbimageblocksize.TabIndex = 30;
            this.lbimageblocksize.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(95, 155);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 13);
            this.label4.TabIndex = 29;
            this.label4.Text = "Image Block : ";
            this.label4.Visible = false;
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(212)))), ((int)(((byte)(13)))));
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(5, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(979, 30);
            this.panel1.TabIndex = 28;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(492, 76);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 13);
            this.label2.TabIndex = 26;
            this.label2.Text = "File Size (Bytes) : ";
            // 
            // btnbrowse
            // 
            this.btnbrowse.Location = new System.Drawing.Point(657, 42);
            this.btnbrowse.Name = "btnbrowse";
            this.btnbrowse.Size = new System.Drawing.Size(104, 27);
            this.btnbrowse.TabIndex = 25;
            this.btnbrowse.Text = "Browse...";
            this.btnbrowse.UseVisualStyleBackColor = true;
            this.btnbrowse.Click += new System.EventHandler(this.btnbrowse_Click);
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(70, 43);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.ReadOnly = true;
            this.richTextBox1.Size = new System.Drawing.Size(581, 24);
            this.richTextBox1.TabIndex = 24;
            this.richTextBox1.Text = "";
            // 
            // gpimgcontrol12
            // 
            this.gpimgcontrol12.Controls.Add(this.btnClose);
            this.gpimgcontrol12.Controls.Add(this.btnimageactivationstatus);
            this.gpimgcontrol12.Controls.Add(this.btnimgactivate);
            this.gpimgcontrol12.Controls.Add(this.btnblocktxstatus);
            this.gpimgcontrol12.Controls.Add(this.btnimgactivation);
            this.gpimgcontrol12.Controls.Add(this.btnimgverification);
            this.gpimgcontrol12.Controls.Add(this.btnimageblocksize);
            this.gpimgcontrol12.Location = new System.Drawing.Point(1082, 533);
            this.gpimgcontrol12.Name = "gpimgcontrol12";
            this.gpimgcontrol12.Size = new System.Drawing.Size(33, 48);
            this.gpimgcontrol12.TabIndex = 45;
            this.gpimgcontrol12.TabStop = false;
            this.gpimgcontrol12.Visible = false;
            this.gpimgcontrol12.Enter += new System.EventHandler(this.gpimgcontrol_Enter);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(6, 259);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(117, 38);
            this.btnClose.TabIndex = 45;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnimgcorrection
            // 
            this.btnimgcorrection.Location = new System.Drawing.Point(7, 10);
            this.btnimgcorrection.Name = "btnimgcorrection";
            this.btnimgcorrection.Size = new System.Drawing.Size(131, 38);
            this.btnimgcorrection.TabIndex = 45;
            this.btnimgcorrection.Text = "Image File Correction";
            this.btnimgcorrection.UseVisualStyleBackColor = true;
            this.btnimgcorrection.Visible = false;
            this.btnimgcorrection.Click += new System.EventHandler(this.btnimgcorrection_Click);
            // 
            // monitortimer
            // 
            this.monitortimer.Tick += new System.EventHandler(this.monitortimer_Tick);
            // 
            // lboptional
            // 
            this.lboptional.Enabled = false;
            this.lboptional.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lboptional.Location = new System.Drawing.Point(1018, 533);
            this.lboptional.Name = "lboptional";
            this.lboptional.Size = new System.Drawing.Size(24, 20);
            this.lboptional.TabIndex = 46;
            this.lboptional.Text = "+";
            this.lboptional.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lboptional.Visible = false;
            this.lboptional.Click += new System.EventHandler(this.lboptional_Click);
            // 
            // gpoptional
            // 
            this.gpoptional.Controls.Add(this.btnimgcorrection);
            this.gpoptional.Controls.Add(this.button2);
            this.gpoptional.Controls.Add(this.button3);
            this.gpoptional.Controls.Add(this.button5);
            this.gpoptional.Controls.Add(this.button6);
            this.gpoptional.Location = new System.Drawing.Point(1048, 374);
            this.gpoptional.Name = "gpoptional";
            this.gpoptional.Size = new System.Drawing.Size(21, 91);
            this.gpoptional.TabIndex = 47;
            this.gpoptional.TabStop = false;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(144, 10);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(97, 38);
            this.button2.TabIndex = 44;
            this.button2.Text = "Read Image To Activation Info";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(144, 49);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(97, 36);
            this.button3.TabIndex = 42;
            this.button3.Text = "Image Activate";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(7, 49);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(131, 36);
            this.button5.TabIndex = 40;
            this.button5.Text = "Write Image To Activate Info";
            this.button5.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(247, 11);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(97, 38);
            this.button6.TabIndex = 41;
            this.button6.Text = "Image Verification";
            this.button6.UseVisualStyleBackColor = true;
            // 
            // lbfilesize
            // 
            this.lbfilesize.Location = new System.Drawing.Point(585, 73);
            this.lbfilesize.MaxLength = 3;
            this.lbfilesize.Name = "lbfilesize";
            this.lbfilesize.Size = new System.Drawing.Size(62, 20);
            this.lbfilesize.TabIndex = 48;
            // 
            // timerimagetrasfer
            // 
            this.timerimagetrasfer.Tick += new System.EventHandler(this.timerimagetrasfer_Tick);
            // 
            // gpimgcontrol
            // 
            this.gpimgcontrol.Controls.Add(this.rdInitiateTransfer);
            this.gpimgcontrol.Controls.Add(this.btnexecute);
            this.gpimgcontrol.Controls.Add(this.rdgettxblockstatus);
            this.gpimgcontrol.Controls.Add(this.rdactivateimage);
            this.gpimgcontrol.Controls.Add(this.rdgetimgtoactivateinfo);
            this.gpimgcontrol.Controls.Add(this.rdverifyimage);
            this.gpimgcontrol.Controls.Add(this.rdimgfirstnottxblockno);
            this.gpimgcontrol.Controls.Add(this.rdgetimgtxstatus);
            this.gpimgcontrol.Controls.Add(this.rdstartfmselected);
            this.gpimgcontrol.Controls.Add(this.rdstarttrasfer);
            this.gpimgcontrol.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpimgcontrol.Location = new System.Drawing.Point(4, 513);
            this.gpimgcontrol.Name = "gpimgcontrol";
            this.gpimgcontrol.Size = new System.Drawing.Size(874, 90);
            this.gpimgcontrol.TabIndex = 49;
            this.gpimgcontrol.TabStop = false;
            // 
            // rdInitiateTransfer
            // 
            this.rdInitiateTransfer.AutoSize = true;
            this.rdInitiateTransfer.Location = new System.Drawing.Point(8, 20);
            this.rdInitiateTransfer.Name = "rdInitiateTransfer";
            this.rdInitiateTransfer.Size = new System.Drawing.Size(109, 19);
            this.rdInitiateTransfer.TabIndex = 27;
            this.rdInitiateTransfer.TabStop = true;
            this.rdInitiateTransfer.Text = "Initiate Transfer";
            this.rdInitiateTransfer.UseVisualStyleBackColor = true;
            // 
            // btnexecute
            // 
            this.btnexecute.Location = new System.Drawing.Point(779, 20);
            this.btnexecute.Name = "btnexecute";
            this.btnexecute.Size = new System.Drawing.Size(89, 53);
            this.btnexecute.TabIndex = 26;
            this.btnexecute.Text = "Execute";
            this.btnexecute.UseVisualStyleBackColor = true;
            this.btnexecute.Click += new System.EventHandler(this.btnexecute_Click);
            // 
            // rdgettxblockstatus
            // 
            this.rdgettxblockstatus.AutoSize = true;
            this.rdgettxblockstatus.Location = new System.Drawing.Point(598, 20);
            this.rdgettxblockstatus.Name = "rdgettxblockstatus";
            this.rdgettxblockstatus.Size = new System.Drawing.Size(180, 19);
            this.rdgettxblockstatus.TabIndex = 7;
            this.rdgettxblockstatus.TabStop = true;
            this.rdgettxblockstatus.Text = "Get Transferred Block Status";
            this.rdgettxblockstatus.UseVisualStyleBackColor = true;
            this.rdgettxblockstatus.Click += new System.EventHandler(this.rdgettxblockstatus_Click);
            // 
            // rdactivateimage
            // 
            this.rdactivateimage.AutoSize = true;
            this.rdactivateimage.Location = new System.Drawing.Point(598, 54);
            this.rdactivateimage.Name = "rdactivateimage";
            this.rdactivateimage.Size = new System.Drawing.Size(104, 19);
            this.rdactivateimage.TabIndex = 6;
            this.rdactivateimage.TabStop = true;
            this.rdactivateimage.Text = "Activate Image";
            this.rdactivateimage.UseVisualStyleBackColor = true;
            this.rdactivateimage.Click += new System.EventHandler(this.rdactivateimage_Click);
            // 
            // rdgetimgtoactivateinfo
            // 
            this.rdgetimgtoactivateinfo.AutoSize = true;
            this.rdgetimgtoactivateinfo.Location = new System.Drawing.Point(414, 54);
            this.rdgetimgtoactivateinfo.Name = "rdgetimgtoactivateinfo";
            this.rdgetimgtoactivateinfo.Size = new System.Drawing.Size(166, 19);
            this.rdgetimgtoactivateinfo.TabIndex = 5;
            this.rdgetimgtoactivateinfo.TabStop = true;
            this.rdgetimgtoactivateinfo.Text = "Get Image To Activate Info";
            this.rdgetimgtoactivateinfo.UseVisualStyleBackColor = true;
            this.rdgetimgtoactivateinfo.Click += new System.EventHandler(this.rdgetimgtoactivateinfo_Click);
            this.rdgetimgtoactivateinfo.CheckedChanged += new System.EventHandler(this.rdgetimgtoactivateinfo_CheckedChanged);
            // 
            // rdverifyimage
            // 
            this.rdverifyimage.AutoSize = true;
            this.rdverifyimage.Location = new System.Drawing.Point(227, 54);
            this.rdverifyimage.Name = "rdverifyimage";
            this.rdverifyimage.Size = new System.Drawing.Size(92, 19);
            this.rdverifyimage.TabIndex = 4;
            this.rdverifyimage.TabStop = true;
            this.rdverifyimage.Text = "Verify Image";
            this.rdverifyimage.UseVisualStyleBackColor = true;
            this.rdverifyimage.Click += new System.EventHandler(this.rdverifyimage_Click);
            // 
            // rdimgfirstnottxblockno
            // 
            this.rdimgfirstnottxblockno.AutoSize = true;
            this.rdimgfirstnottxblockno.Location = new System.Drawing.Point(8, 54);
            this.rdimgfirstnottxblockno.Name = "rdimgfirstnottxblockno";
            this.rdimgfirstnottxblockno.Size = new System.Drawing.Size(176, 19);
            this.rdimgfirstnottxblockno.TabIndex = 3;
            this.rdimgfirstnottxblockno.TabStop = true;
            this.rdimgfirstnottxblockno.Text = "Image First Not Tx Block No";
            this.rdimgfirstnottxblockno.UseVisualStyleBackColor = true;
            this.rdimgfirstnottxblockno.Click += new System.EventHandler(this.rdimgfirstnottxblockno_Click);
            // 
            // rdgetimgtxstatus
            // 
            this.rdgetimgtxstatus.AutoSize = true;
            this.rdgetimgtxstatus.Location = new System.Drawing.Point(414, 20);
            this.rdgetimgtxstatus.Name = "rdgetimgtxstatus";
            this.rdgetimgtxstatus.Size = new System.Drawing.Size(178, 19);
            this.rdgetimgtxstatus.TabIndex = 2;
            this.rdgetimgtxstatus.TabStop = true;
            this.rdgetimgtxstatus.Text = "Get Image Trasferred Status";
            this.rdgetimgtxstatus.UseVisualStyleBackColor = true;
            this.rdgetimgtxstatus.Click += new System.EventHandler(this.rdgetimgtxstatus_Click);
            // 
            // rdstartfmselected
            // 
            this.rdstartfmselected.AutoSize = true;
            this.rdstartfmselected.Enabled = false;
            this.rdstartfmselected.Location = new System.Drawing.Point(227, 20);
            this.rdstartfmselected.Name = "rdstartfmselected";
            this.rdstartfmselected.Size = new System.Drawing.Size(181, 19);
            this.rdstartfmselected.TabIndex = 1;
            this.rdstartfmselected.TabStop = true;
            this.rdstartfmselected.Text = "Start Transfer From Selected";
            this.rdstartfmselected.UseVisualStyleBackColor = true;
            this.rdstartfmselected.Click += new System.EventHandler(this.rdstartfmselected_Click);
            // 
            // rdstarttrasfer
            // 
            this.rdstarttrasfer.AutoSize = true;
            this.rdstarttrasfer.Location = new System.Drawing.Point(123, 20);
            this.rdstarttrasfer.Name = "rdstarttrasfer";
            this.rdstarttrasfer.Size = new System.Drawing.Size(98, 19);
            this.rdstarttrasfer.TabIndex = 0;
            this.rdstarttrasfer.TabStop = true;
            this.rdstarttrasfer.Text = "Start Transfer";
            this.rdstarttrasfer.UseVisualStyleBackColor = true;
            this.rdstarttrasfer.Click += new System.EventHandler(this.rdstarttrasfer_Click);
            this.rdstarttrasfer.CheckedChanged += new System.EventHandler(this.rdstarttrasfer_CheckedChanged);
            // 
            // btnStoptn
            // 
            this.btnStoptn.Location = new System.Drawing.Point(884, 542);
            this.btnStoptn.Name = "btnStoptn";
            this.btnStoptn.Size = new System.Drawing.Size(100, 36);
            this.btnStoptn.TabIndex = 27;
            this.btnStoptn.Text = "Abort";
            this.btnStoptn.UseVisualStyleBackColor = true;
            this.btnStoptn.Click += new System.EventHandler(this.btnStoptn_Click);
            // 
            // btnexport
            // 
            this.btnexport.Location = new System.Drawing.Point(656, 71);
            this.btnexport.Name = "btnexport";
            this.btnexport.Size = new System.Drawing.Size(105, 27);
            this.btnexport.TabIndex = 50;
            this.btnexport.Text = "Export";
            this.btnexport.UseVisualStyleBackColor = true;
            this.btnexport.Click += new System.EventHandler(this.btnexport_Click);
            // 
            // btnWoExport
            // 
            this.btnWoExport.Location = new System.Drawing.Point(767, 71);
            this.btnWoExport.Name = "btnWoExport";
            this.btnWoExport.Size = new System.Drawing.Size(105, 27);
            this.btnWoExport.TabIndex = 51;
            this.btnWoExport.Text = "Export w/o Header";
            this.btnWoExport.UseVisualStyleBackColor = true;
            this.btnWoExport.Click += new System.EventHandler(this.btnWoExport_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(878, 69);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(94, 27);
            this.btnSave.TabIndex = 52;
            this.btnSave.Text = "Save Grid data";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // frmimagetransfer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(989, 638);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnStoptn);
            this.Controls.Add(this.btnWoExport);
            this.Controls.Add(this.btnexport);
            this.Controls.Add(this.gpimgcontrol);
            this.Controls.Add(this.lbfilesize);
            this.Controls.Add(this.gpoptional);
            this.Controls.Add(this.lboptional);
            this.Controls.Add(this.gpimgcontrol12);
            this.Controls.Add(this.txtcrc);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtpktsize);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.txtimageidentifier);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.lbimageblocksize);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnbrowse);
            this.Controls.Add(this.richTextBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmimagetransfer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Image Transfer";
            this.Load += new System.EventHandler(this.frmimagetransfer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.gpimgcontrol12.ResumeLayout(false);
            this.gpoptional.ResumeLayout(false);
            this.gpimgcontrol.ResumeLayout(false);
            this.gpimgcontrol.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnblocktxstatus;
        private System.Windows.Forms.Button btnimgactivate;
        private System.Windows.Forms.Button btnimgverification;
        private System.Windows.Forms.Button btnimgactivation;
        private System.Windows.Forms.TextBox txtcrc;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtpktsize;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtimageidentifier;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbstatus;
        private System.Windows.Forms.Button btnimageactivationstatus;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.OpenFileDialog openImageFileDialog;
        private System.Windows.Forms.Button btnimageblocksize;
        private System.Windows.Forms.Label lbimageblocksize;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnbrowse;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.GroupBox gpimgcontrol12;
        private System.Windows.Forms.Timer monitortimer;
        private System.Windows.Forms.Button btnimgcorrection;
        private System.Windows.Forms.Label lboptional;
        private System.Windows.Forms.GroupBox gpoptional;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.TextBox lbfilesize;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Timer timerimagetrasfer;
        private System.Windows.Forms.GroupBox gpimgcontrol;
        private System.Windows.Forms.RadioButton rdactivateimage;
        private System.Windows.Forms.RadioButton rdgetimgtoactivateinfo;
        private System.Windows.Forms.RadioButton rdverifyimage;
        private System.Windows.Forms.RadioButton rdimgfirstnottxblockno;
        private System.Windows.Forms.RadioButton rdgetimgtxstatus;
        private System.Windows.Forms.RadioButton rdstartfmselected;
        private System.Windows.Forms.RadioButton rdstarttrasfer;
        private System.Windows.Forms.RadioButton rdgettxblockstatus;
        private System.Windows.Forms.Button btnexport;
        private System.Windows.Forms.Button btnexecute;
        private System.Windows.Forms.Button btnWoExport;
        private System.Windows.Forms.Button btnStoptn;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.RadioButton rdInitiateTransfer;
    }
}