namespace Chapter5Tasks.ConfigurationProvider;

public interface IConfigurationProvider
{
    public void Save(List<ConfigurationEntry> entries);
    public void Save(ConfigurationEntry entry);
    public ConfigurationEntry? Get(string key);
    public List<ConfigurationEntry> GetBulk(params string[] keys);
    public List<ConfigurationEntry> GetAll();
}