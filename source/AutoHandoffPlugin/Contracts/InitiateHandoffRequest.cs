using MediatR;

namespace AutoHandoffPlugin.Contracts;

/// <summary>
/// Starts a handoff of a flight data record to a sector.
/// </summary>
/// <param name="Callsign">The callsign of the aircraft.</param>
/// <param name="SectorName">The name of the sector that receives the handoff.</param>
public record InitiateHandoffRequest(string Callsign, string SectorName) : IRequest;
