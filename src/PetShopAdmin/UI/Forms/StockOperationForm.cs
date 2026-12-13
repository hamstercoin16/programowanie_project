using PetShopAdmin.Models;
using PetShopAdmin.Services;

namespace PetShopAdmin.UI.Forms;

/// <summary>Okno przyjęcia dostawy lub korekty stanu magazynowego produktu.</summary>
public class StockOperationForm : EditFormBase
{
    public enum Mode { Delivery, Correction }

    private readonly Product _product;
    private readonly Mode _mode;
    private readonly NumericUpDown _quantity;
    private readonly TextBox _reference;

    public StockOperationForm(AppServices services, Product product, Mode mode)
        : base(services,
            mode == Mode.Delivery ? "Przyjęcie dostawy" : "Korekta stanu magazynowego",
            $"{product.Name} ({product.Sku}) • aktualny stan: {product.StockQuantity} szt.")
    {
        _product = product;
        _mode = mode;

        AddField("Dostawca", new Label { Text = string.IsNullOrEmpty(product.SupplierName) ? "(brak)" : product.SupplierName, AutoSize = true });
        if (mode == Mode.Delivery)
        {
            _quantity = AddField("Ilość przyjęta [szt.] *", NewNumber(Math.Max(1, product.MinStockLevel * 2), 1, 100000));
            _reference = AddField("Dokument dostawy", NewText($"PZ/{DateTime.Today:yyyy/MM}/"));
        }
        else
        {
            _quantity = AddField("Stan rzeczywisty [szt.] *", NewNumber(product.StockQuantity, 0, 100000));
            _reference = AddField("Powód korekty", NewText("Inwentaryzacja"));
        }
    }

    protected override void SaveChanges()
    {
        if (_mode == Mode.Delivery)
            Services.Inventory.ReceiveDelivery(_product.Id, (int)_quantity.Value, _reference.Text);
        else
            Services.Inventory.AdjustStock(_product.Id, (int)_quantity.Value, _reference.Text);
    }
}
