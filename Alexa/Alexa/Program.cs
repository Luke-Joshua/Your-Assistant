using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Your_AI.Properties;
using System.Windows.Forms;

namespace Your_AI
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
            Application.SetCompatibleTextRenderingDefault(true);
            
            new Form1().Show();

            Application.Run();
        }


    }
}
