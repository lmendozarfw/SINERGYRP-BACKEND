using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Application.Administrativo.Cxc.Repositorios;

/// <summary>Programación de cobranza y su detalle.</summary>
public interface IProgramacionCobroRepositorio : IRepositorio<ProgramacionCobro>
{
    void Agregar(ProgramacionCobro programacion);
    Task<bool> ExistePorFolioAsync(int organizacionId, string folio, CancellationToken cancellationToken);
    Task<ProgramacionCobro?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken);
}
