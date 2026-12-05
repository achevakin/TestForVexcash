using Domain.Sms.Domain.SmsSending.Models;
using Domain.Sms.Domain.Templates.Models;

namespace Domain.Sms.Domain.SmsSending.Managers.Interfaces;

internal interface ISmsSendingManager
{
    // TODO: в реализации нужно создать сущность в БД, вызвать метод отрпавки у провайдера, сохранить даннаые ответа в БД
    Task<SmsModel> SendSmsByTemplateAsync(SmsTemplate template, IDictionary<string, string> placeholderValuesDict);
}
