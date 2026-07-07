using System;
using System.Windows.Forms;
using ZagsCoursework.Forms;

namespace ZagsCoursework
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new StartForm());
        }
    }
}