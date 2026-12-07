using Domain.DynamicSettings.Application.UseCases.Interfaces;
using Domain.DynamicSettings.Domain.Models;
using Domain.Sms.Domain.SmsSending.ValueObjects;
using Domain.Sms.Infrastracture.Services.SmsSenders.MessageBird;
using Domain.Sms.Infrastracture.Services.SmsSenders.MessageBird.Models;
using System.Net;
using System.Text;
using System.Text.Json;
using TestSupport;
using DynamicSettingsSnapshot = Domain.DynamicSettings.Domain.Models.DynamicSettings;

namespace Domain.Tests.Sms.MessageBird;

public sealed class MessageBirdIntegrationServiceTests
{
    private const string TestKey = "example-test-key";
    private const string Phone = "4915112345678";

    [Fact]
    public async Task CreateMessage_SerializesRequestAndPreservesTypedAndRawResponse()
    {
        using var handler = new RecordingHttpHandler(_ => Response(HttpStatusCode.Created, """
            {"id":"provider-1","recipients":{"items":[{"recipient":4915112345678,"status":"sent"}]},"extra":{"keep":true}}
            """));
        var factory = new StubHttpClientFactory(handler);
        var integration = new MessageBirdIntegrationService(factory, new StubSettings(ConfiguredSettings()));
        var request = DefaultRequest() with
        {
            DataCoding = "auto",
            Reference = "credit-reminder",
            TypeDetailDict = new Dictionary<string, string> { ["mode"] = "test" },
        };

        var result = await integration.CreateMessageAsync(request);

        Assert.Equal(MessageBirdIntegrationService.HttpClientName, Assert.Single(factory.ClientNameList));
        var outbound = Assert.Single(handler.RequestList);
        Assert.Equal(HttpMethod.Post, outbound.Method);
        Assert.Equal(new Uri("https://rest.messagebird.com/messages"), outbound.Uri);
        Assert.Equal($"AccessKey {TestKey}", outbound.Authorization);
        Assert.Equal("application/json", outbound.Accept);
        Assert.Equal("application/json", outbound.ContentType);
        using var json = JsonDocument.Parse(Assert.IsType<string>(outbound.Body));
        var payload = json.RootElement;
        Assert.Equal("TestSender", payload.GetProperty("originator").GetString());
        Assert.Equal(request.Body, payload.GetProperty("body").GetString());
        Assert.Equal(Phone, Assert.Single(payload.GetProperty("recipients").EnumerateArray()).GetString());
        Assert.Equal("credit-reminder", payload.GetProperty("reference").GetString());
        Assert.Equal("auto", payload.GetProperty("datacoding").GetString());
        Assert.Equal("test", payload.GetProperty("typeDetails").GetProperty("mode").GetString());
        Assert.False(payload.TryGetProperty("groupIds", out _));
        Assert.False(payload.TryGetProperty("accessKey", out _));

        Assert.Equal(HttpStatusCode.Created, result.StatusCode);
        Assert.Equal(0, result.RetryCount);
        var vendorData = Assert.IsType<MessageBirdSmsResponseData>(result.VendorData);
        var recipients = Assert.IsType<MessageBirdSmsRecipients>(vendorData.Recipients);
        Assert.Equal("provider-1", vendorData.Id);
        Assert.Equal(4915112345678L, Assert.Single(Assert.IsAssignableFrom<IReadOnlyList<MessageBirdSmsRecipient>>(recipients.ItemList)).Recipient);
        Assert.True(result.ProviderDataJson["extra"]?["keep"]?.GetValue<bool>());
    }

    [Fact]
    public async Task CreateMessage_AllowsGroupsAndExplicitOriginatorWithoutDefaultOriginator()
    {
        using var handler = new RecordingHttpHandler(_ => Response(HttpStatusCode.Created));
        var integration = new MessageBirdIntegrationService(new StubHttpClientFactory(handler),
            new StubSettings(ConfiguredSettings() with { Originator = new MessageBirdOriginator("") }));
        var request = new MessageBirdSmsRequest
        {
            Body = "Hello.",
            GroupIdList = ["test-group"],
            RecipientList = [],
            Originator = new MessageBirdOriginator("SMS123"),
        };

        await integration.CreateMessageAsync(request);

        using var json = JsonDocument.Parse(Assert.IsType<string>(Assert.Single(handler.RequestList).Body));
        Assert.Equal("SMS123", json.RootElement.GetProperty("originator").GetString());
        Assert.Equal("test-group", Assert.Single(json.RootElement.GetProperty("groupIds").EnumerateArray()).GetString());
        Assert.False(json.RootElement.TryGetProperty("recipients", out _));
    }

