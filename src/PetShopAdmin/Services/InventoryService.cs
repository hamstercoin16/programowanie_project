using PetShopAdmin.Data;
using PetShopAdmin.Models;

namespace PetShopAdmin.Services;

/// <summary>
/// Logika biznesowa gospodarki magazynowej: przyjęcia dostaw, korekty stanów
/// oraz raport produktów wymagających zamówienia u dostawcy.
/// </summary>
public class InventoryService
{
    private readonly DatabaseContext _context;
    private readonly ProductRepository _products;
    private readonly StockMovementRepository _movements;

    public InventoryService(DatabaseContext context)
    {
        _context = context;
        _products = new ProductRepository(context);
        _movements = new StockMovementRepository(context);
    }

    /// <summary>Przyjmuje dostawę towaru na magazyn i rejestruje ruch magazynowy.</summary>
    public void ReceiveDelivery(int productId, int quantity, string reference, DateTime? date = null)
    {
        var product = _products.GetById(productId) ?? throw new ValidationException("Produkt nie istnieje.");
        product.IncreaseStock(quantity);
        _context.ExecuteInTransaction((conn, tx) =>
        {
            _products.UpdateStock(conn, tx, product.Id, product.StockQuantity);
            _movements.AddInTransaction(conn, tx, new StockMovement
            {
                ProductId = product.Id,
                Type = StockMovementType.Dostawa,
                Quantity = quantity,
                Date = date ?? DateTime.Now,
                Reference = string.IsNullOrWhiteSpace(reference) ? "Dostawa" : reference.Trim()
            });
        });
    }

    /// <summary>Ustawia stan magazynowy na wartość z inwentaryzacji (korekta).</summary>
    public void AdjustStock(int productId, int countedQuantity, string reason)
    {
        if (countedQuantity < 0) throw new ValidationException("Stan po inwentaryzacji nie może być ujemny.");
        var product = _products.GetById(productId) ?? throw new ValidationException("Produkt nie istnieje.");
        int diff = countedQuantity - product.StockQuantity;
        if (diff == 0) return;
        if (diff > 0) product.IncreaseStock(diff); else product.DecreaseStock(-diff);
        _context.ExecuteInTransaction((conn, tx) =>
        {
            _products.UpdateStock(conn, tx, product.Id, product.StockQuantity);
            _movements.AddInTransaction(conn, tx, new StockMovement
            {
                ProductId = product.Id,
                Type = StockMovementType.Korekta,
                Quantity = diff,
                Reference = string.IsNullOrWhiteSpace(reason) ? "Inwentaryzacja" : reason.Trim()
            });
        });
    }

    public IReadOnlyList<Product> GetProductsToReorder() => _products.GetLowStock();

    /// <summary>Łączna wartość magazynu w cenach netto.</summary>
    public decimal GetInventoryValue() => _products.GetAll().Sum(p => p.Price * p.StockQuantity);

    public IReadOnlyList<StockMovement> GetRecentMovements(int count = 50) => _movements.GetRecent(count);
}
