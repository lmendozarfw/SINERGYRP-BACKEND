using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Seguridad.Repositorios;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Infrastructure.Persistencia;

namespace SinergyRP.Infrastructure.Repositorios.Seguridad;

public sealed class UsuarioRepositorio(ApplicationDbContext context) : IUsuarioRepositorio
{
    public Task ActualizarAsync(Usuario entidad, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task AgregarAsync(Usuario entidad, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task EliminarAsync(Usuario entidad, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistePorIdAsync(int id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IResultadoPaginado<Usuario>> ObtenerAsync(ContextoOperacion contexto, PaginacionDto paginacion, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Usuario?> ObtenerPorCodigoAsync(string codigo, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> PerteneceAOrganizacion(int idOrganizacion, int idUsuario, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
