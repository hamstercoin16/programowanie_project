namespace PetShopAdmin.Models;

/// <summary>
/// Abstrakcyjny produkt sklepu zoologicznego. Definiuje wspólne pola
/// (nazwa, SKU, cena, stan magazynowy) i hermetyzuje operacje na stanie.
/// Klasy pochodne: <see cref="Food"/>, <see cref="Accessory"/>, <see cref="Medicine"/>.
/// </summary>
public abstract class Product : EntityBase
{
    private string _name = string.Empty;
    private string _sku = string.Empty;
    private decimal _price;
    private int _stockQuantity;
    private int _minStockLevel;

    public string Name
    {
        get => _name;
        set => _name = (value ?? string.Empty).Trim();
    }

    /// <summary>Unikalny kod produktu (Stock Keeping Unit), zapisywany wielkimi literami.</summary>
    public string Sku
    {
        get => _sku;
        set => _sku = (value ?? string.Empty).Trim().ToUpperInvariant();
    }

    /// <summary>Cena netto. Nie może być ujemna.</summary>
    public decimal Price
    {
        get => _price;
        set
        {
            if (value < 0) throw new ValidationException("Cena nie może być ujemna.");
            _price = Math.Round(value, 2);
        }
    }

    /// <summary>
    /// Bieżący stan magazynowy. Setter jest prywatny – zmiana stanu możliwa jest
    /// wyłącznie przez metody <see cref="IncreaseStock"/> i <see cref="DecreaseStock"/>.
    /// </summary>
    public int StockQuantity
    {
        get => _stockQuantity;
        private set => _stockQuantity = value;
    }

    public int MinStockLevel
    {
        get => _minStockLevel;
        set => _minStockLevel = Math.Max(0, value);
    }

    public int? SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public string Description { get; set; } = string.Empty;

    /// <summary>Kategoria produktu – określana przez klasę pochodną.</summary>
    public abstract ProductCategory Category { get; }

    /// <summary>Stawka VAT właściwa dla danego rodzaju produktu.</summary>
    public abstract decimal VatRate { get; }

    /// <summary>Cena brutto wyliczona na podstawie stawki VAT klasy pochodnej.</summary>
    public decimal GrossPrice => Math.Round(Price * (1 + VatRate), 2);

    /// <summary>Czy stan magazynowy spadł do poziomu minimalnego lub niżej.</summary>
    public bool IsLowStock => StockQuantity <= MinStockLevel;

    /// <summary>Opis cech specyficznych dla danego typu produktu (polimorfizm).</summary>
    public abstract string GetDetails();

    /// <summary>
    /// Zwraca listę ostrzeżeń dotyczących produktu (np. krótki termin ważności).
    /// Klasy pochodne mogą rozszerzać tę listę.
    /// </summary>
    public virtual IEnumerable<string> GetWarnings()
    {
        if (StockQuantity == 0) yield return "Brak na stanie";
        else if (IsLowStock) yield return "Niski stan magazynowy";
    }

    /// <summary>Atrybuty specyficzne dla podklasy, zapisywane w bazie danych.</summary>
    public abstract IDictionary<string, object?> GetSpecificAttributes();

    /// <summary>Odczytuje atrybuty specyficzne dla podklasy z rekordu bazy.</summary>
    public abstract void LoadSpecificAttributes(IReadOnlyDictionary<string, object?> values);

    public void IncreaseStock(int quantity)
    {
        if (quantity <= 0) throw new ValidationException("Ilość przyjęcia musi być większa od zera.");
        StockQuantity += quantity;
    }

    public void DecreaseStock(int quantity)
    {
        if (quantity <= 0) throw new ValidationException("Ilość wydania musi być większa od zera.");
        if (quantity > StockQuantity)
            throw new ValidationException($"Niewystarczający stan produktu \"{Name}\" (dostępne: {StockQuantity}, żądane: {quantity}).");
        StockQuantity -= quantity;
    }

    /// <summary>Ustawia stan bezpośrednio – używane tylko przy odczycie z bazy danych.</summary>
    internal void RestoreStock(int quantity) => StockQuantity = quantity;

    public override string DisplayName => $"{Name} ({Sku})";

    public override IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(Name)) errors.Add("Nazwa produktu jest wymagana.");
        if (Name.Length > 120) errors.Add("Nazwa produktu może mieć maksymalnie 120 znaków.");
        if (string.IsNullOrWhiteSpace(Sku)) errors.Add("Kod SKU jest wymagany.");
        else if (!System.Text.RegularExpressions.Regex.IsMatch(Sku, "^[A-Z0-9-]{3,20}$"))
            errors.Add("Kod SKU może zawierać tylko litery, cyfry i myślnik (3–20 znaków).");
        if (Price <= 0) errors.Add("Cena musi być większa od zera.");
        errors.AddRange(ValidateSpecific());
        return errors;
    }

    /// <summary>Reguły walidacji specyficzne dla klasy pochodnej.</summary>
    protected abstract IEnumerable<string> ValidateSpecific();
}
