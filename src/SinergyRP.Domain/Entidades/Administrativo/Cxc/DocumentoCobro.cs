using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Enumeraciones.Administrativo;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxc;

public class DocumentoCobro : EntidadBase, ICreacionActualizacion, ICreacionActualizacionPor
{
    public int OrganizacionId { get; private set; }
    public int ClienteId { get; private set; }
    public TipoDocumentoCobro TipoDocumento { get; private set; }
    public string Uuid { get; private set; } = string.Empty;
    public string? Serie { get; private set; }
    public string Folio { get; private set; } = string.Empty;
    public DateOnly FechaDocumento { get; private set; }
    public DateOnly? FechaVencimiento { get; private set; }
    public decimal Subtotal { get; private set; }
    public decimal Iva { get; private set; }
    public decimal Total { get; private set; }
    public decimal SaldoPendiente { get; private set; }
    public string Moneda { get; private set; } = "MXN";
    public int? UnidadNegocioId { get; private set; }
    public int? EmisorFiscalId { get; private set; }
    public int? MonedaId { get; private set; }
    public decimal Descuento { get; private set; }
    public decimal ImpuestosTrasladados { get; private set; }
    public decimal ImpuestosRetenidos { get; private set; }
    public decimal? TotalMonedaBase { get; private set; }
    public int? FormaPagoSatId { get; private set; }
    public int? MetodoPagoSatId { get; private set; }
    public int? UsoCfdiSatId { get; private set; }
    public string Exportacion { get; private set; } = "01";
    public string? LugarExpedicion { get; private set; }
    public string? Origen { get; private set; }
    public EstadoDocumentoCobro Estado { get; private set; }
    public string? RutaArchivoPdf { get; private set; }
    public string? RutaArchivoXml { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    public Organizacion Organizacion { get; private set; } = null!;
    public Cliente Cliente { get; private set; } = null!;

    public DocumentoCobro(
        int organizacionId,
        int clienteId,
        TipoDocumentoCobro tipoDocumento,
        string uuid,
        string folio,
        DateOnly fechaDocumento,
        decimal subtotal,
        decimal iva,
        decimal total,
        string moneda,
        int? creadoPorId)
    {
        OrganizacionId = GuardiaDominio.MayorACero(organizacionId, nameof(organizacionId));
        ClienteId = GuardiaDominio.MayorACero(clienteId, nameof(clienteId));
        TipoDocumento = GuardiaDominio.EstaEnEnum(tipoDocumento, nameof(tipoDocumento));
        Uuid = GuardiaDominio.NoEsNullOVacio(uuid, nameof(uuid));
        Folio = GuardiaDominio.NoEsNullOVacio(folio, nameof(folio));
        FechaDocumento = GuardiaDominio.NormalizarDateOnly(fechaDocumento, nameof(fechaDocumento));
        if (subtotal < 0 || iva < 0 || total < 0)
            throw new ArgumentException("Los importes del documento no pueden ser negativos.");
        Subtotal = subtotal;
        Iva = iva;
        Total = total;
        SaldoPendiente = total;
        Moneda = GuardiaDominio.NoEsNullOVacio(moneda, nameof(moneda));
        Estado = EstadoDocumentoCobro.Vigente;
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        FechaCreacion = DateTime.UtcNow;
    }

    public void DefinirVencimiento(DateOnly? fechaVencimiento, string? rutaPdf, string? rutaXml)
    {
        FechaVencimiento = GuardiaDominio.NormalizarDateOnly(fechaVencimiento, nameof(fechaVencimiento));
        RutaArchivoPdf = GuardiaDominio.NormalizarString(rutaPdf, nameof(rutaPdf));
        RutaArchivoXml = GuardiaDominio.NormalizarString(rutaXml, nameof(rutaXml));
    }

    public void CompletarFiscal(
        int? unidadNegocioId, int? emisorFiscalId, int? monedaId, decimal descuento,
        decimal impuestosTrasladados, decimal impuestosRetenidos, decimal? totalMonedaBase,
        int? formaPagoSatId, int? metodoPagoSatId, int? usoCfdiSatId, string? lugarExpedicion, string? origen)
    {
        UnidadNegocioId = GuardiaDominio.NormalizarIdOpcional(unidadNegocioId, nameof(unidadNegocioId));
        EmisorFiscalId = GuardiaDominio.NormalizarIdOpcional(emisorFiscalId, nameof(emisorFiscalId));
        MonedaId = GuardiaDominio.NormalizarIdOpcional(monedaId, nameof(monedaId));
        Descuento = descuento;
        ImpuestosTrasladados = impuestosTrasladados;
        ImpuestosRetenidos = impuestosRetenidos;
        TotalMonedaBase = totalMonedaBase;
        FormaPagoSatId = GuardiaDominio.NormalizarIdOpcional(formaPagoSatId, nameof(formaPagoSatId));
        MetodoPagoSatId = GuardiaDominio.NormalizarIdOpcional(metodoPagoSatId, nameof(metodoPagoSatId));
        UsoCfdiSatId = GuardiaDominio.NormalizarIdOpcional(usoCfdiSatId, nameof(usoCfdiSatId));
        LugarExpedicion = GuardiaDominio.NormalizarString(lugarExpedicion, nameof(lugarExpedicion));
        Origen = GuardiaDominio.NormalizarString(origen, nameof(origen));
    }

    /// <summary>Aplica un cobro o una nota de crédito contra el saldo del documento.</summary>
    public void AplicarCobro(decimal monto, int actualizadoPorId)
    {
        if (Estado is EstadoDocumentoCobro.Cancelada or EstadoDocumentoCobro.Cobrada)
            throw new InvalidOperationException("El documento no admite aplicaciones.");
        if (monto <= 0 || monto > SaldoPendiente)
            throw new ArgumentException("El monto aplicado debe ser mayor a cero y no puede exceder el saldo.", nameof(monto));

        SaldoPendiente -= monto;
        Estado = SaldoPendiente == 0 ? EstadoDocumentoCobro.Cobrada : EstadoDocumentoCobro.CobradaParcial;
        ActualizadoPorId = GuardiaDominio.MayorACero(actualizadoPorId, nameof(actualizadoPorId));
        FechaActualizacion = DateTime.UtcNow;
    }
}