using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Infrastructure.Paginacion;
using SinergyRP.Infrastructure.Persistencia;

namespace SinergyRP.Infrastructure.Repositorios;

public class TipoCambioRepositorio(ApplicationDbContext context) : ITipoCambioRepositorio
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

    public async Task<IResultadoPaginado<TipoCambio>> ObtenerAsync(ContextoOperacion contexto, PaginacionDto paginacion, CancellationToken cancellationToken)
    {
        var idOrganizacion = contexto.OrganizacionId;
        return await context.TipoCambios
            .AsNoTracking()
            .Include(tc => tc.MonedaOrigen)
            .Include(tc => tc.MonedaDestino)
            .Where(tc => tc.IdOrganizacion == idOrganizacion)
            .Paginar(paginacion, cancellationToken);
    }

    public Task<TipoCambio?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}