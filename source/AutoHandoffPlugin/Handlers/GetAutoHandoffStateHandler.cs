using MediatR;
using AutoHandoffPlugin.Contracts;
using vatSysToolbox.MediatR;

namespace AutoHandoffPlugin.Handlers;

[PluginMessageHandler(MessageTypes.GetAutoHandoffState)]
public class GetAutoHandoffStateHandler(AutoHandoffExclusions exclusions)
    : IRequestHandler<GetAutoHandoffStateRequest, AutoHandoffStateResponse>
{
    public Task<AutoHandoffStateResponse> Handle(GetAutoHandoffStateRequest request, CancellationToken cancellationToken) =>
        Task.FromResult(new AutoHandoffStateResponse(request.Callsign, !exclusions.IsExcluded(request.Callsign)));
}
