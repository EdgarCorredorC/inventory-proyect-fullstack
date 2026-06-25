using InventoryAPI.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace InventoryAPI;

public static class DbInitializer
{
    // Método de inicialización asíncrona inyectado en el arranque del Program.cs
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        // Creamos un alcance de memoria temporal (Scope) para resolver correctamente el DbContext.
        // Esto garantiza que la conexión a la base de datos se libere de inmediato de la memoria (Disposed) al finalizar la tarea.
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();

        try
        {
            // Asegura la existencia física de la base de datos en PostgreSQL
            // Si la base de datos no existe, EF Core la crea utilizando la estructura definida en Fluent API
            await db.Database.EnsureCreatedAsync();

            // Localización dinámica del archivo de inicialización SQL utilizando la ruta de ejecución binaria de la aplicación
            var scriptPath = Path.Combine(AppContext.BaseDirectory, "Models", "initialize_db.sql");

            // Programación defensiva: Validamos que el archivo de inicialización exista antes de intentar leerlo
            if (!File.Exists(scriptPath))
            {
                throw new FileNotFoundException($"No se encontró el archivo de inicialización estructurado en: {scriptPath}");
            }

            // Lectura asíncrona del script con codificación UTF-8 para preservar caracteres especiales
            var initScript = await File.ReadAllTextAsync(scriptPath, System.Text.Encoding.UTF8);

            // Inyección y ejecución nativa del script SQL directamente en el motor de PostgreSQL.
            // Ideal para sembrar llaves primarias fijas, catálogos iniciales de roles o registros de prueba en frío (Seed Data).
            await db.Database.ExecuteSqlRawAsync(initScript);

            Console.WriteLine("--> Base de datos e inventario inicializados correctamente desde archivo SQL.");
        }
        catch (Exception ex)
        {
            // Captura defensiva de excepciones para evitar que un fallo en la persistencia tumbe el arranque del servidor Kestrel
            Console.WriteLine($"--> Error crítico en la inicialización de la base de datos: {ex.Message}");
        }
    }
}
