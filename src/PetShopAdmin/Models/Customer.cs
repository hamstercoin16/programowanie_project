namespace PetShopAdmin.Models;

/// <summary>Klient sklepu składający zamówienia.</summary>
public class Customer : EntityBase
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public string FullName => $"{FirstName} {LastName}".Trim();

    public override string DisplayName => FullName;

    public override IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(FirstName)) errors.Add("Imię klienta jest wymagane.");
        if (string.IsNullOrWhiteSpace(LastName)) errors.Add("Nazwisko klienta jest wymagane.");
        if (string.IsNullOrWhiteSpace(Email) && string.IsNullOrWhiteSpace(Phone))
            errors.Add("Podaj co najmniej adres e-mail lub numer telefonu.");
        if (!string.IsNullOrWhiteSpace(Email) && !ContactValidator.IsValidEmail(Email))
            errors.Add("Adres e-mail klienta jest niepoprawny.");
        if (!string.IsNullOrWhiteSpace(Phone) && !ContactValidator.IsValidPhone(Phone))
            errors.Add("Numer telefonu klienta jest niepoprawny.");
        return errors;
    }
}
