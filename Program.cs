using BeeSys.Wasp3D.Utility;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BeeSys.Wasp3d.Utilities
{
    /// <summary>
    /// Application startup.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application. Sets the configuration file and the assembly probing paths.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // .NET 10: the managed entry assembly is the .dll, so ConfigurationManager resolves
            // "<AssemblyName>.dll.config". The setup ships only the .exe.config — point
            // the config system at it before anything reads a setting.
            AppDomain.CurrentDomain.SetData("APP_CONFIG_FILE",
                Path.Combine(AppContext.BaseDirectory,
                    Assembly.GetExecutingAssembly().GetName().Name + ".exe.config"));

            CAssemblyResolver.AddDefaultPath();
            Run();
        }

        /// <summary>
        /// Runs the main form. Kept separate from Main so that no WASP3D assembly is loaded before the probing paths are registered.
        /// </summary>
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void Run()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //.NET Framework default font, the designer layout is based on it
            Application.SetDefaultFont(new Font("Microsoft Sans Serif", 8.25f));
            Application.Run(new frmPlaylist());
            //WASP3D libraries leave foreground threads running (UDTHandler.ReadQueueData),
            //which would keep the process alive after the form is closed
            Environment.Exit(0);
        }
    }
}
