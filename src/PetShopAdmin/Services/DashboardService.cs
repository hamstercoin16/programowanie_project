using PetShopAdmin.Data;
using PetShopAdmin.Models;

namespace PetShopAdmin.Services;

/// <summary>Zestaw wskaźników wyświetlanych na pulpicie.</summary>
public record DashboardStats(
    int ProductCount,
    int LowStockCount,
    int SupplierCount,
    int CustomerCount,
    int OpenOrderCount,
    decimal MonthlyRevenue,
    decimal InventoryValue);

/// <summary>Agreguje dane z wielu repozytoriów na potrzeby pulpitu.</summary>
public class DashboardService
{
    private readonly ProductRepository _products;
    private readonly SupplierRepository _suppliers;
    private readonly CustomerRepository _customers;
    private readonly OrderService _orders;

    public DashboardService(DatabaseContext context)
    {
        _products = new ProductRepository(context);
        _suppliers = new SupplierRepository(context);
        _customers = new CustomerRepository(context);
        _orders = new OrderService(context);
    }

    public DashboardStats GetStats()
    {
        var products = _products.GetAll();
        var orders = _orders.GetAll();
        return new DashboardStats(
            products.Count,
            products.Count(p => p.IsLowStock),
            _suppliers.GetAll().Count,
            _customers.GetAll().Count,
            orders.Count(o => o.Status is OrderStatus.Nowe or OrderStatus.WRealizacji or OrderStatus.Wyslane),
            _orders.GetMonthlyRevenue(DateTime.Today),
            products.Sum(p => p.Price * p.StockQuantity));
    }
}