    [Theory]
    [InlineData("", "TestSender")]
    [InlineData(TestKey, "")]
    public async Task CreateMessage_RequiresAccessKeyAndEffectiveOriginator(string accessKey, string originator)
    {
        using var handler = new RecordingHttpHandler(_ => Response(HttpStatusCode.Created));
        var factory = new StubHttpClientFactory(handler);
        var integration = new MessageBirdIntegrationService(factory, new StubSettings(ConfiguredSettings() with
        {
            AccessKey = accessKey,
            Originator = new MessageBirdOriginator(originator),
        }));

        await Assert.ThrowsAsync<MessageBirdNotConfiguredException>(() => integration.CreateMessageAsync(DefaultRequest()));

        Assert.Empty(factory.ClientNameList);
        Assert.Empty(handler.RequestList);
    }

    [Theory]
    [InlineData(" ", null, new[] { Phone }, null, "Body")]
    [InlineData("Hello", "  ", new[] { Phone }, null, "Originator")]
    [InlineData("Hello", "invalid!", new[] { Phone }, null, "Originator")]
    [InlineData("Hello", null, null, null, "request")]
    [InlineData("Hello", null, new[] { "+4915112345678" }, null, "RecipientList")]
    [InlineData("Hello", null, new[] { Phone, "4915112345679" }, null, "RecipientList")]
    [InlineData("Hello", null, null, new[] { " " }, "GroupIdList")]
    public async Task CreateMessage_ValidatesInputBeforeAcquiringHttpClient(
        string body, string? originator, string[]? recipients, string[]? groups, string? expectedParameter)
    {
        using var handler = new RecordingHttpHandler(_ => Response(HttpStatusCode.Created));
        var factory = new StubHttpClientFactory(handler);
        var integration = new MessageBirdIntegrationService(factory, new StubSettings(ConfiguredSettings() with { MaxRecipientCount = 1 }));
        var request = new MessageBirdSmsRequest
        {
            Body = body,
            Originator = originator is null ? null : new MessageBirdOriginator(originator),
            RecipientList = recipients,
            GroupIdList = groups,
        };

        var error = await Assert.ThrowsAsync<ArgumentException>(() => integration.CreateMessageAsync(request));

        Assert.Equal(expectedParameter, error.ParamName);
        Assert.Empty(factory.ClientNameList);
    }

