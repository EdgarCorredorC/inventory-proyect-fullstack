namespace InventoryAPI.DTOs;
public record MovimientoRequest(int ProductId, int Quantity, string Type);
public record CreateProductRequest(string Name, int InitialStock);
public record ToggleProductStatusRequest(int ProductId, bool IsActive);
public record ProductSelectorResponse(int Idproduct, string Nameproduct, int Stockproduct);