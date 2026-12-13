using PetShopAdmin.Models;
using PetShopAdmin.Services;

namespace PetShopAdmin.UI.Forms;

/// <summary>
/// Abstrakcyjne okno dialogowe edycji rekordu. Buduje jednolity układ
/// (nagłówek, pola formularza, komunikat błędu, przyciski Zapisz/Anuluj),
/// a klasy pochodne dodają własne pola i implementują zapis danych.
/// </summary>
public abstract class EditFormBase : Form
{
    private readonly TableLayoutPanel _fields;
    private readonly Label _error;
    private readonly Dictionary<Control, Label> _labels = new();

    protected AppServices Services { get; }

    protected EditFormBase(AppServices services, string title, string subtitle)
    {
        Services = services;
        Text = title;
        Font = Theme.Base;
        BackColor = Theme.Surface;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(20);

        var root = new TableLayoutPanel { AutoSize = true, ColumnCount = 1, Dock = DockStyle.Fill };

        root.Controls.Add(new Label { Text = title, Font = Theme.Title, ForeColor = Theme.Text, AutoSize = true, Margin = new Padding(0, 0, 0, 2) });
        root.Controls.Add(new Label { Text = subtitle, Font = Theme.Small, ForeColor = Theme.MutedText, AutoSize = true, Margin = new Padding(0, 0, 0, 14) });

        _fields = new TableLayoutPanel { AutoSize = true, ColumnCount = 2 };
        _fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
        _fields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        root.Controls.Add(_fields);

        _error = new Label { AutoSize = true, ForeColor = Theme.Danger, MaximumSize = new Size(520, 0), Margin = new Padding(0, 10, 0, 0) };
        root.Controls.Add(_error);

        var buttons = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill, Margin = new Padding(0, 14, 0, 0) };
        var save = Theme.CreateButton("Zapisz", primary: true);
        var cancel = Theme.CreateButton("Anuluj");
        save.Margin = new Padding(8, 0, 0, 0);
        save.Click += (_, _) => Save();
        cancel.DialogResult = DialogResult.Cancel;
        buttons.Controls.Add(save);
        buttons.Controls.Add(cancel);
        root.Controls.Add(buttons);

        AcceptButton = save;
        CancelButton = cancel;
        Controls.Add(root);
    }

    /// <summary>Zapisuje zmiany. Zgłoszenie <see cref="ValidationException"/> pozostawia okno otwarte.</summary>
    protected abstract void SaveChanges();

    private void Save()
    {
        try
        {
            _error.Text = string.Empty;
            SaveChanges();
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ValidationException ex)
        {
            _error.Text = "• " + string.Join(Environment.NewLine + "• ", ex.Errors);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Nie udało się zapisać danych:\n" + ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Dodaje wiersz formularza: etykietę i kontrolkę edycyjną.</summary>
    protected T AddField<T>(string label, T control) where T : Control
    {
        var l = new Label { Text = label, AutoSize = true, ForeColor = Theme.MutedText, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 10, 4) };
        control.Margin = new Padding(0, 4, 0, 4);
        if (control is TextBox or ComboBox or NumericUpDown or DateTimePicker && control.Width < 320)
            control.Width = 320;
        int row = _fields.RowCount++;
        _fields.Controls.Add(l, 0, row);
        _fields.Controls.Add(control, 1, row);
        _labels[control] = l;
        return control;
    }

    /// <summary>Pokazuje lub ukrywa pole razem z jego etykietą.</summary>
    protected void SetFieldVisible(Control control, bool visible)
    {
        control.Visible = visible;
        if (_labels.TryGetValue(control, out var l)) l.Visible = visible;
    }

    protected static TextBox NewText(string value = "", int maxLength = 120)
        => new() { Text = value, MaxLength = maxLength };

    protected static NumericUpDown NewNumber(decimal value, decimal min, decimal max, int decimals = 0)
        => new()
        {
            Minimum = min,
            Maximum = max,
            DecimalPlaces = decimals,
            Value = Math.Clamp(value, min, max),
            ThousandsSeparator = true,
            Increment = decimals > 0 ? 1m : 1m,
            TextAlign = HorizontalAlignment.Right
        };
}
