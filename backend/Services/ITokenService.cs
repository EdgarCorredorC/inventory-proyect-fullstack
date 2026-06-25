using InventoryApi.Models;
using InventoryAPI.Models;

namespace InventoryAPI.Services;
public interface ITokenService
{
    string GenerarToken(Tbuser usuario, string nombreRol);
}
