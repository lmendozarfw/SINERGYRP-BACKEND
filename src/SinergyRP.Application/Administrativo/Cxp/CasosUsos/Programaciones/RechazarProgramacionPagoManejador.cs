using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Programaciones;

public sealed record RechazarProgramacionPagoComando(ContextoOperacion Contexto, int ProgramacionId)
    : ISolicitud<ResultadoOperacion<ProgramacionPagoRespuesta>>;

public sealed class RechazarProgramacionPagoManejador(IProgramacionPagoRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<RechazarProgramacionPagoComando, ResultadoOperacion<ProgramacionPagoRespuesta>>
{
    public Task<ResultadoOperacion<ProgramacionPagoRespuesta>> Ejecutar(RechazarProgramacionPagoComando solicitud, CancellationToken cancellationToken) =>
        TransicionProgramacionPago.Ejecutar(
            repositorio, unitOfWork, solicitud.Contexto, solicitud.ProgramacionId, RolesFlujoTesoreria.Direccion,
            programacion => programacion.Rechazar(solicitud.Contexto.UsuarioId), cancellationToken);
}
