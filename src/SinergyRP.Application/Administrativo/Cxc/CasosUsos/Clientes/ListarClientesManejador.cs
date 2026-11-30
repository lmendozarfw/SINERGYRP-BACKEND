using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clientes;

public sealed record ListarClientesConsulta(ContextoOperacion Contexto) : ISolicitud<IReadOnlyList<ClienteRespuesta>>;

public sealed class ListarClientesManejador(IClienteRepositorio repositorio)
    : IManejadorSolicitud<ListarClientesConsulta, IReadOnlyList<ClienteRespuesta>>
{
    public async Task<IReadOnlyList<ClienteRespuesta>> Ejecutar(ListarClientesConsulta solicitud, CancellationToken cancellationToken) =>
        (await repositorio.ListarAsync(solicitud.Contexto.OrganizacionId, cancellationToken))
            .Select(CrearClienteManejador.Mapa)
            .ToList();
}
