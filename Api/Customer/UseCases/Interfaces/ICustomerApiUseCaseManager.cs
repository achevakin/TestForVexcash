using Api.Customer.Models;
using Domain.Customer.Application.Exceptions;

namespace Api.Customer.UseCases.Interfaces;

/// <summary>
/// Defines the API use cases for managing customers.
/// </summary>
public interface ICustomerApiUseCaseManager
{
    /// <summary>
    /// Creates a customer from the request.
    /// </summary>
    /// <param name="request">The details of the new customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created customer.</returns>
    /// <exception cref="CustomerCreditNumberAlreadyExistsException">The credit number already exists.</exception>
    Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Gets all customers.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response containing the customer list.</returns>
    Task<CustomerListResponse> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a customer by identifier.
    /// </summary>
    /// <param name="id">The customer identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> if a customer was deleted.</returns>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
