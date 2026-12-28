using MediatR;
using AutoHandoff.Contracts;
using AutoHandoff.ViewModels;
using AutoHandoff.Windows;
using VatSysExtensions.Core;
using VatSysExtensions.MediatR;
using VatSysExtensions.Windows;

namespace AutoHandoff.Handlers;

/// <summary>
/// Opens the AHO Status window, from the Settings menu or from a message of another plugin.
/// </summary>
[PluginMessageHandler(MessageTypes.OpenAhoStatusWindow)]
public class OpenAhoStatusWindowHandler(WindowManager windowManager, IMediator mediator, IErrorWindow errorWindow)
    : INotificationHandler<OpenAhoStatusWindowNotification>
{
    // The handler can run on the thread of the messenger. WindowManager makes the view on the UI thread.
    public Task Handle(OpenAhoStatusWindowNotification notification, CancellationToken cancellationToken)
    {
        windowManager.OpenOrFocus(
            WindowKeys.AhoStatus,
            "AHO Status",
            windowHandle => new AhoStatusView(new AhoStatusViewModel(mediator, errorWindow, windowHandle)),
            new WindowOptions { CanMinimise = false });

        return Task.CompletedTask;
    }
}
