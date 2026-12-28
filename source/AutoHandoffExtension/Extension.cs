using System.IO;
using System.Windows.Forms;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using AutoHandoff.Configuration;
using AutoHandoff.Contracts;
using vatsys;
using vatsys.Plugin;
using VatSysExtensions.Core;
using VatSysExtensions.Core.Configuration;
using VatSysExtensions.Core.Infrastructure;
using VatSysExtensions.Hosting;
using VatSysExtensions.MediatR;
using VatSysExtensions.Messaging;
using VatSysExtensions.Windows;

namespace AutoHandoff;

/// <summary>
/// The vatSys extension. The vatSys Extension Host starts and stops it while vatSys runs.
/// </summary>
public class Extension : IExtension
{
#if DEBUG
    public const string Name = "Auto Handoff - Debug";
#else
    public const string Name = "Auto Handoff";
#endif

    /// <summary>
    /// The name that other plugins use to send messages to this extension.
    /// Should be the same as the ID in extension.json.
    /// </summary>
    public const string MailboxName = "dev.eoinmotherway.autohandoff";

    // The actions that undo things performed during startup, in the opposite sequence of the startup
    readonly Stack<Action> _stopActions = new();

    ILogger<Extension> _logger = null!;
    IErrorWindow _errorWindow = null!;
    IMediator _mediator = null!;
    WindowManager _windowManager = null!;
    HandoffCheckWorker? _handoffCheckWorker;

    // The service collection already contains the logging services and ExtensionContext
    public void ConfigureExtension(IServiceCollection services, ExtensionContext context)
    {
        services
            // Write logs to a file in the vatSys Files folder, with a new file each day
            .AddLogging(logging => logging.AddFile(Path.Combine(Helpers.GetFilesFolder(), "AutoHandoff-{Date}.log")))
            .AddErrorWindow(Name)
            .AddTimeProvider()
            .AddWindowManager()
            .AddPluginMessenger(MailboxName)
            .AddMediatR(c => c.RegisterServicesFromAssemblyContaining<Extension>())
            .AddSingleton(_ => LoadConfiguration(context))
            .AddSingleton<INetwork, VatSysNetwork>()
            .AddSingleton<AutoHandoffExclusions>()
            .AddSingleton<SectorAutoHandoffStates>()
            .AddSingleton<HandoffCheckWorker>();
    }

    public Task StartAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        // Load the configuration first. If it is not valid, the start fails before it changes anything, and the
        // extension host shows the error.
        serviceProvider.GetRequiredService<PluginConfiguration>();

        _logger = serviceProvider.GetRequiredService<ILogger<Extension>>();
        _errorWindow = serviceProvider.GetRequiredService<IErrorWindow>();
        _mediator = serviceProvider.GetRequiredService<IMediator>();
        _windowManager = serviceProvider.GetRequiredService<WindowManager>();

        AddMenuItem();
        _stopActions.Push(() => _windowManager.Close(WindowKeys.AhoStatus));

        // Connect the MediatR handlers that have [PluginMessageHandler] to the messages from other plugins.
        // Make sure you add all the handlers here before you start the messenger.
        var messenger = serviceProvider.GetRequiredService<IPluginMessenger>();
        var handlers = messenger.SubscribeHandlers(
            typeof(Extension).Assembly,
            _mediator,
            new JsonMessageSerializer());
        _stopActions.Push(handlers.Dispose);
        messenger.Start();

        // The extension host removes this callback when the extension stops
        serviceProvider.GetRequiredService<IVatSysEvents>().SubscribeToFdrUpdates(OnFdrUpdated);

        // The FDR updates can be minutes apart, so also check the tracked flights at a fixed interval
        _handoffCheckWorker = serviceProvider.GetRequiredService<HandoffCheckWorker>();
        _handoffCheckWorker.Start();

        _logger.LogInformation("{Name} started", Name);
        return Task.CompletedTask;
    }

    // Undo all that StartAsync did.
    // After the extension is stopped, the extension host will dispose all services registered in IServiceProvider for
    // you, so the messenger closes its mailbox, the work queue stops, etc.
    // Anything you've configured yourself, or anything non-IDisposable that needs to be undone should be done here.
    public async Task StopAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        // Stop the checks first, so no handoff starts while the extension stops
        if (_handoffCheckWorker is not null)
            await _handoffCheckWorker.Stop();

        while (_stopActions.Count > 0)
            _stopActions.Pop()();
    }

    void AddMenuItem()
    {
        var item = new ToolStripMenuItem("AHO Status");
        item.Click += (_, _) => _ = OpenAhoStatusWindow();

        MMI.AddCustomMenuItem(new CustomToolStripMenuItem(
            CustomToolStripMenuItemWindowType.Main,
            CustomToolStripMenuItemCategory.Settings,
            item));

        _stopActions.Push(() => item.Owner?.Items.Remove(item));
    }

    // The menu item click occurs on the UI thread.
    // An exception that is not caught on the UI thread stops vatSys, so catch the exceptions here.
    async Task OpenAhoStatusWindow()
    {
        try
        {
            // The same handler opens the window for the messages from other plugins
            await _mediator.Publish(new OpenAhoStatusWindowNotification());
        }
        catch (Exception ex)
        {
            _errorWindow.Show($"Cannot open the AHO Status window: {ex.Message}");
        }
    }

    // The extension host loads the assembly from bytes, so the assembly has no location. Find the configuration file
    // from the path in the extension context.
    static PluginConfiguration LoadConfiguration(ExtensionContext context)
    {
        var filePath = ConfigurationLocator.LocateConfigurationFile(
            Path.GetDirectoryName(context.AssemblyPath)!,
            ConfigurationLoader.FileName,
            Name);

        return ConfigurationLoader.Load(File.ReadAllText(filePath));
    }

    // vatSys calls this on its own threads, not on the UI thread
    void OnFdrUpdated(FDP2.FDR fdr)
    {
        _ = CheckAutoHandoff(fdr);
    }

    async Task CheckAutoHandoff(FDP2.FDR fdr)
    {
        try
        {
            var request = new CheckAutoHandoffRequest(ContractMapper.ToFlightDataRecord(fdr));
            await _mediator.Send(request);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cannot check {Callsign} for a handoff", fdr.Callsign);
            _errorWindow.Show($"Cannot check {fdr.Callsign} for a handoff: {ex.Message}");
        }
    }
}
