using MediatR;
using AutoHandoffPlugin.Contracts;
using vatSysToolbox.MediatR;

namespace AutoHandoffPlugin.Handlers;

[PluginMessageHandler(MessageTypes.SetAutoHandoffState)]
public class SetAutoHandoffStateHandler(AutoHandoffExclusions exclusions)
    : IRequestHandler<SetAutoHandoffStateRequest, AutoHandoffStateResponse>
{
    public Task<AutoHandoffStateResponse> Handle(SetAutoHandoffStateRequest request, CancellationToken cancellationToken)
    {
        // Automatic handoff is enabled by default. Thus, to disable it, add the flight to the exclusions.
        if (request.IsEnabled)
            exclusions.Include(request.Callsign);
        else
            exclusions.Exclude(request.Callsign);

        return Task.FromResult(new AutoHandoffStateResponse(request.Callsign, request.IsEnabled));
    }
}
