using Domain.SharedKernel.ValueObjects;
using Domain.Sms.Domain.SmsSending.ValueObjects;
using Domain.Sms.Domain.Templates.ValueObjects;

namespace Domain.Tests.SharedKernel;

public sealed class StringValueObjectTests
{
    [Theory]
    [InlineData("", true, true)]
    [InlineData("  ", true, true)]
    [InlineData("1", false, true)]
    [InlineData("123456789012345", false, true)]
    [InlineData("1234567890123456", false, false)]
    [InlineData("0123", false, false)]
    [InlineData("+49123", false, false)]
    [InlineData("49 123", false, false)]
    [InlineData("123٤", false, false)]
    public void PhoneNumber_ValidatesInternationalDigits(string value, bool empty, bool valid)
    {
        var phone = new PhoneNumber(value);

        Assert.Equal(empty, phone.IsEmpty);
        Assert.Equal(valid, phone.IsValid);
        Assert.Equal(!empty && valid, phone.IsValidAndNotEmpty);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(64, true)]
    [InlineData(65, false)]
    public void CreditNumberAndTemplateAlias_EnforceLengthAndNonEmptyValue(int length, bool valid)
    {
        var value = new string('a', length);

        Assert.Equal(valid, new CreditNumber(value).IsValidAndNotEmpty);
        Assert.Equal(valid, new SmsTemplateAlias(value).IsValidAndNotEmpty);
        Assert.Equal(valid, SmsTemplateAlias.TryParse(value, out var alias));
        Assert.Equal(valid ? value : null, alias?.Value);
    }

    [Theory]
    [InlineData("123456789012345", true)]
    [InlineData("1234567890123456", false)]
    [InlineData("Sender12345", true)]
    [InlineData("Sender123456", false)]
    [InlineData("01A", true)]
    [InlineData("0123", false)]
    [InlineData("Sender-1", false)]
    [InlineData("Séndér", false)]
    [InlineData("", false)]
    public void MessageBirdOriginator_AcceptsPhoneOrAsciiAlphanumericSender(string value, bool valid)
    {
        Assert.Equal(valid, new MessageBirdOriginator(value).IsValidAndNotEmpty);
    }
}
