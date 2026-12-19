using InventarioApi.Application.DTOs;
using InventarioApi.Domain.Entities;
using InventarioApi.Domain.Interfaces;

namespace InventarioApi.Application.Services;

public interface IProductoService
{
    Task<IEnumerable<ProductoResponse>> ObtenerTodosAsync();
    Task<ProductoResponse> CrearAsync(CrearProductoRequest request);
    Task<bool> ActualizarAsync(Guid id, ActualizarProductoRequest request);
    Task<bool> EliminarAsync(Guid id);
}

public class ProductoService(IRepository<Producto> repository) : IProductoService
{
    public async Task<IEnumerable<ProductoResponse>> ObtenerTodosAsync()
    {
        var productos = await repository.GetAllAsync();
        return productos.Select(p => new ProductoResponse(p.Id, p.Nombre, p.Sku, p.Precio, p.Stock, p.CategoriaId, p.SedeId));
    }

    public async Task<ProductoResponse> CrearAsync(CrearProductoRequest request)
    {
        var producto = new Producto(request.Nombre, request.Sku, request.Precio, request.Stock, request.CategoriaId, request.SedeId);
        await repository.AddAsync(producto);
        return new ProductoResponse(producto.Id, producto.Nombre, producto.Sku, producto.Precio, producto.Stock, producto.CategoriaId, producto.SedeId);
    }

    public async Task<bool> ActualizarAsync(Guid id, ActualizarProductoRequest request)
    {
        var producto = await repository.GetByIdAsync(id);
        if (producto is null) return false;

        producto.ActualizarInformacion(request.Nombre, request.Precio, request.Stock, request.CategoriaId, request.SedeId);
        await repository.UpdateAsync(producto);
        return true;
    }

    public async Task<bool> EliminarAsync(Guid id)
    {
        var producto = await repository.GetByIdAsync(id);
        if (producto is null) return false;

        await repository.DeleteAsync(id);
        return true;
    }
}
