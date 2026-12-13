using System.Text.RegularExpressions;

namespace PetShopAdmin.Models;

/// <summary>Dostawca asortymentu (hurtownia, producent).</summary>
public class Supplier : EntityBase
{
    private string _nip = string.Empty;

    public string CompanyName { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    /// <summary>NIP przechowywany wyłącznie jako 10 cyfr (bez myślników i spacji).</summary>
    public string Nip
    {
        get => _nip;
        set => _nip = Regex.Replace(value ?? string.Empty, "[^0-9]", "");
    }

    public override string DisplayName => CompanyName;

    /// <summary>Sprawdza sumę kontrolną numeru NIP.</summary>
    public static bool IsValidNip(string nip)
    {
        if (nip.Length != 10 || !nip.All(char.IsDigit)) return false;
        int[] weights = { 6, 5, 7, 2, 3, 4, 5, 6, 7 };
        int sum = 0;
        for (int i = 0; i < 9; i++) sum += (nip[i] - '0') * weights[i];
        return sum % 11 == nip[9] - '0';
    }

    public override IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(CompanyName)) errors.Add("Nazwa firmy jest wymagana.");
        if (!IsValidNip(Nip)) errors.Add("Numer NIP jest niepoprawny (10 cyfr z poprawną sumą kontrolną).");
        if (!string.IsNullOrWhiteSpace(Email) && !ContactValidator.IsValidEmail(Email))
            errors.Add("Adres e-mail dostawcy jest niepoprawny.");
        if (!string.IsNullOrWhiteSpace(Phone) && !ContactValidator.IsValidPhone(Phone))
            errors.Add("Numer telefonu dostawcy jest niepoprawny.");
        return errors;
    }
}
