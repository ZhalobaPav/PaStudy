using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PaStudy.Infrastructure.Data;

namespace PaStudy.UnitTests.Infrastructure;

public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public TestDatabase()
    {
        _connection.Open();
        using var context = CreateContext();
        context.Database.EnsureCreated();
    }

    public PaStudyDbContext CreateContext()
    {
        return new SqliteContext(new DbContextOptionsBuilder<PaStudyDbContext>().UseSqlite(_connection).Options);
    }

    public void Dispose() => _connection.Dispose();

    private sealed class SqliteContext(DbContextOptions<PaStudyDbContext> options) : PaStudyDbContext(options)
    {
        // SQLite cannot aggregate decimals or compare DateTimeOffset values.
        protected override void ConfigureConventions(ModelConfigurationBuilder builder)
        {
            builder.Properties<decimal>().HaveConversion<double>();
            builder.Properties<DateTimeOffset>().HaveConversion<long>();
        }
    }
}
