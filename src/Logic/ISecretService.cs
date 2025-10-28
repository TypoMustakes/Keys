namespace Logic;

public interface ISecretService
{
    public List<Secret.Collection> GetCollections();
    public bool CreateCollection(string label);
    public void DeleteCollection(string label);
}
