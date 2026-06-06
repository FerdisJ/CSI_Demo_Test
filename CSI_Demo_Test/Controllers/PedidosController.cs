using CSI_Demo_Test.Application.DTOs;
using CSI_Demo_Test.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CSI_Demo_Test.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly PedidoService _pedidoService;

    public PedidosController(PedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var pedidos = await _pedidoService.ObtenerTodosAsync();

        return Ok(pedidos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var pedido = await _pedidoService.ObtenerPorIdAsync(id);

        if (pedido == null)
        {
            return NotFound($"No existe el pedido con id {id}");
        }

        return Ok(pedido);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(CrearPedidoDto dto)
    {
        await _pedidoService.CrearPedidoAsync(dto);

        return Ok("Pedido creado");
    }
}