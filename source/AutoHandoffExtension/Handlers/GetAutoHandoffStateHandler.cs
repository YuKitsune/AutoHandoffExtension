using MediatR;
using AutoHandoff.Contracts;
using VatSysExtensions.MediatR;

namespace AutoHandoff.Handlers;

[PluginMessageHandler(MessageTypes.GetAutoHandoffState)]
public class GetAutoHandoffStateHandler(AutoHandoffExclusions exclusions)
    : IRequestHandler<GetAutoHandoffStateRequest, AutoHandoffStateResponse>
{
    public Task<AutoHandoffStateResponse> Handle(GetAutoHandoffStateRequest request, CancellationToken cancellationToken) =>
        Task.FromResult(new AutoHandoffStateResponse(request.Callsign, !exclusions.IsExcluded(request.Callsign)));
}
