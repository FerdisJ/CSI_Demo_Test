using CSI_Demo_Test.Domain.Entities;

namespace CSI_Demo_Test.Domain.Interfaces;

public interface IPedidoRepository
{
    Task<List<Pedido>> GetAllAsync();

    Task<Pedido?> GetByIdAsync(int id);

    Task AddAsync(Pedido pedido);

    Task SaveChangesAsync();
}