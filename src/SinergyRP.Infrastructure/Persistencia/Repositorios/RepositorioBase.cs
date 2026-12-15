using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Infrastructure.Paginacion;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios;

/*
Implementación reutilizable de IRepositorioEscritura{TEntidad} y
IRepositorioPorId{TEntidad, TId}. Cada repositorio concreto decide que
capacidades expone y como filtra su consulta base.
*/
public abstract class RepositorioBase<TEntidad>(ApplicationDbContext db)
    : IRepositorio, IRepositorioEscritura<TEntidad>, IRepositorioPorId<TEntidad, int>
    where TEntidad : class
{
    protected ApplicationDbContext Db { get; } = db;
    protected abstract DbSet<TEntidad> Conjunto { get; }
    protected virtual IQueryable<TEntidad> Consulta => Conjunto;

    public void Agregar(TEntidad entidad) => Conjunto.Add(entidad);

    public async Task AgregarAsync(TEntidad entidad, CancellationToken cancellationToken)
    {
        await Conjunto.AddAsync(entidad, cancellationToken);
    }

    public virtual Task ActualizarAsync(TEntidad entidad, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    public Task EliminarAsync(TEntidad entidad, CancellationToken cancellationToken)
    {
        Conjunto.Remove(entidad);
        return Task.CompletedTask;
    }

    public virtual Task<TEntidad?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken) =>
        Consulta.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id, cancellationToken);

    public virtual Task<bool> ExistePorIdAsync(int id, CancellationToken cancellationToken) =>
        Consulta.AnyAsync(e => EF.Property<int>(e, "Id") == id, cancellationToken);

    protected Task<IResultadoPaginado<TEntidad>> PaginarAsync(
        IQueryable<TEntidad> consulta,
        PaginacionDto paginacion,
        CancellationToken cancellationToken) =>
        consulta.Paginar(paginacion, cancellationToken);
}
