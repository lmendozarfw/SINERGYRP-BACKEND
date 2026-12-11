using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxc;

public class DomicilioCliente : EntidadBase
{
    public int ClienteId { get; private set; }
    public string TipoDomicilio { get; private set; } = string.Empty;
    public string? Alias { get; private set; }
    public string? NombreReceptor { get; private set; }
    public string Calle { get; private set; }
    public string NumeroExterior { get; private set; }
    public string? NumeroInterior { get; private set; }
    public string Colonia { get; private set; }
    public string CodigoPostal { get; private set; }
    public int MunicipioId { get; private set; }
    public int PaisId { get; private set; }
    public int EstadoId { get; private set; }
    public string? Telefono { get; private set; }
    public string? Referencias { get; private set; }
    public bool EsPrincipal { get; private set; }
    public bool Activo { get; private set; }

    public Cliente Cliente { get; private set; } = null!;
    public Pais Pais { get; private set; } = null!;
    public Estado Estado { get; private set; } = null!;
    public Municipio Municipio { get; private set; } = null!;

    public DomicilioCliente(
        int clienteId,
        string tipoDomicilio,
        string calle,
        string numeroExterior,
        int paisId,
        int estadoId,
        int municipioId,
        string colonia,
        string codigoPostal,
        string? alias = null,
        string? nombreReceptor = null,
        string? numeroInterior = null,
        string? telefono = null,
        string? referencias = null,
        bool esPrincipal = false)
    {
        ClienteId = GuardiaDominio.MayorACero(clienteId, nameof(clienteId));
        TipoDomicilio = GuardiaDominio.NoEsNullOVacio(tipoDomicilio, nameof(tipoDomicilio));
        Alias = GuardiaDominio.NormalizarString(alias, nameof(alias));
        NombreReceptor = GuardiaDominio.NormalizarString(nombreReceptor, nameof(nombreReceptor));
        Calle = GuardiaDominio.NoEsNullOVacio(calle, nameof(calle));
        NumeroExterior = GuardiaDominio.NoEsNullOVacio(numeroExterior, nameof(numeroExterior));
        NumeroInterior = GuardiaDominio.NormalizarString(numeroInterior, nameof(numeroInterior));
        Colonia = GuardiaDominio.NoEsNullOVacio(colonia, nameof(colonia));
        CodigoPostal = GuardiaDominio.NoEsNullOVacio(codigoPostal, nameof(codigoPostal));
        PaisId = GuardiaDominio.IdNumerico(paisId, nameof(paisId));
        EstadoId = GuardiaDominio.IdNumerico(estadoId, nameof(estadoId));
        MunicipioId = GuardiaDominio.IdNumerico(municipioId, nameof(municipioId));
        Telefono = GuardiaDominio.NormalizarString(telefono, nameof(telefono));
        Referencias = GuardiaDominio.NormalizarString(referencias, nameof(referencias));
        EsPrincipal = esPrincipal;
        Activo = true;
    }

    public void Actualizar(
        string tipoDomicilio,
        string calle,
        string numeroExterior,
        int paisId,
        int estadoId,
        int municipioId,
        string colonia,
        string codigoPostal,
        string? alias = null,
        string? nombreReceptor = null,
        string? numeroInterior = null,
        string? telefono = null,
        string? referencias = null,
        bool esPrincipal = false)
    {
        TipoDomicilio = GuardiaDominio.NoEsNullOVacio(tipoDomicilio, nameof(tipoDomicilio));
        Alias = GuardiaDominio.NormalizarString(alias, nameof(alias));
        NombreReceptor = GuardiaDominio.NormalizarString(nombreReceptor, nameof(nombreReceptor));
        Calle = GuardiaDominio.NoEsNullOVacio(calle, nameof(calle));
        NumeroExterior = GuardiaDominio.NoEsNullOVacio(numeroExterior, nameof(numeroExterior));
        NumeroInterior = GuardiaDominio.NormalizarString(numeroInterior, nameof(numeroInterior));
        Colonia = GuardiaDominio.NoEsNullOVacio(colonia, nameof(colonia));
        CodigoPostal = GuardiaDominio.NoEsNullOVacio(codigoPostal, nameof(codigoPostal));
        PaisId = GuardiaDominio.IdNumerico(paisId, nameof(paisId));
        EstadoId = GuardiaDominio.IdNumerico(estadoId, nameof(estadoId));
        MunicipioId = GuardiaDominio.IdNumerico(municipioId, nameof(municipioId));
        Telefono = GuardiaDominio.NormalizarString(telefono, nameof(telefono));
        Referencias = GuardiaDominio.NormalizarString(referencias, nameof(referencias));
        EsPrincipal = esPrincipal;
    }

    public void MarcarPrincipal(bool esPrincipal)
    {
        EsPrincipal = esPrincipal;
    }
}
