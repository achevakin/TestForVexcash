using Api.Sms.Models;
using Api.Tests.Infrastructure;
using Domain.Sms.Domain.SmsSending.Enums;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Api.Tests.Sms;

public sealed class SmsApiTests
{
    [Theory]
    [InlineData(true, SmsStatus.Sended)]
    [InlineData(false, SmsStatus.SendingError)]
    public async Task Send_RecordsProviderOutcomeInHistory(bool accepted, SmsStatus expectedStatus)
    {
        await using var host = new ApiTestHost(acceptsSms: accepted);
        using var client = host.CreateClient();
        const string creditNumber = "CR-123";
        const string templateAlias = "reminder";
        const string phone = "4915112345678";

        using var customerResponse = await client.PostAsJsonAsync("/api/customers", new
        {
            name = "Anna",
            phone,
            creditNumber,
            amount = 123.45m,
            dueDate = new DateOnly(2027, 1, 15),
        });
        Assert.Equal(HttpStatusCode.Created, customerResponse.StatusCode);

        using var templateResponse = await client.PostAsJsonAsync("/api/sms-templates", new
        {
            alias = templateAlias,
            text = "Hello, {customerName}! Credit {creditNumber}: {creditAmount} due {creditDueDate}.",
        });
        Assert.Equal(HttpStatusCode.Created, templateResponse.StatusCode);
        var template = await templateResponse.Content.ReadFromJsonAsync<JsonElement>();

        using var sendResponse = await client.PostAsJsonAsync("/api/sms/send", new { creditNumber, templateAlias });
        Assert.Equal(HttpStatusCode.OK, sendResponse.StatusCode);
        var sent = Assert.IsType<SendSmsResponse>(await sendResponse.Content.ReadFromJsonAsync<SendSmsResponse>());
        Assert.Equal(accepted, sent.IsSent);

        using var historyResponse = await client.GetAsync($"/api/sms/by-credit-number?creditNumber={creditNumber}");
        Assert.Equal(HttpStatusCode.OK, historyResponse.StatusCode);
        var history = await historyResponse.Content.ReadFromJsonAsync<JsonElement>();
        var message = Assert.Single(history.EnumerateArray());
        Assert.Equal(sent.Id, message.GetProperty("id").GetGuid());
        Assert.Equal(template.GetProperty("id").GetGuid(), message.GetProperty("templateId").GetGuid());
        Assert.Equal((int)expectedStatus, message.GetProperty("status").GetInt32());
        Assert.Equal(phone, message.GetProperty("phone").GetString());
        Assert.Equal("Hello, Anna! Credit CR-123: 123.45 due 15.01.2027.", message.GetProperty("text").GetString());
        Assert.Equal(sent.Id, Assert.Single(host.SmsSender.AttemptList).Id);
    }
}
