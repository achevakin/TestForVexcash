using Api.Sms.Controllers;
using Domain.Sms.Domain.SmsSending.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TestSupport;

namespace Api.Tests.Infrastructure;

internal sealed class ApiTestHost : IAsyncDisposable
{
    private readonly TemporaryDatabase _database = new();
    private readonly WebApplicationFactory<SmsController> _factory;

    public ApiTestHost(bool acceptsSms = true, Action<IServiceCollection>? configure = null)
    {
        SmsSender = new StubSmsSender(acceptsSms);
        _factory = new WebApplicationFactory<SmsController>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                _database.Register(services);
                services.RemoveAll<ISmsSender>();
                services.AddSingleton<ISmsSender>(SmsSender);
                configure?.Invoke(services);
            });
        });
    }

    public StubSmsSender SmsSender { get; }

    public HttpClient CreateClient() => _factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
        AllowAutoRedirect = false,
    });

    public async ValueTask DisposeAsync()
    {
        try
        {
            await _factory.DisposeAsync();
        }
        finally
        {
            _database.Dispose();
        }
    }
}
