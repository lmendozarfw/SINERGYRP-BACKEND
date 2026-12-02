namespace SinergyRP.Application.Comun.Interfaces;
public interface IComportamientoSolicitud<TSolicitud, TRespuesta>
{
    Task<TRespuesta> Ejecutar(TSolicitud solicitud, Func<Task<TRespuesta>> siguiente, CancellationToken ct);
}