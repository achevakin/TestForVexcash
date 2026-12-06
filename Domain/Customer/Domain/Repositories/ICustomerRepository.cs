using Domain.Customer.Domain.Models;
using Domain.SharedKernel.ValueObjects;

namespace Domain.Customer.Domain.Repositories;

/// <summary>
/// Defines access to persisted customers.
/// </summary>
internal interface ICustomerRepository
{
    /// <summary>
    /// Adds the customer and returns false if the credit number is already registered.
    /// </summary>
    /// <param name="customer">The customer to add.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> if the customer was added.</returns>
    Task<bool> TryAddAsync(CustomerModel customer, CancellationToken cancellationToken);

    /// <summary>
    /// Gets all stored customers.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The customer list.</returns>
    Task<IReadOnlyList<CustomerModel>> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Gets a customer by credit number.
    /// </summary>
    /// <param name="creditNumber">The credit number to look up.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The customer associated with the credit number.</returns>
    /// <exception cref="KeyNotFoundException">There is no customer with the given credit number.</exception>
    Task<CustomerModel> GetByCreditNumberAsync(CreditNumber creditNumber, CancellationToken cancellationToken);

    /// <summary>
    /// Removes a stored customer by identifier.
    /// </summary>
    /// <param name="id">The customer identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> if a customer was removed.</returns>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
