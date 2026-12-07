using Domain.SharedKernel.ValueObjects;
using Domain.Sms.Domain.SmsSending.Enums;
using Domain.Sms.Domain.SmsSending.Exceptions;
using Domain.Sms.Domain.SmsSending.Models;
using Domain.Sms.Domain.SmsSending.Rules;
using Domain.Sms.Domain.SmsSending.ValueObjects;
using System.Text.Json.Nodes;

namespace Domain.Tests.Sms.Sending;

public sealed class SmsModelTests
{
    [Fact]
    public void Create_StartsInSendingWithNoProviderResult()
    {
        var sms = CreateSms();

        Assert.NotEqual(Guid.Empty, sms.Id);
        Assert.Equal(SmsStatus.Sending, sms.Status);
        Assert.Equal(DateTimeKind.Utc, sms.StatusChangedDateUtc.Kind);
        Assert.Null(sms.ProviderSmsId);
        Assert.Null(sms.ProviderErrorCode);
        Assert.Null(sms.ProviderErrorMessage);
        Assert.Null(sms.ProviderDataJson);
    }

    [Fact]
    public void Complete_RecordsProviderDetailsAndPreservesMessageIdentity()
    {
        var original = CreateSms();
        var response = new JsonObject { ["reference"] = "provider-id" };

        var sent = original.ChangeToSended("provider-id", response);
        var failed = original.ChangeToSendingError("rejected", "Invalid recipient", "provider-id", response);

        Assert.Equal(SmsStatus.Sending, original.Status);
        Assert.Null(original.ProviderDataJson);
        Assert.Equal(SmsStatus.Sended, sent.Status);
        Assert.Null(sent.ProviderErrorCode);
        Assert.Null(sent.ProviderErrorMessage);
        Assert.Equal(SmsStatus.SendingError, failed.Status);
        Assert.Equal("rejected", failed.ProviderErrorCode);
        Assert.Equal("Invalid recipient", failed.ProviderErrorMessage);
        Assert.All(new[] { sent, failed }, completed =>
        {
            Assert.Equal(original.Id, completed.Id);
            Assert.Equal(original.Recipient, completed.Recipient);
            Assert.Equal(original.Text, completed.Text);
            Assert.Equal(original.TemplateId, completed.TemplateId);
            Assert.Equal("provider-id", completed.ProviderSmsId);
            Assert.Equal("provider-id", completed.ProviderDataJson?["reference"]?.GetValue<string>());
        });
    }

    [Theory]
    [InlineData(SmsStatus.Unknown)]
    [InlineData(SmsStatus.Sended)]
    [InlineData(SmsStatus.SendingError)]
    public void Complete_RejectsTransitionsOutsideSending(SmsStatus status)
    {
        var sms = CreateSms() with { Status = status };

        var acceptance = Assert.Throws<InvalidSmsStatusTransitionException>(() => sms.ChangeToSended("provider-id", null));
        var rejection = Assert.Throws<InvalidSmsStatusTransitionException>(() => sms.ChangeToSendingError("code", "error", null, null));

        Assert.Equal(status, acceptance.CurrentStatus);
        Assert.Equal(SmsStatus.Sended, acceptance.RequestedStatus);
        Assert.Equal(status, rejection.CurrentStatus);
        Assert.Equal(SmsStatus.SendingError, rejection.RequestedStatus);
    }

    [Theory]
    [InlineData(SmsStatus.Unknown, false)]
    [InlineData(SmsStatus.Sending, false)]
    [InlineData(SmsStatus.SendingError, false)]
    [InlineData(SmsStatus.Sended, true)]
    public void IsSended_RecognizesProviderAcceptance(SmsStatus status, bool accepted)
    {
        Assert.Equal(accepted, new SmsRules().IsSended(CreateSms() with { Status = status }));
    }

    private static SmsModel CreateSms() => SmsModel.Create(
        new SmsRecipient { Id = Guid.NewGuid(), Phone = new PhoneNumber("4915112345678") },
        Guid.NewGuid(), "Hello.", "TestProvider");
}
