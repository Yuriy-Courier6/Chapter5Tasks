using Chapter5Tasks.ConfigurationProvider;
using Chapter5Tasks.Core;

var loadedPlugins = ConfigurationProviderPluginLoader.LoadPlugins();
var configurationProviders = new List<IConfigurationProvider>();
foreach (var (pluginType, argumentsNeeded) in loadedPlugins)
{
    if (argumentsNeeded)
    {
        bool success = false;
        while (!success)
        {
            Console.WriteLine($"Plugin {pluginType.Name} requires arguments.");
            Console.WriteLine("Please provide the required arguments. Separate them with '|'. ");
            var arguments = Console.ReadLine()!.Split('|').Select(arg => arg.Trim()).ToArray();
            try
            {
                if (arguments.Length <= 0)
                {
                    throw new InvalidOperationException("No arguments provided.");
                }

                configurationProviders.Add(ConfigurationProviderPluginLoader.CreatePluginInstance(pluginType, arguments));
                success = true;
            }
            catch
            {
                Console.WriteLine("Invalid arguments. Please try again.");
            }
        }

    }
    else
    {
        configurationProviders.Add(ConfigurationProviderPluginLoader.CreatePluginInstance(pluginType));
    }
}

var smth = new Smth();

while (true)
{
    Console.WriteLine("Enter a command (show, show_providers, set, load, save, exit): ");
    var command = Console.ReadLine();
    switch (command)
    {
        case "show":
            Console.WriteLine($"Number: {smth.Number}");
            Console.WriteLine($"Float: {smth.Float}");
            Console.WriteLine($"Text: {smth.Text}");
            Console.WriteLine($"Time: {smth.Time}");
            break;
        case "show_providers":
            foreach (var provider in configurationProviders)
            {
                Console.WriteLine(provider.GetType().Name);
            }
            break;
        case "set":
            Console.WriteLine("Enter the property to set (Number, Float, Text, Time): ");
            var property = Console.ReadLine();
            Console.WriteLine("Enter the value: ");
            var value = Console.ReadLine();
            try
            {
                switch (property)
                {
                    case "Number":
                        smth.Number = int.Parse(value!);
                        break;
                    case "Float":
                        smth.Float = float.Parse(value!);
                        break;
                    case "Text":
                        smth.Text = value!;
                        break;
                    case "Time":
                        smth.Time = TimeSpan.Parse(value!);
                        break;
                    default:
                        Console.WriteLine("Invalid property.");
                        break;
                }
            }
            catch
            {
                Console.WriteLine("Invalid value.");
            }
            break;
            case "load":
                Console.WriteLine("Choose a provider to load from: ");
                for (int i = 0; i < configurationProviders.Count; i++)
                {
                    Console.WriteLine($"{i}: {configurationProviders[i].GetType().Name}");
                }
                
                var loadIndex = int.TryParse(Console.ReadLine()!, out var tempLoadIndex) ? tempLoadIndex : -1;
                if (loadIndex < 0 || loadIndex >= configurationProviders.Count)
                {
                    Console.WriteLine("Invalid provider index.");
                    break;
                }
                smth.LoadConfigurationFromProvider(configurationProviders[loadIndex]);
                break;
            case "save":
                Console.WriteLine("Choose a provider to save to: ");
                for (int i = 0; i < configurationProviders.Count; i++)
                {
                    Console.WriteLine($"{i}: {configurationProviders[i].GetType().Name}");
                }
                var saveIndex = int.TryParse(Console.ReadLine()!, out var tempSaveIndex) ? tempSaveIndex : -1;
                if (saveIndex < 0 || saveIndex >= configurationProviders.Count)
                {
                    Console.WriteLine("Invalid provider index.");
                    break;
                }
                smth.SaveConfigurationToProvider(configurationProviders[saveIndex]);
                break;
            case "exit":
                return;
        }
}

public class Smth : ConfigurationComponentBase
{
    [ConfigurationItem("Number", isRequired: true)]
    public int Number { get; set; }

    [ConfigurationItem("Float", isRequired: true)]
    public float Float { get; set; }

    [ConfigurationItem("Text", isRequired: false)]
    public string Text { get; set; } = default!;

    [ConfigurationItem("Time", isRequired: false)]
    public TimeSpan Time { get; set; }
}