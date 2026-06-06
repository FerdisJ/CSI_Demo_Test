namespace CSI_Demo_Test.Domain.Entities;

public class MovimientoStock
{
    public int Id { get; set; }

    public int ProductoId { get; set; }

    public int TipoMovimientoId { get; set; }

    public DateTime Fecha { get; set; }

    public int Cantidad { get; set; }
}