using Microsoft.Data.Sqlite;
using PetShopAdmin.Models;

namespace PetShopAdmin.Data;

/// <summary>
/// Repozytorium zamówień. Zamówienie zapisywane jest razem z pozycjami
/// w jednej transakcji bazy danych.
/// </summary>
public class OrderRepository : RepositoryBase<Order>
{
    public OrderRepository(DatabaseContext context) : base(context) { }

    protected override string TableName => "Orders";

    protected override string SelectSql =>
        "SELECT o.*, c.FirstName || ' ' || c.LastName AS CustomerName FROM Orders o JOIN Customers c ON c.Id = o.CustomerId";

    protected override string IdColumn => "o.Id";
    protected override string OrderBy => "o.OrderDate DESC, o.Id DESC";

    protected override Order Map(SqliteDataReader r)
    {
        var order = new Order
        {
            Id = r.GetInt32(r.GetOrdinal("Id")),
            CustomerId = r.GetInt32(r.GetOrdinal("CustomerId")),
            CustomerName = GetString(r, "CustomerName"),
            OrderDate = GetDate(r, "OrderDate"),
            Notes = GetString(r, "Notes")
        };
        order.RestoreStatus((OrderStatus)r.GetInt32(r.GetOrdinal("Status")));
        return order;
    }

    protected override IDictionary<string, object?> ToColumns(Order o) => new Dictionary<string, object?>
    {
        ["CustomerId"] = o.CustomerId,
        ["OrderDate"] = FormatDate(o.OrderDate),
        ["Status"] = (int)o.Status,
        ["Notes"] = o.Notes
    };

    /// <summary>Pobiera zamówienia wraz z pozycjami.</summary>
    public override IReadOnlyList<Order> GetAll()
    {
        var orders = base.GetAll();
        LoadItems(orders);
        return orders;
    }

    public override Order? GetById(int id)
    {
        var order = base.GetById(id);
        if (order != null) LoadItems(new[] { order });
        return order;
    }

    private void LoadItems(IReadOnlyList<Order> orders)
    {
        if (orders.Count == 0) return;
        var byId = orders.ToDictionary(o => o.Id);
        using var connection = Context.OpenConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = $"SELECT * FROM OrderItems WHERE OrderId IN ({string.Join(",", byId.Keys)}) ORDER BY Id";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            var item = new OrderItem
            {
                Id = r.GetInt32(r.GetOrdinal("Id")),
                OrderId = r.GetInt32(r.GetOrdinal("OrderId")),
                ProductId = r.GetInt32(r.GetOrdinal("ProductId")),
                ProductName = r.GetString(r.GetOrdinal("ProductName")),
                Quantity = r.GetInt32(r.GetOrdinal("Quantity")),
                UnitPrice = (decimal)r.GetDouble(r.GetOrdinal("UnitPrice"))
            };
            byId[item.OrderId].LoadItem(item);
        }
    }

    /// <summary>Zapisuje nagłówek i pozycje zamówienia w transakcji przekazanej przez serwis.</summary>
    internal int InsertWithItems(SqliteConnection connection, SqliteTransaction tx, Order order)
    {
        order.Id = Insert(connection, tx, order);
        foreach (var item in order.Items)
        {
            using var cmd = connection.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = """
                INSERT INTO OrderItems (OrderId, ProductId, ProductName, Quantity, UnitPrice)
                VALUES ($o, $p, $n, $q, $u); SELECT last_insert_rowid();
                """;
            cmd.Parameters.AddWithValue("$o", order.Id);
            cmd.Parameters.AddWithValue("$p", item.ProductId);
            cmd.Parameters.AddWithValue("$n", item.ProductName);
            cmd.Parameters.AddWithValue("$q", item.Quantity);
            cmd.Parameters.AddWithValue("$u", item.UnitPrice);
            item.Id = Convert.ToInt32(cmd.ExecuteScalar());
            item.OrderId = order.Id;
        }
        return order.Id;
    }

    internal void UpdateHeader(SqliteConnection connection, SqliteTransaction tx, Order order)
        => UpdateRow(connection, tx, order);

    /// <summary>Usuwa wszystkie pozycje zamówienia (przy edycji zamówienia).</summary>
    internal void DeleteItems(SqliteConnection connection, SqliteTransaction tx, int orderId)
    {
        using var cmd = connection.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = "DELETE FROM OrderItems WHERE OrderId = $id";
        cmd.Parameters.AddWithValue("$id", orderId);
        cmd.ExecuteNonQuery();
    }

    internal void InsertItems(SqliteConnection connection, SqliteTransaction tx, Order order)
    {
        foreach (var item in order.Items)
        {
            using var cmd = connection.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = "INSERT INTO OrderItems (OrderId, ProductId, ProductName, Quantity, UnitPrice) VALUES ($o, $p, $n, $q, $u)";
            cmd.Parameters.AddWithValue("$o", order.Id);
            cmd.Parameters.AddWithValue("$p", item.ProductId);
            cmd.Parameters.AddWithValue("$n", item.ProductName);
            cmd.Parameters.AddWithValue("$q", item.Quantity);
            cmd.Parameters.AddWithValue("$u", item.UnitPrice);
            cmd.ExecuteNonQuery();
        }
    }

    internal void DeleteInTransaction(SqliteConnection connection, SqliteTransaction tx, int orderId)
    {
        using var cmd = connection.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = "DELETE FROM Orders WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", orderId);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Suma wartości zamówień zrealizowanych/w toku z bieżącego miesiąca.</summary>
    public decimal GetMonthlyRevenue(DateTime month)
    {
        var from = new DateTime(month.Year, month.Month, 1);
        var to = from.AddMonths(1);
        using var connection = Context.OpenConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT COALESCE(SUM(i.Quantity * i.UnitPrice), 0)
            FROM Orders o JOIN OrderItems i ON i.OrderId = o.Id
            WHERE o.Status <> $cancel AND o.OrderDate >= $from AND o.OrderDate < $to
            """;
        cmd.Parameters.AddWithValue("$cancel", (int)OrderStatus.Anulowane);
        cmd.Parameters.AddWithValue("$from", FormatDate(from));
        cmd.Parameters.AddWithValue("$to", FormatDate(to));
        return Convert.ToDecimal(cmd.ExecuteScalar());
    }
}
