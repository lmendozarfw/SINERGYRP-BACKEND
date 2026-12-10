using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Application.Administrativo.Cxc.Repositorios;

public interface IConfiguracionCxcRepositorio : IRepositorio<ConfiguracionCxc>
{
    void Agregar(ConfiguracionCxc configuracion);
    Task<ConfiguracionCxc?> ObtenerPorOrganizacionAsync(int organizacionId, CancellationToken cancellationToken);
    Task<bool> ExisteMonedaAsync(int organizacionId, int monedaId, CancellationToken cancellationToken);
    Task<bool> ExisteFormaPagoSatAsync(int formaPagoSatId, CancellationToken cancellationToken);
    Task<bool> ExisteMetodoPagoSatAsync(int metodoPagoSatId, CancellationToken cancellationToken);
    Task<bool> ExisteUsoCfdiSatAsync(int usoCfdiSatId, CancellationToken cancellationToken);
}