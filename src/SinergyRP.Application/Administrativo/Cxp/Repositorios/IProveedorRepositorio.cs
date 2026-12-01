using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Application.Administrativo.Cxp.Repositorios;

/// <summary>Solo la entidad Proveedor. No consulta órdenes, facturas ni pagos.</summary>
public interface IProveedorRepositorio : IRepositorio<Proveedor>
{
    void Agregar(Proveedor proveedor);
    Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, CancellationToken cancellationToken);
    Task<Proveedor?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Proveedor>> ListarAsync(int organizacionId, CancellationToken cancellationToken);
}
