using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxp;

/// <inheritdoc cref="IServicioCxp"/>
public sealed class ServicioCxp(IRepositorioCxp repo, IUnitOfWork uow) : IServicioCxp
{
    public async Task<ResultadoOperacion<ProveedorRespuesta>> CrearProveedorAsync(ContextoOperacion ctx, SolicitudProveedor s, CancellationToken ct)
    {
        var codigo = s.Codigo.Trim();
        if (await repo.ExisteCodigoProveedorAsync(ctx.OrganizacionId, codigo, ct))
            return ResultadoOperacion<ProveedorRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe un proveedor con ese código.");

        var proveedor = new Proveedor(ctx.OrganizacionId, codigo, s.Rfc, s.RazonSocial, s.RequiereContrarrecibo, s.Moneda, ctx.UsuarioId);
        proveedor.DefinirNombreComercial(s.NombreComercial, ctx.UsuarioId);
        if (!string.IsNullOrWhiteSpace(s.Clabe) || !string.IsNullOrWhiteSpace(s.Banco))
            proveedor.DefinirCuentaBancaria(s.Clabe, s.Banco, ctx.UsuarioId);
        repo.Agregar(proveedor);
        await uow.SaveChangesAsync(ct);
        return ResultadoOperacion<ProveedorRespuesta>.Ok(Mapa(proveedor));
    }

    public async Task<IReadOnlyList<ProveedorRespuesta>> ListarProveedoresAsync(ContextoOperacion ctx, CancellationToken ct) =>
        (await repo.ListarProveedoresAsync(ctx.OrganizacionId, ct)).Select(Mapa).ToList();

    public async Task<ResultadoOperacion<ProveedorRespuesta>> DefinirContrarreciboAsync(ContextoOperacion ctx, int proveedorId, bool requiere, CancellationToken ct)
    {
        var proveedor = await repo.ObtenerProveedorAsync(ctx.OrganizacionId, proveedorId, ct);
        if (proveedor is null)
            return ResultadoOperacion<ProveedorRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");
        proveedor.DefinirContrarrecibo(requiere, ctx.UsuarioId);
        await uow.SaveChangesAsync(ct);
        return ResultadoOperacion<ProveedorRespuesta>.Ok(Mapa(proveedor));
    }

    public async Task<ResultadoOperacion<PagoRecurrenteRespuesta>> CrearPagoRecurrenteAsync(ContextoOperacion ctx, SolicitudPagoRecurrente s, CancellationToken ct)
    {
        if (s.ProveedorId is int proveedorId)
        {
            var proveedor = await repo.ObtenerProveedorAsync(ctx.OrganizacionId, proveedorId, ct);
            if (proveedor is null)
                return ResultadoOperacion<PagoRecurrenteRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");
        }

        try
        {
            var pago = new PagoRecurrente(ctx.OrganizacionId, s.Concepto, s.MontoEstimado, s.DiaProgramado, s.ProveedorId, ctx.UsuarioId);
            repo.Agregar(pago);
            await uow.SaveChangesAsync(ct);
            return ResultadoOperacion<PagoRecurrenteRespuesta>.Ok(Mapa(pago));
        }
        catch (ArgumentException ex)
        {
            return ResultadoOperacion<PagoRecurrenteRespuesta>.Falla(ErrorOperacion.Validacion, ex.Message);
        }
    }

    public async Task<IReadOnlyList<PagoRecurrenteRespuesta>> ListarPagosRecurrentesAsync(ContextoOperacion ctx, CancellationToken ct) =>
        (await repo.ListarPagosRecurrentesAsync(ctx.OrganizacionId, ct)).Select(Mapa).ToList();

