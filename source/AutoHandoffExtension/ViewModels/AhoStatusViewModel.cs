using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using AutoHandoff.Contracts;
using VatSysExtensions.Core;
using VatSysExtensions.Windows;

namespace AutoHandoff.ViewModels;

/// <summary>
/// The AHO Status window. The controller turns automatic handoff on or off for each sector. The changes take effect
/// only when the controller presses Enter.
/// </summary>
public partial class AhoStatusViewModel : ObservableObject
{
    readonly IMediator _mediator;
    readonly IErrorWindow _errorWindow;
    readonly IWindowHandle _windowHandle;

    public ObservableCollection<SectorStatusViewModel> Sectors { get; } = [];

    public AhoStatusViewModel(IMediator mediator, IErrorWindow errorWindow, IWindowHandle windowHandle)
    {
        _mediator = mediator;
        _errorWindow = errorWindow;
        _windowHandle = windowHandle;

        _ = LoadSectors();
    }

    // The constructor runs on the UI thread, and the await continues on the UI thread. So you can change Sectors here.
    async Task LoadSectors()
    {
        try
        {
            var states = await _mediator.Send(new GetSectorAutoHandoffStatesRequest());
            foreach (var state in states)
                Sectors.Add(new SectorStatusViewModel(state.SectorName, state.IsOn));
        }
        catch (Exception ex)
        {
            _errorWindow.Show($"Cannot get the AHO status of the sectors: {ex.Message}");
        }
    }

    [RelayCommand]
    async Task Enter()
    {
        try
        {
            var states = Sectors.Select(s => new SectorAutoHandoffState(s.Name, s.IsOn)).ToList();
            await _mediator.Send(new SetSectorAutoHandoffStatesRequest(states));
            _windowHandle.Close();
        }
        catch (Exception ex)
        {
            _errorWindow.Show($"Cannot change the AHO status of the sectors: {ex.Message}");
        }
    }

    // Close without the changes
    [RelayCommand]
    void Escape() => _windowHandle.Close();
}

/// <summary>
/// A row of the AHO Status window. <see cref="IsOn"/> changes when the controller presses the status button, but the
/// change takes effect only when the controller presses Enter.
/// </summary>
public partial class SectorStatusViewModel(string name, bool isOn) : ObservableObject
{
    public string Name { get; } = name;

    [ObservableProperty] bool _isOn = isOn;
}
