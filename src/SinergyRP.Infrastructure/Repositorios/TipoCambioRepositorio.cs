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
        context.TipoCambios.Update(entidad);
        return Task.CompletedTask;
    }

    public async Task AgregarAsync(TipoCambio entidad, CancellationToken cancellationToken)
    {
        await context.TipoCambios.AddAsync(entidad, cancellationToken);
    }

    public Task EliminarAsync(TipoCambio entidad, CancellationToken cancellationToken)
    {
        context.TipoCambios.Remove(entidad);
        return Task.CompletedTask;
    }

    public Task<bool> ExistePorIdAsync(int id, CancellationToken cancellationToken)
    {
        return context.TipoCambios.AnyAsync(x => x.Id == id, cancellationToken);
    }

    public Task<bool> ExistePorMonedaIdOrigenIdDestino(int idOrigen, int idDestino, DateOnly fecha, CancellationToken cancellationToken)
    {
        return context.TipoCambios.AnyAsync(
            x => x.IdMonedaOrigen == idOrigen && x.IdMonedaDestino == idDestino && x.Fecha == fecha,
            cancellationToken);
    }

    public async Task<IResultadoPaginado<TipoCambio>> ObtenerAsync(ContextoOperacion contexto, PaginacionDto paginacion, CancellationToken cancellationToken)
    {
        return await context.TipoCambios
            .AsNoTracking()
            .Include(tc => tc.MonedaOrigen)
            .Include(tc => tc.MonedaDestino)
            .OrderByDescending(tc => tc.Fecha)
            .ThenBy(tc => tc.MonedaOrigen.Codigo)
            .ThenBy(tc => tc.MonedaDestino.Codigo)
            .Paginar(paginacion, cancellationToken);
    }

    public Task<TipoCambio?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        return context.TipoCambios
            .Include(tc => tc.MonedaOrigen)
            .Include(tc => tc.MonedaDestino)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}