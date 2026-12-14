namespace App_1Phase.Others
{
    partial class frmProgramCRCGenerator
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
            this.btnBrowseCFH = new System.Windows.Forms.Button();
            this.txtcfhFile = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnExport = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(231, 93);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 39);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnBrowseCFH
            // 
            this.btnBrowseCFH.Location = new System.Drawing.Point(456, 54);
            this.btnBrowseCFH.Name = "btnBrowseCFH";
            this.btnBrowseCFH.Size = new System.Drawing.Size(37, 23);
            this.btnBrowseCFH.TabIndex = 11;
            this.btnBrowseCFH.Text = "...";
            this.btnBrowseCFH.UseVisualStyleBackColor = true;
            this.btnBrowseCFH.Click += new System.EventHandler(this.btnBrowseCFH_Click);
            // 
            // txtcfhFile
            // 
            this.txtcfhFile.Location = new System.Drawing.Point(12, 54);
            this.txtcfhFile.Name = "txtcfhFile";
            this.txtcfhFile.ReadOnly = true;
            this.txtcfhFile.Size = new System.Drawing.Size(438, 20);
            this.txtcfhFile.TabIndex = 10;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Select *.XML File ";
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(119, 93);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(106, 39);
            this.btnExport.TabIndex = 7;
            this.btnExport.Text = "Generate CRC";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // frmProgramCRCGenerator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(508, 149);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnBrowseCFH);
            this.Controls.Add(this.txtcfhFile);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnExport);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmProgramCRCGenerator";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "XML Program CRC Generator";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnBrowseCFH;
        private System.Windows.Forms.TextBox txtcfhFile;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}