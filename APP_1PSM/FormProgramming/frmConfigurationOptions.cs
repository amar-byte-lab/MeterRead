using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace App_1Phase.FormsInitialisation
{
    public partial class frmConfigurationOptions : Form
    {
        public frmConfigurationOptions()
        {
            InitializeComponent();
        }

        private void chkSelectALL_CheckedChanged(object sender, EventArgs e)
        {
            Control.ControlCollection objselectedOption = this.grpDisplayParaControl.Controls;
            foreach (Control C in objselectedOption) ((CheckBox)C).Checked = chkSelectALL.Checked;
            
        }
    }
}
