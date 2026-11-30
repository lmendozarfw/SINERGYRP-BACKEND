using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Programaciones;

public sealed record EnviarProgramacionCobroComando(ContextoOperacion Contexto, int ProgramacionId)
    : ISolicitud<ResultadoOperacion<ProgramacionCobroRespuesta>>;

public sealed class EnviarProgramacionCobroManejador(IProgramacionCobroRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<EnviarProgramacionCobroComando, ResultadoOperacion<ProgramacionCobroRespuesta>>
{
    public Task<ResultadoOperacion<ProgramacionCobroRespuesta>> Ejecutar(EnviarProgramacionCobroComando solicitud, CancellationToken cancellationToken) =>
        TransicionProgramacionCobro.Ejecutar(
            repositorio, unitOfWork, solicitud.Contexto, solicitud.ProgramacionId, RolesFlujoTesoreria.Tesoreria,
            programacion => programacion.EnviarARevision(solicitud.Contexto.UsuarioId), cancellationToken);
}
