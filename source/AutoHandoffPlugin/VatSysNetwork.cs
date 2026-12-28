using vatsys;

namespace AutoHandoffPlugin;

public class VatSysNetwork : INetwork
{
    // GetOnlineATCs is null when vatSys has no network instance
    public bool IsOnline(string callsign) =>
        Network.GetOnlineATCs?.Any(a => a.Callsign == callsign) ?? false;
}
