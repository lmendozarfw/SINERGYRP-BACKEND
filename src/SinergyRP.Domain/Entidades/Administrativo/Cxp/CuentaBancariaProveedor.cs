using System.Text.RegularExpressions;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Domain.Excepciones;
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
        Aplicar(banco, monedaId, titularCuenta, nombreCuenta, numeroCuenta, clabe, swift, observaciones);
        Activo = true;
    }

    public void Actualizar(
        string banco, int monedaId, string? titularCuenta, string? nombreCuenta, string? numeroCuenta,
        string? clabe, string? swift, string? observaciones, bool activo)
    {
        Aplicar(banco, monedaId, titularCuenta, nombreCuenta, numeroCuenta, clabe, swift, observaciones);
        Activo = activo;
    }

    private void Aplicar(
        string banco, int monedaId, string? titularCuenta, string? nombreCuenta, string? numeroCuenta,
        string? clabe, string? swift, string? observaciones)
    {
        Banco = Acotar(GuardiaDominio.NoEsNullOVacio(banco, nameof(banco)), 150, nameof(banco));
        NombreCuenta = Acotar(GuardiaDominio.NormalizarString(nombreCuenta, nameof(nombreCuenta)), 150, nameof(nombreCuenta));
        TitularCuenta = Acotar(GuardiaDominio.NormalizarString(titularCuenta, nameof(titularCuenta)), 150, nameof(titularCuenta));
        NumeroCuenta = Acotar(GuardiaDominio.NormalizarString(numeroCuenta, nameof(numeroCuenta)), 50, nameof(numeroCuenta));
        Clabe = NormalizarClabe(clabe);
        Swift = Acotar(GuardiaDominio.NormalizarString(swift, nameof(swift))?.ToUpperInvariant(), 11, nameof(swift));
        MonedaId = GuardiaDominio.MayorACero(monedaId, nameof(monedaId));
        Observaciones = Acotar(GuardiaDominio.NormalizarString(observaciones, nameof(observaciones)), 500, nameof(observaciones));
        if (Clabe is null && NumeroCuenta is null)
            throw new ExcepcionDominio("La cuenta bancaria requiere CLABE o número de cuenta.", TipoErrorDominio.Validacion, nameof(clabe));
    }

    private static string? NormalizarClabe(string? clabe)
    {
        var valor = GuardiaDominio.NormalizarString(clabe, nameof(clabe));
        if (valor is null)
            return null;
        if (!Regex.IsMatch(valor, @"^\d{18}$"))
            throw new ExcepcionDominio("La CLABE debe tener 18 dígitos.", TipoErrorDominio.Validacion, nameof(clabe));
        return valor;
    }

    private static string? Acotar(string? valor, int maximo, string nombre)
    {
        if (valor is null)
            return null;
        if (valor.Length > maximo)
            throw new ExcepcionDominio($"La propiedad {nombre} no puede exceder {maximo} caracteres.", TipoErrorDominio.Validacion, nombre);
        return valor;
    }
}
