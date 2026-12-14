using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Utilities;
using System.IO;
namespace App_1Phase.Others
{
    public partial class frmProgramCRCGenerator : Form
    {
        public frmProgramCRCGenerator()
        {
            InitializeComponent();
        }

        private void btnBrowseCFH_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialog1.Filter = "Readout Files (*.xml)|*.XML";
                openFileDialog1.Title = "Please Select Readout XML File";
                openFileDialog1.FileName = "";
                if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                txtcfhFile.Text = openFileDialog1.FileName;
                
                if (!File.Exists(txtcfhFile.Text))
                {
                    MessageBox.Show("Please Select Valid File  !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (XMLFileHandle.UpdateChecksumFromXml(txtcfhFile.Text).Length < 1)
            {
                MessageBox.Show("Error in file generation !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
               // objLI.DisplayStatusMsg("Error in file generation", true);
                return;
            }
            MessageBox.Show("CRC Generated for the Selected file !", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
