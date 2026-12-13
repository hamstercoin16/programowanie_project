using System.Data;
using PetShopAdmin.Models;
using PetShopAdmin.Services;

namespace PetShopAdmin.UI.Forms;

/// <summary>
/// Formularz składania i edycji zamówienia klienta: wybór klienta,
/// dodawanie pozycji z kontrolą dostępności towaru oraz podsumowanie wartości.
/// </summary>
public class OrderEditForm : EditFormBase
{
    private readonly Order _order;
    private readonly ComboBox _customer;
    private readonly TextBox _notes;
    private readonly ComboBox _product;
    private readonly NumericUpDown _quantity;
    private readonly DataGridView _items;
    private readonly Label _total;

    /// <summary>Dostępna ilość każdego produktu (stan + ilość już zarezerwowana w edytowanym zamówieniu).</summary>
    private readonly Dictionary<int, int> _available = new();
    private readonly Dictionary<int, Product> _products;

    public OrderEditForm(AppServices services, Order? order)
        : base(services,
            order == null ? "Nowe zamówienie" : $"Edycja zamówienia {order.DisplayName}",
            "Dodaj pozycje zamówienia. Towar zostanie zdjęty ze stanu magazynowego po zapisaniu.")
    {
        _order = order ?? new Order();
        _products = services.Products.GetAll().ToDictionary(p => p.Id);
        foreach (var p in _products.Values) _available[p.Id] = p.StockQuantity;
        foreach (var i in _order.Items)
            _available[i.ProductId] = _available.GetValueOrDefault(i.ProductId) + i.Quantity;

        _customer = AddField("Klient *", new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 420 });
        foreach (var c in services.Customers.GetAll()) _customer.Items.Add(c);
        _customer.SelectedItem = _customer.Items.OfType<Customer>().FirstOrDefault(c => c.Id == _order.CustomerId);

        // Wiersz dodawania pozycji
        var addRow = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0) };
        _product = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 420, DropDownWidth = 520 };
        foreach (var p in _products.Values.Where(p => _available[p.Id] > 0).OrderBy(p => p.Name))
            _product.Items.Add(new ProductChoice(p, _available[p.Id]));
        _quantity = new NumericUpDown { Minimum = 1, Maximum = 10000, Value = 1, Width = 70, TextAlign = HorizontalAlignment.Right };
        var add = Theme.CreateButton("Dodaj", primary: true);
        add.Click += (_, _) => AddLine();
        _quantity.Margin = new Padding(8, 0, 8, 0);
        addRow.Controls.AddRange(new Control[] { _product, _quantity, add });
        AddField("Produkt / ilość", addRow);

        _items = new DataGridView { Width = 600, Height = 220 };
        Theme.StyleGrid(_items);
        AddField("Pozycje", _items);

        var bottom = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0) };
        var remove = Theme.CreateButton("Usuń pozycję", danger: true);
        remove.Click += (_, _) => RemoveLine();
        _total = new Label { AutoSize = true, Font = Theme.Bold, Margin = new Padding(20, 8, 0, 0) };
        bottom.Controls.AddRange(new Control[] { remove, _total });
        AddField("", bottom);

        _notes = AddField("Uwagi", NewText(_order.Notes, 300));
        _notes.Width = 600;

        RefreshItems();
    }

    /// <summary>Element listy produktów z informacją o dostępności.</summary>
    private sealed record ProductChoice(Product Product, int Available)
    {
        public override string ToString()
            => $"{Product.Name}  •  {Theme.Money(Product.GrossPrice)}  •  dostępne: {Available} szt.";
    }

    /// <summary>Dodaje pozycję do zamówienia (dla potrzeb zrzutów ekranu dostępna publicznie).</summary>
    public void AddLine(int? productId = null, int? quantity = null)
    {
        try
        {
            if (productId.HasValue)
                _product.SelectedItem = _product.Items.OfType<ProductChoice>().FirstOrDefault(c => c.Product.Id == productId);
            if (quantity.HasValue) _quantity.Value = quantity.Value;

            if (_product.SelectedItem is not ProductChoice choice)
                throw new ValidationException("Wybierz produkt z listy.");
            int qty = (int)_quantity.Value;
            int already = _order.Items.FirstOrDefault(i => i.ProductId == choice.Product.Id)?.Quantity ?? 0;
            if (already + qty > _available[choice.Product.Id])
                throw new ValidationException($"Niewystarczający stan. Dostępne: {_available[choice.Product.Id]} szt., w zamówieniu: {already} szt.");
            _order.AddItem(choice.Product, qty);
            _quantity.Value = 1;
            RefreshItems();
        }
        catch (ValidationException ex)
        {
            MessageBox.Show(this, ex.Message, "Nie można dodać pozycji", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    public void SelectCustomer(int customerId)
        => _customer.SelectedItem = _customer.Items.OfType<Customer>().FirstOrDefault(c => c.Id == customerId);

    private void RemoveLine()
    {
        if (_items.CurrentRow?.DataBoundItem is DataRowView v)
        {
            _order.RemoveItem((int)v["Id"]);
            RefreshItems();
        }
    }

    private void RefreshItems()
    {
        var t = new DataTable();
        t.Columns.Add("Id", typeof(int));
        t.Columns.Add("Produkt");
        t.Columns.Add("Ilość", typeof(int));
        t.Columns.Add("Cena brutto", typeof(decimal));
        t.Columns.Add("Wartość", typeof(decimal));
        foreach (var i in _order.Items)
            t.Rows.Add(i.ProductId, i.ProductName, i.Quantity, i.UnitPrice, i.LineTotal);
        _items.DataSource = t;
        _items.Columns["Id"]!.Visible = false;
        _items.Columns["Produkt"]!.FillWeight = 260;
        foreach (var n in new[] { "Cena brutto", "Wartość" })
        {
            _items.Columns[n]!.DefaultCellStyle.Format = "N2";
            _items.Columns[n]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
        _total.Text = $"Razem do zapłaty: {Theme.Money(_order.Total)}  ({_order.ItemCount} szt.)";
    }

    protected override void SaveChanges()
    {
        _order.CustomerId = (_customer.SelectedItem as Customer)?.Id ?? 0;
        _order.Notes = _notes.Text.Trim();
        if (_order.IsNew) Services.Orders.CreateOrder(_order);
        else Services.Orders.UpdateOrder(_order);
    }
}
