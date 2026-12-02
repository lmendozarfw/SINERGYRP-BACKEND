using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Application.Administrativo.Cxc.Repositorios;

/// <summary>Cobro del cliente y las aplicaciones a documentos de ese cobro.</summary>
public interface ICobroClienteRepositorio : IRepositorio<CobroCliente>
{
    void Agregar(CobroCliente cobro);
    Task<bool> ExistePorFolioAsync(int organizacionId, string folio, CancellationToken cancellationToken);
}
