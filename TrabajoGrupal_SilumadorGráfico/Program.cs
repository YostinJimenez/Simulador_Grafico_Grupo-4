using System;
using System.Windows.Forms;

namespace TrabajoGrupal_SilumadorGráfico
{
    internal static class Program
    {
        /// <summary>
        /// Main entry point for the application. Supports '--verify' for automated mathematical tests and evidence generation.
        /// </summary>
        [STAThread]
        static int Main(string[] args)
        {
            if (args != null && args.Length > 0 && string.Equals(args[0], "--verify", StringComparison.OrdinalIgnoreCase))
            {
                return VerificationRunner.Run();
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
            return 0;
        }
    }
}
