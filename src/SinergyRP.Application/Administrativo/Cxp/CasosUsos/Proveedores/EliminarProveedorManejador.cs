using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Proveedores;

public sealed record EliminarProveedorComando(ContextoOperacion Contexto, int Id) : ISolicitud<Resultado<int>>;

public sealed class EliminarProveedorManejador(IProveedorRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<EliminarProveedorComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(EliminarProveedorComando comando, CancellationToken cancellationToken)
    {
        var proveedor = await repositorio.ObtenerPorIdAsync(comando.Id, comando.Contexto.OrganizacionId, cancellationToken);
        if (proveedor is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");

        proveedor.Desactivar(comando.Contexto.UsuarioId);
        await repositorio.ActualizarAsync(proveedor, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<int>.Ok(proveedor.Id);
    }
}
