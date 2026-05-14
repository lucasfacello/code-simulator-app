// en tu proyecto de tests (p. ej. CodeSimulator.Repository.Test)

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CodeSimulator.Persistence.Test.Utils;

internal sealed class TestDbContext(DbContextOptions<TestDbContext> opts) : DbContext(opts)
{
    public DbSet<TestEntity> TestEntities { get; set; } = null!;
}

internal sealed record TestEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; init; } = null!;
}

internal static class DbContextBuilder
{
    private static readonly SqliteConnection _conn = new("Data Source=:memory:");

    public static TestDbContext Build()
    {
        if(_conn.State != System.Data.ConnectionState.Open)
        {
            _conn.Open();
        }

        var opts = new DbContextOptionsBuilder<TestDbContext>()
            .UseSqlite(_conn)
            .Options;

        var ctx = new TestDbContext(opts);
        ctx.Database.EnsureCreated();
        return ctx;
    }
}
