using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clientes.Domicilios;

public sealed record DomicilioSolicitud(
    string TipoDomicilio,
    string Calle,
    string NumeroExterior,
    int PaisId,
    int EstadoId,
    int MunicipioId,
    string Colonia,
    string CodigoPostal,
    string? Alias = null,
    string? NombreReceptor = null,
    string? NumeroInterior = null,
    string? Telefono = null,
    string? Referencias = null,
    bool EsPrincipal = false
);

public sealed record AgregarDomicilioComando(
    ContextoOperacion Contexto,
    int ClienteId,
    string TipoDomicilio,
    string Calle,
    string NumeroExterior,
    int PaisId,
    int EstadoId,
    int MunicipioId,
    string Colonia,
    string CodigoPostal,
    string? Alias = null,
    string? NombreReceptor = null,
    string? NumeroInterior = null,
    string? Telefono = null,
    string? Referencias = null,
    bool EsPrincipal = false
) : ISolicitud<Resultado<ClienteDetalleRespuesta>>;

public sealed class AgregarDomicilioManejador(
    IClienteRepositorio repositorio,
    IMunicipioRepositorio municipioRepositorio,
    IUnitOfWork unitOfWork)
    : IManejadorSolicitud<AgregarDomicilioComando, Resultado<ClienteDetalleRespuesta>>
{
    public async Task<Resultado<ClienteDetalleRespuesta>> Ejecutar(
        AgregarDomicilioComando solicitud,
        CancellationToken cancellationToken)
    {
        var contexto = solicitud.Contexto;
        var cliente = await repositorio.ObtenerAgregadoAsync(solicitud.ClienteId, contexto.OrganizacionId, cancellationToken);
        if (cliente is null)
        {
            return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cliente no encontrado.");
        }

        if (await municipioRepositorio.ObtenerPorIdAsync(solicitud.MunicipioId, cancellationToken) is null)
        {
            return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Municipio no encontrado.");
        }

        cliente.AgregarDomicilio(
            solicitud.TipoDomicilio,
            solicitud.Calle,
            solicitud.NumeroExterior,
            solicitud.PaisId,
            solicitud.EstadoId,
            solicitud.MunicipioId,
            solicitud.Colonia,
            solicitud.CodigoPostal,
            contexto.UsuarioId,
            solicitud.Alias,
            solicitud.NombreReceptor,
            solicitud.NumeroInterior,
            solicitud.Telefono,
            solicitud.Referencias,
            solicitud.EsPrincipal);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ClienteDetalleRespuesta>.Ok(ClienteDetalleRespuesta.Mapear(cliente));
    }
}

public sealed record ActualizarDomicilioComando(
    ContextoOperacion Contexto,
    int ClienteId,
    int DomicilioId,
    string TipoDomicilio,
    string Calle,
    string NumeroExterior,
     int PaisId,
    int EstadoId,
    int MunicipioId,
    string Colonia,
    string CodigoPostal,
    string? Alias = null,
    string? NombreReceptor = null,
    string? NumeroInterior = null,
    string? Telefono = null,
    string? Referencias = null,
    bool EsPrincipal = false    
) : ISolicitud<Resultado<ClienteDetalleRespuesta>>;

public sealed class ActualizarDomicilioManejador(
    IClienteRepositorio repositorio,
    IMunicipioRepositorio municipioRepositorio,
    IUnitOfWork unitOfWork)
    : IManejadorSolicitud<ActualizarDomicilioComando, Resultado<ClienteDetalleRespuesta>>
{
    public async Task<Resultado<ClienteDetalleRespuesta>> Ejecutar(
        ActualizarDomicilioComando solicitud,
        CancellationToken cancellationToken)
    {
        var contexto = solicitud.Contexto;
        var cliente = await repositorio.ObtenerAgregadoAsync(solicitud.ClienteId, contexto.OrganizacionId, cancellationToken);
        if (cliente is null)
        {
            return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cliente no encontrado.");
        }

        if (await municipioRepositorio.ObtenerPorIdAsync(solicitud.MunicipioId, cancellationToken) is null)
        {
            return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Municipio no encontrado.");
        }

        cliente.ActualizarDomicilio(
            solicitud.DomicilioId,
            solicitud.TipoDomicilio,
            solicitud.Calle,
            solicitud.NumeroExterior,
            solicitud.PaisId,
            solicitud.EstadoId,
            solicitud.MunicipioId,
            solicitud.Colonia,
            solicitud.CodigoPostal,
            contexto.UsuarioId,
            solicitud.Alias,
            solicitud.NombreReceptor,
            solicitud.NumeroInterior,
            solicitud.Telefono,
            solicitud.Referencias,
            solicitud.EsPrincipal);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ClienteDetalleRespuesta>.Ok(ClienteDetalleRespuesta.Mapear(cliente));
    }
}

public sealed record EliminarDomicilioComando(
    ContextoOperacion Contexto,
    int ClienteId,
    int DomicilioId) : ISolicitud<Resultado<ClienteDetalleRespuesta>>;

public sealed class EliminarDomicilioManejador(
    IClienteRepositorio repositorio,
    IUnitOfWork unitOfWork)
    : IManejadorSolicitud<EliminarDomicilioComando, Resultado<ClienteDetalleRespuesta>>
{
    public async Task<Resultado<ClienteDetalleRespuesta>> Ejecutar(
        EliminarDomicilioComando solicitud,
        CancellationToken cancellationToken)
    {
        var contexto = solicitud.Contexto;
        var cliente = await repositorio.ObtenerAgregadoAsync(solicitud.ClienteId, contexto.OrganizacionId, cancellationToken);
        if (cliente is null)
        {
            return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cliente no encontrado.");
        }

        cliente.EliminarDomicilio(solicitud.DomicilioId, contexto.UsuarioId);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ClienteDetalleRespuesta>.Ok(ClienteDetalleRespuesta.Mapear(cliente));
    }
}
