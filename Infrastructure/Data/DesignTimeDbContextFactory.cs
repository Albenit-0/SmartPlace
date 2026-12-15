
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<SmartSpaceDbContext>
{
    public SmartSpaceDbContext CreateDbContext(string[] args)
    {
        var basePath = FindApiContentRoot();
        var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

        var configurationBuilder = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false);

        if (!string.IsNullOrWhiteSpace(environment))
        {
            configurationBuilder.AddJsonFile(
                $"appsettings.{environment}.json",
                optional: true,
                reloadOnChange: false);
        }

        var configuration = configurationBuilder.Build();

        var connectionString = Environment.GetEnvironmentVariable(
                "ConnectionStrings__DefaultConnection")
            ?? configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' was not found in the API configuration.");
        }

        var optionsBuilder = new DbContextOptionsBuilder<SmartSpaceDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new SmartSpaceDbContext(optionsBuilder.Options);
    }

    private static string FindApiContentRoot()
    {
        for (var directory = new DirectoryInfo(Directory.GetCurrentDirectory());
             directory is not null;
             directory = directory.Parent)
        {
            if (string.Equals(directory.Name, "API", StringComparison.OrdinalIgnoreCase)
                && File.Exists(Path.Combine(directory.FullName, "appsettings.json")))
            {
                return directory.FullName;
            }

            var apiContentRoot = Path.Combine(directory.FullName, "API");
            if (File.Exists(Path.Combine(apiContentRoot, "appsettings.json")))
            {
                return apiContentRoot;
            }
        }

        throw new DirectoryNotFoundException(
            "Could not locate API/appsettings.json from the current directory.");
    }
}
