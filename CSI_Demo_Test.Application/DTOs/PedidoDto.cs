namespace CSI_Demo_Test.Application.DTOs;

public class PedidoDto
{
    public int Id { get; set; }

    public int ClienteId { get; set; }

    public DateTime Fecha { get; set; }

    public List<LineaPedidoDto> Lineas { get; set; } = [];
}