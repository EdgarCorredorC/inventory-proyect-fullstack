using InventoryApi.Models;
using InventoryAPI.DTOs;
using InventoryAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace InventoryAPI.Endpoints;

public static class ProductEndpoints
{
    // Método de extensión de C# que desacopla el enrutamiento del flujo principal del Program.cs
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/productos");

        // GET /productos/all Consulta completa sin paginar para selectores del Frontend
        group.MapGet("/selector", async (InventoryDbContext db) =>
        {
            var productosTodo = await db.Tbproducts
                .Where(p => p.Isactive)
                .OrderBy(p => p.Nameproduct) // Orden alfabético ideal para listas desplegables
                .Select(p => new ProductSelectorResponse(p.Idproduct, p.Nameproduct, p.Stockproduct))
                .ToListAsync();

            return Results.Ok(productosTodo);
        }).RequireAuthorization(policy => policy.RequireRole("User", "Admin", "Super Admin"));

        // GET /productos/inventario - Consulta paginada defensiva inmune a URLs mal formadas
        group.MapGet("/inventario", async (InventoryDbContext db, HttpRequest request) =>
        {
            const int pageSize = 5; // Requerimiento estricto del negocio: 5 elementos por bloque
            int currentPage = 1;

            // Interceptamos la query string de forma segura como cadena de texto plano
            var pageQuery = request.Query["page"].ToString();

            // Programación defensiva contra cadenas vacías, nulos o cadenas maliciosas (ej: ?page=texto)
            if (!string.IsNullOrWhiteSpace(pageQuery) && int.TryParse(pageQuery, out int parsedPage) && parsedPage > 0)
            {
                currentPage = parsedPage;
            }

            // Conteo optimizado mediante la base de datos para construir la metadata de paginación del Front
            int totalItems = await db.Tbproducts.CountAsync(p => p.Isactive);

            if (totalItems == 0) // Cortocircuito lógico si el inventario está vacío, evitando procesamiento innecesario
            {
                return Results.Ok(new { PaginaActual = 1, TamanoPagina = pageSize, TotalItems = 0, TotalPaginas = 0, TienePaginaAnterior = false, TienePaginaSiguiente = false, Resultados = new List<object>() });
            }

            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            if (currentPage > totalPages) currentPage = totalPages; // Auto-corrección si se solicita una página fuera de rango

            // Paginación eficiente ejecutada directamente en el servidor PostgreSQL (Usa OFFSET y LIMIT internamente)
            var productosPaginados = await db.Tbproducts
                .Where(p => p.Isactive)
                .OrderBy(p => p.Idproduct) // Orden obligatorio para asegurar la consistencia determinista de las páginas
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new { p.Idproduct, p.Nameproduct, p.Stockproduct }) // Proyección de DTO para no exponer columnas técnicas
                .ToListAsync();

            return Results.Ok(new { PaginaActual = currentPage, TamanoPagina = pageSize, TotalItems = totalItems, TotalPaginas = totalPages, TienePaginaAnterior = currentPage > 1, TienePaginaSiguiente = currentPage < totalPages, Resultados = productosPaginados });
        }).RequireAuthorization(policy => policy.RequireRole("User", "Admin", "Super Admin"));

        // POST /productos - Creación de productos registrando auditoría en la columna 'lastmodifieduserid'
        group.MapPost("/", async (CreateProductRequest request, InventoryDbContext db, ClaimsPrincipal principal) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Results.BadRequest(new { Mensaje = "El nombre del producto es obligatorio." });
            }

            if (request.InitialStock < 0)
            {
                return Results.BadRequest(new { Mensaje = "El stock inicial no puede ser negativo." });
            }

            // Identificación en el contexto de Claims de quién está ingresando el nuevo producto
            var userUsername = principal.FindFirst(ClaimTypes.Name)?.Value;
            var usuarioLogueado = await db.Set<Tbuser>().FirstOrDefaultAsync(u => u.Username == userUsername);

            if (usuarioLogueado == null) return Results.Json(new { Mensaje = "Usuario no encontrado." }, statusCode: 401);

            var productoExistente = await db.Tbproducts.AnyAsync(p => p.Nameproduct.ToLower() == request.Name.ToLower());
            if (productoExistente) return Results.BadRequest(new { Mensaje = "Ya existe un producto registrado con ese nombre." });

            var nuevoProducto = new Tbproduct
            {
                Nameproduct = request.Name,
                Stockproduct = request.InitialStock,
                Isactive = true, // Columna de activación lógica requerida por migración
                Lastmodifieduserid = usuarioLogueado.Iduser // Satisface la restricción NOT NULL capturando al creador
            };

            db.Tbproducts.Add(nuevoProducto);
            await db.SaveChangesAsync();

            return Results.Created($"/productos/{nuevoProducto.Idproduct}", new { Mensaje = "Producto añadido exitosamente.", IdProducto = nuevoProducto.Idproduct, Nombre = nuevoProducto.Nameproduct, Stock = nuevoProducto.Stockproduct, CreadoPor = usuarioLogueado.Username });
        }).RequireAuthorization(policy => policy.RequireRole("Admin", "Super Admin"));

        // PATCH /productos/status - Borrado lógico (activación/desactivación) de recursos de inventario
        group.MapPatch("/status", async (ToggleProductStatusRequest request, InventoryDbContext db, ClaimsPrincipal principal) =>
        {
            var adminUsername = principal.FindFirst(ClaimTypes.Name)?.Value;
            var adminUser = await db.Set<Tbuser>().FirstOrDefaultAsync(u => u.Username == adminUsername);

            if (adminUser == null) return Results.Json(new { Mensaje = "Usuario no autorizado." }, statusCode: 401);

            var producto = await db.Tbproducts.FirstOrDefaultAsync(p => p.Idproduct == request.ProductId);
            if (producto == null) return Results.NotFound(new { Mensaje = "El producto especificado no existe." });

            if (producto.Isactive == request.IsActive)
            {
                return Results.BadRequest(new { Mensaje = $"El producto ya se encuentra {(producto.Isactive ? "activo" : "inactivo")}." });
            }

            // Aplicamos mutación parcial de estado guardando al último auditor responsable
            producto.Isactive = request.IsActive;
            producto.Lastmodifieduserid = adminUser.Iduser;

            await db.SaveChangesAsync();
            return Results.Ok(new { Mensaje = $"Producto {(producto.Isactive ? "activado" : "desactivado")} exitosamente.", IdProducto = producto.Idproduct, Nombre = producto.Nameproduct, NuevoEstado = producto.Isactive ? "Activo" : "Inactivo", ModificadoPor = adminUser.Username });
        }).RequireAuthorization(policy => policy.RequireRole("Admin", "Super Admin"));

        // POST /productos/movimiento - Registro transaccional de kárdex (Entradas y Salidas de inventario)
        group.MapPost("/movimiento", async (MovimientoRequest movimiento, InventoryDbContext db) =>
        {
            // Mapeo seguro del tipo de movimiento enviado por el Frontend
            int movementTypeId = movimiento.Type.Equals("Entry", StringComparison.OrdinalIgnoreCase) ? 1 :
                                 movimiento.Type.Equals("Exit", StringComparison.OrdinalIgnoreCase) ? 2 : 0;

            if (movementTypeId == 0) return Results.BadRequest(new { Mensaje = "Tipo de movimiento inválido." });

            var producto = await db.Tbproducts.FirstOrDefaultAsync(p => p.Idproduct == movimiento.ProductId);
            if (producto == null) return Results.NotFound(new { Mensaje = "Producto no encontrado." });

            if (movementTypeId == 1)
            {
                producto.Stockproduct += movimiento.Quantity;
            }
            else // Control estricto de existencias físicas para prevenir el desbordamiento de stock negativo
            {
                if (producto.Stockproduct < movimiento.Quantity)
                    return Results.BadRequest(new { Mensaje = $"Stock insuficiente. Stock disponible: {producto.Stockproduct}" });

                producto.Stockproduct -= movimiento.Quantity;
            }

            // Creamos el registro del kárdex histórico mapeando las zonas horarias compatibles con PostgreSQL
            var nuevoMovimiento = new Tbproductsmovement
            {
                Productid = movimiento.ProductId,
                Movementstypeid = movementTypeId,
                Quantity = movimiento.Quantity,
                Movementdate = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified)
            };

            db.Tbproductsmovements.Add(nuevoMovimiento);
            await db.SaveChangesAsync();

            return Results.Ok(new { Mensaje = "Movimiento registrado.", Producto = producto.Nameproduct, StockActualizado = producto.Stockproduct });
        }).RequireAuthorization(policy => policy.RequireRole("User", "Admin", "Super Admin"));
    }
}
