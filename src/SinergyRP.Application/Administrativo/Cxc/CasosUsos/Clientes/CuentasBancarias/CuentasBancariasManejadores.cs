using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clientes.CuentasBancarias;

public sealed record CuentaBancariaSolicitud(
    string Banco,
    int MonedaId,
    string TitularCuenta,
    string? NombreCuenta = null,
    string? NumeroCuenta = null,
    string? Clabe = null,
    string? Observaciones = null
);

public sealed record AgregarCuentaBancariaComando(
    ContextoOperacion Contexto,
    int ClienteId,
    string Banco,
    int MonedaId,
    string TitularCuenta,
    string? NombreCuenta = null,
    string? NumeroCuenta = null,
    string? Clabe = null,
    string? Observaciones = null
) : ISolicitud<Resultado<ClienteDetalleRespuesta>>;

public sealed class AgregarCuentaBancariaManejador(
    IClienteRepositorio repositorio,
    IMonedaRepositorio monedaRepositorio,
    IUnitOfWork unitOfWork)
    : IManejadorSolicitud<AgregarCuentaBancariaComando, Resultado<ClienteDetalleRespuesta>>
{
    public async Task<Resultado<ClienteDetalleRespuesta>> Ejecutar(
        AgregarCuentaBancariaComando solicitud,
        CancellationToken cancellationToken)
    {
        var contexto = solicitud.Contexto;
        var cliente = await repositorio.ObtenerAgregadoAsync(solicitud.ClienteId, contexto.OrganizacionId, cancellationToken);
        if (cliente is null)
        {
            return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cliente no encontrado.");
        }

        if (await monedaRepositorio.ObtenerPorIdAsync(solicitud.MonedaId, contexto.OrganizacionId, cancellationToken) is null)
        {
            return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Moneda no encontrada.");
        }

        cliente.AgregarCuentaBancaria(
            solicitud.Banco,
            solicitud.MonedaId,
            solicitud.TitularCuenta,
            contexto.UsuarioId,
            solicitud.NombreCuenta,
            solicitud.NumeroCuenta,
            solicitud.Clabe,
            solicitud.Observaciones);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ClienteDetalleRespuesta>.Ok(ClienteDetalleRespuesta.Mapear(cliente));
    }
}

public sealed record ActualizarCuentaBancariaComando(
    ContextoOperacion Contexto,
    int ClienteId,
    int CuentaBancariaId,
    string Banco,
    int MonedaId,
    string TitularCuenta,
    string? NombreCuenta = null,
    string? NumeroCuenta = null,
    string? Clabe = null,
    string? Observaciones = null
) : ISolicitud<Resultado<ClienteDetalleRespuesta>>;

public sealed class ActualizarCuentaBancariaManejador(
    IClienteRepositorio repositorio,
    IMonedaRepositorio monedaRepositorio,
    IUnitOfWork unitOfWork)
    : IManejadorSolicitud<ActualizarCuentaBancariaComando, Resultado<ClienteDetalleRespuesta>>
{
    public async Task<Resultado<ClienteDetalleRespuesta>> Ejecutar(
        ActualizarCuentaBancariaComando solicitud,
        CancellationToken cancellationToken)
    {
        var contexto = solicitud.Contexto;
        var cliente = await repositorio.ObtenerAgregadoAsync(solicitud.ClienteId, contexto.OrganizacionId, cancellationToken);
        if (cliente is null)
        {
            return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cliente no encontrado.");
        }

        if (await monedaRepositorio.ObtenerPorIdAsync(solicitud.MonedaId, contexto.OrganizacionId, cancellationToken) is null)
        {
            return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Moneda no encontrada.");
        }

        cliente.ActualizarCuentaBancaria(
            solicitud.CuentaBancariaId,
            solicitud.Banco,
            solicitud.MonedaId,
            solicitud.TitularCuenta,
            contexto.UsuarioId,
            solicitud.NombreCuenta,
            solicitud.NumeroCuenta,
            solicitud.Clabe,
            solicitud.Observaciones);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ClienteDetalleRespuesta>.Ok(ClienteDetalleRespuesta.Mapear(cliente));
    }
}

public sealed record EliminarCuentaBancariaComando(
    ContextoOperacion Contexto,
    int ClienteId,
    int CuentaBancariaId) : ISolicitud<Resultado<ClienteDetalleRespuesta>>;

public sealed class EliminarCuentaBancariaManejador(IClienteRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<EliminarCuentaBancariaComando, Resultado<ClienteDetalleRespuesta>>
{
    public async Task<Resultado<ClienteDetalleRespuesta>> Ejecutar(
        EliminarCuentaBancariaComando solicitud,
        CancellationToken cancellationToken)
    {
        var contexto = solicitud.Contexto;
        var cliente = await repositorio.ObtenerAgregadoAsync(solicitud.ClienteId, contexto.OrganizacionId, cancellationToken);
        if (cliente is null)
        {
            return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cliente no encontrado.");
        }

        cliente.EliminarCuentaBancaria(solicitud.CuentaBancariaId, contexto.UsuarioId);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ClienteDetalleRespuesta>.Ok(ClienteDetalleRespuesta.Mapear(cliente));
    }
}
