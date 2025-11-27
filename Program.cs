using gsbMonolith.DAO;
using gsbMonolith.Forms;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace gsbMonolith
{
    internal static class Program
    {
        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();
        /// <summary>
        ///  Le point d'entrée de l'application
        /// </summary>
        [STAThread]
        static void Main()
        {
 https://aka.ms/applicationconfiguration.

            ApplicationConfiguration.Initialize();
#if DEBUG
            AllocConsole();
            var UserDao = new UserDAO();
            // Identifiants de test pour accéder rapidement à l'application
            var connectedUser = UserDao.Login("mohamed-du-69780@hotmail.fr", "password");
            if (connectedUser == null)
            {
                MessageBox.Show("Échec de la connexion. Veuillez vérifier vos identifiants.");
            }
            else
            {
                Application.Run(new Forms.UserForm(connectedUser));
            }
#else
            Application.Run(new Forms.MainForm());
#endif
        }
    }
}