using CSI_Demo_Test.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CSI_Demo_Test.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly ClienteService _clienteService;

    public ClientesController(ClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var clientes = await _clienteService.ObtenerTodosAsync();

        return Ok(clientes);
    }
}