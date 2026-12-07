using Api.Sms.Models;
using Api.Tests.Infrastructure;
using Domain.Sms.Domain.SmsSending.Enums;
using Domain.Sms.Domain.SmsSending.Services;
using Domain.Sms.Infrastracture.Services.SmsSenders.MessageBird;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using TestSupport;

namespace Api.Tests.Sms;

public sealed class SmsApiTests
{
    private const string CreditNumber = "CR-123";
    private const string TemplateAlias = "reminder";
    private const string Phone = "4915112345678";
    private const string SendPath = "/api/sms/send";
    private const string HistoryPath = "/api/sms/by-credit-number";

    [Theory]
    [InlineData(true, SmsStatus.Sended)]
    [InlineData(false, SmsStatus.SendingError)]
    public async Task Send_RecordsProviderOutcomeInHistory(bool accepted, SmsStatus expectedStatus)
    {
        await using var host = new ApiTestHost(acceptsSms: accepted);
        using var client = host.CreateClient();
        await CreateCustomerAsync(client);

        using var templateResponse = await client.PostAsJsonAsync("/api/sms-templates", new
        {
            alias = TemplateAlias,
            text = "Hello, {customerName}! Credit {creditNumber}: {creditAmount} due {creditDueDate}.",
        });
        Assert.Equal(HttpStatusCode.Created, templateResponse.StatusCode);
        var template = await templateResponse.Content.ReadFromJsonAsync<JsonElement>();

        using var sendResponse = await client.PostAsJsonAsync(SendPath, new { creditNumber = CreditNumber, templateAlias = TemplateAlias });
        Assert.Equal(HttpStatusCode.OK, sendResponse.StatusCode);
        var sent = Assert.IsType<SendSmsResponse>(await sendResponse.Content.ReadFromJsonAsync<SendSmsResponse>());
        Assert.Equal(accepted, sent.IsSent);

        using var historyResponse = await client.GetAsync($"{HistoryPath}?creditNumber={CreditNumber}");
        Assert.Equal(HttpStatusCode.OK, historyResponse.StatusCode);
        var history = await historyResponse.Content.ReadFromJsonAsync<JsonElement>();
        var message = Assert.Single(history.EnumerateArray());
        Assert.Equal(sent.Id, message.GetProperty("id").GetGuid());
        Assert.Equal(template.GetProperty("id").GetGuid(), message.GetProperty("templateId").GetGuid());
        Assert.Equal((int)expectedStatus, message.GetProperty("status").GetInt32());
        Assert.Equal(Phone, message.GetProperty("phone").GetString());
        Assert.Equal("Hello, Anna! Credit CR-123: 123.45 due 15.01.2027.", message.GetProperty("text").GetString());
        Assert.Equal(sent.Id, Assert.Single(host.SmsSender.AttemptList).Id);
    }

    [Theory]
    [InlineData("", TemplateAlias)]
    [InlineData(CreditNumber, "")]
    public async Task Send_RejectsEmptyCreditNumberOrTemplateAlias(string creditNumber, string templateAlias)
    {
        await using var host = new ApiTestHost();
        using var client = host.CreateClient();

        using var response = await client.PostAsJsonAsync(SendPath, new { creditNumber, templateAlias });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(host.SmsSender.AttemptList);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Send_ReturnsNotFoundWhenRequiredDataIsMissing(bool customerExists)
    {
        await using var host = new ApiTestHost();
        using var client = host.CreateClient();
        if (customerExists)
        {
            await CreateCustomerAsync(client);
        }
        else
        {
            using var template = await client.PostAsJsonAsync("/api/sms-templates", new { alias = TemplateAlias, text = "Hello." });
            Assert.Equal(HttpStatusCode.Created, template.StatusCode);
        }

        using var response = await client.PostAsJsonAsync(SendPath, new { creditNumber = CreditNumber, templateAlias = TemplateAlias });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Empty(host.SmsSender.AttemptList);
    }

    [Fact]
    public async Task History_ReturnsEmptyListForKnownCustomerAndNotFoundForUnknownCredit()
    {
        await using var host = new ApiTestHost();
        using var client = host.CreateClient();
        await CreateCustomerAsync(client);

        var knownHistory = await client.GetFromJsonAsync<JsonElement>($"{HistoryPath}?creditNumber={CreditNumber}");
        using var unknownHistory = await client.GetAsync($"{HistoryPath}?creditNumber=unknown");

        Assert.Empty(knownHistory.EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, unknownHistory.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("?creditNumber=")]
    public async Task History_RejectsMissingOrEmptyCreditNumber(string query)
    {
        await using var host = new ApiTestHost();
        using var client = host.CreateClient();

        using var response = await client.GetAsync($"{HistoryPath}{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Send_WithMessageBirdHttpHandler_UsesTheLatestPatchedSettings()
    {
        using var handler = new RecordingHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.Created)
        {
            Content = new StringContent("""{"id":"provider-test-id"}"""),
        });
        await using var host = new ApiTestHost(configure: services =>
        {
            services.RemoveAll<ISmsSender>();
            services.AddScoped<ISmsSender, MessageBirdSmsSender>();
            services.AddHttpClient(MessageBirdIntegrationService.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        });
        using var client = host.CreateClient();
        await CreateCustomerAsync(client);
        using var template = await client.PostAsJsonAsync("/api/sms-templates", new { alias = TemplateAlias, text = "Hello {customerName}." });
        Assert.Equal(HttpStatusCode.Created, template.StatusCode);

        await PatchSettingsAndSendAsync("first-test-key", "SenderOne");
        await PatchSettingsAndSendAsync("second-test-key", "SenderTwo");

        Assert.Collection(handler.RequestList,
            first => AssertMessage(first, "first-test-key", "SenderOne"),
            second => AssertMessage(second, "second-test-key", "SenderTwo"));

        async Task PatchSettingsAndSendAsync(string accessKey, string originator)
        {
            using var body = JsonContent.Create(new { messageBird = new { accessKey, originator } },
                new MediaTypeHeaderValue("application/merge-patch+json"));
            using var update = await client.PatchAsync("/api/dynamic-settings", body);
            Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);

            using var send = await client.PostAsJsonAsync(SendPath, new { creditNumber = CreditNumber, templateAlias = TemplateAlias });
            Assert.Equal(HttpStatusCode.OK, send.StatusCode);
            var result = Assert.IsType<SendSmsResponse>(await send.Content.ReadFromJsonAsync<SendSmsResponse>());
            Assert.True(result.IsSent);
        }

        static void AssertMessage(RecordedHttpRequest request, string accessKey, string originator)
        {
            using var json = JsonDocument.Parse(Assert.IsType<string>(request.Body));
            Assert.Equal($"AccessKey {accessKey}", request.Authorization);
            Assert.Equal(originator, json.RootElement.GetProperty("originator").GetString());
            Assert.Equal("Hello Anna.", json.RootElement.GetProperty("body").GetString());
        }
    }

    private static async Task CreateCustomerAsync(HttpClient client)
    {
        using var response = await client.PostAsJsonAsync("/api/customers", new
        {
            name = "Anna",
            phone = Phone,
            creditNumber = CreditNumber,
            amount = 123.45m,
            dueDate = new DateOnly(2027, 1, 15),
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}
