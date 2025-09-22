using System.Collections;

namespace Repository;

public interface IRepository
{
    IEnumerable ReadAll();
    void WriteAll(IEnumerable items);
    object Get(uint id);
}