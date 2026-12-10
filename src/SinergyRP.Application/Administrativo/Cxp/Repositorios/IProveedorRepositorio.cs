using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Application.Administrativo.Cxp.Repositorios;

/// <summary>Solo la entidad Proveedor. No consulta órdenes, facturas ni pagos.</summary>
public interface IProveedorRepositorio : IRepositorio<Proveedor>
{
    void Agregar(Proveedor proveedor);
    void EliminarUnidadNegocio(ProveedorUnidadNegocio vinculo);
    Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, CancellationToken cancellationToken);
    Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, int excluirId, CancellationToken cancellationToken);
    Task<Proveedor?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken);
    Task<Proveedor?> ObtenerDetalleAsync(int id, int organizacionId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Proveedor>> ListarAsync(int organizacionId, CancellationToken cancellationToken);
    Task<bool> ExisteRegimenFiscalAsync(int regimenFiscalId, CancellationToken cancellationToken);
    Task<bool> ExisteMonedaAsync(int organizacionId, int monedaId, CancellationToken cancellationToken);
    Task<bool> ExisteFormaPagoSatAsync(int formaPagoSatId, CancellationToken cancellationToken);
    Task<bool> ExisteMetodoPagoSatAsync(int metodoPagoSatId, CancellationToken cancellationToken);
    Task<bool> ExisteMunicipioAsync(int municipioId, CancellationToken cancellationToken);
    Task<bool> ExisteUnidadNegocioAsync(int organizacionId, int unidadNegocioId, CancellationToken cancellationToken);
}
