namespace InventarioApi.Application.DTOs;

public record CrearProductoRequest(string Nombre, string Sku, decimal Precio, int Stock, Guid CategoriaId, Guid SedeId);
public record ActualizarProductoRequest(string Nombre, decimal Precio, int Stock, Guid CategoriaId, Guid SedeId);
public record ProductoResponse(Guid Id, string Nombre, string Sku, decimal Precio, int Stock, Guid CategoriaId, Guid SedeId);