using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxc;

public class CuentaBancariaCliente : EntidadBase
{
    public int ClienteId { get; private set; }
    public string Banco { get; private set; } = string.Empty;
    public string? NombreCuenta { get; private set; }
    public string TitularCuenta { get; private set; }
    public string? NumeroCuenta { get; private set; }
    public string? Clabe { get; private set; }
    public int MonedaId { get; private set; }
    public bool Activo { get; private set; }
    public string? Observaciones { get; private set; }

    public Cliente Cliente { get; private set; } = null!;
    public Moneda Moneda { get; private set; } = null!;

    public CuentaBancariaCliente(
        int clienteId,
        string banco,
        int monedaId,
        string titularCuenta,
        string? nombreCuenta = null,
        string? numeroCuenta = null,
        string? clabe = null,
        string? observaciones = null)
    {
        ClienteId = GuardiaDominio.MayorACero(clienteId, nameof(clienteId));
        Banco = GuardiaDominio.NoEsNullOVacio(banco, nameof(banco));
        NombreCuenta = GuardiaDominio.NormalizarString(nombreCuenta, nameof(nombreCuenta));
        TitularCuenta = GuardiaDominio.NoEsNullOVacio(titularCuenta, nameof(titularCuenta));
        NumeroCuenta = GuardiaDominio.NormalizarString(numeroCuenta, nameof(numeroCuenta));
        Clabe = GuardiaDominio.NormalizarString(clabe, nameof(clabe));
        MonedaId = GuardiaDominio.MayorACero(monedaId, nameof(monedaId));
        Observaciones = GuardiaDominio.NormalizarString(observaciones, nameof(observaciones));
        Activo = true;
    }

    public void Actualizar(
        string banco,
        int monedaId,
        string titularCuenta,
        string? nombreCuenta = null,
        string? numeroCuenta = null,
        string? clabe = null,
        string? observaciones = null)
    {
        Banco = GuardiaDominio.NoEsNullOVacio(banco, nameof(banco));
        NombreCuenta = GuardiaDominio.NormalizarString(nombreCuenta, nameof(nombreCuenta));
        TitularCuenta = GuardiaDominio.NoEsNullOVacio(titularCuenta, nameof(titularCuenta));
        NumeroCuenta = GuardiaDominio.NormalizarString(numeroCuenta, nameof(numeroCuenta));
        Clabe = GuardiaDominio.NormalizarString(clabe, nameof(clabe));
        MonedaId = GuardiaDominio.MayorACero(monedaId, nameof(monedaId));
        Observaciones = GuardiaDominio.NormalizarString(observaciones, nameof(observaciones));
    }
}
