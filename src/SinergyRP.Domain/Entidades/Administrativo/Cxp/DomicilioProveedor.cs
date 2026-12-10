using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxp;

public class DomicilioProveedor : EntidadBase
{
    public int ProveedorId { get; private set; }
    public string TipoDomicilio { get; private set; } = string.Empty;
    public string? Alias { get; private set; }
    public string Calle { get; private set; } = string.Empty;
    public string NumeroExterior { get; private set; } = string.Empty;
    public string? NumeroInterior { get; private set; }
    public string Colonia { get; private set; } = string.Empty;
    public string CodigoPostal { get; private set; } = string.Empty;
    public string Localidad { get; private set; } = string.Empty;
    public int MunicipioId { get; private set; }
    public string? Telefono { get; private set; }
    public string? Referencias { get; private set; }
    public bool EsPrincipal { get; private set; }
    public bool Activo { get; private set; }

    public Proveedor Proveedor { get; private set; } = null!;
    public Municipio Municipio { get; private set; } = null!;

    public DomicilioProveedor(
        int proveedorId, string tipoDomicilio, string calle, string numeroExterior, int municipioId,
        string colonia, string codigoPostal, string localidad, string? alias = null,
        string? numeroInterior = null, string? telefono = null, string? referencias = null, bool esPrincipal = false)
    {
        ProveedorId = GuardiaDominio.MayorACero(proveedorId, nameof(proveedorId));
        Aplicar(tipoDomicilio, calle, numeroExterior, municipioId, colonia, codigoPostal, localidad, alias, numeroInterior, telefono, referencias, esPrincipal);
        Activo = true;
    }

    public void Actualizar(
        string tipoDomicilio, string calle, string numeroExterior, int municipioId, string colonia,
        string codigoPostal, string localidad, string? alias, string? numeroInterior, string? telefono,
        string? referencias, bool esPrincipal, bool activo)
    {
        Aplicar(tipoDomicilio, calle, numeroExterior, municipioId, colonia, codigoPostal, localidad, alias, numeroInterior, telefono, referencias, esPrincipal);
        Activo = activo;
    }

    public void QuitarPrincipal() => EsPrincipal = false;

    private void Aplicar(
        string tipoDomicilio, string calle, string numeroExterior, int municipioId, string colonia,
        string codigoPostal, string localidad, string? alias, string? numeroInterior, string? telefono,
        string? referencias, bool esPrincipal)
    {
        TipoDomicilio = Acotar(GuardiaDominio.NoEsNullOVacio(tipoDomicilio, nameof(tipoDomicilio)), 30, nameof(tipoDomicilio));
        Alias = GuardiaDominio.NormalizarString(alias, nameof(alias));
        Calle = Acotar(GuardiaDominio.NoEsNullOVacio(calle, nameof(calle)), 200, nameof(calle));
        NumeroExterior = Acotar(GuardiaDominio.NoEsNullOVacio(numeroExterior, nameof(numeroExterior)), 30, nameof(numeroExterior));
        NumeroInterior = GuardiaDominio.NormalizarString(numeroInterior, nameof(numeroInterior));
        Colonia = Acotar(GuardiaDominio.NoEsNullOVacio(colonia, nameof(colonia)), 150, nameof(colonia));
        CodigoPostal = Acotar(GuardiaDominio.NoEsNullOVacio(codigoPostal, nameof(codigoPostal)), 10, nameof(codigoPostal));
        Localidad = Acotar(GuardiaDominio.NoEsNullOVacio(localidad, nameof(localidad)), 150, nameof(localidad));
        MunicipioId = GuardiaDominio.MayorACero(municipioId, nameof(municipioId));
        Telefono = Acotar(GuardiaDominio.NormalizarString(telefono, nameof(telefono)), 50, nameof(telefono));
        Referencias = GuardiaDominio.NormalizarString(referencias, nameof(referencias));
        EsPrincipal = esPrincipal;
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
