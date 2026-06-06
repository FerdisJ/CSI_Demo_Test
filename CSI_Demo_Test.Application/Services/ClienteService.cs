using CSI_Demo_Test.Domain.Entities;
using CSI_Demo_Test.Domain.Interfaces;

namespace CSI_Demo_Test.Application.Services;

public class ClienteService
{
    private readonly IClienteRepository _clienteRepository;

    public ClienteService(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<List<Cliente>> ObtenerTodosAsync()
    {
        return await _clienteRepository.GetAllAsync();
    }
}