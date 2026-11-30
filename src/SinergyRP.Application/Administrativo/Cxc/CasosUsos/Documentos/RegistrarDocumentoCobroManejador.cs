using SinergyRP.Application.Administrativo.Cxc.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;
using SinergyRP.Domain.Enumeraciones.Administrativo;

namespace SinergyRP.Application.Administrativo.Cxc.CasosUsos.Documentos;

public sealed record RegistrarDocumentoCobroSolicitud(
    int ClienteId, TipoDocumentoCobro TipoDocumento, string Uuid, string? Serie, string Folio,
    DateOnly FechaDocumento, DateOnly? FechaVencimiento, decimal Subtotal, decimal Iva, decimal Total,
    string Moneda, string? RutaArchivoPdf, string? RutaArchivoXml);

public sealed record RegistrarDocumentoCobroComando(ContextoOperacion Contexto, RegistrarDocumentoCobroSolicitud Solicitud)
    : ISolicitud<ResultadoOperacion<DocumentoCobroRespuesta>>;

public sealed class RegistrarDocumentoCobroManejador(
    IDocumentoCobroRepositorio documentos,
    IClienteRepositorio clientes,
    IUnitOfWork unitOfWork) : IManejadorSolicitud<RegistrarDocumentoCobroComando, ResultadoOperacion<DocumentoCobroRespuesta>>
{
    public async Task<ResultadoOperacion<DocumentoCobroRespuesta>> Ejecutar(RegistrarDocumentoCobroComando solicitud, CancellationToken cancellationToken)
    {
        var ctx = solicitud.Contexto;
        var datos = solicitud.Solicitud;
        var uuid = datos.Uuid.Trim();
        if (await clientes.ObtenerPorIdAsync(datos.ClienteId, ctx.OrganizacionId, cancellationToken) is null)
            return ResultadoOperacion<DocumentoCobroRespuesta>.Falla(ErrorOperacion.NoEncontrado, "Cliente no encontrado.");
        if (await documentos.ExistePorUuidAsync(ctx.OrganizacionId, uuid, cancellationToken))
            return ResultadoOperacion<DocumentoCobroRespuesta>.Falla(ErrorOperacion.Duplicado, "El UUID ya está registrado.");

        try
        {
            var documento = new DocumentoCobro(
                ctx.OrganizacionId, datos.ClienteId, datos.TipoDocumento, uuid, datos.Folio.Trim(),
                datos.FechaDocumento, datos.Subtotal, datos.Iva, datos.Total, datos.Moneda, ctx.UsuarioId);
            documento.DefinirVencimiento(datos.FechaVencimiento, datos.RutaArchivoPdf, datos.RutaArchivoXml);
            documentos.Agregar(documento);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return ResultadoOperacion<DocumentoCobroRespuesta>.Ok(Mapa(documento));
        }
        catch (ArgumentException ex)
        {
            return ResultadoOperacion<DocumentoCobroRespuesta>.Falla(ErrorOperacion.Validacion, ex.Message);
        }
    }

    internal static DocumentoCobroRespuesta Mapa(DocumentoCobro documento) =>
        new(documento.Id, documento.ClienteId, documento.TipoDocumento, documento.Uuid, documento.Folio,
            documento.FechaDocumento, documento.FechaVencimiento, documento.Total, documento.SaldoPendiente, documento.Estado);
}
