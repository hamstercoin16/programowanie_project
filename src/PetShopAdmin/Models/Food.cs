namespace PetShopAdmin.Models;

/// <summary>Karma dla zwierząt. Posiada gramaturę, przeznaczenie i termin ważności.</summary>
public class Food : Product
{
    public AnimalType AnimalType { get; set; } = AnimalType.Pies;
    public decimal WeightKg { get; set; }
    public DateTime? ExpiryDate { get; set; }

    public override ProductCategory Category => ProductCategory.Karma;
    public override decimal VatRate => 0.08m;

    public override string GetDetails()
    {
        var exp = ExpiryDate.HasValue ? $", ważna do {ExpiryDate:dd.MM.yyyy}" : string.Empty;
        return $"Karma dla: {AnimalType}, {WeightKg:0.###} kg{exp}";
    }

    public override IEnumerable<string> GetWarnings()
    {
        foreach (var w in base.GetWarnings()) yield return w;
        if (ExpiryDate.HasValue)
        {
            if (ExpiryDate.Value.Date < DateTime.Today) yield return "Przeterminowana";
            else if (ExpiryDate.Value.Date <= DateTime.Today.AddDays(30)) yield return "Kończy się termin ważności";
        }
    }

    public override IDictionary<string, object?> GetSpecificAttributes() => new Dictionary<string, object?>
    {
        ["AnimalType"] = (int)AnimalType,
        ["WeightKg"] = WeightKg,
        ["ExpiryDate"] = ExpiryDate?.ToString("yyyy-MM-dd")
    };

    public override void LoadSpecificAttributes(IReadOnlyDictionary<string, object?> v)
    {
        AnimalType = v["AnimalType"] is long a ? (AnimalType)a : AnimalType.Uniwersalny;
        WeightKg = v["WeightKg"] is double w ? (decimal)w : 0m;
        ExpiryDate = v["ExpiryDate"] is string s && DateTime.TryParse(s, out var d) ? d : null;
    }

    protected override IEnumerable<string> ValidateSpecific()
    {
        if (WeightKg <= 0) yield return "Gramatura karmy musi być większa od zera.";
        if (WeightKg > 100) yield return "Gramatura karmy nie może przekraczać 100 kg.";
    }
}
