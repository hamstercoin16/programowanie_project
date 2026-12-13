using PetShopAdmin.Data;
using PetShopAdmin.Models;
using PetShopAdmin.Services;

namespace PetShopAdmin.UI.Forms;

/// <summary>
/// Formularz dodawania i edycji produktu. Zestaw widocznych pól zależy od
/// konkretnej klasy produktu (karma, akcesorium, lek).
/// </summary>
public class ProductEditForm : EditFormBase
{
    private Product _product;
    private readonly bool _isNew;

    private readonly ComboBox _category;
    private readonly TextBox _name, _sku, _description;
    private readonly NumericUpDown _price, _minStock, _initialStock;
    private readonly ComboBox _supplier, _animal;
    private readonly NumericUpDown _weight;
    private readonly DateTimePicker _expiry;
    private readonly TextBox _material, _size, _substance;
    private readonly CheckBox _prescription;

    public ProductEditForm(AppServices services, Product? product)
        : base(services,
            product == null ? "Nowy produkt" : "Edycja produktu",
            product == null ? "Uzupełnij dane nowej pozycji asortymentu." : $"{product.Name} • stan: {product.StockQuantity} szt.")
    {
        _isNew = product == null;
        _product = product ?? ProductFactory.Create(ProductCategory.Karma);

        _category = AddField("Kategoria", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList });
        foreach (var c in Enum.GetValues<ProductCategory>()) _category.Items.Add(c);
        _category.SelectedItem = _product.Category;
        _category.Enabled = _isNew; // typu istniejącego produktu nie można zmienić
        _category.SelectedIndexChanged += (_, _) => OnCategoryChanged();

        _name = AddField("Nazwa *", NewText(_product.Name));
        _sku = AddField("Kod SKU *", NewText(_product.Sku, 20));
        _sku.CharacterCasing = CharacterCasing.Upper;
        _price = AddField("Cena netto [zł] *", NewNumber(_product.Price, 0, 100000, 2));
        _minStock = AddField("Stan minimalny", NewNumber(_product.MinStockLevel, 0, 100000));
        _initialStock = AddField("Stan początkowy", NewNumber(0, 0, 100000));
        SetFieldVisible(_initialStock, _isNew);

        _supplier = AddField("Dostawca", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList });
        _supplier.Items.Add("(brak)");
        foreach (var s in services.Suppliers.GetAll()) _supplier.Items.Add(s);
        _supplier.SelectedItem = _supplier.Items.OfType<Supplier>().FirstOrDefault(s => s.Id == _product.SupplierId) ?? (object)"(brak)";

        _animal = AddField("Przeznaczenie", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList });
        foreach (var a in Enum.GetValues<AnimalType>()) _animal.Items.Add(a);

        _weight = AddField("Gramatura [kg] *", NewNumber(1, 0, 100, 3));
        _expiry = AddField("Termin ważności", new DateTimePicker { Format = DateTimePickerFormat.Short, ShowCheckBox = true });
        _material = AddField("Materiał", NewText(maxLength: 60));
        _size = AddField("Rozmiar", NewText(maxLength: 20));
        _substance = AddField("Substancja czynna *", NewText(maxLength: 80));
        _prescription = AddField("Wydawanie", new CheckBox { Text = "Lek na receptę", AutoSize = true });
        _description = AddField("Opis", NewText(_product.Description, 500));
        _description.Multiline = true;
        _description.Height = 60;

        LoadSpecificFields();
        UpdateFieldVisibility();
    }

    private void OnCategoryChanged()
    {
        if (_category.SelectedItem is ProductCategory c && c != _product.Category)
        {
            _product = ProductFactory.Create(c);
            LoadSpecificFields();
            UpdateFieldVisibility();
        }
    }

    /// <summary>Wypełnia pola specyficzne dla klasy produktu.</summary>
    private void LoadSpecificFields()
    {
        _expiry.Value = DateTime.Today.AddMonths(12);
        _expiry.Checked = false;
        switch (_product)
        {
            case Food f:
                _animal.SelectedItem = f.AnimalType;
                if (f.WeightKg > 0) _weight.Value = f.WeightKg;
                if (f.ExpiryDate is { } fe) { _expiry.Value = fe; _expiry.Checked = true; }
                break;
            case Accessory a:
                _animal.SelectedItem = a.AnimalType;
                _material.Text = a.Material;
                _size.Text = a.Size;
                break;
            case Medicine m:
                _animal.SelectedItem = m.AnimalType;
                _substance.Text = m.ActiveSubstance;
                _prescription.Checked = m.RequiresPrescription;
                if (m.ExpiryDate is { } me) { _expiry.Value = me; _expiry.Checked = true; }
                else _expiry.Checked = true;
                break;
        }
    }

    private void UpdateFieldVisibility()
    {
        SetFieldVisible(_weight, _product is Food);
        SetFieldVisible(_expiry, _product is Food or Medicine);
        SetFieldVisible(_material, _product is Accessory);
        SetFieldVisible(_size, _product is Accessory);
        SetFieldVisible(_substance, _product is Medicine);
        SetFieldVisible(_prescription, _product is Medicine);
    }

    protected override void SaveChanges()
    {
        _product.Name = _name.Text;
        _product.Sku = _sku.Text;
        _product.Price = _price.Value;
        _product.MinStockLevel = (int)_minStock.Value;
        _product.SupplierId = (_supplier.SelectedItem as Supplier)?.Id;
        _product.Description = _description.Text.Trim();

        var animal = _animal.SelectedItem is AnimalType at ? at : AnimalType.Uniwersalny;
        DateTime? expiry = _expiry.Checked ? _expiry.Value.Date : null;
        switch (_product)
        {
            case Food f:
                f.AnimalType = animal;
                f.WeightKg = _weight.Value;
                f.ExpiryDate = expiry;
                break;
            case Accessory a:
                a.AnimalType = animal;
                a.Material = _material.Text.Trim();
                a.Size = _size.Text.Trim();
                break;
            case Medicine m:
                m.AnimalType = animal;
                m.ActiveSubstance = _substance.Text.Trim();
                m.RequiresPrescription = _prescription.Checked;
                m.ExpiryDate = expiry;
                break;
        }

        if (_isNew)
        {
            Services.Products.Add(_product);
            if (_initialStock.Value > 0)
                Services.Inventory.ReceiveDelivery(_product.Id, (int)_initialStock.Value, "Stan początkowy");
        }
        else
        {
            Services.Products.Update(_product);
        }
    }
}
