using System.Collections.ObjectModel;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Domain.Excepciones;
using SinergyRP.Domain.Guardias;

namespace SinergyRP.Domain.Entidades.Administrativo.Cxp;

public class Proveedor : EntidadBase, IEliminacionLogica, ICreacionActualizacion, ICreacionActualizacionPor
{
    public int OrganizacionId { get; private set; }
    public string Codigo { get; private set; } = string.Empty;
    public bool Activo { get; private set; }
    public DateOnly FechaAlta { get; private set; }
    public string RazonSocial { get; private set; } = string.Empty;
    public string? NombreComercial { get; private set; }
    public string? TipoPersona { get; private set; }
    public string? Rfc { get; private set; }
    public string? IdentificadorFiscalExtranjero { get; private set; }
    public int RegimenFiscalId { get; private set; }
    public string? CuentaContable { get; private set; }
    public int DiasCredito { get; private set; }
    public decimal? LimiteCredito { get; private set; }
    public int? MonedaPredeterminadaId { get; private set; }
    public int? FormaPagoPredeterminadaId { get; private set; }
    public int? MetodoPagoPredeterminadoId { get; private set; }
    public bool EsPagoContrarrecibo { get; private set; }
    public string? Observaciones { get; private set; }
    public DateTime? FechaEliminacion { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    public Organizacion Organizacion { get; private set; } = null!;
    public RegimenFiscal RegimenFiscal { get; private set; } = null!;
    public Moneda? MonedaPredeterminada { get; private set; }
    public FormaPagoSat? FormaPagoPredeterminada { get; private set; }
    public MetodoPagoSat? MetodoPagoPredeterminado { get; private set; }

    private readonly Collection<ProveedorUnidadNegocio> _unidadesNegocio = new();
    public IReadOnlyCollection<ProveedorUnidadNegocio> UnidadesNegocio => _unidadesNegocio;

    private readonly Collection<DomicilioProveedor> _domicilios = new();
    public IReadOnlyCollection<DomicilioProveedor> Domicilios => _domicilios;

    private readonly Collection<ContactoProveedor> _contactos = new();
    public IReadOnlyCollection<ContactoProveedor> Contactos => _contactos;

    private readonly Collection<CuentaBancariaProveedor> _cuentasBancarias = new();
    public IReadOnlyCollection<CuentaBancariaProveedor> CuentasBancarias => _cuentasBancarias;

    public Proveedor(
        int organizacionId,
        string codigo,
        string razonSocial,
        int regimenFiscalId,
        int? creadoPorId,
        string? rfc = null,
        string? nombreComercial = null,
        string? tipoPersona = null,
        string? identificadorFiscalExtranjero = null,
        string? cuentaContable = null,
        int diasCredito = 0,
        decimal? limiteCredito = null,
        int? monedaPredeterminadaId = null,
        int? formaPagoPredeterminadaId = null,
        int? metodoPagoPredeterminadoId = null,
        bool esPagoContrarrecibo = false,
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
        CuentaContable = GuardiaDominio.NormalizarString(cuentaContable, nameof(cuentaContable));
        if (diasCredito < 0)
            throw new ExcepcionDominio("Los días de crédito no pueden ser negativos.", TipoErrorDominio.Validacion, nameof(diasCredito));
        DiasCredito = diasCredito;
        if (limiteCredito < 0)
            throw new ExcepcionDominio("El límite de crédito no puede ser negativo.", TipoErrorDominio.Validacion, nameof(limiteCredito));
        LimiteCredito = limiteCredito;
        MonedaPredeterminadaId = GuardiaDominio.NormalizarIdOpcional(monedaPredeterminadaId, nameof(monedaPredeterminadaId));
        FormaPagoPredeterminadaId = GuardiaDominio.NormalizarIdOpcional(formaPagoPredeterminadaId, nameof(formaPagoPredeterminadaId));
        MetodoPagoPredeterminadoId = GuardiaDominio.NormalizarIdOpcional(metodoPagoPredeterminadoId, nameof(metodoPagoPredeterminadoId));
        EsPagoContrarrecibo = esPagoContrarrecibo;
        Observaciones = GuardiaDominio.NormalizarString(observaciones, nameof(observaciones));
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        Activo = true;
        FechaAlta = DateOnly.FromDateTime(DateTime.UtcNow);
        FechaCreacion = DateTime.UtcNow;
    }

    public void DefinirNombreComercial(string? nombreComercial, int actualizadoPorId)
    {
        NombreComercial = GuardiaDominio.NormalizarString(nombreComercial, nameof(nombreComercial));
        Tocar(actualizadoPorId);
    }

    public void DefinirContrarrecibo(bool esPagoContrarrecibo, int actualizadoPorId)
    {
        EsPagoContrarrecibo = esPagoContrarrecibo;
        Tocar(actualizadoPorId);
    }

    public CuentaBancariaProveedor AgregarCuentaBancaria(
    string banco, int monedaId, string? clabe, int actualizadoPorId)
    {
        
        var cuenta = new CuentaBancariaProveedor(Id, banco, monedaId, clabe);
        _cuentasBancarias.Add(cuenta);
        Tocar(actualizadoPorId);
        return cuenta;
    }

    private void Tocar(int actualizadoPorId)
    {
        ActualizadoPorId = GuardiaDominio.MayorACero(actualizadoPorId, nameof(actualizadoPorId));
        FechaActualizacion = DateTime.UtcNow;
    }
}
