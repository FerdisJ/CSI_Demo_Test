using CSI_Demo_Test.Domain.Entities;
using CSI_Demo_Test.Domain.Interfaces;
using CSI_Demo_Test.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CSI_Demo_Test.Infrastructure.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly PraxisDbContext _context;

    public PedidoRepository(PraxisDbContext context)
    {
        _context = context;
    }

    public async Task<List<Pedido>> GetAllAsync()
    {
        return await _context.Pedidos
            .Include(p => p.LineasPedido)
            .ToListAsync();
    }

    public async Task<Pedido?> GetByIdAsync(int id)
    {
        return await _context.Pedidos
            .Include(p => p.LineasPedido)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddAsync(Pedido pedido)
    {
        await _context.Pedidos.AddAsync(pedido);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}