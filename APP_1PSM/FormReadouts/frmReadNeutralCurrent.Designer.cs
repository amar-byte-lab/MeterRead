namespace App_1Phase
{
    partial class frmReadNeutralCurrent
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
            this.grpReadNeutralCurrent = new System.Windows.Forms.GroupBox();
            this.label204 = new System.Windows.Forms.Label();
            this.txtNeutral = new System.Windows.Forms.TextBox();
            this.btnNeutralRead = new System.Windows.Forms.Button();
            this.lblOBIS = new System.Windows.Forms.Label();
            this.txtOBIS = new System.Windows.Forms.TextBox();
            this.txtattri = new System.Windows.Forms.TextBox();
            this.lblAttri = new System.Windows.Forms.Label();
            this.txtClassid = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.grpReadNeutralCurrent.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpReadNeutralCurrent
            // 
            this.grpReadNeutralCurrent.Controls.Add(this.label204);
            this.grpReadNeutralCurrent.Controls.Add(this.txtNeutral);
            this.grpReadNeutralCurrent.Location = new System.Drawing.Point(102, 29);
            this.grpReadNeutralCurrent.Name = "grpReadNeutralCurrent";
            this.grpReadNeutralCurrent.Size = new System.Drawing.Size(203, 81);
            this.grpReadNeutralCurrent.TabIndex = 3;
            this.grpReadNeutralCurrent.TabStop = false;
            this.grpReadNeutralCurrent.Text = "Neutral Current";
            // 
            // label204
            // 
            this.label204.AutoSize = true;
            this.label204.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label204.Location = new System.Drawing.Point(179, 41);
            this.label204.Name = "label204";
            this.label204.Size = new System.Drawing.Size(18, 16);
            this.label204.TabIndex = 2;
            this.label204.Text = "A";
            // 
            // txtNeutral
            // 
            this.txtNeutral.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNeutral.Location = new System.Drawing.Point(46, 35);
            this.txtNeutral.Name = "txtNeutral";
            this.txtNeutral.Size = new System.Drawing.Size(127, 22);
            this.txtNeutral.TabIndex = 0;
            // 
            // btnNeutralRead
            // 
            this.btnNeutralRead.Location = new System.Drawing.Point(234, 194);
            this.btnNeutralRead.Name = "btnNeutralRead";
            this.btnNeutralRead.Size = new System.Drawing.Size(71, 40);
            this.btnNeutralRead.TabIndex = 1;
            this.btnNeutralRead.Text = "Read";
            this.btnNeutralRead.UseVisualStyleBackColor = true;
            this.btnNeutralRead.Click += new System.EventHandler(this.btnNeutralRead_Click);
            // 
            // lblOBIS
            // 
            this.lblOBIS.AutoSize = true;
            this.lblOBIS.Location = new System.Drawing.Point(99, 123);
            this.lblOBIS.Name = "lblOBIS";
            this.lblOBIS.Size = new System.Drawing.Size(38, 13);
            this.lblOBIS.TabIndex = 4;
            this.lblOBIS.Text = "OBIS :";
            // 
            // txtOBIS
            // 
            this.txtOBIS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOBIS.Location = new System.Drawing.Point(148, 116);
            this.txtOBIS.Name = "txtOBIS";
            this.txtOBIS.Size = new System.Drawing.Size(157, 20);
            this.txtOBIS.TabIndex = 5;
            // 
            // txtattri
            // 
            this.txtattri.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtattri.Location = new System.Drawing.Point(148, 142);
            this.txtattri.Name = "txtattri";
            this.txtattri.Size = new System.Drawing.Size(157, 20);
            this.txtattri.TabIndex = 7;
            // 
            // lblAttri
            // 
            this.lblAttri.AutoSize = true;
            this.lblAttri.Location = new System.Drawing.Point(99, 149);
            this.lblAttri.Name = "lblAttri";
            this.lblAttri.Size = new System.Drawing.Size(52, 13);
            this.lblAttri.TabIndex = 6;
            this.lblAttri.Text = "Attribute :";
            // 
            // txtClassid
            // 
            this.txtClassid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtClassid.Location = new System.Drawing.Point(148, 168);
            this.txtClassid.Name = "txtClassid";
            this.txtClassid.Size = new System.Drawing.Size(157, 20);
            this.txtClassid.TabIndex = 9;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(99, 175);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "ClassID :";
            // 
            // frmReadNeutralCurrent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(436, 279);
            this.Controls.Add(this.txtClassid);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtattri);
            this.Controls.Add(this.lblAttri);
            this.Controls.Add(this.txtOBIS);
            this.Controls.Add(this.lblOBIS);
            this.Controls.Add(this.grpReadNeutralCurrent);
            this.Controls.Add(this.btnNeutralRead);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReadNeutralCurrent";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Read Neutral Current";
            this.Load += new System.EventHandler(this.frmReadNeutralCurrent_Load);
            this.grpReadNeutralCurrent.ResumeLayout(false);
            this.grpReadNeutralCurrent.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpReadNeutralCurrent;
        private System.Windows.Forms.Label label204;
        private System.Windows.Forms.Button btnNeutralRead;
        private System.Windows.Forms.TextBox txtNeutral;
        private System.Windows.Forms.Label lblOBIS;
        private System.Windows.Forms.TextBox txtOBIS;
        private System.Windows.Forms.TextBox txtattri;
        private System.Windows.Forms.Label lblAttri;
        private System.Windows.Forms.TextBox txtClassid;
        private System.Windows.Forms.Label label2;
    }
}