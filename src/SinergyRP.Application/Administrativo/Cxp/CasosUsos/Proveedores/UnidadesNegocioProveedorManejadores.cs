using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Proveedores;

public sealed record CrearUnidadNegocioProveedorComando(ContextoOperacion Contexto, int ProveedorId, ProveedorUnidadNegocioSolicitud Solicitud)
    : ISolicitud<Resultado<ProveedorUnidadNegocioRespuesta>>;

public sealed class CrearUnidadNegocioProveedorManejador(IProveedorRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<CrearUnidadNegocioProveedorComando, Resultado<ProveedorUnidadNegocioRespuesta>>
{
    public async Task<Resultado<ProveedorUnidadNegocioRespuesta>> Ejecutar(CrearUnidadNegocioProveedorComando comando, CancellationToken cancellationToken)
    {
        var proveedor = await repositorio.ObtenerDetalleAsync(comando.ProveedorId, comando.Contexto.OrganizacionId, cancellationToken);
        if (proveedor is null)
            return Resultado<ProveedorUnidadNegocioRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");

        var datos = comando.Solicitud;
        var unidad = await ProveedorReferencias.Unidad(repositorio, comando.Contexto.OrganizacionId, datos.UnidadNegocioId, cancellationToken);
        if (unidad is not null)
            return Resultado<ProveedorUnidadNegocioRespuesta>.Falla(ErrorOperacion.Validacion, unidad);

        var vinculo = proveedor.AgregarUnidadNegocio(datos.UnidadNegocioId, comando.Contexto.UsuarioId, datos.EsPrincipal, datos.FechaInicio, datos.FechaFin);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ProveedorUnidadNegocioRespuesta>.Ok(new(vinculo.Id, vinculo.UnidadNegocioId, vinculo.EsPrincipal, vinculo.FechaInicio, vinculo.FechaFin));
    }
}

public sealed record ActualizarUnidadNegocioProveedorSolicitud(bool EsPrincipal, DateOnly? FechaInicio, DateOnly? FechaFin);

public sealed record ActualizarUnidadNegocioProveedorComando(ContextoOperacion Contexto, int ProveedorId, int VinculoId, ActualizarUnidadNegocioProveedorSolicitud Solicitud)
    : ISolicitud<Resultado<ProveedorUnidadNegocioRespuesta>>;

public sealed class ActualizarUnidadNegocioProveedorManejador(IProveedorRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<ActualizarUnidadNegocioProveedorComando, Resultado<ProveedorUnidadNegocioRespuesta>>
{
    public async Task<Resultado<ProveedorUnidadNegocioRespuesta>> Ejecutar(ActualizarUnidadNegocioProveedorComando comando, CancellationToken cancellationToken)
    {
        var proveedor = await repositorio.ObtenerDetalleAsync(comando.ProveedorId, comando.Contexto.OrganizacionId, cancellationToken);
        if (proveedor is null)
            return Resultado<ProveedorUnidadNegocioRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");

        var datos = comando.Solicitud;
        var vinculo = proveedor.ActualizarUnidadNegocio(comando.VinculoId, comando.Contexto.UsuarioId, datos.EsPrincipal, datos.FechaInicio, datos.FechaFin);
        if (vinculo is null)
            return Resultado<ProveedorUnidadNegocioRespuesta>.Falla(ErrorOperacion.NoEncontrado, "La unidad de negocio no está ligada al proveedor.");

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ProveedorUnidadNegocioRespuesta>.Ok(new(vinculo.Id, vinculo.UnidadNegocioId, vinculo.EsPrincipal, vinculo.FechaInicio, vinculo.FechaFin));
    }
}

public sealed record EliminarUnidadNegocioProveedorComando(ContextoOperacion Contexto, int ProveedorId, int VinculoId) : ISolicitud<Resultado<int>>;

public sealed class EliminarUnidadNegocioProveedorManejador(IProveedorRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<EliminarUnidadNegocioProveedorComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(EliminarUnidadNegocioProveedorComando comando, CancellationToken cancellationToken)
    {
        var proveedor = await repositorio.ObtenerDetalleAsync(comando.ProveedorId, comando.Contexto.OrganizacionId, cancellationToken);
        if (proveedor is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");

        var vinculo = proveedor.RetirarUnidadNegocio(comando.VinculoId, comando.Contexto.UsuarioId);
        if (vinculo is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "La unidad de negocio no está ligada al proveedor.");

        repositorio.EliminarUnidadNegocio(vinculo);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<int>.Ok(vinculo.Id);
    }
}
