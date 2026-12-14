using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace APP_E150MicroStar
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmConfiguration_MSD(""));
        }
    }
}
