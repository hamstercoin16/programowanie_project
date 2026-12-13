using Microsoft.Data.Sqlite;
using PetShopAdmin.Models;

namespace PetShopAdmin.Data;

/// <summary>
/// Abstrakcyjne repozytorium realizujące wzorzec "metody szablonowej":
/// wspólna logika CRUD jest zaimplementowana tutaj, a klasy pochodne
/// dostarczają nazwę tabeli, listę kolumn oraz mapowanie rekordów na obiekty.
/// </summary>
public abstract class RepositoryBase<T> : IRepository<T> where T : EntityBase
{
    protected DatabaseContext Context { get; }

    protected RepositoryBase(DatabaseContext context) => Context = context;

    /// <summary>Nazwa tabeli w bazie danych.</summary>
    protected abstract string TableName { get; }

    /// <summary>Zapytanie SELECT zwracające rekordy (może zawierać złączenia).</summary>
    protected virtual string SelectSql => $"SELECT * FROM {TableName}";

    /// <summary>Alias tabeli głównej używany w klauzuli WHERE.</summary>
    protected virtual string IdColumn => "Id";

    /// <summary>Domyślne sortowanie wyników.</summary>
    protected virtual string OrderBy => "Id";

    /// <summary>Zamienia bieżący rekord czytnika na obiekt encji.</summary>
    protected abstract T Map(SqliteDataReader reader);

    /// <summary>Zwraca słownik kolumna → wartość do zapisu w bazie.</summary>
    protected abstract IDictionary<string, object?> ToColumns(T entity);

    public virtual IReadOnlyList<T> GetAll()
    {
        using var connection = Context.OpenConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = $"{SelectSql} ORDER BY {OrderBy}";
        return ReadList(cmd);
    }

    public virtual T? GetById(int id)
    {
        using var connection = Context.OpenConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = $"{SelectSql} WHERE {IdColumn} = $id";
        cmd.Parameters.AddWithValue("$id", id);
        return ReadList(cmd).FirstOrDefault();
    }

    public virtual int Add(T entity)
    {
        entity.EnsureValid();
        using var connection = Context.OpenConnection();
        entity.Id = Insert(connection, null, entity);
        return entity.Id;
    }

    public virtual void Update(T entity)
    {
        entity.EnsureValid();
        using var connection = Context.OpenConnection();
        UpdateRow(connection, null, entity);
    }

    public virtual void Delete(int id)
    {
        using var connection = Context.OpenConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = $"DELETE FROM {TableName} WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        try
        {
            cmd.ExecuteNonQuery();
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19) // SQLITE_CONSTRAINT
        {
            throw new ValidationException("Nie można usunąć rekordu, ponieważ jest powiązany z innymi danymi (np. zamówieniami).");
        }
    }

    /// <summary>Wstawia rekord w ramach podanego połączenia/transakcji i zwraca nowy identyfikator.</summary>
    protected int Insert(SqliteConnection connection, SqliteTransaction? tx, T entity)
    {
        var columns = ToColumns(entity);
        using var cmd = connection.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText =
            $"INSERT INTO {TableName} ({string.Join(", ", columns.Keys)}) " +
            $"VALUES ({string.Join(", ", columns.Keys.Select(k => "$" + k))}); SELECT last_insert_rowid();";
        AddParameters(cmd, columns);
        return ExecuteWithConstraintCheck(() => Convert.ToInt32(cmd.ExecuteScalar()));
    }

    protected void UpdateRow(SqliteConnection connection, SqliteTransaction? tx, T entity)
    {
        var columns = ToColumns(entity);
        using var cmd = connection.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText =
            $"UPDATE {TableName} SET {string.Join(", ", columns.Keys.Select(k => $"{k} = ${k}"))} WHERE Id = $__id";
        AddParameters(cmd, columns);
        cmd.Parameters.AddWithValue("$__id", entity.Id);
        ExecuteWithConstraintCheck(() => cmd.ExecuteNonQuery());
    }

    protected IReadOnlyList<T> ReadList(SqliteCommand cmd)
    {
        var result = new List<T>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            result.Add(Map(reader));
        return result;
    }

    protected static void AddParameters(SqliteCommand cmd, IDictionary<string, object?> columns)
    {
        foreach (var (name, value) in columns)
            cmd.Parameters.AddWithValue("$" + name, value ?? DBNull.Value);
    }

    private static TResult ExecuteWithConstraintCheck<TResult>(Func<TResult> action)
    {
        try
        {
            return action();
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            if (ex.Message.Contains("UNIQUE"))
                throw new ValidationException("Rekord o podanej unikalnej wartości (np. SKU lub NIP) już istnieje.");
            throw new ValidationException("Naruszono ograniczenie integralności bazy danych: " + ex.Message);
        }
    }

    // Pomocnicze metody odczytu wartości z rekordu
    protected static string GetString(SqliteDataReader r, string col)
        => r.IsDBNull(r.GetOrdinal(col)) ? string.Empty : r.GetString(r.GetOrdinal(col));

    protected static int? GetNullableInt(SqliteDataReader r, string col)
        => r.IsDBNull(r.GetOrdinal(col)) ? null : r.GetInt32(r.GetOrdinal(col));

    protected static DateTime GetDate(SqliteDataReader r, string col)
        => DateTime.Parse(r.GetString(r.GetOrdinal(col)), System.Globalization.CultureInfo.InvariantCulture);

    protected static string FormatDate(DateTime d)
        => d.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
}
