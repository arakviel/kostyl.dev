using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using TaskManager.Api.Tests;
using Testcontainers.PostgreSql;
using Xunit;

// одна фабрика й одна база на всі тести проєкту
[assembly: AssemblyFixture(typeof(ApiFactory))]

namespace TaskManager.Api.Tests;

/// <summary>Застосунок у пам'яті тесту та PostgreSQL для нього.</summary>
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private PostgreSqlContainer? _database;

    private string _connectionString = "";

    public async ValueTask InitializeAsync()
    {
        // готова база (CI, машина без Docker) або власний контейнер на час тестів
        var existing = Environment.GetEnvironmentVariable("TEST_DATABASE");
        if (existing is null)
        {
            _database = new PostgreSqlBuilder("postgres:18-alpine").Build();
            await _database.StartAsync();
        }

        _connectionString = existing ?? _database!.GetConnectionString();

        // застосунок стартує тут один раз, а не паралельно з кількох класів тестів
        _ = Server;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseSetting("ConnectionStrings:Default", _connectionString);

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();

        if (_database is not null)
        {
            await _database.DisposeAsync();
        }
    }
}
