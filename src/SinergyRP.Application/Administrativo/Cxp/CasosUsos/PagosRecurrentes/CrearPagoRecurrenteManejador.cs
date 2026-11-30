using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.PagosRecurrentes;

public sealed record CrearPagoRecurrenteSolicitud(string Concepto, decimal MontoEstimado, int DiaProgramado, int? ProveedorId);

public sealed record CrearPagoRecurrenteComando(ContextoOperacion Contexto, CrearPagoRecurrenteSolicitud Solicitud)
    : ISolicitud<ResultadoOperacion<PagoRecurrenteRespuesta>>;

public sealed class CrearPagoRecurrenteManejador(
    IPagoRecurrenteRepositorio pagos,
    IProveedorRepositorio proveedores,
    IUnitOfWork unitOfWork) : IManejadorSolicitud<CrearPagoRecurrenteComando, ResultadoOperacion<PagoRecurrenteRespuesta>>
{
    public async Task<ResultadoOperacion<PagoRecurrenteRespuesta>> Ejecutar(CrearPagoRecurrenteComando solicitud, CancellationToken cancellationToken)
    {
        var ctx = solicitud.Contexto;
        var datos = solicitud.Solicitud;
        if (datos.ProveedorId is int proveedorId && await proveedores.ObtenerPorIdAsync(proveedorId, ctx.OrganizacionId, cancellationToken) is null)
            return ResultadoOperacion<PagoRecurrenteRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");

        try
        {
            var pago = new PagoRecurrente(ctx.OrganizacionId, datos.Concepto, datos.MontoEstimado, datos.DiaProgramado, datos.ProveedorId, ctx.UsuarioId);
            pagos.Agregar(pago);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return ResultadoOperacion<PagoRecurrenteRespuesta>.Ok(Mapa(pago));
        }
        catch (ArgumentException ex)
        {
            return ResultadoOperacion<PagoRecurrenteRespuesta>.Falla(ErrorOperacion.Validacion, ex.Message);
        }
    }

    internal static PagoRecurrenteRespuesta Mapa(PagoRecurrente pago) =>
        new(pago.Id, pago.ProveedorId, pago.Concepto, pago.MontoEstimado, pago.DiaProgramado, pago.Activo);
}
