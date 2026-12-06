using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api.Sms.Models;

/// <summary>
/// Replacement text for an SMS template.
/// </summary>
public sealed record UpdateSmsTemplateRequest
{
    /// <summary>
    /// The template text with placeholders.
    /// </summary>
    [Required]
    [JsonPropertyName("text")]
    public required string Text { get; init; }
}
