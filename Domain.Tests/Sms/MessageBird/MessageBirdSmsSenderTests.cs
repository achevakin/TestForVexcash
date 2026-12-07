using Domain.DynamicSettings.Application.Exceptions;
using Domain.SharedKernel.ValueObjects;
using Domain.Sms.Domain.SmsSending.Models;
using Domain.Sms.Domain.SmsSending.ValueObjects;
using Domain.Sms.Infrastracture.Services.SmsSenders.MessageBird;
using Domain.Sms.Infrastracture.Services.SmsSenders.MessageBird.Interfaces;
using Domain.Sms.Infrastracture.Services.SmsSenders.MessageBird.Models;
using System.Net;
using System.Text.Json.Nodes;

namespace Domain.Tests.Sms.MessageBird;

public sealed class MessageBirdSmsSenderTests
{
    [Fact]
    public async Task Send_PassesMessageDetailsAndReturnsProviderAcceptance()
    {
        var raw = new JsonObject { ["id"] = "provider-1" };
        var response = new MessageBirdSmsResponse(HttpStatusCode.Created, new MessageBirdSmsResponseData { Id = "provider-1" }, 0, raw);
        var integration = new StubIntegrationService(_ => Task.FromResult(response));
        var sender = new MessageBirdSmsSender(integration);
        var sms = CreateSms();

        var result = await sender.SendAsync(sms);

        var request = Assert.IsType<MessageBirdSmsRequest>(integration.Request);
        Assert.Equal(sms.Text, request.Body);
        Assert.Equal(sms.Recipient.Phone.Value, Assert.Single(Assert.IsAssignableFrom<IReadOnlyList<string>>(request.RecipientList)));
        Assert.Equal(sms.Id.ToString(), request.Reference);
        Assert.Equal("auto", request.DataCoding);
        Assert.Null(request.Originator);
        Assert.True(result.IsProviderAccepted);
        Assert.Equal("provider-1", result.ProviderSmsId);
        Assert.Null(result.ProviderErrorCode);
        Assert.Null(result.ProviderErrorDescription);
        Assert.Same(raw, result.ProviderDataJson);
    }

    [Theory]
    [InlineData(HttpStatusCode.Created, true, "9")]
    [InlineData(HttpStatusCode.BadRequest, true, "9")]
    [InlineData(HttpStatusCode.ServiceUnavailable, false, "503")]
    public async Task Send_WithProviderError_UsesFirstErrorOrHttpStatus(HttpStatusCode status, bool hasErrors, string expectedCode)
    {
        var raw = new JsonObject { ["trace"] = "example" };
        var data = hasErrors ? new MessageBirdSmsResponseData
        {
            Id = "provider-1",
            ErrorList = [new(9, "Invalid value", "recipients"), new(10, "Second error", null)],
        } : null;
        var response = new MessageBirdSmsResponse(status, data, 0, raw);
        var sender = new MessageBirdSmsSender(new StubIntegrationService(_ => Task.FromResult(response)));

        var result = await sender.SendAsync(CreateSms());

        Assert.False(result.IsProviderAccepted);
        Assert.Equal(expectedCode, result.ProviderErrorCode);
        Assert.Equal(hasErrors ? "Invalid value" : null, result.ProviderErrorDescription);
        Assert.Equal(data?.Id, result.ProviderSmsId);
        Assert.Same(raw, result.ProviderDataJson);
    }

    [Theory]
    [InlineData(typeof(MessageBirdNotConfiguredException), "messagebird_not_configured")]
    [InlineData(typeof(DynamicSettingsBusyException), "messagebird_settings_busy")]
    [InlineData(typeof(ArgumentException), "messagebird_invalid_request")]
    [InlineData(typeof(HttpRequestException), "messagebird_transport_error")]
    [InlineData(typeof(IOException), "messagebird_transport_error")]
    [InlineData(typeof(OperationCanceledException), "messagebird_transport_error")]
    public async Task Send_MapsExpectedExceptionsToProviderFailure(Type exceptionType, string expectedCode)
    {
        var exception = Assert.IsAssignableFrom<Exception>(Activator.CreateInstance(exceptionType));
        var sender = new MessageBirdSmsSender(new StubIntegrationService(_ => Task.FromException<MessageBirdSmsResponse>(exception)));

        var result = await sender.SendAsync(CreateSms());

        Assert.False(result.IsProviderAccepted);
        Assert.Equal(expectedCode, result.ProviderErrorCode);
        Assert.False(string.IsNullOrWhiteSpace(result.ProviderErrorDescription));
        Assert.Null(result.ProviderSmsId);
        Assert.Null(result.ProviderDataJson);
    }

    private static SmsModel CreateSms() => SmsModel.Create(
        new SmsRecipient { Id = Guid.NewGuid(), Phone = new PhoneNumber("4915112345678") },
        Guid.NewGuid(), "Hello.", "MessageBird");

    private sealed class StubIntegrationService(Func<MessageBirdSmsRequest, Task<MessageBirdSmsResponse>> respond) : IMessageBirdIntegrationService
    {
        public MessageBirdSmsRequest? Request { get; private set; }

        public Task<MessageBirdSmsResponse> CreateMessageAsync(MessageBirdSmsRequest request, CancellationToken cancellationToken = default)
        {
            Request = request;
            return respond(request);
        }
    }
}
