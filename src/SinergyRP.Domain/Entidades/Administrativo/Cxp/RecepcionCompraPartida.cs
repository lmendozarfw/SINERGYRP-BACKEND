using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxp;

public class RecepcionCompraPartida : EntidadBase
{
    public int RecepcionCompraId { get; private set; }
    public int OrdenCompraPartidaId { get; private set; }
    public decimal CantidadRecibida { get; private set; }

    public RecepcionCompra RecepcionCompra { get; private set; } = null!;
    public OrdenCompraPartida OrdenCompraPartida { get; private set; } = null!;

    public RecepcionCompraPartida(int recepcionCompraId, int ordenCompraPartidaId, decimal cantidadRecibida)
    {
        RecepcionCompraId = GuardiaDominio.IdNumerico(recepcionCompraId, nameof(recepcionCompraId));
        OrdenCompraPartidaId = GuardiaDominio.MayorACero(ordenCompraPartidaId, nameof(ordenCompraPartidaId));
        if (cantidadRecibida <= 0)
            throw new ArgumentException("La cantidad recibida debe ser mayor a cero.", nameof(cantidadRecibida));
        CantidadRecibida = cantidadRecibida;
    }
}