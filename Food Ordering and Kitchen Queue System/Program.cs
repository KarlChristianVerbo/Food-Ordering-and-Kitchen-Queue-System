using System;
using System.Configuration;
using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.DBContext;
using Food_Ordering_and_Kitchen_Queue_System.Services;
using Food_Ordering_and_Kitchen_Queue_System.UI;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // The last safety net: an unexpected error shows a message instead of closing the program.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) => Ui.ShowError(null, e.Exception);

            string connectionString;
            try
            {
                connectionString = ConfigurationManager.ConnectionStrings["OrderNamoDB"].ConnectionString;
                new DatabaseInitializer(connectionString).EnsureCreated();
            }
            catch (Exception error)
            {
                MessageBox.Show("OrderNamo cannot open its database.\n\n"
                    + "Please start MySQL in the XAMPP Control Panel, and check the connection string in App.config.\n\n"
                    + "Details: " + error.Message, "OrderNamo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new Form1(new AppServices(connectionString)));
        }
    }
}
