using Domain.Sms.Application.Exceptions;
using Domain.Sms.Application.Models.Input;
using Domain.Sms.Application.UseCases.Interfaces;
using Domain.Sms.Domain.Templates.Exceptions;
using Domain.Sms.Domain.Templates.ValueObjects;
using Domain.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Domain.Tests.Sms.Templates;

public sealed class SmsTemplateUseCaseTests
{
    [Fact]
    public async Task Create_RejectsAnAliasAlreadyInUseAndKeepsTheOriginal()
    {
        using var host = new DomainTestHost();
        await using var services = await host.CreateServicesAsync();
        using var scope = services.CreateScope();
        var templates = scope.ServiceProvider.GetRequiredService<ISmsTemplateUseCaseManager>();
        var alias = new SmsTemplateAlias("reminder");
        var created = await templates.CreateAsync(new SmsTemplateCreationInput(alias, "Hello {customerName}."), CancellationToken.None);

        await Assert.ThrowsAsync<SmsTemplateAliasAlreadyExistsException>(() =>
            templates.CreateAsync(new SmsTemplateCreationInput(alias, "A different message."), CancellationToken.None));

        Assert.Equal(created, Assert.Single(await templates.GetAllAsync(CancellationToken.None)));
    }

    [Fact]
    public async Task Create_RejectsUnsupportedPlaceholdersBeforeInserting()
    {
        using var host = new DomainTestHost();
        await using var services = await host.CreateServicesAsync();
        using var scope = services.CreateScope();
        var templates = scope.ServiceProvider.GetRequiredService<ISmsTemplateUseCaseManager>();

        await Assert.ThrowsAsync<SmsTemplateUnknownPlaceholdersException>(() => templates.CreateAsync(
            new SmsTemplateCreationInput(new SmsTemplateAlias("reminder"), "Hi {unknown}."), CancellationToken.None));

        Assert.Empty(await templates.GetAllAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Update_PersistsValidTextAndKeepsItWhenTheNextUpdateIsRejected()
    {
        using var host = new DomainTestHost();
        await using var services = await host.CreateServicesAsync();
        using var scope = services.CreateScope();
        var templates = scope.ServiceProvider.GetRequiredService<ISmsTemplateUseCaseManager>();
        var alias = new SmsTemplateAlias("reminder");
        var created = await templates.CreateAsync(new SmsTemplateCreationInput(alias, "Hello."), CancellationToken.None);
        const string updatedText = "Credit {creditNumber} is due.";

        await templates.UpdateAsync(alias, updatedText, CancellationToken.None);
        await Assert.ThrowsAsync<SmsTemplateUnknownPlaceholdersException>(() =>
            templates.UpdateAsync(alias, "Credit {unknown} is due.", CancellationToken.None));

        using var readScope = services.CreateScope();
        var stored = await readScope.ServiceProvider.GetRequiredService<ISmsTemplateUseCaseManager>()
            .GetByAliasAsync(alias, CancellationToken.None);
        Assert.Equal(created.Id, stored.Id);
        Assert.Equal(updatedText, stored.Text);
    }
}
