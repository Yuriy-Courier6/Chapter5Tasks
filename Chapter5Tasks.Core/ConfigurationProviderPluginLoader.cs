using Chapter5Tasks.ConfigurationProvider;
using System.Reflection;

namespace Chapter5Tasks.Core;

public static class ConfigurationProviderPluginLoader
{
    public static List<(Type pluginType, bool argumentsNeeded)> LoadPlugins(string pluginsDirectoryPath = "plugins")
    {
        var plugins = new List<(Type pluginType, bool argumentsNeeded)>();
        if (!Directory.Exists(pluginsDirectoryPath))
        {
            return plugins;
        }

        var pluginFiles = Directory.GetFiles(pluginsDirectoryPath, "*.dll");
        foreach (var pluginFile in pluginFiles)
        {
            var assembly = Assembly.LoadFrom(pluginFile);
            var types = assembly.GetTypes().Where(t => typeof(IConfigurationProvider).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);
            foreach (var type in types)
            {
                var argumentsNeeded = type.GetConstructor(Type.EmptyTypes) == null;
                plugins.Add((type, argumentsNeeded));
            }
        }

        return plugins;
    }
    
    public static IConfigurationProvider CreatePluginInstance(Type pluginType, params object[] args)
    {
        if (!typeof(IConfigurationProvider).IsAssignableFrom(pluginType))
        {
            throw new ArgumentException("Type must implement IConfigurationProvider", nameof(pluginType));
        }

        return (IConfigurationProvider)Activator.CreateInstance(pluginType, args)!;
    }
}