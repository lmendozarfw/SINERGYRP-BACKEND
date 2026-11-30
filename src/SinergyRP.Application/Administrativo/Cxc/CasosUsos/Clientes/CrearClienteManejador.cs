using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clientes;

public sealed record CrearClienteSolicitud(
    string Codigo,
    string RazonSocial,
    int RegimenFiscalId,
    int TipoIvaId,
    string? Rfc = null,
    string? NombreComercial = null,
    string? TipoPersona = null,
    string? IdentificadorFiscalExtranjero = null,
    string? CuentaContable = null,
    int? UsoCfdiPredeterminadoId = null,
    int? FormaPagoPredeterminadaId = null,
    int? MetodoPagoPredeterminadoId = null,
    decimal? LimiteCredito = null,
    int? DiasCredito = null,
    string? Observaciones = null);

public sealed record CrearClienteComando(ContextoOperacion Contexto, CrearClienteSolicitud Solicitud)
    : ISolicitud<ResultadoOperacion<ClienteRespuesta>>;

public sealed class CrearClienteManejador(IClienteRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<CrearClienteComando, ResultadoOperacion<ClienteRespuesta>>
{
    public async Task<ResultadoOperacion<ClienteRespuesta>> Ejecutar(CrearClienteComando solicitud, CancellationToken cancellationToken)
    {
        var codigo = solicitud.Solicitud.Codigo.Trim();
        if (await repositorio.ExistePorCodigoAsync(solicitud.Contexto.OrganizacionId, codigo, cancellationToken))
            return ResultadoOperacion<ClienteRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe un cliente con ese código.");

        var cliente = new Cliente(
            solicitud.Contexto.OrganizacionId,
            codigo,
            solicitud.Solicitud.RazonSocial,
            solicitud.Solicitud.RegimenFiscalId,
            solicitud.Solicitud.TipoIvaId,
            solicitud.Contexto.UsuarioId,
            solicitud.Solicitud.Rfc,
            solicitud.Solicitud.NombreComercial,
            solicitud.Solicitud.TipoPersona,
            solicitud.Solicitud.IdentificadorFiscalExtranjero,
            solicitud.Solicitud.CuentaContable,
            solicitud.Solicitud.UsoCfdiPredeterminadoId,
            solicitud.Solicitud.FormaPagoPredeterminadaId,
            solicitud.Solicitud.MetodoPagoPredeterminadoId,
            solicitud.Solicitud.LimiteCredito,
            solicitud.Solicitud.DiasCredito,
            solicitud.Solicitud.Observaciones);
        repositorio.Agregar(cliente);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ResultadoOperacion<ClienteRespuesta>.Ok(Mapa(cliente));
    }

    internal static ClienteRespuesta Mapa(Cliente cliente) =>
        new(cliente.Id, cliente.Codigo, cliente.Rfc, cliente.RazonSocial, cliente.NombreComercial, cliente.Activo);
}
