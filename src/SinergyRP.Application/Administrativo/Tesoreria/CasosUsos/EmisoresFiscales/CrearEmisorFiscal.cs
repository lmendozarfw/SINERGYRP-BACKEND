using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.EmisoresFiscales;

public sealed record CrearEmisorFiscalSolicitud(
    int? IdUnidadNegocio,
    string Rfc,
    string RazonSocial,
    int IdRegimenFiscal,
    string CodigoPostalExpedicion);

public sealed record CrearEmisorFiscalComando(
    ContextoOperacion Contexto,
    CrearEmisorFiscalSolicitud Solicitud) : ISolicitud<ResultadoOperacion<int>>;

public sealed class CrearEmisorFiscalManejador(
    IEmisorFiscalRepositorio repositorio,
    IUnidadNegocioRepositorio unidadNegocioRepositorio,
    IUnitOfWork unitOfWork) : IManejadorSolicitud<CrearEmisorFiscalComando, ResultadoOperacion<int>>
{
    public async Task<ResultadoOperacion<int>> Ejecutar(CrearEmisorFiscalComando solicitud, CancellationToken ct)
    {
        var ctx = solicitud.Contexto;
        var datos = solicitud.Solicitud;
        var rfc = datos.Rfc.Trim().ToUpperInvariant();

        if (await repositorio.ExistePorRfcAsync(ctx.OrganizacionId, rfc, ct))
        {
            return ResultadoOperacion<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un emisor fiscal con ese RFC en la organización.");
        }

        if (datos.IdUnidadNegocio is int idUnidadNegocio &&
            await unidadNegocioRepositorio.ObtenerPorIdAsync(idUnidadNegocio, ctx.OrganizacionId, ct) is null)
        {
            return ResultadoOperacion<int>.Falla(ErrorOperacion.Validacion, "La unidad de negocio indicada no existe en la organización.");
        }

        var emisorFiscal = new EmisorFiscal(
            ctx.OrganizacionId,
            datos.IdUnidadNegocio,
            rfc,
            datos.RazonSocial,
            datos.IdRegimenFiscal,
            datos.CodigoPostalExpedicion);

        repositorio.Agregar(emisorFiscal);
        await unitOfWork.SaveChangesAsync(ct);
        return ResultadoOperacion<int>.Ok(emisorFiscal.Id);
    }
}
