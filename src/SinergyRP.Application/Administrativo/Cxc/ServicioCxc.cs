using SinergyRP.Application.Administrativo.Cxp;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxc;

/// <inheritdoc cref="IServicioCxc"/>
public sealed class ServicioCxc(IRepositorioCxc repo, IUnitOfWork uow) : IServicioCxc
{
    public async Task<ResultadoOperacion<ClienteRespuesta>> CrearClienteAsync(ContextoOperacion ctx, SolicitudCliente s, CancellationToken ct)
    {
        var codigo = s.Codigo.Trim();
        if (await repo.ExisteCodigoClienteAsync(ctx.OrganizacionId, codigo, ct))
            return ResultadoOperacion<ClienteRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe un cliente con ese código.");
        var cliente = new Cliente(ctx.OrganizacionId, codigo, s.Rfc, s.RazonSocial, ctx.UsuarioId);
        cliente.DefinirNombreComercial(s.NombreComercial, ctx.UsuarioId);
        repo.Agregar(cliente);
        await uow.SaveChangesAsync(ct);
        return ResultadoOperacion<ClienteRespuesta>.Ok(Mapa(cliente));
    }

    public async Task<IReadOnlyList<ClienteRespuesta>> ListarClientesAsync(ContextoOperacion ctx, CancellationToken ct) =>
        (await repo.ListarClientesAsync(ctx.OrganizacionId, ct)).Select(Mapa).ToList();

    public async Task<ResultadoOperacion<DocumentoCobroRespuesta>> RegistrarDocumentoAsync(ContextoOperacion ctx, SolicitudDocumentoCobro s, CancellationToken ct)
    {
        var uuid = s.Uuid.Trim();
        if (await repo.ObtenerClienteAsync(ctx.OrganizacionId, s.ClienteId, ct) is null)
            return ResultadoOperacion<DocumentoCobroRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cliente no encontrado.");
        if (await repo.ExisteUuidDocumentoAsync(ctx.OrganizacionId, uuid, ct))
            return ResultadoOperacion<DocumentoCobroRespuesta>.Falla(ErrorOperacion.Duplicado, "El UUID ya está registrado.");

        try
        {
            var documento = new DocumentoCobro(
                ctx.OrganizacionId, s.ClienteId, s.TipoDocumento, uuid, s.Folio.Trim(),
                s.FechaDocumento, s.Subtotal, s.Iva, s.Total, s.Moneda, ctx.UsuarioId);
            documento.DefinirVencimiento(s.FechaVencimiento, s.RutaArchivoPdf, s.RutaArchivoXml);
            repo.Agregar(documento);
            await uow.SaveChangesAsync(ct);
            return ResultadoOperacion<DocumentoCobroRespuesta>.Ok(Mapa(documento));
        }
        catch (ArgumentException ex)
        {
            return ResultadoOperacion<DocumentoCobroRespuesta>.Falla(ErrorOperacion.Validacion, ex.Message);
        }
    }

    public async Task<IReadOnlyList<DocumentoCobroRespuesta>> ListarDocumentosAsync(ContextoOperacion ctx, int? clienteId, bool soloConSaldo, CancellationToken ct) =>
        (await repo.ListarDocumentosAsync(ctx.OrganizacionId, clienteId, soloConSaldo, ct)).Select(Mapa).ToList();

