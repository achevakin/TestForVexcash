using Domain.Customer.Domain.Models;
using Domain.SharedKernel.ValueObjects;

namespace Domain.Customer.Infrastructure.Repositories.Models;

/// <summary>
/// Represents a row in the customer table.
/// </summary>
internal sealed record CustomerRow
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

    /// <summary>
    /// Maps a customer to a database row.
    /// </summary>
    /// <param name="customer">The customer to persist.</param>
    /// <returns>The database row.</returns>
    public static CustomerRow FromDomain(CustomerModel customer)
    {
        return new CustomerRow
        {
            Id = customer.Id,
            Name = customer.Name,
            Phone = customer.Phone,
            CreditNumber = customer.CreditNumber,
            Amount = customer.Amount,
            DueDate = customer.DueDate,
        };
    }

    /// <summary>
    /// Reconstructs a customer from the database row.
    /// </summary>
    /// <returns>The stored customer.</returns>
    public CustomerModel ToDomain()
    {
        return new CustomerModel
        {
            Id = Id,
            Name = Name,
            Phone = Phone,
            CreditNumber = CreditNumber,
            Amount = Amount,
            DueDate = DueDate,
        };
    }
}
