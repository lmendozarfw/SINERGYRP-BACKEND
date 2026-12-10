using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Paginacion;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clientes;

public sealed record ListarClientesConsulta(
    ContextoOperacion Contexto,
    PaginacionDto Paginacion
) : ISolicitud<IResultadoPaginado<ClienteRespuesta>>;

public sealed class ListarClientesManejador(IClienteRepositorio repositorio)
    : IManejadorSolicitud<ListarClientesConsulta, IResultadoPaginado<ClienteRespuesta>>
{
    public async Task<IResultadoPaginado<ClienteRespuesta>> Ejecutar(ListarClientesConsulta solicitud, CancellationToken cancellationToken)
    {
        var resultado = await repositorio.ListarAsync(
            solicitud.Contexto.OrganizacionId,
            solicitud.Paginacion,
            cancellationToken);

        return resultado.Mapear(CrearClienteManejador.Mapa);
    }
}
