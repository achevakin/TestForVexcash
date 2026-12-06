using Domain.Sms.Application.Exceptions;
using Domain.Sms.Application.Models.Input;
using Domain.Sms.Application.Models.Output;
using Domain.Sms.Application.UseCases.Interfaces;
using Domain.Sms.Domain.Templates.Models;
using Domain.Sms.Domain.Templates.Repositories.Interfaces;
using Domain.Sms.Domain.Templates.ValueObjects;

namespace Domain.Sms.Application.UseCases.Realizations;

/// <inheritdoc cref="ISmsTemplateUseCaseManager"/>
internal sealed class SmsTemplateUseCaseManager : ISmsTemplateUseCaseManager
{
    private readonly ISmsTemplateRepository _smsTemplateRepository;

    /// <summary>
    /// Initializes the use case manager with SMS template storage.
    /// </summary>
    /// <param name="smsTemplateRepository">The SMS template repository.</param>
    public SmsTemplateUseCaseManager(ISmsTemplateRepository smsTemplateRepository)
    {
        _smsTemplateRepository = smsTemplateRepository;
    }

    /// <inheritdoc />
    public async Task<SmsTemplateInfoOutput> CreateAsync(SmsTemplateCreationInput input, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(input.Text);
        if (!input.Alias.IsValidAndNotEmpty)
        {
            throw new ArgumentException("A valid template alias is required.", nameof(input.Alias));
        }

        var template = new SmsTemplate
        {
            Id = Guid.CreateVersion7(),
            Alias = input.Alias,
            Text = input.Text,
        };

        var added = await _smsTemplateRepository.TryAddAsync(template, cancellationToken);
        if (!added)
        {
            throw new SmsTemplateAliasAlreadyExistsException();
        }

        return ToOutput(template);
    }

    /// <inheritdoc />
    public async Task<SmsTemplateInfoOutput> GetByAliasAsync(SmsTemplateAlias alias, CancellationToken cancellationToken)
    {
        var template = await _smsTemplateRepository.GetByAliasAsync(alias, cancellationToken);
        return ToOutput(template);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SmsTemplateInfoOutput>> GetAllAsync(CancellationToken cancellationToken)
    {
        var templateList = await _smsTemplateRepository.GetAllAsync(cancellationToken);
        return templateList.Select(ToOutput).ToList();
    }

    /// <inheritdoc />
    public Task<bool> UpdateAsync(SmsTemplateAlias alias, string text, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        return _smsTemplateRepository.UpdateAsync(alias, text, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(SmsTemplateAlias alias, CancellationToken cancellationToken)
    {
        return _smsTemplateRepository.DeleteAsync(alias, cancellationToken);
    }

    /// <summary>
    /// Maps a template to the application result.
    /// </summary>
    private static SmsTemplateInfoOutput ToOutput(SmsTemplate template)
    {
        return new SmsTemplateInfoOutput(template.Id, template.Alias, template.Text);
    }
}
