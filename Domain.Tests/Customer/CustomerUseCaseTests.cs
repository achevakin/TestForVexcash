using Domain.Customer.Application.Exceptions;
using Domain.Customer.Application.Models.Input;
using Domain.Customer.Application.UseCases.Interfaces;
using Domain.SharedKernel.ValueObjects;
using Domain.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Domain.Tests.Customer;

public sealed class CustomerUseCaseTests
{
    [Fact]
    public async Task Create_PersistsCustomerAndSupportsCreditNumberLookupFromAnotherScope()
    {
        using var host = new DomainTestHost();
        await using var services = await host.CreateServicesAsync();
        using var writeScope = services.CreateScope();
        var customers = writeScope.ServiceProvider.GetRequiredService<ICustomerUseCaseManager>();
        var input = CustomerInput("CR-001");

        var created = await customers.CreateAsync(input, CancellationToken.None);

        using var readScope = services.CreateScope();
        var lookup = readScope.ServiceProvider.GetRequiredService<ICustomerGettingUseCaseManager>();
        var stored = await lookup.GetCustomerInfoByCreditNumber(input.CreditNumber);
        Assert.NotEqual(Guid.Empty, stored.Id);
        Assert.Equal(created.Id, stored.Id);
        Assert.Equal(input.Name, stored.Name);
        Assert.Equal(input.Phone, stored.Phone);
        Assert.Equal(input.CreditNumber, stored.CreditNumber);
        Assert.Equal(input.Amount, stored.Amount);
        Assert.Equal(input.DueDate, stored.DueDate);
    }

    [Fact]
    public async Task Create_RejectsDuplicateCreditNumberWithoutOverwritingCustomer()
    {
        using var host = new DomainTestHost();
        await using var services = await host.CreateServicesAsync();
        using var scope = services.CreateScope();
        var customers = scope.ServiceProvider.GetRequiredService<ICustomerUseCaseManager>();
        var input = CustomerInput("CR-001");
        var created = await customers.CreateAsync(input, CancellationToken.None);

        await Assert.ThrowsAsync<CustomerCreditNumberAlreadyExistsException>(() =>
            customers.CreateAsync(input with { Name = "Different name" }, CancellationToken.None));

        var stored = Assert.Single(await customers.GetAllAsync(CancellationToken.None));
        Assert.Equal(created, stored);
    }

    [Theory]
    [InlineData("+4915112345678", "CR-001", "Phone")]
    [InlineData("4915112345678", "", "CreditNumber")]
    public async Task Create_RejectsInvalidValueObjectsWhenCalledWithoutApi(string phone, string creditNumber, string parameter)
    {
        using var host = new DomainTestHost();
        await using var services = await host.CreateServicesAsync();
        using var scope = services.CreateScope();
        var customers = scope.ServiceProvider.GetRequiredService<ICustomerUseCaseManager>();
        var input = CustomerInput(creditNumber) with { Phone = new PhoneNumber(phone) };

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => customers.CreateAsync(input, CancellationToken.None));

        Assert.Equal(parameter, exception.ParamName);
        Assert.Empty(await customers.GetAllAsync(CancellationToken.None));
    }

    private static CustomerCreationInput CustomerInput(string creditNumber) => new(
        "Anne", new PhoneNumber("4915112345678"), new CreditNumber(creditNumber), 123.45m, new DateOnly(2027, 1, 15));
}
