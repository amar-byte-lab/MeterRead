namespace App_1Phase.Others
{
    partial class frmmot2bin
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
            this.txtoutputFile = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtimageidentifier = new System.Windows.Forms.TextBox();
            this.lblmsg = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnMerge = new System.Windows.Forms.Button();
            this.btnBrowseBootloaderFile = new System.Windows.Forms.Button();
            this.lbl_fwverstr = new System.Windows.Forms.Label();
            this.txtmotFile = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtoutputFile);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtimageidentifier);
            this.groupBox1.Controls.Add(this.lblmsg);
            this.groupBox1.Controls.Add(this.btnClose);
            this.groupBox1.Controls.Add(this.btnMerge);
            this.groupBox1.Controls.Add(this.btnBrowseBootloaderFile);
            this.groupBox1.Controls.Add(this.lbl_fwverstr);
            this.groupBox1.Controls.Add(this.txtmotFile);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(12, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(684, 192);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // txtoutputFile
            // 
            this.txtoutputFile.Location = new System.Drawing.Point(447, 53);
            this.txtoutputFile.MaxLength = 30;
            this.txtoutputFile.Name = "txtoutputFile";
            this.txtoutputFile.Size = new System.Drawing.Size(195, 20);
            this.txtoutputFile.TabIndex = 56;
            this.txtoutputFile.Text = "FirmwareoutPutFile.Bin";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(333, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 13);
            this.label1.TabIndex = 55;
            this.label1.Text = "O/P File Name (*.Bin)";
            // 
            // txtimageidentifier
            // 
            this.txtimageidentifier.Location = new System.Drawing.Point(166, 53);
            this.txtimageidentifier.MaxLength = 6;
            this.txtimageidentifier.Name = "txtimageidentifier";
            this.txtimageidentifier.Size = new System.Drawing.Size(121, 20);
            this.txtimageidentifier.TabIndex = 54;
            this.txtimageidentifier.Text = "50.53A";
            // 
            // lblmsg
            // 
            this.lblmsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmsg.Location = new System.Drawing.Point(6, 97);
            this.lblmsg.Name = "lblmsg";
            this.lblmsg.Size = new System.Drawing.Size(675, 24);
            this.lblmsg.TabIndex = 15;
            this.lblmsg.Text = "File Exported";
            this.lblmsg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(359, 137);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(83, 38);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnMerge
            // 
            this.btnMerge.Location = new System.Drawing.Point(259, 137);
            this.btnMerge.Name = "btnMerge";
            this.btnMerge.Size = new System.Drawing.Size(83, 38);
            this.btnMerge.TabIndex = 1;
            this.btnMerge.Text = "Export";
            this.btnMerge.UseVisualStyleBackColor = true;
            this.btnMerge.Click += new System.EventHandler(this.btnMerge_Click);
            // 
            // btnBrowseBootloaderFile
            // 
            this.btnBrowseBootloaderFile.Location = new System.Drawing.Point(644, 19);
            this.btnBrowseBootloaderFile.Name = "btnBrowseBootloaderFile";
            this.btnBrowseBootloaderFile.Size = new System.Drawing.Size(37, 23);
            this.btnBrowseBootloaderFile.TabIndex = 3;
            this.btnBrowseBootloaderFile.Text = "...";
            this.btnBrowseBootloaderFile.UseVisualStyleBackColor = true;
            this.btnBrowseBootloaderFile.Click += new System.EventHandler(this.btnBrowseBootloaderFile_Click);
            // 
            // lbl_fwverstr
            // 
            this.lbl_fwverstr.AutoSize = true;
            this.lbl_fwverstr.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_fwverstr.Location = new System.Drawing.Point(10, 56);
            this.lbl_fwverstr.Name = "lbl_fwverstr";
            this.lbl_fwverstr.Size = new System.Drawing.Size(126, 13);
            this.lbl_fwverstr.TabIndex = 8;
            this.lbl_fwverstr.Text = "Firmware Version (6 Digit)";
            // 
            // txtmotFile
            // 
            this.txtmotFile.Location = new System.Drawing.Point(166, 21);
            this.txtmotFile.Name = "txtmotFile";
            this.txtmotFile.ReadOnly = true;
            this.txtmotFile.Size = new System.Drawing.Size(476, 20);
            this.txtmotFile.TabIndex = 10;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Select mot File (*.mot)";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // frmmot2bin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(704, 203);
            this.Controls.Add(this.groupBox1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmmot2bin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mot2Bin Export";
            this.Load += new System.EventHandler(this.frmMergeBootLoader_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnBrowseBootloaderFile;
        private System.Windows.Forms.Label lbl_fwverstr;
        private System.Windows.Forms.TextBox txtmotFile;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnMerge;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Label lblmsg;
        private System.Windows.Forms.TextBox txtimageidentifier;
        private System.Windows.Forms.TextBox txtoutputFile;
        private System.Windows.Forms.Label label1;
    }
}