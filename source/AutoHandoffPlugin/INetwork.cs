namespace AutoHandoffPlugin;

/// <summary>
/// Gives the state of the VATSIM network.
/// </summary>
public interface INetwork
{
    /// <summary>
    /// Returns true if a controller with the callsign is online.
    /// </summary>
    bool IsOnline(string callsign);
}
