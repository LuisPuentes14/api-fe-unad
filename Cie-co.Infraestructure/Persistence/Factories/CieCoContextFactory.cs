using Cie_co.Infraestructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Infraestructure.Persistence.Factories
{
    public class CieCoContextFactory : IDesignTimeDbContextFactory<CieCoContext>
    {
        public CieCoContext CreateDbContext(string[] args)
        {
            // Construir configuración manualmente
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.Development.json", optional: true)
                .AddJsonFile("appsettings.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            // Obtener cadena de conexión
            var connectionString = configuration.GetConnectionString("CiecoDb");

            // Configurar el contexto con PostgreSQL o SQL Server según tu entorno
            var optionsBuilder = new DbContextOptionsBuilder<CieCoContext>();
            optionsBuilder.UseNpgsql(connectionString);
            // Si trabajas con SQL Server:
            // optionsBuilder.UseSqlServer(connectionString);

            return new CieCoContext(optionsBuilder.Options);
        }
    }
}
