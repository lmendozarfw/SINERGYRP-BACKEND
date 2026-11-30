using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Programaciones;

public sealed record DetalleProgramacionCobroSolicitud(int DocumentoCobroId, decimal MontoProgramado);

public sealed record CrearProgramacionCobroSolicitud(string Folio, DateOnly FechaProgramacion, IReadOnlyList<DetalleProgramacionCobroSolicitud> Detalles);

public sealed record CrearProgramacionCobroComando(ContextoOperacion Contexto, CrearProgramacionCobroSolicitud Solicitud)
    : ISolicitud<ResultadoOperacion<ProgramacionCobroRespuesta>>;

public sealed class CrearProgramacionCobroManejador(
    IProgramacionCobroRepositorio programaciones,
    IDocumentoCobroRepositorio documentos,
    IUnitOfWork unitOfWork) : IManejadorSolicitud<CrearProgramacionCobroComando, ResultadoOperacion<ProgramacionCobroRespuesta>>
{
    public async Task<ResultadoOperacion<ProgramacionCobroRespuesta>> Ejecutar(CrearProgramacionCobroComando solicitud, CancellationToken cancellationToken)
    {
        var ctx = solicitud.Contexto;
        if (!ctx.Roles.Contains(RolesFlujoTesoreria.Tesoreria))
            return ResultadoOperacion<ProgramacionCobroRespuesta>.Falla(ErrorOperacion.NoAutorizado, "Se requiere el rol TESORERIA.");

        var datos = solicitud.Solicitud;
        var folio = datos.Folio.Trim();
        if (await programaciones.ExistePorFolioAsync(ctx.OrganizacionId, folio, cancellationToken))
            return ResultadoOperacion<ProgramacionCobroRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe una programación con ese folio.");

        try
        {
            var programacion = new ProgramacionCobro(ctx.OrganizacionId, folio, datos.FechaProgramacion, ctx.UsuarioId);
            foreach (var detalle in datos.Detalles)
            {
                var documento = await documentos.ObtenerPorIdAsync(detalle.DocumentoCobroId, ctx.OrganizacionId, cancellationToken);
                if (documento is null)
                    return ResultadoOperacion<ProgramacionCobroRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Un documento de la programación no existe.");
                if (documento.Estado is EstadoDocumentoCobro.Cancelada or EstadoDocumentoCobro.Cobrada)
                    return ResultadoOperacion<ProgramacionCobroRespuesta>.Falla(ErrorOperacion.EstadoInvalido, $"El documento {documento.Folio} no se puede programar.");
                if (detalle.MontoProgramado > documento.SaldoPendiente)
                    return ResultadoOperacion<ProgramacionCobroRespuesta>.Falla(ErrorOperacion.Validacion, $"El monto del documento {documento.Folio} supera el saldo.");
                programacion.AgregarDetalle(documento.Id, detalle.MontoProgramado);
            }
            programaciones.Agregar(programacion);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return ResultadoOperacion<ProgramacionCobroRespuesta>.Ok(Mapa(programacion));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return ResultadoOperacion<ProgramacionCobroRespuesta>.Falla(ErrorOperacion.Validacion, ex.Message);
        }
    }

    internal static ProgramacionCobroRespuesta Mapa(ProgramacionCobro programacion) =>
        new(programacion.Id, programacion.Folio, programacion.FechaProgramacion, programacion.Estado, programacion.MontoTotal);
}
