using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Cobros;

public sealed record AplicacionCobroSolicitud(int DocumentoCobroId, decimal MontoAplicado);

public sealed record RegistrarCobroClienteSolicitud(
    int ClienteId, int? ProgramacionCobroId, string Folio, DateOnly FechaCobro, decimal Monto,
    string? ReferenciaBancaria, string? ComplementoPagoUuid, IReadOnlyList<AplicacionCobroSolicitud> Aplicaciones);

public sealed record CobroClienteRespuesta(int Id, string Folio, DateOnly FechaCobro, decimal Monto, string? ReferenciaBancaria, string? ComplementoPagoUuid);

public sealed record RegistrarCobroClienteComando(ContextoOperacion Contexto, RegistrarCobroClienteSolicitud Solicitud)
    : ISolicitud<ResultadoOperacion<CobroClienteRespuesta>>;

public sealed class RegistrarCobroClienteManejador(
    ICobroClienteRepositorio cobros,
    IClienteRepositorio clientes,
    IDocumentoCobroRepositorio documentos,
    IProgramacionCobroRepositorio programaciones,
    IUnitOfWork unitOfWork) : IManejadorSolicitud<RegistrarCobroClienteComando, ResultadoOperacion<CobroClienteRespuesta>>
{
    public async Task<ResultadoOperacion<CobroClienteRespuesta>> Ejecutar(RegistrarCobroClienteComando solicitud, CancellationToken cancellationToken)
    {
        var ctx = solicitud.Contexto;
        var datos = solicitud.Solicitud;
        if (!ctx.Roles.Contains(RolesFlujoTesoreria.Tesoreria))
            return ResultadoOperacion<CobroClienteRespuesta>.Falla(ErrorOperacion.NoAutorizado, "Se requiere el rol TESORERIA.");
        if (await clientes.ObtenerPorIdAsync(datos.ClienteId, ctx.OrganizacionId, cancellationToken) is null)
            return ResultadoOperacion<CobroClienteRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cliente no encontrado.");
        if (await cobros.ExistePorFolioAsync(ctx.OrganizacionId, datos.Folio.Trim(), cancellationToken))
            return ResultadoOperacion<CobroClienteRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe un cobro con ese folio.");
        if (datos.Aplicaciones.Sum(a => a.MontoAplicado) != datos.Monto)
            return ResultadoOperacion<CobroClienteRespuesta>.Falla(ErrorOperacion.Validacion, "La suma de aplicaciones debe ser igual al monto del cobro.");

        ProgramacionCobro? programacion = null;
        if (datos.ProgramacionCobroId is int programacionId)
        {
            programacion = await programaciones.ObtenerPorIdAsync(programacionId, ctx.OrganizacionId, cancellationToken);
            if (programacion is null)
                return ResultadoOperacion<CobroClienteRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Programación no encontrada.");
            if (programacion.Estado != EstadoProgramacionCobro.Autorizada)
                return ResultadoOperacion<CobroClienteRespuesta>.Falla(ErrorOperacion.EstadoInvalido, "El cobro exige una programación autorizada.");
        }

        try
        {
            var cobro = new CobroCliente(ctx.OrganizacionId, datos.ClienteId, datos.Folio.Trim(), datos.FechaCobro, datos.Monto, ctx.UsuarioId);
            cobro.RegistrarComplemento(datos.ReferenciaBancaria, datos.ComplementoPagoUuid, ctx.UsuarioId);
            foreach (var aplicacion in datos.Aplicaciones)
            {
                var documento = await documentos.ObtenerPorIdAsync(aplicacion.DocumentoCobroId, ctx.OrganizacionId, cancellationToken);
                if (documento is null || documento.ClienteId != datos.ClienteId)
                    return ResultadoOperacion<CobroClienteRespuesta>.Falla(ErrorOperacion.Validacion, "Un documento no pertenece al cliente.");
                documento.AplicarCobro(aplicacion.MontoAplicado, ctx.UsuarioId);
                cobro.AgregarAplicacion(documento.Id, aplicacion.MontoAplicado);
            }
            programacion?.MarcarEjecutada(ctx.UsuarioId);
            cobros.Agregar(cobro);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return ResultadoOperacion<CobroClienteRespuesta>.Ok(
                new CobroClienteRespuesta(cobro.Id, cobro.Folio, cobro.FechaCobro, cobro.Monto, cobro.ReferenciaBancaria, cobro.ComplementoPagoUuid));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return ResultadoOperacion<CobroClienteRespuesta>.Falla(ErrorOperacion.EstadoInvalido, ex.Message);
        }
    }
}
