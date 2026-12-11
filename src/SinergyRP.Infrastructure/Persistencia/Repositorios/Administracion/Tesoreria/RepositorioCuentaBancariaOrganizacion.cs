using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios.Administracion.Tesoreria;

public sealed class RepositorioCuentaBancariaOrganizacion(ApplicationDbContext db)
    : RepositorioBase<CuentaBancariaOrganizacion>(db), ICuentaBancariaOrganizacionRepositorio
{
    protected override DbSet<CuentaBancariaOrganizacion> Conjunto => Db.CuentasBancariasOrganizacion;

    public Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, int? excluirId, CancellationToken cancellationToken) =>
        Db.CuentasBancariasOrganizacion.AnyAsync(
            c => c.IdOrganizacion == organizacionId && c.Codigo == codigo && (excluirId == null || c.Id != excluirId),
            cancellationToken);

    public Task<bool> ExistePorClabeAsync(int organizacionId, string clabe, int? excluirId, CancellationToken cancellationToken) =>
        Db.CuentasBancariasOrganizacion.AnyAsync(
            c => c.IdOrganizacion == organizacionId && c.Clabe == clabe && c.FechaEliminacion == null && (excluirId == null || c.Id != excluirId),
            cancellationToken);

    public Task<CuentaBancariaOrganizacion?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken) =>
        Db.CuentasBancariasOrganizacion.FirstOrDefaultAsync(
            c => c.Id == id && c.IdOrganizacion == organizacionId && c.FechaEliminacion == null,
            cancellationToken);

    public async Task<IReadOnlyList<CuentaBancariaOrganizacion>> ListarAsync(int organizacionId, CancellationToken cancellationToken) =>
        await Db.CuentasBancariasOrganizacion.AsNoTracking()
            .Where(c => c.IdOrganizacion == organizacionId && c.FechaEliminacion == null)
            .OrderByDescending(c => c.EsPrincipal)
            .ThenBy(c => c.Codigo)
            .ToListAsync(cancellationToken);

    public Task<bool> ExisteMonedaAsync(int organizacionId, int monedaId, CancellationToken cancellationToken) =>
        Db.Monedas.AnyAsync(m => m.Id == monedaId && m.IdOrganizacion == organizacionId && m.FechaEliminacion == null, cancellationToken);

    public Task<bool> ExisteUnidadNegocioAsync(int organizacionId, int unidadNegocioId, CancellationToken cancellationToken) =>
        Db.UnidadesNegocio.AnyAsync(
            u => u.Id == unidadNegocioId && u.IdOrganizacion == organizacionId && u.FechaEliminacion == null,
            cancellationToken);

    public async Task QuitarOtrasPrincipalesAsync(int organizacionId, int? exceptoId, int actualizadoPorId, CancellationToken cancellationToken)
    {
        var otras = await Db.CuentasBancariasOrganizacion
            .Where(c => c.IdOrganizacion == organizacionId && c.EsPrincipal && c.FechaEliminacion == null && (exceptoId == null || c.Id != exceptoId))
            .ToListAsync(cancellationToken);
        foreach (var otra in otras)
            otra.QuitarPrincipal(actualizadoPorId);
    }
}
