using Cie_co.Api.Middlewares;
using Cie_co.Infraestructure.Persistence.Contexts;
using Cie_co.IoC;
using Microsoft.EntityFrameworkCore;
using NLog;
using NLog.Web;
using System.Globalization;

var logger = NLogBuilder.ConfigureNLog("nlog.config").GetCurrentClassLogger();

try
{
    logger.Debug("Iniciando aplicación...");

    var cultureInfo = new CultureInfo("es-CO");
    CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
    CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

    var builder = WebApplication.CreateBuilder(args);

    // Convierte la aplicacion en servicio de windows
    builder.Host.UseWindowsService();

    // Quitar otros loggers y usar NLog
    builder.Logging.ClearProviders();
    builder.Logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Trace);
    builder.Host.UseNLog();

    // Add services to the container.

    builder.Services.AddControllers();
    // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
    // OpenAPI + Swagger UI
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    // Register the IoC container
    builder.Services.AddServices(builder.Configuration);

    var app = builder.Build();

    ApplyMigrations(app);    

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        // OpenAPI JSON
        app.UseSwagger();

        // Swagger UI (interfaz web)
        app.UseSwaggerUI();

    }

    app.UseMiddleware<LogMiddleware>();

    //app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();

}
catch (Exception ex)
{
    logger.Error(ex, "La aplicación terminó por una excepción.");
    throw;
}
finally
{
    NLog.LogManager.Shutdown();
}


/// <summary>
/// Aplica automáticamente las migraciones pendientes de Entity Framework Core al iniciar la aplicación.
///
/// Este método se encarga de verificar y aplicar las migraciones definidas en el contexto <see cref="CieCoContext"/>.
/// En caso de que la base de datos aún no esté disponible (por ejemplo, durante un despliegue en contenedores o
/// en entornos cloud), se realizan múltiples intentos antes de lanzar una excepción definitiva.
///
/// El proceso genera registros informativos, de advertencia y de error para facilitar la trazabilidad del despliegue.
/// </summary>
/// <param name="app">
/// Instancia del <see cref="IApplicationBuilder"/> utilizada para acceder al contenedor de dependencias
/// y obtener los servicios necesarios, como el contexto de base de datos y el registrador (<see cref="ILogger"/>).
/// </param>
/// <remarks>
/// Este método debe ejecutarse normalmente al iniciar la aplicación, antes de llamar a <c>app.Run()</c>.
/// 
/// Ejemplo de uso:
/// <code>
/// var app = builder.Build();
/// DatabaseMigrationHelper.ApplyMigrations(app);
/// app.Run();
/// </code>
/// 
/// <para>
/// ⚠️ Nota: EF Core ejecuta cada migración dentro de una transacción. Si alguna falla, se revierte el cambio.
/// </para>
/// </remarks>
/// <exception cref="InvalidOperationException">
/// Se lanza si no es posible crear el contexto o si se excede el número máximo de intentos configurado.
/// </exception>
void ApplyMigrations(IApplicationBuilder app)
{
    using var scope = app.ApplicationServices.CreateScope();
    var services = scope.ServiceProvider;

    var logger = services.GetRequiredService<ILogger<Program>>();
    var context = services.GetRequiredService<CieCoContext>();

    const int maxRetries = 1;
    const int delaySeconds = 5;

    for (int attempt = 1; attempt <= maxRetries; attempt++)
    {
        try
        {
            logger.LogInformation("🚀 Iniciando migraciones de base de datos (intento {Attempt}/{MaxRetries})", attempt, maxRetries);
            context.Database.Migrate();
            logger.LogInformation("✅ Migraciones aplicadas correctamente.");
            return; // Éxito → salimos del bucle
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ Error aplicando migraciones en el intento {Attempt}/{MaxRetries}", attempt, maxRetries);

            if (attempt == maxRetries)
            {
                logger.LogCritical("🚨 No se pudieron aplicar las migraciones después de {MaxRetries} intentos.", maxRetries);
                throw; // Si quieres detener la app
                       // O puedes registrar el error y continuar:
                       // return;
            }

            logger.LogWarning("⏳ Esperando {Delay} segundos antes de reintentar...", delaySeconds);
            Thread.Sleep(delaySeconds * 1000);
        }
    }
}
