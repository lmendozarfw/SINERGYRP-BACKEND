/*
Interface en comun para los repositorios. 
Casi todos los reposiorios, sino es que realmente
todos trabajaran para hacer operaciones CRUD solo diferenciandose por la entidad. 
Por eso esta interface ayuda a reutilizar codigo de la defincion de los metodos comunes, 
para no escribirlos en el resto de repositorios.
*/

namespace SinergyRP.Application.Comun.Interfaces;

public interface IRepositorio<TEntidad> where TEntidad : class
{
    Task AgregarAsync(TEntidad entidad, CancellationToken cancellationToken);
    Task<TEntidad?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
    Task<IResultadoPaginado<TEntidad>> ObtenerAsync(ContextoOperacion contexto, PaginacionDto paginacion, CancellationToken cancellationToken);
    Task<bool> ExistePorIdAsync(int id, CancellationToken cancellationToken);
    Task ActualizarAsync(TEntidad entidad, CancellationToken cancellationToken);
    Task EliminarAsync(TEntidad entidad, CancellationToken cancellationToken);
}