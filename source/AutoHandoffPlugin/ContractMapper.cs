using AutoHandoffPlugin.Contracts;
using vatsys;

namespace AutoHandoffPlugin;

/// <summary>
/// Converts the vatSys types to the contracts in AutoHandoffPlugin.Contracts.
/// </summary>
public static class ContractMapper
{
    public static FlightDataRecord ToFlightDataRecord(FDP2.FDR fdr)
    {
        // vatSys can change the route on a different thread. ToList copies the route with a lock.
        var zPoints = fdr.ParsedRoute.ToList()
            .Where(s => s.Type == FDP2.FDR.ExtractedRoute.Segment.SegmentTypes.ZPOINT)
            .Select(s => new ZPoint(ToSector(SectorsVolumes.FindSector((SectorsVolumes.Volume)s.Tag)), s.ETO))
            .ToList();

        return new FlightDataRecord(
            fdr.Callsign,
            fdr.IsTrackedByMe,
            fdr.ControllerTracking?.Callsign,
            fdr.IsHandoff,
            zPoints);
    }

    static Sector? ToSector(SectorsVolumes.Sector? sector) =>
        sector is null ? null : new Sector(sector.Name, sector.Callsign);
}