    public async Task<ResultadoOperacion<OrdenCompraRespuesta>> CrearOrdenAsync(ContextoOperacion ctx, SolicitudOrdenCompra s, CancellationToken ct)
    {
        var folio = s.Folio.Trim();
        if (await repo.ObtenerProveedorAsync(ctx.OrganizacionId, s.ProveedorId, ct) is null)
            return ResultadoOperacion<OrdenCompraRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");
        if (await repo.ExisteFolioOrdenAsync(ctx.OrganizacionId, folio, ct))
            return ResultadoOperacion<OrdenCompraRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe una orden con ese folio.");

        try
        {
            var orden = new OrdenCompra(ctx.OrganizacionId, s.ProveedorId, folio, s.TipoCompra, s.FechaOrden, s.Moneda, s.TipoCambio, ctx.UsuarioId);
            foreach (var p in s.Partidas)
                orden.AgregarPartida(p.NumeroLinea, p.Descripcion, p.CantidadOrdenada, p.PrecioUnitario, p.UnidadMedida, p.ClaveProducto);
            repo.Agregar(orden);
            await uow.SaveChangesAsync(ct);
            return ResultadoOperacion<OrdenCompraRespuesta>.Ok(Mapa(orden));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return ResultadoOperacion<OrdenCompraRespuesta>.Falla(ErrorOperacion.Validacion, ex.Message);
        }
    }

    public async Task<ResultadoOperacion<OrdenCompraRespuesta>> ObtenerOrdenAsync(ContextoOperacion ctx, int id, CancellationToken ct)
    {
        var orden = await repo.ObtenerOrdenAsync(ctx.OrganizacionId, id, ct);
        return orden is null
            ? ResultadoOperacion<OrdenCompraRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Orden de compra no encontrada.")
            : ResultadoOperacion<OrdenCompraRespuesta>.Ok(Mapa(orden));
    }

    public async Task<ResultadoOperacion<RecepcionRespuesta>> RegistrarRecepcionAsync(ContextoOperacion ctx, SolicitudRecepcion s, CancellationToken ct)
    {
        var orden = await repo.ObtenerOrdenAsync(ctx.OrganizacionId, s.OrdenCompraId, ct);
        if (orden is null)
            return ResultadoOperacion<RecepcionRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Orden de compra no encontrada.");
        if (orden.Estado != EstadoOrdenCompra.Abierta)
            return ResultadoOperacion<RecepcionRespuesta>.Falla(ErrorOperacion.EstadoInvalido, "La orden no está abierta.");
        if (await repo.ExisteFolioRecepcionAsync(orden.Id, s.Folio.Trim(), ct))
            return ResultadoOperacion<RecepcionRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe una recepción con ese folio en la orden.");

        try
        {
            var recepcion = new RecepcionCompra(orden.Id, s.Folio.Trim(), s.FechaRecepcion, s.ProgramaEntrega, ctx.UsuarioId);
            foreach (var linea in s.Partidas)
            {
                var partida = orden.Partidas.FirstOrDefault(p => p.Id == linea.OrdenCompraPartidaId);
                if (partida is null)
                    return ResultadoOperacion<RecepcionRespuesta>.Falla(ErrorOperacion.Validacion, "Una partida no pertenece a la orden.");
                partida.RegistrarRecepcion(linea.Cantidad);
                recepcion.AgregarPartida(partida.Id, linea.Cantidad);
            }
            orden.EvaluarCierre(ctx.UsuarioId);
            repo.Agregar(recepcion);
            await uow.SaveChangesAsync(ct);
            return ResultadoOperacion<RecepcionRespuesta>.Ok(new RecepcionRespuesta(recepcion.Id, orden.Id, recepcion.Folio, recepcion.FechaRecepcion, orden.Estado));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return ResultadoOperacion<RecepcionRespuesta>.Falla(ErrorOperacion.Validacion, ex.Message);
        }
    }

