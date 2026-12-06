using Domain.SharedKernel.ValueObjects;

namespace Domain.Customer.Domain.Models;

/// <summary>
/// Represents a customer and the customer's credit details.
/// </summary>
internal sealed record CustomerModel
{
    /// <summary>
    /// The customer identifier.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// The customer's name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The customer's phone number.
    /// </summary>
    public required PhoneNumber Phone { get; init; }

    /// <summary>
    /// The customer's credit number.
    /// </summary>
    public required CreditNumber CreditNumber { get; init; }

    /// <summary>
    /// The credit amount.
    /// </summary>
    public required decimal Amount { get; init; }

    /// <summary>
    /// The credit due date.
    /// </summary>
    public required DateOnly DueDate { get; init; }
}
