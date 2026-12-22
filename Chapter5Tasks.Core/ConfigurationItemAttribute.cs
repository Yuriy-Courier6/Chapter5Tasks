using Chapter5Tasks.ConfigurationProvider;

namespace Chapter5Tasks.Core;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class ConfigurationItemAttribute : Attribute
{
    public string Name { get; }
    public Type? ProviderType { get; }
    public object[]? ProviderArguments { get; }
    public bool IsRequired { get; }

    public ConfigurationItemAttribute(string name, bool isRequired = false, Type? providerType = null, params object[] providerArguments)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Configuration item name cannot be null or empty.", nameof(name));
        }

        Name = name;
        IsRequired = isRequired;
        if (providerType?.GetInterface(nameof(IConfigurationProvider)) != null)
        {
            ProviderType = providerType;
            ProviderArguments = providerArguments;
        }
    }
}