    public async Task<ResultadoOperacion<FacturaProveedorRespuesta>> RegistrarFacturaAsync(ContextoOperacion ctx, SolicitudFacturaProveedor s, CancellationToken ct)
    {
        var uuid = s.Uuid.Trim();
        if (await repo.ExisteUuidFacturaAsync(ctx.OrganizacionId, uuid, ct))
            return ResultadoOperacion<FacturaProveedorRespuesta>.Falla(ErrorOperacion.Duplicado, "El UUID ya está registrado.");

        var orden = await repo.ObtenerOrdenAsync(ctx.OrganizacionId, s.OrdenCompraId, ct);
        if (orden is null)
            return ResultadoOperacion<FacturaProveedorRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Orden de compra no encontrada.");

        RecepcionCompra? recepcion = null;
        if (s.RecepcionCompraId is int recepcionId)
        {
            recepcion = await repo.ObtenerRecepcionAsync(recepcionId, ct);
            if (recepcion is null || recepcion.OrdenCompraId != orden.Id)
                return ResultadoOperacion<FacturaProveedorRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Recepción no encontrada para la orden.");
        }

        var motivo = ValidacionTripartita.Evaluar(orden, recepcion, s.ProveedorId, s.Subtotal);
        if (motivo is not null)
            return ResultadoOperacion<FacturaProveedorRespuesta>.Falla(ErrorOperacion.Validacion, motivo);

        try
        {
            var tentativa = s.FechaTentativaPago ?? CalendarioCorrida.Proxima(s.FechaFactura);
            var factura = new FacturaProveedor(
                ctx.OrganizacionId, s.ProveedorId, uuid, s.Folio.Trim(), s.FechaFactura,
                s.Subtotal, s.Iva, s.Total, s.Moneda, s.TipoCambio, orden.Id, recepcion?.Id, ctx.UsuarioId);
            factura.CompletarCaptura(s.FechaVencimiento, tentativa, s.RutaArchivoPdf, s.RutaArchivoXml, s.FolioValeRecepcionParcial);
            factura.MarcarValidada(ctx.UsuarioId);
            repo.Agregar(factura);
            await uow.SaveChangesAsync(ct);
            return ResultadoOperacion<FacturaProveedorRespuesta>.Ok(Mapa(factura));
        }
        catch (ArgumentException ex)
        {
            return ResultadoOperacion<FacturaProveedorRespuesta>.Falla(ErrorOperacion.Validacion, ex.Message);
        }
    }

    public async Task<IReadOnlyList<FacturaProveedorRespuesta>> ListarFacturasAsync(ContextoOperacion ctx, int? proveedorId, bool soloConSaldo, CancellationToken ct) =>
        (await repo.ListarFacturasAsync(ctx.OrganizacionId, proveedorId, soloConSaldo, ct)).Select(Mapa).ToList();

    public async Task<ResultadoOperacion<ProgramacionPagoRespuesta>> CrearProgramacionAsync(ContextoOperacion ctx, SolicitudProgramacionPago s, CancellationToken ct)
    {
        if (!ctx.Roles.Contains(RolesFlujoTesoreria.Tesoreria))
            return ResultadoOperacion<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.NoAutorizado, "Se requiere el rol TESORERIA.");
        if (await repo.ExisteFolioProgramacionAsync(ctx.OrganizacionId, s.Folio.Trim(), ct))
            return ResultadoOperacion<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe una programación con ese folio.");

