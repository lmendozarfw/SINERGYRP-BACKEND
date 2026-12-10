using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Proveedores;

public sealed record CrearContactoProveedorComando(ContextoOperacion Contexto, int ProveedorId, ContactoProveedorSolicitud Solicitud)
    : ISolicitud<Resultado<ContactoProveedorRespuesta>>;

public sealed class CrearContactoProveedorManejador(IProveedorRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<CrearContactoProveedorComando, Resultado<ContactoProveedorRespuesta>>
{
    public async Task<Resultado<ContactoProveedorRespuesta>> Ejecutar(CrearContactoProveedorComando comando, CancellationToken cancellationToken)
    {
        var proveedor = await repositorio.ObtenerDetalleAsync(comando.ProveedorId, comando.Contexto.OrganizacionId, cancellationToken);
        if (proveedor is null)
            return Resultado<ContactoProveedorRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");

        var datos = comando.Solicitud;
        var contacto = proveedor.AgregarContacto(datos.Nombre, comando.Contexto.UsuarioId, datos.Puesto, datos.TipoContacto, datos.Telefono, datos.Email, datos.EsPrincipal);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ContactoProveedorRespuesta>.Ok(new(contacto.Id, contacto.Nombre, contacto.Puesto, contacto.TipoContacto, contacto.Telefono, contacto.Email, contacto.EsPrincipal, contacto.Activo));
    }
}

public sealed record ActualizarContactoProveedorSolicitud(
    string Nombre, string? Puesto, string? TipoContacto, string? Telefono, string? Email, bool EsPrincipal, bool Activo);

public sealed record ActualizarContactoProveedorComando(ContextoOperacion Contexto, int ProveedorId, int ContactoId, ActualizarContactoProveedorSolicitud Solicitud)
    : ISolicitud<Resultado<ContactoProveedorRespuesta>>;

public sealed class ActualizarContactoProveedorManejador(IProveedorRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<ActualizarContactoProveedorComando, Resultado<ContactoProveedorRespuesta>>
{
    public async Task<Resultado<ContactoProveedorRespuesta>> Ejecutar(ActualizarContactoProveedorComando comando, CancellationToken cancellationToken)
    {
        var proveedor = await repositorio.ObtenerDetalleAsync(comando.ProveedorId, comando.Contexto.OrganizacionId, cancellationToken);
        if (proveedor is null)
            return Resultado<ContactoProveedorRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");

        var datos = comando.Solicitud;
        var contacto = proveedor.ActualizarContacto(comando.ContactoId, datos.Nombre, comando.Contexto.UsuarioId, datos.Puesto, datos.TipoContacto, datos.Telefono, datos.Email, datos.EsPrincipal, datos.Activo);
        if (contacto is null)
            return Resultado<ContactoProveedorRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Contacto no encontrado.");

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ContactoProveedorRespuesta>.Ok(new(contacto.Id, contacto.Nombre, contacto.Puesto, contacto.TipoContacto, contacto.Telefono, contacto.Email, contacto.EsPrincipal, contacto.Activo));
    }
}

public sealed record EliminarContactoProveedorComando(ContextoOperacion Contexto, int ProveedorId, int ContactoId) : ISolicitud<Resultado<int>>;

public sealed class EliminarContactoProveedorManejador(IProveedorRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<EliminarContactoProveedorComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(EliminarContactoProveedorComando comando, CancellationToken cancellationToken)
    {
        var proveedor = await repositorio.ObtenerDetalleAsync(comando.ProveedorId, comando.Contexto.OrganizacionId, cancellationToken);
        if (proveedor is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Proveedor no encontrado.");

        var actual = proveedor.Contactos.FirstOrDefault(c => c.Id == comando.ContactoId);
        if (actual is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Contacto no encontrado.");

        proveedor.ActualizarContacto(actual.Id, actual.Nombre, comando.Contexto.UsuarioId, actual.Puesto, actual.TipoContacto, actual.Telefono, actual.Email, false, false);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<int>.Ok(actual.Id);
    }
}
