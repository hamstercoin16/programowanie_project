using System.Data;
using PetShopAdmin.Models;
using PetShopAdmin.Services;
using PetShopAdmin.UI.Forms;

namespace PetShopAdmin.UI.Panels;

/// <summary>Panel realizacji zamówień klientów z podglądem pozycji zamówienia.</summary>
public class OrdersPanel : CrudPanelBase
{
    private readonly DataGridView _items;
    private readonly Label _summary;
    private readonly ComboBox _statusFilter;
    private readonly Button _statusButton;
    private IReadOnlyList<Order> _orders = Array.Empty<Order>();

    public override string Title => "Zamówienia klientów";

    public OrdersPanel(AppServices services) : base(services)
    {
        _statusFilter = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150, Font = Theme.Base };
        _statusFilter.Items.Add("Wszystkie statusy");
        foreach (var s in Enum.GetValues<OrderStatus>()) _statusFilter.Items.Add(s.ToText());
        _statusFilter.SelectedIndex = 0;
        _statusFilter.SelectedIndexChanged += (_, _) => RefreshData();
        AddToolbarControl(_statusFilter);

        _statusButton = AddToolbarButton("Zmień status ▾", ShowStatusMenu);

        _items = new DataGridView { Dock = DockStyle.Fill };
        Theme.StyleGrid(_items);
        _summary = new Label { Dock = DockStyle.Top, Height = 30, Font = Theme.Bold, ForeColor = Theme.Text, Padding = new Padding(0, 6, 0, 0) };

        var details = new Panel { Dock = DockStyle.Bottom, Height = 210, Padding = new Padding(0, 8, 0, 0) };
        details.Controls.Add(_items);
        details.Controls.Add(_summary);
        Body.Controls.Add(new Splitter { Dock = DockStyle.Bottom, Height = 6, BackColor = Theme.Background });
        Body.Controls.Add(details);
        Grid.BringToFront();

        Grid.SelectionChanged += (_, _) => ShowItems();
        Grid.DataBindingComplete += (_, _) => ShowItems();
    }

    protected override void LoadData()
    {
        _orders = Services.Orders.GetAll();
        var status = _statusFilter.SelectedIndex > 0 ? (OrderStatus?)_statusFilter.SelectedIndex : null;
        var visible = _orders.Where(o => (status == null || o.Status == status)
                                         && Matches(SearchText, o.DisplayName, o.CustomerName, o.Notes));

        Bind(visible, o => o.Id,
            o => o.Status switch
            {
                OrderStatus.Nowe => Theme.WarningRow,
                OrderStatus.Anulowane => Theme.MutedRow,
                _ => null
            },
            ("Numer", o => o.DisplayName),
            ("Data", o => o.OrderDate),
            ("Klient", o => o.CustomerName),
            ("Status", o => o.Status.ToText()),
            ("Pozycji", o => o.Items.Count),
            ("Sztuk", o => o.ItemCount),
            ("Wartość brutto", o => o.Total),
            ("Uwagi", o => o.Notes));
        ShowItems();
    }

    protected override void ConfigureColumns()
    {
        SetColumnWeight("Numer", 120);
        SetColumnWeight("Data", 110);
        SetColumnWeight("Klient", 130);
        SetColumnWeight("Pozycji", 50);
        SetColumnWeight("Sztuk", 50);
    }

    private Order? SelectedOrder => SelectedId is int id ? _orders.FirstOrDefault(o => o.Id == id) : null;

    private void ShowItems()
    {
        var order = SelectedOrder;
        var table = new DataTable();
        table.Columns.Add("Produkt", typeof(string));
        table.Columns.Add("Ilość", typeof(int));
        table.Columns.Add("Cena jedn. brutto", typeof(decimal));
        table.Columns.Add("Wartość", typeof(decimal));
        if (order != null)
            foreach (var i in order.Items)
                table.Rows.Add(i.ProductName, i.Quantity, i.UnitPrice, i.LineTotal);
        _items.DataSource = table;
        _items.Columns["Produkt"]!.FillWeight = 250;
        foreach (var name in new[] { "Cena jedn. brutto", "Wartość" })
        {
            _items.Columns[name]!.DefaultCellStyle.Format = "N2";
            _items.Columns[name]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
        _summary.Text = order == null
            ? "Pozycje zamówienia"
            : $"Pozycje zamówienia {order.DisplayName}  •  {order.CustomerName}  •  razem: {Theme.Money(order.Total)}";
    }

    private void ShowStatusMenu()
    {
        var order = SelectedOrder;
        if (order == null) { ShowInfo("Zaznacz zamówienie."); return; }
        var menu = new ContextMenuStrip { Font = Theme.Base };
        foreach (var next in order.AllowedNextStatuses())
        {
            var target = next;
            menu.Items.Add(target.ToText(), null, (_, _) => RunSafe(() => ChangeStatus(order, target)));
        }
        if (menu.Items.Count == 0)
            menu.Items.Add("(brak dostępnych zmian)").Enabled = false;
        menu.Show(_statusButton, new Point(0, _statusButton.Height));
    }

    private void ChangeStatus(Order order, OrderStatus target)
    {
        if (target == OrderStatus.Anulowane &&
            MessageBox.Show($"Anulować zamówienie {order.DisplayName}? Towar zostanie zwrócony na magazyn.",
                "Potwierdzenie", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        Services.Orders.ChangeStatus(order.Id, target);
        RefreshData();
    }

    protected override void AddItem()
    {
        using var f = new OrderEditForm(Services, null);
        if (f.ShowDialog(this) == DialogResult.OK) RefreshData();
    }

    protected override void EditItem(int id)
    {
        var order = Services.Orders.GetById(id);
        if (order == null) return;
        if (!order.IsEditable)
        {
            ShowInfo("Edytować można tylko zamówienia w statusie \"Nowe\". Użyj przycisku \"Zmień status\".");
            return;
        }
        using var f = new OrderEditForm(Services, order);
        if (f.ShowDialog(this) == DialogResult.OK) RefreshData();
    }

    protected override string DeleteConfirmation(int id)
        => "Czy na pewno usunąć zamówienie? Jeżeli jest w statusie \"Nowe\", towar wróci na magazyn.";

    protected override void DeleteItem(int id) => Services.Orders.DeleteOrder(id);
}
