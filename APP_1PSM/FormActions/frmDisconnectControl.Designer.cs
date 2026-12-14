namespace App_1Phase.FormActions
{
    partial class frmDisconnectControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDisconnectControl));
            this.grpDisconnectControl = new System.Windows.Forms.GroupBox();
            this.pbRelayStatus = new System.Windows.Forms.PictureBox();
            this.pbRelayDisconnect = new System.Windows.Forms.PictureBox();
            this.pbRelayConnect = new System.Windows.Forms.PictureBox();
            this.lblRelayStatus = new System.Windows.Forms.Label();
            this.lblConMsg = new System.Windows.Forms.Label();
            this.pgWait = new System.Windows.Forms.ProgressBar();
            this.grpDisconnectControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbRelayStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbRelayDisconnect)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbRelayConnect)).BeginInit();
            this.SuspendLayout();
            // 
            // grpDisconnectControl
            // 
            this.grpDisconnectControl.BackColor = System.Drawing.Color.White;
            this.grpDisconnectControl.Controls.Add(this.pbRelayStatus);
            this.grpDisconnectControl.Controls.Add(this.pbRelayDisconnect);
            this.grpDisconnectControl.Controls.Add(this.pbRelayConnect);
            this.grpDisconnectControl.Controls.Add(this.lblRelayStatus);
            this.grpDisconnectControl.Location = new System.Drawing.Point(7, 8);
            this.grpDisconnectControl.Name = "grpDisconnectControl";
            this.grpDisconnectControl.Size = new System.Drawing.Size(345, 140);
            this.grpDisconnectControl.TabIndex = 8;
            this.grpDisconnectControl.TabStop = false;
            this.grpDisconnectControl.Text = "Relay Operation";
            // 
            // pbRelayStatus
            // 
            this.pbRelayStatus.Image = ((System.Drawing.Image)(resources.GetObject("pbRelayStatus.Image")));
            this.pbRelayStatus.Location = new System.Drawing.Point(238, 39);
            this.pbRelayStatus.Name = "pbRelayStatus";
            this.pbRelayStatus.Size = new System.Drawing.Size(87, 83);
            this.pbRelayStatus.TabIndex = 13;
            this.pbRelayStatus.TabStop = false;
            this.pbRelayStatus.Click += new System.EventHandler(this.pbRelayStatus_Click);
            // 
            // pbRelayDisconnect
            // 
            this.pbRelayDisconnect.Image = ((System.Drawing.Image)(resources.GetObject("pbRelayDisconnect.Image")));
            this.pbRelayDisconnect.Location = new System.Drawing.Point(132, 39);
            this.pbRelayDisconnect.Name = "pbRelayDisconnect";
            this.pbRelayDisconnect.Size = new System.Drawing.Size(87, 83);
            this.pbRelayDisconnect.TabIndex = 12;
            this.pbRelayDisconnect.TabStop = false;
            this.pbRelayDisconnect.Click += new System.EventHandler(this.pbRelayDisconnect_Click);
            // 
            // pbRelayConnect
            // 
            this.pbRelayConnect.Image = ((System.Drawing.Image)(resources.GetObject("pbRelayConnect.Image")));
            this.pbRelayConnect.Location = new System.Drawing.Point(23, 39);
            this.pbRelayConnect.Name = "pbRelayConnect";
            this.pbRelayConnect.Size = new System.Drawing.Size(87, 83);
            this.pbRelayConnect.TabIndex = 11;
            this.pbRelayConnect.TabStop = false;
            this.pbRelayConnect.Click += new System.EventHandler(this.pbRelayConnect_Click);
            // 
            // lblRelayStatus
            // 
            this.lblRelayStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblRelayStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRelayStatus.ForeColor = System.Drawing.Color.Black;
            this.lblRelayStatus.Location = new System.Drawing.Point(6, 12);
            this.lblRelayStatus.Name = "lblRelayStatus";
            this.lblRelayStatus.Size = new System.Drawing.Size(333, 24);
            this.lblRelayStatus.TabIndex = 9;
            this.lblRelayStatus.Text = "Status: ";
            this.lblRelayStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblConMsg
            // 
            this.lblConMsg.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblConMsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConMsg.Location = new System.Drawing.Point(174, 192);
            this.lblConMsg.Name = "lblConMsg";
            this.lblConMsg.Size = new System.Drawing.Size(95, 13);
            this.lblConMsg.TabIndex = 9;
            this.lblConMsg.Text = "label1";
            this.lblConMsg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblConMsg.Visible = false;
            // 
            // pgWait
            // 
            this.pgWait.BackColor = System.Drawing.Color.White;
            this.pgWait.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.pgWait.Location = new System.Drawing.Point(-4, 154);
            this.pgWait.Name = "pgWait";
            this.pgWait.Size = new System.Drawing.Size(365, 23);
            this.pgWait.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.pgWait.TabIndex = 10;
            // 
            // frmDisconnectControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(360, 173);
            this.Controls.Add(this.pgWait);
            this.Controls.Add(this.lblConMsg);
            this.Controls.Add(this.grpDisconnectControl);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDisconnectControl";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Disconnect Control";
            this.Load += new System.EventHandler(this.frmDisconnectControl_Load);
            this.grpDisconnectControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbRelayStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbRelayDisconnect)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbRelayConnect)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpDisconnectControl;
        private System.Windows.Forms.Label lblRelayStatus;
        private System.Windows.Forms.Label lblConMsg;
        private System.Windows.Forms.PictureBox pbRelayStatus;
        private System.Windows.Forms.PictureBox pbRelayDisconnect;
        private System.Windows.Forms.PictureBox pbRelayConnect;
        private System.Windows.Forms.ProgressBar pgWait;


    }
}