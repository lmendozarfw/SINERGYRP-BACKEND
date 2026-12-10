using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Proveedores;

public sealed record ContactoProveedorSolicitud(
    string Nombre, string? Puesto, string? TipoContacto, string? Telefono, string? Email, bool EsPrincipal);

public sealed record DomicilioProveedorSolicitud(
    string TipoDomicilio, string? Alias, string Calle, string NumeroExterior, string? NumeroInterior,
    string Colonia, string CodigoPostal, string Localidad, int MunicipioId, string? Telefono, string? Referencias, bool EsPrincipal);

public sealed record CuentaBancariaProveedorSolicitud(
    string Banco, int MonedaId, string? NombreCuenta, string? TitularCuenta, string? NumeroCuenta,
    string? Clabe, string? Swift, string? Observaciones);

public sealed record ProveedorUnidadNegocioSolicitud(int UnidadNegocioId, bool EsPrincipal, DateOnly? FechaInicio, DateOnly? FechaFin);

public sealed record CrearProveedorSolicitud(
    string Codigo, string Rfc, string RazonSocial, string? NombreComercial,
    int RegimenFiscalId, int? MonedaPredeterminadaId, bool EsPagoContrarrecibo, int? MonedaCuentaId, string? Clabe, string? Banco,
    string? TipoPersona = null, string? IdentificadorFiscalExtranjero = null, string? CuentaContable = null,
    int DiasCredito = 0, decimal? LimiteCredito = null, int? FormaPagoPredeterminadaId = null,
    int? MetodoPagoPredeterminadoId = null, string? Observaciones = null, string? TitularCuenta = null, string? NumeroCuenta = null,
    IReadOnlyList<ContactoProveedorSolicitud>? Contactos = null,
    IReadOnlyList<DomicilioProveedorSolicitud>? Domicilios = null,
    IReadOnlyList<CuentaBancariaProveedorSolicitud>? CuentasBancarias = null,
    IReadOnlyList<ProveedorUnidadNegocioSolicitud>? UnidadesNegocio = null);

public sealed record CrearProveedorComando(ContextoOperacion Contexto, CrearProveedorSolicitud Solicitud)
    : ISolicitud<Resultado<ProveedorDetalleRespuesta>>;

