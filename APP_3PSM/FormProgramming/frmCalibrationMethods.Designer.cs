namespace APP_3Phase
{
    partial class frmCalibrationMethods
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
            this.grpCalibrationMethod = new System.Windows.Forms.GroupBox();
            this.btnCalRead = new System.Windows.Forms.Button();
            this.btnCalWrite = new System.Windows.Forms.Button();
            this.rdErrorMethod = new System.Windows.Forms.RadioButton();
            this.rdPowerMethod = new System.Windows.Forms.RadioButton();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpCalibrationMethod.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpCalibrationMethod
            // 
            this.grpCalibrationMethod.Controls.Add(this.btnClose);
            this.grpCalibrationMethod.Controls.Add(this.btnCalRead);
            this.grpCalibrationMethod.Controls.Add(this.btnCalWrite);
            this.grpCalibrationMethod.Controls.Add(this.rdErrorMethod);
            this.grpCalibrationMethod.Controls.Add(this.rdPowerMethod);
            this.grpCalibrationMethod.Location = new System.Drawing.Point(7, 2);
            this.grpCalibrationMethod.Name = "grpCalibrationMethod";
            this.grpCalibrationMethod.Size = new System.Drawing.Size(247, 160);
            this.grpCalibrationMethod.TabIndex = 1;
            this.grpCalibrationMethod.TabStop = false;
            this.grpCalibrationMethod.Text = "Calibration Method";
            // 
            // btnCalRead
            // 
            this.btnCalRead.Location = new System.Drawing.Point(13, 99);
            this.btnCalRead.Name = "btnCalRead";
            this.btnCalRead.Size = new System.Drawing.Size(63, 36);
            this.btnCalRead.TabIndex = 3;
            this.btnCalRead.Text = "Read";
            this.btnCalRead.UseVisualStyleBackColor = true;
            this.btnCalRead.Click += new System.EventHandler(this.btnCalRead_Click);
            // 
            // btnCalWrite
            // 
            this.btnCalWrite.Location = new System.Drawing.Point(94, 99);
            this.btnCalWrite.Name = "btnCalWrite";
            this.btnCalWrite.Size = new System.Drawing.Size(63, 36);
            this.btnCalWrite.TabIndex = 2;
            this.btnCalWrite.Text = "Write";
            this.btnCalWrite.UseVisualStyleBackColor = true;
            this.btnCalWrite.Click += new System.EventHandler(this.btnCalWrite_Click);
            // 
            // rdErrorMethod
            // 
            this.rdErrorMethod.AutoSize = true;
            this.rdErrorMethod.Checked = true;
            this.rdErrorMethod.Location = new System.Drawing.Point(142, 51);
            this.rdErrorMethod.Name = "rdErrorMethod";
            this.rdErrorMethod.Size = new System.Drawing.Size(86, 17);
            this.rdErrorMethod.TabIndex = 1;
            this.rdErrorMethod.TabStop = true;
            this.rdErrorMethod.Text = "Error Method";
            this.rdErrorMethod.UseVisualStyleBackColor = true;
            // 
            // rdPowerMethod
            // 
            this.rdPowerMethod.AutoSize = true;
            this.rdPowerMethod.Location = new System.Drawing.Point(26, 51);
            this.rdPowerMethod.Name = "rdPowerMethod";
            this.rdPowerMethod.Size = new System.Drawing.Size(94, 17);
            this.rdPowerMethod.TabIndex = 0;
            this.rdPowerMethod.Text = "Power Method";
            this.rdPowerMethod.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(163, 99);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(65, 36);
            this.btnClose.TabIndex = 10;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmCalibrationMethods
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(260, 169);
            this.Controls.Add(this.grpCalibrationMethod);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCalibrationMethods";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Calibration Methods";
            this.Load += new System.EventHandler(this.frmCalibrationMethods_Load);
            this.grpCalibrationMethod.ResumeLayout(false);
            this.grpCalibrationMethod.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpCalibrationMethod;
        private System.Windows.Forms.Button btnCalRead;
        private System.Windows.Forms.Button btnCalWrite;
        private System.Windows.Forms.RadioButton rdErrorMethod;
        private System.Windows.Forms.RadioButton rdPowerMethod;
        private System.Windows.Forms.Button btnClose;
    }
}