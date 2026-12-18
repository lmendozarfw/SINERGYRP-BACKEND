using System.Collections.ObjectModel;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Enumeraciones;
using SinergyRP.Domain.Enumeraciones.Administrativo;
using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxc;

public class DocumentoCxc : EntidadBase, ICreacionActualizacion, ICreacionActualizacionPor
{
    public int IdOrganizacion { get; private set; }
    public int IdUnidadNegocio { get; private set; }
    public int IdEmisorFiscal { get; private set; }
    public int IdCliente { get; private set; }
    public int IdConceptoMovimiento { get; private set; }

    public TipoDocumento TipoDocumento { get; private set; }
    public string Serie { get; private set; } = string.Empty;
    public string Folio { get; private set; } = string.Empty;

    public DateOnly FechaDocumento { get; private set; }
    public DateOnly FechaVencimiento { get; private set; }

    public int IdMoneda { get; private set; }
    public int IdTipoCambio { get; private set; }

    public decimal Subtotal { get; private set; }
    public decimal Descuento { get; private set; }
    public decimal ImpuestosTrasladados { get; private set; }
    public decimal ImpuestosRetenidos { get; private set; }
    public decimal Total { get; private set; }
    public decimal TotalMonedaBase { get; private set; }

    public int IdFormaPagoSat { get; private set; }
    public int IdMetodoPagoSat { get; private set; }
    public int IdUsoCfdiSat { get; private set; }
    public string Exportacion { get; private set; } = string.Empty;
    public string LugarExpedicion { get; private set; } = string.Empty;

    public string Origen { get; private set; } = string.Empty;
    public EstadoDocumento EstadoDocumento { get; private set; }
    public string Observaciones { get; private set; } = string.Empty;

    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    public Organizacion Organizacion { get; private set; } = null!;
    public UnidadNegocio UnidadNegocio { get; private set; } = null!;
    public EmisorFiscal EmisorFiscal { get; private set; } = null!;
    public Cliente Cliente { get; private set; } = null!;
    public ConceptoMovimientoCxc ConceptoMovimiento { get; private set; } = null!;
    public Moneda Moneda { get; private set; } = null!;
    public TipoCambio TipoCambio { get; private set; } = null!;
    public FormaPagoSat FormaPagoSat { get; private set; } = null!;
    public MetodoPagoSat MetodoPagoSat { get; private set; } = null!;
    public UsoCfdiSat UsoCfdiSat { get; private set; } = null!;
    public Usuario? CreadoPor { get; private set; }
    public Usuario? ActualizadoPor { get; private set; }

    public bool EsBorrador => EstadoDocumento == EstadoDocumento.Borrador;
    public bool EstaEmitido => EstadoDocumento == EstadoDocumento.Emitido;
    public bool EstaCancelado => EstadoDocumento == EstadoDocumento.Cancelado;

    private readonly Collection<DocumentoCxcPartida> _partidas = new();
    public IReadOnlyCollection<DocumentoCxcPartida> Partidas => _partidas;

    private DocumentoCxc() { }

    private DocumentoCxc(
        TipoDocumento tipoDocumento,
        int idOrganizacion,
        int idUnidadNegocio,
        int idEmisorFiscal,
        int idCliente,
        int idConceptoMovimiento,
        int? creadoPorId)
    {
        TipoDocumento = GuardiaDominio.EstaEnEnum(tipoDocumento, nameof(tipoDocumento));
        IdOrganizacion = GuardiaDominio.MayorACero(idOrganizacion, nameof(idOrganizacion));
        IdUnidadNegocio = GuardiaDominio.MayorACero(idUnidadNegocio, nameof(idUnidadNegocio));
        IdEmisorFiscal = GuardiaDominio.MayorACero(idEmisorFiscal, nameof(idEmisorFiscal));
        IdCliente = GuardiaDominio.MayorACero(idCliente, nameof(idCliente));
        IdConceptoMovimiento = GuardiaDominio.MayorACero(idConceptoMovimiento, nameof(idConceptoMovimiento));
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        EstadoDocumento = EstadoDocumento.Borrador;
        FechaCreacion = DateTime.UtcNow;
    }

