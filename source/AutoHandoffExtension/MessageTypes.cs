namespace AutoHandoff;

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
    public const string GetAutoHandoffState = $"{Extension.MailboxName}.get-auto-handoff-state";

    /// <summary>
    /// The payload is a <see cref="Contracts.SetAutoHandoffStateRequest"/>. The reply is an
    /// <see cref="Contracts.AutoHandoffStateResponse"/>.
    /// </summary>
    public const string SetAutoHandoffState = $"{Extension.MailboxName}.set-auto-handoff-state";

    /// <summary>
    /// The payload is an <see cref="Contracts.OpenAhoStatusWindowNotification"/>, as an empty JSON object. There is
    /// no reply.
    /// </summary>
    public const string OpenAhoStatusWindow = $"{Extension.MailboxName}.open-aho-status-window";
}
