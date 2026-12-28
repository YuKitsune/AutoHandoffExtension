namespace AutoHandoffPlugin.Configuration;

public class PluginConfiguration
{
    /// <summary>
    /// The plugin starts the handoff when the aircraft is this number of seconds from the next Z-Point.
    /// </summary>
    public int HandoffLeadTimeSeconds { get; init; }

    public TimeSpan HandoffLeadTime => TimeSpan.FromSeconds(HandoffLeadTimeSeconds);
}
