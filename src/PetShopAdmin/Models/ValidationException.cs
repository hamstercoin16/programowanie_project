namespace PetShopAdmin.Models;

/// <summary>
/// Wyjątek zgłaszany, gdy dane encji lub operacji biznesowej są niepoprawne.
/// </summary>
public class ValidationException : Exception
{
    public IReadOnlyList<string> Errors { get; }

    public ValidationException(IEnumerable<string> errors)
        : base(string.Join(Environment.NewLine, errors))
    {
        Errors = errors.ToList();
    }

    public ValidationException(string error) : this(new[] { error }) { }
}
