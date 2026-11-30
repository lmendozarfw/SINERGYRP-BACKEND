using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Pagos;

public sealed record AplicacionPagoSolicitud(int FacturaProveedorId, decimal MontoAplicado);

public sealed record RegistrarPagoProveedorSolicitud(
    int ProveedorId, int? ProgramacionPagoId, string Folio, DateOnly FechaPago, decimal Monto,
    string? ReferenciaBancaria, bool ContrarreciboLiberado, IReadOnlyList<AplicacionPagoSolicitud> Aplicaciones);

public sealed record PagoProveedorRespuesta(int Id, string Folio, DateOnly FechaPago, decimal Monto, string? ReferenciaBancaria);

public sealed record RegistrarPagoProveedorComando(ContextoOperacion Contexto, RegistrarPagoProveedorSolicitud Solicitud)
    : ISolicitud<ResultadoOperacion<PagoProveedorRespuesta>>;

public sealed class RegistrarPagoProveedorManejador(
    IPagoProveedorRepositorio pagos,
    IProveedorRepositorio proveedores,
    IFacturaProveedorRepositorio facturas,
    IProgramacionPagoRepositorio programaciones,
    IUnitOfWork unitOfWork) : IManejadorSolicitud<RegistrarPagoProveedorComando, ResultadoOperacion<PagoProveedorRespuesta>>
{
    public async Task<ResultadoOperacion<PagoProveedorRespuesta>> Ejecutar(RegistrarPagoProveedorComando solicitud, CancellationToken cancellationToken)
    {
        var ctx = solicitud.Contexto;
        var datos = solicitud.Solicitud;
        if (!ctx.Roles.Contains(RolesFlujoTesoreria.Tesoreria))
            return ResultadoOperacion<PagoProveedorRespuesta>.Falla(ErrorOperacion.NoAutorizado, "Se requiere el rol TESORERIA.");

        var proveedor = await proveedores.ObtenerPorIdAsync(datos.ProveedorId, ctx.OrganizacionId, cancellationToken);
        if (proveedor is null)
            return ResultadoOperacion<PagoProveedorRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");
        if (proveedor.RequiereContrarrecibo && !datos.ContrarreciboLiberado)
            return ResultadoOperacion<PagoProveedorRespuesta>.Falla(ErrorOperacion.Validacion, "El proveedor exige contrarrecibo liberado para pagar.");
        if (await pagos.ExistePorFolioAsync(ctx.OrganizacionId, datos.Folio.Trim(), cancellationToken))
            return ResultadoOperacion<PagoProveedorRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe un pago con ese folio.");
        if (datos.Aplicaciones.Sum(a => a.MontoAplicado) != datos.Monto)
            return ResultadoOperacion<PagoProveedorRespuesta>.Falla(ErrorOperacion.Validacion, "La suma de aplicaciones debe ser igual al monto del pago.");

        ProgramacionPago? programacion = null;
        if (datos.ProgramacionPagoId is int programacionId)
        {
            programacion = await programaciones.ObtenerPorIdAsync(programacionId, ctx.OrganizacionId, cancellationToken);
            if (programacion is null)
                return ResultadoOperacion<PagoProveedorRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Programación no encontrada.");
            if (programacion.Estado != EstadoProgramacionPago.Autorizada)
                return ResultadoOperacion<PagoProveedorRespuesta>.Falla(ErrorOperacion.EstadoInvalido, "El pago exige una programación autorizada.");
        }

        try
        {
            var pago = new PagoProveedor(ctx.OrganizacionId, proveedor.Id, datos.Folio.Trim(), datos.FechaPago, datos.Monto, programacion?.Id, ctx.UsuarioId);
            pago.RegistrarReferencia(datos.ReferenciaBancaria, ctx.UsuarioId);
            foreach (var aplicacion in datos.Aplicaciones)
            {
                var factura = await facturas.ObtenerPorIdAsync(aplicacion.FacturaProveedorId, ctx.OrganizacionId, cancellationToken);
                if (factura is null || factura.ProveedorId != proveedor.Id)
                    return ResultadoOperacion<PagoProveedorRespuesta>.Falla(ErrorOperacion.Validacion, "Una factura no pertenece al proveedor.");
                factura.AplicarPago(aplicacion.MontoAplicado, datos.FechaPago, ctx.UsuarioId);
                pago.AgregarAplicacion(factura.Id, aplicacion.MontoAplicado);
            }
            programacion?.MarcarEjecutada(ctx.UsuarioId);
            pagos.Agregar(pago);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return ResultadoOperacion<PagoProveedorRespuesta>.Ok(new PagoProveedorRespuesta(pago.Id, pago.Folio, pago.FechaPago, pago.Monto, pago.ReferenciaBancaria));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return ResultadoOperacion<PagoProveedorRespuesta>.Falla(ErrorOperacion.EstadoInvalido, ex.Message);
        }
    }
}
