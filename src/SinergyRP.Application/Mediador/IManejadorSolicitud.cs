namespace SinergyRP.Application.Mediador;
public interface IManejadorSolicitud<TSolicitud, TRespuesta> where TSolicitud : ISolicitud<TRespuesta>
{
    Task<TRespuesta> Ejecutar(TSolicitud solicitud, CancellationToken cancellationToken);
}