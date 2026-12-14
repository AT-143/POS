using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Desktop.Persistence;

namespace RestaurantPOS.Desktop.Tests;

/// <summary>
/// In-memory SQLite factory that returns a new context per call (safe with LocalOrderStore's per-operation dispose).
/// </summary>
internal sealed class TestLocalPosDbContextFactory : IDbContextFactory<LocalPosDbContext>, IAsyncDisposable, IDisposable
{
    private readonly SqliteConnection _connection;

    public TestLocalPosDbContextFactory()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        using var bootstrap = CreateDbContext();
        bootstrap.Database.EnsureCreated();
    }

    public LocalPosDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<LocalPosDbContext>()
            .UseSqlite(_connection)
            .Options;
        return new LocalPosDbContext(options);
    }

    public Task<LocalPosDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(CreateDbContext());

    public void Dispose() => _connection.Dispose();

    public ValueTask DisposeAsync()
    {
        Dispose();
        return ValueTask.CompletedTask;
    }
}