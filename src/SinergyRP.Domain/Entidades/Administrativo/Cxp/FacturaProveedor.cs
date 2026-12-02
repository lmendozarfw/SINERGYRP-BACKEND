using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Enumeraciones.Administrativo;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxp;

public class FacturaProveedor : EntidadBase, ICreacionActualizacion, ICreacionActualizacionPor
{
    public int OrganizacionId { get; private set; }
    public int ProveedorId { get; private set; }
    public int? OrdenCompraId { get; private set; }
    public int? RecepcionCompraId { get; private set; }
    public string Uuid { get; private set; } = string.Empty;
    public string? Serie { get; private set; }
    public string Folio { get; private set; } = string.Empty;
    public DateOnly FechaFactura { get; private set; }
    public DateOnly? FechaVencimiento { get; private set; }
    public decimal Subtotal { get; private set; }
    public decimal Iva { get; private set; }
    public decimal Total { get; private set; }
    public decimal SaldoPendiente { get; private set; }
    public string Moneda { get; private set; } = "MXN";
    public decimal TipoCambio { get; private set; } = 1;
    public string? RutaArchivoPdf { get; private set; }
    public string? RutaArchivoXml { get; private set; }
    public EstadoFacturaProveedor Estado { get; private set; }
    public DateOnly? FechaTentativaPago { get; private set; }
    public DateOnly? FechaRealPago { get; private set; }
    public string? FolioValeRecepcionParcial { get; private set; }
    public int? UnidadNegocioId { get; private set; }
    public int? MonedaId { get; private set; }
    public decimal Descuento { get; private set; }
    public decimal ImpuestosRetenidos { get; private set; }
    public decimal? TotalMonedaBase { get; private set; }
    public string? ReferenciaProveedor { get; private set; }
    public DateOnly? FechaRecepcion { get; private set; }
    public string? RfcEmisorCfdi { get; private set; }
    public string? RfcReceptorCfdi { get; private set; }
    public string? EstadoValidacionCfdi { get; private set; }
    public string? Origen { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    public Organizacion Organizacion { get; private set; } = null!;
    public Proveedor Proveedor { get; private set; } = null!;
    public OrdenCompra? OrdenCompra { get; private set; }
    public RecepcionCompra? RecepcionCompra { get; private set; }

    public FacturaProveedor(
        int organizacionId,
        int proveedorId,
        string uuid,
        string folio,
        DateOnly fechaFactura,
        decimal subtotal,
        decimal iva,
        decimal total,
        string moneda,
        decimal tipoCambio,
        int? ordenCompraId,
        int? recepcionCompraId,
        int? creadoPorId)
    {
        OrganizacionId = GuardiaDominio.MayorACero(organizacionId, nameof(organizacionId));
        ProveedorId = GuardiaDominio.MayorACero(proveedorId, nameof(proveedorId));
        Uuid = GuardiaDominio.NoEsNullOVacio(uuid, nameof(uuid));
        Folio = GuardiaDominio.NoEsNullOVacio(folio, nameof(folio));
        FechaFactura = GuardiaDominio.NormalizarDateOnly(fechaFactura, nameof(fechaFactura));
        if (subtotal < 0 || iva < 0 || total < 0)
            throw new ArgumentException("Los importes de la factura no pueden ser negativos.");
        Subtotal = subtotal;
        Iva = iva;
        Total = total;
        SaldoPendiente = total;
        Moneda = GuardiaDominio.NoEsNullOVacio(moneda, nameof(moneda));
        if (tipoCambio <= 0)
            throw new ArgumentException("El tipo de cambio debe ser mayor a cero.", nameof(tipoCambio));
        TipoCambio = tipoCambio;
        OrdenCompraId = ordenCompraId is null or <= 0 ? null : ordenCompraId;
        RecepcionCompraId = recepcionCompraId is null or <= 0 ? null : recepcionCompraId;
        Estado = EstadoFacturaProveedor.Capturada;
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        FechaCreacion = DateTime.UtcNow;
    }

    /// <summary>Completa datos de control de la factura recién capturada.</summary>
    public void CompletarCaptura(DateOnly? fechaVencimiento, DateOnly fechaTentativaPago, string? rutaPdf, string? rutaXml, string? folioVale)
    {
        FechaVencimiento = GuardiaDominio.NormalizarDateOnly(fechaVencimiento, nameof(fechaVencimiento));
        FechaTentativaPago = GuardiaDominio.NormalizarDateOnly(fechaTentativaPago, nameof(fechaTentativaPago));
        RutaArchivoPdf = GuardiaDominio.NormalizarString(rutaPdf, nameof(rutaPdf));
        RutaArchivoXml = GuardiaDominio.NormalizarString(rutaXml, nameof(rutaXml));
        FolioValeRecepcionParcial = GuardiaDominio.NormalizarString(folioVale, nameof(folioVale));
    }

    public void CompletarFiscal(
        int? unidadNegocioId, int? monedaId, decimal descuento, decimal impuestosRetenidos,
        decimal? totalMonedaBase, string? referenciaProveedor, DateOnly? fechaRecepcion,
        string? rfcEmisor, string? rfcReceptor, string? estadoValidacion, string? origen)
    {
        UnidadNegocioId = GuardiaDominio.NormalizarIdOpcional(unidadNegocioId, nameof(unidadNegocioId));
        MonedaId = GuardiaDominio.NormalizarIdOpcional(monedaId, nameof(monedaId));
        Descuento = descuento;
        ImpuestosRetenidos = impuestosRetenidos;
        TotalMonedaBase = totalMonedaBase;
        ReferenciaProveedor = GuardiaDominio.NormalizarString(referenciaProveedor, nameof(referenciaProveedor));
        FechaRecepcion = GuardiaDominio.NormalizarDateOnly(fechaRecepcion, nameof(fechaRecepcion));
        RfcEmisorCfdi = GuardiaDominio.NormalizarString(rfcEmisor, nameof(rfcEmisor));
        RfcReceptorCfdi = GuardiaDominio.NormalizarString(rfcReceptor, nameof(rfcReceptor));
        EstadoValidacionCfdi = GuardiaDominio.NormalizarString(estadoValidacion, nameof(estadoValidacion));
        Origen = GuardiaDominio.NormalizarString(origen, nameof(origen));
    }

    public void MarcarValidada(int actualizadoPorId) => CambiarEstado(EstadoFacturaProveedor.Validada, actualizadoPorId);

    public void Rechazar(int actualizadoPorId)
    {
        if (Estado is EstadoFacturaProveedor.Pagada or EstadoFacturaProveedor.PagadaParcial)
            throw new InvalidOperationException("Una factura con pagos aplicados no puede rechazarse.");
        CambiarEstado(EstadoFacturaProveedor.Rechazada, actualizadoPorId);
    }

    public void MarcarProgramada(DateOnly fechaTentativaPago, int actualizadoPorId)
    {
        if (Estado is not (EstadoFacturaProveedor.Validada or EstadoFacturaProveedor.Programada or EstadoFacturaProveedor.PagadaParcial))
            throw new InvalidOperationException("Solo una factura validada puede programarse para pago.");
        FechaTentativaPago = GuardiaDominio.NormalizarDateOnly(fechaTentativaPago, nameof(fechaTentativaPago));
        if (Estado != EstadoFacturaProveedor.PagadaParcial)
            Estado = EstadoFacturaProveedor.Programada;
        Tocar(actualizadoPorId);
    }

    /// <summary>Aplica un pago y actualiza saldo, estado y fecha real cuando queda liquidada.</summary>
    public void AplicarPago(decimal monto, DateOnly fechaPago, int actualizadoPorId)
    {
        if (Estado is EstadoFacturaProveedor.Rechazada or EstadoFacturaProveedor.Cancelada or EstadoFacturaProveedor.Capturada)
            throw new InvalidOperationException("La factura no está en un estado pagable.");
        if (monto <= 0 || monto > SaldoPendiente)
            throw new ArgumentException("El monto aplicado debe ser mayor a cero y no puede exceder el saldo.", nameof(monto));

        SaldoPendiente -= monto;
        if (SaldoPendiente == 0)
        {
            Estado = EstadoFacturaProveedor.Pagada;
            FechaRealPago = GuardiaDominio.NormalizarDateOnly(fechaPago, nameof(fechaPago));
        }
        else
        {
            Estado = EstadoFacturaProveedor.PagadaParcial;
        }
        Tocar(actualizadoPorId);
    }

    private void CambiarEstado(EstadoFacturaProveedor estado, int actualizadoPorId)
    {
        Estado = GuardiaDominio.EstaEnEnum(estado, nameof(estado));
        Tocar(actualizadoPorId);
    }

    private void Tocar(int actualizadoPorId)
    {
        ActualizadoPorId = GuardiaDominio.MayorACero(actualizadoPorId, nameof(actualizadoPorId));
        FechaActualizacion = DateTime.UtcNow;
    }
}