using Dapper;
using Domain.DynamicSettings.Application.Exceptions;
using Domain.DynamicSettings.Application.Models.Input;
using Domain.DynamicSettings.Application.UseCases.Interfaces;
using Domain.DynamicSettings.Domain.Repositories;
using Domain.Infrastructure.Database;
using Domain.Sms.Domain.SmsSending.ValueObjects;
using Domain.Tests.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using DynamicSettingsSnapshot = Domain.DynamicSettings.Domain.Models.DynamicSettings;

namespace Domain.Tests.DynamicSettings;

public sealed class DynamicSettingsUseCaseTests
{
    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(10);

    [Fact]
    public async Task Patch_MergesFieldsAndReloadsActiveVersionFromSqlite()
    {
        using var host = new DomainTestHost();
        DynamicSettingsSnapshot snapshot;
        await using (var services = await host.CreateServicesAsync())
        {
            using var scope = services.CreateScope();
            var writer = scope.ServiceProvider.GetRequiredService<IDynamicSettingsWriter>();
            await writer.UpdateAsync(Patch(new MessageBirdSettingsPatchRequest
            {
                AccessKey = "example-test-key",
                Originator = new MessageBirdOriginator("TestSender"),
                MaxRecipientCount = 12,
            }), CancellationToken.None);
            await writer.UpdateAsync(Patch(new MessageBirdSettingsPatchRequest
            {
                AccessKey = "   ",
                Originator = new MessageBirdOriginator(""),
                MaxRecipientCount = null,
                RetryOnTooManyRequests = false,
                MaxRetryCount = 0,
                InitialRetryDelayMilliseconds = 0,
            }), CancellationToken.None);
            await writer.UpdateAsync(new DynamicSettingsPatchRequest { MessageBird = null }, CancellationToken.None);

            using var readScope = services.CreateScope();
            snapshot = await ReadAsync(readScope.ServiceProvider);
            Assert.Equal("example-test-key", snapshot.MessageBird.AccessKey);
            Assert.Equal("TestSender", snapshot.MessageBird.Originator.Value);
            Assert.Equal(12, snapshot.MessageBird.MaxRecipientCount);
            Assert.False(snapshot.MessageBird.RetryOnTooManyRequests);
            Assert.Equal(0, snapshot.MessageBird.MaxRetryCount);
            Assert.Equal(0, snapshot.MessageBird.InitialRetryDelayMilliseconds);
        }

        await using var restarted = await host.CreateServicesAsync();
        using var restartScope = restarted.CreateScope();
        Assert.Equal(snapshot, await ReadAsync(restartScope.ServiceProvider));
        var connection = await restartScope.ServiceProvider.GetRequiredService<IDbConnectionManager>()
            .GetConnectionAsync(CancellationToken.None);
        Assert.Equal(1, await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM dynamic_settings WHERE is_active = 1;"));
    }

    [Fact]
    public async Task Patch_WhenSqliteSaveFails_KeepsTheLastPersistedSnapshotAndAllowsRetry()
    {
        using var host = new DomainTestHost();
        await using var services = await host.CreateServicesAsync();
        using var scope = services.CreateScope();
        var writer = scope.ServiceProvider.GetRequiredService<IDynamicSettingsWriter>();
        await writer.UpdateAsync(RecipientLimit(10), CancellationToken.None);
        var connection = await scope.ServiceProvider.GetRequiredService<IDbConnectionManager>()
            .GetConnectionAsync(CancellationToken.None);
        await connection.ExecuteAsync("""
            CREATE TRIGGER reject_settings_insert BEFORE INSERT ON dynamic_settings
            BEGIN
                SELECT RAISE(ABORT, 'test insert failure');
            END;
            """);

        await Assert.ThrowsAsync<SqliteException>(() => writer.UpdateAsync(RecipientLimit(20), CancellationToken.None));

        Assert.Equal(10, (await ReadAsync(scope.ServiceProvider)).MessageBird.MaxRecipientCount);
        await using (var restarted = await host.CreateServicesAsync())
        {
            using var restartedScope = restarted.CreateScope();
            Assert.Equal(10, (await ReadAsync(restartedScope.ServiceProvider)).MessageBird.MaxRecipientCount);
        }

        await connection.ExecuteAsync("DROP TRIGGER reject_settings_insert;");
        await writer.UpdateAsync(RecipientLimit(30), CancellationToken.None);
        Assert.Equal(30, (await ReadAsync(scope.ServiceProvider)).MessageBird.MaxRecipientCount);
    }

    [Fact]
    public async Task Read_WhenColdLoadIsInProgress_RejectsSecondLoadAndThenSharesTheSnapshot()
    {
        var loading = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource<DynamicSettingsSnapshot?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var loadCount = 0;
        var repository = new StubRepository
        {
            Load = async cancellationToken =>
            {
                loadCount++;
                loading.TrySetResult();
                return await release.Task.WaitAsync(cancellationToken);
            },
        };
        using var host = new DomainTestHost();
        await using var services = await host.CreateServicesAsync(collection => RegisterRepository(collection, repository));
        using var firstScope = services.CreateScope();
        using var secondScope = services.CreateScope();
        var firstRead = ReadAsync(firstScope.ServiceProvider).AsTask();

        try
        {
            await loading.Task.WaitAsync(TestTimeout);
            await Assert.ThrowsAsync<DynamicSettingsBusyException>(() => ReadAsync(secondScope.ServiceProvider).AsTask());
        }
        finally
        {
            release.TrySetResult(null);
            await firstRead.WaitAsync(TestTimeout);
        }

        Assert.Equal(await firstRead, await ReadAsync(secondScope.ServiceProvider));
        Assert.Equal(1, loadCount);
    }

    [Fact]
    public async Task Patch_DuringSave_KeepsOldSnapshotVisibleAndRejectsConcurrentPatch()
    {
        var saving = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var repository = new StubRepository
        {
            Save = async (_, cancellationToken) =>
            {
                saving.TrySetResult();
                await release.Task.WaitAsync(cancellationToken);
            },
        };
        using var host = new DomainTestHost();
        await using var services = await host.CreateServicesAsync(collection => RegisterRepository(collection, repository));
        using var writeScope = services.CreateScope();
        using var otherScope = services.CreateScope();
        var writer = writeScope.ServiceProvider.GetRequiredService<IDynamicSettingsWriter>();
        var otherWriter = otherScope.ServiceProvider.GetRequiredService<IDynamicSettingsWriter>();
        var oldSnapshot = await ReadAsync(otherScope.ServiceProvider);
        var pending = writer.UpdateAsync(RecipientLimit(10), CancellationToken.None);

        try
        {
            await saving.Task.WaitAsync(TestTimeout);
            Assert.Equal(oldSnapshot, await ReadAsync(otherScope.ServiceProvider));
            await Assert.ThrowsAsync<DynamicSettingsBusyException>(() => otherWriter.UpdateAsync(RecipientLimit(20), CancellationToken.None));
        }
        finally
        {
            release.TrySetResult();
            await pending.WaitAsync(TestTimeout);
        }

        Assert.Equal(10, (await ReadAsync(otherScope.ServiceProvider)).MessageBird.MaxRecipientCount);
    }

    [Fact]
    public async Task Patch_WhenSaveIsCanceled_DoesNotPublishAndReleasesTheLock()
    {
        using var cancellation = new CancellationTokenSource();
        var repository = new StubRepository
        {
            Save = (_, token) =>
            {
                if (!token.CanBeCanceled)
                {
                    return Task.CompletedTask;
                }

                cancellation.Cancel();
                return Task.FromCanceled(token);
            },
        };
        using var host = new DomainTestHost();
        await using var services = await host.CreateServicesAsync(collection => RegisterRepository(collection, repository));
        using var scope = services.CreateScope();
        var writer = scope.ServiceProvider.GetRequiredService<IDynamicSettingsWriter>();
        var oldSnapshot = await ReadAsync(scope.ServiceProvider);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => writer.UpdateAsync(RecipientLimit(10), cancellation.Token));

        Assert.Equal(oldSnapshot, await ReadAsync(scope.ServiceProvider));
        await writer.UpdateAsync(RecipientLimit(20), CancellationToken.None);
        Assert.Equal(20, (await ReadAsync(scope.ServiceProvider)).MessageBird.MaxRecipientCount);
    }

