using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Programaciones;

/// <summary>Carga, valida el rol y persiste un cambio de estado. Cada caso de uso decide la transición.</summary>
internal static class TransicionProgramacionPago
{
    public static async Task<Resultado<ProgramacionPagoRespuesta>> Ejecutar(
        IProgramacionPagoRepositorio repositorio,
        IUnitOfWork unitOfWork,
        ContextoOperacion contexto,
        int programacionId,
        string rol,
        Action<ProgramacionPago> accion,
        CancellationToken cancellationToken)
    {
        if (!contexto.Roles.Contains(rol))
            return Resultado<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.NoAutorizado, $"Se requiere el rol {rol}.");
        var programacion = await repositorio.ObtenerPorIdAsync(programacionId, contexto.OrganizacionId, cancellationToken);
        if (programacion is null)
            return Resultado<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Programación no encontrada.");
        try
        {
            accion(programacion);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Resultado<ProgramacionPagoRespuesta>.Ok(CrearProgramacionPagoManejador.Mapa(programacion));
        }
        catch (InvalidOperationException ex)
        {
            return Resultado<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.EstadoInvalido, ex.Message);
        }
    }
}
