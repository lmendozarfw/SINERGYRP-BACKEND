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
    public string NombreComercial { get; private set; } = string.Empty;
    public TipoPersona TipoPersona { get; private set; }
    public string Rfc { get; private set; } = string.Empty;
    public string? IdentificadorFiscalExtranjero { get; private set; }
    public int? RegimenFiscalId { get; private set; }
    public int? TipoIvaId { get; private set; }
    public string? CuentaContable { get; private set; }
    public int? UsoCfdiPredeterminadoId { get; private set; }
    public int? FormaPagoPredeterminadaId { get; private set; }
    public int? MetodoPagoPredeterminadoId { get; private set; }
    public decimal? LimiteCredito { get; private set; }
    public int? DiasCredito { get; private set; }
    public int? ClasificacionClienteId { get; private set; }
    public string? Observaciones { get; private set; }
    public bool Activo { get; private set; }
    public DateTime? FechaEliminacion { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaActualizacion { get; private set; }
    public int? CreadoPorId { get; private set; }
    public int? ActualizadoPorId { get; private set; }

    public Organizacion Organizacion { get; private set; } = null!;
    public RegimenFiscal? RegimenFiscal { get; private set; }
    public TipoIva? TipoIva { get; private set; }
    public UsoCfdiSat? UsoCfdiPredeterminado { get; private set; }
    public FormaPagoSat? FormaPagoPredeterminada { get; private set; }
    public MetodoPagoSat? MetodoPagoPredeterminado { get; private set; }
    public ClasificacionCliente? Clasificacion { get; private set; }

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
        TipoPersona tipoPersona,
        string rfc,
        string nombreComercial,
        int? creadoPorId,
        string? identificadorFiscalExtranjero = null)
    {
        OrganizacionId = GuardiaDominio.MayorACero(organizacionId, nameof(organizacionId));
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        RazonSocial = GuardiaDominio.NoEsNullOVacio(razonSocial, nameof(razonSocial));
        TipoPersona = GuardiaDominio.EstaEnEnum<TipoPersona>(tipoPersona, nameof(tipoPersona));
        Rfc = GuardiaDominio.NoEsNullOVacio(rfc, nameof(rfc)).ToUpperInvariant();
        NombreComercial = GuardiaDominio.NoEsNullOVacio(nombreComercial, nameof(nombreComercial));
        IdentificadorFiscalExtranjero = GuardiaDominio.NormalizarString(identificadorFiscalExtranjero, nameof(identificadorFiscalExtranjero));
        CreadoPorId = GuardiaDominio.IdNumerico(creadoPorId, nameof(creadoPorId));
        Activo = true;
        FechaCreacion = DateTime.UtcNow;
    }

    public void DefinirNombreComercial(string nombreComercial, int actualizadoPorId)
    {
        AsegurarActivo();
        NombreComercial = GuardiaDominio.NoEsNullOVacio(nombreComercial, nameof(nombreComercial));
        Tocar(actualizadoPorId);
    }

    public void ActualizarInformacionGeneral(
        string codigo,
        TipoPersona tipoPersona,
        string rfc,
        string razonSocial,
        string nombreComercial,
        string? identificadorFiscalExtranjero,
        int actualizadoPorId)
    {
        AsegurarActivo();
        Codigo = GuardiaDominio.NoEsNullOVacio(codigo, nameof(codigo));
        TipoPersona = GuardiaDominio.EstaEnEnum<TipoPersona>(tipoPersona, nameof(tipoPersona));
        Rfc = GuardiaDominio.NoEsNullOVacio(rfc, nameof(rfc)).ToUpperInvariant();
        RazonSocial = GuardiaDominio.NoEsNullOVacio(razonSocial, nameof(razonSocial));
        NombreComercial = GuardiaDominio.NoEsNullOVacio(nombreComercial, nameof(nombreComercial));
        IdentificadorFiscalExtranjero = GuardiaDominio.NormalizarString(identificadorFiscalExtranjero, nameof(identificadorFiscalExtranjero));
        Tocar(actualizadoPorId);
    }

    public void AsignarClasificacion(ClasificacionCliente? clasificacion, int actualizadoPorId)
    {
        AsegurarActivo();
        if (clasificacion is null)
        {
            ClasificacionClienteId = null;
            Clasificacion = null;
            Tocar(actualizadoPorId);
            return;
        }

        if (clasificacion.OrganizacionId != OrganizacionId)
            throw new ExcepcionDominio("La clasificación no pertenece a la organización del cliente.", TipoErrorDominio.ReglaNegocio, nameof(clasificacion));
        if (clasificacion.FechaEliminacion is not null)
            throw new ExcepcionDominio("La clasificación está eliminada.", TipoErrorDominio.ReglaNegocio, nameof(clasificacion));
        if (!clasificacion.Activo && clasificacion.Id != ClasificacionClienteId)
            throw new ExcepcionDominio("La clasificación no está activa.", TipoErrorDominio.ReglaNegocio, nameof(clasificacion));

        ClasificacionClienteId = GuardiaDominio.MayorACero(clasificacion.Id, nameof(clasificacion));
        Clasificacion = clasificacion;
        Tocar(actualizadoPorId);
    }

    public void ActualizarInformacionFiscal(
        RegimenFiscal? regimenFiscal,
        string? cuentaContable,
        TipoIva? tipoIva,
        UsoCfdiSat? usoCfdiSat,
        int actualizadoPorId)
    {
        AsegurarActivo();

        if (regimenFiscal is not null)
        {
            if (!regimenFiscal.Activo)
            {
                throw new ExcepcionDominio("El cliente no se puede asignar a un régimen fiscal inactivo.", TipoErrorDominio.ReglaNegocio, nameof(regimenFiscal));
            }
            ValidarRegimenFiscalPorTipoPersona(regimenFiscal);
        }

        if (tipoIva is not null && !tipoIva.Activo)
        {
            throw new ExcepcionDominio("El cliente no se puede asignar a un tipo de IVA inactivo.", TipoErrorDominio.ReglaNegocio, nameof(tipoIva));
        }

        if (usoCfdiSat is not null)
        {
            if (!usoCfdiSat.Activo)
            {
                throw new ExcepcionDominio("El cliente no se puede asignar a un uso CFDI inactivo.", TipoErrorDominio.ReglaNegocio, nameof(usoCfdiSat));
            }
            ValidarUsoCfdiPorTipoPersona(usoCfdiSat);
        }

        RegimenFiscalId = regimenFiscal is null ? null : GuardiaDominio.MayorACero(regimenFiscal.Id, nameof(regimenFiscal));
        RegimenFiscal = regimenFiscal;
        TipoIvaId = tipoIva is null ? null : GuardiaDominio.MayorACero(tipoIva.Id, nameof(tipoIva));
        TipoIva = tipoIva;
        CuentaContable = GuardiaDominio.NormalizarString(cuentaContable, nameof(cuentaContable));
        UsoCfdiPredeterminadoId = usoCfdiSat is null ? null : GuardiaDominio.MayorACero(usoCfdiSat.Id, nameof(usoCfdiSat));
        UsoCfdiPredeterminado = usoCfdiSat;
        Tocar(actualizadoPorId);
    }

    public void ActualizarInformacionDeCredito(
        FormaPagoSat? formaPagoSat,
        MetodoPagoSat? metodoPagoSat,
        decimal? limiteCredito,
        int? diasCredito,
        string? observaciones,
        int actualizadoPorId)
    {
        AsegurarActivo();

        if (limiteCredito < 0)
        {
            throw new ExcepcionDominio("El límite de crédito no puede ser negativo.", TipoErrorDominio.Validacion, nameof(limiteCredito));
        }
        if (diasCredito < 0)
        {
            throw new ExcepcionDominio("Los días de crédito no pueden ser negativos.", TipoErrorDominio.Validacion, nameof(diasCredito));
        }
        if (formaPagoSat is not null && !formaPagoSat.Activo)
        {
            throw new ExcepcionDominio("El cliente no se puede asignar a una forma de pago inactiva.", TipoErrorDominio.ReglaNegocio, nameof(formaPagoSat));
        }
        if (metodoPagoSat is not null && !metodoPagoSat.Activo)
        {
            throw new ExcepcionDominio("El cliente no se puede asignar a un método de pago inactivo.", TipoErrorDominio.ReglaNegocio, nameof(metodoPagoSat));
        }

        FormaPagoPredeterminadaId = formaPagoSat is null ? null : GuardiaDominio.MayorACero(formaPagoSat.Id, nameof(formaPagoSat));
        FormaPagoPredeterminada = formaPagoSat;
        MetodoPagoPredeterminadoId = metodoPagoSat is null ? null : GuardiaDominio.MayorACero(metodoPagoSat.Id, nameof(metodoPagoSat));
        MetodoPagoPredeterminado = metodoPagoSat;
        LimiteCredito = limiteCredito;
        DiasCredito = diasCredito;
        Observaciones = GuardiaDominio.NormalizarString(observaciones, nameof(observaciones));
        Tocar(actualizadoPorId);
    }

    public void Desactivar(int actualizadoPorId)
    {
        if (!Activo)
        {
            throw new ExcepcionDominio("El cliente ya está desactivado.", TipoErrorDominio.ReglaNegocio, nameof(Activo));
        }
        Activo = false;
        FechaEliminacion = DateTime.UtcNow;
        Tocar(actualizadoPorId);
    }

    public void Activar(int actualizadoPorId)
    {
        if (Activo)
        {
            throw new ExcepcionDominio("El cliente ya está activado.", TipoErrorDominio.ReglaNegocio, nameof(Activo));
        }
        Activo = true;
        FechaEliminacion = null;
        Tocar(actualizadoPorId);
    }

    public DomicilioCliente AgregarDomicilio(
        string tipoDomicilio,
        string calle,
        string numeroExterior,
        int paisId,
        int estadoId,
        int municipioId,
        string colonia,
        string codigoPostal,
        int actualizadoPorId,
        string? alias = null,
        string? nombreReceptor = null,
        string? numeroInterior = null,
        string? telefono = null,
        string? referencias = null,
        bool esPrincipal = false)
    {
        AsegurarActivo();

        var domicilio = new DomicilioCliente(
            Id, 
            tipoDomicilio, calle, numeroExterior, 
            paisId, estadoId, municipioId, colonia, codigoPostal,
            alias, nombreReceptor, numeroInterior,
            telefono, referencias, esPrincipal
        );

        if (esPrincipal)
        {
            QuitarPrincipalDomicilio();
        }

        _domicilios.Add(domicilio);
        Tocar(actualizadoPorId);
        return domicilio;
    }

    public void ActualizarDomicilio(
        int domicilioId,
        string tipoDomicilio,
        string calle,
        string numeroExterior,
        int paisId,
        int estadoId,
        int municipioId,
        string colonia,
        string codigoPostal,
        int actualizadoPorId,
        string? alias = null,
        string? nombreReceptor = null,
        string? numeroInterior = null,
        string? telefono = null,
        string? referencias = null,
        bool esPrincipal = false)
    {
        AsegurarActivo();

        var domicilio = ObtenerDomicilio(domicilioId);
        if (esPrincipal)
        {
            QuitarPrincipalDomicilio();
        }

        domicilio.Actualizar(
            tipoDomicilio, calle, numeroExterior, 
            paisId, estadoId, municipioId, colonia, codigoPostal,
            alias, nombreReceptor, numeroInterior,
            telefono, referencias, esPrincipal
        );
        Tocar(actualizadoPorId);
    }

    public void EliminarDomicilio(int domicilioId, int actualizadoPorId)
    {
        AsegurarActivo();

        var domicilio = ObtenerDomicilio(domicilioId);
        _domicilios.Remove(domicilio);
        Tocar(actualizadoPorId);
    }

    public ContactoCliente AgregarContacto(
        string nombre,
        int actualizadoPorId,
        string? puesto = null,
        string? tipoContacto = null,
        string? telefono = null,
        string? email = null,
        bool esPrincipal = false)
    {
        AsegurarActivo();

        var contacto = new ContactoCliente(Id, nombre, puesto, tipoContacto, telefono, email, esPrincipal);

        if (esPrincipal)
        {
            QuitarPrincipalContacto();
        }

        _contactos.Add(contacto);
        Tocar(actualizadoPorId);
        return contacto;
    }

    public void ActualizarContacto(
        int contactoId,
        string nombre,
        int actualizadoPorId,
        string? puesto = null,
        string? tipoContacto = null,
        string? telefono = null,
        string? email = null,
        bool esPrincipal = false)
    {
        AsegurarActivo();

        var contacto = ObtenerContacto(contactoId);
        if (esPrincipal)
        {
            QuitarPrincipalContacto();
        }

        contacto.Actualizar(nombre, puesto, tipoContacto, telefono, email, esPrincipal);
        Tocar(actualizadoPorId);
    }

    public void EliminarContacto(int contactoId, int actualizadoPorId)
    {
        AsegurarActivo();

        var contacto = ObtenerContacto(contactoId);
        _contactos.Remove(contacto);
        Tocar(actualizadoPorId);
    }

    public CuentaBancariaCliente AgregarCuentaBancaria(
        string banco,
        int monedaId,
        string titularCuenta,
        int actualizadoPorId,
        string? nombreCuenta = null,
        string? numeroCuenta = null,
        string? clabe = null,
        string? observaciones = null)
    {
        AsegurarActivo();

        var cuenta = new CuentaBancariaCliente(
            Id, banco, monedaId, titularCuenta, nombreCuenta, numeroCuenta, clabe, observaciones);

        _cuentasBancarias.Add(cuenta);
        Tocar(actualizadoPorId);
        return cuenta;
    }

    public void ActualizarCuentaBancaria(
        int cuentaBancariaId,
        string banco,
        int monedaId,
        string titularCuenta,
        int actualizadoPorId,
        string? nombreCuenta = null,
        string? numeroCuenta = null,
        string? clabe = null,
        string? observaciones = null)
    {
        AsegurarActivo();

        var cuenta = ObtenerCuentaBancaria(cuentaBancariaId);
        cuenta.Actualizar(banco, monedaId, titularCuenta, nombreCuenta, numeroCuenta, clabe, observaciones);
        Tocar(actualizadoPorId);
    }

    public void EliminarCuentaBancaria(int cuentaBancariaId, int actualizadoPorId)
    {
        AsegurarActivo();

        var cuenta = ObtenerCuentaBancaria(cuentaBancariaId);
        _cuentasBancarias.Remove(cuenta);
        Tocar(actualizadoPorId);
    }

    private void ValidarRegimenFiscalPorTipoPersona(RegimenFiscal regimenFiscal)
    {
        if (TipoPersona == TipoPersona.Moral && regimenFiscal.AplicaPersonaFisica)
        {
            throw new ExcepcionDominio("El cliente no aplica a un régimen fiscal de persona física.", TipoErrorDominio.ReglaNegocio, nameof(regimenFiscal));
        }
        if (TipoPersona == TipoPersona.Fisca && regimenFiscal.AplicaPersonaMoral)
        {
            throw new ExcepcionDominio("El cliente no aplica a un régimen fiscal de persona moral.", TipoErrorDominio.ReglaNegocio, nameof(regimenFiscal));
        }
    }

    private void ValidarUsoCfdiPorTipoPersona(UsoCfdiSat usoCfdiSat)
    {
        if (TipoPersona == TipoPersona.Moral && usoCfdiSat.AplicaPersonaFisica)
        {
            throw new ExcepcionDominio("El cliente no aplica a un uso CFDI de persona física.", TipoErrorDominio.ReglaNegocio, nameof(usoCfdiSat));
        }
        if (TipoPersona == TipoPersona.Fisca && usoCfdiSat.AplicaPersonaMoral)
        {
            throw new ExcepcionDominio("El cliente no aplica a un uso CFDI de persona moral.", TipoErrorDominio.ReglaNegocio, nameof(usoCfdiSat));
        }
    }

    private DomicilioCliente ObtenerDomicilio(int domicilioId)
    {
        var domicilio = _domicilios.FirstOrDefault(x => x.Id == domicilioId);
        if (domicilio is null)
        {
            throw new ExcepcionDominio("El domicilio no pertenece al cliente.", TipoErrorDominio.ReglaNegocio, nameof(domicilioId));
        }
        return domicilio;
    }

    private ContactoCliente ObtenerContacto(int contactoId)
    {
        var contacto = _contactos.FirstOrDefault(x => x.Id == contactoId);
        if (contacto is null)
        {
            throw new ExcepcionDominio("El contacto no pertenece al cliente.", TipoErrorDominio.ReglaNegocio, nameof(contactoId));
        }
        return contacto;
    }

    private CuentaBancariaCliente ObtenerCuentaBancaria(int cuentaBancariaId)
    {
        var cuenta = _cuentasBancarias.FirstOrDefault(x => x.Id == cuentaBancariaId);
        if (cuenta is null)
        {
            throw new ExcepcionDominio("La cuenta bancaria no pertenece al cliente.", TipoErrorDominio.ReglaNegocio, nameof(cuentaBancariaId));
        }
        return cuenta;
    }

    private void QuitarPrincipalDomicilio()
    {
        foreach (var domicilio in _domicilios)
        {
            domicilio.MarcarPrincipal(false);
        }
    }

    private void QuitarPrincipalContacto()
    {
        foreach (var contacto in _contactos)
        {
            contacto.MarcarPrincipal(false);
        }
    }

    private void AsegurarActivo()
    {
        if (!Activo)
        {
            throw new ExcepcionDominio("El cliente se encuentra inactivo.", TipoErrorDominio.ReglaNegocio, nameof(Activo));
        }
    }

    private void Tocar(int actualizadoPorId)
    {
        ActualizadoPorId = GuardiaDominio.MayorACero(actualizadoPorId, nameof(actualizadoPorId));
        FechaActualizacion = DateTime.UtcNow;
    }
}
