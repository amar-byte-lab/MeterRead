namespace App_1Phase
{
    partial class frmreadBuildVersion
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
            this.grpReadNeutralCurrent = new System.Windows.Forms.GroupBox();
            this.btnNeutralRead = new System.Windows.Forms.Button();
            this.txtBuildVersion = new System.Windows.Forms.TextBox();
            this.grpReadNeutralCurrent.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpReadNeutralCurrent
            // 
            this.grpReadNeutralCurrent.Controls.Add(this.txtBuildVersion);
            this.grpReadNeutralCurrent.Location = new System.Drawing.Point(23, 53);
            this.grpReadNeutralCurrent.Name = "grpReadNeutralCurrent";
            this.grpReadNeutralCurrent.Size = new System.Drawing.Size(478, 48);
            this.grpReadNeutralCurrent.TabIndex = 3;
            this.grpReadNeutralCurrent.TabStop = false;
            this.grpReadNeutralCurrent.Text = "Build Version";
            // 
            // btnNeutralRead
            // 
            this.btnNeutralRead.Location = new System.Drawing.Point(225, 107);
            this.btnNeutralRead.Name = "btnNeutralRead";
            this.btnNeutralRead.Size = new System.Drawing.Size(71, 40);
            this.btnNeutralRead.TabIndex = 1;
            this.btnNeutralRead.Text = "Read";
            this.btnNeutralRead.UseVisualStyleBackColor = true;
            this.btnNeutralRead.Click += new System.EventHandler(this.btnNeutralRead_Click);
            // 
            // txtBuildVersion
            // 
            this.txtBuildVersion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBuildVersion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuildVersion.Location = new System.Drawing.Point(3, 16);
            this.txtBuildVersion.Name = "txtBuildVersion";
            this.txtBuildVersion.ReadOnly = true;
            this.txtBuildVersion.Size = new System.Drawing.Size(472, 22);
            this.txtBuildVersion.TabIndex = 0;
            // 
            // frmreadBuildVersion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(529, 173);
            this.Controls.Add(this.btnNeutralRead);
            this.Controls.Add(this.grpReadNeutralCurrent);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmreadBuildVersion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Build Version";
            this.Load += new System.EventHandler(this.frmReadNeutralCurrent_Load);
            this.grpReadNeutralCurrent.ResumeLayout(false);
            this.grpReadNeutralCurrent.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpReadNeutralCurrent;
        private System.Windows.Forms.Button btnNeutralRead;
        private System.Windows.Forms.TextBox txtBuildVersion;
    }
}