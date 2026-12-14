namespace APP_3Phase
{
    partial class frmCTPT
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCTPT));
            this.grpCT = new System.Windows.Forms.GroupBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnwrite = new System.Windows.Forms.Button();
            this.btnread = new System.Windows.Forms.Button();
            this.chkCTRation = new System.Windows.Forms.CheckBox();
            this.grpPTRatio = new System.Windows.Forms.GroupBox();
            this.txtPTRatio = new System.Windows.Forms.TextBox();
            this.label231 = new System.Windows.Forms.Label();
            this.chkPTRatio = new System.Windows.Forms.CheckBox();
            this.grpCTRatio = new System.Windows.Forms.GroupBox();
            this.txtCTRatio = new System.Windows.Forms.TextBox();
            this.label44 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grpCT.SuspendLayout();
            this.grpPTRatio.SuspendLayout();
            this.grpCTRatio.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpCT
            // 
            this.grpCT.Controls.Add(this.btnClose);
            this.grpCT.Controls.Add(this.btnwrite);
            this.grpCT.Controls.Add(this.btnread);
            this.grpCT.Controls.Add(this.chkCTRation);
            this.grpCT.Controls.Add(this.grpPTRatio);
            this.grpCT.Controls.Add(this.chkPTRatio);
            this.grpCT.Controls.Add(this.grpCTRatio);
            this.grpCT.Location = new System.Drawing.Point(12, 12);
            this.grpCT.Name = "grpCT";
            this.grpCT.Size = new System.Drawing.Size(434, 214);
            this.grpCT.TabIndex = 3;
            this.grpCT.TabStop = false;
            this.grpCT.Text = "CT/PT Ratio";
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(252, 170);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 36);
            this.btnClose.TabIndex = 57;
            this.btnClose.Text = "&Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnwrite
            // 
            this.btnwrite.Location = new System.Drawing.Point(171, 170);
            this.btnwrite.Name = "btnwrite";
            this.btnwrite.Size = new System.Drawing.Size(75, 36);
            this.btnwrite.TabIndex = 56;
            this.btnwrite.Text = "&Write";
            this.btnwrite.UseVisualStyleBackColor = true;
            this.btnwrite.Click += new System.EventHandler(this.btnwrite_Click);
            // 
            // btnread
            // 
            this.btnread.Location = new System.Drawing.Point(91, 170);
            this.btnread.Name = "btnread";
            this.btnread.Size = new System.Drawing.Size(75, 36);
            this.btnread.TabIndex = 55;
            this.btnread.Text = "&Read";
            this.btnread.UseVisualStyleBackColor = true;
            this.btnread.Click += new System.EventHandler(this.btnread_Click);
            // 
            // chkCTRation
            // 
            this.chkCTRation.AutoSize = true;
            this.chkCTRation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCTRation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.chkCTRation.Location = new System.Drawing.Point(111, 21);
            this.chkCTRation.Name = "chkCTRation";
            this.chkCTRation.Size = new System.Drawing.Size(81, 19);
            this.chkCTRation.TabIndex = 54;
            this.chkCTRation.Text = "CT Ratio";
            this.chkCTRation.UseVisualStyleBackColor = true;
            this.chkCTRation.CheckedChanged += new System.EventHandler(this.chkCTRation_CheckedChanged);
            // 
            // grpPTRatio
            // 
            this.grpPTRatio.Controls.Add(this.txtPTRatio);
            this.grpPTRatio.Controls.Add(this.label231);
            this.grpPTRatio.Location = new System.Drawing.Point(18, 112);
            this.grpPTRatio.Name = "grpPTRatio";
            this.grpPTRatio.Size = new System.Drawing.Size(394, 52);
            this.grpPTRatio.TabIndex = 53;
            this.grpPTRatio.TabStop = false;
            this.grpPTRatio.Text = "PT Ratio";
            // 
            // txtPTRatio
            // 
            this.txtPTRatio.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtPTRatio.Location = new System.Drawing.Point(69, 19);
            this.txtPTRatio.MaxLength = 3;
            this.txtPTRatio.Name = "txtPTRatio";
            this.txtPTRatio.Size = new System.Drawing.Size(156, 20);
            this.txtPTRatio.TabIndex = 18;
            this.txtPTRatio.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPTRatio_KeyPress);
            // 
            // label231
            // 
            this.label231.AutoSize = true;
            this.label231.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.label231.Location = new System.Drawing.Point(231, 21);
            this.label231.Name = "label231";
            this.label231.Size = new System.Drawing.Size(129, 13);
            this.label231.TabIndex = 15;
            this.label231.Text = "* Valid Range (1-300)";
            // 
            // chkPTRatio
            // 
            this.chkPTRatio.AutoSize = true;
            this.chkPTRatio.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkPTRatio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.chkPTRatio.Location = new System.Drawing.Point(212, 21);
            this.chkPTRatio.Name = "chkPTRatio";
            this.chkPTRatio.Size = new System.Drawing.Size(81, 19);
            this.chkPTRatio.TabIndex = 52;
            this.chkPTRatio.Text = "PT Ratio";
            this.chkPTRatio.UseVisualStyleBackColor = true;
            this.chkPTRatio.CheckedChanged += new System.EventHandler(this.chkPTRatio_CheckedChanged);
            // 
            // grpCTRatio
            // 
            this.grpCTRatio.Controls.Add(this.txtCTRatio);
            this.grpCTRatio.Controls.Add(this.label44);
            this.grpCTRatio.Location = new System.Drawing.Point(18, 54);
            this.grpCTRatio.Name = "grpCTRatio";
            this.grpCTRatio.Size = new System.Drawing.Size(394, 52);
            this.grpCTRatio.TabIndex = 16;
            this.grpCTRatio.TabStop = false;
            this.grpCTRatio.Text = "CT Ratio";
            // 
            // txtCTRatio
            // 
            this.txtCTRatio.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtCTRatio.Location = new System.Drawing.Point(69, 20);
            this.txtCTRatio.MaxLength = 3;
            this.txtCTRatio.Name = "txtCTRatio";
            this.txtCTRatio.Size = new System.Drawing.Size(156, 20);
            this.txtCTRatio.TabIndex = 13;
            this.txtCTRatio.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCTRatio_KeyPress);
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label44.Location = new System.Drawing.Point(231, 23);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(129, 13);
            this.label44.TabIndex = 10;
            this.label44.Text = "* Valid Range (1-320)";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(12, 229);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(246, 91);
            this.label1.TabIndex = 17;
            this.label1.Text = resources.GetString("label1.Text");
            // 
            // frmCTPT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(457, 326);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.grpCT);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCTPT";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CT/PT Ratio";
            this.Load += new System.EventHandler(this.frmCTPT_Load);
            this.grpCT.ResumeLayout(false);
            this.grpCT.PerformLayout();
            this.grpPTRatio.ResumeLayout(false);
            this.grpPTRatio.PerformLayout();
            this.grpCTRatio.ResumeLayout(false);
            this.grpCTRatio.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpCT;
        private System.Windows.Forms.CheckBox chkCTRation;
        private System.Windows.Forms.GroupBox grpPTRatio;
        private System.Windows.Forms.TextBox txtPTRatio;
        private System.Windows.Forms.Label label231;
        private System.Windows.Forms.CheckBox chkPTRatio;
        private System.Windows.Forms.GroupBox grpCTRatio;
        private System.Windows.Forms.TextBox txtCTRatio;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnwrite;
        private System.Windows.Forms.Button btnread;
        private System.Windows.Forms.Label label1;

    }
}