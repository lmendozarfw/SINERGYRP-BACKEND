using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Application.Administrativo.Cxp.Repositorios;

/// <summary>Programación de pago y su detalle.</summary>
public interface IProgramacionPagoRepositorio : IRepositorio<ProgramacionPago>
{
    void Agregar(ProgramacionPago programacion);
    Task<bool> ExistePorFolioAsync(int organizacionId, string folio, CancellationToken cancellationToken);
    Task<ProgramacionPago?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken);
    Task<ProgramacionPago?> ObtenerConCuentasAsync(int id, int organizacionId, CancellationToken cancellationToken);
}
