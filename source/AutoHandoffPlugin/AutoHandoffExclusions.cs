using System.Collections.Concurrent;

namespace AutoHandoffPlugin;

/// <summary>
/// The flights that have automatic handoff disabled. Automatic handoff is enabled for all the other flights.
/// </summary>
/// <remarks>
/// The message handlers and the FDR updates run on different threads. Thus, this class is thread-safe.
/// </remarks>
public class AutoHandoffExclusions
{
    // ConcurrentDictionary is the thread-safe set. The values are not used.
    readonly ConcurrentDictionary<string, byte> _callsigns = new(StringComparer.OrdinalIgnoreCase);

    public bool IsExcluded(string callsign) => _callsigns.ContainsKey(callsign);

    public void Exclude(string callsign) => _callsigns.TryAdd(callsign, 0);

    public void Include(string callsign) => _callsigns.TryRemove(callsign, out _);
}
