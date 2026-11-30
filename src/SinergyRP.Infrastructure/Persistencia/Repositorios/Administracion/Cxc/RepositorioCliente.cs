using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios.Administracion.Cxc;

public sealed class RepositorioCliente(ApplicationDbContext db) : RepositorioBase<Cliente>(db), IClienteRepositorio
{
    protected override DbSet<Cliente> Conjunto => Db.Clientes;

    public Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, CancellationToken cancellationToken) =>
        Db.Clientes.AnyAsync(c => c.OrganizacionId == organizacionId && c.Codigo == codigo, cancellationToken);

    public Task<Cliente?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken) =>
        Db.Clientes.FirstOrDefaultAsync(
            c => c.Id == id && c.OrganizacionId == organizacionId && c.FechaEliminacion == null,
            cancellationToken);

    public async Task<IReadOnlyList<Cliente>> ListarAsync(int organizacionId, CancellationToken cancellationToken) =>
        await Db.Clientes.AsNoTracking()
            .Where(c => c.OrganizacionId == organizacionId && c.Activo && c.FechaEliminacion == null)
            .OrderBy(c => c.RazonSocial)
            .ToListAsync(cancellationToken);
}
