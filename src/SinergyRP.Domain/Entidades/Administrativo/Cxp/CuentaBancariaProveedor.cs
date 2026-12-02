using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxp;

public class CuentaBancariaProveedor : EntidadBase
{
    public int ProveedorId { get; private set; }
    public string Banco { get; private set; } = string.Empty;
    public string? NombreCuenta { get; private set; }
    public string? TitularCuenta { get; private set; }
    public string? NumeroCuenta { get; private set; }
    public string? Clabe { get; private set; }
    public int MonedaId { get; private set; }
    public bool Activo { get; private set; }
    public string? Observaciones { get; private set; }
    public string? Swift { get; private set; }

    public Proveedor Proveedor { get; private set; } = null!;
    public Moneda Moneda { get; private set; } = null!;

    public CuentaBancariaProveedor(
        int proveedorId, string banco, int monedaId, string? titularCuenta = null, string? nombreCuenta = null,
        string? numeroCuenta = null, string? clabe = null, string? swift = null, string? observaciones = null)
    {
        ProveedorId = GuardiaDominio.MayorACero(proveedorId, nameof(proveedorId));
        Banco = GuardiaDominio.NoEsNullOVacio(banco, nameof(banco));
        NombreCuenta = GuardiaDominio.NormalizarString(nombreCuenta, nameof(nombreCuenta));
        TitularCuenta = GuardiaDominio.NormalizarString(titularCuenta, nameof(titularCuenta));
        NumeroCuenta = GuardiaDominio.NormalizarString(numeroCuenta, nameof(numeroCuenta));
        Clabe = GuardiaDominio.NormalizarString(clabe, nameof(clabe));
        Swift = GuardiaDominio.NormalizarString(swift, nameof(swift));
        MonedaId = GuardiaDominio.MayorACero(monedaId, nameof(monedaId));
        Observaciones = GuardiaDominio.NormalizarString(observaciones, nameof(observaciones));
        Activo = true;
    }
}
