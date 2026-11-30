using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Programaciones;

public sealed record AutorizarProgramacionPagoComando(ContextoOperacion Contexto, int ProgramacionId)
    : ISolicitud<ResultadoOperacion<ProgramacionPagoRespuesta>>;

public sealed class AutorizarProgramacionPagoManejador(IProgramacionPagoRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<AutorizarProgramacionPagoComando, ResultadoOperacion<ProgramacionPagoRespuesta>>
{
    public Task<ResultadoOperacion<ProgramacionPagoRespuesta>> Ejecutar(AutorizarProgramacionPagoComando solicitud, CancellationToken cancellationToken) =>
        TransicionProgramacionPago.Ejecutar(
            repositorio, unitOfWork, solicitud.Contexto, solicitud.ProgramacionId, RolesFlujoTesoreria.Direccion,
            programacion => programacion.Autorizar(solicitud.Contexto.UsuarioId), cancellationToken);
}
