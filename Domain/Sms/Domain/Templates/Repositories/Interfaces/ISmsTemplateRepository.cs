using Domain.Sms.Domain.Templates.Models;
using Domain.Sms.Domain.Templates.ValueObjects;

namespace Domain.Sms.Domain.Templates.Repositories.Interfaces;

// TODO: нужно сделать кэширующую реализацию как адаптер над обычной
internal interface ISmsTemplateRepository
{
    /// <summary>
    /// Getting template by its alias
    /// </summary>
    Task<SmsTemplate> GetTemplateByAliasAsync(SmsTemplateAlias alias);
}
