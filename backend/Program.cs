using InventoryApi.Models;
using InventoryAPI.Endpoints;
using InventoryAPI.Models;
using InventoryAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace InventoryAPI;

public class Program
{
    public static async Task Main(string[] args)
    {
        // El WebApplicationBuilder configura los servicios base del contenedor IoC (Inversión de Control)
        var builder = WebApplication.CreateBuilder(args);

        // 1. Registro de Infraestructura y Base de Datos (PostgreSQL con ORM Entity Framework Core)
        builder.Services.AddDbContext<InventoryDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

        // Ciclo de vida Scoped: Crea una instancia del servicio por cada petición HTTP entrante
        builder.Services.AddScoped<ITokenService, TokenService>();

        // Configuración defensiva de CORS para autorizar únicamente el puerto de desarrollo del cliente Frontend (Angular)
        builder.Services.AddCors(options => {
            options.AddPolicy("AllowAngularDev", policy => {
                var angularUrl = builder.Configuration["AllowedOrigins:AngularClient"] ?? "http://localhost:4200";
                policy.WithOrigins(angularUrl).AllowAnyHeader().AllowAnyMethod();
            });
        });

        // 2. Configuración y validación criptográfica estricta del Middleware de Seguridad JWT
        var jwtSecretKey = builder.Configuration["Jwt:SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey no configurada.");
        var keyBytes = Encoding.UTF8.GetBytes(jwtSecretKey);

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options => {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    ValidateLifetime = true, // Rechaza automáticamente tokens expirados
                    ValidateIssuerSigningKey = true, // Verifica que la firma del token no haya sido manipulada
                    IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
                    ClockSkew = TimeSpan.Zero // Elimina el tiempo de gracia de 5 minutos por defecto para asegurar la expiración exacta
                };
            });

        builder.Services.AddAuthorization();
        builder.Services.AddControllers();
        builder.Services.AddOpenApi(); // Generación automática de especificaciones OpenAPI/Swagger

        var app = builder.Build();

        // Inicialización automatizada del sembrado de datos en frío (Seed Data)
        await DbInitializer.InitializeAsync(app.Services);

        if (app.Environment.IsDevelopment()) app.MapOpenApi();

        // PIPELINE DE MIDDLEWARES (El orden de ejecución de las capas es crítico para la seguridad)
        app.UseHttpsRedirection();
        app.UseCors("AllowAngularDev"); // Aplica las políticas de orígenes cruzados antes de autenticar
        app.UseAuthentication(); // Primero identifica quién es el usuario mediante el JWT
        app.UseAuthorization(); // Segundo evalúa si tiene el Rol requerido para el endpoint

        app.MapGet("/", () => "La aplicación funciona de forma modular y limpia.");

        // =========================================================================
        // INYECCIÓN DE LOS MÓDULOS DE ENDPOINTS SEPARADOS (Clean Architecture)
        // =========================================================================
        app.MapAuthEndpoints();
        app.MapProductEndpoints();

        app.Run(); // Arranca el servidor web Kestrel nativo de .NET
    }
}


/*
 * dotnet add package Microsoft.EntityFrameworkCore --version 9.0.0
 * dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 9.0.0
 * dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 9
 * dotnet add package Microsoft.EntityFrameworkCore.Tools --version 9
 * dotnet tool install --global dotnet-ef
 * dotnet ef dbcontext scaffold "Host=localhost;Database=InventoryDB;Username=postgres;Password=" Npgsql.EntityFrameworkCore.PostgreSQL -o Models
 * ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------*
 * dotnet add package BCrypt.Net-Next
*/