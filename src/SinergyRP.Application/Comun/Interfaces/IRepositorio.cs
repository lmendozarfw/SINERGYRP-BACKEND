namespace SinergyRP.Application.Comun.Interfaces;

public interface IRepositorio;

public interface IRepositorioEscritura<TEntidad> where TEntidad : class
{
    Task AgregarAsync(TEntidad entidad, CancellationToken cancellationToken);
    Task ActualizarAsync(TEntidad entidad, CancellationToken cancellationToken);
    Task EliminarAsync(TEntidad entidad, CancellationToken cancellationToken);
}

public interface IRepositorioPorId<TEntidad, TId> where TEntidad : class
{
    Task<TEntidad?> ObtenerPorIdAsync(TId id, CancellationToken cancellationToken);
    Task<bool> ExistePorIdAsync(TId id, CancellationToken cancellationToken);
}

public interface IRepositorioPaginado<TEntidad> where TEntidad : class
{
    Task<IResultadoPaginado<TEntidad>> ObtenerAsync(
        ContextoOperacion contexto,
        PaginacionDto paginacion,
        CancellationToken cancellationToken);
}

public interface IRepositorio<TEntidad>
    : IRepositorio,
      IRepositorioEscritura<TEntidad>,
      IRepositorioPorId<TEntidad, int>
    where TEntidad : class;
