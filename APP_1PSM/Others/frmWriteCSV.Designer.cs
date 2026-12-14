namespace App_1Phase
{
    partial class frmWriteCSV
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
            this.btnClose = new System.Windows.Forms.Button();
            this.btnWrite = new System.Windows.Forms.Button();
            this.grpwritecsv = new System.Windows.Forms.GroupBox();
            this.btnBrowseCFH = new System.Windows.Forms.Button();
            this.txtcfhFile = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.btnAbort = new System.Windows.Forms.Button();
            this.grpwritecsv.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(364, 105);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 39);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnWrite
            // 
            this.btnWrite.Location = new System.Drawing.Point(202, 105);
            this.btnWrite.Name = "btnWrite";
            this.btnWrite.Size = new System.Drawing.Size(75, 39);
            this.btnWrite.TabIndex = 3;
            this.btnWrite.Text = "Write";
            this.btnWrite.UseVisualStyleBackColor = true;
            this.btnWrite.Click += new System.EventHandler(this.btnWrite_Click);
            // 
            // grpwritecsv
            // 
            this.grpwritecsv.Controls.Add(this.btnBrowseCFH);
            this.grpwritecsv.Controls.Add(this.txtcfhFile);
            this.grpwritecsv.Controls.Add(this.label2);
            this.grpwritecsv.Location = new System.Drawing.Point(12, 12);
            this.grpwritecsv.Name = "grpwritecsv";
            this.grpwritecsv.Size = new System.Drawing.Size(590, 87);
            this.grpwritecsv.TabIndex = 2;
            this.grpwritecsv.TabStop = false;
            // 
            // btnBrowseCFH
            // 
            this.btnBrowseCFH.Location = new System.Drawing.Point(546, 31);
            this.btnBrowseCFH.Name = "btnBrowseCFH";
            this.btnBrowseCFH.Size = new System.Drawing.Size(37, 23);
            this.btnBrowseCFH.TabIndex = 6;
            this.btnBrowseCFH.Text = "...";
            this.btnBrowseCFH.UseVisualStyleBackColor = true;
            this.btnBrowseCFH.Click += new System.EventHandler(this.btnBrowseCFH_Click);
            // 
            // txtcfhFile
            // 
            this.txtcfhFile.Location = new System.Drawing.Point(102, 34);
            this.txtcfhFile.Name = "txtcfhFile";
            this.txtcfhFile.ReadOnly = true;
            this.txtcfhFile.Size = new System.Drawing.Size(438, 20);
            this.txtcfhFile.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Select *.CSV File ";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // btnAbort
            // 
            this.btnAbort.Location = new System.Drawing.Point(283, 105);
            this.btnAbort.Name = "btnAbort";
            this.btnAbort.Size = new System.Drawing.Size(75, 39);
            this.btnAbort.TabIndex = 7;
            this.btnAbort.Text = "Abort";
            this.btnAbort.UseVisualStyleBackColor = true;
            this.btnAbort.Click += new System.EventHandler(this.btnAbort_Click);
            // 
            // frmWriteCSV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(613, 155);
            this.Controls.Add(this.btnAbort);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.grpwritecsv);
            this.Controls.Add(this.btnWrite);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmWriteCSV";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Write CSV";
            this.grpwritecsv.ResumeLayout(false);
            this.grpwritecsv.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnWrite;
        private System.Windows.Forms.GroupBox grpwritecsv;
        private System.Windows.Forms.Button btnBrowseCFH;
        private System.Windows.Forms.TextBox txtcfhFile;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button btnAbort;
    }
}