using InventarioApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventarioApi.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Producto> Productos => Set<Producto>();
}
