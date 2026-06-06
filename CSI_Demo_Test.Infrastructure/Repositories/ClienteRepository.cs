using CSI_Demo_Test.Domain.Entities;
using CSI_Demo_Test.Domain.Interfaces;
using CSI_Demo_Test.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CSI_Demo_Test.Infrastructure.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly PraxisDbContext _context;

    public ClienteRepository(PraxisDbContext context)
    {
        _context = context;
    }

    public async Task<List<Cliente>> GetAllAsync()
    {
        return await _context.Clientes.ToListAsync();
    }
}