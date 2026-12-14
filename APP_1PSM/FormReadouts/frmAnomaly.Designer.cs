namespace App_1Phase
{
    partial class frmAnomaly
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
            this.listViewAnamoly = new System.Windows.Forms.ListView();
            this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnPCBARead = new System.Windows.Forms.Button();
            this.grpFlashStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpFlashStatus
            // 
            this.grpFlashStatus.Controls.Add(this.listViewAnamoly);
            this.grpFlashStatus.Controls.Add(this.btnClose);
            this.grpFlashStatus.Controls.Add(this.btnPCBARead);
            this.grpFlashStatus.Location = new System.Drawing.Point(12, 6);
            this.grpFlashStatus.Name = "grpFlashStatus";
            this.grpFlashStatus.Size = new System.Drawing.Size(543, 344);
            this.grpFlashStatus.TabIndex = 4;
            this.grpFlashStatus.TabStop = false;
            // 
            // listViewAnamoly
            // 
            this.listViewAnamoly.AutoArrange = false;
            this.listViewAnamoly.BackColor = System.Drawing.SystemColors.Window;
            this.listViewAnamoly.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.listViewAnamoly.FullRowSelect = true;
            this.listViewAnamoly.GridLines = true;
            this.listViewAnamoly.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewAnamoly.Location = new System.Drawing.Point(6, 50);
            this.listViewAnamoly.Name = "listViewAnamoly";
            this.listViewAnamoly.Size = new System.Drawing.Size(530, 286);
            this.listViewAnamoly.TabIndex = 17;
            this.listViewAnamoly.UseCompatibleStateImageBehavior = false;
            this.listViewAnamoly.View = System.Windows.Forms.View.Details;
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
            this.btnClose.Location = new System.Drawing.Point(262, 14);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(94, 30);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnPCBARead
            // 
            this.btnPCBARead.Location = new System.Drawing.Point(153, 14);
            this.btnPCBARead.Name = "btnPCBARead";
            this.btnPCBARead.Size = new System.Drawing.Size(94, 30);
            this.btnPCBARead.TabIndex = 0;
            this.btnPCBARead.Text = "Read";
            this.btnPCBARead.UseVisualStyleBackColor = true;
            this.btnPCBARead.Click += new System.EventHandler(this.btnPCBARead_Click);
            // 
            // frmAnomaly
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(565, 355);
            this.Controls.Add(this.grpFlashStatus);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAnomaly";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Anomaly Status";
            this.Load += new System.EventHandler(this.frmReadFlashStatus_Load);
            this.grpFlashStatus.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpFlashStatus;
        private System.Windows.Forms.Button btnPCBARead;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ListView listViewAnamoly;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
    }
}