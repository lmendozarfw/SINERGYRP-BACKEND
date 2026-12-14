using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

public interface ITipoCambioRepositorio : IRepositorio<TipoCambio>
{
    Task<bool> ExistePorMonedaIdOrigenIdDestino(int idOrigen, int idDestino, DateOnly fecha, CancellationToken cancellationToken);
}