namespace Chapter5Tasks.ConfigurationProvider;

public interface IConfigurationProviderFactory
{
    public bool NeedsInputArgument { get; }
    public IConfigurationProvider Create(object? inputArgument = null);
}