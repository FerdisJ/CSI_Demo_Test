using System.Text.Json.Serialization;

namespace CSI_Demo_Test.Domain.Entities;

public class LineaPedido
{
    public int Id { get; set; }

    public int PedidoId { get; set; }

    public int ProductoId { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    [JsonIgnore]
    public Pedido Pedido { get; set; } = null!;
}