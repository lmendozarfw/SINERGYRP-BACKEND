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

    public Task<Moneda?> ObtenerPorIdAsync(int id, int idOrganizacion, CancellationToken cancellationToken)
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

    public Task<Moneda?> ObtenerPorIdAsync(Guid id, int organizacionId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task AgregarAsync(Moneda entidad, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Moneda?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Moneda>> ObtenerAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistePorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task ActualizarAsync(Moneda entidad, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task EliminarAsync(Moneda entidad, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
