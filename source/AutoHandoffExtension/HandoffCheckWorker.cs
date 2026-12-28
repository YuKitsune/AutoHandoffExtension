using MediatR;
using Microsoft.Extensions.Logging;
using AutoHandoff.Contracts;
using vatsys;
using VatSysExtensions.Core.BackgroundWork;

namespace AutoHandoff;

/// <summary>
/// Checks the flights that this controller tracks at a fixed interval, so a handoff starts on time.
/// </summary>
/// <remarks>
/// vatSys sends FDR updates only every two minutes in level flight (the automatic position reports), and when the
/// FDR changes. That interval is longer than the handoff lead time, so the FDR updates alone can miss the time to
/// start the handoff.
/// </remarks>
public sealed class HandoffCheckWorker
{
    static readonly TimeSpan CheckInterval = TimeSpan.FromSeconds(5);

    readonly IMediator _mediator;
    readonly ILogger<HandoffCheckWorker> _logger;
    readonly BackgroundTask _backgroundTask;

    public HandoffCheckWorker(IMediator mediator, ILogger<HandoffCheckWorker> logger)
    {
        _mediator = mediator;
        _logger = logger;
        _backgroundTask = new BackgroundTask(Run);
    }

    public void Start() => _backgroundTask.Start();

    public Task Stop() => _backgroundTask.Stop();

    async Task Run(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await CheckTrackedFlights(cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                // Keep the worker running. The next check can succeed.
                _logger.LogError(ex, "Cannot get the tracked flights to check for handoffs");
            }

            try
            {
                await Task.Delay(CheckInterval, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }

    async Task CheckTrackedFlights(CancellationToken cancellationToken)
    {
        // GetFDRs returns a copy of the list, so it is safe to use on this thread
        foreach (var fdr in FDP2.GetFDRs.Where(f => f.IsTrackedByMe && !f.IsHandoff))
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                var request = new CheckAutoHandoffRequest(ContractMapper.ToFlightDataRecord(fdr));
                await _mediator.Send(request, cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // Check the other flights. A problem with one flight must not stop their handoffs.
                _logger.LogError(ex, "Cannot check {Callsign} for a handoff", fdr.Callsign);
            }
        }
    }
}
