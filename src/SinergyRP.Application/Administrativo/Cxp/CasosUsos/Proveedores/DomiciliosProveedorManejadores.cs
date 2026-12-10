using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Proveedores;

public sealed record CrearDomicilioProveedorComando(ContextoOperacion Contexto, int ProveedorId, DomicilioProveedorSolicitud Solicitud)
    : ISolicitud<Resultado<DomicilioProveedorRespuesta>>;

public sealed class CrearDomicilioProveedorManejador(IProveedorRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<CrearDomicilioProveedorComando, Resultado<DomicilioProveedorRespuesta>>
{
    public async Task<Resultado<DomicilioProveedorRespuesta>> Ejecutar(CrearDomicilioProveedorComando comando, CancellationToken cancellationToken)
    {
        var proveedor = await repositorio.ObtenerDetalleAsync(comando.ProveedorId, comando.Contexto.OrganizacionId, cancellationToken);
        if (proveedor is null)
            return Resultado<DomicilioProveedorRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");

        var datos = comando.Solicitud;
        var municipio = await ProveedorReferencias.Municipio(repositorio, datos.MunicipioId, cancellationToken);
        if (municipio is not null)
            return Resultado<DomicilioProveedorRespuesta>.Falla(ErrorOperacion.Validacion, municipio);

        var domicilio = proveedor.AgregarDomicilio(datos.TipoDomicilio, datos.Calle, datos.NumeroExterior, datos.MunicipioId, datos.Colonia, datos.CodigoPostal, datos.Localidad, comando.Contexto.UsuarioId, datos.Alias, datos.NumeroInterior, datos.Telefono, datos.Referencias, datos.EsPrincipal);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<DomicilioProveedorRespuesta>.Ok(Mapa(domicilio));
    }

    internal static DomicilioProveedorRespuesta Mapa(Domain.Entidades.Administrativo.Cxp.DomicilioProveedor d) =>
        new(d.Id, d.TipoDomicilio, d.Alias, d.Calle, d.NumeroExterior, d.NumeroInterior, d.Colonia, d.CodigoPostal, d.Localidad, d.MunicipioId, d.Telefono, d.Referencias, d.EsPrincipal, d.Activo);
}

public sealed record ActualizarDomicilioProveedorSolicitud(
    string TipoDomicilio, string? Alias, string Calle, string NumeroExterior, string? NumeroInterior,
    string Colonia, string CodigoPostal, string Localidad, int MunicipioId, string? Telefono, string? Referencias, bool EsPrincipal, bool Activo);

public sealed record ActualizarDomicilioProveedorComando(ContextoOperacion Contexto, int ProveedorId, int DomicilioId, ActualizarDomicilioProveedorSolicitud Solicitud)
    : ISolicitud<Resultado<DomicilioProveedorRespuesta>>;

public sealed class ActualizarDomicilioProveedorManejador(IProveedorRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<ActualizarDomicilioProveedorComando, Resultado<DomicilioProveedorRespuesta>>
{
    public async Task<Resultado<DomicilioProveedorRespuesta>> Ejecutar(ActualizarDomicilioProveedorComando comando, CancellationToken cancellationToken)
    {
        var proveedor = await repositorio.ObtenerDetalleAsync(comando.ProveedorId, comando.Contexto.OrganizacionId, cancellationToken);
        if (proveedor is null)
            return Resultado<DomicilioProveedorRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");

        var datos = comando.Solicitud;
        var municipio = await ProveedorReferencias.Municipio(repositorio, datos.MunicipioId, cancellationToken);
        if (municipio is not null)
            return Resultado<DomicilioProveedorRespuesta>.Falla(ErrorOperacion.Validacion, municipio);

        var domicilio = proveedor.ActualizarDomicilio(comando.DomicilioId, datos.TipoDomicilio, datos.Calle, datos.NumeroExterior, datos.MunicipioId, datos.Colonia, datos.CodigoPostal, datos.Localidad, comando.Contexto.UsuarioId, datos.Alias, datos.NumeroInterior, datos.Telefono, datos.Referencias, datos.EsPrincipal, datos.Activo);
        if (domicilio is null)
            return Resultado<DomicilioProveedorRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Domicilio no encontrado.");

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<DomicilioProveedorRespuesta>.Ok(CrearDomicilioProveedorManejador.Mapa(domicilio));
    }
}

public sealed record EliminarDomicilioProveedorComando(ContextoOperacion Contexto, int ProveedorId, int DomicilioId) : ISolicitud<Resultado<int>>;

public sealed class EliminarDomicilioProveedorManejador(IProveedorRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<EliminarDomicilioProveedorComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(EliminarDomicilioProveedorComando comando, CancellationToken cancellationToken)
    {
        var proveedor = await repositorio.ObtenerDetalleAsync(comando.ProveedorId, comando.Contexto.OrganizacionId, cancellationToken);
        if (proveedor is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");

        var actual = proveedor.Domicilios.FirstOrDefault(d => d.Id == comando.DomicilioId);
        if (actual is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Domicilio no encontrado.");

        proveedor.ActualizarDomicilio(actual.Id, actual.TipoDomicilio, actual.Calle, actual.NumeroExterior, actual.MunicipioId, actual.Colonia, actual.CodigoPostal, actual.Localidad, comando.Contexto.UsuarioId, actual.Alias, actual.NumeroInterior, actual.Telefono, actual.Referencias, false, false);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<int>.Ok(actual.Id);
    }
}
