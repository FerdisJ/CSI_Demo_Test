using CSI_Demo_Test.Application.DTOs;
using CSI_Demo_Test.Domain.Entities;
using CSI_Demo_Test.Domain.Interfaces;

namespace CSI_Demo_Test.Application.Services;

public class PedidoService
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IProductoRepository _productoRepository;
    private readonly IMovimientoStockRepository _movimientoStockRepository;

    public PedidoService(
        IPedidoRepository pedidoRepository,
        IProductoRepository productoRepository,
        IMovimientoStockRepository movimientoStockRepository)
    {
        _pedidoRepository = pedidoRepository;
        _productoRepository = productoRepository;
        _movimientoStockRepository = movimientoStockRepository;
    }

    public async Task<List<PedidoDto>> ObtenerTodosAsync()
    {
        var pedidos = await _pedidoRepository.GetAllAsync();

        return pedidos.Select(p => new PedidoDto
        {
            Id = p.Id,
            ClienteId = p.ClienteId,
            Fecha = p.Fecha,

            Lineas = p.LineasPedido.Select(l => new LineaPedidoDto
            {
                ProductoId = l.ProductoId,
                Cantidad = l.Cantidad,
                PrecioUnitario = l.PrecioUnitario
            }).ToList()

        }).ToList();
    }

    public async Task<PedidoDto?> ObtenerPorIdAsync(int id)
    {
        var pedido = await _pedidoRepository.GetByIdAsync(id);

        if (pedido == null)
        {
            return null;
        }

        return new PedidoDto
        {
            Id = pedido.Id,
            ClienteId = pedido.ClienteId,
            Fecha = pedido.Fecha,

            Lineas = pedido.LineasPedido.Select(l => new LineaPedidoDto
            {
                ProductoId = l.ProductoId,
                Cantidad = l.Cantidad,
                PrecioUnitario = l.PrecioUnitario
            }).ToList()
        };
    }

    public async Task CrearPedidoAsync(CrearPedidoDto dto)
    {
        var pedido = new Pedido
        {
            ClienteId = dto.ClienteId,
            EstadoPedidoId = 1,
            Fecha = DateTime.Now
        };

        foreach (var lineaDto in dto.Lineas)
        {
            var producto = await _productoRepository
                .GetByIdAsync(lineaDto.ProductoId);

            if (producto == null)
            {
                throw new Exception(
                    $"Producto {lineaDto.ProductoId} no encontrado");
            }

            if (producto.StockActual < lineaDto.Cantidad)
            {
                throw new Exception(
                    $"No hay stock suficiente para {producto.Nombre}");
            }

            producto.StockActual -= lineaDto.Cantidad;

            pedido.LineasPedido.Add(
                new LineaPedido
                {
                    ProductoId = producto.Id,
                    Cantidad = lineaDto.Cantidad,
                    PrecioUnitario = producto.Precio
                });

            await _movimientoStockRepository.AddAsync(
                new MovimientoStock
                {
                    ProductoId = producto.Id,
                    TipoMovimientoId = 2,
                    Fecha = DateTime.Now,
                    Cantidad = lineaDto.Cantidad
                });
        }

        await _pedidoRepository.AddAsync(pedido);

        await _pedidoRepository.SaveChangesAsync();

        await _productoRepository.SaveChangesAsync();
    }
}