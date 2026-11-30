using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Programaciones;

public sealed record DetalleProgramacionPagoSolicitud(int FacturaProveedorId, decimal MontoProgramado, bool IncluirEnPago);

public sealed record CrearProgramacionPagoSolicitud(string Folio, DateOnly FechaProgramacion, IReadOnlyList<DetalleProgramacionPagoSolicitud> Detalles);

public sealed record CrearProgramacionPagoComando(ContextoOperacion Contexto, CrearProgramacionPagoSolicitud Solicitud)
    : ISolicitud<ResultadoOperacion<ProgramacionPagoRespuesta>>;

public sealed class CrearProgramacionPagoManejador(
    IProgramacionPagoRepositorio programaciones,
    IFacturaProveedorRepositorio facturas,
    IUnitOfWork unitOfWork) : IManejadorSolicitud<CrearProgramacionPagoComando, ResultadoOperacion<ProgramacionPagoRespuesta>>
{
    public async Task<ResultadoOperacion<ProgramacionPagoRespuesta>> Ejecutar(CrearProgramacionPagoComando solicitud, CancellationToken cancellationToken)
    {
        var ctx = solicitud.Contexto;
        if (!ctx.Roles.Contains(RolesFlujoTesoreria.Tesoreria))
            return ResultadoOperacion<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.NoAutorizado, "Se requiere el rol TESORERIA.");

        var datos = solicitud.Solicitud;
        var folio = datos.Folio.Trim();
        if (await programaciones.ExistePorFolioAsync(ctx.OrganizacionId, folio, cancellationToken))
            return ResultadoOperacion<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe una programación con ese folio.");

        try
        {
            var programacion = new ProgramacionPago(ctx.OrganizacionId, folio, datos.FechaProgramacion, CalendarioCorrida.Dia(datos.FechaProgramacion), ctx.UsuarioId);
            foreach (var detalle in datos.Detalles)
            {
                var factura = await facturas.ObtenerPorIdAsync(detalle.FacturaProveedorId, ctx.OrganizacionId, cancellationToken);
                if (factura is null)
                    return ResultadoOperacion<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Una factura de la programación no existe.");
                if (factura.Estado is EstadoFacturaProveedor.Rechazada or EstadoFacturaProveedor.Cancelada or EstadoFacturaProveedor.Capturada or EstadoFacturaProveedor.Pagada)
                    return ResultadoOperacion<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.EstadoInvalido, $"La factura {factura.Folio} no se puede programar.");
                if (detalle.MontoProgramado > factura.SaldoPendiente)
                    return ResultadoOperacion<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.Validacion, $"El monto de la factura {factura.Folio} supera el saldo.");
                programacion.AgregarDetalle(factura.Id, detalle.MontoProgramado, detalle.IncluirEnPago);
                if (detalle.IncluirEnPago)
                    factura.MarcarProgramada(datos.FechaProgramacion, ctx.UsuarioId);
            }
            programaciones.Agregar(programacion);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return ResultadoOperacion<ProgramacionPagoRespuesta>.Ok(Mapa(programacion));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return ResultadoOperacion<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.Validacion, ex.Message);
        }
    }

    internal static ProgramacionPagoRespuesta Mapa(ProgramacionPago programacion) =>
        new(programacion.Id, programacion.Folio, programacion.FechaProgramacion, programacion.DiaCorrida, programacion.Estado, programacion.MontoTotal);
}
