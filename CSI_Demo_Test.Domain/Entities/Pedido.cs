namespace CSI_Demo_Test.Domain.Entities;

public class Pedido
{
    public int Id { get; set; }

    public int ClienteId { get; set; }

    public int EstadoPedidoId { get; set; }

    public DateTime Fecha { get; set; }

    public List<LineaPedido> LineasPedido { get; set; } = [];
}