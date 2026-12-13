using PetShopAdmin.Data;

namespace PetShopAdmin.Services;

/// <summary>
/// Prosty kontener usług aplikacji – tworzy jeden kontekst bazy danych
/// i udostępnia repozytoria oraz serwisy formularzom interfejsu.
/// </summary>
public class AppServices
{
    public DatabaseContext Database { get; }
    public ProductRepository Products { get; }
    public SupplierRepository Suppliers { get; }
    public CustomerRepository Customers { get; }
    public InventoryService Inventory { get; }
    public OrderService Orders { get; }
    public DashboardService Dashboard { get; }

    public AppServices(string databasePath)
    {
        Database = new DatabaseContext(databasePath);
        Database.Initialize();
        Products = new ProductRepository(Database);
        Suppliers = new SupplierRepository(Database);
        Customers = new CustomerRepository(Database);
        Inventory = new InventoryService(Database);
        Orders = new OrderService(Database);
        Dashboard = new DashboardService(Database);
    }
}