    private static DynamicSettingsPatchRequest RecipientLimit(int value) => Patch(new MessageBirdSettingsPatchRequest
    {
        MaxRecipientCount = value,
    });

    private static DynamicSettingsPatchRequest Patch(MessageBirdSettingsPatchRequest settings) => new() { MessageBird = settings };

    private static ValueTask<DynamicSettingsSnapshot> ReadAsync(IServiceProvider services) =>
        services.GetRequiredService<IDynamicSettingsReader>().GetAsync(CancellationToken.None);

    private static void RegisterRepository(IServiceCollection services, IDynamicSettingsRepository repository)
    {
        services.RemoveAll<IDynamicSettingsRepository>();
        services.AddSingleton(repository);
    }

    private sealed class StubRepository : IDynamicSettingsRepository
    {
        public Func<CancellationToken, Task<DynamicSettingsSnapshot?>> Load { get; init; } =
            _ => Task.FromResult<DynamicSettingsSnapshot?>(null);

        public Func<DynamicSettingsSnapshot, CancellationToken, Task> Save { get; init; } = (_, _) => Task.CompletedTask;

        public Task<DynamicSettingsSnapshot?> GetOrDefaultAsync(CancellationToken cancellationToken) => Load(cancellationToken);

        public Task SaveAsync(DynamicSettingsSnapshot settings, CancellationToken cancellationToken) => Save(settings, cancellationToken);
    }
}
