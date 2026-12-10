using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Infrastructure.Persistencia;
using SinergyRP.Infrastructure.Persistencia.Repositorios;

namespace SinergyRP.Infrastructure.Repositorios;

public sealed class MetodoPagoSatRepositorio(ApplicationDbContext db)
    : RepositorioBase<MetodoPagoSat>(db), IMetodoPagoSatRepositorio
{
    protected override DbSet<MetodoPagoSat> Conjunto => Db.Set<MetodoPagoSat>();
}