    public static DocumentoCxc NuevaFactura(int idOrganizacion, int idUnidadNegocio, int idEmisorFiscal, int idCliente, int idConceptoMovimiento, int? creadoPorId = null) =>
        Crear(TipoDocumento.Factura, idOrganizacion, idUnidadNegocio, idEmisorFiscal, idCliente, idConceptoMovimiento, creadoPorId);

    public static DocumentoCxc NuevaNotaCredito(int idOrganizacion, int idUnidadNegocio, int idEmisorFiscal, int idCliente, int idConceptoMovimiento, int? creadoPorId = null) =>
        Crear(TipoDocumento.NotaCredito, idOrganizacion, idUnidadNegocio, idEmisorFiscal, idCliente, idConceptoMovimiento, creadoPorId);

    public static DocumentoCxc NuevaNotaCargo(int idOrganizacion, int idUnidadNegocio, int idEmisorFiscal, int idCliente, int idConceptoMovimiento, int? creadoPorId = null) =>
        Crear(TipoDocumento.NotaCargo, idOrganizacion, idUnidadNegocio, idEmisorFiscal, idCliente, idConceptoMovimiento, creadoPorId);

    public static DocumentoCxc NuevaCotizacion(int idOrganizacion, int idUnidadNegocio, int idEmisorFiscal, int idCliente, int idConceptoMovimiento, int? creadoPorId = null) =>
        Crear(TipoDocumento.Cotizacion, idOrganizacion, idUnidadNegocio, idEmisorFiscal, idCliente, idConceptoMovimiento, creadoPorId);

    private static DocumentoCxc Crear(
        TipoDocumento tipoDocumento,
        int idOrganizacion,
        int idUnidadNegocio,
        int idEmisorFiscal,
        int idCliente,
        int idConceptoMovimiento,
        int? creadoPorId = null) =>
        new(tipoDocumento, idOrganizacion, idUnidadNegocio, idEmisorFiscal, idCliente, idConceptoMovimiento, creadoPorId);

    public void DefinirIdentificacion(string serie, string folio, DateOnly fechaDocumento, DateOnly fechaVencimiento)
    {
        AsegurarEditable();
        Serie = TextoRequerido(serie, 20, nameof(serie));
        Folio = TextoRequerido(folio, 50, nameof(folio));
        FechaDocumento = NormalizarFecha(fechaDocumento, nameof(fechaDocumento));
        FechaVencimiento = NormalizarFecha(fechaVencimiento, nameof(fechaVencimiento));
        if (FechaVencimiento < FechaDocumento)
        {
            throw new ExcepcionDominio("La fecha de vencimiento no puede ser anterior a la fecha del documento.", TipoErrorDominio.Validacion, nameof(fechaVencimiento));
        }
    }

    public void DefinirMoneda(int idMoneda, int idTipoCambio)
    {
        AsegurarEditable();
        IdMoneda = GuardiaDominio.MayorACero(idMoneda, nameof(idMoneda));
        IdTipoCambio = GuardiaDominio.MayorACero(idTipoCambio, nameof(idTipoCambio));
    }

    public void DefinirImportes(decimal subtotal, decimal descuento, decimal impuestosTrasladados, decimal impuestosRetenidos, decimal? totalMonedaBase = null)
    {
        AsegurarEditable();
        Subtotal = ImporteNoNegativo(subtotal, nameof(subtotal));
        Descuento = ImporteNoNegativo(descuento, nameof(descuento));
        ImpuestosTrasladados = ImporteNoNegativo(impuestosTrasladados, nameof(impuestosTrasladados));
        ImpuestosRetenidos = ImporteNoNegativo(impuestosRetenidos, nameof(impuestosRetenidos));

        if (Descuento > Subtotal)
        {
            throw new ExcepcionDominio("El descuento no puede ser mayor al subtotal.", TipoErrorDominio.Validacion, nameof(descuento));
        }

        var total = Subtotal - Descuento + ImpuestosTrasladados - ImpuestosRetenidos;
        if (total < 0)
        {
            throw new ExcepcionDominio("El total del documento no puede ser negativo.", TipoErrorDominio.Validacion, nameof(total));
        }

        Total = total;
        TotalMonedaBase = totalMonedaBase.HasValue
            ? ImporteNoNegativo(totalMonedaBase.Value, nameof(totalMonedaBase))
            : total;
    }

