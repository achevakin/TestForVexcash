using Domain.Sms.Domain.Templates.Exceptions;
using Domain.Sms.Domain.Templates.Managers;
using Domain.Sms.Domain.Templates.Models;
using Domain.Sms.Domain.Templates.ValueObjects;

namespace Domain.Tests.Sms.Templates;

public sealed class SmsTemplateRenderingManagerTests
{
    private readonly SmsTemplateRenderingManager _manager = new();

    [Theory]
    [InlineData("")]
    [InlineData("Plain text")]
    [InlineData("{creditNumber}")]
    [InlineData("{customerName}")]
    [InlineData("{creditAmount}")]
    [InlineData("{creditDueDate}")]
    [InlineData("{customerName}: {creditNumber}, {creditAmount}, {creditDueDate} / {customerName}")]
    public void ValidatePlaceholders_AcceptsSupportedKeysAndPlainText(string text)
    {
        _manager.ValidatePlaceholders(text);
    }

    [Theory]
    [InlineData("{customKey}")]
    [InlineData("{CustomerName}")]
    [InlineData("{ customerName }")]
    [InlineData("{ }")]
    public void ValidatePlaceholders_ReportsUnsupportedKey(string placeholder)
    {
        var error = Assert.Throws<SmsTemplateUnknownPlaceholdersException>(() =>
            _manager.ValidatePlaceholders($"Hello {placeholder}."));

        Assert.Contains(placeholder, error.Message);
    }

    [Fact]
    public void ValidatePlaceholders_ReportsEveryUnsupportedKeyAmongSupportedKeys()
    {
        var error = Assert.Throws<SmsTemplateUnknownPlaceholdersException>(() =>
            _manager.ValidatePlaceholders("{customerName}: {unknownA} / {creditNumber} / {unknownB}"));

        Assert.Contains("{unknownA}", error.Message);
        Assert.Contains("{unknownB}", error.Message);
        Assert.DoesNotContain("{customerName}", error.Message);
        Assert.DoesNotContain("{creditNumber}", error.Message);
    }

    [Fact]
    public async Task RenderTemplateAsync_SubstitutesAllCreditFieldsInMultilineMessage()
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["customerName"] = "Zoë",
            ["creditNumber"] = "CR-014",
            ["creditAmount"] = "1 250,50 €",
            ["creditDueDate"] = "15/01/2027",
        };

        var text = await _manager.RenderTemplateAsync(
            Template("Hello, {customerName}!\nCredit {creditNumber}: {creditAmount} due {creditDueDate}."), values);

        Assert.Equal("Hello, Zoë!\nCredit CR-014: 1 250,50 € due 15/01/2027.", text);
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("Plain text", "Plain text")]
    [InlineData("{customerName}{creditNumber}{customerName}", "AnnaCR-014Anna")]
    [InlineData("{customerName} {creditAmount}", "Anna {creditAmount}")]
    [InlineData("Before{creditDueDate}after", "Beforeafter")]
    [InlineData("{} and {customerName", "{} and {customerName")]
    [InlineData("{CustomerName}", "{CustomerName}")]
    [InlineData("{customKey}", "custom value")]
    public async Task RenderTemplateAsync_UsesSuppliedValues(string templateText, string expected)
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["customerName"] = "Anna",
            ["creditNumber"] = "CR-014",
            ["creditDueDate"] = "",
            ["customKey"] = "custom value",
        };

        Assert.Equal(expected, await _manager.RenderTemplateAsync(Template(templateText), values));
    }

    [Fact]
    public async Task RenderTemplateAsync_KeepsEveryPlaceholderWhenNoValuesAreProvided()
    {
        const string templateText = "{customerName}, credit {creditNumber}";

        var text = await _manager.RenderTemplateAsync(Template(templateText), new Dictionary<string, string>());

        Assert.Equal(templateText, text);
    }

    [Fact]
    public async Task RenderTemplateAsync_InsertsValuesLiterallyInOnePass()
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["customerName"] = """$1\{creditNumber}""",
            ["creditNumber"] = "CR-014",
        };

        var text = await _manager.RenderTemplateAsync(Template("{customerName}: {creditNumber}"), values);

        Assert.Equal("""$1\{creditNumber}: CR-014""", text);
    }

    private static SmsTemplate Template(string text) => new() { Alias = new SmsTemplateAlias("reminder"), Text = text };
}
