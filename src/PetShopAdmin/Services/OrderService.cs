using Microsoft.Data.Sqlite;
using PetShopAdmin.Data;
using PetShopAdmin.Models;

namespace PetShopAdmin.Services;

/// <summary>
/// Logika realizacji zamówień klientów. Każda operacja wykonywana jest w transakcji,
/// dzięki czemu stany magazynowe i zamówienia pozostają spójne.
/// </summary>
public class OrderService
{
    private readonly DatabaseContext _context;
    private readonly OrderRepository _orders;
    private readonly ProductRepository _products;
    private readonly StockMovementRepository _movements;

    public OrderService(DatabaseContext context)
    {
        _context = context;
        _orders = new OrderRepository(context);
        _products = new ProductRepository(context);
        _movements = new StockMovementRepository(context);
    }

    public IReadOnlyList<Order> GetAll() => _orders.GetAll();
    public Order? GetById(int id) => _orders.GetById(id);

    /// <summary>Składa nowe zamówienie: rezerwuje (zdejmuje) towar z magazynu i zapisuje zamówienie.</summary>
    public int CreateOrder(Order order)
    {
        order.EnsureValid();
        var stock = LoadProducts(order.Items.Select(i => i.ProductId));
        foreach (var item in order.Items)
            stock[item.ProductId].DecreaseStock(item.Quantity);

        _context.ExecuteInTransaction((conn, tx) =>
        {
            _orders.InsertWithItems(conn, tx, order);
            SaveStock(conn, tx, stock.Values);
            foreach (var item in order.Items)
                AddMovement(conn, tx, item.ProductId, StockMovementType.Sprzedaz, -item.Quantity, order.DisplayName, order.OrderDate);
        });
        return order.Id;
    }

    /// <summary>
    /// Aktualizuje zamówienie w statusie "Nowe": zwraca na stan poprzednie pozycje
    /// i zdejmuje nowe.
    /// </summary>
    public void UpdateOrder(Order order)
    {
        order.EnsureValid();
        var previous = _orders.GetById(order.Id) ?? throw new ValidationException("Zamówienie nie istnieje.");
        if (!previous.IsEditable) throw new ValidationException("Edytować można tylko zamówienia w statusie \"Nowe\".");

        var stock = LoadProducts(previous.Items.Select(i => i.ProductId).Concat(order.Items.Select(i => i.ProductId)));
        foreach (var item in previous.Items) stock[item.ProductId].IncreaseStock(item.Quantity);
        foreach (var item in order.Items) stock[item.ProductId].DecreaseStock(item.Quantity);

        _context.ExecuteInTransaction((conn, tx) =>
        {
            _orders.UpdateHeader(conn, tx, order);
            _orders.DeleteItems(conn, tx, order.Id);
            _orders.InsertItems(conn, tx, order);
            SaveStock(conn, tx, stock.Values);
            foreach (var item in previous.Items)
                AddMovement(conn, tx, item.ProductId, StockMovementType.Zwrot, item.Quantity, $"Edycja {order.DisplayName}", DateTime.Now);
            foreach (var item in order.Items)
                AddMovement(conn, tx, item.ProductId, StockMovementType.Sprzedaz, -item.Quantity, $"Edycja {order.DisplayName}", DateTime.Now);
        });
    }

    /// <summary>Zmienia status zamówienia; anulowanie zwraca towar na magazyn.</summary>
    public void ChangeStatus(int orderId, OrderStatus newStatus)
    {
        var order = _orders.GetById(orderId) ?? throw new ValidationException("Zamówienie nie istnieje.");
        order.ChangeStatus(newStatus); // reguły przejść w klasie Order

        _context.ExecuteInTransaction((conn, tx) =>
        {
            _orders.UpdateHeader(conn, tx, order);
            if (newStatus == OrderStatus.Anulowane)
                ReturnItemsToStock(conn, tx, order, $"Anulowanie {order.DisplayName}");
        });
    }

    /// <summary>Usuwa zamówienie (tylko nowe lub anulowane). Nowe zamówienie zwraca towar na stan.</summary>
    public void DeleteOrder(int orderId)
    {
        var order = _orders.GetById(orderId) ?? throw new ValidationException("Zamówienie nie istnieje.");
        if (order.Status != OrderStatus.Nowe && order.Status != OrderStatus.Anulowane)
            throw new ValidationException("Usunąć można tylko zamówienie nowe lub anulowane. Zamówienia w realizacji należy najpierw anulować.");

        _context.ExecuteInTransaction((conn, tx) =>
        {
            if (order.Status == OrderStatus.Nowe)
                ReturnItemsToStock(conn, tx, order, $"Usunięcie {order.DisplayName}");
            _orders.DeleteInTransaction(conn, tx, order.Id);
        });
    }

    public decimal GetMonthlyRevenue(DateTime month) => _orders.GetMonthlyRevenue(month);

    private void ReturnItemsToStock(SqliteConnection conn, SqliteTransaction tx, Order order, string reference)
    {
        var stock = LoadProducts(order.Items.Select(i => i.ProductId));
        foreach (var item in order.Items) stock[item.ProductId].IncreaseStock(item.Quantity);
        SaveStock(conn, tx, stock.Values);
        foreach (var item in order.Items)
            AddMovement(conn, tx, item.ProductId, StockMovementType.Zwrot, item.Quantity, reference, DateTime.Now);
    }

    private Dictionary<int, Product> LoadProducts(IEnumerable<int> ids)
    {
        var result = new Dictionary<int, Product>();
        foreach (var id in ids.Distinct())
            result[id] = _products.GetById(id) ?? throw new ValidationException($"Produkt o identyfikatorze {id} nie istnieje.");
        return result;
    }

    private void SaveStock(SqliteConnection conn, SqliteTransaction tx, IEnumerable<Product> products)
    {
        foreach (var p in products)
            _products.UpdateStock(conn, tx, p.Id, p.StockQuantity);
    }

    private void AddMovement(SqliteConnection conn, SqliteTransaction tx, int productId, StockMovementType type, int qty, string reference, DateTime date)
        => _movements.AddInTransaction(conn, tx, new StockMovement
        {
            ProductId = productId, Type = type, Quantity = qty, Reference = reference, Date = date
        });
}
