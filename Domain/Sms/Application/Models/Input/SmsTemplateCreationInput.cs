using Domain.Sms.Domain.Templates.ValueObjects;

namespace Domain.Sms.Application.Models.Input;

/// <summary>
/// Input for creating an SMS template.
/// </summary>
/// <param name="Alias">The unique template alias.</param>
/// <param name="Text">The template text with placeholders.</param>
public sealed record SmsTemplateCreationInput(SmsTemplateAlias Alias, string Text);
