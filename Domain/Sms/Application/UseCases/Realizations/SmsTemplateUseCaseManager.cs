using Domain.Sms.Application.Exceptions;
using Domain.Sms.Application.Models.Input;
using Domain.Sms.Application.Models.Output;
using Domain.Sms.Application.UseCases.Interfaces;
using Domain.Sms.Domain.Templates.Managers.Interfaces;
using Domain.Sms.Domain.Templates.Models;
using Domain.Sms.Domain.Templates.Repositories.Interfaces;
using Domain.Sms.Domain.Templates.ValueObjects;

namespace Domain.Sms.Application.UseCases.Realizations;

/// <inheritdoc cref="ISmsTemplateUseCaseManager"/>
internal sealed class SmsTemplateUseCaseManager : ISmsTemplateUseCaseManager
{
    private readonly ISmsTemplateRepository _smsTemplateRepository;

    /// <summary>
    /// Creates templates and validates changes to their text.
    /// </summary>
    private readonly ISmsTemplateManager _smsTemplateManager;

    /// <summary>
    /// Initializes the use case manager with SMS template storage and domain operations.
    /// </summary>
    /// <param name="smsTemplateRepository">The SMS template repository.</param>
    /// <param name="smsTemplateManager">The SMS template domain operations.</param>
    public SmsTemplateUseCaseManager(ISmsTemplateRepository smsTemplateRepository, ISmsTemplateManager smsTemplateManager)
    {
        _smsTemplateRepository = smsTemplateRepository;
        _smsTemplateManager = smsTemplateManager;
    }

    /// <inheritdoc />
    public async Task<SmsTemplateInfoOutput> CreateAsync(SmsTemplateCreationInput input, CancellationToken cancellationToken)
    {
        var template = _smsTemplateManager.CreateTemplate(input.Alias, input.Text);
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
    public Task UpdateAsync(SmsTemplateAlias alias, string text, CancellationToken cancellationToken)
    {
        return _smsTemplateManager.UpdateTextAsync(alias, text, cancellationToken);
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