    public async Task<ResultadoOperacion<ProgramacionCobroRespuesta>> CrearProgramacionAsync(ContextoOperacion ctx, SolicitudProgramacionCobro s, CancellationToken ct)
    {
        if (!ctx.Roles.Contains(RolesFlujoTesoreria.Tesoreria))
            return ResultadoOperacion<ProgramacionCobroRespuesta>.Falla(ErrorOperacion.NoAutorizado, "Se requiere el rol TESORERIA.");
        if (await repo.ExisteFolioProgramacionAsync(ctx.OrganizacionId, s.Folio.Trim(), ct))
            return ResultadoOperacion<ProgramacionCobroRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe una programación con ese folio.");

        try
        {
            var programacion = new ProgramacionCobro(ctx.OrganizacionId, s.Folio.Trim(), s.FechaProgramacion, ctx.UsuarioId);
            foreach (var d in s.Detalles)
            {
                var documento = await repo.ObtenerDocumentoAsync(ctx.OrganizacionId, d.DocumentoCobroId, ct);
                if (documento is null)
                    return ResultadoOperacion<ProgramacionCobroRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Un documento de la programación no existe.");
                if (documento.Estado is EstadoDocumentoCobro.Cancelada or EstadoDocumentoCobro.Cobrada)
                    return ResultadoOperacion<ProgramacionCobroRespuesta>.Falla(ErrorOperacion.EstadoInvalido, $"El documento {documento.Folio} no se puede programar.");
                if (d.MontoProgramado > documento.SaldoPendiente)
                    return ResultadoOperacion<ProgramacionCobroRespuesta>.Falla(ErrorOperacion.Validacion, $"El monto del documento {documento.Folio} supera el saldo.");
                programacion.AgregarDetalle(documento.Id, d.MontoProgramado);
            }
            repo.Agregar(programacion);
            await uow.SaveChangesAsync(ct);
            return ResultadoOperacion<ProgramacionCobroRespuesta>.Ok(Mapa(programacion));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return ResultadoOperacion<ProgramacionCobroRespuesta>.Falla(ErrorOperacion.Validacion, ex.Message);
        }
    }

    public Task<ResultadoOperacion<ProgramacionCobroRespuesta>> EnviarProgramacionAsync(ContextoOperacion ctx, int id, CancellationToken ct) =>
        TransitarAsync(ctx, id, RolesFlujoTesoreria.Tesoreria, p => p.EnviarARevision(ctx.UsuarioId), ct);

    public Task<ResultadoOperacion<ProgramacionCobroRespuesta>> AutorizarProgramacionAsync(ContextoOperacion ctx, int id, CancellationToken ct) =>
        TransitarAsync(ctx, id, RolesFlujoTesoreria.Direccion, p => p.Autorizar(ctx.UsuarioId), ct);

    public Task<ResultadoOperacion<ProgramacionCobroRespuesta>> RechazarProgramacionAsync(ContextoOperacion ctx, int id, CancellationToken ct) =>
        TransitarAsync(ctx, id, RolesFlujoTesoreria.Direccion, p => p.Rechazar(ctx.UsuarioId), ct);

    public async Task<ResultadoOperacion<CobroClienteRespuesta>> RegistrarCobroAsync(ContextoOperacion ctx, SolicitudCobroCliente s, CancellationToken ct)
    {
        if (!ctx.Roles.Contains(RolesFlujoTesoreria.Tesoreria))
            return ResultadoOperacion<CobroClienteRespuesta>.Falla(ErrorOperacion.NoAutorizado, "Se requiere el rol TESORERIA.");
        if (await repo.ObtenerClienteAsync(ctx.OrganizacionId, s.ClienteId, ct) is null)
            return ResultadoOperacion<CobroClienteRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cliente no encontrado.");
        if (await repo.ExisteFolioCobroAsync(ctx.OrganizacionId, s.Folio.Trim(), ct))
            return ResultadoOperacion<CobroClienteRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe un cobro con ese folio.");
        if (s.Aplicaciones.Sum(a => a.MontoAplicado) != s.Monto)
            return ResultadoOperacion<CobroClienteRespuesta>.Falla(ErrorOperacion.Validacion, "La suma de aplicaciones debe ser igual al monto del cobro.");

        ProgramacionCobro? programacion = null;
        if (s.ProgramacionCobroId is int programacionId)
        {
            programacion = await repo.ObtenerProgramacionAsync(ctx.OrganizacionId, programacionId, ct);
            if (programacion is null)
                return ResultadoOperacion<CobroClienteRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Programación no encontrada.");
            if (programacion.Estado != EstadoProgramacionCobro.Autorizada)
                return ResultadoOperacion<CobroClienteRespuesta>.Falla(ErrorOperacion.EstadoInvalido, "El cobro exige una programación autorizada.");
        }

        try
        {
            var cobro = new CobroCliente(ctx.OrganizacionId, s.ClienteId, s.Folio.Trim(), s.FechaCobro, s.Monto, ctx.UsuarioId);
            cobro.RegistrarComplemento(s.ReferenciaBancaria, s.ComplementoPagoUuid, ctx.UsuarioId);
            foreach (var a in s.Aplicaciones)
            {
                var documento = await repo.ObtenerDocumentoAsync(ctx.OrganizacionId, a.DocumentoCobroId, ct);
                if (documento is null || documento.ClienteId != s.ClienteId)
                    return ResultadoOperacion<CobroClienteRespuesta>.Falla(ErrorOperacion.Validacion, "Un documento no pertenece al cliente.");
                documento.AplicarCobro(a.MontoAplicado, ctx.UsuarioId);
                cobro.AgregarAplicacion(documento.Id, a.MontoAplicado);
            }
            programacion?.MarcarEjecutada(ctx.UsuarioId);
            repo.Agregar(cobro);
            await uow.SaveChangesAsync(ct);
            return ResultadoOperacion<CobroClienteRespuesta>.Ok(
                new CobroClienteRespuesta(cobro.Id, cobro.Folio, cobro.FechaCobro, cobro.Monto, cobro.ReferenciaBancaria, cobro.ComplementoPagoUuid));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return ResultadoOperacion<CobroClienteRespuesta>.Falla(ErrorOperacion.EstadoInvalido, ex.Message);
        }
    }

