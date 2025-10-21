using DevExpress.Xpo;
using DevExpress.Xpo.DB;

namespace Test_technique_Bastien_Bouquin
{
    internal static class Program
    {

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            string connectionString = @"XpoProvider=MSSqlServer;Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename|DataDirectory|\database.mdf;integrated security=true;Connect Timeout=30;";
            XpoDefault.DataLayer = XpoDefault.GetDataLayer(connectionString, AutoCreateOption.DatabaseAndSchema);
            Application.Run(new MainView());
        }
    }
}