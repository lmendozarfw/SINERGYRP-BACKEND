using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Proveedores;

public sealed record CrearCuentaBancariaProveedorComando(ContextoOperacion Contexto, int ProveedorId, CuentaBancariaProveedorSolicitud Solicitud)
    : ISolicitud<Resultado<CuentaBancariaProveedorRespuesta>>;

public sealed class CrearCuentaBancariaProveedorManejador(IProveedorRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<CrearCuentaBancariaProveedorComando, Resultado<CuentaBancariaProveedorRespuesta>>
{
    public async Task<Resultado<CuentaBancariaProveedorRespuesta>> Ejecutar(CrearCuentaBancariaProveedorComando comando, CancellationToken cancellationToken)
    {
        var proveedor = await repositorio.ObtenerDetalleAsync(comando.ProveedorId, comando.Contexto.OrganizacionId, cancellationToken);
        if (proveedor is null)
            return Resultado<CuentaBancariaProveedorRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");

        var datos = comando.Solicitud;
        var moneda = await ProveedorReferencias.Moneda(repositorio, comando.Contexto.OrganizacionId, datos.MonedaId, cancellationToken);
        if (moneda is not null)
            return Resultado<CuentaBancariaProveedorRespuesta>.Falla(ErrorOperacion.Validacion, moneda);

        var cuenta = proveedor.AgregarCuentaBancaria(datos.Banco, datos.MonedaId, comando.Contexto.UsuarioId, datos.TitularCuenta, datos.NombreCuenta, datos.NumeroCuenta, datos.Clabe, datos.Swift, datos.Observaciones);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<CuentaBancariaProveedorRespuesta>.Ok(Mapa(cuenta));
    }

    internal static CuentaBancariaProveedorRespuesta Mapa(Domain.Entidades.Administrativo.Cxp.CuentaBancariaProveedor c) =>
        new(c.Id, c.Banco, c.NombreCuenta, c.TitularCuenta, c.NumeroCuenta, c.Clabe, c.MonedaId, c.Swift, c.Observaciones, c.Activo);
}

public sealed record ActualizarCuentaBancariaProveedorSolicitud(
    string Banco, int MonedaId, string? NombreCuenta, string? TitularCuenta, string? NumeroCuenta,
    string? Clabe, string? Swift, string? Observaciones, bool Activo);

public sealed record ActualizarCuentaBancariaProveedorComando(ContextoOperacion Contexto, int ProveedorId, int CuentaId, ActualizarCuentaBancariaProveedorSolicitud Solicitud)
    : ISolicitud<Resultado<CuentaBancariaProveedorRespuesta>>;

public sealed class ActualizarCuentaBancariaProveedorManejador(IProveedorRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<ActualizarCuentaBancariaProveedorComando, Resultado<CuentaBancariaProveedorRespuesta>>
{
    public async Task<Resultado<CuentaBancariaProveedorRespuesta>> Ejecutar(ActualizarCuentaBancariaProveedorComando comando, CancellationToken cancellationToken)
    {
        var proveedor = await repositorio.ObtenerDetalleAsync(comando.ProveedorId, comando.Contexto.OrganizacionId, cancellationToken);
        if (proveedor is null)
            return Resultado<CuentaBancariaProveedorRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");

        var datos = comando.Solicitud;
        var moneda = await ProveedorReferencias.Moneda(repositorio, comando.Contexto.OrganizacionId, datos.MonedaId, cancellationToken);
        if (moneda is not null)
            return Resultado<CuentaBancariaProveedorRespuesta>.Falla(ErrorOperacion.Validacion, moneda);

        var cuenta = proveedor.ActualizarCuentaBancaria(comando.CuentaId, datos.Banco, datos.MonedaId, comando.Contexto.UsuarioId, datos.TitularCuenta, datos.NombreCuenta, datos.NumeroCuenta, datos.Clabe, datos.Swift, datos.Observaciones, datos.Activo);
        if (cuenta is null)
            return Resultado<CuentaBancariaProveedorRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cuenta bancaria no encontrada.");

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<CuentaBancariaProveedorRespuesta>.Ok(CrearCuentaBancariaProveedorManejador.Mapa(cuenta));
    }
}

public sealed record EliminarCuentaBancariaProveedorComando(ContextoOperacion Contexto, int ProveedorId, int CuentaId) : ISolicitud<Resultado<int>>;

public sealed class EliminarCuentaBancariaProveedorManejador(IProveedorRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<EliminarCuentaBancariaProveedorComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(EliminarCuentaBancariaProveedorComando comando, CancellationToken cancellationToken)
    {
        var proveedor = await repositorio.ObtenerDetalleAsync(comando.ProveedorId, comando.Contexto.OrganizacionId, cancellationToken);
        if (proveedor is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");

        var actual = proveedor.CuentasBancarias.FirstOrDefault(c => c.Id == comando.CuentaId);
        if (actual is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Cuenta bancaria no encontrada.");

        proveedor.ActualizarCuentaBancaria(actual.Id, actual.Banco, actual.MonedaId, comando.Contexto.UsuarioId, actual.TitularCuenta, actual.NombreCuenta, actual.NumeroCuenta, actual.Clabe, actual.Swift, actual.Observaciones, false);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<int>.Ok(actual.Id);
    }
}
