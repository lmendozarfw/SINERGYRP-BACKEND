using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Infrastructure.Persistencia;
using SinergyRP.Infrastructure.Persistencia.Repositorios;

namespace SinergyRP.Infrastructure.Repositorios;

public sealed class UsoCfdiSatRepositorio(ApplicationDbContext db)
    : RepositorioBase<UsoCfdiSat>(db), IUsoCfdiSatRepositorio
{
    protected override DbSet<UsoCfdiSat> Conjunto => Db.Set<UsoCfdiSat>();
}
