using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Infrastructure.Paginacion;
using SinergyRP.Infrastructure.Persistencia;

namespace SinergyRP.Infrastructure.Repositorios;

public class EmisorFiscalRepositorio(ApplicationDbContext contexto) : IEmisorFiscalRepositorio
{
    public void Agregar(EmisorFiscal emisorFiscal) => contexto.EmisoresFiscales.Add(emisorFiscal);

    public async Task AgregarAsync(EmisorFiscal entidad, CancellationToken cancellationToken)
    {
        await contexto.EmisoresFiscales.AddAsync(entidad, cancellationToken);
    }

    public Task ActualizarAsync(EmisorFiscal entidad, CancellationToken cancellationToken)
    {
        contexto.EmisoresFiscales.Update(entidad);
        return Task.CompletedTask;
    }

    public Task EliminarAsync(EmisorFiscal entidad, CancellationToken cancellationToken)
    {
        contexto.EmisoresFiscales.Remove(entidad);
        return Task.CompletedTask;
    }

    public Task<bool> ExistePorRfcAsync(int organizacionId, string rfc, CancellationToken cancellationToken)
    {
        return contexto.EmisoresFiscales.AnyAsync(
            e => e.IdOrganizacion == organizacionId && e.Rfc == rfc && e.FechaEliminacion == null,
            cancellationToken);
    }

    public Task<bool> ExistePorRfcAsync(int organizacionId, string rfc, int idExcluir, CancellationToken cancellationToken)
    {
        return contexto.EmisoresFiscales.AnyAsync(
            e => e.IdOrganizacion == organizacionId && e.Rfc == rfc && e.Id != idExcluir && e.FechaEliminacion == null,
            cancellationToken);
    }

    public Task<bool> ExistePorIdAsync(int id, CancellationToken cancellationToken)
    {
        return contexto.EmisoresFiscales.AnyAsync(e => e.Id == id && e.FechaEliminacion == null, cancellationToken);
    }

    public async Task<IResultadoPaginado<EmisorFiscal>> ObtenerAsync(ContextoOperacion ctx, PaginacionDto paginacion, CancellationToken cancellationToken)
    {
        var idOrganizacion = ctx.OrganizacionId;
        return await contexto.EmisoresFiscales
            .AsNoTracking()
            .Where(e => e.IdOrganizacion == idOrganizacion && e.FechaEliminacion == null)
            .OrderBy(e => e.RazonSocial)
            .Paginar(paginacion, cancellationToken);
    }

    public Task<EmisorFiscal?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken)
    {
        return contexto.EmisoresFiscales.FirstOrDefaultAsync(
            e => e.Id == id && e.IdOrganizacion == organizacionId && e.FechaEliminacion == null,
            cancellationToken);
    }

    public Task<EmisorFiscal?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        return contexto.EmisoresFiscales.FirstOrDefaultAsync(
            e => e.Id == id && e.FechaEliminacion == null,
            cancellationToken);
    }
}
