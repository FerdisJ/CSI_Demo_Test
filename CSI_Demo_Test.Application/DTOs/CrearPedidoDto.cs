namespace CSI_Demo_Test.Application.DTOs;

public class CrearPedidoDto
{
    public int ClienteId { get; set; }

    public List<CrearLineaPedidoDto> Lineas { get; set; } = [];
}