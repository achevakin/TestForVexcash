using Api.Customer.Models;
using Domain.Customer.Application.Exceptions;
using Domain.Customer.Application.Models.Input;
using Domain.Customer.Application.Models.Output;
using Domain.Customer.Application.UseCases.Interfaces;

namespace Api.Customer.UseCases;

/// <summary>
/// Maps customer HTTP contracts to the customer application use cases.
/// </summary>
public sealed class CustomerApiUseCaseManager
{
    private readonly ICustomerUseCaseManager _customerUseCaseManager;

    /// <summary>
    /// Initializes the API use case manager with the customer use cases.
    /// </summary>
    /// <param name="customerUseCaseManager">The customer application use cases.</param>
    public CustomerApiUseCaseManager(ICustomerUseCaseManager customerUseCaseManager)
    {
        _customerUseCaseManager = customerUseCaseManager;
    }

    /// <summary>
    /// Creates a customer from the request.
    /// </summary>
    /// <param name="request">The details of the new customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created customer.</returns>
    /// <exception cref="CustomerCreditNumberAlreadyExistsException">The credit number already exists.</exception>
    public async Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken)
    {
        var input = new CustomerCreationInput(
            request.Name,
            request.Phone,
            request.CreditNumber,
            request.Amount,
            request.DueDate);

        var customer = await _customerUseCaseManager.CreateAsync(input, cancellationToken);
        return ToResponse(customer);
    }

    /// <summary>
    /// Gets all customers.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response containing the customer list.</returns>
    public async Task<CustomerListResponse> GetAllAsync(CancellationToken cancellationToken)
    {
        var customerList = await _customerUseCaseManager.GetAllAsync(cancellationToken);
        return new CustomerListResponse
        {
            CustomerList = customerList.Select(ToResponse).ToList(),
        };
    }

    /// <summary>
    /// Deletes a customer by identifier.
    /// </summary>
    /// <param name="id">The customer identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> if a customer was deleted.</returns>
    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        return _customerUseCaseManager.DeleteAsync(id, cancellationToken);
    }

    /// <summary>
    /// Maps an application result to the HTTP response model.
    /// </summary>
    /// <param name="customer">The customer to map.</param>
    /// <returns>The customer response.</returns>
    private static CustomerResponse ToResponse(CustomerInfoOutput customer)
    {
        return new CustomerResponse
        {
            Id = customer.Id,
            Name = customer.Name,
            Phone = customer.Phone,
            CreditNumber = customer.CreditNumber,
            Amount = customer.Amount,
            DueDate = customer.DueDate,
        };
    }
}
