using MediatR;
using AutoHandoff.Configuration;
using AutoHandoff.Contracts;

namespace AutoHandoff.Handlers;

/// <summary>
/// Starts a handoff to the controller of the next sector when the aircraft is near the next Z-Point.
/// </summary>
public class CheckAutoHandoffHandler(
    IMediator mediator,
    INetwork network,
    AutoHandoffExclusions exclusions,
    SectorAutoHandoffStates sectorStates,
    PluginConfiguration configuration,
    TimeProvider timeProvider)
    : IRequestHandler<CheckAutoHandoffRequest>
{
    public async Task Handle(CheckAutoHandoffRequest request, CancellationToken cancellationToken)
    {
        var flightDataRecord = request.FlightDataRecord;

        // Only the controller that tracks the FDR can start a handoff
        if (!flightDataRecord.IsTrackedByMe || flightDataRecord.IsHandoff)
            return;

        if (exclusions.IsExcluded(flightDataRecord.Callsign))
            return;

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var nextZPoint = flightDataRecord.ZPoints.FirstOrDefault(z => z.Eto > now);
        if (nextZPoint?.Sector is null)
            return;

        if (nextZPoint.Eto - now > configuration.HandoffLeadTime)
            return;

        // TODO: Check for extended coverage. A controller can extend their coverage to the sector. Then that
        // controller owns the sector, and not the controller with the callsign of the sector.
        var nextSector = nextZPoint.Sector;
        if (nextSector.Callsign == flightDataRecord.TrackingControllerCallsign)
            return;

        // The controller turned off automatic handoff to the sector in the AHO Status window
        if (!sectorStates.IsOn(nextSector.Name))
            return;

        if (!network.IsOnline(nextSector.Callsign))
            return;

        await mediator.Send(new InitiateHandoffRequest(flightDataRecord.Callsign, nextSector.Name), cancellationToken);
    }
}
