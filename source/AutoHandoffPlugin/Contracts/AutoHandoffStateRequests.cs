using MediatR;

namespace AutoHandoffPlugin.Contracts;

/// <summary>
/// Gets the automatic handoff state of a flight.
/// </summary>
public record GetAutoHandoffStateRequest(string Callsign) : IRequest<AutoHandoffStateResponse>;

/// <summary>
/// Enables or disables automatic handoff for a flight. The response is the new state of the flight.
/// </summary>
/// <param name="Callsign">The callsign of the aircraft.</param>
/// <param name="IsEnabled">True to enable automatic handoff. False to disable it.</param>
public record SetAutoHandoffStateRequest(string Callsign, bool IsEnabled) : IRequest<AutoHandoffStateResponse>;

/// <param name="Callsign">The callsign of the aircraft.</param>
/// <param name="IsEnabled">True if automatic handoff is enabled for the flight.</param>
public record AutoHandoffStateResponse(string Callsign, bool IsEnabled);
