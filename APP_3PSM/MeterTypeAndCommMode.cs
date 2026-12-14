using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Utilities;

namespace PMP
{
    public partial class MeterTypeAndCommMode : Form
    {
        public MeterTypeAndCommMode()
        {
            InitializeComponent();
        }

        private void RubyOrLTCT_Load(object sender, EventArgs e)
        {
            rdLTCT_3P4W.Checked=true;
            rdHTCT_3P4W_5A.Checked=false;
            rdHTCT_3P4W_1A.Checked=false;
            rdHTCT_3P3W.Checked=false;

            rdRS232_COM.Checked=true;
            rdRS485_COM.Checked = false;

            rdBaseRelease.Checked = true;
            rdTenderSupply.Checked = false;
            btnOK_Click(this,e);
        }   

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (rdHTCT_3P4W_1A.Checked)
            {
                MessageBox.Show("Wrong selection.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }

            if (rdTenderSupply.Checked)
            {
                if (cmbTenderSupplyName.Text.Trim() == "")
                {
                    MessageBox.Show("Please select Tender/Supply Name.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }            
            }

            Close();
        }

        public void SelectMeterType()
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void rdTenderSupply_Click(object sender, EventArgs e)
        {
            cmbTenderSupplyName.Enabled = true;
        }

        private void rdBaseRelease_Click(object sender, EventArgs e)
        {
            cmbTenderSupplyName.Enabled = false;
        }  
    }
}
