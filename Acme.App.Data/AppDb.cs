using Acme.App.Data.Models.Identity;

using Microsoft.EntityFrameworkCore;

namespace Acme.App.Data;

public class AppDb : DbContext
{
    public DbSet<User> Users => Set<User>();

    public AppDb(DbContextOptions<AppDb> options) : base(options)
    {
    }
}
