using MediatR;

namespace AutoHandoff.Contracts;

/// <summary>
/// Checks if a flight data record needs an automatic handoff now, and starts the handoff if it does.
/// </summary>
/// <param name="FlightDataRecord">The flight data record to check.</param>
public record CheckAutoHandoffRequest(FlightDataRecord FlightDataRecord) : IRequest;
