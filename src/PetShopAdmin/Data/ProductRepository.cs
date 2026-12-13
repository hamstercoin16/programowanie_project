using Microsoft.Data.Sqlite;
using PetShopAdmin.Models;

namespace PetShopAdmin.Data;

/// <summary>
/// Repozytorium produktów. Wszystkie typy produktów przechowywane są w jednej tabeli
/// (dziedziczenie typu "single table"), a kolumna Category wskazuje konkretną klasę.
/// </summary>
public class ProductRepository : RepositoryBase<Product>
{
    private static readonly string[] SpecificColumns =
    {
        "AnimalType", "WeightKg", "ExpiryDate", "Material", "Size", "ActiveSubstance", "RequiresPrescription"
    };

    public ProductRepository(DatabaseContext context) : base(context) { }

    protected override string TableName => "Products";

    protected override string SelectSql =>
        "SELECT p.*, s.CompanyName AS SupplierName FROM Products p LEFT JOIN Suppliers s ON s.Id = p.SupplierId";

    protected override string IdColumn => "p.Id";
    protected override string OrderBy => "p.Category, p.Name";

    protected override Product Map(SqliteDataReader r)
    {
        var product = ProductFactory.Create((ProductCategory)r.GetInt32(r.GetOrdinal("Category")));
        product.Id = r.GetInt32(r.GetOrdinal("Id"));
        product.Name = GetString(r, "Name");
        product.Sku = GetString(r, "Sku");
        product.Price = (decimal)r.GetDouble(r.GetOrdinal("Price"));
        product.RestoreStock(r.GetInt32(r.GetOrdinal("StockQuantity")));
        product.MinStockLevel = r.GetInt32(r.GetOrdinal("MinStockLevel"));
        product.SupplierId = GetNullableInt(r, "SupplierId");
        product.SupplierName = GetString(r, "SupplierName");
        product.Description = GetString(r, "Description");

        var specific = SpecificColumns.ToDictionary(
            c => c,
            c => r.IsDBNull(r.GetOrdinal(c)) ? null : r.GetValue(r.GetOrdinal(c)));
        product.LoadSpecificAttributes(specific);
        return product;
    }

    protected override IDictionary<string, object?> ToColumns(Product p)
    {
        // Najpierw wszystkie kolumny specyficzne ustawiamy na NULL, następnie
        // nadpisujemy tymi, które zwraca dana podklasa (polimorfizm).
        var columns = new Dictionary<string, object?>
        {
            ["Category"] = (int)p.Category,
            ["Name"] = p.Name,
            ["Sku"] = p.Sku,
            ["Price"] = p.Price,
            ["StockQuantity"] = p.StockQuantity,
            ["MinStockLevel"] = p.MinStockLevel,
            ["SupplierId"] = p.SupplierId,
            ["Description"] = p.Description
        };
        foreach (var c in SpecificColumns) columns[c] = null;
        foreach (var (k, v) in p.GetSpecificAttributes()) columns[k] = v;
        return columns;
    }

    public IReadOnlyList<Product> Search(string? text, ProductCategory? category)
    {
        using var connection = Context.OpenConnection();
        using var cmd = connection.CreateCommand();
        var where = new List<string>();
        if (!string.IsNullOrWhiteSpace(text))
        {
            where.Add("(p.Name LIKE $text OR p.Sku LIKE $text OR s.CompanyName LIKE $text)");
            cmd.Parameters.AddWithValue("$text", $"%{text.Trim()}%");
        }
        if (category.HasValue)
        {
            where.Add("p.Category = $cat");
            cmd.Parameters.AddWithValue("$cat", (int)category.Value);
        }
        var whereSql = where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : string.Empty;
        cmd.CommandText = $"{SelectSql}{whereSql} ORDER BY {OrderBy}";
        return ReadList(cmd);
    }

    public IReadOnlyList<Product> GetLowStock()
        => GetAll().Where(p => p.IsLowStock).OrderBy(p => p.StockQuantity).ToList();

    /// <summary>Zapisuje nowy stan magazynowy produktu w ramach transakcji.</summary>
    internal void UpdateStock(SqliteConnection connection, SqliteTransaction tx, int productId, int newQuantity)
    {
        using var cmd = connection.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = "UPDATE Products SET StockQuantity = $q WHERE Id = $id";
        cmd.Parameters.AddWithValue("$q", newQuantity);
        cmd.Parameters.AddWithValue("$id", productId);
        cmd.ExecuteNonQuery();
    }
}
