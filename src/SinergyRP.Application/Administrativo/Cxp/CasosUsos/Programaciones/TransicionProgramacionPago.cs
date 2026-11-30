using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Programaciones;

/// <summary>Carga, valida el rol y persiste un cambio de estado. Cada caso de uso decide la transición.</summary>
internal static class TransicionProgramacionPago
{
    public static async Task<ResultadoOperacion<ProgramacionPagoRespuesta>> Ejecutar(
        IProgramacionPagoRepositorio repositorio,
        IUnitOfWork unitOfWork,
        ContextoOperacion contexto,
        int programacionId,
        string rol,
        Action<ProgramacionPago> accion,
        CancellationToken cancellationToken)
    {
        if (!contexto.Roles.Contains(rol))
            return ResultadoOperacion<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.NoAutorizado, $"Se requiere el rol {rol}.");
        var programacion = await repositorio.ObtenerPorIdAsync(programacionId, contexto.OrganizacionId, cancellationToken);
        if (programacion is null)
            return ResultadoOperacion<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Programación no encontrada.");
        try
        {
            accion(programacion);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return ResultadoOperacion<ProgramacionPagoRespuesta>.Ok(CrearProgramacionPagoManejador.Mapa(programacion));
        }
        catch (InvalidOperationException ex)
        {
            return ResultadoOperacion<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.EstadoInvalido, ex.Message);
        }
    }
}
