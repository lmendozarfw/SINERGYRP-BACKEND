using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.CuentasBancarias;

public sealed record CuentaBancariaOrganizacionRespuesta(
    int Id, string Codigo, string Banco, string? NombreCuenta, string TitularCuenta, string? NumeroCuenta,
    string? Clabe, string? Swift, int MonedaId, int? UnidadNegocioId, string CuentaContable,
    bool EsPrincipal, string? Observaciones, bool Activo);

public sealed record CuentaBancariaOrganizacionSelectorRespuesta(int Id, string Codigo, string Banco, string? Clabe, int MonedaId, bool EsPrincipal);

public sealed record CuentaBancariaOrganizacionSolicitud(
    string Codigo, string Banco, string TitularCuenta, int MonedaId, string CuentaContable,
    int? UnidadNegocioId, string? NombreCuenta, string? NumeroCuenta, string? Clabe, string? Swift,
    bool EsPrincipal, string? Observaciones);

public static class CuentaBancariaOrganizacionMapa
{
    public static CuentaBancariaOrganizacionRespuesta Desde(CuentaBancariaOrganizacion c) =>
        new(c.Id, c.Codigo, c.Banco, c.NombreCuenta, c.TitularCuenta, c.NumeroCuenta, c.Clabe, c.Swift,
            c.IdMoneda, c.IdUnidadNegocio, c.CuentaContable, c.EsPrincipal, c.Observaciones, c.Activo);
}

public sealed record CrearCuentaBancariaOrganizacionComando(ContextoOperacion Contexto, CuentaBancariaOrganizacionSolicitud Solicitud)
    : ISolicitud<Resultado<CuentaBancariaOrganizacionRespuesta>>;

public sealed class CrearCuentaBancariaOrganizacionManejador(ICuentaBancariaOrganizacionRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<CrearCuentaBancariaOrganizacionComando, Resultado<CuentaBancariaOrganizacionRespuesta>>
{
    public async Task<Resultado<CuentaBancariaOrganizacionRespuesta>> Ejecutar(CrearCuentaBancariaOrganizacionComando comando, CancellationToken cancellationToken)
    {
        var ctx = comando.Contexto;
        var datos = comando.Solicitud;
        var referencia = await Validar(repositorio, ctx.OrganizacionId, datos, null, cancellationToken);
        if (referencia is not null)
            return Resultado<CuentaBancariaOrganizacionRespuesta>.Falla(referencia.Value.Error, referencia.Value.Detalle);

        if (datos.EsPrincipal)
            await repositorio.QuitarOtrasPrincipalesAsync(ctx.OrganizacionId, null, ctx.UsuarioId, cancellationToken);

        var cuenta = new CuentaBancariaOrganizacion(
            ctx.OrganizacionId, datos.Codigo, datos.Banco, datos.TitularCuenta, datos.MonedaId, datos.CuentaContable, ctx.UsuarioId,
            datos.UnidadNegocioId, datos.NombreCuenta, datos.NumeroCuenta, datos.Clabe, datos.Swift, datos.EsPrincipal, datos.Observaciones);
        repositorio.Agregar(cuenta);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<CuentaBancariaOrganizacionRespuesta>.Ok(CuentaBancariaOrganizacionMapa.Desde(cuenta));
    }

    internal static async Task<(ErrorOperacion Error, string Detalle)?> Validar(
        ICuentaBancariaOrganizacionRepositorio repositorio, int organizacionId, CuentaBancariaOrganizacionSolicitud datos, int? excluirId, CancellationToken cancellationToken)
    {
        var codigo = datos.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(organizacionId, codigo, excluirId, cancellationToken))
            return (ErrorOperacion.Duplicado, "Ya existe una cuenta bancaria con ese código.");
        if (!string.IsNullOrWhiteSpace(datos.Clabe) && await repositorio.ExistePorClabeAsync(organizacionId, datos.Clabe.Trim(), excluirId, cancellationToken))
            return (ErrorOperacion.Duplicado, "Ya existe una cuenta con esa CLABE.");
        if (!await repositorio.ExisteMonedaAsync(organizacionId, datos.MonedaId, cancellationToken))
            return (ErrorOperacion.Validacion, "La moneda no existe en la organización.");
        if (datos.UnidadNegocioId is int unidad && !await repositorio.ExisteUnidadNegocioAsync(organizacionId, unidad, cancellationToken))
            return (ErrorOperacion.Validacion, "La unidad de negocio no existe en la organización.");
        return null;
    }
}

public sealed record ActualizarCuentaBancariaOrganizacionComando(ContextoOperacion Contexto, int Id, CuentaBancariaOrganizacionSolicitud Solicitud)
    : ISolicitud<Resultado<CuentaBancariaOrganizacionRespuesta>>;

