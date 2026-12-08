using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Infrastructure.Paginacion;
using SinergyRP.Infrastructure.Persistencia;

namespace SinergyRP.Infrastructure.Repositorios;

public class PaisRepositorio(ApplicationDbContext context) : IPaisRepositorio
{
    public void Agregar(Pais pais) => context.Paises.Add(pais);

    public Task AgregarAsync(Pais entidad, CancellationToken cancellationToken) => context.Paises.AddAsync(entidad, cancellationToken).AsTask();

    public Task ActualizarAsync(Pais entidad, CancellationToken cancellationToken)
    {
        context.Paises.Update(entidad);
        return Task.CompletedTask;
    }

    public Task EliminarAsync(Pais entidad, CancellationToken cancellationToken)
    {
        context.Paises.Remove(entidad);
        return Task.CompletedTask;
    }

    public Task<bool> ExistePorCodigoAsync(string codigo, CancellationToken cancellationToken)
        => context.Paises.AnyAsync(p => p.Codigo == codigo, cancellationToken);

    public Task<bool> ExistePorCodigoAsync(string codigo, int idExcluir, CancellationToken cancellationToken)
        => context.Paises.AnyAsync(p => p.Codigo == codigo && p.Id != idExcluir, cancellationToken);

    public Task<bool> ExistePorIdAsync(int id, CancellationToken cancellationToken)
        => context.Paises.AnyAsync(p => p.Id == id, cancellationToken);

    public async Task<IResultadoPaginado<Pais>> ObtenerAsync(ContextoOperacion contexto, PaginacionDto paginacion, CancellationToken cancellationToken)
    {
        return await context.Paises
            .AsNoTracking()
            .OrderBy(p => p.Nombre)
            .Paginar(paginacion, cancellationToken);
    }

    public Task<Pais?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
        => context.Paises.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<ICollection<Pais>> ObtenerParaSelectorAsync(CancellationToken cancellationToken)
    {
        return await context.Paises.AsNoTracking().ToListAsync(cancellationToken);
    }

}
