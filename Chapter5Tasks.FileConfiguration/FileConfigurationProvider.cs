using Chapter5Tasks.ConfigurationProvider;

namespace Chapter5Tasks.FileConfiguration;

public class FileConfigurationProvider : IConfigurationProvider
{
    private readonly string _filePath;

    public FileConfigurationProvider(string filePath)
    {
        _filePath = filePath;
    }
    
    public ConfigurationEntry? Get(string key)
    {
        var loadedStore = LoadStore(_filePath);
        if (loadedStore.TryGetValue(key, out var value))
        {
            return new ConfigurationEntry(key, value);
        }

        return null;
    }

    public List<ConfigurationEntry> GetAll()
    {
        var loadedStore = LoadStore(_filePath);
        return loadedStore.Select(kvp => new ConfigurationEntry(kvp.Key, kvp.Value)).ToList();
    }

    public List<ConfigurationEntry> GetBulk(params string[] keys)
    {
        var loadedStore = LoadStore(_filePath);
        var result = new List<ConfigurationEntry>();
        foreach (var key in keys)
        {
            if (loadedStore.TryGetValue(key, out var value))
            {
                result.Add(new ConfigurationEntry(key, value));
            }
        }
        return result;
    }

    public void Save(List<ConfigurationEntry> entries)
    {
        var loadedStore = LoadStore(_filePath);
        foreach (var entry in entries)
        {
            loadedStore[entry.Key] = entry.Value;
        }

        File.WriteAllLines(_filePath, loadedStore.Select(kvp => $"{kvp.Key}={kvp.Value}"));
    }

    public void Save(ConfigurationEntry entry)
    {
        var loadedStore = LoadStore(_filePath);
        loadedStore[entry.Key] = entry.Value;
        File.WriteAllLines(_filePath, loadedStore.Select(kvp => $"{kvp.Key}={kvp.Value}"));
    }

    private static Dictionary<string, string?> LoadStore(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return new Dictionary<string, string?>();
        }

        var lines = File.ReadAllLines(filePath);
        var store = new Dictionary<string, string?>();
        foreach (var line in lines)
        {
            var parts = line.Split('=', 2);
            if (parts.Length == 2)
            {
                store[parts[0]] = parts[1];
            }
        }
        return store;
    }
}
