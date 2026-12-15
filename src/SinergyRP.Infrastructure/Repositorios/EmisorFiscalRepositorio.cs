using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Infrastructure.Persistencia;
using SinergyRP.Infrastructure.Persistencia.Repositorios;

namespace SinergyRP.Infrastructure.Repositorios;

public class EmisorFiscalRepositorio(ApplicationDbContext db)
    : RepositorioBase<EmisorFiscal>(db), IEmisorFiscalRepositorio
{
    protected override DbSet<EmisorFiscal> Conjunto => Db.EmisoresFiscales;
    protected override IQueryable<EmisorFiscal> Consulta =>
        Conjunto.Where(e => e.FechaEliminacion == null);

    public Task<bool> ExistePorRfcAsync(
        int organizacionId,
        string rfc,
        CancellationToken cancellationToken) =>
        Consulta.AnyAsync(e => e.IdOrganizacion == organizacionId && e.Rfc == rfc, cancellationToken);

    public Task<bool> ExistePorRfcAsync(
        int organizacionId,
        string rfc,
        int idExcluir,
        CancellationToken cancellationToken) =>
        Consulta.AnyAsync(
            e => e.IdOrganizacion == organizacionId && e.Rfc == rfc && e.Id != idExcluir,
            cancellationToken);

    public Task<EmisorFiscal?> ObtenerPorIdAsync(
        int id,
        int organizacionId,
        CancellationToken cancellationToken) =>
        Consulta.FirstOrDefaultAsync(
            e => e.Id == id && e.IdOrganizacion == organizacionId,
            cancellationToken);

    public Task<IResultadoPaginado<EmisorFiscal>> ObtenerAsync(
        ContextoOperacion contexto,
        PaginacionDto paginacion,
        CancellationToken cancellationToken) =>
        PaginarAsync(
            Consulta.AsNoTracking()
                .Where(e => e.IdOrganizacion == contexto.OrganizacionId)
                .OrderBy(e => e.RazonSocial),
            paginacion,
            cancellationToken);
}
