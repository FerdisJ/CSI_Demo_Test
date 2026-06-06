using CSI_Demo_Test.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CSI_Demo_Test.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly ProductoService _productoService;

    public ProductosController(
        ProductoService productoService)
    {
        _productoService = productoService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var productos =
            await _productoService.ObtenerTodosAsync();

        return Ok(productos);
    }
}