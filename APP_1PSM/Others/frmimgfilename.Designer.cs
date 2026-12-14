namespace App_1Phase.Others
{
    partial class frmimgfilename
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
            this.label2 = new System.Windows.Forms.Label();
            this.lbmetertype = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbfirstbyte = new System.Windows.Forms.Label();
            this.txtminor = new System.Windows.Forms.TextBox();
            this.lbsecondbyte = new System.Windows.Forms.Label();
            this.txtmajor = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btncancel = new System.Windows.Forms.Button();
            this.btnsave = new System.Windows.Forms.Button();
            this.rtfilenamedetails = new System.Windows.Forms.RichTextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(0, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "File Name :";
            // 
            // lbmetertype
            // 
            this.lbmetertype.AutoSize = true;
            this.lbmetertype.Location = new System.Drawing.Point(56, 24);
            this.lbmetertype.Name = "lbmetertype";
            this.lbmetertype.Size = new System.Drawing.Size(53, 13);
            this.lbmetertype.TabIndex = 2;
            this.lbmetertype.Text = "SM__110";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(106, 24);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(10, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "-";
            // 
            // lbfirstbyte
            // 
            this.lbfirstbyte.AutoSize = true;
            this.lbfirstbyte.Location = new System.Drawing.Point(118, 81);
            this.lbfirstbyte.Name = "lbfirstbyte";
            this.lbfirstbyte.Size = new System.Drawing.Size(13, 13);
            this.lbfirstbyte.TabIndex = 4;
            this.lbfirstbyte.Text = "0";
            this.lbfirstbyte.Visible = false;
            // 
            // txtminor
            // 
            this.txtminor.Location = new System.Drawing.Point(116, 21);
            this.txtminor.MaxLength = 14;
            this.txtminor.Name = "txtminor";
            this.txtminor.Size = new System.Drawing.Size(110, 20);
            this.txtminor.TabIndex = 5;
            // 
            // lbsecondbyte
            // 
            this.lbsecondbyte.AutoSize = true;
            this.lbsecondbyte.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbsecondbyte.Location = new System.Drawing.Point(223, 23);
            this.lbsecondbyte.Name = "lbsecondbyte";
            this.lbsecondbyte.Size = new System.Drawing.Size(11, 13);
            this.lbsecondbyte.TabIndex = 6;
            this.lbsecondbyte.Text = ".";
            // 
            // txtmajor
            // 
            this.txtmajor.Location = new System.Drawing.Point(235, 20);
            this.txtmajor.MaxLength = 9;
            this.txtmajor.Name = "txtmajor";
            this.txtmajor.Size = new System.Drawing.Size(70, 20);
            this.txtmajor.TabIndex = 7;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(306, 23);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(24, 13);
            this.label7.TabIndex = 8;
            this.label7.Text = ".bin";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.txtmajor);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.btncancel);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.lbsecondbyte);
            this.panel1.Controls.Add(this.btnsave);
            this.panel1.Controls.Add(this.lbmetertype);
            this.panel1.Controls.Add(this.txtminor);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.lbfirstbyte);
            this.panel1.Location = new System.Drawing.Point(9, 9);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(338, 102);
            this.panel1.TabIndex = 9;
            // 
            // btncancel
            // 
            this.btncancel.Location = new System.Drawing.Point(238, 49);
            this.btncancel.Name = "btncancel";
            this.btncancel.Size = new System.Drawing.Size(67, 32);
            this.btncancel.TabIndex = 12;
            this.btncancel.Text = "Cancel";
            this.btncancel.UseVisualStyleBackColor = true;
            this.btncancel.Click += new System.EventHandler(this.btncancel_Click);
            // 
            // btnsave
            // 
            this.btnsave.Location = new System.Drawing.Point(167, 49);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(67, 32);
            this.btnsave.TabIndex = 11;
            this.btnsave.Text = "Save";
            this.btnsave.UseVisualStyleBackColor = true;
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // rtfilenamedetails
            // 
            this.rtfilenamedetails.BackColor = System.Drawing.SystemColors.Control;
            this.rtfilenamedetails.Enabled = false;
            this.rtfilenamedetails.Location = new System.Drawing.Point(17, 117);
            this.rtfilenamedetails.Name = "rtfilenamedetails";
            this.rtfilenamedetails.Size = new System.Drawing.Size(126, 22);
            this.rtfilenamedetails.TabIndex = 10;
            this.rtfilenamedetails.Text = "";
            this.rtfilenamedetails.Visible = false;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(45, 128);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(38, 21);
            this.button1.TabIndex = 9;
            this.button1.Text = ".....";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Visible = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmimgfilename
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(350, 117);
            this.Controls.Add(this.rtfilenamedetails);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmimgfilename";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FileName";
            this.Load += new System.EventHandler(this.frmimgfilename_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbmetertype;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbfirstbyte;
        private System.Windows.Forms.TextBox txtminor;
        private System.Windows.Forms.Label lbsecondbyte;
        private System.Windows.Forms.TextBox txtmajor;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.RichTextBox rtfilenamedetails;
        private System.Windows.Forms.Button btnsave;
        private System.Windows.Forms.Button btncancel;
    }
}