using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Programaciones;

public sealed record AutorizarProgramacionCobroComando(ContextoOperacion Contexto, int ProgramacionId)
    : ISolicitud<Resultado<ProgramacionCobroRespuesta>>;

public sealed class AutorizarProgramacionCobroManejador(IProgramacionCobroRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<AutorizarProgramacionCobroComando, Resultado<ProgramacionCobroRespuesta>>
{
    public Task<Resultado<ProgramacionCobroRespuesta>> Ejecutar(AutorizarProgramacionCobroComando solicitud, CancellationToken cancellationToken) =>
        TransicionProgramacionCobro.Ejecutar(
            repositorio, unitOfWork, solicitud.Contexto, solicitud.ProgramacionId, RolesFlujoTesoreria.Direccion,
            programacion => programacion.Autorizar(solicitud.Contexto.UsuarioId), cancellationToken);
}
