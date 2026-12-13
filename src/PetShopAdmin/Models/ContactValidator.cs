using System.Text.RegularExpressions;

namespace PetShopAdmin.Models;

/// <summary>Pomocnicze metody walidacji danych kontaktowych.</summary>
public static class ContactValidator
{
    private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$", RegexOptions.Compiled);
    private static readonly Regex PhoneRegex = new(@"^\+?[0-9 \-]{9,15}$", RegexOptions.Compiled);

    public static bool IsValidEmail(string email) => EmailRegex.IsMatch(email.Trim());
    public static bool IsValidPhone(string phone) => PhoneRegex.IsMatch(phone.Trim());
}
