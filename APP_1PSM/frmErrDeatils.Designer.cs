namespace App_1Phase
{
    partial class frmErrDeatils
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
            this.lstErr = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // lstErr
            // 
            this.lstErr.BackColor = System.Drawing.SystemColors.Info;
            this.lstErr.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstErr.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstErr.FormattingEnabled = true;
            this.lstErr.ItemHeight = 15;
            this.lstErr.Location = new System.Drawing.Point(0, 0);
            this.lstErr.Name = "lstErr";
            this.lstErr.Size = new System.Drawing.Size(379, 124);
            this.lstErr.TabIndex = 0;
            // 
            // frmErrDeatils
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(379, 124);
            this.Controls.Add(this.lstErr);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmErrDeatils";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Log Details";
            this.Load += new System.EventHandler(this.frmErrDeatils_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmErrDeatils_FormClosed);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.ListBox lstErr;

    }
}