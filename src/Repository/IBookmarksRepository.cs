using System.Collections;
using Models;

namespace Repository;

public interface IBookmarksRepository
{
    List<Bookmark> GetAll();
    void Create(Bookmark item);
    void Delete(uint ID);
}