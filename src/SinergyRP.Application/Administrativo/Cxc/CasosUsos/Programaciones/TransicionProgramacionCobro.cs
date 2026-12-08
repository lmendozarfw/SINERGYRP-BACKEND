using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Programaciones;

internal static class TransicionProgramacionCobro
{
    public static async Task<Resultado<ProgramacionCobroRespuesta>> Ejecutar(
        IProgramacionCobroRepositorio repositorio,
        IUnitOfWork unitOfWork,
        ContextoOperacion contexto,
        int programacionId,
        string rol,
        Action<ProgramacionCobro> accion,
        CancellationToken cancellationToken)
    {
        if (!contexto.Roles.Contains(rol))
            return Resultado<ProgramacionCobroRespuesta>.Falla(ErrorOperacion.NoAutorizado, $"Se requiere el rol {rol}.");
        var programacion = await repositorio.ObtenerPorIdAsync(programacionId, contexto.OrganizacionId, cancellationToken);
        if (programacion is null)
            return Resultado<ProgramacionCobroRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Programación no encontrada.");
        try
        {
            accion(programacion);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Resultado<ProgramacionCobroRespuesta>.Ok(CrearProgramacionCobroManejador.Mapa(programacion));
        }
        catch (InvalidOperationException ex)
        {
            return Resultado<ProgramacionCobroRespuesta>.Falla(ErrorOperacion.EstadoInvalido, ex.Message);
        }
    }
}
