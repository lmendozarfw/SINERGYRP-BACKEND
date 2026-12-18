using SinergyRP.Domain.Entidades;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxc;

public class PartidaImpuesto : EntidadBase
{
    public int? IdPartidaDocumentoCxc { get; private set; }
    public int? IdPartidaDocumentoCxp { get; private set; }
    public int IdImpuestoSat { get; private set; }
    public int IdTipoFactor { get; private set; }
    public int IdTasaCuota { get; private set; }
    public bool EsRetencion { get; private set; }
    public decimal BasePartida { get; private set; }
    public decimal Importe { get; private set; }

    public ImpuestoSat ImpuestoSat { get; private set; } = null!;
    public TasaCuotaSat TasaCuotaSat { get; private set; } = null!;
    public TipoFactorSat TipoFactorSat { get; private set; } = null!;

    private PartidaImpuesto() { }

    private PartidaImpuesto(int idImpuestoSat, int idTipoFactor, int idTasaCuota, bool esRetencion, decimal basePartida, decimal importe)
    {
        IdImpuestoSat = GuardiaDominio.MayorACero(idImpuestoSat, nameof(idImpuestoSat));
        IdTipoFactor = GuardiaDominio.MayorACero(idTipoFactor, nameof(idTipoFactor));
        IdTasaCuota = GuardiaDominio.MayorACero(idTasaCuota, nameof(idTasaCuota));
        EsRetencion = esRetencion;
        BasePartida = NoNegativo(basePartida, nameof(basePartida));
        Importe = NoNegativo(importe, nameof(importe));
    }

    public static PartidaImpuesto CrearParaCxc(int idImpuestoSat, int idTipoFactor, int idTasaCuota, bool esRetencion, decimal basePartida, decimal tasaOCuota, string tipoFactorCodigo)
    {
        var impuesto = new PartidaImpuesto(idImpuestoSat, idTipoFactor, idTasaCuota, esRetencion, basePartida, 0m);
        impuesto.Recalcular(basePartida, tasaOCuota, tipoFactorCodigo);
        return impuesto;
    }

    public static PartidaImpuesto CrearParaCxp(int idImpuestoSat, int idTipoFactor, int idTasaCuota, bool esRetencion, decimal basePartida, decimal tasaOCuota, string tipoFactorCodigo)
    {
        var impuesto = new PartidaImpuesto(idImpuestoSat, idTipoFactor, idTasaCuota, esRetencion, basePartida, 0m);
        impuesto.Recalcular(basePartida, tasaOCuota, tipoFactorCodigo);
        return impuesto;
    }

    internal void AsignarPartidaCxc(int idPartidaDocumentoCxc)
    {
        IdPartidaDocumentoCxc = GuardiaDominio.MayorACero(idPartidaDocumentoCxc, nameof(idPartidaDocumentoCxc));
        IdPartidaDocumentoCxp = null;
    }

    internal void AsignarPartidaCxp(int idPartidaDocumentoCxp)
    {
        IdPartidaDocumentoCxp = GuardiaDominio.MayorACero(idPartidaDocumentoCxp, nameof(idPartidaDocumentoCxp));
        IdPartidaDocumentoCxc = null;
    }

    public decimal Recalcular(decimal basePartida, decimal tasaOCuota, string tipoFactorCodigo)
    {
        BasePartida = NoNegativo(basePartida, nameof(basePartida));
        if (tasaOCuota < 0)
        {
            throw new ExcepcionDominio("La tasa o cuota no puede ser negativa.", TipoErrorDominio.Validacion, nameof(tasaOCuota));
        }

        var factor = GuardiaDominio.NoEsNullOVacio(tipoFactorCodigo, nameof(tipoFactorCodigo));
        Importe = factor.ToUpperInvariant() switch
        {
            "TASA" => decimal.Round(BasePartida * tasaOCuota, 6, MidpointRounding.AwayFromZero),
            "CUOTA" => decimal.Round(tasaOCuota, 6, MidpointRounding.AwayFromZero),
            "EXENTO" => 0m,
            _ => throw new ExcepcionDominio($"El tipo de factor '{tipoFactorCodigo}' no es soportado para el cálculo de impuestos.", TipoErrorDominio.Validacion, nameof(tipoFactorCodigo))
        };

        return Importe;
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