using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Autorizacion.Repositorios;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Infrastructure.Persistencia;

namespace SinergyRP.Infrastructure.Repositorios;

public class OrganizacionRepositorio(ApplicationDbContext context) : IOrganizacionRepositorio
{
    public Task<bool> ExistePorIdAsync(int id, CancellationToken cancellationToken) =>
        context.Organizaciones.AnyAsync(o => o.Id == id, cancellationToken);

    public async Task<ICollection<Organizacion>> ObtenerParaSelectorAsync(CancellationToken cancellationToken)
    {
        return await context.Organizaciones
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<ICollection<Organizacion>> ObtenerPorUsuario(int idUsuario, CancellationToken cancellationToken)
    {
        return await context.OrganizacionesUsuario
            .AsNoTracking()
            .Include(ou => ou.Organizacion)
            .Where(ou => ou.UsuarioId == idUsuario)
            .Select(ou => ou.Organizacion)
            .ToListAsync(cancellationToken);
    }
}
