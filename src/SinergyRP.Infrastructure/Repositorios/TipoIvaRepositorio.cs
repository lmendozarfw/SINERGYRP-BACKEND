using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Infrastructure.Persistencia;
using SinergyRP.Infrastructure.Persistencia.Repositorios;

namespace SinergyRP.Infrastructure.Repositorios;

public sealed class TipoIvaRepositorio(ApplicationDbContext db)
    : RepositorioBase<TipoIva>(db), ITipoIvaRepositorio
{
    protected override DbSet<TipoIva> Conjunto => Db.Set<TipoIva>();
}
