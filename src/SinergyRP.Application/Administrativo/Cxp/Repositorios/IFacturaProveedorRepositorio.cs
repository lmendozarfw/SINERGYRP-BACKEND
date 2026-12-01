using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Application.Administrativo.Cxp.Repositorios;

/// <summary>Solo facturas de proveedor.</summary>
public interface IFacturaProveedorRepositorio : IRepositorio<FacturaProveedor>
{
    void Agregar(FacturaProveedor factura);
    Task<bool> ExistePorUuidAsync(int organizacionId, string uuid, CancellationToken cancellationToken);
    Task<FacturaProveedor?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken);
    Task<IReadOnlyList<FacturaProveedor>> ListarAsync(int organizacionId, int? proveedorId, bool soloConSaldo, CancellationToken cancellationToken);
    Task<IReadOnlyList<FacturaProveedor>> ListarParaAntiguedadAsync(int organizacionId, CancellationToken cancellationToken);
}
