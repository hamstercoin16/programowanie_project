using PetShopAdmin.Services;
using PetShopAdmin.UI;

namespace PetShopAdmin;

internal static class Program
{
    /// <summary>Punkt wejścia aplikacji.</summary>
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        if (args.Length >= 2 && args[0] == "--screenshots")
        {
            ScreenshotTool.Capture(args[1]);
            return;
        }

        AppServices services;
        try
        {
            var dbPath = Path.Combine(AppContext.BaseDirectory, "petshop.db");
            services = new AppServices(dbPath);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Nie udało się otworzyć bazy danych:\n" + ex.Message, "Błąd krytyczny",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new MainForm(services));
    }
}
