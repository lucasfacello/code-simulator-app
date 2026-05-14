using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CodeSimulator.Persistence.Test;

internal sealed class CodeSimulatorDbContextTests
{
    public static CodeSimulatorDbContext CreateContextSqlite()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<CodeSimulatorDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new CodeSimulatorDbContext(options);
        context.Database.EnsureCreated();

        return context;
    }
}
