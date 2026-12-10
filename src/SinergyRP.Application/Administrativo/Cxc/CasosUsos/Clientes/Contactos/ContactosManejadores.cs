using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clientes.Contactos;

public sealed record ContactoSolicitud(
    string Nombre,
    string? Puesto = null,
    string? TipoContacto = null,
    string? Telefono = null,
    string? Email = null,
    bool EsPrincipal = false
);

public sealed record AgregarContactoComando(
    ContextoOperacion Contexto,
    int ClienteId,
    string Nombre,
    string? Puesto = null,
    string? TipoContacto = null,
    string? Telefono = null,
    string? Email = null,
    bool EsPrincipal = false
) : ISolicitud<Resultado<ClienteDetalleRespuesta>>;

public sealed class AgregarContactoManejador(IClienteRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<AgregarContactoComando, Resultado<ClienteDetalleRespuesta>>
{
    public async Task<Resultado<ClienteDetalleRespuesta>> Ejecutar(
        AgregarContactoComando solicitud,
        CancellationToken cancellationToken)
    {
        var contexto = solicitud.Contexto;
        var cliente = await repositorio.ObtenerAgregadoAsync(solicitud.ClienteId, contexto.OrganizacionId, cancellationToken);
        if (cliente is null)
        {
            return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cliente no encontrado.");
        }

        cliente.AgregarContacto(
            solicitud.Nombre,
            contexto.UsuarioId,
            solicitud.Puesto,
            solicitud.TipoContacto,
            solicitud.Telefono,
            solicitud.Email,
            solicitud.EsPrincipal);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ClienteDetalleRespuesta>.Ok(ClienteDetalleRespuesta.Mapear(cliente));
    }
}

public sealed record ActualizarContactoComando(
    ContextoOperacion Contexto,
    int ClienteId,
    int ContactoId,
    string Nombre,
    string? Puesto = null,
    string? TipoContacto = null,
    string? Telefono = null,
    string? Email = null,
    bool EsPrincipal = false
) : ISolicitud<Resultado<ClienteDetalleRespuesta>>;

public sealed class ActualizarContactoManejador(IClienteRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<ActualizarContactoComando, Resultado<ClienteDetalleRespuesta>>
{
    public async Task<Resultado<ClienteDetalleRespuesta>> Ejecutar(
        ActualizarContactoComando solicitud,
        CancellationToken cancellationToken)
    {
        var contexto = solicitud.Contexto;
        var cliente = await repositorio.ObtenerAgregadoAsync(solicitud.ClienteId, contexto.OrganizacionId, cancellationToken);
        if (cliente is null)
        {
            return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cliente no encontrado.");
        }

        cliente.ActualizarContacto(
            solicitud.ContactoId,
            solicitud.Nombre,
            contexto.UsuarioId,
            solicitud.Puesto,
            solicitud.TipoContacto,
            solicitud.Telefono,
            solicitud.Email,
            solicitud.EsPrincipal);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ClienteDetalleRespuesta>.Ok(ClienteDetalleRespuesta.Mapear(cliente));
    }
}

public sealed record EliminarContactoComando(
    ContextoOperacion Contexto,
    int ClienteId,
    int ContactoId) : ISolicitud<Resultado<ClienteDetalleRespuesta>>;

public sealed class EliminarContactoManejador(IClienteRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<EliminarContactoComando, Resultado<ClienteDetalleRespuesta>>
{
    public async Task<Resultado<ClienteDetalleRespuesta>> Ejecutar(
        EliminarContactoComando solicitud,
        CancellationToken cancellationToken)
    {
        var contexto = solicitud.Contexto;
        var cliente = await repositorio.ObtenerAgregadoAsync(solicitud.ClienteId, contexto.OrganizacionId, cancellationToken);
        if (cliente is null)
        {
            return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cliente no encontrado.");
        }

        cliente.EliminarContacto(solicitud.ContactoId, contexto.UsuarioId);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ClienteDetalleRespuesta>.Ok(ClienteDetalleRespuesta.Mapear(cliente));
    }
}
