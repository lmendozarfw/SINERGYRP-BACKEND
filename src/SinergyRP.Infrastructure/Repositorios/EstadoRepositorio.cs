using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Infrastructure.Paginacion;
using SinergyRP.Infrastructure.Persistencia;

namespace SinergyRP.Infrastructure.Repositorios;

public class EstadoRepositorio(ApplicationDbContext context) : IEstadoRepositorio
{
    public void Agregar(Estado estado) => context.Estados.Add(estado);

    public Task AgregarAsync(Estado entidad, CancellationToken cancellationToken) => context.Estados.AddAsync(entidad, cancellationToken).AsTask();

    public Task ActualizarAsync(Estado entidad, CancellationToken cancellationToken)
    {
        context.Estados.Update(entidad);
        return Task.CompletedTask;
    }

    public Task EliminarAsync(Estado entidad, CancellationToken cancellationToken)
    {
        context.Estados.Remove(entidad);
        return Task.CompletedTask;
    }

    public Task<bool> ExistePorCodigoAsync(int idPais, string codigo, CancellationToken cancellationToken)
        => context.Estados.AnyAsync(e => e.IdPais == idPais && e.Codigo == codigo, cancellationToken);

    public Task<bool> ExistePorCodigoAsync(int idPais, string codigo, int idExcluir, CancellationToken cancellationToken)
        => context.Estados.AnyAsync(e => e.IdPais == idPais && e.Codigo == codigo && e.Id != idExcluir, cancellationToken);

    public Task<bool> ExistePorIdAsync(int id, CancellationToken cancellationToken)
        => context.Estados.AnyAsync(e => e.Id == id, cancellationToken);

    public async Task<IResultadoPaginado<Estado>> ObtenerAsync(ContextoOperacion contexto, PaginacionDto paginacion, CancellationToken cancellationToken)
    {
        return await context.Estados
            .AsNoTracking()
            .OrderBy(e => e.Nombre)
            .Paginar(paginacion, cancellationToken);
    }

    public Task<Estado?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
        => context.Estados.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task<ICollection<Estado>> ObtenerParaSelectorAsync(int? paisId, CancellationToken cancellationToken)
    {
        var consulta = context.Estados.AsNoTracking();
        if (paisId != null)
        {
            consulta = consulta.Where(e => e.IdPais == paisId);
        }
        return await consulta.ToListAsync(cancellationToken);
    }

}
