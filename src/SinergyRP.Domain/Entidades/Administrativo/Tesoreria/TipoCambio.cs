using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

public sealed class TipoCambio : EntidadBase
{
    public int IdMonedaOrigen { get; private set; }
    public int IdMonedaDestino { get; private set; }
    public int IdOrganizacion {get; private set;}
    public DateOnly Fecha { get; private set; }
    public decimal Valor { get; private set; }
    public string? Fuente { get; private set; }

    public Organizacion Organizacion {get; private set;} = null!;
    public Moneda MonedaOrigen { get; private set; } = null!;
    public Moneda MonedaDestino { get; private set; } = null!;

    public TipoCambio(int idOrganizacion, int idMonedaOrigen, int idMonedaDestino, DateOnly fecha, decimal valor, string? fuente)
    {
        IdOrganizacion = GuardiaDominio.IdNumerico(idOrganizacion, nameof(idOrganizacion));
        IdMonedaOrigen = GuardiaDominio.MayorACero(idMonedaOrigen, nameof(idMonedaOrigen));
        IdMonedaDestino = GuardiaDominio.MayorACero(idMonedaDestino, nameof(idMonedaDestino));
        Fecha = GuardiaDominio.NormalizarDateOnly(fecha, nameof(fecha));
        Valor = GuardiaDominio.MayorACero(valor, nameof(valor));
        Fuente = GuardiaDominio.NormalizarString(fuente, nameof(fuente));
    }
}
