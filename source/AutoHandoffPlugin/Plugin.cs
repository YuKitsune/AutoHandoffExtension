using System.ComponentModel.Composition;
using System.IO;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using AutoHandoffPlugin.Configuration;
using AutoHandoffPlugin.Contracts;
using vatsys;
using vatsys.Plugin;
using vatSysToolbox;
using vatSysToolbox.Configuration;
using vatSysToolbox.Extensions;
using vatSysToolbox.MediatR;
using vatSysToolbox.Messaging;
using vatSysToolbox.Windows;

namespace AutoHandoffPlugin;

[Export(typeof(IPlugin))]
public class Plugin : IPlugin
{
#if DEBUG
    public const string Name = "Auto Handoff Plugin - Debug";
#else
    public const string Name = "Auto Handoff Plugin";
#endif

    /// <summary>
    /// The name that other plugins use to send messages to this plugin.
    /// </summary>
    public const string MailboxName = "dev.eoinmotherway.autohandoff";

    readonly IErrorReporter _errorReporter;
    readonly IMediator _mediator;
    readonly bool _isConfigured;

    string IPlugin.Name => Name;

    public Plugin()
    {
        var serviceProvider = new ServiceCollection()
            .AddLogging()
            .AddErrorReporter(Name)
            .AddClock()
            .AddWindowManager()
            .AddWorkQueue()
            .AddPluginMessenger(MailboxName)
            .AddMediatR(c => c.RegisterServicesFromAssemblyContaining<Plugin>())
            .AddSingleton(_ => LoadConfiguration())
            .AddSingleton(TimeProvider.System)
            .AddSingleton<INetwork, VatSysNetwork>()
            .AddSingleton<AutoHandoffExclusions>()
            .BuildServiceProvider();

        _errorReporter = serviceProvider.GetRequiredService<IErrorReporter>();
        _mediator = serviceProvider.GetRequiredService<IMediator>();

        // An exception in the constructor can stop vatSys from loading the other plugins. Thus, report the error,
        // and do not start the handoffs.
        try
        {
            serviceProvider.GetRequiredService<PluginConfiguration>();
            _isConfigured = true;
        }
        catch (Exception ex)
        {
            _errorReporter.ReportError(ex, "Cannot load the configuration. The plugin will not start handoffs");
        }

        // Connect the handlers that have the PluginMessageHandler attribute to the messages from other plugins.
        // Add all the handlers before you start the messenger.
        var messenger = serviceProvider.GetRequiredService<IPluginMessenger>();
        messenger.SubscribeHandlers(typeof(Plugin).Assembly, _mediator, new JsonMessageSerializer());
        messenger.Start();
    }

    PluginConfiguration LoadConfiguration()
    {
        var filePath = ConfigurationLocator.LocateConfigurationFile(this, ConfigurationLoader.FileName);
        return ConfigurationLoader.Load(File.ReadAllText(filePath));
    }

    public void OnFDRUpdate(FDP2.FDR updated)
    {
        if (!_isConfigured)
            return;

        _ = PublishFlightDataRecordUpdated(updated);
    }

    async Task PublishFlightDataRecordUpdated(FDP2.FDR fdr)
    {
        try
        {
            var notification = new FlightDataRecordUpdatedNotification(ContractMapper.ToFlightDataRecord(fdr));
            await _mediator.Publish(notification);
        }
        catch (Exception ex)
        {
            _errorReporter.ReportError(ex, $"Cannot process the update of {fdr.Callsign}");
        }
    }

    public void OnRadarTrackUpdate(RDP.RadarTrack updated)
    {
    }
}
