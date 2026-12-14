using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace LNGBootLoaderMerger
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
           int objint;
            //--------------mot to bin file Export Method-------------------------
           if (args.Length == 3)
            {
                if (args.Length < 2) { MessageBox.Show("Invalid Arguments !", "L+G", MessageBoxButtons.OK, MessageBoxIcon.Stop); return; }
                if (args[1].Length != 6) { MessageBox.Show("Invalid Arguments Type Length !", "L+G", MessageBoxButtons.OK, MessageBoxIcon.Stop); return; }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new frmBootLoader(args[0], args[1], args[2]));
            }
           else //------------------------Bin File Merger Method-----------------
           {
               if (args.Length <= 3) { MessageBox.Show("Invalid Arguments !", "L+G", MessageBoxButtons.OK, MessageBoxIcon.Stop); return; }
               if (!Int32.TryParse(args[3], out objint)) { MessageBox.Show("Invalid Argument Types !", "L+G", MessageBoxButtons.OK, MessageBoxIcon.Stop); return; }
               Application.EnableVisualStyles();
               Application.SetCompatibleTextRenderingDefault(false);
               Application.Run(new frmBootLoader(args[0], args[1], args[2], args[3]));
           }
           
            Application.Exit();
        }
    }
}
