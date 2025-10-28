using System.Collections;
using Models;

namespace Repository;

public interface IBookmarksRepository
{
    List<PasswordStore> GetAll();
    void Create(PasswordStore item);
    void Delete(uint ID);
}