    public void DefinirDatosFiscales(int idFormaPagoSat, int idMetodoPagoSat, int idUsoCfdiSat, string exportacion, string lugarExpedicion)
    {
        AsegurarEditable();
        IdFormaPagoSat = GuardiaDominio.IdNumerico(idFormaPagoSat, nameof(idFormaPagoSat));
        IdMetodoPagoSat = GuardiaDominio.IdNumerico(idMetodoPagoSat, nameof(idMetodoPagoSat));
        IdUsoCfdiSat = GuardiaDominio.IdNumerico(idUsoCfdiSat, nameof(idUsoCfdiSat));
        Exportacion = TextoRequerido(exportacion, 5, nameof(exportacion));
        LugarExpedicion = TextoRequerido(lugarExpedicion, 10, nameof(lugarExpedicion));
    }

    public void DefinirOrigen(string? origen, string? observaciones = null)
    {
        AsegurarEditable();
        Origen = TextoOpcional(origen, 100, nameof(origen)) ?? string.Empty;
        if (observaciones is not null)
        {
            Observaciones = TextoOpcional(observaciones, 1000, nameof(observaciones)) ?? string.Empty;
        }
    }

    public DocumentoCxcPartida AgregarPartida(
        string concepto,
        decimal cantidad,
        decimal precioUnitario,
        TipoDescuento tipoDescuento,
        decimal descuento,
        int idProductoServicioSat,
        int idUnidadMedidaSat)
    {
        AsegurarEditable();
        var numeroPartida = _partidas.Count == 0 ? 1 : _partidas.Max(p => p.NumeroPartida) + 1;
        var partida = DocumentoCxcPartida.Crear(numeroPartida, concepto, cantidad, precioUnitario, tipoDescuento, descuento, idProductoServicioSat, idUnidadMedidaSat);
        partida.AsignarDocumento(Id);
        _partidas.Add(partida);
        RecalcularTotales();
        return partida;
    }

    public DocumentoCxcPartida AgregarPartida(DocumentoCxcPartida partida)
    {
        AsegurarEditable();
        if (partida is null)
        {
            throw new ExcepcionDominio("La partida es requerida.", TipoErrorDominio.Validacion, nameof(partida));
        }

        if (_partidas.Any(p => p.NumeroPartida == partida.NumeroPartida))
        {
            throw new ExcepcionDominio("El número de partida ya existe en el documento.", TipoErrorDominio.ReglaNegocio, nameof(partida.NumeroPartida));
        }

        partida.AsignarDocumento(Id);
        _partidas.Add(partida);
        RecalcularTotales();
        return partida;
    }

    public void QuitarPartida(int numeroPartida)
    {
        AsegurarEditable();
        var partida = ObtenerPartida(numeroPartida);
        _partidas.Remove(partida);
        RecalcularTotales();
    }

    public DocumentoCxcPartida ObtenerPartida(int numeroPartida)
    {
        var partida = _partidas.FirstOrDefault(p => p.NumeroPartida == numeroPartida);
        if (partida is null)
        {
            throw new ExcepcionDominio("La partida indicada no existe en el documento.", TipoErrorDominio.ReglaNegocio, nameof(numeroPartida));
        }

        return partida;
    }

