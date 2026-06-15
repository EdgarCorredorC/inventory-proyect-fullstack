using InventoryAPI.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Win32;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading;

namespace InventoryAPI
{
    public class Program
    {
        public record LoginRequest(string user, string pass);
        public record MovimientoRequest(int ProductId, int Quantity, string Type);

        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. Registrar DbContext de forma segura
            builder.Services.AddDbContext<InventoryDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Registrar el servicio de CORS leyendo desde la configuración permitiendo el puerto local de Angular
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngularDev", policy =>
                {
                    var angularUrl = builder.Configuration["AllowedOrigins:AngularClient"] ?? "http://localhost:4200";
                    policy.WithOrigins(angularUrl)
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            // LEE CONFIGURACIÓN JWT DESDE APPSETTINGS.JSON
            var jwtSecretKey = builder.Configuration["Jwt:SecretKey"]
                ?? throw new InvalidOperationException("JWT SecretKey no está configurada.");
            var keyBytes = Encoding.UTF8.GetBytes(jwtSecretKey);
            var jwtIssuer = builder.Configuration["Jwt:Issuer"];
            var jwtAudience = builder.Configuration["Jwt:Audience"];

            // 2. Configurar Autenticación JWT
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtIssuer,
                        ValidateAudience = true,
                        ValidAudience = jwtAudience,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
                        ClockSkew = TimeSpan.Zero
                    };
                });

            builder.Services.AddAuthorization();
            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Inicialización limpia y desacoplada de la base de datos
            await DbInitializer.InitializeAsync(app.Services);

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            // Habilitar el Middleware de CORS para permitir solicitudes desde Angular
            app.UseCors("AllowAngularDev");

            // Middleware de seguridad obligatorios
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapGet("/", () => "La aplicación funciona");

            // POST /auth/login - Generar Token JWT
            app.MapPost("/auth/login", (LoginRequest request) =>
            {
                if (request.user == "Usuario" && request.pass == "1234")
                {
                    var claims = new[]
                    {
                        new Claim(ClaimTypes.Name, request.user),
                        new Claim(ClaimTypes.Role, "User")
                    };

                    var signingCredentials = new SigningCredentials(
                        new SymmetricSecurityKey(keyBytes),
                        SecurityAlgorithms.HmacSha256
                    );

                    var token = new JwtSecurityToken(
                        issuer: jwtIssuer,
                        audience: jwtAudience,
                        claims: claims,
                        expires: DateTime.UtcNow.AddHours(2),
                        signingCredentials: signingCredentials
                    );

                    var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
                    return Results.Ok(new { Token = tokenString });
                }

                return Results.Unauthorized();
            });

            // POST /productos/movimiento - Registrar Entrada/Salida en PostgreSQL
            app.MapPost("/productos/movimiento", async (MovimientoRequest movimiento, InventoryDbContext db) =>
            {
                int movementTypeId;
                if (movimiento.Type.Equals("Entry", StringComparison.OrdinalIgnoreCase))
                {
                    movementTypeId = 1;
                }
                else if (movimiento.Type.Equals("Exit", StringComparison.OrdinalIgnoreCase))
                {
                    movementTypeId = 2;
                }
                else
                {
                    return Results.BadRequest(new { Mensaje = "Tipo de movimiento inválido." });
                }

                var producto = await db.Tbproducts.FirstOrDefaultAsync(p => p.Idproduct == movimiento.ProductId);
                if (producto == null) return Results.NotFound(new { Mensaje = "Producto no encontrado." });

                if (movementTypeId == 1)
                {
                    producto.Stockproduct += movimiento.Quantity;
                }
                else
                {
                    if (producto.Stockproduct < movimiento.Quantity)
                        return Results.BadRequest(new { Mensaje = $"Stock insuficiente. Stock disponible: {producto.Stockproduct}" });

                    producto.Stockproduct -= movimiento.Quantity;
                }

                var nuevoMovimiento = new Tbproductsmovement
                {
                    Productid = movimiento.ProductId,
                    Movementstypeid = movementTypeId,
                    Quantity = movimiento.Quantity,
                    Movementdate = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified)
                };

                db.Tbproductsmovements.Add(nuevoMovimiento);
                await db.SaveChangesAsync();

                return Results.Ok(new
                {
                    Mensaje = "Movimiento registrado.",
                    Producto = producto.Nameproduct,
                    StockActualizado = producto.Stockproduct
                });
            })
            .RequireAuthorization();

            // GET /productos/inventario - Ver todos los productos
            app.MapGet("/productos/inventario", async (InventoryDbContext db) =>
            {
                var inventario = await db.Tbproducts
                    .Select(p => new {
                        p.Idproduct,
                        p.Nameproduct,
                        p.Stockproduct
                    })
                    .ToListAsync();

                return Results.Ok(inventario);
            })
            .RequireAuthorization();

            app.Run();
        }
    }
}

/*
 * dotnet add package Microsoft.EntityFrameworkCore --version 9.0.0
 * dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 9.0.0
 * dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 9
 * dotnet add package Microsoft.EntityFrameworkCore.Tools --version 9
 * dotnet tool install --global dotnet-ef
 * dotnet ef dbcontext scaffold "Host=localhost;Database=InventoryDB;Username=postgres;Password=" Npgsql.EntityFrameworkCore.PostgreSQL -o Models
*/