public sealed class CrearProveedorManejador(IProveedorRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<CrearProveedorComando, Resultado<ProveedorDetalleRespuesta>>
{
    public async Task<Resultado<ProveedorDetalleRespuesta>> Ejecutar(CrearProveedorComando solicitud, CancellationToken cancellationToken)
    {
        var ctx = solicitud.Contexto;
        var datos = solicitud.Solicitud;
        var codigo = datos.Codigo.Trim();
        if (await repositorio.ExistePorCodigoAsync(ctx.OrganizacionId, codigo, cancellationToken))
            return Resultado<ProveedorDetalleRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe un proveedor con ese código.");

        var referencia = await ProveedorReferencias.Cabecera(repositorio, ctx.OrganizacionId, datos.RegimenFiscalId, datos.MonedaPredeterminadaId, datos.FormaPagoPredeterminadaId, datos.MetodoPagoPredeterminadoId, cancellationToken);
        if (referencia is not null)
            return Resultado<ProveedorDetalleRespuesta>.Falla(ErrorOperacion.Validacion, referencia);

        var relaciones = await ValidarRelaciones(ctx.OrganizacionId, datos, cancellationToken);
        if (relaciones is not null)
            return Resultado<ProveedorDetalleRespuesta>.Falla(ErrorOperacion.Validacion, relaciones);

        var proveedor = new Proveedor(
            ctx.OrganizacionId, codigo, datos.RazonSocial, datos.RegimenFiscalId, ctx.UsuarioId, datos.Rfc, datos.NombreComercial,
            datos.TipoPersona, datos.IdentificadorFiscalExtranjero, datos.CuentaContable, datos.DiasCredito, datos.LimiteCredito,
            datos.MonedaPredeterminadaId, datos.FormaPagoPredeterminadaId, datos.MetodoPagoPredeterminadoId,
            datos.EsPagoContrarrecibo, datos.Observaciones);
        repositorio.Agregar(proveedor);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(datos.Banco))
            proveedor.AgregarCuentaBancaria(datos.Banco, datos.MonedaCuentaId!.Value, ctx.UsuarioId, datos.TitularCuenta, numeroCuenta: datos.NumeroCuenta, clabe: datos.Clabe);

        foreach (var contacto in datos.Contactos ?? [])
            proveedor.AgregarContacto(contacto.Nombre, ctx.UsuarioId, contacto.Puesto, contacto.TipoContacto, contacto.Telefono, contacto.Email, contacto.EsPrincipal);
        foreach (var domicilio in datos.Domicilios ?? [])
            proveedor.AgregarDomicilio(domicilio.TipoDomicilio, domicilio.Calle, domicilio.NumeroExterior, domicilio.MunicipioId, domicilio.Colonia, domicilio.CodigoPostal, domicilio.Localidad, ctx.UsuarioId, domicilio.Alias, domicilio.NumeroInterior, domicilio.Telefono, domicilio.Referencias, domicilio.EsPrincipal);
        foreach (var cuenta in datos.CuentasBancarias ?? [])
            proveedor.AgregarCuentaBancaria(cuenta.Banco, cuenta.MonedaId, ctx.UsuarioId, cuenta.TitularCuenta, cuenta.NombreCuenta, cuenta.NumeroCuenta, cuenta.Clabe, cuenta.Swift, cuenta.Observaciones);
        foreach (var unidad in datos.UnidadesNegocio ?? [])
            proveedor.AgregarUnidadNegocio(unidad.UnidadNegocioId, ctx.UsuarioId, unidad.EsPrincipal, unidad.FechaInicio, unidad.FechaFin);

        if (TieneRelaciones(datos))
            await unitOfWork.SaveChangesAsync(cancellationToken);

        return Resultado<ProveedorDetalleRespuesta>.Ok(ProveedorMapa.Detalle(proveedor));
    }

    internal static ProveedorRespuesta Mapa(Proveedor proveedor) => ProveedorMapa.Resumen(proveedor);

    private async Task<string?> ValidarRelaciones(int organizacionId, CrearProveedorSolicitud datos, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(datos.Banco))
        {
            if (datos.MonedaCuentaId is not int monedaCuentaId)
                return "La cuenta bancaria requiere moneda.";
            var moneda = await ProveedorReferencias.Moneda(repositorio, organizacionId, monedaCuentaId, cancellationToken);
            if (moneda is not null)
                return moneda;
        }

        foreach (var domicilio in datos.Domicilios ?? [])
        {
            var municipio = await ProveedorReferencias.Municipio(repositorio, domicilio.MunicipioId, cancellationToken);
            if (municipio is not null)
                return municipio;
        }

        foreach (var cuenta in datos.CuentasBancarias ?? [])
        {
            var moneda = await ProveedorReferencias.Moneda(repositorio, organizacionId, cuenta.MonedaId, cancellationToken);
            if (moneda is not null)
                return moneda;
        }

        foreach (var unidad in datos.UnidadesNegocio ?? [])
        {
            var existe = await ProveedorReferencias.Unidad(repositorio, organizacionId, unidad.UnidadNegocioId, cancellationToken);
            if (existe is not null)
                return existe;
        }

        return null;
    }

    private static bool TieneRelaciones(CrearProveedorSolicitud datos) =>
        !string.IsNullOrWhiteSpace(datos.Banco)
        || datos.Contactos is { Count: > 0 }
        || datos.Domicilios is { Count: > 0 }
        || datos.CuentasBancarias is { Count: > 0 }
        || datos.UnidadesNegocio is { Count: > 0 };
}
