namespace App_1Phase
{
    partial class frmMDReset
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
            this.grpMDReset = new System.Windows.Forms.GroupBox();
            this.btnMDResets = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpMDReset.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMDReset
            // 
            this.grpMDReset.Controls.Add(this.btnMDResets);
            this.grpMDReset.Controls.Add(this.btnCancel);
            this.grpMDReset.Location = new System.Drawing.Point(12, 12);
            this.grpMDReset.Name = "grpMDReset";
            this.grpMDReset.Size = new System.Drawing.Size(260, 85);
            this.grpMDReset.TabIndex = 0;
            this.grpMDReset.TabStop = false;
            this.grpMDReset.Text = "Billing Reset";
            // 
            // btnMDResets
            // 
            this.btnMDResets.Location = new System.Drawing.Point(45, 24);
            this.btnMDResets.Name = "btnMDResets";
            this.btnMDResets.Size = new System.Drawing.Size(82, 36);
            this.btnMDResets.TabIndex = 13;
            this.btnMDResets.Text = "Reset";
            this.btnMDResets.UseVisualStyleBackColor = true;
            this.btnMDResets.Click += new System.EventHandler(this.btnMDResets_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(133, 24);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(82, 36);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "Close";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // frmMDReset
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(286, 112);
            this.Controls.Add(this.grpMDReset);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMDReset";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Billing Reset";
            this.grpMDReset.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpMDReset;
        private System.Windows.Forms.Button btnMDResets;
        private System.Windows.Forms.Button btnCancel;
    }
}