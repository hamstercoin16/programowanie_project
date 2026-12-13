namespace PetShopAdmin.Models;

/// <summary>Akcesoria dla zwierząt (smycze, legowiska, zabawki, klatki itp.).</summary>
public class Accessory : Product
{
    public string Material { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public AnimalType AnimalType { get; set; } = AnimalType.Uniwersalny;

    public override ProductCategory Category => ProductCategory.Akcesoria;
    public override decimal VatRate => 0.23m;

    public override string GetDetails()
    {
        var parts = new List<string> { $"Dla: {AnimalType}" };
        if (!string.IsNullOrWhiteSpace(Material)) parts.Add($"materiał: {Material}");
        if (!string.IsNullOrWhiteSpace(Size)) parts.Add($"rozmiar: {Size}");
        return string.Join(", ", parts);
    }

    public override IDictionary<string, object?> GetSpecificAttributes() => new Dictionary<string, object?>
    {
        ["AnimalType"] = (int)AnimalType,
        ["Material"] = Material,
        ["Size"] = Size
    };

    public override void LoadSpecificAttributes(IReadOnlyDictionary<string, object?> v)
    {
        AnimalType = v["AnimalType"] is long a ? (AnimalType)a : AnimalType.Uniwersalny;
        Material = v["Material"] as string ?? string.Empty;
        Size = v["Size"] as string ?? string.Empty;
    }

    protected override IEnumerable<string> ValidateSpecific()
    {
        if (Material.Length > 60) yield return "Nazwa materiału może mieć maksymalnie 60 znaków.";
        if (Size.Length > 20) yield return "Rozmiar może mieć maksymalnie 20 znaków.";
    }
}
