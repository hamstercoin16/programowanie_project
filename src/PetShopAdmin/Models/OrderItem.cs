namespace PetShopAdmin.Models;

/// <summary>Pozycja zamówienia – produkt, ilość i cena z chwili złożenia zamówienia.</summary>
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;

    private int _quantity;
    public int Quantity
    {
        get => _quantity;
        set
        {
            if (value <= 0) throw new ValidationException("Ilość w pozycji zamówienia musi być większa od zera.");
            _quantity = value;
        }
    }

    /// <summary>Cena jednostkowa brutto zapamiętana w chwili zamówienia.</summary>
    public decimal UnitPrice { get; set; }

    public decimal LineTotal => Math.Round(UnitPrice * Quantity, 2);
}
