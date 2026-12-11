using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clientes;

public sealed record CrearClienteSolicitud(
    string Codigo,
    string RazonSocial,
    TipoPersona TipoPersona,
    string Rfc,
    string NombreComercial,
    string? IdentificadorFiscalExtranjero = null,
    int? ClasificacionClienteId = null
);

public sealed record CrearClienteComando(
    ContextoOperacion Contexto,
    string Codigo,
    string RazonSocial,
    TipoPersona TipoPersona,
    string Rfc,
    string NombreComercial,
    string? IdentificadorFiscalExtranjero = null,
    int? ClasificacionClienteId = null
) : ISolicitud<Resultado<int>>;

public sealed class CrearClienteManejador(
    IClienteRepositorio repositorio,
    IClasificacionClienteRepositorio clasificaciones,
    IUnitOfWork unitOfWork)
    : IManejadorSolicitud<CrearClienteComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(CrearClienteComando solicitud, CancellationToken cancellationToken)
    {
        var codigo = solicitud.Codigo.Trim();
        if (await repositorio.ExistePorCodigoAsync(solicitud.Contexto.OrganizacionId, codigo, cancellationToken))
        {
            return Resultado<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un cliente con ese código.");
        }

        var rfc = solicitud.Rfc.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorRfcAsync(solicitud.Contexto.OrganizacionId, rfc, cancellationToken))
        {
            return Resultado<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un cliente con ese RFC.");
        }

        var cliente = new Cliente(
            solicitud.Contexto.OrganizacionId,
            codigo,
            solicitud.RazonSocial,
            solicitud.TipoPersona,
            rfc,
            solicitud.NombreComercial,
            solicitud.Contexto.UsuarioId,
            solicitud.IdentificadorFiscalExtranjero);

        if (solicitud.ClasificacionClienteId is int clasificacionId)
        {
            var clasificacion = await clasificaciones.ObtenerPorIdAsync(clasificacionId, solicitud.Contexto.OrganizacionId, cancellationToken);
            if (clasificacion is null)
                return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Clasificación de cliente no encontrada.");
            cliente.AsignarClasificacion(clasificacion, solicitud.Contexto.UsuarioId);
        }

        repositorio.Agregar(cliente);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<int>.Ok(cliente.Id);
    }

    internal static ClienteRespuesta Mapa(Cliente cliente) =>
        new(
            cliente.Id,
            cliente.Codigo, 
            cliente.Rfc, 
            cliente.RazonSocial, 
            cliente.NombreComercial,
            cliente.TipoPersona,
            cliente.LimiteCredito ?? 0,
            cliente.DiasCredito ?? 0,
            cliente.ClasificacionClienteId,
            cliente.Clasificacion?.Codigo,
            cliente.Clasificacion?.Descripcion
        );
}
