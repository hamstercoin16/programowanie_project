using PetShopAdmin.Models;

namespace PetShopAdmin.Data;

/// <summary>Generyczny kontrakt operacji CRUD dla encji.</summary>
public interface IRepository<T> where T : EntityBase
{
    IReadOnlyList<T> GetAll();
    T? GetById(int id);
    int Add(T entity);
    void Update(T entity);
    void Delete(int id);
}
