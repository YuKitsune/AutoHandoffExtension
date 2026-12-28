<h1 align="center">
  Auto Handoff
</h1>

<h3 align="center">
  Starts handoffs automatically in vatSys.

  [![GitHub Workflow Status](https://img.shields.io/github/actions/workflow/status/YuKitsune/AutoHandoffPlugin/build.yml?branch=main)](https://github.com/YuKitsune/AutoHandoffPlugin/actions/workflows/build.yml)
  [![License](https://img.shields.io/github/license/YuKitsune/AutoHandoffPlugin)](https://github.com/YuKitsune/AutoHandoffPlugin/blob/main/LICENSE)
  [![Latest Release](https://img.shields.io/github/v/release/YuKitsune/AutoHandoffPlugin?include_prereleases)](https://github.com/YuKitsune/AutoHandoffPlugin/releases)
  [![built with Fallout](https://img.shields.io/badge/built%20with-Fallout-F5C800?logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCI%2BPGNpcmNsZSBjeD0iMTIiIGN5PSIxMiIgcj0iMTIiIGZpbGw9IiNGNUM4MDAiLz48ZyBmaWxsPSIjMTExIj48Y2lyY2xlIGN4PSIxMiIgY3k9IjEyIiByPSIzLjEiLz48cGF0aCBkPSJNOS45OSA5LjAyQTMuNiAzLjYgMCAwIDEgMTQuMDEgOS4wMkwxOC40OSAyLjM4QTExLjYgMTEuNiAwIDAgMCA1LjUxIDIuMzhaTTE1LjU5IDExLjc1QTMuNiAzLjYgMCAwIDEgMTMuNTggMTUuMjRMMTcuMDkgMjIuNDNBMTEuNiAxMS42IDAgMCAwIDIzLjU3IDExLjE5Wk0xMC40MiAxNS4yNEEzLjYgMy42IDAgMCAxIDguNDEgMTEuNzVMMC40MyAxMS4xOUExMS42IDExLjYgMCAwIDAgNi45MSAyMi40M1oiLz48L2c%2BPC9zdmc%2B)](https://github.com/Fallout-build/Fallout)
</h3>

## About

This extension automatically starts outgoing handoffs.
When an aircraft that you track is about to go into the next sector, it starts the handoff to the controller of that sector.

## AHO Status window

To turn automatic handoff on or off for each sector, open the AHO Status window from the **Settings** menu. Other plugins can also open it with a [message](#open-the-aho-status-window).

- A depressed status button (**ON**) means that the extension starts handoffs to that sector automatically.
- Select a status button to change it.
- Select **Enter** to keep the changes, or **Escape** to close the window without the changes.

Automatic handoff is on for all sectors, except the sectors in `DisableAutoHandoffFor` in the configuration.

## Installation

Download the latest version from the [releases page](https://github.com/YuKitsune/AutoHandoffPlugin/releases).
Each release has two files:

- `AutoHandoffExtension.<version>.vsext`: The extension. Use this file if you have the vatSys Extension Host.
- `AutoHandoffPlugin.<version>.zip`: The plugin. Use this file if you do not have the vatSys Extension Host.

> [!WARNING]
> Install the extension **or** the plugin. Do not install both.

### As an extension (recommended)

1. Install the [vatSys Extension Host](https://github.com/YuKitsune/vatSysToolbox/tree/main/source/VatSysExtensionHost).
2. Download `AutoHandoffExtension.<version>.vsext`.
3. Copy the file into the `Plugins` folder of your profile: `Documents\vatSys Files\Profiles\<profile name>\Plugins`.
4. Start vatSys, or select **Reload** in the Extension Manager if vatSys is open.

To update the extension, replace the `.vsext` file with the new one, then select **Reload** in the Extension Manager.

### As a plugin

1. Close vatSys.
2. Download `AutoHandoffPlugin.<version>.zip`.
3. Extract the zip file into the `Plugins` folder of your profile: `Documents\vatSys Files\Profiles\<profile name>\Plugins\AutoHandoffPlugin`.
4. In the `AutoHandoffPlugin` folder, run `unblock-dlls.bat`. Windows blocks files that you download from the internet. This script unblocks them, so that vatSys can load them.
5. Start vatSys.

To update the plugin, close vatSys, and then do the steps again.

## Configuration

The configuration is in the `AutoHandoff.yaml` file.
The extension and the plugin contain a default file.

```yaml
# The plugin starts the handoff when the aircraft is this number of seconds from the next Z-Point.
HandoffLeadTimeSeconds: 60

# The names of the sectors that have automatic handoff off when vatSys starts. Turn it on in the AHO Status window.
# Automatic handoff is on for all the other sectors.
DisableAutoHandoffFor: []
```

| Property | Description |
|---|---|
| `HandoffLeadTimeSeconds` | The extension starts the handoff when the aircraft is this number of seconds, or fewer, from the next Z-Point. It must be more than 0. |
| `DisableAutoHandoffFor` | The names of the sectors that have automatic handoff off when the extension starts, for example `[GLB, BLA]`. You can turn it on for each of them in the AHO Status window. |

To change the configuration, put your `AutoHandoff.yaml` file in your profile.
The extension uses the first file that it finds in these folders:

1. `Profile\Plugins\Configs\Auto Handoff`
2. `Profile\Plugins\Configs`
3. `Profile\Plugins`
4. `Profile`
5. The folder of the extension or the plugin (the default file)

If the file is not valid, the extension does not start, and vatSys shows the error.
If you use the extension, correct the file, then select **Reload** in the Extension Manager.
If you use the plugin, correct the file, then restart vatSys.

## Messages

Other plugins and extensions can send messages to Auto Handoff with [VatSysExtensions.Messaging](https://github.com/YuKitsune/vatSysToolbox/tree/main/source/VatSysExtensions.Messaging).
The mailbox name of Auto Handoff is `dev.eoinmotherway.autohandoff`.

The property names in the requests are case-sensitive.
The callsigns are not case-sensitive.

### Get the automatic handoff state of a flight

Tells you if automatic handoff is enabled for a flight.

| | |
|---|---|
| Kind | Request |
| Type | `dev.eoinmotherway.autohandoff.get-auto-handoff-state` |
| Content type | `application/json` |
| Request | `{ "Callsign": "QFA1" }` |
| Reply | `{ "Callsign": "QFA1", "IsEnabled": true }` |

- `IsEnabled` is `true` unless a plugin disabled automatic handoff for the flight.
- The reply does not tell you if the extension will start a handoff. For example, automatic handoff can be off for the next sector.

### Enable or disable automatic handoff for a flight

Enables or disables automatic handoff for a flight.

| | |
|---|---|
| Kind | Request |
| Type | `dev.eoinmotherway.autohandoff.set-auto-handoff-state` |
| Content type | `application/json` |
| Request | `{ "Callsign": "QFA1", "IsEnabled": false }` |
| Reply | `{ "Callsign": "QFA1", "IsEnabled": false }` |

- `IsEnabled` is `false` to disable automatic handoff, and `true` to enable it again.
- The reply gives the new state.
- The extension keeps the state until vatSys closes, or until the extension stops. Then automatic handoff is enabled again for all flights.
- The extension does not cancel a handoff that is in progress when you disable automatic handoff.

```csharp
record AutoHandoffState(string Callsign, bool IsEnabled);

var json = new JsonMessageSerializer();
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));

try
{
    var reply = await messenger.RequestAsync(
        "dev.eoinmotherway.autohandoff",
        "dev.eoinmotherway.autohandoff.set-auto-handoff-state",
        new { Callsign = "QFA1", IsEnabled = false },
        json,
        timeout.Token);

    var state = reply.Deserialize<AutoHandoffState>(json);
}
catch (OperationCanceledException)
{
    // No reply. Auto Handoff is possibly not installed.
}
```

### Open the AHO Status window

Opens the [AHO Status window](#aho-status-window), or focuses it if it is already open.

| | |
|---|---|
| Kind | Message |
| Type | `dev.eoinmotherway.autohandoff.open-aho-status-window` |
| Content type | `application/json` |
| Content | `{}` |
| Reply | None |

```csharp
await messenger.SendAsync(
    "dev.eoinmotherway.autohandoff",
    "dev.eoinmotherway.autohandoff.open-aho-status-window",
    new { },
    new JsonMessageSerializer());
```
