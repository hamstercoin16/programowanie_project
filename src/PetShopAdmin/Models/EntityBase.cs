namespace PetShopAdmin.Models;

public abstract class EntityBase
{
    public int Id { get; set; }

    public bool IsNew => Id == 0;

    public abstract IReadOnlyList<string> Validate();

    public void EnsureValid()
    {
        var errors = Validate();
        if (errors.Count > 0)
            throw new ValidationException(errors);
    }

    public abstract string DisplayName { get; }

    public override string ToString() => DisplayName;
}
