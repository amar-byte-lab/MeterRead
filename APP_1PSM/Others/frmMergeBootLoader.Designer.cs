namespace App_1Phase.Others
{
    partial class frmMergeBootLoader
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
            this.btnClose = new System.Windows.Forms.Button();
            this.btnMerge = new System.Windows.Forms.Button();
            this.btnBrowseApplicationFile = new System.Windows.Forms.Button();
            this.txtApplicationFile = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnBrowseBootloaderFile = new System.Windows.Forms.Button();
            this.lbl_fwverstr = new System.Windows.Forms.Label();
            this.txtBootLoaderFile = new System.Windows.Forms.TextBox();
            this.txtBootLoaderSize = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.lblmsg = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblmsg);
            this.groupBox1.Controls.Add(this.btnClose);
            this.groupBox1.Controls.Add(this.btnMerge);
            this.groupBox1.Controls.Add(this.btnBrowseApplicationFile);
            this.groupBox1.Controls.Add(this.txtApplicationFile);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.btnBrowseBootloaderFile);
            this.groupBox1.Controls.Add(this.lbl_fwverstr);
            this.groupBox1.Controls.Add(this.txtBootLoaderFile);
            this.groupBox1.Controls.Add(this.txtBootLoaderSize);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(12, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(684, 192);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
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
            this.btnMerge.Text = "Merge";
            this.btnMerge.UseVisualStyleBackColor = true;
            this.btnMerge.Click += new System.EventHandler(this.btnMerge_Click);
            // 
            // btnBrowseApplicationFile
            // 
            this.btnBrowseApplicationFile.Location = new System.Drawing.Point(644, 45);
            this.btnBrowseApplicationFile.Name = "btnBrowseApplicationFile";
            this.btnBrowseApplicationFile.Size = new System.Drawing.Size(37, 23);
            this.btnBrowseApplicationFile.TabIndex = 4;
            this.btnBrowseApplicationFile.Text = "...";
            this.btnBrowseApplicationFile.UseVisualStyleBackColor = true;
            this.btnBrowseApplicationFile.Click += new System.EventHandler(this.btnBrowseApplicationFile_Click);
            // 
            // txtApplicationFile
            // 
            this.txtApplicationFile.Location = new System.Drawing.Point(166, 47);
            this.txtApplicationFile.Name = "txtApplicationFile";
            this.txtApplicationFile.ReadOnly = true;
            this.txtApplicationFile.Size = new System.Drawing.Size(476, 20);
            this.txtApplicationFile.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 13);
            this.label1.TabIndex = 13;
            this.label1.Text = "Select Application File (*.hex)";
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
            this.lbl_fwverstr.Location = new System.Drawing.Point(10, 80);
            this.lbl_fwverstr.Name = "lbl_fwverstr";
            this.lbl_fwverstr.Size = new System.Drawing.Size(123, 13);
            this.lbl_fwverstr.TabIndex = 8;
            this.lbl_fwverstr.Text = "Boot Loader Size (Bytes)";
            // 
            // txtBootLoaderFile
            // 
            this.txtBootLoaderFile.Location = new System.Drawing.Point(166, 21);
            this.txtBootLoaderFile.Name = "txtBootLoaderFile";
            this.txtBootLoaderFile.ReadOnly = true;
            this.txtBootLoaderFile.Size = new System.Drawing.Size(476, 20);
            this.txtBootLoaderFile.TabIndex = 10;
            // 
            // txtBootLoaderSize
            // 
            this.txtBootLoaderSize.Location = new System.Drawing.Point(166, 73);
            this.txtBootLoaderSize.MaxLength = 5;
            this.txtBootLoaderSize.Name = "txtBootLoaderSize";
            this.txtBootLoaderSize.Size = new System.Drawing.Size(147, 20);
            this.txtBootLoaderSize.TabIndex = 0;
            this.txtBootLoaderSize.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBootLoaderSize_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(150, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Select Boot Loader File (*.hex)";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // lblmsg
            // 
            this.lblmsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmsg.Location = new System.Drawing.Point(7, 110);
            this.lblmsg.Name = "lblmsg";
            this.lblmsg.Size = new System.Drawing.Size(675, 24);
            this.lblmsg.TabIndex = 15;
            this.lblmsg.Text = "File Exported";
            this.lblmsg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmMergeBootLoader
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(704, 203);
            this.Controls.Add(this.groupBox1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMergeBootLoader";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Boot Loader File Merger";
            this.Load += new System.EventHandler(this.frmMergeBootLoader_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnBrowseApplicationFile;
        private System.Windows.Forms.TextBox txtApplicationFile;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnBrowseBootloaderFile;
        private System.Windows.Forms.Label lbl_fwverstr;
        private System.Windows.Forms.TextBox txtBootLoaderFile;
        private System.Windows.Forms.TextBox txtBootLoaderSize;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnMerge;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Label lblmsg;
    }
}