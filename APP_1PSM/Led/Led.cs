using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using Starlight;

using PictureBoxLED16x16;
using PictureBoxLEDS;

namespace Starlight
{
    class Led
    {
        public static void Ping(ref IBitmapLED lb)
        {
            lb.LedOn();
            Application.DoEvents();
            Thread.Sleep(150);
            lb.LedOff();
            Application.DoEvents();
        }

        public static void Ping(ref Label lb, bool opt)
        {
            if (opt)
                lb.BackColor = Color.Red;
            else
                lb.BackColor = Color.OliveDrab;

            Application.DoEvents();
            Thread.Sleep(100);
            lb.BackColor = Color.Gainsboro;
            Application.DoEvents();
        }
    }
}
