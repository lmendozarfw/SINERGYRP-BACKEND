using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

public interface ITipoCambioRepositorio : IRepositorio<TipoCambio>, IRepositorioPaginado<TipoCambio>
{
    Task<bool> ExistePorMonedaIdOrigenIdDestino(int idOrigen, int idDestino, DateOnly fecha, CancellationToken cancellationToken);
    Task<ICollection<TipoCambio>> ObtenerParaSelectorAsync(CancellationToken ct);
    Task<TipoCambio?> ObtenerUltimoPorMonedasAsync(int idMonedaOrigen, int idMonedaDestino, CancellationToken cancellationToken);
}
