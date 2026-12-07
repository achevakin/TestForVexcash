using Api.Tests.Infrastructure;
using Domain.DynamicSettings.Application.Exceptions;
using Domain.DynamicSettings.Application.Models.Input;
using Domain.DynamicSettings.Application.UseCases.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using DynamicSettingsSnapshot = Domain.DynamicSettings.Domain.Models.DynamicSettings;

namespace Api.Tests.DynamicSettings;

public sealed class DynamicSettingsApiTests
{
    private const string SettingsPath = "/api/dynamic-settings";
    private const string MergePatch = "application/merge-patch+json";

    [Fact]
    public async Task Get_ReturnsDefaultSendingAndRetrySettings()
    {
        await using var host = new ApiTestHost();
        using var client = host.CreateClient();

        var settings = (await client.GetFromJsonAsync<JsonElement>(SettingsPath)).GetProperty("messageBird");

        Assert.Equal("", settings.GetProperty("originator").GetString());
        Assert.Equal(50, settings.GetProperty("maxRecipientCount").GetInt32());
        Assert.True(settings.GetProperty("retryOnTooManyRequests").GetBoolean());
        Assert.Equal(3, settings.GetProperty("maxRetryCount").GetInt32());
        Assert.Equal(250, settings.GetProperty("initialRetryDelayMilliseconds").GetInt32());
        Assert.Equal(2.0, settings.GetProperty("retryBackoffMultiplier").GetDouble());
        Assert.Equal(100, settings.GetProperty("maxRetryJitterMilliseconds").GetInt32());
    }

    [Fact]
    public async Task Patch_ChangesSuppliedFieldsAndGetOmitsTheAccessKey()
    {
        await using var host = new ApiTestHost();
        using var client = host.CreateClient();
        const string testKey = "example-test-key";
        using var patch = new StringContent($$$"""
            {"messageBird":{"accessKey":"{{{testKey}}}","originator":"TestSender","retryOnTooManyRequests":false,"maxRetryCount":0}}
            """, Encoding.UTF8, MergePatch);

        using var saved = await client.PatchAsync(SettingsPath, patch);
        Assert.Equal(HttpStatusCode.NoContent, saved.StatusCode);
        var json = await client.GetStringAsync(SettingsPath);
        using var document = JsonDocument.Parse(json);
        var settings = document.RootElement.GetProperty("messageBird");

        Assert.Equal("TestSender", settings.GetProperty("originator").GetString());
        Assert.False(settings.GetProperty("retryOnTooManyRequests").GetBoolean());
        Assert.Equal(0, settings.GetProperty("maxRetryCount").GetInt32());
        Assert.Equal(50, settings.GetProperty("maxRecipientCount").GetInt32());
        Assert.False(settings.TryGetProperty("accessKey", out _));
        Assert.DoesNotContain(testKey, json, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("{")]
    [InlineData("""{"unexpected":1}""")]
    [InlineData("""{"messageBird":{"unexpected":1}}""")]
    [InlineData("""{"messageBird":{"maxRecipientCount":0}}""")]
    [InlineData("""{"messageBird":{"maxRetryCount":11}}""")]
    [InlineData("""{"messageBird":{"initialRetryDelayMilliseconds":-1}}""")]
    [InlineData("""{"messageBird":{"retryBackoffMultiplier":0.5}}""")]
    [InlineData("""{"messageBird":{"maxRetryJitterMilliseconds":60001}}""")]
    [InlineData("""{"messageBird":{"accessKey":"invalid key"}}""")]
    [InlineData("""{"messageBird":{"originator":"invalid!"}}""")]
    public async Task Patch_RejectsInvalidOrUnrecognizedInput(string json)
    {
        await using var host = new ApiTestHost();
        using var client = host.CreateClient();
        using var patch = new StringContent(json, Encoding.UTF8, MergePatch);

        using var response = await client.PatchAsync(SettingsPath, patch);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Patch_RequiresTheMergePatchMediaType()
    {
        await using var host = new ApiTestHost();
        using var client = host.CreateClient();
        using var patch = new StringContent("{}", Encoding.UTF8, "application/json");

        using var response = await client.PatchAsync(SettingsPath, patch);

        Assert.Equal(HttpStatusCode.UnsupportedMediaType, response.StatusCode);
    }

    [Fact]
    public async Task GetAndPatch_MapBusySettingsToConflict()
    {
        await using var host = new ApiTestHost(configure: services =>
        {
            var busy = new BusySettings();
            services.RemoveAll<IDynamicSettingsReader>();
            services.RemoveAll<IDynamicSettingsWriter>();
            services.AddSingleton<IDynamicSettingsReader>(busy);
            services.AddSingleton<IDynamicSettingsWriter>(busy);
        });
        using var client = host.CreateClient();
        using var patch = new StringContent("{}", Encoding.UTF8, MergePatch);

        using var get = await client.GetAsync(SettingsPath);
        using var update = await client.PatchAsync(SettingsPath, patch);

        Assert.Equal(HttpStatusCode.Conflict, get.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, update.StatusCode);
    }

    private sealed class BusySettings : IDynamicSettingsReader, IDynamicSettingsWriter
    {
        public ValueTask<DynamicSettingsSnapshot> GetAsync(CancellationToken cancellationToken) =>
            ValueTask.FromException<DynamicSettingsSnapshot>(new DynamicSettingsBusyException());

        public Task UpdateAsync(DynamicSettingsPatchRequest request, CancellationToken cancellationToken) =>
            Task.FromException(new DynamicSettingsBusyException());
    }
}
