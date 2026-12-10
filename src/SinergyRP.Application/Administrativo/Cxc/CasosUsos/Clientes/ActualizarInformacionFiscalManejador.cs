using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clientes;

public sealed record ActualizarInformacionFiscalSolicitud(
    int? RegimenFiscalId,
    int? TipoIvaId,
    string? CuentaContable,
    int? UsoCfdiPredeterminadoId
);

public sealed record ActualizarInformacionFiscalComando(
    ContextoOperacion Contexto,
    int ClienteId,
    int? RegimenFiscalId,
    int? TipoIvaId,
    string? CuentaContable,
    int? UsoCfdiPredeterminadoId
) : ISolicitud<Resultado<ClienteDetalleRespuesta>>;

public sealed class ActualizarInformacionFiscalManejador(
    IClienteRepositorio repositorio,
    IRegimenFiscalRepositorio regimenFiscalRepositorio,
    ITipoIvaRepositorio tipoIvaRepositorio,
    IUsoCfdiSatRepositorio usoCfdiRepositorio,
    IUnitOfWork unitOfWork)
    : IManejadorSolicitud<ActualizarInformacionFiscalComando, Resultado<ClienteDetalleRespuesta>>
{
    public async Task<Resultado<ClienteDetalleRespuesta>> Ejecutar(
        ActualizarInformacionFiscalComando solicitud,
        CancellationToken cancellationToken)
    {
        var contexto = solicitud.Contexto;
        var cliente = await repositorio.ObtenerAgregadoAsync(solicitud.ClienteId, contexto.OrganizacionId, cancellationToken);
        if (cliente is null)
        {
            return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cliente no encontrado.");
        }

        RegimenFiscal? regimenFiscal = null;
        if (solicitud.RegimenFiscalId is int regimenFiscalId)
        {
            regimenFiscal = await regimenFiscalRepositorio.ObtenerPorIdAsync(regimenFiscalId, cancellationToken);
            if (regimenFiscal is null)
            {
                return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Régimen fiscal no encontrado.");
            }
        }

        TipoIva? tipoIva = null;
        if (solicitud.TipoIvaId is int tipoIvaId)
        {
            tipoIva = await tipoIvaRepositorio.ObtenerPorIdAsync(tipoIvaId, cancellationToken);
            if (tipoIva is null)
            {
                return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Tipo de IVA no encontrado.");
            }
        }

        UsoCfdiSat? usoCfdi = null;
        if (solicitud.UsoCfdiPredeterminadoId is int usoCfdiId)
        {
            usoCfdi = await usoCfdiRepositorio.ObtenerPorIdAsync(usoCfdiId, cancellationToken);
            if (usoCfdi is null)
            {
                return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Uso de CFDI no encontrado.");
            }
        }

        cliente.ActualizarInformacionFiscal(
            regimenFiscal,
            solicitud.CuentaContable,
            tipoIva,
            usoCfdi,
            contexto.UsuarioId);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ClienteDetalleRespuesta>.Ok(ClienteDetalleRespuesta.Mapear(cliente));
    }
}
