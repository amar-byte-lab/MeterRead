using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Utilities;
namespace App_1Phase.Others
{
    public partial class frmSystemSettings : Form
    {
        SystemSettingsAccess objsysSetting = new SystemSettingsAccess();
        public frmSystemSettings()
        {
            InitializeComponent();
        }
        private void frmSystemSettings_Load(object sender, EventArgs e)
        {
            LoadSystemSettings();
        }
        private void LoadSystemSettings()
        {
            ChkIS15959Part1A5ClockFormat.Checked = objsysSetting.IS15959PART1Amendment5Clock;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
           this.Close();
        }

        private void frmSystemSettings_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Do you want to save the settings ? ", "PowerTool", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
            objsysSetting.IS15959PART1Amendment5Clock = ChkIS15959Part1A5ClockFormat.Checked;
            MessageBox.Show("Settings Saved Succesfuly.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
