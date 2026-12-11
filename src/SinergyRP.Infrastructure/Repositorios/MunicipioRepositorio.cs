using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Infrastructure.Paginacion;
using SinergyRP.Infrastructure.Persistencia;

namespace SinergyRP.Infrastructure.Repositorios;

public class MunicipioRepositorio(ApplicationDbContext context) : IMunicipioRepositorio
{
    public void Agregar(Municipio municipio) => context.Municipios.Add(municipio);

    public Task AgregarAsync(Municipio entidad, CancellationToken cancellationToken) => context.Municipios.AddAsync(entidad, cancellationToken).AsTask();

    public Task ActualizarAsync(Municipio entidad, CancellationToken cancellationToken)
    {
        context.Municipios.Update(entidad);
        return Task.CompletedTask;
    }

    public Task EliminarAsync(Municipio entidad, CancellationToken cancellationToken)
    {
        context.Municipios.Remove(entidad);
        return Task.CompletedTask;
    }

    public Task<bool> ExistePorCodigoAsync(int idEstado, string codigo, CancellationToken cancellationToken)
        => context.Municipios.AnyAsync(m => m.IdEstado == idEstado && m.Codigo == codigo, cancellationToken);

    public Task<bool> ExistePorCodigoAsync(int idEstado, string codigo, int idExcluir, CancellationToken cancellationToken)
        => context.Municipios.AnyAsync(m => m.IdEstado == idEstado && m.Codigo == codigo && m.Id != idExcluir, cancellationToken);

    public Task<bool> ExistePorIdAsync(int id, CancellationToken cancellationToken)
        => context.Municipios.AnyAsync(m => m.Id == id, cancellationToken);

    public async Task<IResultadoPaginado<Municipio>> ObtenerAsync(ContextoOperacion contexto, PaginacionDto paginacion, CancellationToken cancellationToken)
    {
        return await context.Municipios
            .AsNoTracking()
            .OrderBy(m => m.Nombre)
            .Paginar(paginacion, cancellationToken);
    }

    public Task<Municipio?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
        => context.Municipios.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

    public async Task<ICollection<Municipio>> ObtenerParaSelectorAsync(int? estadoId, CancellationToken cancellationToken)
    {
        var consulta = context.Municipios.AsNoTracking();
        if (estadoId != null)
        {
            consulta = consulta.Where(m => m.IdEstado == estadoId);
        } 
        return await consulta.ToListAsync(cancellationToken);
    }

}
