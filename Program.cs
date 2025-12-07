using System;
using System.Windows.Forms;

namespace NET_LAB_6_BITS_241_Zaritskaya
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}

