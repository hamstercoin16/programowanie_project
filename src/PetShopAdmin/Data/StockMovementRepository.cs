using Microsoft.Data.Sqlite;
using PetShopAdmin.Models;

namespace PetShopAdmin.Data;

/// <summary>Repozytorium historii ruchów magazynowych.</summary>
public class StockMovementRepository : RepositoryBase<StockMovement>
{
    public StockMovementRepository(DatabaseContext context) : base(context) { }

    protected override string TableName => "StockMovements";

    protected override string SelectSql =>
        "SELECT m.*, p.Name AS ProductName FROM StockMovements m JOIN Products p ON p.Id = m.ProductId";

    protected override string IdColumn => "m.Id";
    protected override string OrderBy => "m.Date DESC, m.Id DESC";

    protected override StockMovement Map(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("Id")),
        ProductId = r.GetInt32(r.GetOrdinal("ProductId")),
        ProductName = GetString(r, "ProductName"),
        Type = (StockMovementType)r.GetInt32(r.GetOrdinal("Type")),
        Quantity = r.GetInt32(r.GetOrdinal("Quantity")),
        Date = GetDate(r, "Date"),
        Reference = GetString(r, "Reference")
    };

    protected override IDictionary<string, object?> ToColumns(StockMovement m) => new Dictionary<string, object?>
    {
        ["ProductId"] = m.ProductId,
        ["Type"] = (int)m.Type,
        ["Quantity"] = m.Quantity,
        ["Date"] = FormatDate(m.Date),
        ["Reference"] = m.Reference
    };

    internal void AddInTransaction(SqliteConnection connection, SqliteTransaction tx, StockMovement m)
        => m.Id = Insert(connection, tx, m);

    public IReadOnlyList<StockMovement> GetRecent(int count)
    {
        using var connection = Context.OpenConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = $"{SelectSql} ORDER BY {OrderBy} LIMIT $n";
        cmd.Parameters.AddWithValue("$n", count);
        return ReadList(cmd);
    }
}
