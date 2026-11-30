using Microsoft.EntityFrameworkCore;
using SinergyRP.Domain.Entidades.Seguridad;
using SinergyRP.Infrastructure.Persistencia;

public class OrganizacionSemilla(ApplicationDbContext context) : ISemilla
{
    public string CODIGO_ORGANIZACION = "DEMO";
    public string NOMBRE_ORGANIZACION = "Raudal";
    public async Task SembrarAsync(CancellationToken ct)
    {
        var organizacion = await context.Organizaciones.FirstOrDefaultAsync(o => o.Codigo == CODIGO_ORGANIZACION, ct);
        if (organizacion is null)
        {
            organizacion = new Organizacion(CODIGO_ORGANIZACION, NOMBRE_ORGANIZACION, null);
            context.Add(organizacion);
            await context.SaveChangesAsync(ct);
        }
    }
}