public sealed class ActualizarCuentaBancariaOrganizacionManejador(ICuentaBancariaOrganizacionRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<ActualizarCuentaBancariaOrganizacionComando, Resultado<CuentaBancariaOrganizacionRespuesta>>
{
    public async Task<Resultado<CuentaBancariaOrganizacionRespuesta>> Ejecutar(ActualizarCuentaBancariaOrganizacionComando comando, CancellationToken cancellationToken)
    {
        var ctx = comando.Contexto;
        var cuenta = await repositorio.ObtenerPorIdAsync(comando.Id, ctx.OrganizacionId, cancellationToken);
        if (cuenta is null)
            return Resultado<CuentaBancariaOrganizacionRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cuenta bancaria no encontrada.");

        var datos = comando.Solicitud;
        var referencia = await CrearCuentaBancariaOrganizacionManejador.Validar(repositorio, ctx.OrganizacionId, datos, cuenta.Id, cancellationToken);
        if (referencia is not null)
            return Resultado<CuentaBancariaOrganizacionRespuesta>.Falla(referencia.Value.Error, referencia.Value.Detalle);

        if (datos.EsPrincipal)
            await repositorio.QuitarOtrasPrincipalesAsync(ctx.OrganizacionId, cuenta.Id, ctx.UsuarioId, cancellationToken);

        cuenta.Actualizar(datos.Codigo, datos.Banco, datos.TitularCuenta, datos.MonedaId, datos.CuentaContable, ctx.UsuarioId,
            datos.UnidadNegocioId, datos.NombreCuenta, datos.NumeroCuenta, datos.Clabe, datos.Swift, datos.EsPrincipal, datos.Observaciones);
        await repositorio.ActualizarAsync(cuenta, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<CuentaBancariaOrganizacionRespuesta>.Ok(CuentaBancariaOrganizacionMapa.Desde(cuenta));
    }
}

public sealed record ObtenerCuentaBancariaOrganizacionConsulta(ContextoOperacion Contexto, int Id)
    : ISolicitud<Resultado<CuentaBancariaOrganizacionRespuesta>>;

public sealed class ObtenerCuentaBancariaOrganizacionManejador(ICuentaBancariaOrganizacionRepositorio repositorio)
    : IManejadorSolicitud<ObtenerCuentaBancariaOrganizacionConsulta, Resultado<CuentaBancariaOrganizacionRespuesta>>
{
    public async Task<Resultado<CuentaBancariaOrganizacionRespuesta>> Ejecutar(ObtenerCuentaBancariaOrganizacionConsulta solicitud, CancellationToken cancellationToken)
    {
        var cuenta = await repositorio.ObtenerPorIdAsync(solicitud.Id, solicitud.Contexto.OrganizacionId, cancellationToken);
        return cuenta is null
            ? Resultado<CuentaBancariaOrganizacionRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cuenta bancaria no encontrada.")
            : Resultado<CuentaBancariaOrganizacionRespuesta>.Ok(CuentaBancariaOrganizacionMapa.Desde(cuenta));
    }
}

public sealed record ListarCuentasBancariasOrganizacionConsulta(ContextoOperacion Contexto)
    : ISolicitud<IReadOnlyList<CuentaBancariaOrganizacionRespuesta>>;

public sealed class ListarCuentasBancariasOrganizacionManejador(ICuentaBancariaOrganizacionRepositorio repositorio)
    : IManejadorSolicitud<ListarCuentasBancariasOrganizacionConsulta, IReadOnlyList<CuentaBancariaOrganizacionRespuesta>>
{
    public async Task<IReadOnlyList<CuentaBancariaOrganizacionRespuesta>> Ejecutar(ListarCuentasBancariasOrganizacionConsulta solicitud, CancellationToken cancellationToken) =>
        (await repositorio.ListarAsync(solicitud.Contexto.OrganizacionId, cancellationToken))
            .Select(CuentaBancariaOrganizacionMapa.Desde)
            .ToList();
}

public sealed record ListarCuentasBancariasOrganizacionSelectorConsulta(ContextoOperacion Contexto)
    : ISolicitud<IReadOnlyList<CuentaBancariaOrganizacionSelectorRespuesta>>;

public sealed class ListarCuentasBancariasOrganizacionSelectorManejador(ICuentaBancariaOrganizacionRepositorio repositorio)
    : IManejadorSolicitud<ListarCuentasBancariasOrganizacionSelectorConsulta, IReadOnlyList<CuentaBancariaOrganizacionSelectorRespuesta>>
{
    public async Task<IReadOnlyList<CuentaBancariaOrganizacionSelectorRespuesta>> Ejecutar(ListarCuentasBancariasOrganizacionSelectorConsulta solicitud, CancellationToken cancellationToken) =>
        (await repositorio.ListarAsync(solicitud.Contexto.OrganizacionId, cancellationToken))
            .Where(c => c.Activo)
            .Select(c => new CuentaBancariaOrganizacionSelectorRespuesta(c.Id, c.Codigo, c.Banco, c.Clabe, c.IdMoneda, c.EsPrincipal))
            .ToList();
}

public sealed record EliminarCuentaBancariaOrganizacionComando(ContextoOperacion Contexto, int Id) : ISolicitud<Resultado<int>>;

public sealed class EliminarCuentaBancariaOrganizacionManejador(ICuentaBancariaOrganizacionRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<EliminarCuentaBancariaOrganizacionComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(EliminarCuentaBancariaOrganizacionComando comando, CancellationToken cancellationToken)
    {
        var cuenta = await repositorio.ObtenerPorIdAsync(comando.Id, comando.Contexto.OrganizacionId, cancellationToken);
        if (cuenta is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Cuenta bancaria no encontrada.");

        cuenta.Desactivar(comando.Contexto.UsuarioId);
        await repositorio.ActualizarAsync(cuenta, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<int>.Ok(cuenta.Id);
    }
}
