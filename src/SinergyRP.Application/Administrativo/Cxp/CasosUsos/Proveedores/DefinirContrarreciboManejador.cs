using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Proveedores;

public sealed record DefinirContrarreciboSolicitud(bool RequiereContrarrecibo);

public sealed record DefinirContrarreciboComando(ContextoOperacion Contexto, int ProveedorId, bool RequiereContrarrecibo)
    : ISolicitud<Resultado<ProveedorRespuesta>>;

public sealed class DefinirContrarreciboManejador(IProveedorRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<DefinirContrarreciboComando, Resultado<ProveedorRespuesta>>
{
    public async Task<Resultado<ProveedorRespuesta>> Ejecutar(DefinirContrarreciboComando solicitud, CancellationToken cancellationToken)
    {
        var proveedor = await repositorio.ObtenerPorIdAsync(solicitud.ProveedorId, solicitud.Contexto.OrganizacionId, cancellationToken);
        if (proveedor is null)
            return Resultado<ProveedorRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");
        proveedor.DefinirContrarrecibo(solicitud.RequiereContrarrecibo, solicitud.Contexto.UsuarioId);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ProveedorRespuesta>.Ok(CrearProveedorManejador.Mapa(proveedor));
    }
}
