using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace App_1Phase.Others
{
    public partial class frmimgfilename : Form
    {
        // member variables declare Here
        public string mypath;
        public Utilities.GlobalVariable.METERTYPE metertype; 

        public frmimgfilename()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                rtfilenamedetails.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            // limitation of versioning for 1P smart meter
            int MINORVERSIONLENGTH = 14;
            int MAJORVERSIONLENGTH = 9;

            // limitation of versioning for 3P smart meter
            if (metertype == Utilities.GlobalVariable.METERTYPE.E450) { MINORVERSIONLENGTH = 14; MAJORVERSIONLENGTH = 9; }

            // check for minor version is correct or not
            if (txtminor.TextLength != MINORVERSIONLENGTH)
            {
                MessageBox.Show("Please enter valid minor version detais", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtminor.Focus();
                return;
            }

            // check for major version is correct or not
            if (txtmajor.TextLength != MAJORVERSIONLENGTH)
            {
                MessageBox.Show("Please enter valid major version detais", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                txtmajor.Focus();
                return;
            }

            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                rtfilenamedetails.Text = folderBrowserDialog1.SelectedPath;
                
                // Prepare the path and file name as per instruction
                mypath = rtfilenamedetails.Text + "\\" + lbmetertype.Text + "-0" + txtminor.Text + "." + txtmajor.Text + ".bin";

                if (metertype == Utilities.GlobalVariable.METERTYPE.E450)
                    mypath = rtfilenamedetails.Text + "\\" + lbmetertype.Text + "-" + txtminor.Text + txtmajor.Text + ".bin";

                this.DialogResult = DialogResult.OK;

                this.Close();
            }

        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmimgfilename_Load(object sender, EventArgs e)
        {
            if (metertype == Utilities.GlobalVariable.METERTYPE.E350)
                lbmetertype.Text = @"SM_110";
            else
            {
                // update the settings for 3P smart meter
                txtminor.MaxLength = 14;
                txtmajor.MaxLength = 9;
                lbmetertype.Text = "SM_310";
                lbfirstbyte.Text = "";
                //lbsecondbyte.Text = "";
            }
        }
    }
}