    [Fact]
    public async Task CreateMessage_ReturnsTypedProviderErrorsAndRawJson()
    {
        using var handler = new RecordingHttpHandler(_ => Response(HttpStatusCode.UnprocessableEntity, """
            {"errors":[{"code":9,"description":"Invalid value","parameter":"recipients"}],"trace":"example"}
            """));
        var integration = new MessageBirdIntegrationService(new StubHttpClientFactory(handler), new StubSettings(ConfiguredSettings()));

        var result = await integration.CreateMessageAsync(DefaultRequest());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, result.StatusCode);
        Assert.False(result.IsSuccessStatusCode);
        var vendorData = Assert.IsType<MessageBirdSmsResponseData>(result.VendorData);
        var error = Assert.Single(Assert.IsAssignableFrom<IReadOnlyList<MessageBirdSmsError>>(vendorData.ErrorList));
        Assert.Equal(new MessageBirdSmsError(9, "Invalid value", "recipients"), error);
        Assert.Equal("example", result.ProviderDataJson["trace"]?.GetValue<string>());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("{")]
    [InlineData("[]")]
    [InlineData("null")]
    public async Task CreateMessage_PreservesHttpOutcomeForUnreadableOrNonObjectBodies(string body)
    {
        using var handler = new RecordingHttpHandler(_ => Response(HttpStatusCode.BadGateway, body));
        var integration = new MessageBirdIntegrationService(new StubHttpClientFactory(handler), new StubSettings(ConfiguredSettings()));

        var result = await integration.CreateMessageAsync(DefaultRequest());

        Assert.Equal(HttpStatusCode.BadGateway, result.StatusCode);
        Assert.Null(result.VendorData);
        Assert.Empty(result.ProviderDataJson);
        Assert.Equal(0, result.RetryCount);
        Assert.Single(handler.RequestList);
    }

    [Fact]
    public async Task CreateMessage_PreservesRawObjectWhenTypedDeserializationFails()
    {
        using var handler = new RecordingHttpHandler(_ => Response(HttpStatusCode.Created, """{"id":{},"trace":"example"}"""));
        var integration = new MessageBirdIntegrationService(new StubHttpClientFactory(handler), new StubSettings(ConfiguredSettings()));

        var result = await integration.CreateMessageAsync(DefaultRequest());

        Assert.Equal(HttpStatusCode.Created, result.StatusCode);
        Assert.Null(result.VendorData);
        Assert.Equal("example", result.ProviderDataJson["trace"]?.GetValue<string>());
    }

    [Theory]
    [InlineData(true, 3, new[] { 429, 201 }, 1)]
    [InlineData(true, 3, new[] { 429, 429, 201 }, 2)]
    [InlineData(true, 2, new[] { 429, 429, 429 }, 2)]
    [InlineData(true, 3, new[] { 429, 500 }, 1)]
    [InlineData(false, 3, new[] { 429 }, 0)]
    [InlineData(true, 0, new[] { 429 }, 0)]
    [InlineData(true, 3, new[] { 400 }, 0)]
    [InlineData(true, 3, new[] { 500 }, 0)]
    public async Task CreateMessage_RetriesOnly429WithinConfiguredLimitAndDisposesAllResponses(
        bool shouldRetry, int maxRetries, int[] statuses, int expectedRetries)
    {
        var disposedAttemptList = new List<int>();
        using var handler = new RecordingHttpHandler(attempt => new HttpResponseMessage((HttpStatusCode)statuses[attempt])
        {
            Content = new TrackingContent($$"""{"id":"response-{{attempt}}"}""", () => disposedAttemptList.Add(attempt)),
        });
        var factory = new StubHttpClientFactory(handler);
        var integration = new MessageBirdIntegrationService(factory, new StubSettings(ConfiguredSettings() with
        {
            RetryOnTooManyRequests = shouldRetry,
            MaxRetryCount = maxRetries,
        }));

        var result = await integration.CreateMessageAsync(DefaultRequest());

        Assert.Equal(expectedRetries, result.RetryCount);
        Assert.Equal((HttpStatusCode)statuses[expectedRetries], result.StatusCode);
        Assert.Equal($"response-{expectedRetries}", result.VendorData?.Id);
        Assert.Equal(expectedRetries + 1, handler.RequestList.Count);
        Assert.All(handler.RequestList, sent => Assert.Equal(handler.RequestList[0], sent));
        Assert.Equal(Enumerable.Range(0, expectedRetries + 1), disposedAttemptList);
        Assert.Single(factory.ClientNameList);
    }

    [Fact]
    public async Task CreateMessage_WhenCanceledBeforeBackoff_DoesNotIssueNextAttempt()
    {
        using var cancellation = new CancellationTokenSource();
        using var handler = new RecordingHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.TooManyRequests)
        {
            Content = new TrackingContent("{}", cancellation.Cancel),
        });
        var integration = new MessageBirdIntegrationService(new StubHttpClientFactory(handler), new StubSettings(ConfiguredSettings() with
        {
            InitialRetryDelayMilliseconds = 250,
        }));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => integration.CreateMessageAsync(DefaultRequest(), cancellation.Token));

        Assert.Single(handler.RequestList);
    }

    private static MessageBirdSmsRequest DefaultRequest() => new() { Body = "Hello, Zoë.", RecipientList = [Phone] };

    private static MessageBirdSettings ConfiguredSettings() => new()
    {
        AccessKey = TestKey,
        Originator = new MessageBirdOriginator("TestSender"),
        InitialRetryDelayMilliseconds = 0,
        MaxRetryJitterMilliseconds = 0,
    };

    private static HttpResponseMessage Response(HttpStatusCode status, string body = "{}") => new(status)
    {
        Content = new StringContent(body, Encoding.UTF8, "application/json"),
    };

    private sealed class StubHttpClientFactory(HttpMessageHandler handler) : IHttpClientFactory
    {
        public List<string> ClientNameList { get; } = [];

        public HttpClient CreateClient(string name)
        {
            ClientNameList.Add(name);
            return new HttpClient(handler, disposeHandler: false);
        }
    }

    private sealed class StubSettings(MessageBirdSettings settings) : IDynamicSettingsReader
    {
        public ValueTask<DynamicSettingsSnapshot> GetAsync(CancellationToken cancellationToken) =>
            ValueTask.FromResult(new DynamicSettingsSnapshot { MessageBird = settings });
    }

    private sealed class TrackingContent(string body, Action onDisposed) : StringContent(body, Encoding.UTF8, "application/json")
    {
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
            {
                onDisposed();
            }
        }
    }
}
