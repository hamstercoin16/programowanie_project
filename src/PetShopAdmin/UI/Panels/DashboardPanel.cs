using System.Data;
using PetShopAdmin.Models;
using PetShopAdmin.Services;

namespace PetShopAdmin.UI.Panels;

/// <summary>Pulpit z najważniejszymi wskaźnikami sklepu.</summary>
public class DashboardPanel : UserControl, IRefreshable
{
    private readonly AppServices _services;
    private readonly FlowLayoutPanel _tiles;
    private readonly DataGridView _lowStock;
    private readonly DataGridView _movements;

    public string Title => "Pulpit";

    public DashboardPanel(AppServices services)
    {
        _services = services;
        Dock = DockStyle.Fill;
        BackColor = Theme.Background;
        Padding = new Padding(20, 12, 20, 20);

        _tiles = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 106, WrapContents = false };

        _lowStock = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 10, 0) };
        _movements = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(10, 0, 0, 0) };
        Theme.StyleGrid(_lowStock);
        Theme.StyleGrid(_movements);

        var grids = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Padding = new Padding(0, 10, 0, 0) };
        grids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        grids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        grids.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        grids.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        grids.Controls.Add(SectionLabel("Produkty do zamówienia u dostawcy"), 0, 0);
        grids.Controls.Add(SectionLabel("Ostatnie ruchy magazynowe"), 1, 0);
        grids.Controls.Add(_lowStock, 0, 1);
        grids.Controls.Add(_movements, 1, 1);

        Controls.Add(grids);
        Controls.Add(_tiles);
    }

    private static Label SectionLabel(string text) => new()
    {
        Text = text, Dock = DockStyle.Fill, Font = Theme.Bold, ForeColor = Theme.Text, TextAlign = ContentAlignment.MiddleLeft
    };

    public void RefreshData()
    {
        var s = _services.Dashboard.GetStats();
        _tiles.SuspendLayout();
        _tiles.Controls.Clear();
        _tiles.Controls.Add(new StatTile("Produkty w ofercie", s.ProductCount.ToString(), Theme.Accent));
        _tiles.Controls.Add(new StatTile("Niski stan", s.LowStockCount.ToString(), s.LowStockCount > 0 ? Theme.Danger : Theme.Accent));
        _tiles.Controls.Add(new StatTile("Zamówienia w toku", s.OpenOrderCount.ToString(), Theme.Warning));
        _tiles.Controls.Add(new StatTile("Sprzedaż (ten miesiąc)", Theme.Money(s.MonthlyRevenue), Theme.Accent));
        _tiles.Controls.Add(new StatTile("Wartość magazynu netto", Theme.Money(s.InventoryValue), Theme.Sidebar));
        _tiles.Controls.Add(new StatTile("Klienci / dostawcy", $"{s.CustomerCount} / {s.SupplierCount}", Theme.Sidebar));
        _tiles.ResumeLayout();

        var low = new DataTable();
        low.Columns.Add("Produkt");
        low.Columns.Add("Stan", typeof(int));
        low.Columns.Add("Min.", typeof(int));
        low.Columns.Add("Dostawca");
        foreach (var p in _services.Inventory.GetProductsToReorder())
            low.Rows.Add(p.Name, p.StockQuantity, p.MinStockLevel, p.SupplierName);
        _lowStock.DataSource = low;
        _lowStock.Columns["Produkt"]!.FillWeight = 220;
        _lowStock.Columns["Stan"]!.FillWeight = 50;
        _lowStock.Columns["Min."]!.FillWeight = 50;

        var mv = new DataTable();
        mv.Columns.Add("Data", typeof(DateTime));
        mv.Columns.Add("Rodzaj");
        mv.Columns.Add("Produkt");
        mv.Columns.Add("Ilość", typeof(int));
        mv.Columns.Add("Dokument");
        foreach (var m in _services.Inventory.GetRecentMovements(40))
            mv.Rows.Add(m.Date, m.Type.ToText(), m.ProductName, m.Quantity, m.Reference);
        _movements.DataSource = mv;
        _movements.Columns["Data"]!.DefaultCellStyle.Format = "dd.MM HH:mm";
        _movements.Columns["Data"]!.FillWeight = 85;
        _movements.Columns["Rodzaj"]!.FillWeight = 75;
        _movements.Columns["Produkt"]!.FillWeight = 170;
        _movements.Columns["Ilość"]!.FillWeight = 45;
    }
}

/// <summary>Kafelek pulpitu prezentujący pojedynczy wskaźnik.</summary>
public class StatTile : Panel
{
    public StatTile(string caption, string value, Color accent)
    {
        Size = new Size(168, 96);
        Margin = new Padding(0, 0, 10, 0);
        BackColor = Theme.Surface;
        Controls.Add(new Label { Text = value, Font = new Font("Segoe UI Semibold", 17f), ForeColor = Theme.Text, Location = new Point(14, 42), AutoSize = true });
        Controls.Add(new Label { Text = caption, Font = Theme.Small, ForeColor = Theme.MutedText, Location = new Point(16, 14), AutoSize = true });
        Controls.Add(new Panel { Dock = DockStyle.Left, Width = 5, BackColor = accent });
    }
}
