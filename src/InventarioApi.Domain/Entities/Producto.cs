namespace InventarioApi.Domain.Entities;

public class Producto
{
    public Guid Id { get; private set; }
    public string Nombre { get; private set; }
    public string Sku { get; private set; }
    public decimal Precio { get; private set; }
    public int Stock { get; private set; }
    public Guid CategoriaId { get; private set; }
    public Guid SedeId { get; private set; }

    public Producto(string nombre, string sku, decimal precio, int stock, Guid categoriaId, Guid sedeId)
    {
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("El nombre es obligatorio.");
        if (precio < 0) throw new ArgumentException("El precio no puede ser negativo.");
        if (stock < 0) throw new ArgumentException("El stock inicial no puede ser negativo.");

        Id = Guid.NewGuid();
        Nombre = nombre;
        Sku = sku;
        Precio = precio;
        Stock = stock;
        CategoriaId = categoriaId;
        SedeId = sedeId;
    }

    public void ActualizarInformacion(string nombre, decimal precio, int stock, Guid categoriaId, Guid sedeId)
    {
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("El nombre es obligatorio.");
        if (precio < 0) throw new ArgumentException("El precio no puede ser negativo.");

        Nombre = nombre;
        Precio = precio;
        Stock = stock;
        CategoriaId = categoriaId;
        SedeId = sedeId;
    }
}
