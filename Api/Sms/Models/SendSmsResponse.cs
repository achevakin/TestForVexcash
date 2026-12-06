namespace Api.Sms.Models;

/// <summary>
/// The recorded SMS identifier and whether the SMS provider accepted it.
/// </summary>
public sealed record SendSmsResponse(Guid Id, bool IsSent);
