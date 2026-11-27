using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxp;

public class OrdenCompraPartida : EntidadBase
{
    public int OrdenCompraId { get; private set; }
    public int NumeroLinea { get; private set; }
    public string? ClaveProducto { get; private set; }
    public string Descripcion { get; private set; } = string.Empty;
    public decimal CantidadOrdenada { get; private set; }
    public decimal CantidadRecibida { get; private set; }
    public decimal PrecioUnitario { get; private set; }
    public string UnidadMedida { get; private set; } = string.Empty;

    public OrdenCompra OrdenCompra { get; private set; } = null!;

    public OrdenCompraPartida(
        int ordenCompraId,
        int numeroLinea,
        string descripcion,
        decimal cantidadOrdenada,
        decimal precioUnitario,
        string unidadMedida,
        string? claveProducto = null)
    {
        OrdenCompraId = GuardiaDominio.IdNumerico(ordenCompraId, nameof(ordenCompraId));
        NumeroLinea = GuardiaDominio.MayorACero(numeroLinea, nameof(numeroLinea));
        Descripcion = GuardiaDominio.NoEsNullOVacio(descripcion, nameof(descripcion));
        if (cantidadOrdenada <= 0)
            throw new ArgumentException("La cantidad ordenada debe ser mayor a cero.", nameof(cantidadOrdenada));
        CantidadOrdenada = cantidadOrdenada;
        if (precioUnitario < 0)
            throw new ArgumentException("El precio unitario no puede ser negativo.", nameof(precioUnitario));
        PrecioUnitario = precioUnitario;
        UnidadMedida = GuardiaDominio.NoEsNullOVacio(unidadMedida, nameof(unidadMedida));
        ClaveProducto = GuardiaDominio.NormalizarString(claveProducto, nameof(claveProducto));
    }

    /// <summary>Acumula una recepción parcial sin rebasar la cantidad ordenada.</summary>
    public void RegistrarRecepcion(decimal cantidad)
    {
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad recibida debe ser mayor a cero.", nameof(cantidad));
        if (CantidadRecibida + cantidad > CantidadOrdenada)
            throw new InvalidOperationException("La recepción supera la cantidad pendiente de la partida.");
        CantidadRecibida += cantidad;
    }

    public decimal Pendiente => CantidadOrdenada - CantidadRecibida;

    public decimal ImporteOrdenado => CantidadOrdenada * PrecioUnitario;
}