using System;
using System.Windows.Forms;
using Tyuiu.UstuzhaninAA.Sprint6.Task4.V28;

namespace Tyuiu.UstuzhaninAA.Sprint6.Task5.V20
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
