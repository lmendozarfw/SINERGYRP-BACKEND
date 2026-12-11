using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.Repositorios;

public interface ICuentaBancariaOrganizacionRepositorio : IRepositorio<CuentaBancariaOrganizacion>
{
    void Agregar(CuentaBancariaOrganizacion cuenta);
    Task<bool> ExistePorCodigoAsync(int organizacionId, string codigo, int? excluirId, CancellationToken cancellationToken);
    Task<bool> ExistePorClabeAsync(int organizacionId, string clabe, int? excluirId, CancellationToken cancellationToken);
    Task<CuentaBancariaOrganizacion?> ObtenerPorIdAsync(int id, int organizacionId, CancellationToken cancellationToken);
    Task<IReadOnlyList<CuentaBancariaOrganizacion>> ListarAsync(int organizacionId, CancellationToken cancellationToken);
    Task<bool> ExisteMonedaAsync(int organizacionId, int monedaId, CancellationToken cancellationToken);
    Task<bool> ExisteUnidadNegocioAsync(int organizacionId, int unidadNegocioId, CancellationToken cancellationToken);
    Task QuitarOtrasPrincipalesAsync(int organizacionId, int? exceptoId, int actualizadoPorId, CancellationToken cancellationToken);
}
