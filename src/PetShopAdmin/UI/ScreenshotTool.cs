using PetShopAdmin.Models;
using PetShopAdmin.Services;
using PetShopAdmin.UI.Forms;

namespace PetShopAdmin.UI;

/// <summary>
/// Narzędzie pomocnicze do dokumentacji: uruchomione z parametrem
/// <c>--screenshots &lt;katalog&gt;</c> tworzy bazę demonstracyjną i zapisuje
/// zrzuty ekranu wszystkich widoków aplikacji do plików PNG.
/// </summary>
public static class ScreenshotTool
{
    public static void Capture(string directory)
    {
        Directory.CreateDirectory(directory);
        var dbPath = Path.Combine(directory, "demo.db");
        if (File.Exists(dbPath)) File.Delete(dbPath);
        var services = new AppServices(dbPath);

        using (var main = new MainForm(services) { StartPosition = FormStartPosition.Manual, Location = new Point(0, 0), Size = new Size(1500, 860) })
        {
            main.Show();
            foreach (var (section, file) in new[]
                     {
                         (MainForm.Section.Dashboard, "01_pulpit.png"),
                         (MainForm.Section.Products, "02_asortyment.png"),
                         (MainForm.Section.Orders, "03_zamowienia.png"),
                         (MainForm.Section.Customers, "04_klienci.png"),
                         (MainForm.Section.Suppliers, "05_dostawcy.png")
                     })
            {
                main.Navigate(section);
                Save(main, Path.Combine(directory, file));
            }
            main.Close();
        }

        var products = services.Products.GetAll();
        var food = products.OfType<Food>().First();
        var medicine = products.OfType<Medicine>().First(m => m.RequiresPrescription);

        Snap(new ProductEditForm(services, food), Path.Combine(directory, "06_edycja_karmy.png"));
        Snap(new ProductEditForm(services, medicine), Path.Combine(directory, "07_edycja_leku.png"));
        Snap(new SupplierEditForm(services, services.Suppliers.GetAll().First()), Path.Combine(directory, "08_dostawca.png"));
        Snap(new StockOperationForm(services, products.First(p => p.IsLowStock), StockOperationForm.Mode.Delivery), Path.Combine(directory, "09_dostawa.png"));

        var order = new OrderEditForm(services, null);
        order.SelectCustomer(services.Customers.GetAll().First().Id);
        order.AddLine(products.OfType<Accessory>().First().Id, 1);
        order.AddLine(food.Id, 2);
        Snap(order, Path.Combine(directory, "10_nowe_zamowienie.png"));

        var invalid = new CustomerEditForm(services, null);
        Snap(invalid, Path.Combine(directory, "11_klient.png"));
    }

    private static void Snap(Form form, string path)
    {
        form.StartPosition = FormStartPosition.Manual;
        form.Location = new Point(0, 0);
        form.Show();
        Save(form, path);
        form.Close();
        form.Dispose();
    }

    private static void Save(Form form, string path)
    {
        for (int i = 0; i < 5; i++) Application.DoEvents();
        using var bmp = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(bmp, new Rectangle(Point.Empty, form.Size));
        bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
    }
}
