using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Application.Administrativo.Cxp.Repositorios;

/// <summary>Solo el catálogo de pagos recurrentes.</summary>
public interface IPagoRecurrenteRepositorio : IRepositorio<PagoRecurrente>
{
    void Agregar(PagoRecurrente pago);
    Task<IReadOnlyList<PagoRecurrente>> ListarAsync(int organizacionId, CancellationToken cancellationToken);
}