    public async Task<IReadOnlyList<LineaAntiguedadRespuesta>> AntiguedadAsync(ContextoOperacion ctx, DateOnly? corte, CancellationToken ct)
    {
        var fechaCorte = corte ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var documentos = await repo.ListarDocumentosAsync(ctx.OrganizacionId, null, true, ct);
        return documentos.Select(d =>
        {
            var origen = d.FechaVencimiento ?? d.FechaDocumento;
            var dias = fechaCorte.DayNumber - origen.DayNumber;
            if (dias < 0) dias = 0;
            return new LineaAntiguedadRespuesta(
                d.Id, d.Folio, d.Cliente.RazonSocial, d.FechaDocumento, d.FechaVencimiento,
                d.Total, d.SaldoPendiente, dias, CalendarioCorrida.RangoAntiguedad(dias));
        }).ToList();
    }

    public async Task<ResultadoOperacion<EstadoCuentaCxcRespuesta>> EstadoCuentaAsync(ContextoOperacion ctx, int clienteId, CancellationToken ct)
    {
        var cliente = await repo.ObtenerClienteAsync(ctx.OrganizacionId, clienteId, ct);
        if (cliente is null)
            return ResultadoOperacion<EstadoCuentaCxcRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cliente no encontrado.");
        var documentos = (await repo.ListarDocumentosAsync(ctx.OrganizacionId, clienteId, false, ct)).Select(Mapa).ToList();
        return ResultadoOperacion<EstadoCuentaCxcRespuesta>.Ok(
            new EstadoCuentaCxcRespuesta(cliente.Id, cliente.RazonSocial, documentos.Sum(d => d.SaldoPendiente), documentos));
    }

    private async Task<ResultadoOperacion<ProgramacionCobroRespuesta>> TransitarAsync(
        ContextoOperacion ctx, int id, string rol, Action<ProgramacionCobro> accion, CancellationToken ct)
    {
        if (!ctx.Roles.Contains(rol))
            return ResultadoOperacion<ProgramacionCobroRespuesta>.Falla(ErrorOperacion.NoAutorizado, $"Se requiere el rol {rol}.");
        var programacion = await repo.ObtenerProgramacionAsync(ctx.OrganizacionId, id, ct);
        if (programacion is null)
            return ResultadoOperacion<ProgramacionCobroRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Programación no encontrada.");
        try
        {
            accion(programacion);
            await uow.SaveChangesAsync(ct);
            return ResultadoOperacion<ProgramacionCobroRespuesta>.Ok(Mapa(programacion));
        }
        catch (InvalidOperationException ex)
        {
            return ResultadoOperacion<ProgramacionCobroRespuesta>.Falla(ErrorOperacion.EstadoInvalido, ex.Message);
        }
    }

    private static ClienteRespuesta Mapa(Cliente c) => new(c.Id, c.Codigo, c.Rfc, c.RazonSocial, c.NombreComercial, c.Activo);

    private static DocumentoCobroRespuesta Mapa(DocumentoCobro d) =>
        new(d.Id, d.ClienteId, d.TipoDocumento, d.Uuid, d.Folio, d.FechaDocumento, d.FechaVencimiento, d.Total, d.SaldoPendiente, d.Estado);

    private static ProgramacionCobroRespuesta Mapa(ProgramacionCobro p) =>
        new(p.Id, p.Folio, p.FechaProgramacion, p.Estado, p.MontoTotal);
}
