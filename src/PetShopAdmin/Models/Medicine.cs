namespace PetShopAdmin.Models;

/// <summary>Leki i preparaty weterynaryjne. Mogą wymagać recepty.</summary>
public class Medicine : Product
{
    public string ActiveSubstance { get; set; } = string.Empty;
    public bool RequiresPrescription { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public AnimalType AnimalType { get; set; } = AnimalType.Uniwersalny;

    public override ProductCategory Category => ProductCategory.Leki;
    public override decimal VatRate => 0.08m;

    public override string GetDetails()
    {
        var rx = RequiresPrescription ? "na receptę" : "bez recepty";
        var exp = ExpiryDate.HasValue ? $", ważny do {ExpiryDate:dd.MM.yyyy}" : string.Empty;
        return $"Substancja: {ActiveSubstance}, {rx}{exp}";
    }

    public override IEnumerable<string> GetWarnings()
    {
        foreach (var w in base.GetWarnings()) yield return w;
        if (RequiresPrescription) yield return "Wymaga recepty";
        if (ExpiryDate.HasValue && ExpiryDate.Value.Date < DateTime.Today) yield return "Przeterminowany";
        else if (ExpiryDate.HasValue && ExpiryDate.Value.Date <= DateTime.Today.AddDays(60)) yield return "Kończy się termin ważności";
    }

    public override IDictionary<string, object?> GetSpecificAttributes() => new Dictionary<string, object?>
    {
        ["AnimalType"] = (int)AnimalType,
        ["ActiveSubstance"] = ActiveSubstance,
        ["RequiresPrescription"] = RequiresPrescription ? 1 : 0,
        ["ExpiryDate"] = ExpiryDate?.ToString("yyyy-MM-dd")
    };

    public override void LoadSpecificAttributes(IReadOnlyDictionary<string, object?> v)
    {
        AnimalType = v["AnimalType"] is long a ? (AnimalType)a : AnimalType.Uniwersalny;
        ActiveSubstance = v["ActiveSubstance"] as string ?? string.Empty;
        RequiresPrescription = v["RequiresPrescription"] is long r && r == 1;
        ExpiryDate = v["ExpiryDate"] is string s && DateTime.TryParse(s, out var d) ? d : null;
    }

    protected override IEnumerable<string> ValidateSpecific()
    {
        if (string.IsNullOrWhiteSpace(ActiveSubstance)) yield return "Substancja czynna leku jest wymagana.";
        if (!ExpiryDate.HasValue) yield return "Termin ważności leku jest wymagany.";
    }
}
