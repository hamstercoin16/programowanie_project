using Microsoft.Data.Sqlite;
using PetShopAdmin.Models;

namespace PetShopAdmin.Data;

/// <summary>Repozytorium klientów.</summary>
public class CustomerRepository : RepositoryBase<Customer>
{
    public CustomerRepository(DatabaseContext context) : base(context) { }

    protected override string TableName => "Customers";
    protected override string OrderBy => "LastName, FirstName";

    protected override Customer Map(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("Id")),
        FirstName = GetString(r, "FirstName"),
        LastName = GetString(r, "LastName"),
        Email = GetString(r, "Email"),
        Phone = GetString(r, "Phone"),
        Address = GetString(r, "Address"),
        CreatedAt = GetDate(r, "CreatedAt")
    };

    protected override IDictionary<string, object?> ToColumns(Customer c) => new Dictionary<string, object?>
    {
        ["FirstName"] = c.FirstName.Trim(),
        ["LastName"] = c.LastName.Trim(),
        ["Email"] = c.Email.Trim(),
        ["Phone"] = c.Phone.Trim(),
        ["Address"] = c.Address.Trim(),
        ["CreatedAt"] = FormatDate(c.CreatedAt)
    };
}
