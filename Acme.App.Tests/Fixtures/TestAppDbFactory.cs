using Acme.App.Data;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using Moq;

namespace Acme.App.Tests.Fixtures;

public class TestAppDbFactory : IDisposable, IDbContextFactory<AppDb>
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<AppDb> _options;

    public TestAppDbFactory()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        
        _options = new DbContextOptionsBuilder<AppDb>()
            .UseSqlite(_connection)
            .LogTo(Console.WriteLine, LogLevel.Information)
            .EnableSensitiveDataLogging()
            .Options;
    }

    public AppDb CreateDbContext()
    {
        return new AppDb(_options);
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _connection?.Close();
            _connection?.Dispose();
        }
    }
}
