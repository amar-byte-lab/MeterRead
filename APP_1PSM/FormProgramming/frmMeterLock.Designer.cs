namespace App_1Phase.FormsInitialisation
{
    partial class frmMeterLock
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
            System.Windows.Forms.Button btnunlock;
            System.Windows.Forms.Button btnstatus;
            System.Windows.Forms.Button btnMtrLock;
            this.grpMeterLock = new System.Windows.Forms.GroupBox();
            this.lbstatus = new System.Windows.Forms.Label();
            btnunlock = new System.Windows.Forms.Button();
            btnstatus = new System.Windows.Forms.Button();
            btnMtrLock = new System.Windows.Forms.Button();
            this.grpMeterLock.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMeterLock
            // 
            this.grpMeterLock.Controls.Add(this.lbstatus);
            this.grpMeterLock.Controls.Add(btnunlock);
            this.grpMeterLock.Controls.Add(btnstatus);
            this.grpMeterLock.Controls.Add(btnMtrLock);
            this.grpMeterLock.Location = new System.Drawing.Point(9, 0);
            this.grpMeterLock.Name = "grpMeterLock";
            this.grpMeterLock.Size = new System.Drawing.Size(283, 206);
            this.grpMeterLock.TabIndex = 3;
            this.grpMeterLock.TabStop = false;
            // 
            // lbstatus
            // 
            this.lbstatus.AutoSize = true;
            this.lbstatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbstatus.Location = new System.Drawing.Point(68, 175);
            this.lbstatus.Name = "lbstatus";
            this.lbstatus.Size = new System.Drawing.Size(0, 18);
            this.lbstatus.TabIndex = 4;
            // 
            // btnunlock
            // 
            btnunlock.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnunlock.ForeColor = System.Drawing.Color.Green;
            btnunlock.Location = new System.Drawing.Point(88, 113);
            btnunlock.Name = "btnunlock";
            btnunlock.Size = new System.Drawing.Size(94, 32);
            btnunlock.TabIndex = 2;
            btnunlock.Text = "UnLock";
            btnunlock.UseVisualStyleBackColor = true;
            btnunlock.Click += new System.EventHandler(this.btnunlock_Click);
            // 
            // btnstatus
            // 
            btnstatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnstatus.ForeColor = System.Drawing.Color.Black;
            btnstatus.Location = new System.Drawing.Point(88, 37);
            btnstatus.Name = "btnstatus";
            btnstatus.Size = new System.Drawing.Size(94, 32);
            btnstatus.TabIndex = 1;
            btnstatus.Text = "Read Status";
            btnstatus.UseVisualStyleBackColor = true;
            btnstatus.Click += new System.EventHandler(this.btnstatus_Click);
            // 
            // btnMtrLock
            // 
            btnMtrLock.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnMtrLock.ForeColor = System.Drawing.Color.Red;
            btnMtrLock.Location = new System.Drawing.Point(88, 75);
            btnMtrLock.Name = "btnMtrLock";
            btnMtrLock.Size = new System.Drawing.Size(94, 32);
            btnMtrLock.TabIndex = 0;
            btnMtrLock.Text = "Lock";
            btnMtrLock.UseVisualStyleBackColor = true;
            btnMtrLock.Click += new System.EventHandler(this.btnMtrLock_Click);
            // 
            // frmMeterLock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(299, 213);
            this.Controls.Add(this.grpMeterLock);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMeterLock";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Meter Software Locks";
            this.Load += new System.EventHandler(this.frmMeterLock_Load);
            this.grpMeterLock.ResumeLayout(false);
            this.grpMeterLock.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpMeterLock;
        private System.Windows.Forms.Label lbstatus;

    }
}