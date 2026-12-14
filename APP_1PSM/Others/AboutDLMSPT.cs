using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
//using Utilities;
using SystemSecurityLibrary; 
namespace App_1Phase
{
    public partial class AboutDLMSPT : Form
    {
        public AboutDLMSPT()
        {
            InitializeComponent();
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void AboutBCS_Load(object sender, EventArgs e)
        {
            MyCrypro oblcrypto = new MyCrypro();
            lblProductVersion.Text = SystemInfo.ProductVersion();
            lblproductname.Text = SystemInfo.GetCurrentProductName();
            label1.Text = SystemInfo.CopyRightsDetail() + "  " + "All Rights Reserved.";
            lblliciencedto.Text = "This Product is Licensed To : " +  System.Environment.MachineName.ToString(); 
        }       
    }
}
