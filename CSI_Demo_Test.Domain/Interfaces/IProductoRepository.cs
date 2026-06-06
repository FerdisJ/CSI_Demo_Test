using CSI_Demo_Test.Domain.Entities;

namespace CSI_Demo_Test.Domain.Interfaces;

public interface IProductoRepository
{
    Task<List<Producto>> GetAllAsync();

    Task<Producto?> GetByIdAsync(int id);

    Task SaveChangesAsync();
}