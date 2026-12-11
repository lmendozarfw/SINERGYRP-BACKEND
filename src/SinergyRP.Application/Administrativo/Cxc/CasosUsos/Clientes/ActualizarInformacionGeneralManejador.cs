using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clientes;

public sealed record ActualizarInformacionGeneralSolicitud(
    string Codigo,
    string RazonSocial,
    TipoPersona TipoPersona,
    string Rfc,
    string NombreComercial,
    string? IdentificadorFiscalExtranjero = null,
    int? ClasificacionClienteId = null
);

public sealed record ActualizarInformacionGeneralComando(
    ContextoOperacion Contexto,
    int ClienteId,
    string Codigo,
    string RazonSocial,
    TipoPersona TipoPersona,
    string Rfc,
    string NombreComercial,
    string? IdentificadorFiscalExtranjero = null,
    int? ClasificacionClienteId = null
) : ISolicitud<Resultado<ClienteDetalleRespuesta>>;

public sealed class ActualizarInformacionGeneralManejador(
    IClienteRepositorio repositorio,
    IClasificacionClienteRepositorio clasificaciones,
    IUnitOfWork unitOfWork)
    : IManejadorSolicitud<ActualizarInformacionGeneralComando, Resultado<ClienteDetalleRespuesta>>
{
    public async Task<Resultado<ClienteDetalleRespuesta>> Ejecutar(
        ActualizarInformacionGeneralComando solicitud,
        CancellationToken cancellationToken)
    {
        var contexto = solicitud.Contexto;
        var cliente = await repositorio.ObtenerAgregadoAsync(solicitud.ClienteId, contexto.OrganizacionId, cancellationToken);
        if (cliente is null)
        {
            return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cliente no encontrado.");
        }

        var codigo = solicitud.Codigo.Trim();
        if (await repositorio.ExistePorCodigoAsync(contexto.OrganizacionId, codigo, solicitud.ClienteId, cancellationToken))
        {
            return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe un cliente con ese código.");
        }

        var rfc = solicitud.Rfc.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorRfcAsync(contexto.OrganizacionId, rfc, solicitud.ClienteId, cancellationToken))
        {
            return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe un cliente con ese RFC.");
        }

        ClasificacionCliente? clasificacion = null;
        if (solicitud.ClasificacionClienteId is int clasificacionId)
        {
            clasificacion = await clasificaciones.ObtenerPorIdAsync(clasificacionId, contexto.OrganizacionId, cancellationToken);
            if (clasificacion is null)
                return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Clasificación de cliente no encontrada.");
        }

        cliente.ActualizarInformacionGeneral(
            codigo,
            solicitud.TipoPersona,
            rfc,
            solicitud.RazonSocial,
            solicitud.NombreComercial,
            solicitud.IdentificadorFiscalExtranjero,
            contexto.UsuarioId);
        cliente.AsignarClasificacion(clasificacion, contexto.UsuarioId);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ClienteDetalleRespuesta>.Ok(ClienteDetalleRespuesta.Mapear(cliente));
    }
}
