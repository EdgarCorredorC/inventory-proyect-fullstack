using BCrypt.Net;
using InventoryApi.Models;
using InventoryAPI.DTOs;
using InventoryAPI.Models;
using InventoryAPI.Services;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace InventoryAPI.Endpoints;

public static class AuthEndpoints
{
    // Método de extensión de C# que desacopla el enrutamiento del flujo principal del Program.cs
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth");

        // POST /auth/login - Autenticación y Carga Dinámica de Roles Relacionales
        group.MapPost("/login", async (LoginRequest request, InventoryDbContext db, ITokenService tokenService) =>
        {
            if (string.IsNullOrWhiteSpace(request.user) || string.IsNullOrWhiteSpace(request.pass))
            {
                return Results.BadRequest(new { Mensaje = "Usuario y contraseña son obligatorios." });
            }

            // Consulta asíncrona optimizada incluyendo la relación tbrol de forma dinámica para evitar consultas extras
            var usuario = await db.Set<Tbuser>()
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Username.ToLower() == request.user.ToLower());

            if (usuario == null || !usuario.Isactive)
            {
                return Results.Json(new { Mensaje = "Usuario inactivo o no encontrado." }, statusCode: 401);
            }

            // Verificación criptográfica segura contra el hash guardado en PostgreSQL
            if (!BCrypt.Net.BCrypt.Verify(request.pass, usuario.Passwordhash))
            {
                return Results.Json(new { Mensaje = "Credenciales incorrectas." }, statusCode: 401);
            }

            string nombreRol = usuario.Rol?.Rolname ?? "User";
            string token = tokenService.GenerarToken(usuario, nombreRol);

            // Retorno profesional estructurado DTO enviado de forma nativa como JSON al Frontend
            return Results.Ok(new LoginResponse(token, new UserDto(usuario.Username, nombreRol)));
        }).AllowAnonymous(); // Bypass de autenticación para que cualquiera pueda intentar loguearse

        // POST /auth/register - Endpoint público de auto-registro con validación de duplicados
        group.MapPost("/register", async (RegisterRequest request, InventoryDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(request.user) || string.IsNullOrWhiteSpace(request.pass))
            {
                return Results.BadRequest(new { Mensaje = "El usuario y la contraseña son obligatorios." });
            }

            if (request.pass.Length < 4) // Control mínimo de seguridad de datos de entrada
            {
                return Results.BadRequest(new { Mensaje = "La contraseña debe tener al menos 4 caracteres." });
            }

            // Validación de existencia previa en PostgreSQL ignorando mayúsculas/minúsculas de forma nativa
            var usuarioExistente = await db.Set<Tbuser>()
                .AnyAsync(u => u.Username.ToLower() == request.user.ToLower());

            if (usuarioExistente)
            {
                return Results.BadRequest(new { Mensaje = "El nombre de usuario ya está en uso." });
            }

            // Hashing automático de la contraseña del frontend con BCrypt
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.pass);

            // Creación de la entidad forzando los valores por defecto requeridos por las reglas del negocio
            var nuevoUsuario = new Tbuser
            {
                Username = request.user,
                Passwordhash = hashedPassword,
                RoleId = 1, // Por defecto: Rol User
                Isactive = true // Por defecto: Cuenta activa al crearse
            };

            db.Set<Tbuser>().Add(nuevoUsuario);
            await db.SaveChangesAsync(); // Persistencia atómica en PostgreSQL

            return Results.Created($"/auth/register/{nuevoUsuario.Iduser}", new { Mensaje = "Usuario registrado exitosamente.", Username = nuevoUsuario.Username });
        }).AllowAnonymous();

        // PUT /auth/change-role - Transición controlada de privilegios y tabla de auditoría (tbuserschanges)
        group.MapPut("/change-role", async (ChangeRoleRequest request, InventoryDbContext db, ClaimsPrincipal principal) =>
        {
            // Extracción segura del contexto del Token del administrador que ejecuta la acción
            var adminUsername = principal.FindFirst(ClaimTypes.Name)?.Value;
            if (string.IsNullOrEmpty(adminUsername))
            {
                return Results.Json(new { Mensaje = "No se pudo identificar el nombre de usuario del Super Admin en el token." }, statusCode: 401);
            }

            var adminUser = await db.Set<Tbuser>().FirstOrDefaultAsync(u => u.Username == adminUsername);
            if (adminUser == null)
            {
                return Results.Json(new { Mensaje = "El Super Admin autenticado no existe en la base de datos." }, statusCode: 401);
            }

            // Regla de Negocio: Validar que la transición de roles solicitada sea únicamente entre User (1) y Admin (2)
            if (request.newRoleId != 1 && request.newRoleId != 2)
            {
                return Results.BadRequest(new { Mensaje = "Esta API solo permite cambiar roles a User (1) o Admin (2)." });
            }

            var usuarioAEditar = await db.Set<Tbuser>().FirstOrDefaultAsync(u => u.Iduser == request.userId);
            if (usuarioAEditar == null)
            {
                return Results.NotFound(new { Mensaje = "El usuario especificado no existe." });
            }

            if (usuarioAEditar.RoleId != 1 && usuarioAEditar.RoleId != 2)
            {
                return Results.BadRequest(new { Mensaje = "El usuario seleccionado no tiene un rol elegible (1 o 2) para este cambio." });
            }

            if (usuarioAEditar.RoleId == request.newRoleId)
            {
                return Results.BadRequest(new { Mensaje = $"El usuario ya posee el rol {request.newRoleId} solicitado." });
            }

            int previousRole = usuarioAEditar.RoleId;
            usuarioAEditar.RoleId = request.newRoleId; // Mutación del estado en memoria

            // Inserción en la tabla de historial de auditoría técnica tbuserschanges
            var cambioHistorial = new Tbuserchange
            {
                Changeduserid = usuarioAEditar.Iduser,
                Adminuserid = adminUser.Iduser,
                Previousroleid = previousRole,
                Newroleid = request.newRoleId,
                Changedate = DateTime.UtcNow // Garantiza consistencia horaria global
            };

            db.Set<Tbuserchange>().Add(cambioHistorial);
            await db.SaveChangesAsync(); // Se ejecuta en una transacción implícita. Si el historial falla, el rol no cambia.

            return Results.Ok(new { Mensaje = $"Rol actualizado exitosamente para el usuario {usuarioAEditar.Username}.", IdUsuario = usuarioAEditar.Iduser, RolAnterior = previousRole, RolNuevo = usuarioAEditar.RoleId });
        }).RequireAuthorization(policy => policy.RequireRole("Super Admin")); // Bloqueo estricto a nivel de Middleware corporativo
    }
}
