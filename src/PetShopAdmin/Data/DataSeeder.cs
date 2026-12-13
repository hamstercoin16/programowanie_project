using PetShopAdmin.Models;
using PetShopAdmin.Services;

namespace PetShopAdmin.Data;

/// <summary>Wypełnia pustą bazę przykładowymi danymi demonstracyjnymi.</summary>
public class DataSeeder
{
    private readonly DatabaseContext _context;

    public DataSeeder(DatabaseContext context) => _context = context;

    /// <summary>Tworzy poprawny numer NIP z 9 cyfr, dopisując cyfrę kontrolną.</summary>
    private static string MakeNip(string nine)
    {
        int[] w = { 6, 5, 7, 2, 3, 4, 5, 6, 7 };
        while (true)
        {
            int sum = 0;
            for (int i = 0; i < 9; i++) sum += (nine[i] - '0') * w[i];
            int check = sum % 11;
            if (check < 10) return nine + check;
            nine = (long.Parse(nine) + 1).ToString("D9");
        }
    }

    public void Seed()
    {
        var suppliers = new SupplierRepository(_context);
        var products = new ProductRepository(_context);
        var customers = new CustomerRepository(_context);
        var inventory = new InventoryService(_context);
        var orders = new OrderService(_context);

        var s1 = new Supplier { CompanyName = "ZooHurt Sp. z o.o.", Nip = MakeNip("813123456"), ContactPerson = "Anna Kowalska", Email = "zamowienia@zoohurt.pl", Phone = "17 852 11 22", Address = "ul. Hetmańska 40, 35-045 Rzeszów" };
        var s2 = new Supplier { CompanyName = "PetFood Polska S.A.", Nip = MakeNip("526987654"), ContactPerson = "Marek Nowak", Email = "biuro@petfood.pl", Phone = "22 600 70 80", Address = "ul. Puławska 145, 02-715 Warszawa" };
        var s3 = new Supplier { CompanyName = "VetPharm Dystrybucja", Nip = MakeNip("676555444"), ContactPerson = "Ewa Wiśniewska", Email = "handel@vetpharm.pl", Phone = "12 411 22 33", Address = "ul. Wielicka 28, 30-552 Kraków" };
        var s4 = new Supplier { CompanyName = "AkcesZoo s.c.", Nip = MakeNip("945112233"), ContactPerson = "Piotr Zieliński", Email = "kontakt@akceszoo.pl", Phone = "+48 600 123 456", Address = "ul. Długa 5, 31-147 Kraków" };
        foreach (var s in new[] { s1, s2, s3, s4 }) suppliers.Add(s);

        var items = new List<Product>
        {
            new Food { Name = "Karma sucha dla psa Adult Kurczak", Sku = "KAR-PIES-001", Price = 129.99m, MinStockLevel = 5, SupplierId = s2.Id, AnimalType = AnimalType.Pies, WeightKg = 12m, ExpiryDate = DateTime.Today.AddMonths(14) },
            new Food { Name = "Karma mokra dla kota z łososiem", Sku = "KAR-KOT-002", Price = 5.49m, MinStockLevel = 40, SupplierId = s2.Id, AnimalType = AnimalType.Kot, WeightKg = 0.4m, ExpiryDate = DateTime.Today.AddDays(20) },
            new Food { Name = "Karma dla kota Sterilised", Sku = "KAR-KOT-003", Price = 64.90m, MinStockLevel = 6, SupplierId = s2.Id, AnimalType = AnimalType.Kot, WeightKg = 2m, ExpiryDate = DateTime.Today.AddMonths(10) },
            new Food { Name = "Pokarm dla chomika Premium", Sku = "KAR-GRY-004", Price = 18.50m, MinStockLevel = 10, SupplierId = s1.Id, AnimalType = AnimalType.Gryzon, WeightKg = 1m, ExpiryDate = DateTime.Today.AddMonths(8) },
            new Food { Name = "Pokarm płatkowany dla rybek", Sku = "KAR-RYB-005", Price = 12.99m, MinStockLevel = 8, SupplierId = s1.Id, AnimalType = AnimalType.Ryba, WeightKg = 0.1m, ExpiryDate = DateTime.Today.AddMonths(18) },
            new Food { Name = "Mieszanka dla papug", Sku = "KAR-PTK-006", Price = 24.00m, MinStockLevel = 5, SupplierId = s1.Id, AnimalType = AnimalType.Ptak, WeightKg = 1m, ExpiryDate = DateTime.Today.AddMonths(6) },
            new Accessory { Name = "Smycz automatyczna 5 m", Sku = "AKC-PIES-101", Price = 49.99m, MinStockLevel = 3, SupplierId = s4.Id, AnimalType = AnimalType.Pies, Material = "Nylon", Size = "M" },
            new Accessory { Name = "Legowisko owalne", Sku = "AKC-KOT-102", Price = 89.00m, MinStockLevel = 2, SupplierId = s4.Id, AnimalType = AnimalType.Kot, Material = "Polar", Size = "60x45 cm" },
            new Accessory { Name = "Drapak dla kota 120 cm", Sku = "AKC-KOT-103", Price = 199.00m, MinStockLevel = 2, SupplierId = s4.Id, AnimalType = AnimalType.Kot, Material = "Sizal", Size = "L" },
            new Accessory { Name = "Klatka dla chomika", Sku = "AKC-GRY-104", Price = 139.00m, MinStockLevel = 2, SupplierId = s1.Id, AnimalType = AnimalType.Gryzon, Material = "Metal/plastik", Size = "60x36 cm" },
            new Accessory { Name = "Piłka gumowa z dzwonkiem", Sku = "AKC-PIES-105", Price = 14.99m, MinStockLevel = 10, SupplierId = s4.Id, AnimalType = AnimalType.Pies, Material = "Guma", Size = "S" },
            new Medicine { Name = "Krople przeciw pchłom i kleszczom", Sku = "LEK-PIES-201", Price = 59.90m, MinStockLevel = 5, SupplierId = s3.Id, AnimalType = AnimalType.Pies, ActiveSubstance = "Fipronil", RequiresPrescription = false, ExpiryDate = DateTime.Today.AddMonths(20) },
            new Medicine { Name = "Tabletki na odrobaczanie kota", Sku = "LEK-KOT-202", Price = 32.50m, MinStockLevel = 5, SupplierId = s3.Id, AnimalType = AnimalType.Kot, ActiveSubstance = "Prazykwantel", RequiresPrescription = false, ExpiryDate = DateTime.Today.AddDays(45) },
            new Medicine { Name = "Antybiotyk weterynaryjny 250 mg", Sku = "LEK-UNI-203", Price = 78.00m, MinStockLevel = 3, SupplierId = s3.Id, AnimalType = AnimalType.Uniwersalny, ActiveSubstance = "Amoksycylina", RequiresPrescription = true, ExpiryDate = DateTime.Today.AddMonths(12) },
            new Medicine { Name = "Witaminy dla gryzoni", Sku = "LEK-GRY-204", Price = 16.90m, MinStockLevel = 4, SupplierId = s3.Id, AnimalType = AnimalType.Gryzon, ActiveSubstance = "Witamina C", RequiresPrescription = false, ExpiryDate = DateTime.Today.AddMonths(9) },
        };
        int[] initialStock = { 25, 120, 4, 30, 15, 2, 12, 6, 3, 5, 40, 18, 22, 6, 0 };
        for (int i = 0; i < items.Count; i++)
        {
            products.Add(items[i]);
            if (initialStock[i] > 0)
                inventory.ReceiveDelivery(items[i].Id, initialStock[i], "Stan początkowy", DateTime.Now.AddDays(-30));
        }

        var people = new[]
        {
            new Customer { FirstName = "Jan", LastName = "Kowalczyk", Email = "jan.kowalczyk@example.com", Phone = "501 222 333", Address = "ul. Rejtana 10, Rzeszów" },
            new Customer { FirstName = "Maria", LastName = "Lewandowska", Email = "maria.l@example.com", Phone = "", Address = "ul. Krakowska 3, Łańcut" },
            new Customer { FirstName = "Tomasz", LastName = "Wójcik", Email = "", Phone = "603 444 555", Address = "ul. Słowackiego 7, Przemyśl" },
            new Customer { FirstName = "Katarzyna", LastName = "Kamińska", Email = "k.kaminska@example.com", Phone = "698 111 000", Address = "ul. Lwowska 21, Rzeszów" },
            new Customer { FirstName = "Paweł", LastName = "Zając", Email = "pawel.zajac@example.com", Phone = "", Address = "ul. Mickiewicza 2, Krosno" },
            new Customer { FirstName = "Agnieszka", LastName = "Szymańska", Email = "aga.szym@example.com", Phone = "512 987 654", Address = "ul. Podwisłocze 12, Rzeszów" },
        };
        for (int i = 0; i < people.Length; i++)
        {
            people[i].CreatedAt = DateTime.Now.AddDays(-60 + i * 5);
            customers.Add(people[i]);
        }

        Order MakeOrder(Customer c, int daysAgo, params (Product p, int q)[] lines)
        {
            var o = new Order { CustomerId = c.Id, OrderDate = DateTime.Now.AddDays(-daysAgo) };
            foreach (var (p, q) in lines) o.AddItem(p, q);
            orders.CreateOrder(o);
            return o;
        }

        var o1 = MakeOrder(people[0], 12, (items[0], 1), (items[10], 2));
        orders.ChangeStatus(o1.Id, OrderStatus.WRealizacji);
        orders.ChangeStatus(o1.Id, OrderStatus.Wyslane);
        orders.ChangeStatus(o1.Id, OrderStatus.Zrealizowane);

        var o2 = MakeOrder(people[1], 7, (items[1], 12), (items[7], 1));
        orders.ChangeStatus(o2.Id, OrderStatus.WRealizacji);
        orders.ChangeStatus(o2.Id, OrderStatus.Wyslane);

        var o3 = MakeOrder(people[3], 4, (items[11], 1), (items[6], 1));
        orders.ChangeStatus(o3.Id, OrderStatus.WRealizacji);

        var o4 = MakeOrder(people[2], 3, (items[3], 2), (items[9], 1));
        orders.ChangeStatus(o4.Id, OrderStatus.Anulowane);

        MakeOrder(people[5], 1, (items[2], 1), (items[12], 2), (items[8], 1));
        MakeOrder(people[4], 0, (items[4], 3));
    }
}
