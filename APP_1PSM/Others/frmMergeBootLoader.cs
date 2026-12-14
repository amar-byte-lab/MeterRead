using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
namespace App_1Phase.Others
{
    public partial class frmMergeBootLoader : Form
    {
        public frmMergeBootLoader()
        {
            InitializeComponent();
        }

        private void btnMerge_Click(object sender, EventArgs e)
        {
            lblmsg.Text = "";
            try
            {
                SaveFileDialog SaveFileDialog1 = new SaveFileDialog();
                SaveFileDialog1.Filter = "Merged Files (*.hex)|*.hex|All Files (*.*)|*.*";
                DialogResult result = SaveFileDialog1.ShowDialog();
                if (result != DialogResult.OK) return;
                string SaveFileName = SaveFileDialog1.FileName;
                ProcessStartInfo procInfo = new ProcessStartInfo();
                procInfo.FileName = AppDomain.CurrentDomain.BaseDirectory + "LNGBootLoaderMerger.exe";
                procInfo.Arguments = txtBootLoaderFile.Text + " " + txtApplicationFile.Text + " " + SaveFileName + " " + txtBootLoaderSize.Text;
                Process.Start(procInfo);
                lblmsg.ForeColor = Color.Green;
                lblmsg.Text = "Boot Loader File Merge operation Executed !";
              
            }
            catch (Exception ex)
            {
                lblmsg.ForeColor = Color.Red;
                lblmsg.Text = "Unable To Export Boot Loader File !";
                MessageBox.Show("Unable To Export Boot Loader File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
 
        private void btnBrowseBootloaderFile_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Boot Loader Files (*.hex)|*.hex";
            openFileDialog1.Title = "Boot Loader Files";
            openFileDialog1.FileName = "";
            if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
            txtBootLoaderFile.Text = openFileDialog1.FileName;
        }
        private void btnBrowseApplicationFile_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Application Files (*.hex)|*.hex";
            openFileDialog1.Title = "Application Files";
            openFileDialog1.FileName = "";
            if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
            txtApplicationFile.Text = openFileDialog1.FileName;
        }

        private void txtBootLoaderSize_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void frmMergeBootLoader_Load(object sender, EventArgs e)
        {
            lblmsg.Text = "";
        }
    }
}
