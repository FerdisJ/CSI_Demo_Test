using CSI_Demo_Test.Domain.Entities;
using CSI_Demo_Test.Domain.Interfaces;

namespace CSI_Demo_Test.Application.Services;

public class ProductoService
{
    private readonly IProductoRepository _productoRepository;

    public ProductoService(IProductoRepository productoRepository)
    {
        _productoRepository = productoRepository;
    }

    public async Task<List<Producto>> ObtenerTodosAsync()
    {
        return await _productoRepository.GetAllAsync();
    }
}