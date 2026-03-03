namespace Logic;

public interface ISecretService
{
    public event Action OnFinishedCreatingSecret;
    public List<Secret.Collection> GetCollections();
    public bool CreateCollection(string label);
    public void DeleteCollection(string label);
    public void CreateOrReplaceSecret(string collectionLabel, string secretLabel, string secret);
}
