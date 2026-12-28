using System.Collections.Concurrent;
using AutoHandoff.Configuration;

namespace AutoHandoff;

/// <summary>
/// The sectors that have automatic handoff off. Automatic handoff to all the other sectors is on.
/// </summary>
/// <remarks>
/// The handoff checks and the window run on different threads. Thus, this class is thread-safe.
/// </remarks>
public class SectorAutoHandoffStates
{
    // ConcurrentDictionary is the thread-safe set. The values are not used.
    readonly ConcurrentDictionary<string, byte> _offSectorNames = new(StringComparer.OrdinalIgnoreCase);

    public SectorAutoHandoffStates(PluginConfiguration configuration)
    {
        // YAML deserializes an empty list as null
        foreach (var sectorName in configuration.DisableAutoHandoffFor ?? [])
            _offSectorNames.TryAdd(sectorName, 0);
    }

    public bool IsOn(string sectorName) => !_offSectorNames.ContainsKey(sectorName);

    public void Set(string sectorName, bool isOn)
    {
        if (isOn)
            _offSectorNames.TryRemove(sectorName, out _);
        else
            _offSectorNames.TryAdd(sectorName, 0);
    }
}
