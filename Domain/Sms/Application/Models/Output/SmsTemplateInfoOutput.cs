using Domain.Sms.Domain.Templates.ValueObjects;

namespace Domain.Sms.Application.Models.Output;

/// <summary>
/// Information about an SMS template.
/// </summary>
/// <param name="Id">The template identifier.</param>
/// <param name="Alias">The unique template alias.</param>
/// <param name="Text">The template text with placeholders.</param>
public sealed record SmsTemplateInfoOutput(Guid Id, SmsTemplateAlias Alias, string Text);
