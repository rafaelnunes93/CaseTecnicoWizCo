using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Wiz.Infra.Data.Context;

namespace Wiz.Infra.Data
{
    public class ContextFactory : IDesignTimeDbContextFactory<WizContext>
    {
        public WizContext CreateDbContext(string[] args)
        {
            var basePath = Directory.GetCurrentDirectory();

            var apiPath = Path.Combine(basePath, "API.Layer", "CaseTecnicoWizCo");
            if (!Directory.Exists(apiPath))
            {
                apiPath = basePath;
            }

            var configuration = new ConfigurationBuilder()
                .SetBasePath(apiPath)
                .AddJsonFile("appsettings.json", optional: false)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection not found.");

            var optionsBuilder = new DbContextOptionsBuilder<WizContext>();
           
            optionsBuilder.UseSqlite(connectionString);

            return new WizContext(optionsBuilder.Options);
        }
    }
}