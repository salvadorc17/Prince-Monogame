using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace PrinceEditor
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
            Application.Run(new Form1());
            string System;
            OperatingSystem os = Environment.OSVersion;
            PlatformID pid = os.Platform;

            bool linux = pid == PlatformID.Unix;
            if (linux) System = "usr";
            
        }
    }
}
