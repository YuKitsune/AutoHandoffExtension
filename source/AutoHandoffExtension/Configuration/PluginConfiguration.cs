namespace AutoHandoff.Configuration;

public class PluginConfiguration
{
    /// <summary>
    /// The plugin starts the handoff when the aircraft is this number of seconds from the next Z-Point.
    /// </summary>
    public int HandoffLeadTimeSeconds { get; init; }

    public TimeSpan HandoffLeadTime => TimeSpan.FromSeconds(HandoffLeadTimeSeconds);

    /// <summary>
    /// The names of the sectors that have automatic handoff off when the plugin starts. The controller can turn it on
    /// in the AHO Status window. Automatic handoff is on for all the other sectors.
    /// </summary>
    public string[] DisableAutoHandoffFor { get; init; } = [];
}
