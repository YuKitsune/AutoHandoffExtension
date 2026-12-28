using MediatR;

namespace AutoHandoff.Contracts;

/// <summary>
/// Gets the automatic handoff state of each sector that can receive a handoff, in the sequence of the sector names.
/// </summary>
public record GetSectorAutoHandoffStatesRequest : IRequest<IReadOnlyList<SectorAutoHandoffState>>;

/// <summary>
/// Turns automatic handoff on or off for each of the sectors. The other sectors do not change.
/// </summary>
public record SetSectorAutoHandoffStatesRequest(IReadOnlyList<SectorAutoHandoffState> States) : IRequest;

/// <param name="SectorName">The name of the sector.</param>
/// <param name="IsOn">True if the extension starts handoffs to the sector automatically.</param>
public record SectorAutoHandoffState(string SectorName, bool IsOn);
