using System.Text.Json.Serialization;
using Domain.SharedKernel.ValueObjects;

namespace Api.Customer.Models;

/// <summary>
/// Customer details returned by the API.
/// </summary>
public sealed record CustomerResponse
{
    /// <summary>
    /// The customer identifier.
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// The customer's name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// The customer's phone number.
    /// </summary>
    [JsonPropertyName("phone")]
    public required PhoneNumber Phone { get; init; }

    /// <summary>
    /// The customer's credit number.
    /// </summary>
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
