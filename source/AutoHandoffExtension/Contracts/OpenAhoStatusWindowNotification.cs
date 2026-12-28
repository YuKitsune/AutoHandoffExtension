using MediatR;

namespace AutoHandoff.Contracts;

/// <summary>
/// Opens the AHO Status window, or focuses it if it is already open.
/// </summary>
/// <remarks>
/// A notification, not a request, because the plugin messages can only go to a notification or to a request that has
/// a reply, and this message has no reply.
/// </remarks>
public record OpenAhoStatusWindowNotification : INotification;
