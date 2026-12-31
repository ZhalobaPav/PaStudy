using Microsoft.AspNetCore.Builder;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PaStudy.Infrastructure.Data;
using System.Net;

namespace PaStudy.Infrastructure.Extensions;

public static class MigrationExtensions
{
    public static void ApplyDockerMigrations(this IApplicationBuilder app)
    {
        var configuration = app.ApplicationServices.GetRequiredService<IConfiguration>();

        if (!configuration.GetValue<bool>("RUN_MIGRATIONS"))
        {
            return;
        }

        using var scope = app.ApplicationServices.CreateScope();
        var services = scope.ServiceProvider;
        var logger = services.GetRequiredService<ILogger<PaStudyDbContext>>();

        try
        {
            logger.LogInformation("Applying migrations at startup...");

            var context = services.GetRequiredService<PaStudyDbContext>();

            var connectionString = configuration.GetConnectionString("PaStudyConnection");

            // The app database may not exist yet, so the server is probed through master.
            var masterBuilder = new SqlConnectionStringBuilder(connectionString)
            {
                InitialCatalog = "master"
            };

            var serverReady = false;

            for (int i = 0; i < 6; i++)
            {
                try
                {
                    using var conn = new SqlConnection(masterBuilder.ConnectionString);
                    conn.Open();
                    serverReady = true;
                    break;
                }
                catch (SqlException)
                {
                    logger.LogWarning("SQL Server does not accept connections yet, waiting 5 seconds... (attempt {Attempt}/6)", i + 1);
                    Thread.Sleep(5000);
                }
            }

            if (serverReady)
            {
                logger.LogInformation("SQL Server is ready, creating the database and applying migrations...");
                context.Database.Migrate();
                logger.LogInformation("Migrations applied.");
            }
            else
            {
                logger.LogError("Could not connect to SQL Server within 30 seconds. Migrations were not applied.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Applying migrations failed.");
        }
    }
}