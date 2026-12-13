namespace PetShopAdmin.Models;

/// <summary>
/// Zamówienie klienta. Lista pozycji jest hermetyzowana – modyfikacja odbywa się
/// tylko przez metody klasy, a zmiana statusu podlega regułom przejść.
/// </summary>
public class Order : EntityBase
{
    private readonly List<OrderItem> _items = new();

    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public OrderStatus Status { get; private set; } = OrderStatus.Nowe;
    public string Notes { get; set; } = string.Empty;

    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();

    public decimal Total => _items.Sum(i => i.LineTotal);

    public int ItemCount => _items.Sum(i => i.Quantity);

    public override string DisplayName => $"ZAM/{OrderDate:yyyy}/{Id:D5}";

    /// <summary>Czy zamówienie można jeszcze edytować (pozycje, klient).</summary>
    public bool IsEditable => Status == OrderStatus.Nowe;

    /// <summary>Dozwolone przejścia między statusami zamówienia.</summary>
    private static readonly Dictionary<OrderStatus, OrderStatus[]> Transitions = new()
    {
        [OrderStatus.Nowe] = new[] { OrderStatus.WRealizacji, OrderStatus.Anulowane },
        [OrderStatus.WRealizacji] = new[] { OrderStatus.Wyslane, OrderStatus.Anulowane },
        [OrderStatus.Wyslane] = new[] { OrderStatus.Zrealizowane },
        [OrderStatus.Zrealizowane] = Array.Empty<OrderStatus>(),
        [OrderStatus.Anulowane] = Array.Empty<OrderStatus>()
    };

    public IEnumerable<OrderStatus> AllowedNextStatuses() => Transitions[Status];

    public bool CanChangeTo(OrderStatus next) => Transitions[Status].Contains(next);

    public void ChangeStatus(OrderStatus next)
    {
        if (!CanChangeTo(next))
            throw new ValidationException($"Nie można zmienić statusu z \"{Status.ToText()}\" na \"{next.ToText()}\".");
        Status = next;
    }

    /// <summary>Przywraca status odczytany z bazy danych (z pominięciem reguł przejść).</summary>
    internal void RestoreStatus(OrderStatus status) => Status = status;

    public void AddItem(Product product, int quantity)
    {
        if (!IsEditable) throw new ValidationException("Nie można modyfikować zamówienia w tym statusie.");
        var existing = _items.FirstOrDefault(i => i.ProductId == product.Id);
        if (existing != null)
        {
            existing.Quantity += quantity;
            return;
        }
        _items.Add(new OrderItem
        {
            ProductId = product.Id,
            ProductName = product.Name,
            Quantity = quantity,
            UnitPrice = product.GrossPrice
        });
    }

    public void RemoveItem(int productId)
    {
        if (!IsEditable) throw new ValidationException("Nie można modyfikować zamówienia w tym statusie.");
        _items.RemoveAll(i => i.ProductId == productId);
    }

    /// <summary>Dodaje pozycję odczytaną z bazy danych.</summary>
    internal void LoadItem(OrderItem item) => _items.Add(item);

    public override IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();
        if (CustomerId <= 0) errors.Add("Wybierz klienta.");
        if (_items.Count == 0) errors.Add("Zamówienie musi zawierać co najmniej jedną pozycję.");
        return errors;
    }
}
