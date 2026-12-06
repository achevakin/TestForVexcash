using Domain.SharedKernel.ValueObjects;
using Domain.Sms.Domain.SmsSending.Enums;

namespace Api.Sms.Models;

/// <summary>
/// A message in the customer's SMS history.
/// </summary>
/// <param name="Id">The identifier of the recorded SMS.</param>
/// <param name="TemplateId">The identifier of the template used to render the message.</param>
/// <param name="Phone">The recipient phone number recorded for the sending attempt.</param>
/// <param name="Text">The rendered message text.</param>
/// <param name="Status">The current sending status.</param>
/// <param name="StatusChangedDateUtc">The UTC time of the last status change.</param>
public sealed record SmsMessageResponse(
    Guid Id,
    Guid TemplateId,
    PhoneNumber Phone,
    string Text,
    SmsStatus Status,
    DateTime StatusChangedDateUtc);
