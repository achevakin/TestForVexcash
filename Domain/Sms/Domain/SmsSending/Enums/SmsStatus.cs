namespace Domain.Sms.Domain.SmsSending.Enums;

/// <summary>
/// Stateses of working with SMS
/// </summary>
internal enum SmsStatus
{
    /// <summary>
    /// Default value
    /// </summary>
    Unknown = 0,

    /// <summary>
    /// Sending process
    /// </summary>
    Sending = 10,

    /// <summary>
    /// Error when try send SMS
    /// </summary>
    SendingError = 20,

    /// <summary>
    /// SMS provider accepted
    /// </summary>
    Sended = 30,
}
