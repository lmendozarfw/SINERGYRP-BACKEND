using SinergyRP.Domain.Entidades.Administrativo.Cxc;

public interface IClienteRepositorio : IRepositorio<Cliente>
{
    Task<bool> ExisteCodigoClienteAsync(int organizacionId, string codigo, CancellationToken ct);
}