using InventoryAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryAPI
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();

            try
            {
                // Asegura la existencia física de la base de datos
                await db.Database.EnsureCreatedAsync();

                // Busca y lee el archivo SQL del directorio de ejecución
                var scriptPath = Path.Combine(AppContext.BaseDirectory, "Models", "initialize_db.sql");


                if (!File.Exists(scriptPath))
                {
                    throw new FileNotFoundException($"No se encontró el archivo de inicialización en: {scriptPath}");
                }

                var initScript = await File.ReadAllTextAsync(scriptPath, System.Text.Encoding.UTF8);

                // Ejecuta los comandos nativos
                await db.Database.ExecuteSqlRawAsync(initScript);
                Console.WriteLine("--> Base de datos e inventario inicializados correctamente desde archivo SQL.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"--> Error crítico en la inicialización de la base de datos: {ex.Message}");
            }
        }
    }
}
