namespace SinergyRP.Application.Mediador;

public interface IMediador
{
    Task<TRespuesta> Enviar<TRespuesta>(ISolicitud<TRespuesta> solicitud, CancellationToken cancellationToken = default);
}
