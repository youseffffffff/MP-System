using Microsoft.VisualBasic.Logging;
using MPUI.AllDTOs;
using MPUI.Buyers;
using MPUI.Login;
using MPUI.Products;

namespace MPUI.Main
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static async Task Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.

            ApplicationConfiguration.Initialize();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);



            Application.Run(new frmLogin());




        }
    }
}