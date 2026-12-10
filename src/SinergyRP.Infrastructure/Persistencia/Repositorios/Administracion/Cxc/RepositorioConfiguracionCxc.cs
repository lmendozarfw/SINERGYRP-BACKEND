using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Infrastructure.Persistencia.Repositorios.Administracion.Cxc;

public sealed class RepositorioConfiguracionCxc(ApplicationDbContext db)
    : RepositorioBase<ConfiguracionCxc>(db), IConfiguracionCxcRepositorio
{
    protected override DbSet<ConfiguracionCxc> Conjunto => Db.ConfiguracionesCxc;

    public Task<ConfiguracionCxc?> ObtenerPorOrganizacionAsync(int organizacionId, CancellationToken cancellationToken) =>
        Db.ConfiguracionesCxc.FirstOrDefaultAsync(c => c.OrganizacionId == organizacionId, cancellationToken);

    public Task<bool> ExisteMonedaAsync(int organizacionId, int monedaId, CancellationToken cancellationToken) =>
        Db.Monedas.AnyAsync(m => m.Id == monedaId && m.IdOrganizacion == organizacionId && m.FechaEliminacion == null, cancellationToken);

    public Task<bool> ExisteFormaPagoSatAsync(int formaPagoSatId, CancellationToken cancellationToken) =>
        Db.FormasPagoSat.AnyAsync(f => f.Id == formaPagoSatId && f.FechaEliminacion == null, cancellationToken);

    public Task<bool> ExisteMetodoPagoSatAsync(int metodoPagoSatId, CancellationToken cancellationToken) =>
        Db.MetodosPagoSat.AnyAsync(m => m.Id == metodoPagoSatId && m.FechaEliminacion == null, cancellationToken);

    public Task<bool> ExisteUsoCfdiSatAsync(int usoCfdiSatId, CancellationToken cancellationToken) =>
        Db.UsosCfdiSat.AnyAsync(u => u.Id == usoCfdiSatId && u.FechaEliminacion == null, cancellationToken);
}