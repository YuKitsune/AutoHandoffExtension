namespace AutoHandoff.ViewModels.Design;

/// <summary>
/// Sample data for the XAML designer: more sectors than the list can show, so that the scroll bar shows, and some
/// sectors with automatic handoff off. The view only uses this class in design mode (<c>d:DataContext</c>), and never
/// at run time.
/// </summary>
/// <remarks>
/// The class has the properties that the view binds to, with the same names as <see cref="AhoStatusViewModel"/>. It
/// has no commands. It does not use vatSys, which the designer cannot load.
/// </remarks>
public sealed class DesignAhoStatusViewModel
{
    public IReadOnlyList<SectorStatusViewModel> Sectors { get; } =
    [
        new("BLA", true),
        new("DAY", true),
        new("GLB", true),
        new("HEN", false),
        new("HUM", true),
        new("ISA", true),
        new("KEN", false),
        new("MDE", true),
        new("NSA", true),
        new("TBD", true),
        new("WOL", false),
    ];
}
