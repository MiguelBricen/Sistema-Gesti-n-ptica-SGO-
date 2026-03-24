using System;
using System.Windows.Forms;
using SGO.WinForms.Forms;

namespace SGO.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmLogin());
        }
    }
}