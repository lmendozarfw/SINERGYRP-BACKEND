using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

public sealed class TasaCuotaSat : EntidadBase, IEliminacionLogica
{
    public string Tipo { get; private set; } = string.Empty;
    public decimal? ValorMinimo { get; private set; }
    public decimal? ValorMaximo { get; private set; }
    public int ImpuestoSatId { get; private set; }
    public ImpuestoSat ImpuestoSat { get; private set; } = null!;
    public int TipoFactorSatId { get; private set; }
    public TipoFactorSat TipoFactorSat { get; private set; } = null!;
    public bool AplicaTraslado { get; private set; }
    public bool AplicaRetencion { get; private set; }
    public bool Activo { get; private set; }
    public DateTime? FechaEliminacion { get; private set; }

    private TasaCuotaSat() { }

    public TasaCuotaSat(string tipo, decimal? valorMinimo, decimal? valorMaximo, int impuestoSatId, int tipoFactorSatId, bool aplicaTraslado, bool aplicaRetencion)
    {
        Tipo = GuardiaDominio.NoEsNullOVacio(tipo, nameof(tipo));
        ValorMinimo = valorMinimo;
        ValorMaximo = valorMaximo;
        ImpuestoSatId = GuardiaDominio.MayorACero(impuestoSatId, nameof(impuestoSatId));
        TipoFactorSatId = GuardiaDominio.MayorACero(tipoFactorSatId, nameof(tipoFactorSatId));
        AplicaTraslado = aplicaTraslado;
        AplicaRetencion = aplicaRetencion;
        Activo = true;
    }

    public void Desactivar()
    {
        if (!Activo)
            throw new ExcepcionDominio("La tasa o cuota SAT ya está desactivada.", TipoErrorDominio.ReglaNegocio);

        Activo = false;
        FechaEliminacion = DateTime.UtcNow;
    }

    public void Activar()
    {
        if (Activo)
            throw new ExcepcionDominio("La tasa o cuota SAT ya está activada.", TipoErrorDominio.ReglaNegocio);

        Activo = true;
        FechaEliminacion = null;
    }
}
