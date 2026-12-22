using System.Reflection;
using System.Linq;
using Chapter5Tasks.ConfigurationProvider;

namespace Chapter5Tasks.Core;

public abstract class ConfigurationComponentBase
{
    private static readonly Type[] AllowedPropertyTypes = { typeof(int), typeof(float), typeof(string), typeof(TimeSpan) };
    private readonly List<(PropertyInfo Property, ConfigurationItemAttribute Attribute)> _configurationWithConfigAttributeProperties;

    protected ConfigurationComponentBase()
    {
        _configurationWithConfigAttributeProperties = GetConfigurationWithConfigAttributeProperties();
        ValidateConfiguration();
    }

    public void LoadConfiguration()
    {
        // validate first
        if (_configurationWithConfigAttributeProperties.Any(p => p.Attribute.ProviderType == null))
        {
            throw new InvalidOperationException("Provider must be first set for property attributes!");
        }

        foreach (var (property, attribute) in _configurationWithConfigAttributeProperties)
        {
            var configurationProvider = CreateProviderInstance(attribute);
            var entryFromProvider = configurationProvider?.Get(attribute.Name);

            if (entryFromProvider == null && attribute.IsRequired)
            {
                throw new InvalidOperationException($"Required configuration item '{attribute.Name}' is missing.");
            }

            if (entryFromProvider != null)
            {
                SetPropertyValueFromEntry(property, entryFromProvider!);    
            }
        }
    }

    public void LoadConfigurationFromProvider(IConfigurationProvider provider, ProviderBehaviour behaviour = ProviderBehaviour.Default)
    {
        var entries = provider.GetBulk(_configurationWithConfigAttributeProperties.Select(p => p.Item2.Name).ToArray());
        foreach (var (property, attribute) in _configurationWithConfigAttributeProperties)
        {
            var entryFromProvider = entries.FirstOrDefault(e => e.Key == attribute.Name);
            ConfigurationEntry? entryFromPropertyProvider = null;
            switch (behaviour)
            {
                case ProviderBehaviour.Default:
                    if (entryFromProvider == null)
                    {
                        var configurationProviderDefault = CreateProviderInstance(attribute);
                        if (configurationProviderDefault != null)
                        {
                            entryFromPropertyProvider = configurationProviderDefault.Get(attribute.Name);
                        }
                    }
                    break;
                case ProviderBehaviour.PropertyProviderPreferred:
                    var configurationProviderPreferredProperty = CreateProviderInstance(attribute);
                    if (configurationProviderPreferredProperty != null)
                    {
                        entryFromPropertyProvider = configurationProviderPreferredProperty.Get(attribute.Name);
                    }
                    break;
            }

            if (entryFromProvider == null && entryFromPropertyProvider == null && attribute.IsRequired)
            {
                throw new InvalidOperationException($"Required configuration item '{attribute.Name}' is missing.");
            }

            if (entryFromPropertyProvider != null)
            {
                SetPropertyValueFromEntry(property, entryFromPropertyProvider!);    
            }
            else if (entryFromProvider != null)
            {
                SetPropertyValueFromEntry(property, entryFromProvider!);    
            }
        }
    }

    public void SaveConfiguration()
    {
        // validate first
        if (_configurationWithConfigAttributeProperties.Any(p => p.Attribute.ProviderType == null))
        {
            throw new InvalidOperationException("Provider must be first set for property attributes!");
        }

        foreach (var property in _configurationWithConfigAttributeProperties)
        {
            var provider = Activator.CreateInstance(
                property.Attribute.ProviderType!,
                property.Attribute.ProviderArguments ?? []) as IConfigurationProvider;
                
            var value = property.Property.GetValue(this);
            provider!.Save(new ConfigurationEntry(property.Attribute.Name, value?.ToString()));
        }
    }

    public void SaveConfigurationToProvider(IConfigurationProvider provider, ProviderBehaviour behaviour = ProviderBehaviour.Default)
    {
        switch (behaviour)
        {
            case ProviderBehaviour.Default:
                provider.Save(_configurationWithConfigAttributeProperties
                    .Select(p => new ConfigurationEntry(p.Attribute.Name, p.Property.GetValue(this)?.ToString()))
                    .ToList());
                break;
            case ProviderBehaviour.PropertyProviderPreferred:
                foreach (var property in _configurationWithConfigAttributeProperties)
                {
                    var providerToUse = provider;
                    var providerFromProperty = CreateProviderInstance(property.Attribute);
                    if (providerFromProperty != null)
                    {
                        providerToUse = providerFromProperty;
                    }

                    var value = property.Property.GetValue(this);
                    providerToUse!.Save(new ConfigurationEntry(property.Attribute.Name, value?.ToString()));
                }
                break;
        }
    }
    
