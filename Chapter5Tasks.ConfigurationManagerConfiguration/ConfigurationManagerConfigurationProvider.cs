using System.Text.Json;
using System.Text.Json.Nodes;
using Chapter5Tasks.ConfigurationProvider;

namespace Chapter5Tasks.ConfigurationManagerConfiguration;

public class ConfigurationManagerConfigurationProvider : IConfigurationProvider
{
    private static readonly JsonSerializerOptions JsonSerializerOptions = new JsonSerializerOptions { WriteIndented = true };
    public ConfigurationEntry? Get(string key)
    {
        var jsonObject = GetJsonObject();
        if (jsonObject.TryGetPropertyValue(key, out var value))
        {
            return new ConfigurationEntry(key, value?.ToString());
        }

        return null;
    }

    public List<ConfigurationEntry> GetAll()
    {
        var jsonObject = GetJsonObject();
        var entries = new List<ConfigurationEntry>();
        foreach (var kvp in jsonObject)
        {
            entries.Add(new ConfigurationEntry(kvp.Key, kvp.Value?.ToString()));
        }
        
        return entries;
    }

    public List<ConfigurationEntry> GetBulk(params string[] keys)
    {
        var jsonObject = GetJsonObject();
        var entries = new List<ConfigurationEntry>();
        foreach (var key in keys)
        {
            if (jsonObject.TryGetPropertyValue(key, out var value))
            {
                entries.Add(new ConfigurationEntry(key, value?.ToString()));
            }
        }
        return entries;
    }

    public void Save(List<ConfigurationEntry> entries)
    {
        var jsonObject = GetJsonObject();
        foreach (var entry in entries)
        {
            jsonObject[entry.Key] = entry.Value;
        }
        File.WriteAllText("appsettings.json", jsonObject.ToJsonString(JsonSerializerOptions));
    }

    public void Save(ConfigurationEntry entry)
    {
        var jsonObject = GetJsonObject();
        jsonObject[entry.Key] = entry.Value;
        File.WriteAllText("appsettings.json", jsonObject.ToJsonString(JsonSerializerOptions));
    }

    private static JsonObject GetJsonObject()
    {
        JsonObject jsonObject;
        if (!File.Exists("appsettings.json"))
        {
            jsonObject = new JsonObject();
            return jsonObject;
        
        }
        var settingsContent = File.ReadAllText("appsettings.json");
        jsonObject = JsonNode.Parse(settingsContent) as JsonObject ?? new JsonObject();
        return jsonObject;
    }
}