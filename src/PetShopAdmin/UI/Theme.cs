namespace PetShopAdmin.UI;

/// <summary>Wspólna paleta kolorów i czcionek interfejsu.</summary>
public static class Theme
{
    public static readonly Color Sidebar = Color.FromArgb(31, 58, 61);
    public static readonly Color SidebarHover = Color.FromArgb(44, 80, 84);
    public static readonly Color Accent = Color.FromArgb(42, 157, 143);
    public static readonly Color AccentDark = Color.FromArgb(33, 128, 116);
    public static readonly Color Background = Color.FromArgb(244, 246, 248);
    public static readonly Color Surface = Color.White;
    public static readonly Color Text = Color.FromArgb(33, 37, 41);
    public static readonly Color MutedText = Color.FromArgb(108, 117, 125);
    public static readonly Color Danger = Color.FromArgb(231, 111, 81);
    public static readonly Color Warning = Color.FromArgb(244, 162, 97);
    public static readonly Color WarningRow = Color.FromArgb(255, 243, 224);
    public static readonly Color DangerRow = Color.FromArgb(253, 228, 222);
    public static readonly Color MutedRow = Color.FromArgb(236, 238, 240);

    public static readonly Font Base = new("Segoe UI", 10f);
    public static readonly Font Bold = new("Segoe UI", 10f, FontStyle.Bold);
    public static readonly Font Title = new("Segoe UI Semibold", 16f);
    public static readonly Font Big = new("Segoe UI Semibold", 20f);
    public static readonly Font Small = new("Segoe UI", 9f);

    /// <summary>Tworzy przycisk w stylu aplikacji.</summary>
    public static Button CreateButton(string text, bool primary = false, bool danger = false)
    {
        var b = new Button
        {
            Text = text,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(10, 4, 10, 4),
            Margin = new Padding(0, 0, 8, 6),
            FlatStyle = FlatStyle.Flat,
            Font = Base,
            Cursor = Cursors.Hand,
            BackColor = primary ? Accent : danger ? Danger : Surface,
            ForeColor = primary || danger ? Color.White : Text
        };
        b.FlatAppearance.BorderColor = primary ? AccentDark : danger ? Danger : Color.FromArgb(206, 212, 218);
        return b;
    }

    /// <summary>Nadaje siatce danych jednolity wygląd.</summary>
    public static void StyleGrid(DataGridView g)
    {
        g.BackgroundColor = Surface;
        g.BorderStyle = BorderStyle.None;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.ReadOnly = true;
        g.MultiSelect = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.RowHeadersVisible = false;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.GridColor = Color.FromArgb(230, 233, 236);
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(233, 245, 243);
        g.ColumnHeadersDefaultCellStyle.ForeColor = Text;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(233, 245, 243);
        g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Text;
        g.ColumnHeadersDefaultCellStyle.Font = Bold;
        g.ColumnHeadersDefaultCellStyle.Padding = new Padding(4);
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        g.DefaultCellStyle.Font = Base;
        g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 232, 228);
        g.DefaultCellStyle.SelectionForeColor = Text;
        g.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
        g.RowTemplate.Height = 30;
    }

    public static string Money(decimal value)
        => value.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("pl-PL")) + " zł";
}
