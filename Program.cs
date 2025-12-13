using System.Runtime.InteropServices;
using gsbMonolith.DAO;

namespace gsbMonolith
{
    internal static class Program
    {
        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();
        /// <summary>
        ///  Le point d'entr�e de l'application
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
#if DEBUG
            AllocConsole();
#endif
            Application.Run(new Forms.MainForm());
        }
    }
}
