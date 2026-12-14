using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Infrastructure.Paginacion;
using SinergyRP.Infrastructure.Persistencia;

namespace SinergyRP.Infrastructure.Repositorios;

public class MonedaRepositorio(ApplicationDbContext context) : IMonedaRepositorio
{
    public Task ActualizarAsync(Moneda entidad, CancellationToken cancellationToken)
    {
        context.Monedas.Update(entidad);
        return Task.CompletedTask;
    }

    public void Agregar(Moneda moneda) => context.Monedas.Add(moneda);

    public async Task AgregarAsync(Moneda entidad, CancellationToken cancellationToken)
    {
        await context.Monedas.AddAsync(entidad, cancellationToken);
    }

    public Task EliminarAsync(Moneda entidad, CancellationToken cancellationToken)
    {
        context.Monedas.Remove(entidad);
        return Task.CompletedTask;
    }

    public Task<bool> ExistePorCodigoAsync(string codigo, CancellationToken cancellationToken)
    {
        return context.Monedas.AnyAsync(
            m => m.Codigo == codigo && m.FechaEliminacion == null,
            cancellationToken);
    }

    public Task<bool> ExistePorCodigoAsync(string codigo, int idExcluir, CancellationToken cancellationToken)
    {
        return context.Monedas.AnyAsync(
            m => m.Codigo == codigo && m.Id != idExcluir && m.FechaEliminacion == null,
            cancellationToken);
    }

    public Task<bool> ExistePorIdAsync(int id, CancellationToken cancellationToken)
    {
        return context.Monedas.AnyAsync(m => m.Id == id && m.FechaEliminacion == null, cancellationToken);
    }

    public async Task<IResultadoPaginado<Moneda>> ObtenerAsync(ContextoOperacion contexto, PaginacionDto paginacion, CancellationToken cancellationToken)
    {
        return await context.Monedas
            .AsNoTracking()
            .Where(m => m.FechaEliminacion == null)
            .OrderBy(m => m.Codigo)
            .Paginar(paginacion, cancellationToken);
    }

    public async Task<Moneda?> ObtenerPorCodigoAsync(string codigo, CancellationToken cancellationToken)
    {
        return await context.Monedas.FirstOrDefaultAsync(m => m.Codigo == codigo && m.FechaEliminacion == null, cancellationToken);
    }

    public Task<Moneda?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        return context.Monedas.FirstOrDefaultAsync(m => m.Id == id && m.FechaEliminacion == null, cancellationToken);
    }
}
