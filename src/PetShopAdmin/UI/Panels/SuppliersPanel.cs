using PetShopAdmin.Services;
using PetShopAdmin.UI.Forms;

namespace PetShopAdmin.UI.Panels;

/// <summary>Panel zarządzania dostawcami.</summary>
public class SuppliersPanel : CrudPanelBase
{
    public override string Title => "Dostawcy";

    public SuppliersPanel(AppServices services) : base(services) { }

    protected override void LoadData()
    {
        var suppliers = Services.Suppliers.GetAll()
            .Where(s => Matches(SearchText, s.CompanyName, s.Nip, s.ContactPerson, s.Email, s.Address));
        var counts = Services.Products.GetAll()
            .Where(p => p.SupplierId.HasValue)
            .GroupBy(p => p.SupplierId!.Value)
            .ToDictionary(g => g.Key, g => g.Count());

        Bind(suppliers, s => s.Id, null,
            ("Nazwa firmy", s => s.CompanyName),
            ("NIP", s => s.Nip),
            ("Osoba kontaktowa", s => s.ContactPerson),
            ("E-mail", s => s.Email),
            ("Telefon", s => s.Phone),
            ("Adres", s => s.Address),
            ("Produktów", s => counts.GetValueOrDefault(s.Id)));
    }

    protected override void ConfigureColumns()
    {
        SetColumnWeight("Nazwa firmy", 140);
        SetColumnWeight("NIP", 70);
        SetColumnWeight("Adres", 170);
        SetColumnWeight("Produktów", 50);
    }

    protected override void AddItem()
    {
        using var f = new SupplierEditForm(Services, null);
        if (f.ShowDialog(this) == DialogResult.OK) RefreshData();
    }

    protected override void EditItem(int id)
    {
        var s = Services.Suppliers.GetById(id);
        if (s == null) return;
        using var f = new SupplierEditForm(Services, s);
        if (f.ShowDialog(this) == DialogResult.OK) RefreshData();
    }

    protected override string DeleteConfirmation(int id)
    {
        int n = Services.Suppliers.CountProducts(id);
        return n == 0
            ? "Czy na pewno usunąć zaznaczonego dostawcę?"
            : $"Dostawca jest przypisany do {n} produktów. Po usunięciu produkty pozostaną bez dostawcy.\nKontynuować?";
    }

    protected override void DeleteItem(int id) => Services.Suppliers.Delete(id);
}
