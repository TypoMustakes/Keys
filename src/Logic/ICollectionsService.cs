using Models;

namespace Logic;

public interface ICollectionsService
{
    IEnumerable<PasswordStore> GetAll();
    PasswordStore Get(uint ID);
    void Delete(uint ID);
    void Delete(PasswordStore item);
    bool Create(PasswordStore item);
    void Edit(uint ID, PasswordStore newItem);
}