    private IConfigurationProvider? CreateProviderInstance(ConfigurationItemAttribute configurationItemAttribute)
    {
        ArgumentNullException.ThrowIfNull(configurationItemAttribute);

        if (configurationItemAttribute.ProviderType == null)
        {
            return null;
        }

        return Activator.CreateInstance(
            configurationItemAttribute.ProviderType,
            configurationItemAttribute?.ProviderArguments ?? []) as IConfigurationProvider 
            ?? throw new InvalidOperationException($"Failed to create instance of provider type '{configurationItemAttribute!.ProviderType}'.");
    }

    private void ValidateConfiguration()
    {
        HashSet<string> seenNames = new HashSet<string>();
        foreach (var (property, attribute) in _configurationWithConfigAttributeProperties)
        {
            if (!AllowedPropertyTypes.Contains(property.PropertyType))
            {
                throw new InvalidOperationException($"Configuration item '{attribute.Name}' has an invalid property type '{property.PropertyType}'.");
            }
            if (!seenNames.Add(attribute.Name))
            {
                throw new InvalidOperationException($"Duplicate configuration item name '{attribute.Name}' found.");
            }
            if (property.GetMethod == null || !property.GetMethod.IsPublic)
            {
                throw new InvalidOperationException($"Configuration item '{attribute.Name}' must have a public getter.");
            }
            if (property.SetMethod == null || !property.SetMethod.IsPublic)
            {
                throw new InvalidOperationException($"Configuration item '{attribute.Name}' must have a public setter.");
            }
        }
    }

    private void SetPropertyValueFromEntry(PropertyInfo property, ConfigurationEntry entry)
    {
        if (property.PropertyType == typeof(int))
        {
            if (int.TryParse(entry.Value, out var intValue))
            {
                property.SetValue(this, intValue);
            }
            else
            {
                throw new InvalidOperationException($"Invalid value '{entry.Value}' for configuration item '{property.Name}' of type 'int'.");
            }
        }
        else if (property.PropertyType == typeof(int?))
        {
            if (int.TryParse(entry.Value, out var intValue))
            {
                property.SetValue(this, intValue);
            }
            else if (entry.Value == null)
            {
                property.SetValue(this, null);
            }
            else
            {
                throw new InvalidOperationException($"Invalid value '{entry.Value}' for configuration item '{property.Name}' of type 'int?'.");
            }
        }
        else if (property.PropertyType == typeof(string))
        {
            property.SetValue(this, entry.Value);
        }
        else if (property.PropertyType == typeof(float))
        {
            if (float.TryParse(entry.Value, out var floatValue))
            {
                property.SetValue(this, floatValue);
            }
            else
            {
                throw new InvalidOperationException($"Invalid value '{entry.Value}' for configuration item '{property.Name}' of type 'float'.");
            }
        }
        else if (property.PropertyType == typeof(float?))
        {
            if (float.TryParse(entry.Value, out var floatValue))
            {
                property.SetValue(this, floatValue);
            }
            else if (entry.Value == null)
            {
                property.SetValue(this, null);
            }
            else
            {
                throw new InvalidOperationException($"Invalid value '{entry.Value}' for configuration item '{property.Name}' of type 'float?'.");
            }
        }
        else if (property.PropertyType == typeof(TimeSpan))
        {
            if (TimeSpan.TryParse(entry.Value, out var timeSpanValue))
            {
                property.SetValue(this, timeSpanValue);
            }
            else
            {
                throw new InvalidOperationException($"Invalid value '{entry.Value}' for configuration item '{property.Name}' of type 'TimeSpan'.");
            }
        }
        else if (property.PropertyType == typeof(TimeSpan?))
        {
            if (TimeSpan.TryParse(entry.Value, out var timeSpanValue))
            {
                property.SetValue(this, timeSpanValue);
            }
            else if (entry.Value == null)
            {
                property.SetValue(this, null);
            }
            else
            {
                throw new InvalidOperationException($"Invalid value '{entry.Value}' for configuration item '{property.Name}' of type 'TimeSpan?'.");
            }
        }
    }
    
    private List<(PropertyInfo, ConfigurationItemAttribute)> GetConfigurationWithConfigAttributeProperties()
    {
        return GetType()
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead && p.CanWrite && p.GetCustomAttribute<ConfigurationItemAttribute>(true) != null)
                .Select(p => (p, p.GetCustomAttribute<ConfigurationItemAttribute>()!))
                .ToList();
    }
}
