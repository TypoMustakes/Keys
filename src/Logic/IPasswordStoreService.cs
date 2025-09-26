using Models;

namespace Logic;

public interface IPasswordStoreService
{
    IEnumerable<PasswordStore> GetAll();
    PasswordStore Get(uint ID);
    void Delete(uint ID);
    void Delete(PasswordStore item);
    void Create(PasswordStore item);
    void Edit(uint ID, PasswordStore newItem);
}
