namespace AutoHandoffPlugin;

/// <summary>
/// The types of the messages that other plugins send to this plugin. Other plugins depend on these names. Do not
/// change them.
/// </summary>
public static class MessageTypes
{
    /// <summary>
    /// The payload is a <see cref="Contracts.GetAutoHandoffStateRequest"/>. The reply is an
    /// <see cref="Contracts.AutoHandoffStateResponse"/>.
    /// </summary>
    public const string GetAutoHandoffState = $"{Plugin.MailboxName}.get-auto-handoff-state";

    /// <summary>
    /// The payload is a <see cref="Contracts.SetAutoHandoffStateRequest"/>. The reply is an
    /// <see cref="Contracts.AutoHandoffStateResponse"/>.
    /// </summary>
    public const string SetAutoHandoffState = $"{Plugin.MailboxName}.set-auto-handoff-state";
}
