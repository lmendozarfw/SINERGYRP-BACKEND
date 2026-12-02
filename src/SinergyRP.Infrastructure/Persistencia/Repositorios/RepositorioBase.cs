using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Comun.Interfaces;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios;

/// <summary>
/// Operaciones comunes de <see cref="IRepositorio{TEntidad}"/>.
/// Cada repositorio concreto sigue hablando solo de su entidad.
/// </summary>
public abstract class RepositorioBase<TEntidad>(ApplicationDbContext db) : IRepositorio<TEntidad>
    where TEntidad : class
{
    protected ApplicationDbContext Db { get; } = db;
    protected abstract DbSet<TEntidad> Conjunto { get; }

    public void Agregar(TEntidad entidad) => Conjunto.Add(entidad);

    public Task AgregarAsync(TEntidad entidad, CancellationToken cancellationToken)
    {
        Conjunto.Add(entidad);
        return Task.CompletedTask;
    }

    public Task<TEntidad?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken) =>
        Conjunto.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id, cancellationToken);

    public async Task<IReadOnlyList<TEntidad>> ObtenerAsync(CancellationToken cancellationToken) =>
        await Conjunto.AsNoTracking().ToListAsync(cancellationToken);

    public Task<bool> ExistePorIdAsync(Guid id, CancellationToken cancellationToken) =>
        throw new NotImplementedException("Los identificadores de este módulo son enteros.");

    public Task ActualizarAsync(TEntidad entidad, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    public Task EliminarAsync(TEntidad entidad, CancellationToken cancellationToken)
    {
        Conjunto.Remove(entidad);
        return Task.CompletedTask;
    }

    public Task<bool> ExistePorIdAsync(int id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IResultadoPaginado<TEntidad>> ObtenerAsync(ContextoOperacion contexto, PaginacionDto paginacion, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
