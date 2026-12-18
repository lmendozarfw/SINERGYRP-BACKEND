using System.Collections.ObjectModel;
using SinergyRP.Domain.Enumeraciones.Administrativo;
using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxc;

public class DocumentoCxcPartida : EntidadBase
{
    public int IdDocumentoCxc { get; private set; }
    public int NumeroPartida { get; private set; }
    public string Concepto { get; private set; } = string.Empty;
    public decimal Cantidad { get; private set; }
    public decimal PrecioUnitario { get; private set; }
    public decimal Subtotal { get; private set; }
    public TipoDescuento TipoDescuento { get; private set; }
    public decimal Descuento { get; private set; }
    public decimal ImpuestosTrasladado { get; private set; }
    public decimal ImpuestosRetenidos { get; private set; }
    public decimal Total { get; private set; }
    public decimal SubtotalMonedaBase { get; private set; }
    public decimal TotalMonedaBase { get; private set; }
    public int IdProductoServicioSat { get; private set; }
    public int IdUnidadMedidaSat { get; private set; }

    private readonly Collection<PartidaImpuesto> _impuestos = new();
    public IReadOnlyCollection<PartidaImpuesto> Impuestos => _impuestos;

    private DocumentoCxcPartida() { }

    private DocumentoCxcPartida(
        int numeroPartida,
        string concepto,
        decimal cantidad,
        decimal precioUnitario,
        TipoDescuento tipoDescuento,
        decimal descuento,
        int idProductoServicioSat,
        int idUnidadMedidaSat)
    {
        NumeroPartida = GuardiaDominio.MayorACero(numeroPartida, nameof(numeroPartida));
        Concepto = GuardiaDominio.NoEsNullOVacio(concepto, nameof(concepto));
        Cantidad = MayorACero(cantidad, nameof(cantidad));
        PrecioUnitario = NoNegativo(precioUnitario, nameof(precioUnitario));
        TipoDescuento = tipoDescuento;
        Descuento = NoNegativo(descuento, nameof(descuento));
        IdProductoServicioSat = GuardiaDominio.MayorACero(idProductoServicioSat, nameof(idProductoServicioSat));
        IdUnidadMedidaSat = GuardiaDominio.MayorACero(idUnidadMedidaSat, nameof(idUnidadMedidaSat));
        RecalcularTotales();
    }

    public static DocumentoCxcPartida Crear(
        int numeroPartida,
        string concepto,
        decimal cantidad,
        decimal precioUnitario,
        TipoDescuento tipoDescuento,
        decimal descuento,
        int idProductoServicioSat,
        int idUnidadMedidaSat)
    {
        return new DocumentoCxcPartida(numeroPartida, concepto, cantidad, precioUnitario, tipoDescuento, descuento, idProductoServicioSat, idUnidadMedidaSat);
    }

    internal void AsignarDocumento(int idDocumentoCxc)
    {
        IdDocumentoCxc = GuardiaDominio.MayorACero(idDocumentoCxc, nameof(idDocumentoCxc));
    }

    public void Actualizar(
        string concepto,
        decimal cantidad,
        decimal precioUnitario,
        TipoDescuento tipoDescuento,
        decimal descuento,
        int idProductoServicioSat,
        int idUnidadMedidaSat,
        Func<PartidaImpuesto, (decimal TasaOCuota, string TipoFactorCodigo)>? resolverTasa = null)
    {
        Concepto = GuardiaDominio.NoEsNullOVacio(concepto, nameof(concepto));
        Cantidad = MayorACero(cantidad, nameof(cantidad));
        PrecioUnitario = NoNegativo(precioUnitario, nameof(precioUnitario));
        TipoDescuento = tipoDescuento;
        Descuento = NoNegativo(descuento, nameof(descuento));
        IdProductoServicioSat = GuardiaDominio.MayorACero(idProductoServicioSat, nameof(idProductoServicioSat));
        IdUnidadMedidaSat = GuardiaDominio.MayorACero(idUnidadMedidaSat, nameof(idUnidadMedidaSat));

        if (_impuestos.Count > 0)
        {
            if (resolverTasa is null)
            {
                throw new ExcepcionDominio("Se requiere el resolvedor de tasas para recalcular los impuestos de la partida.", TipoErrorDominio.Validacion, nameof(resolverTasa));
            }

            RecalcularImpuestos(resolverTasa);
            return;
        }

        RecalcularTotales();
    }

    public PartidaImpuesto AgregarImpuesto(int idImpuestoSat, int idTipoFactor, int idTasaCuota, bool esRetencion, decimal tasaOCuota, string tipoFactorCodigo)
    {
        if (_impuestos.Any(i => i.IdImpuestoSat == idImpuestoSat && i.EsRetencion == esRetencion && i.IdTasaCuota == idTasaCuota))
        {
            throw new ExcepcionDominio("El impuesto ya fue agregado a la partida.", TipoErrorDominio.ReglaNegocio);
        }

        var basePartida = CalcularBaseGravable();
        var impuesto = PartidaImpuesto.CrearParaCxc(idImpuestoSat, idTipoFactor, idTasaCuota, esRetencion, basePartida, tasaOCuota, tipoFactorCodigo);
        if (IdDocumentoCxc > 0)
        {
            impuesto.AsignarPartidaCxc(Id);
        }

        _impuestos.Add(impuesto);
        RecalcularTotales();
        return impuesto;
    }