    public void RecalcularTotales(decimal? factorMonedaBase = null)
    {
        AsegurarEditable();
        if (factorMonedaBase.HasValue && factorMonedaBase.Value <= 0)
        {
            throw new ExcepcionDominio("El factor de moneda base debe ser mayor a cero.", TipoErrorDominio.Validacion, nameof(factorMonedaBase));
        }

        decimal subtotal = 0m;
        decimal descuento = 0m;
        decimal impuestosTrasladados = 0m;
        decimal impuestosRetenidos = 0m;

        foreach (var partida in _partidas)
        {
            partida.RecalcularTotales(factorMonedaBase);
            subtotal += partida.Subtotal;
            descuento += partida.Descuento;
            impuestosTrasladados += partida.ImpuestosTrasladado;
            impuestosRetenidos += partida.ImpuestosRetenidos;
        }

        Subtotal = decimal.Round(subtotal, 6, MidpointRounding.AwayFromZero);
        Descuento = decimal.Round(descuento, 6, MidpointRounding.AwayFromZero);
        ImpuestosTrasladados = decimal.Round(impuestosTrasladados, 6, MidpointRounding.AwayFromZero);
        ImpuestosRetenidos = decimal.Round(impuestosRetenidos, 6, MidpointRounding.AwayFromZero);

        var total = Subtotal - Descuento + ImpuestosTrasladados - ImpuestosRetenidos;
        if (total < 0)
        {
            throw new ExcepcionDominio("El total del documento no puede ser negativo.", TipoErrorDominio.Validacion, nameof(Total));
        }

        Total = decimal.Round(total, 6, MidpointRounding.AwayFromZero);
        TotalMonedaBase = decimal.Round(Total * (factorMonedaBase ?? 1m), 6, MidpointRounding.AwayFromZero);
    }

    public void ActualizarObservaciones(string? observaciones, int actualizadoPorId)
    {
        AsegurarNoCancelado();
        Observaciones = TextoOpcional(observaciones, 1000, nameof(observaciones)) ?? string.Empty;
        MarcarActualizacion(actualizadoPorId);
    }

    public void Emitir(int actualizadoPorId)
    {
        if (EstadoDocumento != EstadoDocumento.Borrador)
        {
            throw new ExcepcionDominio("Solo un documento en borrador puede emitirse.", TipoErrorDominio.ReglaNegocio);
        }

        ValidarParaEmision();
        EstadoDocumento = EstadoDocumento.Emitido;
        MarcarActualizacion(actualizadoPorId);
    }

    public void Cancelar(int actualizadoPorId, string? motivo = null)
    {
        if (EstadoDocumento == EstadoDocumento.Cancelado)
        {
            throw new ExcepcionDominio("El documento ya está cancelado.", TipoErrorDominio.ReglaNegocio);
        }
        if (EstadoDocumento == EstadoDocumento.Borrador)
        {
            throw new ExcepcionDominio("Un documento en borrador no puede cancelarse; elimínelo o descarte el borrador.", TipoErrorDominio.ReglaNegocio);
        }

        EstadoDocumento = EstadoDocumento.Cancelado;
        if (!string.IsNullOrWhiteSpace(motivo))
        {
            Observaciones = AgregarNota(Observaciones, $"Cancelación: {motivo.Trim()}");
        }
        MarcarActualizacion(actualizadoPorId);
    }

    public void RegresarABorrador(int actualizadoPorId)
    {
        if (EstadoDocumento != EstadoDocumento.Emitido)
        {
            throw new ExcepcionDominio("Solo un documento emitido puede regresar a borrador.", TipoErrorDominio.ReglaNegocio);
        }

        EstadoDocumento = EstadoDocumento.Borrador;
        MarcarActualizacion(actualizadoPorId);
    }

