namespace App_1Phase
{
    partial class frmMagnetCalibration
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
            this.btnCancel = new System.Windows.Forms.Button();
            this.btncalibrate = new System.Windows.Forms.Button();
            this.grpMgtcali = new System.Windows.Forms.GroupBox();
            this.grpMgtcali.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(171, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(83, 38);
            this.btnCancel.TabIndex = 100;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btncalibrate
            // 
            this.btncalibrate.Location = new System.Drawing.Point(45, 19);
            this.btncalibrate.Name = "btncalibrate";
            this.btncalibrate.Size = new System.Drawing.Size(83, 38);
            this.btncalibrate.TabIndex = 101;
            this.btncalibrate.Text = "Calibrate";
            this.btncalibrate.UseVisualStyleBackColor = true;
            this.btncalibrate.Click += new System.EventHandler(this.btncalibrate_Click);
            // 
            // grpMgtcali
            // 
            this.grpMgtcali.Controls.Add(this.btnCancel);
            this.grpMgtcali.Controls.Add(this.btncalibrate);
            this.grpMgtcali.Location = new System.Drawing.Point(31, 28);
            this.grpMgtcali.Name = "grpMgtcali";
            this.grpMgtcali.Size = new System.Drawing.Size(301, 72);
            this.grpMgtcali.TabIndex = 102;
            this.grpMgtcali.TabStop = false;
            // 
            // frmMagnetCalibration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(369, 132);
            this.Controls.Add(this.grpMgtcali);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMagnetCalibration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "A/C Magnet Calibration";
            this.Load += new System.EventHandler(this.frmMagnetCalibration_Load);
            this.grpMgtcali.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btncalibrate;
        private System.Windows.Forms.GroupBox grpMgtcali;
    }
}