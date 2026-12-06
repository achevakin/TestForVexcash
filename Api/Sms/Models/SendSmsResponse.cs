namespace Api.Sms.Models;

/// <summary>
/// The recorded SMS identifier and whether the SMS provider accepted it.
/// </summary>
/// <param name="Id">The identifier of the recorded SMS.</param>
/// <param name="IsSent">Whether the SMS provider accepted the message.</param>
public sealed record SendSmsResponse(Guid Id, bool IsSent);
