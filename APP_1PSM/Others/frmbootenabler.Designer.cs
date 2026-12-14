namespace App_1Phase.Others
{
    partial class frmbootenabler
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
            this.gpbootenable = new System.Windows.Forms.GroupBox();
            this.btnenable = new System.Windows.Forms.Button();
            this.gpbootenable.SuspendLayout();
            this.SuspendLayout();
            // 
            // gpbootenable
            // 
            this.gpbootenable.Controls.Add(this.btnenable);
            this.gpbootenable.Location = new System.Drawing.Point(12, 12);
            this.gpbootenable.Name = "gpbootenable";
            this.gpbootenable.Size = new System.Drawing.Size(260, 103);
            this.gpbootenable.TabIndex = 0;
            this.gpbootenable.TabStop = false;
            this.gpbootenable.Text = "BootMode Enabler";
            // 
            // btnenable
            // 
            this.btnenable.Location = new System.Drawing.Point(69, 39);
            this.btnenable.Name = "btnenable";
            this.btnenable.Size = new System.Drawing.Size(133, 32);
            this.btnenable.TabIndex = 0;
            this.btnenable.Text = "Enable";
            this.btnenable.UseVisualStyleBackColor = true;
            this.btnenable.Click += new System.EventHandler(this.btnenable_Click);
            // 
            // frmbootenabler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 135);
            this.Controls.Add(this.gpbootenable);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmbootenabler";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BootMode Enabler";
            this.Load += new System.EventHandler(this.frmbootenabler_Load);
            this.gpbootenable.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gpbootenable;
        private System.Windows.Forms.Button btnenable;
    }
}