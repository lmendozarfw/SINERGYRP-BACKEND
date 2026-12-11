using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clasificaciones;

public sealed record CrearClasificacionClienteSolicitud(string Codigo, string Descripcion);

public sealed record CrearClasificacionClienteComando(ContextoOperacion Contexto, CrearClasificacionClienteSolicitud Solicitud)
    : ISolicitud<Resultado<ClasificacionClienteRespuesta>>;

public sealed class CrearClasificacionClienteManejador(IClasificacionClienteRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<CrearClasificacionClienteComando, Resultado<ClasificacionClienteRespuesta>>
{
    public async Task<Resultado<ClasificacionClienteRespuesta>> Ejecutar(CrearClasificacionClienteComando comando, CancellationToken cancellationToken)
    {
        var codigo = comando.Solicitud.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(comando.Contexto.OrganizacionId, codigo, null, cancellationToken))
            return Resultado<ClasificacionClienteRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe una clasificación con ese código.");

        var clasificacion = new ClasificacionCliente(comando.Contexto.OrganizacionId, codigo, comando.Solicitud.Descripcion, comando.Contexto.UsuarioId);
        repositorio.Agregar(clasificacion);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ClasificacionClienteRespuesta>.Ok(ClasificacionClienteMapa.Desde(clasificacion));
    }
}
