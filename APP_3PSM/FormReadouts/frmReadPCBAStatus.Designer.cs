namespace APP_3Phase
{
    partial class frmReadFlashStatus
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
            this.grpFlashStatus = new System.Windows.Forms.GroupBox();
            this.listViewPcbaStatus = new System.Windows.Forms.ListView();
            this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnPCBARead = new System.Windows.Forms.Button();
            this.grpFlashStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpFlashStatus
            // 
            this.grpFlashStatus.Controls.Add(this.listViewPcbaStatus);
            this.grpFlashStatus.Controls.Add(this.btnClose);
            this.grpFlashStatus.Controls.Add(this.btnPCBARead);
            this.grpFlashStatus.Location = new System.Drawing.Point(12, 12);
            this.grpFlashStatus.Name = "grpFlashStatus";
            this.grpFlashStatus.Size = new System.Drawing.Size(549, 466);
            this.grpFlashStatus.TabIndex = 4;
            this.grpFlashStatus.TabStop = false;
            this.grpFlashStatus.Text = "PCBA Status";
            // 
            // listViewPcbaStatus
            // 
            this.listViewPcbaStatus.AutoArrange = false;
            this.listViewPcbaStatus.BackColor = System.Drawing.SystemColors.Window;
            this.listViewPcbaStatus.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.listViewPcbaStatus.FullRowSelect = true;
            this.listViewPcbaStatus.GridLines = true;
            this.listViewPcbaStatus.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewPcbaStatus.Location = new System.Drawing.Point(6, 46);
            this.listViewPcbaStatus.Name = "listViewPcbaStatus";
            this.listViewPcbaStatus.Size = new System.Drawing.Size(529, 404);
            this.listViewPcbaStatus.TabIndex = 15;
            this.listViewPcbaStatus.UseCompatibleStateImageBehavior = false;
            this.listViewPcbaStatus.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Parameters";
            this.columnHeader1.Width = 250;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Value";
            this.columnHeader2.Width = 275;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(263, 11);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(94, 29);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnPCBARead
            // 
            this.btnPCBARead.Location = new System.Drawing.Point(154, 11);
            this.btnPCBARead.Name = "btnPCBARead";
            this.btnPCBARead.Size = new System.Drawing.Size(94, 29);
            this.btnPCBARead.TabIndex = 0;
            this.btnPCBARead.Text = "Read";
            this.btnPCBARead.UseVisualStyleBackColor = true;
            this.btnPCBARead.Click += new System.EventHandler(this.btnPCBARead_Click);
            // 
            // frmReadFlashStatus
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(574, 489);
            this.Controls.Add(this.grpFlashStatus);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReadFlashStatus";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PCBA Status";
            this.Load += new System.EventHandler(this.frmReadFlashStatus_Load);
            this.grpFlashStatus.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpFlashStatus;
        private System.Windows.Forms.Button btnPCBARead;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ListView listViewPcbaStatus;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
    }
}