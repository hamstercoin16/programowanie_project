namespace PetShopAdmin.Models;

public enum ProductCategory
{
    Karma = 1,
    Akcesoria = 2,
    Leki = 3
}

public enum OrderStatus
{
    Nowe = 1,
    WRealizacji = 2,
    Wyslane = 3,
    Zrealizowane = 4,
    Anulowane = 5
}

public enum StockMovementType
{
    Dostawa = 1,
    Sprzedaz = 2,
    Zwrot = 3,
    Korekta = 4
}

public enum AnimalType
{
    Pies = 1,
    Kot = 2,
    Gryzon = 3,
    Ptak = 4,
    Ryba = 5,
    Gad = 6,
    Uniwersalny = 7
}

public static class EnumText
{
    public static string ToText(this OrderStatus s) => s switch
    {
        OrderStatus.Nowe => "Nowe",
        OrderStatus.WRealizacji => "W realizacji",
        OrderStatus.Wyslane => "Wysłane",
        OrderStatus.Zrealizowane => "Zrealizowane",
        OrderStatus.Anulowane => "Anulowane",
        _ => s.ToString()
    };

    public static string ToText(this StockMovementType t) => t switch
    {
        StockMovementType.Dostawa => "Dostawa",
        StockMovementType.Sprzedaz => "Sprzedaż",
        StockMovementType.Zwrot => "Zwrot",
        StockMovementType.Korekta => "Korekta",
        _ => t.ToString()
    };
}
