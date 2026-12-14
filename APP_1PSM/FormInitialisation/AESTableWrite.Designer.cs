namespace App_1Phase.FormInitialisation
{
    partial class AESTableWrite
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
            this.grpAES = new System.Windows.Forms.GroupBox();
            this.btnWrite = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpAES.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpAES
            // 
            this.grpAES.Controls.Add(this.btnClose);
            this.grpAES.Controls.Add(this.btnWrite);
            this.grpAES.Location = new System.Drawing.Point(32, 12);
            this.grpAES.Name = "grpAES";
            this.grpAES.Size = new System.Drawing.Size(348, 91);
            this.grpAES.TabIndex = 2;
            this.grpAES.TabStop = false;
            // 
            // btnWrite
            // 
            this.btnWrite.Location = new System.Drawing.Point(22, 30);
            this.btnWrite.Name = "btnWrite";
            this.btnWrite.Size = new System.Drawing.Size(144, 36);
            this.btnWrite.TabIndex = 0;
            this.btnWrite.Text = "Write AES Table";
            this.btnWrite.UseVisualStyleBackColor = true;
            this.btnWrite.Click += new System.EventHandler(this.btnWrite_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(191, 30);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(144, 36);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // AESTableWrite
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(393, 120);
            this.Controls.Add(this.grpAES);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AESTableWrite";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Write AES Table";
            this.grpAES.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpAES;
        private System.Windows.Forms.Button btnWrite;
        private System.Windows.Forms.Button btnClose;
    }
}