using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Infrastructure.Persistencia;
using SinergyRP.Infrastructure.Persistencia.Repositorios;

namespace SinergyRP.Infrastructure.Repositorios;

public sealed class RegimenFiscalRepositorio(ApplicationDbContext db)
    : RepositorioBase<RegimenFiscal>(db), IRegimenFiscalRepositorio
{
    protected override DbSet<RegimenFiscal> Conjunto => Db.Set<RegimenFiscal>();
}
