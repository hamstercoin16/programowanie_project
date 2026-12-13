using Microsoft.Data.Sqlite;

namespace PetShopAdmin.Data;

/// <summary>
/// Odpowiada za połączenie z bazą SQLite, utworzenie schematu
/// oraz wypełnienie bazy przykładowymi danymi przy pierwszym uruchomieniu.
/// </summary>
public class DatabaseContext
{
    private readonly string _connectionString;

    public string DatabasePath { get; }

    public DatabaseContext(string databasePath)
    {
        DatabasePath = databasePath;
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            ForeignKeys = true
        }.ToString();
    }

    public SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    /// <summary>
    /// Wykonuje operację w jednej transakcji. W razie wyjątku zmiany są wycofywane.
    /// </summary>
    public void ExecuteInTransaction(Action<SqliteConnection, SqliteTransaction> work)
    {
        using var connection = OpenConnection();
        using var tx = connection.BeginTransaction();
        try
        {
            work(connection, tx);
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    /// <summary>Tworzy tabele (jeśli nie istnieją) i ewentualnie dodaje dane przykładowe.</summary>
    public void Initialize(bool seedSampleData = true)
    {
        using var connection = OpenConnection();
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = Schema;
            cmd.ExecuteNonQuery();
        }

        if (seedSampleData)
        {
            using var check = connection.CreateCommand();
            check.CommandText = "SELECT COUNT(*) FROM Suppliers";
            if (Convert.ToInt64(check.ExecuteScalar()) == 0)
                new DataSeeder(this).Seed();
        }
    }

    private const string Schema = """
        CREATE TABLE IF NOT EXISTS Suppliers (
            Id            INTEGER PRIMARY KEY AUTOINCREMENT,
            CompanyName   TEXT NOT NULL,
            Nip           TEXT NOT NULL UNIQUE,
            ContactPerson TEXT,
            Email         TEXT,
            Phone         TEXT,
            Address       TEXT
        );

        CREATE TABLE IF NOT EXISTS Products (
            Id                   INTEGER PRIMARY KEY AUTOINCREMENT,
            Category             INTEGER NOT NULL,
            Name                 TEXT NOT NULL,
            Sku                  TEXT NOT NULL UNIQUE,
            Price                REAL NOT NULL CHECK (Price >= 0),
            StockQuantity        INTEGER NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0),
            MinStockLevel        INTEGER NOT NULL DEFAULT 0,
            SupplierId           INTEGER REFERENCES Suppliers(Id) ON DELETE SET NULL,
            Description          TEXT,
            AnimalType           INTEGER,
            WeightKg             REAL,
            ExpiryDate           TEXT,
            Material             TEXT,
            Size                 TEXT,
            ActiveSubstance      TEXT,
            RequiresPrescription INTEGER
        );

        CREATE TABLE IF NOT EXISTS Customers (
            Id        INTEGER PRIMARY KEY AUTOINCREMENT,
            FirstName TEXT NOT NULL,
            LastName  TEXT NOT NULL,
            Email     TEXT,
            Phone     TEXT,
            Address   TEXT,
            CreatedAt TEXT NOT NULL
        );

        CREATE TABLE IF NOT EXISTS Orders (
            Id         INTEGER PRIMARY KEY AUTOINCREMENT,
            CustomerId INTEGER NOT NULL REFERENCES Customers(Id) ON DELETE RESTRICT,
            OrderDate  TEXT NOT NULL,
            Status     INTEGER NOT NULL,
            Notes      TEXT
        );

        CREATE TABLE IF NOT EXISTS OrderItems (
            Id          INTEGER PRIMARY KEY AUTOINCREMENT,
            OrderId     INTEGER NOT NULL REFERENCES Orders(Id) ON DELETE CASCADE,
            ProductId   INTEGER NOT NULL REFERENCES Products(Id) ON DELETE RESTRICT,
            ProductName TEXT NOT NULL,
            Quantity    INTEGER NOT NULL CHECK (Quantity > 0),
            UnitPrice   REAL NOT NULL
        );

        CREATE TABLE IF NOT EXISTS StockMovements (
            Id        INTEGER PRIMARY KEY AUTOINCREMENT,
            ProductId INTEGER NOT NULL REFERENCES Products(Id) ON DELETE CASCADE,
            Type      INTEGER NOT NULL,
            Quantity  INTEGER NOT NULL,
            Date      TEXT NOT NULL,
            Reference TEXT
        );

        CREATE INDEX IF NOT EXISTS IX_Products_Category ON Products(Category);
        CREATE INDEX IF NOT EXISTS IX_Orders_Customer ON Orders(CustomerId);
        CREATE INDEX IF NOT EXISTS IX_OrderItems_Order ON OrderItems(OrderId);
        """;
}
