using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Administrativo.Reportes;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Reportes;

public sealed record AntiguedadCxcConsulta(ContextoOperacion Contexto, DateOnly? Corte) : ISolicitud<IReadOnlyList<LineaAntiguedadRespuesta>>;

public sealed class AntiguedadCxcManejador(IDocumentoCobroRepositorio documentos)
    : IManejadorSolicitud<AntiguedadCxcConsulta, IReadOnlyList<LineaAntiguedadRespuesta>>
{
    public async Task<IReadOnlyList<LineaAntiguedadRespuesta>> Ejecutar(AntiguedadCxcConsulta solicitud, CancellationToken cancellationToken)
    {
        var corte = solicitud.Corte ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var lista = await documentos.ListarAsync(solicitud.Contexto.OrganizacionId, null, true, cancellationToken);
        return lista.Select(documento =>
        {
            var origen = documento.FechaVencimiento ?? documento.FechaDocumento;
            var dias = Math.Max(0, corte.DayNumber - origen.DayNumber);
            return new LineaAntiguedadRespuesta(
                documento.Id, documento.Folio, documento.Cliente.RazonSocial, documento.FechaDocumento, documento.FechaVencimiento,
                documento.Total, documento.SaldoPendiente, dias, CalendarioCorrida.RangoAntiguedad(dias));
        }).ToList();
    }
}
