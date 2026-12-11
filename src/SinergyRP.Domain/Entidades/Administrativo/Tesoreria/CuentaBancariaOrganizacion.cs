using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

public class CuentaBancariaOrganizacion : EntidadBase, IEliminacionLogica, ICreacionActualizacion, ICreacionActualizacionPor
{
    public int IdOrganizacion { get; private set; }
    public int? IdUnidadNegocio { get; private set; }
    public string Codigo { get; private set; } = string.Empty;
    public string Banco { get; private set; } = string.Empty;
    public string? NombreCuenta { get; private set; }
    public string TitularCuenta { get; private set; } = string.Empty;
    public string? NumeroCuenta { get; private set; }
    public string? Clabe { get; private set; }
    public string? Swift { get; private set; }
    public int IdMoneda { get; private set; }
    public string CuentaContable { get; private set; } = string.Empty;
    public bool EsPrincipal { get; private set; }
    public string? Observaciones { get; private set; }
    public bool Activo { get; private set; }
    public DateTime? FechaEliminacion { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    public Organizacion Organizacion { get; private set; } = null!;
    public UnidadNegocio? UnidadNegocio { get; private set; }
    public Moneda Moneda { get; private set; } = null!;

    public CuentaBancariaOrganizacion(
        int idOrganizacion,
        string codigo,
        string banco,
        string titularCuenta,
        int idMoneda,
        string cuentaContable,
        int? creadoPorId,
        int? idUnidadNegocio = null,
        string? nombreCuenta = null,
        string? numeroCuenta = null,
        string? clabe = null,
        string? swift = null,
        bool esPrincipal = false,
        string? observaciones = null)
    {
        IdOrganizacion = GuardiaDominio.MayorACero(idOrganizacion, nameof(idOrganizacion));
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        Aplicar(codigo, banco, titularCuenta, idMoneda, cuentaContable, idUnidadNegocio, nombreCuenta, numeroCuenta, clabe, swift, esPrincipal, observaciones);
        Activo = true;
        FechaCreacion = DateTime.UtcNow;
    }

    public void Actualizar(
        string codigo,
        string banco,
        string titularCuenta,
        int idMoneda,
        string cuentaContable,
        int actualizadoPorId,
        int? idUnidadNegocio = null,
        string? nombreCuenta = null,
        string? numeroCuenta = null,
        string? clabe = null,
        string? swift = null,
        bool esPrincipal = false,
        string? observaciones = null)
    {
        Aplicar(codigo, banco, titularCuenta, idMoneda, cuentaContable, idUnidadNegocio, nombreCuenta, numeroCuenta, clabe, swift, esPrincipal, observaciones);
        Tocar(actualizadoPorId);
    }

    public void QuitarPrincipal(int actualizadoPorId)
    {
        if (!EsPrincipal)
            return;
        EsPrincipal = false;
        Tocar(actualizadoPorId);
    }

    public void Desactivar(int actualizadoPorId)
    {
        if (FechaEliminacion is not null)
            throw new ExcepcionDominio("La cuenta bancaria ya está eliminada.", TipoErrorDominio.ReglaNegocio);
        Activo = false;
        EsPrincipal = false;
        FechaEliminacion = DateTime.UtcNow;
        Tocar(actualizadoPorId);
    }

    private void Aplicar(
        string codigo, string banco, string titularCuenta, int idMoneda, string cuentaContable, int? idUnidadNegocio,
        string? nombreCuenta, string? numeroCuenta, string? clabe, string? swift, bool esPrincipal, string? observaciones)
    {
        Codigo = GuardiaDominio.LongitudMaxima(GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo)).ToUpperInvariant(), 20, nameof(codigo))!;
        Banco = GuardiaDominio.LongitudMaxima(GuardiaDominio.NoEsNullOVacio(banco, nameof(banco)), 150, nameof(banco))!;
        TitularCuenta = GuardiaDominio.LongitudMaxima(GuardiaDominio.NoEsNullOVacio(titularCuenta, nameof(titularCuenta)), 150, nameof(titularCuenta))!;
        NombreCuenta = GuardiaDominio.LongitudMaxima(GuardiaDominio.NormalizarString(nombreCuenta, nameof(nombreCuenta)), 150, nameof(nombreCuenta));
        NumeroCuenta = GuardiaDominio.LongitudMaxima(GuardiaDominio.NormalizarString(numeroCuenta, nameof(numeroCuenta)), 50, nameof(numeroCuenta));
        Clabe = GuardiaDominio.Clabe(clabe, nameof(clabe));
        Swift = GuardiaDominio.LongitudMaxima(GuardiaDominio.NormalizarString(swift, nameof(swift))?.ToUpperInvariant(), 11, nameof(swift));
        IdMoneda = GuardiaDominio.MayorACero(idMoneda, nameof(idMoneda));
        IdUnidadNegocio = GuardiaDominio.NormalizarIdOpcional(idUnidadNegocio, nameof(idUnidadNegocio));
        CuentaContable = GuardiaDominio.LongitudMaxima(GuardiaDominio.NoEsNullOVacio(cuentaContable, nameof(cuentaContable)), 20, nameof(cuentaContable))!;
        Observaciones = GuardiaDominio.LongitudMaxima(GuardiaDominio.NormalizarString(observaciones, nameof(observaciones)), 500, nameof(observaciones));
        if (Clabe is null && NumeroCuenta is null)
            throw new ExcepcionDominio("La cuenta bancaria requiere CLABE o número de cuenta.", TipoErrorDominio.Validacion, nameof(clabe));
        EsPrincipal = esPrincipal;
    }

    private void Tocar(int actualizadoPorId)
    {
        ActualizadoPorId = GuardiaDominio.MayorACero(actualizadoPorId, nameof(actualizadoPorId));
        FechaActualizacion = DateTime.UtcNow;
    }
}