    public void QuitarImpuesto(int idImpuestoSat, bool esRetencion)
    {
        var impuesto = _impuestos.FirstOrDefault(i => i.IdImpuestoSat == idImpuestoSat && i.EsRetencion == esRetencion);
        if (impuesto is null)
        {
            throw new ExcepcionDominio("El impuesto indicado no existe en la partida.", TipoErrorDominio.ReglaNegocio);
        }

        _impuestos.Remove(impuesto);
        RecalcularTotales();
    }

    public void RecalcularImpuestos(Func<PartidaImpuesto, (decimal TasaOCuota, string TipoFactorCodigo)> resolverTasa)
    {
        if (resolverTasa is null)
        {
            throw new ArgumentNullException(nameof(resolverTasa));
        }

        var basePartida = CalcularBaseGravable();
        foreach (var impuesto in _impuestos)
        {
            var datos = resolverTasa(impuesto);
            impuesto.Recalcular(basePartida, datos.TasaOCuota, datos.TipoFactorCodigo);
        }

        RecalcularTotales();
    }

    public void RecalcularTotales(decimal? factorMonedaBase = null)
    {
        Subtotal = decimal.Round(Cantidad * PrecioUnitario, 6, MidpointRounding.AwayFromZero);
        var importeDescuento = CalcularImporteDescuento();
        if (importeDescuento > Subtotal)
        {
            throw new ExcepcionDominio("El descuento no puede ser mayor al subtotal de la partida.", TipoErrorDominio.Validacion, nameof(Descuento));
        }

        Descuento = importeDescuento;
        ImpuestosTrasladado = decimal.Round(_impuestos.Where(i => !i.EsRetencion).Sum(i => i.Importe), 6, MidpointRounding.AwayFromZero);
        ImpuestosRetenidos = decimal.Round(_impuestos.Where(i => i.EsRetencion).Sum(i => i.Importe), 6, MidpointRounding.AwayFromZero);

        var total = Subtotal - Descuento + ImpuestosTrasladado - ImpuestosRetenidos;
        if (total < 0)
        {
            throw new ExcepcionDominio("El total de la partida no puede ser negativo.", TipoErrorDominio.Validacion, nameof(Total));
        }

        Total = decimal.Round(total, 6, MidpointRounding.AwayFromZero);

        var factor = factorMonedaBase ?? 1m;
        if (factor <= 0)
        {
            throw new ExcepcionDominio("El factor de moneda base debe ser mayor a cero.", TipoErrorDominio.Validacion, nameof(factorMonedaBase));
        }

        SubtotalMonedaBase = decimal.Round((Subtotal - Descuento) * factor, 6, MidpointRounding.AwayFromZero);
        TotalMonedaBase = decimal.Round(Total * factor, 6, MidpointRounding.AwayFromZero);
    }

    public decimal CalcularBaseGravable()
    {
        var subtotal = decimal.Round(Cantidad * PrecioUnitario, 6, MidpointRounding.AwayFromZero);
        var descuento = CalcularImporteDescuento();
        var baseGravable = subtotal - descuento;
        if (baseGravable < 0)
        {
            throw new ExcepcionDominio("La base gravable de la partida no puede ser negativa.", TipoErrorDominio.Validacion);
        }

        return decimal.Round(baseGravable, 6, MidpointRounding.AwayFromZero);
    }

    private decimal CalcularImporteDescuento()
    {
        var subtotal = decimal.Round(Cantidad * PrecioUnitario, 6, MidpointRounding.AwayFromZero);
        var descuento = TipoDescuento switch
        {
            TipoDescuento.Porcentaje => decimal.Round(subtotal * (Descuento / 100m), 6, MidpointRounding.AwayFromZero),
            TipoDescuento.Valor => decimal.Round(Descuento, 6, MidpointRounding.AwayFromZero),
            _ => throw new ExcepcionDominio("El tipo de descuento no es válido.", TipoErrorDominio.Validacion, nameof(TipoDescuento))
        };

        return descuento;
    }

    private void RecalcularImpuestos()
    {
        if (_impuestos.Count == 0) return;
        var basePartida = CalcularBaseGravable();
        foreach (var impuesto in _impuestos)
        {
            impuesto.Recalcular(basePartida, 0m, "EXENTO");
        }
    }

    private static decimal MayorACero(decimal valor, string nombreParametro)
    {
        if (valor <= 0)
        {
            throw new ExcepcionDominio($"La propiedad {nombreParametro} debe ser mayor a cero.", TipoErrorDominio.Validacion, nombreParametro);
        }

        return valor;
    }

    private static decimal NoNegativo(decimal valor, string nombreParametro)
    {
        if (valor < 0)
        {
            throw new ExcepcionDominio($"La propiedad {nombreParametro} no puede ser negativa.", TipoErrorDominio.Validacion, nombreParametro);
        }

        return valor;
    }
}