using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios.Administracion.Tesoreria;

public sealed class RepositorioMoneda(ApplicationDbContext db) : IMonedaRepositorio
{
    public void Agregar(Moneda moneda) => db.Monedas.Add(moneda);

    public Task<bool> ExistePorCodigoAsync(int idOrganizacion, string codigo, CancellationToken cancellationToken)
    {
        return db.Monedas.AnyAsync(m => m.IdOrganizacion == idOrganizacion && m.Codigo == codigo, cancellationToken);
    }

    public Task<Moneda?> ObtenerPorIdAsync(Guid id, int idOrganizacion, CancellationToken cancellationToken)
    {
        return db.Monedas.FirstOrDefaultAsync(
            m => m.Id == id && m.IdOrganizacion == idOrganizacion && m.FechaEliminacion == null,
            cancellationToken);
    }

    public async Task<IReadOnlyList<Moneda>> ListarAsync(int idOrganizacion, CancellationToken cancellationToken)
    {
        return await db.Monedas.AsNoTracking()
            .Where(m => m.IdOrganizacion == idOrganizacion && m.Activo && m.FechaEliminacion == null)
            .OrderBy(m => m.Codigo)
            .ToListAsync(cancellationToken);
    }
}
