using System.Collections.ObjectModel;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxc;

public class Cliente : EntidadBase, IEliminacionLogica, ICreacionActualizacion, ICreacionActualizacionPor
{
    public int OrganizacionId { get; private set; }
    public string Codigo { get; private set; } = string.Empty;
    public string RazonSocial { get; private set; } = string.Empty;
    public string? NombreComercial { get; private set; }
    public string? TipoPersona { get; private set; }
    public string? Rfc { get; private set; }
    public string? IdentificadorFiscalExtranjero { get; private set; }
    public int RegimenFiscalId { get; private set; }
    public int TipoIvaId { get; private set; }
    public string? CuentaContable { get; private set; }
    public int? UsoCfdiPredeterminadoId { get; private set; }
    public int? FormaPagoPredeterminadaId { get; private set; }
    public int? MetodoPagoPredeterminadoId { get; private set; }
    public decimal? LimiteCredito { get; private set; }
    public int? DiasCredito { get; private set; }
    public string? Observaciones { get; private set; }
    public bool Activo { get; private set; }
    public DateTime? FechaEliminacion { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    public Organizacion Organizacion { get; private set; } = null!;
    public RegimenFiscal RegimenFiscal { get; private set; } = null!;
    public UsoCfdiSat? UsoCfdiPredeterminado { get; private set; }
    public FormaPagoSat? FormaPagoPredeterminada { get; private set; }
    public MetodoPagoSat? MetodoPagoPredeterminado { get; private set; }

    private readonly Collection<ClienteUnidadNegocio> _unidadesNegocio = new();
    public IReadOnlyCollection<ClienteUnidadNegocio> UnidadesNegocio => _unidadesNegocio;

    private readonly Collection<DomicilioCliente> _domicilios = new();
    public IReadOnlyCollection<DomicilioCliente> Domicilios => _domicilios;

    private readonly Collection<ContactoCliente> _contactos = new();
    public IReadOnlyCollection<ContactoCliente> Contactos => _contactos;

    private readonly Collection<CuentaBancariaCliente> _cuentasBancarias = new();
    public IReadOnlyCollection<CuentaBancariaCliente> CuentasBancarias => _cuentasBancarias;

    public Cliente(
        int organizacionId,
        string codigo,
        string razonSocial,
        int regimenFiscalId,
        int tipoIvaId,
        int? creadoPorId,
        string? rfc = null,
        string? nombreComercial = null,
        string? tipoPersona = null,
        string? identificadorFiscalExtranjero = null,
        string? cuentaContable = null,
        int? usoCfdiPredeterminadoId = null,
        int? formaPagoPredeterminadaId = null,
        int? metodoPagoPredeterminadoId = null,
        decimal? limiteCredito = null,
        int? diasCredito = null,
        string? observaciones = null)
    {
        OrganizacionId = GuardiaDominio.MayorACero(organizacionId, nameof(organizacionId));
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        RazonSocial = GuardiaDominio.NoEsNullOVacio(razonSocial, nameof(razonSocial));
        NombreComercial = GuardiaDominio.NormalizarString(nombreComercial, nameof(nombreComercial));
        TipoPersona = GuardiaDominio.NormalizarString(tipoPersona, nameof(tipoPersona));
        Rfc = GuardiaDominio.NormalizarString(rfc, nameof(rfc));
        IdentificadorFiscalExtranjero = GuardiaDominio.NormalizarString(identificadorFiscalExtranjero, nameof(identificadorFiscalExtranjero));
        RegimenFiscalId = GuardiaDominio.MayorACero(regimenFiscalId, nameof(regimenFiscalId));
        TipoIvaId = GuardiaDominio.MayorACero(tipoIvaId, nameof(tipoIvaId));
        CuentaContable = GuardiaDominio.NormalizarString(cuentaContable, nameof(cuentaContable));
        UsoCfdiPredeterminadoId = GuardiaDominio.NormalizarIdOpcional(usoCfdiPredeterminadoId, nameof(usoCfdiPredeterminadoId));
        FormaPagoPredeterminadaId = GuardiaDominio.NormalizarIdOpcional(formaPagoPredeterminadaId, nameof(formaPagoPredeterminadaId));
        MetodoPagoPredeterminadoId = GuardiaDominio.NormalizarIdOpcional(metodoPagoPredeterminadoId, nameof(metodoPagoPredeterminadoId));

        if (limiteCredito < 0)
        {
            throw new ExcepcionDominio("El límite de crédito no puede ser negativo.", TipoErrorDominio.Validacion, nameof(limiteCredito));
        }
        LimiteCredito = limiteCredito;

        if (diasCredito < 0)
        {
            throw new ExcepcionDominio("Los días de crédito no pueden ser negativos.", TipoErrorDominio.Validacion, nameof(diasCredito));
        }
        DiasCredito = diasCredito;

        Observaciones = GuardiaDominio.NormalizarString(observaciones, nameof(observaciones));
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        Activo = true;
        FechaCreacion = DateTime.UtcNow;
    }

    public void DefinirNombreComercial(string? nombreComercial, int actualizadoPorId)
    {
        NombreComercial = GuardiaDominio.NormalizarString(nombreComercial, nameof(nombreComercial));
        ActualizadoPorId = GuardiaDominio.MayorACero(actualizadoPorId, nameof(actualizadoPorId));
        FechaActualizacion = DateTime.UtcNow;
    }
}
