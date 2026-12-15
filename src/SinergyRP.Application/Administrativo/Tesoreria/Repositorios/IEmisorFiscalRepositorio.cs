using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.Repositorios;

public interface IEmisorFiscalRepositorio : IRepositorio<EmisorFiscal>, IRepositorioPaginado<EmisorFiscal>
{
    void Agregar(EmisorFiscal emisorFiscal);
    Task<bool> ExistePorRfcAsync(int organizacionId, string rfc, CancellationToken cancellationToken);
    Task<bool> ExistePorRfcAsync(int organizacionId, string rfc, int idExcluir, CancellationToken cancellationToken);
    Task<EmisorFiscal?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken);
}
