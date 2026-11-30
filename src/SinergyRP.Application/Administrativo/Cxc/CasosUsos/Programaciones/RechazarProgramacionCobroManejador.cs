using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Programaciones;

public sealed record RechazarProgramacionCobroComando(ContextoOperacion Contexto, int ProgramacionId)
    : ISolicitud<ResultadoOperacion<ProgramacionCobroRespuesta>>;

public sealed class RechazarProgramacionCobroManejador(IProgramacionCobroRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<RechazarProgramacionCobroComando, ResultadoOperacion<ProgramacionCobroRespuesta>>
{
    public Task<ResultadoOperacion<ProgramacionCobroRespuesta>> Ejecutar(RechazarProgramacionCobroComando solicitud, CancellationToken cancellationToken) =>
        TransicionProgramacionCobro.Ejecutar(
            repositorio, unitOfWork, solicitud.Contexto, solicitud.ProgramacionId, RolesFlujoTesoreria.Direccion,
            programacion => programacion.Rechazar(solicitud.Contexto.UsuarioId), cancellationToken);
}
