using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microservicio.Booking.DataAccess.Context;
using Microservicio.Booking.Api.Extensions;
using Microservicio.Booking.Api.Middleware;
using DotNetEnv;

var builder = WebApplication.CreateBuilder(args);

// Cargar variables de entorno desde .env (si existe)
// En desarrollo se carga desde el archivo .env; en producción desde las variables del sistema
if (builder.Environment.IsDevelopment())
{
    try
    {
        Env.Load();
    }
    catch { /* El archivo .env puede no existir, ignoramos */ }
}

// Configuración de JSONs
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddEnvironmentVariables(); // Sobrescribe con variables de entorno del sistema

// --- Reemplazar placeholders de secretos ---
// 1. Cadena de conexión: reemplazar {DB_PASSWORD}
var connectionString = builder.Configuration.GetConnectionString("BookingConnection");
if (!string.IsNullOrEmpty(connectionString) && connectionString.Contains("{DB_PASSWORD}"))
{
    var dbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD");
    if (string.IsNullOrEmpty(dbPassword))
        dbPassword = builder.Configuration["DB_PASSWORD"]; // fallback desde appsettings o .env
    if (!string.IsNullOrEmpty(dbPassword))
    {
        connectionString = connectionString.Replace("{DB_PASSWORD}", dbPassword);
        builder.Configuration["ConnectionStrings:BookingConnection"] = connectionString;
    }
}

// 2. Secreto JWT: reemplazar {JWT_SECRET}
var jwtSecret = builder.Configuration["JwtSettings:Secret"];
if (!string.IsNullOrEmpty(jwtSecret) && jwtSecret.Contains("{JWT_SECRET}"))
{
    var jwtSecretFromEnv = Environment.GetEnvironmentVariable("JWT_SECRET");
    if (string.IsNullOrEmpty(jwtSecretFromEnv))
        jwtSecretFromEnv = builder.Configuration["JWT_SECRET"];
    if (!string.IsNullOrEmpty(jwtSecretFromEnv))
    {
        builder.Configuration["JwtSettings:Secret"] = jwtSecretFromEnv;
    }
}
// --------------------------------------------

// Servicios
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase);
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddCustomSwagger();
builder.Services.AddCustomCors();
builder.Services.AddCustomApiVersioning();

// DbContext - ya con la cadena reemplazada
builder.Services.AddDbContext<BookingDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BookingConnection")));

builder.Services.AddApplicationServices();
builder.Services.AddJwtAuthentication(builder.Configuration);

var app = builder.Build();

// Inicializar base de datos
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var context = services.GetRequiredService<BookingDbContext>();
        if (app.Environment.IsDevelopment())
            await context.Database.EnsureCreatedAsync();
        else
            await context.Database.MigrateAsync();
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error al inicializar la base de datos");
    }
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();