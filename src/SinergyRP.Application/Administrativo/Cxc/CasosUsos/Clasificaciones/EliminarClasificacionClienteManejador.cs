using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clasificaciones;

public sealed record EliminarClasificacionClienteComando(ContextoOperacion Contexto, int Id) : ISolicitud<Resultado<int>>;

public sealed class EliminarClasificacionClienteManejador(
    IClasificacionClienteRepositorio repositorio,
    IClienteRepositorio clientes,
    IUnitOfWork unitOfWork)
    : IManejadorSolicitud<EliminarClasificacionClienteComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(EliminarClasificacionClienteComando comando, CancellationToken cancellationToken)
    {
        var clasificacion = await repositorio.ObtenerPorIdAsync(comando.Id, comando.Contexto.OrganizacionId, cancellationToken);
        if (clasificacion is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Clasificación de cliente no encontrada.");
        if (await clientes.ExisteConClasificacionAsync(comando.Contexto.OrganizacionId, clasificacion.Id, cancellationToken))
            return Resultado<int>.Falla(ErrorOperacion.EstadoInvalido, "Hay clientes con esta clasificación.");

        clasificacion.Desactivar(comando.Contexto.UsuarioId);
        await repositorio.ActualizarAsync(clasificacion, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<int>.Ok(clasificacion.Id);
    }
}
