using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clientes;

public sealed record ActualizarInformacionCreditoSolicitud(
    int? FormaPagoPredeterminadaId,
    int? MetodoPagoPredeterminadoId,
    decimal? LimiteCredito,
    int? DiasCredito,
    string? Observaciones
);

public sealed record ActualizarInformacionCreditoComando(
    ContextoOperacion Contexto,
    int ClienteId,
    int? FormaPagoPredeterminadaId,
    int? MetodoPagoPredeterminadoId,
    decimal? LimiteCredito,
    int? DiasCredito,
    string? Observaciones
) : ISolicitud<Resultado<ClienteDetalleRespuesta>>;

public sealed class ActualizarInformacionCreditoManejador(
    IClienteRepositorio repositorio,
    IFormaPagoSatRepositorio formaPagoRepositorio,
    IMetodoPagoSatRepositorio metodoPagoRepositorio,
    IUnitOfWork unitOfWork)
    : IManejadorSolicitud<ActualizarInformacionCreditoComando, Resultado<ClienteDetalleRespuesta>>
{
    public async Task<Resultado<ClienteDetalleRespuesta>> Ejecutar(
        ActualizarInformacionCreditoComando solicitud,
        CancellationToken cancellationToken)
    {
        var contexto = solicitud.Contexto;
        var cliente = await repositorio.ObtenerAgregadoAsync(solicitud.ClienteId, contexto.OrganizacionId, cancellationToken);
        if (cliente is null)
        {
            return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cliente no encontrado.");
        }

        FormaPagoSat? formaPago = null;
        if (solicitud.FormaPagoPredeterminadaId is int formaPagoId)
        {
            formaPago = await formaPagoRepositorio.ObtenerPorIdAsync(formaPagoId, cancellationToken);
            if (formaPago is null)
            {
                return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Forma de pago no encontrada.");
            }
        }

        MetodoPagoSat? metodoPago = null;
        if (solicitud.MetodoPagoPredeterminadoId is int metodoPagoId)
        {
            metodoPago = await metodoPagoRepositorio.ObtenerPorIdAsync(metodoPagoId, cancellationToken);
            if (metodoPago is null)
            {
                return Resultado<ClienteDetalleRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Método de pago no encontrado.");
            }
        }

        cliente.ActualizarInformacionDeCredito(
            formaPago,
            metodoPago,
            solicitud.LimiteCredito,
            solicitud.DiasCredito,
            solicitud.Observaciones,
            contexto.UsuarioId);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ClienteDetalleRespuesta>.Ok(ClienteDetalleRespuesta.Mapear(cliente));
    }
}