        try
        {
            var dia = CalendarioCorrida.Dia(s.FechaProgramacion);
            var programacion = new ProgramacionPago(ctx.OrganizacionId, s.Folio.Trim(), s.FechaProgramacion, dia, ctx.UsuarioId);
            foreach (var d in s.Detalles)
            {
                var factura = await repo.ObtenerFacturaAsync(ctx.OrganizacionId, d.FacturaProveedorId, ct);
                if (factura is null)
                    return ResultadoOperacion<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Una factura de la programación no existe.");
                if (factura.Estado is EstadoFacturaProveedor.Rechazada or EstadoFacturaProveedor.Cancelada or EstadoFacturaProveedor.Capturada or EstadoFacturaProveedor.Pagada)
                    return ResultadoOperacion<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.EstadoInvalido, $"La factura {factura.Folio} no se puede programar.");
                if (d.MontoProgramado > factura.SaldoPendiente)
                    return ResultadoOperacion<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.Validacion, $"El monto de la factura {factura.Folio} supera el saldo.");
                programacion.AgregarDetalle(factura.Id, d.MontoProgramado, d.IncluirEnPago);
                if (d.IncluirEnPago)
                    factura.MarcarProgramada(s.FechaProgramacion, ctx.UsuarioId);
            }
            repo.Agregar(programacion);
            await uow.SaveChangesAsync(ct);
            return ResultadoOperacion<ProgramacionPagoRespuesta>.Ok(Mapa(programacion));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return ResultadoOperacion<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.Validacion, ex.Message);
        }
    }

    public Task<ResultadoOperacion<ProgramacionPagoRespuesta>> EnviarProgramacionAsync(ContextoOperacion ctx, int id, CancellationToken ct) =>
        TransitarAsync(ctx, id, RolesFlujoTesoreria.Tesoreria, p => p.EnviarARevision(ctx.UsuarioId), ct);

    public Task<ResultadoOperacion<ProgramacionPagoRespuesta>> AutorizarProgramacionAsync(ContextoOperacion ctx, int id, CancellationToken ct) =>
        TransitarAsync(ctx, id, RolesFlujoTesoreria.Direccion, p => p.Autorizar(ctx.UsuarioId), ct);

    public Task<ResultadoOperacion<ProgramacionPagoRespuesta>> RechazarProgramacionAsync(ContextoOperacion ctx, int id, CancellationToken ct) =>
        TransitarAsync(ctx, id, RolesFlujoTesoreria.Direccion, p => p.Rechazar(ctx.UsuarioId), ct);

    public async Task<ResultadoOperacion<PagoProveedorRespuesta>> RegistrarPagoAsync(ContextoOperacion ctx, SolicitudPagoProveedor s, CancellationToken ct)
    {
        if (!ctx.Roles.Contains(RolesFlujoTesoreria.Tesoreria))
            return ResultadoOperacion<PagoProveedorRespuesta>.Falla(ErrorOperacion.NoAutorizado, "Se requiere el rol TESORERIA.");

        var proveedor = await repo.ObtenerProveedorAsync(ctx.OrganizacionId, s.ProveedorId, ct);
        if (proveedor is null)
            return ResultadoOperacion<PagoProveedorRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");
        if (proveedor.RequiereContrarrecibo && !s.ContrarreciboLiberado)
            return ResultadoOperacion<PagoProveedorRespuesta>.Falla(ErrorOperacion.Validacion, "El proveedor exige contrarrecibo liberado para pagar.");
        if (await repo.ExisteFolioPagoAsync(ctx.OrganizacionId, s.Folio.Trim(), ct))
            return ResultadoOperacion<PagoProveedorRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe un pago con ese folio.");

        var suma = s.Aplicaciones.Sum(a => a.MontoAplicado);
        if (suma != s.Monto)
            return ResultadoOperacion<PagoProveedorRespuesta>.Falla(ErrorOperacion.Validacion, "La suma de aplicaciones debe ser igual al monto del pago.");

        ProgramacionPago? programacion = null;
        if (s.ProgramacionPagoId is int programacionId)
        {
            programacion = await repo.ObtenerProgramacionAsync(ctx.OrganizacionId, programacionId, ct);
            if (programacion is null)
                return ResultadoOperacion<PagoProveedorRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Programación no encontrada.");
            if (programacion.Estado != EstadoProgramacionPago.Autorizada)
                return ResultadoOperacion<PagoProveedorRespuesta>.Falla(ErrorOperacion.EstadoInvalido, "El pago exige una programación autorizada.");
        }

        try
        {
            var pago = new PagoProveedor(ctx.OrganizacionId, proveedor.Id, s.Folio.Trim(), s.FechaPago, s.Monto, programacion?.Id, ctx.UsuarioId);
            pago.RegistrarReferencia(s.ReferenciaBancaria, ctx.UsuarioId);
            foreach (var a in s.Aplicaciones)
            {
                var factura = await repo.ObtenerFacturaAsync(ctx.OrganizacionId, a.FacturaProveedorId, ct);
                if (factura is null || factura.ProveedorId != proveedor.Id)
                    return ResultadoOperacion<PagoProveedorRespuesta>.Falla(ErrorOperacion.Validacion, "Una factura no pertenece al proveedor.");
                factura.AplicarPago(a.MontoAplicado, s.FechaPago, ctx.UsuarioId);
                pago.AgregarAplicacion(factura.Id, a.MontoAplicado);
            }
            programacion?.MarcarEjecutada(ctx.UsuarioId);
            repo.Agregar(pago);
            await uow.SaveChangesAsync(ct);
            return ResultadoOperacion<PagoProveedorRespuesta>.Ok(new PagoProveedorRespuesta(pago.Id, pago.Folio, pago.FechaPago, pago.Monto, pago.ReferenciaBancaria));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return ResultadoOperacion<PagoProveedorRespuesta>.Falla(ErrorOperacion.EstadoInvalido, ex.Message);
        }
    }

    public async Task<IReadOnlyList<LineaAntiguedadRespuesta>> AntiguedadAsync(ContextoOperacion ctx, DateOnly? corte, CancellationToken ct)
    {
        var fechaCorte = corte ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var facturas = await repo.FacturasParaAntiguedadAsync(ctx.OrganizacionId, ct);
        return facturas.Select(f =>
        {
            var origen = f.FechaVencimiento ?? f.FechaFactura;
            var dias = fechaCorte.DayNumber - origen.DayNumber;
            if (dias < 0) dias = 0;
            return new LineaAntiguedadRespuesta(
                f.Id, f.Folio, f.Proveedor.RazonSocial, f.FechaFactura, f.FechaVencimiento,
                f.Total, f.SaldoPendiente, dias, CalendarioCorrida.RangoAntiguedad(dias));
        }).ToList();
    }

    public async Task<ResultadoOperacion<EstadoCuentaCxpRespuesta>> EstadoCuentaAsync(ContextoOperacion ctx, int proveedorId, CancellationToken ct)
    {
        var proveedor = await repo.ObtenerProveedorAsync(ctx.OrganizacionId, proveedorId, ct);
        if (proveedor is null)
            return ResultadoOperacion<EstadoCuentaCxpRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");
        var facturas = await repo.ListarFacturasAsync(ctx.OrganizacionId, proveedorId, false, ct);
        var respuesta = facturas.Select(Mapa).ToList();
        return ResultadoOperacion<EstadoCuentaCxpRespuesta>.Ok(
            new EstadoCuentaCxpRespuesta(proveedor.Id, proveedor.RazonSocial, respuesta.Sum(f => f.SaldoPendiente), respuesta));
    }

    private async Task<ResultadoOperacion<ProgramacionPagoRespuesta>> TransitarAsync(
        ContextoOperacion ctx, int id, string rol, Action<ProgramacionPago> accion, CancellationToken ct)
    {
        if (!ctx.Roles.Contains(rol))
            return ResultadoOperacion<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.NoAutorizado, $"Se requiere el rol {rol}.");
        var programacion = await repo.ObtenerProgramacionAsync(ctx.OrganizacionId, id, ct);
        if (programacion is null)
            return ResultadoOperacion<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Programación no encontrada.");
        try
        {
            accion(programacion);
            await uow.SaveChangesAsync(ct);
            return ResultadoOperacion<ProgramacionPagoRespuesta>.Ok(Mapa(programacion));
        }
        catch (InvalidOperationException ex)
        {
            return ResultadoOperacion<ProgramacionPagoRespuesta>.Falla(ErrorOperacion.EstadoInvalido, ex.Message);
        }
    }

    private static ProveedorRespuesta Mapa(Proveedor p) =>
        new(p.Id, p.Codigo, p.Rfc, p.RazonSocial, p.NombreComercial, p.RequiereContrarrecibo, p.Clabe, p.Banco, p.Moneda, p.Activo);

    private static PagoRecurrenteRespuesta Mapa(PagoRecurrente p) =>
        new(p.Id, p.ProveedorId, p.Concepto, p.MontoEstimado, p.DiaProgramado, p.Activo);

    private static OrdenCompraRespuesta Mapa(OrdenCompra o) => new(
        o.Id, o.ProveedorId, o.Folio, o.TipoCompra, o.Estado, o.FechaOrden, o.Moneda, o.TipoCambio, o.MontoTotal,
        o.Partidas.Select(p => new PartidaOrdenRespuesta(p.Id, p.NumeroLinea, p.ClaveProducto, p.Descripcion, p.CantidadOrdenada, p.CantidadRecibida, p.PrecioUnitario, p.UnidadMedida)).ToList());

    private static FacturaProveedorRespuesta Mapa(FacturaProveedor f) =>
        new(f.Id, f.ProveedorId, f.OrdenCompraId, f.Uuid, f.Folio, f.FechaFactura, f.FechaTentativaPago, f.FechaRealPago, f.Total, f.SaldoPendiente, f.Estado);

    private static ProgramacionPagoRespuesta Mapa(ProgramacionPago p) =>
        new(p.Id, p.Folio, p.FechaProgramacion, p.DiaCorrida, p.Estado, p.MontoTotal);
}
