using System.Collections.ObjectModel;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Enumeraciones.Administrativo;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxp;

public class OrdenCompra : EntidadBase, ICreacionActualizacion, ICreacionActualizacionPor
{
    public int OrganizacionId { get; private set; }
    public int ProveedorId { get; private set; }
    public string Folio { get; private set; } = string.Empty;
    public TipoCompra TipoCompra { get; private set; }
    public EstadoOrdenCompra Estado { get; private set; }
    public DateOnly FechaOrden { get; private set; }
    public string Moneda { get; private set; } = "MXN";
    public decimal TipoCambio { get; private set; } = 1;
    public decimal MontoTotal { get; private set; }
    public string? Observaciones { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    public Organizacion Organizacion { get; private set; } = null!;
    public Proveedor Proveedor { get; private set; } = null!;

    private readonly Collection<OrdenCompraPartida> _partidas = new();
    public IReadOnlyCollection<OrdenCompraPartida> Partidas => _partidas;

    public OrdenCompra(
        int organizacionId,
        int proveedorId,
        string folio,
        TipoCompra tipoCompra,
        DateOnly fechaOrden,
        string moneda,
        decimal tipoCambio,
        int? creadoPorId)
    {
        OrganizacionId = GuardiaDominio.MayorACero(organizacionId, nameof(organizacionId));
        ProveedorId = GuardiaDominio.MayorACero(proveedorId, nameof(proveedorId));
        Folio = GuardiaDominio.NoEsNullOVacio(folio, nameof(folio));
        TipoCompra = GuardiaDominio.EstaEnEnum(tipoCompra, nameof(tipoCompra));
        FechaOrden = GuardiaDominio.NormalizarDateOnly(fechaOrden, nameof(fechaOrden));
        Moneda = GuardiaDominio.NoEsNullOVacio(moneda, nameof(moneda));
        if (tipoCambio <= 0)
            throw new ArgumentException("El tipo de cambio debe ser mayor a cero.", nameof(tipoCambio));
        TipoCambio = tipoCambio;
        Estado = EstadoOrdenCompra.Abierta;
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        FechaCreacion = DateTime.UtcNow;
    }

    /// <summary>Agrega una partida y recalcula el monto de la orden.</summary>
    public OrdenCompraPartida AgregarPartida(
        int numeroLinea,
        string descripcion,
        decimal cantidadOrdenada,
        decimal precioUnitario,
        string unidadMedida,
        string? claveProducto = null)
    {
        if (Estado is EstadoOrdenCompra.Cerrada or EstadoOrdenCompra.Cancelada)
            throw new InvalidOperationException("La orden de compra no admite partidas en su estado actual.");
        if (_partidas.Any(p => p.NumeroLinea == numeroLinea))
            throw new InvalidOperationException("El número de línea ya existe en la orden.");

        var partida = new OrdenCompraPartida(Id, numeroLinea, descripcion, cantidadOrdenada, precioUnitario, unidadMedida, claveProducto);
        _partidas.Add(partida);
        MontoTotal = _partidas.Sum(p => p.ImporteOrdenado);
        return partida;
    }

    /// <summary>Cierra la orden cuando todas las partidas están surtidas al 100%.</summary>
    public void EvaluarCierre(int? actualizadoPorId)
    {
        if (Estado != EstadoOrdenCompra.Abierta || _partidas.Count == 0)
            return;
        if (_partidas.All(p => p.CantidadRecibida >= p.CantidadOrdenada))
        {
            Estado = EstadoOrdenCompra.Cerrada;
            ActualizadoPorId = GuardiaDominio.IdNumerico(actualizadoPorId, nameof(actualizadoPorId));
            FechaActualizacion = DateTime.UtcNow;
        }
    }
}