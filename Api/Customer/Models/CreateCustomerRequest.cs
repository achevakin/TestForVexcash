using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Api.Validation;
using Domain.SharedKernel.ValueObjects;

namespace Api.Customer.Models;

/// <summary>
/// Customer details supplied to the creation endpoint.
/// </summary>
public sealed record CreateCustomerRequest
{
    /// <summary>
    /// The customer's name.
    /// </summary>
    [Required]
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// The customer's phone number.
    /// </summary>
    [Required]
    [JsonPropertyName("phone")]
    public required string Phone { get; init; }

    /// <summary>
    /// The customer's credit number.
    /// </summary>
    [RequiredValueObject<string>]
    [JsonPropertyName("creditNumber")]
    public required CreditNumber CreditNumber { get; init; }

    /// <summary>
    /// The credit amount.
    /// </summary>
    [JsonPropertyName("amount")]
    public required decimal Amount { get; init; }

    /// <summary>
    /// The credit due date.
    /// </summary>
    [JsonPropertyName("dueDate")]
    public required DateOnly DueDate { get; init; }
}
