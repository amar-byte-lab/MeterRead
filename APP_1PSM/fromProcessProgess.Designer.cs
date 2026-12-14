namespace App_1Phase
{
    partial class fromProcessProgess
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
            this.taskbar = new System.Windows.Forms.ProgressBar();
            this.SuspendLayout();
            // 
            // taskbar
            // 
            this.taskbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.taskbar.Location = new System.Drawing.Point(0, 0);
            this.taskbar.MarqueeAnimationSpeed = 10;
            this.taskbar.Name = "taskbar";
            this.taskbar.Size = new System.Drawing.Size(551, 24);
            this.taskbar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.taskbar.TabIndex = 21;
            // 
            // fromProcessProgess
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(551, 24);
            this.ControlBox = false;
            this.Controls.Add(this.taskbar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "fromProcessProgess";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "fromProcessProgess";
            this.Load += new System.EventHandler(this.fromProcessProgess_Load);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.ProgressBar taskbar;
    }
}