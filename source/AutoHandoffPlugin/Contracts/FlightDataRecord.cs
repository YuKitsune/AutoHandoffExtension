namespace AutoHandoffPlugin.Contracts;

/// <summary>
/// A copy of the vatSys flight data record (FDR), with only the data that the plugin uses.
/// </summary>
/// <param name="Callsign">The callsign of the aircraft.</param>
/// <param name="IsTrackedByMe">True if the controller that uses this vatSys instance tracks the FDR.</param>
/// <param name="TrackingControllerCallsign">The callsign of the controller that tracks the FDR, or null if no controller tracks it.</param>
/// <param name="IsHandoff">True if a handoff of the FDR is in progress.</param>
/// <param name="ZPoints">The Z-Points in the route, in the sequence of the route.</param>
public record FlightDataRecord(
    string Callsign,
    bool IsTrackedByMe,
    string? TrackingControllerCallsign,
    bool IsHandoff,
    IReadOnlyList<ZPoint> ZPoints);

/// <summary>
/// A point in the route where the aircraft goes into a volume.
/// </summary>
/// <param name="Sector">The sector that contains the volume, or null if no sector contains it.</param>
/// <param name="Eto">The estimated time over the point, in UTC.</param>
public record ZPoint(Sector? Sector, DateTime Eto);

/// <summary>
/// A vatSys sector.
/// </summary>
/// <param name="Name">The name of the sector.</param>
/// <param name="Callsign">The callsign of the controller position that owns the sector.</param>
public record Sector(string Name, string Callsign);
