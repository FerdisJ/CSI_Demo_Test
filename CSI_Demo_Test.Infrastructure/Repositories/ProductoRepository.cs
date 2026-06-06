using CSI_Demo_Test.Domain.Entities;
using CSI_Demo_Test.Domain.Interfaces;
using CSI_Demo_Test.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CSI_Demo_Test.Infrastructure.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly PraxisDbContext _context;

    public ProductoRepository(PraxisDbContext context)
    {
        _context = context;
    }

    public async Task<List<Producto>> GetAllAsync()
    {
        return await _context.Productos.ToListAsync();
    }

    public async Task<Producto?> GetByIdAsync(int id)
    {
        return await _context.Productos
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}