using Microsoft.EntityFrameworkCore;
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

    public async Task<Usuario?> ObtenerPorCodigoAsync(string codigo, CancellationToken cancellationToken)
    {
        return await context.Usuarios.Where(u => u.Codigo == codigo).FirstOrDefaultAsync();
    }

    public Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> PerteneceAOrganizacion(int idOrganizacion, int idUsuario, CancellationToken cancellationToken)
    {
        var membresia = await context.OrganizacionesUsuario.Where(ou => ou.OrganizacionId == idOrganizacion && ou.UsuarioId == idUsuario).FirstOrDefaultAsync();
        return membresia != null;
    }
}
