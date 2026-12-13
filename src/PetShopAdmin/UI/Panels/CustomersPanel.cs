using PetShopAdmin.Models;
using PetShopAdmin.Services;
using PetShopAdmin.UI.Forms;

namespace PetShopAdmin.UI.Panels;

/// <summary>Panel zarządzania klientami sklepu.</summary>
public class CustomersPanel : CrudPanelBase
{
    public override string Title => "Klienci";

    public CustomersPanel(AppServices services) : base(services) { }

    protected override void LoadData()
    {
        var orders = Services.Orders.GetAll().Where(o => o.Status != OrderStatus.Anulowane).ToList();
        var customers = Services.Customers.GetAll()
            .Where(c => Matches(SearchText, c.FullName, c.Email, c.Phone, c.Address));

        Bind(customers, c => c.Id, null,
            ("Imię i nazwisko", c => c.FullName),
            ("E-mail", c => c.Email),
            ("Telefon", c => c.Phone),
            ("Adres", c => c.Address),
            ("Zamówień", c => orders.Count(o => o.CustomerId == c.Id)),
            ("Wartość zamówień", c => orders.Where(o => o.CustomerId == c.Id).Sum(o => o.Total)),
            ("Klient od", c => c.CreatedAt.Date));
    }

    protected override void ConfigureColumns()
    {
        if (Grid.Columns["Klient od"] is { } c) c.DefaultCellStyle.Format = "dd.MM.yyyy";
        SetColumnWeight("Adres", 150);
        SetColumnWeight("Zamówień", 50);
    }

    protected override void AddItem()
    {
        using var f = new CustomerEditForm(Services, null);
        if (f.ShowDialog(this) == DialogResult.OK) RefreshData();
    }

    protected override void EditItem(int id)
    {
        var c = Services.Customers.GetById(id);
        if (c == null) return;
        using var f = new CustomerEditForm(Services, c);
        if (f.ShowDialog(this) == DialogResult.OK) RefreshData();
    }

    protected override string DeleteConfirmation(int id)
        => "Czy na pewno usunąć klienta? Klienta posiadającego zamówienia nie można usunąć.";

    protected override void DeleteItem(int id) => Services.Customers.Delete(id);
}
