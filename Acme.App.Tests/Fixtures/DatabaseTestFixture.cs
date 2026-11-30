using Acme.App.Data;

using Microsoft.EntityFrameworkCore;

using Moq.AutoMock;

namespace Acme.App.Tests.Fixtures;

public abstract class DatabaseTestFixture
{
    protected AutoMocker AutoMocker { get; }
    protected IDbContextFactory<AppDb> DbContextFactory { get; }

    protected DatabaseTestFixture()
    {
        DbContextFactory = new TestAppDbFactory();
        using (var db = DbContextFactory.CreateDbContext())
        {
            db.Database.EnsureCreated();
        }

        AutoMocker = new AutoMocker();
        AutoMocker.Use(DbContextFactory);
        AutoMocker.Use(DbContextFactory.CreateDbContext);
        AutoMocker.Use(async () => await DbContextFactory.CreateDbContextAsync());
    }
}
