using Api.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Api.Tests.Sms;

public sealed class SmsTemplatesApiTests
{
    private const string TemplatesPath = "/api/sms-templates";

    [Fact]
    public async Task Create_ReadUpdateAndDeleteTemplateByLocation()
    {
        await using var host = new ApiTestHost();
        using var client = host.CreateClient();
        const string alias = "daily + report";
        const string originalText = "Hello {customerName}.";
        const string updatedText = "Credit {creditNumber} is due.";

        using var created = await client.PostAsJsonAsync(TemplatesPath, new { alias, text = originalText });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var location = Assert.IsType<Uri>(created.Headers.Location, exactMatch: false);
        var template = await created.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(alias, template.GetProperty("alias").GetString());
        Assert.Equal(originalText, template.GetProperty("text").GetString());

        using var loaded = await client.GetAsync(location);
        Assert.Equal(HttpStatusCode.OK, loaded.StatusCode);
        var loadedTemplate = await loaded.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(template.GetProperty("id").GetGuid(), loadedTemplate.GetProperty("id").GetGuid());

        using var updated = await client.PutAsJsonAsync(location, new { text = updatedText });
        Assert.Equal(HttpStatusCode.NoContent, updated.StatusCode);
        var list = await client.GetFromJsonAsync<JsonElement>(TemplatesPath);
        var item = Assert.Single(list.GetProperty("smsTemplateList").EnumerateArray());
        Assert.Equal(updatedText, item.GetProperty("text").GetString());

        using var deleted = await client.DeleteAsync(location);
        using var missing = await client.GetAsync(location);
        using var repeatedDelete = await client.DeleteAsync(location);
        using var missingUpdate = await client.PutAsJsonAsync(location, new { text = originalText });
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, repeatedDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingUpdate.StatusCode);
    }

    [Fact]
    public async Task Create_ReturnsConflictForDuplicateAlias()
    {
        await using var host = new ApiTestHost();
        using var client = host.CreateClient();
        var request = new { alias = "reminder", text = "Hello." };

        using var created = await client.PostAsJsonAsync(TemplatesPath, request);
        using var duplicate = await client.PostAsJsonAsync(TemplatesPath, request);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
    }

    [Fact]
    public async Task CreateAndUpdate_ReportUnsupportedPlaceholderAgainstText()
    {
        await using var host = new ApiTestHost();
        using var client = host.CreateClient();
        const string alias = "reminder";
        const string invalidText = "Hello {unknown}.";

        using var rejectedCreate = await client.PostAsJsonAsync(TemplatesPath, new { alias, text = invalidText });
        await AssertTextErrorAsync(rejectedCreate);

        using var created = await client.PostAsJsonAsync(TemplatesPath, new { alias, text = "Hello." });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        using var rejectedUpdate = await client.PutAsJsonAsync(created.Headers.Location, new { text = invalidText });
        await AssertTextErrorAsync(rejectedUpdate);
    }

    [Theory]
    [InlineData("")]
    [InlineData("?alias=")]
    public async Task GetByAlias_RejectsMissingOrEmptyAlias(string query)
    {
        await using var host = new ApiTestHost();
        using var client = host.CreateClient();

        using var response = await client.GetAsync($"{TemplatesPath}/by-alias{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static async Task AssertTextErrorAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = Assert.IsType<ValidationProblemDetails>(await response.Content.ReadFromJsonAsync<ValidationProblemDetails>());
        Assert.Contains("{unknown}", Assert.Single(problem.Errors["text"]));
    }
}
