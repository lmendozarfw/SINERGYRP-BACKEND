using SinergyRP.Application.Administrativo.Cxp.Repositorios;
using SinergyRP.Application.Administrativo.Reportes;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Cxp.CasosUsos.Reportes;

public sealed record AntiguedadCxpConsulta(ContextoOperacion Contexto, DateOnly? Corte) : ISolicitud<IReadOnlyList<LineaAntiguedadRespuesta>>;

public sealed class AntiguedadCxpManejador(IFacturaProveedorRepositorio facturas)
    : IManejadorSolicitud<AntiguedadCxpConsulta, IReadOnlyList<LineaAntiguedadRespuesta>>
{
    public async Task<IReadOnlyList<LineaAntiguedadRespuesta>> Ejecutar(AntiguedadCxpConsulta solicitud, CancellationToken cancellationToken)
    {
        var corte = solicitud.Corte ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var lista = await facturas.ListarParaAntiguedadAsync(solicitud.Contexto.OrganizacionId, cancellationToken);
        return lista.Select(factura =>
        {
            var origen = factura.FechaVencimiento ?? factura.FechaFactura;
            var dias = Math.Max(0, corte.DayNumber - origen.DayNumber);
            return new LineaAntiguedadRespuesta(
                factura.Id, factura.Folio, factura.Proveedor.RazonSocial, factura.FechaFactura, factura.FechaVencimiento,
                factura.Total, factura.SaldoPendiente, dias, CalendarioCorrida.RangoAntiguedad(dias));
        }).ToList();
    }
}
