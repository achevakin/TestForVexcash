using Domain.Sms.Domain.SmsSending.Enums;

namespace Api.Sms.Models;

/// <summary>
/// A message in the customer's SMS history.
/// </summary>
public sealed record SmsMessageResponse(
    Guid Id,
    Guid TemplateId,
    string Phone,
    string Text,
    SmsStatus Status,
    DateTime StatusChangedDateUtc);
