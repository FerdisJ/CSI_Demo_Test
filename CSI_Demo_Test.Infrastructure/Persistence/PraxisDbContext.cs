using CSI_Demo_Test.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CSI_Demo_Test.Infrastructure.Persistence;

public class PraxisDbContext : DbContext
{
    public PraxisDbContext(DbContextOptions<PraxisDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();

    public DbSet<Producto> Productos => Set<Producto>();

    public DbSet<Pedido> Pedidos => Set<Pedido>();

    public DbSet<LineaPedido> LineasPedido => Set<LineaPedido>();

    public DbSet<MovimientoStock> MovimientosStock => Set<MovimientoStock>();
}