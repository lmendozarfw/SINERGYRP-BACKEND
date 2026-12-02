using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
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
        TipoDomicilio = GuardiaDominio.NoEsNullOVacio(tipoDomicilio, nameof(tipoDomicilio));
        Alias = GuardiaDominio.NormalizarString(alias, nameof(alias));
        Calle = GuardiaDominio.NoEsNullOVacio(calle, nameof(calle));
        NumeroExterior = GuardiaDominio.NoEsNullOVacio(numeroExterior, nameof(numeroExterior));
        NumeroInterior = GuardiaDominio.NormalizarString(numeroInterior, nameof(numeroInterior));
        Colonia = GuardiaDominio.NoEsNullOVacio(colonia, nameof(colonia));
        CodigoPostal = GuardiaDominio.NoEsNullOVacio(codigoPostal, nameof(codigoPostal));
        Localidad = GuardiaDominio.NoEsNullOVacio(localidad, nameof(localidad));
        MunicipioId = GuardiaDominio.MayorACero(municipioId, nameof(municipioId));
        Telefono = GuardiaDominio.NormalizarString(telefono, nameof(telefono));
        Referencias = GuardiaDominio.NormalizarString(referencias, nameof(referencias));
        EsPrincipal = esPrincipal;
        Activo = true;
    }
}
