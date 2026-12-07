using System.Text.RegularExpressions;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

public sealed class EmisorFiscal : EntidadBase, IEliminacionLogica
{
    public int IdOrganizacion { get; private set; }
    public int? IdUnidadNegocio { get; private set; }
    public string Rfc { get; private set; } = string.Empty;
    public string RazonSocial { get; private set; } = string.Empty;
    public int IdRegimenFiscal { get; private set; }
    public string CodigoPostalExpedicion { get; private set; } = string.Empty;
    public bool Activo { get; private set; }
    public DateTime? FechaEliminacion { get; private set; }

    public Organizacion Organizacion { get; private set; } = null!;
    public UnidadNegocio? UnidadNegocio { get; private set; }
    public RegimenFiscal RegimenFiscal { get; private set; } = null!;
    public EmisorFiscal(
        int idOrganizacion,
        int? idUnidadNegocio,
        string rfc,
        string razonSocial,
        int idRegimenFiscal,
        string codigoPostalExpedicion)
    {
        IdOrganizacion = GuardiaDominio.MayorACero(idOrganizacion, nameof(idOrganizacion));
        IdUnidadNegocio = GuardiaDominio.IdNumerico(idUnidadNegocio, nameof(idUnidadNegocio));
        Rfc = EsRfcValido(rfc) ? rfc : throw new ExcepcionDominio("El RFC debe ser válido.", TipoErrorDominio.Validacion, nameof(rfc));
        RazonSocial = GuardiaDominio.NoEsNullOVacio(razonSocial, nameof(razonSocial));
        IdRegimenFiscal = GuardiaDominio.MayorACero(idRegimenFiscal, nameof(idRegimenFiscal));
        CodigoPostalExpedicion = GuardiaDominio.NoEsNullOVacio(codigoPostalExpedicion, nameof(codigoPostalExpedicion));
        Activo = true;
    }

    public void Actualizar(
        int? idUnidadNegocio,
        string rfc,
        string razonSocial,
        int idRegimenFiscal,
        string codigoPostalExpedicion)
    {
        IdUnidadNegocio = GuardiaDominio.IdNumerico(idUnidadNegocio, nameof(idUnidadNegocio));
        Rfc = EsRfcValido(rfc) ? rfc : throw new ExcepcionDominio("El RFC debe ser válido.", TipoErrorDominio.Validacion, nameof(rfc));
        RazonSocial = GuardiaDominio.NoEsNullOVacio(razonSocial, nameof(razonSocial));
        IdRegimenFiscal = GuardiaDominio.MayorACero(idRegimenFiscal, nameof(idRegimenFiscal));
        CodigoPostalExpedicion = GuardiaDominio.NoEsNullOVacio(codigoPostalExpedicion, nameof(codigoPostalExpedicion));
    }

    private static bool EsRfcValido(string? rfc)
    {
        if (string.IsNullOrWhiteSpace(rfc))
        {
            return false;
        }

        var regex = new Regex(@"^[A-ZÑ&]{3}\d{6}[A-Z0-9]{3}$", RegexOptions.IgnoreCase);
        return regex.IsMatch(rfc);
    }

    public void Desactivar()
    {
        if (!Activo)
        {
            throw new ExcepcionDominio("El emisor fiscal ya está desactivado.", TipoErrorDominio.ReglaNegocio);
        }
        Activo = false;
        FechaEliminacion = DateTime.UtcNow;
    }

    public void Activar()
    {
        if (Activo)
        {
            throw new ExcepcionDominio("El emisor fiscal ya está activado.", TipoErrorDominio.ReglaNegocio);
        }
        Activo = true;
        FechaEliminacion = null;
    }
}
