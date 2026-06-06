using CSI_Demo_Test.Domain.Entities;

namespace CSI_Demo_Test.Domain.Interfaces;

public interface IClienteRepository
{
    Task<List<Cliente>> GetAllAsync();
}