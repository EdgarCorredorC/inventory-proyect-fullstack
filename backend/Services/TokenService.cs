using InventoryApi.Models;
using InventoryAPI.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace InventoryAPI.Services;

public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;

    // Inyección de dependencias para acceder de forma segura a los secretos de appsettings.json
    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerarToken(Tbuser usuario, string nombreRol)
    {
        // Recuperamos la clave secreta firmada desde la configuración del entorno corporativo
        var jwtSecretKey = _configuration["Jwt:SecretKey"]
            ?? throw new InvalidOperationException("JWT SecretKey no está configurada.");
        var keyBytes = Encoding.UTF8.GetBytes(jwtSecretKey);

        // Identidad del Token (Claims): Información del usuario incrustada criptográficamente en el payload
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Iduser.ToString()), // ID de base de datos útil para auditorías
            new Claim(ClaimTypes.Name, usuario.Username),
            new Claim(ClaimTypes.Role, nombreRol) // Rol dinámico mapeado desde PostgreSQL para autorización basada en roles (RBAC)
        };

        // Descriptor del Token: Define el ciclo de vida, emisores autorizados y el algoritmo de firma digital
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(8), // Duración estándar de sesión laboral para mitigar riesgos de secuestro de token
            Issuer = _configuration["Jwt:Issuer"],
            Audience = _configuration["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256Signature)
        };

        // Factoría nativa de .NET para procesar, serializar y firmar digitalmente la estructura final del JWT
        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
