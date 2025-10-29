namespace Logic;

public class SecretService : ISecretService
{
    Secret.Service service;

    public SecretService()
    {
        Secret.Module.Initialize();
        service = Secret.Service.GetSync(Secret.ServiceFlags.LoadCollections, null);
    }

    public List<Secret.Collection> GetCollections()
    {
        GLib.List collections = service.GetCollections() ?? throw new Exception("No collections found");
        List<Secret.Collection> result = new List<Secret.Collection>();
        GLib.List.Foreach(collections, data =>
        {
            Secret.Collection collection = (Secret.Collection)GObject.Internal.InstanceWrapper.WrapHandle<Secret.Collection>(data, false);
            result.Add(collection);
        });
        return result;
    }

    public bool CreateCollection(string label)
    {
        try
        {
            Secret.Collection.CreateSync(service, label, null, Secret.CollectionCreateFlags.None, null);
            return true;
        } catch (GLib.GException ex)
        {
            Console.Error.WriteLine($"Error creating collection '{label}' (probably cancelled by user): " + ex.Message);
            return false;
        }
    }

    public void DeleteCollection(string label)
    {
        GetCollections().FirstOrDefault(c => c.Label == label).DeleteSync(null);
    }
}
