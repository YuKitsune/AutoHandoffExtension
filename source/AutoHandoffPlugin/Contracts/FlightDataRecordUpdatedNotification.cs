using MediatR;

namespace AutoHandoffPlugin.Contracts;

/// <summary>
/// vatSys updated a flight data record.
/// </summary>
public record FlightDataRecordUpdatedNotification(FlightDataRecord FlightDataRecord) : INotification;
