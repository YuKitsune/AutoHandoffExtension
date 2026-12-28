using MediatR;
using AutoHandoffPlugin.Contracts;
using vatsys;
using vatSysToolbox.Windows;

namespace AutoHandoffPlugin.Handlers;

public class InitiateHandoffHandler(IGuiInvoker guiInvoker) : IRequestHandler<InitiateHandoffRequest>
{
    public Task Handle(InitiateHandoffRequest request, CancellationToken cancellationToken)
    {
        // vatSys can remove the FDR before the request arrives
        var fdr = FDP2.GetFDRs.FirstOrDefault(f => f.Callsign == request.Callsign);
        if (fdr is null)
            return Task.CompletedTask;

        var sector = SectorsVolumes.Sectors.FirstOrDefault(s => s.Name == request.SectorName)
            ?? throw new InvalidOperationException($"Cannot find the sector {request.SectorName}");

        // vatSys starts the handoffs from the UI thread
        guiInvoker.InvokeOnGUI(_ => MMI.HandoffJurisdiction(fdr, sector));

        return Task.CompletedTask;
    }
}
