using PetShopAdmin.Services;
using PetShopAdmin.UI.Panels;

namespace PetShopAdmin.UI;

/// <summary>
/// Główne okno aplikacji: menu boczne, nagłówek z tytułem bieżącego widoku
/// oraz obszar roboczy, w którym wyświetlane są panele modułów.
/// </summary>
public class MainForm : Form
{
    /// <summary>Moduły dostępne w menu bocznym.</summary>
    public enum Section { Dashboard, Products, Orders, Customers, Suppliers }

    private readonly AppServices _services;
    private readonly Panel _content;
    private readonly Label _title;
    private readonly Dictionary<Section, Control> _views = new();
    private readonly Dictionary<Section, Button> _navButtons = new();

    public MainForm(AppServices services)
    {
        _services = services;
        Text = "Panel administracyjny sklepu zoologicznego";
        Font = Theme.Base;
        BackColor = Theme.Background;
        MinimumSize = new Size(1150, 700);
        Size = new Size(1440, 860);
        StartPosition = FormStartPosition.CenterScreen;

        // Menu boczne
        var sidebar = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = Theme.Sidebar };
        var nav = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(0, 10, 0, 0) };
        AddNavButton(nav, Section.Dashboard, "Pulpit");
        AddNavButton(nav, Section.Products, "Asortyment");
        AddNavButton(nav, Section.Orders, "Zamówienia");
        AddNavButton(nav, Section.Customers, "Klienci");
        AddNavButton(nav, Section.Suppliers, "Dostawcy");

        var logo = new Panel { Dock = DockStyle.Top, Height = 90 };
        logo.Controls.Add(new Label { Text = "ZooAdmin", Font = new Font("Segoe UI Semibold", 18f), ForeColor = Color.White, Location = new Point(22, 18), AutoSize = true });
        logo.Controls.Add(new Label { Text = "panel sklepu zoologicznego", Font = Theme.Small, ForeColor = Color.FromArgb(160, 196, 192), Location = new Point(24, 54), AutoSize = true });

        var footer = new Label
        {
            Dock = DockStyle.Bottom, Height = 50, ForeColor = Color.FromArgb(140, 170, 168), Font = Theme.Small,
            Text = "  Oleksii Davydenko\n  WSIiZ • nr albumu 73053", TextAlign = ContentAlignment.MiddleLeft
        };
        sidebar.Controls.Add(nav);
        sidebar.Controls.Add(footer);
        sidebar.Controls.Add(logo);

        // Nagłówek
        var header = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Theme.Surface, Padding = new Padding(20, 0, 20, 0) };
        _title = new Label { Dock = DockStyle.Fill, Font = Theme.Title, ForeColor = Theme.Text, TextAlign = ContentAlignment.MiddleLeft };
        var date = new Label
        {
            Dock = DockStyle.Right, Width = 320, TextAlign = ContentAlignment.MiddleRight, ForeColor = Theme.MutedText,
            Text = DateTime.Today.ToString("dddd, d MMMM yyyy", System.Globalization.CultureInfo.GetCultureInfo("pl-PL"))
        };
        header.Controls.Add(_title);
        header.Controls.Add(date);

        _content = new Panel { Dock = DockStyle.Fill };

        var status = new StatusStrip { BackColor = Theme.Surface, SizingGrip = false };
        status.Items.Add(new ToolStripStatusLabel($"Baza danych SQLite: {services.Database.DatabasePath}") { ForeColor = Theme.MutedText });

        Controls.Add(_content);
        Controls.Add(header);
        Controls.Add(sidebar);
        Controls.Add(status);

        Navigate(Section.Dashboard);
    }

    private void AddNavButton(FlowLayoutPanel nav, Section section, string text)
    {
        var b = new Button
        {
            Text = "    " + text,
            Width = 220,
            Height = 46,
            Margin = new Padding(0),
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.White,
            BackColor = Theme.Sidebar,
            Font = new Font("Segoe UI", 11f),
            Cursor = Cursors.Hand
        };
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
        b.Click += (_, _) => Navigate(section);
        nav.Controls.Add(b);
        _navButtons[section] = b;
    }

    /// <summary>Tworzy (przy pierwszym użyciu) i wyświetla panel wybranego modułu.</summary>
    public void Navigate(Section section)
    {
        if (!_views.TryGetValue(section, out var view))
        {
            view = section switch
            {
                Section.Dashboard => new DashboardPanel(_services),
                Section.Products => new ProductsPanel(_services),
                Section.Orders => new OrdersPanel(_services),
                Section.Customers => new CustomersPanel(_services),
                Section.Suppliers => new SuppliersPanel(_services),
                _ => throw new ArgumentOutOfRangeException(nameof(section))
            };
            _views[section] = view;
            _content.Controls.Add(view);
        }

        foreach (var (s, b) in _navButtons)
        {
            b.BackColor = s == section ? Theme.Accent : Theme.Sidebar;
            b.Font = new Font("Segoe UI", 11f, s == section ? FontStyle.Bold : FontStyle.Regular);
        }

        foreach (var v in _views.Values) v.Visible = v == view;
        view.BringToFront();
        if (view is IRefreshable r)
        {
            _title.Text = r.Title;
            r.RefreshData(); // dane mogły zmienić się w innym module
        }
    }
}
