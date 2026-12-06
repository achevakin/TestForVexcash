using Domain.Customer.Application.Exceptions;
using Domain.Customer.Application.Models.Input;
using Domain.Customer.Application.Models.Output;
using Domain.Customer.Application.UseCases.Interfaces;
using Domain.Customer.Domain.Models;
using Domain.Customer.Domain.Repositories;
using Domain.SharedKernel.ValueObjects;

namespace Domain.Customer.Application.UseCases.Realizations;

/// <summary>
/// Implements customer management and credit number lookup.
/// </summary>
internal sealed class CustomerUseCaseManager : ICustomerUseCaseManager, ICustomerGettingUseCaseManager
{
    private readonly ICustomerRepository _customerRepository;

    /// <summary>
    /// Initializes the use case manager with customer storage.
    /// </summary>
    /// <param name="customerRepository">The customer repository.</param>
    public CustomerUseCaseManager(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    /// <inheritdoc />
    public async Task<CustomerInfoOutput> CreateAsync(CustomerCreationInput input, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(input.Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(input.Phone);

        if (!input.CreditNumber.IsValid || input.CreditNumber.IsEmpty)
        {
            throw new ArgumentException("A valid credit number is required.", nameof(input.CreditNumber));
        }

        var customer = new CustomerModel
        {
            Id = Guid.CreateVersion7(),
            Name = input.Name,
            Phone = input.Phone,
            CreditNumber = input.CreditNumber,
            Amount = input.Amount,
            DueDate = input.DueDate,
        };

        var added = await _customerRepository.TryAddAsync(customer, cancellationToken);
        if (!added)
        {
            throw new CustomerCreditNumberAlreadyExistsException();
        }

        return ToOutput(customer);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CustomerInfoOutput>> GetAllAsync(CancellationToken cancellationToken)
    {
        var customerList = await _customerRepository.GetAllAsync(cancellationToken);
        return customerList.Select(ToOutput).ToList();
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        return _customerRepository.DeleteAsync(id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<CustomerInfoOutput> GetCustomerInfoByCreditNumber(CreditNumber creditNumber)
    {
        var customer = await _customerRepository.GetByCreditNumberAsync(creditNumber, CancellationToken.None);
        return customer is null
            ? throw new KeyNotFoundException("Customer with the given credit number was not found.")
            : ToOutput(customer);
    }

    /// <summary>
    /// Maps a customer to the application result.
    /// </summary>
    /// <param name="customer">The customer to map.</param>
    /// <returns>The application result.</returns>
    private static CustomerInfoOutput ToOutput(CustomerModel customer)
    {
        return new CustomerInfoOutput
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
