using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Infrastructure.Repositorios;

public class TipoCambioRepositorio : ITipoCambioRepositorio
{
    public Task ActualizarAsync(TipoCambio entidad, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task AgregarAsync(TipoCambio entidad, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task EliminarAsync(TipoCambio entidad, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistePorIdAsync(int id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistePorMonedaIdOrigenIdDestino(int idOrganizacion, int idOrigen, int idDestino)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<TipoCambio>> ObtenerAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<TipoCambio?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}