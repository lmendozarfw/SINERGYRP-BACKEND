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
    string? IdentificadorFiscalExtranjero = null
);

public sealed record CrearClienteComando(
    ContextoOperacion Contexto,
    string Codigo,
    string RazonSocial,
    TipoPersona TipoPersona,
    string Rfc,
    string NombreComercial,
    string? IdentificadorFiscalExtranjero = null
) : ISolicitud<Resultado<ClienteRespuesta>>;

public sealed class CrearClienteManejador(IClienteRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<CrearClienteComando, Resultado<ClienteRespuesta>>
{
    public async Task<Resultado<ClienteRespuesta>> Ejecutar(CrearClienteComando solicitud, CancellationToken cancellationToken)
    {
        var codigo = solicitud.Codigo.Trim();
        if (await repositorio.ExistePorCodigoAsync(solicitud.Contexto.OrganizacionId, codigo, cancellationToken))
        {
            return Resultado<ClienteRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe un cliente con ese código.");
        }

        var rfc = solicitud.Rfc.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorRfcAsync(solicitud.Contexto.OrganizacionId, rfc, cancellationToken))
        {
            return Resultado<ClienteRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe un cliente con ese RFC.");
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

        repositorio.Agregar(cliente);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Resultado<ClienteRespuesta>.Ok(Mapa(cliente));
    }

    internal static ClienteRespuesta Mapa(Cliente cliente) =>
        new(cliente.Id, cliente.Codigo, cliente.Rfc, cliente.RazonSocial, cliente.NombreComercial, cliente.Activo);
}
