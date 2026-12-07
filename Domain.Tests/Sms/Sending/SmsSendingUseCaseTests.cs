using Dapper;
using Domain.Customer.Application.Models.Input;
using Domain.Customer.Application.UseCases.Interfaces;
using Domain.Infrastructure.Database;
using Domain.SharedKernel.ValueObjects;
using Domain.Sms.Application.Models.Input;
using Domain.Sms.Application.UseCases.Interfaces;
using Domain.Sms.Domain.SmsSending.Enums;
using Domain.Sms.Domain.SmsSending.Models;
using Domain.Sms.Domain.SmsSending.Repositories;
using Domain.Sms.Domain.SmsSending.Services;
using Domain.Sms.Domain.SmsSending.ValueObjects;
using Domain.Sms.Domain.Templates.Exceptions;
using Domain.Sms.Domain.Templates.ValueObjects;
using Domain.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TestSupport;

namespace Domain.Tests.Sms.Sending;

public sealed class SmsSendingUseCaseTests
{
    private static readonly CreditNumber Credit = new("CR-001");
    private static readonly SmsTemplateAlias TemplateAlias = new("reminder");
    private static readonly PhoneNumber Phone = new("4915112345678");

    [Theory]
    [InlineData(true, SmsStatus.Sended, "test-message-id", null, null)]
    [InlineData(false, SmsStatus.SendingError, null, "test-rejection", "The test provider rejected the message.")]
    public async Task Send_PersistsRenderedMessageAndProviderResult(
        bool accepted, SmsStatus status, string? providerId, string? errorCode, string? errorMessage)
    {
        using var host = new DomainTestHost();
        var sender = new StubSmsSender(accepted);
        await using var services = await host.CreateServicesAsync(collection => RegisterSender(collection, sender));
        using var scope = services.CreateScope();
        var customers = scope.ServiceProvider.GetRequiredService<ICustomerUseCaseManager>();
        var customer = await customers.CreateAsync(CustomerInput(Credit), CancellationToken.None);
        var templateId = await CreateTemplateAsync(scope.ServiceProvider);
        var sending = scope.ServiceProvider.GetRequiredService<ISmsSendingUseCaseManager>();

        var result = await sending.SendForCreditNumberAsync(Credit, TemplateAlias);

        var submitted = Assert.Single(sender.AttemptList);
        Assert.Equal(SmsStatus.Sending, submitted.Status);
        using var readScope = services.CreateScope();
        var history = readScope.ServiceProvider.GetRequiredService<ISmsHistoryUseCaseManager>();
        var saved = Assert.Single(await history.GetByCustomerIdAsync(customer.Id, CancellationToken.None));
        Assert.Equal(accepted, result.IsSended);
        Assert.Equal(result.Id, submitted.Id);
        Assert.Equal(result.Id, saved.Id);
        Assert.Equal(status, saved.Status);
        Assert.Equal(Phone, saved.Recipient.Phone);
        Assert.Equal(templateId, saved.TemplateId);
        Assert.Equal("Hello, Anna! Credit CR-001: 123.45 due 15.01.2027.", saved.Text);
        Assert.Equal(sender.Name, saved.ProviderName);
        Assert.Equal(providerId, saved.ProviderSmsId);
        Assert.Equal(errorCode, saved.ProviderErrorCode);
        Assert.Equal(errorMessage, saved.ProviderErrorMessage);
        Assert.Equal(accepted, saved.ProviderDataJson?["accepted"]?.GetValue<bool>());
    }

    [Fact]
    public async Task Send_WithMissingCustomerOrTemplate_DoesNotRecordOrSubmitSms()
    {
        using var host = new DomainTestHost();
        var sender = new StubSmsSender();
        await using var services = await host.CreateServicesAsync(collection => RegisterSender(collection, sender));
        using var scope = services.CreateScope();
        var sending = scope.ServiceProvider.GetRequiredService<ISmsSendingUseCaseManager>();
        await CreateTemplateAsync(scope.ServiceProvider);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => sending.SendForCreditNumberAsync(Credit, TemplateAlias));

        var customers = scope.ServiceProvider.GetRequiredService<ICustomerUseCaseManager>();
        await customers.CreateAsync(CustomerInput(Credit), CancellationToken.None);
        await Assert.ThrowsAsync<SmsTemplateNotFoundException>(() =>
            sending.SendForCreditNumberAsync(Credit, new SmsTemplateAlias("missing")));

