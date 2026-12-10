using System;
using System.Windows.Forms;

namespace Tyuiu.UstuzhaninAA.Sprint6.Task0.V26
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormMain());
        }
    }
}
