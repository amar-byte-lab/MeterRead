using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
namespace App_1Phase
{
    public partial class fromProcessProgess : Form
    {
        public fromProcessProgess()
        {
            InitializeComponent();
        }
        private Thread worker;
        private void fromProcessProgess_Load(object sender, EventArgs e)
        {
            worker = new Thread(worker_DoWork);
            worker.Start();
        }
        private void worker_DoWork()
        {
            while (true) { }
            //taskbar.Visible = true;
            //taskbar.MarqueeAnimationSpeed = 10;
            //taskbar.Style = ProgressBarStyle.Marquee;
        }         
    }
}
