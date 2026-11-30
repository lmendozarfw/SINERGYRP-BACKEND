using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Proveedores;

public sealed record DefinirContrarreciboSolicitud(bool RequiereContrarrecibo);

public sealed record DefinirContrarreciboComando(ContextoOperacion Contexto, int ProveedorId, bool RequiereContrarrecibo)
    : ISolicitud<ResultadoOperacion<ProveedorRespuesta>>;

public sealed class DefinirContrarreciboManejador(IProveedorRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<DefinirContrarreciboComando, ResultadoOperacion<ProveedorRespuesta>>
{
    public async Task<ResultadoOperacion<ProveedorRespuesta>> Ejecutar(DefinirContrarreciboComando solicitud, CancellationToken cancellationToken)
    {
        var proveedor = await repositorio.ObtenerPorIdAsync(solicitud.ProveedorId, solicitud.Contexto.OrganizacionId, cancellationToken);
        if (proveedor is null)
            return ResultadoOperacion<ProveedorRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");
        proveedor.DefinirContrarrecibo(solicitud.RequiereContrarrecibo, solicitud.Contexto.UsuarioId);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ResultadoOperacion<ProveedorRespuesta>.Ok(CrearProveedorManejador.Mapa(proveedor));
    }
}
