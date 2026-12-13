namespace PetShopAdmin.Models;

/// <summary>
/// Abstrakcyjna klasa bazowa wszystkich encji przechowywanych w bazie danych.
/// Zapewnia wspólny identyfikator oraz kontrakt walidacji (abstrakcja).
/// </summary>
public abstract class EntityBase
{
    /// <summary>Klucz główny encji. Wartość 0 oznacza obiekt jeszcze niezapisany.</summary>
    public int Id { get; set; }

    /// <summary>Czy encja jest nowa (nie została jeszcze zapisana w bazie).</summary>
    public bool IsNew => Id == 0;

    /// <summary>
    /// Sprawdza poprawność danych encji i zwraca listę błędów.
    /// Każda klasa pochodna definiuje własne reguły.
    /// </summary>
    public abstract IReadOnlyList<string> Validate();

    /// <summary>Rzuca <see cref="ValidationException"/>, jeżeli encja jest niepoprawna.</summary>
    public void EnsureValid()
    {
        var errors = Validate();
        if (errors.Count > 0)
            throw new ValidationException(errors);
    }

    /// <summary>Tekstowa reprezentacja encji wyświetlana np. w listach rozwijanych.</summary>
    public abstract string DisplayName { get; }

    public override string ToString() => DisplayName;
}
