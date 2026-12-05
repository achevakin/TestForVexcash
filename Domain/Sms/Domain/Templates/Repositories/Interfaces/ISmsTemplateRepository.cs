using Domain.Sms.Domain.Templates.Models;
using Domain.Sms.Domain.Templates.ValueObjects;

namespace Domain.Sms.Domain.Templates.Repositories.Interfaces;

internal interface ISmsTemplateRepository
{
    /// <summary>
    /// Getting template by its alias
    /// </summary>
    Task<SmsTemplate> GetTemplateByAliasAsync(SmsTemplateAlias alias);
}
