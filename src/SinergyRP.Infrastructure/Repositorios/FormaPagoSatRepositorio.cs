using Microsoft.EntityFrameworkCore;
using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Infrastructure.Persistencia;
using SinergyRP.Infrastructure.Persistencia.Repositorios;

namespace SinergyRP.Infrastructure.Repositorios;

public sealed class FormaPagoSatRepositorio(ApplicationDbContext db)
    : RepositorioBase<FormaPagoSat>(db), IFormaPagoSatRepositorio
{
    protected override DbSet<FormaPagoSat> Conjunto => Db.Set<FormaPagoSat>();
}
