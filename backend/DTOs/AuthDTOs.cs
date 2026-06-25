namespace InventoryAPI.DTOs;
public record LoginRequest(string user, string pass);
public record RegisterRequest(string user, string pass);
public record ChangeRoleRequest(int userId, int newRoleId);
public record UserDto(string username, string role);
public record LoginResponse(string token, UserDto user);
