using Api.Sms.Models;
using Api.Sms.UseCases.Interfaces;
using Domain.Sms.Application.Models.Input;
using Domain.Sms.Application.Models.Output;
using Domain.Sms.Application.UseCases.Interfaces;
using Domain.Sms.Domain.Templates.ValueObjects;

namespace Api.Sms.UseCases;

/// <summary>
/// Maps SMS template HTTP contracts to the SMS application use cases.
/// </summary>
public sealed class SmsTemplateApiUseCaseManager : ISmsTemplateApiUseCaseManager
{
    private readonly ISmsTemplateUseCaseManager _smsTemplateUseCaseManager;

    /// <summary>
    /// Initializes the API use case manager with the SMS template use cases.
    /// </summary>
    /// <param name="smsTemplateUseCaseManager">The SMS template application use cases.</param>
    public SmsTemplateApiUseCaseManager(ISmsTemplateUseCaseManager smsTemplateUseCaseManager)
    {
        _smsTemplateUseCaseManager = smsTemplateUseCaseManager;
    }

    /// <inheritdoc />
    public async Task<SmsTemplateResponse> CreateAsync(CreateSmsTemplateRequest request, CancellationToken cancellationToken)
    {
        var input = new SmsTemplateCreationInput(request.Alias, request.Text);
        var template = await _smsTemplateUseCaseManager.CreateAsync(input, cancellationToken);
        return ToResponse(template);
    }

    /// <inheritdoc />
    public async Task<SmsTemplateResponse> GetByAliasAsync(SmsTemplateAlias alias, CancellationToken cancellationToken)
    {
        var template = await _smsTemplateUseCaseManager.GetByAliasAsync(alias, cancellationToken);
        return ToResponse(template);
    }

    /// <inheritdoc />
    public async Task<SmsTemplateListResponse> GetAllAsync(CancellationToken cancellationToken)
    {
        var templateList = await _smsTemplateUseCaseManager.GetAllAsync(cancellationToken);
        return new SmsTemplateListResponse
        {
            SmsTemplateList = templateList.Select(ToResponse).ToList(),
        };
    }

    /// <inheritdoc />
    public Task<bool> UpdateAsync(
        SmsTemplateAlias alias,
        UpdateSmsTemplateRequest request,
        CancellationToken cancellationToken)
    {
        return _smsTemplateUseCaseManager.UpdateAsync(alias, request.Text, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(SmsTemplateAlias alias, CancellationToken cancellationToken)
    {
        return _smsTemplateUseCaseManager.DeleteAsync(alias, cancellationToken);
    }

    /// <summary>
    /// Maps an application result to the HTTP response model.
    /// </summary>
    private static SmsTemplateResponse ToResponse(SmsTemplateInfoOutput template)
    {
        return new SmsTemplateResponse
        {
            Id = template.Id,
            Alias = template.Alias,
            Text = template.Text,
        };
    }
}
