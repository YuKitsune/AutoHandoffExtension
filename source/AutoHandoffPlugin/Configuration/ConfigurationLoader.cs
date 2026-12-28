using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace AutoHandoffPlugin.Configuration;

public static class ConfigurationLoader
{
    public const string FileName = "AutoHandoffPlugin.yaml";

    /// <exception cref="InvalidOperationException">The configuration is not valid.</exception>
    public static PluginConfiguration Load(string yaml)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(NullNamingConvention.Instance)
            .Build();

        var configuration = deserializer.Deserialize<PluginConfiguration?>(yaml)
            ?? throw new InvalidOperationException("The configuration is empty");

        if (configuration.HandoffLeadTimeSeconds <= 0)
            throw new InvalidOperationException($"{nameof(PluginConfiguration.HandoffLeadTimeSeconds)} must be more than 0");

        return configuration;
    }
}
