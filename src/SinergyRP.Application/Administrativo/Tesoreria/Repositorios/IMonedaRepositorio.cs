using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.Repositorios;

/*
Esta interfase solo se encarga de trabajar con la entidad Moneda.
No se debe tener codigo de otras entidades, de esta forma es mucho mas facil
modificar lo referente a Moneda como entidad o encontrar errores.
*/
public interface IMonedaRepositorio : IRepositorio<Moneda>
{
    void Agregar(Moneda moneda);
    Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, CancellationToken cancellationToken);
    Task<Moneda?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Moneda>> ListarAsync(int organizacionId, CancellationToken cancellationToken);
}
