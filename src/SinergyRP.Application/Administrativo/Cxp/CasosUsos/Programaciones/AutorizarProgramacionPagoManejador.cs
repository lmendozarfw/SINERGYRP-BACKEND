using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Programaciones;

public sealed record AutorizarProgramacionPagoComando(ContextoOperacion Contexto, int ProgramacionId)
    : ISolicitud<Resultado<ProgramacionPagoRespuesta>>;

public sealed class AutorizarProgramacionPagoManejador(IProgramacionPagoRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<AutorizarProgramacionPagoComando, Resultado<ProgramacionPagoRespuesta>>
{
    public Task<Resultado<ProgramacionPagoRespuesta>> Ejecutar(AutorizarProgramacionPagoComando solicitud, CancellationToken cancellationToken) =>
        TransicionProgramacionPago.Ejecutar(
            repositorio, unitOfWork, solicitud.Contexto, solicitud.ProgramacionId, RolesFlujoTesoreria.Direccion,
            programacion => programacion.Autorizar(solicitud.Contexto.UsuarioId), cancellationToken);
}