        var connection = await scope.ServiceProvider.GetRequiredService<IDbConnectionManager>().GetConnectionAsync(CancellationToken.None);
        Assert.Equal(0, await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM sms;"));
        Assert.Empty(sender.AttemptList);
    }

    [Fact]
    public async Task History_FiltersByCustomerAndOrdersByStatusChangeThenId()
    {
        using var host = new DomainTestHost();
        await using var services = await host.CreateServicesAsync();
        using var scope = services.CreateScope();
        var customers = scope.ServiceProvider.GetRequiredService<ICustomerUseCaseManager>();
        var customer = await customers.CreateAsync(CustomerInput(Credit), CancellationToken.None);
        var other = await customers.CreateAsync(CustomerInput(new CreditNumber("CR-002")), CancellationToken.None);
        var repository = scope.ServiceProvider.GetRequiredService<ISmsRepository>();
        var latest = new DateTime(2027, 1, 15, 8, 0, 0, DateTimeKind.Utc);
        var message = SmsModel.Create(new SmsRecipient { Id = customer.Id, Phone = Phone }, Guid.NewGuid(), "Hello.", "TestProvider");
        var old = message with { Id = Guid.Parse("00000000-0000-0000-0000-000000000003"), StatusChangedDateUtc = latest.AddDays(-1) };
        var first = message with { Id = Guid.Parse("00000000-0000-0000-0000-000000000001"), StatusChangedDateUtc = latest };
        var second = message with { Id = Guid.Parse("00000000-0000-0000-0000-000000000002"), StatusChangedDateUtc = latest };
        var unrelated = message with { Recipient = new SmsRecipient { Id = other.Id, Phone = Phone }, StatusChangedDateUtc = latest };
        await repository.AddAsync(first);
        await repository.AddAsync(old);
        await repository.AddAsync(unrelated);
        await repository.AddAsync(second);

        var history = scope.ServiceProvider.GetRequiredService<ISmsHistoryUseCaseManager>();
        var result = await history.GetByCustomerIdAsync(customer.Id, CancellationToken.None);

        Assert.Equal(new[] { second.Id, first.Id, old.Id }, result.Select(sms => sms.Id));
        Assert.Equal(unrelated.Id, Assert.Single(await history.GetByCustomerIdAsync(other.Id, CancellationToken.None)).Id);
    }

    [Fact]
    public async Task DeletingCustomer_UnlinksButKeepsTheRecordedMessage()
    {
        using var host = new DomainTestHost();
        var sender = new StubSmsSender();
        await using var services = await host.CreateServicesAsync(collection => RegisterSender(collection, sender));
        using var scope = services.CreateScope();
        var customers = scope.ServiceProvider.GetRequiredService<ICustomerUseCaseManager>();
        var customer = await customers.CreateAsync(CustomerInput(Credit), CancellationToken.None);
        await CreateTemplateAsync(scope.ServiceProvider);
        var sending = scope.ServiceProvider.GetRequiredService<ISmsSendingUseCaseManager>();
        var result = await sending.SendForCreditNumberAsync(Credit, TemplateAlias);

        Assert.True(await customers.DeleteAsync(customer.Id, CancellationToken.None));

        var connection = await scope.ServiceProvider.GetRequiredService<IDbConnectionManager>().GetConnectionAsync(CancellationToken.None);
        var phone = await connection.QuerySingleAsync<string>(
            "SELECT phone FROM sms WHERE id = @Id AND customer_id IS NULL;", new { result.Id });
        Assert.Equal(Phone.Value, phone);
    }

    private static void RegisterSender(IServiceCollection services, StubSmsSender sender)
    {
        services.RemoveAll<ISmsSender>();
        services.AddSingleton<ISmsSender>(sender);
    }

    private static CustomerCreationInput CustomerInput(CreditNumber creditNumber) =>
        new("Anna", Phone, creditNumber, 123.45m, new DateOnly(2027, 1, 15));

    private static async Task<Guid> CreateTemplateAsync(IServiceProvider services)
    {
        var templates = services.GetRequiredService<ISmsTemplateUseCaseManager>();
        var input = new SmsTemplateCreationInput(TemplateAlias,
            "Hello, {customerName}! Credit {creditNumber}: {creditAmount} due {creditDueDate}.");
        return (await templates.CreateAsync(input, CancellationToken.None)).Id;
    }
}
