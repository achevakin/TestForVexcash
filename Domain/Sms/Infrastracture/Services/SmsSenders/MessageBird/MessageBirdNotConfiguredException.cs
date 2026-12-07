namespace Domain.Sms.Infrastracture.Services.SmsSenders.MessageBird;

/// <summary>
/// Indicates that the settings required to create a MessageBird SMS are missing.
/// </summary>
internal sealed class MessageBirdNotConfiguredException : InvalidOperationException
{
    /// <summary>
    /// Initializes an error for missing MessageBird credentials or originator.
    /// </summary>
    public MessageBirdNotConfiguredException()
        : base("MessageBird access key and originator are required.")
    {
    }
}
