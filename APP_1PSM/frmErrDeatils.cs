using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
 

namespace App_1Phase
{
    public partial class frmErrDeatils : Form
    {
        public bool flgReadout;
       // DispalyMeterReadout objDisplayReadout;
        public frmErrDeatils()
        {
            flgReadout = false;
            //objDisplayReadout = new DispalyMeterReadout();
            InitializeComponent();
        }

        private void frmErrDeatils_Load(object sender, EventArgs e)
        {

        }

        private void frmErrDeatils_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (flgReadout == true)
            {
                //objDisplayReadout.ShowDialog();
            }
        }
    }
}
