using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.EmisoresFiscales;

public sealed record ActualizarEmisorFiscalSolicitud(
    int Id,
    int? IdUnidadNegocio,
    string Rfc,
    string RazonSocial,
    int IdRegimenFiscal,
    string CodigoPostalExpedicion);

public sealed record ActualizarEmisorFiscalComando(
    ContextoOperacion Contexto,
    ActualizarEmisorFiscalSolicitud Solicitud) : ISolicitud<ResultadoOperacion<int>>;

public sealed class ActualizarEmisorFiscalManejador(
    IEmisorFiscalRepositorio repositorio,
    IUnidadNegocioRepositorio unidadNegocioRepositorio,
    IUnitOfWork unitOfWork) : IManejadorSolicitud<ActualizarEmisorFiscalComando, ResultadoOperacion<int>>
{
    public async Task<ResultadoOperacion<int>> Ejecutar(ActualizarEmisorFiscalComando solicitud, CancellationToken ct)
    {
        var ctx = solicitud.Contexto;
        var datos = solicitud.Solicitud;

        var emisorFiscal = await repositorio.ObtenerPorIdAsync(datos.Id, ctx.OrganizacionId, ct);
        if (emisorFiscal is null)
        {
            return ResultadoOperacion<int>.Falla(ErrorOperacion.NoEncontrado, "Emisor fiscal no encontrado.");
        }

        var rfc = datos.Rfc.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorRfcAsync(ctx.OrganizacionId, rfc, datos.Id, ct))
        {
            return ResultadoOperacion<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un emisor fiscal con ese RFC en la organización.");
        }

        if (datos.IdUnidadNegocio is int idUnidadNegocio &&
            await unidadNegocioRepositorio.ObtenerPorIdAsync(idUnidadNegocio, ctx.OrganizacionId, ct) is null)
        {
            return ResultadoOperacion<int>.Falla(ErrorOperacion.Validacion, "La unidad de negocio indicada no existe en la organización.");
        }

        emisorFiscal.Actualizar(
            datos.IdUnidadNegocio,
            rfc,
            datos.RazonSocial,
            datos.IdRegimenFiscal,
            datos.CodigoPostalExpedicion);

        await repositorio.ActualizarAsync(emisorFiscal, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return ResultadoOperacion<int>.Ok(emisorFiscal.Id);
    }
}
