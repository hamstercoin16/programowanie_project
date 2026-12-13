using PetShopAdmin.Models;
using PetShopAdmin.Services;
using PetShopAdmin.UI.Forms;

namespace PetShopAdmin.UI.Panels;

/// <summary>Panel ewidencji asortymentu: karmy, akcesoria i leki.</summary>
public class ProductsPanel : CrudPanelBase
{
    private readonly ComboBox _category;
    private readonly CheckBox _lowOnly;

    public override string Title => "Asortyment i stany magazynowe";

    public ProductsPanel(AppServices services) : base(services)
    {
        _category = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120, Font = Theme.Base };
        _category.Items.Add("Wszystkie");
        foreach (var c in Enum.GetValues<ProductCategory>()) _category.Items.Add(c);
        _category.SelectedIndex = 0;
        _category.SelectedIndexChanged += (_, _) => RefreshData();
        AddToolbarControl(_category);

        _lowOnly = new CheckBox { Text = "Niski stan", AutoSize = true, Font = Theme.Base };
        _lowOnly.CheckedChanged += (_, _) => RefreshData();
        AddToolbarControl(_lowOnly);

        AddToolbarButton("Przyjęcie dostawy", ReceiveDelivery);
        AddToolbarButton("Korekta stanu", AdjustStock);
    }

    protected override void LoadData()
    {
        var category = _category.SelectedItem as ProductCategory?;
        var products = Services.Products.Search(SearchText, category)
            .Where(p => !_lowOnly.Checked || p.IsLowStock);

        Bind(products, p => p.Id,
            p => p.StockQuantity == 0 ? Theme.DangerRow : p.GetWarnings().Any() ? Theme.WarningRow : null,
            ("SKU", p => p.Sku),
            ("Nazwa", p => p.Name),
            ("Kategoria", p => p.Category.ToString()),
            ("Szczegóły", p => p.GetDetails()),
            ("Cena netto", p => p.Price),
            ("VAT", p => $"{p.VatRate * 100:0}%"),
            ("Cena brutto", p => p.GrossPrice),
            ("Stan", p => p.StockQuantity),
            ("Min.", p => p.MinStockLevel),
            ("Dostawca", p => p.SupplierName),
            ("Uwagi", p => string.Join(", ", p.GetWarnings())));
    }

    protected override void ConfigureColumns()
    {
        SetColumnWeight("SKU", 75);
        SetColumnWeight("Nazwa", 160);
        SetColumnWeight("Kategoria", 60);
        SetColumnWeight("Szczegóły", 170);
        SetColumnWeight("Cena netto", 55);
        SetColumnWeight("VAT", 35);
        SetColumnWeight("Cena brutto", 60);
        SetColumnWeight("Stan", 40);
        SetColumnWeight("Min.", 35);
        SetColumnWeight("Dostawca", 95);
        SetColumnWeight("Uwagi", 110);
    }

    protected override void AddItem()
    {
        using var f = new ProductEditForm(Services, null);
        if (f.ShowDialog(this) == DialogResult.OK) RefreshData();
    }

    protected override void EditItem(int id)
    {
        var p = Services.Products.GetById(id);
        if (p == null) return;
        using var f = new ProductEditForm(Services, p);
        if (f.ShowDialog(this) == DialogResult.OK) RefreshData();
    }

    protected override string DeleteConfirmation(int id)
        => $"Czy na pewno usunąć produkt \"{Services.Products.GetById(id)?.Name}\"?\n" +
           "Historia ruchów magazynowych produktu również zostanie usunięta.";

    protected override void DeleteItem(int id) => Services.Products.Delete(id);

    private void ReceiveDelivery() => OpenStockOperation(StockOperationForm.Mode.Delivery);

    private void AdjustStock() => OpenStockOperation(StockOperationForm.Mode.Correction);

    private void OpenStockOperation(StockOperationForm.Mode mode)
    {
        if (SelectedId is not int id) { ShowInfo("Zaznacz produkt na liście."); return; }
        var p = Services.Products.GetById(id);
        if (p == null) return;
        using var f = new StockOperationForm(Services, p, mode);
        if (f.ShowDialog(this) == DialogResult.OK) RefreshData();
    }
}
