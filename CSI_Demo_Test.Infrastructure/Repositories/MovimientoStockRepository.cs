using CSI_Demo_Test.Domain.Entities;
using CSI_Demo_Test.Domain.Interfaces;
using CSI_Demo_Test.Infrastructure.Persistence;

namespace CSI_Demo_Test.Infrastructure.Repositories;

public class MovimientoStockRepository : IMovimientoStockRepository
{
    private readonly PraxisDbContext _context;

    public MovimientoStockRepository(PraxisDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(MovimientoStock movimiento)
    {
        await _context.MovimientosStock.AddAsync(movimiento);
    }
}