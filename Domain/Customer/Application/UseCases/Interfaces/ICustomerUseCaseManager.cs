using Domain.Customer.Application.Exceptions;
using Domain.Customer.Application.Models.Input;
using Domain.Customer.Application.Models.Output;

namespace Domain.Customer.Application.UseCases.Interfaces;

/// <summary>
/// Defines the use cases for managing customers.
/// </summary>
public interface ICustomerUseCaseManager
{
    /// <summary>
    /// Creates a customer.
    /// </summary>
    /// <param name="input">The details of the new customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created customer.</returns>
    /// <exception cref="CustomerCreditNumberAlreadyExistsException">The credit number already exists.</exception>
    Task<CustomerInfoOutput> CreateAsync(CustomerCreationInput input, CancellationToken cancellationToken);

    /// <summary>
    /// Gets all customers.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The customer list.</returns>
    Task<IReadOnlyList<CustomerInfoOutput>> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a customer by identifier.
    /// </summary>
    /// <param name="id">The customer identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> if a customer was deleted.</returns>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
