using PetShopAdmin.Models;

namespace PetShopAdmin.Data;

public static class ProductFactory
{
    public static Product Create(ProductCategory category) => category switch
    {
        ProductCategory.Karma => new Food(),
        ProductCategory.Akcesoria => new Accessory(),
        ProductCategory.Leki => new Medicine(),
        _ => throw new ArgumentOutOfRangeException(nameof(category), category, "Nieznana kategoria produktu.")
    };
}
