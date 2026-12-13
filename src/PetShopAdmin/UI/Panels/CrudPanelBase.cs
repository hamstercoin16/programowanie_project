using System.Data;
using PetShopAdmin.Models;
using PetShopAdmin.Services;

namespace PetShopAdmin.UI.Panels;

/// <summary>Kontrakt dla widoków, które można odświeżyć po zmianie danych.</summary>
public interface IRefreshable
{
    string Title { get; }
    void RefreshData();
}

/// <summary>
/// Abstrakcyjny panel listy rekordów z paskiem narzędzi (Dodaj/Edytuj/Usuń/Odśwież)
/// i wyszukiwarką. Klasy pochodne określają, jakie dane są wyświetlane
/// i jak realizowane są poszczególne operacje CRUD (polimorfizm).
/// </summary>
public abstract class CrudPanelBase : UserControl, IRefreshable
{
    private readonly FlowLayoutPanel _toolbar;
    private readonly TextBox _search;
    private readonly Label _counter;

    protected AppServices Services { get; }
    protected DataGridView Grid { get; }
    protected Panel Body { get; }

    /// <summary>Tytuł panelu wyświetlany w nagłówku okna.</summary>
    public abstract string Title { get; }

    protected string SearchText => _search.Text.Trim();

    protected CrudPanelBase(AppServices services)
    {
        Services = services;
        Dock = DockStyle.Fill;
        BackColor = Theme.Background;
        Padding = new Padding(20, 12, 20, 20);

        _toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            WrapContents = true,
            Padding = new Padding(0, 4, 0, 0)
        };
        var add = Theme.CreateButton("+ Dodaj", primary: true);
        var edit = Theme.CreateButton("Edytuj");
        var del = Theme.CreateButton("Usuń", danger: true);
        var refresh = Theme.CreateButton("Odśwież");
        add.Click += (_, _) => RunSafe(AddItem);
        edit.Click += (_, _) => RunSafe(EditSelected);
        del.Click += (_, _) => RunSafe(DeleteSelected);
        refresh.Click += (_, _) => RefreshData();
        _toolbar.Controls.AddRange(new Control[] { add, edit, del, refresh });

        _search = new TextBox { Width = 200, Font = Theme.Base, PlaceholderText = "Szukaj...", Margin = new Padding(16, 3, 8, 0) };
        _search.TextChanged += (_, _) => RefreshData();
        _toolbar.Controls.Add(_search);

        _counter = new Label { AutoSize = true, ForeColor = Theme.MutedText, Font = Theme.Small, Margin = new Padding(8, 9, 0, 0) };

