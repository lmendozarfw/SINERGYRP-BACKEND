using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Application.Administrativo.Cxp.Repositorios;

/// <summary>Recepción y sus partidas. No registra facturas ni pagos.</summary>
public interface IRecepcionCompraRepositorio : IRepositorio<RecepcionCompra>
{
    void Agregar(RecepcionCompra recepcion);
    Task<bool> ExistePorFolioAsync(int ordenCompraId, string folio, CancellationToken cancellationToken);
    Task<RecepcionCompra?> ObtenerConPartidasAsync(int id, CancellationToken cancellationToken);
}
