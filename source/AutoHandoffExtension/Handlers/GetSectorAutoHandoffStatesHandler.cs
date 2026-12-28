using MediatR;
using AutoHandoff.Contracts;
using vatsys;

namespace AutoHandoff.Handlers;

public class GetSectorAutoHandoffStatesHandler(SectorAutoHandoffStates states)
    : IRequestHandler<GetSectorAutoHandoffStatesRequest, IReadOnlyList<SectorAutoHandoffState>>
{
    public Task<IReadOnlyList<SectorAutoHandoffState>> Handle(
        GetSectorAutoHandoffStatesRequest request,
        CancellationToken cancellationToken)
    {
        // The same sectors as the vatSys handoff window. ToList copies the list, because vatSys can change it.
        IReadOnlyList<SectorAutoHandoffState> result = SectorsVolumes.Sectors.ToList()
            .Where(s => s.HandoffEligible)
            .Select(s => s.Name)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
            .Select(name => new SectorAutoHandoffState(name, states.IsOn(name)))
            .ToList();

        return Task.FromResult(result);
    }
}
