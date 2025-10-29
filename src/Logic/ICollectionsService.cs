using Models;

namespace Logic;

public interface ICollectionsService
{
    IEnumerable<Bookmark> GetAll();
    Bookmark Get(uint ID);
    void Delete(uint ID);
    void Delete(Bookmark item);
    bool Create(Bookmark item);
    void Edit(uint ID, Bookmark newItem);
}
