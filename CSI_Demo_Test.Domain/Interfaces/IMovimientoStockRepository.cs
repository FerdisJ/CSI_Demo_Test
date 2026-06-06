using CSI_Demo_Test.Domain.Entities;

namespace CSI_Demo_Test.Domain.Interfaces;

public interface IMovimientoStockRepository
{
    Task AddAsync(MovimientoStock movimiento);
}