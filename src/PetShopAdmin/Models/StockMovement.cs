namespace PetShopAdmin.Models;

/// <summary>Wpis historii ruchów magazynowych (przyjęcia, wydania, zwroty).</summary>
public class StockMovement : EntityBase
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public StockMovementType Type { get; set; }
    public int Quantity { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public string Reference { get; set; } = string.Empty;

    public override string DisplayName => $"{Type.ToText()}: {ProductName} x{Quantity}";

    public override IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();
        if (ProductId <= 0) errors.Add("Nie wskazano produktu.");
        if (Quantity == 0) errors.Add("Ilość nie może być równa zero.");
        return errors;
    }
}
