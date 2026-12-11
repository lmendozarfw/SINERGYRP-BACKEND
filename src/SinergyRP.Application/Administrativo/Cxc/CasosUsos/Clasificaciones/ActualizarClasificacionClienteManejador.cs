using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clasificaciones;

public sealed record ActualizarClasificacionClienteSolicitud(string Codigo, string Descripcion, bool Activo);

public sealed record ActualizarClasificacionClienteComando(ContextoOperacion Contexto, int Id, ActualizarClasificacionClienteSolicitud Solicitud)
    : ISolicitud<Resultado<ClasificacionClienteRespuesta>>;

public sealed class ActualizarClasificacionClienteManejador(IClasificacionClienteRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<ActualizarClasificacionClienteComando, Resultado<ClasificacionClienteRespuesta>>
{
    public async Task<Resultado<ClasificacionClienteRespuesta>> Ejecutar(ActualizarClasificacionClienteComando comando, CancellationToken cancellationToken)
    {
        var clasificacion = await repositorio.ObtenerPorIdAsync(comando.Id, comando.Contexto.OrganizacionId, cancellationToken);
        if (clasificacion is null)
            return Resultado<ClasificacionClienteRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Clasificación de cliente no encontrada.");

        var codigo = comando.Solicitud.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(comando.Contexto.OrganizacionId, codigo, clasificacion.Id, cancellationToken))
            return Resultado<ClasificacionClienteRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe una clasificación con ese código.");

        clasificacion.Actualizar(codigo, comando.Solicitud.Descripcion, comando.Solicitud.Activo, comando.Contexto.UsuarioId);
        await repositorio.ActualizarAsync(clasificacion, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ClasificacionClienteRespuesta>.Ok(ClasificacionClienteMapa.Desde(clasificacion));
    }
}
