using MediatR;
using AutoHandoff.Contracts;

namespace AutoHandoff.Handlers;

public class SetSectorAutoHandoffStatesHandler(SectorAutoHandoffStates states)
    : IRequestHandler<SetSectorAutoHandoffStatesRequest>
{
    public Task Handle(SetSectorAutoHandoffStatesRequest request, CancellationToken cancellationToken)
    {
        foreach (var state in request.States)
            states.Set(state.SectorName, state.IsOn);

        return Task.CompletedTask;
    }
}