    private void ValidarParaEmision()
    {
        if (string.IsNullOrWhiteSpace(Serie)) throw new ExcepcionDominio("La serie es requerida para emitir el documento.", TipoErrorDominio.Validacion, nameof(Serie));
        if (string.IsNullOrWhiteSpace(Folio)) throw new ExcepcionDominio("El folio es requerido para emitir el documento.", TipoErrorDominio.Validacion, nameof(Folio));
        if (FechaDocumento == default) throw new ExcepcionDominio("La fecha del documento es requerida.", TipoErrorDominio.Validacion, nameof(FechaDocumento));
        if (FechaVencimiento == default) throw new ExcepcionDominio("La fecha de vencimiento es requerida.", TipoErrorDominio.Validacion, nameof(FechaVencimiento));
        if (IdMoneda <= 0) throw new ExcepcionDominio("La moneda es requerida.", TipoErrorDominio.Validacion, nameof(IdMoneda));
        if (IdTipoCambio <= 0) throw new ExcepcionDominio("El tipo de cambio es requerido.", TipoErrorDominio.Validacion, nameof(IdTipoCambio));
        if (_partidas.Count == 0) throw new ExcepcionDominio("El documento debe contener al menos una partida.", TipoErrorDominio.ReglaNegocio, nameof(Partidas));
        if (Total <= 0) throw new ExcepcionDominio("El total del documento debe ser mayor a cero.", TipoErrorDominio.Validacion, nameof(Total));

        if (RequiereDatosFiscales())
        {
            if (IdFormaPagoSat <= 0) throw new ExcepcionDominio("La forma de pago SAT es requerida.", TipoErrorDominio.Validacion, nameof(IdFormaPagoSat));
            if (IdMetodoPagoSat <= 0) throw new ExcepcionDominio("El método de pago SAT es requerido.", TipoErrorDominio.Validacion, nameof(IdMetodoPagoSat));
            if (IdUsoCfdiSat <= 0) throw new ExcepcionDominio("El uso CFDI es requerido.", TipoErrorDominio.Validacion, nameof(IdUsoCfdiSat));
            if (string.IsNullOrWhiteSpace(Exportacion)) throw new ExcepcionDominio("La exportación es requerida.", TipoErrorDominio.Validacion, nameof(Exportacion));
            if (string.IsNullOrWhiteSpace(LugarExpedicion)) throw new ExcepcionDominio("El lugar de expedición es requerido.", TipoErrorDominio.Validacion, nameof(LugarExpedicion));
        }
    }

    private bool RequiereDatosFiscales() => TipoDocumento is TipoDocumento.Factura or TipoDocumento.NotaCredito or TipoDocumento.NotaCargo;

    private void AsegurarEditable()
    {
        if (EstadoDocumento != EstadoDocumento.Borrador)
        {
            throw new ExcepcionDominio("Solo se puede modificar un documento en borrador.", TipoErrorDominio.ReglaNegocio);
        }
    }

    private void AsegurarNoCancelado()
    {
        if (EstadoDocumento == EstadoDocumento.Cancelado)
        {
            throw new ExcepcionDominio("No se puede modificar un documento cancelado.", TipoErrorDominio.ReglaNegocio);
        }
    }

    private void MarcarActualizacion(int actualizadoPorId)
    {
        ActualizadoPorId = GuardiaDominio.MayorACero(actualizadoPorId, nameof(actualizadoPorId));
        FechaActualizacion = DateTime.UtcNow;
    }

    private static decimal ImporteNoNegativo(decimal valor, string nombreParametro)
    {
        if (valor < 0)
        {
            throw new ExcepcionDominio($"La propiedad {nombreParametro} no puede ser negativa.", TipoErrorDominio.Validacion, nombreParametro);
        }
        return valor;
    }

    private static DateOnly NormalizarFecha(DateOnly valor, string nombreParametro)
    {
        if (valor == default)
        {
            throw new ExcepcionDominio($"La propiedad {nombreParametro} es requerida.", TipoErrorDominio.Validacion, nombreParametro);
        }
        return valor;
    }

    private static string TextoRequerido(string? valor, int maximo, string nombreParametro)
    {
        var texto = GuardiaDominio.NoEsNullOVacio(valor, nombreParametro);
        if (texto.Length > maximo)
        {
            throw new ExcepcionDominio($"La propiedad {nombreParametro} no puede exceder {maximo} caracteres.", TipoErrorDominio.Validacion, nombreParametro);
        }
        return texto;
    }

    private static string? TextoOpcional(string? valor, int maximo, string nombreParametro)
    {
        var texto = GuardiaDominio.NormalizarString(valor, nombreParametro);
        if (texto is { Length: > 0 } && texto.Length > maximo)
        {
            throw new ExcepcionDominio($"La propiedad {nombreParametro} no puede exceder {maximo} caracteres.", TipoErrorDominio.Validacion, nombreParametro);
        }
        return texto;
    }

    private static string AgregarNota(string actual, string nota)
    {
        if (string.IsNullOrWhiteSpace(actual)) return nota;
        var combinado = $"{actual} | {nota}";
        return combinado.Length <= 1000 ? combinado : combinado[..1000];
    }
}