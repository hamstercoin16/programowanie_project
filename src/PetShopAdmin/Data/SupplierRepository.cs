using Microsoft.Data.Sqlite;
using PetShopAdmin.Models;

namespace PetShopAdmin.Data;

/// <summary>Repozytorium dostawców.</summary>
public class SupplierRepository : RepositoryBase<Supplier>
{
    public SupplierRepository(DatabaseContext context) : base(context) { }

    protected override string TableName => "Suppliers";
    protected override string OrderBy => "CompanyName";

    protected override Supplier Map(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("Id")),
        CompanyName = GetString(r, "CompanyName"),
        Nip = GetString(r, "Nip"),
        ContactPerson = GetString(r, "ContactPerson"),
        Email = GetString(r, "Email"),
        Phone = GetString(r, "Phone"),
        Address = GetString(r, "Address")
    };

    protected override IDictionary<string, object?> ToColumns(Supplier s) => new Dictionary<string, object?>
    {
        ["CompanyName"] = s.CompanyName.Trim(),
        ["Nip"] = s.Nip,
        ["ContactPerson"] = s.ContactPerson.Trim(),
        ["Email"] = s.Email.Trim(),
        ["Phone"] = s.Phone.Trim(),
        ["Address"] = s.Address.Trim()
    };

    /// <summary>Liczba produktów przypisanych do dostawcy.</summary>
    public int CountProducts(int supplierId)
    {
        using var connection = Context.OpenConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Products WHERE SupplierId = $id";
        cmd.Parameters.AddWithValue("$id", supplierId);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
}
