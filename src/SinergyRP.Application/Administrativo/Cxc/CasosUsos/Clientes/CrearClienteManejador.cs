using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Clientes;

public sealed record CrearClienteSolicitud(string Codigo, string Rfc, string RazonSocial, string? NombreComercial);

public sealed record CrearClienteComando(ContextoOperacion Contexto, CrearClienteSolicitud Solicitud)
    : ISolicitud<ResultadoOperacion<ClienteRespuesta>>;

public sealed class CrearClienteManejador(IClienteRepositorio repositorio, IUnitOfWork unitOfWork)
    : IManejadorSolicitud<CrearClienteComando, ResultadoOperacion<ClienteRespuesta>>
{
    public async Task<ResultadoOperacion<ClienteRespuesta>> Ejecutar(CrearClienteComando solicitud, CancellationToken cancellationToken)
    {
        var codigo = solicitud.Solicitud.Codigo.Trim();
        if (await repositorio.ExistePorCodigoAsync(solicitud.Contexto.OrganizacionId, codigo, cancellationToken))
            return ResultadoOperacion<ClienteRespuesta>.Falla(ErrorOperacion.Duplicado, "Ya existe un cliente con ese código.");

        var cliente = new Cliente(solicitud.Contexto.OrganizacionId, codigo, solicitud.Solicitud.Rfc, solicitud.Solicitud.RazonSocial, solicitud.Contexto.UsuarioId);
        cliente.DefinirNombreComercial(solicitud.Solicitud.NombreComercial, solicitud.Contexto.UsuarioId);
        repositorio.Agregar(cliente);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ResultadoOperacion<ClienteRespuesta>.Ok(Mapa(cliente));
    }

    internal static ClienteRespuesta Mapa(Cliente cliente) =>
        new(cliente.Id, cliente.Codigo, cliente.Rfc, cliente.RazonSocial, cliente.NombreComercial, cliente.Activo);
}
