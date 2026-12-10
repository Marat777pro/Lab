using System;
using System.Windows.Forms;

namespace RailwayUI
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new RailwayMainForm());
        }
    }
}