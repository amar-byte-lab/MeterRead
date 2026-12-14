namespace App_1Phase
{
    partial class RegisterProduct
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
            this.GrpCompanyDetail = new System.Windows.Forms.GroupBox();
            this.btnprofinish = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnproclose = new System.Windows.Forms.Button();
            this.btnproback = new System.Windows.Forms.Button();
            this.txt_ProductCode = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.GrpCompanyDetail.SuspendLayout();
            this.SuspendLayout();
            // 
            // GrpCompanyDetail
            // 
            this.GrpCompanyDetail.Controls.Add(this.label1);
            this.GrpCompanyDetail.Controls.Add(this.btnprofinish);
            this.GrpCompanyDetail.Controls.Add(this.label2);
            this.GrpCompanyDetail.Controls.Add(this.btnproclose);
            this.GrpCompanyDetail.Controls.Add(this.btnproback);
            this.GrpCompanyDetail.Controls.Add(this.txt_ProductCode);
            this.GrpCompanyDetail.Location = new System.Drawing.Point(12, 12);
            this.GrpCompanyDetail.Name = "GrpCompanyDetail";
            this.GrpCompanyDetail.Size = new System.Drawing.Size(562, 106);
            this.GrpCompanyDetail.TabIndex = 12;
            this.GrpCompanyDetail.TabStop = false;
            this.GrpCompanyDetail.Enter += new System.EventHandler(this.GrpCompanyDetail_Enter);
            // 
            // btnprofinish
            // 
            this.btnprofinish.Location = new System.Drawing.Point(235, 50);
            this.btnprofinish.Name = "btnprofinish";
            this.btnprofinish.Size = new System.Drawing.Size(123, 32);
            this.btnprofinish.TabIndex = 20;
            this.btnprofinish.Text = "Generate License File";
            this.btnprofinish.UseVisualStyleBackColor = true;
            this.btnprofinish.Click += new System.EventHandler(this.btnprofinish_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(25, 13);
            this.label2.TabIndex = 17;
            this.label2.Text = "Key";
            // 
            // btnproclose
            // 
            this.btnproclose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnproclose.Location = new System.Drawing.Point(489, 50);
            this.btnproclose.Name = "btnproclose";
            this.btnproclose.Size = new System.Drawing.Size(67, 32);
            this.btnproclose.TabIndex = 4;
            this.btnproclose.Text = "Cancel";
            this.btnproclose.UseVisualStyleBackColor = true;
            this.btnproclose.Click += new System.EventHandler(this.btnproclose_Click);
            // 
            // btnproback
            // 
            this.btnproback.Location = new System.Drawing.Point(363, 50);
            this.btnproback.Name = "btnproback";
            this.btnproback.Size = new System.Drawing.Size(120, 32);
            this.btnproback.TabIndex = 3;
            this.btnproback.Text = "Register";
            this.btnproback.UseVisualStyleBackColor = true;
            this.btnproback.Click += new System.EventHandler(this.btnproback_Click);
            // 
            // txt_ProductCode
            // 
            this.txt_ProductCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txt_ProductCode.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_ProductCode.Location = new System.Drawing.Point(37, 12);
            this.txt_ProductCode.MaxLength = 110;
            this.txt_ProductCode.Multiline = true;
            this.txt_ProductCode.Name = "txt_ProductCode";
            this.txt_ProductCode.Size = new System.Drawing.Size(519, 34);
            this.txt_ProductCode.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(76, 85);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(424, 13);
            this.label1.TabIndex = 20;
            this.label1.Text = "Note : Click on Generate License File and send file to your vendor to get the pro" +
                "duct key";
            // 
            // RegisterProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(581, 124);
            this.Controls.Add(this.GrpCompanyDetail);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RegisterProduct";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Register Product";
            this.Load += new System.EventHandler(this.RegisterProduct_Load);
            this.GrpCompanyDetail.ResumeLayout(false);
            this.GrpCompanyDetail.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox GrpCompanyDetail;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnproclose;
        private System.Windows.Forms.Button btnproback;
        private System.Windows.Forms.TextBox txt_ProductCode;
        private System.Windows.Forms.Button btnprofinish;
        private System.Windows.Forms.Label label1;

    }
}