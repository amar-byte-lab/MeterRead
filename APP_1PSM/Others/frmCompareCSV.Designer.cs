namespace App_1Phase
{
    partial class frmCompareCSV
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lst1stFile = new System.Windows.Forms.ListBox();
            this.btnbrowse1stFile = new System.Windows.Forms.Button();
            this.txt1stFile = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lst2ndFile = new System.Windows.Forms.ListBox();
            this.btnCompare = new System.Windows.Forms.Button();
            this.txt2ndFile = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.lstSelected = new System.Windows.Forms.ListBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lst1stFile);
            this.groupBox1.Location = new System.Drawing.Point(6, 63);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(479, 347);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "1st File";
            // 
            // lst1stFile
            // 
            this.lst1stFile.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lst1stFile.FormattingEnabled = true;
            this.lst1stFile.HorizontalScrollbar = true;
            this.lst1stFile.ItemHeight = 16;
            this.lst1stFile.Location = new System.Drawing.Point(6, 19);
            this.lst1stFile.Name = "lst1stFile";
            this.lst1stFile.ScrollAlwaysVisible = true;
            this.lst1stFile.Size = new System.Drawing.Size(467, 324);
            this.lst1stFile.TabIndex = 5;
            this.lst1stFile.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lst1stFile_DrawItem);
            this.lst1stFile.DoubleClick += new System.EventHandler(this.lst1stFile_DoubleClick);
            this.lst1stFile.Click += new System.EventHandler(this.lst1stFile_Click);
            // 
            // btnbrowse1stFile
            // 
            this.btnbrowse1stFile.Location = new System.Drawing.Point(758, 10);
            this.btnbrowse1stFile.Name = "btnbrowse1stFile";
            this.btnbrowse1stFile.Size = new System.Drawing.Size(63, 41);
            this.btnbrowse1stFile.TabIndex = 4;
            this.btnbrowse1stFile.Text = "Browse";
            this.btnbrowse1stFile.UseVisualStyleBackColor = true;
            this.btnbrowse1stFile.Click += new System.EventHandler(this.btnbrowse1stFile_Click);
            // 
            // txt1stFile
            // 
            this.txt1stFile.Location = new System.Drawing.Point(77, 8);
            this.txt1stFile.Name = "txt1stFile";
            this.txt1stFile.Size = new System.Drawing.Size(675, 20);
            this.txt1stFile.TabIndex = 3;
            this.txt1stFile.Click += new System.EventHandler(this.txt1stFile_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "1st File Path :";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lst2ndFile);
            this.groupBox2.Location = new System.Drawing.Point(498, 63);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(477, 347);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "2nd File";
            // 
            // lst2ndFile
            // 
            this.lst2ndFile.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lst2ndFile.FormattingEnabled = true;
            this.lst2ndFile.HorizontalScrollbar = true;
            this.lst2ndFile.ItemHeight = 16;
            this.lst2ndFile.Location = new System.Drawing.Point(6, 19);
            this.lst2ndFile.Name = "lst2ndFile";
            this.lst2ndFile.ScrollAlwaysVisible = true;
            this.lst2ndFile.Size = new System.Drawing.Size(464, 324);
            this.lst2ndFile.TabIndex = 6;
            this.lst2ndFile.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lst2ndFile_DrawItem);
            this.lst2ndFile.DoubleClick += new System.EventHandler(this.lst2ndFile_DoubleClick);
            this.lst2ndFile.Click += new System.EventHandler(this.lst2ndFile_Click);
            // 
            // btnCompare
            // 
            this.btnCompare.Location = new System.Drawing.Point(827, 10);
            this.btnCompare.Name = "btnCompare";
            this.btnCompare.Size = new System.Drawing.Size(65, 41);
            this.btnCompare.TabIndex = 2;
            this.btnCompare.Text = "Compare";
            this.btnCompare.UseVisualStyleBackColor = true;
            this.btnCompare.Click += new System.EventHandler(this.btnCompare_Click);
            // 
            // txt2ndFile
            // 
            this.txt2ndFile.Location = new System.Drawing.Point(77, 30);
            this.txt2ndFile.Name = "txt2ndFile";
            this.txt2ndFile.Size = new System.Drawing.Size(675, 20);
            this.txt2ndFile.TabIndex = 2;
            this.txt2ndFile.Click += new System.EventHandler(this.txt2ndFile_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 31);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "2nd file Path :";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // lstSelected
            // 
            this.lstSelected.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstSelected.ForeColor = System.Drawing.Color.Navy;
            this.lstSelected.FormattingEnabled = true;
            this.lstSelected.HorizontalScrollbar = true;
            this.lstSelected.ItemHeight = 16;
            this.lstSelected.Location = new System.Drawing.Point(3, 413);
            this.lstSelected.Name = "lstSelected";
            this.lstSelected.ScrollAlwaysVisible = true;
            this.lstSelected.Size = new System.Drawing.Size(969, 84);
            this.lstSelected.TabIndex = 6;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnClose);
            this.groupBox3.Controls.Add(this.btnCompare);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.txt1stFile);
            this.groupBox3.Controls.Add(this.btnbrowse1stFile);
            this.groupBox3.Controls.Add(this.txt2ndFile);
            this.groupBox3.Location = new System.Drawing.Point(12, 2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(963, 55);
            this.groupBox3.TabIndex = 7;
            this.groupBox3.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(895, 10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(65, 41);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmCompareCSV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(981, 500);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.lstSelected);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCompareCSV";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Compare Two File";
            this.Load += new System.EventHandler(this.frmCompareCSV_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListBox lst1stFile;
        private System.Windows.Forms.Button btnbrowse1stFile;
        private System.Windows.Forms.TextBox txt1stFile;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ListBox lst2ndFile;
        private System.Windows.Forms.TextBox txt2ndFile;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnCompare;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.ListBox lstSelected;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnClose;
    }
}