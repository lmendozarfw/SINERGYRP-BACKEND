using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Programaciones;

public sealed record EnviarProgramacionPagoComando(ContextoOperacion Contexto, int ProgramacionId)
    : ISolicitud<ResultadoOperacion<ProgramacionPagoRespuesta>>;

public sealed class EnviarProgramacionPagoManejador(IProgramacionPagoRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<EnviarProgramacionPagoComando, ResultadoOperacion<ProgramacionPagoRespuesta>>
{
    public Task<ResultadoOperacion<ProgramacionPagoRespuesta>> Ejecutar(EnviarProgramacionPagoComando solicitud, CancellationToken cancellationToken) =>
        TransicionProgramacionPago.Ejecutar(
            repositorio, unitOfWork, solicitud.Contexto, solicitud.ProgramacionId, RolesFlujoTesoreria.Tesoreria,
            programacion => programacion.EnviarARevision(solicitud.Contexto.UsuarioId), cancellationToken);
}
