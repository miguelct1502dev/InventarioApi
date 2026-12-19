using InventarioApi.Application.DTOs;
using InventarioApi.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inventario.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController(IProductoService productoService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await productoService.ObtenerTodosAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CrearProductoRequest request)
    {
        var creado = await productoService.CrearAsync(request);
        return CreatedAtAction(nameof(GetAll), new { id = creado.Id }, creado);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] ActualizarProductoRequest request)
    {
        var actualizado = await productoService.ActualizarAsync(id, request);
        return actualizado ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var eliminado = await productoService.EliminarAsync(id);
        return eliminado ? NoContent() : NotFound();
    }
}
