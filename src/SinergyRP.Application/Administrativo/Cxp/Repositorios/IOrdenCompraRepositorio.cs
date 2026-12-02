using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Application.Administrativo.Cxp.Repositorios;

/// <summary>Orden de compra y sus partidas, que no existen fuera de la orden.</summary>
public interface IOrdenCompraRepositorio : IRepositorio<OrdenCompra>
{
    void Agregar(OrdenCompra orden);
    Task<bool> ExistePorFolioAsync(int organizacionId, string folio, CancellationToken cancellationToken);
    Task<OrdenCompra?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken);
}
