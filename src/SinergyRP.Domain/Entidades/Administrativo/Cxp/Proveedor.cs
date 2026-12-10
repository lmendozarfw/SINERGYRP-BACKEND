using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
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
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        Aplicar(codigo, razonSocial, regimenFiscalId, rfc, nombreComercial, tipoPersona, identificadorFiscalExtranjero,
            cuentaContable, diasCredito, limiteCredito, monedaPredeterminadaId, formaPagoPredeterminadaId,
            metodoPagoPredeterminadoId, esPagoContrarrecibo, observaciones);
        Activo = true;
        FechaAlta = DateOnly.FromDateTime(DateTime.UtcNow);
        FechaCreacion = DateTime.UtcNow;
    }

    public void Actualizar(
        string codigo,
        string razonSocial,
        int regimenFiscalId,
        int actualizadoPorId,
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
        Aplicar(codigo, razonSocial, regimenFiscalId, rfc, nombreComercial, tipoPersona, identificadorFiscalExtranjero,
            cuentaContable, diasCredito, limiteCredito, monedaPredeterminadaId, formaPagoPredeterminadaId,
            metodoPagoPredeterminadoId, esPagoContrarrecibo, observaciones);
        Tocar(actualizadoPorId);
    }

    public void DefinirNombreComercial(string? nombreComercial, int actualizadoPorId)
    {
        NombreComercial = Acotar(GuardiaDominio.NormalizarString(nombreComercial, nameof(nombreComercial)), 250, nameof(nombreComercial));
        Tocar(actualizadoPorId);
    }

    public void DefinirContrarrecibo(bool esPagoContrarrecibo, int actualizadoPorId)
    {
        EsPagoContrarrecibo = esPagoContrarrecibo;
        Tocar(actualizadoPorId);
    }

    public void Desactivar(int actualizadoPorId)
    {
        if (FechaEliminacion is not null)
            throw new ExcepcionDominio("El proveedor ya está eliminado.", TipoErrorDominio.ReglaNegocio);
        Activo = false;
        FechaEliminacion = DateTime.UtcNow;
        Tocar(actualizadoPorId);
    }

    public ContactoProveedor AgregarContacto(
        string nombre, int actualizadoPorId, string? puesto = null, string? tipoContacto = null,
        string? telefono = null, string? email = null, bool esPrincipal = false)
    {
        var contacto = new ContactoProveedor(Id, nombre, puesto, tipoContacto, telefono, email, esPrincipal);
        if (esPrincipal)
            QuitarPrincipal(_contactos, c => c.QuitarPrincipal());
        _contactos.Add(contacto);
        Tocar(actualizadoPorId);
        return contacto;
    }

    public ContactoProveedor? ActualizarContacto(
        int contactoId, string nombre, int actualizadoPorId, string? puesto = null, string? tipoContacto = null,
        string? telefono = null, string? email = null, bool esPrincipal = false, bool activo = true)
    {
        var contacto = _contactos.FirstOrDefault(c => c.Id == contactoId);
        if (contacto is null)
            return null;
        contacto.Actualizar(nombre, puesto, tipoContacto, telefono, email, esPrincipal, activo);
        if (esPrincipal)
            QuitarPrincipal(_contactos.Where(c => c.Id != contactoId), c => c.QuitarPrincipal());
        Tocar(actualizadoPorId);
        return contacto;
    }

    public DomicilioProveedor AgregarDomicilio(
        string tipoDomicilio, string calle, string numeroExterior, int municipioId, string colonia,
        string codigoPostal, string localidad, int actualizadoPorId, string? alias = null,
        string? numeroInterior = null, string? telefono = null, string? referencias = null, bool esPrincipal = false)
    {
        var domicilio = new DomicilioProveedor(Id, tipoDomicilio, calle, numeroExterior, municipioId, colonia, codigoPostal, localidad, alias, numeroInterior, telefono, referencias, esPrincipal);
        if (esPrincipal)
            QuitarPrincipal(_domicilios, d => d.QuitarPrincipal());
        _domicilios.Add(domicilio);
        Tocar(actualizadoPorId);
        return domicilio;
    }

    public DomicilioProveedor? ActualizarDomicilio(
        int domicilioId, string tipoDomicilio, string calle, string numeroExterior, int municipioId, string colonia,
        string codigoPostal, string localidad, int actualizadoPorId, string? alias = null,
        string? numeroInterior = null, string? telefono = null, string? referencias = null, bool esPrincipal = false, bool activo = true)
    {
        var domicilio = _domicilios.FirstOrDefault(d => d.Id == domicilioId);
        if (domicilio is null)
            return null;
        domicilio.Actualizar(tipoDomicilio, calle, numeroExterior, municipioId, colonia, codigoPostal, localidad, alias, numeroInterior, telefono, referencias, esPrincipal, activo);
        if (esPrincipal)
            QuitarPrincipal(_domicilios.Where(d => d.Id != domicilioId), d => d.QuitarPrincipal());
        Tocar(actualizadoPorId);
        return domicilio;
    }

    public CuentaBancariaProveedor AgregarCuentaBancaria(
        string banco, int monedaId, int actualizadoPorId, string? titularCuenta = null, string? nombreCuenta = null,
        string? numeroCuenta = null, string? clabe = null, string? swift = null, string? observaciones = null)
    {
        var cuenta = new CuentaBancariaProveedor(Id, banco, monedaId, titularCuenta, nombreCuenta, numeroCuenta, clabe, swift, observaciones);
        _cuentasBancarias.Add(cuenta);
        Tocar(actualizadoPorId);
        return cuenta;
    }

    public CuentaBancariaProveedor? ActualizarCuentaBancaria(
        int cuentaId, string banco, int monedaId, int actualizadoPorId, string? titularCuenta = null, string? nombreCuenta = null,
        string? numeroCuenta = null, string? clabe = null, string? swift = null, string? observaciones = null, bool activo = true)
    {
        var cuenta = _cuentasBancarias.FirstOrDefault(c => c.Id == cuentaId);
        if (cuenta is null)
            return null;
        cuenta.Actualizar(banco, monedaId, titularCuenta, nombreCuenta, numeroCuenta, clabe, swift, observaciones, activo);
        Tocar(actualizadoPorId);
        return cuenta;
    }

    public ProveedorUnidadNegocio AgregarUnidadNegocio(
        int unidadNegocioId, int actualizadoPorId, bool esPrincipal = false, DateOnly? fechaInicio = null, DateOnly? fechaFin = null)
    {
        if (_unidadesNegocio.Any(u => u.UnidadNegocioId == unidadNegocioId))
            throw new ExcepcionDominio("El proveedor ya está ligado a esa unidad de negocio.", TipoErrorDominio.ReglaNegocio, nameof(unidadNegocioId));
        var vinculo = new ProveedorUnidadNegocio(Id, unidadNegocioId, esPrincipal, fechaInicio, fechaFin);
        if (esPrincipal)
            QuitarPrincipal(_unidadesNegocio, u => u.QuitarPrincipal());
        _unidadesNegocio.Add(vinculo);
        Tocar(actualizadoPorId);
        return vinculo;
    }

    public ProveedorUnidadNegocio? ActualizarUnidadNegocio(
        int vinculoId, int actualizadoPorId, bool esPrincipal = false, DateOnly? fechaInicio = null, DateOnly? fechaFin = null)
    {
        var vinculo = _unidadesNegocio.FirstOrDefault(u => u.Id == vinculoId);
        if (vinculo is null)
            return null;
        vinculo.Actualizar(esPrincipal, fechaInicio, fechaFin);
        if (esPrincipal)
            QuitarPrincipal(_unidadesNegocio.Where(u => u.Id != vinculoId), u => u.QuitarPrincipal());
        Tocar(actualizadoPorId);
        return vinculo;
    }

    public ProveedorUnidadNegocio? RetirarUnidadNegocio(int vinculoId, int actualizadoPorId)
    {
        var vinculo = _unidadesNegocio.FirstOrDefault(u => u.Id == vinculoId);
        if (vinculo is null)
            return null;
        _unidadesNegocio.Remove(vinculo);
        Tocar(actualizadoPorId);
        return vinculo;
    }

    private void Aplicar(
        string codigo, string razonSocial, int regimenFiscalId, string? rfc, string? nombreComercial, string? tipoPersona,
        string? identificadorFiscalExtranjero, string? cuentaContable, int diasCredito, decimal? limiteCredito,
        int? monedaPredeterminadaId, int? formaPagoPredeterminadaId, int? metodoPagoPredeterminadoId,
        bool esPagoContrarrecibo, string? observaciones)
    {
        Codigo = Acotar(GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo)), 30, nameof(codigo));
        RazonSocial = Acotar(GuardiaDominio.NoEsNullOVacio(razonSocial, nameof(razonSocial)), 250, nameof(razonSocial));
        NombreComercial = Acotar(GuardiaDominio.NormalizarString(nombreComercial, nameof(nombreComercial)), 250, nameof(nombreComercial));
        TipoPersona = NormalizarTipoPersona(tipoPersona);
        Rfc = NormalizarRfc(rfc);
        IdentificadorFiscalExtranjero = Acotar(GuardiaDominio.NormalizarString(identificadorFiscalExtranjero, nameof(identificadorFiscalExtranjero)), 30, nameof(identificadorFiscalExtranjero));
        if (TipoPersona == "Extranjero" && IdentificadorFiscalExtranjero is null)
            throw new ExcepcionDominio("El proveedor extranjero requiere identificador fiscal.", TipoErrorDominio.Validacion, nameof(identificadorFiscalExtranjero));
        if (TipoPersona is "Fisica" or "Moral" && Rfc is null)
            throw new ExcepcionDominio("El proveedor nacional requiere RFC.", TipoErrorDominio.Validacion, nameof(rfc));
        RegimenFiscalId = GuardiaDominio.MayorACero(regimenFiscalId, nameof(regimenFiscalId));
        CuentaContable = Acotar(GuardiaDominio.NormalizarString(cuentaContable, nameof(cuentaContable)), 20, nameof(cuentaContable));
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
    }

    private static void QuitarPrincipal<T>(IEnumerable<T> elementos, Action<T> quitar)
    {
        foreach (var elemento in elementos)
            quitar(elemento);
    }

    private static string? NormalizarTipoPersona(string? tipoPersona)
    {
        var tipo = GuardiaDominio.NormalizarString(tipoPersona, nameof(tipoPersona));
        if (tipo is null)
            return null;
        var canonico = tipo.ToUpperInvariant() switch
        {
            "FISICA" or "FÍSICA" => "Fisica",
            "MORAL" => "Moral",
            "EXTRANJERO" or "EXTRANJERA" => "Extranjero",
            _ => throw new ExcepcionDominio("El tipo de persona debe ser Fisica, Moral o Extranjero.", TipoErrorDominio.Validacion, nameof(tipoPersona))
        };
        return canonico;
    }

    private static string? NormalizarRfc(string? rfc)
    {
        var valor = GuardiaDominio.NormalizarString(rfc, nameof(rfc));
        if (valor is null)
            return null;
        valor = valor.ToUpperInvariant();
        if (!Regex.IsMatch(valor, @"^[A-ZÑ&]{3,4}\d{6}[A-Z0-9]{3}$"))
            throw new ExcepcionDominio("El RFC no tiene un formato válido.", TipoErrorDominio.Validacion, nameof(rfc));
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

    private void Tocar(int actualizadoPorId)
    {
        ActualizadoPorId = GuardiaDominio.MayorACero(actualizadoPorId, nameof(actualizadoPorId));
        FechaActualizacion = DateTime.UtcNow;
    }
}