        Grid = new DataGridView { Dock = DockStyle.Fill };
        Theme.StyleGrid(Grid);
        Grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) RunSafe(EditSelected); };
        Grid.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Delete) RunSafe(DeleteSelected);
            if (e.KeyCode == Keys.Enter) { RunSafe(EditSelected); e.Handled = true; }
        };

        Body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };
        Body.Controls.Add(Grid);

        Controls.Add(Body);
        Controls.Add(_toolbar);
    }

    /// <summary>Dodaje do paska narzędzi dodatkowy przycisk (używane przez klasy pochodne).</summary>
    protected Button AddToolbarButton(string text, Action action)
    {
        var b = Theme.CreateButton(text);
        b.Click += (_, _) => RunSafe(action);
        _toolbar.Controls.Add(b);
        return b;
    }

    /// <summary>Dodaje do paska narzędzi dowolną kontrolkę (np. filtr).</summary>
    protected void AddToolbarControl(Control c)
    {
        c.Margin = new Padding(0, 3, 8, 6);
        _toolbar.Controls.Add(c);
    }

    public void RefreshData()
    {
        int? selected = SelectedId;
        RunSafe(LoadData);
        if (_counter.Parent == null) _toolbar.Controls.Add(_counter);
        _counter.Text = $"Rekordów: {Grid.Rows.Count}";
        if (selected.HasValue) SelectById(selected.Value);
    }

    /// <summary>Wczytuje dane do siatki (z uwzględnieniem filtra wyszukiwania).</summary>
    protected abstract void LoadData();
    protected abstract void AddItem();
    protected abstract void EditItem(int id);
    protected abstract void DeleteItem(int id);

    /// <summary>Tekst pytania przed usunięciem rekordu.</summary>
    protected virtual string DeleteConfirmation(int id) => "Czy na pewno usunąć zaznaczony rekord?";

    private void EditSelected()
    {
        if (SelectedId is int id) EditItem(id);
        else ShowInfo("Zaznacz rekord do edycji.");
    }

    private void DeleteSelected()
    {
        if (SelectedId is not int id) { ShowInfo("Zaznacz rekord do usunięcia."); return; }
        if (MessageBox.Show(DeleteConfirmation(id), "Potwierdzenie", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        DeleteItem(id);
        RefreshData();
    }

    /// <summary>Identyfikator zaznaczonego wiersza (ukryta kolumna Id).</summary>
    protected int? SelectedId =>
        (Grid.CurrentRow ?? (Grid.SelectedRows.Count > 0 ? Grid.SelectedRows[0] : null))?.DataBoundItem is DataRowView v
            ? (int)v["Id"]
            : null;

    protected void SelectById(int id)
    {
        foreach (DataGridViewRow row in Grid.Rows)
        {
            if (row.DataBoundItem is DataRowView v && (int)v["Id"] == id)
            {
                Grid.CurrentCell = row.Cells.Cast<DataGridViewCell>().First(c => c.Visible);
                return;
            }
        }
    }

    /// <summary>
    /// Wiąże kolekcję obiektów z siatką. Kolumny definiowane są przez pary
    /// (nagłówek, funkcja pobierająca wartość); opcjonalnie można określić kolor wiersza.
    /// </summary>
    protected void Bind<T>(IEnumerable<T> items, Func<T, int> id, Func<T, Color?>? rowColor,
        params (string Header, Func<T, object?> Value)[] columns)
    {
        var list = items.ToList();
        var table = new DataTable();
        table.Columns.Add("Id", typeof(int));
        foreach (var (header, value) in columns)
        {
            var sample = list.Select(value).FirstOrDefault(v => v != null);
            table.Columns.Add(header, sample?.GetType() ?? typeof(string));
        }

        var colors = new Dictionary<int, Color>();
        foreach (var item in list)
        {
            var row = table.NewRow();
            row["Id"] = id(item);
            for (int i = 0; i < columns.Length; i++)
                row[i + 1] = columns[i].Value(item) ?? DBNull.Value;
            table.Rows.Add(row);
            if (rowColor?.Invoke(item) is Color c) colors[id(item)] = c;
        }

        Grid.DataSource = table;
        Grid.Columns["Id"]!.Visible = false;
        foreach (DataGridViewColumn col in Grid.Columns)
        {
            if (col.ValueType == typeof(decimal))
            {
                col.DefaultCellStyle.Format = "N2";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (col.ValueType == typeof(int)) col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            if (col.ValueType == typeof(DateTime)) col.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
        }
        ConfigureColumns();

        Grid.Tag = colors;
        ApplyRowColors();
    }

    private void ApplyRowColors()
    {
        if (Grid.Tag is not Dictionary<int, Color> colors) return;
        foreach (DataGridViewRow r in Grid.Rows)
            if (r.DataBoundItem is DataRowView v && colors.TryGetValue((int)v["Id"], out var c))
                r.DefaultCellStyle.BackColor = c;
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (Visible) ApplyRowColors();
    }

    /// <summary>Pozwala klasom pochodnym dostosować szerokości kolumn.</summary>
    protected virtual void ConfigureColumns() { }

    protected void SetColumnWeight(string name, float weight)
    {
        if (Grid.Columns[name] is { } c) c.FillWeight = weight;
    }

    protected static bool Matches(string search, params string?[] values)
        => string.IsNullOrEmpty(search)
           || values.Any(v => v?.Contains(search, StringComparison.CurrentCultureIgnoreCase) == true);

    protected static void ShowInfo(string text)
        => MessageBox.Show(text, "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);

    /// <summary>Wykonuje akcję, prezentując błędy walidacji i bazy danych w oknie komunikatu.</summary>
    protected static void RunSafe(Action action)
    {
        try
        {
            action();
        }
        catch (ValidationException ex)
        {
            MessageBox.Show(ex.Message, "Nie można wykonać operacji", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Wystąpił nieoczekiwany błąd:\n" + ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
