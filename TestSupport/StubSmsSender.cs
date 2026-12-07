using Domain.Sms.Domain.SmsSending.Models;
using Domain.Sms.Domain.SmsSending.Models.Output;
using Domain.Sms.Domain.SmsSending.Services;
using System.Collections.Concurrent;
using System.Text.Json.Nodes;

namespace TestSupport;

internal sealed class StubSmsSender(bool acceptsSms = true) : ISmsSender
{
    public string Name => "TestProvider";

    public ConcurrentQueue<SmsModel> AttemptList { get; } = new();

    public Task<SmsSendingOutput> SendAsync(SmsModel sms)
    {
        AttemptList.Enqueue(sms);

        return Task.FromResult(new SmsSendingOutput
        {
            IsProviderAccepted = acceptsSms,
            ProviderSmsId = acceptsSms ? "test-message-id" : null,
            ProviderErrorCode = acceptsSms ? null : "test-rejection",
            ProviderErrorDescription = acceptsSms ? null : "The test provider rejected the message.",
            ProviderDataJson = new JsonObject { ["accepted"] = acceptsSms },
        });
    }
}
