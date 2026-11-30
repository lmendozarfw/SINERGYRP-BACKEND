using SinergyRP.Application.Administrativo.Cxc.CasosUsos.Documentos;
using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Reportes;

public sealed record EstadoCuentaCxcRespuesta(int ClienteId, string RazonSocial, decimal SaldoTotal, IReadOnlyList<DocumentoCobroRespuesta> Documentos);

public sealed record EstadoCuentaCxcConsulta(ContextoOperacion Contexto, int ClienteId) : ISolicitud<ResultadoOperacion<EstadoCuentaCxcRespuesta>>;

public sealed class EstadoCuentaCxcManejador(IClienteRepositorio clientes, IDocumentoCobroRepositorio documentos)
    : IManejadorSolicitud<EstadoCuentaCxcConsulta, ResultadoOperacion<EstadoCuentaCxcRespuesta>>
{
    public async Task<ResultadoOperacion<EstadoCuentaCxcRespuesta>> Ejecutar(EstadoCuentaCxcConsulta solicitud, CancellationToken cancellationToken)
    {
        var cliente = await clientes.ObtenerPorIdAsync(solicitud.ClienteId, solicitud.Contexto.OrganizacionId, cancellationToken);
        if (cliente is null)
            return ResultadoOperacion<EstadoCuentaCxcRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cliente no encontrado.");
        var lista = (await documentos.ListarAsync(solicitud.Contexto.OrganizacionId, cliente.Id, false, cancellationToken))
            .Select(RegistrarDocumentoCobroManejador.Mapa)
            .ToList();
        return ResultadoOperacion<EstadoCuentaCxcRespuesta>.Ok(
            new EstadoCuentaCxcRespuesta(cliente.Id, cliente.RazonSocial, lista.Sum(d => d.SaldoPendiente), lista));
    }
}
