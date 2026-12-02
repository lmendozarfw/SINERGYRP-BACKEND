using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Application.Administrativo.Cxp.Repositorios;

/// <summary>Pago al proveedor y las aplicaciones a facturas de ese pago.</summary>
public interface IPagoProveedorRepositorio : IRepositorio<PagoProveedor>
{
    void Agregar(PagoProveedor pago);
    Task<bool> ExistePorFolioAsync(int organizacionId, string folio, CancellationToken cancellationToken);
}
